using System.ComponentModel.DataAnnotations;

namespace BitCoraAPI.DTOs.Usuarios;

public class ActualizarPerfilDto
{
    [Required]
    public string NombreCompleto { get; set; } = "";

    [Required]
    public string Telefono { get; set; } = "";

    [Required]
    public string Direccion { get; set; } = "";
}