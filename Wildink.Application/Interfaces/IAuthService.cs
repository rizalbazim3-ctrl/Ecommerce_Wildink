using System;
using System.Collections.Generic;
using System.Text;
using Wildink.Application.DTOs;

namespace Wildink.Application.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
    }
}
