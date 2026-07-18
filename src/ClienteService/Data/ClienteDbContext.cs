using Microsoft.EntityFrameworkCore;
using ClienteService.Models;

namespace ClienteService.Data
{
    public class ClienteDbContext : DbContext
    {
        public ClienteDbContext(DbContextOptions<ClienteDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, Nombre = "Carlos", Apellido = "García", Email = "carlos.garcia@email.com", Telefono = "555-0101", Ciudad = "Ciudad de México", Direccion = "Av. Reforma 123", FechaRegistro = new DateTime(2024, 1, 10), Activo = true },
                new Cliente { Id = 2, Nombre = "María", Apellido = "López", Email = "maria.lopez@email.com", Telefono = "555-0102", Ciudad = "Guadalajara", Direccion = "Calle Juárez 456", FechaRegistro = new DateTime(2024, 2, 15), Activo = true },
                new Cliente { Id = 3, Nombre = "Juan", Apellido = "Martínez", Email = "juan.martinez@email.com", Telefono = "555-0103", Ciudad = "Monterrey", Direccion = "Av. Universidad 789", FechaRegistro = new DateTime(2024, 3, 20), Activo = true },
                new Cliente { Id = 4, Nombre = "Ana", Apellido = "Rodríguez", Email = "ana.rodriguez@email.com", Telefono = "555-0104", Ciudad = "Ciudad de México", Direccion = "Calle Insurgentes 321", FechaRegistro = new DateTime(2024, 4, 5), Activo = true },
                new Cliente { Id = 5, Nombre = "Pedro", Apellido = "Hernández", Email = "pedro.hernandez@email.com", Telefono = "555-0105", Ciudad = "Guadalajara", Direccion = "Av. Chapultepec 654", FechaRegistro = new DateTime(2024, 5, 12), Activo = true },
                new Cliente { Id = 6, Nombre = "Laura", Apellido = "Sánchez", Email = "laura.sanchez@email.com", Telefono = "555-0106", Ciudad = "Monterrey", Direccion = "Calle Morelos 987", FechaRegistro = new DateTime(2024, 6, 1), Activo = false },
                new Cliente { Id = 7, Nombre = "Diego", Apellido = "Torres", Email = "diego.torres@email.com", Telefono = "555-0107", Ciudad = "Puebla", Direccion = "Av. 5 de Mayo 147", FechaRegistro = new DateTime(2024, 7, 8), Activo = true }
            );
        }
    }
}
