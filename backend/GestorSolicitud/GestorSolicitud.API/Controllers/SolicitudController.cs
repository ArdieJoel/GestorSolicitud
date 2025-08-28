using GestorSolicitud.Application.DTOs;
using GestorSolicitud.Application.Services;
using GestorSolicitud.Domain.Entities;
using Microsoft.AspNetCore.Mvc;


namespace GestorSolicitud.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudController : ControllerBase
    {
        private readonly SolicitudService _service;
        public SolicitudController (SolicitudService service)
        {
            _service = service;
        }

        // GET: api/<SolicitudController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.ObtenerSolicitudes());

        [HttpGet("eliminadas")]
        public async Task<IActionResult> GetDeleted()
            => Ok(await _service.ObtenerEliminadas());

        // GET api/<SolicitudController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var solicitud = await _service.ObtenerPorId(id);
            return solicitud == null ? NotFound() : Ok(solicitud);
        }

        // POST api/<SolicitudController>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SolicitudCreateDto dto)
        {
            var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);
            var result = await _service.CrearSolicitud(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.IdSolicitud }, result);
        }

        // PUT api/<SolicitudController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SolicitudUpdateDto dto)
        {
            var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);

            var result = await _service.ActualizarSolicitud(id, dto, userId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // DELETE api/<SolicitudController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromBody] SolicitudDeleteDto dto)
        {
            var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);
            await _service.EliminarSolicitud(id,dto.MotivoEliminacion,userId);
            return NoContent();
        }
    }
}
