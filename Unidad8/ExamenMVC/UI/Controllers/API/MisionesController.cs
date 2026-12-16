using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class MisionesController : ControllerBase
    {
        private readonly IMisionesAsignadasUseCase _useCase;

        public MisionesController(IMisionesAsignadasUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                List<Mision> listadoMisiones = _useCase.getListadoMisiones();
                return listadoMisiones.Count == 0 ? NoContent() : Ok(listadoMisiones);
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            try
            {
                Mision? mision = _useCase.getMisionById(id);
                return mision is null ? NotFound() : Ok(mision);
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpGet("{id:int}/candidatos")]
        public IActionResult GetCandidatos(int id)
        {
            try
            {
                if (_useCase.getMisionById(id) is null)
                {
                    return NotFound();
                }

                List<MisionConCandidatoDTO> candidatos = _useCase.getCandidatosParaMision(id);
                return candidatos.Count == 0 ? NoContent() : Ok(candidatos);
            }
            catch
            {
                return BadRequest();
            }
        }
    }
}
