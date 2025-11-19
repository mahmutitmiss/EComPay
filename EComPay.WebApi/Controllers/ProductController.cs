using EComPay.Application.Contracts;
using EComPay.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EComPay.WebApi.Controllers
{
    [ApiController]
    [Route("api/product")]
    [Produces("application/json")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(
            IProductService productService,
            ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all active products.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), 200)]
        public async Task<IActionResult> GetAllAsync()
        {
            _logger.LogInformation("[Products] Listing all products");

            var products = await _productService.GetAllProductsAsync();

            return Ok(products);
        }
    }
}
