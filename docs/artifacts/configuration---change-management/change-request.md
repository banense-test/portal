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

Todos los Issues del tracker del SCM que reportan un defecto o solicitan un cambio a un artefacto, de Inception It-2 en adelante. Estado vivo en las etiquetas del Issue; esta tabla es el registro del ledger.

## Impact Analysis
La revisión de la CR es analítica en Inception y se ejecuta a partir de esa entrada en el tracker del SCM. Cada CR abierta registra aquí su análisis: los artefactos afectados, el coste, el calendario, el impacto en la arquitectura y si la orden de trabajo de un rol del flujo de la fase requiere modificaciones.

| CR | Artefacto y sección | Artefactos afectados | Coste | Calendario | Arquitectura | Análisis resumido |
|---|---|---|---|---|---|---|
| (ninguna) | — | — | — | — | — | — |

Criterio de aprobación: ninguna CR se abre sin afectar artefactos y su propietario de rol de trabajo de la fase. Regla de alcance: el impacto debe mantenerse en el alcance declarado del Work Order; una CR que amplíe el alcance se remite al stakeholder antes de abrirse.

## Decisions and Status
Registro de decisiones de la junta de cambio (Change Control Manager) — vigente en Inception It-4. Estado vivo en las etiquetas del Issue del tracker del SCM (single source of truth); esta lista es el punto de lectura de los roles. Esquema de etiquetas del régimen `cr:*` de este proyecto: `change-request`, `cr:logged`, `cr:approved`, `cr:complete`, `cr:rejected`, `assigned:<rol-en-kebab>`, junto a `severity:<nivel>` del remitente y `priority:<nivel>` de la junta. Toda CR abierta contra un artefacto aparece en la tabla con su propietario; los roles leen aquí su work order.

```plantuml
@startuml Portal_CRLedger_It4
title Régimen cr:* - máquina de estados de una Petición de Cambio y estado medido del tracker en Inception It-4
skinparam shadowing false
state "cr:logged" as LOGGED
state "cr:approved" as APPROVED
state "cr:complete" as COMPLETE
state "cr:rejected" as REJECTED
[*] --> LOGGED : nueva CR en el tracker\n(change-request + cr:logged)
LOGGED --> APPROVED : la junta la abre\n(cr:approved + assigned:<rol>)
LOGGED --> REJECTED : duplicada, o ya corregida\nen la sección citada del artefacto
APPROVED --> COMPLETE : corrección verificada\nen la sección citada
COMPLETE --> [*]
REJECTED --> [*]
note bottom of COMPLETE
  Estado medido del tracker del SCM en It-4
  (scm_list_issues en estado all): una única entrada,
  la Issue #2, cerrada con cr:complete dentro de su
  ciclo de vida; cero Peticiones de Cambio abiertas.
end note
@enduml
```

Estado medido del tracker en Inception It-4 (consulta `scm_list_issues` en estado `all`, sin filtro de etiquetas): una única entrada, la Issue #2, cerrada con `cr:complete`; cero Issues abiertas. Ninguna CR entró al tracker desde que la junta cerró la única en Inception It-2.

### Peticiones de Cambio abiertas

Ninguna. La tabla de CR abiertas hacia un artefacto queda vacía en esta convocatoria:

| Petición | Artefacto § sección | Propietario | Cambio requerido |
|---|---|---|---|
| (ninguna) | — | — | — |

Los tres hallazgos de revisión registrados en la tercera convocatoria del hito (`Software Architecture Document#F4` y `Software Architecture Document#F5`, propietario Software Architect; `Test Evaluation Summary#F4`, propietario Test Manager) no entraron al tracker como CR: la lente que los emitió los registró en el Review Record con propietario y acción — ninguno excede el contenido que su propietario ya posee, ninguno amplía alcance declarado y ninguno exige decisión del stakeholder. Cuando un hallazgo de revisión exceda ese contenido, entra al tracker como CR y esta tabla lo lista con su propietario.

### Registro de decisiones de la junta

| Petición | Artefacto § sección | Propietario | Cambio requerido |
|---|---|---|---|
| `Issue #2` | Change Request § Decisions and Status | Change Control Manager | None — CR cerrada `cr:complete`; su remedio (registrar la infracción de nomenclatura conforme a `docs/BRANCHING_STRATEGY.md`, sin renombrar el historial ni re-etiquetar) es el registro mismo; el análisis de impacto en el cuerpo del Issue y los cinco ejes a cero lo cierran. |

Única CR del historial del proyecto. Su ciclo de vida corrió íntegro dentro del régimen `cr:*` — nueva, logged, aprobada, asignada, completa — sin estado saltado (diagrama arriba).

### Evidencia de la condición de salida

| Condición de salida | Evidencia |
|---|---|
| Condición de salida #2 del Iteration Plan (LCO-7): el ledger de CR abierto con etiquetas `cr:*` de SCM | Materializada en Inception It-2 y re-verificada en It-4 con la misma consulta `all`: el historial completo contiene una única CR (`Issue #2`) cerrada con `cr:complete` dentro de su ciclo de vida; cero Issues abiertas en el tracker y cero CR aprobadas pendientes de corrección o de verificación. |

