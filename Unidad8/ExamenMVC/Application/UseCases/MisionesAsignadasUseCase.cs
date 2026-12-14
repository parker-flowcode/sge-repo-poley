using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases
{
    public class MisionesAsignadasUseCase : IMisionesAsignadasUseCase
    {
        private readonly IRepositoryMisiones _repositoryMisiones;
        private readonly IRepositoryCandidatos _repositoryCandidatos;

        // Se inyectan las interfaces de Domain
        public MisionesAsignadasUseCase(
            IRepositoryMisiones repositoryMisiones,
            IRepositoryCandidatos repositoryCandidatos)
        {
            _repositoryMisiones = repositoryMisiones;
            _repositoryCandidatos = repositoryCandidatos;
        }

        // Nivel 1 y 2: candidatos del planeta Nevarro
        public List<Mision> getMisionesSencillas(string planeta)
        {
            if (!planeta.Equals("Nevarro", StringComparison.OrdinalIgnoreCase))
            {
                return new List<Mision>();
            }

            return _repositoryMisiones.getMisiones()
                .Where(m => m.dificultad == 1 || m.dificultad == 2)
                .ToList();
        }

        // Nivel 3: planeta Nevarro y mayores de 35 años
        public List<Mision> getMisionesNivelTres(int IdCandidato, string planeta)
        {
            var candidato = _repositoryCandidatos.getCandidatoById(IdCandidato);
            if (candidato == null)
            {
                return new List<Mision>();
            }

            int edad = CalcularEdad(candidato.fechaNac);
            if (!planeta.Equals("Nevarro", StringComparison.OrdinalIgnoreCase) || edad <= 35)
            {
                return new List<Mision>();
            }

            return _repositoryMisiones.getMisiones()
                .Where(m => m.dificultad == 3)
                .ToList();
        }

        // Nivel 4: planeta Mandalore y menores de 40 años
        public List<Mision> getMisionesNivelCuatro(int IdCandidato, string planeta)
        {
            var candidato = _repositoryCandidatos.getCandidatoById(IdCandidato);
            if (candidato == null)
            {
                return new List<Mision>();
            }

            int edad = CalcularEdad(candidato.fechaNac);
            if (!planeta.Equals("Mandalore", StringComparison.OrdinalIgnoreCase) || edad >= 40)
            {
                return new List<Mision>();
            }

            return _repositoryMisiones.getMisiones()
                .Where(m => m.dificultad == 4)
                .ToList();
        }

        // Nivel 5: planeta Mandalore y más de 40 años y menos de 55 años
        public List<Mision> getMisionesNivelCinco(int IdCandidato)
        {
            var candidato = _repositoryCandidatos.getCandidatoById(IdCandidato);
            if (candidato == null)
            {
                return new List<Mision>();
            }

            int edad = CalcularEdad(candidato.fechaNac);
            if (!candidato.planeta.Equals("Mandalore", StringComparison.OrdinalIgnoreCase) || edad <= 40 || edad >= 55)
            {
                return new List<Mision>();
            }

            return _repositoryMisiones.getMisiones()
                .Where(m => m.dificultad == 5)
                .ToList();
        }

        public List<Mision> getListadoMisiones()
        {
            return _repositoryMisiones.getMisiones();
        }

        public Mision? getMisionById(int idMision)
        {
            return _repositoryMisiones.getMisionById(idMision);
        }

        public List<MisionConCandidatoDTO> getCandidatosParaMision(int idMision)
        {
            var mision = _repositoryMisiones.getMisionById(idMision);
            if (mision == null)
            {
                return new List<MisionConCandidatoDTO>();
            }

            var candidatos = _repositoryCandidatos.getCandidatosByMision(idMision);
            var resultado = new List<MisionConCandidatoDTO>();

            foreach (var candidato in candidatos)
            {
                List<Mision> misionesAptas = mision.dificultad switch
                {
                    1 or 2 => getMisionesSencillas(candidato.planeta),
                    3 => getMisionesNivelTres(candidato.IdCandidato, candidato.planeta),
                    4 => getMisionesNivelCuatro(candidato.IdCandidato, candidato.planeta),
                    5 => getMisionesNivelCinco(candidato.IdCandidato),
                    _ => new List<Mision>()
                };

                if (misionesAptas.Any(m => m.IdMision == mision.IdMision))
                {
                    resultado.Add(new MisionConCandidatoDTO
                    {
                        idMisionSeleccionada = mision.IdMision,
                        IdCandidato = candidato.IdCandidato,
                        nombreCandidato = candidato.nombreCandidato,
                        apellidosCandidato = candidato.apellidosCandidato,
                        edad = CalcularEdad(candidato.fechaNac)
                    });
                }
            }

            return resultado;
        }

        public CandidatosDetallesDTO? getDetallesCandidato(int idCandidato)
        {
            var candidato = _repositoryCandidatos.getCandidatoById(idCandidato);
            if (candidato == null)
            {
                return null;
            }

            return new CandidatosDetallesDTO
            {
                IdCandidato = candidato.IdCandidato,
                nombreCandidato = candidato.nombreCandidato,
                apellidosCandidato = candidato.apellidosCandidato,
                direccion = candidato.direccion,
                planeta = candidato.planeta,
                frecuencia = candidato.frecuencia,
                fechaNac = candidato.fechaNac,
                precio = candidato.precio
            };
        }

        private static int CalcularEdad(DateTime fechaNac)
        {
            var hoy = DateTime.Today;
            int edad = hoy.Year - fechaNac.Year;
            if (fechaNac.Date > hoy.AddYears(-edad))
            {
                edad--;
            }
            return edad;
        }
    }
}
