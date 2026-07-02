namespace BitCoraAPI.DTOs.Usuarios;

public class PerfilUsuarioDto
{
    public string NombreCompleto { get; set; } = "";

    public string Correo { get; set; } = "";

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }
}