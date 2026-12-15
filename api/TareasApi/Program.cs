using Microsoft.EntityFrameworkCore;   // NUEVO
using TareasApi.Data;                  // NUEVO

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

// NUEVO: registra el contexto de EF Core, con la cadena "TareasDb" de appsettings
builder.Services.AddDbContext<TareasDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("TareasDb")));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// NUEVO (temporal): al arrancar, comprueba si la API puede conectarse a SQL Server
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
