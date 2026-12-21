using Microsoft.EntityFrameworkCore;
using OrderService.Application.Dtos.Order;
using OrderService.Application.Interfaces.Repositories.OrderRepository;
using OrderService.Domain.Entities.OrderEntities;
using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Repositories.OrderRepository
{
    public class AdminOrderRepository : IAdminOrderRepository
    {
        private readonly OrderDbContext _context;
        public AdminOrderRepository(OrderDbContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .ToListAsync();

            return orders;
        }
        public async Task<Order?> GetOrderByIdAsync(Guid id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            return order;
        }
        public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status)
        {
            var orders = await _context.Orders.Where(o => o.Status == status)
                .Include(o => o.OrderItems)
                .ToListAsync();

            return orders;

        }
        public async Task<bool> UpdateOrderStatusAsync(Guid id, OrderStatus status)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return false;

            order.Status = status;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> GetCompletedOrdersCountAsync()
        {
            return await _context.Orders
                .CountAsync(o => o.Status == OrderStatus.Delivered);
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _context.Orders
                .Where(o => o.Status == OrderStatus.Delivered && o.PaymentStatus == PaymentStatus.Paid)
                .SumAsync(o => o.TotalAmount);
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year)
        {
            var startDate = new DateTime(year, 1, 1);
            var endDate = startDate.AddYears(1);

            return await _context.Orders
                .Where(o => o.Status == OrderStatus.Delivered
                         && o.PaymentStatus == PaymentStatus.Paid
                         && o.OrderDate >= startDate
                         && o.OrderDate < endDate)
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new MonthlyRevenueDto
                {
                    Month = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount)
                }).OrderBy(m => m.Month).ToListAsync();
        }

        public async Task<List<BestSellingBookDto>> GetBestSellingBooksAsync(int limit)
        {
            return await _context.Orders
                .Where(o => o.Status == OrderStatus.Delivered
                         && o.PaymentStatus == PaymentStatus.Paid)
                .SelectMany(o => o.OrderItems)
                .GroupBy(i => i.ProductId)
                .Select(g => new BestSellingBookDto
                {
                    ProductId = g.Key,
                    ProductName = g.Max(i => i.ProductName)!,
                    TotalSold = g.Sum(i => i.Quantity)
                })
                .OrderByDescending(b => b.TotalSold)
                .ThenBy(b => b.ProductId)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<List<Order>> GetRecentOrdersAsync(int limit)
        {
            return await _context.Orders
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .ThenBy(o => o.Id)
                .Take(limit)
                .ToListAsync();
        }
    }
}
