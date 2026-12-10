## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 4 (Ciclo 1) |
| Estado | Borrador — plan vigente, pendiente de la cuarta convocatoria de la revisión de hito (LCO) |
| Hito objetivo | Lifecycle Objectives (LCO) |
## Iteration Objectives
It-4 es la iteración de corrección y cierre ordenada por el stakeholder — su contabilidad está en la Iteration Assessment del cierre, no aquí:

1. Resolver los 3 hallazgos abiertos del ledger REV-03 por su propietario y en la única precedencia que el Review Record consolida: los dos del Software Architecture Document (orden 1 y orden 2) en el mismo turno y artefacto del Software Architect; el del Test Evaluation Summary (orden 3) del Test Manager en paralelo, sin artefacto compartido ni fuente común con el SAD. Ninguno depende de una decisión del stakeholder.
2. Incorporar la regla operativa que la tercera convocatoria fija para la cuarta: cada cierre se verifica contra el estado medido — el grafo de trazas y el estado SCM del día —, no contra la lista heredada; la lista es el mínimo de lo que la puerta mira.
3. El Software Architect publica la fila de NFR-002 en la tabla Traceability con NFR-002 en `Traces From`, Link Type `Derives`, y registra la arista en el grafo para que el árbol la imprima; el System Analyst, como custodio de trazas, declara vigente la arista después de publicada — no la publica.
4. El Test Manager reescribe las señales SCM del Test Evaluation Summary sobre el estado medido — eltracker contiene el Issue #2 cerrado con `cr:complete` y cero abiertas; la build vigente es el run 48513561171, `success` sobre `9b0d4c9f` en `main` — y contrasta la fila con el Change Request § Decisions and Status antes de publicar.
5. La cuarta convocatoria de la puerta LCO juzga los artefactos corregidos midiendo el estado real — el objetivo de It-4 es que LCO-2 y LCO-8 se lean en MET con los tres hallazgos cerrados por la lente que los emitió, y sancione el cierre de la fase de Inception; si rehúsa, el remedio declarado es otra iteración (CON-032).
## Plan and Milestones
Secuencia de hitos a lo long del proyecto — LCO cierra Inception, LCA cierra Elaboration, IOC cierra Construction, PR cierra Transition.

```plantuml
@startgantt PortalRoadmapUnanchored
title Hoja de ruta del ciclo 4+2+3+1 — la fecha de arranque no existe; las barras marcan orden, no calendario

-- Inception --
[It-1: línea base — REV-01: 10 hallazgos, sanción denegada] lasts 1 day
[It-4: corrección y cierre de los 3 hallazgos REV-03 — orden del stakeholder] lasts 1 day
[It-2: corrección REV-01 — REV-02: 7 abiertos, rendered out of order] lasts 1 day
[It-3: siete correcciones de cita y custodia — la puerta encontró 3 nuevos midiendo el estado real] lasts 1 day
[Cuarto convocatoria of the puerta humana LCO] lasts 1 day
[Cuarto convocatoria of the puerta humana LCO] is colored in #F8CBAD
-- Elaboration --
[E1: sustitutos OIDC/LIDAP, PoC si dispara (R001, R003), detalle de los 10 CU restantes] lasts 1 section
[E2: [E2: arquitectura ejecutable + validación humana CON-047 de Infraestructura y RRHH] lasts 1 day
[Puerta humana LCA] lasts 1 day
[Puerta humana LCA] is colored in #F8CBAD
-- Construction --
[C1: fichajes — UC-001..UC-005, flujo A1 + idempotencia (AC-001, AC-005)] lasts 1 day
[C2: noticias — UC-006..E017, ciclo completo + auditoría (AC-002)] lasts 1 day
[C3: directorio — UC-011, UC-012 + rendimiento NFR-001/002 (AC-003)] lasts 1 day
[Puerta humana IOC] lasts 1 day
[Puerta humana IOA] is colored in #F8CBAD
-- Transition --
[T1: despliegue en producción, aceptación y cierre] lasts 1 day
[Puerta humana PR — una sola pregunta al stakeholder] lasts 1 day
[Puaerta humana PR — is colored in #F8CBAD

note bottom
  AC-004 y BG-003 no esperan ninguna puerta: resultado de negocio posterior,
  medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera
  del proyecto (decisión del stakeholder, primera convocatoria).
  La comprobación de BG-001 se hace fuera del proyecto, una vez entregado,
  como verificación retrospectiva (decisión del stakeholder, segunda
  convocatoria; el riesgo es R004).
  Puertas human gate days: Puertas humanas (salmón): días de cola REGISTRADOS al ocurrir, nunca
  pronosticados (R005 — medidas de cola: 0,49 días en la 1a convocatoria;
  0:43:57 en la 2a; 3:57:57 en la 3a; la cuarta se registra al ocurreir). la cuarta is measured at occurrence.
  Igual duración de barras = orden y frontera de phase: CON-023 prohibe inventar duraciones per tramo.
end note
@endgantt
```

