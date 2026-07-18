using System.Text.Json.Serialization;

namespace PedidoService.Models
{
    /// <summary>
    /// Cada línea dentro de un pedido.
    /// Contiene la referencia al producto, cantidad y precio.
    /// </summary>
    public class DetallePedido
    {
        public int Id { get; set; }
        
        public int PedidoId { get; set; }

        [JsonIgnore]
        public Pedido? Pedido { get; set; }

        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        // Propiedad calculada, no mapeada en BD (EF Core por defecto la ignorará porque solo tiene get)
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
