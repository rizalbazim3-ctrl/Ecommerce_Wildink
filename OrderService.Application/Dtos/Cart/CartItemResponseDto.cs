using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Cart
{
    public class CartItemResponseDto
    {
        public Guid ProductId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
