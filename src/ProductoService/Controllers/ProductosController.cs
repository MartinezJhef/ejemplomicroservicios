using Microsoft.AspNetCore.Mvc;
using ProductoService.Models;
using ProductoService.Services;

namespace ProductoService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ProductoBusinessService _service;

        public ProductosController(ProductoBusinessService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Producto>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> ObtenerPorId(int id)
        {
            var producto = await _service.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound(new { mensaje = $"No se encontró el producto con ID {id}" });
            return Ok(producto);
        }

        [HttpGet("categoria/{categoria}")]
        public async Task<ActionResult> ObtenerPorCategoria(string categoria)
        {
            var productos = await _service.ObtenerPorCategoriaAsync(categoria);
            return Ok(new { categoria, totalEncontrados = productos.Count, productos });
        }

        [HttpGet("buscar")]
        public async Task<ActionResult> Buscar([FromQuery] string termino)
        {
            if (string.IsNullOrWhiteSpace(termino)) return BadRequest(new { mensaje = "Debe proporcionar un término de búsqueda." });
            var productos = await _service.BuscarAsync(termino);
            return Ok(new { terminoBuscado = termino, resultados = productos.Count, productos });
        }

        [HttpGet("precio")]
        public async Task<ActionResult> ObtenerPorPrecio([FromQuery] decimal min, [FromQuery] decimal max)
        {
            try
            {
                var productos = await _service.ObtenerPorRangoPreciosAsync(min, max);
                return Ok(new { rangoMin = min, rangoMax = max, totalEncontrados = productos.Count, productos });
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpGet("top/{cantidad}")]
        public async Task<ActionResult> ObtenerMasCaros(int cantidad)
        {
            return Ok(new { topSolicitado = cantidad, productos = await _service.ObtenerMasCarosAsync(cantidad) });
        }

        [HttpGet("estadisticas")]
        public async Task<ActionResult> ObtenerEstadisticas()
        {
            return Ok(await _service.ObtenerEstadisticasAsync());
        }

        [HttpGet("catalogo")]
        public async Task<ActionResult> ObtenerCatalogo()
        {
            return Ok(await _service.ObtenerCatalogoAsync());
        }

        [HttpGet("stock/{id}")]
        public async Task<ActionResult> VerificarStock(int id)
        {
            var hayStock = await _service.VerificarStockAsync(id);
            return Ok(new { productoId = id, disponible = hayStock, mensaje = hayStock ? "Producto disponible" : "Producto sin stock" });
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> Agregar([FromBody] Producto producto)
        {
            try
            {
                var nuevo = await _service.AgregarAsync(producto);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevo.Id }, nuevo);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }
    }
}
