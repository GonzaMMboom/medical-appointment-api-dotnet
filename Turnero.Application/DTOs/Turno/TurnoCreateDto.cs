//Lo  usaremos para crear un nuevo turno. Será lo que se envie a la hora de crear un nuevo turno.
//Se usara para : POST /turnos

using System.ComponentModel.DataAnnotations;
using Turnero.Domain.Entities;
using Turnero.Domain.Enum;

namespace Turnero.Application.DTOs.Turno;

public class TurnoCreateDto{
    public int UsuarioId { get; set; }
    public int MedicoId { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }

    public EstadoTurno Estado { get; set; } = EstadoTurno.Pendiente;
}