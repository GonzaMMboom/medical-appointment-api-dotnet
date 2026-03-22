using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;
using Turnero.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Turnero.Infrastructure.Repositories;

public class MedicoRepository : GenericRepository<Medico>, IMedicoRepository{
    private readonly AppDbContext _context;

    public MedicoRepository(AppDbContext context) : base(context){
        _context = context;
    }

    public async Task<Medico?> GetByIdWithEspecialidadAsync(int id){
        return await _context.Medicos
            .Include(m => m.Especialidad)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Medico>> GetByEspecialidadAsync(int especialidadId){
        return await _context.Medicos
            .Include(m => m.Especialidad)
            .Where(m => m.EspecialidadId == especialidadId)
            .ToListAsync();
    }
}