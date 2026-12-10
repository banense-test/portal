## Document Control

| Campo | Valor |
|---|---|
| Fase | Inception |
| Estado | Activo |
| Hito objetivo | End-of-Inception (LCO), segunda convocatoria |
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
Registro de decisiones de la junta (Change Control Manager) sobre las Peticiones de Cambio de Inception It-2 en adelante. Estado vivo en las etiquetas del Issue del tracker del SCM (single source of truth); esta lista es el punto de lectura de los roles.

Registro de decisiones de la junta de Inception It-2 — no hay Peticiones de Cambio abiertas:

| Petición | Artefacto § sección | Propietario | Cambio requerido |
|---|---|---|---|
| (ninguna) | — | — | — |

**No hay Peticiones de Cambio abiertas hacia un artefacto.** La única CR procesada hasta la fecha, la del SCM Issue #2, cerró como CR de registro (`cr:complete`): su clasificación (Infracción de nomenclatura del historial fusionado de PR #1, sin acción sobre el contenido, según docs/BRANCHING_STRATEGY.md) ya materializa el remedio — el registro es el propio Issue. Con ella, el criterio de salida 6 del Iteration Plan (el ledger abierto como etiquetas `cr:*` del SCM en Inception) queda materializado para la segunda convocatoria del hito LCO.
