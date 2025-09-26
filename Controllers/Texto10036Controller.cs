using Microsoft.AspNetCore.Mvc;
using Api10036.Models;

namespace Api10036.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Texto10036Controller : ControllerBase
    {
        [HttpPost("ordenar-por-longitud")]
        public ActionResult<Texto10036Response> OrdenarPorLongitud([FromBody] Texto10036Request request)
        {
            try
            {
                // Validar que la request no sea nula
                if (request == null)
                {
                    return BadRequest(new { error = "La solicitud no puede estar vacía" });
                }

                // Validar que el texto no esté vacío
                if (string.IsNullOrWhiteSpace(request.Texto))
                {
                    return BadRequest(new { error = "El texto no puede estar vacío" });
                }

                // Dividir el texto en palabras (considerando múltiples espacios)
                var palabras = request.Texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                // Validar que hay palabras para ordenar
                if (palabras.Length == 0)
                {
                    return Ok(new Texto10036Response { Orden = new List<string>() });
                }

                // Crear una lista con las palabras y sus posiciones originales
                var palabrasConIndice = palabras.Select((palabra, indice) => new 
                { 
                    Palabra = palabra.Trim(), 
                    IndiceOriginal = indice,
                    Longitud = palabra.Trim().Length 
                }).ToList();

                // Ordenar por longitud descendente y mantener orden original en empates
                var palabrasOrdenadas = palabrasConIndice
                    .OrderByDescending(p => p.Longitud)
                    .ThenBy(p => p.IndiceOriginal)
                    .Select(p => p.Palabra)
                    .ToList();

                // Crear la respuesta
                var respuesta = new Texto10036Response
                {
                    Orden = palabrasOrdenadas
                };

                return Ok(respuesta);
            }
            catch (Exception)
            {
                // Log del error (en un caso real usaríamos ILogger)
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        // Endpoint adicional para verificar que el servicio está vivo
        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "Servicio funcionando correctamente", timestamp = DateTime.Now });
        }
    }
}