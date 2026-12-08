namespace Application.Interfaces
{
    // Contrato para comprobar si Harry dispone de suficientes galeones para el curso
    public interface IEconomiaUseCase
    {
        bool TieneSuficienteDinero(int precioCurso);
    }
}
