using Microsoft.EntityFrameworkCore;
using ProductoService.Models;

namespace ProductoService.Data
{
    public class ProductoDbContext : DbContext
    {
        public ProductoDbContext(DbContextOptions<ProductoDbContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Laptop HP Pavilion", Descripcion = "Laptop 15.6 pulgadas, 16GB RAM, 512GB SSD", Precio = 899.99m, Categoria = "Electrónica", Stock = 25, FechaCreacion = new DateTime(2024, 1, 15), Activo = true },
                new Producto { Id = 2, Nombre = "Mouse Logitech MX", Descripcion = "Mouse inalámbrico ergonómico", Precio = 79.99m, Categoria = "Electrónica", Stock = 150, FechaCreacion = new DateTime(2024, 2, 10), Activo = true },
                new Producto { Id = 3, Nombre = "Teclado Mecánico RGB", Descripcion = "Teclado mecánico con switches Cherry MX", Precio = 129.99m, Categoria = "Electrónica", Stock = 80, FechaCreacion = new DateTime(2024, 3, 5), Activo = true },
                new Producto { Id = 4, Nombre = "Camiseta Deportiva Nike", Descripcion = "Camiseta Dri-FIT para entrenamiento", Precio = 34.99m, Categoria = "Ropa", Stock = 200, FechaCreacion = new DateTime(2024, 1, 20), Activo = true },
                new Producto { Id = 5, Nombre = "Zapatillas Running Adidas", Descripcion = "Zapatillas ultraligeras para correr", Precio = 119.99m, Categoria = "Ropa", Stock = 60, FechaCreacion = new DateTime(2024, 4, 1), Activo = true },
                new Producto { Id = 6, Nombre = "Libro Clean Code", Descripcion = "Robert C. Martin - Código limpio", Precio = 39.99m, Categoria = "Libros", Stock = 100, FechaCreacion = new DateTime(2024, 2, 28), Activo = true },
                new Producto { Id = 7, Nombre = "Libro Design Patterns", Descripcion = "Gang of Four - Patrones de diseño", Precio = 49.99m, Categoria = "Libros", Stock = 75, FechaCreacion = new DateTime(2024, 3, 15), Activo = true },
                new Producto { Id = 8, Nombre = "Monitor Samsung 27\"", Descripcion = "Monitor 4K UHD IPS 27 pulgadas", Precio = 349.99m, Categoria = "Electrónica", Stock = 40, FechaCreacion = new DateTime(2024, 5, 10), Activo = true },
                new Producto { Id = 9, Nombre = "Audífonos Sony WH-1000XM5", Descripcion = "Audífonos con cancelación de ruido", Precio = 299.99m, Categoria = "Electrónica", Stock = 55, FechaCreacion = new DateTime(2024, 4, 20), Activo = true },
                new Producto { Id = 10, Nombre = "Mochila Samsonite", Descripcion = "Mochila para laptop 17 pulgadas", Precio = 89.99m, Categoria = "Accesorios", Stock = 90, FechaCreacion = new DateTime(2024, 6, 1), Activo = true },
                new Producto { Id = 11, Nombre = "Cable USB-C", Descripcion = "Cable USB-C a USB-C 2 metros", Precio = 14.99m, Categoria = "Accesorios", Stock = 300, FechaCreacion = new DateTime(2024, 1, 5), Activo = true },
                new Producto { Id = 12, Nombre = "Webcam Logitech C920", Descripcion = "Webcam Full HD 1080p", Precio = 69.99m, Categoria = "Electrónica", Stock = 0, FechaCreacion = new DateTime(2024, 7, 1), Activo = false }
            );
        }
    }
}
