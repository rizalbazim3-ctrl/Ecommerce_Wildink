using OrderService.Application.Dtos.Order;
using OrderService.Domain.Entities.OrderEntities;
using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Services.OrderService
{
    public interface IAdminOrderService
    {
        Task<List<AdminOrderResponseDto>> GetAllOrdersAsync();

        Task<AdminOrderResponseDto?> GetOrderByIdAsync(Guid id);

        Task<List<AdminOrderResponseDto>> GetOrdersByStatusAsync(OrderStatus status);

        Task<bool> UpdateOrderStatusAsync(Guid id, OrderStatus status);

        Task<int> GetCompletedOrdersCountAsync();

        Task<decimal> GetTotalRevenueAsync();

        Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year);

        Task<List<BestSellingBookDto>> GetBestSellingBooksAsync();

        Task<List<RecentOrderDto>> GetRecentOrdersAsync();
    }
}
