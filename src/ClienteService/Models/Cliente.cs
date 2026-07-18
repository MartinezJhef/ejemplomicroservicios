namespace ClienteService.Models
{
    /// <summary>
    /// Modelo que representa un cliente.
    /// Este modelo es independiente del microservicio de Productos y Pedidos.
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; } = true;
    }
}
