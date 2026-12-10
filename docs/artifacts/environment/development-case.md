# Development Case — Portal (override delta sobre el DC base IARI)

## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration, iteración 1 (Ciclo 1) |
| Estado | Línea base de proceso de Elaboration persistida — hallazgo `Development Case#F2` aplicado (veredicto del Glosario apoyado en su condición §5.2 real, sin atribución a CON-033), disparadores re-evaluados y re-registrados (0 de 6), tailoring por disciplina integrado, convocatoria de fin de iteración pendiente |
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
:Test Manager - mision de evaluacion (sin Plan de Pruebas - disparador not disparado);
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

- **Colaboración mandatoria de experto por disciplina (REGLA DE ESTA FASE):** la salida de Elaboration exige una sección de adaptación por disciplina activa — ver la sección Guidelines and Procedures. Los expertos por disciplina declaran sus propias convenciones; el Process Engineer las integra en el Development Case y sus fuentes de regla (docs/CONTRIBUTING.md, Especificación de Lint) sin duplicarlas; nada de esto se defiere a Construction.
- **Disparadores re-evaluados en Elaboration It-1 — el registro se re-plantea en cada iteración:** cero CRs abiertas en el tracker en esta convocatoria; PoC y Modelo de Despliegue SIN DISPARO (condición de fase cumple, condición de riesgo/topología no — ver Disparadores). Ninguna re-definición de rol (los 26 son ley) y ninguna re-asignación de propiedad CORE.
- **Colas humanas y estimaciones (R005/CON-032/CON-023, sin cambios):** ninguna tarea planificable de Elaboration dependerá de la cola de validación humana de CON-027 (Infraestructura con RRHH, fuera del plan, antes del cierre de la fase); si la cola retrasa el hito, el remedio es otra iteración (CON-032).
- **Alineación por disciplina para el cierre de fase — criterios de salida (los verifica el Review Record, no este documento):** cobertura de especificación del 80% alcanzada en el Use-Case Model; el SAD pasa de candidato a línea base; el Test Evaluation Summary pasa a ejecución real de arquitectura con productos de prueba reales (Chrome y Edge reales, red realmente cortada, CON-025) — R003 queda EVITADO o se reclasifica con evidencia; ningún UC sin realizar el flujo que define; integración de expertos de disciplina arriba.

## Disciplines and Intensity
- **Intensidades: por matriz canónica.** Este proyecto no registra ninguna desviación por disciplina ni por fase.
- **Disciplinas inactivas:**
  - *Business Modeling:* INACTIVA — proceso no dirigido por proceso de negocio (veredicto §4 registrado; ver Tailoring Overview). Cuando la matriz canónica pida "High" en Inception y Elaboration y "Low" en Construction, el trabajo de esa disciplina no lo ejecuta nadie: su rol (BusinessProcessAnalyst) no participa en ninguna fase; el Glosario que sus etapas producían quedó excluido en las re-evaluaciones de disparadores por la propia condición §5.2 (el dominio no usa vocabulario especializado — ver Disparadores) y los elementos de negocio que sus entregables trazaban llegan ya etiquetados en el Work Order.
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
Disparadores evaluados en Elaboration It-1 en su umbral §5.2 real: **0 de 6 disparados** (re-evaluación completa en cada iteración; el registro sustituye al de Inception). Condición de fase de la Prueba de Concepto Arquitectónica y del Modelo de Despliegue ya alcanzada (fase corriente es Elaboration); se audita en su segunda mitad de condición y NO salta. Cero CRs abiertas en el tracker (medido esta convocatoria): ningún re-disparo introducido por cambio de alcance.

