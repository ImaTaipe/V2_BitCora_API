using System.ComponentModel.DataAnnotations;

namespace BitCoraAPI.DTOs.Usuarios;

public class UpdateUsuarioDto
{
    [Required]
    public string NombreCompleto { get; set; } = "";

    [Required]
    public string Correo { get; set; } = "";

    [Required]
    public string Rol { get; set; } = "";

    [Required]
    public string Telefono { get; set; } = "";

    [Required]
    public string Direccion { get; set; } = "";

    public bool Estado { get; set; }
}