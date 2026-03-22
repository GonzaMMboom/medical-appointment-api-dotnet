using Turnero.Application.DTOs.Turno;

namespace Turnero.Application.Interfaces.Services;

public interface ITurnoService{

    Task <TurnoDto> ReservarTurnoAsync(TurnoCreateDto turnoCreateDto);
    Task cancelarTurnoAsync(int turnoId);
    Task<IEnumerable<TurnoDto>> GetTurnosUsuarioAsync(int usuarioId);
    Task<IEnumerable<TurnoDto>> GetTurnosMedicoAsync(int medicoId);
}