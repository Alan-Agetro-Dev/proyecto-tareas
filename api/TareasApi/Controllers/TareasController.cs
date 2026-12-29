using Microsoft.AspNetCore.Mvc;
using TareasApi.Dtos;
using TareasApi.Models;
using TareasApi.Servicios;

namespace TareasApi.Controllers;

[ApiController]
[Route("api/[controller]")] // la ruta es /api/tareas
public class TareasController : ControllerBase
{
    private readonly ITareasServicio _servicio;

    // Pide la INTERFAZ del servicio; ASP.NET Core entrega la implementación registrada
    public TareasController(ITareasServicio servicio)
    {
        _servicio = servicio;
    }

    // GET /api/tareas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> ObtenerTodas()
    {
        var tareas = await _servicio.ObtenerTodasAsync();
        return Ok(tareas);
    }

    // GET /api/tareas/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarea>> ObtenerPorId(int id)
    {
        var tarea = await _servicio.ObtenerPorIdAsync(id);

        if (tarea is null)
        {
            return NotFound(); // 404
        }

        return Ok(tarea);
    }

    // POST /api/tareas
    // [ApiController] valida el DTO antes de entrar aquí y responde 400 si no cumple las reglas
    [HttpPost]
    public async Task<ActionResult<Tarea>> Crear(GuardarTareaDto dto)
    {
        var nueva = await _servicio.CrearAsync(dto);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
    }

    // PUT /api/tareas/2
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, GuardarTareaDto dto)
    {
        var existe = await _servicio.ActualizarAsync(id, dto);

        if (!existe)
        {
            return NotFound();
        }

        return NoContent(); // 204
    }

    // DELETE /api/tareas/2
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var existe = await _servicio.EliminarAsync(id);

        if (!existe)
        {
            return NotFound();
        }

        return NoContent();
    }
}