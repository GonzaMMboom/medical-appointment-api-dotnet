using Turnero.Application.Interfaces.Services;
using Turnero.Application.DTOs.Especialidad;
using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;

namespace Turnero.Application.Services;



public class EspecialidadService : IEspecialidadService{
    private readonly IEspecialidadRepository _especialidadRepository;
    public EspecialidadService(IEspecialidadRepository especialidadRepository){
        _especialidadRepository = especialidadRepository;
    }

    public async Task<IEnumerable<EspecialidadDto>> GetEspecialidadesAsync(){
        var especialidades = await _especialidadRepository.GetAllAsync();
        return especialidades.Select(e => new EspecialidadDto{
            Id = e.Id,
            Nombre = e.Nombre,
        });
    }

    public async Task<EspecialidadDto> CrearEspecialidadAsync(EspecialidadCreateDto especialidadCreateDto){
        var especialidad = new Especialidad{
            Nombre = especialidadCreateDto.Nombre,
        };
        await _especialidadRepository.AddAsync(especialidad);
        return new EspecialidadDto{
            Id = especialidad.Id,
            Nombre = especialidad.Nombre,
        };
    }

}           