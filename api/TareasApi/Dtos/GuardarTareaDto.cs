using System.ComponentModel.DataAnnotations;

namespace TareasApi.Dtos;

// DTO (Data Transfer Object): los datos que el cliente puede mandar para crear o editar una tarea.
// No incluye el Id (lo decide la base de datos) y concentra las reglas de validación.
public class GuardarTareaDto
{
    // Required rechaza null, texto vacío y texto formado solo por espacios
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    // Fecha opcional: null significa "sin fecha límite"
    public DateOnly? FechaLimite { get; set; }

    public bool Completada { get; set; }
}