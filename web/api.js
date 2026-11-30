// api.js: funciones que hablan con la API por HTTP.
// Ahora usamos nuestra propia API en C# (ASP.NET Core).

const URL_API = "http://localhost:5126/api/tareas";

// Pide todas las tareas a la API (GET)
async function obtenerTareasRemotas() {
  // await espera la respuesta del servidor sin congelar la página
  const respuesta = await fetch(URL_API);

  // fetch solo falla por problemas de red; un 404 o un 500 NO lanzan error solos
  if (!respuesta.ok) {
    throw new Error(`Error HTTP ${respuesta.status}`);
  }

  // .json() convierte el texto JSON de la respuesta en objetos de JavaScript
  return await respuesta.json();
}

// Envía una tarea nueva a la API (POST) y devuelve la tarea creada, ya con su id
async function crearTareaRemota(tarea) {
  const respuesta = await fetch(URL_API, {
    method: "POST",
    // Avisa a la API que el cuerpo de la petición es JSON
    headers: { "Content-Type": "application/json" },
    // JSON.stringify convierte el objeto de JavaScript en texto JSON
    body: JSON.stringify({
      titulo: tarea.titulo,
      // La API espera null cuando no hay fecha; en la web usamos "" para "sin fecha"
      fechaLimite: tarea.fechaLimite === "" ? null : tarea.fechaLimite,
      completada: tarea.completada,
    }),
  });

  if (!respuesta.ok) {
    throw new Error(`Error HTTP ${respuesta.status}`);
  }

  // La API responde 201 con la tarea creada en el cuerpo
  return await respuesta.json();
}

// Actualiza una tarea en la API (PUT). La API responde 204 sin cuerpo, así que no devuelve nada
async function actualizarTareaRemota(tarea) {
  // El id va en la dirección: /api/tareas/2
  const respuesta = await fetch(`${URL_API}/${tarea.id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      titulo: tarea.titulo,
      fechaLimite: tarea.fechaLimite === "" ? null : tarea.fechaLimite,
      completada: tarea.completada,
    }),
  });

  if (!respuesta.ok) {
    throw new Error(`Error HTTP ${respuesta.status}`);
  }
}

// Elimina una tarea en la API (DELETE). La API responde 204 sin cuerpo, así que no devuelve nada
async function eliminarTareaRemota(id) {
  const respuesta = await fetch(`${URL_API}/${id}`, {
    method: "DELETE",
  });

  if (!respuesta.ok) {
    throw new Error(`Error HTTP ${respuesta.status}`);
  }
}