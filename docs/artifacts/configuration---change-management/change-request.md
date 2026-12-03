## Document Control
- **Phase:** Inception
- **Status:** Borrador para revisión de hito
- **Milestone Target:** LCO — no alcanzado; este documento no declara cerrado ningún hito
## Change Request Log
Este documento es el **ledger** del control de cambios. La unidad de cambio no es el documento sino la **issue del SCM**: cada Change Request vive en una sola issue, desde `cr:logged` hasta `cr:complete`, y su estado vivo —las etiquetas y el cuerpo— es lo que el SCM guarda. El ledger no duplica ese estado: lista las que siguen abiertas, con el rol que las tiene, para que cada rol encuentre su trabajo leyendo un solo sitio.

### Convenio de etiquetas — el contrato que todo rol sigue al abrir una issue

| Etiqueta | Quién la pone | Qué fija |
|---|---|---|
| `change-request` | quien abre la issue | la marca de que la issue es un CR y no una consulta ni una nota |
| `cr:logged` | quien abre la issue | el CR está registrado y espera análisis de impacto del CCM |
| `cr:approved` | el CCM | el impacto está analizado, la prioridad asignada y el trabajo admitido |
| `cr:rejected` | el CCM | no entra: repite un CR abierto, ya está corregido en el artefacto, o no traza a un elemento declarado |
| `cr:complete` | el CCM | la corrección está verificada leyendo el artefacto destino, no por espera de un pull request |
| `assigned:<rol-kebab>` | el CCM | el rol dueño del artefacto destino, tal como lo nombra el Development Case (por ejemplo `assigned:software-architect`) |
| `severity:blocker` / `major` / `minor` / `trivial` | quien abre la issue, o el CCM si falta | el efecto sobre el producto, por consecuencia. `blocker`: el producto, su build o su integración no se pueden usar. `major`: una función principal no se ejecuta. `minor`: la función funciona, es una molestia menor. `trivial`: cosmético |
| `priority:critical` / `high` / `medium` / `low` | **solo el CCM**, por urgencia | cuándo entra. Nunca se deriva de la severidad: son dos ejes |

**Severidad y prioridad son independientes.** Una errata en el texto legal de una noticia puede ser `severity:trivial` y `priority:high` si se publica mañana; una función secundaria rota en un artefacto que nadie consume esta iteración puede ser `severity:major` y `priority:low`. El submitter declara la severidad; el CCM asigna la prioridad.

### Estado del registro

**El registro está vacío: ninguna issue en el tracker del SCM, en ningún estado.** La comprobación se hizo sobre `scm_list_issues(state=open)` y sobre `scm_list_issues(state=all)` en esta iteración y las dos devuelven vacío, así que no hay CR que triar, abrir, verificar ni cerrar.

### Qué cuenta como Change Request y qué no

Un CR existe cuando existe una issue. El defecto que la revisión de hito registra sobre un artefacto es un hallazgo, y su registro es el ledger de hallazgos, no este; su dueño lo corrige en el artefacto, no en una issue. Abrir una issue por cada hallazgo, por cada paso de triaje o por cada disposición de la CCB sería proliferación de estados de ciclo de vida: un cambio es una sola issue desde `cr:logged` hasta `cr:complete` y, mientras no haya issue, el cambio no entra en este ledger.

La frontera que decide cuál de los dos ledgers lleva el caso:

```plantuml
@startuml
title Frontera entre el ledger de hallazgos y el ledger de cambios (Inception: todavia sin linea base)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Un defecto o un pedido de cambio llega\no por una issue del SCM o por la revision de hito;
if (existe una issue del SCM\nque lo registre?) then (si)
  :Se tria esa issue — una sola por cambio:
  duplicado, ya corregido, sin traza, aprobado;
else (no)
  if (existe una linea base cuyo contenido\nya no se pueda reescribir?) then (si)
    :Abre una issue CR con la severidad declarada
    por quien la abre y el rol dueno del artefacto destino;
  else (no)
    :El artefacto se corrige en su sitio:
    el hallazgo de revision es su registro;
  endif
endif
:El ledger del Change Request publica
solo las issues que siguen abiertas;
stop

note right
  En Inception no hay linea base todavia:
  los artefactos son el borrador que la
  revision de hito corrige antes de que
  se etiquete nada. La primera etiqueta
  llega al cerrar Elaboration It-1.
end note
@enduml
```