```plantuml
@startuml PortalDC_Triggers
title Disparadores de opcionales del Portal - evaluados en Elaboration It-1
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

class "Glosario" as G <<Opcional>>
G : SIN DISPARO (permanente)
G : condicion §5.2 no cumple: el dominio
G : no usa vocabulario especializado que
G : exija definiciones validadas por el
G : stakeholder - fichar, noticia y directorio
G : se nombran con terminos de uso comun y
G : los terminos tecnicos llegan ya definidos
G : en el Work Order (CON-004, CON-006, CON-010,
G : CON-020); ninguna regla declarada altera
G : esta evaluacion

class "Prueba de Concepto Arquitectónica" as POC <<Opcional>>
POC : SIN DISPARO (fase cumple, riesgo no)
POC : fase: SI (Elaboration en curso)
POC : ¿riesgo tecnico que exija validacion
POC : empirica por prototipo? NO - R001 y R003
POC : llevan su validacion empirica a la
POC : arquitectura executable y a la ejecucion
POC : de prueba de esta misma fase: R001 contra
POC : el sustituto LDAP con entradas vacias
POC : declaradas (CON-027); R003 con navegadores
POC : reales y red realmente cortada (CON-025)
POC : - el mecanismo de FR-013 llega fijado
POC : por ADR-007, no abierto a decision

class "Modelo de Datos" as DM <<Opcional>>
DM : SIN DISPARO (permanente)
DM : condicion: sistema centrado en datos,
DM : mas de 10 entidades o migracion en alcance
DM : cinco entidades en cuatro familias
DM : (TBL-001..TBL-005, Vista de Datos del
DM : SAD), bajo el umbral de diez; cero
DM : migracion (CON-029); el dato vive con
DM : el Design Model (linea base DC)

class "Modelo de Despliegue" as DEMO <<Opcional>>
DEMO : SIN DISPARO (fase cumple, topologia no)
DEMO : fase: SI (Elaboration en curso)
DEMO : topologia distribuida/multinodo o
DEMO : despliegue multi-entorno no trivial: NO -
DEMO : un artefacto desplegable unico (ADR-001)
DEMO : sobre dos hosts gestionados (nodo portal
DEMO : y nodo de datos, ADR-005) mas un nodo de
DEMO : identidad externo al proyecto (CON-020,
DEMO : CON-021); el mapeo completo vive en la
DEMO : Vista de Despliegue del SAD

class "Prototipo de Interfaz de Usuario" as UIP <<Opcional>>
UIP : SIN DISPARO
UIP : condicion: UX critica o UI que exija
UIP : validacion de stakeholder antes de
UIP : implementar. NO - CON-030 fija la capa
UIP : visual con el diseno a medida ya
UIP : entregado en el repo (docs/inputs/
UIP : employee-portal-design.html); las cuatro
UIP : pantallas derivadas ya fueron sancionadas
UIP : por el stakeholder (Elaboration It-1)

class "Plan de Pruebas" as TP <<Opcional>>
TP : SIN DISPARO (permanente)
TP : condicion: entrega formal, auditoria
TP : regulatoria o reporte contractual. NO -
TP : sin entrega formal ni regimen externo de
TP : cumplimiento (NFR-003: rastro leido
TP : directamente de la base, sin pantalla;
TP : CON-031: backup ya cubierto por la
TP : practica de STK-003); el alcance de prueba
TP : lo fija el Iteration Plan de cada iteracion

note bottom of POC
  El banco de ensayo que la condicion PoC
  pediria: la ejecucion de prueba de Elaboration
  (Tester) sobre la arquitectura executable
  (Implementer) ya lo porta - productos declarados
  de esta fase con evidencia medible, sin prototipo
  paralelo que no compite con ninguna decision.
end note
@enduml
```

## Roles and Ownership
- **Roster: el del DC base IARI — 26 roles, sin redefinición. Ownership primario: el de la lista de permitidos del servicio — fijo e inalterable.** Este proyecto no añade ni fusiona roles; contribuciones por proyecto: ninguna adicional a las del DC base.
- **Inactivos:** BusinessProcessAnalyst (proceso no dirigido por proceso de negocio, veredicto §4 registrada vía `record_dc_classification`); CapsuleDesigner (sistema no en tiempo real, veredicto §10 registrada).
- **Sin declaración:** el rol de Discovery (el proyecto no se construye sobre un sistema existente; la regla del DC base es la regla sin delta).

