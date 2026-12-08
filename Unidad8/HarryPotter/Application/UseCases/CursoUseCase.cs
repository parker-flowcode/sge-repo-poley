using Application.DTOs;
using Application.Interfaces;
using Application.Mappers;
using Domain.Interfaces;

namespace Application.UseCases
{
    /// <summary>
    /// Caso de uso principal que coordina el listado de cursos y la consulta de detalles con sus comprobaciones.
    /// Devuelve DTOs ya mapeados para las vistas mediante CursoMapper.
    /// </summary>
    public class CursoUseCase : ICursoUseCase
    {
        private readonly ICursoRepository _cursoRepository;
        private readonly IHorarioUseCase _horarioUseCase;
        private readonly IEconomiaUseCase _economiaUseCase;
        private readonly INivelUseCase _nivelUseCase;

        // Inyectamos el repositorio y los casos de uso auxiliares por constructor
        public CursoUseCase(
            ICursoRepository cursoRepository,
            IHorarioUseCase horarioUseCase,
            IEconomiaUseCase economiaUseCase,
            INivelUseCase nivelUseCase)
        {
            _cursoRepository = cursoRepository;
            _horarioUseCase = horarioUseCase;
            _economiaUseCase = economiaUseCase;
            _nivelUseCase = nivelUseCase;
        }

        /// <summary>
        /// Devuelve el DTO del listado de cursos para rellenar el desplegable inicial.
        /// </summary>
        public CursoListadoDTO GetListadoCursos()
        {
            var cursos = _cursoRepository.GetListadoCursos();
            return CursoMapper.ToCursoListadoDTO(cursos);
        }

        /// <summary>
        /// Consulta un curso comprobando automáticamente horario, dinero y nivel de Harry.
        /// </summary>
        public CursoDetalleDTO ConsultarCurso(int? idCurso)
        {
            // 1. Control del horario (08:00 a 22:00)
            if (!_horarioUseCase.EstaEnHorarioPermitido())
            {
                return CursoMapper.ToAcademiaCerradaDTO(
                    "La Academia Hogwarts está cerrada. El horario de consulta es de 08:00 a 22:00");
            }

            // 2. Búsqueda del curso seleccionado (si llega null desde el enlace GET, toma el primero disponible)
            int idAConsultar = idCurso ?? _cursoRepository.GetListadoCursos().FirstOrDefault()?.IdCurso ?? 0;
            var curso = _cursoRepository.GetCursoById(idAConsultar);
            if (curso == null)
            {
                return CursoMapper.ToCursoNoEncontradoDTO();
            }

            // 3. Comprobación automática del dinero y del nivel mágico
            bool tieneDinero = _economiaUseCase.TieneSuficienteDinero(curso.Precio);
            bool cumpleNivel = _nivelUseCase.CumpleNivelMinimo(curso.NivelMinimo);

            string mensajeDinero = tieneDinero
                ? "¡Enhorabuena! Puedes realizar este curso"
                : "No tienes suficientes galeones para realizar este curso";

            string mensajeNivel = cumpleNivel
                ? "Tienes el nivel necesario para realizar este curso"
                : "No tienes el nivel suficiente para realizar este curso";

            // 4. Mapeamos la entidad Curso + validaciones al DTO específico de la vista Detalle
            return CursoMapper.ToCursoDetalleDTO(curso, tieneDinero, cumpleNivel, mensajeDinero, mensajeNivel);
        }
    }
}
