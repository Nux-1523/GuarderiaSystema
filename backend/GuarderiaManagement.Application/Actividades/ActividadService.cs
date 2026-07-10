using GuarderiaManagement.Application.Actividades.DTOs;
using GuarderiaManagement.Application.Common.Exceptions;
using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Actividades;

public class ActividadService : IActividadService
{
    private readonly IActividadRepository _repository;
    private readonly ICuidadorRepository _cuidadorRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActividadService(
        IActividadRepository repository,
        ICuidadorRepository cuidadorRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _cuidadorRepository = cuidadorRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ActividadDto>> GetAllAsync()
    {
        var actividades = await _repository.GetAllAsync();
        return actividades.Select(MapToDto).ToList();
    }

    public async Task<ActividadDto> GetByIdAsync(int id)
    {
        var actividad = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Actividad), id);
        return MapToDto(actividad);
    }

    public async Task<List<ActividadDto>> GetByGrupoAsync(string grupo)
    {
        var actividades = await _repository.GetByGrupoAsync(grupo);
        return actividades.Select(MapToDto).ToList();
    }

    public async Task<ActividadDto> CreateAsync(ActividadUpsertDto dto)
    {
        _ = await _cuidadorRepository.GetByIdAsync(dto.CuidadorId)
            ?? throw new NotFoundException(nameof(Cuidador), dto.CuidadorId);

        var actividad = new Actividad
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Fecha = dto.Fecha,
            Grupo = dto.Grupo,
            CuidadorId = dto.CuidadorId
        };

        await _repository.AddAsync(actividad);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(actividad);
    }

    public async Task<ActividadDto> UpdateAsync(int id, ActividadUpsertDto dto)
    {
        var actividad = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Actividad), id);

        _ = await _cuidadorRepository.GetByIdAsync(dto.CuidadorId)
            ?? throw new NotFoundException(nameof(Cuidador), dto.CuidadorId);

        actividad.Nombre = dto.Nombre;
        actividad.Descripcion = dto.Descripcion;
        actividad.Fecha = dto.Fecha;
        actividad.Grupo = dto.Grupo;
        actividad.CuidadorId = dto.CuidadorId;

        _repository.Update(actividad);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(actividad);
    }

    public async Task DeleteAsync(int id)
    {
        var actividad = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Actividad), id);

        _repository.Delete(actividad);
        await _unitOfWork.SaveChangesAsync();
    }

    private static ActividadDto MapToDto(Actividad a) => new()
    {
        ActividadId = a.ActividadId,
        Nombre = a.Nombre,
        Descripcion = a.Descripcion,
        Fecha = a.Fecha,
        Grupo = a.Grupo,
        CuidadorId = a.CuidadorId
    };
}
