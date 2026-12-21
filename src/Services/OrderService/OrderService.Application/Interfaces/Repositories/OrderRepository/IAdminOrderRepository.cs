using OrderService.Application.Dtos.Order;
using OrderService.Domain.Entities.OrderEntities;
using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Repositories.OrderRepository
{
    public interface IAdminOrderRepository
    {
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(Guid id);
        Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status);
        Task<bool> UpdateOrderStatusAsync(Guid id, OrderStatus status);
        Task<int> GetCompletedOrdersCountAsync();
        Task<decimal> GetTotalRevenueAsync();
        Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year);
        Task<List<BestSellingBookDto>> GetBestSellingBooksAsync(int limit);
        Task<List<Order>> GetRecentOrdersAsync(int limit);
    }
}
