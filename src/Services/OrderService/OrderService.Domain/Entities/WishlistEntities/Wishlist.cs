using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Domain.Entities.WishlistEntities

{
    public class Wishlist
    {

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }


        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}
