using Data.DataSources;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly CursoDataSource _dataSource;

        // Inyectamos el DataSource por constructor
        public CursoRepository(CursoDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        /// <summary>
        /// Obtiene todos los cursos disponibles.
        /// </summary>
        public List<Curso> GetListadoCursos()
        {
            return _dataSource.GetListadoCursos();
        }

        /// <summary>
        /// Busca un curso concreto por su identificador o devuelve null si no existe.
        /// </summary>
        public Curso? GetCursoById(int idCurso)
        {
            return _dataSource.GetListadoCursos()
                              .FirstOrDefault(c => c.IdCurso == idCurso);
        }
    }
}
