using Application.DTOs;

namespace Application.Interfaces
{
    // Contrato principal para obtener los DTOs de listado y consulta de cursos
    public interface ICursoUseCase
    {
        CursoListadoDTO GetListadoCursos();
        CursoDetalleDTO ConsultarCurso(int? idCurso);
    }
}
