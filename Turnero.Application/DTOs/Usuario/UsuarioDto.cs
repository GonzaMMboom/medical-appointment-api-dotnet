//Aqui creamos el DTO para el usuario. Va a traernos los datos que necesitamos del usuario a la hora de exponerlos en la API.

using System.ComponentModel.DataAnnotations;
using Turnero.Domain.Entities;

namespace Turnero.Application.DTOs.Usuario;

public class UsuarioDto{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;

    //Aqui no exponemos el password hash, solo el email y el telefono. Esto es para que no se pueda acceder al password hash desde la API.
}