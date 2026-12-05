## Document Control
- **Phase:** Elaboración
- **Status:** Ledger vigente — toda CR abierta tiene rol ejecutor nombrado y ninguna espera dictamen de arquitectura. La lista viva es la tabla de «Decisions and Status», recompuesta contra el registro de issues y no contada aquí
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

**La lista de CR abiertas es la tabla de «Decisions and Status», y solo esa.** Se recompone contra `scm_list_issues(open)` filtrado por `change-request` cada vez que se publica; esta sección no la repite ni la cuenta, por la razón que la regla 10 de «Impact Analysis» escribe.

**Lo que sí consta aquí es la frontera del registro**, porque no depende de cuántas issues haya: qué cuenta como CR y qué no, qué etiqueta hace qué, y qué se exige antes de aprobar. Eso no envejece cuando una issue transiciona.

**Las issues del tracker que no son CR.** Una issue que registra la posición de una compuerta de integración, la falta de una etiqueta de línea base, o la adjudicación de configuración de un residuo del árbol **no es una petición de cambio**: no pide modificar ningún artefacto, requisito ni código, y su dueño es el rol que la abre. No llevan `change-request` y no aparecen en la tabla. **Su ausencia es deliberada y no una omisión:** etiquetarlas como CR crearía un segundo registro de hechos que ya tienen dueño —los hallazgos `Implementation Model#F*` son el registro del rework del código y el pedigree de una etiqueta es del Configuration Manager— y obligaría a un rol a leerlas como trabajo admitido cuando no lo son.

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

La máquina de estados que rige desde esta fase, con las dos guardas que Elaboración añade: **un CR con impacto arquitectónico no se aprueba sin dictamen**, y **un CR aprobado sin `assigned:<rol>` es un estado ilegal**. El procedimiento que la CCB ejecuta en cada ronda, en el orden que las guardas imponen —primero el dictamen si lo hay, luego el ejecutor, luego la transición, y el cierre solo contra una fusión— es el del diagrama de actividad que sigue.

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
title CCB de Elaboracion - el procedimiento, y lo que cada ronda decide

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:scm_list_issues(open) — el registro son las issues;
partition "Triaje: los cuatro ejes en cada CR" {
  :severidad declarada por quien abre, conservada
  salvo que contradiga la tabla de consecuencia;
  :prioridad asignada por el CCM, por urgencia;
  :naturaleza e impacto, leidos del artefacto atacado;
  if (¿impact:architectural?) then (si)
    :needs-architect-review — NO se aprueba;
  else (no)
  endif
}

partition "Decision: primero el ejecutor, despues la transicion" {
  :Leer el artefacto destino;
  :Tomar su propietario del Development Case;
  if (¿hay ejecutor derivable?) then (si)
    :cr:approved + assigned:<rol>
    en la misma transicion;
  else (no)
    :cr:deferred-next-iteration con el motivo;
  endif
}

partition "Cierre" {
  :Comprobar si el PR enlazado esta fusionado;
  note right
    SS-R-09: el cierre de una CR de codigo
    nunca se verifica leyendo el codigo.
  end note
  if (¿hay PR fusionado?) then (si)
    :cr:complete y se cierra la issue;
  else (no)
    :sigue en cr:approved y se reexamina;
  endif
}

