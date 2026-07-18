using Microsoft.AspNetCore.Mvc;
using ClienteService.Models;
using ClienteService.Services;

namespace ClienteService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteBusinessService _service;

        public ClientesController(ClienteBusinessService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> ObtenerPorId(int id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id);
            if (cliente == null) return NotFound(new { mensaje = $"No se encontró el cliente con ID {id}" });
            return Ok(cliente);
        }

        [HttpGet("ciudad/{ciudad}")]
        public async Task<ActionResult> ObtenerPorCiudad(string ciudad)
        {
            var clientes = await _service.ObtenerPorCiudadAsync(ciudad);
            return Ok(new { ciudad, totalEncontrados = clientes.Count, clientes });
        }

        [HttpGet("buscar")]
        public async Task<ActionResult> Buscar([FromQuery] string termino)
        {
            if (string.IsNullOrWhiteSpace(termino)) return BadRequest(new { mensaje = "Debe proporcionar un término de búsqueda." });
            var clientes = await _service.BuscarAsync(termino);
            return Ok(new { terminoBuscado = termino, resultados = clientes.Count, clientes });
        }

        [HttpGet("estadisticas")]
        public async Task<ActionResult> ObtenerEstadisticas()
        {
            return Ok(await _service.ObtenerEstadisticasAsync());
        }

        [HttpGet("recientes/{cantidad}")]
        public async Task<ActionResult> ObtenerRecientes(int cantidad)
        {
            return Ok(await _service.ObtenerUltimosRegistradosAsync(cantidad));
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Agregar([FromBody] Cliente cliente)
        {
            try
            {
                var nuevo = await _service.AgregarAsync(cliente);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevo.Id }, nuevo);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }
    }
}
