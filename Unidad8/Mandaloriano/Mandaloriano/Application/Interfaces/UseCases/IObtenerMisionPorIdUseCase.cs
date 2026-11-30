using Application.DTOs;

namespace Application.Interfaces.UseCases;

public interface IObtenerMisionPorIdUseCase
{
    MisionDto? Ejecutar(int id);
}
