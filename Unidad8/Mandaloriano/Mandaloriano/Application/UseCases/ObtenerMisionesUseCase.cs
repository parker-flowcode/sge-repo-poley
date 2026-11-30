using Application.DTOs;
using Application.Interfaces.UseCases;
using Domain.Interfaces.Repositories;

namespace Application.UseCases;

public sealed class ObtenerMisionesUseCase(
    IMisionRepository repository,
    IEstaEnHorarioPermitidoUseCase horarioUseCase) : IObtenerMisionesUseCase
{
    public IReadOnlyList<MisionDto> Ejecutar()
    {
        if (!horarioUseCase.Ejecutar())
        {
            return [];
        }

        return repository.ObtenerMisiones()
            .Select(mision => new MisionDto(
                mision.Id,
                mision.Titulo,
                mision.Descripcion,
                mision.Recompensa))
            .ToList();
    }
}
