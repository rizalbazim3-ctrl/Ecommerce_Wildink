using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Order
{
    public class OrderResponseDto
    {
        public Guid OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentMehod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;

        public List<OrderItemResponseDto> Items { get; set; } = new();
    }
}
