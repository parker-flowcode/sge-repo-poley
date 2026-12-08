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
            services.AddScoped<DeporteDataSource>();
            services.AddScoped<PistaDataSource>();

            // 2. Registrar Repositorios (Interfaz -> Implementación)
            services.AddScoped<IDeporteRepository, DeporteRepository>();
            services.AddScoped<IPistaRepository, PistaRepository>();

            // 3. Registrar Casos de Uso (Interfaz -> Implementación)
            services.AddScoped<IReservaIndexUseCase, ReservaIndexUseCase>();
            services.AddScoped<IConfirmarReservaUseCase, ConfirmarReservaUseCase>();

            return services;
        }
    }
}