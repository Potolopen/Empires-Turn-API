using Microsoft.AspNetCore.Mvc;
using WebAplicationAPIRestDemo.DAL.Model;
using WebAplicationAPIRestDemo.DAL.Service; // Importamos el servicio

namespace WebAplicationAPIRestDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        // Ahora inyectamos el Servicio, no la Base de Datos
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] LoginRequest request)
        {
            // Le pasamos el marrón al servicio
            var resultado = _userService.Registrar(request.Nombre, request.Password);

            // Respondemos según lo que nos diga el servicio
            if (!resultado.exito)
                return BadRequest(new { mensaje = resultado.mensaje });

            return Ok(new { mensaje = resultado.mensaje });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var resultado = _userService.Login(request.Nombre, request.Password);

            if (!resultado.exito)
                return Unauthorized(new { mensaje = resultado.mensaje });

            return Ok(new { mensaje = resultado.mensaje, usuarioId = resultado.usuarioId });
        }
    }
}