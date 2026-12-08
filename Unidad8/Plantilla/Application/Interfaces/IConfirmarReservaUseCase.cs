using Application.DTOs;

namespace Application.Interfaces
{
    public interface IConfirmarReservaUseCase
    {
        ConfirmacionReservaDTO ConfirmarReserva(SolicitudReservaDTO solicitud);
    }
}