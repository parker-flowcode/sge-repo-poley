using Application.DTOs;
using Application.Interfaces.UseCases;
using Domain.Interfaces.Repositories;

namespace Application.UseCases;

public sealed class ObtenerMisionPorIdUseCase(
    IMisionRepository repository,
    IEstaEnHorarioPermitidoUseCase horarioUseCase) : IObtenerMisionPorIdUseCase
{
    public MisionDto? Ejecutar(int id)
    {
        if (!horarioUseCase.Ejecutar())
        {
            return null;
        }

        var mision = repository.GetMisionById(id);

        return mision is null
            ? null
            : new MisionDto(
                 mision.IdMision,
                mision.Titulo,
                mision.Descripcion,
                mision.Recompensa);
    }
}
