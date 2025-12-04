using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ecomBE.WebAPI.Controllers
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

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ListItemRequest request)
        {
            var response = await _productService.GetProducts(request);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
    }
}
