using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Order
{
    public class AdminOrderResponseDto : OrderResponseDto
    {
            public Guid UserId { get; set; }
    }
}
