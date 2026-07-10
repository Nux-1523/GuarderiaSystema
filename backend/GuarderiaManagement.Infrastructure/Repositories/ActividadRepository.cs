using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Domain.Entities;
using GuarderiaManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GuarderiaManagement.Infrastructure.Repositories;

public class ActividadRepository : IActividadRepository
{
    private readonly GuarderiaDbContext _context;
    public ActividadRepository(GuarderiaDbContext context) => _context = context;

    public async Task<List<Actividad>> GetAllAsync() =>
        await _context.Actividades.AsNoTracking().ToListAsync();

    public async Task<Actividad?> GetByIdAsync(int id) =>
        await _context.Actividades.FindAsync(id);

    public async Task<List<Actividad>> GetByGrupoAsync(string grupo) =>
        await _context.Actividades.AsNoTracking().Where(a => a.Grupo == grupo).ToListAsync();

    public async Task AddAsync(Actividad actividad) =>
        await _context.Actividades.AddAsync(actividad);

    public void Update(Actividad actividad) =>
        _context.Actividades.Update(actividad);

    public void Delete(Actividad actividad) =>
        _context.Actividades.Remove(actividad);
}
