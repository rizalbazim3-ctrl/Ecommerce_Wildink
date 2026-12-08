using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Domain.Entities.OrderEntities
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice{ get; set; }
        public int Quantity{ get; set; }
        public decimal SubTotal { get; set; }

        public Order Order { get; set; } = null!;
    }
}
