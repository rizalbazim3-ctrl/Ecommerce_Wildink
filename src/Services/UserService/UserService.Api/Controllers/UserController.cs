using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Dtos.Auth;
using UserService.Application.Interfaces.Services;
using UserService.Application.Services.Auth;

namespace UserService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase 
    {
        private readonly IAuthService _authService;
        public UserController(IAuthService authservice)
        {
            _authService = authservice;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try{await _authService.RegisterAsync(dto);
                return Ok("Successfully Registered");
            }
            catch (Exception ex)
            {
                return Conflict(new { message = ex.Message});
            }
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == "Email Not Exists" || result == "Incorrect Password")
            {
                return Unauthorized("Invalid credentials");
            }

            if (result == "User Can't login" || result == "Access Denied")
            {
                return StatusCode(403, "Access Denied");
            }

            return Ok(new
            {
                message = "Login Successful",
                role = "User",
                token = result
            });
        }

        [Authorize(Roles = "User")]
        [HttpGet("profile")]
        public IActionResult getProfile()
        {
            return Ok("successful");
        }
    }
}
