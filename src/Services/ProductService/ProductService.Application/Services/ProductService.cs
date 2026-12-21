using AutoMapper;
using ProductService.Application.Dtos.Product;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Service;
using ProductService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace ProductService.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;
        public ProductService(IProductRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductResponseDto>?> GetProductsAsync()
        {
            var products = await _repository.GetProductsAsync();

            var productDtos = _mapper.Map<List<ProductResponseDto>>(products);

            return productDtos;
        }

        public async Task<ProductResponseDto?> GetOneProductAsync(Guid id)
        {
            var product = await _repository.GetOneProductAsync(id);

            if (product == null)
                return null;

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task AddProductAsync(CreateProductDto product)
        {
            if (string.IsNullOrWhiteSpace(product.Title))
            {
                throw new ArgumentException("Product title is required");
            }

            if(product.Stock < 0)
            {
                throw new ArgumentException("Stock cannot be negative");
            }

            if(product.Price <= 0)
            {
                throw new ArgumentException("Product Price should be greater than zero");
            }

            var result = _mapper.Map<Product>(product);

            result.Id = Guid.NewGuid();
            result.IsDeleted = false;
            result.CreatedAt = DateTime.UtcNow;
            result.UpdatedAt = null; // If your entity allows null

            await _repository.AddProductAsync(result);
        }

        public async Task<ProductResponseDto?> UpdateProductAsync(Guid id, UpdateProductDto product)
        {
            var item = await _repository.GetOneProductAsync(id);

            if (item == null)
                return null;

            if (string.IsNullOrWhiteSpace(product.Title))
            {
                throw new ArgumentException("Product title is required");
            }

            if (product.Stock < 0)
            {
                throw new ArgumentException("Stock cannot be negative");
            }

            if (product.Price <= 0)
            {
                throw new ArgumentException("Product Price should be greater than zero");
            }

            _mapper.Map(product,item);
            
            item.UpdatedAt = DateTime.UtcNow;

            var update = await _repository.UpdateProductAsync(id, item);

            if (update == null)
                return null;

            return _mapper.Map<ProductResponseDto>(update);

        }

        public async Task<bool> SoftDeleteProductAsync(Guid id)
        {
            var product = await _repository.GetOneProductAsync(id);

            if(product == null)
            {
                throw new KeyNotFoundException("Product Not Found");
            }

            if (product.IsDeleted)
            {
                throw new InvalidOperationException("The Product Already Soft Deleted");
            }

            return await _repository.SoftDeleteProductAsync(id);
        }

        public async Task<bool> HardDeleteProductAsync(Guid id)
        {
            var product = await _repository.GetOneProductAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException("Product Not Found");
            }

            return await _repository.HardDeleteProductAsync(id);
        }

        public async Task<List<ProductResponseDto>> SearchProductsAsync(string searchTerm)
        {
            var products = await _repository.SearchProductsAsync(searchTerm);

            var productDtos = _mapper.Map<List<ProductResponseDto>>(products);

            return productDtos;
        }

        public async Task<List<ProductResponseDto>> FilterProductsByCategoryAsync(int id)
        {
            var products = await _repository.FilterProductsByCategoryAsync(id);

            return _mapper.Map<List<ProductResponseDto>>(products);
        }

        public async Task<List<ProductResponseDto>> FilterProductByPriceAsync(decimal price)
        {
            var products = await _repository.FilterProductByPriceAsync(price);

            return _mapper.Map<List<ProductResponseDto>>(products);
        }

        public async Task<List<ProductResponseDto>> GetProductsByPageAsync(int PageNumber,int PageSize)
        {
            if (PageNumber <= 0 || PageSize <= 0)
                throw new ArgumentException("Invalid pagination parameters");

            var products = await _repository.GetProductsByPageAsync(PageNumber, PageSize);

            return _mapper.Map<List<ProductResponseDto>>(products);
        }

        //admindashboard
        public async Task<int> GetTotalBooksCountAsync()
        {
            return await _repository.GetTotalBooksCountAsync();
        }

        public async Task<List<LowBookStockDto>> GetLowStockBooksAsync()
        {
            const int threshold = 5;

            var products = await _repository.GetLowStockBooksAsync(threshold);

            return _mapper.Map<List<LowBookStockDto>>(products);
        }

        //cart product
        public async Task<List<ProductResponseDto>> GetProductsByIdsAsync(List<Guid> productIds)
        {
            if(productIds == null || productIds.Count == 0)
            {
                throw new ArgumentException("product Ids are required");
            }

            var products = await _repository.GetProductsByIdsAsync(productIds);

            return _mapper.Map<List<ProductResponseDto>>(products);
        }
    }
}
