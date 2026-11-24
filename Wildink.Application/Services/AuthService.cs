using System;
using System.Collections.Generic;
using System.Text;
using Wildink.Application.DTOs;
using Wildink.Application.Interfaces;
using Wildink.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Wildink.Application.Services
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
            var existingUser = await _userRepository.GetByEmail(dto.Email); 
                if(existingUser != null)
                {
                    throw new Exception("Email Already Exists");
                }
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Role = "User",
                Status = true
            };
            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.AddUser(user);    
        }
        public async Task<string> LoginAsync(LoginDto dto)
        {
           var existingUser =  await _userRepository.GetByEmail(dto.Email);

            if(existingUser == null)
            {
                return "User Not Found";
            }

            if (!existingUser.Status)
            {
                return "Your account is inactive";
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(
                existingUser,
                existingUser.PasswordHash,
                dto.Password);

            if(result == PasswordVerificationResult.Failed)
            {
                return "Incorrect Password";
            }
                return "Login Successfull";
        }
    }
}
