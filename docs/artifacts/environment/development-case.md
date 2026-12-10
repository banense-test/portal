## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Vigente — refinación de la línea base de Inception: hallazgo `Development Case#F2` aplicado (Glosario sobre condición §5.2, sin atribución a CON-033), disparadores de opcionales re-evaluados en Elaboration It-1 (0 de 6 disparados), referencia de la política de versiones añadida |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Tailoring Overview
Decisiones registradas sobre el DC base IARI (el catálogo de 26 roles, los 16 CORE y la matriz canónica no se redefinen aquí — rigen tal cual; este documento declara solo deltas, conforme a la regla de override §8.0):

- **Proceso NO dirigido por proceso de negocio (DC §4, veredicto registrado por `record_dc_classification`).** El alcance declarado presenta los procesos de la empresa como hechos estables ya automatizados en su lógica (Excel, correo, PDF) que el portal sustituye uno a uno; los requisitos llegan ya formulados como UC de sistema (UC01 Fichar, UC02 Noticias, UC03 Directorio) con sus flujos y sus reglas en las restricciones. No hay decisión de negocio que tomar para el portal: las tres áreas son un mapeo directo. El rediseño de procesos está fuera de alcance y el Business Modeling no participa. *Business Modeling es el único descubrimiento cuyo vacío no se puede llenar con la matriz canónica de otra disciplina, y por eso el Development Case lo registra explícitamente aquí; Discovery no se registra porque no le corresponde declararlo a este proyecto — su rol no trabaja aquí y su declaración no es un delta de este Development Case.*
- **Sistema NO en tiempo real (DC §10, veredicto registrado por `record_dc_classification`).** NFR-001 son objetivos de rendimiento (<3 s carga, <1 s fichaje), no plazos duros: la operación con la red caída es reintento en navegador durante 5 min máximo (FR-013, AC-005), no respuesta garantizada en plazo fijo. No se cumple el criterio §10, y el Diseñador de Cápsulas no trabaja en este proyecto.
- **Discovery: sin declaración.** El proyecto no se construye sobre un sistema existente — arranca en repositorio nuevo; la regla de la sección Descubrimiento del DC base es la regla sin delta que añadir.
- **Intensidad: por matriz canónica — confirmada, no asignada.** (Ley de intensidades de la IARI DC baseline.)
- **Medición.** Las dos únicas magnitudes de IARI (tokens consumidos y tiempo transcurrido, repartido en tiempo de agente y tiempo en cola humana) se registran tal como fija el DC base — no es un delta. Delta del Portal: la cola humana NO se presupuesta, NO se acota a 14 días y NO se planifica — CON-032 la transfiere: si la validación humana contra el Keycloak y el AD reales (CON-027) retrasa un hito, el remedio es otra iteración, lo que reduce la cola a un suceso registrado. Delta de uso: el PM pronostica la siguiente iteración desde el gasto medido de la cerrada (CON-023); el gasto previsto es pronóstico del ya medido, no una estimación nueva.
- **Idioma: español** — CON-033: regla de prosa del proyecto; los identificadores y valores técnicamente declarados no se traducen. El Glosario queda SIN DISPARO en todas las fases por la propia condición §5.2: el dominio usa vocabulario común y los términos técnicos llegan ya definidos en el Work Order — ver la sección Disparadores.

### Refinación de Elaboration It-1 (deltas de proceso de esta fase)

