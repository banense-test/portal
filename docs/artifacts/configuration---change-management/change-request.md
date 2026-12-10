## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Activo — régimen cr:* vivo en Elaboration E1: cinco Peticiones de Cambio en la convocatoria (cuatro aprobadas con propietario, una en park sin aprobación a la espera del Architect); detalle en Decisions and Status |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
| Propietario | Change Control Manager |
| Idioma | Español (CON-033), identificadores y valores declarados no se traducen |
## Change Request Log
Flujo de revisión de la junta (CCB) — el ciclo completo de la CR en la convocatoria, desde la admisión del remitente en el tracker hasta el cierre verificado, con las dos guardas (park arquitectónico, deferimiento) y la verificación del cierre:

```plantuml
@startuml Portal_CCM_CCBWorkflow_Elab
title Flujo de revision de la junta (CCB) — de la admision de la CR en el tracker a su cierre verificado
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightYellow|Remitente|
start
:Abre UN Issue de CR en el tracker\n(change-request + cr:logged);
:Declara la severidad por consecuencia\n(blocker | major | minor | trivial);
|#D5E8D4|Change Control Manager|
:Triaje — asigna los ejes de la junta\npriority (urgencia) + nature + impact;
if (¿los cuatro ejes en las etiquetas?) then (no)
  :completa los ejes en el mismo Issue\n(nunca un Issue nuevo);
else (sí)
endif
if (¿impact:architectural\nsin decision del Architect?) then (sí)
  :Park — etiqueta needs-architect-review;
  note right
    La junta NO aprueba: guarda arquitectonica
    (RUP Ch.13 CCB — concurrence del Architect).
    A la espera de architect:concurs / architect:rejects.
  end note
  |#DAE8FC|Software Architect|
  :Registra su decision en EL MISMO Issue;
  if (¿ratifica el mecanismo?) then (concurs)
    |#D5E8D4|Change Control Manager|
    :Park levantado — vuelve a cr:logged;
    :Acto 1: nombrar el ejecutor;
    :Acto 2: cr:approved + assigned:<rol>;
  else (rejects)
    |#D5E8D4|Change Control Manager|
    :cr:rejected con la razon del Architect;
    stop
  endif
else (no)
endif
|#D5E8D4|Change Control Manager|
if (¿prioridad medium/low, o high sin capacidad?) then (sí)
  :cr:deferred-next-iteration;
  note right
    nunca critical — retiene el release.
    El cuerpo nombra la fase/iteracion de entrada.
  end note
  stop
else (no — entra en la convocatoria)
  :APROBADA — cr:approved + assigned:<rol>;
endif
|#E8F5E9|Ejecutor asignado|
:Implementa la correccion en su tramo;
:Abre el PR referenciando #<issue>;
|#D5E8D4|Change Control Manager|
:Verificacion del cierre;
if (¿artefacto corregido O PR linked cerrado Y fusionado?) then (sí)
  :cr:complete — cierra el Issue;
  note right
    un PR abierto o cerrado sin fusion
    mantiene la CR abierta.
  end note
else (no)
  :la CR sigue abierta bajo su ejecutor;
endif
stop
@enduml
```
## Impact Analysis
El análisis de impacto de cada Petición de Cambio es obligatorio antes de su aprobación (RUP Ch.13) y vive en el cuerpo de su Issue del tracker — triaje con los cinco ejes del estado, los artefactos afectados, el coste, el calendario y el veredicto de arquitectura. Esta sección ya no duplica el análisis por fila: el Issue es la única fuente; el registro por CR de Inception se retiró con la versión It-4. La junta ejecuta el análisis analítico desde el tracker: el cuerpo del Issue es su entrada.

| CR | Disposición de la junta | Análisis (dónde vive) |
|---|---|---|
| Issue #10 | Aprobada — `priority:critical`; ejecutor Configuration Manager | En el cuerpo del Issue (triage + CCB appends, 2026-12-10) |
| Issue #9 | Aprobada — `priority:high`; ejecutor Implementer | En el cuerpo del Issue (triage + CCB appends, 2026-12-10) |
| Issue #8 | Aprobada — `priority:medium`; ejecutor Implementer | En el cuerpo del Issue (triage + CCB appends, 2026-12-10) |
| Issue #7 | Aprobada — `priority:high`; ejecutor Implementer | En el cuerpo del Issue (triage + CCB appends, 2026-12-10) |
| Issue #6 | En park — `needs-architect-review`, sin aprobación | En el cuerpo del Issue (triage con la pregunta al Architect, 2026-12-10) |

