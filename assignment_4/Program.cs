using assignment_4;
using assignment_4.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value.Errors.Count > 0)
                .SelectMany(x => x.Value.Errors)
                .Select(x => x.ErrorMessage)
                .ToList();

            var result = new
            {
                Message = "Validation failed",
                Errors = errors
            };

            return new BadRequestObjectResult(result);
        };
    });

// Configure DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 6;
    
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
    
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
    
    // For Swagger testing
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
});

// Register services
builder.Services.AddScoped<IAuthService, AuthService>();

// Add HttpContextAccessor for accessing current user in services
builder.Services.AddHttpContextAccessor();

// Configure Swagger with JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NADRA Registration & Verification System API",
        Version = "v1",
        Description = "Centralized API for citizen registration and verification",
        Contact = new OpenApiContact
        {
            Name = "NADRA Support",
            Email = "support@nadra.gov.pk"
        }
    });

    // Add JWT Authentication to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.\r\n\r\nEnter 'Bearer' [space] and then your token.\r\n\r\nExample: 'Bearer abc123def456'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
    
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
    
    options.AddPolicy("RestrictedCors", policy =>
    {
        policy.WithOrigins("https://nadra.gov.pk", "https://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Add response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// Add health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "NADRA API v1");
        options.RoutePrefix = string.Empty; // Set Swagger UI at root
        options.DocumentTitle = "NADRA API Documentation";
        options.EnablePersistAuthorization();
    });
    
    // Enable developer exception page in development
    app.UseDeveloperExceptionPage();
}

// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Apply any pending migrations
        await context.Database.MigrateAsync();
        
        Console.WriteLine("Database migration completed.");

        // Create default departments if they don't exist
        if (!await context.Departments.AnyAsync())
        {
            var departments = new List<Department>
            {
                new Department { DepartmentName = "Police Department", Description = "Law enforcement agency" },
                new Department { DepartmentName = "Passport Office", Description = "Passport issuance and renewal" },
                new Department { DepartmentName = "Election Commission", Description = "Voter registration and elections" },
                new Department { DepartmentName = "Tax Department", Description = "Tax registration and management" },
                new Department { DepartmentName = "Health Department", Description = "Health records and services" }
            };

            await context.Departments.AddRangeAsync(departments);
            await context.SaveChangesAsync();
            Console.WriteLine("Default departments created.");
        }

        // Create roles
        string[] roles = { "Admin", "DepartmentOfficer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                Console.WriteLine($"Role '{role}' created.");
            }
        }

        // Create default admin
        var adminEmail = "admin@nadra.gov.pk";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "NADRA Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine("Default admin user created.");
            }
            else
            {
                Console.WriteLine("Failed to create admin user:");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"- {error.Description}");
                }
            }
        }
        else
        {
            // Ensure admin user has Admin role
            var rolesForUser = await userManager.GetRolesAsync(adminUser);
            if (!rolesForUser.Contains("Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine("Admin role added to existing user.");
            }
        }
        
        // Create a sample department officer for testing
        var officerEmail = "officer@police.gov.pk";
        var officerUser = await userManager.FindByEmailAsync(officerEmail);
        
        if (officerUser == null)
        {
            var policeDepartment = await context.Departments.FirstOrDefaultAsync(d => d.DepartmentName == "Police Department");
            if (policeDepartment != null)
            {
                officerUser = new ApplicationUser
                {
                    UserName = officerEmail,
                    Email = officerEmail,
                    FullName = "Police Officer",
                    DepartmentId = policeDepartment.DepartmentId,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(officerUser, "Officer@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(officerUser, "DepartmentOfficer");
                    Console.WriteLine("Sample department officer created.");
                }
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
        Console.WriteLine($"Error during seeding: {ex.Message}");
    }
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseCors("AllowAll");

// Use authentication & authorization
app.UseAuthentication();
app.UseAuthorization();

// Map health check endpoint
app.MapHealthChecks("/health");

// Global error handling for production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    
    app.Map("/error", (HttpContext context) =>
    {
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
        return Results.Problem(
            title: "An unexpected error occurred",
            statusCode: StatusCodes.Status500InternalServerError
        );
    });
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Configure rate limiting (optional - uncomment if needed)
// app.UseRateLimiter();

app.MapControllers();

// Add a welcome endpoint
app.MapGet("/", () => Results.Redirect("/swagger"));

// Add API information endpoint
app.MapGet("/api/info", () =>
{
    return new
    {
        Application = "NADRA Registration & Verification System",
        Version = "1.0.0",
        Description = "Centralized citizen registration and data management system",
        Environment = app.Environment.EnvironmentName,
        Contact = new
        {
            Support = "support@nadra.gov.pk",
            Documentation = "/swagger"
        }
    };
});

Console.WriteLine($"Application started in {app.Environment.EnvironmentName} environment.");
Console.WriteLine($"API Documentation available at: {app.Urls.FirstOrDefault()}/swagger");

app.Run();
