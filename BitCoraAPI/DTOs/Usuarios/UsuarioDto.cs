namespace BitCoraAPI.DTOs.Usuarios;

public class UsuarioDto
{
    public int Id { get; set; }

    public string NombreCompleto { get; set; } = "";

    public string Correo { get; set; } = "";

    public string Rol { get; set; } = "";

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

    public bool Estado { get; set; }
}