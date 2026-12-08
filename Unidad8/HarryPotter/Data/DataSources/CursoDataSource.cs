using Domain.Entities;

namespace Data.DataSources
{
    // Simula la tabla de Cursos de la base de datos en memoria
    public class CursoDataSource
    {
        private readonly List<Curso> _cursos = new List<Curso>
        {
            new Curso(
                1,
                "Pociones",
                "Aprende a elaborar pociones mágicas para curar heridas y mejorar tus habilidades.",
                4,
                3,
                300),
            new Curso(
                2,
                "Defensa contra las Artes Oscuras",
                "Aprende a protegerte de hechizos peligrosos y criaturas oscuras.",
                6,
                7,
                600),
            new Curso(
                3,
                "Encantamientos",
                "Aprende a realizar hechizos para modificar las propiedades de los objetos.",
                3,
                2,
                200),
            new Curso(
                4,
                "Transformaciones",
                "Aprende a transformar objetos y seres vivos mediante la magia.",
                5,
                5,
                450),
            new Curso(
                5,
                "Herbología",
                "Aprende a cuidar y utilizar plantas mágicas con diferentes propiedades.",
                2,
                1,
                150)
        };

        /// <summary>
        /// Devuelve el listado completo de cursos almacenados en memoria.
        /// </summary>
        public List<Curso> GetListadoCursos()
        {
            return _cursos;
        }
    }
}
