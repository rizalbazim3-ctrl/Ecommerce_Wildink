using System;
using System.Collections.Generic;
using System.Text;
using Wildink.Application.DTOs;
using Wildink.Domain.Entities;

namespace Wildink.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmail(string email);
        Task AddUser(User user);
    }
}
