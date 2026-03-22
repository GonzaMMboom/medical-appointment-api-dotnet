using Microsoft.AspNetCore.Mvc;
using Turnero.Application.Interfaces.Services;
using Turnero.Application.DTOs.Turno;

namespace Turnero.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TurnosController : ControllerBase{
    private readonly ITurnoService _turnoService;
    public TurnosController(ITurnoService turnoService){
        _turnoService = turnoService;
    }
    [HttpPost]
    public async Task<IActionResult> ReservarTurno([FromBody] TurnoCreateDto turnoCreateDto){
        var turno = await _turnoService.ReservarTurnoAsync(turnoCreateDto);
        return Ok(turno);
    }

    [HttpPost("cancelar/{id}")] //Cuando se haga Post a /api/turnos/cancelar/id, se llamara a este metodo.
    public async Task<IActionResult> CancelarTurno(int id){
        await _turnoService.cancelarTurnoAsync(id);
        return Ok();
    }   

    [HttpGet("usuario/{usuarioId}")] //Cuando se haga Get a /api/turnos/usuario/usuarioId, se llamara a este metodo.
    public async Task<IActionResult> GetTurnosUsuario(int usuarioId){
        var turnos = await _turnoService.GetTurnosUsuarioAsync(usuarioId);
        return Ok(turnos);
    }

    [HttpGet("medico/{medicoId}")] //Cuando se haga Get a /api/turnos/medico/medicoId, se llamara a este metodo.
    public async Task<IActionResult> GetTurnosMedico(int medicoId){
        var turnos = await _turnoService.GetTurnosMedicoAsync(medicoId);
        return Ok(turnos);
    }
}   