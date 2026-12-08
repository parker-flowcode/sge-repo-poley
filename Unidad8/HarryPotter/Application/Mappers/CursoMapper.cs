using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers
{
    /// <summary>
    /// Mapper estático encargado de transformar entidades de Domain en DTOs específicos para cada vista.
    /// Garantiza que ninguna entidad de Domain llegue directamente a las vistas Razor.
    /// </summary>
    public static class CursoMapper
    {
        /// <summary>
        /// Transforma el listado de entidades Curso al DTO de la primera vista.
        /// </summary>
        public static CursoListadoDTO ToCursoListadoDTO(List<Curso> cursos)
        {
            var opciones = cursos
                .Select(c => new CursoOpcionDTO
                {
                    IdCurso = c.IdCurso,
                    Nombre = c.Nombre
                })
                .ToList();

            return new CursoListadoDTO
            {
                TituloAcademia = "Academia de Magia Hogwarts",
                Cursos = opciones,
                IdCursoSeleccionado = opciones.FirstOrDefault()?.IdCurso ?? 0
            };
        }

        /// <summary>
        /// Transforma la entidad Curso junto con las validaciones en el DTO de la segunda vista.
        /// </summary>
        public static CursoDetalleDTO ToCursoDetalleDTO(
            Curso curso,
            bool tieneDinero,
            bool cumpleNivel,
            string mensajeDinero,
            string mensajeNivel)
        {
            bool puedeRealizar = tieneDinero && cumpleNivel;

            string mensajeFinal = puedeRealizar
                ? "Cumples con los galeones y el nivel mágico requeridos: puedes inscribirte en este curso."
                : "No cumples todos los requisitos (dinero y nivel mágico) para realizar este curso.";

            return new CursoDetalleDTO
            {
                AcademiaCerrada = false,
                CursoEncontrado = true,
                Nombre = curso.Nombre,
                Descripcion = curso.Descripcion,
                Duracion = $"{curso.Duracion} horas",
                NivelMinimo = curso.NivelMinimo,
                Precio = $"{curso.Precio} galeones",
                TieneSuficienteDinero = tieneDinero,
                MensajeDinero = mensajeDinero,
                CumpleNivel = cumpleNivel,
                MensajeNivel = mensajeNivel,
                PuedeRealizarCurso = puedeRealizar,
                MensajeFinal = mensajeFinal
            };
        }

        /// <summary>
        /// Construye el DTO de respuesta cuando la Academia Hogwarts está fuera de horario.
        /// </summary>
        public static CursoDetalleDTO ToAcademiaCerradaDTO(string mensajeHorario)
        {
            return new CursoDetalleDTO
            {
                AcademiaCerrada = true,
                CursoEncontrado = false,
                MensajeHorario = mensajeHorario
            };
        }

        /// <summary>
        /// Construye el DTO de respuesta cuando no se encuentra el curso solicitado.
        /// </summary>
        public static CursoDetalleDTO ToCursoNoEncontradoDTO()
        {
            return new CursoDetalleDTO
            {
                AcademiaCerrada = false,
                CursoEncontrado = false
            };
        }
    }
}
