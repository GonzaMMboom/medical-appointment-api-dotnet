using Turnero.Domain.Entities;

namespace Turnero.Domain.Entities;

public class DisponibilidadMedico
{
    public int Id { get; set; }

    public int MedicoId { get; set; }

    public DayOfWeek DiaSemana { get; set; }

    public TimeSpan HoraInicio { get; set; }

    public TimeSpan HoraFin { get; set; }


    // Relación

    public Medico Medico { get; set; } = null!;
}
