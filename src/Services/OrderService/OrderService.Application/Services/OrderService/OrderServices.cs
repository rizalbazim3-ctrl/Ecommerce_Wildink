using OrderService.Application.Dtos.Order;
using OrderService.Application.Interfaces.ExternalService;
using OrderService.Application.Interfaces.Repositories.OrderRepository;
using OrderService.Application.Interfaces.Services.OrderService;
using OrderService.Domain.Entities.OrderEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Services.OrderServices
{
    public class OrderServices : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IProductServiceClient _product;
        public OrderServices(IOrderRepository repository, IProductServiceClient product)
        {
            _repository = repository;
            _product = product;
        }
        public async Task AddOrderAsync(CreateOrderDto orderDto, Guid userId)
        {
            // 1. Validate the request
            if (orderDto.Items == null || !orderDto.Items.Any())
                throw new Exception("Order must contain at least one product.");

            if (orderDto.Items.Any(i => i.ProductId == Guid.Empty || i.Quantity <= 0))
                throw new Exception("Invalid product ID or quantity.");

            // 2. Get selected product IDs
            var productIds = orderDto.Items
                .Select(i => i.ProductId)
                .Distinct()
                .ToList();

            // 3. Fetch product details from ProductService
            var products = await _product.GetProductsByIdsAsync(productIds);

            if (products == null || products.Count != productIds.Count)
                throw new Exception("One or more products do not exist.");

            // 4. Create OrderItems
            var orderItems = new List<OrderItem>();

            foreach (var item in orderDto.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);

                if (product == null)
                    throw new Exception($"Product {item.ProductId} not found.");

                var subTotal = product.Price * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    ProductName = product.Title,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity,
                    SubTotal = subTotal
                });
            }

            // 5. Calculate total amount
            var totalAmount = orderItems.Sum(i => i.SubTotal);

            // 6. Create Order
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                PaymentMethod = orderDto.PaymentMethod,
                ShippingAddress = orderDto.ShippingAddress,
                OrderItems = orderItems
            };

            // 7. Save Order
            await _repository.AddOrderAsync(order);
        }

        public async Task<List<OrderResponseDto>> GetOrdersByUserIdAsync(Guid userId)
        {
            var orders = await _repository.GetOrdersByUserIdAsync(userId);

            var orderResponse = orders.Select(o => new OrderResponseDto
            {
                OrderId = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                PaymentMethod = o.PaymentMethod,
                PaymentStatus = o.PaymentStatus,
                ShippingAddress = o.ShippingAddress,

                Items = o.OrderItems.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    SubTotal = i.SubTotal

                }).ToList()

            }).ToList();

            return orderResponse;
        }

        public async Task<bool> CancelOrderAsync(Guid orderId, Guid userId)
        {
            return await _repository.CancelOrderAsync(orderId, userId);
        }
    }
}
