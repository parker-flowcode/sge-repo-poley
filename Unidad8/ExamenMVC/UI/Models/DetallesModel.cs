using Application.DTOs;

namespace UI.Models
{
    public class DetallesModel
    {
        public CandidatosDetallesDTO Candidato { get; set; } = new CandidatosDetallesDTO();
        public int IdMisionSeleccionada { get; set; }
    }
}