:Republicar el ledger con las CR abiertas y su rol dueno;
stop
@enduml
```

**La transición de estacionamiento y la de aprobación no son la misma, y confundirlas es el error que la guarda impide.** Un CR `impact:architectural` entra en `needs-architect-review` con dueño —el rol que emite el dictamen— y sin `cr:approved`; cuando el dictamen consta, `architect:concurs` permite la transición a `approved`, y esa transición lleva en el mismo acto el nombre del ejecutor de la corrección. Si el dictamen nombra a otro rol que el dueño del estacionamiento, la etiqueta `assigned:` se sustituye, nunca se acumula: dos dueños en una CR es un rol sin trabajo.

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

**Ninguna cifra de este documento se sostiene sola.** Cada cantidad que aquí aparezca se vuelve a derivar con la consulta de su fila; lo que se cita de una issue es su número, nunca su estado.

**Las dos lecturas que sí conviene hacer en cada ronda, porque un rojo en ellas significa un rol sin trabajo visible:** cuántas `cr:approved` no llevan `assigned:<rol>` —estado ilegal: el ejecutor filtra por esa etiqueta y la CR le queda invisible— y cuántas `cr:approved` llevan más de una ronda sin PR enlazado, que es el síntoma de una aprobación que nadie ejecuta.

### El modelo de datos del CR — los atributos obligatorios y dónde vive cada uno

Los atributos que RUP Ch.13 exige a un cambio no viven todos en el mismo sitio, y confundirlos es lo que hace que un triaje parezca completo y no lo esté: hay atributos que **son una etiqueta** —filtrables, uno por eje, sin prosa— y atributos que **son una sección del cuerpo** y no se pueden reducir a una etiqueta sin perder el dato.

| Atributo | Dónde vive | Por qué ahí |
|---|---|---|
| Número, título, estado | la issue | inmutable y único; es lo que la hace localizable por todos los roles |
| Ciclo de vida | etiqueta `cr:*` | una sola a la vez, y es lo que filtra cada rol para encontrar su trabajo |
| Severidad | etiqueta `severity:*` | un valor de cuatro, declarado por quien abre |
| Prioridad | etiqueta `priority:*` | un valor de cuatro, asignado solo por el CCM |
| Naturaleza | etiqueta `nature:*` | un valor de cuatro, del triaje |
| Impacto | etiqueta `impact:*` | un valor de tres; `architectural` arrastra la guarda del dictamen |
| Rol ejecutor | etiqueta `assigned:<rol>` | es literalmente el filtro con el que un rol encuentra su trabajo |
| Origen y causa raíz | cuerpo | prosa con la reproducción: no cabe en una etiqueta sin perder lo que hace falta para reproducir |
| Artefactos y elementos afectados | cuerpo, por identificador | son varios y tienen que poder nombrarse uno a uno |
| Coste | cuerpo | dos relojes y una unidad que este sistema no mide; una etiqueta lo falsearía |
| Calendario | cuerpo | la iteración por nombre; una fecha no se admite en ninguna forma |
| Dictamen de arquitectura | etiqueta `architect:*` + cuerpo con la razón | el sentido del dictamen está en la razón, no en el valor |
| Reproducción y veredicto de la CCB | cuerpo, acumulado | es la historia de la issue y no se reescribe |

```plantuml
@startuml
title Modelo de datos del Change Request - donde vive cada atributo obligatorio

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "La issue del SCM - el registro unico" {
  class "ChangeRequest" as CR {
    numero : entero «inmutable»
    titulo : texto
    cuerpo : markdown «acumulativo»
    estado : open | closed
  }
  class "Etiquetas" as LAB {
    cicloDeVida : una sola
    severity : una de cuatro
    priority : una de cuatro
    nature : una de cuatro
    impact : uno de tres
    executor : assigned:<rol> | vacio
  }
}

package "Atributos de RUP Ch.13 - obligatorios antes de aprobar" {
  class "Origen" as ORG {
    quienLoAbre : rol
    severidadDeclarada : severity:*
  }
  class "Causa raiz" as CAU {
    donde : issue + reproduccion
  }
  class "Artefactos afectados" as ART {
    artefactos : lista por seccion
    elementos : UC, CLS, INT, TC, FR, NFR, CON
  }
  class "Coste" as COS {
    tokens : medido o ASSUMPTION
    tiempoDeAgente : medido
    colaHumana : medido, aparte
  }
  class "Calendario" as CAL {
    iteracion : por nombre
    fechaProyectada : PROHIBIDA
  }
  class "Prioridad" as PRI {
    ejeDeUrgencia : asignado por el CCM
  }
  class "Dictamen" as DIC {
    exigido : si impact:architectural
    emisor : Software Architect
  }
}

CR *-- LAB
CR --> ORG : cuerpo
CR --> CAU : cuerpo
CR --> ART : cuerpo
CR --> COS : cuerpo
CR --> CAL : cuerpo
CR --> PRI : etiqueta
CR --> DIC : etiqueta + cuerpo

note right of LAB
  Una sola etiqueta de ciclo de vida a la
  vez. Severidad y prioridad son ejes
  distintos: la primera la declara quien
  abre, la segunda solo el CCM.
end note
note bottom of CAL
  El calendario es una iteracion por nombre.
  Una fecha proyectada se leeria despues
  como una observacion, y no lo es.
end note
note bottom of COS
  Los dos relojes se registran separados y
  nunca se suman. Sin cifra medida, se
  declara ASSUMPTION con su base.
