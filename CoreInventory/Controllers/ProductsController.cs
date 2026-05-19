using CoreInventory.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreInventory.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly InMemoryProductService _productService;

        // Inyectamos el servicio a través del constructor
        public ProductsController(InMemoryProductService productService)
        {
            _productService = productService;
        }

        // El endpoint GET inicial
        [HttpGet]
        public IActionResult Get()
        {
            // Pedimos los productos al servicio y los devolvems con un código 200 (Ok)
            var products = _productService.GetAllProducts();
            return Ok(products);
        }
    }
}
