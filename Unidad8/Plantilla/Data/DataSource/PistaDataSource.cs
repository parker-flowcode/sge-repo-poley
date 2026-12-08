using Domain.Entities;

namespace Data.DataSources
{
    // Simula la tabla de Pistas de la base de datos en memoria
    public class PistaDataSource
    {
        private readonly List<Pista> _pistas = new List<Pista>
        {
            new Pista(1, "Pista Central Cristal", "Pista panorámica techada con iluminación LED.", 16, 1),
            new Pista(2, "Pista Exterior 2", "Pista de muro al aire libre con césped azul.", 12, 1),
            new Pista(3, "Pista Tierra Batida", "Superficie profesional de arcilla, requiere calzado adecuado.", 14, 2),
            new Pista(4, "Pista Rápida Norte", "Superficie de resina acrílica de bote rápido.", 10, 2),
            new Pista(5, "Campo A (Césped Artificial)", "Campo reglamentario con banquillos cubiertos.", 45, 3)
        };

        public List<Pista> GetListadoPistas()
        {
            return _pistas;
        }
    }
}