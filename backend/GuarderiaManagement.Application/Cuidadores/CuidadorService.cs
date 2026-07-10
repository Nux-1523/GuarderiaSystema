using GuarderiaManagement.Application.Common.Exceptions;
using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Application.Cuidadores.DTOs;
using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Cuidadores;

public class CuidadorService : ICuidadorService
{
    private readonly ICuidadorRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CuidadorService(ICuidadorRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CuidadorDto>> GetAllAsync()
    {
        var cuidadores = await _repository.GetAllAsync();
        return cuidadores.Select(MapToDto).ToList();
    }

    public async Task<CuidadorDto> GetByIdAsync(int id)
    {
        var cuidador = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Cuidador), id);
        return MapToDto(cuidador);
    }

    public async Task<CuidadorDto> CreateAsync(CuidadorUpsertDto dto)
    {
        var cuidador = new Cuidador
        {
            Nombre = dto.Nombre,
            Turno = dto.Turno,
            Telefono = dto.Telefono,
            Especialidad = dto.Especialidad
        };

        await _repository.AddAsync(cuidador);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(cuidador);
    }

    public async Task<CuidadorDto> UpdateAsync(int id, CuidadorUpsertDto dto)
    {
        var cuidador = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Cuidador), id);

        cuidador.Nombre = dto.Nombre;
        cuidador.Turno = dto.Turno;
        cuidador.Telefono = dto.Telefono;
        cuidador.Especialidad = dto.Especialidad;

        _repository.Update(cuidador);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(cuidador);
    }

    public async Task DeleteAsync(int id)
    {
        var cuidador = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Cuidador), id);

        _repository.Delete(cuidador);
        await _unitOfWork.SaveChangesAsync();
    }

    private static CuidadorDto MapToDto(Cuidador c) => new()
    {
        CuidadorId = c.CuidadorId,
        Nombre = c.Nombre,
        Turno = c.Turno,
        Telefono = c.Telefono,
        Especialidad = c.Especialidad
    };
}
