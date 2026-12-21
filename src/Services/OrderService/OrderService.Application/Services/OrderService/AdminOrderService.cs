using AutoMapper;
using OrderService.Application.Dtos.Order;
using OrderService.Application.Interfaces.Repositories.OrderRepository;
using OrderService.Application.Interfaces.Services.OrderService;
using OrderService.Application.Mapping;
using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Services.OrderService
{
    public class AdminOrderService : IAdminOrderService
    {
        private readonly IAdminOrderRepository _repository;
        private readonly IMapper _mapping;
        private readonly IUserServiceClient _userServiceClient;
        public AdminOrderService(IAdminOrderRepository repository,IMapper mapping, IUserServiceClient userServiceClient)
        {
            _repository = repository;
            _mapping = mapping;
            _userServiceClient = userServiceClient;
        }


        public async Task<List<AdminOrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _repository.GetAllOrdersAsync();

            if (orders == null)
                return new List<AdminOrderResponseDto>();

            var result = _mapping.Map<List<AdminOrderResponseDto>>(orders);

            return result;
        }
        public async Task<AdminOrderResponseDto?> GetOrderByIdAsync(Guid id)
        {
            var order = await _repository.GetOrderByIdAsync(id);

            if (order == null)
                return null;

            return _mapping.Map<AdminOrderResponseDto>(order);
        }
        public async Task<List<AdminOrderResponseDto>> GetOrdersByStatusAsync(OrderStatus status)
        {
            var orders = await _repository.GetOrdersByStatusAsync(status);

            if (orders == null)
                return new List<AdminOrderResponseDto>();

            return _mapping.Map<List<AdminOrderResponseDto>>(orders);

        }
        public async Task<bool> UpdateOrderStatusAsync(Guid id, OrderStatus status)
        {
            var order = await _repository.GetOrderByIdAsync(id);

            if (order == null)
                return false;

            return await _repository.UpdateOrderStatusAsync(id, status);
        }

        public async Task<int> GetCompletedOrdersCountAsync()
        {
            return await _repository.GetCompletedOrdersCountAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _repository.GetTotalRevenueAsync();
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year)
        {
            var revenue = await _repository.GetMonthlyRevenueAsync(year);

            return Enumerable.Range(1, 12)
                .Select(month => new MonthlyRevenueDto
                {
                    Month = month,
                    Revenue = revenue
                        .FirstOrDefault(r => r.Month == month)?.Revenue ?? 0
                })
                .ToList();
        }

        public async Task<List<BestSellingBookDto>> GetBestSellingBooksAsync()
        {
            const int limit = 5;

            return await _repository.GetBestSellingBooksAsync(limit);
        }

        public async Task<List<RecentOrderDto>> GetRecentOrdersAsync()
        {
            const int limit = 5;

            var orders = await _repository.GetRecentOrdersAsync(limit);

            var recentOrders =  _mapping.Map<List<RecentOrderDto>>(orders);

            if (recentOrders.Count == 0)
                return recentOrders;

            var userIds = recentOrders
                .Select(o => o.UserId)
                .Distinct()
                .ToList();

            var users = await _userServiceClient
                .GetUsersByIdsAsync(userIds);

            var userDictionary = users.ToDictionary(u => u.UserId);

            foreach (var order in recentOrders)
            {
                if (userDictionary.TryGetValue(order.UserId, out var user))
                {
                    order.UserName = user.Name;
                    order.Email = user.Email;
                }
            }

            return recentOrders;
        }
    }
}