Consecuencia para el trabajo abierto de este hito: los tres hallazgos que la revisión deja sin cerrar se corrigen reescribiendo la sección del artefacto que los nombra. No hace falta una disposición de la CCB para tocar contenido que todavía nadie ha etiquetado, y una issue abierta para ellos no aportaría control: añadiría un segundo registro del mismo hecho.

### Ciclo de vida y flujo de control

```plantuml
@startuml
title Change Request — una issue, un ciclo de vida; el CCM es el portero de cada transicion

state "new\nissue abierta, sin etiquetar" as NEW
state "logged\ncr:logged" as LOGGED
state "approved\ncr:approved + assigned:<rol>" as APPROVED
state "complete\ncr:complete" as COMPLETE
state "rejected\ncr:rejected" as REJECTED

[*] --> NEW : cualquier rol reporta un defecto\nsobre un artefacto o pide un cambio en el
NEW --> LOGGED : CCM la registra como CR\n(change-request + cr:logged,\nseveridad declarada por quien la abre)
LOGGED --> APPROVED : analisis de impacto completo\n+ prioridad asignada por el CCM\n+ dictamen del Software Architect si toca arquitectura
LOGGED --> REJECTED : repite otra issue abierta /\nla correccion ya esta en el artefacto /\nno traza a un elemento declarado
APPROVED --> COMPLETE : el CCM lee el artefacto destino\ny verifica la correccion
COMPLETE --> [*]
REJECTED --> [*]

note right of LOGGED
  No se aprueba nada sin analisis de impacto:
  artefactos y elementos afectados, coste,
  calendario y dictamen de arquitectura
  cuando el cambio la toca.
end note
note bottom of APPROVED
  La aprobacion nombra el rol dueno del
  artefacto destino y la iteracion en que el
  trabajo se ejecuta. Aprobado a mitad de
  iteracion entra en la SIGUIENTE, salvo
  que sea critico o de alta prioridad.
end note
@enduml
```

```plantuml
@startuml
title Control de cambios — lo que el CCM ejecuta cada iteracion

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Listar las issues abiertas del SCM\ny los artefactos del proyecto;

while (¿queda una issue abierta sin etiqueta change-request?) is (si)
  if (¿repite otra issue abierta\nsobre el mismo artefacto y el mismo cambio?) then (si)
    :cr:rejected y cerrada\n— cuerpo anotado con «Duplicate of #N»;
  else (no)
    :Leer el artefacto y la seccion que la issue nombra;
    if (¿el cambio ya esta en ese contenido?) then (si)
      :cr:complete y cerrada\n— cuerpo anotado con el artefacto y la seccion;
    else (no)
      :Tomar el rol dueno del artefacto\nen el Development Case §Roles and Ownership;
      if (¿el proceso ejecuta este trabajo en esta fase?) then (si)
        :cr:approved + assigned:<rol>\n— cuerpo anotado con fecha y rol dueno;
      else (no)
        :cr:approved + assigned:<rol>\n— el cuerpo nombra la fase en que el proceso lo ejecuta;
      endif
    endif
  endif
endwhile (no)

while (¿queda un CR aprobado en una iteracion anterior?) is (si)
  :Leer el artefacto destino y la seccion que nombra;
  if (¿correccion verificada?) then (si)
    :cr:complete, cerrada\n— cuerpo anotado con el artefacto y la seccion;
  else (no)
    :Sigue abierto: su dueno lo lee\nen el ledger la iteracion siguiente;
  endif
endwhile (no)

:Escribir la seccion «Decisions and Status»\ndel artifact Change Request:\nuna fila por CR abierto con su rol dueno;
stop

note right
  Una sola issue por CR, de cr:logged a cr:complete.
  Aprobar, analizar el impacto, dictaminar y
  cerrar son transiciones de etiqueta sobre esa
  misma issue, nunca issues nuevas.
end note
@enduml
```

## Impact Analysis

El análisis de impacto es obligatorio antes de aprobar, y tiene cuatro partes que no se separan: **qué artefactos y qué elementos** cambian, **qué coste** tiene, **qué efecto en el calendario** tiene, y **qué dictamen de arquitectura** exige. Un CR aprobado sin las cuatro es un CR aprobado a ciegas.

### Cómo se mide el impacto