### Hoja de ruta gruesa: secuencia de iteraciones y puertas humanas

- **Total: 10 iteraciones (4+2+3+1)** — dentro de la regla 6±3. La sanción denegada de REV-03 materializó de nuevo la contingencia de R005 («el remedio es otra iteración», CON-032) y abre la cuarta iteración de Inception: tres hallazgos en dos propietarios, todos correcciones de cita y de custodia, cada uno con la orden expresa del stakeholder de corregir y cerrar; las demás fronteras quedan como en el It-3 plan — LCO-1 confirmado por tercera vez significa que no hay replanteo del proyecto.
- Regla de perfil de goma aplicada al RECUENTO (no al gasto): 4 en Inception porque la convocatoria de REV-03, al medir el estado real (el grafo y el SCM) además de la lista heredada, encontró tres defectos que ninguna lista portaba — NFR-002 sin arista, evidencia SCM transcrita con runs caducados y un rótulo de versión atrasado; 2 en Elaboration porque la arquitectura es el único frente técnico nuevo (OIDC+LDAP con sustitutos y el flujo A1 de UC-001); 3 en Construction por tres familias de CU con un ciclo de vida estable; 1 en Transition porque el despliegue lo opera Infraestructura y no hay formación de usuarios.
- La comprobación de BG-001 la mide el stakeholder fuera de este proyecto, una vez entregado, como verificación retrospectiva: ninguna etapa del ciclo de vida la alberga y ningún criterio de este plan la programa (R004, transferida a STK-001).
- El plan fino de Elaboration E1 se compone al entrar en Elaboration — no se planifica más allá del horizonte; la frontera de fase del Gantt es el compromiso grueso.

### Cadena crítica de Inception It-3: los tramos del Project Manager