Criterio de admisión vigente: ninguna CR se aprueba sin análisis de impacto en su Issue — artefactos afectados y su propietario de rol del flujo de la fase, coste, calendario y veredicto de arquitectura. Regla de alcance: el impacto debe mantenerse en el alcance declarado del Work Order; una CR que amplíe el alcance se remite al stakeholder antes de abrirse.
## Decisions and Status
El estado de cada Petición de Cambio vive en las etiquetas de su Issue del tracker del SCM — single source of truth; esta sección lista exactamente las CR abiertas de la convocatoria con su rol propietario y es el work order que cada rol lee. Contrato del régimen en Elaboration: una CR es UN Issue para TODO su ciclo de vida — triaje, análisis de impacto, decisión de la junta, revisión del Architect y cierre son transiciones de etiquetas (`scm_update_issue`) y appends al cuerpo de ese mismo Issue; nunca se abre un Issue nuevo para un paso del ciclo de una CR existente. El análisis de impacto de cada CR vive en el cuerpo de su Issue, no en este artefacto. La máquina de estados que gobierna las transiciones (válida por el validador PlantUML):

```plantuml
@startuml Portal_CCM_CRStateMachine_Elab
title Regimen cr:* de Elaboration E1 — estados, guardas y transiciones de una Peticion de Cambio
skinparam shadowing false
state "cr:logged" as LOGGED
state "needs-architect-review\n(impact:architectural en espera)" as PARKED
state "cr:approved + assigned:<rol-kebab>" as APPROVED
state "cr:deferred-next-iteration" as DEFERRED
state "cr:rejected" as REJECTED
state "cr:complete" as COMPLETE

[*] --> LOGGED : Issue de CR admitida en el tracker\n(change-request + cr:logged)
LOGGED --> PARKED : guarda: impact:architectural\nsin decision del Architect
PARKED --> LOGGED : architect:concurs\ny mecanismo ratificado
PARKED --> REJECTED : architect:rejects\n(razon del Architect = rationale)
LOGGED --> REJECTED : fuera de alcance / duplicada / invalida
LOGGED --> DEFERRED : guarda: priority medium/low\no high sin capacidad en la convocatoria
LOGGED --> APPROVED : guarda: no en parked y ejecutor derivable\n(1) nombrar ejecutor leyendo el artefacto objetivo\n(2) transicionar llevando assigned:<rol-kebab>
DEFERRED --> LOGGED : nueva convocatoria —\nla junta la re-decide
APPROVED --> COMPLETE : guarda: correccion verificada\n(artefacto corregido leido en su seccion,\no PR linked cerrado Y fusionado)
REJECTED --> [*]
COMPLETE --> [*]

note right of PARKED
  Guarda arquitectonica (RUP Ch.13 CCB): el concurrence
  del Architect se exige a toda CR impact:architectural
  sin titulo «Stakeholder rework:». El park no ejecuta
  trabajo: la CR queda en cr:logged y la junta NO la aprueba.
end note

note right of APPROVED
  Estado ILEGAL: cr:approved sin assigned:<rol-kebab> —
  el ejecutor filtra por esa etiqueta; una CR aprobada
  sin ella es invisible para el unico rol que la implementaria.
  Aprobacion en DOS actos en ese orden: ejecutor primero,
  transicion despues. Nunca juntos en una sola lista.
end note

note bottom of DEFERRED
  Nunca priority:critical (retiene el release y es urgente).
  El cuerpo del Issue nombra la fase/iteracion donde entra
  ese trabajo la primera vez que el proceso lo corre.
end note

note bottom of COMPLETE
  Verificacion con las manos: el artefacto corregido leido
  en la seccion nombrada, o el PR linked cerrado Y fusionado.
  Un PR abierto o cerrado sin fusion mantiene la CR abierta.
end note
@enduml
```

### Peticiones de Cambio abiertas

Cinco CR en la convocatoria de Elaboration E1 — cuatro aprobadas con ejecutor, una en park sin aprobación:

| Petición | Artefacto § sección | Propietario | Cambio requerido |
|---|---|---|---|
| Issue #10 | `docs/BRANCHING_STRATEGY.md` § Pedigrí de baseline: los dos cerrojos | Configuration Manager | Con PR #5 en APPROVED y CI verde en `main`, escribir el tag `baseline-elaboration-E1-v1` — `priority:critical`, severidad `blocker`, impact local; verificación del cierre: tag escrito o PR #5 fusionado |
| Issue #9 | Implementation Model (SCM) — COMP-005, `ContextoIdentidad` (PR #4) | Implementer | Eliminar la caída a `Identity.Name` y fallar sin el claim `sAMAccountName` (CON-004); cubrir `nameType = sAMAccountName` si el host lo configura; TC-011 gira a veredicto real tras la remediación — `priority:high`, `major`, local |
| Issue #8 | Implementation Model (SCM) — `tests/Portal.Tests` + job de test de CI (CON-022) | Implementer (helper); Integrator (provisión en el job) | `Assert.Skip` explícito o fallo cuando falta la base, y provisionar instancia VACÍA de PostgreSQL para los TC de integración (CON-029) — `priority:medium`, `minor`, local |
| Issue #7 | Implementation Model (SCM) — COMP-002, `FichajeService.InsertarCorreccion` (PR #3) | Implementer | UN rastro por cada fichaje corregido o insertado — DOS en el inserto del par — con la forma declarada de TBL-002; sustituir el aserto de TC-006 — `priority:high`, `major`, local |
| Issue #6 | Design Model (esquema inline TBL-001/TBL-002) + DDL `docs/data-model/001_baseline.sql` + SAD Vista de Datos | En park — la junta NO la aprueba hasta el concurrence del Architect | Decidir la forma del dato entre (a) índice único parcial sólo sobre filas vigentes y (b) valor corregido en TBL-002 sin fila nueva — `priority:high`, `major`, impact architectural (abajo) |

