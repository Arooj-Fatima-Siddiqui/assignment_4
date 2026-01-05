using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace assignment_4.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(loginDto);

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(result);
        }

        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate role
            if (registerDto.Role != "Admin" && registerDto.Role != "DepartmentOfficer")
                return BadRequest(new { message = "Invalid role specified" });

            // Validate department for DepartmentOfficer
            if (registerDto.Role == "DepartmentOfficer" && !registerDto.DepartmentId.HasValue)
                return BadRequest(new { message = "DepartmentId is required for DepartmentOfficer" });

            var result = await _authService.RegisterAsync(registerDto);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "User registered successfully" });
        }
    }
}
