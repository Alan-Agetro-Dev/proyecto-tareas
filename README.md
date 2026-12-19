# Proyecto Tareas

![Vista de la lista de tareas](docs/proyecto_tareas.png)

Aplicación de lista de tareas fullstack, construida por partes como proyecto de práctica: web, app móvil, API y base de datos.

## Tecnologías

- **Web:** HTML, CSS y JavaScript
> Por ahora la web carga tareas de ejemplo desde una API pública de prueba (JSONPlaceholder); más adelante usará la API propia en C#.
- **Backend:** C# con ASP.NET Core, LINQ e inyección de dependencias
- **Base de datos:** SQL Server
- **Móvil:** React Native

## Estructura

```
proyecto-tareas/
  web/        Aplicación web
  api/        API en C# (ASP.NET Core)
  database/   Scripts de SQL Server
  mobile/     App móvil (React Native)
```
## Estado del proyecto

## Estado del proyecto

## Estado del proyecto

- [x] Parte 1: estructura HTML y estilos CSS
- [x] Parte 2: JavaScript (agregar, marcar, editar, eliminar, filtrar y ordenar tareas) y peticiones con `fetch`
- [x] Parte 3: API en C# con ASP.NET Core (CRUD en memoria) y CORS
- [x] Parte 4: integración de la web con la API (leer, crear, marcar, editar y eliminar tareas)
- [x] Parte 5: base de datos en SQL Server y persistencia con EF Core
- [ ] Parte 6: DTOs, validaciones, servicios, repositorios, pruebas y seguridad
- [ ] Parte 7: app móvil con React Native

## Cómo ejecutar la parte web

La web carga y guarda las tareas en la API, así que **primero hay que arrancar la API** (ver la sección siguiente).

1. Clona el repositorio.
2. Arranca la API siguiendo los pasos de la sección "Cómo ejecutar la API".
3. Comprueba que la dirección de `URL_API` en `web/api.js` use el mismo puerto que muestra la terminal de la API.
4. Abre `web/index.html` con la extensión **Live Server** de VS Code (clic derecho, *Open with Live Server*).

> No abrir `index.html` con doble clic: el navegador bloquea las peticiones a la API (CORS). La API solo acepta los orígenes configurados en `api/TareasApi/Program.cs`.

## Cómo preparar la base de datos

Requiere SQL Server (probado con SQL Server 2022) y SQL Server Management Studio (SSMS).

1. Abre SSMS y conéctate a tu instancia.
2. Ejecuta el script `database/01_crear_tareas.sql`. Crea la base `TareasDb` y la tabla `Tareas`, y se puede ejecutar varias veces sin error.
3. Crea el archivo `api/TareasApi/appsettings.Development.json` con la cadena de conexión. Este archivo **no se sube al repositorio**, así que hay que crearlo en cada equipo:

```json
{
  "ConnectionStrings": {
    "TareasDb": "Server=Acerblue\\SQLEXPRESS;Database=TareasDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```


4. Al arrancar la API, la terminal debe mostrar `Conexión a TareasDb: OK`.

## Cómo ejecutar la API

Requiere el SDK de .NET (probado con .NET 10) y la base de datos ya preparada (ver la sección anterior).

1. Abre una terminal en `api/TareasApi`.
2. Ejecuta `dotnet run`. La terminal debe mostrar `Conexión a TareasDb: OK` y la línea `Now listening on: ...`.
3. Abre en el navegador esa dirección seguida de `/api/tareas`. Debe mostrar la lista de tareas en JSON.

Endpoints disponibles (los datos se guardan en SQL Server): `GET /api/tareas`, `GET /api/tareas/{id}`, `POST /api/tareas`, `PUT /api/tareas/{id}` y `DELETE /api/tareas/{id}`.

> Si cambia el puerto de la API, actualiza `URL_API` en `web/api.js`. Si Live Server usa un puerto distinto de 5500 o 2222, agrégalo en `WithOrigins` de `api/TareasApi/Program.cs` y reinicia la API.

> Si agregas paquetes de Entity Framework Core, instala la serie 10.0 (por ejemplo `--version 10.0.15`): la serie 11 requiere .NET 11 y no es compatible con este proyecto.
