using GuarderiaManagement.Application.Padres.DTOs;

namespace GuarderiaManagement.Application.Padres;

public interface IPadreService
{
    Task<List<PadreDto>> GetAllAsync();
    Task<PadreDto> GetByIdAsync(int id);
    Task<PadreDto> CreateAsync(PadreUpsertDto dto);
    Task<PadreDto> UpdateAsync(int id, PadreUpsertDto dto);
    Task DeleteAsync(int id);
}
