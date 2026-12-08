using Domain.Entities;

namespace Domain.Interfaces
{
    // Contrato que implementará CursoRepository en la capa Data
    public interface ICursoRepository
    {
        List<Curso> GetListadoCursos();
        Curso? GetCursoById(int idCurso);
    }
}
