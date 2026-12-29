using TareasApi.Models;

namespace TareasApi.Repositorios;

// Contrato: define QUÉ operaciones existen con las tareas, sin decir CÓMO se hacen.
// Quien use el repositorio solo conoce este contrato, no EF Core ni SQL Server.
public interface ITareasRepositorio
{
    Task<List<Tarea>> ObtenerTodasAsync();

    // El "?" indica que puede devolver null si la tarea no existe
    Task<Tarea?> ObtenerPorIdAsync(int id);

    Task<Tarea> AgregarAsync(Tarea tarea);

    Task ActualizarAsync(Tarea tarea);

    Task EliminarAsync(Tarea tarea);
}