## Guidelines and Procedures
- **[Elaboration It-1] Integración de expertos por disciplina (mandatoria en esta fase):** la salida de Elaboration exige una sección de tailoring por disciplina activa — este es su registro: cada disciplina activa nombra su rol experto, sus convenciones y la fuente de la regla; el Development Case nunca duplica el contenido, lo referencia por ruta (Regla 4). Las convenciones vivan en `docs/CONTRIBUTING.md` (referenciado abajo) o en los artefactos donde su experto las fija por identificador.
- **Referencias a la configuración de herramientas (por ruta y rol propietario; el Development Case nunca registra su existencia ni su estado):**
  - CI — `.github/workflows/` bajo propiedad del **Integrator** (CON-022) — la build y los tests corren en la CI alojada del proveedor SCM de este espacio; la CI nunca despliega y no guarda datos ni credenciales de producción: Infraestructura despliega.
  - `docs/BRANCHING_STRATEGY.md` — Configuration Manager; `docs/DEPLOYMENT_STRATEGY.md` — Deployment Manager: referenciados por ruta cada uno en su disciplina abajo.
- **Medición:** ver Tailoring Overview (CON-023: gasto medido y pronóstico desde lo medido; sin caja de tokens ni persona-semana — dos relojes, nunca sumados).
- **`docs/CONTRIBUTING.md`:** contiene las convenciones; el Development Case lo referencia y no duplica su contenido (Regla 4: el contenido lo integran los expertos de cada disciplina).

```plantuml
@startuml PortalDC_RoleArtifactMatrix
title Matriz rol-artefacto de Elaboration It-1 — quién produce qué y qué fuente fija sus convenciones
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
top to bottom direction

class "Development Case\noverride delta" as DC <<CORE>>
class "docs/CONTRIBUTING.md\ncontrato del repo" as CONTRIB <<repo>>

package "Requirements — High" #DAE8FC {
  class "System Analyst" as SA <<rol>>
  class "Requirements Specifier" as RS <<rol>>
  class "Use-Case Model" as UCM <<CORE>>
  class "Supplementary Specification" as SUPS <<CORE>>
}

package "Analysis & Design — Critical" #D5E8D4 {
  class "Software Architect" as SARC <<rol>>
  class "Designer" as DES <<rol>>
  class "Database Designer" as DBD <<rol>>
  class "User Interface Designer" as UID <<rol>>
  class "Software Architecture Document" as SAD <<CORE>>
  class "Design Model" as DMOD <<CORE>>
}

package "Environment — Medium" #FFF2CC {
  class "Process Engineer" as PE <<rol>>
}

package "Project Management — Medium" #F5F5F5 {
  class "Project Manager" as PM <<rol>>
  class "Iteration Plan" as IP <<CORE>>
  class "Risk List" as RL <<CORE>>
}

package "Implementation — Medium" #E8F5E9 {
  class "Implementer" as IMP <<rol>>
  class "Code Reviewer" as CDREV <<rol>>
  class "Integrator" as INTG <<rol>>
  class "Implementation Model\nen el SCM" as IMPL <<SCM>>
  class "Review Record" as RR <<CORE>>
}

package "Test — Medium" #FFE0B2 {
  class "Test Manager" as TM <<rol>>
  class "Test Designer" as TDES <<rol>>
  class "Tester" as TE <<rol>>
  class "Test Analyst" as TA <<rol>>
  class "Test Evaluation Summary" as TES <<CORE>>
  class "Test Case" as TC <<CORE>>
}

package "Deployment — Low" #ECEFF1 {
  class "Deployment Manager" as DEM <<rol>>
}

package "Configuration & Change Management — Medium" #F3E5F5 {
  class "Configuration Manager" as CMG <<rol>>
  class "Change Control Manager" as CCMG <<rol>>
  class "Change Request" as CRE <<CORE>>
  class "docs/BRANCHING_STRATEGY.md" as BR <<repo>>
}

SA --> UCM : especifica
RS --> UCM : detalla (80 pct)
RS --> SUPS : umbrales NFR declarados
UID --> UCM : storyboard CON-030
SARC --> SAD : linea base
SARC --> DMOD : formas ADR-007
DES --> DMOD : clases y realizaciones
DBD --> DMOD : dato inline
UID --> DMOD : frontera y navegacion
PE --> DC : override delta
PE --> CONTRIB : publica
PM --> IP : pronostico del gasto medido
PM --> RL
IMP --> IMPL : arquitectura executable CON-027
CDREV --> RR : revision del mecanismo
INTG --> IMPL : build CON-022
TM --> TES : mision de evaluacion
TDES --> TC : primero UC High
TE --> TC : ejecuta real
TA --> TC : cobertura
CMG --> BR : baseline
CCMG --> CRE : regimen cr

note bottom of SAD
  Convenciones que fija (fuentes): particion por eje
  de cambio (Use-Case View), ADR-001..ADR-008,
  conversion horaria en el limite REST (ADR-008),
  rastro en la misma transaccion (ADR-003)
end note

note bottom of DMOD
  Los INT-NNN los numera el Designer; el esquema fisico
  vive inline: Modelo de Datos SIN DISPARO; las clases
  de frontera ACL son seccion del UI Designer
end note

note bottom of TC
  Diseno primero en los UC de volatilidad High;
  sustitutos CON-027 y navegadores reales con la red
  realmente cortada CON-025 (R003)
end note

note bottom of DEM
  Modelo de Despliegue SIN DISPARO:
  la topologia vive en la Vista de Despliegue del SAD
end note

note bottom of DC
  Roles inactivos: BusinessProcessAnalyst (DC 4) y
  CapsuleDesigner (DC 10); rol de Discovery sin declaracion
end note
@enduml
```

