using Application.DTOs;

namespace Application.Interfaces
{
    public interface IReservaIndexUseCase
    {
        // Parámetro opcional: si es 0 (GET) no filtra pistas; si > 0 (POST) trae las pistas de ese deporte
        ReservaIndexDTO GetDatosIndex(int idDeporte = 0);
    }
}