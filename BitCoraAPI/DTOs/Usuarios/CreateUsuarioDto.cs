namespace BitCoraAPI.DTOs.Usuarios;

public class CreateUsuarioDto
{
    public string NombreCompleto { get; set; } = "";

    public string Correo { get; set; } = "";

    public string Password { get; set; } = "";

    public string Rol { get; set; } = "";

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }
}