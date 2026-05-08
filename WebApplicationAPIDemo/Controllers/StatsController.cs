using Microsoft.AspNetCore.Mvc;
using WebAplicationAPIRestDemo.DAL.Service;

namespace WebAplicationAPIRestDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        // Llamamos a nuestro servicio
        private readonly StatsService _statsService;

        public StatsController(StatsService statsService)
        {
            _statsService = statsService;
        }

        // Esta es la puerta de entrada para Unity
        [HttpPost("GuardarPartida")]
        public IActionResult GuardarPartida([FromBody] FinPartidaDto datos)
        {
            try
            {
                // Le pasamos el paquete de Unity al Service para que haga la magia
                _statsService.GuardarResultadoPartida(datos);

                // Si todo va bien muestra esto
                return Ok(new { mensaje = "Estadísticas guardadas correctamente." });
            }
            catch (System.Exception ex)
            {
                // Si algo explota le pasamos el error a unity
                return BadRequest(new { error = ex.Message });
            }
        }

        // Para que Unity reciba los datos de las estadisticas
        [HttpGet("Ver/{usuarioId}")]
        public IActionResult ObtenerEstadisticas(int usuarioId)
        {
            try
            {
                // Le pedimos a StatsService que busque los datos
                var estadisticas = _statsService.ObtenerEstadisticasUsuario(usuarioId);

                // Se los devolvemos a Unity con un código 200 (OK)
                return Ok(estadisticas);
            }
            catch (System.Exception ex)
            {
                // Si algo explota, le avisamos a Unity del error
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}