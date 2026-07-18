using ProductoService.Data;
using ProductoService.Models;

namespace ProductoService.Services
{
    public class ProductoBusinessService
    {
        private readonly ProductoRepository _repository;

        public ProductoBusinessService(ProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Producto>> ObtenerTodosAsync() => await _repository.ObtenerTodosAsync();

        public async Task<Producto?> ObtenerPorIdAsync(int id) => await _repository.ObtenerPorIdAsync(id);

        public async Task<List<Producto>> ObtenerPorCategoriaAsync(string categoria) => await _repository.ObtenerPorCategoriaAsync(categoria);

        public async Task<List<Producto>> BuscarAsync(string termino) => await _repository.BuscarPorNombreAsync(termino);

        public async Task<List<Producto>> ObtenerPorRangoPreciosAsync(decimal min, decimal max)
        {
            if (min > max) throw new ArgumentException("El precio mínimo no puede ser mayor al precio máximo.");
            return await _repository.ObtenerPorRangoPreciosAsync(min, max);
        }

        public async Task<List<Producto>> ObtenerMasCarosAsync(int cantidad) => await _repository.ObtenerMasCarosAsync(cantidad);

        public async Task<object> ObtenerEstadisticasAsync() => await _repository.ObtenerEstadisticasAsync();

        public async Task<object> ObtenerCatalogoAsync() => await _repository.ObtenerCatalogoAsync();

        public async Task<bool> VerificarStockAsync(int productoId) => await _repository.HayStockDisponibleAsync(productoId);

        public async Task<Producto> AgregarAsync(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre)) throw new ArgumentException("El nombre del producto es requerido.");
            if (producto.Precio <= 0) throw new ArgumentException("El precio debe ser mayor a cero.");
            
            return await _repository.AgregarAsync(producto);
        }
    }
}