end note
@enduml
```

**El efecto práctico de esta separación, y por qué se escribe.** Un rol que busca trabajo no lee prosa: filtra por `cr:approved` y por `assigned:<su-rol>`. Un revisor que audita una decisión no filtra: lee el cuerpo, que es donde están la reproducción, el impacto y la razón del veredicto. Si un atributo que un rol necesita para filtrar se quedase solo en el cuerpo, ese rol no lo encontraría; si un atributo que hay que leer se comprimiese a una etiqueta, el dato se perdería. Las dos cosas ocurren en un triaje hecho deprisa, y las dos se evitan con la tabla de arriba.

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
9. **Una corrección, un registro.** Si un hallazgo de revisión y una CR describen la misma corrección sobre el mismo artefacto, con el mismo ejecutor y la misma condición de cierre, no se abre una segunda issue: la corrección se ejecuta bajo la CR existente y el hallazgo es su medida de verificación. Un segundo registro del mismo defecto obliga a dos roles a comprobar dos veces lo que se cierra una vez.
10. **Una tabla derivada se recompone contra su registro, nunca de memoria.** Es la respuesta del tablero al patrón sistémico que la revisión de hito elevó a esta disciplina: tres tablas derivadas de tres artefactos distintos dejaron de coincidir con su registro en el mismo hito, porque cada una se rehízo al reescribir el documento vecino en lugar de releer lo que resume. Remedio vinculante para toda tabla que enumere o cuente elementos de un registro ajeno: se recompone contra el registro antes de persistir, o no se escribe. **Un recuento que no procede de una lectura del registro no es una métrica: es una afirmación sin fuente.** Cuando el coste de mantener una tabla fiel sea mayor que su utilidad, la salida correcta es publicar la consulta y no la tabla.
11. **Una sola lista de estado, y se publica derivada.** La tabla de «Decisions and Status» es la única del documento que enumera CR abiertas, y se recompone contra `scm_list_issues(open)` filtrado por `change-request` en cada publicación: nunca se edita a mano ni se hereda de la versión anterior. Ninguna otra sección enumera, cuenta ni describe el estado de una CR —abierta, cerrada, en curso, pendiente de dictamen— porque esa es la fotografía que la regla 10 prohíbe. Lo que las demás secciones sostienen es la **regla** con la que se decide, que no envejece cuando una issue transiciona.
12. **Discrepancia entre severidad declarada y tabla de consecuencia.** El submitter declara la severidad y se conserva, salvo que contradiga la tabla de consecuencia; cuando la contradice, el CCM la corrige en el triaje y **escribe la razón en el cuerpo de la issue**, no solo la etiqueta. `severity:blocker` se reserva para lo que impide usar el producto, su build o su integración: un defecto de pedigree cuyo build pasa en verde es `minor` por mucho que pese en la disciplina de configuración.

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

**La segunda rama es la que separa las dos clases de defecto que este proyecto produce.** Un mecanismo **ausente** es `impact:architectural` aunque la corrección sea pequeña, porque quién lo construye y dónde vive es una decisión que nadie ha tomado. Un mecanismo **presente cuyo comportamiento no cumple una decisión ya tomada** es `impact:local`, porque no hay nada que decidir: hay algo que implementar.

### Dónde consta el análisis de cada CR

**Aquí consta la regla; el análisis aplicado consta en el cuerpo de la issue.** Las cuatro partes se escriben en la issue en el momento del triaje y se acumulan ahí sin reescribirse —es el único sitio donde la reproducción, el impacto y la razón del veredicto caben juntos—, y el valor machine-filtrable de cada eje es su etiqueta: `severity:*`, `priority:*`, `nature:*`, `impact:*` y `assigned:<rol>`.

**Qué se evita con esa separación, y por qué es deliberado.** Una tabla que enumere las CR de la iteración con su disposición es una fotografía del estado que las issues ya guardan y que cambia con cada transición: envejece entre dos turnos y después contradice al registro que resume. La sección que este documento publica con cifras es la de «Decisions and Status», y solo las que siguen abiertas; lo que el análisis de impacto debe a un auditor es **la regla con la que se decidió**, que es la de arriba, y el cuerpo de cada issue lleva la regla aplicada a ese cambio concreto.

**Lo que sí se puede comprobar aquí, y se comprueba cada vez que se lee:** que ninguna CR lleve `cr:approved` sin las cuatro partes en su cuerpo, sin `assigned:<rol>` y —si lleva `impact:architectural`— sin `architect:concurs`.

## Decisions and Status
**Ocho Change Request abiertas.** Esta tabla es la única lista de trabajo pendiente por cambio: una fila por issue abierta que sea un CR, con el rol dueño de su ejecución. El estado vivo de cada una —etiquetas, cuerpo y comentarios— está en su issue; aquí consta solo lo que el rol necesita para encontrar su trabajo. La tabla se recompone contra `scm_list_issues(open)` con el filtro `change-request`, nunca de memoria.

| Issue | Artefacto § sección | Rol dueño | Cambio requerido |
|---|---|---|---|
| #4 identidad resuelta desde una cabecera del cliente | `CON-004` · `SS-F-02` · `INT-001` · `CLS-009` · `CLS-010` · `src/Portal.Identity` · `src/Portal.Web/Program.cs` | **Implementer** | Manejador OIDC registrado contra `Oidc:Authority` con las cuatro claves obligatorias y arranque que falla si falta alguna; firma, emisor, **audiencia** y caducidad validados; nivel de permiso solo desde los claims de un token validado; `ProveedorDeIdentidadDeSustituto` retirado |
| #15 el POST del fichaje desde el navegador muere en la antifalsificación | `FR-001` · `FR-011` · `AC-001` · `AC-005` · `CON-022` · `UC-001` · `CLS-001` · `CLS-008` · `src/Portal.Web/Pages/Fichajes.cshtml` · `TC-067` · `TC-061` | **Implementer** | El cuerpo del `fetch` incluye `__RequestVerificationToken` leído del campo oculto que el `FormTagHelper` ya emite; una prueba atraviesa el manejador real de la página con y sin el testigo —200 y una marca en la rama A, 400 y ninguna en la B— |
| #5 reintento del fichaje sin punto de costura | `CLS-008` del Design Model · `src/Portal.Web/Pages/Fichajes.cshtml` · `tests/Portal.Tests/Portal.Tests.csproj` | **Implementer** | El mecanismo de reintento existe como unidad con enviador inyectable, el proyecto de prueba referencia al que la contiene, y se ejercen sin red real las tres situaciones: red cortada, POST repetido con la misma clave y techo de cinco minutos agotado |
| #6 acotación por dueño solo en la capa visual | `SS-F-02` · `INT-002` · `src/Portal.Clockings/ServicioDeFichajes.cs` | **Implementer** | El servicio de dominio compara el sujeto de la sesión con el empleado del argumento en las dos operaciones de lectura de marcas |
| #7 categoría del trabajador sin comprobar existencia en AD | `FR-010` · `NFR-003` · `CON-012` · `INT-004` · `CLS-016` | **Implementer** | La asignación consulta el directorio antes de escribir: un identificador que no resuelve a una persona se rechaza sin escribir ni la fila de categoría ni el registro de auditoría |
| #10 el nivel escala con un grupo que solo se parece | `SS-F-02` · `CON-004` · `INT-001` · `CLS-010` · `src/Portal.Identity/MapaDeGruposDeAd.cs` | **Implementer** | Solo el claim del grupo exacto eleva el nivel: una variante de capitalización no escala, y el fixture `ID-05` de `TC-060` se construye |
| #11 corregir un fichaje no comprueba que el empleado exista | `FR-003` · `NFR-003` · `CON-012` · `INT-002` · `CLS-011` · `src/Portal.Clockings/ServicioDeFichajes.cs` | **Implementer** | El identificador se resuelve contra el directorio antes de abrir la transacción; si no resuelve, se rechaza sin escribir ni la marca ni el registro de corrección |
| #3 CI en verde sin ejecutar pruebas | `.github/workflows/ci.yml` — trabajo `Pruebas` | **Integrator** | El trabajo deja de informar de éxito cuando no ha ejecutado ninguna prueba: falla al no encontrar proyecto de prueba |

### Cómo se lee la tabla

**Las ocho están aprobadas con ejecutor nombrado, y ninguna espera dictamen.** El dictamen que retenía #4 llegó del Software Architect —ADR-007 y su bloque de dictamen en el SAD, sección «Architectural Goals and Constraints»— y la CCB lo aplicó **en la misma transición que aprobó**: sustituyó `assigned:software-architect` por `assigned:implementer` y puso `cr:approved`. Un solo dueño a la vez, que es lo que evita que un rol que lea dos no sepa cuál es su trabajo.

**Siete filas caen sobre el Implementer y la octava sobre el Integrator, y ninguna es una preferencia.** Cada una de las siete escribe código en un módulo cuyo propietario, en el Development Case, es el Implementer —#10 incluida, que entra por el borde exacto que el dictamen de #4 fijó—; la octava es del Integrator porque su artefacto es el flujo de CI. Las siete no son siete trabajos distintos: son siete correcciones repartidas en cuatro módulos —dos en `Portal.Identity`, dos en `Portal.Clockings`, una en `Portal.Directory` y dos en `Portal.Web`—, de modo que quien las ejecute puede agruparlas por módulo y no por issue.

**#4 va primero, y no por orden de tabla.** Mientras el nivel privilegiado se resuelva con un valor que el cliente escribe o con un token emitido para otro cliente del realm, ninguna observación sobre las cinco rutas auditadas de `NFR-003` significa nada: las otras siete CR no se interpretan hasta que ésta cierre. Es la única `priority:critical` del registro.

**#15 entró en esta ronda por triaje, y con las cuatro partes escritas.** Llegó en `cr:logged` desde la revisión de código —`Implementation Model#F14`— y no esperaba dictamen: el mecanismo existe y lo que falta es completar el cuerpo del POST. Aprobada con ejecutor nombrado en la misma transición, sin abrir una segunda issue para la misma corrección (regla 9 de «Impact Analysis»).

