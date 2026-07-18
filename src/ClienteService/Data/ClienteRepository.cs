using Microsoft.EntityFrameworkCore;
using ClienteService.Models;

namespace ClienteService.Data
{
    public class ClienteRepository
    {
        private readonly ClienteDbContext _context;

        public ClienteRepository(ClienteDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            return await _context.Clientes
                .Where(c => c.Activo)
                .OrderBy(c => c.Apellido)
                .ThenBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Cliente>> ObtenerPorCiudadAsync(string ciudad)
        {
            return await _context.Clientes
                .Where(c => c.Ciudad.ToLower() == ciudad.ToLower() && c.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<List<Cliente>> BuscarAsync(string termino)
        {
            return await _context.Clientes
                .Where(c => c.Activo &&
                    (c.Nombre.ToLower().Contains(termino.ToLower()) ||
                     c.Apellido.ToLower().Contains(termino.ToLower()) ||
                     c.Email.ToLower().Contains(termino.ToLower())))
                .ToListAsync();
        }

        public async Task<object> ObtenerEstadisticasPorCiudadAsync()
        {
            var activos = await _context.Clientes.Where(c => c.Activo).ToListAsync();

            var porCiudad = from c in activos
                            group c by c.Ciudad into grupoCiudad
                            orderby grupoCiudad.Count() descending
                            select new
                            {
                                Ciudad = grupoCiudad.Key,
                                CantidadClientes = grupoCiudad.Count(),
                                Clientes = grupoCiudad.Select(c => $"{c.Nombre} {c.Apellido}").ToList()
                            };

            return new
            {
                TotalClientesActivos = activos.Count,
                TotalCiudades = activos.Select(c => c.Ciudad).Distinct().Count(),
                ClientesPorCiudad = porCiudad.ToList()
            };
        }

        public async Task<List<Cliente>> ObtenerUltimosRegistradosAsync(int cantidad)
        {
            return await _context.Clientes
                .Where(c => c.Activo)
                .OrderByDescending(c => c.FechaRegistro)
                .Take(cantidad)
                .ToListAsync();
        }

        public async Task<bool> ExisteEmailAsync(string email)
        {
            return await _context.Clientes.AnyAsync(c => c.Email.ToLower() == email.ToLower());
        }

        public async Task<Cliente> AgregarAsync(Cliente cliente)
        {
            cliente.FechaRegistro = DateTime.Now;
            cliente.Activo = true;
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }
    }
}
