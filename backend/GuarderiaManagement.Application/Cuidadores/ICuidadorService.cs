using GuarderiaManagement.Application.Cuidadores.DTOs;

namespace GuarderiaManagement.Application.Cuidadores;

public interface ICuidadorService
{
    Task<List<CuidadorDto>> GetAllAsync();
    Task<CuidadorDto> GetByIdAsync(int id);
    Task<CuidadorDto> CreateAsync(CuidadorUpsertDto dto);
    Task<CuidadorDto> UpdateAsync(int id, CuidadorUpsertDto dto);
    Task DeleteAsync(int id);
}
