using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using UserService.Application.Interfaces.Repositories;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Persistence.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly UserDbContext _context;
        public AdminRepository(UserDbContext context)
        {
            _context = context;
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            return users;
        }
        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if(user == null)
            {
                return null;
            }

            return user;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            return user;
        }

        public async Task<bool> UpdateUserStatusAsync(Guid id, bool status)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return false;
            user.Status = status;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> GetRegisteredUsersCountAsync()
        {
            return await _context.Users
                .CountAsync(u => u.Role == "User");
        }

        //OrderService needed data
        public async Task<List<User>> GetUsersByIdsAsync(List<Guid> userIds)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();
        }
    }
}
