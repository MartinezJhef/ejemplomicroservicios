namespace PedidoService.Models
{
    /// <summary>
    /// Modelo que representa un pedido completo.
    /// Contiene una lista de detalles (líneas del pedido).
    /// </summary>
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Procesando, Enviado, Entregado, Cancelado
        public decimal Total { get; set; }
        public List<DetallePedido> Detalles { get; set; } = new();
    }
}
