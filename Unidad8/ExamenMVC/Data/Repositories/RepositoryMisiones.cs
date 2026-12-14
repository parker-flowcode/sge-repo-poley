using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class RepositoryMisiones : IRepositoryMisiones
    {
        private readonly List<Mision> _misiones = new List<Mision>
        {
            new Mision(1, "Custodiar un cargamento de Beskar en la cantina", 1),
            new Mision(2, "Escoltar suministros por las calles de Nevarro", 2),
            new Mision(3, "Infiltración en la base imperial de Nevarro", 3),
            new Mision(4, "Reconocimiento en las minas de Mandalore", 4),
            new Mision(5, "Rescate en la Gran Fragua de Mandalore", 5)
        };

        public List<Mision> getMisiones()
        {
            return _misiones;
        }

        public Mision? getMisionById(int IdMision)
        {
            return _misiones.FirstOrDefault(m => m.IdMision == IdMision);
        }
    }
}
