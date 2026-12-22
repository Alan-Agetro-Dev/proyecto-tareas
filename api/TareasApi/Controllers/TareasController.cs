using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasApi.Data;
using TareasApi.Dtos;     // NUEVO
using TareasApi.Models;

namespace TareasApi.Controllers;

[ApiController]
[Route("api/[controller]")] // la ruta es /api/tareas
public class TareasController : ControllerBase
{
    private readonly TareasDbContext _contexto;

    // Inyección de dependencias: ASP.NET Core entrega el contexto ya configurado
    public TareasController(TareasDbContext contexto)
    {
        _contexto = contexto;
    }

    // GET /api/tareas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> ObtenerTodas()
    {
        var tareas = await _contexto.Tareas.OrderBy(t => t.Id).ToListAsync();
        return Ok(tareas);
    }

    // GET /api/tareas/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarea>> ObtenerPorId(int id)
    {
        var tarea = await _contexto.Tareas.FindAsync(id);

        if (tarea is null)
        {
            return NotFound(); // 404
        }

        return Ok(tarea);
    }

    // POST /api/tareas
    // NUEVO: recibe un DTO. Si no cumple las reglas, [ApiController] responde 400 antes de entrar aquí.
    [HttpPost]
    public async Task<ActionResult<Tarea>> Crear(GuardarTareaDto dto)
    {
        // NUEVO: construimos la Tarea con los datos permitidos; el Id lo genera SQL Server
        var nueva = new Tarea
        {
            Titulo = dto.Titulo.Trim(),
            FechaLimite = dto.FechaLimite,
            Completada = dto.Completada,
        };

        _contexto.Tareas.Add(nueva);
        await _contexto.SaveChangesAsync(); // ejecuta el INSERT; nueva.Id ya trae el valor real

        return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
    }

    // PUT /api/tareas/2
    // NUEVO: también recibe el DTO validado
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, GuardarTareaDto dto)
    {
        var tarea = await _contexto.Tareas.FindAsync(id);

        if (tarea is null)
        {
            return NotFound();
        }

        tarea.Titulo = dto.Titulo.Trim();
        tarea.FechaLimite = dto.FechaLimite;
        tarea.Completada = dto.Completada;

        await _contexto.SaveChangesAsync(); // EF Core detecta qué cambió y hace el UPDATE

        return NoContent(); // 204
    }

    // DELETE /api/tareas/2
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var tarea = await _contexto.Tareas.FindAsync(id);

        if (tarea is null)
        {
            return NotFound();
        }

        _contexto.Tareas.Remove(tarea);
        await _contexto.SaveChangesAsync();

        return NoContent();
    }
}