using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Turnero.Infrastructure.Data;

/// <summary>
/// Permite a las herramientas de EF Core (dotnet ef) crear el DbContext en tiempo de diseño,
/// cuando no se usa el proyecto de inicio para inyección de dependencias.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var basePath = ResolveApiProjectPath();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró 'DefaultConnection' en appsettings.");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string ResolveApiProjectPath()
    {
        var currentDir = Directory.GetCurrentDirectory();
        var candidates = new[]
        {
            Path.Combine(currentDir, "Turnero.Api"),
            Path.Combine(currentDir, "..", "Turnero.Api"),
            Path.Combine(currentDir, "..", "..", "Turnero.Api"),
        };

        foreach (var path in candidates)
        {
            var fullPath = Path.GetFullPath(path);
            if (Directory.Exists(fullPath) && File.Exists(Path.Combine(fullPath, "appsettings.json")))
                return fullPath;
        }

        throw new InvalidOperationException(
            "No se encontró el proyecto Turnero.Api (appsettings.json). Ejecuta 'dotnet ef' desde la raíz de la solución.");
    }
}
