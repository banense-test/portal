## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — plan de E1 vigente para la convocatoria de fin de iteración de Elaboration; el plan fino de E2 se compone en la transición, no en este turno (PLAN-HORIZON — no planifica más allá del horizonte) |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Iteration Objectives
Los cuatro objetivos de Elaboration y sus rutas de evidencia — el plan de la fase armado por E1; la convocatoria LCA mide, no redeclara. La hoja de ruta de iteraciones se compone desde el gasto medido de la fase cerrada (Inception: 54.951.951 tokens, 3:50:29, 70 llamadas de agente — la única base de pronóstico, CON-023), no desde una cuota supuesta:

```plantuml
@startuml PortalE1_ObjectivesActivity
title E1 (Elaboration It-1) - los cuatro objetivos de fase y sus rutas de evidencia
start
:El plan de E1 persiste este artefacto y nombra la evidencia;
note right
  E1 corre ya por el proceso IARI de la fase (UCM, SupS,
  Design Model, SAD, arquitectura executable y prueba
  de arquitectura): la carga esta en marcha at tiempo de
  escritura, el plan no abre etapa alguna nueva.
end note
fork
  :Arquitectura establecida como linea base;
note right
  Los ocho ADR vigentes (ADR-001 a ADR-008), la vista de
  casos de uso prioriza las fases de validacion y consume
  la columno de Volatilidad del Use-Case Model (fuente unica).
end note
fork again
  :Arquitecture executable contra los sustitutos;
note right
  Implementer contra el emisor OIDC de prueba y el directorio
  LDAP de prueba (CON-027), Integrator ejecuta la Architecture
  Build (CON-022), Software Architect en la Baseline Gate.
end note
fork again
  :Retiro de R001 y R003 via la ejecucion de prueba;
note right
  Casos del flujo A1 de UC-001 (Test discipline), Chrome y Edge
  reales con la red realmente cortada (Tester, CON-025) y R001
  contra el sustituto LDAP con entradas vacias declaradas; el
  Test Evaluation Summary registra el veredicto con evidencia.
end note
fork again
  :Relevo de los dos Menores de REV-04;
note right
  Test Evaluation Summary#F5 (Test Manager) y Development
  Case#F2 (Process Engineer), corregidos en el turno de cada uno.
end note
end fork
:Convocatoria de fin de iteracion ante la puerta LCA;
note right
  La puerta mide lo medido: arbol de trazas, tracker y build,
  la cola R005 registrada al ocurrir, R003 contra la evidencia
  de la prueba ejecutada. Los AC-001 a AC-005 no son compuerta
  de Elaboration (Evaluation Criteria); opcionales 0 de 6
  disparados (Development Case). Sin caja de tokens (CON-023).
end note
stop
@enduml
```

La ruta empírica de R001/R003 no abre una PoC paralela: el oráculo del Development Case (re-evaluated this iteration — 0 de 6 optional triggers fired) confirma que la ejecución de prueba de arquitectura ya porta el banco de ensayo que la condición §5.2 would demand (emisor OIDC de prueba, sustituto LDAP con entradas vacías declaradas, navegadores reales con la red realmente cortada; the mechanism of FR-013 arrives fixed by ADR-007, not open to decision). El plan de E2 se compone en la transición — not here.
## Plan and Milestones
Secuencia de hitos a lo largo del proyecto — LCO cierra Inception, LCA cierra Elaboration, IOC cierra Construction, PR cierra Transition. La fase de Inception quedó cerrada y sancionada (REV-04: Go) — la hoja de ruta se re-basa tras esa fase cerrada y su gasto medido (54.951.951 tokens, 3:50:29, 70 llamadas) es la única base del pronóstico (CON-023).

