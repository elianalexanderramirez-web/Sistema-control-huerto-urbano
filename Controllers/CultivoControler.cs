using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HuertoUrbanoAPI.Context;
using HuertoUrbanoAPI.Models;
using HuertoUrbanoAPI.Dtos;

namespace HuertoUrbanoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CultivoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CultivoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cultivo (Leer todos los cultivos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cultivo>>> GetCultivos()
        {
            return await _context.Cultivos.ToListAsync();
        }

        // POST: api/Cultivo (Crear un nuevo cultivo usando el DTO)
        [HttpPost]
        public async Task<ActionResult<Cultivo>> PostCultivo(cultivocreatedto dto)
        {
            var nuevoCultivo = new Cultivo
            {
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                TiempoCosechaDias = dto.TiempoCosechaDias
            };

            _context.Cultivos.Add(nuevoCultivo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCultivos), new { id = nuevoCultivo.Id }, nuevoCultivo);
        }
    }
}