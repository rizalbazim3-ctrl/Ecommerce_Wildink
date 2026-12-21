using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dtos.Order;
using OrderService.Application.Interfaces.Services.OrderService;
using System.Security.Claims;

namespace OrderService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            var orders = await _service.GetOrdersByUserIdAsync(Guid.Parse(userId));

            return Ok(orders);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> AddOrder([FromBody]CreateOrderDto dto )
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            try
            {
                await _service.AddOrderAsync(dto, Guid.Parse(userId));

                return Ok("Added Successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "User")]
        [HttpPost("{orderId:guid}/cancel")]
        public async Task<IActionResult> CancelOrder(Guid orderId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            var result = await _service.CancelOrderAsync(orderId, Guid.Parse(userId));

            if (result)
                return Ok("Cancelled");

            return BadRequest();

        }
    }
}
