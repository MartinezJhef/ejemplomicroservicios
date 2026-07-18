using PedidoService.Data;
using PedidoService.Models;

namespace PedidoService.Services
{
    public class PedidoBusinessService
    {
        private readonly PedidoRepository _repository;
        private readonly HttpClient _httpClient;

        public PedidoBusinessService(PedidoRepository repository, HttpClient httpClient)
        {
            _repository = repository;
            _httpClient = httpClient;
        }

        public async Task<List<Pedido>> ObtenerTodosAsync() => await _repository.ObtenerTodosAsync();

        public async Task<Pedido?> ObtenerPorIdAsync(int id) => await _repository.ObtenerPorIdAsync(id);

        public async Task<List<Pedido>> ObtenerPorClienteAsync(int clienteId) => await _repository.ObtenerPorClienteAsync(clienteId);

        public async Task<List<Pedido>> ObtenerPorEstadoAsync(string estado) => await _repository.ObtenerPorEstadoAsync(estado);

        public async Task<object> ObtenerProductosMasVendidosAsync() => await _repository.ObtenerProductosMasVendidosAsync();

        public async Task<object> ObtenerResumenPorClienteAsync() => await _repository.ObtenerResumenPorClienteAsync();

        public async Task<object> ObtenerEstadisticasAsync() => await _repository.ObtenerEstadisticasAsync();

        public async Task<List<Pedido>> ObtenerPorFechasAsync(DateTime desde, DateTime hasta) =>
            await _repository.ObtenerPorFechasAsync(desde, hasta);

        public async Task<Pedido> CrearPedidoAsync(Pedido pedido)
        {
            if (pedido.Detalles == null || pedido.Detalles.Count == 0)
                throw new ArgumentException("El pedido debe tener al menos un producto.");

            try
            {
                var responseCliente = await _httpClient.GetAsync($"http://localhost:5002/api/clientes/{pedido.ClienteId}");
                if (!responseCliente.IsSuccessStatusCode)
                    throw new ArgumentException($"El cliente con ID {pedido.ClienteId} no existe.");
            }
            catch (HttpRequestException)
            {
                Console.WriteLine("⚠️ No se pudo verificar el cliente. ClienteService inactivo.");
            }

            foreach (var detalle in pedido.Detalles)
            {
                try
                {
                    var responseProducto = await _httpClient.GetAsync($"http://localhost:5001/api/productos/stock/{detalle.ProductoId}");
                    if (responseProducto.IsSuccessStatusCode)
                        Console.WriteLine($"✅ Producto {detalle.ProductoId} verificado.");
                }
                catch (HttpRequestException)
                {
                    Console.WriteLine($"⚠️ No se pudo verificar stock de {detalle.ProductoId}. ProductoService inactivo.");
                }
            }

            return await _repository.AgregarAsync(pedido);
        }

        public async Task<object?> ObtenerInfoClienteAsync(int clienteId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"http://localhost:5002/api/clientes/{clienteId}");
                if (response.IsSuccessStatusCode)
                {
                    var clienteJson = await response.Content.ReadAsStringAsync();
                    return new
                    {
                        mensaje = "Datos obtenidos del microservicio de Clientes (puerto 5002)",
                        cliente = System.Text.Json.JsonSerializer.Deserialize<object>(clienteJson),
                        pedidos = await _repository.ObtenerPorClienteAsync(clienteId)
                    };
                }
                return new { mensaje = $"Cliente {clienteId} no encontrado en el servicio de Clientes." };
            }
            catch (HttpRequestException)
            {
                return new
                {
                    mensaje = "⚠️ El microservicio de Clientes no está disponible.",
                    pedidosLocales = await _repository.ObtenerPorClienteAsync(clienteId)
                };
            }
        }
    }
}