**#10 y #11 no abren issues nuevas, y la audiencia de `Implementation Model#F12` tampoco.** Las tres ya tenían registro: #10 y #11 llegaron como `cr:logged` y se triaron en su ronda; el hallazgo de audiencia del Code Reviewer es la misma corrección que #4 en el punto 3 del dictamen —mismo artefacto, mismo ejecutor y misma condición de cierre—, de modo que se ejecuta bajo #4 y no se le abre un segundo registro. Un defecto, una issue, hasta `cr:complete`.

**#9 se cerró, y por una vía que conviene entender.** Su defecto tenía dos mitades: los dos residuos de la raíz, y los cuatro commits empujados directos a `main`. La primera está resuelta porque `Issue #13` declaró los residuos no-ítems con su ruta y el sha que los creó, y la barrera de auditoría los excluye por nombre; la segunda no tiene transición que la deshaga —`main` no se reescribe— y su remedio es quedar registrada, que es lo que su cuerpo hace. No es una corrección verificada: es una petición de cambio que se quedó sin trabajo pendiente para ningún rol, y una CR así no engorda el recuento abierto. **Su severidad bajó a `minor` en el triaje**: `severity:blocker` significa que el producto, su build o su integración no se pueden usar, y su propio cuerpo registra que `main` construye en verde con el arnés ejecutándose. El peso de un defecto de configuración lo lleva la regla del board, no una severidad inflada.

