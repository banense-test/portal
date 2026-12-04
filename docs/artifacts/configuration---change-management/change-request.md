## Document Control
- **Phase:** Elaboración
- **Status:** Ledger vigente — cinco Change Request registradas, cuatro aprobadas con su rol ejecutor y una aparcada para dictamen de arquitectura
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
## Change Request Log
Este documento es el **ledger** del control de cambios. La unidad de cambio no es el documento sino la **issue del SCM**: cada Change Request vive en una sola issue, desde `cr:logged` hasta `cr:complete`, y su estado vivo —las etiquetas y el cuerpo— es lo que el SCM guarda. El ledger no duplica ese estado: lista las que siguen abiertas, con el rol que las tiene, para que cada rol encuentre su trabajo leyendo un solo sitio.

### Convenio de etiquetas — el contrato que todo rol sigue al abrir una issue

| Etiqueta | Quién la pone | Qué fija |
|---|---|---|
| `change-request` | quien abre la issue | la marca de que la issue es un CR y no una consulta ni una nota de otro tipo |
| `cr:logged` | quien abre la issue | el CR está registrado y espera triaje e impacto del CCM |
| `cr:approved` | el CCM | el impacto está analizado, la prioridad asignada, el ejecutor nombrado y el trabajo admitido |
| `cr:deferred-next-iteration` | el CCM | admitido en principio pero fuera de esta iteración; el motivo va en el cuerpo |
| `cr:rejected` | el CCM | no entra: repite un CR abierto, ya está corregido, no traza a un elemento declarado, o el Architect lo rechaza |
| `cr:complete` | el CCM | la corrección está verificada — el artefacto leído, o el PR enlazado fusionado |
| `assigned:<rol-kebab>` | el CCM | el rol dueño del artefacto destino, tal como lo nombra el Development Case (`assigned:implementer`, `assigned:integrator`, `assigned:configuration-manager`, …) |
| `severity:blocker` / `major` / `minor` / `trivial` | quien abre la issue, o el CCM si falta | el efecto sobre el producto, por consecuencia. `blocker`: el producto, su build o su integración no se pueden usar. `major`: una función principal no se ejecuta. `minor`: la función funciona, es una molestia. `trivial`: cosmético |
| `priority:critical` / `high` / `medium` / `low` | **solo el CCM**, por urgencia | cuándo entra. Nunca se deriva de la severidad: son dos ejes |
| `nature:defect` / `enhancement` / `new-feature` / `refactoring` | el CCM en el triaje | qué clase de cambio es |
| `impact:architectural` / `local` / `cross-cutting` | el CCM en el triaje | cuánto alcanza. `architectural` obliga a dictamen del Software Architect antes de aprobar |
| `needs-architect-review` | el CCM | el CR está aparcado esperando dictamen: **no está aprobado** y no se le nombra ejecutor todavía |
| `architect:concurs` / `architect:rejects` | el Software Architect | el dictamen. Con `rejects`, el motivo del Architect es la razón del rechazo y el CCM no la sustituye |

**Severidad y prioridad son independientes.** Una errata en el texto legal de una noticia puede ser `severity:trivial` y `priority:high` si se publica mañana; una función secundaria rota en un artefacto que nadie consume esta iteración puede ser `severity:major` y `priority:low`. El submitter declara la severidad; el CCM asigna la prioridad.

### Estado del registro

**Cinco Change Request abiertas, más dos issues abiertas que no son CR.** La lectura se hizo con `scm_list_issues(open)` y `scm_list_issues(closed)` sobre el tracker del proyecto el 2026-12-04: cinco issues llevan `change-request`, y ninguna issue está cerrada.

Las cinco entraron por `cr:logged` y su triaje está hecho: los cuatro ejes en cada una, el análisis de impacto de cuatro partes y la disposición de la CCB. Cuatro están aprobadas con su rol ejecutor nombrado; una está aparcada esperando el dictamen del Software Architect.

