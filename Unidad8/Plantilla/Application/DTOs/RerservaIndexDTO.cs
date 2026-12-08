using Domain.Entities;

namespace Application.DTOs
{
    public class ReservaIndexDTO
    {
        public List<Deporte> Deportes { get; set; } = new List<Deporte>();
        public List<Pista> Pistas { get; set; } = new List<Pista>();
        public int IdDeporteSeleccionado { get; set; }
        public bool EstaCerrado { get; set; }
    }
}