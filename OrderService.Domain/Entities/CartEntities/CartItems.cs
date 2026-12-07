using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Domain.Entities.CartEntities
{
    public class CartItem
    {
        public int Id { get; set; }
        public Guid CartId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }

        public Cart Cart { get; set; } = null!;
    }
}
