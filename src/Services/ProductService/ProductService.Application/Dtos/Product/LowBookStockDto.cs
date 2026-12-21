using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Application.Dtos.Product
{
    public class LowBookStockDto
    {
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Stock { get; set; }
    }
}
