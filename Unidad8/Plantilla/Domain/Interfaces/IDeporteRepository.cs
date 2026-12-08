using Domain.Entities;

namespace Domain.Interfaces
{
    // Contrato que implementará DeporteRepository en la capa Data
    public interface IDeporteRepository
    {
        List<Deporte> GetListadoDeportes();
        Deporte? GetDeporteById(int idDeporte);
    }
}