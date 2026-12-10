## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — pendiente de la convocatoria de fin de iteración de Elaboration |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Use-Case Diagram
```plantuml
@startuml PortalVisionSystemBoundary
title Portal del Empleado — límite del sistema: actores y casos de uso
left to right direction
skinparam packageStyle rectangle

actor "Empleado\n(STK-004 — 200 personas, 3 oficinas)" as EMP
actor "Personal de RRHH\n(STK-001 — miembros del grupo HR de AD, CON-026)" as RRH
RRH --|> EMP

actor "Keycloak\n<<sistema externo>>" as KC #LightYellow
actor "Active Directory (LDAP)\n<<sistema externo>>" as ADS #LightYellow

rectangle "Portal del Empleado\n(aplicación web interna — solo red corporativa, CON-024)" {
  usecase "UC-001 Fichar entrada o salida\n(FR-001, FR-013)" as UC001
  usecase "UC-002 Consultar histórico\nmensual de fichajes (FR-002)" as UC002
  usecase "UC-003 Consultar fichajes\nde todos los empleados (FR-003)" as UC003
  usecase "UC-004 Exportar informe\nmensual CSV (FR-004)" as UC004
  usecase "UC-005 Corregir o insertar\nun fichaje (FR-005)" as UC005
  usecase "UC-006 Leer noticias\nde RRHH (FR-006)" as UC006
  usecase "UC-007 Publicar noticia (FR-007)" as UC007
  usecase "UC-008 Editar noticia\npublicada (FR-008)" as UC008
  usecase "UC-009 Despublicar noticia (FR-009)" as UC009
  usecase "UC-010 Destacar noticia\n(FR-010; invariante CON-009)" as UC010
  usecase "UC-011 Buscar empleados\nen el directorio (FR-011)" as UC011
  usecase "UC-012 Asignar categoría\ndel trabajador (FR-012)" as UC012
}

EMP --> UC001
EMP --> UC002
EMP --> UC006
EMP --> UC011

RRH --> UC003
RRH --> UC004
RRH --> UC005
RRH --> UC007
RRH --> UC008
RRH --> UC009
RRH --> UC010
RRH --> UC012

KC .. UC001 : valida el token OIDC
ADS .. UC011 : seis atributos de solo lectura
ADS .. UC004 : sAMAccountName (CON-004)

note bottom of KC
  La autenticación (CON-020, CON-021) es un mecanismo transversal,
  NO un CU: se especifica en la Especificación Complementaria
  con <<include>> desde cada CU dependiente.
end note

note as N_out
  Fuera del sistema (exclusiones verbatim del Scope Statement):
  autoservicio de correcciones de fichajes; vacaciones y bajas;
  archivo histórico de noticias; comentarios y reacciones;
  edición o copia local de campos de AD; multizona; app móvil;
  notificaciones push; integración con nóminas; fichaje biométrico;
  offline más allá del reintento del fichaje.
end note
@enduml
```

Doce casos de uso dentro del límite, cuatro actores (dos humanos con especialización CON-026, dos sistemas externos participantes). Ningún UC ni actor añadido en esta iteración: los doce cubren FR-001..FR-013 y el grafo lo imprime (37 aristas Business, los doce `Refines` limpios). Los flujos detallados viven en Use-Case Specifications: UC-004, UC-005 y UC-011 llevan su diagrama de actividad; UC-001 y UC-008/UC-010 sus diagramas de secuencia.
## Actors
| Actor | Tipo | Descripción y autorización | Casos de uso |
|---|---|---|---|
| Empleado (STK-004) | Humano, primario | Cualquiera de las 200 personas de las 3 oficinas. Acceso de lectura al directorio y a las noticias más sus propios fichajes (CON-026) | UC-001, UC-002, UC-006, UC-011 |
| Personal de RRHH (STK-001) | Humano, primario; especializa Empleado | Miembros del grupo HR de Active Directory (CON-026): añade operaciones de gestión — todos los CU de gestión exigen la pertenencia al grupo. Las escrituras que se auditan son exactamente las que enumera NFR-003: publicar, editar y despublicar noticias, cambiar la categoría del trabajador (autor + marca de tiempo) y corregir/insertar fichaje (quién, cuándo, valor anterior y motivo); destacar o quitar el destacado NO se audita (decisión del stakeholder, revisión LCO). Hereda los CU del Empleado (también fichan) | UC-003, UC-004, UC-005, UC-007, UC-008, UC-009, UC-010, UC-012 |
| Keycloak | Sistema externo, participante | Proveedor de identidad OIDC que federa Active Directory; YA FUNCIONA y queda fuera del proyecto: el portal solo valida el token y lee roles de sus claims (CON-020, CON-021). Participa en la autenticación incluida desde cada CU — no tiene CU propio | (participa en la autenticación de todos los CU) |
| Active Directory vía LDAP | Sistema externo, participante | Origen de lectura de los seis campos del directorio (CON-012) y del sAMAccountName que el portal escribe como EmployeeId en la exportación (CON-004); solo lectura, sin escritura del portal (CON-001) | (participa en UC-011, UC-004 y en toda sesión) |

Sin actores de tiempo (no hay procesos planificados ni informes programados en el alcance declarado), sin dispositivos y sin actor administrativo de auditoría (la auditoría se lee directamente de la base de datos, sin pantalla — NFR-003). El modelo de autorización completo es el de CON-026: grupo HR de AD frente al resto; no hay matriz de roles.
## Use-Case Survey
Doce CU de sistema, derivados uno a uno de los requisitos declarados del Work Order (sin derivación BUC: Business Modeling inactivo, veredicto §4 del Development Case). Todos pasan la prueba ATM (actor primario, disparador y resultado observable). Identificador en el diagrama y trazabilidad al FR declarado en la sección Traceability. Prioridad MoSCoW: los 12 CU realizan requisitos declarados obligatorios del proyecto; ninguno se demota.

