using Turnero.Application.Interfaces.Services;
using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;
using Turnero.Application.DTOs.Turno;
using Turnero.Domain.Enum;

namespace Turnero.Application.Services;

public class TurnoService : ITurnoService{
    private readonly ITurnoRepository _turnoRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IMedicoRepository _medicoRepository;

    public TurnoService(
        ITurnoRepository turnoRepository,
        IUsuarioRepository usuarioRepository,
        IMedicoRepository medicoRepository)
    {
        _turnoRepository = turnoRepository;
        _usuarioRepository = usuarioRepository;
        _medicoRepository = medicoRepository;
    }


    public async Task<TurnoDto> ReservarTurnoAsync(TurnoCreateDto turnoCreateDto){

        var usuario = await _usuarioRepository.GetByIdAsync(turnoCreateDto.UsuarioId);
        var medico = await _medicoRepository.GetByIdAsync(turnoCreateDto.MedicoId);
        if (usuario == null){
            throw new Exception("Usuario no encontrado");
        }
        if (medico == null){
            throw new Exception("Medico no encontrado");
        }
        
        if (await _turnoRepository.ExisteTurnoAsync(medico.Id, turnoCreateDto.Fecha, turnoCreateDto.Hora)){
            throw new Exception("Turno ya existe");
        }

        //Aca creo el turno en la base de datos.
        var turno = new Turno{
            UsuarioId = turnoCreateDto.UsuarioId,
            MedicoId = turnoCreateDto.MedicoId,
            Fecha = turnoCreateDto.Fecha,
            Hora = turnoCreateDto.Hora,
            Estado = turnoCreateDto.Estado,
        };
        await _turnoRepository.AddAsync(turno);
        //Aca devuelvo el turno creado.
        return new TurnoDto{
            Id = turno.Id,
            UsuarioId = turno.UsuarioId,
            MedicoId = turno.MedicoId,
            Fecha = turno.Fecha,
            Hora = turno.Hora,
            Estado = turno.Estado,
        };
    }

    public async Task cancelarTurnoAsync(int turnoId){
        var turno = await _turnoRepository.GetByIdAsync(turnoId);
        if (turno == null){
            throw new Exception("Turno no encontrado");
        }
        turno.Estado = EstadoTurno.Cancelado;
        _turnoRepository.Update(turno);
    }

    public async Task<IEnumerable<TurnoDto>> GetTurnosMedicoAsync(int medicoId){
        var turnos = await _turnoRepository.GetByMedicoAsync(medicoId);
        return turnos.Select(turno => new TurnoDto{
            Id = turno.Id,
            UsuarioId = turno.UsuarioId,
            MedicoId = turno.MedicoId,
            Fecha = turno.Fecha,
            Hora = turno.Hora,
            Estado = turno.Estado,
        });
    }

    public async Task<IEnumerable<TurnoDto>> GetTurnosUsuarioAsync(int usuarioId){
        var turnos = await _turnoRepository.GetByUsuarioAsync(usuarioId);
        return turnos.Select(turno => new TurnoDto{
            Id = turno.Id,
            UsuarioId = turno.UsuarioId,
            MedicoId = turno.MedicoId,
            Fecha = turno.Fecha,
            Hora = turno.Hora,
            Estado = turno.Estado,
        });
    }
}