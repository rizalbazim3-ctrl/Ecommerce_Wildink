using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dtos.Order;
using OrderService.Application.Interfaces.Services.OrderService;
using OrderService.Domain.Enums.OrderEnum;

namespace OrderService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminOrderService _service;
        public AdminController (IAdminOrderService service)
        {
            _service = service;
        }

        [HttpGet("order")]
        public async Task<IActionResult> GetAllOrdersAsync()
        {
            var orders = await _service.GetAllOrdersAsync();

            return Ok(orders);
        }

        [HttpGet("order/{id:guid}")]
        public async Task<IActionResult> GetOrderByIdAsync(Guid id)
        {
            var order = await _service.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound("Order Is Not Exists");

            return Ok(order);

        }

        [HttpGet("order/status")]
        public async Task<IActionResult> GetOrdersByStatusAsync([FromQuery] OrderStatus status)
        {
            if (!Enum.IsDefined(status))
                return BadRequest("Invalid order status");

            var orders = await _service.GetOrdersByStatusAsync(status);

            return Ok(orders);
        }
            
        [HttpPatch("orders/{id:guid}/status")]
        public async Task<IActionResult> UpdateOrderStatusAsync(Guid id, [FromQuery] OrderStatus status)
        {
            if (!Enum.IsDefined(status))
                return BadRequest("Invalid order status");

            var result = await _service.UpdateOrderStatusAsync(id, status);

            if (!result)
                return BadRequest("Something is wrong");

            return Ok("Successfully Updated");
        }

        [HttpGet("orders/completed/count")]
        public async Task<IActionResult> GetCompletedOrdersCountAsync()
        {
            var count = await _service.GetCompletedOrdersCountAsync();

            return Ok(new
            {
                CompletedOrders = count
            });
        }

        [HttpGet("orders/revenue")]
        public async Task<IActionResult> GetTotalRevenueAsync()
        {
            var revenue = await _service.GetTotalRevenueAsync();

            return Ok(new
            {
                TotalRevenue = revenue
            });
        }

        [HttpGet("orders/monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenueAsync(
        [FromQuery] int? year)
        {
            int selectedYear = year ?? DateTime.UtcNow.Year;

            if (selectedYear < 1 || selectedYear > 9998)
                return BadRequest("Invalid year");

            var revenue = await _service
                .GetMonthlyRevenueAsync(selectedYear);

            return Ok(revenue);
        }

        [HttpGet("orders/best-selling")]
        public async Task<IActionResult> GetBestSellingBooksAsync()
        {
            var books = await _service.GetBestSellingBooksAsync();

            return Ok(books);
        }

        [HttpGet("orders/recent")]
        public async Task<IActionResult> GetRecentOrdersAsync()
        {
            var orders = await _service.GetRecentOrdersAsync();

            return Ok(orders);
        }
    }
}