```plantuml
@startuml PortalDC_ElaborationFlow
title Iteracion de Elaboration en el Portal - etapas del proceso IARI y los deltas del Development Case
|#E8F4FD|Requirements (High)|
start
:System Analyst - especificacion completa de los 12 UC;
:Requirements Specifier - detalle de UC y umbrales NFR, solo los declarados;
:UI Designer - storyboard de UC bajo la autoridad visual CON-030;
|#E8F5E9|Analysis & Design (Critical)|
:Software Architect - linea base de arquitectura y decision PoC;
:Designer - clases de analisis y Design Model;
:Database Designer - esquema fisico inline en el Design Model;
:UI Designer - clases de frontera y mapa de navegacion (pantallas derivadas sancionadas);
note right
  Modelo de Datos no se dispara: el dato
  vive inline en el Design Model (DC 5.2)
end note
note left
  Capsule Designer no trabaja: sistema no
  en tiempo real, veredicto registrado (DC 10)
end note
|#FFF9C4|Environment (Medium)|
:Process Engineer - Development Case (delta) y docs/CONTRIBUTING.md;
|#FFF9C4|Project Management (Medium)|
:Project Manager - planificacion de Elaboration desde el gasto medido (CON-023);
|#F5F5F5|Business Modeling (INACTIVA)|
:la etapa detallada de negocio no la ejecuta nadie - proceso no dirigido por proceso de negocio, veredicto registrado (DC 4);
|#E8F5E9|Implementation (Medium)|
:Implementer - arquitectura executable contra los sustitutos CON-027;
:Code Reviewer - revision del mecanismo arquitectonico evolutivo;
:Integrator - build de arquitectura (CON-022);
:Software Architect - puerta de linea base;
|#FFF9C4|Test (Medium)|
:Test Manager - mision de evaluacion (sin Plan de Pruebas - disparador no disparado);
:Test Designer - casos de los UC volatiles: flujos A1..A3 de UC-001, CON-006, CON-008, R001;
:Tester - ejecucion de prueba de arquitectura: navegadores reales y red realmente cortada (R003, CON-025);
:Test Analyst - ideas de prueba y cobertura;
|#FFF9C4|Deployment (Low)|
if (Disparador del Modelo de Despliegue?) then (no)
  :la topologia vive como Vista de Despliegue del SAD;
else (sí)
  :Deployment Manager - Modelo de Despliegue;
endif
|#FFF9C4|Configuration & Change Management (Medium)|
:Configuration Manager - linea base de arquitectura sobre la estrategia de ramas;
:Change Control Manager - regimen cr:* vivo;
:revision de hito LCA al cierre de la iteracion;
stop
@enduml
```

- **Colaboración mandatoria de experto por disciplina (REGLA DE ESTA FASE):** la salida de Elaboration exige una sección de adaptación por disciplina activa — ver la nueva sección Guidelines and Procedures. Los expertos por disciplina declaran sus propias convenciones; el Process Engineer las integra en el Development Case y sus fuentes de regla (docs/CONTRIBUTING.md, Especificación de Lint) sin duplicarlas; nada de esto se defiere a Construction.
- **Disparadores re-evaluados en Elaboration It-1 — el registro se re-plantea en cada iteración (la puerta sustituye el conjunto de Inception):** cero CRs abiertas en el tracker en esta convocatoria; Prueba de Concepto Arquitectónica SIN DISPARO (condición de fase cumple, condición de riesgo no — ver Disparadores); Modelo de Despliegue SIN DISPARO (análisis completo en la Vista de Despliegue del SAD). Ninguna re-definición de rol (los 26 son ley) y ninguna re-asignación de propiedad CORE.
- **Colas humanas y estimaciones (R005/CON-032/CON-023, sin cambios):** ninguna tarea planificable de Elaboration dependerá de la cola de validación humana de CON-027 (Infraestructura con RRHH, fuera del plan, antes del cierre de la fase); si la cola retrasa el hito, el remedio es otra iteración (CON-032).
- **Alineación por disciplina para el cierre de fase — criterios de salida (los verifica el Review Record, no este documento):** cobertura de especificación del 80% alcanzada en el Use-Case Model; el SAD pasa de candidato a línea base; el Test Evaluation Summary pasa a ejecución real de arquitectura con productos de prueba reales (Chrome y Edge reales, red realmente cortada, CON-025) — R003 queda EVITADO o se reclasifica con evidencia; ningún UC sin realizar el flujo que define; la integración de expertos de disciplina, arriba.

## Disciplines and Intensity

- **Intensidades: por matriz canónica.** Este proyecto no registra ninguna desviación por disciplina ni por fase.
- **Disciplinas inactivas:**
  - *Business Modeling:* INACTIVA — proceso no dirigido por proceso de negocio (veredicto §4 registrado; ver Tailoring Overview). Cuando la matriz canónica pida "High" en Inception y Elaboration y "Low" en Construction, el trabajo de esa disciplina no lo ejecuta nadie: su rol (BusinessProcessAnalyst) no participa en ninguna fase; el Glosario que sus etapas producían quedó excluido por CON-033 y los elementos de negocio que sus entregables trazaban llegan ya etiquetados en el Work Order.
  - *Discovery:* sin declaración — el proyecto no se construye sobre un sistema existente (regla del DC base).