| Dimensión | Cómo se determina | Qué la hace insuficiente |
|---|---|---|
| Artefactos y elementos afectados | se leen el artefacto destino y su tabla de trazabilidad, y se nombran los identificadores afectados — `UC-NNN`, `CLS-NNN`, `COMP-NNN`, `FR-NNN`, `NFR-NNN` — nunca el documento por su nombre | nombrar el documento sin nombrar el elemento deja al dueño sin saber qué reescribir |
| Coste | trabajo de agente en tokens y tiempo transcurrido, con sus dos relojes separados: tiempo de agente y tiempo de espera de persona. Este proyecto **no** produce persona-semana, persona-mes, hora-hombre ni puntos de historia: son unidades que este sistema no mide (CON-009, Development Case § Guidelines and Procedures). Sin cifra medida, se declara `[ASSUMPTION — requires validation]` y se nombra la base | cualquier cifra en una unidad que no se mide, o una cifra sin base declarada |
| Calendario | la iteración en que el trabajo se ejecuta, por nombre. **Nunca una fecha proyectada**: una fecha calculada a partir de una suposición se lee después como una observación | proyectar una fecha sumando un lapso estimado |
| Dictamen de arquitectura | obligatorio cuando el cambio toca la marca de tiempo del fichaje y su reintento (CON-021, CON-022), la proyección de AD sin copia (CON-012, CON-006), el rastro de auditoría de dos formas (NFR-003), el despliegue (CON-005, CON-007) o la autenticación OIDC (CON-004). Lo emite el Software Architect sobre el Software Architecture Document | aprobar un cambio con impacto arquitectónico sin ese dictamen |
| Composición de la CCB | técnica: el CCM con el Software Architect. De negocio: el CCM con el Project Manager, y el stakeholder cuando el cambio altera alcance, un criterio de aceptación o una restricción | decidir un cambio de alcance sin el stakeholder |

### Reglas de admisión, en el orden en que se aplican

1. **Duplicado.** Si la issue repite otra abierta sobre el mismo artefacto y el mismo cambio, se cierra `cr:rejected` con el número de la original en el cuerpo. La excepción es una issue titulada «Stakeholder rework: …»: el pedido del stakeholder nunca es el duplicado de otra cosa.
2. **Ya corregido.** Si al leer el artefacto y la sección que la issue nombra el cambio ya está en ese contenido, se cierra `cr:complete` citando artefacto y sección. La verificación es leer el artefacto, no esperar un pull request.
3. **Sin traza.** Si el cambio no traza a un elemento declarado del Work Order —`FR-`, `NFR-`, `CON-`, `AC-`, `BG-`—, no entra como requisito: se cierra `cr:rejected` y, si es una adición no declarada, se registra como `[RECOMMENDATION — requires CR]` en el artefacto que corresponda.
4. **Trabajo de otra fase.** Si el cambio es trabajo que el proceso ejecuta en una fase posterior, se abre de todos modos con su rol dueño, y el cuerpo nombra la fase y la iteración en que se ejecuta. Ni un plan ni un CR adelantan trabajo que el proceso no corre en esta fase.
5. **Aprobado a mitad de iteración.** Entra en la iteración siguiente, salvo que su prioridad sea `critical` o `high`.

### Ciclo de vida y flujo de control

```plantuml
@startuml
title Change Request — una issue, un ciclo de vida; el CCM es el portero de cada transicion

state "new\nissue abierta, sin etiquetar" as NEW
state "logged\ncr:logged" as LOGGED
state "approved\ncr:approved + assigned:<rol>" as APPROVED
state "complete\ncr:complete" as COMPLETE
state "rejected\ncr:rejected" as REJECTED

[*] --> NEW : cualquier rol reporta un defecto\nsobre un artefacto o pide un cambio en el
NEW --> LOGGED : CCM la registra como CR\n(change-request + cr:logged,\nseveridad declarada por quien la abre)
LOGGED --> APPROVED : analisis de impacto completo\n+ prioridad asignada por el CCM\n+ dictamen del Software Architect si toca arquitectura
LOGGED --> REJECTED : repite otra issue abierta /\nla correccion ya esta en el artefacto /\nno traza a un elemento declarado
APPROVED --> COMPLETE : el CCM lee el artefacto destino\ny verifica la correccion
COMPLETE --> [*]
REJECTED --> [*]

note right of LOGGED
  No se aprueba nada sin analisis de impacto:
  artefactos y elementos afectados, coste,
  calendario y dictamen de arquitectura
  cuando el cambio la toca.
end note
note bottom of APPROVED
  La aprobacion nombra el rol dueno del
  artefacto destino y la iteracion en que el
  trabajo se ejecuta. Aprobado a mitad de
  iteracion entra en la SIGUIENTE, salvo
  que sea critico o de alta prioridad.
end note
@enduml
```

