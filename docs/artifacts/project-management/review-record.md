## Document Control
### Reviewer lens
<!-- review: Inception I3 -->

- **Phase:** Inception
- **Status:** Revisión de hito de la iteración 3 de Inception — lente técnica, disposición Approved with Changes; 2 Major abiertos y 1 Minor
- **Milestone Target:** LCO — no alcanzado; este registro no declara cerrado ningún hito ni ninguna iteración

### Business Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / BusinessReviewer -->

- **Phase:** Inception
- **Status:** Revisión de la lente de negocio emitida — esta lente no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado; el veredicto del hito lo emite el ReviewCoordinator
- **Iteración y ciclo:** Inception, iteración 1, ciclo 1
- **Lente:** Business Reviewer — veredicto de aplicabilidad de Business Modeling y, si aplica, auditoría de sus artefactos
- **Tipo de revisión:** Revisión de hito (LCO) por el criterio de aplicabilidad de disciplina, tras leer la clasificación §4 registrada y las cuatro fuentes donde Business Modeling dejaría rastro
- **Artefactos revisados desde esta lente:** Development Case, Vision, Use-Case Model, Supplementary Specification — más la clasificación de disciplina registrada por el Process Engineer
- **Veredicto de esta lente:** BR-OK-INACTIVE — disciplina no aplicable, sin hallazgos
- **Hallazgos de esta lente en esta iteración:** 0 Critical, 0 Major, 0 Minor, 0 Info

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

- **Phase:** Inception
- **Status:** Revisión de hito LCO emitida — sanción de avance NO concedida; este documento no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado
- **Iteración y ciclo:** Inception, iteración 2, ciclo 1
- **Lente:** Management Reviewer — punto de revisión de hito: ¿satisfacen los artefactos las condiciones de salida de la fase?
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Dentro de ella se sostienen el Project Approval Review y el Project Planning Review: la pregunta de aprobación es la que esta lente plantea al stakeholder y su respuesta es el registro
- **Artefactos revisados:** los 11 persistidos — Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment y este Review Record
- **Evidencia de grafo consultada:** `model_get_downstream(NFR-002)` —dos aristas, hacia COMP-006 y COMP-001—, `model_query_traces(UC-001, Realizes)` —la arista de COMP-004 con su marca de sospecha— y la cadena descendente de COMP-004
- **Veredicto de esta lente:** Go condicional — con la sanción del stakeholder no concedida
- **Stakeholder confirmation: CONFIRMED** — concedida en la iteración 1 y no reabierta: el alcance no ha cambiado
- **Stakeholder sanction: REFUSED**
- **Hallazgos de esta lente en esta iteración:** 1 Major abierto, 0 Minor abierto; 2 cerrados en esta iteración (1 Major, 1 Minor)

### Review Coordinator lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

- **Phase:** Inception
- **Status:** Consolidación del hito emitida — veredicto LCO NO ALCANZADO; este documento no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado
- **Iteración y ciclo:** Inception, iteración 2, ciclo 1
- **Lente:** Review Coordinator — consolidación del ledger, de la cadencia y de la efectividad; no evalúa la calidad de los artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Dentro de él se sostienen el Project Approval Review y el Project Planning Review, que no se calendarizan como eventos separados ni como ítem de trabajo de otro rol
- **Lentes que ejecutaron esta revisión:** Technical/Reviewer, Business/BusinessReviewer, Management/ManagementReviewer — las tres convocadas ejecutaron y sus hallazgos constan en sus propios bloques
- **Lentes inactivas:** ninguna de las tres convocadas quedó inactiva
- **Artefactos revisados:** 11 de 11 persistidos — cobertura 100 %
- **Hallazgos del hito (iteraciones 1 y 2):** 0 Critical, 4 Major, 5 Minor, 0 Info — 9 emitidos, 6 cerrados en esta iteración, 3 abiertos (2 Major, 1 Minor)
- **Stakeholder sanction: REFUSED**
- **Stakeholder confirmation: CONFIRMED**
- **Veredicto de este documento:** LCO NO ALCANZADO — auto-iteración de la fase requerida

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I3 -->

**Tipo de revisión:** revisión de hito LCO, lente técnica — la tercera de esta fase. **Fecha de trabajo:** 2026-12-03. **Rol:** Reviewer.

**Los artefactos revisados, y el criterio con el que cada uno se evaluó.** Los once artefactos persistidos se revisaron contra el contenido que tienen hoy. La lista de comprobaciones se calibra por tipo de artefacto: a la arquitectura se le pide integridad estructural y coherencia con las decisiones que declara; a los requisitos, que cada elemento trace a algo declarado y que los mecanismos transversales no se modelen como casos de uso; a los planes y evaluaciones, que no declaren un estado que su dueño no sostiene y que no fijen una cifra que nadie midió.

| Artefacto | Qué se le exige en esta lente |
|---|---|
| Software Architecture Document | Cada subsistema por el área de cambio que encapsula; las decisiones coherentes con las tablas que las resumen; la topología declarada respetada; toda arista de traza confirmada contra el componente de hoy |
| Use-Case Model | Cada caso de uso anclado a un requisito declarado; ningún mecanismo transversal como caso de uso; un caso de uso por proceso multi-actor; ninguna arista en sospecha al cierre de fase |
| Supplementary Specification | Umbrales solo los declarados; ausencias declaradas como ausencias; los mecanismos transversales aquí y no como casos de uso; toda restricción citable por identificador |
| Iteration Plan | Ninguna etapa fuera de fase; ningún tamaño en una unidad que este sistema no mide; ninguna fecha proyectada; ninguna afirmación sobre el estado de un elemento ajeno; una sola versión vigente del propio plan |
| Test Evaluation Summary | Nada declarado verificado sin ejecución; un objeto de prueba por requisito declarado; ninguna cifra inventada; lo que afirma de otros artefactos y de la CI, vigente |
| Development Case | Solo deltas; ningún CORE reasignado ni omitido; los seis OPTIONAL auditados contra su condición; la política de medición igual a la línea base |
| Risk List | Bandas derivadas del producto y no elegidas; toda evitación nombrando la etapa que retira la causa; `Traza hacia` solo para `DependsOn` |
| Change Request | Una issue por CR; el estado declarado igual al del tracker; ninguna CR abierta que retenga el hito |
| Vision · Iteration Assessment | Fuera de la cadena de traza: se lee que no declaren verificado lo que nadie midió y que no conviertan una ausencia en una cifra |
| SCM | Sin pull requests abiertas que disponer; sin trabajo de otra fase; CI en verde sobre `main` |

**El árbol de traza contra el que se contrastó.** `get_trace_chain(rootLevel="Business")` — 41 raíces, 131 nodos — y `get_trace_chain(rootLevel="Logical")` — 6 raíces, 23 nodos —, más `model_query_traces(COMP-004, upstream)` para el estado de las cuatro aristas `Realizes` que retuvieron la puerta en la iteración anterior. La regla aplicada: un `FR-NNN` o `UC-NNN` que quede «LEAF» es un requisito que nada realiza, y una arista «SUSPECT → rol» es un cambio que su dueño no ha revisado. Ninguna de las dos condiciones se da hoy. Que un componente o una tabla queden como hoja no es defecto: lo son por naturaleza.

**Criterio de severidad.** Cada defecto se registró con el criterio que cumple, y el sistema fijó de ahí su severidad y si el artefacto necesita rework. No se eligió ningún nivel por impresión.

#### Fuera de esta lente

No se revisan aquí los juicios que pertenecen a otra lente: la clasificación de riesgos y la adecuación de la escala, la cobertura de las familias de Business Modeling, la conformidad del proceso consigo mismo y la consolidación del veredicto de hito. Cada una tiene su revisión en este mismo documento y esta lente no la sustituye ni la contradice.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Punto de revisión:** LCO, Inception iteración 2. **Lente:** de negocio. **Pregunta que responde:** ¿debía ejecutarse la disciplina de Business Modeling en este proyecto, y su no ejecución deja alguna familia de elemento de negocio sin cubrir?

Una lente de negocio que acepta la inactividad de su propia disciplina leyendo la tabla del Development Case no ha revisado nada. Este bloque comprueba la inactividad contra los hechos del alcance declarado y contra el contenido persistido de los cuatro artefactos donde el modelado de negocio dejaría rastro: Use-Case Model, Vision, Supplementary Specification y Development Case.

**Las siete comprobaciones de esta lente, y qué invalidaría cada una.**

| # | Comprobación | Qué la invalidaría |
|---|---|---|
| 1 | La clasificación §4 registrada dice `isBusinessProcessLed = false` | Que el registro diga lo contrario, que no exista, o que contradiga la prosa del Development Case |
| 2 | El alcance declarado no modela ni reingenieriza un proceso de negocio | Un as-is/to-be, un rediseño de flujo existente, ERP, BPM o fusión de organizaciones entre los hechos declarados |
| 3 | Los casos de uso están anclados a procesos que el stakeholder ya declaró, no descubiertos por modelado | Un caso de uso sin FR declarado del que derive |
| 4 | Cero secciones de negocio en los artefactos que las albergarían | Una sección de casos de uso de negocio, trabajadores o entidades, aunque esté a medias |
| 5 | Ninguna familia de elemento de negocio queda huérfana, ni la rellena otro rol por su cuenta | Un actor de negocio, una regla o una entidad que el proyecto necesita y nadie declara |
| 6 | Las reglas de negocio declaradas conservan identificador, origen, anclaje y condición verificable | Una regla sin dueño, sin anclaje o sin condición comprobable |
| 7 | La ausencia de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Requisitos declarados sin caso de uso que los refine |

**Lo que esta lente no evalúa, y por qué no lo duplica.** No evalúa la forma de los diez casos de uso, ni los umbrales de NFR-001 a NFR-003, ni la arquitectura candidata, ni el plan: son las lentes técnica y de gestión, y sus hallazgos constan ya con dueño en el registro. Tampoco exige realizaciones de caso de uso de negocio, trabajadores ni entidades: pedirlas en Inception sobre una disciplina inactiva sería un defecto de esta lente, no del proyecto.

**Un solapamiento que esta lente evita deliberadamente.** La comprobación de que UC-001, UC-004, UC-008 y UC-009 siguen siendo ciertos contra el COMP-004 corregido es `Use-Case Model#F1`, de la lente técnica, y no se re-registra aquí. Lo único que esta lente verifica de esa corrección es si el anclaje de las reglas de negocio declaradas sobrevive a ella — y sobrevive: `CON-021` y `CON-022` siguen ancladas en los pasos 3 y 4 y en la rama A1 de UC-001, que la corrección de la arquitectura no toca.

**Fuentes leídas antes del veredicto.** El Use-Case Model completo (diagrama, actores, inventario, las cuatro especificaciones y la tabla de trazabilidad), el Vision completo, la Supplementary Specification completa y la clasificación §4 leída del registro del Process Engineer y no de la prosa del Development Case.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Punto de revisión:** LCO, Inception iteración 2. **Lente:** de gestión. **Pregunta:** ¿satisfacen los artefactos, colectivamente, las condiciones para pasar de fase?

La pregunta no es de calidad técnica —esa es la lente Reviewer y sus hallazgos se leen, no se duplican— ni de aplicabilidad de una disciplina —esa es la lente Business Reviewer—. Es la verificación de que el proyecto puede pasar de fase: que el alcance está acordado, que los riesgos están clasificados con magnitud derivada y no elegida, que el plan no promete lo que el registro de riesgos no sostiene ni omite trabajo que el ledger exige, que la arquitectura candidata existe con su tabla de traza completa, y que el stakeholder sanciona. La sanción es la pregunta que esta lente formula y su respuesta es el registro.

**Los cinco criterios de salida LCO, evaluados uno a uno.**

| # | Criterio | Veredicto | Evidencia verificada |
|---|---|---|---|
| LCO-1 | Los stakeholders están de acuerdo en el alcance | **Cumplido** | El stakeholder confirmó el alcance y los objetivos declarados en la iteración 1, y nada en esta iteración los ha movido: los 12 FR se refinan en 10 UC, las exclusiones de la Vision reproducen la lista declarada, y FR-011 y FR-012 quedaron confirmados como requisitos suyos con su marca de derivación retirada. No se re-pregunta lo ya decidido |
| LCO-2 | El proyecto es viable | **Cumplido** | Los sustitutos eliminan la dependencia de los dos sistemas que el equipo no opera (CON-014), de modo que ninguna etapa espera a un sistema ajeno; el stack está declarado y anclado (.NET 10, Razor Pages, PostgreSQL 18); la arquitectura candidata contiene ADR-001 a ADR-005 con sus alternativas descartadas por la restricción que las prohíbe |
| LCO-3 | Los riesgos iniciales están identificados y clasificados | **Cumplido** | Ocho riesgos registrados. Recalculé P × I en los ocho contra la banda declarada: R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6 — coinciden los ocho y ninguna magnitud se eligió a mano. Los cuatro Significant llevan la concesión previa de STK-001 citada literalmente. Cero riesgos de disponibilidad, configuración o propiedad de Keycloak y AD (CON-016). La escala se cita ahora a la línea base IARI, que es la fuente que de verdad la sostiene |
| LCO-4 | Existe roadmap de iteraciones con sus revisiones | **Cumplido con 1 Major abierto** | Siete iteraciones y cuatro revisiones de hito, cada una con criterios de salida propios; cada uno de los cinco AC tiene iteración y evidencia asignadas; ningún ítem lleva tamaño en ninguna unidad y ninguna fecha se proyecta. Defecto: el plan declara el baseline de requisitos preservado porque «ningún hallazgo ni CR lo alcanza», mientras el ledger tiene abierto `Use-Case Model#F1` — ni ítem de trabajo ni criterio de salida lo cierra |
| LCO-5 | Existe arquitectura candidata | **Cumplido** | `model_get_downstream(NFR-002)` devuelve dos aristas —COMP-006 y COMP-001, ambas `Derives`— donde en la iteración anterior devolvía vacío. `SAD#F1` consta cerrado por la lente que lo emitió, con la arista a la vista y no con la promesa de escribirla. NFR-001 y NFR-003 siguen trazando, y el documento ya no asigna iteraciones, que es del plan |

**Cuatro de los cinco criterios se cumplen limpios; el quinto se cumple y el hito no se sanciona.** Lo que retiene la puerta no es un criterio de gestión incumplido sino dos Major abiertos —uno de arquitectura ya corregido y con su arista en el grafo, otro del ledger de casos de uso— más la denegación de sanción del stakeholder. Presentar cuatro de cinco en verde como si el hito estuviera hecho sería confundir el color del cuadro de mando con el veredicto.

```plantuml
@startuml
title Cumplimiento de los criterios de salida LCO — criterio, veredicto y evidencia verificada (Inception iteracion 2)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "LCO-1 · Los stakeholders acuerdan el alcance" as C1 {
  veredicto : CUMPLIDO
  evidencia_1 : el stakeholder confirma alcance y objetivos
  evidencia_2 : 12 FR refinados en 10 UC; CON-023 en espanol
  evidencia_3 : FR-011 y FR-012 confirmados, marca retirada
}

class "LCO-2 · El proyecto es viable" as C2 {
  veredicto : CUMPLIDO
  evidencia_1 : sustitutos eliminan la dependencia de sistemas ajenos (CON-014)
  evidencia_2 : stack declarado y anclado (.NET 10, Razor Pages, PostgreSQL 18)
  evidencia_3 : arquitectura candidata con ADR-001 a ADR-005
}

class "LCO-3 · Riesgos identificados y clasificados" as C3 {
  veredicto : CUMPLIDO — el Minor de esta lente esta cerrado
  evidencia_1 : 8 riesgos; P x I verificado en los 8
  evidencia_2 : 4 Significant con la concesion previa de STK-001
  evidencia_3 : la escala se cita ahora a la linea base IARI
}

class "LCO-4 · Roadmap de iteraciones con sus revisiones" as C4 {
  veredicto : CUMPLIDO con 1 Major nuevo
  evidencia_1 : 7 iteraciones, 4 hitos con criterios propios
  evidencia_2 : AC-001 a AC-005 cada uno con iteracion y evidencia
  defecto : Iteration Plan#F2 — la iteracion no cierra Use-Case Model#F1
}

class "LCO-5 · Arquitectura candidata" as C5 {
  veredicto : CUMPLIDO
  evidencia_1 : NFR-002 traza a COMP-006 y COMP-001, verificado en el grafo
  evidencia_2 : SAD#F1 cerrado por su lente con la arista a la vista
  evidencia_3 : NFR-001 y NFR-003 trazan desde la iteracion 1
}

class "SANCION DEL STAKEHOLDER" as SAN {
  confirmacion_de_alcance : CONFIRMADA
  sancion_de_avance : se vuelve a solicitar en esta revision
  orden_vigente : corregir los Major para poder avanzar fase
}

C1 --> SAN
C2 --> SAN
C3 --> SAN
C4 --> SAN : retiene
C5 --> SAN

note bottom of C4
  Un criterio cumplido con un Major abierto
  que nada cierra no habilita la sancion.
end note

note bottom of SAN
  La sancion es afirmativa y no se presume
  por haber corregido defectos.
end note
@enduml
```

