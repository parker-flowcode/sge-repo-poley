namespace Application.Interfaces
{
    // Contrato para comprobar si Harry cumple con el nivel mágico mínimo requerido
    public interface INivelUseCase
    {
        bool CumpleNivelMinimo(int nivelMinimoCurso);
    }
}
