    using System;
    using System.Collections.Generic;
    using System.Text;

    namespace OrderService.Domain.Entities
    {
        public class Cart
        {
            public Guid Id { get; set; }
            public Guid UserId { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        }
    }
