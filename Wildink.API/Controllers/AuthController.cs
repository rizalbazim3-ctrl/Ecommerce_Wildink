using Microsoft.AspNetCore.Mvc;
using Wildink.Application.DTOs;
using Wildink.Application.Interfaces;
using Wildink.Domain.Entities;

namespace Wildink.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
          try{ await _authService.RegisterAsync(dto);

                return Ok(new { message = "Registeration Successfull" });
            }catch(Exception ex)
            {
                return Conflict(new {message = ex.Message});
            }
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if(result == "Your account is inactive")
            {
                return Forbid();
            }
            if (result == "Login Successfull")
            {
                return Ok(new { message = result });
            }
                return Unauthorized(new { message = result });
        }
    }
}
