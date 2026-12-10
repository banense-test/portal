## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — plan de E1 vigente para la convocatoria de fin de iteración de Elaboration; el plan fino de E2 se compone en la transición, no en este turno (PLAN-HORIZON — no planifica más allá del horizonte) |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Iteration Objectives
Los cuatro objetivos de Elaboration y sus rutas de evidencia — el plan de fase armado por E1; la convocatoria LCA mide, no redeclara. La hoja de ruta de iteraciones y el plan fino de la iteración viven en Plan and Milestones; el plan se compone desde el gasto medido de la fase cerrada (Inception: 54.951.951 tokens, 3:50:29, 70 llamadas de agente — la única base de pronóstico, CON-023), no desde una cuota supuesta.

```plantuml
@startuml PortalE1_ObjectivesActivity
title E1 (Elaboration It-1) - los cuatro objetivos de fase y sus rutas de evidencia
start
:El plan de E1 persiste este artefacto y nombra la evidencia;
note right
  E1 corre ya por el proceso IARI de la fase (UCM, SupS,
  Design Model, SAD, arquitectura ejutable y prueba
  de arquitectura): la carga esta en marcha al tiempo de
  escritura; el plan no abre etapa alguna nueva.
end note
fork
  :Arquitectura establecida como linea base;
note right
  Los ocho ADR vigentes (ADR-001 a ADR-008); la vista de
  casos de uso prioriza las fases de validacion y consume
  la columna de Volatilidad del Use-Case Model (fuente unica).
end note
fork again
  :Arquitectura ejecutable contra los sustitutos;
note right
  Implementer contra el emisor OIDC de prueba y el directorio
  LDAP de prueba (CON-027); Integrator ejecuta la Architecture
  Build (CON-022); Software Architect en la Baseline Gate.
end note
fork again
  :Retiro de R001 y R003 via la ejecucion de prueba;
note right
  Casos del flujo A1 de UC-001 (Test Designer); Chrome y Edge
  reales con la red realmente cortada (Tester, CON-025); R001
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
  de Elaboration (Evaluation Criteria); opcionales: cero de seis
  disparadores disparados (Development Case). Sin caja de tokens
  (CON-023).
end note
stop
@enduml
```

La ruta empírica de R001 y R003 no abre una prueba de concepto paralela: el oráculo del Development Case (re-evaluado en Elaboration It-1 — cero de seis disparadores opcionales disparados) confirma que la ejecución de prueba de arquitectura ya porta el banco de ensayo que la condición §5.2 demandaría (emisor OIDC de prueba, sustituto LDAP con entradas vacías declaradas, navegadores reales con la red realmente cortada; el mecanismo de FR-013 llega fijado por ADR-007, no abierto a decisión). El plan fino de E2 se compone en la transición — no aquí.
## Plan and Milestones
Secuencia de hitos a lo largo del proyecto — LCO cierra Inception, LCA cierra Elaboration, IOC cierra Construction, PR cierra Transition. La fase de Inception quedó cerrada y sancionada (REV-04: Go); su gasto medido (54.951.951 tokens, 3:50:29, 70 llamadas) es la única base del pronóstico (CON-023).

