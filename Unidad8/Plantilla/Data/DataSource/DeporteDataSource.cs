using Domain.Entities;

namespace Data.DataSources
{
    // Simula la tabla de Deportes de la base de datos en memoria
    public class DeporteDataSource
    {
        private readonly List<Deporte> _deportes = new List<Deporte>
        {
            new Deporte(1, "Pádel"),
            new Deporte(2, "Tenis"),
            new Deporte(3, "Fútbol 7")
        };

        public List<Deporte> GetListadoDeportes()
        {
            return _deportes;
        }
    }
}