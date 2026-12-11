using Microsoft.EntityFrameworkCore;
using TareasApi.Models;

namespace TareasApi.Data;

// Representa la base de datos TareasDb en C#. EF Core la usa para leer y guardar tareas.
public class TareasDbContext : DbContext
{
    // Las opciones (por ejemplo, la cadena de conexión) llegan desde Program.cs
    public TareasDbContext(DbContextOptions<TareasDbContext> opciones)
        : base(opciones)
    {
    }

    // Representa la tabla dbo.Tareas: cada Tarea es una fila
    public DbSet<Tarea> Tareas { get; set; }

    // Describe cómo se relaciona la clase Tarea con la tabla
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarea>(entidad =>
        {
            entidad.ToTable("Tareas");           // nombre de la tabla en SQL Server
            entidad.HasKey(t => t.Id);           // llave primaria
            entidad.Property(t => t.Titulo)
                   .IsRequired()                 // NOT NULL
                   .HasMaxLength(100);           // igual que NVARCHAR(100)
        });
    }
}