**Procedencia de la autoridad de esta lente.** No es una opinión sobre calidad técnica: es la verificación de que el proyecto puede pasar de fase. Cada afirmación verificable se contrastó contra su dueño real —el ledger de hallazgos para el estado de un hallazgo, el grafo de traza para las aristas, el Risk List para la mitigación, el propio documento para sus identificadores— y ninguna se aceptó por lo que el artefacto dice de sí mismo.

**Check-list aplicada por artefacto de gestión.**

| Artefacto | Qué se comprobó | Resultado |
|---|---|---|
| Vision | Que ninguna cifra cuantitativa carezca de fuente o de marca de suposición; que las exclusiones no se traten como huecos | PASS — BG-001 se declara no verificable por falta de línea base declarada, que es la respuesta correcta: inventarla habría sido el defecto |
| Risk List | Que la magnitud sea la banda de la exposición y no una elección; que la escala tenga fuente localizable; que la aceptación de los Significant conste del stakeholder; que toda evitación nombre la etapa que retira la causa | PASS — ocho de ocho magnitudes correctas, escala ya citada a la línea base IARI, cuatro Significant con la concesión de STK-001, R006 y R007 nombran la etapa Designer — Design Model |
| Iteration Plan | Que ninguna etapa sea trabajo que el proceso no ejecuta en la fase; que ningún ítem lleve tamaño ni ninguna fecha se proyecte; que el plan afirme del riesgo lo mismo que el registro; que el plan no omita trabajo que el ledger exige | FAIL en lo tercero y en lo cuarto — `Iteration Plan#F1` cerrado, `Iteration Plan#F2` abierto |
| Test Evaluation Summary | Que no declare verificado nada que nadie haya ejecutado y que una tasa sobre cero ejecuciones no se presente como cero | PASS — «una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia» |
| Development Case | Que declare solo deltas, que no fije tope de gasto y que no use unidades de equipo humano | PASS — sin tope por CON-009, dos relojes nunca sumados, ninguna unidad de persona-semana |
| Change Request | Que el ledger no duplique el estado vivo del SCM y que severidad y prioridad sean ejes independientes | PASS — el ledger declara el registro vacío y coincide con el tracker; ninguna issue abierta |
| Use-Case Model | Cobertura: si lo planificado está identificado y si los arquitectónicamente significativos están resueltos | PASS en cobertura — 10 UC para 12 FR, los tres significativos especificados, UC-004 con sus dos escenarios. El Major que lo alcanza es de la lente Reviewer y no se re-registra aquí |
| Iteration Assessment | Que la evaluación de la iteración no convierta en logro lo que nadie midió | PASS — se lee como registro de la iteración 1; su dueño la escribe en el punto de contacto anterior a este hito y no se le exige describir una iteración que aún no ha cerrado |

**Lo que esta lente no juzga.** No evalúa la forma de los diez casos de uso ni los umbrales de NFR-001 a NFR-003 —es la lente técnica—, ni la aplicabilidad de Business Modeling —es la lente de negocio—. Los defectos marcados `SAD#F1` a `SAD#F4` y `Use-Case Model#F1` pertenecen a la lente Reviewer, que es la que los emitió y la única que puede cerrarlos; aquí se leen como evidencia de los criterios de salida y no se duplican bajo clave propia.

### Review Coordinator lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Qué consolida esta lente y qué no.** Consolida el proceso del evento: que las tres lentes convocadas ejecutaran, que el ledger de hallazgos esté completo con dueño y remedio, que los conflictos entre lentes queden arbitrados y que la decisión del hito salga de datos del ledger. No evalúa la calidad de los artefactos y no re-registra ni cierra hallazgos ajenos.

**Las siete clases de revisión y la actividad que dispara cada una.** En Inception solo tres están activas; las otras cuatro se declaran aquí con su disparador para que no se inventen como eventos sueltos en fases posteriores.

| Clase de revisión | Actividad que la dispara | Cuándo aplica en este proyecto | Participantes | Criterio de entrada | Criterio de salida |
|---|---|---|---|---|---|
| Project Approval Review | Project Initiation | Dentro del LCO — no es evento separado | Management Reviewer, STK-001, Review Coordinator | Vision y Risk List persistidos; clasificación de disciplina registrada | Alcance acordado o denegado, con su registro |
| Project Planning Review | Project Initiation | Dentro del LCO — no es evento separado | Management Reviewer, Project Manager, Review Coordinator | Development Case y roadmap del Iteration Plan persistidos | Roadmap y tailoring aceptados o con hallazgo |
| Lifecycle Milestone Review (LCO) | Close-Out Phase | Inception, al cerrar cada iteración | Reviewer, BusinessReviewer, ManagementReviewer, Review Coordinator | 11 artefactos persistidos; CI de `main` en verde | Veredicto del hito y sanción del stakeholder |
| Iteration Plan Review | Plan for Next Iteration | Elaboration en adelante | Management Reviewer, Project Manager | Iteration Plan del ciclo siguiente persistido | Plan aceptado antes de que la iteración empiece |
| PRA Review | Manage Iteration | Elaboration en adelante | Management Reviewer | Iteration Assessment y ledger del ciclo | Salud del proyecto registrada; no sustituye a un hito |
| Iteration Evaluation Criteria Review | Manage Iteration | Elaboration en adelante | Reviewer, Management Reviewer | Criterios de salida de la iteración con evidencia | Criterios verificados uno a uno |
| Iteration Acceptance Review / Project Acceptance Review | Manage Iteration / Close-Out Phase | Construction, Transition y cierre | Management Reviewer, STK-001, Review Coordinator | Entregables de la iteración en su baseline | Aceptación formal registrada |

**Cadencia del hito en esta iteración.** Un solo evento de revisión para Inception, con las tres lentes en paralelo sobre el mismo baseline y la consolidación al final. La auto-iteración no es un evento de revisión nuevo: es el rework que la fase ejecuta y que vuelve a pasar por el mismo gate.

```plantuml
@startuml
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
title LCO - cadencia de la revision de hito y estado de la puerta (Inception, iteracion 2)

start
:Entrada al hito: 11 artefactos persistidos\ny CI de main en verde;
fork
  :Reviewer - lente tecnica\n9 artefactos + evidencia del SCM;
fork again
  :BusinessReviewer - lente de negocio\nveredicto de aplicabilidad de la disciplina;
fork again
  :ManagementReviewer - lente de gestion\nLCO-1 a LCO-5 + sancion al stakeholder;
end fork
:ReviewCoordinator consolida el ledger\nde los tres bloques;
if (Hallazgo Critical abierto?) then (si)
  :Escalar al stakeholder\nREQUIRES_USER_INPUT obligatorio;
  :record_milestone_auto_iterate(true);
  stop
else (no)
  :La consolidacion continua;
endif
if (Major abierto o sancion no concedida?) then (si)
  :Veredicto: LCO NO ALCANZADO;
  :record_milestone_auto_iterate(true)\nla fase itera, sin gate humano;
  :Rework de los hallazgos abiertos\npor sus duenos en la misma fase;
  stop
else (no)
  :Veredicto: LCO ALCANZADO;
  :record_milestone_auto_iterate(false);
  stop
endif
@enduml
```

**Entrada del evento, verificada y no supuesta.** Los 11 artefactos están persistidos en estado Borrador, ninguno con sección en marcador de posición. La CI de `main` está en verde. El stakeholder fue consultado por la única lente autorizada a hacerlo. Nada de esto se aceptó por lo que un artefacto afirma de sí mismo.

**Alcance que esta consolidación deja fuera por decisión del stakeholder.** La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida permanece fuera de este ciclo: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request. Esta consolidación no la reabre.

## Findings
### Reviewer lens
<!-- review: Inception I3 -->

#### Cierre de los hallazgos de la iteración anterior

Los dos hallazgos que esta lente dejó abiertos se cerraron en esta iteración con `resolve_artifact_finding`, cada uno verificado contra el contenido persistido del artefacto y contra el grafo de traza, no contra el relato de la corrección.

| Hallazgo | Severidad | Criterio | Qué se verificó para cerrarlo |
|---|---|---|---|
| `Use-Case Model#F1` | Major | `trace-gap` | El artefacto incorpora «Confirmación de las cuatro aristas `Realizes` de COMP-004», que contrasta UC-001, UC-004, UC-008 y UC-009 caso por caso contra el contrato vigente del componente —una única inserción por pulsación, sin registro de auditoría— y lo ancla a `SS-F-08`. Los cuatro veredictos son «Se mantiene». La condición de cierre que el propio hallazgo fijó era el grafo sin marca, y se comprobó ahí: `model_query_traces(COMP-004, upstream)` devuelve las cuatro aristas sin «SUSPECT» |
| `Iteration Plan#F1` | Minor | `contained-defect` | La frase que afirmaba el estado de `SAD#F1` ya no está. El plan cita los defectos por identificador y remite su estado al ledger; E4 enuncia esa propiedad como criterio de salida verificable y el ítem 5 la ejecuta como barrido |

#### Software Architecture Document

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Todo subsistema se nombra por el área de cambio que encapsula y no por capa ni por función | Pass | Seis subsistemas, cada uno con su área de cambio en la tabla del Logical View; el documento razona expresamente por qué ninguno se llama Presentación, Aplicación ni Infraestructura |
| La vista de despliegue respeta la topología declarada | Pass | Keycloak y AD dentro del parque interno (CON-005), con la nota de que situarlos en la nube contradiría la restricción; el nodo del proveedor SCM se identifica como cadena de herramientas y no como nodo del portal |
| El mecanismo de idempotencia y el sellado del instante coinciden con CON-021, CON-022 y FR-011 | Pass | ADR-003: clave por pulsación, índice único en la base, el conflicto devuelve la marca existente, instante absoluto en `timestamptz`. Las alternativas descartadas se razonan contra la restricción que las prohíbe |
| Ningún componente de sincronización, caché de cliente, reconciliación ni integración con nóminas | Pass | «Un mecanismo deliberadamente ausente: la sincronización»; nota del diagrama de componentes; `SS-D-09` reproducida |
| Las filas de la tabla de trazabilidad coinciden con el grafo | Pass | Contrastadas las trece filas contra `get_trace_chain` del nivel Business: cada `Derives` y cada `Realizes` está en el grafo, y las tres filas `DependsOn` son las únicas con valor en `Traza hacia` |
| Todo NFR declarado tiene un elemento que lo realiza y la mitad que no es del portal se declara como tal | Pass | `NFR-002` con dos aristas —COMP-001 y COMP-006— y la subsección que reparte las dos mitades entre el portal y el parque (CON-016, CON-017); ni objetivo de recuperación ni nivel de redundancia se inventan |
| Ningún identificador citado pertenece a una familia inventada | Pass | El barrido devuelve solo COMP-*, ADR-*, SS-*, UC-*, FR-*, NFR-*, CON-* y R00* |
| **Cada tabla de resumen del documento describe el comportamiento que sus decisiones fijan** | **Fail** | La fila «Operación de fichar» de «Size and Performance» atribuye a la ruta de fichar «un registro de auditoría en la misma transacción», que ADR-004 declara inexistente. **Hallazgo `SAD#F5` (Major)** |

**`SAD#F5` — la tabla de rendimiento describe una ruta que la decisión del propio documento prohíbe.** ADR-004 dice que «el fichaje normal del empleado no produce ninguno de los dos registros»; la tabla de mecanismos lo repite; la nota del diagrama de secuencia de UC-001 lo dice; la tabla de Quality lo usa como argumento de rendimiento —«la ruta de fichar no escribe rastro»—; y el propio ADR-004 mide su efecto favorable sobre `SS-P-02` precisamente porque la ruta hace una sola escritura. Frente a esas cinco declaraciones, la fila de «Size and Performance» describe dos escrituras y llama a la segunda «un registro de auditoría en la misma transacción». Lo que el defecto no es: no hay contradicción en la decisión, que está tomada y es coherente en todo el resto del documento, y ninguna banda, umbral ni magnitud cambia al corregirlo. Lo que sí es: el Test Evaluation Summary nombra este error exacto como el que su escenario debe impedir —«uno que dé por hecho que la escritura de la marca y la del rastro son la misma transacción estaría midiendo el esquema de dos componentes como si fuera uno»—, así que un rol ya construyó su criterio de entrada contra la versión correcta de la decisión y esta tabla le ofrece la incorrecta en la sección que consulta para dimensionar.

#### Use-Case Model

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Todo caso de uso cita un FR declarado, y ese FR está en el alcance | Pass | Los diez, en su columna «Origen»; ninguno cita un identificador ausente ni lleva una cita entre comillas en el hueco de origen |
| Ningún mecanismo transversal modelado como caso de uso | Pass | «Mecanismos transversales, no casos de uso»: autenticación OIDC y los dos niveles de permiso se declaran restricciones de la Supplementary Specification; FR-011 y FR-012 se declaran comportamiento de UC-001, UC-002 y UC-003 |
| Varios actores sobre el mismo proceso declarado = un caso de uso con varios escenarios | Pass | UC-004 resuelto como un caso con dos escenarios y razonado; la pantalla compartida de UC-003 y UC-010 no produce un caso de uso por actor |
| La tabla de trazabilidad usa `Traza hacia` solo para `DependsOn` | Pass | Diez filas, todas `Refines` con `—` en la última columna: ninguna arista copiada |
| Los 12 requisitos declarados se refinan en casos de uso | Pass | El grafo confirma las aristas `Refines` de FR-001 a FR-012; FR-008 se reparte entre UC-005 y UC-006 sin que ninguno sea un caso de uso por actor |
| Las aristas `Realizes` no conservan marca de sospecha | Pass | `model_query_traces(COMP-004, upstream)` devuelve las cuatro sin marca; `get_trace_chain` del nivel Logical no marca ningún «SUSPECT» |

#### Supplementary Specification

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Cada NFR se desarrolla sin inventar umbrales no declarados | Pass | NFR-001 con sus 3 s y 1 s; NFR-002 se niega a fijar objetivo de recuperación o nivel de redundancia; NFR-003 separa los dos juegos de campos |
| Las ausencias se declaran como ausencias | Pass | `SS-P-04` declara que la exportación no tiene umbral y por qué no hereda los 3 s; `SS-R-08` hace lo mismo con la tolerancia a fallos |
| Los mecanismos transversales viven aquí y no como casos de uso | Pass | El diagrama de restricciones incluidas lo dibuja; un caso de uso «Autenticar» o «Auditar» se rechaza expresamente |
| La restricción por ausencia lleva identificador | Pass | `SS-D-09`, para poder citarla al revisar |
| La regla de auditoría que sostiene el cierre de `Use-Case Model#F1` está declarada y es verificable | Pass | `SS-F-08` declara la lectura de NFR-003 sobre la que se contrastan los casos de uso: una marca por pulsación, ningún registro para el fichaje del empleado, y la única ruta que escribe marca y rastro juntos es UC-009 en una misma transacción |

