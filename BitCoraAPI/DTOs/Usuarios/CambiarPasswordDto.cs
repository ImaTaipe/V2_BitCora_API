using System.ComponentModel.DataAnnotations;

namespace BitCoraAPI.DTOs.Usuarios;

public class CambiarPasswordDto
{
    [Required]
    public string PasswordActual { get; set; } = "";

    [Required]
    public string PasswordNueva { get; set; } = "";
}