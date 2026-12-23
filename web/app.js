// app.js: la lógica de la lista de tareas.

console.log("app.js cargado correctamente");

// ===== Referencias a los elementos del HTML (buscados por su id) =====
const formTarea = document.getElementById("form-tarea");
const inputTitulo = document.getElementById("titulo");
const inputFecha = document.getElementById("fecha-limite");
const listaTareas = document.getElementById("lista-tareas");
const contadorPendientes = document.getElementById("contador-pendientes");
const mensajeEstado = document.getElementById("mensaje-estado");
const mensajeVacio = document.getElementById("mensaje-vacio");
const botonesFiltro = document.querySelectorAll(".filtro");

// ===== Estado: aquí viven las tareas mientras la página está abierta =====
const tareas = [];
let siguienteId = 1;
let filtroActual = "todas"; // NUEVO: "todas", "pendientes" o "completadas"

// ===== Convierte "2026-10-30" en "30/10/2026" =====
function formatearFecha(fecha) {
  const [anio, mes, dia] = fecha.split("-");
  return `${dia}/${mes}/${anio}`;
}

// Cambia una tarea entre pendiente y completada, y guarda el cambio en la API
async function alternarCompletada(id) {
  // find devuelve la primera tarea cuyo id coincide, o undefined si no existe
  const tarea = tareas.find((t) => t.id === id);

  if (!tarea) {
    return;
  }

  try {
    // Mandamos a la API una copia de la tarea con el estado contrario al actual
    await actualizarTareaRemota({ ...tarea, completada: !tarea.completada });

    // Solo si la API aceptó el cambio, lo reflejamos en el estado de la web
    tarea.completada = !tarea.completada;
    mostrarEstado(""); // limpia un posible mensaje de error anterior
  } catch (error) {
    console.error("No se pudo actualizar la tarea:", error);
    mostrarEstado(mensajeDeError(error, "No se pudo guardar el cambio. Intenta de nuevo."), true);
  }

  // Se dibuja siempre: si falló, la casilla vuelve a mostrar su estado real
  renderizar();
}

// Cambia el título de una tarea (con una ventana de texto del navegador) y lo guarda en la API
async function editarTarea(id) {
  const tarea = tareas.find((t) => t.id === id);

  if (!tarea) {
    return;
  }

  // prompt muestra un cuadro con el texto actual; devuelve null si se cancela
  const nuevoTitulo = prompt("Editar tarea:", tarea.titulo);

  if (nuevoTitulo === null || nuevoTitulo.trim() === "") {
    return; // cancelado o vacío: no se cambia nada
  }

  try {
    // Mandamos a la API una copia de la tarea con el título nuevo
    await actualizarTareaRemota({ ...tarea, titulo: nuevoTitulo.trim() });

    // Solo si la API aceptó el cambio, lo reflejamos en el estado de la web
    tarea.titulo = nuevoTitulo.trim();
    mostrarEstado(""); // limpia un posible mensaje de error anterior
  } catch (error) {
    console.error("No se pudo editar la tarea:", error);
    mostrarEstado(mensajeDeError(error, "No se pudo guardar el cambio. Intenta de nuevo."), true);
  }

  renderizar();
}

// ===== Crea el elemento <li> de una tarea =====
function crearElementoTarea(tarea) {
  const li = document.createElement("li");
  li.className = tarea.completada ? "tarea completada" : "tarea";

  // Casilla para marcar la tarea
  const check = document.createElement("input");
  check.type = "checkbox";
  check.id = `tarea-${tarea.id}`;
  check.className = "tarea-check";
  check.checked = tarea.completada;
  check.addEventListener("change", () => alternarCompletada(tarea.id));

  // Texto de la tarea (enlazado a la casilla con htmlFor)
  const label = document.createElement("label");
  label.htmlFor = check.id;
  label.className = "tarea-titulo";
  label.append(tarea.titulo); // append con texto es seguro: no interpreta HTML

  // Fecha límite, solo si se eligió una
  if (tarea.fechaLimite !== "") {
    const fecha = document.createElement("small");
    fecha.className = "tarea-fecha";
    fecha.textContent = `Vence: ${formatearFecha(tarea.fechaLimite)}`;
    label.append(fecha);
  }

  // NUEVO: botón de editar
  const btnEditar = document.createElement("button");
  btnEditar.type = "button";
  btnEditar.className = "btn-editar";
  btnEditar.setAttribute("aria-label", "Editar tarea");
  btnEditar.textContent = "Editar";
  btnEditar.addEventListener("click", () => editarTarea(tarea.id));

  // Botón de eliminar
  const btnEliminar = document.createElement("button");
  btnEliminar.type = "button";
  btnEliminar.className = "btn-eliminar";
  btnEliminar.setAttribute("aria-label", "Eliminar tarea");
  btnEliminar.textContent = "Eliminar";
  btnEliminar.addEventListener("click", () => eliminarTarea(tarea.id));

  // NUEVO: el botón Editar va antes del de Eliminar
  li.append(check, label, btnEditar, btnEliminar);
  return li;
}
// NUEVO: devuelve solo las tareas que corresponden al filtro elegido
function obtenerTareasVisibles() {
  if (filtroActual === "pendientes") {
    return tareas.filter((t) => !t.completada);
  }
  if (filtroActual === "completadas") {
    return tareas.filter((t) => t.completada);
  }
  return tareas;
}

