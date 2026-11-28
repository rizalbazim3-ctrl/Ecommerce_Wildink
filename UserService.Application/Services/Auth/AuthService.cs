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
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
        public async Task<string> LoginAsync(LoginDto dto)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(dto.Email);
            if(existingUser == null)
            {
                return "Email Not Exists";
            }
            if (!existingUser.Status)
            {
                return "User Can't login";
            }
            var hashPassword = new PasswordHasher<User>();
            var result = hashPassword.VerifyHashedPassword(
                existingUser!,
                existingUser!.PasswordHash,
                dto.Password);
            if(result == PasswordVerificationResult.Failed)
            {
                return "Incorrect Password";
            }

            return "Login Successfull";
        }

    }
}
