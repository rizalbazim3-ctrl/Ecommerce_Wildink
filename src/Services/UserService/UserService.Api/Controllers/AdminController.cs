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
            try
            {
                var result = await _authService.AdminLoginAsync(dto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    message = ex.Message
                });
            }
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
            var user = await _adminservice.GetUserByIdAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpGet("user/email")]
        public async Task<IActionResult> GetUserByEmailAsync([FromQuery] string email)
        {
            var user = await _adminservice.GetUserByEmailAsync(email);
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

        [HttpGet("users/count")]
        public async Task<IActionResult> GetRegisteredUsersCountAsync()
        {
            var count = await _adminservice.GetRegisteredUsersCountAsync();

            return Ok(new
            {
                TotalUsers = count
            });
        }

        //OrderService needed data
        [HttpPost("users/batch")]
        public async Task<IActionResult> GetUsersByIdsAsync([FromBody] List<Guid> userIds)
        {
            if (userIds == null || userIds.Count == 0)
                return BadRequest("User IDs are required");

            if (userIds.Count > 100)
                return BadRequest("Maximum 100 user IDs allowed");

            var users = await _adminservice.GetUsersByIdsAsync(userIds);

            return Ok(users);
        }
    }
}
