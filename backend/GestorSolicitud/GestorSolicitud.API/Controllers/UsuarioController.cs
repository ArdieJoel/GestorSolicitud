using GestorSolicitud.Application.Handlers;
using GestorSolicitud.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GestorSolicitud.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly CreateUsuarioHandler _createUsuarioHandler;
        private readonly IUsuarioRepository _usuarioRepository;
        public UsuarioController(CreateUsuarioHandler createUsuarioHandler, IUsuarioRepository usuarioRepository)
        {
            _createUsuarioHandler = createUsuarioHandler;
            _usuarioRepository = usuarioRepository;
        }
        // GET: api/<UsuarioController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            return Ok(usuarios);
        }

        // GET api/<UsuarioController>/5


        // POST api/<UsuarioController>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UsuarioDto request)
        {
            var usuario = await _createUsuarioHandler.Handle(request.NombreUsuario, request.Contrasenia);
            return Ok(usuario);
        }

        
    }

    public class UsuarioDto
    {
        public required string NombreUsuario { get; set; }
        public required string Contrasenia { get; set; }
    }

}
