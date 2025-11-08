using Examen2ndParcial.Data;
using Examen2ndParcial.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen2ndParcial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipanteController : ControllerBase
    {
        private readonly Examen2ndParcialContext _baseDatos;

        public ParticipanteController(Examen2ndParcialContext baseDatos)
        {
            _baseDatos = baseDatos;
        }

        [HttpGet("listado")]
        public async Task<IActionResult> GetListado()
        {
            try
            {
                var participantes = await _baseDatos.Participante.ToListAsync();
                return Ok(participantes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en listado de participantes: {ex.Message}");
                return StatusCode(500, "Error interno del servidor");
            }
        }


        [HttpGet]
        [Route("listado/{nombre}")]
        public async Task<IActionResult> Listado(string nombre)
        {
            var listaParticipantes = await _baseDatos.Participante.Where(x => x.Nombre == nombre).ToListAsync();

            if (listaParticipantes == null || !listaParticipantes.Any())
            {
                return BadRequest("No existen usuarios con ese nombre");
            }

            return Ok(listaParticipantes);
        }

        [HttpGet]
        [Route("participante/{id:int}")]
        public async Task<IActionResult> Participante(int id)
        {
            var participante = await _baseDatos.Participante.FindAsync(id);
            return Ok(participante);
        }

        [HttpPost]
        [Route("registro")]
        public async Task<IActionResult> Registro([FromBody] Participante request)
        {
            await _baseDatos.Participante.AddAsync(request);
            await _baseDatos.SaveChangesAsync();

            return Ok(request);
        }
    }
}
