using Turnero.Domain.Entities;

namespace Turnero.Application.Interfaces.Repositories;

public interface IUsuarioRepository : IGeneralRepository<Usuario>
{
    Task<Usuario> GetByEmailAsync(string email);
}