```plantuml
@startgantt PortalRoadmapUnanchored
title Hoja de ruta del ciclo 4+2+3+1 (re-basado tras cerrar la fase Inception) - las barras marcan orden, no calendario

-- Inception --
[It-1: linea base - REV-01: 10 hallazgos, sancion denegada] lasts 1 day
[It-2: correccion REV-01 - REV-02: 7 abiertos, sancion denegada] lasts 1 section
...
@endgantt
```

### Hoja de ruta gruesa: secuencia de iteraciones y puertas humanas

- **Total: 10 iteraciones (4+2+3+1)** — dentro de la regla 6±3. La sanción denegada de REV-03 materializó de nuevo la contingencia de R005 («el remedio es otra iteración», CON-032) y abre la cuarta iteración de Inception: tres hallazgos en dos propietarios, todos correcciones de cita y de custodia, cada uno con la orden expresa del stakeholder de corregir y cerrar. El alcance está confirmado tres veces por el stakeholder (LCO-1 MET en las tres convocatorias): ningún hallazgo abierto reabre alcance, objetivos ni exclusiones.
- Regla de perfil de goma aplicada al RECUENTO (no al gasto): 4 en Inception porque la tercera convocatoria, al medir el estado real (el grafo de trazas y el SCM) además de la lista heredada, encontró tres defectos que ninguna lista portaba — NFR-002 sin arista, evidencia SCM transcrita con runs caducados y un rótulo de versión atrasado; 2 en Elaboration porque la arquitectura es el único frente técnico nuevo (OIDC+LDAP con sustitutos y el flujo A1 de UC-001); 3 en Construction por tres familias de CU con un ciclo de vida estable cada una; 1 en Transition porque el despliegue lo opera Infraestructura y no hay formación de usuarios.
- La comprobación de BG-001 la mide el stakeholder fuera de este proyecto, una vez entregado, como verificación retrospectiva: ninguna etapa del ciclo de vida la alberga y ningún criterio de este plan la programa (R004, transferida a STK-001).
- El plan fino de Elaboration E1 se compone al entrar en Elaboration — no se planifica más allá del horizonte; la frontera de fase del Gantt es el compromiso grueso.

### Cadena crítica de Inception It-4

