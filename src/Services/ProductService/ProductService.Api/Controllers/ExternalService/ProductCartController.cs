using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Interfaces.Service;

namespace ProductService.Api.Controllers.ExternalService
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductCartController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductCartController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("by-ids")]
        public async Task<IActionResult> GetProductsIds([FromQuery] List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
                return BadRequest("At least one product ID is required."); 

            var products = await _productService.GetProductsByIdsAsync(ids);

            return Ok(products);
        }
    }
}
