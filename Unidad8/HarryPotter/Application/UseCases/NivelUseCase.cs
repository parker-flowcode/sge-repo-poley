using Application.Interfaces;

namespace Application.UseCases
{
    /// <summary>
    /// Caso de uso encargado de comprobar si Harry tiene el nivel mágico requerido por el curso.
    /// </summary>
    public class NivelUseCase : INivelUseCase
    {
        // REGLA DE NEGOCIO: Harry tiene actualmente un nivel mágico de 5
        private const int NivelMagicoHarry = 5;

        public bool CumpleNivelMinimo(int nivelMinimoCurso)
        {
            return NivelMagicoHarry >= nivelMinimoCurso;
        }
    }
}