**Las dos que no son CR.** Las issues del tracker que registran la compuerta del SCM —la revisión del PR de cierre pedida y la etiqueta de línea base no escrita— no son peticiones de cambio: no piden modificar ningún artefacto ni requisito, registran que la puerta de integración está en una posición concreta. Su dueño es el rol que la abre y su estado es de él, no de esta disciplina. **No aparecen en la tabla de «Decisions and Status», y su ausencia no es una omisión.**

### Qué cuenta como Change Request y qué no

Un CR existe cuando existe una issue. La frontera no la decide la gravedad del defecto sino quién lo registró y sobre qué:

- **Un defecto registrado por la revisión de hito sobre un artefacto** es un **hallazgo**. Su clave, severidad, dueño y remedio viven en el ledger de hallazgos del Review Record, y su dueño lo corrige en el artefacto.
- **Un defecto registrado como issue del SCM** es un **CR**. Entra aquí, con su triaje y su disposición.
- **Un paso del ciclo de vida de un CR no es un CR.** Abrir una issue por el triaje, por el análisis de impacto o por la disposición de la CCB de una CR que ya tiene issue sería proliferación: a triar, analizar, dictaminar y cerrar se hace sobre la misma issue, como transiciones de etiqueta.

**Por qué esta iteración sí tiene registro y la anterior no.** En Inception no había árbol entregado: los defectos eran prosa de un borrador que su dueño reescribía en el sitio, y una issue habría sido un segundo registro del mismo hecho. En Elaboración hay código empujado y revisado, y un defecto sobre código entregado no se corrige reescribiendo prosa: se corrige con un cambio contra un árbol que ya existe y que alguien tiene que revisar y fusionar. Ese es exactamente el trabajo que este ledger gobierna.

```plantuml
@startuml
title Frontera entre el ledger de hallazgos y el ledger de cambios

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Un defecto o un pedido de cambio llega;
if (existe una issue del SCM\nque lo registre?) then (si)
  :Se tria esa issue — una sola por cambio:
  duplicado, ya corregido, sin traza, aprobado;
else (no)
  if (¿el defecto esta sobre contenido\nentregado y revisable?) then (si)
    :Abre una issue CR con la severidad declarada
    por quien la abre y el analisis de impacto del CCM;
  else (no)
    :El artefacto se corrige en su sitio:
    el hallazgo de revision es su registro;
  endif
endif
:El ledger del Change Request publica
solo las issues que siguen abiertas;
stop

note right
  Lo que decide no es la gravedad: es si el
  contenido es un borrador que su dueno
  reescribe o un arbol que alguien tiene que
  revisar y fusionar.
end note
@enduml
```

### Ciclo de vida y flujo de control

La máquina de estados que rige desde esta fase, con las dos guardas que Elaboración añade: **un CR con impacto arquitectónico no se aprueba sin dictamen**, y **un CR aprobado sin `assigned:<rol>` es un estado ilegal**.

```plantuml
@startuml
title Change Request - maquina de estados refinada para Elaboracion: guardas de arquitectura y de ejecutor

skinparam stateBackgroundColor #F5F5F5
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

state "new\nissue abierta, sin etiquetar" as NEW
state "logged\ncr:logged + los cuatro ejes" as LOGGED
state "needs-architect-review\naparcado, NO aprobado" as PARK
state "approved\ncr:approved + assigned:<rol>" as APPROVED
state "deferred\ncr:deferred-next-iteration" as DEFER
state "rejected\ncr:rejected" as REJECTED
state "complete\ncr:complete" as COMPLETE

[*] --> NEW : cualquier rol reporta un defecto\no pide un cambio
NEW --> LOGGED : CCM la registra con severidad,\nprioridad, naturaleza e impacto
LOGGED --> PARK : impact:architectural\nsin dictamen del Software Architect
PARK --> APPROVED : architect:concurs\ny hay ejecutor nombrable
PARK --> REJECTED : architect:rejects\n(el motivo del Architect es la razon)
LOGGED --> APPROVED : impacto local o cross-cutting\ny ejecutor derivable del Development Case
LOGGED --> DEFER : priority medium o low,\no high sin capacidad en la iteracion
LOGGED --> REJECTED : duplicado / ya corregido /\nsin traza a elemento declarado
APPROVED --> COMPLETE : correccion verificada en el artefacto\no PR enlazado fusionado
APPROVED --> DEFER : sin ejecutor nombrable\n(estado ilegal evitado)
DEFER --> LOGGED : la iteracion siguiente lo retoma
COMPLETE --> [*]
REJECTED --> [*]

note right of PARK
  Un CR con impacto arquitectonico no se
  aprueba sin conformidad del Software
  Architect (RUP Ch.13, CCB tecnica).
  Aparcarlo no es aprobarlo: sigue en
  cr:logged y el ejecutor no se nombra.
end note
note bottom of APPROVED
  cr:approved SIN assigned:<rol> es un
  estado ILEGAL: el ejecutor filtra por esa
  etiqueta y el CR queda invisible para el
  unico rol que puede implementarlo.
end note
note bottom of COMPLETE
  El cierre de una CR de codigo se verifica
  contra el PR fusionado, nunca por lectura
  del codigo (SS-R-09).
end note
@enduml
```

