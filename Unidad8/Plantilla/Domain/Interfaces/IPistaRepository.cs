using Domain.Entities;

namespace Domain.Interfaces
{
    // Contrato que implementará PistaRepository en la capa Data
    public interface IPistaRepository
    {
        List<Pista> GetPistasByDeporte(int idDeporte);
        Pista? GetPistaById(int idPista);
    }
}