```plantuml
@startuml PortalIt3_ManagementChain
title Inception It-3 — cadena crítica del tramo del Project Manager: de la varianza REV-02 a la tercera convocatoria de la puerta LCO

|#LightBlue|ProjectManager|
start
:Cargar el Review Record REV-02 de forma dirigida:
ledger consolidado — 7 hallazgos; dos en artefactos propios
(Iteration Plan#F2, Risk List#F1 gestión y Menor);
:Reescribir el tratamiento de R004 sobre la decisión del stakeholder:
sin captura dentro del proyecto, magnitud recalculada (Moderada, P3×I2=6),
transferida a STK-001 (Risk List#F1 gestión);
:Actualizar Document Control del registro y nodo del diagrama:
It-3, sin iteración en el título (Risk List#F1 técnica, Menor);
:Actualizar el ciclo a 3+2+3+1 y componer el plan fino de It-3:
siete tramos, una sola precedencia, ningún gasto anotado (CON-023);

fork
  |#MediumSpringGreen|SystemAnalyst|
  :G1 — Visión: retirar la columna Volatilidad de Features
  y el supuesto de la línea base de BG-001
  (dos correcciones, mismo turno);
fork again
  |#LightBlue|ProjectManager|
  :G2 — citas propias ya corregidas: tabla de CU sin valor de
  volatilidad (UC-011 High, UC-012 Low leídos en la columna única)
  y registro de riesgos reescrito;
fork again
  |#LightBlue|TestManager|
  :G3 — cuatro High reales (UC-001, UC-004, UC-005, UC-011)
  en los insumos de prueba de Elaboration;
end fork

|#MediumSpringGreen|SystemAnalyst|
:G4 — única precedencia: revisar las 8 aristas Realizes SUSPECT
contra la Vista Lógica corregida, con fecha de custodia en la tabla
(Software Architecture Document#F3 — solo después de G1);

|#LightYellow|ReviewCoordinator|
:Tercera convocatoria de la puerta humana LCO:
los 7 hallazgos del ledger reconciliados uno a uno
— cola registrada al ocurrir, jamás pronosticada (R005, CON-023);
stop

note right
  Sin duración por tramo ni gasto por tramo: CON-023 — se mide al ocurrir
  y la Iteration Assessment del cierre lo registra.
  Un solo remedio si la puerta rehúsa: otra iteración — nunca recorte de
  alcance declarado ni aumento de paralelismo (CON-023, CON-032).
end note
@enduml
```

Profundidad de la cadena: 4 estiramientos secuenciales del agente del Project Manager más el fork de las tres correcciones y el tramo humano de revisión, cada reloj aparte (CON-023). Sin cifras de gasto por tramo: ningún tramo de It-3 ha medido su consumo y ninguna fase ha cerrado desde el comienzo de It-3 — el gasto se registra al ocurrir, en la Iteration Assessment del cierre.

### Tramos y propietarios de It-3 (instancia del proceso del Development Case, orden consolidado del Review Record REV-02)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record, dueños de ese estado; esta tabla no declara ninguno.

| Orden | Trabajo (etapa del proceso de Inception) | Propietario | Produce |
|---|---|---|---|
| 1 | Corregir la tabla de CU de este plan: sin valor de volatilidad propio — solo tratamiento, remitiendo a la columna única del Use-Case Model (UC-011 High, UC-012 Low se leen en la fuente); corregir la frase que declara no reproducirla | Project Manager (hecho en este turno) | Iteration Plan corregido — `Iteration Plan#F2` |
| 1 | Reescribir el tratamiento de R004 y el Document Control del registro (tramos de riesgo ya ejecutados en este turno — ver secciones de la Lista de Riesgos) | Project Manager | Risk List corregido — `Risk List#F1` (gestión y técnica) |
| 2 (G1) | Retirar la columna Volatilidad de la tabla Features del Vision — juicio arquitectónico que ese artefacto no posee — y sustituirla por la remisión al UC que realiza cada función; retirar el `[ASSUMPTION]` de la línea base de BG-001 y escribir la decisión del stakeholder (dos correcciones, mismo turno) | System Analyst | Vision corregido |
| 3 (G2, paralelo) | Sustituir las cuatro menciones a «único CU en Volatility: High» por los cuatro reales (UC-001, UC-004, UC-005, UC-011) y corregir los insumos de prueba de Elaboration para que nombren el detalle de los cuatro High, además de UC-009 y UC-010 por la invariante CON-009 | Test Manager | Test Evaluation Summary corregido |
| 4 (G4, tras G1) | Revisar las ocho aristas `Realizes` SUSPECT (UC-002..UC-005 → COMP-002, UC-006..UC-008 → COMP-003, UC-011 → COMP-004) contra la Vista Lógica corregida y declararlas limpias, con fecha de revisión del custodio en la tabla | System Analyst (custodio de trazas) | Software Architecture Document — `Software Architecture Document#F3` |
| 5 | Tercera convocatoria de la puerta LCO: los 7 hallazgos del ledger reconciliados uno a uno | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record REV-03; cola humana registrada al ocurrir (R005) |
| 6 | Iteration Assessment del cierre de It-3 (punto de evaluación posterior a la revisión, por diseño del proceso) | Project Manager | Iteration Assessment actualizada |

