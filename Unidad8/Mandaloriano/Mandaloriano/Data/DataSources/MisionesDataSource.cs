using Domain.Entities;

namespace Data.DataSources;

public sealed class MisionesDataSource
{
    private readonly List<Mision> _misiones =
    [
        new(1, "Misión 1", "Descripción de la misión 1", 100),
        new(2, "Misión 2", "Descripción de la misión 2", 200),
        new(3, "Misión 3", "Descripción de la misión 3", 300),
        new(4, "Misión 4", "Descripción de la misión 4", 400)
    ];

    public List<Mision> GetMisiones()
    {
        return _misiones.ToList();
    }
}