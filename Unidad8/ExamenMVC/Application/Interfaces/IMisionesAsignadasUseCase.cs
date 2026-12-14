using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IMisionesAsignadasUseCase
    {
        // Misiones sencillas (nivel 1 y 2), teniendo en cuenta el planeta del candidato (Nevarro)
        List<Mision> getMisionesSencillas(string planeta);

        // Misiones de nivel 3, teniendo en cuenta la edad (> 35) y el planeta (Nevarro)
        List<Mision> getMisionesNivelTres(int IdCandidato, string planeta);

        // Misiones de nivel 4, teniendo en cuenta la edad (< 40) y el planeta (Mandalore)
        List<Mision> getMisionesNivelCuatro(int IdCandidato, string planeta);

        // Misiones de nivel 5, teniendo en cuenta la edad (> 40 y < 55) y el planeta (Mandalore)
        List<Mision> getMisionesNivelCinco(int IdCandidato);

        // Métodos de apoyo para las vistas de Misiones y Detalles
        List<Mision> getListadoMisiones();
        Mision? getMisionById(int idMision);
        List<MisionConCandidatoDTO> getCandidatosParaMision(int idMision);
        CandidatosDetallesDTO? getDetallesCandidato(int idCandidato);
    }
}
