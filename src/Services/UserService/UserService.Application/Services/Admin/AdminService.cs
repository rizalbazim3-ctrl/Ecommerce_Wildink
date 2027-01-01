using System;
using System.Collections.Generic;
using System.Text;
using UserService.Application.Dtos.Admin;
using UserService.Application.Interfaces.Repositories;
using UserService.Application.Interfaces.Services;

namespace UserService.Application.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repository;
        public AdminService(IAdminRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _repository.GetAllUsersAsync();

            var result = new List<UserResponseDto>();

            foreach(var user in users)
            {
                result.Add(
                    new UserResponseDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        Phone = user.Phone,
                        Role = user.Role,
                        Status =user.Status,
                        CreatedAt =user.CreatedAt,
                        UpdatedAt =user.UpdatedAt
                    });
            }
            return result;
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _repository.GetUserByIdAsync(id);
            if (user == null)
                return null;
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                Status = user.Status,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<UserResponseDto?> GetUserByEmailAsync(string email)
        {
            var user = await _repository.GetUserByEmailAsync(email);
            if (user == null)
                return null;
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                Status = user.Status,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<bool> UpdateUserStatusAsync(Guid id, bool status)
        {
            return await _repository.UpdateUserStatusAsync(id, status);
        }

        public async Task<int> GetRegisteredUsersCountAsync()
        {
            return await _repository.GetRegisteredUsersCountAsync();
        }

        //OrderService needed data
        public async Task<List<UserSummaryDto>> GetUsersByIdsAsync(List<Guid> userIds)
        {
            var users = await _repository.GetUsersByIdsAsync(userIds);

            return users.Select(u => new UserSummaryDto
            {
                UserId = u.Id,
                Name = u.Name,
                Email = u.Email
            }).ToList();
        }

    }
}
