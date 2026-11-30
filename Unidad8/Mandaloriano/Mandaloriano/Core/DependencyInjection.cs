using Application.Interfaces.UseCases;
using Application.UseCases;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class DependencyInjection
{
    public static IServiceCollection AddMandalorianoServices(this IServiceCollection services)
    {
        services.AddSingleton<IMisionRepository, MisionRepository>();
        services.AddScoped<IEstaEnHorarioPermitidoUseCase, EstaEnHorarioPermitidoUseCase>();
        services.AddScoped<IObtenerMisionesUseCase, ObtenerMisionesUseCase>();
        services.AddScoped<IObtenerMisionPorIdUseCase, ObtenerMisionPorIdUseCase>();

        return services;
    }
}
