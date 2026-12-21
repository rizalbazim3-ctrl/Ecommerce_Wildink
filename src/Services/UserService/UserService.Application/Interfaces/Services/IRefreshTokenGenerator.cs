using System;
using System.Collections.Generic;
using System.Text;

namespace UserService.Application.Interfaces.Services
{
    public interface IRefreshTokenGenerator
    {
        string GenerateToken();
        string HashToken(string token);
    }
}