```plantuml
@startgantt PortalRoadmapUnanchored
title Hoja de ruta del ciclo 4+2+3+1 (re-basado tras cerrar la fase Inception) - las barras marcan orden, no calendario

-- Inception --
[It-1: linea base - REV-01: 10 hallazgos, sancion denegada] lasts 1 day
[It-2: correccion REV-01 - REV-02: 7 abiertos, sancion denegada] lasts 1 day
[It-3: siete correcciones de citation and custody - the gate found 3 new ones by measuring the real state] lasts 1 day
[It-3b: ...] lasts 1 day
[It-4: corrección y cierre de los tres hallazgos de REV-03 - orden del stakeholder] lasts 1 day
[Puerta humana LCO: SANCIONADA, Go - cola 0,49 / 0,03 / 0,17 / 0,02 dias] lasts 1 day
[Puerta humana LCO: SANCIONADA, Go - cola 0,49 / 0,03 / 0,17 / 0,02 dias] is colored in #D5E8D4
-- Elaboration --
[E1: sustitutos OIDC/LDAP, prueba de arquitectura (R001, R003), detalle de los 12 UC] lasts 1 day
[E2: arquitectura ejecutable + validacion humana CON-027 de Infraestructura y RRHH] lasts 1 day
[Puerta humana LCA - cola registrada al ocurrir (R005), nunca pronosticada] lasts 1 day
[Puerta humana LCA - cola registrada al ocurrir (R005), nunca pronosticada] is colored in #F8CBAD
-- Construction --
[C1: fichajes - UC-001..UC-005, flujo A1 + idempotencia (AC-001, AC-005)] lasts 1 day
[C2: noticias - UC-006..UC-010, ciclo completo + auditoría (AC-002)] lasts 1 day
[C3: directorio - UC-011, UC-012 + rendimiento NFR-001/002 (AC-003)] lasts 1 day
[Puerta humana IOC] lasts 1 day
[Puerta humana IOC] is colored in #F8CBAD
-- Transition --
[T1: despliegue en producción, aceptación y cierre] lasts 1 day
[Puerta humana PR - una sola pregunta al stakeholder] lasts 1 day
[Puerta humana PR - una sola pregunta al stakeholder] is colored in #F8CBAD

note bottom
  AC-004 y BG-003 no esperan ninguna puerta: resultado de negocio posterior,
  medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera
  del proyecto (decision del stakeholder, 1a convocatoria LCO).
  La comprobacion de BG-001 es verificación retrospectiva fuera del proyecto,
  una vez entregado (decision del stakeholder, 2a convocatoria; el riesgo es R004,
  transferida a STK-001). Puertas humanas (salmón): días de cola REGISTRADOS al
  ocurrir, nunca pronosticados (R005 - serie Inception: 0,49 / 0,03 / 0,17 / 0,02
  días; la de la LCA se registra al ocurrir). Igual duración de barras = orden y
  frontera de fase: CON-023 prohibe inventar duraciones por tramo.
end note
@endgantt
```

### Hoja de ruta gruesa: secuencia de iteraciones y puertas humanas

- **Total: 10 iteraciones (4+2+3+1)** — dentro de la regla 6±3. Inception cerró en cuatro iteraciones: la cuarta sancionó el hito (REV-04 Go — 0 Críticos, 0 Mayores, tres Menores de cita sin consumidor). La carga de la fase de Elaboration corre ya por el proceso; el plan fino de E2 se compone en la transición, no antes — el plan fino no se planifica más allá del horizonte. El remedio si la puerta LCA rehúsa es otra iteración (CON-032), nunca recorte de alcance declarado ni aumento de paralelismo.
- Regla del perfil de goma aplicada al recuento (no al gasto): 4 en Inception consumidos (tres convocatorias reabiertas más la de cierre); 2 en Elaboration porque la arquitectura is the only new technical front (OIDC + LDAP con sustitutos y el flujo A1 de UC-001); 3 en Construction por tres familias de CU con un ciclo de vida estable cada una; 1 in Transition because the deployment is Infraestructura's and there is no user training.
- La comprobación de BG-001 es verificación retrospectiva del stakeholder, fuera del proyecto y una vez entregado (R004, transferida a STK-001): ninguna etapa del ciclo de vida la alberga.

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
:Cargar baseline de Inception It-4 (REV-04 Go: 36 roots, 107 nodes, cero SUSPECT);
:Reappraisal del registro de riesgos (sin banda movida sin evidencia: LCA la emite);
:Limpiar las 2 marcas SUSPECT sobre el extremo R001 (UC-004 y UC-011, la dependencia sostiene);
fork
  |#D5E8D4|Requirements|
  :System Analyst: especificación completa de los 12 UC (V3);
  :Requirements Specifier: umbral NFR declarados;
  :User Interface Designer: storyboard bajo CON-030;
fork again
  |#D5E8D4|AnalysisDesign|
  :Software Architect: linea base (8 ADR y 6 vistas);
  :Designer: Design Model;
  :Database Designer: esquema físico inline;
  :User Interface Designer: frontera y mapa de navegacion;
fork again
  |#D5E8D4|Implementation|
  :Implementer: arquitectura ejecutable contra sustitutos (CON-027);
  :Integrator: Architecture Build (CON-022);
  :Code Reviewer: mecanismo arquitectónico evolutivo;
  :Software Architect: Baseline Gate;
fork again
  |#D5E8D4|Test|
  :Test Designer: casos UC volátiles (flujos A1..A3, CON-006, CON-008, R001);
  :Tester: navegadores reales con la red cortada (CON-025);
  :Test Analyst: ideas de prueba y cobertura;
fork again
  |#D5E8D4|RelevoMenores|
  :Process Engineer: Development Case#F2 en su turno;
  :Test Manager: Test Evaluation Summary#F5 en su turno;
end fork
|#LightBlue|ProjectManager|
if (la puerta LCA sanciona?) then (si)
  :Registrar el gasto medido de la fase al ocurrir;
else (no)
  :It-E3: el remedio declarado por CON-032;
