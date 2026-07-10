using GuarderiaManagement.Application.Common.Exceptions;
using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Application.Padres.DTOs;
using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Padres;

public class PadreService : IPadreService
{
    private readonly IPadreRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public PadreService(IPadreRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PadreDto>> GetAllAsync()
    {
        var padres = await _repository.GetAllAsync();
        return padres.Select(MapToDto).ToList();
    }

    public async Task<PadreDto> GetByIdAsync(int id)
    {
        var padre = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Padre), id);
        return MapToDto(padre);
    }

    public async Task<PadreDto> CreateAsync(PadreUpsertDto dto)
    {
        var padre = new Padre
        {
            Nombre = dto.Nombre,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion
        };

        await _repository.AddAsync(padre);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(padre);
    }

    public async Task<PadreDto> UpdateAsync(int id, PadreUpsertDto dto)
    {
        var padre = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Padre), id);

        padre.Nombre = dto.Nombre;
        padre.Telefono = dto.Telefono;
        padre.Email = dto.Email;
        padre.Direccion = dto.Direccion;

        _repository.Update(padre);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(padre);
    }

    public async Task DeleteAsync(int id)
    {
        var padre = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Padre), id);

        _repository.Delete(padre);
        await _unitOfWork.SaveChangesAsync();
    }

    private static PadreDto MapToDto(Padre p) => new()
    {
        PadreId = p.PadreId,
        Nombre = p.Nombre,
        Telefono = p.Telefono,
        Email = p.Email,
        Direccion = p.Direccion
    };
}
