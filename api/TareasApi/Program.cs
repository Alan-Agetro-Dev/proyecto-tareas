using Microsoft.EntityFrameworkCore;
using TareasApi.Data;
using TareasApi.Errores;        
using TareasApi.Repositorios;
using TareasApi.Servicios;       // NUEVO

var builder = WebApplication.CreateBuilder(args);

// Nombre de la política de CORS que vamos a usar
const string PoliticaWeb = "PermitirWeb";

// CORS: lista de direcciones (orígenes) que pueden llamar a la API desde un navegador
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy(PoliticaWeb, politica =>
    {
        politica.WithOrigins(
                    "http://127.0.0.1:5500", "http://localhost:5500",
                    "http://127.0.0.1:2222", "http://localhost:2222")
                .AllowAnyHeader()   // por ejemplo, Content-Type: application/json
                .AllowAnyMethod();  // GET, POST, PUT y DELETE
    });
});

// Registra el contexto de EF Core, con la cadena "TareasDb" de appsettings
builder.Services.AddDbContext<TareasDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("TareasDb")));

// Registra el repositorio y el servicio en la inyección de dependencias.
// Scoped = se crea una instancia por cada petición HTTP (igual que el DbContext).
builder.Services.AddScoped<ITareasRepositorio, TareasRepositorio>();
builder.Services.AddScoped<ITareasServicio, TareasServicio>();

// NUEVO: registra nuestro manejador de errores y el formato estándar de errores (ProblemDetails)
builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Comprueba si la API puede conectarse a SQL Server al arrancar (temporal)
using (var alcance = app.Services.CreateScope())
{
    var contexto = alcance.ServiceProvider.GetRequiredService<TareasDbContext>();

    try
    {
        var conecta = await contexto.Database.CanConnectAsync();
        Console.WriteLine(conecta
            ? "Conexión a TareasDb: OK"
            : "Conexión a TareasDb: FALLÓ (no se pudo conectar)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Conexión a TareasDb: FALLÓ ({ex.Message})");
    }
}

// NUEVO: debe ir primero en el pipeline, para atrapar los errores de todo lo que viene después
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Activa la política de CORS (debe ir antes de UseAuthorization y MapControllers)
app.UseCors(PoliticaWeb);

app.UseAuthorization();

app.MapControllers();

app.Run();