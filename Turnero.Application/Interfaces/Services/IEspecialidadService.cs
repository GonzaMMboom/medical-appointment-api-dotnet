using Turnero.Application.DTOs.Especialidad;

namespace Turnero.Application.Interfaces.Services;

public interface IEspecialidadService
{
    Task<IEnumerable<EspecialidadDto>> GetEspecialidadesAsync();

    Task<EspecialidadDto> CrearEspecialidadAsync(EspecialidadCreateDto dto);
}
