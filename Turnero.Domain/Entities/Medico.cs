using Turnero.Domain.Entities;

namespace Turnero.Domain.Entities;

public class Medico{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    

    public int EspecialidadId { get; set; } 
    public Especialidad Especialidad { get; set; } = new Especialidad();


    public ICollection<Turno> Turnos { get; set; } = new List<Turno>();


    public ICollection<DisponibilidadMedico> Disponibilidades { get; set; } = new List<DisponibilidadMedico>();
}