```plantuml
@startuml PortalIt4_ManagementChain
title Inception It-4 — cadena crítica: de la varianza REV-03 a la cuarta convocatoria de la puerta LCO

|#LightBlue|ProjectManager|
start
:Cargar el Review Record REV-03 de forma dirigida:
ledger consolidado — 3 hallazgos abiertos, ninguno en artefactos del PM;
:Registrar la evaluación de cierre de It-3 como PRESERVED
(veredicto iteration REQUIRED ya impreso en su Document Control);
:Actualizar el ciclo a 4+2+3+1 y componer el plan fino de It-4:
tres tramos en dos propietarios, una sola precedencia, ningún gasto anotado (CON-023);

fork
  |#LightGreen|SoftwareArchitect|
  :Orden 1 — SAD#F4: fila de NFR-002 en la tabla Traceability
  con NFR-002 en Traces From y Link Type Derives (el runtime de COMP-002,
  cuya disponibilidad se mide), registrada en el grafo;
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
:Cuarta convocatoria de la puerta humana LCO:
LCO-2 y LCO-8 se leen de nuevo contra los artefactos corregidos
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

Profundidad de la cadena: 2 estiramientos secuenciales del Project Manager y el fork de las dos correcciones con propietario más el tramo humano de revisión, cada reloj aparte (CON-023). Sin cifra de gasto por tramo: ningún tramo de It-4 ha medido su consumo y ninguna fase ha cerrado desde el arranque de It-4 — el gasto se registra al ocurrir, en la Iteration Assessment del cierre.

### Tramos y propietarios de It-4 (instancia del proceso del Development Case, orden consolidado del Review Record REV-03)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record, dueños de ese estado; esta tabla no declara ninguno.

| Orden | Trabajo (etapa del proceso de Inception: Project Initiation) | Propietario | Produce |
|---|---|---|---|
| 1 | Publicar la fila de NFR-002 en la tabla Traceability del SAD — NFR-002 en `Traces From` del componente que la soporta, Link Type `Derives` (el runtime de COMP-002, cuya disponibilidad se mide; y/o el nodo de base de datos de ADR-005 si el arquitecto juzga que la cualidad se reparte) — y registrar la arista en el grafo para que el árbol la imprima; comprobar en el mismo movimiento que las filas de `Traces From` cubren los tres NFR declarados | Software Architect — `Software Architecture Document#F4` (Mayor, `trace-gap`) | SAD corregido — desbloquea LCO-2 y su causa de LCO-8 |
| 2 | Llevar la prosa de Architectural Representation al estado vigente — tercera convocatoria del hito LCO — sin fechar la versión del documento fuera del Document Control; ninguna cifra de iteración en la prosa (mismo turno y artefacto que el orden 1) | Software Architect — `Software Architecture Document#F5` (Menor, `contained-defect`) | SAD corregido — no bloquea la puerta |
| 3 | Reescribir el párrafo de señales SCM sobre el estado medido: el tracker contiene el Issue #2 cerrado con `cr:complete` y ninguna abierta; la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171, `success` sobre `9b0d4c9f` en `main`; retirar los dos números de run superados sin conservarlos como referencia y contrastar con el Change Request § Decisions and Status antes de publicar | Test Manager — `Test Evaluation Summary#F4` (Mayor, `consumed-defect`) | TES corregido — desbloquea su causa de LCO-8 |
| 4 | Declarar vigente la arista nueva de NFR-002 después de publicada (custodia de trazas) | System Analyst (custodio de trazas) | Arista vigente en el grafo |
| 5 | Cuarta convocatoria de la puerta LCO: los 3 hallazgos del ledger reconciliados uno a uno contra el estado medido | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record REV-04; cola humana registrada al ocurrir (R005) |
| 6 | Iteration Assessment del cierre de It-4 (punto de evaluación posterior a la revisión, por diseño del proceso) | Project Manager | Iteration Assessment actualizada |

**Regla operativa de REV-03 para la cuarta convocatoria:** cada cierre se verifica contra el estado medido — el grafo de trazas y el estado del SCM del día — y la lista heredada es solo el mínimo de lo que la puerta mira. Ninguna acción nueva entra sin hallazgo del ledger que la pida.

**Regla de preservación de It-4:** los artefactos que REV-03 cerró sin hallazgo no se reabren — Use-Case Model, Supplementary Specification, Development Case, Vision, Change Request e Iteration Assessment. It-4 toca el Software Architecture Document y el Test Evaluation Summary, y nada más.

### Plan fino de It-4: los tres tramos hasta la puerta

```plantuml
@startgantt PortalIt4_FinePlan
title Plan fino de Inception It-4 — órdenes 1 y 2 en el mismo turno del Software Architect; orden 3 del Test Manager en paralelo; sin fecha de arranque, sin duración inventada (CON-023)

-- Corrección y cierre REV-03 (orden del stakeholder) --
[**SAD#F4** — fila de NFR-002 en la tabla Traceability, Traces From + Derives, arista en el grafo] lasts 1 day
[**SAD#F5** — prosa de Architectural Representation a la tercera convocatoria, sin cifra fuera del Document Control] lasts 1 day
[**TES#F4** — señales SCM sobre el estado medido: Issue #2 cr:complete, run 48513561171 success 9b0d4c9f; retirar runs superados] lasts 1 day
[Verificación de la lente técnica contra el estado medido — grafo y SCM — y cierre de los tres] lasts 1 day
-- Puerta --
[Cuarto convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] lasts 1 day
[Cuarto convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] is colored in #F8CBAD

note bottom
  Sin fecha de arranque (CON-023): CON-032 declara el remedio — otra iteración;
  los días de cola de la puerta se REGISTRAN al ocurrir, jamás pronosticados
  (R005: 0,49 días en la 1a convocatoria; 0:43:57 en la 2a; 3:59:04 en la 3a).
  Los dos tramos del Software Architect comparten turno y artefacto;
  el del Test Manager no toca artefacto compartido ni fuente del SAD y corre
  en paralelo. Ningún gasto por tramo anotado: CON-023 — se mide al ocurrir,
  la Iteration Assessment del cierre lo registra.
end note
@endgantt
```

