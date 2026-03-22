using Microsoft.EntityFrameworkCore;
using Turnero.Domain.Entities;


namespace Turnero.Infrastructure.Data;

public class AppDbContext : DbContext{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){
    
    }

    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Medico> Medicos { get; set; } = null!;
    public DbSet<Turno> Turnos { get; set; } = null!;
    public DbSet<Especialidad> Especialidades { get; set; } = null!;

//Definimos las relaciones entre las entidades para que se creen las tablas correspondientes en la base de datos -->
    protected override void OnModelCreating(ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
                    .HasMany(u => u.Turnos)         //dice que un usuario puede tener muchos turnos
                    .WithOne(t => t.Usuario)        //dice que un turno pertenece a un usuario
                    .HasForeignKey(t => t.UsuarioId);   //dice que el turno tiene un usuario id

        modelBuilder.Entity<Medico>()
                    .HasMany(m => m.Turnos)
                    .WithOne(t => t.Medico)
                    .HasForeignKey(t => t.MedicoId);

        modelBuilder.Entity<Especialidad>()
                    .HasMany(e => e.Medicos)
                    .WithOne(m => m.Especialidad)
                    .HasForeignKey(m => m.EspecialidadId);

         modelBuilder.Entity<Medico>()
                    .HasMany(m => m.Disponibilidades)
                    .WithOne(d => d.Medico)     
                    .HasForeignKey(d => d.MedicoId);  

    }
}