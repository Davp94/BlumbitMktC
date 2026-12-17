using BlumbitMktC.Common.Dto;
using BlumbitMktC.Dto.Producto;
using BlumbitMktC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController(IProductoService productoService) : ControllerBase
    {
        private readonly IProductoService _productoService = productoService;

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<PageResult<ProductoDto>>> GetProductosPage(
            [FromQuery] PageRequest request)
        {
            var result = await _productoService.GetProductosPaged(request);
            return Ok(result);
        }
    }
}
