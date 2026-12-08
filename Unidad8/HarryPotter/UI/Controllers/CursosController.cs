using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UI.Models;

namespace UI.Controllers
{
    /// <summary>
    /// Controlador MVC que gestiona las vistas de consulta de cursos de la Academia Hogwarts.
    /// </summary>
    public class CursosController : Controller
    {
        private readonly ICursoUseCase _cursoUseCase;

        // Inyectamos el caso de uso por constructor
        public CursosController(ICursoUseCase cursoUseCase)
        {
            _cursoUseCase = cursoUseCase;
        }

        // 1. Primera vista: listado desplegable con los cursos disponibles
        [HttpGet]
        public IActionResult Index()
        {
            var dto = _cursoUseCase.GetListadoCursos();
            return View(dto);
        }

        // 2. Segunda vista (POST): recibe el curso seleccionado en el formulario y muestra sus detalles
        [HttpPost]
        public IActionResult Detalle(int idCurso)
        {
            var dto = _cursoUseCase.ConsultarCurso(idCurso);
            return View(dto);
        }

        // 3. Segunda vista (GET): permite acceder mediante enlace o botón directo a los detalles de un curso
        [HttpGet]
        public IActionResult Detalle(int? idCurso)
        {
            var dto = _cursoUseCase.ConsultarCurso(idCurso);
            return View(dto);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
