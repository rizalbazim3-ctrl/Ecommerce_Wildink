using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;
using UserService.Application.Dtos.Auth;
using UserService.Application.Interfaces.Repositories;
using UserService.Application.Interfaces.Services;
using UserService.Domain.Entities;
using Microsoft.Extensions;
using Microsoft.AspNetCore.Identity;
using UserService.Application.Exceptions;

namespace UserService.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _jwtToken;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtToken,
            IRefreshTokenGenerator refreshTokenGenerator, IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _jwtToken = jwtToken;
            _refreshTokenGenerator = refreshTokenGenerator;
            _refreshTokenRepository = refreshTokenRepository;
        }

        //authResponseDto creating
        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user, RefreshToken? oldToken = null)
        {
            var (accessToken, accessTokenExpiresAt) =_jwtToken.GenerateToken(user);

            var refreshToken = _refreshTokenGenerator.GenerateToken();

            var now = DateTime.UtcNow;

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = _refreshTokenGenerator.HashToken(refreshToken),
                CreatedAt = now,
                ExpiresAt = now.AddDays(7)
            };

            if (oldToken != null)
            {
                oldToken.RevokedAt = now;
                oldToken.ReplacedByTokenId = refreshTokenEntity.Id;
            }

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            await _refreshTokenRepository.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = accessTokenExpiresAt,
                RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt,
                Role = user.Role
            };
        }

        //loginauthenticationg
        private async Task<AuthResponseDto> AuthenticateAsync(LoginDto dto, string? requiredRole = null)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(dto.Email);

            if (existingUser == null)
                throw new UnauthorizedAccessException("Invalid credentials");

            if (!existingUser.Status)
                throw new UnauthorizedAccessException("Invalid credentials");

            var hashPassword = new PasswordHasher<User>();

            var result = hashPassword.VerifyHashedPassword(
                existingUser,
                existingUser.PasswordHash,
                dto.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Invalid credentials");

            if (requiredRole != null && existingUser.Role != requiredRole)
                throw new UnauthorizedAccessException("Invalid credentials");

            return await GenerateAuthResponseAsync(existingUser);
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existingUser =await _userRepository.GetUserByEmailAsync(dto.Email);

            if(existingUser != null)
            {
                throw new Exception( "Email already exists" );
            }
            User user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                CreatedAt = DateTime.UtcNow
            };

            var hashPassword = new PasswordHasher<User>();
            user.PasswordHash = hashPassword.HashPassword(user, dto.Password);

            await _userRepository.StoreUserAsync(user);

        }
        public Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            return AuthenticateAsync(dto,"User");

        }

        public Task<AuthResponseDto> AdminLoginAsync(LoginDto dto)
        {
            return AuthenticateAsync(dto,"Admin");
        }

        //protecting refreshtoken from attackers
        private async Task RevokeAllUserTokensAsync(Guid userId)
        {
            var activeTokens = await _refreshTokenRepository
                .GetActiveTokensByUserIdAsync(userId);

            var now = DateTime.UtcNow;

            foreach (var token in activeTokens)
            {
                token.RevokedAt = now;
            }

            await _refreshTokenRepository.SaveChangesAsync();
        }

        //refreshToken refreshing 
        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var tokenHash = _refreshTokenGenerator
                .HashToken(dto.RefreshToken);

            var existingToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash);

            if (existingToken == null)
                throw new UnauthorizedAccessException("Invalid refresh token");

            if (existingToken.IsRevoked)
            {
                if (existingToken.ReplacedByTokenId != null)
                {
                    await RevokeAllUserTokensAsync(existingToken.UserId);
                }

                throw new UnauthorizedAccessException("Invalid refresh token");
            }

            if (existingToken.IsExpired)
                throw new UnauthorizedAccessException("Refresh token expired");

            if (!existingToken.User.Status)
                throw new UnauthorizedAccessException("Account is blocked");

            try
            {
                return await GenerateAuthResponseAsync(
                    existingToken.User, existingToken);
            }
            catch (RefreshTokenConcurrencyException)
            {
                throw new UnauthorizedAccessException(
                    "Refresh token is no longer valid");
            }
        }

        public async Task<bool> LogoutAsync(RefreshTokenRequestDto dto)
        {
            var tokenHash = _refreshTokenGenerator
       .HashToken(dto.RefreshToken);

            var existingToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash);

            if (existingToken == null)
                return false;

            if (!existingToken.IsActive)
                return false;

            existingToken.RevokedAt = DateTime.UtcNow;

            try
            {
                await _refreshTokenRepository.SaveChangesAsync();

                return true;
            }
            catch (RefreshTokenConcurrencyException)
            {
                return false;
            }

        }
    }
}
