using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserService.Application.Dtos.Admin;
using UserService.Application.Dtos.Auth;
using UserService.Application.Interfaces.Services;
using UserService.Domain.Entities;

namespace UserService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IAdminService _adminservice;
        public AdminController(IAuthService authService,IAdminService adminservice)
        {
            _authService = authService;
            _adminservice = adminservice;
        }


        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.AdminLoginAsync(dto);
            if (result == "Email Not Exists")
            {
                return BadRequest("Email Not Exists");
            }
            else if (result == "Incorrect Password")
            {
                return BadRequest("Incorrect Password");
            }
            else if (result == "User Can't login" || result == "Access Denied")
            {
                return StatusCode(403, "Access Denied");
            }
            return Ok(new
            {
                message = "Login Successfull",
                role = "Admin",
                token = result
            });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var users = await _adminservice.GetAllUsersAsync();
            
            return Ok(users);
        }

        [HttpGet("users/{id:guid}")]
        public async Task<IActionResult> GetUserByIdAsync(Guid id)
        {
            var user = _adminservice.GetUserByIdAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpGet("user/email")]
        public async Task<IActionResult> GetUserByEmailAsync([FromQuery] string email)
        {
            var user = _adminservice.GetUserByEmailAsync(email);
            if (user == null)
                return NotFound("User not found");
            return Ok(user);
        }

        [HttpPatch("users/{id:guid}/status")]
        public async Task<IActionResult> UpdateUserStatusAsync(Guid id, bool status)
        {
            var result = await _adminservice.UpdateUserStatusAsync(id, status);

            if (!result)
                return BadRequest("Unable to update user status");

            return Ok(new { message = "Successfully updated" });
        }
    }
}
