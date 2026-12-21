using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dtos.Product;
using ProductService.Application.Interfaces.Service;

namespace ProductService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProductsAsync();

            return Ok(products);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProduct(Guid id)
        {
            var product = await _productService.GetOneProductAsync(id);

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreatedAtAction(CreateProductDto product)
        {
           await _productService.AddProductAsync(product);

            return Ok("Product successfully added");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdatingProduct(Guid id,UpdateProductDto product)
        {
            var UpdatedProduct = await _productService.UpdateProductAsync(id, product);

            if(UpdatedProduct == null)
            {
                return NotFound(new Exception("Something is wrong"));
            }

            return Ok(UpdatedProduct);

        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}/soft")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            try
            {
                await _productService.SoftDeleteProductAsync(id);

                return Ok("successfully deleted as a soft");
            }catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}/hard")]
        public async Task<IActionResult> HardDelete(Guid id)
        {
            try
            {
                await _productService.HardDeleteProductAsync(id);

                return Ok("successfully deleted");
            }catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string searchTerm)
        {
                var products = await _productService.SearchProductsAsync(searchTerm);

                return Ok(products);
        }

        [HttpGet("Category")]
        public async Task<IActionResult> GetCategoryProducts([FromQuery] int id)
        {
            var products = await _productService.FilterProductsByCategoryAsync(id);

            return Ok(products);
        }

        [HttpGet("sort")]
        public async Task<IActionResult> GetFilteredProducts([FromQuery] decimal price)
        {
            var products = await  _productService.FilterProductByPriceAsync(price);

            return Ok(products);
        }
        [HttpGet("pagination")]
        public async Task<IActionResult> GetProductsByPageAsync([FromQuery] int PageNumber, [FromQuery] int PageSize)
        {
            var products = await _productService.GetProductsByPageAsync(PageNumber, PageSize);

            return Ok(products);
        }

        //admindashboard
        [Authorize(Roles = "Admin")]
        [HttpGet("count")]
        public async Task<IActionResult> GetTotalBooksCountAsync()
        {
            var count = await _productService.GetTotalBooksCountAsync();

            return Ok(new
            {
                TotalBooks = count
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockBooksAsync()
        {
            var products = await _productService.GetLowStockBooksAsync();

            return Ok(products);
        }
    }
}
