| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — pendiente de la convocatoria de fin de iteración de Elaboration |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |

## Boundary Classes and Navigation Map
### Use-Case Storyboard

Storyboard de los caminos de interacción de los doce casos de uso, sobre las pantallas que el diseño obligatorio declara (CON-030): los tres carriles de navegación del usuario — Home con widget de fichaje y banner de destacada, Clock In/Out con histórico, News, Directory — y las tres entradas del menú de gestión de RRHH del mismo diseño — Publish news, Clocking report (con la corrección/inserto desde él) y asignación de categoría desde la propia pantalla del directorio. Las cuatro pantallas derivadas del diseño — «News sin conexión» y «Directory sin conexión» (FR-013), el estado de fichaje en cola con localStorage y reintento de 5 minutos (FR-013, FR-005) y el formulario de corrección de fichaje como foco puntual dentro de Clocking report (FR-005, CON-008) — quedan sancionadas por el stakeholder tal como están modeladas: (1) y (2) son el comportamiento exigible de FR-013 («muestran un mensaje de sin conexión, sin que nada se copie a local»); (3) es la ventana temporal que AC-005 verifica; y (4) es el único punto en que CON-008 exige capturar valor anterior y motivo — sin una vista de captura, RRHH no puede ejecutar UC-005. Ninguna otra pantalla se añade.

Forma del modelo: mapa de navegación como máquina de estados (pantallas como estados, cada transición con su condición — guardas de rol CON-026, estado de red FR-013, terminal de sesión CON-020) y tres storyboards de actividad con carriles de usuario (Empleado y Portal). Las condiciones de las bifurcaciones son interrogaciones simples; el rastro identificativo (FR-NNN, CON-NNN, NFR-NNN) vive en las acciones, y las notificaciones de las condiciones en las notas de diagrama.

```plantuml
@startuml Portal_NavigationMap
title Mapa de navegación — pantallas como estados, transiciones con condiciones (diseño CON-030; roles CON-026)
skinparam shadowing false

state "Login — la sirve Keycloak" as LOGIN
note right of LOGIN
  Pantalla del sistema externo (CON-020, CON-021):
  el redirect OIDC es una llamada dentro de la red;
  su visual no la fija CON-030.
end note

state "Sesión activa — CON-020" as SESSION {
  state "Home — saludo, widget fichaje, banner destacada" as HOME
  state "Clock In/Out — widget + My clocking history (UC-002)" as CLOCK
  state "Fichaje en cola — localStorage, reintento ≤ 5 min (FR-013)" as PENDING
  state "News — listado + chips de categoría (UC-006)" as NEWS
  state "News sin conexión — mensaje, sin copia local" as NEWS_OFF
  state "Directory — búsqueda, filtros, tarjetas (UC-011)" as DIR
  state "Directory sin conexión — mensaje, sin copia local" as DIR_OFF
  state "Publish news — RRHH, gestión y formulario (UC-007 a UC-010)" as PNEWS
  state "Clocking report — RRHH, fichajes de todos + Export CSV (UC-003, UC-004)" as CREP
  state "Correction form — RRHH, valor anterior + motivo (UC-005, CON-008)" as CFORM

  [*] --> HOME : primera pantalla tras validar el token
  HOME --> CLOCK : nav Clock In/Out
  HOME --> NEWS : nav News / View all news
  HOME --> DIR : nav Directory
  HOME --> PNEWS : nav Publish news [guard: grupo HR de AD — CON-026]
  HOME --> CREP : nav Clocking report [guard: grupo HR de AD — CON-026]
  HOME --> DIR : nav Worker categories, asignación visible [guard: grupo HR de AD — CON-026]
  CLOCK --> HOME : nav Home
  CLOCK --> NEWS : nav News
  CLOCK --> DIR : nav Directory
  CLOCK --> PENDING : pulsación con la red corporativa caída
  PENDING --> CLOCK : POST prospera, confirmación con la hora pulsada | ventana de 5 min agotada: comunicar a RRHH (FR-005)
  NEWS --> NEWS_OFF : red corporativa caída
  NEWS_OFF --> NEWS : red restablecida
  DIR --> DIR_OFF : red corporativa caída
  DIR_OFF --> DIR : red restablecida
  NEWS --> DIR : nav Directory
  NEWS --> HOME : nav Home
  DIR --> NEWS : nav News
  DIR --> HOME : nav Home
  PNEWS --> HOME : nav Home
  CREP --> CFORM : acción de corregir o insertar
  CFORM --> CREP : guardar, audita CON-008 | cancelar
  CREP --> HOME : nav Home
}

[*] --> LOGIN : abrir el portal sin sesión
LOGIN --> SESSION : token OIDC validado, rol leído de claims (CON-026)
SESSION --> LOGIN : Sign out o expiración de sesión (CON-020)

note right of PENDING
  Pasados 5 minutos el empleado comunica el fichaje a RRHH
  (FR-013 hacia FR-005). Con red operativa la confirmación
  llega en menos de 1 s (NFR-001).
end note
note right of PNEWS
  Una sola pantalla sostiene el ciclo: publicar (UC-007),
  editar reabriendo el formulario (UC-008), despublicar
  (oculta, nunca borra — UC-009, FR-009) y destacar o
  quitar destacado (UC-010, invariante CON-009).
end note
note right of CREP
  EmployeeId = sAMAccountName (CON-004), formatos exactos (CON-006);
  la fila del día sin salida se exporta con ClockOut vacío (CON-005).
end note
@enduml
```

