using Microsoft.EntityFrameworkCore;
using ProductoService.Models;

namespace ProductoService.Data
{
    public class ProductoRepository
    {
        private readonly ProductoDbContext _context;

        public ProductoRepository(ProductoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos
                .Where(p => p.Activo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Producto>> ObtenerPorCategoriaAsync(string categoria)
        {
            var resultado = from p in _context.Productos
                            where p.Categoria.ToLower() == categoria.ToLower() && p.Activo
                            orderby p.Precio ascending
                            select p;

            return await resultado.ToListAsync();
        }

        public async Task<List<Producto>> BuscarPorNombreAsync(string termino)
        {
            return await _context.Productos
                .Where(p => (p.Nombre.ToLower().Contains(termino.ToLower())
                          || p.Descripcion.ToLower().Contains(termino.ToLower()))
                          && p.Activo)
                .ToListAsync();
        }

        public async Task<List<Producto>> ObtenerPorRangoPreciosAsync(decimal precioMin, decimal precioMax)
        {
            return await _context.Productos
                .Where(p => p.Precio >= precioMin && p.Precio <= precioMax && p.Activo)
                .OrderBy(p => p.Precio)
                .ToListAsync();
        }

        public async Task<List<Producto>> ObtenerMasCarosAsync(int cantidad)
        {
            return await _context.Productos
                .Where(p => p.Activo)
                .OrderByDescending(p => p.Precio)
                .Take(cantidad)
                .ToListAsync();
        }

        public async Task<object> ObtenerEstadisticasAsync()
        {
            var activos = await _context.Productos.Where(p => p.Activo).ToListAsync();

            var estadisticasPorCategoria = activos
                .GroupBy(p => p.Categoria)
                .Select(grupo => new
                {
                    Categoria = grupo.Key,
                    CantidadProductos = grupo.Count(),
                    PrecioPromedio = Math.Round(grupo.Average(p => p.Precio), 2),
                    PrecioMinimo = grupo.Min(p => p.Precio),
                    PrecioMaximo = grupo.Max(p => p.Precio),
                    StockTotal = grupo.Sum(p => p.Stock),
                    ValorInventario = Math.Round(grupo.Sum(p => p.Precio * p.Stock), 2)
                })
                .OrderByDescending(e => e.ValorInventario)
                .ToList();

            var resumen = new
            {
                TotalProductos = activos.Count,
                TotalCategorias = activos.Select(p => p.Categoria).Distinct().Count(),
                PrecioPromedioGeneral = activos.Any() ? Math.Round(activos.Average(p => p.Precio), 2) : 0,
                ProductoMasCaro = activos.MaxBy(p => p.Precio)?.Nombre,
                ProductoMasBarato = activos.MinBy(p => p.Precio)?.Nombre,
                StockTotal = activos.Sum(p => p.Stock),
                ValorTotalInventario = Math.Round(activos.Sum(p => p.Precio * p.Stock), 2),
                PorCategoria = estadisticasPorCategoria
            };

            return resumen;
        }

        public async Task<bool> HayStockDisponibleAsync(int productoId)
        {
            return await _context.Productos.AnyAsync(p => p.Id == productoId && p.Stock > 0 && p.Activo);
        }

        public async Task<object> ObtenerCatalogoAsync()
        {
            return await _context.Productos
                .Where(p => p.Activo)
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Precio,
                    p.Categoria,
                    EnStock = p.Stock > 0 ? "Disponible" : "Agotado"
                })
                .OrderBy(p => p.Categoria)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto> AgregarAsync(Producto producto)
        {
            producto.FechaCreacion = DateTime.Now;
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }
    }
}
