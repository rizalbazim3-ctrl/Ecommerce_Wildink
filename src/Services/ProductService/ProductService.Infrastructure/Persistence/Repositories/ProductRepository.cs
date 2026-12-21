using Azure;
using Microsoft.EntityFrameworkCore;
using ProductService.Application.Dtos.Product;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Domain.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProductService.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context)
        {
            _context = context;
        }
        // Get active products
        public async Task<List<Product>?> GetProductsAsync()
        {
            var products = await _context.Products
                .Where(p => !p.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
    
            return products;
        }
        public async Task<Product?> GetOneProductAsync(Guid id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }
        public async Task AddProductAsync(Product product)
        {
            try
            {
                _context.Products.Add(product);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }
        public async Task<Product?> UpdateProductAsync(Guid id, Product product)
        {
            var item = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if(item != null)
            {
                item.Title = product.Title;
                item.Author = product.Author;
                item.CategoryId = product.CategoryId;
                item.Price = product.Price;
                item.Rating = product.Rating;
                item.Stock = product.Stock;
                item.Pages = product.Pages;
                item.ImageUrl = product.ImageUrl;

                await _context.SaveChangesAsync();

                return item;
            }
            return item;
        }
   

        public async Task<bool> SoftDeleteProductAsync(Guid id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            
            if(product == null)
            {
                return false;
            }

            if (product.IsDeleted == true)
                product.IsDeleted = false;

            if (product.IsDeleted == false)
                product.IsDeleted = true;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> HardDeleteProductAsync(Guid id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if(product != null)
            {
                 _context.Products.Remove(product);

                await _context.SaveChangesAsync();
                return true;
            }

           

            return false;
        }

        //Search method
        public async Task<List<Product>> SearchProductsAsync(string searchTerm)
        {
            var products = await _context.Products.Where(p => p.Title.Contains(searchTerm) && !p.IsDeleted).ToListAsync();

            return products;
        }

        //filteringByCategory
        public async Task<List<Product>> FilterProductsByCategoryAsync(int id)
        {
            var products = await _context.Products.Where(p => p.CategoryId == id && !p.IsDeleted).ToListAsync();

            return products; 
        }

        //SortByPrice
        public async Task<List<Product>> FilterProductByPriceAsync(decimal price)
        {
            var products = await _context.Products.Where(p => p.Price <= price && !p.IsDeleted).ToListAsync();

            return products;
        }

        //pagination
        public async Task<List<Product>> GetProductsByPageAsync(int PageNumber,int PageSize)
        {
            var products = await _context.Products.Where(p => !p.IsDeleted)
                .OrderBy(p => p.Title).Skip((PageNumber - 1) * PageSize)
                .Take(PageSize).ToListAsync();

            return products;
        }

        //cart product
        public async Task<List<Product>> GetProductsByIdsAsync(List<Guid> productIds)
        {
            var products = await _context.Products.Where(p => productIds.Contains(p.Id)
            && !p.IsDeleted).ToListAsync();

            return products;
        }

        //admindashboard
        public async Task<int> GetTotalBooksCountAsync()
        {
            return await _context.Products
                .CountAsync(p => !p.IsDeleted);
        }

        public async Task<List<Product>> GetLowStockBooksAsync(int threshold)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.Stock <= threshold)
                .OrderBy(p => p.Stock)
                .ToListAsync();
        }

    }
}
