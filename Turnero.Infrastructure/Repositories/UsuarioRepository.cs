using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;
using Turnero.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Turnero.Infrastructure.Repositories;

public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository{
    private readonly AppDbContext _context;
    public UsuarioRepository(AppDbContext context) : base(context){

        _context = context;
    }
    public async Task<Usuario> GetByEmailAsync(string email){
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email) ?? throw new Exception("Usuario no encontrado");
    }
}