using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Cart
{
    public class CartResponseDto
    {
        public Guid CartId { get; set; }
        public List<CartItemResponseDto> Items { get; set; } = new List<CartItemResponseDto>();
    }
}