```plantuml
@startuml
title CCB de Elaboracion It-1 - revision de las cinco CR registradas y su disposicion

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:scm_list_issues(open) — el registro son las issues;
partition "Triaje: los cuatro ejes en cada CR" {
  :severidad declarada por quien abre, conservada;
  :prioridad asignada por el CCM, por urgencia;
  :naturaleza e impacto, leidos del artefacto atacado;
  if (impact:architectural?) then (si)
    :needs-architect-review — NO se aprueba;
    note right
      #4 es el caso: la frontera de
      identidad esta ausente, no mal
      configurada. Dictamen pendiente.
    end note
  else (no)
  endif
}

partition "Decision: primero el ejecutor, despues la transicion" {
  :Leer el artefacto destino;
  :Tomar su propietario del Development Case;
  if (hay ejecutor derivable?) then (si)
    :cr:approved + assigned:<rol>;
    note right
      #3 Integrator — .github/workflows/
      #5 #6 #7 Implementer — codigo
    end note
  else (no)
    :cr:deferred-next-iteration con el motivo;
  endif
}

partition "Lo que esta ronda NO decide" {
  :#2 y #8 no son CR: registran la compuerta del
  SCM y su estado es del Configuration Manager
  y del Integrator, no de la CCB;
  :#4 queda aparcado hasta el dictamen de arquitectura;
}

:Republicar el ledger con las CR abiertas y su rol dueno;
stop
@enduml
```

### Métricas — la consulta, no el recuento

El avance, el envejecimiento y la distribución se calculan con `scm_list_issues` filtrado por etiqueta, en el momento en que se necesiten. No se persiste un informe de métricas porque un recuento escrito envejece en cuanto una CR transiciona; lo que se guarda es la consulta:

| Métrica | Consulta | Etiquetas que la componen |
|---|---|---|
| CR registradas y pendientes de triaje | `scm_list_issues(open)` filtrado por `cr:logged` | `cr:logged` |
| Trabajo admitido sin ejecutar | `scm_list_issues(open)` filtrado por `cr:approved` | `cr:approved` + `assigned:<rol>` |
| Trabajo por rol | `scm_list_issues(open)` filtrado por `assigned:<rol>` | una lectura por rol que construye |
| Aparcado esperando dictamen | `scm_list_issues(open)` filtrado por `needs-architect-review` | `needs-architect-review` |
| Distribución por severidad y por prioridad | dos lecturas separadas, nunca una tabla de severidad contra prioridad | `severity:*` · `priority:*` |
| Envejecimiento | fecha de apertura de cada issue frente a la fecha de la iteración en curso | la fecha la lleva la issue, no este documento |

**La lectura de este turno, como punto de partida y no como cifra que se sostenga sola:** cinco registradas, cuatro aprobadas con ejecutor, una aparcada, ninguna cerrada. Se vuelve a derivar con las consultas de arriba; ninguna de esas cantidades se cita como si fuera a seguir siendo cierta.

## Impact Analysis
El análisis de impacto es obligatorio antes de aprobar, y tiene cuatro partes que no se separan: **qué artefactos y qué elementos** cambian, **qué coste** tiene, **qué efecto en el calendario** tiene, y **qué dictamen de arquitectura** exige. Un CR aprobado sin las cuatro es un CR aprobado a ciegas.