#### Iteration Plan

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna etapa ni rol planificado es trabajo que el proceso no ejecuta en Inception | Pass | Los doce ítems del plan fino vigente coinciden con las etapas del proceso; el perfil de agentes por iteración no adelanta trabajo de otra fase |
| La puerta humana no se planifica como trabajo del equipo | Pass | CON-015 figura como gate de otro dueño, con techo en el Risk List, fuera del plan fino y del perfil |
| Ningún ítem de trabajo lleva tamaño en una unidad que este sistema no mide | Pass | Se declara en prosa y en los diagramas: el eje es el orden, no la duración; el «1 day» se explicita como unidad de trazado del motor |
| Ninguna fecha proyectada | Pass | Ninguna |
| El plan no afirma el estado de un artefacto cuyo registro pertenece a otro | Pass | E4 lo enuncia como propiedad verificable y el plan cita los defectos por identificador |
| El plan asigna trabajo a todo defecto que el ledger registra | Pass | La tabla de cabecera de objetivos mapea las tres claves abiertas del hito anterior a su ítem y a su criterio de salida |
| **El documento tiene un solo roadmap y un solo plan fino vigentes** | **Fail** | Coexisten «Roadmap grueso — siete iteraciones» y «Roadmap grueso — ocho iteraciones», y «Iteración en curso — Inception iteración 2, plan fino» junto al de la iteración 3. **Hallazgo `Iteration Plan#F2` (Major)** |

**`Iteration Plan#F2` — dos roadmaps y dos planes finos se declaran vigentes a la vez.** El documento afirma dos totales distintos de iteraciones —siete y ocho— y declara en curso dos iteraciones, una de las cuales ya cerró. Cada bloque trae su propia justificación: «Por qué siete iteraciones y no seis» y «Por qué ocho iteraciones y no siete». Quien lo consume decide sobre él: el stakeholder al sancionar y el Management Reviewer al preguntarle; el ReviewCoordinator lo usa para consolidar el veredicto. Los tres reciben dos respuestas a la misma pregunta. La contradicción alcanza un criterio de salida del propio plan: E7 exige que «exista roadmap de ocho iteraciones», y el primer roadmap que el lector encuentra declara siete. Un plan que se cumple entero con E7 y con su primera sección en desacuerdo no es verificable por su propio criterio. El plan fino de la iteración 2 arrastra además el defecto que ya se cerró: su ítem 4 y su objetivo O3 conservan la formulación sobre el baseline preservado que `Iteration Plan#F2` de la iteración anterior obligó a reescribir, de modo que el documento contiene a la vez la versión corregida y la defectuosa.

#### Test Evaluation Summary

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No declara verificado nada que nadie haya ejecutado | Pass | «Nada del producto»; ningún criterio de aceptación se declara cumplido |
| Una tasa de éxito sobre cero ejecuciones no se presenta como cero | Pass | «Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia» |
| Cada requisito declarado tiene objeto de prueba, sin inflar | Pass | Quince filas con el componente que responde y el escenario que lo ejerce; NFR-002 marcado **Parcial** con la mitad del parque atribuida a Infraestructura; BG-001 fuera del esfuerzo por falta de línea base |
| No fabrica umbrales ni cuentas de prueba | Pass | Sin cifra de cobertura, sin recuento de casos, sin porcentaje |
| **Lo que el documento afirma del estado de otros artefactos y de la CI está vigente** | **Fail** | Afirma que las cuatro aristas de COMP-004 «siguen marcadas como sospechosas» cuando ya no lo están, y cita el run 47107336896 / `fb84eae` como ejecución de la CI frente al run 47142641989 / `943f2958`. **Hallazgo `Test Evaluation Summary#F1` (Minor)** |

**`Test Evaluation Summary#F1` — una justificación vencida y una cita de CI anterior.** La regla que el documento da al Tester —escribir el escenario contra la descripción del componente que el baseline declara hoy— sigue siendo correcta y sigue siendo el criterio de entrada correcto; lo que envejeció es el motivo con el que la sostiene, porque da por pendiente una confirmación que ya se produjo. La cita de la CI no es falsa, pero deja el veredicto de integridad apoyado en una ejecución anterior a la de esta iteración, y un documento que fija el identificador de un run se queda obsoleto cada vez que la CI corre. No lo consume ningún rol para construir y ningún criterio de salida depende de la frase: E8 verifica la CI del proyecto, no esta cita. Por eso es Minor y no retiene el hito.

#### Development Case

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Declara solo deltas y no reproduce el roster ni el catálogo CORE | Pass | «Tailoring Overview»: reasignar, suprimir o fusionar sería redefinición y este documento no lo hace |
| No reasigna la propiedad de ningún CORE | Pass | «Roles and Ownership» remite a la línea base y declara que ninguna responsabilidad se redistribuye |
| Business Modeling inactiva con su condición correcta | Pass | Decisión 1, con `business-process-led = false` y su fundamento en el alcance |
| Capsule Designer sin trabajo con su condición correcta | Pass | Decisión 2, con `real-time-system = false` |
| Ningún artefacto fuera del universo CORE + OPTIONAL | Pass | Nombra los 16 CORE; los documentos de repositorio y las rutas de herramienta se referencian por ruta y propietario |
| Los seis OPTIONAL auditados contra su condición, no aceptados de la tabla | Pass | Los seis evaluados uno a uno; Glossary por vocabulario corriente, Data Model por tres conceptos y sin migración (CON-018), Test Plan por ausencia de entrega formal, UI Prototype porque la capa visual la fija un diseño con autoridad (CON-019), PoC y Deployment Model porque Inception no cumple la condición de fase y el hecho no se da |
| Las referencias a documentos de repositorio son de ruta y propietario, sin registrar su estado | Pass | Las cinco filas de la tabla de rutas |
| La política de medición coincide con la línea base | Pass | Sin tope de tokens y sin permitir al equipo fijarlo (CON-009); dos relojes separados y nunca sumados; ninguna velocidad por iteración; ninguna unidad de persona-semana |

Sin hallazgos desde esta lente.

#### Risk List

| Comprobación | Resultado | Evidencia |
|---|---|---|
| La banda es la del producto y no una elección | Pass | Verificado por la lente de gestión, que recalculó los ocho; esta lente no lo repite |
| Toda evitación nombra la etapa que retira la causa | Pass | R006 y R007 nombran la etapa Designer — Design Model de Elaboration y qué se fija allí |
| La tabla de trazabilidad usa `Traces To` solo para `DependsOn` | Pass | Las ocho filas contrastadas contra el grafo: coinciden una a una, sin excepción |

Sin hallazgos desde esta lente.

#### Change Request

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Una issue por CR, con transiciones de etiqueta y no issues nuevas | Pass | El diagrama de ciclo de vida y su nota |
| El estado declarado coincide con el tracker | Pass | El ledger declara el registro vacío; `scm_list_issues(state=open)` no devuelve ninguna |
| Ningún CR abierto que retenga el hito | Pass | Tracker y ledger vacíos |

Sin hallazgos desde esta lente. Ninguno de los tres hallazgos de esta revisión abre una Change Request: los tres son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance.

#### SCM — pull requests, CI y disciplina de fase

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Pull requests abiertas que disponer | Ninguna | `scm_list_pull_requests(state=all)` vacío: no hay PR que aprobar, ni a la que pedir cambios, ni que diferir |
| Código de producción en Inception | Ninguno | Sin ramas de trabajo abiertas; Inception solo produce documentación y configuración, coherente con RUP Ch. 4 |
| La CI del proyecto está en pie y en verde | Pass | Run 47142641989, `success`, `main`, commit `943f2958`, 2026-12-03 15:47:19Z. Sin esto habría un Major por `exit-criterion-unmet` con independencia de la calidad de los documentos |
| Issues abiertas que retengan el hito | Ninguna | Tracker vacío |

#### Distribución de los defectos de esta lente

```plantuml
@startuml
title Hallazgos de la lente tecnica — artefacto, criterio y severidad (Inception iteracion 3)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold

class "CERRADOS POR ESTA LENTE — 2" as CLOSED {
  Use-Case Model#F1 Major trace-gap · aristas Realizes confirmadas
  Iteration Plan#F1 Minor contained-defect · cita sin afirmar estado
}

class "NUEVOS EN ESTA ITERACION — 3" as NEW {
  SAD#F5 Major consumed-defect · la ruta de fichar escribe auditoria
  Iteration Plan#F2 Major consumed-defect · dos roadmaps, dos planes
  Test Evaluation Summary#F1 Minor contained-defect · cita vencida
}

class "CRITICAL — 0" as CRIT {
  ninguna decision reservada
  al stakeholder queda sin preguntar
}

class "APROBADOS SIN HALLAZGO — 4" as CLEAN {
  Supplementary Specification
  Development Case
  Risk List
  Change Request
}

CLOSED -[hidden]- NEW
NEW -[hidden]- CRIT
CRIT -[hidden]- CLEAN

note bottom of NEW
  Los dos Major son contradicciones internas
  del propio documento: nadie tiene que decidir
  nada fuera del alcance declarado.
end note

note bottom of CLEAN
  Silencio no es indiferencia: cada uno paso
  sus comprobaciones contra el contenido de hoy.
end note
@enduml
```

#### Matriz de cumplimiento

```plantuml
@startuml
title Matriz de cumplimiento — lente tecnica sobre el baseline de Inception iteracion 3

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold

class "Software Architecture Document" as SAD {
  subsistema-por-area-de-cambio : PASS
  vista-despliegue-con-topologia : PASS
  idempotencia-y-sellado : PASS
  aristas-traza-confirmadas : PASS
  filas-traza-sin-traza-hacia-ajena : PASS
  tabla-rendimiento-coherente-con-ADR : FAIL
}

class "Use-Case Model" as UCM {
  todo-UC-cita-FR-declarado : PASS
  sin-mecanismo-transversal-como-UC : PASS
  un-UC-por-proceso-multi-actor : PASS
  aristas-Realizes-sin-sospecha : PASS
  tabla-traza-solo-Refines : PASS
}

class "Supplementary Specification" as SUP {
  umbrales-sin-inventar : PASS
  ausencias-declaradas : PASS
  mecanismos-transversales-aqui : PASS
  restriccion-por-ausencia-con-id : PASS
}

class "Iteration Plan" as IP {
  ninguna-etapa-fuera-de-fase : PASS
  ningun-tamano-en-unidad-no-medida : PASS
  ninguna-fecha-proyectada : PASS
  un-solo-roadmap-vigente : FAIL
  un-solo-plan-fino-vigente : FAIL
  plan-no-afirma-estado-ajeno : PASS
}

class "Test Evaluation Summary" as TES {
  nada-declarado-verificado : PASS
  objeto-de-prueba-por-requisito : PASS
  sin-cifras-inventadas : PASS
  cita-de-CI-vigente : FAIL
}

class "Development Case" as DC {
  solo-deltas-sin-redefinir : PASS
  seis-OPTIONAL-auditados : PASS
  politica-de-medicion : PASS
  sin-trigger-injustificado : PASS
}

class "Risk List" as RL {
  magnitud-es-banda-del-producto : PASS
  evitacion-nombra-la-etapa : PASS
  traza-solo-DependsOn : PASS
}

class "Change Request" as CR {
  una-issue-por-CR : PASS
  estado-coincide-con-tracker : PASS
  sin-CR-abierta-que-retenga : PASS
}

class "SCM — codigo y fase" as SCM {
  pull-requests-abiertas : ninguna
  CI-en-verde : PASS
  codigo-de-produccion-en-Inception : ninguno
}

note bottom of SAD
  Una celda en FAIL: la tabla Size and Performance
  atribuye a la ruta de fichar una escritura de
  auditoria que ADR-004 declara inexistente.
end note

note bottom of IP
  Dos roadmaps y dos planes finos se declaran
  vigentes a la vez, con siete y ocho iteraciones.
end note

note bottom of TES
  Afirma pendiente un marcador que ya se retiro
  y cita una ejecucion de CI anterior a la actual.
end note
@enduml
```

**Ninguno de los tres hallazgos es Critical, y la razón importa.** Ninguno exige una decisión que solo el stakeholder pueda tomar: no tocan alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Los tres son corrección de contenido dentro de lo ya declarado, con dueño nombrado y con el remedio ya escrito en el hallazgo. Por eso esta lente no escala como duda consecuente — pero tampoco aprueba, porque un Major abierto retiene la puerta aunque no exija una decisión.

### Business Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Punto de revisión:** hito LCO, Inception iteración 3, ciclo 1. **Lente:** de negocio. **Pregunta que responde:** ¿debía ejecutarse Business Modeling en este proyecto, y su no ejecución deja alguna familia de elemento de negocio sin destino declarado?

**Hallazgos de esta lente en esta iteración: 0 Critical, 0 Major, 0 Minor, 1 Info.** El Info no es un defecto y no pide rework: anota la condición bajo la cual el disparador de un OPTIONAL podría cambiar en Elaboration. Ningún hallazgo de esta lente retiene la puerta del hito.

Una lente de negocio que acepta la inactividad de su propia disciplina leyendo la tabla del Development Case no ha revisado nada. Las siete comprobaciones de abajo se aplicaron contra el contenido persistido de hoy y contra la clasificación §4 leída del registro del Process Engineer, no de la prosa del Development Case. Cuatro artefactos cambiaron de forma relevante desde mi pasada de la iteración 2 —la Supplementary Specification estrena `SS-F-07` y la sección «Estados del fichaje en el histórico», el Use-Case Model estrena la confirmación de las cuatro aristas `Realizes` de COMP-004, y el Development Case añade dos reglas de proceso—, así que el anclaje de las reglas de negocio se volvió a contrastar contra el texto editado, no contra mi lectura anterior.

#### Las siete comprobaciones, con lo que invalidaría cada una

| # | Comprobación | Qué la invalidaría | Resultado | Evidencia verificada hoy |
|---|---|---|---|---|
| 1 | La clasificación §4 registrada dice `isBusinessProcessLed = false` | Que el registro diga lo contrario, que no exista o que contradiga la prosa del Development Case | Pass | Registro del Process Engineer, 2026-12-03T15:30:56Z: `isBusinessProcessLed: false` con criterios evaluados y fecha. La decisión 1 del Development Case dice lo mismo: una sola fuente, no dos |
| 2 | El alcance declarado no modela ni reingenieriza un proceso de negocio | Un as-is/to-be, un rediseño de flujo existente, ERP, BPM o fusión de organizaciones entre los hechos declarados | Pass | Los tres procesos —fichaje, comunicación interna, directorio— son rutinas manuales sustituidas por funciones de una intranet para 200 empleados. Recorridas las 23 restricciones (CON-001 a CON-023): ninguna introduce modelado de negocio |
| 3 | Los diez casos de uso están anclados a un requisito declarado, no descubiertos por modelado | Un caso de uso sin `FR-NNN` del que derive | Pass | Los diez, en la columna «Origen» del inventario y con su fila `Refines` en la tabla de trazabilidad. La confirmación de COMP-004 de esta iteración no añade ni retira ningún caso de uso |
| 4 | Cero secciones de negocio en los artefactos que las albergarían | Una sección de casos de uso de negocio, trabajadores o entidades, aunque esté a medias | Pass | Use-Case Model: actores humanos primarios y sistemas externos, sin trabajadores ni entidades de negocio. Supplementary Specification: nueve categorías FURPS+, ninguna de negocio; «Estados del fichaje en el histórico» describe el estado de una marca, no un proceso. Vision: la frontera nombra sistemas consumidos, no roles de la organización. Glossary: no existe y su disparador §5.2 no se cumple |
| 5 | Ninguna familia de elemento de negocio queda huérfana, ni la rellena otro rol por su cuenta | Un actor de negocio, una regla o una entidad que el proyecto necesite y nadie declare | Pass | Mapa de cobertura de abajo: siete familias, siete destinos nombrados, ninguna vacía y ninguna cubierta por iniciativa de un rol |
| 6 | Las cinco reglas de negocio declaradas conservan identificador, origen, anclaje y condición verificable | Una regla sin dueño, sin anclaje o sin condición comprobable | Pass | Auditoría de abajo; el anclaje de `CON-021` y `CON-022` se releyó en UC-001 pasos 3 y 4 y rama A1 después de la corrección de la arquitectura, y sobrevive |
| 7 | La no ejecución de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Requisitos declarados sin caso de uso que los refine | Pass | Los 12 FR declarados tienen caso de uso; los 3 NFR viven como restricciones incluidas desde cada caso de uso y no como procesos (diagrama de restricciones transversales de la Supplementary Specification) |

#### Cobertura de las familias de negocio, familia por familia