Cobertura de la máquina: todos los estados alcanzan Home o su pantalla madre (sin pantallas callejones); los tres focos de gestión son las entradas del menú RRHH del diseño; el estado de fichaje en cola existe solo si la red cae (FR-013 — no hay PWA ni service worker: exclusión del Scope Statement); las vistas sin conexión de News y Directory son estados explícitos con retorno — sin copia local (FR-013). La asignación de categoría (UC-012) y la corrección de fichaje (UC-005) viven dentro de las pantallas madre del diseño y del guard de RRHH: el diseño las coloca ahí (nota de implementación del archivo CON-030) y las cuatro pantallas derivadas figuran sancionadas tal como están modeladas (decisión del stakeholder, arriba).

```plantuml
@startuml UC001_Storyboard
title UC-001 Fichar entrada o salida (FR-001, FR-013) — storyboard interactivo
|Empleado|
start
:Abrir el portal — login OIDC con
credenciales de AD (CON-020, CON-026);
|Portal|
:Página cargada en menos de 3 s (NFR-001);
:Leer el estado actual del empleado;
if (¿Jornada abierta hoy?) then (no)
  :Botón «Clock In» verde
  (acción --accent--, widget CON-030);
else (sí)
  :Botón «Clock Out» rojo
  (acción --danger--, widget CON-030);
endif
|Empleado|
:Pulsar el botón visible — la
pantalla muestra el estado actual
(sin elegir entrada o salida: FR-001);
|Portal|
if (¿Red corporativa operativa?) then (sí)
  :Registrar el fichaje con la hora exacta
  de la pulsación — en menos de 1 s (NFR-001):
  stamps en UTC, mostrados en Europe/Madrid (CON-015);
  :Confirmación visible: «Clock-in recorded today at 08:02»
  (el mensaje del widget, CON-030);
  note right
    Par por empleado y fecha natural:
    un par nunca cruza la medianoche (CON-007);
    par único por empleado y día.
  end note
else (no)
  :Guardar la pulsación en localStorage
  con su marca de tiempo y clave de idempotencia (FR-013);
  :Postear en silencio mientras la página sigue usable
  — reintentar durante un máximo de 5 minutos;
  if (¿Aterriza el POST dentro de la ventana?) then (sí)
    :El servidor acepta la marca de tiempo del cliente
    y rechaza duplicados por clave de idempotencia (FR-013);
    :Confirmación con la hora pulsada
    — no la hora de recepción;
    note right
      La fila se muestra en la tabla con
      «In progress» tras un Clock In
      sin salida aún (par incompleto).
    end note
  else (ventana de 5 min agotada)
    #F8CECC:Sin registro — el empleado comunica
    el fichaje a RRHH (FR-013 hacia FR-005);
    note right
      RRHH lo corregirá o insertará en
      Clocking report — audita quién, cuándo,
      valor anterior y motivo (FR-005, CON-008).
    end note
  endif
endif
|Empleado|
:Pulsa «Clock Out» con la jornada abierta
— el par queda completo;
stop
@enduml
```