### Cómo se mide el impacto

| Dimensión | Cómo se determina | Qué la hace insuficiente |
|---|---|---|
| Artefactos y elementos afectados | se leen el artefacto destino y su tabla de trazabilidad, y se nombran los identificadores afectados — `UC-NNN`, `CLS-NNN`, `INT-NNN`, `TC-NNN`, `FR-NNN`, `NFR-NNN`, `CON-NNN` — nunca el documento por su nombre | nombrar el documento sin nombrar el elemento deja al dueño sin saber qué reescribir |
| Coste | trabajo de agente en tokens y tiempo transcurrido, con sus dos relojes separados: tiempo de agente y tiempo de espera de persona. Este proyecto **no** produce persona-semana, persona-mes, hora-hombre ni puntos de historia (CON-009, Development Case § Guidelines and Procedures). Sin cifra medida, se declara `[ASSUMPTION — requires validation]` y se nombra la base | cualquier cifra en una unidad que no se mide, o una cifra sin base declarada |
| Calendario | la iteración en que el trabajo se ejecuta, por nombre. **Nunca una fecha proyectada** | proyectar una fecha sumando un lapso estimado |
| Dictamen de arquitectura | obligatorio cuando el cambio toca la marca de tiempo del fichaje y su reintento (CON-021, CON-022), la proyección de AD sin copia (CON-012, CON-006), el rastro de auditoría (NFR-003), el despliegue (CON-005, CON-007) o la autenticación OIDC (CON-004). Lo emite el Software Architect sobre el Software Architecture Document | aprobar un cambio con impacto arquitectónico sin ese dictamen |
| Composición de la CCB | técnica: el CCM con el Software Architect. De negocio: el CCM con el Project Manager, y el stakeholder cuando el cambio altera alcance, un criterio de aceptación o una restricción | decidir un cambio de alcance sin el stakeholder |

### Reglas de admisión, en el orden en que se aplican

1. **Duplicado.** Si la issue repite otra abierta sobre el mismo artefacto y el mismo cambio, se cierra `cr:rejected` con el número de la original en el cuerpo. La excepción es una issue titulada «Stakeholder rework: …»: el pedido del stakeholder nunca es el duplicado de otra cosa.
2. **Stakeholder rework.** Una issue con ese título es la orden del stakeholder: se aprueba, con cualquier prioridad y con independencia de la capacidad de la iteración. Nunca se difiere ni se rechaza.
3. **Ya corregido.** Si al leer el artefacto la sección que la issue nombra ya contiene el cambio, se cierra `cr:complete` citando artefacto y sección.
4. **Sin traza.** Si el cambio no traza a un elemento declarado del Work Order —`FR-`, `NFR-`, `CON-`, `AC-`, `BG-`—, no entra como requisito: se cierra `cr:rejected` y, si es una adición no declarada, se registra como `[RECOMMENDATION — requires CR]` en el artefacto que corresponda.
5. **Dictamen pendiente.** Un CR con `impact:architectural` y sin `architect:concurs` no se aprueba: se aparca con `needs-architect-review` y espera.
6. **Ejecutor nombrable.** No se aprueba nada sin un rol que lo ejecute, derivado del propietario del artefacto destino en el Development Case § Roles and Ownership. Sin ejecutor, `cr:deferred-next-iteration` con el motivo.
7. **Aprobado a mitad de iteración.** Entra en la iteración siguiente, salvo que su prioridad sea `critical` o `high`.
8. **Trabajo de otra fase.** Si el cambio es trabajo que el proceso ejecuta en una fase posterior, se abre de todos modos con su rol dueño, y el cuerpo nombra la fase en que se ejecuta. Ni un plan ni un CR adelantan trabajo que el proceso no corre en esta fase.

### La clasificación de impacto, y por qué no se decide por gravedad

La clasificación no la decide la severidad del defecto: un defecto `blocker` puede ser `impact:local` y una mejora `minor` puede tocar una decisión de arquitectura. La decide una sola pregunta: **¿el cambio re-decide arquitectura, o implementa una decisión ya tomada?**

