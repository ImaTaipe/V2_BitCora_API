using System.ComponentModel.DataAnnotations;

namespace BitCoraAPI.DTOs.Auth;

public class RegisterDto
{
    [Required]
    public string NombreCompleto { get; set; } = "";

    [Required]
    public string Correo { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    [Required]
    public string Telefono { get; set; } = "";

    [Required]
    public string Direccion { get; set; } = "";
}