using OrderService.Application.Dtos.Wishlist;
using OrderService.Application.Interfaces.ExternalService;
using OrderService.Application.Interfaces.Repositories.WishlistRepository;
using OrderService.Application.Interfaces.Services.WishlistService;
using OrderService.Domain.Entities.WishlistEntities;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace OrderService.Application.Services.WishlistService
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _repository;
        private readonly IProductServiceClient _product;
        public WishlistService(IWishlistRepository repository, IProductServiceClient product)
        {
            _repository = repository;
            _product = product;
        }

        public async Task<WishlistResponseDto?> GetWishlistAsync(Guid userId)
        {
            var wishlist = await _repository.GetWishlistAsync(userId);

            if (wishlist == null)
                return new WishlistResponseDto();

            var productIds = wishlist.WishlistItems.Select(w => w.ProductId).Distinct().ToList();

            if(productIds.Count == 0)
                return new WishlistResponseDto();
            var products = await _product.GetProductsByIdsAsync(productIds);

            if (products == null)
                return new WishlistResponseDto();
            var result = new WishlistResponseDto
            {
                WishlistId = wishlist.Id,
                Items = new List<WishlistItemResponseDto>()
            };

            foreach(var item in wishlist.WishlistItems)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);

                if (product == null)
                    continue;

                result.Items.Add(new WishlistItemResponseDto
                {
                    ProductId= product.Id,
                    Title = product.Title,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl
                });
            }

            return result;
        }
        public async Task<bool> AddWishlistItemAsync(Guid userId, AddToWishlistDto dto)
        {
            var wishlist = await _repository.GetWishlistAsync(userId);

            var products = await _product.GetProductsByIdsAsync(
                     new List<Guid> { dto.ProductId }
                      );

            if (products.Count == 0)
                throw new Exception("Product not exist");

            if (wishlist == null)
            {
                Wishlist item = new Wishlist
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    WishlistItems = new List<WishlistItem>
                    {
                        new WishlistItem
                        {
                            Id = Guid.NewGuid(),
                            ProductId = dto.ProductId,
                        }
                    }
                };
                await _repository.AddWishlistAsync(item);

                return true;
            }

            var wishlistItem = wishlist.WishlistItems.FirstOrDefault(w => w.ProductId == dto.ProductId);

            if(wishlistItem == null)
            {
                var data = new WishlistItem
                {
                    Id = Guid.NewGuid(),
                    WishlistId = wishlist.Id,
                    ProductId = dto.ProductId
                };
                await _repository.AddWishlistItemAsync(data);

                return true;
            }

            return false;
        }
        public async Task<bool> RemoveWishlistItemAsync(Guid userId, Guid productId)
        {
            return await _repository.RemoveWishlistItemAsync(userId,productId);

        }
    }
}
