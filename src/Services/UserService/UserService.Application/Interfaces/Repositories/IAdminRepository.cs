using System;
using System.Collections.Generic;
using System.Text;
using UserService.Domain.Entities;

namespace UserService.Application.Interfaces.Repositories
{
    public interface IAdminRepository
    {
        Task<List<User>> GetAllUsersAsync();

        Task<User?> GetUserByIdAsync(Guid id);

        Task<User?> GetUserByEmailAsync(string email);

        Task<bool> UpdateUserStatusAsync(Guid id, bool status);

        Task<int> GetRegisteredUsersCountAsync();

        //OrderService needed data
        Task<List<User>> GetUsersByIdsAsync(List<Guid> userIds);
    }
}