### Plan fino de It-3: los siete tramos hasta la puerta

```plantuml
@startgantt PortalIt3_FinePlan
title Plan fino de Inception It-3 — siete correcciones de cita y custodia; sin fecha de arranque, sin duración inventada (CON-023)

-- Correcciones de cita (G2 del Project Manager, G3 del Test Manager) --
[**Iteration Plan#F2** — tabla de CU sin valor de volatilidad propio: UC-011 High, UC-012 Low en la columna única] lasts 1 day
[**Risk List#F1 gestión** — R004 sin captura dentro del proyecto; magnitud y propietario recalculados] lasts 1 day
[**Risk List#F1 técnica** — Document Control a It-3; nodo del diagrama sin iteración en el título] lasts 1 day
[**Test Evaluation Summary#F3** — los cuatro High reales en los insumos de Elaboration] lasts 1 day
-- Visión (G1, System Analyst) --
[**Vision#F1** — columna de volatilidad retirada de Features; supuesto de BG-001 sustituido por la decisión] lasts 1 day
-- Custodia de trazas (G4, después de G1) --
[**Software Architecture Document#F3** — revisión de las ocho aristas Realizes SUSPECT contra la Vista Lógica corregida] lasts 1 day
-- Puerta --
[Tercera convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] lasts 1 day
[Tercera convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] is colored in #F8CBAD

note bottom
  Sin fecha de arranque (CON-023): CON-032 declara el remedio — otra iteración;
  los días de cola de la puerta se REGISTAN al ocurrir, jamás pronosticados
  (R005: 0,49 días en la 1a convocatoria; 0:43:57 en la 2a).
  El orden de las filas es la única precedencia del Review Record: G1 cierra
  antes de G4; los demás tramos son correcciones de cita independientes.
  Ningún gasto por tramo anotado: CON-023 — se mide al ocurrir,
  la Iteration Assessment del cierre lo registra.
end note
@endgantt
```

### Cadena crítica de Inception It-4: los tramos del Project Manager

```plantuml
@startuml PortalIt4_ManagementChain
title Inception It-4 — cadena crítica: de la varianza REV-03 a la cuarta convocatoria de the puerta LCO

|#LightBlue|ProjectManager|
start
:Cargar el Review Record REV-03 de forma dirigida:
ledger consolidado — 3 hallazgos abiertos, ninguno en artefactos del PM;
:Registrar la evaluación de cierre de Iteration Assessment como PRESERVED
(veredicto iteration REQUIRED ya impreso en su Document Control);
:Actualizar el ciclo a 4+2+3+1 y componer the plan fino de It-4:
tres tramos en dos propietarios, una sola precedencia, ningún gasto anotado (CON-023);

fork
  |#LightGreen|SoftwareArchitect|
  :Orden 1 — SAD#F4: fila de NFR-002 en la tabla Traceability
  con NFR-002 en Traces From y Link Type Derives (el runtime de COMP-002, cuya
  disponibilidad se mide), registrada en el grafo;
  :Orden 2 — SAD#F5: prosa de Architectural Representation a la
  tercera convocatoria, sin cifra de iteración en la prosa
  (mismo turno, mismo artefacto, sin coste añadido);
fork again
  |#LightGreen|TestManager|
  :Orden 3 — TES#F4: párrafo de señales SCM reescrito sobre el estado
  medido — Issue #2 cerrado cr:complete y cero abiertas; run 48513561171
  success sobre 9b0d4c9f en main —; retirar los dos runs superados y
  contrastar con Change Request § Decisions and Status;
end fork

|#LightYellow|Reviewer|
:Verificar contra el estado medido — el grafo y el SCM del día,
no la lista heredada (regla de REV-03) — y cerrar los tres con su lente;

|#LightYellow|ReviewCoordinator|
:Cuarta convocatoria of the puerta humana LCO:
LCO-2 y LCO-8 se leen de nuevo contra los artefactos corregidos
— cola registrada al ocrurrir, jamás pronosticada (R005, CON-023);
stop

note right
  Sin duración per tramo y gasto per tramo: CON-023 — se mide al ocurrir
  y la Iteration Assessment del cierre lo registra.
  Un solo remedio if la puerta rehúsa: otra iteración — nunca recorte de
  alcance declarado nor increased parallelism (CON-023, CON-032).
end note
@enduml
```

