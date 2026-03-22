using Microsoft.AspNetCore.Mvc;
using Turnero.Application.Interfaces.Services;
using Turnero.Application.DTOs.Medico;

namespace Turnero.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class MedicosController : ControllerBase{
    private readonly IMedicoService _medicoService;
    public MedicosController(IMedicoService medicoService){
        _medicoService = medicoService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMedico([FromBody] MedicoCreateDto medicoCreateDto){ //FromBody: Para que el body de la request se mapee al objeto MedicoCreateDto.
        var medico = await _medicoService.CreateMedicoAsync(medicoCreateDto);
        return Ok(medico);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMedicoById(int id){
        var medico = await _medicoService.GetMedicoByIdAsync(id);
        if (medico == null)
            return NotFound();
        return Ok(medico);
    }

    [HttpGet("especialidad/{especialidadId}")]
    public async Task<IActionResult> GetMedicosByEspecialidad(int especialidadId){
        var medicos = await _medicoService.GetMedicosByEspecialidadAsync(especialidadId);
        return Ok(medicos);
    }
}       