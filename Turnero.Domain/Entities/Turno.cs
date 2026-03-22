using Turnero.Domain.Enum;

namespace Turnero.Domain.Entities;

public class Turno{
    public int Id { get; set; }


    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = new Usuario();


    public int MedicoId { get; set; }
    public Medico Medico { get; set; } = new Medico();


    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public TimeSpan Hora { get; set; }

    
    public EstadoTurno Estado { get; set; } = EstadoTurno.Pendiente;
}