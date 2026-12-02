using Application.DTOs;
using Application.Interfaces.UseCases;
using Domain.Interfaces.Repositories;

namespace Application.UseCases;

public sealed class GetMisionesYDetalles(
    IMisionRepository repository,
    IEstaEnHorarioPermitidoUseCase horarioUseCase) : IGetMisionesYDetalles
{
    public IReadOnlyList<MisionDto> Ejecutar()
    {
        if (!horarioUseCase.Ejecutar())
        {
            return [];
        }

        return repository.GetListadoMisiones()
            .Select(mision => new MisionDto(
                mision.IdMision,
                mision.Titulo,
                mision.Descripcion,
                mision.Recompensa))
            .ToList();
    }
}