Es la evidencia central de esta lente: qué aportaría Business Modeling y dónde queda cubierto cada aporte cuando no se ejecuta. La inactividad se comprueba por destino, no se acepta de la tabla del Development Case.

```plantuml
@startuml
title Cobertura de las familias de Business Modeling y su destino verificado hoy (Inception, iteracion 3)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Familias que produciria Business Modeling" {
  class "Actores de negocio" as F1 <<familia>>
  class "Casos de uso de negocio BUC" as F2 <<familia>>
  class "Trabajadores de negocio" as F3 <<familia>>
  class "Entidades de negocio" as F4 <<familia>>
  class "Realizaciones de BUC" as F5 <<familia>>
  class "Reglas de negocio" as F6 <<familia>>
  class "Puente negocio a sistema" as F7 <<familia>>
}

package "Destino declarado, contrastado contra el texto persistido" {
  class "STK-001 y STK-004 actores declarados del Use-Case Model" as D1 {
    veredicto : PASS
  }
  class "UC-001 a UC-010, uno por proceso declarado" as D2 {
    veredicto : PASS
  }
  class "Design Model del Designer, Elaboration" as D3 {
    veredicto : N/A en esta fase
  }
  class "Clases de analisis, Elaboration" as D4 {
    veredicto : N/A en esta fase
  }
  class "Sin BUC que realizar" as D5 {
    veredicto : N/A por disciplina inactiva
  }
  class "CON-018, CON-021, CON-022 con categoria BusinessRule mas CON-012 y CON-023" as D6 {
    veredicto : PASS con cuatro propiedades
  }
  class "FR-001 a FR-012 refinados por 10 UC, NFR como restricciones incluidas" as D7 {
    veredicto : PASS
  }
}

F1 --> D1
F2 --> D2
F3 --> D3
F4 --> D4
F5 --> D5
F6 --> D6
F7 --> D7

note bottom of D5
  Pedir realizaciones de BUC en Inception sobre una
  disciplina inactiva seria un defecto de esta lente.
end note

note bottom of D3
  Desplazamiento de nivel de abstraccion, no omision:
  el trabajador y la entidad viven en el Design Model.
end note

note bottom of D7
  Se releyeron las cuatro aristas Refines del modelo
  despues de la confirmacion de COMP-004 de esta
  iteracion: ninguna cambio.
end note
@enduml
```

#### Auditoría de las cinco reglas de negocio declaradas

Es el único contenido con forma propia que Business Modeling habría producido y que sí existe en el proyecto, así que se audita con las cuatro propiedades. La lista incluye las cinco que el alcance marca como `BusinessRule` o que el modelo cita como regla de negocio declarada; esta lente no elige cuáles audita.

| Regla declarada | Identificador | Origen | Anclaje verificado hoy | Condición verificable | Resultado |
|---|---|---|---|---|---|
| El dato del empleado se lee de AD bajo demanda y nunca se copia a la base del portal; solo se guarda «id de usuario de AD → categoría» | CON-012 | Declarada por el stakeholder | UC-003 paso 2 y postcondición; UC-010; actor Active Directory del diagrama; SS-D-05; `SS-I-02` | Sí: la base contiene exclusivamente el par id de AD → categoría; todo lo demás se proyecta en lectura | Pass |
| El portal arranca vacío; el Excel histórico no se importa | CON-018 | Declarada por el stakeholder | UC-007 (columna de restricciones); UC-008 (columna de restricciones); SS-D-07 | Sí: no existe proceso de importación ni dato anterior a la fecha de arranque | Pass |
| La marca de tiempo del fichaje es la hora en que el empleado pulsó el botón, enviada por el cliente | CON-021 | Declarada por el stakeholder | UC-001 pasos 3 y 4 y rama A1; postcondición de UC-001; SS-R-05; `SS-D-01` no aplica | Sí: la marca registrada es la sellada en el cliente y se conserva a través del reintento | Pass |
| La tolerancia a un corte de red es de un máximo de 5 minutos de reintento del fichaje | CON-022 | Declarada por el stakeholder | UC-001 rama A1 con desenlace a UC-009; columna de restricciones de UC-001 y UC-009; SS-R-06 | Sí: pasado el techo el portal deja de reintentar y remite a RRHH | Pass |
| Todos los artefactos y el texto de interfaz se redactan en español | CON-023 | Declarada por el stakeholder | SS-U-02; SS-A-05; decisión 4 del Development Case | Sí: el texto de interfaz y el de artefacto son español, y el diseño se implementa con su texto en español | Pass |

**Por qué estas reglas llegan como `CON-NNN` y no como `BR-NNN`, y por qué eso no es un defecto.** El stakeholder las declaró dentro de su conjunto de restricciones, cuatro de ellas con la categoría `BusinessRule`, y el identificador que asignó es el que se cita. Renumerarlas a la familia `BR-NNN` sería una re-identificación que ningún rol está autorizado a hacer. Lo que importaba —origen, anclaje y condición comprobable— se cumple en las cinco.

#### La comprobación de alcance que esta lente no hereda de ninguna otra

`FR-009` declara tres criterios de búsqueda y el diseño a medida añade un cuarto control, el filtro por categoría del trabajador (CON-019). Un control que ningún `FR-NNN` enumera es la forma que toma el crecimiento de alcance no declarado, así que se verifica en lugar de aceptarse: el modelo lo razona en tres sitios y el argumento se sostiene —filtra sobre un campo que el propio portal posee por `FR-010`, no proyecta un atributo nuevo de AD, y no añade actor ni resultado observable—. Además el diseño es obligatorio por `CON-019`. **No es alcance añadido: es implementación obligatoria de una restricción declarada.**

La misma prueba se aplica a la sección «Estados del fichaje en el histórico» que la Supplementary Specification estrena en esta iteración: los estados —completo, en progreso, corregido— se derivan de `FR-001` (histórico del mes en curso) y de `FR-003`/`NFR-003` (marca corregida que conserva su rastro), y la sección declara expresamente que el comportamiento de la mañana siguiente a un fichaje sin salida no se decide en este ciclo. **No añade una pantalla ni un resultado observable nuevo, y no reabre la pregunta fuera de ciclo.**

#### Matriz de cumplimiento de esta lente

Cada fila es una comprobación que se aplicó; ninguna es una impresión.

```plantuml
@startuml
title Matriz de cumplimiento de la lente de negocio sobre el baseline de Inception, iteracion 3

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam noteBackgroundColor #FFFBE6

class "Development Case" as DC {
  clasificacion-registrada-dice-false : PASS
  disciplina-inactiva-con-fundamento : PASS
  ningun-disparador-injustificado : PASS
  reevaluacion-anotada-para-Elaboration : INFO
}

class "Vision" as VIS {
  tres-procesos-son-los-declarados : PASS
  sistemas-externos-con-topologia : PASS
  exclusiones-no-tratadas-como-huecos : PASS
  sin-tabla-de-traza-por-no-declarar-etiquetas : PASS
}

class "Use-Case Model" as UCM {
  cero-seccion-de-negocio : PASS
  diez-UC-anclados-a-FR-declarado : PASS
  reglas-de-negocio-ancladas-en-pasos : PASS
  cuarto-control-del-directorio-fundado : PASS
  confirmacion-COMP-004-no-mueve-anclaje : PASS
}

class "Supplementary Specification" as SUP {
  cinco-reglas-con-cuatro-propiedades : PASS
  SS-F-08-sostiene-el-anclaje : PASS
  ausencias-declaradas-como-ausencias : PASS
  mecanismos-transversales-no-son-UC : PASS
}

class "Glossary" as GLO {
  disparador-vocabulario-especialista : no disparado
  dos-terminos-a-reevaluar-en-Elaboration : INFO
}

class "BUC y realizaciones" as BUC {
  modelo-de-negocio : N/A disciplina inactiva
  cobertura-N-de-M-realizaciones : N/A sin BUC
}

class "VEREDICTO DE LA DISCIPLINA" as V {
  codigo : BR-OK-INACTIVE
  critical : 0
  major : 0
  minor : 0
  info : 1
  bloquea_el_hito : no
}

DC --> V
VIS --> V
UCM --> V
SUP --> V
GLO --> V : sin hallazgo
BUC --> V : no evaluable

note bottom of V
  El INFO no es defecto: anota la condicion
  bajo la cual el disparador de Glossary
  podria cambiar en Elaboration, y la mira
  solo esta lente porque es la unica que
  la observa desde el negocio.
end note

note bottom of UCM
  Un solo FAIL habria bastado para un Minor.
  No lo hay sobre el contenido de hoy.
end note
@enduml
```

#### Info anotada: la reevaluación de Glossary en Elaboration

El disparador §5.2 de Glossary no se cumple hoy, y con razón: el vocabulario del dominio es el corriente de una intranet de RRHH. Pero cuando Elaboration abra, la reevaluación de los seis OPTIONAL debe volver a mirarlo con tres términos que el alcance ya usa con precisión propia y que hoy fijan contenido: «categoría del trabajador» —con sus cuatro valores y la posibilidad de quedar vacía—, «noticia destacada» —bandera manual, nunca automática— y los estados del día de fichaje —completo, en progreso, corregido—. No es un hallazgo ni una orden: es la condición bajo la cual el disparador podría cambiar, y la anota esta lente porque es la única que la mira desde el negocio.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

#### Risk List

Revisión contra la escala de magnitud: que la banda salga del producto probabilidad × impacto y no se elija, y que la escala tenga una fuente que un auditor pueda abrir. Recalculé los ocho riesgos uno a uno en lugar de leer la columna «Magnitud».

| Comprobación | Resultado | Evidencia |
|---|---|---|
| La escala tiene fuente localizable y no es propia del documento | Pass | «Risk Classification» la declara como la escala de magnitud de la línea base IARI y reproduce las tres tablas para que la clasificación se pueda auditar sin abrir otra fuente. La cita al §9.10 de un Development Case que no la contiene ya no aparece, ni en el texto ni en el diagrama de la sección |
| La banda es la del producto y no una elección | Pass | Ocho de ocho coinciden con la exposición recalculada: R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6 |
| R001 y R002 conservan identificador y magnitud declarados | Pass | 3×3=9 Significant y 3×2=6 Moderate, tal como llegaron en el alcance declarado |
| La aceptación de los Significant consta del stakeholder y no del equipo | Pass | Concesión literal de STK-001 con su condición de que el tratamiento nunca recorte ni aplace alcance declarado |
| Ningún riesgo de disponibilidad, configuración o propiedad de Keycloak y AD | Pass | «Riesgos no levantados, y por qué»; R003 no contradice CON-016 porque habla del reloj de cola de un gate humano, no de disponibilidad |
| Toda evitación nombra la etapa que retira la causa, y no una que solo la registre | Pass | R006 y R007 nombran la etapa Designer — Design Model de Elaboration y qué se fija allí: las dos formas de auditoría y la representación del instante sin ambigüedad |
| El gate humano se acota aquí y no en el plan | Pass | R003: techo de 14 días de cola, sin estimación y sin fecha proyectada, medición real reportada aparte, remedio «otra iteración» |
| La tabla de trazabilidad usa `Traces To` solo para `DependsOn` | Pass | Las ocho filas, sin excepción |

**Sin hallazgos desde esta lente.** El Minor que esta lente tenía abierto aquí —la escala atribuida a una sección inexistente— está cerrado en esta iteración, verificado contra el texto persistido y no contra el relato de la corrección. Ninguna banda ni ningún valor numérico cambió al cerrarlo, que era la condición de la recomendación.

#### Iteration Plan

Revisión contra el proceso que el motor ejecuta —que ninguna etapa planificada sea trabajo que el proceso no corre en la fase, que ningún ítem lleve tamaño, que el plan no prometa un estado que otro artefacto no sostenga— y contra el ledger de hallazgos, que es lo que decide si el plan asigna el trabajo que el hito exige.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna etapa ni rol planificado es trabajo que el proceso no ejecuta en Inception | Pass | Los diez ítems del plan fino coinciden con las etapas del proceso; el perfil de agentes por iteración no adelanta trabajo de otra fase |
| La puerta humana no se planifica como trabajo del equipo | Pass | CON-015 figura declarada como gate de otro dueño y no aparece ni en el plan fino ni en el perfil de agentes |
| Ningún ítem de trabajo lleva tamaño en una unidad que este sistema no mide | Pass | Se declara en prosa y en los tres diagramas: el eje es el orden, no la duración; el «1 day» se explicita como unidad de trazado del motor, no como estimación |
| Ninguna fecha proyectada | Pass | Ninguna. La cola humana se mide y se reporta aparte, no se pronostica |
| Los criterios de salida de la iteración son verificables y declaran dueño distinto | Pass | E1 a E11, cada uno con su evidencia; el documento dice que el veredicto lo emite el ReviewCoordinator |
| Existe roadmap con las revisiones de hito y cada criterio de aceptación tiene su iteración | Pass | Siete iteraciones, cuatro hitos con criterios propios, AC-001 a AC-005 cada uno con su iteración y su evidencia |
| El estado de riesgo que el plan promete coincide con el que el Risk List sostiene | Pass | El plan distingue «ejercido» de «retirado» y declara que ninguno de los cuatro Significant se retira en Elaboration It-1: R001 se ejerce contra el directorio sustituto, R003 figura como «Aceptado, sin mitigación del lado del equipo», R004 y R005 se confrontan por escenario con la causa aceptada. El hallazgo anterior de esta lente está cerrado |
| El plan no declara preservado un artefacto que el ledger de hallazgos alcanza | **Fail** | Declara el baseline de requisitos preservado porque «ningún hallazgo ni CR lo alcanza», mientras el ledger tiene abierto un Major sobre el Use-Case Model. **Hallazgo F2 (Major)** |
| La iteración asigna trabajo para todo hallazgo abierto que el hito exige cerrar | **Fail** | E1 a E4 cubren los seis hallazgos de la iteración 1; ninguno de los dos Major emitidos en la iteración 2 tiene ítem de trabajo ni criterio de salida. **Hallazgo F2 (Major)** |

**F2 — el plan declara preservado un artefacto que el ledger alcanza, y por eso la iteración no cierra su Major.** El defecto aparece en tres sitios coordinados: el objetivo O3 («Preservar sin reabrir el baseline que ningún hallazgo alcanza: Development Case, Vision, Use-Case Model, Supplementary Specification, Test Evaluation Summary y Change Request»), el ítem 2 del plan fino («Baseline de requisitos preservado … sin hallazgo ni CR que los alcanza») y la fila del System Analyst del perfil de agentes («preserva, sin hallazgo que lo alcance»). El ledger sostiene lo contrario: `Use-Case Model#F1`, criterio `trace-gap`, Major, emitido en esta iteración sobre cuatro aristas `Realizes` de COMP-004 marcadas como sospechosas. La consecuencia no es cosmética y es doble: la iteración no tiene ningún ítem de trabajo que cierre ese Major, y ninguno de sus once criterios de salida lo cubre. Quien construye sobre la afirmación es el System Analyst, que lee el plan y no encuentra trabajo asignado en esta iteración. El plan puede cumplir sus once criterios con un Major abierto y llegar a la re-sanción con un hallazgo que ningún rol ha recibido orden de cerrar.

#### Vision

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna cifra cuantitativa sin fuente o sin marca de suposición | Pass | BG-001 se declara no verificable porque el stakeholder declara el objetivo y declara a la vez que no hay línea base sobre la que medir ese 50 %. Es la respuesta correcta: inventar una línea base habría sido el defecto |
| El problema y la posición del producto no añaden alcance | Pass | Cada elemento citado trae su identificador; los tres procesos son los tres declarados |
| Las exclusiones declaradas se respetan y no se tratan como huecos | Pass | «Not in scope» reproduce las exclusiones del alcance y añade las dos operativas (CON-017, CON-020) |
| La pregunta abierta del ciclo se deja fuera sin convertirla en requisito | Pass | «Fuera de este ciclo, por decisión del stakeholder»: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request |
| La frontera sitúa los sistemas externos con su topología correcta | Pass | Keycloak interno a la red corporativa (CON-005); AD como sistema de registro de solo lectura (CON-006, CON-013) |
| No declara una tabla de trazabilidad siendo un artefacto fuera de la cadena | Pass | No declara etiquetas propias; la ausencia de tabla es lo correcto y no un defecto |