### Hoja de ruta gruesa: secuencia de iteraciones and puertas humanas

- **10 iteraciones (4+2+3+1)** — dentro de la regla 6±3. Inception cerró en cuatro iteraciones: la cuarta sancionó el hito (REV-04 Go — 0 Críticos, 0 Mayores, 3 Menores de cita sin consumidor). El plan fino de E1 corre ya — la carga de la fase está en marcha al tiempo de escritura — y el plan fino de E2 se compone en la transición (PLAN-HORIZON: el plan fino no se planifica más allá del horizonte). El remedio si la puerta rehúsa es otra iteración (CON-032), nunca recorte de alcance declarado ni aumento de paralelismo.
- **Criterio de salida de fase:** cobertura de especificación ≥ 80 % del Use-Case Model; el SAD pasa de candidato a línea base; el Test Evaluation Summary pasa a ejecución real de arquitectura con productos de prueba reales (navegadores reales, red realmente cortada) — R003 EVITADO o reclasificado con evidencia; ningún UC sin realizar el flujo que define; integración de expertos por disciplina arriba. La cola humana de la validación CON-027 de Infraestructura y RRHH corre fuera del plan (R005): la cola de la LCA se REGISTRA al ocrir, nunca se pronostica.
- La comprobación de BG-001 es verificación retrospectiva del stakeholder fuera del proyecto (R004 — transferida a STK-001): ninguna etapa del ciclo de vida la alberga. La comprobación de AC-004/BG-003 es resultado de negocio post-proyecto medido por STK-002 fuera del proyecto (decisión del stakeholder en la 1ª convocatoria LCO): no es compuerta de ningún hito.

### Cadena crítica de Elaboration E1

```plantuml
@startuml PortalE1_ManagementChain
title E1 - cadena de gestion: desde el relevo de Inception hasta la convocatoria LCA (sin cifras de gasto por tramo - CON-023)

|#LightBlue|ProjectManager|
start
:Cargar baseline de Inception It-4 (REV-04 Go: 36 raices, 107 nodos, cero SUSPECT);
:Reappraisal del registro de riesgos (sin banda moveida sin evidencia: LCA emits it);
:Limpiar las 2 marcas SUSPECT sobre el extremo R001 (UC-001 y UC-011, la dependencia sostiene);
fork
  |#D5E8D4|Requirements|
  :System Analyst: especificacion completa de los 12 UC (V3);
  :RqSpec: umbrales NFR declarados;
  :User Interface Designer: storyboard bajo CON-030;
fork again
  |#D5E8D4|AnalysisDesign|
  :Software Architect: linea base (8 ADR y 6 vistas);
  :Designer: Design Model;
  :Database Designer: esquema fisico inline;
  :User Interface Designer: frontera y mapa de navegacion;
fork cinco más ...
end fork
...
@enduml
```

### Tramos y propietarios de E1 (instancia del proceso del Development Case, orden del IARI DEVELOPMENT PROCESS de Elaboration)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto is the one its Document Control and the Review Record own; this table declares no state. La carga de E1 corre ya por el proceso (UCM/SupS/Design Model/SAD de Elaboration It-1 observados persisted, mid-phase) — the plan names evidence, not production.

