using Microsoft.EntityFrameworkCore;
using OrderService.Application.Interfaces.Repositories.CartRepository;
using OrderService.Domain.Entities.CartEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Repositories.CartRepository
{
    public class CartRepository : ICartRepository
    {
        private readonly OrderDbContext _context;
        public CartRepository(OrderDbContext context)
        {
            _context = context;
        }
        public async Task<Cart?> GetCartAsync(Guid userId)
        {
            var Carts = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return Carts;
        }
        public async Task AddCartAsync(Cart cart)
        {
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCartQuantityAsync(Guid userId, Guid productId , int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            var cartItem = await _context.CartItems
                .Include(c => c.Cart)
                .FirstOrDefaultAsync(
                c => c.Cart.UserId == userId 
                    && c.ProductId == productId );

            if(cartItem != null)
            {
                cartItem.Quantity = quantity;

                await _context.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<bool> RemoveCartItemAsync(Guid userId,Guid productId)
        {
            var cartItem = await _context.CartItems
             .FirstOrDefaultAsync(c =>
                c.Cart.UserId == userId &&
                    c.ProductId == productId);

            if (cartItem == null)
                return false;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return true;
        }

        //add product to cart 
        public async Task AddCartItemAsync(CartItem cartItem)
        {
            _context.CartItems.Add(cartItem);

            await _context.SaveChangesAsync();
        }
    }
}
