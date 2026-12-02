using ProductService.Application.Dtos.Product;
using ProductService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Application.Interfaces.Service
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>?> GetProductsAsync();
        Task<ProductResponseDto?> GetOneProductAsync(Guid id);
        Task AddProductAsync(CreateProductDto product);
        Task<ProductResponseDto?> UpdateProductAsync(Guid id, UpdateProductDto product);
        Task<bool> SoftDeleteProductAsync(Guid id);
        Task<bool> HardDeleteProductAsync(Guid id);
    }
}
