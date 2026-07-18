using Microsoft.EntityFrameworkCore;
using PedidoService.Models;

namespace PedidoService.Data
{
    public class PedidoDbContext : DbContext
    {
        public PedidoDbContext(DbContextOptions<PedidoDbContext> options) : base(options)
        {
        }

        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación uno a muchos
            modelBuilder.Entity<Pedido>()
                .HasMany(p => p.Detalles)
                .WithOne(d => d.Pedido)
                .HasForeignKey(d => d.PedidoId);

            // Ignorar la propiedad calculada
            modelBuilder.Entity<DetallePedido>().Ignore(d => d.Subtotal);

            // Seed Data (solo 2 pedidos para ejemplo rápido)
            modelBuilder.Entity<Pedido>().HasData(
                new Pedido { Id = 1, ClienteId = 1, NombreCliente = "Carlos García", Fecha = new DateTime(2024, 6, 15), Estado = "Entregado", Total = 1009.97m },
                new Pedido { Id = 2, ClienteId = 2, NombreCliente = "María López", Fecha = new DateTime(2024, 7, 1), Estado = "Enviado", Total = 169.98m }
            );

            modelBuilder.Entity<DetallePedido>().HasData(
                new DetallePedido { Id = 1, PedidoId = 1, ProductoId = 1, NombreProducto = "Laptop HP Pavilion", Cantidad = 1, PrecioUnitario = 899.99m },
                new DetallePedido { Id = 2, PedidoId = 1, ProductoId = 2, NombreProducto = "Mouse Logitech MX", Cantidad = 1, PrecioUnitario = 79.99m },
                new DetallePedido { Id = 3, PedidoId = 1, ProductoId = 11, NombreProducto = "Cable USB-C", Cantidad = 2, PrecioUnitario = 14.99m },
                new DetallePedido { Id = 4, PedidoId = 2, ProductoId = 4, NombreProducto = "Camiseta Deportiva Nike", Cantidad = 2, PrecioUnitario = 34.99m },
                new DetallePedido { Id = 5, PedidoId = 2, ProductoId = 6, NombreProducto = "Libro Clean Code", Cantidad = 1, PrecioUnitario = 39.99m },
                new DetallePedido { Id = 6, PedidoId = 2, ProductoId = 7, NombreProducto = "Libro Design Patterns", Cantidad = 1, PrecioUnitario = 49.99m }
            );
        }
    }
}
