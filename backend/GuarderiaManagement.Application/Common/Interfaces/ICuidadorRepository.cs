using GuarderiaManagement.Domain.Entities;

namespace GuarderiaManagement.Application.Common.Interfaces;

public interface ICuidadorRepository
{
    Task<List<Cuidador>> GetAllAsync();
    Task<Cuidador?> GetByIdAsync(int id);
    Task AddAsync(Cuidador cuidador);
    void Update(Cuidador cuidador);
    void Delete(Cuidador cuidador);
}
