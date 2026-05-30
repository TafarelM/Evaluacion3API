using Microsoft.AspNetCore.Mvc;

namespace TareasAPI.Controllers
{
    [ApiController]
    [Route("api/ml")]
    public class MlController : ControllerBase
    {
        public class ComentarioRequest
        {
            public string Comentario { get; set; } = string.Empty;
        }

        [HttpPost("sentimiento")]
        public IActionResult AnalizarSentimiento([FromBody] ComentarioRequest request)
        {
            var texto = request.Comentario.ToLower();

            string sentimiento;

            if (
                texto.Contains("bien") ||
                texto.Contains("correctamente") ||
                texto.Contains("excelente") ||
                texto.Contains("bueno") ||
                texto.Contains("completada")
            )
            {
                sentimiento = "Positivo";
            }
            else
            {
                sentimiento = "Negativo";
            }

            return Ok(new
            {
                comentario = request.Comentario,
                sentimiento = sentimiento
            });
        }
    }
}