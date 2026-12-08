using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IReservaIndexUseCase _indexUseCase;
        private readonly IConfirmarReservaUseCase _confirmarUseCase;

        // Inyectamos los Casos de Uso por constructor
        public HomeController(
            IReservaIndexUseCase indexUseCase,
            IConfirmarReservaUseCase confirmarUseCase)
        {
            _indexUseCase = indexUseCase;
            _confirmarUseCase = confirmarUseCase;
        }

        // 1. Carga inicial de la vista (sin deporte seleccionado)
        [HttpGet]
        public IActionResult Index()
        {
            var dto = _indexUseCase.GetDatosIndex();
            return View(dto);
        }

        // 2. Recibe el idDeporte al pulsar "Ver pistas" y devuelve la misma vista con las pistas filtradas
        [HttpPost]
        public IActionResult Index(int idDeporte)
        {
            var dto = _indexUseCase.GetDatosIndex(idDeporte);
            return View(dto);
        }

        // 3. Recibe el formulario completo por Model Binding y muestra la segunda vista
        [HttpPost]
        public IActionResult Confirmacion(SolicitudReservaDTO solicitud)
        {
            var resumen = _confirmarUseCase.ConfirmarReserva(solicitud);
            return View(resumen);
        }
    }
}