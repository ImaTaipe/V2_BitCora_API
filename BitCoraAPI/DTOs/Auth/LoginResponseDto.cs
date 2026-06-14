namespace BitCoraAPI.DTOs.Auth
{
    public class LoginResponseDto
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = "";

        public string Correo { get; set; } = "";

        public string Rol { get; set; } = "";

        public string Token { get; set; } = "";
    }
}
