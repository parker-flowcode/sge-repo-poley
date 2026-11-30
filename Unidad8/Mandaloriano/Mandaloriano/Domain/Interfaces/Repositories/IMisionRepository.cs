using Domain.Entities;

namespace Domain.Interfaces.Repositories;

public interface IMisionRepository
{
    IReadOnlyList<Mision> ObtenerMisiones();
    Mision? ObtenerMisionPorId(int id);
}
