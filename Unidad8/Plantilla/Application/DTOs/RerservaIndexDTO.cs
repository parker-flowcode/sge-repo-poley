using Domain.Entities;

namespace Application.DTOs
{
    // DTO que transporta los datos desde el Caso de Uso hasta la vista Index
    public class ReservaIndexDTO
    {
        public List<Deporte> Deportes { get; }
        public List<Pista> Pistas { get; }
        public int IdDeporteSeleccionado { get; }
        public bool EstaCerrado { get; }

        // Constructor 1: Cuando el club está cerrado (regla de horario)
        public ReservaIndexDTO(bool estaCerrado)
        {
            EstaCerrado = estaCerrado;
            Deportes = new List<Deporte>();
            Pistas = new List<Pista>();
        }

        // Constructor 2: Primera carga de la vista (GET), sin deporte seleccionado aún
        public ReservaIndexDTO(List<Deporte> deportes)
        {
            Deportes = deportes;
            Pistas = new List<Pista>();
            IdDeporteSeleccionado = 0;
            EstaCerrado = false;
        }

        // Constructor 3: Tras pulsar "Ver pistas" (POST), con deporte seleccionado y sus pistas
        public ReservaIndexDTO(List<Deporte> deportes, List<Pista> pistas, int idDeporteSeleccionado)
        {
            Deportes = deportes;
            Pistas = pistas;
            IdDeporteSeleccionado = idDeporteSeleccionado;
            EstaCerrado = false;
        }
    }
}