using assignment_4.Models;
using Microsoft.EntityFrameworkCore;

namespace assignment_4
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Citizen> Citizens { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CitizenUpdateRequest> CitizenUpdateRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Unique constraint on CNIC
            builder.Entity<Citizen>()
                .HasIndex(c => c.CNIC)
                .IsUnique();

            // Configure relationships
            builder.Entity<CitizenUpdateRequest>()
                .HasOne(r => r.Citizen)
                .WithMany(c => c.UpdateRequests)
                .HasForeignKey(r => r.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CitizenUpdateRequest>()
                .HasOne(r => r.Department)
                .WithMany(d => d.UpdateRequests)
                .HasForeignKey(r => r.RequestedByDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