```plantuml
@startuml
title Clasificacion del impacto - cuando un CR exige dictamen de arquitectura y cuando no

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Leer el artefacto que la CR ataca;
if (¿altera una decision que el SAD fija?) then (si)
  :impact:architectural;
  :needs-architect-review;
elseif (¿el mecanismo que esa decision describe\nno existe en absoluto?) then (si)
  :impact:architectural;
  :needs-architect-review;
elseif (¿toca marca de tiempo o reintento,\nproyeccion de AD sin copia, rastro de\nauditoria, despliegue o autenticacion OIDC?) then (si)
  :impact:architectural;
  :needs-architect-review;
else (no)
  :impact:local o impact:cross-cutting;
  :se aprueba con el ejecutor nombrado;
endif

if (¿aparcado?) then (si)
  :No se nombra ejecutor todavia:
  primero el dictamen;
else (no)
  :Primero el ejecutor, despues la transicion;
endif
stop

note right
  La diferencia no es la gravedad: es si el
  cambio re-decide arquitectura o implementa
  una decision ya tomada. El juicio queda
  escrito en el cuerpo de la CR para poder
  auditarlo.
end note
@enduml
```

**La segunda rama es la que decide el caso de esta iteración.** Un mecanismo **ausente** es `impact:architectural` aunque la corrección sea pequeña, porque quién lo construye y dónde vive es una decisión que nadie ha tomado. Un mecanismo **presente cuyo comportamiento no cumple una decisión ya tomada** es `impact:local`, porque no hay nada que decidir: hay algo que implementar. Las cuatro CR aprobadas de este turno son del segundo tipo, y cada una deja escrita la razón en su cuerpo para que la clasificación se pueda auditar.

### El análisis de impacto de las cinco CR de esta iteración

Las cinco comparten dos propiedades que conviene leer juntas, porque son las que hicieron rápida esta ronda:

- **Ninguna toca alcance declarado.** Ninguna añade, recorta ni aplaza un `FR`, un `NFR`, un `AC`, una `CON` ni un `BG`. Son correcciones de la implementación contra requisitos que ya existen, y por eso la CCB que decide es técnica y no se convoca al stakeholder.
- **Cuatro son `impact:local` y una `impact:architectural`.** Las cuatro locales tienen, cada una, su razón escrita: `CLS-008` ya está en el Design Model (reintento), `SS-F-02` ya fija las dos capas de acotación (histórico), el propietario del flujo ya está asignado (CI) y la decisión de `elemento_afectado` ya está tomada (categoría). La arquitectónica es la identidad, porque el mecanismo que CON-004 describe no existe en el árbol entregado.

| CR | Severidad declarada | Prioridad asignada | Impacto | Disposición de la CCB | Ejecutor |
|---|---|---|---|---|---|
| #3 CI en verde sin ejecutar pruebas | `major` | `high` | `local` | Aprobada | Integrator |
| #4 identidad desde cabecera del cliente | `blocker` | `critical` | `architectural` | **Aparcada** — `needs-architect-review` | sin nombrar hasta el dictamen |
| #5 reintento sin punto de costura | `major` | `high` | `local` | Aprobada | Implementer |
| #6 acotación solo en la capa visual | `major` | `high` | `local` | Aprobada | Implementer |
| #7 categoría sin comprobar existencia | `major` | `high` | `local` | Aprobada | Implementer |

**Por qué cuatro CR comparten `priority:high`.** La prioridad se asigna por urgencia y las cuatro tienen la misma urgencia por una razón verificable y no por comodidad: cada una bloquea un criterio de salida de esta iteración. #3 sostiene la evidencia de ejecución (E2), #5 bloquea cuatro casos de AC-005 y con ellos el recorrido completo de UC-001 (E1), #6 deja sin cubrir la mitad de acotación del histórico (E1), #7 deja el rastro de NFR-003 con un actor que no existe (E6). Con prioridad `high`, ninguna se difiere a la iteración siguiente.

