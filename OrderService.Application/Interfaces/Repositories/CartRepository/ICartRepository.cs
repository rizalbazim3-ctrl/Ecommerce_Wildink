using OrderService.Domain.Entities.CartEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Repositories.CartRepository
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(Guid userId);
        Task AddCartAsync(Cart cart);
        Task<bool> UpdateCartQuantityAsync(Guid userId, Guid productId,int quantity);
        Task<bool> RemoveCartItemAsync(Guid userId, Guid productId);
        Task AddCartItemAsync(CartItem cartItem);

    }
}
