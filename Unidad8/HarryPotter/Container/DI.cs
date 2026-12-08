using Application.Interfaces;
using Application.UseCases;
using Data.DataSources;
using Data.Repositories;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        // Recuerda tener instalados en Container los 2 paquetes NuGet:
        // - Microsoft.Extensions.Configuration.Abstractions
        // - Microsoft.Extensions.DependencyInjection.Abstractions
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Registrar DataSources
            services.AddScoped<CursoDataSource>();

            // 2. Registrar Repositorios (Interfaz -> Implementación)
            services.AddScoped<ICursoRepository, CursoRepository>();

            // 3. Registrar Casos de Uso (Interfaz -> Implementación)
            services.AddScoped<IHorarioUseCase, HorarioUseCase>();
            services.AddScoped<IEconomiaUseCase, EconomiaUseCase>();
            services.AddScoped<INivelUseCase, NivelUseCase>();
            services.AddScoped<ICursoUseCase, CursoUseCase>();

            return services;
        }
    }
}
