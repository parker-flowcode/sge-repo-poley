using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.UseCases
{
    public class ReservaIndexUseCase : IReservaIndexUseCase
    {
        private readonly IDeporteRepository _deporteRepository;
        private readonly IPistaRepository _pistaRepository;

        // Inyectamos ambos repositorios por constructor
        public ReservaIndexUseCase(IDeporteRepository deporteRepository, IPistaRepository pistaRepository)
        {
            _deporteRepository = deporteRepository;
            _pistaRepository = pistaRepository;
        }

        public ReservaIndexDTO GetDatosIndex(int idDeporte = 0)
        {
            // REGLA DE NEGOCIO: Cerrado de 22:00 a 07:00
            int horaActual = DateTime.Now.Hour;
            if (horaActual >= 22 || horaActual < 7)
            {
                return new ReservaIndexDTO { EstaCerrado = true };
            }

            var deportes = _deporteRepository.GetListadoDeportes();

            if (idDeporte == 0)
            {
                return new ReservaIndexDTO
                {
                    Deportes = deportes
                };
            }

            var pistas = _pistaRepository.GetPistasByDeporte(idDeporte);
            return new ReservaIndexDTO
            {
                Deportes = deportes,
                Pistas = pistas,
                IdDeporteSeleccionado = idDeporte
            };
        }
    }
}