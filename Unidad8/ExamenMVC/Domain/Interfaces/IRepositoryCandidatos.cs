using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRepositoryCandidatos
    {
        List<Candidato> getCandidatos();
        Candidato? getCandidatoById(int IdCandidato);
        List<Candidato> getCandidatosByMision(int IdMision);
    }
}
