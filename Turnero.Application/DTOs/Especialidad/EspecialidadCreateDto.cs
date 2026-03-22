using System.ComponentModel.DataAnnotations;
using Turnero.Domain.Entities;

namespace Turnero.Application.DTOs.Especialidad;

public class EspecialidadCreateDto{
    public string Nombre { get; set; } = string.Empty;
}