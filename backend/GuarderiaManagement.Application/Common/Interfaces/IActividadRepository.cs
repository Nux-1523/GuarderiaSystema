using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Common.Interfaces;

public interface IActividadRepository
{
    Task<List<Actividad>> GetAllAsync();
    Task<Actividad?> GetByIdAsync(int id);
    Task<List<Actividad>> GetByGrupoAsync(string grupo);
    Task AddAsync(Actividad actividad);
    void Update(Actividad actividad);
    void Delete(Actividad actividad);
}
