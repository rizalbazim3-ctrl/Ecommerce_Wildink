using OrderService.Domain.Entities.OrderEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Repositories.OrderRepository
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(Order order);
        Task<List<Order>> GetOrdersByUserIdAsync(Guid userId);
        Task<bool> CancelOrderAsync(Guid orderId, Guid userId);
    }
}
