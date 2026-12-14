using Application.DTOs;
using Domain.Entities;

namespace UI.Models
{
    public class MisionesModel
    {
        public List<Mision> Misiones { get; set; } = new List<Mision>();
        public List<MisionConCandidatoDTO> Candidatos { get; set; } = new List<MisionConCandidatoDTO>();
        public int IdMisionSeleccionada { get; set; }
        public Mision? MisionSeleccionada { get; set; }
    }
}