### Registro de decisiones de la junta

CRs cerradas — el registro acumulativo de disposiciones:

| Petición | Disposición | Efecto |
|---|---|---|
| Issue #2 | Aprobada como CR de registro en Inception It-2 (clasificación del remitente conservada; `priority:low`); cerrada `cr:complete` | El remedio es el registro mismo: la infracción de nomenclatura de PR #1 permanece en el historial fusionado conforme a `docs/BRANCHING_STRATEGY.md` — sin renombrar, sin re-etiquetar, sin efecto sobre baseline |

Un defecto de revisión no abre CR por sí mismo: una corrección de contenido que no excede lo que su propietario ya posee es orden del Review Record para su propietario (los tres Menores de REV-04 corrieron así, y F4, F5 y F7); entra al tracker como CR cuando excede ese contenido, amplía, recorta o aplaza alcance declarado, exige decisión del stakeholder o de otro rol en un artefacto ajeno al propietario del defecto.

### Issue #6 — en espera del Architect (park, sin aprobación)

La CR de impacto arquitectónico queda en park con `needs-architect-review`: la junta no la aprueba hasta que el Software Architect registra su concurrence en el Issue — etiqueta `architect:concurs` (o `architect:rejects` con su razón) sobre Issue #6 y en ningún Issue nuevo. La pregunta de la junta: ratificar la opción (a) — índice único parcial sólo sobre filas vigentes — como mecanismo: conserva CON-008 (original nunca sobrescrito, rastro con valor anterior y motivo), mantiene CON-007 leído sobre filas vivas y preserva la semántica declarada de exportación de UC-004 (CON-005, CON-006); la opción (b) cambia la forma del dato y la lectura del CSV. La remediación de Issue #7 queda en la misma cadena y se ajusta a la opción que el Architect ratifique. Mientras la CR esté en park, UC-005 no se presenta como entregado — orden ya vigente del Code Reviewer en su registro de remedios. Una vez registrada la etiqueta del Architect, la junta decide en la siguiente invocación.

Los siete defectos de la revisión de código de Elaboration I1 viven en el ledger del Implementation Model con su `findingKey`: cuatro entraron además al tracker como CR (F1, F2, F3, F6 — las que bloquean la entrega de un UC, tocan forma del dato o infraestructura de prueba de producto) y la junta las gobierna; F4, F5 y F7 quedan como correcciones del propietario en el tramo de remediación que la revisión ya abrió — su corrección no excede el tramo del Implementer y ninguna la gobierna con CR.

### Métricas de la convocatoria (medidas 2026-12-10, Elaboration E1)

Consulta base: `scm_list_issues(projectId)` con estados `open` / `all` y filtro por etiqueta — se recalcula por demanda en cada invocación; este artefacto no persiste métricas.

| Señal | Medida |
|---|---|
| CR abiertas | 5 |
| Aprobadas con ejecutor | 4 |
| En park (espera del Architect) | 1 |
| CR cerradas (histórico) | 1 — Issue #2, `cr:complete` |
| Envejecimiento | 5 de 5 abiertas con 0 días (todas admitidas 2026-12-10) |
| Por prioridad | 1 `critical` · 3 `high` · 1 `medium` |
| Por severidad | 1 `blocker` · 3 `major` · 1 `minor` |
| Por impacto | 4 `local` · 1 `architectural` |
| Aprobadas sin ejecutor (estado ilegal) | 0 — barrido del arranque de la convocatoria |
| CR cerradas sin verificación | 0 |

Contratos de filtro de la siguiente invocación: abiertas = `state="open"`; aprobadas pendientes de cierre = `state="open", labels="cr:approved"`; parco arquitectónico = `state="open", labels="needs-architect-review"`; cerradas = `state="closed"`. Inception cerró con cero CR abiertas; Elaboration E1 abre su convocatoria con cinco.

