using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Common.Interfaces;

public interface INinoRepository
{
    Task<List<Nino>> GetAllAsync();
    Task<Nino?> GetByIdAsync(int id);
    Task<List<Nino>> GetByPadreIdAsync(int padreId);
    Task<List<Nino>> GetByGrupoAsync(string grupo);
    Task AddAsync(Nino nino);
    void Update(Nino nino);
    void Delete(Nino nino);
}
