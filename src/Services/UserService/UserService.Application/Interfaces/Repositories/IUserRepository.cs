using System;
using System.Collections.Generic;
using System.Text;
using UserService.Application.Dtos.Auth;
using UserService.Domain.Entities;

namespace UserService.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task StoreUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
