using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClienteService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Apellido = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", nullable: false),
                    Ciudad = table.Column<string>(type: "TEXT", nullable: false),
                    Direccion = table.Column<string>(type: "TEXT", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Activo", "Apellido", "Ciudad", "Direccion", "Email", "FechaRegistro", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, true, "García", "Ciudad de México", "Av. Reforma 123", "carlos.garcia@email.com", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carlos", "555-0101" },
                    { 2, true, "López", "Guadalajara", "Calle Juárez 456", "maria.lopez@email.com", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "María", "555-0102" },
                    { 3, true, "Martínez", "Monterrey", "Av. Universidad 789", "juan.martinez@email.com", new DateTime(2024, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Juan", "555-0103" },
                    { 4, true, "Rodríguez", "Ciudad de México", "Calle Insurgentes 321", "ana.rodriguez@email.com", new DateTime(2024, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", "555-0104" },
                    { 5, true, "Hernández", "Guadalajara", "Av. Chapultepec 654", "pedro.hernandez@email.com", new DateTime(2024, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pedro", "555-0105" },
                    { 6, false, "Sánchez", "Monterrey", "Calle Morelos 987", "laura.sanchez@email.com", new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laura", "555-0106" },
                    { 7, true, "Torres", "Puebla", "Av. 5 de Mayo 147", "diego.torres@email.com", new DateTime(2024, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Diego", "555-0107" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
