using Domain.Entities;
using Domain.Interfaces.Repositories;
using Data.DataSources;

namespace Data.Repositories;

public sealed class MisionRepository : IMisionRepository
{
    private readonly MisionesDataSource _dataSource;

    public MisionRepository(MisionesDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public List<Mision> GetListadoMisiones()
    {
        return _dataSource.GetMisiones();
    }

    public Mision? GetMisionById(int idMision)
    {
        return _dataSource.GetMisiones().FirstOrDefault(mision => mision.IdMision == idMision);
    }
}
