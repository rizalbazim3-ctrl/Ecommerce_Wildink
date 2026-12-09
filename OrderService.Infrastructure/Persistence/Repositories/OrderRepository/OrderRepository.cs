using Microsoft.EntityFrameworkCore;
using OrderService.Application.Interfaces.Repositories.OrderRepository;
using OrderService.Domain.Entities.OrderEntities;
using OrderService.Domain.Enums.OrderEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Repositories.OrderRepository
{
    public class OrderRepository : IOrderRepository
    {

        private readonly OrderDbContext _context;
        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }
        public async Task AddOrderAsync(Order order)
        {
             _context.Orders.Add(order);

            await _context.SaveChangesAsync();
        }
        public async Task<List<Order>> GetOrdersByUserIdAsync(Guid userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId)
                .ToListAsync();

            return order;
        }
        public async Task<bool> CancelOrderAsync(Guid orderId, Guid userId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.UserId == userId && o.Id == orderId);

            if (order == null)
                return false;

            if(order.Status != OrderStatus.Pending &&
                order.Status != OrderStatus.Confirmed)
                return false;

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
