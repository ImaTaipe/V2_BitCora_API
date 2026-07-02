namespace BitCoraAPI.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = "";

        public bool Estado { get; set; }

        public ICollection<Libro>? Libros { get; set; }
    }
}