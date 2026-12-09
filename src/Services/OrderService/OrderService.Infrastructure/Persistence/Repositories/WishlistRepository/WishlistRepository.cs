using Microsoft.EntityFrameworkCore;
using OrderService.Application.Interfaces.Repositories.WishlistRepository;
using OrderService.Domain.Entities.WishlistEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Repositories.WishlistRepository
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly OrderDbContext _context;
        public WishlistRepository(OrderDbContext context)
        {
            _context = context;
        }
        public async Task<Wishlist?> GetWishlistAsync(Guid userId)
        {
            var wishlists = await _context.Wishlists
                .Include(w => w.WishlistItems)
                .FirstOrDefaultAsync(w =>w.UserId == userId);

            return wishlists;
        }
        public async Task AddWishlistAsync(Wishlist wishlist)
        {
            _context.Wishlists.Add(wishlist);

            await _context.SaveChangesAsync();
        }
        public async Task<bool> RemoveWishlistItemAsync(Guid userId, Guid productId)
        {
            var wishlist = await _context.WishlistItems.FirstOrDefaultAsync(w => w.Wishlist.UserId == userId && w.ProductId == productId);

            if (wishlist == null)
                return false;

            _context.WishlistItems.Remove(wishlist);

            await _context.SaveChangesAsync();

            return true;


        }
        public async Task AddWishlistItemAsync(WishlistItem WishlistItem)
        {               
            _context.WishlistItems.Add(WishlistItem);

            await _context.SaveChangesAsync();
        }
    }
}
