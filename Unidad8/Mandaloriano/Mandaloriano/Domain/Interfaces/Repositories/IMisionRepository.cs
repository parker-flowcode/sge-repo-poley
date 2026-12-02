using Domain.Entities;

namespace Domain.Interfaces.Repositories;

public interface IMisionRepository
{
    List<Mision> GetListadoMisiones();
    Mision? GetMisionById(int idMision);
}
