using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasApi.Data;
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
        // ToListAsync ejecuta un SELECT en SQL Server y devuelve la lista
        var tareas = await _contexto.Tareas.OrderBy(t => t.Id).ToListAsync();
        return Ok(tareas);
    }

    // GET /api/tareas/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarea>> ObtenerPorId(int id)
    {
        // FindAsync busca por llave primaria; devuelve null si no existe
        var tarea = await _contexto.Tareas.FindAsync(id);

        if (tarea is null)
        {
            return NotFound(); // 404
        }

        return Ok(tarea);
    }

    // POST /api/tareas
    [HttpPost]
    public async Task<ActionResult<Tarea>> Crear(Tarea nueva)
    {
        nueva.Id = 0; // el id lo genera SQL Server (IDENTITY); se ignora el que mande el cliente

        _contexto.Tareas.Add(nueva);          // marca la tarea para insertarla
        await _contexto.SaveChangesAsync();   // ejecuta el INSERT; nueva.Id ya trae el valor real

        return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
    }

    // PUT /api/tareas/2
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, Tarea datos)
    {
        var tarea = await _contexto.Tareas.FindAsync(id);

        if (tarea is null)
        {
            return NotFound();
        }

        tarea.Titulo = datos.Titulo;
        tarea.FechaLimite = datos.FechaLimite;
        tarea.Completada = datos.Completada;

        await _contexto.SaveChangesAsync();   // EF Core detecta qué cambió y hace el UPDATE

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
        await _contexto.SaveChangesAsync();   // ejecuta el DELETE

        return NoContent();
    }
}