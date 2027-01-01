using ProductService.Application.Dtos.Product;
using ProductService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
            Task<List<Product>?> GetProductsAsync();
            Task<Product?> GetOneProductAsync(Guid id);
            Task AddProductAsync(Product product);
            Task<Product?> UpdateProductAsync(Guid id ,Product product);
            Task<bool> SoftDeleteProductAsync(Guid id);
            Task<bool> HardDeleteProductAsync(Guid id);

        Task<List<Product>> SearchProductsAsync(string searchTerm);
        Task<List<Product>> FilterProductsByCategoryAsync(int id);
        Task<List<Product>> FilterProductByPriceAsync(decimal price);
        Task<List<Product>> GetProductsByPageAsync(int PageNumber,int PageSize);

        //adminDashboard
        Task<int> GetTotalBooksCountAsync();
        Task<List<Product>> GetLowStockBooksAsync(int threshold);

        //product cart items
        Task<List<Product>> GetProductsByIdsAsync(List<Guid> productIds);
    }
}