endif
:Componer el plan fino de E2 en la transición, no antes;
note right
  Sin caja de tokens (CON-023): no hay cifra de gasto por tramo -
  el gasto se registra al ocurrir, en la Iteration Assessment del cierre.
  El remedio si la puerta rehusa: otra iteración (CON-032), nunca
  recorte de alcance declarado ni aumento de paralelismo.
end note
stop
@enduml
```

### Tramos y propietarios de E1 (instancia del proceso del Development Case, orden del IARI DEVELOPMENT PROCESS de Elaboration)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record, dueños de ese estado; esta tabla no declara ninguno. La carga de E1 corre ya por el proceso; el plan nombra la evidencia, no la producción.

| Orden | Trabajo (etapa del proceso de Elaboration) | Propietario | Produce |
|---|---|---|---|
| 1 | Especificación completa de los 12 UC — cobertura ≥ 80 % con flujos alternativos y precondiciones; umbrales NFR idénticos a los declarados; la V3 de los UC volátiles (2026-12-10) fijó ocho contratos que el SAD y el Design Model consumen | System Analyst + Requirements Specifier + UI Designer (storyboard bajo CON-030) | Use-Case Model, Supplementary Specification |
| 1 | Storyboard de UC bajo la autoridad visual de CON-030; las cuatro pantallas derivadas ya sancionadas permanecen como modeladas | User Interface Designer | Design Model (storyboard) |
| 2 | Línea base de arquitectura: seis vistas incrustadas, ocho ADR (ADR-001 a ADR-008), mecanismos de diseño (ADR-007), re-partición por eje de cambio (ADR-006) | Software Architect | Software Architecture Document |
| 3 | Design Model: clases de análisis y diseño, clases de frontera y mapa de navegación (las cuatro pantallas derivadas ya sancionadas), esquema físico inline TBL-001 a TBL-005, numeración INT-NNN | Designer, Database Designer, UI Designer | Design Model |
| 4 | Arquitectura ejecutable contra los sustitutos (emisor OIDC de prueba, directorio LDAP de prueba con entradas vacías declaradas, CON-027); Architecture Build en la CI (CON-022); revisión del mecanismo arquitectónico evolutivo; Baseline Gate | Implementer, Integrator, Code Reviewer, Software Architect | Implementation Model (SCM), Review Record |
| 5 | Prueba de arquitectura: casos de los UC volátiles (flujos A1 a A3 de UC-001, CON-006, CON-008, R001); navegadores reales con la red realmente cortada (CON-025); ideas de prueba y cobertura; el Test Evaluation Summary publica el veredicto: R003 EVITADO o reclasificado con evidencia | Test Designer, Tester, Test Analyst, Test Manager | Test Case, Test Evaluation Summary |
| 6 | Relevo de los dos Menores de REV-04, corregidos en el turno de cada propietario y sin precedencia entre sí | Process Engineer (`Development Case#F2`), Test Manager (`Test Evaluation Summary#F5`) | Development Case, Test Evaluation Summary |
| 7 | Reappraisal del Risk List — cinco riesgos, ninguna banda movida sin evidencia; mitigación de R001 y R003 anclada en el sustentáculo LDAP (CON-027) y en navegadores reales con la red realmente cortada (CON-025); los dos extremos SUSPECT de R001 declarados vigentes | Project Manager | Risk List |
| 8 | Convocatoria LCA: midiendo lo medido — árbol de trazas, tracker, build, R001 y R003 contra la evidencia de la prueba ejecutada, cola R005 registrada al ocurrir | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record LCA |

**Regla operativa de REV-04, vigente para la LCA:** cada criterio se mide contra el estado del día (árbol de trazas, tracker, build), no contra la lista heredada. La Iteration Assessment del cierre registra el gasto medido de la fase (dos relojes, jamás sumados) y pronostica la fase siguiente desde lo medido, a nivel de fase — ninguna cifra por iteración, ninguna caja (CON-023), ningún recorte ni aplazamiento de alcance declarado contra estimación (CON-032).

## Resources
El perfil de roles por fase sale del proceso del Development Case (etapas del IARI DEVELOPMENT PROCESS de Elaboration, con las inactividades registradas: BusinessProcessAnalyst y CapsuleDesigner no trabajan en este proyecto).

