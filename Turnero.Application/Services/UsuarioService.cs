using Turnero.Application.Interfaces.Services;
using Turnero.Application.DTOs.Usuario;
using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;


namespace Turnero.Application.Services;

public class UsuarioService : IUsuarioService{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioService(IUsuarioRepository usuarioRepository){
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuarioDto> RegisterAsync(UsuarioRegisterDto usuarioRegisterDto){
        var existeUsuario = await _usuarioRepository.GetByEmailAsync(usuarioRegisterDto.Email);

        //Si el usuario ya existe, lanzamos una excepción.
        if (existeUsuario != null){
            throw new Exception("El usuario ya existe");
        }

        //Si el usuario no existe, creamos el usuario.
        var usuario = new Usuario{
            Nombre = usuarioRegisterDto.Nombre,
            Email = usuarioRegisterDto.Email,
            Telefono = usuarioRegisterDto.Telefono,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(usuarioRegisterDto.Password),
        };
        await _usuarioRepository.AddAsync(usuario);
        return new UsuarioDto{
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
        };

    }

    public async Task<string> LoginAsync(LoginDto loginDto){
        var usuario = await _usuarioRepository.GetByEmailAsync(loginDto.Email);

        if(usuario == null){
            throw new Exception("Usuario no encontrado");
        }

        var passwordValido = BCrypt.Net.BCrypt.Verify(loginDto.Password, usuario.PasswordHash); // BCrypt.Net: verificar contraseña contra hash

        if (!passwordValido){
            throw new Exception("Contraseña incorrecta");
        }

        return "Login exitoso"; //En una version real, deberiamos devolver un token de autenticacion.
    }

    public async Task<UsuarioDto> GetUsuarioByIdAsync(int id){
        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario == null)
            throw new Exception("Usuario no encontrado");
        return new UsuarioDto{
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
        };
    }
}