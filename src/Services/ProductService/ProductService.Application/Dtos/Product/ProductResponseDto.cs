using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Application.Dtos.Product
{
    public class ProductResponseDto
    {
            public Guid Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Author { get; set; } = string.Empty;

            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;

            public decimal Price { get; set; }
            public decimal Rating { get; set; }
            public int Stock { get; set; }
            public int Pages { get; set; }

            public string Description { get; set; } = string.Empty;
            public string ImageUrl { get; set; } = string.Empty;

            public bool IsBestSeller { get; set; }

            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
    }
}