Profundidad de la cadena: 2 estiramientos secuenciales del agente Project Manager y el fork de las dos correcciones de propiedad + puerta humana, cada reloj aparte (CON-0.chain): los criterios de salida de It-4 en Evaluation Criteria. Sin gasto por tramo anotado: ningún tramo se ha medido y ninguna fase ha cerrado desde el arranque de It-4 — el gasto se registra al oproving, en la Iteration Assessment del cierre (CON-023).

### Tramos y propietarios de It-4 (instancia del proceso del Development Case, orden consolidado del Review Record REV-03)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record, dueños de ese estado; esta tabla no declara ninguno.

| Orden | Trabajo (etapa de Inception: Project Initiation, Project Initiation) | Propietario | Produce |
|---| Inception: Project Initiation, Project Initiation | Propietario | Produce |
| 1 | SAD#F4: fila de NFR-002 en la tabla Traceability — NFR-002 en `Traces From` del componente que la soporta, Link Type `Derives` (el runtime de COMP-002, cuya disponibilidad se mide; y/o el nodo de base de datos de ADR-005 si el arquitecto juzga que la cualidad se reparte), y registrar la arista en el grafo para que el árbol la imprima; comprobar que las filas de `Traces From` cubren los tres NFR declarados | Software Architect (`Software Architecture Document#F4`, Mayor) | Software Architecture Document corregido |
| 2 | SAD#F5: prosa de Architectural Representation to the current state — tercera convocatoria del hito LCO — sin fechar la versión en la prosa; ninguna cifra de iteración fuera del Document Control (mismo turno y artefacto que el orden 1) | Software Architect (`Software Architecture Document#F5`, Menor) | Software Architecture Document corregido |
| 3 | TES#F4: señales SCM reescritas sobre el estado medido — el tracker contiene el Issue #2 cerrado con `cr:complete` and cero abiertas; la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171, `success` sobre `9b0d4c9f` en `main` —; retirar los dos runs superados sin conservarlos como referencia, y contrastar con el Change Request § Decisions and Status antes de publicar | Test Manager (`Test Evaluation Summary#F4`, Mayor) | Test Evaluation Summary corregido |
| 4 | Declarar vigente la arista NFR-002 → después de publicada (custodia de trazas) | System Analyst (custodio de traces) | arista vigente en el grafo |
  Verificación contra el estado medido y cierre de los tres por la lente que los emitió | Reviewer | Review Record REV-04 |
| 5 | Cuarta convocatoria de la puerta LCO: los 3 hallazgos del ledger reconciliados uno a uno | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record REV-04; cola humana registrada al ocurrir (R005) |
| 6 | Iteration Assessment del cierre de It-4 (punto de evaluación posterior a la revisión, por diseño del proceso) | Project Manager | Iteration Assessment actualizada |

**Regla operativa de REV-03 para la cuarta convocatoria:** cada cierre se verifica contra el estado medido — el grafo y el SCM del día — y la lista heredada es solo el mínimo de lo que la puerta mira. Ninguna acción nueva entra sin hallazgo del ledger que la pida.

