using Microsoft.AspNetCore.Mvc;
using Turnero.Application.Interfaces.Services;
using Turnero.Application.DTOs.Especialidad;

namespace Turnero.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EspecialidadesController : ControllerBase{
    private readonly IEspecialidadService _especialidadService;
    public EspecialidadesController(IEspecialidadService especialidadService){
        _especialidadService = especialidadService;
    }
    [HttpGet]
    public async Task<IActionResult> GetEspecialidades(){
        var especialidades = await _especialidadService.GetEspecialidadesAsync();
        return Ok(especialidades);
    }
    [HttpPost]
    public async Task<IActionResult> CrearEspecialidad([FromBody] EspecialidadCreateDto especialidadCreateDto){
        var especialidad = await _especialidadService.CrearEspecialidadAsync(especialidadCreateDto);
        return Ok(especialidad);
    }   
}       
    