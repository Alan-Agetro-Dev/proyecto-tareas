using Microsoft.EntityFrameworkCore;
using TareasApi.Data;
using TareasApi.Models;

namespace TareasApi.Repositorios;

// Implementación con EF Core y SQL Server: la única clase que sabe cómo guardar y leer tareas.
public class TareasRepositorio : ITareasRepositorio
{
    private readonly TareasDbContext _contexto;

    // El contexto llega por inyección de dependencias
    public TareasRepositorio(TareasDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Tarea>> ObtenerTodasAsync()
    {
        return await _contexto.Tareas.OrderBy(t => t.Id).ToListAsync();
    }

    public async Task<Tarea?> ObtenerPorIdAsync(int id)
    {
        return await _contexto.Tareas.FindAsync(id);
    }

    public async Task<Tarea> AgregarAsync(Tarea tarea)
    {
        _contexto.Tareas.Add(tarea);
        await _contexto.SaveChangesAsync(); // INSERT; tarea.Id ya trae el valor real
        return tarea;
    }

    public async Task ActualizarAsync(Tarea tarea)
    {
        // La tarea viene de ObtenerPorIdAsync, así que EF Core ya la está siguiendo
        // y SaveChanges genera el UPDATE solo con lo que cambió.
        await _contexto.SaveChangesAsync();
    }

    public async Task EliminarAsync(Tarea tarea)
    {
        _contexto.Tareas.Remove(tarea);
        await _contexto.SaveChangesAsync(); // DELETE
    }
}