## Artifacts and Templates

La matriz de artefactos es la del DC base IARI — los 16 CORE fijan propiedad de forma invariable y las plantillas son las del DC base; el Development Case no las reenumera, no las reasigna y no lista la matriz completa. Deltas de alcance de este proyecto:

- **Opcionales: 0 de 6 disparan** — sección Disparadores.
- **Development Case (este documento):** override delta — este documento y su contenido; el DC base es la ley, este no la duplica.
- **`docs/CONTRIBUTING.md`** (repo, `scm_commit_files`, fase 1 del proyecto): contrato de contribución — la tabla de etiquetas copiada, el flujo de cambio, punteros a branching y despliegue, convenciones con fuente, contenido de la revisión. Propiedad: Process Engineer.
- **`docs/BRANCHING_STRATEGY.md`** (repo): la estrategia de ramas fija el contrato de ramificación — referencia por ruta (Configuration Manager).
- **`docs/DEPLOYMENT_STRATEGY.md`** (repo): la estrategia de despliegue referencia la estrategia de ramas como contrato (Deployment Manager).
- **Criterios de aceptación (AC-001..AC-005):** la fase de Test los consume para diseñar su cobertura de aceite; el Development Case no los reenumera (fuente: Work Order).
- La sección Document Control del Development Case se mantiene por `upsert_artifact(section: "Document Control")` en cada iteración — una única cabecera, editada en el sitio.

## Optional Artifact Triggers

Disparadores evaluados: **0 de 6 disparados**. Glosario, Prueba de Concepto Arquitectónica, Modelo de Datos, Modelo de Despliegue, Prototipo de Interfaz de Usuario, Plan de Pruebas. Condiciones y veredictos contra los hechos del proyecto (`record_optional_artifact_triggers` los registra; el generador de opcionales consume el registro):

```plantuml
@startuml
title Disparadores de opcionales del Portal - cada veredicto contra la condición DC §5.2
skinparam classAttributeIconSize 0

class "Glosario" as G <<Opcional>>
G : SIN DISPARO
G : condición: dominio con vocabulario especializado
G : que exige definiciones validadas por el stakeholder
G : los tres procesos son comunes (fichar, noticias,
G : directorio); CON-033 gobierna la prosa y prohíbe
G : un Glosario de términos técnicos
G : una condición excluida por regla declarada
G : no dispara en ninguna fase

class "Prueba de Concepto Arquitectónica" as POC <<Opcional>>
POC : SIN DISPARO AHORA
POC : condición: fase Elaboration + un riesgo técnico
POC : que exige validación empírica (por la Lista de Riesgos)
POC : Inception no cumple la fase; re-evaluar en Elaboration
POC : deciden R001 (integración LDAP) y los que el equipo
POC : levante (R003 en adelante, CON-032), según fije el SAD

class "Modelo de Datos" as DM <<Opcional>>
DM : SIN DISPARO
DM : condición: sistema centrado en datos, más de
DM : 10 entidades, o migración en alcance
DM : datos propios en PostgreSQL 18 (CON-019):
DM : cuatro familias - fichajes y correcciones,
DM : noticias, categoría del trabajador,
DM : rastro de auditoría (NFR-003)
DM : una casa por familia (CON-012): los seis campos
DM : del directorio son de AD, no del portal
DM : entidades que las familias declaran: Fichaje
DM : (CON-007), Corrección con valor anterior
DM : y motivo (CON-008), Auditoría (NFR-003),
DM : Noticia (FR-006..FR-010), Vínculo de Categoría
DM : (CON-012): cinco, bajo el umbral de diez
DM : sin migración (CON-029)
DM : los datos viven en el Design Model (línea base DC)

class "Modelo de Despliegue" as DEMO <<Opcional>>
DEMO : SIN DISPARO AHORA
DEMO : condición: Elaboration + topología distribuida
DEMO : o multinodo, o despliegue no trivial
DEMO : Inception no cumple la fase; el despliegue es una
DEMO : sección del SAD: dos nodos del parque interno ya
DEMO : operado por Infraestructura (portal .NET, base de
DEMO : datos PostgreSQL), identidad (Keycloak + AD) fuera
DEMO : del proyecto (CON-020, CON-021); despliega
DEMO : Infraestructura, la CI nunca despliega (CON-022);
DEMO : re-evaluar en Elaboration

class "Prototipo de Interfaz de Usuario" as UIP <<Opcional>>
UIP : SIN DISPARO
UIP : condición: UX crítica o UI que exige validación
UIP : del stakeholder antes de implementar
UIP : CON-030: el diseño del HTML de entrada es la
UIP : autoridad visual obligatoria que hay que
UIP : implementar; no hay decisión de UI para llevar
UIP : a validación

class "Plan de Pruebas" as TP <<Opcional>>
TP : SIN DISPARO
TP : condición: entrega formal, auditoría regulatoria
TP : o reporte contractual de pruebas
TP : NFR-003: auditoría como dato escrito y leído en
TP : base de datos, sin pantalla ni régimen externo
TP : de cumplimiento; el alcance de pruebas lo fija
TP : el plan de cada iteración

note bottom of DM
  Recuento implícito en lo declarado: la lista cerrada de
  categorías (CON-010), una casa por familia (CON-012)
  y ausencia de migración (CON-029) no lo acercan al umbral.
end note
@enduml
```

