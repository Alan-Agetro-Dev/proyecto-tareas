using TareasApi.Dtos;
using TareasApi.Models;
using TareasApi.Repositorios;

namespace TareasApi.Servicios;

// Lógica de negocio de las tareas. No conoce EF Core ni SQL Server: solo usa el repositorio.
public class TareasServicio : ITareasServicio
{
    private readonly ITareasRepositorio _repositorio;

    // Pide la INTERFAZ del repositorio, no la clase concreta (inversión de dependencias)
    public TareasServicio(ITareasRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<List<Tarea>> ObtenerTodasAsync()
    {
        return _repositorio.ObtenerTodasAsync();
    }

    public Task<Tarea?> ObtenerPorIdAsync(int id)
    {
        return _repositorio.ObtenerPorIdAsync(id);
    }

    public async Task<Tarea> CrearAsync(GuardarTareaDto dto)
    {
        // Convierte el DTO en una entidad. El Id lo genera SQL Server.
        var nueva = new Tarea
        {
            Titulo = dto.Titulo.Trim(),
            FechaLimite = dto.FechaLimite,
            Completada = dto.Completada,
        };

        return await _repositorio.AgregarAsync(nueva);
    }

    public async Task<bool> ActualizarAsync(int id, GuardarTareaDto dto)
    {
        var tarea = await _repositorio.ObtenerPorIdAsync(id);

        if (tarea is null)
        {
            return false; // no existe: el controlador responderá 404
        }

        tarea.Titulo = dto.Titulo.Trim();
        tarea.FechaLimite = dto.FechaLimite;
        tarea.Completada = dto.Completada;

        await _repositorio.ActualizarAsync(tarea);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var tarea = await _repositorio.ObtenerPorIdAsync(id);

        if (tarea is null)
        {
            return false;
        }

        await _repositorio.EliminarAsync(tarea);
        return true;
    }
}