**Regla de preservación de It-4:** los artefactos que REV-03 cerró sin hallazgo no se reabren — Use-Case Model, Supplementary Specification, Development Case, Vision, Change Request, y los artefactos propios del Project Manager (Iteration Assessment). It-4 toca el SAD y el TES, nada más.

**Regla de preservación de It-4:** los artefactos que REV-03 cerró sin hallazgo no se reabren — Use-Case Model, Supplementary Specification, Development Case, Vision, Change Request, y los artefactos propios del Project Manager (Iteration Assessment). It-4 toca el SAD y el TES, nothelse. (duplicated block removed)

**Regla de pres Text (duplicated block removed) — y los artefactos propios del Project Manager (Iteration Assessment). It-4 toca el SAD and el TES, nothing else.

### Plan fino de It-4: los tres tramos hasta la puerta

```plantuml
@startgantt PortalIt4_FinePlan
title Plan fino de Inception It-4 — ordenes 1 y 2 en el mismo turno del Software Architect; orden 3 del Test Manager en paralelo; sin fecha de arrancada, sin duración inventada (CON-023)

-- Corrección y cierre REV-03 (orden del stakeholder) --
[**SAD#F4** — fila de NFR-002 en la tabla Traceability, Traces From + Derives, arista en el grafo] lasts 1 day
[**SAD#F5** — prosa de Architectural Representation a la tercera convocatione, sin cifra fuera del Document Control] lasts  same turn
[**TES#F4** — señales SCM sobre el estado medido: Issue #2 cr:complete, run 48513561171 success 9b0d4c9f; runs superados retirados] lasts 1 day
[Verificación de la lente técnica contra el barandía medido — grafo y SCM — y cierre de los tres] lasts 1 day
-- Puerta --
[Cuarto convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] lasts 1 day
[Cuarto convocatoria of the human gate LCO — cola registrada en el momento de ocurrencia (R005)] is colored in #F8CBAD

note bottom
  Sin fecha de arranque (CON-023): CON-032 declares the remedy — otra iteración;
  los días de cola de la puerta se REGISTAN al ocurrir, jamás pronosticados
  (R005: 0,49 días en la 1a convocatoria; 1a: 0,49 días
  0:43:57 in the 2nd; 3:57:57 in the 3rd).
  Orders 1+2 share turn and artifact; Order 3 parallel.
  Ningún gasto por tramo anotado: CON-023 — se mide al ocurrir,
  la Iteration Assessment del closure registers it.
end note
@endgantt
```

**El plan de la siguiente iteración (It-5) no se compone si no se sanciona:** si la cuarta convocation rehúsa la s.next-iteration planning is triggered only on refusal, per CON-032.

## Resources
El perfil de roles por fase sale del proceso del Development Case (fases y etapas del IARI DEVELOPMENT PROCESS, con las inactividades registradas: BusinessProcessAnalyst y CapsuleDesigner no trabajan en este proyecto).

```plantuml
@startuml PortalRoleProfileRoadmap
title Perfil de roles por ciclo — los roles del proceso se abren fase a fase; ninguno se asigna antes de su fase
left to right direction
skinparam packageStyle rectangle

package "Inception (It-1..It-3)" {
  [ProjectManager]
  [SystemAnalyst]
  [ProcessEngineer]
  [SoftwareArchitect]
  [Integrator]
  [DeploymentManager]
  [ConfigurationManager]
  [ChangeControlManager]
  [TestManager]
  [Reviewer]
  [BusinessReviewer]
  [ManagementReviewer]
  [ReviewCoordinator]
}
package "Elaboration (E1-E2)" {
  [ReqSpec]
  [UIDesigner]
  [Designer]
  [Implementer]
  [CodeReviewer]
  [TestDesigner]
  [TestAnalyst]
  [Tester]
}
package "Construction (C1-C3)" {
  [TechnicalWriter]
}
[ProjectManager] .> [SystemAnalyst] : sigue en todas las fases
[SoftwareArchitect] .> [Designer] : E y C
[Integrator] .> [Implementer] : E y C
[TestManager] .> [TestDesigner] : E, C y T
@enduml
```

