using Turnero.Application.Interfaces.Services;
using Turnero.Application.DTOs.Medico;
using Turnero.Application.DTOs.Especialidad;
using Turnero.Application.Interfaces.Repositories;
using Turnero.Domain.Entities;

namespace Turnero.Application.Services;

public class MedicoService : IMedicoService{
    private readonly IMedicoRepository _medicoRepository;

    public MedicoService(IMedicoRepository medicoRepository){
        _medicoRepository = medicoRepository;
    }

    public async Task<MedicoDto> CreateMedicoAsync(MedicoCreateDto medicoCreateDto){
        var medico = new Medico{
            Nombre = medicoCreateDto.Nombre,
            Email = medicoCreateDto.Email,
            Telefono = medicoCreateDto.Telefono,
            EspecialidadId = medicoCreateDto.EspecialidadId,
        };
        await _medicoRepository.AddAsync(medico);
        var created = await _medicoRepository.GetByIdWithEspecialidadAsync(medico.Id);
        return ToDto(created!);
    }

    public async Task<MedicoDto?> GetMedicoByIdAsync(int id){
        var medico = await _medicoRepository.GetByIdWithEspecialidadAsync(id);
        return medico == null ? null : ToDto(medico);
    }

    public async Task<IEnumerable<MedicoDto>> GetMedicosByEspecialidadAsync(int especialidadId){
        var medicos = await _medicoRepository.GetByEspecialidadAsync(especialidadId);
        return medicos.Select(ToDto);
    }

    private static MedicoDto ToDto(Medico medico){
        return new MedicoDto{
            Id = medico.Id,
            Nombre = medico.Nombre,
            Email = medico.Email,
            Telefono = medico.Telefono,
            Especialidad = medico.Especialidad == null
                ? new EspecialidadDto()
                : new EspecialidadDto{
                    Id = medico.Especialidad.Id,
                    Nombre = medico.Especialidad.Nombre,
                },
        };
    }
}
