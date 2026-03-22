//A este DTO lo usamos para hacer el login de un usuario. Será lo que se envie a la hora de hacer el login.
//Se usara para : POST /usuarios/login

using System.ComponentModel.DataAnnotations;
using Turnero.Domain.Entities;

namespace Turnero.Application.DTOs.Usuario;

public class LoginDto{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}