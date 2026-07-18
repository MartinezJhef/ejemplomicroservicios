using ClienteService.Data;
using ClienteService.Models;

namespace ClienteService.Services
{
    public class ClienteBusinessService
    {
        private readonly ClienteRepository _repository;

        public ClienteBusinessService(ClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync() => await _repository.ObtenerTodosAsync();

        public async Task<Cliente?> ObtenerPorIdAsync(int id) => await _repository.ObtenerPorIdAsync(id);

        public async Task<List<Cliente>> ObtenerPorCiudadAsync(string ciudad) => await _repository.ObtenerPorCiudadAsync(ciudad);

        public async Task<List<Cliente>> BuscarAsync(string termino) => await _repository.BuscarAsync(termino);

        public async Task<object> ObtenerEstadisticasAsync() => await _repository.ObtenerEstadisticasPorCiudadAsync();

        public async Task<List<Cliente>> ObtenerUltimosRegistradosAsync(int cantidad) => await _repository.ObtenerUltimosRegistradosAsync(cantidad);

        public async Task<Cliente> AgregarAsync(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre)) throw new ArgumentException("El nombre del cliente es requerido.");
            if (string.IsNullOrWhiteSpace(cliente.Email)) throw new ArgumentException("El email del cliente es requerido.");
            if (await _repository.ExisteEmailAsync(cliente.Email)) throw new ArgumentException($"Ya existe un cliente con el email '{cliente.Email}'.");

            return await _repository.AgregarAsync(cliente);
        }
    }
}