Sin hallazgos desde esta lente.

#### Development Case

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Declara solo deltas y no reproduce el roster ni el catálogo CORE | Pass | «Tailoring Overview»: reasignar, suprimir o fusionar sería redefinición y este documento no lo hace |
| No reasigna la propiedad de ningún CORE | Pass | «Roles and Ownership» remite a la línea base y declara que ninguna responsabilidad se redistribuye mientras Business Process Analyst y Capsule Designer no trabajan |
| Business Modeling inactiva con su condición correcta | Pass | `business-process-led = false`, con su fundamento en el alcance declarado |
| Capsule Designer sin trabajo con su condición correcta | Pass | `real-time-system = false`, con su fundamento en CON-021, FR-011 y FR-002 |
| Ningún artefacto fuera del universo CORE + OPTIONAL | Pass | Nombra los 16 CORE; los documentos de repositorio se referencian por ruta y propietario |
| Ningún OPTIONAL declarado disparado, y cada uno evaluado contra su condición | Pass | Los seis evaluados contra su condición §5.2; los que dependen de fase declaran además que el hecho no se da, y se reevalúan al abrir Elaboration |
| La política de medición no fija un tope de gasto y no usa unidades de equipo humano | Pass | CON-009 citado; dos relojes separados y nunca sumados; ninguna velocidad por iteración |
| Las referencias a documentos de repositorio no registran su estado | Pass | Formato de ruta y propietario |

Sin hallazgos desde esta lente. La referencia que el Risk List le atribuía —un §9.10— no existe en este documento, y el defecto se registró contra el Risk List, que era quien la hacía. Cerrado allí.

#### Test Evaluation Summary

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No declara verificado nada que nadie haya ejecutado | Pass | «Nada del producto»; ningún criterio de aceptación se declara cumplido |
| Una tasa de éxito sobre cero ejecuciones no se presenta como cero | Pass | «Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia» |
| El registro de defectos vacío no se presenta como ausencia de defectos | Pass | «Mide la ausencia de pruebas, no la ausencia de defectos» |
| Cada requisito declarado tiene objeto de prueba, sin inflar | Pass | NFR-002 marcado Parcial con la mitad del parque atribuida a Infraestructura (CON-016); BG-001 declarado fuera del esfuerzo por falta de línea base |
| No fabrica umbrales ni cuentas de prueba | Pass | Sin cifra de cobertura, sin recuento de casos, sin porcentaje |
| No se atribuye veredictos que no le tocan | Pass | Declara que no bloquea el hito y que el LCO no se alcanza en él |

Sin hallazgos desde esta lente.

#### Change Request

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Una issue por CR, con transiciones de etiqueta y no issues nuevas | Pass | El diagrama de ciclo de vida y su nota |
| Severidad y prioridad como ejes independientes, con el CCM como único asignador de prioridad | Pass | Convenio de etiquetas y el ejemplo de la errata trivial con prioridad alta |
| El análisis de impacto tiene sus cuatro partes | Pass | Artefactos con identificador, coste en las dos monedas, calendario por iteración y nunca por fecha, dictamen de arquitectura cuando el cambio lo exige |
| El estado declarado coincide con el tracker | Pass | El ledger declara el registro vacío; no hay issues abiertas en el SCM |
| El ledger no duplica el estado vivo del SCM | Pass | Lista lo abierto con su rol dueño y remite el estado vivo a la issue |

Sin hallazgos desde esta lente. Ninguno de los dos Major abiertos de este hito abre una Change Request: los dos son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance.

#### Iteration Assessment

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No se le exige describir la iteración que este hito está revisando | Pass | Su dueño la escribe en el punto de contacto posterior a esta revisión; su estado no es defecto ni condición de la puerta |
| No convierte en logro lo que nadie midió | Pass | Se lee como registro de la iteración 1, con su gasto medido, y no declara cumplido ningún hito |
| No se presenta ninguna cifra de gasto como pronóstico ni como velocidad | Pass | No hay fase cerrada, así que no hay pronóstico; CON-009 prohíbe fijar un tope |

Sin hallazgos desde esta lente.

#### Distribución de los defectos del hito

```plantuml
@startuml
title Hallazgos del hito LCO — cierre de la iteracion 1 y hallazgos de la iteracion 2 (Inception iteracion 2)

hide empty members
skinparam shadowing false
skinparam classBackgroundColor #FFFFFF
skinparam classFontStyle bold

class "CERRADOS POR ESTA LENTE — 2" as CLOSED {
  Risk List#F1 Minor contained-defect · la escala cita la linea base IARI
  Iteration Plan#F1 Major consumed-defect · ejercido distinto de retirado
}

class "CERRADOS POR OTRAS LENTES — 4" as OTHER {
  SAD#F1 Major trace-gap · cerrado por la lente tecnica
  SAD#F2 SAD#F3 SAD#F4 Minor · cerrados por la lente tecnica
}

class "ABIERTOS AL CERRAR ESTA REVISION — 2" as OPEN {
  Use-Case Model#F1 Major trace-gap · lente tecnica
  Iteration Plan#F2 Major consumed-defect · lente de gestion
}

class "CRITICAL — 0" as CRIT {
  ninguna decision reservada
  al stakeholder queda sin preguntar
}

class "MINOR ABIERTOS — 0" as MIN {
  los cuatro de la iteracion 1
  quedaron cerrados
}

CLOSED -[hidden]- OTHER
OTHER -[hidden]- OPEN
CRIT -[hidden]- MIN

note bottom of OPEN
  Solo Iteration Plan#F2 es de esta lente.
  Use-Case Model#F1 lo cierra la lente que lo emitio.
end note

note bottom of CLOSED
  Cada cierre se verifico contra el contenido
  persistido, no contra el relato del cambio.
end note
@enduml
```

**Ninguno de los dos Major abiertos es Critical, y la razón importa.** Ninguno exige una decisión que solo el stakeholder pueda tomar: ni toca alcance declarado, ni presupuesto, ni seguridad, ni frontera de integración, ni residencia de datos. Los dos son corrección de contenido dentro de lo ya declarado y sus dueños están nombrados. Por eso el hito no escala como duda consecuente — pero tampoco se sanciona, porque un Major abierto retiene la puerta aunque no exija una decisión.

### Review Coordinator lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Línea de hallazgos de la que sale este veredicto, para que sea auditable.**

`[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment, Review Record; unread=none; open Critical=0; open Major=2 [Use-Case Model#F1, Iteration Plan#F2]; open Minor=1 [Iteration Plan#F1]`

Un hallazgo cuenta como abierto si su campo `resolution` es nulo. El texto de un artefacto que dice «resuelto» no es una resolución y no se ha contado como tal.

**Ledger consolidado del hito.** Copiado de `read_artifact_findings` artefacto por artefacto, sin reclasificar severidad ni reasignar dueño. La columna «Estado» refleja el campo `resolution` del ledger, que es su dueño.

| # | Clave | Severidad | Criterio | Artefacto | Lente emisora | Dueño del rework | Estado |
|---|---|---|---|---|---|---|---|
| 1 | `SAD#F1` | Major | `trace-gap` | Software Architecture Document | Reviewer | Software Architect | Cerrado |
| 2 | `Iteration Plan#F1` | Major | `consumed-defect` | Iteration Plan | Management Reviewer | Project Manager | Cerrado |
| 3 | `SAD#F2` | Minor | `contained-defect` | Software Architecture Document | Reviewer | Software Architect | Cerrado |
| 4 | `SAD#F3` | Minor | `contained-defect` | Software Architecture Document | Reviewer | Software Architect | Cerrado |
| 5 | `SAD#F4` | Minor | `contained-defect` | Software Architecture Document | Reviewer | Software Architect | Cerrado |
| 6 | `Risk List#F1` | Minor | `contained-defect` | Risk List | Management Reviewer | Project Manager | Cerrado |
| 7 | `Use-Case Model#F1` | Major | `trace-gap` | Use-Case Model | Reviewer | System Analyst | **Abierto** |
| 8 | `Iteration Plan#F2` | Major | `consumed-defect` | Iteration Plan | Management Reviewer | Project Manager | **Abierto** |
| 9 | `Iteration Plan#F1` | Minor | `contained-defect` | Iteration Plan | Reviewer | Project Manager | **Abierto** |

Las claves 2 y 9 comparten identificador porque son dos hallazgos de dos lentes distintas sobre el mismo artefacto: el ledger está particionado por artefacto y por lente emisora, y un `#F1` de dos lentes son dos hallazgos. El ledger es la única fuente de verdad de este estado.

**El defecto que retiene el hito, en una frase cada uno.**

`Use-Case Model#F1` — cuatro aristas `Realizes` de COMP-004 marcadas «SUSPECT → System Analyst» desde la corrección de `SAD#F4`. La corrección cambió lo que COMP-004 hace y el dueño de los cuatro casos de uso que realiza no ha confirmado por escrito que sigan siendo ciertos contra el componente de hoy. Ningún caso de uso contradice el comportamiento nuevo; lo que falta es la confirmación escrita y la retirada del marcador.

`Iteration Plan#F2` — el plan declara el baseline de requisitos preservado porque «ningún hallazgo ni CR lo alcanza», y el ledger sostiene lo contrario. La consecuencia es doble: la iteración no tiene ítem de trabajo que cierre ese Major ni criterio de salida que lo verifique, y puede llegar a la re-sanción con un hallazgo que ningún rol ha recibido orden de cerrar.

`Iteration Plan#F1` — el plan afirma el estado de `SAD#F1`, que es del ledger. No lo consume ningún rol y no retiene el hito: es Minor y se corrige después de los Major, en el mismo turno de su dueño.

**Ninguno de los tres es Critical, y la razón importa.** Ninguno exige una decisión que solo el stakeholder pueda tomar: no tocan alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Los tres son corrección de contenido dentro de lo ya declarado, con dueño nombrado. El hito no escala como duda consecuente — pero tampoco se sanciona, porque un Major abierto retiene la puerta aunque no exija una decisión.

**Conflictos entre lentes: uno arbitrado, ninguno pendiente.** La lente de gestión registró `Iteration Plan#F2` después de haber cerrado `Iteration Plan#F1`, y declaró expresamente que un defecto cerrado y otro abierto sobre el mismo documento no se compensan. La consolidación lo respeta: el cierre de `F1` queda como está y `F2` entra como hallazgo abierto con clave propia. Ninguna lente contradijo a otra en un juicio sobre el mismo artefacto, y ningún defecto quedó registrado por dos lentes bajo dos claves.

**Distribución de los defectos del hito.**

```plantuml
@startuml
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
title Efectividad de la revision de hito LCO - cobertura, defectos por artefacto y estado de resolucion (Inception, iteracion 2)

hide empty members

package "Cobertura del evento de revision" {
  class "Artefactos persistidos\n11" as P
  class "Artefactos revisados\n11" as R
  class "Cobertura\n100 %" as COV
}

package "Hallazgos emitidos en el hito - iteraciones 1 y 2" {
  class "Critical\n0" as CR
  class "Major\n4" as MA
  class "Minor\n5" as MI
  class "Info\n0" as IN
}

package "Estado al cerrar esta consolidacion" {
  class "Cerrados\n6" as CL
  class "Abiertos\n3" as OP
}

package "Defectos por artefacto" {
  class "Software Architecture Document\n4 - 1 Major, 3 Minor - todos cerrados" as D1
  class "Iteration Plan\n3 - 2 Major, 1 Minor - 1 cerrado, 2 abiertos" as D2
  class "Use-Case Model\n1 - 1 Major - abierto" as D3
  class "Risk List\n1 - 1 Minor - cerrado" as D4
  class "7 artefactos\n0" as D5
}

package "Rework remanente" {
  class "Cierra el System Analyst\nUse-Case Model F1" as RW1
  class "Cierra el Project Manager\nIteration Plan F2 y F1 Reviewer" as RW2
}

P --> COV
R --> COV
CR -[hidden]- MA
MA -[hidden]- MI
MI -[hidden]- IN
CL -[hidden]- OP
D1 -[hidden]- D2
D2 -[hidden]- D3
D3 -[hidden]- D4
D4 -[hidden]- D5
RW1 -[hidden]- RW2

note right of COV
  Numerador y denominador de este evento.
  El hito no se decide sobre un subconjunto.
end note

note bottom of CL
  Cada cierre lo materializo la lente emisora
  con resolve_artifact_finding, verificado
  contra el contenido persistido.
end note

note bottom of OP
  Los tres abiertos son de lectura de los
  propios documentos: ninguno toca alcance,
  presupuesto, seguridad, frontera de
  integracion ni residencia de datos.
end note

note bottom of RW2
  No se reporta esfuerzo en horas ni eficiencia
  de eliminacion: la primera unidad no la produce
  este sistema y la segunda exige pruebas de
  producto que Inception no ejecuta.
end note
@enduml
```

**Lectura de las métricas, que es lo único que las convierte en información.** La cobertura es del 100 % sobre los artefactos persistidos y no es un logro: es la condición de entrada. La concentración de tres de los nueve hallazgos en el Iteration Plan y de cuatro en el Software Architecture Document dice que el defecto no es sistemático en el baseline sino local a dos documentos, y que en el SAD los cuatro son de la misma naturaleza —identificadores y afirmaciones separados de su dueño real—. La correlación que sí importa: los tres hallazgos abiertos son consecuencia de correcciones hechas en esta iteración, no defectos preexistentes; el rework produce defectos vecinos y el ledger los captura, que es lo que debe ocurrir. No se reporta eficiencia de eliminación de defectos ni esfuerzo de rework: la primera exige defectos hallados en prueba frente a defectos hallados en revisión, y en Inception no se ejecuta prueba de producto; el segundo exige horas medidas, unidad que este sistema no produce. Reportarlos con una cifra habría sido inventarlos.

**Ninguna duda consecuente abierta desde esta lente.** No se emite `REQUIRES_USER_INPUT`: las dos preguntas que eran del stakeholder —el alcance y la confirmación de FR-011 y FR-012— quedaron respondidas en la iteración 1, y la sanción se le volvió a preguntar en esta iteración y su respuesta está registrada. La pregunta sobre el fichaje sin salida sigue fuera de este ciclo por decisión suya.

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I3 -->

#### Cierres materializados en esta revisión

Dos cierres, los dos por esta lente, cada uno verificado contra el contenido persistido del artefacto y contra el grafo de traza.

[PLAN] artifacts × prior findings of this lens with resolution==null: Use-Case Model: [0], Iteration Plan: [1]. TOTAL: 2.
[PROGRESS] artifact=Use-Case Model (1/2), finding index=0 (1/2 total), decision=Resolved.
[PROGRESS] artifact=Iteration Plan (2/2), finding index=1 (2/2 total), decision=Resolved.
[EXIT] S_RECONCILE complete: closed=2, deferred=0, rejected=0, left-open=0. Total disposed: 2 of 2.

| Clave | Severidad | Qué se verificó | Estado |
|---|---|---|---|
| `Use-Case Model#F1` | Major | La sección «Confirmación de las cuatro aristas `Realizes` de COMP-004» contrasta los cuatro casos de uso contra el contrato vigente del componente, anclada a `SS-F-08`; y el grafo devuelve las cuatro aristas sin marca de sospecha, que era la condición de cierre que el propio hallazgo fijó | Resuelto |
| `Iteration Plan#F1` | Minor | La frase que afirmaba el estado de `SAD#F1` ya no está; E4 enuncia la propiedad como criterio de salida y el ítem 5 la ejecuta como barrido | Resuelto |

#### Trabajo que esta revisión deja abierto, con su dueño

| Clave | Sev. | Artefacto | Dueño del rework | Qué cierra el defecto |
|---|---|---|---|---|
| `SAD#F5` | Major | Software Architecture Document | Software Architect | La fila «Operación de fichar» de «Size and Performance» describe una sola escritura, la marca, y el argumento de rendimiento es el que ADR-004 sostiene. Comprobación de cierre: ninguna línea del documento atribuye a la ruta de fichar una escritura en COMP-006, y la tabla coincide con ADR-004, con la tabla de mecanismos y con la tabla de Quality |
| `Iteration Plan#F2` | Major | Iteration Plan | Project Manager | Queda un solo roadmap y un solo plan fino en el documento: el de ocho iteraciones y el de la iteración 3. Comprobación de cierre: ninguna sección titulada «Roadmap grueso» ni «Iteración en curso» aparece dos veces, y ninguna mención de siete iteraciones sobrevive fuera del historial de commits |
| `Test Evaluation Summary#F1` | Minor | Test Evaluation Summary | Test Manager | La regla del criterio de entrada se enuncia sin dar por pendiente una confirmación ya producida, y la cita de la CI es la vigente o se sustituye por la remisión a la CI del proyecto. No retiene el hito y se corrige después de los Major |

