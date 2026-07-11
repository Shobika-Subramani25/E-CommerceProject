using E_CommerceProject.DTOs;
using E_CommerceProject.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        

        [HttpPost("filter")]
        public async Task<IActionResult> FilterProducts(ProductFilterRequestDto filter)
        {
            var products = await _productService.FilterProductsAsync(filter);

            return Ok(products);
        }
    }
}
