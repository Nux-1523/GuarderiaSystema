using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Domain.Entities;
using GuarderiaManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GuarderiaManagement.Infrastructure.Repositories;

public class CuidadorRepository : ICuidadorRepository
{
    private readonly GuarderiaDbContext _context;
    public CuidadorRepository(GuarderiaDbContext context) => _context = context;

    public async Task<List<Cuidador>> GetAllAsync() =>
        await _context.Cuidadores.AsNoTracking().ToListAsync();

    public async Task<Cuidador?> GetByIdAsync(int id) =>
        await _context.Cuidadores.FindAsync(id);

    public async Task AddAsync(Cuidador cuidador) =>
        await _context.Cuidadores.AddAsync(cuidador);

    public void Update(Cuidador cuidador) =>
        _context.Cuidadores.Update(cuidador);

    public void Delete(Cuidador cuidador) =>
        _context.Cuidadores.Remove(cuidador);
}
