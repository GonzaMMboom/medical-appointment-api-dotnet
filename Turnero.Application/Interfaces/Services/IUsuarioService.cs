using Turnero.Application.DTOs.Usuario;

namespace Turnero.Application.Interfaces.Services;

public interface IUsuarioService{
    Task<UsuarioDto> RegisterAsync(UsuarioRegisterDto usuarioRegisterDto);
    Task<string> LoginAsync(LoginDto loginDto);
    Task<UsuarioDto> GetUsuarioByIdAsync(int id);
}