```plantuml
@startuml
title Control de cambios — lo que el CCM ejecuta cada iteracion

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Listar las issues abiertas del SCM\ny los artefactos del proyecto;

while (¿queda una issue abierta sin etiqueta change-request?) is (si)
  if (¿repite otra issue abierta\nsobre el mismo artefacto y el mismo cambio?) then (si)
    :cr:rejected y cerrada\n— cuerpo anotado con «Duplicate of #N»;
  else (no)
    :Leer el artefacto y la seccion que la issue nombra;
    if (¿el cambio ya esta en ese contenido?) then (si)
      :cr:complete y cerrada\n— cuerpo anotado con el artefacto y la seccion;
    else (no)
      :Tomar el rol dueno del artefacto\nen el Development Case §Roles and Ownership;
      if (¿el proceso ejecuta este trabajo en esta fase?) then (si)
        :cr:approved + assigned:<rol>\n— cuerpo anotado con fecha y rol dueno;
      else (no)
        :cr:approved + assigned:<rol>\n— el cuerpo nombra la fase en que el proceso lo ejecuta;
      endif
    endif
  endif
endwhile (no)

while (¿queda un CR aprobado en una iteracion anterior?) is (si)
  :Leer el artefacto destino y la seccion que nombra;
  if (¿correccion verificada?) then (si)
    :cr:complete, cerrada\n— cuerpo anotado con el artefacto y la seccion;
  else (no)
    :Sigue abierto: su dueno lo lee\nen el ledger la iteracion siguiente;
  endif
endwhile (no)

:Escribir la seccion «Decisions and Status»\ndel artifact Change Request:\nuna fila por CR abierto con su rol dueno;
stop

note right
  Una sola issue por CR, de cr:logged a cr:complete.
  Aprobar, analizar el impacto, dictaminar y
  cerrar son transiciones de etiqueta sobre esa
  misma issue, nunca issues nuevas.
end note
@enduml
```

## Decisions and Status
**Ningún Change Request abierto.** Esta tabla es la única lista de trabajo pendiente por cambio: una fila por issue abierta, con el rol que la tiene.

| Issue | Artefacto § sección | Rol dueño | Cambio requerido |
|---|---|---|---|
| — | — | — | Ninguno |

### Lo que el ledger no recoge, y por qué

Los tres hallazgos que la revisión de este hito deja sin cerrar no son Change Requests y no se abren como issues:

| Hallazgo | Severidad | Artefacto | Dueño del rework |
|---|---|---|---|
| `Use-Case Model#F1` | Major | Use-Case Model § Traceability | System Analyst |
| `Iteration Plan#F2` | Major | Iteration Plan § Iteration Objectives / Fine-Grained Plan / Agent Profile | Project Manager |
| `Iteration Plan#F1` | Minor | Iteration Plan § Fine-Grained Plan | Project Manager |

Son defectos de contenido en artefactos que aún no están etiquetados, y su dueño los corrige reescribiendo la sección que el hallazgo nombra. Su estado vive en el ledger de hallazgos del Review Record; este documento no lo duplica. En la primera línea base —al cerrar Elaboration It-1— un cambio sobre contenido etiquetado sí entra por aquí, con su issue, su análisis de impacto y su rol dueño.

### Cómo entra un cambio en este registro

```plantuml
@startuml
title Admision de un cambio — el orden en que el CCM aplica las reglas

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Leer la issue y el artefacto que nombra;
if (¿repite otra issue abierta\nsobre el mismo artefacto y el mismo cambio?) then (si)
  :cr:rejected, cerrada;
  note right: el pedido del stakeholder\nnunca es el duplicado
elseif (¿el cambio ya esta en ese contenido?) then (si)
  :cr:complete, cerrada\ncitando artefacto y seccion;
elseif (¿traza a un elemento declarado?) then (no)
  :cr:rejected;\nsi es una adicion, se registra como\n[RECOMMENDATION — requires CR];
else (si)
  :Analisis de impacto en sus cuatro partes:
  elementos afectados, coste en las dos monedas,
  iteracion por nombre, dictamen de arquitectura
  cuando el cambio la toca;
  :prioridad asignada por el CCM, por urgencia;
  :cr:approved + assigned:<rol-kebab>;
endif
stop

note bottom
  Aprobado a mitad de iteracion entra en la
  SIGUIENTE, salvo priority:critical o priority:high.
end note
@enduml
```

