using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;
using UserService.Application.Dtos.Auth;
using UserService.Application.Interfaces.Repositories;
using UserService.Application.Interfaces.Services;
using UserService.Domain.Entities;
using Microsoft.Extensions;
using Microsoft.AspNetCore.Identity;

namespace UserService.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _jwtToken;
        public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtToken)
        {
            _userRepository = userRepository;
            _jwtToken = jwtToken;
        }
        private async Task<string> AuthenticateAsync(LoginDto dto, string? requiredRole = null)
        {
            var existingUser = await _userRepository
                .GetUserByEmailAsync(dto.Email);

            if (existingUser == null)
                return "Email Not Exists";

            if (!existingUser.Status)
                return "User Can't login";

            var hashPassword = new PasswordHasher<User>();

            var result = hashPassword.VerifyHashedPassword(
                existingUser,
                existingUser.PasswordHash,
                dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return "Incorrect Password";

            if (requiredRole != null && existingUser.Role != requiredRole)
                return "Access Denied";

            return _jwtToken.GenerateToken(existingUser);
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existingUser =await _userRepository.GetUserByEmailAsync(dto.Email);

            if(existingUser != null)
            {
                throw new Exception( "Email already exists" );
            }
            User user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                CreatedAt = DateTime.UtcNow
            };

            var hashPassword = new PasswordHasher<User>();
            user.PasswordHash = hashPassword.HashPassword(user, dto.Password);

            await _userRepository.StoreUserAsync(user);

        }
        public Task<string> LoginAsync(LoginDto dto)
        {
            return AuthenticateAsync(dto,"User");
        }

        public Task<string> AdminLoginAsync(LoginDto dto)
        {
            return AuthenticateAsync(dto,"Admin");
        }

    }
}
