using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Order
{
    public class CreateOrderItemDto
    {
            public Guid ProductId { get; set; }
            public int Quantity { get; set; }
    }
}
