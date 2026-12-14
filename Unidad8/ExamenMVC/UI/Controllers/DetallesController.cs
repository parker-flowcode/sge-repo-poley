using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class DetallesController : Controller
    {
        private readonly IMisionesAsignadasUseCase _useCase;

        public DetallesController(IMisionesAsignadasUseCase useCase)
        {
            _useCase = useCase;
        }

        // Muestra todos los detalles del candidato elegido en la primera vista
        [HttpGet]
        public IActionResult DetallesView(int idCandidato, int idMision = 0)
        {
            CandidatosDetallesDTO? detallesDTO = _useCase.getDetallesCandidato(idCandidato);
            if (detallesDTO == null)
            {
                return RedirectToAction("MisionesView", "Misiones");
            }

            DetallesModel model = new DetallesModel
            {
                Candidato = detallesDTO,
                IdMisionSeleccionada = idMision
            };

            return View("DetallesView", model);
        }
    }
}
