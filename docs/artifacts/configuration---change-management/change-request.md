## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 4 (Ciclo 1) |
| Estado | Activo |
| Hito objetivo | End-of-Inception (LCO), cuarta convocatoria |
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
Registro de decisiones de la junta de cambio (Change Control Manager) — vigente en Inception It-3 y en adelante. Estado vivo en las etiquetas del Issue del tracker del SCM (single source of truth); esta lista es el punto de lectura de los roles. Esquema de etiquetas del régimen `cr:*` de este proyecto: `change-request`, `cr:logged`, `cr:approved`, `cr:complete`, `cr:rejected`, `assigned:<rol-en-kebab>`, junto a `severity:<nivel>` del remitente y `priority:<nivel>` de la junta. Toda CR abierta contra un artefacto aparece en la tabla con su propietario; los roles leen aquí su work order.

Registro de decisiones de la junta de Inception It-3 — no hay Peticiones de Cambio abiertas:

| Petición | Artefacto § sección | Propietario | Cambio requerido |
|---|---|---|---|
| `Issue #2` | Change Request § Decisions and Status | Change Control Manager | None — CR cerrada `cr:complete`; su remedio (registrar la infracción de nomenclatura conforme a `docs/BRANCHING_STRATEGY.md`, sin renombrar el historial ni re-etiquetar) es el registro mismo; el análisis de impacto en el cuerpo del Issue y los cinco ejes a cero lo cierran. |

| Condición de salida | Evidencia |
|---|---|
| Condición de salida #2 del Iteration Plan (LCO-7): el ledger de CR abierto con etiquetas `cr:*` de SCM | Materializada en Inception It-2 y verificada en It-3: cero Issues abiertas en el tracker; el historial completo contiene una única CR (`Issue #2`) cerrada con `cr:complete` dentro de su ciclo de vida. |

**No hay Peticiones de Cambio abiertas hacia un artefacto.** Los siete hallazgos abiertos del Review Record (Inception It-2) están repartidos en tres grupos independientes G1 (Vision, System Analyst), G2 (Iteration Plan y Risk List, Project Manager) y G3 (Test Evaluation Summary, Test Manager), con una única precedencia: G4 (Software Architecture Document, custodio de trazas del System Analyst) revisa las ocho aristas `Realizes` SUSPECT solo tras cerrar G1. Ninguno excede la orden ya registrada a su propietario en el artefacto que lo posee, de modo que ninguno entra como CR. Cuando una CR abra artefactos, la tabla del registro la lista aquí con su propietario y el resto del proceso la lee como work order.