- Inception It-3: los roles de la cadena crítica y de los tramos listados en Plan and Milestones. Sin Implementer: el trabajo de SCM de Inception lo ejecuta el Integrator (etapa Acondicionamiento del entorno de build); el Implementer entra en Elaboration (arquitectura ejecutable). Sin Tester: la fase de Test de Inception trabaja a intensidad Low con el Test Manager (el Plan de Pruebas no disparó — el alcance de pruebas de cada iteración lo fija el plan); Test Designer y Tester entran en Elaboration. Sin Deployment Manager ni Configuration Manager como tramos de It-3: sus documentos (DEPLOYMENT_STRATEGY, BRANCHING_STRATEGY) quedaron en línea base en It-1 — sus roles vuelven en Elaboration y Construction conforme al proceso.
- Elaboration y Construction: los roles de la secuencia del proceso en cada fase (Elaboration añade Requirements Specifier, UI Designer, Designer, Implementer, Code Reviewer y la cadena de Test; Construction añade Technical Writer; el Database Designer solo entra si el disparador del Modelo de Datos salta en su re-evaluación por iteración — It-3 lo re-evaluó y no salta: 0/6 disparadores opcionales disparados).
- No hay sizing: el único reloj del proyecto es el gasto de agente medido en tokens y tiempo transcurrido por fase cerrada, y los días de cola humanos de cada puerta (R005) — ambos se registran al ocurrir, nunca se presupuestan (CON-023), jamás en unidades de equipo humano.
## Use Cases and Scenarios Addressed
La iteración analiza la totalidad del alcance declarado — el conjunto seleccionado es la lista completa. Los 12 CU quedaron detallados o encuestados en It-1; It-3 no modifica tratamiento ni frontera: su trabajo sobre esta sección es retirar el valor de volatilidad de las filas (corrección de `Iteration Plan#F2`) — el valor de cada CU se lee en la columna única del Use-Case Model, corregida en la primera convocatoria (`Use-Case Model#F1`): UC-011 High y UC-012 Low entre ellas; este plan ya no reproduce valor alguno con motivo propio, nombra su tratamiento y remite a la fuente.

| CU | Nombre | Fuente | Tratamiento |
|---|---|---|---|
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Detalle completo (flujo principal + A1 offline + A2 duplicado + A3 par incompleto) |
| UC-002 | Consultar histórico mensual propio | FR-002 | Encuesta (prioridad Must) |
| UC-003 | Consultar fichajes de todos los empleados | FR-003 | Encuesta (Must) |
| UC-004 | Exportar informe mensual CSV | FR-004 | Encuesta (Must) |
| UC-005 | Corregir o insertar fichaje | FR-005 | Encuesta (Must) |
| UC-006 | Leer noticias | FR-006 | Encuesta (Must) |
| UC-007 | Publicar noticia | FR-007 | Encuesta (Must) |
| UC-008 | Editar noticia | FR-008 | Encuesta (Must) |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo (invariante global CON-009) |
| UC-010 | Destacar noticia | FR-010 | Encuesta (Must) — misma invariante CON-009 |
| UC-011 | Buscar empleados en el directorio | FR-011 | Encuesta (Must) |
| UC-012 | Asignar categoría del trabajador | FR-012 | Encuesta (Must) |

Los detalles de Inception fijan la frontera: UC-001 y UC-009 son los dos CU arquitectónicamente significativos; los 10 restantes reciben detalle en Elaboration (E1). El mapeo de la implementación por iteración de Construction está en la hoja de ruta gruesa.
## Evaluation Criteria
### Cobertura de los criterios de aceptación declarados (AC-001..AC-005)

