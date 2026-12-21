using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using UserService.Infrastructure.Settings;
using UserService.Application.Interfaces.Services;
using UserService.Domain.Entities;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;

namespace UserService.Infrastructure.Security
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly JwtSettings _jwtSettings;
        public JwtTokenGenerator(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }
        public (string Token, DateTime ExpiresAt) GenerateToken(User user)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var Key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var Credentials = new SigningCredentials(
                Key,
                SecurityAlgorithms.HmacSha256);

            var Token = new JwtSecurityToken(
                _jwtSettings.Issuer,
                _jwtSettings.Audience,
                claims,
                null,
                DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                Credentials);

            var TokenHandler = new JwtSecurityTokenHandler();

            return (TokenHandler.WriteToken(Token), Token.ValidTo);
        }
    }
}
