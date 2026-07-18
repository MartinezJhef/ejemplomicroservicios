using Microsoft.AspNetCore.Mvc;
using PedidoService.Models;
using PedidoService.Services;

namespace PedidoService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoBusinessService _service;

        public PedidosController(PedidoBusinessService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Pedido>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> ObtenerPorId(int id)
        {
            var pedido = await _service.ObtenerPorIdAsync(id);
            if (pedido == null) return NotFound(new { mensaje = $"No se encontró el pedido con ID {id}" });
            return Ok(pedido);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult> ObtenerPorCliente(int clienteId)
        {
            var pedidos = await _service.ObtenerPorClienteAsync(clienteId);
            return Ok(new { clienteId, totalPedidos = pedidos.Count, pedidos });
        }

        [HttpGet("estado/{estado}")]
        public async Task<ActionResult> ObtenerPorEstado(string estado)
        {
            var pedidos = await _service.ObtenerPorEstadoAsync(estado);
            return Ok(new { estado, totalEncontrados = pedidos.Count, pedidos });
        }

        [HttpGet("productos-mas-vendidos")]
        public async Task<ActionResult> ObtenerProductosMasVendidos()
        {
            return Ok(await _service.ObtenerProductosMasVendidosAsync());
        }

        [HttpGet("resumen-clientes")]
        public async Task<ActionResult> ObtenerResumenPorCliente()
        {
            return Ok(await _service.ObtenerResumenPorClienteAsync());
        }

        [HttpGet("estadisticas")]
        public async Task<ActionResult> ObtenerEstadisticas()
        {
            return Ok(await _service.ObtenerEstadisticasAsync());
        }

        [HttpGet("cliente/{clienteId}/completo")]
        public async Task<ActionResult> ObtenerInfoCompleta(int clienteId)
        {
            var resultado = await _service.ObtenerInfoClienteAsync(clienteId);
            return Ok(resultado);
        }

        [HttpPost]
        public async Task<ActionResult<Pedido>> CrearPedido([FromBody] Pedido pedido)
        {
            try
            {
                var nuevo = await _service.CrearPedidoAsync(pedido);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevo.Id }, nuevo);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }
    }
}