**La columna Volatilidad de esta encuesta es la fuente única de volatilidad cuadro por cuadro: es el insumo de la descomposición del arquitecto (corrige Use-Case Model#F1). Se elige por exposición al cambio del proceso — reglas de negocio aún no fijadas o frágiles de cara al stakeholder — no por la estabilidad del mecanismo que las implementa. Los cuatro High son el eje de cambio declarado del sistema: UC-001 (el flujo offline del fichaje, objeto de R003, único comportamiento distribuido del sistema: FR-013, CON-015), UC-004 y UC-005 (el bloque de reglas CON-004, CON-005, CON-006 y CON-008 — formatos, EmployeeId, días incompletos, régimen de correcciones), UC-011 (el acoplamiento a AD — CON-012, R001). Un Medium denota una invariante global o un comportamiento cuyo detalle puede seguir refinándose en Elaboration (CON-009 en UC-007/008/009/010); un Low, comportamiento de lectura sin regla pendiente.**

| CU | Nombre | Actor primario | Prioridad | Volatilidad | Fuente | Resultado observable |
|---|---|---|---|---|---|---|
| UC-001 | Fichar entrada o salida | Empleado | Must | High | FR-001, FR-013 | El fichaje queda registrado con la hora exacta de la pulsación y confirmado al empleado (AC-001) |
| UC-002 | Consultar histórico mensual de fichajes | Empleado | Must | Low | FR-002 | El empleado ve su mes en curso de fichajes |
| UC-003 | Consultar fichajes de todos los empleados | Personal de RRHH | Must | Low | FR-003 | RRHH ve los fichajes de todo el plantel |
| UC-004 | Exportar informe mensual CSV | Personal de RRHH | Must | High | FR-004 | CSV mensual con columnas y formatos exactos de CON-006, EmployeeId = sAMAccountName (CON-004); los días incompletos se exportan con ClockOut y HoursWorked vacíos (CON-005) |
| UC-005 | Corregir o insertar un fichaje | Personal de RRHH | Must | High | FR-005 | El fichaje corregido o insertado conserva el original y guarda quién, cuándo, valor anterior y motivo (CON-008) |
| UC-006 | Leer noticias de RRHH | Empleado | Must | Low | FR-006 | Listado por fecha, filtro por categoría, banner de la destacada; solo lectura |
| UC-007 | Publicar noticia | Personal de RRHH | Must | Medium | FR-007 | Noticia publicada con título, cuerpo, fecha y categoría; autor y marca de tiempo en auditoría (NFR-003) |
| UC-008 | Editar noticia publicada | Personal de RRHH | Must | Medium | FR-008 | La errata se corrige sin republicar; edición auditada igual que la publicación (NFR-003) |
| UC-009 | Despublicar noticia | Personal de RRHH | Must | Medium | FR-009 | La noticia se oculta y nunca se borra; sostiene la invariante global CON-009 al despublicar la destacada; el rastro de auditoría queda intacto |
| UC-010 | Destacar noticia | Personal de RRHH | Must | Medium | FR-010 | Invariante de una sola destacada (CON-009); destacado manual, nunca automático; su auditoría NO se exige (decisión del stakeholder en NFR-003) |
| UC-011 | Buscar empleados en el directorio | Empleado | Must | High | FR-011 | Búsqueda por nombre, departamento u oficina; siete campos, seis de AD en solo lectura; bajo 10 s (AC-003) |
| UC-012 | Asignar categoría del trabajador | Personal de RRHH | Must | Low | FR-012 | Categoría asignada (o vacía) desde el directorio; cuatro valores cerrados (CON-010); asignación auditada |

Delimitación del alcance aplicada:

- **FR-013 no abre CU:** el reintento del fichaje con la red caída es un flujo alternativo del mismo CU declarado que realiza FR-001 — se modela en UC-001 (diagrama de actividad y flujo A1), no como CU de «sincronización» (regla de mecanismos transversales).
- **La autenticación y la auditoría no son CU:** mecanismos transversales especificados en la Especificación Complementaria con `<<include>>` desde cada CU dependiente (Veredicto del desarrollo, alcance declarado).
- **La auditoría del destacado no se exige:** la lista cerrada del stakeholder en NFR-003 (decisión registrada en la revisión LCO). Destacar sigue en alcance como función (FR-010, CON-009).
- Un día con fichaje de entrada sin salida no se bloquea en UC-001: se exporta con ClockOut y HoursWorked vacíos (CON-005) y se resuelve por RRHH en UC-005 (FR-005) — corrección auditada.
- Ninguna area funcional no declarada se modela: las exclusiones verbatim del Scope Statement están publicadas en el Vision («Not in scope»).
## Use-Case Specifications
Estado del detalle (objetivo de Elaboration ~80%): quedan especificados aquí los siete CU con regla de negocio exigente, mecanismo distribuido o invariante global — los cuatro de Volatilidad High de la encuesta (UC-001, UC-004, UC-005, UC-011), los CU de ciclo de noticias ligados a la invariante CON-009 (UC-009, UC-010) y UC-012, la única escritura del portal sobre una persona (CON-012). Los cinco restantes de la encuesta (UC-002, UC-003, UC-006, UC-007, UC-008 — Volatilidad Low/Medium, comportamiento de lectura y de escritura de noticias sin regla pendiente) se detallan en los turnos siguientes de Elaboration según la prioridad que consume el Responsable de Especificación. Cada especificación lleva su flujo principal (3-9 pasos), sus flujos alternativos y su anotación de volatilidad tomada de la columna única de la encuesta.

### UC-001 Fichar Entrada o Salida

**UC-001 | Source: FR-001, FR-013** — [Volatilidad: High — la de la columna de la encuesta, fuente única de este artefacto; la motiva el flujo offline de FR-013 (objeto de R003) y el hecho de ser el único comportamiento distribuido del sistema]

- **Descripción:** el empleado registra su entrada o su salida y ve la confirmación con la hora exacta de la pulsación. Con la red caída, el fichaje se protege en el navegador y se reintenta (FR-013).
- **Actor primario:** Empleado (STK-004).
- **Disparador:** el empleado llega a su jornada o la termina, y pulsa el botón visible según su estado actual.
- **Precondiciones:** sesión autenticada OIDC (mecanismo incluido, CON-020); como máximo un par por empleado y fecha natural (CON-007).
- **Postcondiciones:** el fichaje queda registrado con la marca de tiempo de la pulsación (en UTC física, CON-015) y es visible en el histórico (UC-002); ningún POST duplicado crea un segundo registro.

**Flujo principal:**

1. El empleado abre el portal en el navegador corporativo (inclusión de autenticación OIDC por Keycloak, CON-020).
2. El sistema calcula el estado del día del empleado — entrada pendiente, entrada fichada (CON-007).
3. El sistema muestra el botón «Fichar Entrada» o «Fichar Salida» según el estado (FR-001).
4. El empleado pulsa el botón; el navegador envía el POST con la marca de tiempo de la pulsación y una clave de idempotencia.
5. El sistema registra el fichaje aceptando la marca de tiempo del cliente (FR-013).
6. El sistema muestra la confirmación con la hora exacta registrada.
7. El histórico mensual refleja el nuevo fichaje (FR-002).

**Flujos alternativos:**

- **A1 — Fichaje con la red corporativa caída (FR-013, AC-005):** en el paso 4 el POST no prospera. El script de la página (CON-018) guarda la pulsación en localStorage con su marca de tiempo y clave de idempotencia y reintenta el POST durante un máximo de 5 minutos; el servidor aplica la misma idempotencia y acepta la marca de tiempo del cliente. Pasados los 5 minutos sin confirmación, el empleado comunica el fichaje a RRHH, que lo registra en UC-005. Una acción, una cola, una entidad: nada que reconciliar. La interacción completa (reintento, guardado en localStorage, idempotencia y marca del cliente) está en el diagrama de secuencia de la sección Use-Case Diagram.
- **A2 — Duplicado por reintento (FR-013):** un POST cuyo identificador de idempotencia ya se registró se rechaza sin crear un segundo fichaje; el empleado recibe la confirmación del fichaje original. La alternativa A2 es la rama de rechazo del diagrama de secuencia.
- **A3 — Par incompleto (FR-005, CON-005):** el empleado terminó su jornada sin fichar salida; no hay autocorrección (excluida del alcance por el Scope Statement). Al día siguiente lo pide a RRHH: la inserción en UC-005 se audita (CON-008) y la fila del día se exporta igualmente con ClockOut y HoursWorked vacíos (CON-005).

### UC-004 Exportar informe mensual CSV

**UC-004 | Source: FR-004** — [Volatilidad: High — la de la columna de la encuesta: concentra el bloque de reglas CON-004, CON-005, CON-006 y CON-007 — identificador, días incompletos, formatos exactos y granularidad]

- **Descripción:** RRHH genera el informe mensual de fichajes de todo el plantel en CSV, con columnas y formatos exactos, para su tratamiento externo al portal (nómina y control están fuera del alcance).
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** RRHH necesita el informe mensual de fichajes (cierre de mes, tarea de gestión).
- **Precondiciones:** sesión del grupo HR de AD (CON-026); fichajes registrados en el mes a exportar.
- **Postcondiciones:** archivo CSV de un mes natural con las ocho columnas en orden fijo y los formatos de CON-006; los días incompletos quedan visibles en el informe con ClockOut y HoursWorked vacíos — el incidente no se esconde a quien debe resolverlo.

**Flujo principal:**

1. El personal de RRHH abre la exportación con sesión del grupo HR (inclusión de autorización, CON-026).
2. RRHH selecciona el mes natural a exportar (FR-004).
3. El sistema delimita la ventana: de las 00:00 del primer día a las 23:59:59 del último, en Europe/Madrid (CON-006).
4. El sistema lee los fichajes del mes — guardados en UTC, presentados en hora local (CON-015).
5. El sistema agrupa: una fila por empleado y día con al menos un fichaje; un día sin fichaje (fin de semana, festivo, anterior a la incorporación) no produce fila (CON-007).
6. Por cada fila el sistema escribe: EmployeeId = sAMAccountName registrado al fichar, tal cual y sin tabla de correspondencia (CON-004); FullName; WorkerCategory — vacía si el trabajador no tiene categoría, sin valor por defecto (CON-011); Date en ISO 8601; ClockIn y ClockOut en HH:mm de 24 horas, hora local Europe/Madrid (CON-006).
7. Si falta el fichaje de salida del día, ClockOut y HoursWorked van VACÍOS — un 0 afirmaría que el empleado no trabajó; vacío dice que el valor se desconoce (CON-005).
8. HoursWorked en horas decimales con dos decimales, calculadas desde las horas registradas — no desde los valores redondeados al minuto mostrados (CON-006); Corrected = Y si RRHH corrigió o insertó algún fichaje de ese día, N en otro caso (CON-006).
9. El sistema entrega el CSV con las ocho columnas en su orden fijo: EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected (CON-006); el diagrama de actividad de la sección Use-Case Diagram realiza este flujo.

**Flujos alternativos:**

- **A1 — Mes sin fichajes:** la ventana delimitada no contiene filas; el CSV se genera solo con la fila de cabecera y el sistema lo informa a RRHH.
- **A2 — Día vencido con par incompleto resuelto después (CON-007, CON-005):** el empleado ficha salida el día siguiente (escenario: salida a las 00:15 tras entrar el día anterior a las 23:58). La fila de exportación es la del día natural de la entrada, indexada por esa fecha; el par nunca cruza la medianoche, y si RRHH no ha insertado aún la salida, la fila sigue saliendo con ClockOut y HoursWorked vacíos hasta la corrección en UC-005.
- **A3 — Empleado sin categoría asignada (CON-011):** WorkerCategory se exporta vacío; el empleado aparece igualmente en directorio y exportación — la categoría vacía no elimina la fila ni inventa un valor.

### UC-005 Corregir o insertar un fichaje

**UC-005 | Source: FR-005** — [Volatilidad: High — la de la columna de la encuesta: es el extremo del régimen de correcciones CON-008 y el corrector de los días incompletos de CON-005]

- **Descripción:** RRHH corrige un fichaje registrado o inserta uno que falta — única vía, porque el autoservicio del empleado está excluido del Scope Statement. Toda operación conserva el registro original y queda auditada.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** un empleado comunica a RRHH un fichaje perdido (A3 de UC-001, A1 del reintento de FR-013) o un dato erróneo, o RRHH detecta el error en su consulta (UC-003) o en la exportación (UC-004).
- **Precondiciones:** sesión del grupo HR de AD (CON-026); el empleado está registrado en el portal.
- **Postcondiciones:** el fichaje correcto queda registrado (o insertado) con granularidad CON-007; el registro original NO se sobrescribe en su sitio ni se borra (CON-008); la auditoría contiene quién, cuándo, valor anterior y motivo (NFR-003); el día queda marcado Corrected = Y para la exportación (CON-006).

**Flujo principal:**

1. El personal de RRHH abre la ficha del empleado desde su consulta de fichajes (inclusión de autorización, CON-026).
2. RRHH identifica el fichaje a corregir o el día con el fichaje ausente.
3. Si es un inserto, RRHH selecciona el día natural con el fichaje ausente.
4. RRHH introduce la hora correcta y el motivo en texto libre (CON-008, NFR-003).
5. El sistema verifica la granularidad: como máximo un par por empleado y fecha natural, el par nunca cruza la medianoche (CON-007).
6. El sistema aplica el cambio conservando el registro original — nunca sobrescrito en su sitio, nunca borrado (CON-008).
7. El sistema audita: quién corrigió, cuándo, el valor anterior y el motivo (CON-008, NFR-003); el diagrama de actividad de la sección Use-Case Diagram realiza este flujo.

**Flujos alternativos:**

- **A1 — Inserción por fichaje perdido del empleado (FR-005, FR-013):** el empleado olvidó fichar la salida o la red caída superó los 5 minutos del reintento; lo pide a RRHH, que lo inserta por el flujo principal — el motivo deja constancia del origen de la petición.
- **A2 — Inserción de ambos extremos del par:** un empleado no fichó nada un día laborable; RRHH inserta entrada y salida del mismo día natural en la misma operación auditada; la fila de exportación pasa a existir ese día (sin fila si la corrección no llega — CON-007).
- **A3 — Corrección de un fichaje erróneo existente:** RRHH corrige la hora de un fichaje ya registrado (paso 6); el valor anterior queda en la auditoría y el original permanece.
- **A4 — Inserción en el borde del día:** la corrección respeta la pertenencia del par a una única fecha natural (CON-007): la salida a las 00:15 posterior a una entrada del día anterior se inserta dentro del par de ese día anterior — el par no cruza la medianoche y la fila se indexa por la fecha de su entrada.

### UC-011 Buscar empleados en el directorio

**UC-011 | Source: FR-011** — [Volatilidad: High — la de la columna de la encuesta: acoplamiento de solo lectura a AD (CON-012), huecos de atributos reales (R001) y el objetivo de búsqueda AC-003]

- **Descripción:** el empleado busca compañeros por nombre, departamento u oficina y obtiene la ficha corporativa completa, con los seis campos de AD en solo lectura y la categoría del trabajador del portal.
- **Actor primario:** Empleado (STK-004).
- **Disparador:** el empleado necesita localizar a un compañero (teléfono, email, oficina).
- **Precondiciones:** sesión autenticada OIDC (CON-020); el directorio es de dominio corporativo completo (todas las oficinas).
- **Postcondiciones:** el empleado encuentra la entrada buscada con sus siete campos en menos de 10 segundos (AC-003); nada se escribe en AD (CON-001); sin copia local de los campos de AD (CON-012, exclusión del Scope Statement).

**Flujo principal:**

1. El empleado abre el directorio con sesión autenticada (inclusión de autenticación OIDC, CON-020).
2. El empleado introduce el criterio de búsqueda: nombre, departamento u oficina (FR-011); la búsqueda admite también el valor exacto de extensión (escenario: buscar la extensión «4200» localiza al titular de esa extensión).
3. El sistema consulta Active Directory por LDAP con la cuenta de enlace y el base DN de configuración (CON-027).
4. El sistema presenta cada entrada con los siete campos: nombre, puesto, departamento, oficina, email, teléfono de extensión y categoría del trabajador — columna filtrable (FR-011, CON-011).
5. Los seis campos de AD son de solo lectura: sin formulario de edición y sin copia local — cambiarlos es cambiarlos en AD, operado por Infraestructura (CON-012); solo datos corporativos, sin información personal privada (CON-013).
6. El diagrama de actividad de la sección Use-Case Diagram realiza este flujo y su objetivo AC-003.

**Flujos alternativos:**

- **A1 — Atributos de AD vacíos (R001, CON-027):** puesto o extensión llegan vacíos en algunas oficinas; la entrada se muestra con el hueco del atributo vacío — la lectura nunca fabrica el dato. El directorio de sustituto de prueba incluye entradas con el puesto o la extensión vacíos (CON-027); la conducta frente al AD real la validan personas (Infraestructura con RRHH) antes del cierre de Elaboration.
- **A2 — Trabajador sin categoría (CON-010, CON-011):** la columna de categoría aparece vacía; sin valor por defecto inventado; el campo sigue filtrable para los que sí la tienen.
- **A3 — Sin resultados:** el sistema muestra ausencia de resultados sin sugerencias automáticas; el empleado refina el criterio.

### UC-009 Despublicar Noticia

**UC-009 | Source: FR-009** [Volatilidad: Medium — la de la columna de la encuesta, fuente única de este artefacto: sostiene la invariante global CON-009 al despublicar la destacada]

- **Descripción:** RRHH retira del visionado de los empleados una noticia publicada, ocultándola sin destruirla, preservando el rastro de auditoría.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** el contenido de una noticia deja de ser vigente (comunicado vencido) y RRHH decide ocultarlo.
- **Precondiciones:** sesión del grupo HR de AD (CON-026); la noticia se encuentra publicada.
- **Postcondiciones:** la noticia deja de aparecer en el listado de empleados; permanece persistida con su rastro histórico; si era la destacada, el banner desaparece y ninguna otra noticia asciende.

**Flujo principal:**

1. El personal de RRHH abre la gestión de noticias (inclusión de autorización por grupo HR, CON-026).
2. El sistema lista las noticias con su estado.
3. RRHH selecciona Despublicar en una noticia publicada (FR-009).
4. El sistema oculta la noticia: los empleados dejan de verla, y el registro NO se borra (borrar destruiría el rastro de auditoría — FR-009).
5. Si la noticia era la destacada: se quita el destacado; el banner desaparece y ninguna otra noticia la reemplaza (FR-009, CON-009).
6. El sistema registra la auditoría (quién despublicó y cuándo — NFR-003).
7. RRHH ve la noticia con estado despublicada.

**Flujos alternativos:**

- **A1 — La noticia no está publicada (ya despublicada):** la acción de despublicar no altera su estado (idempotente); el rastro de auditoría no registra esta operación.
- **A2 — Despublicar la destacada (CON-009):** cubierta en el paso 5; después del despublicado el banner deja de aparecer hasta que RRHH destaque otra noticia en UC-010.

### UC-010 Destacar noticia

**UC-010 | Source: FR-010** — [Volatilidad: Medium — la de la columna de la encuesta, fuente única de este artefacto: es el extremo activo de la invariante global CON-009 y su detalle puede seguir refinándose en Elaboration]

- **Descripción:** RRHH marca manualmente la noticia destacada — al publicar, al editar o desde la gestión de noticias — o le quita el destacado y deja ninguna: entonces el banner no aparece. La operación es siempre manual, nunca automática.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** RRHH decide qué comunicado se resalta en la página principal o retira el resalto vigente.
- **Precondiciones:** sesión del grupo HR de AD (CON-026); la noticia a destacar se encuentra publicada (una despublicada no muestra banner — UC-009).
- **Postcondiciones:** en el sistema hay exactamente una destacada o ninguna (invariante CON-009, cumplida venga de donde venga el cambio); el banner de la página principal (UC-006) refleja el estado resultante; la operación no genera rastro de auditoría — la lista cerrada de NFR-003, decisión del stakeholder, no incluye destacar ni quitar el destacado.

**Flujo principal:**

1. El personal de RRHH abre la gestión de noticias (inclusión de autorización, CON-026).
2. RRHH marca una noticia publicada como destacada, desde el propio alta o edición (UC-007, UC-008) o desde la gestión (FR-010).
3. El sistema aplica la invariante: desmarca la destacada anterior — como máximo hay una noticia destacada en cada momento (CON-009).
4. El banner de la página principal pasa a mostrar la nueva destacada (UC-006).
5. El sistema no registra auditoría del marcado (NFR-003, decisión del stakeholder); el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — Quitar el destacado y dejar ninguna (FR-010):** RRHH retira el destacado a la noticia destacada; el banner desaparece y ninguna otra noticia asciende a ocupar su sitio — rama derecha del diagrama de actividad.
- **A2 — No había destacada previa:** en el paso 3 no hay nada que desmarcar; la elegida queda como única.

```plantuml
@startuml UC010_Actividad
title UC-010 - Destacar noticia (FR-010, invariante CON-009)
|Personal de RRHH|
start
:Abre la gestión de noticias con sesión del grupo HR (CON-026);
if (¿Marca una nueva destacada?) then (sí)
  :Elige la noticia publicada a destacar\n— manual, nunca automático (FR-010);
  |Portal|
  if (¿Había noticia destacada?) then (sí)
    :Desmarca la anterior\n— como máximo una destacada (CON-009);
  else (no)
    :No había destacada que desmarcar;
  endif
  :Queda destacada la elegida;
  note right
    Sin rastro de auditoría del marcado:
    decisión del stakeholder sobre NFR-003
  end note
  :El banner de la página principal pasa a la nueva (UC-006);
else (quitar la marca)
  |Portal|
  :Quita el destacado a la noticia destacada;
  :Conjunto sin destacada: el banner desaparece\ny ninguna otra noticia asciende (FR-010);
endif
|Personal de RRHH|
stop
@enduml
```

### Esquema de secuencias compartidas: UC-009 y UC-010 (invariante CON-009)

Dos CU comparten el mismo efecto sobre la destacada: despublicar la destacada (UC-009) y quitarle el destacado (UC-010) —y también destacar otra— dejan el conjunto con exactamente una destacada o ninguna, y el banner de la página principal refleja ese estado. Un único diagrama de secuencia sirve a las dos especificaciones; cada una remite a él:

```plantuml
@startuml UC009_010_Secuencia
title UC-009 A2 + UC-010 - cambio de la destacada y efecto en el banner (invariante CON-009)
actor "Personal de RRHH\n(STK-001)" as RRH
participant "UI de gestión\nde noticias" as UI
participant "Portal\n(lógica de ciclo de vida)" as PORTAL
participant "Auditoría\n(mecanismo incluido)" as AUD
RRH -> UI : despublicar la noticia destacada (UC-009)\no quitarle el destacado (UC-010)\no destacar otra (UC-010)
UI -> PORTAL : orden de escritura sobre la destacada
PORTAL -> PORTAL : aplica la invariante CON-009:\nel conjunto queda con exactamente una destacada o ninguna
PORTAL -> AUD : si la operación es despublicar (UC-009):\nregistra quién y cuándo (NFR-003)\nsi es destacar o quitar el destacado (UC-010):\nno registra rastro — lista cerrada del stakeholder
PORTAL --> UI : estado resultante
UI -> RRH : confirmación visible
note over PORTAL, UI
  El banner de la página principal (UC-006) lee el estado:
  muestra la destacada, o deja de aparecer si no hay ninguna —
  ninguna otra noticia asciende por su cuenta (FR-009, FR-010).
end note
@enduml
```

### UC-012 Asignar categoría del trabajador

**UC-012 | Source: FR-012** — [Volatilidad: Low — la de la columna de la encuesta, fuente única de este artefacto: la regla está cerrada por CON-010 y CON-011 — lista cerrada de cuatro valores y exactamente dos sitios de uso]

- **Descripción:** RRHH asigna a un empleado una categoría — o la deja vacía — desde la propia pantalla del directorio. Es la única escritura que hace el portal sobre una persona.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** cambia la relación laboral del trabajador, o RRHH necesita completar la columna que filtra el directorio y alimenta la exportación.
- **Precondiciones:** sesión del grupo HR de AD (CON-026); el empleado aparece en el directorio — sus seis campos de persona vienen de AD (CON-012).
- **Postcondiciones:** la fila de la tabla local de dos columnas (id de usuario de AD → categoría) queda con la categoría elegida o vacía (CON-012); el cambio queda auditado — quién cambió la categoría y cuándo (NFR-003); el directorio (UC-011) y la exportación (UC-004) reflejan el valor.

**Flujo principal:**

1. El personal de RRHH abre el directorio y localiza al empleado por búsqueda (UC-011, FR-011).
2. RRHH abre la asignación desde la propia pantalla del directorio (FR-012).
3. RRHH elige uno de los cuatro valores cerrados — Full-time, Part-time, Contractor, Intern — o lo deja vacío (CON-010).
4. El sistema valida la pertenencia a la lista cerrada: sin quinto valor posible, sin pantalla de creación ni renombrado (CON-010).
5. El sistema guarda la asignación en la tabla local de dos columnas: id de usuario de AD → categoría, nada más (CON-012).
6. El sistema audita el cambio: quién y cuándo — autor + marca de tiempo (NFR-003).
7. El directorio muestra la categoría resultante y la exportación la escribe en WorkerCategory — sus únicos dos sitios de uso (CON-011); el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — Dejar la categoría vacía (CON-011):** RRHH la vacía; el cambio se audita igual; sin valor por defecto inventado, el empleado sigue apareciendo en directorio y exportación con el campo en blanco.
- **A2 — Empleado sin entrada en el directorio (CON-012):** sin entrada en AD no hay ficha desde la que asignar; RRHH resuelve la alta en AD con Infraestructura — el portal no crea personas.

```plantuml
@startuml UC012_Actividad
title UC-012 - Asignar categoría del trabajador (FR-012, CON-010, CON-011)
|Personal de RRHH|
start
:Abre el directorio y localiza al empleado
por búsqueda (UC-011) — sesión grupo HR (CON-026);
:Abre la asignación desde la propia pantalla del directorio (FR-012);
if (¿Asigna una categoría?) then (sí)
  :Elige uno de los cuatro valores cerrados:\nFull-time, Part-time, Contractor, Intern (CON-010);
  |Portal|
  :Valida: pertenece a la lista cerrada;
  :Escribe la asignación en la tabla local\nde dos columnas: id usuario AD → categoría (CON-012);
  :Audita: quién cambió la categoría y cuándo\n— autor + marca de tiempo (NFR-003);
  :El directorio refleja la categoría;\nla exportación CSV la escribe en WorkerCategory (CON-011);
else (la deja vacía)
  |Portal|
  :Vacía la categoría: sin valor por defecto,\nla fila aparece en blanco en directorio y CSV (CON-011);
  :Audita el cambio: autor + marca de tiempo (NFR-003);
endif
|Personal de RRHH|
:Ve la categoría resultante en la ficha del directorio;
stop
@enduml
```

### UC-008 Editar noticia publicada

**UC-008 | Source: FR-008** — [Volatilidad: Medium — la de la columna de la encuesta, fuente única de este artefacto: comportamiento de escritura de RRHH cuyo detalle puede seguir refinándose (relación con la destacada vigente, CON-009)]

- **Descripción:** RRHH edita una noticia después de publicarla — una errata no obliga a republicar. La edición se audita exactamente igual que la publicación original, para que el rastro no registre únicamente la versión final.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** se detecta un error en el contenido publicado (errata, dato equivocado) o cambia el contenido vigente del comunicado.
- **Precondiciones:** sesión del grupo HR de AD (CON-026); la noticia está publicada (FR-008 cubre la edición de la publicada).
- **Postcondiciones:** la versión corregida queda publicada en su lugar — sin nueva entrada ni republicación; la auditoría registra la edición: quién y cuándo (FR-008, NFR-003); la destacada vigente queda coherente con la invariante CON-009.

**Flujo principal:**

1. El personal de RRHH abre la gestión de noticias (inclusión de autorización, CON-026).
2. El sistema lista las noticias con su estado.
3. RRHH selecciona la noticia publicada a editar (FR-008).
4. RRHH corrige los campos — título, cuerpo y categoría entre los valores declarados (General, RRHH, IT, Eventos, FR-006).
5. El sistema aplica los cambios sobre la noticia ya publicada: los empleados ven la versión corregida en el listado (UC-006) — sin nueva publicación.
6. El sistema audita la edición exactamente igual que la publicación: quién y cuándo (FR-008, NFR-003).
7. RRHH ve la versión corregida; el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — La edición cambia el destacado (FR-010, CON-009):** desde la propia edición RRHH puede marcar la noticia como destacada o quitarle el destacado. Si la marca, el sistema desmarca la anterior — como máximo una destacada (CON-009); si deja ninguna, el banner desaparece. El marcado no genera rastro de auditoría — lista cerrada de NFR-003, decisión del stakeholder.
- **A2 — La noticia editada es la destacada y lo sigue siendo:** la edición no altera el destacado; el banner (UC-006) muestra el contenido corregido — la invariante CON-009 no se mueve porque la destacada sigue siendo la misma.

```plantuml
@startuml UC008_Actividad
title UC-008 - Editar noticia publicada (FR-008)
|Personal de RRHH|
start
:Abre la gestión de noticias con sesión del grupo HR (CON-026);
:Localiza la noticia publicada a editar (FR-009);
:Corrige título, cuerpo, fecha o categoría;\nla edición no obliga a republicar (FR-008);
if (¿Se marca como destacada en la edición?) then (sí)
  |Portal|
  :Desmarca la destacada anterior\n— invariante: como máximo una (CON-009);
  note right
    El marcado no se audita: decisión
    del stakeholder sobre NFR-003
  end note
else (no)
  :La destacada vigente no cambia;
endif
:Aplica los cambios conservando el rastro:
la edición se audita exactamente igual que la publicación
— quéin y cuándo (FR-008, NFR-003);
:Los empleados ven la versión corregida en el listado (UC-006);
stop
@enduml
```

### UC-007 Publicar noticia

**UC-007 | Source: FR-007** — [Volatilidad: Medium — la de la columna de la encuesta, fuente única de este artefacto: escritura de RRHH ligada a la invariante global CON-009]

- **Descripción:** RRHH publica noticias y comunicados internos con título, cuerpo, fecha y categoría; la publicación queda auditada y la noticia aparece en el listado de los empleados.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** RRHH tiene un comunicado interno que difundir al plantel.
- **Precondiciones:** sesión del grupo HR de AD (CON-026); los cuatro campos del alta definidos — título, cuerpo, fecha, categoría (FR-007).
- **Postcondiciones:** la noticia queda publicada y visible en el listado de los empleados (UC-006); la auditoría registra quién la publica y cuándo (NFR-003); el conjunto de destacadas queda coherente con la invariante CON-009.

**Flujo principal:**

1. El personal de RRHH abre la gestión de noticias (inclusión de autorización, CON-026).
2. RRHH inicia el alta de la noticia (FR-007).
3. RRHH introduce título, cuerpo, fecha y categoría — la categoría entre los valores declarados: General, RRHH, IT, Eventos (FR-006).
4. El sistema comprueba que los campos definidos están completos (FR-007).
5. El sistema registra la noticia como publicada.
6. El sistema audita la publicación: quién y cuándo (NFR-003).
7. La noticia aparece en el listado de los empleados ordenado por fecha, de más nueva a más antigua (UC-006); el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — Alta marcada como destacada (FR-010, CON-009):** en el paso 4 RRHH marca además la noticia como destacada; el sistema desmarca la destacada anterior — como máximo una destacada en cada momento (CON-009) — y el banner de la página principal pasa a mostrarla (UC-006). El marcado no genera rastro de auditoría: lista cerrada de NFR-003, decisión del stakeholder.
- **A2 — Campos incompletos:** en el paso 4 el sistema no registra la publicación hasta que los campos definidos (título, cuerpo, fecha y categoría) están completos; una noticia incompleta no se publica.
- **A3 — Abandono antes de publicar:** RRHH cancela el alta antes del registro; no se crea noticia, no hay auditoría — la publicación que no ocurre no deja rastro.

```plantuml
@startuml UC007_Actividad
title UC-007 - Publicar noticia (FR-007)
|Personal de RRHH|
start
:Abre la gestión de noticias con sesión del grupo HR (CON-026);
:Inicia el alta de la noticia (FR-007);
:Introduce título, cuerpo, fecha y categoría\n(General, RRHH, IT, Eventos — FR-006, FR-007);
|Portal|
if (¿Faltan campos obligatorios?) then (sí)
  :Rechaza la publicación hasta completarlos\n— no se publica una noticia incompleta;
  |Personal de RRHH|
  :Completa los campos;
  |Portal|
endif
if (¿La publica destacada?) then (sí)
  :Desmarca la destacada anterior\n— invariante: como máximo una (CON-009);
else (no)
  :Sin cambio en la destacada vigente;
endif
:Registra la noticia publicada;
:Audita la publicación: quién y cuándo (NFR-003);
:La noticia aparece en el listado de los empleados\npor fecha; si es la destacada, sube al banner (UC-006);
stop
@enduml
```

### UC-006 Leer noticias de RRHH

**UC-006 | Source: FR-006** — [Volatilidad: Low — la de la columna de la encuesta, fuente única de este artefacto: lectura sin regla pendiente; su conducta frente a la invariante CON-009 es reflejar la destacada vigente]

- **Descripción:** los empleados ven en la página principal las noticias publicadas por RRHH ordenadas por fecha, filtran por categoría y ven el banner de la destacada. Solo lectura: sin comentarios ni reacciones.
- **Actor primario:** Empleado (STK-004).
- **Disparador:** el empleado abre la página principal del portal.
- **Precondiciones:** sesión autenticada OIDC (mecanismo incluido, CON-020); sin copia local de noticias — el contenido necesita red (FR-013, exclusión del Scope Statement: ningún modo offline más allá del reintento del fichaje).
- **Postcondiciones:** el empleado lee el listado publicado; ningún dato se escribe ni se guarda en su navegador.

**Flujo principal:**

1. El empleado abre la página principal del portal con sesión autenticada (CON-020).
2. El sistema muestra el listado de noticias publicadas ordenado de más nueva a más antigua (FR-006).
3. El sistema muestra el banner de la noticia destacada en la parte superior (FR-006, CON-009).
4. El empleado filtra por categoría — General, RRHH, IT, Eventos (FR-006).
5. El sistema presenta las noticias del resultado; el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — Sin noticia destacada (FR-010, CON-009):** el banner no aparece; ninguna noticia asciende a ocupar su sitio — la página simplemente no lo muestra.
- **A2 — Sin conexión:** el portal muestra el mensaje de «sin conexión» — las noticias necesitan red; nada se copia a local ni se cachea en el navegador (exclusión del Scope Statement).
- **A3 — Categoría sin resultados:** el filtro no arroja noticias; el listado se presenta vacío y el empleado cambia de filtro.

```plantuml
@startuml UC006_Actividad
title UC-006 - Leer noticias de RRHH (FR-006)
|Empleado|
start
:Abre la página principal del portal
con sesión autenticada (CON-020);
|Portal|
if (¿Hay conexión con el portal?) then (sí)
  :Sirve el listado de noticias publicadas,\nordenado de más nueva a más antigua (FR-006);
  if (¿Hay noticia destacada?) then (sí)
    :Muestra el banner de la destacada\nen la parte superior (FR-006, CON-009);
  else (no)
    :Sin banner: ninguna noticia ocupa su sitio (FR-010);
  endif
  |Empleado|
  if (¿Filtra por categoría?) then (sí)
    |Portal|
    :Aplica el filtro: General, RRHH, IT o Eventos (FR-006);
    |Empleado|
    :Lee las noticias del resultado;
  else (no)
    |Empleado|
    :Lee el listado completo;
  endif
else (sin conexión)
  |Empleado|
  :El portal muestra el mensaje «sin conexión» —\nlas noticias necesitan red; nada se copia
  a local (FR-013, exclusión del Scope Statement);
endif
stop
@enduml
```

### UC-002 Consultar histórico mensual de fichajes

**UC-002 | Source: FR-002** — [Volatilidad: Low — la de la columna de la encuesta, fuente única de este artefacto: lectura del propio dato declarado, sin regla pendiente]

- **Descripción:** el empleado consulta su histórico de fichajes del mes en curso.
- **Actor primario:** Empleado (STK-004).
- **Disparador:** el empleado quiere revisar sus fichajes del mes — por ejemplo tras una corrección de RRHH — o antes de una consulta a nómina (fuera del alcance).
- **Precondiciones:** sesión autenticada OIDC (CON-020); el empleado consulta su propio registro.
- **Postcondiciones:** el empleado ve su mes en curso; ningún dato se escribe ni se guarda en su navegador (ningún modo offline más allá del reintento del fichaje — Scope Statement).

**Flujo principal:**

1. El empleado abre el portal con sesión autenticada (CON-020).
2. El empleado navega a su histórico de fichajes (FR-002).
3. El sistema presenta los fichajes del mes en curso del propio empleado: una fila por día con al menos un fichaje — un día sin fichaje (fin de semana, festivo) no produce fila (CON-007).
4. El sistema aplica la zona horaria: las marcas se muestran en Europe/Madrid, guardadas en UTC (CON-015).
5. El empleado consulta el estado del día: si RRHH corrigió o insertó algún fichaje, la fila muestra el fichaje vigente — el original no se sobrescribe ni se borra (CON-008); el detalle del rastro (quién, cuándo, valor anterior, motivo) vive en la base de datos, sin pantalla de auditoría en el portal (NFR-003).
6. El diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — Día con entrada sin salida (CON-005):** la fila del día se muestra con la salida sin rellenar — no se oculta la fila ni se inventa valor; resolverlo es tarea de RRHH en UC-005.
- **A2 — Mes sin fichajes:** el histórico se presenta vacío — el empleado consulta su propio registro, sin ayuda de RRHH.
- **A3 — El empleado quiere meses anteriores:** el alcance declarado es el mes en curso (FR-002); el histórico de meses anteriores no está en el alcance — si se pidiera, llega por CR.

```plantuml
@startuml UC002_Actividad
title UC-002 - Consultar histórico mensual de fichajes (FR-002)
|Empleado|
start
:Abre el portal con sesión autenticada (CON-020);
:Navega a su histórico de fichajes (FR-002);
|Portal|
:Lee los fichajes del mes en curso del propio empleado —
una fila por día con al menos un fichaje (CON-007);
:Día con entrada sin salida: se muestra sin salida
— la fila no se oculta ni se inventa valor (CON-005);
:Aplica la zona horaria: las marcas se leen
en Europe/Madrid, guardadas en UTC (CON-015);
|Empleado|
:Consulta la fila del día corregido por RRHH;
if (¿El día fue corregido o insertado por RRHH?) then (sí)
  |Portal|
  :El histórico muestra el fichaje vigente
— el original no se sobrescribe ni se borra (CON-008);
endif
|Empleado|
stop
@enduml
```

### UC-003 Consultar fichajes de todos los empleados

**UC-003 | Source: FR-003** — [Volatilidad: Low — la de la columna de la encuesta, fuente única de este artefacto: lectura de gestión sin regla pendiente; su valor es alimentar el régimen de correcciones de UC-005]

- **Descripción:** RRHH consulta los fichajes de todos los empleados del portal.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** RRHH revisa los fichajes del plantel — detección de días incompletos, verificación de correcciones, control diario.
- **Precondiciones:** sesión del grupo HR de AD (CON-026).
- **Postcondiciones:** RRHH ve los fichajes de todo el plantel, por empleado y día; el punto de partida de una corrección queda localizado para UC-005.

**Flujo principal:**

1. El personal de RRHH abre la consulta de fichajes con sesión del grupo HR (CON-026).
2. El sistema lee el registro de fichajes del portal: una fila por empleado y día con al menos un fichaje — un día sin fichaje no produce fila (CON-007).
3. El sistema aplica la zona horaria: las marcas se leen en Europe/Madrid, guardadas en UTC (CON-015).
4. El sistema presenta la fila por empleado y día, con la marca de corrección donde la haya (CON-008).
5. RRHH examina la fila a corregir — la consulta alimenta UC-005; el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — Día con entrada sin salida (CON-005):** la fila se muestra con la salida sin rellenar — visible para quien debe resolverlo, sin valor inventado.
- **A2 — Empleado sin fichajes en el periodo consultado:** no se fabrican filas; el plantel con fichajes aparece y el día vacío no se lista (CON-007: el portal registra fichajes, no ausencias).

```plantuml
@startuml UC003_Actividad
title UC-003 - Consultar fichajes de todos los empleados (FR-003)
|Personal de RRHH|
start
:Abre la consulta de fichajes con sesión del grupo HR (CON-026);
|Portal|
:Lee el registro de fichajes del portal —
una fila por empleado y día con al menos un fichaje (CON-007);
:Aplica la zona horaria: marcas leídas en Europe/Madrid,
guardadas en UTC (CON-015);
:Presenta la fila por empleado y día,
con marca de corrección donde la haya (CON-008);
|Personal de RRHH|
:Examina la fila a corregir — la consulta alimenta UC-005;
stop
@enduml
```

## Traceability

| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| UC-001 | FR-001, FR-013 | Refines | — |
| UC-002 | FR-002 | Refines | — |
| UC-003 | FR-003 | Refines | — |
| UC-004 | FR-004 | Refines | — |
| UC-005 | FR-005 | Refines | — |
| UC-006 | FR-006 | Refines | — |
| UC-007 | FR-007 | Refines | — |
| UC-008 | FR-008 | Refines | — |
| UC-009 | FR-009 | Refines | — |
| UC-010 | FR-010 | Refines | — |
| UC-011 | FR-011 | Refines | — |
| UC-012 | FR-012 | Refines | — |