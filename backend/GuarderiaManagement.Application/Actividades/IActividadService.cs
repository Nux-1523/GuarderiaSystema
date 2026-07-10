using GuarderiaManagement.Application.Actividades.DTOs;

namespace GuarderiaManagement.Application.Actividades;

public interface IActividadService
{
    Task<List<ActividadDto>> GetAllAsync();
    Task<ActividadDto> GetByIdAsync(int id);
    Task<List<ActividadDto>> GetByGrupoAsync(string grupo);
    Task<ActividadDto> CreateAsync(ActividadUpsertDto dto);
    Task<ActividadDto> UpdateAsync(int id, ActividadUpsertDto dto);
    Task DeleteAsync(int id);
}
