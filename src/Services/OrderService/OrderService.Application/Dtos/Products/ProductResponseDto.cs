using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Products
{
        public class ProductResponseDto
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public string ImageUrl { get; set; } = string.Empty;
    }
}
