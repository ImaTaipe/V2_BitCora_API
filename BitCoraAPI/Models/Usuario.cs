namespace BitCoraAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        public string? Direccion { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaRegistro { get; set; }

        public ICollection<Prestamo>? Prestamos { get; set; }

        public ICollection<Resena>? Resenas { get; set; }

        public ICollection<Multa>? Multas { get; set; }
    }
}