## Decisions and Status
**Cinco Change Request abiertas.** Esta tabla es la única lista de trabajo pendiente por cambio: una fila por issue abierta, con el rol dueño de su ejecución. El estado vivo de cada una —etiquetas, cuerpo y comentarios— está en su issue; aquí consta solo lo que el rol necesita para encontrar su trabajo.

| Issue | Artefacto § sección | Rol dueño | Cambio requerido |
|---|---|---|---|
| #3 CI en verde sin ejecutar pruebas | `.github/workflows/ci.yml` — trabajo `Pruebas` | **Integrator** | El trabajo deja de informar de éxito cuando no ha ejecutado ninguna prueba: falla al no encontrar proyecto de prueba, o deja de declararse como evidencia de ejecución |
| #5 reintento del fichaje sin punto de costura | `CLS-008` del Design Model · `src/Portal.Web/Pages/Fichajes.cshtml` · `tests/Portal.Tests/Portal.Tests.csproj` | **Implementer** | El mecanismo de reintento existe como unidad con enviador inyectable, el proyecto de prueba referencia al que la contiene, y se ejercen sin red real las tres situaciones: red cortada, POST repetido con la misma clave y techo de cinco minutos agotado |
| #6 acotación por dueño solo en la capa visual | `SS-F-02` · `INT-002` · `src/Portal.Clockings/ServicioDeFichajes.cs` | **Implementer** | El servicio de dominio compara el sujeto de la sesión con el empleado del argumento en las dos operaciones de lectura de marcas |
| #7 categoría del trabajador sin comprobar existencia en AD | `FR-010` · `NFR-003` · `CON-012` · `INT-004` · `CLS-016` | **Implementer** | La asignación consulta el directorio antes de escribir: un identificador que no resuelve a una persona se rechaza sin escribir ni la fila de categoría ni el registro de auditoría |
| #4 identidad resuelta desde una cabecera que escribe el cliente | `CON-004` · `SS-F-02` · `NFR-003` · `CLS-009` · `CLS-010` · `INT-001` | **Software Architect — dictamen primero** | Registro del manejador OIDC contra el emisor, validación del token, lectura del claim de grupo y contrato de nivel de permiso cuando el token no trae el claim. El ejecutor de la corrección se nombra cuando el dictamen conste |

**Cómo se lee la tabla.** Las cuatro primeras filas son trabajo admitido que espera a su dueño en esta iteración. La quinta no es trabajo de corrección todavía: es un dictamen de arquitectura pendiente, y el cambio que describe no se ejecuta hasta que ese dictamen exista. Un rol que lea la quinta fila y empiece a implementar estaría re-decidie ndo arquitectura, que es lo que la guarda de la CCB existe para impedir.

```plantuml
@startuml
title Workflow asignado por la CCB - que rol ejecuta que CR, sobre que artefacto

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Issue del SCM — el CR" {
  component "#3 CI en verde sin pruebas\nseverity:major · priority:high" as I3
  component "#4 identidad desde cabecera\nseverity:blocker · priority:critical" as I4
  component "#5 reintento sin costura\nseverity:major · priority:high" as I5
  component "#6 acotacion solo en la vista\nseverity:major · priority:high" as I6
  component "#7 categoria sin comprobar AD\nseverity:major · priority:high" as I7
}

package "Rol ejecutor" {
  component "Integrator" as INT
  component "Implementer" as IMP
  component "Software Architect\n(dictamen previo)" as ARQ
}

package "Artefacto destino" {
  component ".github/workflows/ci.yml" as CI
  component "Portal.Web +\nPortal.Tests" as WEB
  component "Portal.Clockings" as CLO
  component "Portal.Directory" as DIR
  component "SAD — decision de identidad" as SAD
}

I3 --> INT
INT --> CI
I5 --> IMP
IMP --> WEB
I6 --> IMP
IMP --> CLO
I7 --> IMP
IMP --> DIR
I4 --> ARQ
ARQ --> SAD

note right of I4
  Aparcado: needs-architect-review.
  Sin ejecutor hasta que el dictamen
  conste. El bloqueo es el mecanismo
  ausente, no el defecto.
end note
note bottom of IMP
  Un rol, tres CR: el propietario del
  artefacto destino, leido del Development
  Case y no elegido aqui.
end note
@enduml
```

