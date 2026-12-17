using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using UserService.Application.Dtos.Auth;
using UserService.Domain.Entities;

namespace UserService.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
        Task<string> AdminLoginAsync(LoginDto dto);
    }
}
