using Microsoft.AspNetCore.Mvc;
using ProductsApi.Domain.Dtos;
using ProductsApi.Services;

namespace ProductsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly ProductService _productsService;
        public ProductsController(ProductService productsService, ILogger<ProductsController> logger)
        {
            _logger = logger;
            _productsService = productsService;
        }
        
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _productsService.GetAllProductsAsync());
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] ProductCreatedDto productDto, CancellationToken cancellationToken = default)
        {
            await _productsService.CreateAsync(productDto, cancellationToken);
            return Ok();
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromBody] ProductUpdatedDto productDto, CancellationToken cancellationToken = default)
        {
            await _productsService.UpdateAsync(productDto, cancellationToken);
            return Ok();
        }
    }
}