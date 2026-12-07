using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Cart
{
    public class UpdateCartQuantityDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
