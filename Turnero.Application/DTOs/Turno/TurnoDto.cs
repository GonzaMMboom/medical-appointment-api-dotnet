//Para que quede claro, esto va a ser lo que vamos a mostrar cuando se llame desde la API. Es decir, lo que se va a devolver al cliente.
//Se usara para : GET /turnos/{id}

using System.ComponentModel.DataAnnotations;
using Turnero.Domain.Entities;
using Turnero.Domain.Enum;

namespace Turnero.Application.DTOs.Turno;

public class TurnoDto{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int MedicoId { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public EstadoTurno Estado { get; set; } 
}