**Referencias por fuente de regla — cada sección designa al experto por disciplina el propietario de los artefactos de su disciplina:**

- **Requirements (High)** — System Analyst, Requirements Specifier, User Interface Designer (storyboard): especificación completa de los 12 UC en Elaboration (objetivo ~80 % de detalle por UC con flujos alternativos y precondiciones; el diagrama no se duplica en el documento); los umbrales NFR se mantienen idénticos a los declarados del Work Order (NFR-001 y NFR-002 como objetivos vividos por el empleado, NFR-003 como lista cerrada de auditoría) y ningún umbral se deriva de práctica de otra fase; el storyboard de UC se fija en el Design Model bajo la autoridad visual de CON-030, con las pantallas derivadas ya sancionadas por el stakeholder tal como están modeladas.
- **Analysis & Design (Critical)** — Software Architect, Designer, Database Designer, User Interface Designer: convenciones que el SAD fija en sus puntos de anclaje — partición por eje de cambio (Vista Lógica), la numeración INT-001..INT-007 es del Designer en el Design Model; las firmas y el esquema físico inline lo fija el Designer en el Design Model (el esquema es inline — el trigger de Modelo de Datos no se dispara, datos en el Design Model); el esquema de datos (TBL-001..TBL-005) lo publica el Database Designer en los formatos TBL de la Vista de Datos del SAD inline (Modelo de Datos SIN DISPARO); las clases de frontera/con controlador del ciclo son del User-Interface Designer en las secciones UI del Design Model.
- **Business Modeling** — System Analyst: regla de no-inventar BUC (la disciplina está desactivada por el veredicto DC §4 — los elementos de negocio llegan ya etiquetados del Work Order, sin elementos BUC).
- **Implementation (Medium)** — Implementer, Integrator: la arquitectura executable se construye contra los sustitutos OIDC y LDAP declarados en CON-027 — nunca contra los reales; la validación humana contra los reales corre fuera del plan del equipo (CON-032), con Infraestructura y RRHH antes del cierre de la fase; la CI la posee el Integrator (CON-022) — este Development Case solo la referencia por ruta (`.github/workflows/`), nunca la publica ni la verifica; el Implementer fija los puntos de costura de instrumentación en el Design Model (los puntos de prueba DM) — la guía de convención de código vive en `docs/CONTRIBUTING.md`.
- **Test (Medium)** — Test Manager, Test Designer, Tester, Test Analyst: el diseño convierte primero en los UC de volatilidad High (columna fuente del Use-Case Model: UC-001, UC-004, UC-005, UC-011) y después el bloque de la invariante destacada (UC-009, UC-010); la ejecución es real contra Chrome y Edge reales y la red realmente cortada (CON-025 — R003: ni suplentes del navegador ni red simulada); rastros y verificaciones contra los sustitutos de CON-027, y no contra el Keycloak y el AD reales; el Plan de Pruebas no se produce — el alcance de prueba por iteración lo fija el Iteration Plan; la regresión es obligación de cierre de cada iteración de Construction (Test Evaluation Summary) y el alcance de prueba de Elaboration es solo la ejecución de prueba de arquitectura.
- **Deployment (Low)** — Deployment Manager: la topología vive en la Vista de Despliegue del SAD (Modelo de Despliegue SIN DISPARO — topología de un artefacto desplegable único sobre dos hosts gestionados más un nodo de identidad externo al proyecto, ADR-001 y ADR-005); `docs/DEPLOYMENT_STRATEGY.md` es la estrategia de despliegue del repo — referencia por ruta, no la duplica.
- **Configuration & Change Management (Medium)** — Configuration Manager y Change Control Manager: el baseline de arquitectura de la fase se ancla sobre `docs/BRANCHING_STRATEGY.md` (referencia por ruta — Configuration Manager); el régimen `cr:*` lo lleva el Change Request como su sección Decisions and Status y su reflejo en los issues del SCM (regimen vivo, cero CRs abiertas en esta convocatoria — el Review Record lo mide, no este documento).
- **Project Management (Medium)** — Project Manager: planificación de Elaboration desde el gasto medido de las fases cerradas (14.109.934 + 12.818.459 tokens en Inception, medido — pronóstico del ya medido, [ASSUMPTION — requires validation] si se extrapola a una fase aún no ejecutada, CON-023); ninguna tarea de la planificación depende de la cola humana de CON-027 (R005: la cola se registra al ocurrir, nunca se acota ni se pronostica); la cola no recorta ni aplaza alcance declarado (CON-032): si el hito se retrasa, el remedio declarado es otra iteración.

