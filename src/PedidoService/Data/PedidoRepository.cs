using Microsoft.EntityFrameworkCore;
using PedidoService.Models;

namespace PedidoService.Data
{
    public class PedidoRepository
    {
        private readonly PedidoDbContext _context;

        public PedidoRepository(PedidoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pedido>> ObtenerTodosAsync()
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
        }

        public async Task<Pedido?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Pedido>> ObtenerPorClienteAsync(int clienteId)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .Where(p => p.ClienteId == clienteId)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
        }

        public async Task<List<Pedido>> ObtenerPorEstadoAsync(string estado)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .Where(p => p.Estado.ToLower() == estado.ToLower())
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
        }

        public async Task<object> ObtenerProductosMasVendidosAsync()
        {
            // Nota: En EF Core con SQLite, algunas agrupaciones complejas requieren cargar los datos en memoria
            var detalles = await _context.DetallesPedidos
                .Include(d => d.Pedido)
                .Where(d => d.Pedido!.Estado != "Cancelado")
                .ToListAsync();

            var productosVendidos = detalles
                .GroupBy(d => new { d.ProductoId, d.NombreProducto })
                .Select(grupo => new
                {
                    grupo.Key.ProductoId,
                    grupo.Key.NombreProducto,
                    TotalVendido = grupo.Sum(d => d.Cantidad),
                    IngresoTotal = Math.Round(grupo.Sum(d => d.Cantidad * d.PrecioUnitario), 2),
                    VecesComprado = grupo.Count()
                })
                .OrderByDescending(x => x.TotalVendido)
                .ToList();

            return productosVendidos;
        }

        public async Task<object> ObtenerResumenPorClienteAsync()
        {
            var pedidos = await _context.Pedidos
                .Where(p => p.Estado != "Cancelado")
                .ToListAsync();

            var resumen = pedidos
                .GroupBy(p => new { p.ClienteId, p.NombreCliente })
                .Select(grupo => new
                {
                    grupo.Key.ClienteId,
                    grupo.Key.NombreCliente,
                    TotalPedidos = grupo.Count(),
                    MontoTotal = Math.Round(grupo.Sum(p => p.Total), 2),
                    PromedioCompra = Math.Round(grupo.Average(p => p.Total), 2),
                    PedidoMayor = Math.Round(grupo.Max(p => p.Total), 2),
                    UltimaCompra = grupo.Max(p => p.Fecha),
                    Estados = grupo.Select(p => p.Estado).Distinct().ToList()
                })
                .OrderByDescending(r => r.MontoTotal)
                .ToList();

            return resumen;
        }

        public async Task<object> ObtenerEstadisticasAsync()
        {
            var todos = await _context.Pedidos.Include(p => p.Detalles).ToListAsync();
            var activos = todos.Where(p => p.Estado != "Cancelado").ToList();

            return new
            {
                TotalPedidos = todos.Count,
                PedidosActivos = activos.Count,
                PedidosCancelados = todos.Count(p => p.Estado == "Cancelado"),
                IngresoTotal = activos.Any() ? Math.Round(activos.Sum(p => p.Total), 2) : 0,
                PromedioVenta = activos.Any() ? Math.Round(activos.Average(p => p.Total), 2) : 0,
                VentaMayor = activos.Any() ? Math.Round(activos.Max(p => p.Total), 2) : 0,
                VentaMenor = activos.Any() ? Math.Round(activos.Min(p => p.Total), 2) : 0,
                PorEstado = todos.GroupBy(p => p.Estado).Select(g => new
                {
                    Estado = g.Key,
                    Cantidad = g.Count(),
                    MontoTotal = Math.Round(g.Sum(p => p.Total), 2)
                }).OrderByDescending(e => e.Cantidad).ToList(),
                TotalProductosVendidos = activos.SelectMany(p => p.Detalles).Sum(d => d.Cantidad),
                ClientesUnicos = activos.Select(p => p.ClienteId).Distinct().Count()
            };
        }

        public async Task<List<Pedido>> ObtenerPorFechasAsync(DateTime desde, DateTime hasta)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .Where(p => p.Fecha >= desde && p.Fecha <= hasta)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
        }

        public async Task<Pedido> AgregarAsync(Pedido pedido)
        {
            pedido.Fecha = DateTime.Now;
            pedido.Estado = "Pendiente";
            pedido.Total = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }
    }
}