### Por qué ninguna de las siete se cierra en este turno

El cierre de una CR de código no se verifica leyendo el código: `SS-R-09` prohíbe exactamente esa sustitución. Se verifica contra el PR enlazado fusionado, y la lectura del tracker devuelve **un solo pull request, abierto, y ninguno fusionado**. Las siete siguen en `cr:approved` porque ninguna tiene implementación que verificar. Un ledger que las cerrase al aprobarlas daría por corregido lo que nadie ha corregido.

```plantuml
@startuml
title Ledger de Elaboracion - siete CR abiertas, sus dos ejecutores y la compuerta de cierre

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Implementer - seis CR" {
  component "#4 identidad federada\nseverity:blocker priority:critical" as C4
  component "#5 reintento con punto de costura\nseverity:major priority:high" as C5
  component "#6 acotacion en el dominio\nseverity:major priority:high" as C6
  component "#7 categoria comprueba AD\nseverity:major priority:high" as C7
  component "#10 solo el grupo exacto escala\nseverity:major priority:high" as C10
  component "#11 corregir resuelve al empleado\nseverity:major priority:high" as C11
}

package "Integrator - una CR" {
  component "#3 el trabajo Pruebas falla\nsin proyecto de prueba" as C3
}

package "Compuerta de cierre" {
  component "PR #1 abierto, sin fusion" as PR
}

C4 --> PR
C5 --> PR
C6 --> PR
C7 --> PR
C10 --> PR
C11 --> PR
C3 --> PR

note right of PR
  cr:approved pasa a cr:complete solo con el
  PR enlazado fusionado, nunca por lectura del
  codigo. Un PR abierto no cierra ninguna.
end note
@enduml
```

### Lo que el ledger no recoge, y por qué