**Los dos Major se cierran en el mismo paso y se verifican juntos, pero no se compensan.** Son contradicciones independientes en dos documentos distintos, y cada una la cierra la lente que la emitió. El del SAD es una celda de una tabla que contradice una decisión tomada; el del plan es la coexistencia de dos versiones del mismo documento. Corregir el uno no toca el otro, y ninguna de las dos correcciones mueve una línea de alcance declarado.

**Precedencia del rework, y por qué en ese orden.** El `SAD#F5` va primero porque lo consume un rol que ya construyó su criterio contra la versión correcta: el Test Evaluation Summary declara expresamente que un escenario que dé por hecha una segunda escritura mide dos componentes como si fueran uno. El `Iteration Plan#F2` va después porque lo que el stakeholder y el Management Reviewer leen para decidir la sanción es el plan, y hoy reciben dos totales de iteraciones. El Minor va al final porque no lo consume ningún rol.

#### Lo que esta lente aprobó y no convirtió en hallazgo

| Artefacto | Lo que se verificó |
|---|---|
| Use-Case Model | Los diez casos de uso citan un FR declarado y ninguno lleva una cita entre comillas en el hueco de origen; los dos mecanismos transversales siguen fuera del modelo; UC-004 sigue siendo un caso con dos escenarios y no dos casos de uso |
| Supplementary Specification | `SS-F-08` es una regla declarada y verificable, y es lo que hace comprobable el cierre de `Use-Case Model#F1`; `SS-P-04` y `SS-R-08` son dos ausencias declaradas con su razón, no huecos |
| Development Case | Los seis disparadores §5.2 auditados uno a uno contra su condición; ninguno disparado, y los que dependen de fase se reevalúan al abrir Elaboration. Ningún disparador injustificado |
| Risk List | Las ocho filas de trazabilidad contrastadas contra el grafo: coinciden una a una y usan `Traza hacia` solo para `DependsOn` |
| Change Request | El ledger declara el registro vacío y el tracker lo confirma; ninguno de los tres hallazgos de esta revisión abre una Change Request porque ninguno toca alcance |
| SCM | Sin pull requests abiertas que disponer, sin código de producción en Inception, y la CI en verde sobre `main` |

#### Lo que esta lente no deja abierto

Ninguna duda consecuente. Ninguno de los tres hallazgos exige una decisión que solo el stakeholder pueda tomar: no tocan alcance, presupuesto, seguridad, frontera de integración ni residencia de datos. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder, y esta lente no la reabre.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Hallazgos previos de esta lente pendientes de cierre: cero.** Se consultó el registro de hallazgos de los cuatro artefactos donde Business Modeling dejaría rastro —Use-Case Model, Vision, Supplementary Specification y Development Case— y ninguno tiene un hallazgo emitido por `BusinessReviewer`. La iteración 1 de Inception cerró esta lente sin emitir hallazgo alguno, de modo que no hay nada que verificar contra el contenido de hoy ni nada que cerrar con `resolve_artifact_finding`.

**Comprobación de deduplicación.** Ningún defecto de negocio se registra como hallazgo nuevo en esta iteración. El único hallazgo abierto del hito sobre los artefactos de esta lente es `Use-Case Model#F1`, de la lente técnica y con su dueño ya nombrado: no se re-emite aquí bajo clave propia. Un defecto, una fila en el ledger, cerrado por la lente que lo emitió.

**Acciones que esta lente no ordena, y por qué.** No pide al System Analyst ni al Business Process Analyst ninguna corrección: no hay defecto de negocio que corregir. No pide al Process Engineer revisar el disparador de §4: la clasificación está registrada, es coherente con la prosa del Development Case y se confirma contra los hechos del alcance en esta misma revisión. No pide al Software Architect nada: la arquitectura no es de esta lente y sus hallazgos ya constan con dueño.

**Una acción que sí queda anotada, para que no se pierda en Elaboration.** El disparador de Glossary §5.2 no se cumple hoy, y con razón: el vocabulario del dominio es el corriente de una intranet de RRHH. Pero cuando Elaboration abra, la reevaluación de los seis OPTIONAL debe volver a mirarlo con dos términos que ya exigen precisión y que hoy fijan el alcance y la Supplementary Specification: «categoría del trabajador» —con sus cuatro valores y la posibilidad de quedar vacía— y «noticia destacada». No es un hallazgo ni una orden: es la condición bajo la cual el disparador podría cambiar, y la anota esta lente porque es la única que la mira desde el negocio.

```plantuml
@startuml
title Ciclo de vida de los hallazgos de esta lente — de la evaluacion al cierre (Inception, iteracion 2)

hide empty description
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

state "Comprobacion de aplicabilidad\n7 criterios sobre el alcance declarado" as COMP
state "Hallazgo de negocio" as HAL
state "Registro\nrecord_artifact_finding" as REC
state "Cierre por esta lente\nresolve_artifact_finding" as CIE
state "Sin hallazgo\n0 en las cuatro bandas" as SIN

[*] --> COMP
COMP --> HAL : algun criterio falla
COMP --> SIN : los siete pasan
HAL --> REC
REC --> CIE : el dueno corrige y esta lente verifica

state "Inception iteracion 1" as I1 {
  state "0 hallazgos emitidos" as I1a
}
state "Inception iteracion 2" as I2 {
  state "0 previos abiertos" as I2a
  state "0 nuevos emitidos" as I2b
}

SIN --> I1a
SIN --> I2b
I1a --> I2a

note bottom of SIN
  Un cero que se sostiene dos iteraciones
  no es una lente que no mira: es una
  disciplina que no debia ejecutarse.
end note

note right of CIE
  No se ha ejecutado en esta iteracion
  porque no habia nada que cerrar.
end note
@enduml
```

**Lo que esta lente deja constancia de haber verificado y no de haber supuesto.** Que los diez casos de uso tienen FR declarado, que las cinco reglas de negocio declaradas conservan sus cuatro propiedades, que las siete familias de Business Modeling tienen destino conocido, y que el cuarto control del directorio no es alcance añadido. Cada una de esas cuatro verificaciones podía haber fallado; ninguna falló.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

#### Cierre de los hallazgos de esta lente

Los dos hallazgos que esta lente tenía abiertos se cerraron en esta iteración con `resolve_artifact_finding`, cada uno verificado contra el contenido persistido del artefacto y no contra el relato de la corrección.

| Hallazgo | Severidad | Criterio | Qué se verificó para cerrarlo | Estado |
|---|---|---|---|---|
| `Risk List#F1` | Minor | `contained-defect` | «Risk Classification» declara la escala como la de magnitud de la línea base IARI, con sus tres tablas reproducidas para que se audite sin abrir otra fuente, y afirma que la magnitud es la banda de la exposición y no se elige. La cita al §9.10 de un Development Case que no la contiene ya no aparece ni en el texto ni en el diagrama. Ninguna banda ni valor cambió: la aritmética P × I sigue correcta en los ocho | Resuelto |
| `Iteration Plan#F1` | Major | `consumed-defect` | La sección de Elaboration It-1 define «ejercido» frente a «retirado» y declara que ninguno de los cuatro Significant se retira allí. La tabla riesgo por riesgo coincide con el Risk List: R001 se ejerce contra el directorio de prueba con puesto y extensión vacíos; R003 figura como «Aceptado, sin mitigación del lado del equipo» y el plan no le atribuye ninguna; R004 y R005 se confrontan por escenario con su causa nombrada y aceptada. La selección de UC-001, UC-003 y UC-009 no cambió | Resuelto |

[PLAN] artifacts × prior MR findings: Risk List [0] → Resolved; Iteration Plan [0] → Resolved. TOTAL: 2.
[PROGRESS] artifact=Risk List (1/2), finding index=0 (1/2 total), decision=Resolved.
[PROGRESS] artifact=Iteration Plan (2/2), finding index=0 (2/2 total), decision=Resolved.
[EXIT] S_RECONCILE complete: closed=2, deferred=0, rejected=0, left-open=0. Total: 2 of 2.

**Lo que el cierre del Major no significa.** El Major de esta lente se cerró porque el plan ya no promete una mitigación que el registro desmiente; eso no cierra el hito. Al releer el plan contra el ledger apareció un defecto distinto, registrado como `Iteration Plan#F2`: el plan declara preservado el baseline de requisitos mientras el ledger tiene abierto un Major sobre el Use-Case Model, y por eso la iteración no asigna trabajo para cerrarlo. Un defecto cerrado y otro abierto sobre el mismo documento no se compensan.

#### Lo que el stakeholder respondió

Esta lente es la única que pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Su respuesta es el registro; no se le pide firma a ninguna otra persona ni se anota como documentación ausente.

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| Revisión del hito LCO con el veredicto Go condicional, 0 Critical y 2 Major abiertos, y 6 hallazgos cerrados desde la iteración 1: ¿sancionas avanzar más allá del LCO hacia Elaboration? | **No** | **Stakeholder sanction: REFUSED** — no hay sanción de avance. El LCO no se alcanza en esta iteración |
| ¿Algo que el equipo deba saber: una decisión, una corrección, una prioridad? | «no avanzamos hasta que los major findings están-en corregidos y si se pueden cerrar los menores después de corregirlos mejor» | **Stakeholder finding** — la orden es no avanzar hasta que los hallazgos Major estén corregidos, y cerrar los menores si se pueden tras corregirlos |

**Stakeholder confirmation: CONFIRMED** — el alcance y los objetivos quedaron confirmados en la iteración 1 y esta revisión no los ha reabierto: ningún hallazgo de este hito toca una línea de alcance declarado, y las dos preguntas que eran suyas —el alcance y la confirmación de FR-011 y FR-012— ya quedaron preguntadas y respondidas. Volver a preguntar lo decidido no es diligencia, es reabrir una decisión cerrada.

**La orden se registra como suya y no se reclasifica.** No es una recomendación del equipo ni una prioridad del coordinador: es la condición que el stakeholder pone al avance. Su efecto práctico sobre esta iteración es que los dos Major abiertos son el trabajo pendiente del hito y que los Minor se cierran en el mismo paso si se puede — y en este hito no queda ningún Minor abierto, porque los cuatro de la iteración 1 y el de esta lente se cerraron. La orden no crea trabajo nuevo: nombra el que el ledger ya tiene.

#### Trabajo que esta revisión deja abierto, con su dueño

| Hallazgo | Severidad | Artefacto | Dueño del rework | Qué cierra el defecto |
|---|---|---|---|---|
| `Use-Case Model#F1` | Major | Use-Case Model | System Analyst | Confirmar por escrito, caso por caso, que UC-001, UC-004, UC-008 y UC-009 siguen siendo ciertos contra el COMP-004 que el SAD declara hoy —una única escritura por pulsación, sin registro de auditoría— y retirar entonces el marcador de sospecha de las cuatro aristas. La verificación es el grafo sin marca «SUSPECT», no la frase en el documento. Lo cierra la lente Reviewer, que lo emitió |
| `Iteration Plan#F2` | Major | Iteration Plan | Project Manager | Añadir al plan fino el ítem de trabajo que cierra `Use-Case Model#F1` y un criterio de salida que lo verifique —por ejemplo, que ninguna arista del grafo quede marcada «SUSPECT» al cierre de la iteración—, y ajustar en el mismo paso el objetivo O3 y la fila del System Analyst del perfil de agentes para que dejen de declarar el baseline de requisitos preservado sin trabajo. Lo cierra esta lente |

**Los dos Major se cierran en el mismo paso y se verifican juntos.** El del plan asigna el trabajo; el del modelo es el trabajo. Corregir solo el plan deja un criterio de salida que exige algo que nadie ha hecho; corregir solo el modelo deja el plan declarando preservado lo que ya cambió. La secuencia que los cierra: el Project Manager añade el ítem y el criterio, el System Analyst escribe la confirmación y retira el marcador, la lente Reviewer cierra `Use-Case Model#F1` sobre el grafo y esta lente cierra `Iteration Plan#F2` sobre el plan corregido.

#### Lo que esta lente no dejó abierto y conviene que el hito vea

| Artefacto | Lo que se verificó y no se convirtió en hallazgo |
|---|---|
| Risk List | Los ocho riesgos con magnitud derivada y no elegida, la escala ya citada a la línea base IARI, y los cuatro Significant con la concesión previa de STK-001 |
| Test Evaluation Summary | NFR-002 se declara verificable solo en su mitad del portal, y BG-001 queda fuera del esfuerzo de prueba porque el stakeholder no declaró línea base. Declararlo así es más correcto que fabricar una cifra |
| Development Case | Los seis disparadores §5.2 auditados uno a uno contra su condición; ninguno disparado, y los que dependen de fase se reevalúan al abrir Elaboration |
| Vision | BG-001 no verificable en lugar de con una línea base inventada; exclusiones reproducidas sin tratarse como huecos; Keycloak dentro de la red corporativa (CON-005) |
| Change Request | El ledger declara el registro vacío y coincide con el tracker; ningún Major de este hito abre una Change Request porque ninguno toca alcance |
| Iteration Assessment | No se le exige describir la iteración que este hito revisa: su dueño la escribe después |

#### Tratamiento de los riesgos Significant, tal como el plan lo declara ahora

```plantuml
@startuml
title Postura de tratamiento por riesgo Significant — ejercido, aceptado o retirado (Inception iteracion 2)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold

class "R001 huecos de puesto y extension en AD" as R1 {
  magnitud : Significant · 3 x 3
  tratamiento : se ejerce contra el directorio sustituto
  retirado : no — el relleno es de la organizacion (CON-013)
}

class "R003 cola del gate humano de validacion" as R3 {
  magnitud : Significant · 3 x 4
  tratamiento : ninguna mitigacion del lado del equipo
  acotacion : techo de 14 dias de cola, sin estimacion
  contingencia : otra iteracion
}

class "R004 divergencia entre sustitutos y sistemas reales" as R4 {
  magnitud : Significant · 3 x 4
  tratamiento : escenario de prueba; la causa se acepta
  retirado : no — el equipo no opera los sistemas reales
}

class "R005 hora del fichaje sellada por el cliente" as R5 {
  magnitud : Significant · 3 x 3
  tratamiento : escenario con reloj desviado; la causa se acepta
  retirado : no — es una regla declarada (CON-021)
}

class "LO QUE EL PLAN AFIRMA AHORA" as NOW {
  ejercido_distinto_de_retirado : declarado en el plan
  mitigacion_atribuida_a_R003 : ninguna
  riesgos_retirados_en_Elaboration_It_1 : cero
  coincidencia_con_el_Risk_List : verificada
}

R1 --> NOW
R3 --> NOW
R4 --> NOW
R5 --> NOW

note bottom of NOW
  Es la comprobacion que cerro Iteration Plan#F1:
  el plan y el registro dicen lo mismo del mismo riesgo.
end note
@enduml
```

**Ningún riesgo Significant se retira en Elaboration It-1, y el plan ya no promete lo contrario.** Dos de los cuatro tienen su causa fijada por una regla declarada —CON-021 para R005, y la separación entre sustitutos y sistemas reales para R004—, y el tercero no tiene mitigación posible del lado del equipo. Esa es la razón por la que el tratamiento de R003 vive acotado en el Risk List y no en el plan: la cola de un gate humano no la acorta el equipo que la espera.

### Review Coordinator lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Cierres materializados en esta revisión: seis.** Los seis se materializaron con `resolve_artifact_finding` por la lente que los emitió, cada uno verificado contra el contenido persistido del artefacto y no contra el relato de la corrección. Esta lente no escribió ninguno de esos cierres y no los sustituye: consolida el estado que el ledger ya tiene.

