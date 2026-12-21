using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dtos.Wishlist;
using OrderService.Application.Interfaces.Services.WishlistService;
using System.Security.Claims;

namespace OrderService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _service;
        public WishlistController(IWishlistService service)
        {
            _service = service;
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var products = await _service.GetWishlistAsync(Guid.Parse(userId));

            return Ok(products);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> AddWishlistItem(AddToWishlistDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var wishlist = await _service.AddWishlistItemAsync(Guid.Parse(userId), dto);

            if (wishlist)
            {
                return Ok("Successfully added");
            }

            return NotFound();
        }

        [Authorize(Roles = "User")]
        [HttpDelete]
        public async Task<IActionResult> RemoveWishlist(Guid productId)
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var result = await _service.RemoveWishlistItemAsync(Guid.Parse(userId), productId);

            if (result)
                return Ok("Successfully Deleted");

            return NotFound("Wishlist item not found");
        }
    }
}
