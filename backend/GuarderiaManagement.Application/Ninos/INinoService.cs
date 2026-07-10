using GuarderiaManagement.Application.Ninos.DTOs;

namespace GuarderiaManagement.Application.Ninos;

public interface INinoService
{
    Task<List<NinoDto>> GetAllAsync();
    Task<NinoDto> GetByIdAsync(int id);
    Task<List<NinoDto>> GetByPadreIdAsync(int padreId);
    Task<List<NinoDto>> GetByGrupoAsync(string grupo);
    Task<NinoDto> CreateAsync(NinoUpsertDto dto);
    Task<NinoDto> UpdateAsync(int id, NinoUpsertDto dto);
    Task DeleteAsync(int id);
}