| Clave | Severidad | Lente que cerró | Qué se verificó para cerrarlo |
|---|---|---|---|
| `SAD#F1` | Major | Reviewer | `NFR-002` pasa a tener dos aristas `Derives` —COMP-001 y COMP-006— y una subsección que reparte las dos mitades del requisito entre el portal y el parque (CON-016, CON-017) |
| `SAD#F2` | Minor | Reviewer | El barrido del documento no devuelve ningún identificador de tres dígitos; `COMP-303` no aparece |
| `SAD#F3` | Minor | Reviewer | La columna «Iteración propuesta» ya no existe; el SAD delega la iteración en el Iteration Plan y conserva el orden por significación |
| `SAD#F4` | Minor | Reviewer | El diagrama de UC-001 no tiene participante AUD; la decisión consta con su efecto sobre SS-P-02 y en ADR-004 |
| `Iteration Plan#F1` | Major | Management Reviewer | La sección de Elaboration It-1 distingue «ejercido» de «retirado» y declara que ninguno de los cuatro Significant se retira allí; la tabla coincide con el Risk List |
| `Risk List#F1` | Minor | Management Reviewer | La escala se cita a la línea base IARI con sus tres tablas reproducidas; ninguna banda ni valor numérico cambió |

**La orden del stakeholder, registrada como suya y no reclasificada.** Ante la pregunta de qué debía saber el equipo, respondió que no se avanza hasta que los Major estén corregidos y que se cierren los menores después de corregirlos si se puede. Se registra como **Stakeholder finding**: es la condición que el stakeholder pone al avance, no una recomendación del equipo ni una prioridad del coordinador. No crea trabajo nuevo — nombra el que el ledger ya tiene: los dos Major abiertos y el Minor abierto son el rework de esta iteración, y ninguno de los tres toca una línea de alcance declarado.

**Acciones abiertas, con dueño, remedio y la condición verificable que cierra cada una.**

| Clave | Sev. | Dueño | Acción | Qué la cierra — verificación, no promesa |
|---|---|---|---|---|
| `Iteration Plan#F2` | Major | Project Manager | Añadir al plan fino el ítem de trabajo que cierra `Use-Case Model#F1` y un criterio de salida que lo verifique; ajustar el objetivo O3 y la fila del System Analyst del perfil de agentes para que dejen de declarar el baseline de requisitos preservado sin trabajo | Existe el ítem, existe el criterio, y ninguna de las tres afirmaciones sigue diciendo que el Use-Case Model se preserva. Lo cierra la lente Management Reviewer, que lo emitió |
| `Use-Case Model#F1` | Major | System Analyst | Confirmar por escrito, caso por caso, que UC-001, UC-004, UC-008 y UC-009 siguen siendo ciertos contra el COMP-004 que el SAD declara hoy —una única escritura por pulsación, sin registro de auditoría— y retirar el marcador de sospecha de las cuatro aristas | El grafo de traza sin marca «SUSPECT» sobre COMP-004, no la frase en el documento. Lo cierra la lente Reviewer, que lo emitió |
| `Iteration Plan#F1` | Minor | Project Manager | Sustituir la frase que afirma el estado de `SAD#F1` por la cita del identificador o por referencia al criterio de salida E1, y barrer las dos apariciones del mismo patrón al final de la sección | El plan cita el identificador sin afirmar su estado. No retiene el hito y se corrige después de los Major |

**Orden de ejecución, y por qué ese orden.** Los dos Major se cierran en el mismo paso y se verifican juntos: `F2` asigna el trabajo y `F1` del modelo es el trabajo. Corregir solo el plan deja un criterio de salida que exige algo que nadie ha hecho; corregir solo el modelo deja el plan declarando preservado lo que ya cambió. El Minor va al final porque no lo consume ningún rol y no depende de él ningún criterio de salida.

```plantuml
@startuml
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6
title Ciclo de vida de un hallazgo del hito y secuencia de rework que desbloquea la puerta (Inception, iteracion 2)

hide empty description

[*] --> REG
state "Registrado - record_artifact_finding" as REG
state "Abierto - dueño y remedio asignados" as OPEN
state "Corregido por el dueño del artefacto" as FIXED
state "Verificado por la lente emisora" as VERIF
state "Cerrado - resolve_artifact_finding" as CLOSED

REG --> OPEN : severidad por criterio, no por eleccion
OPEN --> FIXED
FIXED --> VERIF : se relee el contenido persistido
VERIF --> CLOSED : la correccion cierra el defecto
VERIF --> OPEN : no lo cierra\nse re-registra bajo la misma clave

state "SECUENCIA QUE DESBLOQUEA EL HITO" as SEQ {
  state "1. Project Manager - Iteration Plan#F2\nitem de trabajo + criterio de salida" as S1
  state "2. System Analyst - Use-Case Model#F1\nconfirmacion caso por caso, marcador retirado" as S2
  state "3. Reviewer cierra Use-Case Model#F1\nsobre el grafo sin SUSPECT" as S3
  state "4. Management Reviewer cierra Iteration Plan#F2\nsobre el plan corregido" as S4
  state "5. Project Manager - Iteration Plan#F1\ncita del identificador sin afirmar estado" as S5
  state "6. Re-sancion del stakeholder" as S6
}

S1 --> S2
S2 --> S3
S3 --> S4
S4 --> S5
S5 --> S6

note bottom of SEQ
  El paso 1 asigna el trabajo y el 2 es el trabajo:
  corregir solo el plan deja un criterio que exige
  algo que nadie hizo; corregir solo el modelo deja
  el plan declarando preservado lo que ya cambio.
end note

note right of CLOSED
  Cierra solo la lente que emitio el hallazgo.
  El ReviewCoordinator consolida el estado:
  no lo altera y no cierra por otros.
end note
@enduml
```

**Escalamiento: ninguno activado, y por qué.** No hay hallazgo fuera de plazo — el ledger no registra vencimientos y la iteración acaba de cerrar. No hay non-compliance de procedimiento: las tres lentes convocadas ejecutaron y los 11 artefactos estaban en su estado persistido. No hay patrón sistémico que elevar al CCB: los defectos están contenidos en tres documentos y los tres abiertos son consecuencia directa del rework de esta iteración, no de una práctica que cruce iteraciones. Ninguno de los tres abre una Change Request: los tres son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance.

**Lo que esta lente no pide.** No pide producir artefactos OPTIONAL: los seis están evaluados por el Development Case y ninguno disparado, y esta revisión no reabre esa decisión. No pide recortar alcance para que el hito cierre, que es lo que CON-009 y la condición de la aceptación de riesgos prohíben expresamente. No pide la Iteration Assessment: su dueño la escribe en el punto de contacto de la iteración y no puede describir una que aún no ha cerrado.

## Disposition
### Reviewer lens
<!-- review: Inception I3 -->

**Disposición de esta lente: Approved with Changes.** Cero Critical, dos Major abiertos y uno Minor. Los dos Major son contradicciones internas de un documento consigo mismo, no de alcance: cada uno tiene dueño nombrado y la comprobación que lo cierra escrita en el hallazgo. Ninguno de los tres exige una decisión que solo el stakeholder pueda tomar, de modo que esta lente no emite `REQUIRES_USER_INPUT`; y ninguno de los tres abre una Change Request, porque los tres son corrección de contenido dentro de lo ya declarado y ninguno toca una línea de alcance.

**La sanción de avance no es de esta lente.** La pregunta al stakeholder la formula el Management Reviewer y el veredicto consolidado lo emite el ReviewCoordinator. Lo que esta lente aporta es el estado técnico sobre el que ambos deciden, y lo aporta verificado contra el contenido persistido de hoy y contra el grafo de traza, no contra el relato de las correcciones.

```plantuml
@startuml
title Disposicion de la lente tecnica sobre el hito LCO — que retiene la puerta y que no (Inception iteracion 3)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold

class "VEREDICTO DE ESTA LENTE\nApproved with Changes" as V {
  critical : 0
  major_abiertos : 2
  minor_abiertos : 1
  sancion : no la emite esta lente
}

class "RETIENE LA PUERTA — 2 Major" as HOLD {
  SAD#F5 · celda del SAD contradice ADR-004
  Iteration Plan#F2 · dos roadmaps y dos planes vigentes
}

class "NO RETIENE — 1 Minor" as NUR {
  Test Evaluation Summary#F1 · cita de estado y de CI vencida
}

class "EVIDENCIA DE INTEGRIDAD — SCM" as SCM {
  CI : run 47142641989 success sobre main 943f2958
  pull_requests_abiertas : ninguna
  issues_abiertas : ninguna
  codigo_de_produccion_en_Inception : ninguno
}

class "LO QUE ESTA LENTE NO HACE" as NOT {
  no_abre_change_request : los tres son contenido, no alcance
  no_escala_al_stakeholder : ninguno es Critical
  no_emite_la_sancion : es del stakeholder
  no_consolida_el_veredicto : es del ReviewCoordinator
}

V --> HOLD
V --> NUR
HOLD --> SCM : se verifica sobre
SCM --> NOT
NUR --> NOT

note bottom of HOLD
  Los dos son contradicciones internas de un
  documento consigo mismo. Ninguno exige una
  decision fuera del alcance declarado.
end note

note bottom of SCM
  Un Major por exit-criterion-unmet habria
  existido con la CI en rojo, con independencia
  de la calidad de los documentos. No lo hay.
end note
@enduml
```

**Lo que el hito gana en esta iteración, medido en hechos y no en intención.** Los dos Major que retenían la puerta al cerrar la iteración anterior están cerrados, y se cerraron sobre la evidencia que cada uno fijó: el grafo de traza sin marca de sospecha para el del Use-Case Model, y el plan sin afirmaciones sobre el estado de otros artefactos para el suyo. El baseline tiene ahora los 12 requisitos declarados refinados por 10 casos de uso y trazados hasta el componente que los realiza, con las dos mitades de `NFR-002` repartidas entre el portal y el parque en lugar de atribuidas al portal entero. Sobre el SCM: sin pull requests abiertas que disponer, sin código de producción en Inception y con la CI en verde sobre `main`.

**Lo que el hito no gana, y conviene que se lea tal cual.** Los tres defectos que esta revisión registra son consecuencia del rework de la iteración anterior, no defectos preexistentes: corregir el plan produjo dos roadmaps en el mismo documento, y corregir la arquitectura dejó una tabla de resumen que no se barrió con el resto. Es el patrón que el Development Case ya registra en su comprobación previa a persistir y que el ledger captura correctamente. Lo que se concluye no es que el baseline empeore, sino que reescribir un documento que se lee entero mueve el defecto de sitio, y que la corrección de una sección exige releer las tablas de resumen que la resumen.

**Ninguna duda consecuente abierta desde esta lente.** Ninguno de los tres hallazgos toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder, y esta lente no la reabre ni la convierte en requisito.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

#### Disposición de esta lente

**BR-OK-INACTIVE — disciplina NO APLICABLE por §4, sin hallazgos y sin retención del hito.**

| Veredicto | Artefactos |
|---|---|
| Aprobado desde esta lente | Development Case, Vision, Use-Case Model, Supplementary Specification |
| No evaluable por esta lente | Glossary (disparador §5.2 no cumplido), casos de uso de negocio, trabajadores y entidades, realizaciones de BUC (disciplina inactiva) |

**Lo que esta lente aporta al veredicto del hito, en una frase.** Una confirmación acotada y una negativa explícita: la inactividad de Business Modeling está fundada en los hechos del alcance declarado y no solo declarada en una tabla del Development Case, y su no ejecución no deja ninguna familia de elemento de negocio huérfana que otro rol esté rellenando por su cuenta.

**Lo que esta lente no dice, para que no se lea de más.** No certifica la calidad de los diez casos de uso, ni los umbrales de NFR-001 a NFR-003, ni la arquitectura candidata, ni el plan, ni el registro de riesgos. Esas son las lentes técnica y de gestión, y sus hallazgos abiertos —`Use-Case Model#F1` Major, `Iteration Plan#F1` Minor— siguen en el ledger con su dueño y su remedio. **Esta lente no cierra el hito ni lo desbloquea: retira su propia objeción, que era ninguna.**

**Evaluación del disparador de §4, criterio por criterio.** El proyecto no presenta características de negocio que exijan modelado de proceso: no hay ERP, ni BPM, ni rediseño de workflow, ni fusión de organizaciones entre los hechos declarados. El portal sustituye tres rutinas manuales —fichaje en Excel, noticias por correo, PDF de teléfonos— por tres funciones para una sola organización de 200 empleados, y sus diez casos de uso están anclados a procesos que el stakeholder ya declaró, no descubiertos por modelado.

**La distribución de defectos de esta lente.**

```plantuml
@startuml
title Distribucion de defectos de la lente de negocio y veredicto de la disciplina (Inception, iteracion 2)

hide empty members
skinparam shadowing false
skinparam classBackgroundColor #FFFFFF

class "Critical — 0" as CRIT {
  ninguna decision reservada
  al stakeholder queda abierta
}

class "Major — 0" as MAJ {
  ningun contenido de negocio
  sobre el que otro rol construya
}

class "Minor — 0" as MIN {
  ningun defecto contenido
  en un artefacto
}

class "Info — 0" as INFO {
  ninguna observacion que
  registrar como hallazgo
}

class "Aprobados desde esta lente — 4" as CLEAN {
  Development Case
  Vision
  Use-Case Model
  Supplementary Specification
}

class "No evaluables por esta lente" as NA {
  Glossary — disparador no cumplido
  BUC — disciplina inactiva
  Trabajadores y entidades — idem
  Realizaciones de BUC — idem
}

class "VEREDICTO DE LA DISCIPLINA" as VERD {
  codigo : BR-OK-INACTIVE
  fundamento : isBusinessProcessLed = false
  hallazgos_previos_abiertos : 0
  hallazgos_nuevos : 0
  bloquea_el_hito : no
}

CRIT -[hidden]- MAJ
MAJ -[hidden]- MIN
MIN -[hidden]- INFO
CLEAN -[hidden]- NA
NA -[hidden]- VERD

note bottom of CLEAN
  Silencio de esta lente = aprobado desde
  esta lente, tras aplicar su checklist.
end note

note bottom of VERD
  Un cero en las cuatro bandas no es
  indiferencia: es el resultado de siete
  comprobaciones que podian haber fallado.
end note
@enduml
```

**El estado real del hito desde esta lente, sin atribuirse el veredicto del hito.** La sanción del stakeholder se negó en la revisión de la iteración 1 y su orden de rework alcanzaba los Major de otras dos lentes, no los de esta. Esta lente no reabre esa sanción ni la presume concedida: el veredicto formal es del ReviewCoordinator sobre el ledger completo, y desde aquí lo único que se declara es que la lente de negocio no aporta ningún defecto que lo retenga.

| Elemento del hito | Estado desde esta lente | Base |
|---|---|---|
| Hallazgos Critical de negocio | 0 | Ninguna decisión reservada al stakeholder queda abierta por esta lente |
| Hallazgos Major de negocio | 0 | Ningún rol construye sobre contenido de negocio incorrecto |
| Hallazgos Minor de negocio | 0 | Ningún defecto contenido en un artefacto de negocio |
| Aplicabilidad de la disciplina | Inactiva, con fundamento verificado | §4 registrado y confirmado contra los hechos del alcance |
| Familias de negocio sin cubrir | 0 | Mapa de cobertura, siete familias con destino declarado |
| Reglas de negocio declaradas sin auditar | 0 | Cinco de cinco con identificador, origen, anclaje y condición |

**Ninguna duda consecuente abierta desde esta lente.** No se emite `REQUIRES_USER_INPUT`: no hay decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos pendiente de esta revisión. La pregunta abierta del ciclo sobre el fichaje sin salida sigue fuera por decisión del stakeholder, y esta lente no la reabre.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Veredicto de esta lente: Go condicional — con la sanción del stakeholder NO concedida. El hito LCO NO se alcanza en esta iteración.**

