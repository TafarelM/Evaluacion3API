using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasAPI.Data;
using TareasAPI.Models;

namespace TareasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarea>>> GetTareas(
            EstadoTarea? estado,
            PrioridadTarea? prioridad,
            DateTime? fechaInicio,
            DateTime? fechaFin)
        {
            if (fechaInicio.HasValue && fechaFin.HasValue &&
                fechaInicio > fechaFin)
            {
                return BadRequest("La fechaInicio no puede ser mayor que fechaFin.");
            }

            var query = _context.Tareas.AsQueryable();

            if (estado.HasValue)
            {
                query = query.Where(t => t.Estado == estado.Value);
            }

            if (prioridad.HasValue)
            {
                query = query.Where(t => t.Prioridad == prioridad.Value);
            }

            if (fechaInicio.HasValue)
            {
                query = query.Where(t =>
                    t.FechaVencimiento >= fechaInicio.Value);
            }

            if (fechaFin.HasValue)
            {
                query = query.Where(t =>
                    t.FechaVencimiento <= fechaFin.Value);
            }

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarea>> GetTarea(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);

            if (tarea == null)
                return NotFound();

            return tarea;
        }

        [HttpPost]
        public async Task<ActionResult<Tarea>> CrearTarea(Tarea tarea)
        {
            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetTarea),
                new { id = tarea.Id },
                tarea);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarTarea(int id, Tarea tarea)
        {
            if (id != tarea.Id)
                return BadRequest();

            _context.Entry(tarea).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarTarea(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);

            if (tarea == null)
                return NotFound();

            _context.Tareas.Remove(tarea);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