**Las issues del tracker que registran la posición de una compuerta, una etiqueta de línea base o una adjudicación de configuración no son peticiones de cambio.** No piden modificar un artefacto, un requisito ni un código: registran dónde está una puerta de integración, qué etiqueta de línea base falta, o qué residuo del árbol queda declarado no-ítem. Su dueño es el rol que las abre y su estado es de él, no de esta disciplina. No llevan `change-request` y no aparecen en la tabla: hoy son #2, #8, #12, #13, #14 y #16. **Su ausencia es deliberada y no una omisión:** etiquetarlas como CR crearía un segundo registro de hechos que ya tienen dueño —la integración la gobierna el Integrator, el pedigree de una etiqueta es del Configuration Manager y el rework del código lo registran los hallazgos `Implementation Model#F*`— y obligaría a un rol a leerlas como trabajo admitido cuando no lo son.

**Los hallazgos de la revisión de hito no aparecen aquí.** Un defecto que la revisión registra sobre un artefacto es un hallazgo: su clave, severidad, dueño y remedio viven en el Review Record, y su dueño lo corrige en el artefacto. Entra en este ledger solo cuando alguien lo registra como issue del SCM, y entonces entra como CR con su triaje —que es exactamente cómo entraron #10, #11 y #15—.

### Por qué ninguna de las ocho se cierra en este turno

El cierre de una CR de código no se verifica leyendo el código, y tampoco leyendo el árbol de una rama: `SS-R-09` prohíbe la primera sustitución y el apartado 4 de la estrategia de ramas prohíbe la segunda como evidencia de integración. Se verifica contra el **PR enlazado fusionado**, y la lectura del tracker devuelve **un solo pull request, abierto, con revisión en `CHANGES_REQUESTED`, y ninguno fusionado**.

El Code Reviewer cerró cuatro de sus propios hallazgos —`Implementation Model#F5`, `#F11`, `#F12`, `#F13`— verificándolos en el árbol de la cabeza `a872fbc`. Esos cierres son de su lente y se sostienen como lo que son: el árbol contiene la corrección. **No cierran ninguna CR de esta tabla**, y la distinción no es formal: mientras `PR #1` no se fusione, `iteration/E1` no contiene el incremento, el criterio que define la fase sigue sin cumplirse, y una CR cerrada por el árbol afirmaría una corrección que la línea base del proyecto todavía no tiene. Las siete filas de código siguen en `cr:approved` porque ninguna tiene implementación que verificar en la rama que se etiqueta.

**Una orden del stakeholder no crea la verificación que falta.** «Cerrar las issues abiertas previamente solucionadas» se cumple cerrando las que tengan su condición de cierre satisfecha. Hoy no hay ninguna: la condición es la fusión y no hay fusión. Cerrarlas por la orden —o por el árbol de una rama sin fusionar— daría por corregido lo que nadie ha integrado, y el ledger dejaría de servir para lo único que sirve, que es decir qué falta de verdad.

```plantuml
@startuml
title Ledger de Elaboracion - las ocho CR abiertas, sus dos ejecutores y la compuerta de cierre

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Implementer - siete CR" {
  component "#4 identidad federada\nseverity:blocker priority:critical" as C4
  component "#15 el POST del fichaje muere\nen la antifalsificacion" as C15
  component "#5 reintento con punto de costura" as C5
  component "#6 acotacion en el dominio" as C6
  component "#7 categoria comprueba AD" as C7
  component "#10 solo el grupo exacto escala" as C10
  component "#11 corregir resuelve al empleado" as C11
}

package "Integrator - una CR" {
  component "#3 el trabajo Pruebas falla\nsin proyecto de prueba" as C3
}

package "Compuerta de cierre" {
  component "PR #1 abierto, revision con\ncambios pedidos, sin fusion" as PR
}

C4 --> PR
C15 --> PR
C5 --> PR
C6 --> PR
C7 --> PR
C10 --> PR
C11 --> PR
C3 --> PR

note right of PR
  cr:approved pasa a cr:complete solo con el
  PR enlazado fusionado, nunca por lectura del
  codigo (SS-R-09). Un cambio verificado en el
  arbol de una rama que no se ha fusionado no
  cierra ninguna CR: la compuerta es la fusion,
  no el arbol.
end note

note bottom of C4
  Primera en ejecucion: mientras la audiencia del
  token y el nivel de permiso no esten resueltos,
  ninguna observacion sobre las rutas auditadas de
  NFR-003 significa nada.
end note

note bottom of C15
  Entro en esta ronda por triaje: llego en
  cr:logged desde la revision de codigo y no
  esperaba dictamen de arquitectura.
end note
@enduml
```

