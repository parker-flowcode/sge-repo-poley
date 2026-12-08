using Data.DataSources;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class DeporteRepository : IDeporteRepository
    {
        private readonly DeporteDataSource _dataSource;

        // Inyectamos el DataSource por constructor
        public DeporteRepository(DeporteDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public List<Deporte> GetListadoDeportes()
        {
            return _dataSource.GetListadoDeportes();
        }

        public Deporte? GetDeporteById(int idDeporte)
        {
            return _dataSource.GetListadoDeportes()
                              .FirstOrDefault(d => d.IdDeporte == idDeporte);
        }
    }
}