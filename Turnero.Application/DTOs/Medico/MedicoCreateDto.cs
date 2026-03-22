using System.ComponentModel.DataAnnotations;
using Turnero.Domain.Entities;

namespace Turnero.Application.DTOs.Medico;

public class MedicoCreateDto{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public int EspecialidadId { get; set; }
}