using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;
using Turnero.Infrastructure.Data;

namespace Turnero.Infrastructure.Repositories;

public class EspecialidadRepository : GenericRepository<Especialidad>, IEspecialidadRepository{
    public EspecialidadRepository(AppDbContext context) : base(context){
    }
}