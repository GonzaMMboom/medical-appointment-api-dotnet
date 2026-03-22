using Microsoft.AspNetCore.Mvc;  //Trae todo lo necesario para crear APIs REST:[ApiController], [HttpGet], [HttpPost], [ControllerBase], [IActionResult]
using Turnero.Application.Interfaces.Services;  
using Turnero.Application.DTOs.Usuario;

namespace Turnero.Api.Controllers;

[ApiController] //Esto indica que es un controlador de API
[Route("api/[controller]")]      //[controller] se reemplaza por el nombre del controller sin "Controller".
//Entonces:
//UsuariosController
//se convierte en:
//api/usuarios
//En ASP.NET Core el reemplazo es automático y sigue una convención fija.
//Cómo se reemplaza [controller]:
//Se toma el nombre de la clase del controlador
//En tu caso: UsuariosController.
//Se quita el sufijo "Controller"
//Queda: Usuarios.
public class UsuariosController : ControllerBase{  //ControllerBase: Es una clase base que trae utilidades como:
//Ok(): Devuelve un resultado exitoso.
//BadRequest(): Devuelve un resultado de error.
//NotFound(): Devuelve un resultado de no encontrado.
//Created(): Devuelve un resultado de creado.
    private readonly IUsuarioService _usuarioService;
    public UsuariosController(IUsuarioService usuarioService){
        _usuarioService = usuarioService;
    }

    [HttpPost("register")]  //Cuando se haga Post a /api/usuarios/register, se llamara a este metodo.
    public async Task<IActionResult> Register([FromBody] UsuarioRegisterDto usuarioRegisterDto){
        var usuario = await _usuarioService.RegisterAsync(usuarioRegisterDto);
        return Ok(usuario);
    }

    [HttpPost("login")]  //Cuando se haga Post a /api/usuarios/login, se llamara a este metodo.
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto){
        var token = await _usuarioService.LoginAsync(loginDto);
        return Ok(token);
    }

    [HttpGet("{id}")]  //Cuando se haga Get a /api/usuarios/id, se llamara a este metodo.
    public async Task<IActionResult> GetUsuarioById(int id){
        var usuario = await _usuarioService.GetUsuarioByIdAsync(id);
        return Ok(usuario);
    }
}