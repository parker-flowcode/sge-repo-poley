using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.UseCases
{
    public class ConfirmarReservaUseCase : IConfirmarReservaUseCase
    {
        private readonly IPistaRepository _pistaRepository;
        private readonly IDeporteRepository _deporteRepository;

        public ConfirmarReservaUseCase(IPistaRepository pistaRepository, IDeporteRepository deporteRepository)
        {
            _pistaRepository = pistaRepository;
            _deporteRepository = deporteRepository;
        }

        public ConfirmacionReservaDTO ConfirmarReserva(SolicitudReservaDTO solicitud)
        {
            // Buscamos la pista elegida y su deporte correspondiente
            var pista = _pistaRepository.GetPistaById(solicitud.IdPista);
            var deporte = _deporteRepository.GetDeporteById(pista!.IdDeporte);

            // REGLA DE NEGOCIO: Cálculo del precio total
            double precioTotal = pista.PrecioHora * solicitud.Horas;

            return new ConfirmacionReservaDTO
            {
                NombreSocio = solicitud.NombreSocio,
                NombreDeporte = deporte!.Nombre,
                NombrePista = pista.Nombre,
                DescripcionPista = pista.Descripcion,
                Horas = solicitud.Horas,
                PrecioTotal = precioTotal
            };
        }
    }
}