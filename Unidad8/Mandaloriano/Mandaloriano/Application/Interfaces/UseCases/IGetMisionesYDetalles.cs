using Application.DTOs;

namespace Application.Interfaces.UseCases;

public interface IGetMisionesYDetalles
{
    IReadOnlyList<MisionDto> Ejecutar();
}
