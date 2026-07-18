using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    /// <summary>
    /// API GATEWAY - Punto de entrada único para todos los microservicios.
    /// 
    /// ¿QUÉ ES UN API GATEWAY?
    /// Es un servicio que actúa como "puerta de entrada" para todas las peticiones.
    /// El cliente (frontend, app móvil) solo conoce UNA dirección (el gateway),
    /// y el gateway se encarga de redirigir a los microservicios correspondientes.
    /// 
    /// Ventajas:
    /// - El cliente no necesita conocer los puertos de cada servicio
    /// - Se puede agregar autenticación centralizada
    /// - Se puede implementar rate limiting
    /// - Se puede agregar logging centralizado
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]  // Ruta: /api/gateway
    public class GatewayController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public GatewayController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ============================================================
        // REDIRIGIR AL MICROSERVICIO DE PRODUCTOS (Puerto 5001)
        // ============================================================

        // GET /api/gateway/productos
        [HttpGet("productos")]
        public async Task<ActionResult> ObtenerProductos()
        {
            return await RedirecccionarGet("http://localhost:5001/api/productos");
        }

        // GET /api/gateway/productos/5
        [HttpGet("productos/{id}")]
        public async Task<ActionResult> ObtenerProducto(int id)
        {
            return await RedirecccionarGet($"http://localhost:5001/api/productos/{id}");
        }

        // GET /api/gateway/productos/categoria/{categoria}
        [HttpGet("productos/categoria/{categoria}")]
        public async Task<ActionResult> ProductosPorCategoria(string categoria)
        {
            return await RedirecccionarGet($"http://localhost:5001/api/productos/categoria/{categoria}");
        }

        // GET /api/gateway/productos/estadisticas
        [HttpGet("productos/estadisticas")]
        public async Task<ActionResult> ProductosEstadisticas()
        {
            return await RedirecccionarGet("http://localhost:5001/api/productos/estadisticas");
        }

        // ============================================================
        // REDIRIGIR AL MICROSERVICIO DE CLIENTES (Puerto 5002)
        // ============================================================

        // GET /api/gateway/clientes
        [HttpGet("clientes")]
        public async Task<ActionResult> ObtenerClientes()
        {
            return await RedirecccionarGet("http://localhost:5002/api/clientes");
        }

        // GET /api/gateway/clientes/3
        [HttpGet("clientes/{id}")]
        public async Task<ActionResult> ObtenerCliente(int id)
        {
            return await RedirecccionarGet($"http://localhost:5002/api/clientes/{id}");
        }

        // GET /api/gateway/clientes/estadisticas
        [HttpGet("clientes/estadisticas")]
        public async Task<ActionResult> ClientesEstadisticas()
        {
            return await RedirecccionarGet("http://localhost:5002/api/clientes/estadisticas");
        }

        // ============================================================
        // REDIRIGIR AL MICROSERVICIO DE PEDIDOS (Puerto 5003)
        // ============================================================

        // GET /api/gateway/pedidos
        [HttpGet("pedidos")]
        public async Task<ActionResult> ObtenerPedidos()
        {
            return await RedirecccionarGet("http://localhost:5003/api/pedidos");
        }

        // GET /api/gateway/pedidos/3
        [HttpGet("pedidos/{id}")]
        public async Task<ActionResult> ObtenerPedido(int id)
        {
            return await RedirecccionarGet($"http://localhost:5003/api/pedidos/{id}");
        }

        // GET /api/gateway/pedidos/estadisticas
        [HttpGet("pedidos/estadisticas")]
        public async Task<ActionResult> PedidosEstadisticas()
        {
            return await RedirecccionarGet("http://localhost:5003/api/pedidos/estadisticas");
        }

        // GET /api/gateway/pedidos/productos-mas-vendidos
        [HttpGet("pedidos/productos-mas-vendidos")]
        public async Task<ActionResult> ProductosMasVendidos()
        {
            return await RedirecccionarGet("http://localhost:5003/api/pedidos/productos-mas-vendidos");
        }

        // ============================================================
        // ENDPOINT ESPECIAL: Estado de todos los microservicios
        // Verifica si cada servicio está ejecutándose
        // ============================================================
        [HttpGet("salud")]
        public async Task<ActionResult> VerificarSalud()
        {
            var servicios = new[]
            {
                new { Nombre = "ProductoService", Url = "http://localhost:5001/api/productos", Puerto = 5001 },
                new { Nombre = "ClienteService", Url = "http://localhost:5002/api/clientes", Puerto = 5002 },
                new { Nombre = "PedidoService", Url = "http://localhost:5003/api/pedidos", Puerto = 5003 }
            };

            var resultados = new List<object>();

            foreach (var servicio in servicios)
            {
                try
                {
                    var response = await _httpClient.GetAsync(servicio.Url);
                    resultados.Add(new
                    {
                        servicio.Nombre,
                        servicio.Puerto,
                        Estado = "✅ Activo",
                        CodigoHttp = (int)response.StatusCode
                    });
                }
                catch (Exception)
                {
                    resultados.Add(new
                    {
                        servicio.Nombre,
                        servicio.Puerto,
                        Estado = "❌ Inactivo",
                        CodigoHttp = 0
                    });
                }
            }

            return Ok(new
            {
                gateway = "API Gateway activo en puerto 5000",
                fechaConsulta = DateTime.Now,
                microservicios = resultados
            });
        }

        // ============================================================
        // Método auxiliar para redirigir peticiones GET
        // ============================================================
        private async Task<ActionResult> RedirecccionarGet(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return Content(content, "application/json");
                }

                return StatusCode((int)response.StatusCode, content);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new
                {
                    error = "Microservicio no disponible",
                    detalle = $"No se pudo conectar a {url}",
                    sugerencia = "Asegúrate de que el microservicio esté ejecutándose.",
                    excepcion = ex.Message
                });
            }
        }
    }
}
