using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class RepositoryCandidatos : IRepositoryCandidatos
    {
        private readonly List<Candidato> _candidatos = new List<Candidato>
        {
            // Nevarro, > 35 años (apto para niveles 1, 2 y 3)
            new Candidato(1, "Din", "Djarin", "Bahía de Atraque 4, Nevarro", "Nevarro", "54567686", new DateTime(1985, 11, 10), 5000),
            // Nevarro, <= 35 años (apto solo para niveles 1 y 2)
            new Candidato(2, "Paz", "Vizsla", "Sector Forja 2, Nevarro", "Nevarro", "54567112", new DateTime(1996, 5, 14), 4200),
            // Nevarro, > 35 años (apto para niveles 1, 2 y 3)
            new Candidato(3, "Greef", "Karga", "Plaza Central 1, Nevarro", "Nevarro", "54567990", new DateTime(1975, 3, 22), 4800),
            // Mandalore, < 40 años (apto para nivel 4)
            new Candidato(4, "Sabine", "Wren", "Torre Krownest 7, Mandalore", "Mandalore", "61234001", new DateTime(1995, 8, 19), 6000),
            // Mandalore, < 40 años (apto para nivel 4)
            new Candidato(5, "Koska", "Reeves", "Distrito Sundari 12, Mandalore", "Mandalore", "61234555", new DateTime(1992, 2, 8), 5500),
            // Mandalore, > 40 y < 55 años (apto para nivel 5)
            new Candidato(6, "Bo-Katan", "Kryze", "Ciudadela Real 1, Mandalore", "Mandalore", "61234999", new DateTime(1980, 6, 30), 8500),
            // Mandalore, > 40 y < 55 años (apto para nivel 5)
            new Candidato(7, "Axe", "Woves", "Cuartel Búho Nocturno 9, Mandalore", "Mandalore", "61234888", new DateTime(1978, 9, 15), 7200),
            // Mandalore, >= 55 años (no cumple nivel 4 ni nivel 5)
            new Candidato(8, "Fenn", "Rau", "Concord Dawn 3, Mandalore", "Mandalore", "61234777", new DateTime(1965, 1, 10), 9000)
        };

        public List<Candidato> getCandidatos()
        {
            return _candidatos;
        }

        public Candidato? getCandidatoById(int IdCandidato)
        {
            return _candidatos.FirstOrDefault(c => c.IdCandidato == IdCandidato);
        }

        public List<Candidato> getCandidatosByMision(int IdMision)
        {
            // Devuelve los candidatos disponibles para que el caso de uso aplique las reglas de negocio
            return _candidatos;
        }
    }
}