```plantuml
@startuml PortalE1_RoleProfile
title Perfil de roles de Elaboration - los roles que el proceso de la fase abre, con inactividades registradas
skinparam shadowing false
skinparam packageStyle rectangle

package "Activos en Elaboration (proceso IARI de la fase)" {
  [SystemAnalyst]
  [RequirementsSpecifier]
  [UserInterfaceDesigner]
  [SoftwareArchitect]
  [Designer]
  [DatabaseDesigner]
  [Implementer]
  [Integrator]
  [CodeReviewer]
  [TestManager]
  [TestDesigner]
  [Tester]
  [TestAnalyst]
  [ConfigurationManager]
  [ChangeControlManager]
  [ProjectManager]
  [Reviewer]
  [BusinessReviewer]
  [ManagementReviewer]
  [ReviewCoordinator]
}
package "Inactivos en todo el proyecto" #EEEEEE {
  [BusinessProcessAnalyst]
  [CapsuleDesigner]
}
[DatabaseDesigner] ..> [Designer] : dato inline en el Design Model
[Integrator] ..> [Implementer] : build CON-022
[CodeReviewer] ..> [Implementer] : mecanismo evolutivo
[ProjectManager] ..> [ReviewCoordinator] : plan y riesgos a la puerta

note bottom of BusinessProcessAnalyst
  Inactivos por veredicto registrado (Development Case):
  Business Modeling sin disparo (proceso no dirigido por
  proceso de negocio, DC 4) y Capsule Designer sin trabajo
  (sistema no en tiempo real, DC 10). Ninguno de los seis
  disparadores opcionales salta en Elaboration It-1
  (0 de 6): PoC y Modelo de Despliegue re-evaluados sin
  salto; el resto sin disparo en todas las fases.
end note
@enduml
```

- **Sin sizing, jamás en unidades de equipo humano:** el único reloj del proyecto es el gasto de agente medido en tokens y tiempo transcurrido por fase cerrada, y los días de cola humana de cada puerta (R005) — ambos se registran al ocurrir, nunca se presupuestan (CON-023), jamás en persona-semana, persona-día ni cualquier otra unidad de equipo humano. El pronóstico de la fase parte del único real medido: Inception cerrada (54.951.951 tokens, 3:50:29, 70 llamadas) — pronóstico del ya medido, no estimación nueva.
- **La cola humana no es un tramo planificable:** la validación humana contra el Keycloak y el AD reales (CON-027) corre fuera del plan del equipo (Infraestructura con RRHH, antes del cierre de la fase); si retrasa el hito, el remedio declarado es otra iteración (CON-032) — la cola se registra al ocurrir (R005), nunca se acota ni se pronostica.
- **Roles por etapa de E1** — la tabla de tramos vive en Plan and Milestones; los roles fuera de fase no trabajan aquí: el plan no nombra trabajo que el proceso no corre en la fase.
## Use Cases and Scenarios Addressed
La iteración analiza la totalidad del alcance declarado — el conjunto seleccionado es la lista completa de 12 UC. La especificación completa de Elaboration (objetivo ≥ 80 % de detalle por UC) corre ya por el proceso; la columna Volatilidad del Use-Case Model es fuente única — este plan nombra solo el tratamiento y remite a la fuente, sin reproducir valor con motivo propio (corrección `Iteration Plan#F2` de REV-03):

| CU | Nombre | Fuente | Tratamiento en E1 |
|---|---|---|---|
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Detalle completo — flujo principal + A1 offline + A2 duplicado + A3 par incompleto; ancla de la prueba de arquitectura (R003, AC-005) |
| UC-002 | Consultar histórico mensual propio | FR-002 | Detalle completo (V3 de 2026-12-10) — realización por COMP-002 |
| UC-003 | Consultar fichajes de todos los empleados | FR-003 | Detalle completo (V3) — realización por COMP-002 |
| UC-004 | Exportar informe mensual CSV | FR-004 | Detalle completo (V3) — tres alternativas nuevas; realización por COMP-002; superficie de R001 (extremo declarado vigente) |
| UC-005 | Corregir o insertar fichaje | FR-005 | Detalle completo (V3) — régimen CON-008; realización por COMP-002 con rastro de COMP-006 |
| UC-006 | Leer noticias | FR-006 | Detalle en curso — realización por COMP-003 |
| UC-007 | Publicar noticia | FR-007 | Detalle en curso — realización por COMP-003 |
| UC-008 | Editar noticia | FR-008 | Detalle en curso — realización por COMP-003 |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo (invariante global CON-009) — realización por COMP-003 |
| UC-010 | Destacar noticia | FR-010 | Detalle en curso — misma invariante CON-009 |
| UC-011 | Buscar empleados en el directorio | FR-011 | Detalle completo (V3) — realización por COMP-004; superficie de R001 (extremo declarado vigente) |
| UC-012 | Asignar categoría del trabajador | FR-012 | Detalle en curso — realización por COMP-007 |

