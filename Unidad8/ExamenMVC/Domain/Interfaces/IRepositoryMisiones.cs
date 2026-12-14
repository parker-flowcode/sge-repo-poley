using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRepositoryMisiones
    {
        List<Mision> getMisiones();
        Mision? getMisionById(int IdMision);
    }
}
