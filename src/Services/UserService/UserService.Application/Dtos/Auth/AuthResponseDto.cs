using System;
using System.Collections.Generic;
using System.Text;

namespace UserService.Application.Dtos.Auth
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;

        public DateTime AccessTokenExpiresAt { get; set; }

        public DateTime RefreshTokenExpiresAt { get; set; }

        public string Role { get; set; } = string.Empty;
    }
}
