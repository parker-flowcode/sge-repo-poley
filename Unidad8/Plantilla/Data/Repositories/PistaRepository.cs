using Data.DataSources;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class PistaRepository : IPistaRepository
    {
        private readonly PistaDataSource _dataSource;

        // Inyectamos el DataSource por constructor
        public PistaRepository(PistaDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public List<Pista> GetPistasByDeporte(int idDeporte)
        {
            return _dataSource.GetListadoPistas()
                              .Where(p => p.IdDeporte == idDeporte)
                              .ToList();
        }

        public Pista? GetPistaById(int idPista)
        {
            return _dataSource.GetListadoPistas()
                              .FirstOrDefault(p => p.IdPista == idPista);
        }
    }
}