// ===== Dibuja en la página todo lo que hay en el arreglo =====
function renderizar() {
  listaTareas.innerHTML = ""; // vacía la lista

   obtenerTareasVisibles().forEach((tarea) => {
    listaTareas.append(crearElementoTarea(tarea));
  });

   // NUEVO: cuenta las tareas que todavía no están completadas
  const pendientes = tareas.filter((t) => !t.completada).length;
  contadorPendientes.textContent = pendientes;

    // NUEVO: muestra el mensaje solo cuando no hay ninguna tarea
  mensajeVacio.hidden = tareas.length > 0;
}

// ===== Envío del formulario =====
// ===== Envío del formulario =====
formTarea.addEventListener("submit", async (evento) => {
  evento.preventDefault();

  const titulo = inputTitulo.value.trim();
  const fechaLimite = inputFecha.value;

  if (titulo === "") {
    return;
  }

  try {
    // Guarda la tarea en la API; devuelve la tarea creada, ya con su id real
    const creada = await crearTareaRemota({ titulo, fechaLimite, completada: false });

    // La agregamos al estado en el formato de la web y dibujamos la lista
    tareas.push(convertirTareaRemota(creada));
    mostrarEstado(""); // limpia un posible mensaje de error anterior
    renderizar();

    // Solo si salió bien, limpiamos el formulario
    formTarea.reset();
    inputTitulo.focus();
  } catch (error) {
    console.error("No se pudo crear la tarea:", error);
    mostrarEstado("No se pudo guardar la tarea. Intenta de nuevo.", true);
  }
  
});

// Actualiza una tarea en la API (PUT). La API responde 204 sin cuerpo, así que no devuelve nada
async function actualizarTareaRemota(tarea) {
  // El id va en la dirección: /api/tareas/2
  const respuesta = await fetch(`${URL_API}/${tarea.id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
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
}

// Elimina una tarea en la API y, si salió bien, también de la pantalla
async function eliminarTarea(id) {
  try {
    // Primero se borra en la API; si falla, salta al catch y la tarea se queda en la lista
    await eliminarTareaRemota(id);

    // findIndex devuelve la posición de la tarea en el arreglo, o -1 si no existe
    const indice = tareas.findIndex((t) => t.id === id);

    if (indice !== -1) {
      tareas.splice(indice, 1); // splice quita 1 elemento a partir de esa posición
    }

    mostrarEstado(""); // limpia un posible mensaje de error anterior
  } catch (error) {
    console.error("No se pudo eliminar la tarea:", error);
    mostrarEstado("No se pudo eliminar la tarea. Intenta de nuevo.", true);
  }

  renderizar(); // dibuja la lista con el estado actual
}
 // ===== Clic en un filtro (fuera del formulario, se registra una sola vez)=====
botonesFiltro.forEach((boton) => {
  boton.addEventListener("click", () => {
    filtroActual = boton.dataset.filtro; // lee el data-filtro del HTML

    // Deja la clase "activo" solo en el botón pulsado
    botonesFiltro.forEach((b) => b.classList.toggle("activo", b === boton));

    renderizar();
  });
});


// Adapta una tarea de la API ({ id, titulo, fechaLimite, completada })
// al formato que usa nuestra aplicación
function convertirTareaRemota(remota) {
  return {
    id: remota.id,
    titulo: remota.titulo,
    // La API manda null cuando no hay fecha; en la web usamos "" para "sin fecha"
    fechaLimite: remota.fechaLimite ?? "",
    completada: remota.completada,
  };
}

// Decide qué mensaje enseñar al usuario cuando falla una petición.
// - Si la API mandó un mensaje de validación (por ejemplo "El título es obligatorio."), se muestra tal cual.
// - Si es un fallo técnico (red caída o "Error HTTP ..."), se muestra el mensaje genérico.
function mensajeDeError(error, mensajeGenerico) {
  if (error instanceof TypeError || error.message.startsWith("Error HTTP")) {
    return mensajeGenerico;
  }

  return error.message;
}

// Muestra un mensaje de estado; con texto vacío lo oculta
function mostrarEstado(texto, esError = false) {
  mensajeEstado.textContent = texto;
  mensajeEstado.classList.toggle("error", esError);
  mensajeEstado.hidden = texto === "";
}

// Pide las tareas a la API y las agrega al estado
async function cargarTareasIniciales() {
  // Mientras carga: lista vacía, sin mensaje de "no hay tareas" y aviso de carga
  listaTareas.innerHTML = "";
  mensajeVacio.hidden = true;
  mostrarEstado("Cargando tareas...");

  try {
    const remotas = await obtenerTareasRemotas();
    remotas.forEach((remota) => tareas.push(convertirTareaRemota(remota)));

    // El próximo id debe ser mayor que cualquier id que ya exista
    siguienteId = Math.max(0, ...tareas.map((t) => t.id)) + 1;

    mostrarEstado(""); // todo salió bien: oculta el mensaje
  } catch (error) {
    console.error("No se pudieron cargar las tareas:", error);
    mostrarEstado("No se pudieron cargar las tareas. Revisa tu conexión.", true);
  } finally {
    renderizar(); // se ejecuta siempre, haya salido bien o mal
  }
}

// Dibujo inicial al cargar la página
renderizar();
cargarTareasIniciales();