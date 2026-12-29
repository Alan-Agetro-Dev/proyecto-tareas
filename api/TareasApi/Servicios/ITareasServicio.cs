using TareasApi.Dtos;
using TareasApi.Models;

namespace TareasApi.Servicios;

// Contrato del servicio: las operaciones de negocio que ofrece la aplicación con las tareas.
public interface ITareasServicio
{
    Task<List<Tarea>> ObtenerTodasAsync();

    // Devuelve null si la tarea no existe
    Task<Tarea?> ObtenerPorIdAsync(int id);

    Task<Tarea> CrearAsync(GuardarTareaDto dto);

    // Devuelve false si la tarea no existe
    Task<bool> ActualizarAsync(int id, GuardarTareaDto dto);

    // Devuelve false si la tarea no existe
    Task<bool> EliminarAsync(int id);
}