| Orden | Trabajo (etapa del proceso de Elaboration) | Propietario | Produce |
|---|---|---|---|
| 1 | Especificación completa de los 12 UC — cobertura ≥ 80 % con flujos alternativos y precondiciones, umbral NFR idénticos a los declarados; V3 de los UC volátiles (2026-12-10) fijó 8 contratos que el SAD/Design Model consumen | System Analyst + Requirements Specifier + UI Designer (storyboard bajo CON-030) | Use-Case Model, Supplementary Specification, Design Model (storyboard) |
| 2 | Línea base de arquitectura: seis vistas incrustadas, ocho ADR (ADR-001..ADR-008), mecanismos de diseño de ADR-007, re-partición por eje de cambio (ADR-006) | Software Architect | Software Architecture Document |
| 3 | Design Model con clases análisis/diseño, frontera y navegación (4 pantallas derivadas sancionadas), esquema físico inline TBL-001..TBL-005, INT-NNN del Designer | Designer, Database Designer, UI Designer | Design Model |
| 4 | Arquitectura ejecutable contra sustitutos (emisor OIDC de prueba, directorio LDAP de prueba, CON-027); Architecture Build en CI (CON-022); Code Reviewer en el mecanismo; Baseline Gate del Architect | Implementer, Integrator, Code Reviewer, Software Architect | Implementation Model (in the SCM), Review Record |
| 5 | Prueba de arquitectura: casos de UC volátiles (flujos A1..A3 de UC-001, CON-006, CON-008, R001); navegadores reales con la red realmente cortada; ideas de prueba y cobertura; Test Evaluation Summary publica el veredicto de fase: R003 EVITADO o reclasificado con evidencia | Test Designer, Tester, Test Analyst, Test Manager | Test Case, Test Evaluation Summary |
| 6 | Relevo de los dos Menores de REV-04: `Development Case#F2` (Process Engineer) y `Test Evaluation Summary#F7` (Test Manager) — sin precedencia entre sí, artefactos distintos (REV-04, tres veces declarado) | Process Engineer, Test Manager | Development Case, Test Evaluation Summary |
| 7 | Reappraisal del Risk List (persisted this turn — 5 riesgos, 0 bandas movidas sin evidencia; mitigación de R001/R003 → sustituto LDAP CON-027, navegadores reales CON-025; los dos extremos de R001 cleared SUSPECT) | Project Manager | Risk List |
| 8 | Convocatoria LCA: lente técnica → lente de negocio → lente de gestión → coordinación, midiendo lo medido; cola R005 registrada al ocurrir | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record LCA |

**Regla operativa de REV-04, vigente para E1:** cada criterio se mide contra el estado del día (tree, tracker, build) no contra listas heredadas. El Iteration Assessment del cierre registra el gasto medido de la fase (dos relojes, jamás sumados): pronostica E2/Construction desde el Inception-cerrado (54.951.951 tokens, 3:50:29, 70 agent runs) — per-iteration figures never quoted (DC §8.1). Sin caja: no box. No cut, no deferral of declared scope against an estimate.

## Resources

El perfil de roles por fase sale del proceso del Development Case (fases y etapas del IARI DEVELOPMENT PROCESS, con las inactividades registradas: BusinessProcessAnalyst y CapsuleDesigner no trabajan en este proyecto).

```plantuml
@startuml PortalRoleProfileRoadmap
title Perfil de roles por ciclo — los roles del proceso se abren fase a fase; ninguno se asigna antes de su fase
left to right direction
skinparam packageStyle rectangle

package "Inception (It-1..It-4)" {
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

note bottom of ProjectManager
  Inception It-4: los únicos tramos de producción son los del Software
  Architect (SAD#F4 y SAD#F5, mismo turno y artefacto) y el del Test
  Manager (TES#F4, en paralelo). El Project Manager mantiene el registro
  de riesgos y el plan; el custodio de trazas del SystemAnalyst declara
  vigente la arista nueva después de publicada — no la publica.
  Sin Implementer ni Tester en Inception (Test a intensidad Low, Plan
  de Pruebas sin disparador; el trabajo SCM de la fase lo ejecuta el
  Integrator). 0/6 disparadores opcionales disparados — la re-evaluación
  por iteración los mantiene en cero.
end note
@enduml
```