### Lo que el ledger no recoge, y por qué

**Dos issues del tracker registran la compuerta del SCM y no aparecen en la tabla.** No son peticiones de cambio: no piden modificar un artefacto ni un requisito, registran que la puerta de integración está en una posición concreta. Su dueño es el rol que las abrió, su estado es de él, y la CCB no tiene nada que decidir sobre ellas. Meterlas en esta tabla obligaría a un rol a leerlas como trabajo admitido y no lo son.

**Los hallazgos de la revisión no aparecen aquí.** Un defecto que la revisión de hito registra sobre un artefacto es un hallazgo: su clave, severidad, dueño y remedio viven en el Review Record, y su dueño lo corrige en el artefacto. Entra en este ledger solo cuando alguien lo registra como issue del SCM, y entonces entra como CR con su triaje.

### Cómo entra un cambio en este registro

```plantuml
@startuml
title Admision de un cambio — el orden en que el CCM aplica las reglas

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Leer la issue y el artefacto que nombra;
if (¿lleva el titulo Stakeholder rework?) then (si)
  :Aprobada siempre: es la orden del
  stakeholder. Nunca se difiere ni se rechaza;
elseif (¿repite otra issue abierta?) then (si)
  :cr:rejected, cerrada con el numero
  de la original en el cuerpo;
elseif (¿el cambio ya esta en el artefacto?) then (si)
  :cr:complete, cerrada citando
  artefacto y seccion;
elseif (¿traza a un elemento declarado?) then (no)
  :cr:rejected; si es una adicion no declarada,
  [RECOMMENDATION - requires CR] en el artefacto;
else (si)
  :Analisis de impacto en sus cuatro partes;
  :Prioridad asignada por urgencia, nunca por severidad;
  if (¿impact:architectural y sin dictamen?) then (si)
    :needs-architect-review — aparcada,
    sin ejecutor y sin aprobar;
  else (no)
    :Nombrar el ejecutor desde el Development Case;
    if (¿hay ejecutor derivable?) then (si)
      :cr:approved + assigned:<rol>;
      note right
        Aprobar a mitad de iteracion entra
        en la SIGUIENTE, salvo que la
        prioridad sea critical o high.
      end note
    else (no)
      :cr:deferred-next-iteration con el motivo;
    endif
  endif
endif
stop
@enduml
```

### Por qué ninguna CR se ha cerrado en este turno

El cierre de una CR de código no se verifica leyendo el código: `SS-R-09` prohíbe exactamente esa sustitución. Se verifica contra el PR enlazado fusionado. La lectura del tracker devuelve **un solo pull request abierto y ninguno fusionado**, de modo que ninguna de las cuatro aprobadas tiene implementación que verificar. Las cuatro siguen en `cr:approved` y se reexaminan en la revisión de la iteración siguiente.

Esto no es una omisión del ledger: es el estado correcto de una ronda en la que la CCB acaba de admitir el trabajo. Un ledger que cerrase las CR al aprobarlas daría por corregido lo que nadie ha corregido.

### Cómo se lee la tabla

Las cuatro primeras filas son trabajo admitido que espera a su dueño en esta iteración. La quinta no es trabajo de corrección todavía: es un dictamen de arquitectura pendiente, y el cambio que describe no se ejecuta hasta que ese dictamen exista. Un rol que lea la quinta fila y empiece a implementar estaría re-decidie ndo arquitectura, que es lo que la guarda de la CCB existe para impedir.

**La quinta fila lleva dueño y no lleva aprobación, y las dos cosas son deliberadas.** `assigned:software-architect` nombra al dueño del artefacto destino —el Software Architecture Document— porque es el único rol que puede hacer lo que esa CR necesita a continuación, que es dictaminar. `cr:approved` no está, porque aprobar sin ese dictamen es lo que la guarda impide. Sin la etiqueta de asignación la CR sería invisible para el único rol que puede desbloquearla. Cuando el dictamen conste, el CCM sustituye el dueño por el ejecutor de la corrección en la misma transición que aprueba: nunca dos dueños a la vez.

