using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dtos.Cart;
using OrderService.Application.Interfaces.Repositories.CartRepository;
using OrderService.Application.Interfaces.Services.CartService;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace OrderService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> GetCartItems() {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var cart = await _cartService.GetCartAsync(Guid.Parse(userId));

            return Ok(cart);
        }

        [Authorize(Roles = "User")]
        [HttpPost("items")]
        public async Task<IActionResult> AddCartItem(AddToCartDto cart)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(userId == null)
            {
                return Unauthorized();
            }
            var result = await _cartService.AddCartItemAsync(cart , Guid.Parse(userId));

            if (!result)
            {
                return BadRequest("Already Added");
            }

            return Ok("Successfully added");
        }

        [Authorize(Roles = "User")]
        [HttpPut("items")]
        public async Task<IActionResult> UpdateCartQuantity(UpdateCartQuantityDto cart)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(userId == null)
            {
                return Unauthorized();
            }
            var result = await _cartService.UpdateCartQuantityAsync(Guid.Parse(userId), cart);

            if (!result)
                return NotFound("Cart item not found.");

            return Ok("Cart quantity updated successfully.");
        }

        [Authorize(Roles ="User")]
        [HttpDelete("items/{productId:guid}")]
        public async Task<IActionResult> RemoveCartItem(Guid productId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

           var result = await _cartService.RemoveCartItemAsync(Guid.Parse(userId),productId);

            if (!result)
                return NotFound();

            return Ok("Removed Successfully");
        }
    }
}
