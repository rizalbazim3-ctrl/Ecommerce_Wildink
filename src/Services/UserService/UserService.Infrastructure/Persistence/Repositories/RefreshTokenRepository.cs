using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UserService.Application.Exceptions;
using UserService.Application.Interfaces.Repositories;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Persistence.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly UserDbContext _context;

        public RefreshTokenRepository(UserDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(
            string tokenHash)
        {
            return await _context.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        }

        public async Task<List<RefreshToken>> GetActiveTokensByUserIdAsync(
            Guid userId)
        {
            var now = DateTime.UtcNow;

            return await _context.RefreshTokens
                .Where(t => t.UserId == userId
                    && t.RevokedAt == null
                    && t.ExpiresAt > now)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new RefreshTokenConcurrencyException("Refresh token was already modified");
            }
        }
    }
}