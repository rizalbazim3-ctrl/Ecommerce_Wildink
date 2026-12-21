using System;
using System.Collections.Generic;
using System.Text;
using UserService.Application.Dtos.Admin;
using UserService.Domain.Entities;

namespace UserService.Application.Interfaces.Services
{
    public interface IAdminService
    {
        Task<List<UserResponseDto>> GetAllUsersAsync();

        Task<UserResponseDto?> GetUserByIdAsync(Guid id);

        Task<UserResponseDto?> GetUserByEmailAsync(string email);

        Task<bool> UpdateUserStatusAsync(Guid id, bool status);

        Task<int> GetRegisteredUsersCountAsync();

        //OrderService needed data
        Task<List<UserSummaryDto>> GetUsersByIdsAsync(List<Guid> userIds);
    }
}
