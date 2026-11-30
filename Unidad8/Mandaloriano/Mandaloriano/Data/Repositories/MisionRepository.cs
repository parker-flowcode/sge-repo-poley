using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories;

public sealed class MisionRepository : IMisionRepository
{
    private static readonly IReadOnlyList<Mision> Misiones =
    [
        new Mision
        {
            Id = 1,
            Titulo = "Rescate de Baby Yoda",
            Descripcion = "Debes hacerte con Grogu y llevárselo a Luke SkyWalker para su entrenamiento.",
            Recompensa = 5000
        },
        new Mision
        {
            Id = 2,
            Titulo = "Recuperar armadura Beskar",
            Descripcion = "Tu armadura de Beskar ha sido robada. Debes encontrarla.",
            Recompensa = 2000
        },
        new Mision
        {
            Id = 3,
            Titulo = "Planeta Sorgon",
            Descripcion = "Debes llevar a un niño de vuelta a su planeta natal Sorgon.",
            Recompensa = 500
        },
        new Mision
        {
            Id = 4,
            Titulo = "Renacuajos",
            Descripcion = "Debes llevar a una Dama Rana y sus huevos de Tatooine a la luna del estuario Trask, donde su esposo fertilizará los huevos.",
            Recompensa = 500
        }
    ];

    public IReadOnlyList<Mision> ObtenerMisiones() => Misiones;

    public Mision? ObtenerMisionPorId(int id) =>
        Misiones.FirstOrDefault(mision => mision.Id == id);
}
