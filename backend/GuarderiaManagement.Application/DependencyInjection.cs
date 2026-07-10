using GuarderiaManagement.Application.Actividades;
using GuarderiaManagement.Application.Cuidadores;
using GuarderiaManagement.Application.Ninos;
using GuarderiaManagement.Application.Padres;
using Microsoft.Extensions.DependencyInjection;

namespace GuarderiaManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPadreService, PadreService>();
        services.AddScoped<INinoService, NinoService>();
        services.AddScoped<ICuidadorService, CuidadorService>();
        services.AddScoped<IActividadService, ActividadService>();
        return services;
    }
}