Go condicional es el veredicto sobre el estado del proyecto: es viable, el alcance está acordado, los riesgos están clasificados con magnitud derivada y no elegida, el plan no proyecta fechas ni tamaños en unidades que este sistema no mide, y la arquitectura candidata ya tiene todo requisito declarado con elemento que lo realiza en su tabla de traza. Condicional porque dos Major abiertos retienen la puerta: `Use-Case Model#F1` —cuatro aristas `Realizes` de COMP-004 en sospecha desde la corrección de la arquitectura— e `Iteration Plan#F2` —el plan no asigna el trabajo que cierra ese Major—. Y no concedida porque la sanción que el hito requiere no se otorgó: el stakeholder negó el avance y ordenó no avanzar hasta que los Major estén corregidos, cerrando los menores si se puede.

**Lo que se aprueba desde esta lente, y en qué se apoya.**

| Artefacto | Veredicto de esta lente | Base |
|---|---|---|
| Vision | Aprobado | Ninguna cifra sin fuente; BG-001 declarado no verificable en lugar de con una línea base inventada; exclusiones respetadas |
| Use-Case Model | Aprobado desde esta lente | Diez casos de uso que refinan los doce requisitos declarados; los tres arquitectónicamente significativos especificados y UC-004 con sus dos escenarios. El Major que lo alcanza es de la lente Reviewer y no se duplica aquí |
| Supplementary Specification | Aprobado | Umbrales solo los declarados; las dos ausencias declaradas como ausencias |
| Test Evaluation Summary | Aprobado | No declara ejecutado nada que no se ejecutara; ni una cifra sobre cero ejecuciones |
| Development Case | Aprobado | Solo deltas, sin reasignar propiedad ni omitir CORE; política de medición sin tope de gasto |
| Change Request | Aprobado | Severidad y prioridad como ejes independientes; el ledger no duplica el estado del SCM |
| Risk List | Aprobado | Ocho magnitudes con banda derivada y verificada; escala ya citada a la línea base IARI; los cuatro Significant con la aceptación del stakeholder. Su Minor cerrado en esta iteración |
| Iteration Plan | Aprobado con cambios | Coherente con las etapas de la fase, sin tamaños ni fechas, y ya distingue «ejercido» de «retirado». Cambios requeridos por `F2`: el Major no está asignado a ningún ítem ni criterio de la iteración |
| Software Architecture Document | Aprobado | `SAD#F1` con sus dos aristas en el grafo y sus cuatro Minor cerrados. Su Major lo cerró la lente que lo emitió |

**Los cinco criterios de salida, en una línea cada uno.** LCO-1 alcance acordado: cumplido y confirmado por el stakeholder. LCO-2 viabilidad: cumplido. LCO-3 riesgos clasificados: cumplido, con el Minor de esta lente ya cerrado. LCO-4 roadmap y revisiones: cumplido con un Major abierto. LCO-5 arquitectura candidata: cumplido, con NFR-002 trazando a COMP-006 y COMP-001.

**Cuadro de mando de salud — cuatro ejes, ninguno sustituye a otro.**

```plantuml
@startuml
title Cuadro de mando de salud del proyecto — cuatro ejes, Inception iteracion 2

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "ALCANCE" as ALC {
  estado : VERDE
  medida : 12 FR -> 10 UC; 23 CON citadas; 5 AC con iteracion
  sin_origen : ninguna funcionalidad fuera del alcance declarado
  nota : FR-011 y FR-012 confirmados por el stakeholder
}

class "CALENDARIO" as CAL {
  estado : VERDE
  fechas_proyectadas : ninguna, en ningun documento
  tamano_por_item : ninguno, en ninguna unidad
  cola_humana : R003, techo 14 dias, sin estimacion
  plan_asigna_trabajo : NO para Use-Case Model#F1 — Major
}

class "COSTE" as COS {
  estado : VERDE por ausencia declarada
  tope_tokens : CON-009 lo prohibe y el plan no lo fija
  gasto_medido : ninguna fase ha cerrado
  pronostico : ninguno, y no se inventa
  alcance_recortado_para_caber : no
}

class "CALIDAD" as QAL {
  estado : AMBAR — dos Major abiertos
  verificado_por_ejecucion : nada del producto, y no se declara
  hallazgos_major_abiertos : 2
  hallazgos_minor_abiertos : 0
  cerrados_esta_iteracion : 6
}

class "SANIDAD DEL HITO" as HIT {
  criterios_cumplidos : 5 de 5
  criterios_con_defecto : 1 (LCO-4, Major de plan)
  sancion_stakeholder : REFUSED
  veredicto : LCO NO ALCANZADO
}

ALC --> HIT : sostiene
CAL --> HIT : retiene
COS --> HIT : sostiene
QAL --> HIT : retiene

note bottom of COS
  Verde por ausencia, no por margen medido:
  no hay cifra de gasto porque no hay fase
  cerrada. Declararlo de otro modo seria
  inventar una medida.
end note

note bottom of QAL
  El ambar no viene de una prueba fallida
  —no hay pruebas de producto— sino de dos
  hallazgos abiertos que ningun criterio
  de salida cubre todavia.
end note
@enduml
```

**Tres de los cuatro ejes en verde y el hito no se sanciona: eso es deliberado.** El alcance está acotado y trazado, el calendario no proyecta ninguna fecha ni tamaño, y el coste no incurre en el defecto que esta lente persigue —no hay caja de tokens, ni alcance recortado para caber en una estimación—. Lo que retiene la puerta es el eje de calidad: dos Major abiertos, uno de ellos porque el plan no asigna el trabajo que los cierra. Y aun con los cuatro ejes en verde el hito no se cerraría, porque la sanción es afirmativa y no se presume.

**El estado del hito y la única transición disponible.**

```plantuml
@startuml
title Estado del hito LCO y la transicion que el stakeholder habilita (Inception iteracion 2)

hide empty description
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

[*] --> Evaluando : los 11 artefactos y la evidencia\nde grafo y de SCM inspeccionados

state "Evaluando los cinco criterios LCO" as Evaluando
Evaluando : LCO-1 y LCO-2 CUMPLIDOS
Evaluando : LCO-3 y LCO-5 CUMPLIDOS tras cerrar el Minor y el Major de arquitectura
Evaluando : LCO-4 CUMPLIDO con un Major nuevo

state "Sancion solicitada" as Solicitada
Solicitada : alcance CONFIRMADO desde la iteracion 1
Solicitada : sancion de avance REFUSED

state "LCO NO ALCANZADO" as NoAlcanzado
NoAlcanzado : 2 Major abiertos\nsancion no concedida

state "Rework ordenado por el stakeholder" as Rework
Rework : Iteration Plan#F2 el plan asigna el trabajo
Rework : Use-Case Model#F1 el System Analyst lo escribe
Rework : los menores ya estan cerrados

state "Re-revision y re-sancion" as ReSan
ReSan : cada lente verifica y cierra los suyos
ReSan : se vuelve a preguntar al stakeholder

state "LCO alcanzado" as Alcanzado
Alcanzado : cero Major abiertos + sancion concedida

Evaluando --> Solicitada : la evaluacion esta completa
Solicitada --> NoAlcanzado : el stakeholder responde No
NoAlcanzado --> Rework : orden de no avanzar hasta corregir los Major
Rework --> ReSan
ReSan --> Alcanzado : sancion concedida
ReSan --> NoAlcanzado : sancion negada

note right of NoAlcanzado
  Estado real de esta iteracion.
  No es un fallo del proceso: es el
  proceso funcionando como puerta.
end note

note bottom of Rework
  Ninguna correccion toca una linea de alcance
  declarado. El tratamiento del riesgo no recorta
  ni aplaza alcance, que es la condicion de la
  aceptacion de STK-001.
end note
@enduml
```

**Disposición por artefacto desde esta lente de gestión.**

| Artefacto | Hallazgos abiertos | Disposición |
|---|---|---|
| Iteration Plan | 1 Major (`F2`) | Cambios requeridos antes de que la iteración pueda cerrar el hito |
| Use-Case Model | 1 Major (`F1`, de la lente Reviewer) | Cambios requeridos antes de que el test de Elaboration It-1 consume sus especificaciones |
| Risk List | 0 | Aprobado |
| Software Architecture Document | 0 | Aprobado |
| Development Case | 0 | Aprobado |
| Vision | 0 | Aprobado |
| Supplementary Specification | 0 | Aprobado |
| Test Evaluation Summary | 0 | Aprobado |
| Change Request | 0 | Aprobado |
| Iteration Assessment | 0 | Aprobado; no se le exige describir la iteración en curso |
| Review Record | 0 | Este documento; su disposición es la de esta sección |

**Qué haría falta para que el hito cierre.** Dos correcciones de lectura, sus dos dueños, y una tercera sanción. El Project Manager añade al plan el ítem y el criterio que cierran el Major del modelo; el System Analyst escribe la confirmación caso por caso y retira el marcador de sospecha; las dos lentes que emitieron esos hallazgos los cierran con la evidencia a la vista —el grafo sin «SUSPECT», no la frase en el documento— y esta lente vuelve a evaluar LCO-4 y re-somete la sanción. No falta alcance, no falta arquitectura, no falta plan, ningún riesgo nuevo ha aparecido y no queda ningún Minor abierto que viaje a Elaboration.

**Lo que este veredicto no dice, para que no se lea de más.** No dice que el proyecto no sea viable: el alcance, los riesgos y el plan están en pie y tres ejes de salud están en verde. No dice que el proceso haya fallado: dice que la puerta funciona, y que funciona dos veces seguidas. No dice que el equipo no haya corregido: ha cerrado seis hallazgos en esta iteración, entre ellos dos Major, y esa corrección es la razón por la que el veredicto de esta lente es Go condicional y no No-Go.

**Ninguna duda consecuente abierta desde esta lente.** Los dos Major abiertos son de lectura de los propios documentos y ninguno toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Las preguntas que eran del stakeholder —el alcance y la confirmación de FR-011 y FR-012— quedaron preguntadas y respondidas en la iteración 1, y la sanción se volvió a preguntar en esta y su respuesta está registrada. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre.

### Review Coordinator lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Veredicto de este documento: LCO NO ALCANZADO — auto-iteración de la fase requerida.**

**Las condiciones del cierre, comprobadas una a una contra el ledger y contra el registro del stakeholder.**

| Condición | Estado | Dato del que sale |
|---|---|---|
| Cero hallazgos Critical abiertos | Cumple | 0 en todo el hito |
| Cero hallazgos Major abiertos | **No cumple** | 2 abiertos: `Use-Case Model#F1` e `Iteration Plan#F2` |
| Todos los artefactos leídos, ninguno sin leer | Cumple | 11 de 11 |
| Los objetivos planificados de la iteración, alcanzados | **No cumple** | El objetivo que el plan declara para el baseline de requisitos es falso a la luz del ledger; y el rework que la iteración 1 ordenó queda cerrado pero abre dos Major nuevos |
| Stakeholder confirmation: CONFIRMED | Cumple | Confirmada en la iteración 1 y no reabierta: ningún hallazgo del hito toca una línea de alcance |
| Stakeholder sanction: GRANTED | **No cumple** | **Stakeholder sanction: REFUSED** — el stakeholder negó avanzar a Elaboration y ordenó no avanzar hasta corregir los Major |

No se evalúa el estado de integración en baseline porque Inception no produce código de producto: la fase entrega documentación y configuración, y la CI de `main` está en verde sobre el árbol que la fase sí produce. Esa condición pertenece a Construction y Transition y no se aplica aquí.

**Los tres estados posibles del veredicto y por qué este es el que es.** No es escalamiento Critical: cero hallazgos Critical, así que ninguna decisión queda reservada al stakeholder sin preguntar. No es cierre del hito: dos Major abiertos y la sanción denegada. Es el tercer estado — la fase itera. Grabar `requiresIteration: false` con dos Major abiertos y la sanción denegada abriría falsamente la puerta de la fase: es el peor error que esta lente puede cometer, y es exactamente lo que esta comprobación existe para impedir.

```plantuml
@startuml
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6
title Estado del hito LCO y la unica transicion disponible (Inception, iteracion 2)

hide empty description

[*] --> Evaluando : 11 artefactos leidos\n9 hallazgos del hito en el ledger

state "Evaluando los cinco criterios LCO" as Evaluando
Evaluando : LCO-1 alcance acordado — CUMPLIDO
Evaluando : LCO-2 viabilidad — CUMPLIDO
Evaluando : LCO-3 riesgos clasificados — CUMPLIDO
Evaluando : LCO-4 roadmap — CUMPLIDO con Iteration Plan#F2
Evaluando : LCO-5 arquitectura candidata — CUMPLIDO

state "Sancion solicitada" as Solicitada
Solicitada : alcance CONFIRMADO desde la iteracion 1
Solicitada : sancion de avance REFUSED

state "LCO NO ALCANZADO" as NoAlcanzado
NoAlcanzado : 2 Major abiertos\nsancion no concedida

state "Rework de la fase" as Rework
Rework : Iteration Plan#F2 — el plan asigna el trabajo
Rework : Use-Case Model#F1 — el System Analyst lo escribe
Rework : Iteration Plan#F1 — cita sin afirmar estado

state "Re-revision por las lentes emisoras" as ReRev
ReRev : cada lente verifica y cierra los suyos

state "Re-sancion del stakeholder" as ReSan
ReSan : se vuelve a preguntar sobre la evidencia corregida

state "LCO ALCANZADO" as Alcanzado
Alcanzado : 0 Major abiertos + sancion GRANTED

Evaluando --> Solicitada : la consolidacion de las tres lentes esta completa
Solicitada --> NoAlcanzado : el stakeholder responde No
NoAlcanzado --> Rework : auto-iteracion de la fase
Rework --> ReRev
ReRev --> ReSan
ReSan --> Alcanzado : sancion concedida
ReSan --> NoAlcanzado : sancion negada

note right of NoAlcanzado
  Estado real de esta iteracion.
  No es un fallo del proceso: es el
  proceso funcionando como puerta.
end note

note bottom of Rework
  Ninguna correccion toca una linea de
  alcance declarado. El tratamiento del
  riesgo no recorta ni aplaza alcance,
  que es la condicion de la aceptacion
  concedida por STK-001.
end note
@enduml
```

**Disposición por artefacto desde esta lente de coordinación.**

| Artefacto | Hallazgos abiertos | Disposición |
|---|---|---|
| Use-Case Model | 1 Major (`F1`, lente Reviewer) | Cambios requeridos antes de que el test de Elaboration It-1 consuma sus especificaciones |
| Iteration Plan | 1 Major (`F2`, lente Management Reviewer), 1 Minor (`F1`, lente Reviewer) | Cambios requeridos antes de que la iteración pueda declarar cerrado su baseline |
| Software Architecture Document | 0 | Aprobado; sus cuatro hallazgos cerrados y verificados contra el contenido actual |
| Risk List | 0 | Aprobado; su Minor cerrado sin cambiar banda ni valor |
| Development Case | 0 | Aprobado |
| Vision | 0 | Aprobado |
| Supplementary Specification | 0 | Aprobado |
| Test Evaluation Summary | 0 | Aprobado |
| Change Request | 0 | Aprobado |
| Iteration Assessment | 0 | Aprobado; no se le exige describir una iteración que aún no ha cerrado |
| Review Record | 0 | Este documento; su disposición es la de esta sección |

**Lo que este veredicto no dice, para que no se lea de más.** No dice que el proyecto no sea viable: cuatro de los cinco criterios de salida LCO se cumplen limpios y el quinto se cumple con un defecto de plan que nada tiene que ver con la arquitectura. No dice que el proceso haya fallado: dice que la puerta funciona, y que funciona dos veces seguidas. No dice que el equipo no haya corregido: cerró seis hallazgos en esta iteración, entre ellos dos Major, y esa corrección es la razón por la que el hito está a dos correcciones de lectura de su re-sanción. No dice que falte alcance, arquitectura, plan o riesgos: no falta ninguno, y ningún riesgo nuevo ha aparecido. Dice que dos defectos de lectura de dos documentos, y uno menor del mismo tipo, deben corregirse y ser cerrados por las lentes que los emitieron antes de volver a preguntar al stakeholder.

**Ninguna duda consecuente abierta desde esta lente.** Los nueve hallazgos del hito y los tres abiertos son de lectura de los propios documentos y ninguno toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Las preguntas que eran del stakeholder quedaron preguntadas y respondidas: el alcance y los objetivos en la iteración 1, FR-011 y FR-012 en la iteración 1, y la sanción de avance en esta, con su orden de rework registrada. No se les vuelve a preguntar. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre.
