using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Order
{
    public class CreateOrderDto
    {
        public PaymentMehod PaymentMethod { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }
}
