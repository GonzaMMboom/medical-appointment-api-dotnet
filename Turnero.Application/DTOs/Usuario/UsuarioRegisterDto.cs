//Este DTO lo usamos para registrar un nuevo usuario.
//Se usara para : POST /usuarios/register

namespace Turnero.Application.DTOs.Usuario;

public class UsuarioRegisterDto{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}