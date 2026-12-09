using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Domain.Entities.WishlistEntities
{
    public class WishlistItem
    {
        public Guid Id { get; set; }
        public Guid WishlistId { get; set; }
        public Guid ProductId { get; set; }

        public Wishlist Wishlist { get; set; } = null!;
    }
}
