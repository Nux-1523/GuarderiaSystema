using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GuarderiaManagement.Infrastructure.Persistence;

public class GuarderiaDbContext : DbContext, IUnitOfWork
{
    public GuarderiaDbContext(DbContextOptions<GuarderiaDbContext> options) : base(options) { }

    public DbSet<Padre> Padres => Set<Padre>();
    public DbSet<Nino> Ninos => Set<Nino>();
    public DbSet<Cuidador> Cuidadores => Set<Cuidador>();
    public DbSet<Actividad> Actividades => Set<Actividad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GuarderiaDbContext).Assembly);
    }

    // Implementación explícita: DbContext.SaveChangesAsync(CancellationToken) no coincide
    // exactamente con la firma sin parámetros de IUnitOfWork, así que se conecta manualmente.
    Task<int> IUnitOfWork.SaveChangesAsync() => base.SaveChangesAsync();
}
