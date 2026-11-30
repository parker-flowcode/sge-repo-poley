using Application.Interfaces.UseCases;
using Mandaloriano.Models;
using Mandaloriano.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Mandaloriano.Controllers
{
    public class HomeController : Controller
    {
        private readonly IObtenerMisionesUseCase _obtenerMisionesUseCase;
        private readonly IObtenerMisionPorIdUseCase _obtenerMisionPorIdUseCase;
        private readonly IEstaEnHorarioPermitidoUseCase _estaEnHorarioPermitidoUseCase;

        public HomeController(
            IObtenerMisionesUseCase obtenerMisionesUseCase,
            IObtenerMisionPorIdUseCase obtenerMisionPorIdUseCase,
            IEstaEnHorarioPermitidoUseCase estaEnHorarioPermitidoUseCase)
        {
            _obtenerMisionesUseCase = obtenerMisionesUseCase;
            _obtenerMisionPorIdUseCase = obtenerMisionPorIdUseCase;
            _estaEnHorarioPermitidoUseCase = estaEnHorarioPermitidoUseCase;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = CrearModeloInicial();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(MisionesViewModel model)
        {
            model.EsHorarioPermitido = _estaEnHorarioPermitidoUseCase.Ejecutar();

            if (!model.EsHorarioPermitido)
            {
                model.ListaMisiones = [];
                model.MisionSeleccionada = null;
                model.MensajeRestriccion = MensajeHorario();

                return View(model);
            }

            model.ListaMisiones = _obtenerMisionesUseCase.Ejecutar();
            model.MisionSeleccionada = model.MisionSeleccionadaId.HasValue
                ? _obtenerMisionPorIdUseCase.Ejecutar(model.MisionSeleccionadaId.Value)
                : null;

            return View(model);
        }

        private MisionesViewModel CrearModeloInicial()
        {
            var horarioPermitido = _estaEnHorarioPermitidoUseCase.Ejecutar();

            return new MisionesViewModel
            {
                EsHorarioPermitido = horarioPermitido,
                ListaMisiones = horarioPermitido ? _obtenerMisionesUseCase.Ejecutar() : [],
                MensajeRestriccion = horarioPermitido ? null : MensajeHorario()
            };
        }

        private static string MensajeHorario()
        {
            return "Mando, debes descansar y volver a intentarlo a las 8:00 de la mañana.";
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
