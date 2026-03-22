using Turnero.Domain.Entities;

namespace Turnero.Application.Interfaces.Repositories;

public interface IMedicoRepository : IGeneralRepository<Medico>{
    Task<Medico?> GetByIdWithEspecialidadAsync(int id);
    Task<IEnumerable<Medico>> GetByEspecialidadAsync(int especialidadId);
}