| AC | Evidencia que lo cierra | Producción iterativa |
|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda ni de RRHH ni del equipo — demostración del sistema desplegado | Construction C1 (ejecutable + Test) y Transition T1 (verificación final) |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica — demostración en el sistema desplegado | Construction C2 (ejecutable + Test) y Transition T1 |
| AC-003 | Cualquier empleado encuentra teléfono o email de un compañero en menos de 10 s — medición en el sistema desplegado | Construction C3 (rendimiento + Test) y Transition T1 |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación — **no es compuerta de ningún hito del proyecto**: resultado de negocio posterior al proyecto, medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera del proyecto; el hito PR se cierra sin esperar la ventana de 3 meses (decisión del stakeholder en la primera convocatoria) | Fuera del ciclo de vida — ventana posterior a la entrega (CON-028); se registra en la revisión del hito PR como seguimiento de negocio |
| AC-005 | Un fichaje con la red caída hasta 5 min no se pierde, con la hora exacta de la pulsación y sin duplicados — Test de integración del flujo A1 contra navegador real (R003) | Elaboration E1/E2 (si el PoC dispara, primer banco de ensayo del mecanismo) y Construction C1 (cobertura de Test); verificación final en Transition T1 |

BG-003 comparte el destino de AC-004 (medición por STK-002 fuera del proyecto). BG-001: su comprobación es verificación retrospectiva del stakeholder, fuera de este proyecto y una vez entregado (decisión en la segunda convocatoria; el riesgo es R004, transferida a STK-001) — ninguna etapa del ciclo de vida la alberga. BG-002 (criterio operable dentro de Construction) conserva su lugar en el Vision, no en este plan.

### Criterios de salida propios de Inception It-3

1. Los 7 hallazgos del ledger REV-02 quedan corregidos en artefactos, cada uno por su propietario y en el orden consolidado del Review Coordinator — G1 (Vision) cierra antes de G4 (custodia de trazas); los tres grupos independientes se ejecutan en el mismo ciclo.
2. Los hallazgos en artefactos del Project Manager quedan corregidos en este mismo turno: `Iteration Plan#F2` (tabla de CU sin valor de volatilidad propio — solo tratamiento, remitiendo a la columna única del Use-Case Model; frase de la sección corregida para describir lo que la tabla hace) y los dos `Risk List#F1` (R004 reescrito sobre la decisión del stakeholder: sin captura dentro del proyecto, sin etapa de Transición, sin Project Manager como ejecutor, magnitud Moderada P3×I2=6 transferida a STK-001; Document Control a It-3 y nodo del diagrama sin iteración en el título).
3. El cambio de significado de R004 declarado en el grafo de trazas; su única arista (R004 → BG-001) verificada limpia contra el árbol; las siete aristas `DependsOn` del registro revisadas y sin SUSPECT.
4. La Visión publica sus dos correcciones (G1) antes de la revisión de las ocho aristas `Realizes` (G4) — el custodio de trazas confirma cobertura contando sobre los casos de uso que la columna de volatilidad nombra contra una sola fuente.
5. El Test Manager corrige las cuatro menciones del TES a «único CU en High» por los cuatro reales (UC-001, UC-004, UC-005, UC-011) y re-direcciona los insumos de prueba de Elaboration (G3).
6. La tercera convocatoria de la puerta LCO reconcilia los 7 hallazgos uno a uno y se pronuncia sobre LCO-2, LCO-3 y LCO-8: el objetivo es que queden MET y sancione el cierre de la fase — si rehúsa, el remedio declarado es otra iteración (CON-032), nunca recorte de alcance ni aumento de paralelismo.
7. El Project Manager registra el Plan de It-3 y la Lista de Riesgos como insumo de la evaluación de cierre, con el gasto de agente medido (tokens + tiempo) y los días de cola humanos de la tercera convocatoria, cada reloj aparte (CON-023).

