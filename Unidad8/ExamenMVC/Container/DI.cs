using Application.Interfaces;
using Application.UseCases;
using Data.Repositories;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Registrar Repositorios (Interfaz -> Implementación)
            services.AddScoped<IRepositoryMisiones, RepositoryMisiones>();
            services.AddScoped<IRepositoryCandidatos, RepositoryCandidatos>();

            // 2. Registrar Caso de Uso (Interfaz -> Implementación)
            services.AddScoped<IMisionesAsignadasUseCase, MisionesAsignadasUseCase>();

            return services;
        }
    }
}
