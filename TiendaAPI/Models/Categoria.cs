namespace TiendaAPI.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        //Public
        public List<Producto> Productos { get; set; } = new List<Producto>();
    }
}
