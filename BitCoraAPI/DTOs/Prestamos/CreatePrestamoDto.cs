namespace BitCoraAPI.DTOs.Prestamos
{
    public class CreatePrestamoDto
    {
        public int LibroId { get; set; }

        public int UsuarioId { get; set; }

        public DateTime FechaDevolucionMaxima { get; set; }
    }
}
