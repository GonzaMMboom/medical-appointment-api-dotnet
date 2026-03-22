//registro, login, obtener usuario

using Turnero.Application.DTOs.Medico;

namespace Turnero.Application.Interfaces.Services;

public interface IMedicoService{
    Task<MedicoDto> CreateMedicoAsync(MedicoCreateDto medicoCreateDto);
    Task<MedicoDto?> GetMedicoByIdAsync(int id);
    Task<IEnumerable<MedicoDto>> GetMedicosByEspecialidadAsync(int especialidadId);
}