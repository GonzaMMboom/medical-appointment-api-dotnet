## API Turnero

## API REST desarrollada en .NET para gestión de turnos médicos: usuarios, especialidades, médicos y reservas de turnos con estados.

## Highlights

- Arquitectura en capas (Clean Architecture simplificada)
- Gestión de turnos médicos con estados
- Autenticación con BCrypt (JWT en progreso)
- Entity Framework Core con SQL Server
- Separación clara entre entidades y DTOs

## Estado del proyecto

En desarrollo activo.

Pendiente:

- Implementación de autenticación con JWT
- Validaciones con FluentValidation
- Manejo estandarizado de errores (ProblemDetails)
- Documentación OpenAPI/Swagger completa

## Tecnologías

- **.NET 10** (`net10.0`)
- **Entity Framework Core** (SQL Server)
- **ASP.NET Core** (controladores, OpenAPI en desarrollo)
- **BCrypt.Net-Next** (hash de contraseñas en registro/login)

## Funcionalidades

- **Usuarios:** registro (con hash de contraseña), login (verificación BCrypt), consulta por id
- **Especialidades:** listado y alta
- **Médicos:** alta, consulta por id, listado filtrado por especialidad (incluye datos de especialidad en la respuesta)
- **Turnos:** reserva, cancelación (estado `Cancelado`), listado por usuario o por médico
- **Estados de turno:** `Pendiente`, `Confirmado`, `Completado`, `Cancelado`

## Arquitectura

- `Turnero.Domain`: entidades (`Usuario`, `Especialidad`, `Medico`, `Turno`, `DisponibilidadMedico`), enumeraciones (`EstadoTurno`)
- `Turnero.Application`: DTOs, interfaces, servicios (`UsuarioService`, `EspecialidadService`, `MedicoService`, `TurnoService`)
- `Turnero.Infrastructure`: EF Core (`AppDbContext`), repositorios, migraciones
- `Turnero.Api`: controladores, `Program.cs` (registro de DI, `DbContext`, OpenAPI en desarrollo)

## Cómo ejecutar

1. **Clonar** el repositorio (o abrir la solución en tu IDE).
2. **Configurar** `Turnero.Api/appsettings.json`: ajusta `ConnectionStrings:DefaultConnection` a tu instancia de **SQL Server** (servidor, base de datos, autenticación).
3. **Aplicar migraciones** (desde la carpeta raíz de la solución):

   ```bash
   dotnet ef database update --project Turnero.Infrastructure --startup-project Turnero.Api
   ```

4. **Ejecutar** la API:

   ```bash
   dotnet run --project Turnero.Api
   ```

En entorno **Development**, la documentación OpenAPI está disponible vía `MapOpenApi` (según la versión del SDK, suele exponerse en una ruta como `/openapi/v1.json`). Puedes consumir la API con **Postman**, **Thunder Client**, **curl**, etc.

## Endpoints principales

Rutas según `[controller]` en cada controlador (`Usuarios`, `Especialidades`, `Medicos`, `Turnos`). ASP.NET Core resuelve las URLs sin distinguir mayúsculas/minúsculas. **JWT aún no está implementado**; la etiqueta _(JWT)_ describe el alcance previsto cuando exista autenticación.

### Usuario

- `POST /api/Usuarios/register` (registro, público)
- `POST /api/Usuarios/login` (público) — mismo rol que un `POST /api/Auth/login` en otros diseños
- `GET /api/Usuarios/{id}` (JWT)

### Especialidad

- `GET /api/Especialidades`, `POST /api/Especialidades` (JWT)

### Médico

- `GET /api/Medicos/{id}`, `GET /api/Medicos/especialidad/{especialidadId}`, `POST /api/Medicos` (JWT)

### Turno

- `GET /api/Turnos/usuario/{usuarioId}`, `GET /api/Turnos/medico/{medicoId}` (JWT)
- `POST /api/Turnos`, `POST /api/Turnos/cancelar/{id}` (JWT)
