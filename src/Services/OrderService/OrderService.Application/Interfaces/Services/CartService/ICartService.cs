using OrderService.Application.Dtos.Cart;
using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Services.CartService
{
    public interface ICartService
    {
        Task<CartResponseDto?> GetCartAsync(Guid userId);
        //Task AddCartAsync(Guid userId, AddToCartDto cart);
        Task<bool> UpdateCartQuantityAsync(
        Guid userId, UpdateCartQuantityDto updateCart);
        Task<bool> RemoveCartItemAsync(Guid userId, Guid productId);

        Task<bool> AddCartItemAsync(AddToCartDto cart, Guid userId);

    }
}