La frontera se conserva del detalle de Inception: UC-001 y UC-009 son los dos CU arquitectónicamente significativos; los diez restantes reciben su detalle completo en E1 (cobertura ≥ 80 %, objetivo de fase). Los ocho contratos V3 del System Analyst (2026-12-10) aterrizan en las responsabilidades de contrato vigentes del SAD y del Design Model — el blanco de la validación empírica de R001 y R003.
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

### Cobertura de los criterios de aceptación declarados (AC-001 a AC-005)

| AC | Evidencia que lo cierra | Producción iterativa |
|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo — demostración del sistema desplegado | Construction C1 (ejecutable + test) y verificación final en Transition T1 |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica — demostración en el sistema desplegado | Construction C2 (ejecutable + test) y Transition T1 |
| AC-003 | Cualquier empleado encuentra el teléfono o el email de un compañero en el directorio en menos de 10 s — medición en el sistema desplegado | Construction C3 (rendimiento + test) y Transition T1 |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación previa — no es compuerta de ningún hito del proyecto: resultado de negocio post-proyecto, medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera del proyecto; el hito PR se cierra sin esperar la ventana de 3 meses (decisión del stakeholder en la 1ª convocatoria LCO) | Fuera del ciclo de vida — ventana posterior a la entrega (CON-028); se registra en la revisión del hito PR como seguimiento de negocio |
| AC-005 | Un fichaje con la red caída hasta 5 min no se pierde, con la hora exacta de la pulsación y sin duplicados — test de integración del flujo A1 contra navegador real (R003) | Elaboration E1 (prueba de arquitectura: navegador real con red cortada, mecanismo diseñado por ADR-007) y Construction C1 (cobertura de test); verificación final en Transition T1 |

BG-003 comparte el destino de AC-004 (medición por STK-002 fuera del proyecto). BG-001: su comprobación es verificación retrospectiva del stakeholder, fuera de este proyecto y una vez entregado (decisión en la 2ª convocatoria; el riesgo es R004, transferida a STK-001) — ninguna etapa del ciclo de vida la alberga. BG-002 (criterio operable dentro del ciclo) conserva su lugar en el Vision, no en este plan.

### Criterios de salida propios de Elaboration E1

1. **Cobertura de especificación ≥ 80 % del Use-Case Model** — los 12 UC con sus flujos principales, alternativos y precondiciones; ningún umbral NFR distinto de los declarados (NFR-001 y NFR-002 como objetivos vividos por el empleado, NFR-003 como lista cerrada de auditoría).
2. **El SAD pasa de candidato a línea base** — seis vistas incrustadas, ocho ADR vigentes (ADR-001 a ADR-008), partición por eje de cambio consolidada (ADR-006), mecanismos de diseño (ADR-007) y la arista NFR-002 → COMP-002 vigente en tabla y grafo.
3. **Arquitectura ejecutable construida contra los sustitutos** (CON-027) y Architecture Build en la CI (CON-022); revisión del mecanismo arquitectónico evolutivo del Code Reviewer en el Review Record y Baseline Gate del Software Architect superadas.
4. **Prueba de arquitectura ejecutada con productos reales** — navegadores Chrome y Edge reales y red corporativa realmente cortada (CON-025); sustituto LDAP con entradas vacías declaradas (CON-027, superficie de R001). El Test Evaluation Summary registra el veredicto: R003 EVITADO o reclasificado con evidencia — la puerta LCA lo juzga.
5. **Ningún UC sin realizar el flujo que define** — las doce realizaciones UC → COMP limpias en el árbol de trazas, sin SUSPECT ni UNKNOWN; las aristas del bloque volátil (CON-004 a CON-008 → COMP-002) registradas.
6. **Los dos Menores de REV-04 corregidos en el turno de su propietario** — `Test Evaluation Summary#F5` (Test Manager) y `Development Case#F2` (Process Engineer), verificados en contenido; ninguno retiene el hito.
7. **Registro del gasto medido de la fase** en la Iteration Assessment del cierre — dos relojes aparte (tokens y tiempo transcurrido del agente; cola humana de la LCA registrada al ocurrir, jamás pronosticada — CON-023).

**Regla operativa de REV-04, vigente para la LCA:** cada criterio se mide contra el estado del día (árbol de trazas, tracker, build), no contra la lista heredada. Los AC-001 a AC-005 no son compuertas de Elaboration; su cobertura vive en la tabla de arriba. Sin caja de tokens (CON-023); el remedio si la puerta rehúsa es otra iteración (CON-032) — nunca recorte de alcance declarado ni aumento de paralelismo.

