using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Common.Interfaces;

public interface IPadreRepository
{
    Task<List<Padre>> GetAllAsync();
    Task<Padre?> GetByIdAsync(int id);
    Task AddAsync(Padre padre);
    void Update(Padre padre);
    void Delete(Padre padre);
}
