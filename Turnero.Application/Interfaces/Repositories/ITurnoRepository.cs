using Turnero.Domain.Entities;

namespace Turnero.Application.Interfaces.Repositories;

public interface ITurnoRepository : IGeneralRepository<Turno>{
    Task<IEnumerable<Turno>> GetByUsuarioAsync(int usuarioId);

    Task<IEnumerable<Turno>> GetByMedicoAsync(int medicoId);

    Task<IEnumerable<Turno>> GetByFechaAsync(DateTime fecha);

    Task<bool> ExisteTurnoAsync(int medicoId, DateTime fecha, TimeSpan hora);

}