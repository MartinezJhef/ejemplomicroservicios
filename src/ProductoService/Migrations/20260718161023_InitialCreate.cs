using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductoService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false),
                    Precio = table.Column<decimal>(type: "TEXT", nullable: false),
                    Categoria = table.Column<string>(type: "TEXT", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Activo", "Categoria", "Descripcion", "FechaCreacion", "Nombre", "Precio", "Stock" },
                values: new object[,]
                {
                    { 1, true, "Electrónica", "Laptop 15.6 pulgadas, 16GB RAM, 512GB SSD", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop HP Pavilion", 899.99m, 25 },
                    { 2, true, "Electrónica", "Mouse inalámbrico ergonómico", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mouse Logitech MX", 79.99m, 150 },
                    { 3, true, "Electrónica", "Teclado mecánico con switches Cherry MX", new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Teclado Mecánico RGB", 129.99m, 80 },
                    { 4, true, "Ropa", "Camiseta Dri-FIT para entrenamiento", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Camiseta Deportiva Nike", 34.99m, 200 },
                    { 5, true, "Ropa", "Zapatillas ultraligeras para correr", new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zapatillas Running Adidas", 119.99m, 60 },
                    { 6, true, "Libros", "Robert C. Martin - Código limpio", new DateTime(2024, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Libro Clean Code", 39.99m, 100 },
                    { 7, true, "Libros", "Gang of Four - Patrones de diseño", new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Libro Design Patterns", 49.99m, 75 },
                    { 8, true, "Electrónica", "Monitor 4K UHD IPS 27 pulgadas", new DateTime(2024, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Monitor Samsung 27\"", 349.99m, 40 },
                    { 9, true, "Electrónica", "Audífonos con cancelación de ruido", new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Audífonos Sony WH-1000XM5", 299.99m, 55 },
                    { 10, true, "Accesorios", "Mochila para laptop 17 pulgadas", new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mochila Samsonite", 89.99m, 90 },
                    { 11, true, "Accesorios", "Cable USB-C a USB-C 2 metros", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cable USB-C", 14.99m, 300 },
                    { 12, false, "Electrónica", "Webcam Full HD 1080p", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Webcam Logitech C920", 69.99m, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}
