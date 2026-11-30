using Application.Interfaces.UseCases;

namespace Application.UseCases;

public sealed class EstaEnHorarioPermitidoUseCase : IEstaEnHorarioPermitidoUseCase
{
    public bool Ejecutar()
    {
        return DateTime.Now.Hour >= 8;
    }
}
