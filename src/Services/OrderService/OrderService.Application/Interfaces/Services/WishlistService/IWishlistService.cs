using OrderService.Application.Dtos.Wishlist;
using OrderService.Domain.Entities.WishlistEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Services.WishlistService
{
    public interface IWishlistService
    {
        Task<WishlistResponseDto?> GetWishlistAsync(Guid userId);
        Task<bool> RemoveWishlistItemAsync(Guid userId, Guid productId);
        Task<bool> AddWishlistItemAsync(Guid userId, AddToWishlistDto dto);
    }
}