- Inception It-4: los roles de la cadena crítica y de los tramos listados en Plan and Milestones. Sin Implementer: el trabajo de SCM de Inception lo ejecuta el Integrator (etapa Acondicionamiento del entorno de build); el Implementer entra en Elaboration (arquitectura ejecutable). Sin Tester: la fase de Test de Inception trabaja a intensidad Low con el Test Manager (el Plan de Pruebas no disparó — el alcance de pruebas de cada iteración lo fija el plan); Test Designer y Tester entran en Elaboration. Sin Deployment Manager ni Configuration Manager como tramos de It-4: sus documentos (`docs/DEPLOYMENT_STRATEGY.md`, `docs/BRANCHING_STRATEGY.md`) quedaron en línea base en It-1 — sus roles vuelven en Elaboration y Construction conforme al proceso.
- Elaboration y Construction: los roles de la secuencia del proceso en cada fase (Elaboration añade Requirements Specifier, UI Designer, Designer, Implementer, Code Reviewer y la cadena de Test; Construction añade Technical Writer; el Database Designer solo entra si el disparador del Modelo de Datos salta en su re-evaluación por iteración — re-evaluated en It-3 y sin salto: 0/6 disparadores opcionales disparados).
- No hay sizing: el único reloj del proyecto es el gasto de agente medido en tokens y tiempo transcurrido por fase cerrada, y los días de cola humanos de cada puerta (R005) — ambos se registran al ocurrir, nunca se presupuestan (CON-023), jamás en unidades de equipo humano.

## Use Cases and Scenarios Addressed

La iteración analiza la totalidad del alcance declarado — el conjunto seleccionado es la lista completa. Los 12 CU quedaron detallados o encuestados en It-1; It-4 no modifica tratamiento ni frontera: la corrección de `Iteration Plan#F2` (REV-03) retiró el valor de volatilidad de las filas — el valor de cada CU se lee en la columna única del Use-Case Model: UC-011 High y UC-012 Low entre ellas; este plan no reproduce valor alguno con motivo propio, nombra el tratamiento y remite a la fuente.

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

### Criterios de salida propios de Inception It-4

1. Los 3 hallazgos del ledger REV-03 quedan corregidos en artefacto por su propietario y en la única precedencia consolidada: los dos del SAD (orden 1 y orden 2) en el mismo turno del Software Architect; el del TES (orden 3) en paralelo — ninguno depende de una decisión del stakeholder.
2. El Software Architect publica la fila de NFR-002 en la tabla Traceability del SAD — NFR-002 en `Traces From`, Link Type `Derives` — y registra la arista en el grafo para que el árbol la imprima; en el mismo movimiento comprueba que las filas de `Traces From` cubren los tres NFR declarados.
3. El System Analyst, como custodio de trazas, declara vigente la arista nueva después de publicada — no la publica (único propietario de la acción: el Software Architect).
4. El Test Manager reescribe las señales SCM del TES sobre el estado medido — Issue #2 cerrado con `cr:complete` y cero abiertas; run 48513561171, `success` sobre `9b0d4c9f` en `main` —, retira los dos runs superados sin conservarlos como referencia y contrasta la fila con el Change Request § Decisions and Status antes de publicar.
5. La cuarta convocatoria de la puerta LCO verifica cada cierre contra el estado medido — el grafo de trazas y el estado del SCM del día —, reconcilia los 3 hallazgos uno a uno y se pronuncia sobre LCO-2 y LCO-8: el objetivo es que se lean en MET y sancione el cierre de la fase — si rehúsa, el remedio declarado es otra iteración (CON-032), nunca recorte de alcance ni aumento de paralelismo.
6. El Project Manager registra el Plan de It-4 y la Lista de Riesgos como insumo de la evaluación de cierre, con el gasto de agente medido (tokens + tiempo) y los días de cola de la cuarta convocatoria, cada reloj aparte (CON-023).