```plantuml
@startuml UC011012_Storyboard
title UC-011 Buscar en el directorio (FR-011) y UC-012 Asignar categoría (FR-012) — storyboard interactivo
|Empleado|
start
:Nav Directory o nav Worker categories [RRHH: CON-026];
:Página cargada en menos de 3 s (NFR-001);
:Vista: buscador, tres filtros select (departamento, oficina y categoría del trabajador) y tarjetas de persona (pantalla CON-030);
if (¿Empleados encontrados?) then (sí)
  |Portal|
  :Compose cada tarjeta: seis campos de AD leídos por LDAP en solo lectura
  (nombre, puesto, departamento, oficina, email, extensión) + Worker category
  — huecos y sin categoría mostrados como «—», sin valor inventado (CON-011, CON-013, R001);
  note right
    Worker category es el único campo que el portal posee
    (CON-012): tabla local de dos columnas, lista cerrada
    de exactamente cuatro valores (CON-010) — no filtrable
    en el diseño: los otros seis sí lo son (FR-011).
  end note
  |Empleado|
  :Pulsar Search — encontrar teléfono o email en menos de 10 s (AC-003);
  if (¿Red corporativa operativa?) then (sí)
    :Los campos leídos de AD son de solo lectura
    — sin formulario de edición para ellos (CON-001, CON-012);
    if (¿Guard es grupo HR de AD?) then (sí — RRHH)
      :Asignar o limpiar una categoría desde la propia pantalla del directorio
      — la única escritura del portal sobre una persona (FR-012, CON-012);
      |Portal|
      :Validar contra la lista cerrada (Full-time, Part-time, Contractor, Intern)
      — añadir un quinto valor exige una CR (CON-010);
      :Auditar la asignación: quién y cuándo (NFR-003);
      |Empleado|
      :La tarjeta muestra el cambio — sin categoría, «—»;
      stop
    else (no)
      :Vista de solo lectura del miembro del plantel;
      stop
    endif
  else (no)
    #F8CECC:Directorio sin conexión — mensaje, sin copia local a cache (FR-013);
    stop
  endif
else (no)
  :Resultados en blanco —
  ningún empleado coincide con los filtros;
  stop
endif
@enduml
```

```plantuml
@startuml UC006_Storyboard
title UC-006 Leer noticias y ciclo de vida de RRHH (UC-007 a UC-010) — storyboard interactivo
|Empleado|
start
:Nav News o Home — página cargada en menos de 3 s (NFR-001);
:Banner destacada arriba si hay destacada; si RRHH la quita,
el banner no aparece (CON-030);
:Listado por fecha de más nueva a más antigua —
solo lectura, sin comentarios ni reacciones (FR-006);
:Filtra por categoría con los chips del diseño
(All, General, HR, IT, Events);
if (¿Red corporativa operativa?) then (sí)
  :Leer noticias;
else (no)
  #F8CECC:Noticias sin conexión — mensaje sin copia local (FR-013);
endif
|Portal|
:El guard evalúa la pertenencia al grupo HR de AD (CON-026);
if (¿Miembro del grupo HR?) then (sí)
  if (¿Acción publicar?) then (sí)
    :Formulario: título, cuerpo, fecha y categoría;
    :Publica con opción de destacada (FR-007);
    :Audita la publicación: autor y marca de tiempo (NFR-003);
  else (no)
    if (¿Acción editar?) then (sí)
      :Reabre el formulario sobre la noticia publicada —
      una errata no obliga a republicar (FR-008);
      :Aplica los cambios y audita la edición
      igual que la publicación (NFR-003);
    else (no)
      if (¿Acción despublicar?) then (sí)
        :Oculta la noticia — nunca se borra, el rastro de
        auditoría queda intacto (FR-009);
        :Audita la despublicación (NFR-003);
        if (¿Era la destacada?) then (sí)
          :El destacado cae con ella — el banner desaparece
          y ninguna otra noticia asciende (CON-009);
        else (no)
          :El resto del listado no cambia;
        endif
      else (no)
        :Marca o desmarca la destacada — destacar una desmarca
        la anterior, como máximo una (FR-010, CON-009);
        :Quitar el destacado y dejar ninguna: el banner no aparece;
        note right
          Destacar nunca es automático (CON-009).
          Destacar y quitar el destacado NO se auditan:
          decisión del stakeholder en la revisión LCO.
        end note
      endif
    endif
  endif
else (no)
  :Vista de lectura sin acciones de gestión;
endif
|Empleado|
:El empleado ve el resultado en el banner y el listado (UC-006);
stop
@enduml
```

Los dos diagramas validados por el System Analyst en la especificación de UC-008 (actividad con carriles `|Personal de RRHH|`/`|Portal|`) y el de alcance de auditoría de la Especificación Complementaria se conservan como insumos: este storyboard no los duplica, los extiende a los caminos de pantalla. El mapeo de la capa de presentación sobre la estructura de Componentes del Software Architecture Document (COMP-002..COMP-007) entra en la sección siguiente.

