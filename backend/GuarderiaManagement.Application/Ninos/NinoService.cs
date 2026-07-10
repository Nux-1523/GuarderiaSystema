using GuarderiaManagement.Application.Common.Exceptions;
using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Application.Ninos.DTOs;
using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Ninos;

public class NinoService : INinoService
{
    private readonly INinoRepository _repository;
    private readonly IPadreRepository _padreRepository;
    private readonly IUnitOfWork _unitOfWork;

    public NinoService(INinoRepository repository, IPadreRepository padreRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _padreRepository = padreRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<NinoDto>> GetAllAsync()
    {
        var ninos = await _repository.GetAllAsync();
        return ninos.Select(MapToDto).ToList();
    }

    public async Task<NinoDto> GetByIdAsync(int id)
    {
        var nino = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Nino), id);
        return MapToDto(nino);
    }

    public async Task<List<NinoDto>> GetByPadreIdAsync(int padreId)
    {
        var ninos = await _repository.GetByPadreIdAsync(padreId);
        return ninos.Select(MapToDto).ToList();
    }

    public async Task<List<NinoDto>> GetByGrupoAsync(string grupo)
    {
        var ninos = await _repository.GetByGrupoAsync(grupo);
        return ninos.Select(MapToDto).ToList();
    }

    public async Task<NinoDto> CreateAsync(NinoUpsertDto dto)
    {
        var padreExiste = await _padreRepository.GetByIdAsync(dto.PadreId)
            ?? throw new NotFoundException(nameof(Padre), dto.PadreId);

        var nino = new Nino
        {
            Nombre = dto.Nombre,
            Edad = dto.Edad,
            Alergias = dto.Alergias,
            Grupo = dto.Grupo,
            PadreId = dto.PadreId
        };

        await _repository.AddAsync(nino);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(nino);
    }

    public async Task<NinoDto> UpdateAsync(int id, NinoUpsertDto dto)
    {
        var nino = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Nino), id);

        _ = await _padreRepository.GetByIdAsync(dto.PadreId)
            ?? throw new NotFoundException(nameof(Padre), dto.PadreId);

        nino.Nombre = dto.Nombre;
        nino.Edad = dto.Edad;
        nino.Alergias = dto.Alergias;
        nino.Grupo = dto.Grupo;
        nino.PadreId = dto.PadreId;

        _repository.Update(nino);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(nino);
    }

    public async Task DeleteAsync(int id)
    {
        var nino = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Nino), id);

        _repository.Delete(nino);
        await _unitOfWork.SaveChangesAsync();
    }

    private static NinoDto MapToDto(Nino n) => new()
    {
        NinoId = n.NinoId,
        Nombre = n.Nombre,
        Edad = n.Edad,
        Alergias = n.Alergias,
        Grupo = n.Grupo,
        PadreId = n.PadreId
    };
}
