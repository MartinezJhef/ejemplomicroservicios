namespace ProductoService.Models
{
    /// <summary>
    /// Modelo que representa un producto en el catálogo.
    /// Cada microservicio tiene sus propios modelos independientes.
    /// </summary>
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
