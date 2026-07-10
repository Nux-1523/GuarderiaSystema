using GuarderiaManagement.Application.Common.Interfaces;
using GuarderiaManagement.Infrastructure.Persistence;
using GuarderiaManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GuarderiaManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<GuarderiaDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<GuarderiaDbContext>());
        services.AddScoped<IPadreRepository, PadreRepository>();
        services.AddScoped<INinoRepository, NinoRepository>();
        services.AddScoped<ICuidadorRepository, CuidadorRepository>();
        services.AddScoped<IActividadRepository, ActividadRepository>();

        return services;
    }
}
