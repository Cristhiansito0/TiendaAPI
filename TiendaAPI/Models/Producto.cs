namespace TiendaAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        // --- Claves Foráneas (Foreign Keys) ---
        // EF Core detecta automáticamente que esto es una FK por el nombre (Clase + Id)
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }
    }
}
