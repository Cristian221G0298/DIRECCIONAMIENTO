using DIRECCIONAMIENTO.DTOs;
using DIRECCIONAMIENTO.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DIRECCIONAMIENTO.Controllers
{
    [ApiController]
    [Route("api/direccionamiento")]
    public class DireccionamientoController(DireccionamientoService service) : ControllerBase
    {
        DireccionamientoService service = service;

        [HttpGet]
        public IActionResult Get()
        {
            var ej = service.ObtenerEjercicio();

            return Ok(new { ej.ejercicio, ej.resultado });
        }

        [HttpPost]
        public IActionResult Post(RespuestaDTO dto)
        {
            bool correcto = service.ValidarRespuesta(dto.Respuesta, dto.Resultado ?? "");
            return Ok(new { correcto });
        }
    }

}
