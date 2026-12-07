using OrderService.Domain.Entities.CartEntities;
using OrderService.Domain.Entities.WishlistEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Repositories.WishlistRepository
{
    public interface IWishlistRepository
    {
        Task<Wishlist?> GetWishlistAsync(Guid userId);
        Task AddWishlistAsync(Wishlist wishlist);
        Task<bool> RemoveWishlistItemAsync(Guid userId, Guid productId);
        Task AddWishlistItemAsync(WishlistItem WishlistItem);
    }
}
