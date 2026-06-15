using System.ComponentModel.DataAnnotations;

namespace BitCoraAPI.DTOs.Usuarios;

public class CreateUsuarioDto
{
    [Required]
    public string NombreCompleto { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    [Required]
    public string Rol { get; set; } = "";

    [Required]
    public string Telefono { get; set; } = "";

    [Required]
    public string Direccion { get; set; } = "";
}