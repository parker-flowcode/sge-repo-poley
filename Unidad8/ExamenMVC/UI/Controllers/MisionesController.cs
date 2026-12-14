using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class MisionesController : Controller
    {
        private readonly IMisionesAsignadasUseCase _useCase;

        public MisionesController(IMisionesAsignadasUseCase useCase)
        {
            _useCase = useCase;
        }

        // Carga inicial de la vista (o vuelta desde detalles manteniendo la misión elegida)
        [HttpGet]
        public IActionResult MisionesView(int? idMision)
        {
            int misionId = idMision ?? 0;
            MisionesModel model = ConstruirModelo(misionId);
            return View("MisionesView", model);
        }

        // Recibe la misión seleccionada al pulsar "Ver candidatos"
        [HttpPost]
        public IActionResult MisionesView(int idMision)
        {
            MisionesModel model = ConstruirModelo(idMision);
            return View("MisionesView", model);
        }

        private MisionesModel ConstruirModelo(int idMision)
        {
            List<Mision> listadoMisiones = _useCase.getListadoMisiones();
            List<MisionConCandidatoDTO> candidatos = idMision > 0
                ? _useCase.getCandidatosParaMision(idMision)
                : new List<MisionConCandidatoDTO>();

            return new MisionesModel
            {
                Misiones = listadoMisiones,
                Candidatos = candidatos,
                IdMisionSeleccionada = idMision,
                MisionSeleccionada = idMision > 0 ? _useCase.getMisionById(idMision) : null
            };
        }
    }
}
