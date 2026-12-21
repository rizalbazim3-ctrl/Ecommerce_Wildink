using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Order
{
    public class RecentOrderDto
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
    }
}
