using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Domain.Entities;
using GuarderiaManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GuarderiaManagement.Infrastructure.Repositories;

public class PadreRepository : IPadreRepository
{
    private readonly GuarderiaDbContext _context;
    public PadreRepository(GuarderiaDbContext context) => _context = context;

    public async Task<List<Padre>> GetAllAsync() =>
        await _context.Padres.AsNoTracking().ToListAsync();

    public async Task<Padre?> GetByIdAsync(int id) =>
        await _context.Padres.FindAsync(id);

    public async Task AddAsync(Padre padre) =>
        await _context.Padres.AddAsync(padre);

    public void Update(Padre padre) =>
        _context.Padres.Update(padre);

    public void Delete(Padre padre) =>
        _context.Padres.Remove(padre);
}
