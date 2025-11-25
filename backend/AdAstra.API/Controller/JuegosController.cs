using Microsoft.AspNetCore.Mvc;
using AdAstra.Infrastructure.Data;

namespace AdAstra.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JuegosController : ControllerBase
    {
        // GET: api/juegos
        [HttpGet]
        public IActionResult GetTodos()
        {
            return Ok(JuegosData.Juegos);
        }

        // GET: api/juegos/seccion/5
        [HttpGet("seccion/{edad}")]
        public IActionResult GetPorSeccion(int edad)
        {
            var juegos = JuegosData.Juegos
                .Where(j => j.SeccionEdadId == edad)
                .ToList();

            if (juegos.Count == 0)
                return NotFound($"No hay juegos para la edad {edad}.");

            return Ok(juegos);
        }
    }
}

