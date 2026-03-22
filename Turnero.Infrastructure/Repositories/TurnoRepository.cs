using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;
using Turnero.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Turnero.Infrastructure.Repositories;

public class TurnoRepository : GenericRepository<Turno>, ITurnoRepository{

    private readonly AppDbContext _context;
    public TurnoRepository(AppDbContext context) : base(context){
        _context = context;
    }
    public async Task<IEnumerable<Turno>> GetByUsuarioAsync(int usuarioId){
        return await _context.Turnos.Where(t => t.UsuarioId == usuarioId).ToListAsync();
    }

    public async Task<IEnumerable<Turno>> GetByMedicoAsync(int medicoId){
        return await _context.Turnos.Where(t => t.MedicoId == medicoId).ToListAsync();
    }

    public async Task<IEnumerable<Turno>> GetByFechaAsync(DateTime fecha){
        return await _context.Turnos.Where(t => t.Fecha == fecha).ToListAsync();
    }

    public async Task<bool> ExisteTurnoAsync(int medicoId, DateTime fecha, TimeSpan hora){
        return await _context.Turnos.AnyAsync(t => t.MedicoId == medicoId && t.Fecha == fecha && t.Hora == hora);
    }       //anyAsync es una consulta que devuelve true si existe al menos un elemento que cumple la condición
}