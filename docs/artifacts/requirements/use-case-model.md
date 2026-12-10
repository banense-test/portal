## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Estado | Borrador — pendiente de la segunda revisión del hito LCO; corrige Use-Case Model#F1 (columna de volatilidad única, UC-001 en High) |
| Hito objetivo | Lifecycle Objectives (LCO) |
## Use-Case Diagram

```plantuml
@startuml PortalVisionSystemBoundary
title Portal del Empleado — límite del sistema: actores y casos de uso candidatos (Inception)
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

```plantuml
@startuml Portal_UC001_Activity
title UC-001 Fichar entrada o salida — flujo principal y flujo alternativo con red caida (FR-001, FR-013)
|#LightBlue|Empleado|
start
:Abre el portal en el navegador corporativo (CON-025) y se autentica por OIDC contra Keycloak (mecanismo transversal, CON-020);
|#LightYellow|Portal|
:Calcula el estado del dia — como maximo un par por empleado y fecha natural (CON-007);
|#LightBlue|Empleado|
:Pulsa el boton correspondiente a su estado: Fichar Entrada o Fichar Salida (FR-001);
|#LightYellow|Portal|
if (¿La red corporativa responde?) then (sí)
  :Recibe el POST del fichaje;
  if (¿La clave de idempotencia ya se registro?) then (sí)
    :Rechaza el duplicado (FR-013) y confirma el fichaje original;
    |#LightBlue|Empleado|
    :Ve la confirmacion con la hora exacta de la pulsacion;
    stop
  else (no)
    :Registra el fichaje en UTC (CON-015) aceptando la marca de tiempo del cliente — la hora en que el empleado pulso (FR-013);
    |#LightBlue|Empleado|
    :Ve la confirmacion con la hora exacta de la pulsacion;
    stop
  endif
else (no — FR-013, AC-005)
  |#LightBlue|Script de la pagina (CON-018)|
  :Guarda la pulsacion en localStorage con la marca de tiempo de la pulsacion y una clave de idempotencia (FR-013);
  repeat
    :Reintenta el POST — el servidor aplica la misma idempotencia y la marca de tiempo del cliente;
  repeat while (¿Sin confirmacion y menor de 5 minutos?) is (sí)
  if (¿Confirmado en los 5 minutos?) then (sí)
    |#LightBlue|Empleado|
    :Ve la confirmacion con la hora exacta de la pulsacion;
    stop
  else (no)
    :Comunica el fichaje a RRHH (RRHH lo inserta en UC-005, FR-013);
    stop
  endif
endif
@enduml
```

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
Detalle de Inception (10-20%): los dos CU arquitectónicamente significativos — UC-001 por la complejidad offline/idempotencia y el umbral NFR-001, UC-009 por la invariante global CON-009 — quedan especificados aquí. El RS detalla el resto en Elaboration.

### UC-001 Fichar Entrada o Salida

**UC-001 | Source: FR-001, FR-013** — [Detalle arquitectónicamente significativo] **[Volatilidad: High — la de la columna de la encuesta, fuente única de este artefacto; la motiva el flujo offline de FR-013 (objeto de R003) y el hecho de ser el único comportamiento distribuido del sistema]**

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

- **A1 — Fichaje con la red corporativa caída (FR-013, AC-005):** en el paso 4 el POST no prospera. El script de la página (CON-018) guarda la pulsación en localStorage con su marca de tiempo y clave de idempotencia y reintenta el POST durante un máximo de 5 minutos; el servidor aplica la misma idempotencia y acepta la marca de tiempo del cliente. Pasados los 5 minutos sin confirmación, el empleado comunica el fichaje a RRHH, que lo registra en UC-005. Una acción, una cola, una entidad: nada que reconciliar. Cubre el escenario declarado (diagrama de actividad en la sección Use-Case Diagram).
- **A2 — Duplicado por reintento (FR-013):** un POST cuyo identificador de idempotencia ya se registró se rechaza sin crear un segundo fichaje; el empleado recibe la confirmación del fichaje original.
- **A3 — Par incompleto (FR-005, CON-005):** el empleado terminó su jornada sin fichar salida; no hay autocorrección (excluida del alcance por el Scope Statement). Al día siguiente lo pide a RRHH: la inserción en UC-005 se audita (CON-008) y la fila del día se exporta igualmente con ClockOut y HoursWorked vacíos (CON-005).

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