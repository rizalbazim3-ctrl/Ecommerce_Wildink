using OrderService.Application.Dtos.Order;
using OrderService.Domain.Entities.OrderEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Services.OrderService
{
    public interface IOrderService
    {
        Task AddOrderAsync(CreateOrderDto orderDto, Guid userId);

        Task<List<OrderResponseDto>> GetOrdersByUserIdAsync(Guid userId);

        Task<bool> CancelOrderAsync(Guid orderId, Guid userId);
    }
}