## Roles and Ownership

- **Roster: el del DC base IARI — 26 roles, sin redefinición. Ownership primario: el de la lista de permitidos del servicio — fijo e inalterable.** Este proyecto no añade ni fusiona roles; contribuciones por proyecto: ninguna adicional a las del DC base.
- **Inactivos:** BusinessProcessAnalyst (proceso no dirigido por proceso de negocio, veredicto §4 registrada vía `record_dc_classification`); CapsuleDesigner (sistema no en tiempo real, veredicto §10 registrada).
- **Sin declaración:** el rol de Discovery (el proyecto no se construye sobre un sistema existente; la regla del DC base es la regla sin delta).

## Guidelines and Procedures

- **Referencias a la configuración de herramientas (por ruta y rol propietario; el Development Case nunca registra su existencia ni su estado):**
  - CI — `.github/workflows/` bajo propiedad del **Integrator** (CON-022) — la build y los tests corren en la CI alojada del proveedor SCM de este espacio; la CI nunca despliega y no guarda datos ni credenciales de producción: Infraestructura despliega.
- **Medición:** ver Tailoring Overview.
- **`docs/CONTRIBUTING.md`:** contiene las convenciones; el Development Case lo referencia y no duplica su contenido (Regla 4: el contenido lo integran los expertos de cada disciplina).
- **Restricción rectora del proyecto:** el alcance declarado es el techo — Prohibido añadir funciones fuera de lo declarado; los elementos derivados llevan marca `[DERIVED — de FR-NNN, pendiente de confirmación del stakeholder]` y una pregunta al stakeholder en el mismo turno; los mecanismos transversales (audit, auth, retry) viven en la Especificación Complementaria con `<<include>>` desde cada UC dependiente — nunca como UC; los marcadores se retiran solo con la respuesta del stakeholder.
- **Registro del veredicto (no re-evaluar):** los dos veredictos (business-process-led = **no**, real-time-system = **no**) se registraron por `record_dc_classification` con su rationales (el §4 apuntando a UC de sistema con reglas en las restricciones y a las tres áreas de alcance como mapeo directo de procesos ya automatizados; el §10 a la ausencia de plazos duros — NFR-001 son objetivos; FR-013 reintento idempotente — y a la cola no transaccional): **una fuente de verdad — la Sección de Panorama de Personalización de este documento y el registro; los roles condicionados por disparador lo leen del registro** (herramienta `get_dc_classification`).
- **Disparadores de opcionales (re-evaluar SIEMPRE en cada iteración):** el registro (`record_optional_artifact_triggers`) es la puerta de producción de opcionales — un upsert de opcional sin registro previo lo rechaza la puerta; un disparador puede saltar nuevo por un Petición de Cambio o una expansión de alcance: re-check cada vez, no confiar en el registro anterior. En Elaboration re-evalúan como mínimo: Prueba de Concepto Arquitectónica (fase + riesgo técnico en la Lista de Riesgos — R001 es el candidato natural), Modelo de Despliegue (fase + topología multicapa con Keycloak interno y AD ya operados) y el resto contra los hechos del proyecto en ese punto. Ningún disparador está cerrado para siempre salvo Glosario (excluido por CON-033 en el Veredicto 4 de la Regla 2 — ver Tailoring Overview).