**Restricción rectora del proyecto:** el alcance declarado es el techo — prohibido añadir funciones fuera de lo declarado; los mecanismos transversales (auditoría, autenticación, reintento) viven en la Especificación Complementaria con `<<include>>` desde cada UC dependiente — nunca como UC; los marcadores `[DERIVED]`/`[SCOPE_QUESTION]` se retiran solo con la respuesta del stakeholder; el gasto medido pronostica, no recorta (CON-023).

**Registro del veredicto (no re-evaluar):** los dos veredictos (business-process-led = **no**, real-time-system = **no**) se registraron por `record_dc_classification` con sus rationale registrados — el §4 apuntando a UC de sistema con reglas en restricciones y a las tres áreas de alcance como mapeo directo de procesos ya automatizados; el §10 a la ausencia de plazos duros — NFR-001 son objetivos, FR-013 reintento idempotente — y a la cola no transaccional. **Una fuente de verdad:** la sección Panorama de Personalización de este documento y el registro; los roles condicionados por disparador lo leen del registro (herramienta `get_dc_classification`).

**Disparadores de opcionales (re-evaluar SIEMPRE en cada iteración):** el registro (`record_optional_artifact_triggers`) es la puerta de producción de opcionales — un upsert de opcional sin registro previo la rechazará; un disparador puede saltar con una Petición de Cambio o una expansión de alcance: re-evaluación completa cada iteración; no confiar en el registro anterior. En Elaboration re-evalúan obligatoriamente PoC y Modelo de Despliegue (condición de fase ya cumplida — no salta en esta iteración por condición de riesgo/topología fija, ver la sección Disparadores); Glosario, Modelo de Datos y Plan de Pruebas quedan sin disparo en TODAS las fases.

**Política de versiones (pins del stakeholder, formalizados con `record_version_policy` en Inception; el SoftwareArchitect los ancla en el SAD):** pin de framework .NET 10 (CON-016) y pin de producto PostgreSQL 18 con el parche flotante y la mayor fijada (CON-019). Sin otros pins declarados; la política ya formalizada rige para toda la fase — ninguna versión nueva entra sin Petición de Cambio.
