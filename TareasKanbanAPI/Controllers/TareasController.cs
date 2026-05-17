using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TareasKanbanAPI.Models;
using TareasKanbanAPI.Models.DTOs;
using TareasKanbanAPI.Models.Enums;
using TareasKanbanAPI.Services;

namespace TareasKanbanAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly TareasService _tareasService;

        public TareasController(TareasService tareasService)
        {
            _tareasService = tareasService;
        }

        // GET: api/tareas
        /// <summary>
        /// Obtiene todas las tareas
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Tarea>>> GetTareas()
        {
            var tareas = await _tareasService.ObtenerTareas();
            return Ok(tareas);
        }

        // GET: api/tareas/hoy
        /// <summary>
        /// Obtiene todas las tareas programadas para hoy (ignorando la hora)
        /// </summary>
        [HttpGet("hoy")]
        public async Task<ActionResult<List<Tarea>>> GetTareasDeHoy()
        {
            var tareas = await _tareasService.ObtenerTareasDeHoy();
            return Ok(tareas);
        }

        // GET: api/tareas/sin-fecha
        /// <summary>
        /// Obtiene todas las tareas sin fecha programada
        /// </summary>
        [HttpGet("sin-fecha")]
        public async Task<ActionResult<List<Tarea>>> GetTareasSinFecha()
        {
            var tareas = await _tareasService.ObtenerTareasSinFecha();
            return Ok(tareas);
        }

        // GET: api/tareas/{id}
        /// <summary>
        /// Obtiene una tarea por su ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Tarea>> GetTarea(string id)
        {
            var tarea = await _tareasService.ObtenerTareaPorId(id);
            if (tarea == null)
                return NotFound();
            return Ok(tarea);
        }

        // POST: api/tareas
        /// <summary>
        /// Crea una nueva tarea con título, descripción y fecha de programación opcional
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Tarea>> CreateTarea([FromBody] CrearTareaDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Titulo))
                return BadRequest("El título es requerido");

            var nuevaTarea = new Tarea
            {
                titulo = request.Titulo,
                descripcion = request.Descripcion,
                fechadescripcion = request.FechaProgramacion,
                estado = TareaEnum.ToDo,
                fechacreacion = DateTime.UtcNow,
                fechamodificacion = DateTime.UtcNow
            };

            await _tareasService.CrearTarea(nuevaTarea);
            return CreatedAtAction(nameof(GetTarea), new { id = nuevaTarea.ID }, nuevaTarea);
        }

        // PUT: api/tareas/{id}/estado
        /// <summary>
        /// Mueve una tarea a un nuevo estado en el tablero kanban
        /// </summary>
        [HttpPut("{id}/estado")]
        public async Task<ActionResult> UpdateEstadoTarea(string id, [FromBody] ActualizarEstadoTareaDto request)
        {
            var result = await _tareasService.ActualizarEstadoTarea(id, request.NuevoEstado);
            if (!result)
                return NotFound("Tarea no encontrada");
            return NoContent();
        }

        // DELETE: api/tareas/{id}
        /// <summary>
        /// Elimina una tarea
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTarea(string id)
        {
            var tarea = await _tareasService.ObtenerTareaPorId(id);
            if (tarea == null)
                return NotFound("Tarea no encontrada");

            await _tareasService.EliminarTarea(id);
            return NoContent();
        }
    }
}
