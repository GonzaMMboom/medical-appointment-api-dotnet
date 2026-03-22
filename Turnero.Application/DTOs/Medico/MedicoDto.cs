using Turnero.Application.DTOs.Especialidad;

namespace Turnero.Application.DTOs.Medico;

public class MedicoDto{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public EspecialidadDto Especialidad { get; set; } = new();
}
