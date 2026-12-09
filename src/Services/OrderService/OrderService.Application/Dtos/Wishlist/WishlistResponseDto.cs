using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Wishlist
{
    public class WishlistResponseDto
    {
        public Guid WishlistId { get; set; }

        public List<WishlistItemResponseDto> Items { get; set; } = new List<WishlistItemResponseDto>();
    }
}
