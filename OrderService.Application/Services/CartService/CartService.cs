using OrderService.Application.Dtos.Cart;
using OrderService.Application.Interfaces.ExternalService;
using OrderService.Application.Interfaces.Repositories.CartRepository;
using OrderService.Application.Interfaces.Services.CartService;
using OrderService.Domain.Entities.CartEntities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace OrderService.Application.Services.CartService
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;
        private readonly IProductServiceClient _productServiceClient;
        public CartService(ICartRepository repository,IProductServiceClient productServiceClient)
        {
            _repository = repository;
            _productServiceClient = productServiceClient;
        }

        //listing cart items
        public async Task<CartResponseDto?> GetCartAsync(Guid userId)
        {
            var cart = await _repository.GetCartAsync(userId);

            if (cart == null)
                return null;

            var productIds = cart.CartItems.Select(c => c.ProductId)
                .Distinct()
                .ToList();

            var products = await _productServiceClient.GetProductsByIdsAsync(productIds);

            var result = new CartResponseDto {
                CartId = cart.Id,
                Items = new List<CartItemResponseDto>()
                };

            foreach(var CartItem in cart.CartItems)
            {
                var product = products.FirstOrDefault(p => p.Id == CartItem.ProductId);

                if (product == null)
                    continue;
                
                result.Items.Add(
                    new CartItemResponseDto
                    {
                        ProductId = product.Id,
                        Title = product.Title,
                        Price = product.Price,
                        ImageUrl = product.ImageUrl,
                        Quantity = CartItem.Quantity
                    });
            }
            return result;
        }

        //updating cart quantity
        public async Task<bool> UpdateCartQuantityAsync(Guid userId, UpdateCartQuantityDto updateCart)
        {
            if (updateCart.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var cartItem = await _repository.UpdateCartQuantityAsync(userId,updateCart.ProductId,updateCart.Quantity);

            return cartItem;
        }

        //deleting product from cart 
        public async Task<bool> RemoveCartItemAsync(Guid userId, Guid productId)
        {
            var cartItem = await _repository.RemoveCartItemAsync(userId,productId);

            return cartItem;
        }

        //Adding new product to cart 
        public async Task<bool> AddCartItemAsync(AddToCartDto cart ,Guid userId)
        {
            if (cart.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var existingCart = await _repository.GetCartAsync(userId);

            if (existingCart == null)
            {
                var newCart = new Cart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem> {
                    new CartItem
                     {
                         ProductId = cart.ProductId,
                         Quantity = cart.Quantity
                     }}
                };
                await _repository.AddCartAsync(newCart);

                return true;
            }

            var existingCartItem = existingCart.CartItems
                .FirstOrDefault(c => c.ProductId == cart.ProductId);

            if(existingCartItem != null)
            {
                //var newQuantity = existingCartItem.Quantity + cart.Quantity;
                //await _repository.UpdateCartQuantityAsync(userId, cart.ProductId, newQuantity);

                return false;
            }

            var cartItem = new CartItem
            {
                CartId = existingCart.Id,
                ProductId = cart.ProductId,
                Quantity = cart.Quantity
            };

            await _repository.AddCartItemAsync(cartItem);

            return true;
        }
    }
}
