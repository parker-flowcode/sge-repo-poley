using Application.Interfaces;

namespace Application.UseCases
{
    /// <summary>
    /// Caso de uso encargado de comprobar si Harry dispone de suficientes galeones.
    /// </summary>
    public class EconomiaUseCase : IEconomiaUseCase
    {
        // REGLA DE NEGOCIO: Harry dispone de 750 galeones
        private const int GaleonesHarry = 750;

        public bool TieneSuficienteDinero(int precioCurso)
        {
            return precioCurso <= GaleonesHarry;
        }
    }
}
