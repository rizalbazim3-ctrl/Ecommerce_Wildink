using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Net;
using System.Numerics;
using System.Text;
using System.Xml;

namespace OrderService.Domain.Entities.OrderEntities
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime OrderDate  { get; set; }
        public decimal TotalAmount  { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentMehod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string ShippingAddress { get; set; } = string.Empty;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
