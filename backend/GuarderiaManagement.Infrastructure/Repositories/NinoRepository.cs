using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Domain.Entities;
using GuarderiaManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GuarderiaManagement.Infrastructure.Repositories;

public class NinoRepository : INinoRepository
{
    private readonly GuarderiaDbContext _context;
    public NinoRepository(GuarderiaDbContext context) => _context = context;

    public async Task<List<Nino>> GetAllAsync() =>
        await _context.Ninos.AsNoTracking().ToListAsync();

    public async Task<Nino?> GetByIdAsync(int id) =>
        await _context.Ninos.FindAsync(id);

    public async Task<List<Nino>> GetByPadreIdAsync(int padreId) =>
        await _context.Ninos.AsNoTracking().Where(n => n.PadreId == padreId).ToListAsync();

    public async Task<List<Nino>> GetByGrupoAsync(string grupo) =>
        await _context.Ninos.AsNoTracking().Where(n => n.Grupo == grupo).ToListAsync();

    public async Task AddAsync(Nino nino) =>
        await _context.Ninos.AddAsync(nino);

    public void Update(Nino nino) =>
        _context.Ninos.Update(nino);

    public void Delete(Nino nino) =>
        _context.Ninos.Remove(nino);
}
