## Document Control
### Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

- **Phase:** Inception
- **Status:** Revisión de hito LCO emitida desde la lente técnica — disposición Approved with Changes; 0 Critical, 0 Major y 1 Minor abiertos de esta lente
- **Milestone Target:** LCO — no alcanzado; este registro no declara cerrado ningún hito ni ninguna iteración
- **Iteración y ciclo:** Inception, iteración 4, ciclo 1
- **Lente:** Reviewer — revisión técnica de los artefactos del baseline, evidencia del SCM y árbol de traza
- **Tipo de revisión:** Lifecycle Milestone Review (LCO), aplicado con lente de criterios de salida de fase

### Business Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

- **Phase:** Inception
- **Status:** Revisión de hito LCO emitida desde la lente de negocio — veredicto BR-OK-INACTIVE; este documento no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado; el veredicto del hito lo emite el ReviewCoordinator
- **Iteración y ciclo:** Inception, iteración 3, ciclo 1
- **Lente:** Business Reviewer — aplicabilidad de Business Modeling y, si aplica, auditoría de sus artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCO) por el criterio de aplicabilidad de disciplina
- **Hallazgos de esta lente en esta iteración:** 0 Critical, 0 Major, 0 Minor, 1 Info

### Management Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

- **Phase:** Inception
- **Status:** Revisión de hito LCO emitida por esta lente — veredicto No-Go; el veredicto consolidado del hito es del ReviewCoordinator
- **Milestone Target:** LCO — no alcanzado; esta revisión no declara cerrado ningún hito

### Review Coordinator lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

- **Phase:** Inception
- **Status:** Consolidación de hito emitida — veredicto LCO NO ALCANZADO; este documento no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado
- **Iteración y ciclo:** Inception, iteración 3, ciclo 1
- **Lente:** Review Coordinator — consolidación del ledger, arbitraje de conflictos entre lentes, precedencia del rework, cadencia y efectividad; no evalúa la calidad de los artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Dentro de él se sostienen el Project Approval Review y el Project Planning Review, que no se calendarizan como evento separado ni como ítem de trabajo de otro rol
- **Lentes que ejecutaron:** Technical/Reviewer, Business/BusinessReviewer, Management/ManagementReviewer — las tres convocadas ejecutaron y sus bloques constan en este documento
- **Lentes inactivas:** ninguna
- **Artefactos revisados:** 11 de 11 persistidos — cobertura 100 %
- **Ledger del hito (iteraciones 1 a 3):** 14 claves — 0 Critical, 6 Major, 7 Minor, 1 Info; 8 cerradas por su lente, 6 abiertas (3 Major, 2 Minor, 1 Info)
- **Stakeholder sanction: REFUSED**
- **Stakeholder confirmation: CONFIRMED**
- **Stakeholder finding:** sin nada más que añadir para la siguiente pasada; registrado sin atribuirle prioridad, requisito ni condición que no enunciara
- **Veredicto de este documento:** LCO NO ALCANZADO — auto-iteración de la fase requerida

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Alcance.** Los 11 artefactos persistidos del baseline de Inception, el árbol de traza completo desde el nivel Business (41 raíces, 131 nodos) y el estado del SCM: pull requests abiertos, issues del registro y build del proyecto. Se revisa el incremento de esta iteración —los tres Major y el Minor que el ledger del hito alcanzaba sobre artefactos del baseline— y no se reabre lo que ningún defecto alcanza.

**Criterios aplicados.** La pregunta es la de un hito LCO: si los artefactos en su conjunto cumplen las condiciones de transición de fase. La checklist es la de un Reviewer de requisitos sobre el Use-Case Model y la Supplementary Specification, la de un Architecture Reviewer sobre el Software Architecture Document y la de un reviewer de gestión sobre el Iteration Plan, el Risk List y el Development Case.

| Criterio | Qué se comprueba | Artefactos |
|---|---|---|
| `undeclared-scope` | Ningún caso de uso ni elemento direcciona un área funcional no declarada; toda derivación lleva su marca y su FR de origen | Use-Case Model, Supplementary Specification, Vision |
| `use-case-shape` | Ningún mecanismo transversal modelado como caso de uso; multi-actor sobre un proceso declarado resuelto como un caso de uso con varios escenarios | Use-Case Model |
| `subsystem-partition` | Todo subsistema mapea a un caso de uso de volatilidad alta, no a una capa ni a una funcionalidad | Software Architecture Document |
| `trace-gap` | Toda fila declarada la sostiene el árbol; todo requisito tiene elemento que lo realiza; ninguna arista con marca de sospecha al cierre | los cuatro artefactos del árbol de traza |
| `consumed-defect` | Ningún contenido sobre el que otro rol construye está equivocado, contradicho ni vencido | Software Architecture Document, Iteration Plan |
| `contained-defect` | Ningún defecto interno que no alcance a otro rol ni a un criterio de salida | todos |
| `unsourced-figure` | Ninguna cifra cuantitativa sin fuente del stakeholder ni marca de supuesto | Risk List, Iteration Plan |
| `dc-baseline` · `optional-trigger` | El Development Case declara solo deltas y ningún OPTIONAL disparado sin su condición | Development Case |
| `scm-phase-discipline` · `exit-criterion-unmet` | Ningún pull request con trabajo de otra fase; build del proyecto en verde | SCM |

**Entrada verificada.** Cada artefacto que se evalúa está completo y en su forma final para la iteración; los sustitutos son trabajo de Elaboration y su ausencia no invalida la revisión de un baseline documental. El árbol de traza se leyó completo antes de contrastar ninguna tabla, y el estado del SCM se leyó antes de emitir la disposición.

### Business Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Qué revisa esta lente y qué no.** Revisa dos cosas y solo dos: si la disciplina de Business Modeling debía ejecutarse en este proyecto, y si su no ejecución deja alguna familia de elemento de negocio sin destino declarado. No revisa la forma de los casos de uso, ni los umbrales de los NFR, ni la arquitectura, ni el plan, ni el registro de riesgos: cada una tiene su lente en este mismo documento y esta no la sustituye ni la duplica.

**Fuentes leídas antes del veredicto, y en qué forma.**

| Fuente | Cómo se leyó |
|---|---|
| Clasificación de disciplina §4 | Del registro del Process Engineer (`isBusinessProcessLed = false`, 2026-12-03), no de la prosa del Development Case |
| Development Case | Completo: registro de decisiones, disciplinas e intensidad, artefactos y plantillas, tabla de disparadores OPTIONAL, roles y titularidad, políticas de medición y las tres reglas de proceso añadidas en esta iteración |
| Use-Case Model | Completo: diagrama, actores, inventario, las cuatro especificaciones, la confirmación de las aristas `Realizes` de COMP-004 y la tabla de trazabilidad |
| Supplementary Specification | Completo: las nueve categorías FURPS+, `SS-F-07`, `SS-F-08`, la sección «Categoría del trabajador» y la sección «Estados del fichaje en el histórico» |
| Vision | Completo: problema, posición, stakeholders, frontera, sistemas externos consumidos, exclusiones, supuestos y dependencias |
| Registro de hallazgos | De los cuatro artefactos de negocio y de este Review Record, para la comprobación de cierre y de deduplicación |
| Alcance declarado del Work Order | Las 23 restricciones, los 12 requisitos, los 3 NFR, los 5 criterios de aceptación y los 2 riesgos, recorridos para verificar que ninguno introduce modelado de negocio |

**Criterio de severidad.** Cada defecto se registró con el criterio que cumple, y el sistema fijó de ahí su severidad y si el artefacto necesita rework. No se eligió ningún nivel por impresión. El único registro de esta lente es `observation` (Info) y no pide rework.

**Calibración por fase.** Inception: no se exigen realizaciones de caso de uso de negocio, trabajadores ni entidades, porque no hay BUC que realizar. Exigirlas sobre una disciplina inactiva sería un defecto de esta lente, no del proyecto. Lo que sí se exige en Inception es que la inactividad esté fundada en los hechos y que ninguna familia de negocio quede sin destino.

### Management Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Actividad:** revisión de hito del ciclo de vida — LCO (Lifecycle Objectives). **Pregunta que responde:** ¿se cumplen los criterios de salida de la fase, con evidencia verificable, para sancionar el paso a Elaboration?

**Artefactos revisados en su contenido persistido de hoy:** Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment. **Sin leer:** ninguno.

**Evidencia distinta de los documentos, consultada directamente:** el grafo de traza (`model_query_traces(COMP-004, upstream)` — ocho aristas, las cuatro `Realizes` sin marca de sospecha; `NFR-001`, `CON-021` y `CON-022` derivando a COMP-004); el ledger de hallazgos de los nueve artefactos que el hito puede alcanzar; y el ledger de Change Request, que no tiene entrada que cubra ninguno de los defectos de este hito.

**Las ocho comprobaciones que esta lente aplica, y qué las invalida:**

| # | Comprobación | Qué la invalidaría |
|---|---|---|
| 1 | La banda de magnitud de cada riesgo es el producto probabilidad × impacto, recalculado y no leído | Que un solo riesgo no caiga en su banda |
| 2 | Toda evitación nombra la etapa que retira la causa, y una etapa que solo la registra no cuenta | Una evitación que apunte a un documento o a una reunión |
| 3 | La aceptación de los riesgos Significant consta del stakeholder y no del equipo, con su condición | Una aceptación firmada por un rol del proyecto |
| 4 | Ninguna etapa, rol ni criterio del plan es trabajo que el proceso no ejecuta en la fase | Un work item, un rol en «Resources» o un criterio de salida que adelante trabajo de otra fase |
| 5 | Ningún ítem de trabajo lleva tamaño en una unidad que este sistema no mide, y ninguna fecha se proyecta | Horas, días de esfuerzo, persona-semana, puntos, o una fecha calculada |
| 6 | El plan asigna ítem y criterio de salida a todo defecto que el ledger registre, y no declara preservado un artefacto que un defecto alcance | Una clave del ledger sin ítem, o una afirmación de preservación sobre un artefacto alcanzado |
| 7 | Ninguna cifra cuantitativa sin fuente o sin marca de suposición, y ninguna proyección de gasto sobre una fase que no ha cerrado | Un pronóstico sin fase cerrada, una línea base inventada, una velocidad por iteración |
| 8 | Cada criterio de salida LCO se verifica contra la evidencia que lo sostiene, y el criterio que falla se nombra | Aceptar un criterio por la prosa de un artefacto en vez de por su contenido |

**Lo que esta lente no comprueba.** No rejuzga el diseño de la arquitectura, la calidad de la especificación de casos de uso ni la redacción de la Supplementary Specification: cada una tiene su lente y sus hallazgos constan con su dueño. Lo que sí hace es verificar que ningún defecto de otra lente quede sin dueño ni sin trabajo asignado en el plan, porque eso es materia de gestión.

```plantuml
@startuml
title Cumplimiento de los criterios de salida LCO — Inception, revision de la iteracion 3

hide empty members
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Criterios de salida del hito LCO" {
  class "LCO (1)\nAcuerdo de alcance entre stakeholders" as C1 {
    resultado : CUMPLIDO
  }
  class "LCO (2)\nViabilidad del proyecto" as C2 {
    resultado : CUMPLIDO
  }
  class "LCO (3)\nRiesgos iniciales identificados y clasificados" as C3 {
    resultado : CUMPLIDO
  }
  class "LCO (4)\nRoadmap de iteraciones con sus revisiones" as C4 {
    resultado : NO CUMPLIDO
  }
  class "LCO (5)\nArquitectura candidata y traza de todo requisito" as C5 {
    resultado : NO CUMPLIDO
  }
}

package "Evidencia que sostiene cada resultado" {
  class "STK-001 confirmo el alcance declarado\ny FR-011 / FR-012 en Inception It-1;\nla revision de esta iteracion\nno lo ha reabierto" as E1
  class "Arquitectura candidata que se ejecuta\ncontra sustitutos bajo control (CON-014);\nsin recorte ni aplazamiento de alcance\ny sin tope de gasto (CON-009)" as E2
  class "Ocho riesgos con magnitud = banda de\nprobabilidad x impacto; cuatro Significant\ncon la aceptacion de STK-001; ninguno\nretirado por decision del equipo" as E3
  class "Iteration Plan#F2\nDos roadmaps y dos planes finos\nse declaran vigentes a la vez:\nsiete iteraciones y ocho" as E4
  class "SAD#F5 — la tabla Size and Performance\natribuye a la ruta de fichar una escritura\nde auditoria que ADR-004 declara inexistente.\nEl grafo de traza si esta completo:\ncuatro aristas Realizes de COMP-004\nsin marca de sospecha" as E5
}

C1 --> E1
C2 --> E2
C3 --> E3
C4 --> E4
C5 --> E5

note bottom of E4
  El criterio no falla por ausencia de roadmap
  sino por haber dos. Quien decide la sancion
  recibe dos totales de iteraciones para la
  misma pregunta.
end note

note bottom of E5
  El defecto no es una arista que falte: es una
  celda que describe dos escrituras donde la
  decision fija una. Por eso la traza se verifica
  sobre el grafo y la tabla de rendimiento se juzga
  contra el ADR, y no al reves.
end note
@enduml
```

**Por qué (5) falla aunque el grafo esté completo, y eso importa para no pedir el trabajo equivocado.** El criterio LCO (5) no se cumple por la suma de dos cosas: que todo requisito declarado tenga elemento que lo realiza en la tabla de traza, y que la arquitectura candidata describa hoy el mismo sistema que sus decisiones fijan. La primera se verifica en el grafo y se cumple. La segunda se verifica dentro del documento, y la tabla «Size and Performance» describe dos escrituras en la ruta de fichar donde ADR-004 fija una. Un criterio que exige coherencia entre la decisión y la tabla que la resume no se satisface teniendo razón en la decisión.

**Por qué (4) falla aunque exista un roadmap.** El criterio pide un roadmap; el documento declara dos, con siete y ocho iteraciones, y dos planes finos vigentes. La consecuencia no es estética: el stakeholder decide sobre él y el ReviewCoordinator consolida el veredicto sobre él, y los tres reciben dos respuestas a la misma pregunta. El plan incumple además su propio criterio de salida E7, que exige que «exista roadmap de ocho iteraciones», porque el primer roadmap que un lector encuentra declara siete.

### Review Coordinator lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Qué consolida esta lente y qué no.** Consolida el proceso del evento de revisión: que las tres lentes convocadas ejecutaran, que el ledger esté completo con dueño y remedio, que los conflictos entre lentes queden arbitrados, que el rework tenga precedencia declarada y que la decisión del hito salga de datos del ledger. No evalúa la calidad de los artefactos, no re-registra hallazgos ajenos y no cierra ninguno: cada cierre lo materializa la lente que emitió el defecto.

**Las siete clases de revisión y la actividad que dispara cada una.** En Inception solo tres están activas; las otras cuatro se declaran con su disparador para que no se inventen como eventos sueltos en fases posteriores.

| Clase de revisión | Actividad que la dispara | Cuándo aplica | Participantes | Criterio de entrada | Criterio de salida |
|---|---|---|---|---|---|
| Project Approval Review | Project Initiation | Dentro del LCO — no es evento separado | Management Reviewer, STK-001, Review Coordinator | Vision y Risk List persistidos; clasificación de disciplina registrada | Alcance acordado o denegado, con su registro |
| Project Planning Review | Project Initiation | Dentro del LCO — no es evento separado | Management Reviewer, Project Manager, Review Coordinator | Development Case y roadmap del Iteration Plan persistidos | Roadmap y tailoring aceptados o con hallazgo |
| Lifecycle Milestone Review (LCO) | Close-Out Phase | Inception, al cerrar cada iteración | Reviewer, BusinessReviewer, ManagementReviewer, Review Coordinator | 11 artefactos persistidos; CI del proyecto en verde | Veredicto del hito y sanción del stakeholder |
| Iteration Plan Review | Plan for Next Iteration | Elaboration en adelante | Management Reviewer, Project Manager | Iteration Plan del ciclo siguiente persistido | Plan aceptado antes de que la iteración empiece |
| PRA Review | Manage Iteration | Elaboration en adelante | Management Reviewer | Iteration Assessment y ledger del ciclo | Salud del proyecto registrada; no sustituye a un hito |
| Iteration Evaluation Criteria Review | Manage Iteration | Elaboration en adelante | Reviewer, Management Reviewer | Criterios de salida de la iteración con evidencia | Criterios verificados uno a uno |
| Iteration Acceptance Review / Project Acceptance Review | Manage Iteration / Close-Out Phase | Construction, Transition y cierre | Management Reviewer, STK-001, Review Coordinator | Entregables de la iteración en su baseline | Aceptación formal registrada |

**Cadencia del hito en esta iteración.** Un solo evento de revisión para Inception, con las tres lentes en paralelo sobre el mismo baseline y la consolidación al final. La auto-iteración no es un evento nuevo: es el rework que la fase ejecuta y que vuelve a pasar por el mismo gate.

```plantuml
@startuml
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
title Evento de revision del hito LCO al cerrar Inception iteracion 3 — entrada, lentes y salida

start
:Entrada verificada contra el repositorio\n11 de 11 artefactos persistidos, ninguno en marcador de posicion;\nSCM verificado por la lente tecnica;
fork
  :Technical/Reviewer\n9 artefactos + evidencia del SCM\n-> 3 hallazgos: 2 Major, 1 Minor;
fork again
  :Business/BusinessReviewer\nveredicto de aplicabilidad de la disciplina\n-> 1 Info, 0 defectos;
fork again
  :Management/ManagementReviewer\n5 criterios LCO + sancion al stakeholder\n-> 2 Major + 1 Minor;
end fork
:Review Coordinator consolida el ledger\n14 claves, arbitraje de conflictos y precedencia del rework;
if (Hallazgo Critical abierto?) then (si)
  :Se escala al stakeholder\nREQUIRES_USER_INPUT obligatorio;
  :requiresIteration = true;
  stop
else (no)
endif
if (Major abierto o sancion REFUSED?) then (si)
  :Veredicto LCO NO ALCANZADO;
  :requiresIteration = true\nla fase itera sin gate humano;
else (no)
  :Veredicto LCO ALCANZADO;
  :requiresIteration = false\nse pide la sancion;
endif
stop
@enduml
```

## Findings
### Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**0 Critical · 0 Major · 1 Minor · 0 Info** abiertos de esta lente al cerrar la iteración. Tres claves de este lens quedaron cerradas en esta pasada; una nueva se registra.

```plantuml
@startuml
title Matriz de cumplimiento - lente tecnica, Inception iteracion 4 (LCO)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5

package "PASS - arquitectura" {
  class "Todo subsistema mapea a un caso de uso,\nno a una capa ni a una funcionalidad" as A1
  class "Toda tabla de resumen describe el\ncomportamiento que su decision fija" as A2
  class "Toda fila de la tabla Traceability\nla sostiene el arbol de traza" as A3
  class "Todo requisito declarado tiene elemento\nque lo realiza o del que deriva" as A4
  class "Ningun identificador de familia inventada\nsobrevive en el documento" as A5
  class "Los diagramas de secuencia no mandan escribir\nlo que ningun requisito pide" as A6
}

package "PASS - requisitos" {
  class "Todo caso de uso cita un FR declarado\nen la ranura de origen" as R1
  class "Ningun mecanismo transversal modelado\ncomo caso de uso" as R2
  class "Un proceso declarado con varios actores\nes un caso de uso con varios escenarios" as R3
  class "Ninguna arista Realizes con marca de\nsospecha al cierre de la fase" as R4
  class "Ningun elemento fuera del alcance declarado\nsin marca de derivacion" as R5
}

package "PASS - gestion y proceso" {
  class "Un solo roadmap, un solo plan fino\ny una sola numeracion de items" as P1
  class "Toda clave del ledger con item de trabajo\ny criterio de salida" as P2
  class "Ninguna frase del plan afirma el estado\nde un registro ajeno" as P3
  class "Escala de riesgo con fuente localizable\ny sin total de iteraciones citado" as P4
  class "Development Case declara solo deltas\nsobre la linea base IARI" as P5
  class "Los seis OPTIONAL evaluados contra\nsu condicion, ninguno disparado" as P6
}

package "PASS - evidencia SCM" {
  class "Pull requests abiertos: 0" as S1
  class "Build del proyecto en success\n(.github/workflows/ci.yml, main)" as S2
  class "Issues abiertas en el registro: 0" as S3
}

package "FAIL - un defecto nuevo, Minor" {
  class "El informe de prueba mantiene un recuento\ndel ledger de hallazgos y relata su\npropia correccion" as T1
}

note bottom of T1
  Test Evaluation Summary, seccion
  "Defects and Incidents". No lo consume
  ningun rol: no retiene el hito.
end note

note right of A2
  Condicion de cierre de SAD#F5:
  la ruta de fichar escribe una sola vez.
end note

note right of P1
  Condicion de cierre de Iteration Plan#F2
  de la lente tecnica.
end note

note bottom of A4
  NFR-002 lleva dos aristas: COMP-001
  y COMP-006, y su mitad de parque se
  declara de Infraestructura.
end note
@enduml
```

#### Iteration Plan

Un solo defecto abierto sobre este documento, `Iteration Plan#F2` de la lente de gestión, que es de otra lens y no se toca aquí. El de esta lente se cierra abajo.

#### Software Architecture Document

El Major `SAD#F5` se cierra abajo. El barrido que su recomendación pedía está hecho y no deja el mismo error en otra tabla: la fila Rendimiento de «Quality», la fila de atomicidad de acción y rastro y el párrafo que sigue a «Size and Performance» describen todos una sola escritura en la ruta de fichar. Las seis filas de «Traceability» por componente sostienen todas sus aristas en el árbol de traza. Los siete subsistemas mapean a casos de uso y no a capas: COMP-001 a COMP-006 realizan UC-001 a UC-010, y los dos que no realizan ninguno —COMP-001 y COMP-002— declaran en su razón de existir la restricción que los justifica. Ningún identificador de familia inventada sobrevive en el documento.

#### Test Evaluation Summary

`Test Evaluation Summary#F1` se cierra abajo. Se registra en su lugar un Minor nuevo, `Test Evaluation Summary#F2`: la sección «Defects and Incidents» mantiene un recuento del ledger de hallazgos y el documento relata su propia corrección en «La fila que cambió, y por qué» y en «Conclusions». Es la clase que el Development Case describe en su comprobación previa a persistir y no retiene el hito: ningún rol construye sobre esas frases y el criterio E7 del Iteration Plan —que el criterio de entrada no dé por pendiente nada confirmado y que la cita de CI no quede vencida— se cumple en el texto de hoy.

#### Use-Case Model

Diez casos de uso, cada uno con su `Source: FR-NNN` en un requisito declarado. Ningún mecanismo transversal está modelado como caso de uso: el reintento del fichaje y el aviso de sin conexión viven en la Supplementary Specification con `<<include>>` desde UC-001, UC-002 y UC-003. UC-004 resuelve en dos escenarios el proceso declarado que dos actores consultan, en lugar de partirlo en dos casos de uso. Ninguna arista `Realizes` de COMP-004 lleva marca de sospecha en el árbol, y la sección de confirmación de las cuatro aristas contrasta UC-001, UC-004, UC-008 y UC-009 contra el contrato vigente del componente. El documento está limpio desde esta lente.

#### Supplementary Specification

Ningún hallazgo de esta lente, y ninguno de ningún otro lens. Las reglas que la arquitectura y la prueba consumen —`SS-F-08` sobre el alcance de NFR-003, `SS-P-02` sobre el umbral de la operación de fichar, `SS-R-08` sobre la atomicidad de acción y rastro— coinciden con lo que el Software Architecture Document declara y con lo que el Test Evaluation Summary usa para anclar sus escenarios. Los dos requisitos derivados, FR-011 y FR-012, quedaron confirmados por el stakeholder y el documento ya no los trata como pendientes.

#### Risk List

Ocho riesgos con identificador, probabilidad, impacto y banda derivada del producto; ninguna magnitud elegida. La escala cita la línea base IARI y ya no reproduce ningún total de iteraciones, así que no envejece cuando el plan ajusta su roadmap. Las cuatro aceptaciones Significant constan con la concesión del stakeholder, su condición y su cita literal. R003 se acota en este documento y no en el plan, con techo de cola y sin estimación ni fecha proyectada, que es lo que la regla del proceso exige.

#### Development Case

Delca solo deltas: dos roles sin trabajo con su veredicto fundado en hechos del alcance, seis OPTIONAL evaluados contra su condición y ninguno disparado, ningún CORE omitido, ninguna propiedad reasignada y ninguna intensidad desviada de la matriz canónica. El compromiso para la apertura de Elaboration sobre el disparador de Glossary responde a la observación del Business Reviewer. El documento está limpio desde esta lente.

#### Vision, Change Request e Iteration Assessment

Sin defecto de esta lente. La Vision cubre los 12 requisitos declarados y las cinco restricciones de negocio sin añadir alcance. El ledger de Change Request está vacío y su ausencia es la correcta: los defectos de esta fase son corrección de contenido sobre artefactos sin etiquetar. La Iteration Assessment pertenece al cierre posterior a esta revisión y esta revisión no la juzga.

#### Evidencia del SCM

Cero pull requests abiertos, de modo que no hay ninguno que aprobar, corregir ni diferir. Cero issues en el registro, que es el estado que el Test Evaluation Summary declara y el que el ledger de Change Request refleja. El build del proyecto, `.github/workflows/ci.yml`, corre en `success` sobre `main` en la ejecución 47153986755. Ningún trabajo de esta iteración entra por una vía que salte la línea de integración, y ninguna rama abierta queda esperando revisión.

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
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

[PLAN] management artifacts with NEW defects: Risk List: [d1 — cita el roadmap de siete iteraciones]; Iteration Plan: [d1 — persiste `Iteration Plan#F2`, re-registrado bajo su clave]. TOTAL defects: 2.
[PROGRESS] artifact=Risk List, defect (1/2), criterion=contained-defect.
[PROGRESS] artifact=Iteration Plan, defect (2/2), criterion=consumed-defect, clave reutilizada `F2`.
[EXIT] S3 complete: records emitted=1 nuevo + 1 re-registro, LCO verdict=No-Go.

#### Iteration Plan

**`Iteration Plan#F2` — persiste. No se cierra; se re-registra bajo su clave.** El defecto de la iteración 2 —el plan declara preservado lo que el ledger alcanza, y por eso la iteración no tiene trabajo que cierre ese defecto— sigue en pie, con otro objeto. El plan de hoy enumera en su tabla de cabecera tres claves con ítem y criterio de salida, y las tres son de la iteración anterior. De los tres defectos que el ledger registró en **esta** iteración ninguna aparece: `SAD#F5` (Major), `Iteration Plan#F2` de la lente técnica (dos roadmaps y dos planes finos vigentes) y `Test Evaluation Summary#F1` (Minor). Y dos afirmaciones coordinadas vuelven a declarar preservado un artefacto alcanzado: el objetivo O3 enumera el Software Architecture Document entre los «que ningún defecto del ledger alcanza», y el ítem 6 lo produce «sin revisión pedida».

La consecuencia es verificable contra el propio texto del plan: su criterio **E3** exige que el plan «asigne ítem de trabajo a todo defecto que el ledger del hito registre» y que «ninguna de sus afirmaciones describa como preservado un artefacto que un defecto abierto alcanza». En el estado en que se somete a sanción, incumple las dos mitades de su propio criterio. Quien construye sobre la afirmación es el Software Architect —lee el plan y no encuentra trabajo asignado sobre su propio documento— y el stakeholder, que decide leyendo que el registro está cubierto. Dueño del rework: Project Manager. Cierre: toda clave abierta del ledger con ítem y criterio de salida, y ninguna casilla declarando preservado un artefacto alcanzado.

**`Iteration Plan#F2` de la lente técnica — dos roadmaps, dos planes finos.** Coexisten «Roadmap grueso — siete iteraciones» y «Roadmap grueso — ocho iteraciones», y «Iteración en curso — Inception iteración 2, plan fino» junto al de la iteración 3. El documento afirma dos totales distintos y declara en curso dos iteraciones, una de las cuales ya cerró. Lo consume quien decide la sanción. Es la causa directa del fallo del criterio LCO (4). Dueño: Project Manager. No lo cierra esta lente.

**Lo que el plan sí cumple, y por qué conviene que conste.** Los ítems de trabajo coinciden con las etapas que el proceso ejecuta en Inception; la puerta humana CON-015 no aparece ni como etapa ni como recurso; ningún ítem lleva tamaño en horas, días de esfuerzo, persona-semana ni puntos, y el «1 day» del diagrama se declara unidad de trazado del motor; ninguna fecha se proyecta; y el objetivo de Elaboration It-1 sigue distinguiendo «ejercido» de «retirado» sin atribuir a R003 una mitigación que el Risk List no le reconoce.

#### Risk List

**`Risk List#F2` (Minor) — el registro cita el roadmap de siete iteraciones.** Lo hace en «Risk Classification», al justificar que el Impacto 4 de la escala describe la fase: «por eso el roadmap de siete iteraciones del Iteration Plan no es una desviación del plan, sino la respuesta que la escala prevé». El roadmap que rige es el de ocho. Un auditor abre esa sección para comprobar que la escala se aplica bien y recibe un total de iteraciones que el plan ya no sostiene. No retiene la puerta y no lo consume ningún rol para construir. Dueño: Project Manager.

**Lo que el registro sí sostiene.** Recalculé los ocho riesgos uno a uno en vez de leer la columna: R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6 — ocho de ocho caen en la banda de su producto, ninguna magnitud se elige. R001 y R002 conservan el identificador y la magnitud declarados. Los cuatro Significant llevan la concesión literal de STK-001 con su condición de no recortar ni aplazar alcance. R006 y R007 nombran la etapa **Designer — Design Model** de Elaboration como la que retira su causa, y no una que solo la registre. El techo de 14 días del gate humano (R003) está acotado aquí y no en el plan. Ningún riesgo de disponibilidad, configuración ni propiedad de Keycloak o AD, como CON-016 exige. Las ocho filas de trazabilidad usan `Traza hacia` solo para `DependsOn`.

**Cómo trata el proyecto los cuatro riesgos Significant, y qué no promete.** Ninguno se retira en Elaboration It-1, y el plan ya no promete lo contrario. Un riesgo «ejercido» es uno que la iteración confronta con un escenario y convierte en hecho conocido; «retirado» es uno cuya causa deja de existir. Ninguno de los cuatro se retira, y la razón de tres de ellos está en una restricción declarada, no en una decisión del equipo.

```plantuml
@startuml
title Postura de tratamiento por riesgo Significant — ejercido, aceptado o retirado (Inception iteracion 3)

hide empty members
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Riesgos Significant — cuatro" {
  class "R001 huecos de puesto y extension en AD" as R1 {
    magnitud : Significant · 3 x 3
    postura : se ejerce contra el directorio sustituto
    retirado : no — el relleno es de la organizacion (CON-013)
  }
  class "R003 cola del gate humano de validacion" as R3 {
    magnitud : Significant · 3 x 4
    postura : ninguna mitigacion del lado del equipo
    acotacion : techo de 14 dias, sin estimacion
  }
  class "R004 divergencia entre sustitutos y reales" as R4 {
    magnitud : Significant · 3 x 4
    postura : se confronta por escenario; causa aceptada
    retirado : no — el equipo no opera los sistemas reales
  }
  class "R005 hora del fichaje sellada por el cliente" as R5 {
    magnitud : Significant · 3 x 3
    postura : se confronta con reloj desviado; causa aceptada
    retirado : no — es una regla declarada (CON-021)
  }
}

package "Moderate — cuatro, gestionados por el equipo" {
  class "R006 molde unico de auditoria" as R6 {
    estrategia : evitar en Designer — Design Model
  }
  class "R007 hora local ambigua de octubre" as R7 {
    estrategia : evitar en Designer — Design Model
  }
  class "R002 adopcion del fichaje digital" as R2 {
    estrategia : aceptar; se detecta con el escenario de primer uso
  }
  class "R008 controles del diseno sin FR declarado" as R8 {
    estrategia : evitar; se registran en el artefacto donde viven
  }
}

R1 -[hidden]- R3
R3 -[hidden]- R4
R4 -[hidden]- R5
R5 -[hidden]- R6
R6 -[hidden]- R7
R7 -[hidden]- R2
R2 -[hidden]- R8

note bottom of R5
  Cero riesgos Significant retirados en Inception.
  Retirar exige que la causa deje de existir, y en
  tres de los cuatro la causa la fija una restriccion
  declarada o la opera otro equipo.
end note

note bottom of R7
  Evitar y aceptar no son grados de esfuerzo: evitar
  nombra la etapa que retira la causa; aceptar declara
  que la causa se queda y con que contingencia.
end note
@enduml
```

#### Software Architecture Document

Sin hallazgo nuevo desde esta lente, y el registro de lo que sí se verificó importa porque es lo que sostiene el fallo del criterio (5) — y, a la vez, lo que impide pedir que se reabra el trabajo equivocado.

| Comprobación de gestión | Resultado | Evidencia |
|---|---|---|
| Todo requisito declarado tiene elemento que lo realiza en la tabla de traza | Pass | `model_query_traces(COMP-004, upstream)` devuelve ocho aristas: las cuatro `Realizes` a UC-001, UC-004, UC-008 y UC-009 sin marca de sospecha, `NFR-001` · `CON-021` · `CON-022` derivando a COMP-004, y `COMP-001 → COMP-004` como dependencia. `NFR-002` conserva sus dos aristas (COMP-001, COMP-006) |
| La mitad del requisito de disponibilidad que no es del portal se declara como tal, y no se inventa objetivo de recuperación ni nivel de redundancia | Pass | La subsección de NFR-002 reparte las dos mitades entre el portal y el parque (CON-016, CON-017) |
| La vista de despliegue respeta la topología declarada | Pass | Keycloak y AD dentro del parque interno (CON-005); el proveedor SCM se identifica como cadena de herramientas y no como nodo del portal (CON-008) |
| `SAD#F5` sigue abierto y lo cierra la lente que lo emitió | Abierto | La fila «Operación de fichar» de «Size and Performance» describe dos escrituras; ADR-004 fija una. No lo cierro: no es de esta lente. Es la causa del fallo de LCO (5) |

#### Development Case

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No redefine el roster, no reasigna propiedad de un CORE, no omite CORE, no lista artefacto fuera de CORE + OPTIONAL, no fusiona roles | Pass | «Tailoring Overview» y «Roles and Ownership» declaran que reasignar, suprimir o fusionar sería redefinición y el documento no lo hace; nombra los 16 CORE |
| Business Modeling inactiva con su condición correcta | Pass | `business-process-led = false`, fundado en los hechos del alcance |
| Capsule Designer sin trabajo con su condición correcta | Pass | `real-time-system = false` |
| Los seis OPTIONAL auditados uno a uno contra su condición §5.2, y no leídos de la tabla | Pass | Los seis evaluados; ninguno disparado; los que dependen de fase declaran además que el hecho no se da y se reevalúan al abrir Elaboration |
| La política de medición no fija tope de gasto y no usa unidades de equipo humano | Pass | CON-009 citado; dos relojes separados y nunca sumados; ninguna velocidad por iteración |
| Las referencias a documentos de repositorio son de ruta y propietario, sin registrar su estado | Pass | Las cinco filas de la tabla de rutas |

Sin hallazgos desde esta lente.

#### Vision

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna cifra cuantitativa sin fuente o sin marca de suposición | Pass | BG-001 se declara no verificable porque el stakeholder declara el 50 % y declara a la vez que no hay línea base. Es la respuesta correcta: inventar la línea base habría sido el defectо |
| El problema y la posición del producto no añaden alcance | Pass | Cada elemento citado trae su identificador; los tres procesos son los tres declarados |
| Las exclusiones se respetan y no se tratan como huecos | Pass | Reproduce las exclusiones declaradas y añade las dos operativas (CON-017, CON-020) |
| La pregunta fuera de ciclo se deja fuera sin convertirla en requisito | Pass | No se decide, no condiciona ningún caso de uso y no se eleva a Change Request |

Sin hallazgos desde esta lente.

#### Test Evaluation Summary

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No declara verificado nada que nadie haya ejecutado | Pass | «Nada del producto»; ningún criterio de aceptación se declara cumplido |
| Una tasa de éxito sobre cero ejecuciones no se presenta como cero | Pass | «Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia» |
| Cada requisito declarado tiene objeto de prueba, sin inflar | Pass | NFR-002 marcado **Parcial** con la mitad del parque atribuida a Infraestructura; BG-001 fuera del esfuerzo por falta de línea base |
| No fabrica umbrales ni cuentas de prueba | Pass | Sin cifra de cobertura, sin recuento de casos, sin porcentaje |
| `Test Evaluation Summary#F1` sigue abierto y lo cierra la lente que lo emitió | Abierto | Justificación vencida y cita de CI anterior. No retiene la puerta y no es de esta lente |

#### Change Request

| Comprobación | Resultado | Evidencia |
|---|---|---|
| El estado declarado coincide con el tracker | Pass | El ledger declara el registro vacío; la tabla de trabajo pendiente no tiene filas |
| Severidad y prioridad como ejes independientes, con el CCM como único asignador de prioridad | Pass | Convenio de etiquetas y el ejemplo de la errata trivial con prioridad alta |
| El análisis de impacto tiene sus cuatro partes | Pass | Elementos afectados, coste en las dos monedas, iteración por nombre y nunca por fecha, dictamen de arquitectura cuando el cambio la toca |
| Ningún CR abierto retiene el hito | Pass | Tracker y ledger vacíos |

Sin hallazgos desde esta lente. **Ningún defecto de este hito abre una Change Request**, y la razón consta en el propio ledger: los cuatro son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance.

#### Iteration Assessment

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No se le exige describir la iteración que este hito está revisando | Pass | Su dueño la escribe en el punto de contacto posterior a esta revisión; su estado no es defecto ni condición de la puerta |
| No convierte en logro lo que nadie midió | Pass | Registra la iteración 1 con su gasto medido y no declara cumplido ningún hito |
| No presenta ninguna cifra de gasto como pronóstico ni como velocidad | Pass | No hay fase cerrada, así que no hay pronóstico; CON-009 prohíbe fijar un tope |

Sin hallazgos desde esta lente.

#### Distribución de los defectos del hito

```plantuml
@startuml
title Panel de hallazgos del hito LCO al cerrar esta revision — clave, severidad, lente emisora y lo que cierra cada uno (Inception, iteracion 3)

hide empty members
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Critical — 0" {
  class "Ninguna decision reservada al stakeholder\nqueda sin preguntar" as CR
}

package "Major — 2, ambos retienen la puerta" {
  class "SAD#F5\nSoftware Architecture Document\nlente tecnica\nuna celda contradice ADR-004" as M1 {
    cierra : el Software Architect corrige la fila
    verificacion : ninguna linea atribuye a fichar
    una escritura en COMP-006
  }
  class "Iteration Plan#F2\nIteration Plan\nlente de gestion\nplan declara preservado el SAD\ny no asigna trabajo a los defectos de hoy" as M2 {
    cierra : el Project Manager amplia la tabla
    de cabecera y el item 6
    verificacion : toda clave abierta tiene item
    y criterio; nada se declara preservado
  }
}

package "Minor — 3, no retienen la puerta" {
  class "Iteration Plan#F2\nlente tecnica\ndos roadmaps y dos planes finos" as m1
  class "Test Evaluation Summary#F1\nlente tecnica\njustificacion vencida y cita de CI anterior" as m2
  class "Risk List#F2\nlente de gestion\ncita el roadmap de siete iteraciones" as m3
}

package "Persistente de esta lente — re-registrado, no cerrado" {
  class "Iteration Plan#F2 de la iteracion 2" as CL {
    ocurrencia : 2
    regla : un defecto que persiste se re-registra
    bajo su findingKey, no se duplica
  }
}

CR -[hidden]- M1
M1 -[hidden]- M2
M2 -[hidden]- m1
m1 -[hidden]- m2
m2 -[hidden]- m3
m3 -[hidden]- CL

note bottom of M2
  Es el unico hallazgo de esta revision que
  un defecto de hoy produce sobre un documento
  que ya se creia corregido: la segunda
  iteracion corrigio lo que el ledger de la
  primera alcanzaba, y el ledger de la segunda
  trae tres claves que el plan no contempla.
end note

note bottom of CL
  Cerrar este defecto habria exigido que el plan
  ya no declarase preservado nada que el ledger
  alcance. No es el caso.
end note
@enduml
```

**Ninguno de los cinco es Critical, y la razón importa.** Ninguno exige una decisión que solo el stakeholder pueda tomar: no tocan alcance declarado —cero líneas movidas en tres iteraciones—, ni presupuesto, ni seguridad, ni frontera de integración, ni residencia de datos. Los cinco son corrección de contenido dentro de lo ya declarado, con dueño nombrado y remedio escrito en el hallazgo. Por eso esta revisión no escala ninguna duda nueva como consecuente: lo que escala es la sanción, que se pidió y se negó. Pero tampoco aprueba, porque dos Major abiertos retienen la puerta aunque no exijan una decisión.

### Review Coordinator lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Línea de hallazgos de la que sale este veredicto, para que sea auditable.**

`[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment, Review Record; unread=none; open Critical=0; open Major=3 [Software Architecture Document#F5, Iteration Plan#F2 (Management Reviewer), Iteration Plan#F2 (Reviewer)]; open Minor=2 [Test Evaluation Summary#F1, Risk List#F2]`

Un hallazgo cuenta como abierto si su campo `resolution` es nulo. El texto de un artefacto que dice «resuelto» no es una resolución y no se ha contado como tal.

**Ledger consolidado del hito.** Copiado de `read_artifact_findings` artefacto por artefacto, sin reclasificar severidad ni reasignar dueño. La columna «Estado» refleja el campo `resolution` del ledger, que es su dueño.

| # | Clave | Lente | Severidad | Criterio | Artefacto | Dueño del rework | Estado |
|---|---|---|---|---|---|---|---|
| 1 | `Software Architecture Document#F1` | Reviewer | Major | `trace-gap` | Software Architecture Document | Software Architect | Cerrado |
| 2 | `Software Architecture Document#F2` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado |
| 3 | `Software Architecture Document#F3` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado |
| 4 | `Software Architecture Document#F4` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado |
| 5 | `Software Architecture Document#F5` | Reviewer | Major | `consumed-defect` | Software Architecture Document | Software Architect | **Abierto** |
| 6 | `Iteration Plan#F1` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado |
| 7 | `Iteration Plan#F2` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | **Abierto** (ocurrencia 2) |
| 8 | `Iteration Plan#F1` | Reviewer | Minor | `contained-defect` | Iteration Plan | Project Manager | Cerrado |
| 9 | `Iteration Plan#F2` | Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | **Abierto** |
| 10 | `Use-Case Model#F1` | Reviewer | Major | `trace-gap` | Use-Case Model | System Analyst | Cerrado |
| 11 | `Risk List#F1` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | Cerrado |
| 12 | `Risk List#F2` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | **Abierto** |
| 13 | `Test Evaluation Summary#F1` | Reviewer | Minor | `contained-defect` | Test Evaluation Summary | Test Manager | **Abierto** |
| 14 | `Development Case#F1` | Business Reviewer | Info | `observation` | Development Case | Process Engineer | **Abierto** — no pide rework |

Las claves 6 y 7, y las claves 8 y 9, comparten identificador porque son hallazgos de lentes distintas sobre el mismo artefacto: el ledger está particionado por artefacto y por lente emisora, y un `#F2` de dos lentes son dos hallazgos. `Iteration Plan#F2` de la lente de gestión figura con ocurrencia 2 porque el defecto se re-registró bajo su clave al persistir con otro objeto; un defecto que persiste se re-registra, no se duplica. El ledger es la única fuente de verdad de este estado.

**Los tres defectos que retienen la puerta, en una frase cada uno.**

`Software Architecture Document#F5` — la fila «Operación de fichar» de la tabla «Size and Performance» describe «un registro de auditoría en la misma transacción», y ADR-004 declara que el fichaje normal del empleado no produce ninguno de los dos registros. Otras cuatro secciones del mismo documento lo dicen correctamente: la tabla de mecanismos, la nota del diagrama de secuencia de UC-001, la tabla de Quality y el propio ADR-004. La corrección es de una celda; ninguna banda, umbral ni magnitud cambia. Lo consume el Tester y el Designer al dimensionar la ruta contra `SS-P-02`.

`Iteration Plan#F2` (lente de gestión) — el plan declara el Software Architecture Document preservado porque «ningún defecto del ledger alcanza» ese artefacto, y su tabla de cabecera asigna ítem y criterio de salida solo a tres claves de la iteración anterior. Ninguna de las tres claves registradas en esta iteración tiene trabajo asignado, y el criterio E3 del propio plan exige las dos cosas que el documento incumple en el estado en que se somete a sanción.

`Iteration Plan#F2` (lente técnica) — coexisten dos secciones «Roadmap grueso» —siete y ocho iteraciones, cada una con su justificación— y dos secciones «Iteración en curso», una de las cuales declara en curso una iteración que ya cerró. El plan incumple además su propio criterio E7, que exige un roadmap de ocho iteraciones, porque el primer roadmap que un lector encuentra declara siete. Lo consume quien decide la sanción.

**Los dos Minor abiertos.** `Test Evaluation Summary#F1` — la justificación del criterio de entrada da por pendiente una confirmación que ya se produjo, y la cita de CI fija el run 47107336896 sobre `fb84eae` cuando la ejecución publicada del proyecto es el run 47142641989 en `success` sobre `main` en `943f2958`. `Risk List#F2` — la justificación del Impacto 4 reproduce «el roadmap de siete iteraciones del Iteration Plan», y el roadmap vigente es el de ocho. Ninguno de los dos lo consume un rol para construir y de ninguno depende un criterio de salida. El Info `Development Case#F1` no pide acción en esta iteración.

**Ninguno de los seis abiertos es Critical, y la razón importa.** Ninguno exige una decisión que solo el stakeholder pueda tomar: no tocan alcance declarado —cero líneas movidas en tres iteraciones—, ni presupuesto, ni seguridad, ni frontera de integración, ni residencia de datos. Los cinco defectos y la observación tienen dueño nombrado y remedio escrito en el propio hallazgo. El hito no escala como duda consecuente — pero tampoco se sanciona, porque un Major abierto retiene la puerta aunque no exija una decisión.

**Conflictos entre lentes: dos, los dos arbitrados.**

| Conflicto | Lentes | Arbitraje |
|---|---|---|
| `Iteration Plan#F2` registrado dos veces, con objetos distintos | Management Reviewer y Reviewer | No hay conflicto de juicio: las dos describen defectos independientes del mismo documento y ninguna contradice a la otra. Se consolidan como dos claves abiertas con dos dueños de cierre distintos —Project Manager para el contenido, cada lente emisora para el cierre— y no se compensan entre sí ni con los dos que ya se cerraron sobre el mismo artefacto |
| Precedencia del rework | Reviewer y Management Reviewer | El Reviewer pone primero el `SAD#F5` porque lo consume un rol que ya construyó su criterio contra la versión correcta; el Management Reviewer pone primero el plan porque su fallo deja los otros tres sin dueño ejecutando la fase. Se arbitra a favor del plan, y el motivo es de proceso y no de calidad: mientras el plan no asigne ítem y criterio de salida a cada clave abierta, ninguna las tiene, incluida la del SAD. El orden queda en la sección «Resolutions and Actions» |

Ninguna lente registró un defecto bajo la clave de otra, y ningún defecto del hito quedó registrado por dos lentes con dos claves para el mismo objeto.

```plantuml
@startuml
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
title Panel de hallazgos del hito LCO al cerrar la revision — clave, severidad, lente emisora y lo que cierra cada uno (Inception, iteracion 3)

hide empty members

package "Critical — 0" {
  class "Ninguna decision reservada al stakeholder\nqueda sin preguntar" as CR
}

package "Major abiertos — 3, los tres retienen la puerta" {
  class "SAD#F5\nlente tecnica\nuna celda de Size and Performance\ncontradice ADR-004" as M1 {
    cierra : el Software Architect corrige la celda
    verificacion : ninguna linea atribuye a fichar
    una escritura en COMP-006
  }
  class "Iteration Plan#F2\nlente de gestion\nplan declara preservado el SAD\ny no asigna trabajo a los defectos de hoy" as M2 {
    cierra : el Project Manager amplia la tabla
    de cabecera y el objetivo O3
    verificacion : toda clave abierta tiene item
    y criterio; nada se declara preservado
  }
  class "Iteration Plan#F2\nlente tecnica\ndos roadmaps y dos planes finos" as M3 {
    cierra : el Project Manager retira la version
    de siete iteraciones y el plan fino anterior
    verificacion : ninguna seccion aparece dos veces
  }
}

package "Minor abiertos — 2, no retienen la puerta" {
  class "Test Evaluation Summary#F1\njustificacion vencida y cita de CI anterior" as m1
  class "Risk List#F2\ncita el roadmap de siete iteraciones" as m2
}

package "Info abierto — 1, no pide rework" {
  class "Development Case#F1\nreevaluacion de Glossary en Elaboration\ncon tres terminos con nombre propio" as i1
}

package "Cerrados por su lente en este hito — 8" {
  class "SAD#F1 Major\nSAD#F2, F3, F4 Minor" as C1
  class "Iteration Plan#F1 Major\nIteration Plan#F1 Minor" as C2
  class "Use-Case Model#F1 Major\nRisk List#F1 Minor" as C3
}

CR -[hidden]- M1
M1 -[hidden]- M2
M2 -[hidden]- M3
M3 -[hidden]- m1
m1 -[hidden]- m2
m2 -[hidden]- i1
i1 -[hidden]- C1
C1 -[hidden]- C2
C2 -[hidden]- C3

note bottom of M2
  Es el unico hallazgo de esta revision que un defecto
  de hoy produce sobre un documento que ya se creia
  corregido: la iteracion 2 corrigio lo que el ledger
  de la 1 alcanzaba, y el ledger de la 3 trae tres
  claves que el plan no contempla.
end note

note bottom of M3
  No es de redaccion: el mismo documento afirma dos
  totales de iteraciones y declara en curso dos
  iteraciones. Quien decide la sancion recibe dos
  respuestas a la misma pregunta.
end note
@enduml
```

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
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Cierres materializados por esta lente en esta iteración: ninguno, porque no había ninguno que materializar.** Se consultó el registro de hallazgos de los cuatro artefactos donde Business Modeling dejaría rastro —Use-Case Model, Vision, Supplementary Specification y Development Case— y también el de este mismo Review Record: los cinco están vacíos de hallazgos emitidos por `BusinessReviewer`. Esta lente no ha emitido un solo hallazgo en las tres iteraciones de Inception, de modo que no hay defecto previo que verificar contra el contenido de hoy ni nada que cerrar con `resolve_artifact_finding`.

`[PLAN] artifacts × prior BR findings with resolution==null: Use-Case Model: [], Vision: [], Supplementary Specification: [], Development Case: [], Review Record: []. TOTAL: 0.`
`[EXIT] S_RECONCILE complete: closed=0, deferred=0, rejected=0, left-open=0. Total disposed: 0 of 0.`

**Comprobación de deduplicación.** Ningún defecto de negocio se registra como hallazgo nuevo con clave de otra lente. El defecto que retiene la puerta sobre un artefacto de esta lente es `Use-Case Model#F1` de la lente técnica, y consta cerrado por la lente que lo emitió; esta lente verificó de él una sola cosa —que el anclaje de `CON-021` y `CON-022` sobreviviera a la corrección, y sobrevive— sin re-emitirlo bajo clave propia.

**Lo único que esta lente registra, y no es un defecto.** Un hallazgo `Info` sobre el Development Case: la reevaluación de OPTIONAL que el documento programa para la apertura de Elaboration debe mirar el disparador de Glossary con los tres términos que el alcance ya usa con precisión propia. No pide acción en esta iteración y no retiene el hito.

| Clave | Sev. | Artefacto | Dueño | Qué se le pide |
|---|---|---|---|---|
| `Development Case#F1` (lente de negocio) | Info | Development Case | Process Engineer | Nada en esta iteración. Al reevaluar los seis OPTIONAL en la apertura de Elaboration, comprobar el disparador de Glossary contra «categoría del trabajador», «noticia destacada» y los estados del día de fichaje antes de confirmar que no se cumple |

**Acciones que esta lente no ordena, y por qué.** No pide al System Analyst corrección de negocio alguna: no hay defecto de negocio que corregir. No pide al Process Engineer revisar la clasificación §4: está registrada, es coherente con la prosa del Development Case y se confirma contra los hechos del alcance en esta misma revisión. No pide al Software Architect nada: la arquitectura no es de esta lente y sus hallazgos constan con su dueño. No abre ninguna Change Request: nada de lo revisado toca una línea de alcance declarado.

**Por qué un cero sostenido tres iteraciones no es una lente que no mira.** Cada iteración ejecutó las siete comprobaciones y cada una podía haber fallado: la clasificación registrada podía decir lo contrario que la prosa, los diez casos de uso podían no citar `FR-NNN`, alguna de las cinco reglas declaradas podía haber perdido su anclaje al moverse `UC-001`, y el cuarto control del directorio podía no ser derivable de la restricción. Ninguna falló sobre el contenido de hoy.

### Management Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

#### Reconciliación de los hallazgos previos de esta lente

[PLAN] artifacts × prior MR findings with resolution==null: Iteration Plan: [2]. TOTAL: 1.
[PROGRESS] artifact=Iteration Plan (1/1), finding index=2 (1/1 total), decision=leave-open, re-registrado bajo su clave.
[EXIT] S_RECONCILE complete: closed=0, deferred=0, rejected=0, left-open=1. Total disposed: 1 of 1.

| Clave | Severidad | Decisión | Qué se verificó contra el contenido persistido de hoy |
|---|---|---|---|
| `Iteration Plan#F2` (iteración 2) | Major | **Persiste — re-registrado bajo su clave, no cerrado** | El plan ya no declara preservado el Use-Case Model: ese objeto del defecto desapareció. Pero el defecto persiste con otro objeto y la misma forma: O3 enumera el Software Architecture Document entre los artefactos «que ningún defecto del ledger alcanza», el ítem 6 lo produce «sin revisión pedida», y la tabla de cabecera asigna ítem y criterio solo a tres claves de la iteración anterior, ninguna de las tres registrada en esta. El criterio E3 del propio plan exige las dos cosas que el documento incumple. No se cierra un defecto cuya propiedad no se satisface |

#### Lo que el stakeholder respondió

Esta lente es la única que pregunta al stakeholder si sanciona avanzar. Su respuesta es el registro.

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| Revisión del hito LCO, No-Go, con los criterios (4) y (5) no cumplidos, 0 Critical y 2 Major abiertos, 3 Minor: ¿sancionas avanzar más allá del LCO hacia Elaboration? | **No** | **Stakeholder sanction: REFUSED** — no hay sanción de avance. El LCO no se alcanza en esta iteración |
| ¿Confirmas que tu orden anterior —no avanzar hasta que los Major estén corregidos, y cerrar los menores si se puede— sigue siendo la condición de avance? | **No** | **Registrado literalmente: la respuesta es No.** No se le atribuye a esa respuesta condición, límite ni prohibición alguna que no haya enunciado: esta revisión no formula una condición de avance en su nombre ni deduce de ella qué debe hacer el equipo a continuación |

**Stakeholder confirmation: CONFIRMED** — el alcance y los objetivos quedaron confirmados en la iteración 1, junto con FR-011 y FR-012; esta revisión no los ha reabierto y ningún hallazgo de este hito toca una línea de alcance declarado. Volver a preguntar lo decidido no es diligencia, es reabrir una decisión cerrada.

**Lo que el No a la segunda pregunta no significa.** No retira la orden anterior ni la confirma: es la respuesta a una pregunta que esta lente formuló, y la respuesta es No. Esta revisión no la interpreta en ninguna de las dos direcciones. Lo que sí consta, y no depende de ella, es el veredicto: el LCO no se alcanza porque los criterios de salida (4) y (5) no se cumplen, y esa es una determinación de esta lente sobre la evidencia de los artefactos, no una consecuencia de la postura del stakeholder.

```plantuml
@startuml
title Intercambio de sancion de esta revision — pregunta, respuesta y lo que queda registrado (LCO, Inception iteracion 3)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Lo que pregunto esta lente" {
  class "P1 Sancion de avance\ncon veredicto No-Go,\n0 Critical / 2 Major / 3 Minor\nenunciados en la pregunta" as Q1
  class "P2 Si la orden anterior\nsigue siendo la condicion de avance" as Q2
  class "P3 Algo que el equipo deba saber" as Q3
}

package "Lo que el stakeholder responde" {
  class "No" as A1
  class "No" as A2
  class "sin respuesta" as A3
}

package "Lo que queda registrado" {
  class "Stakeholder sanction : REFUSED\nno hay sancion de avance" as R1
  class "Registrado literalmente : No\nsin condicion, limite ni prohibicion\nque el stakeholder no enuncio" as R2
  class "Nada que registrar" as R3
}

Q1 --> A1
Q2 --> A2
Q3 --> A3
A1 --> R1
A2 --> R2
A3 --> R3

note bottom of R2
  Una pregunta sin concesion no se rellena con
  la suposicion de lo que el solicitante queria
  oir. El registro dice No porque la respuesta
  fue No.
end note

note bottom of R1
  La sancion se pide y se responde; no se presume.
  Su negativa no crea trabajo nuevo ni retira
  ninguno: nombra el estado del hito.
end note
@enduml
```

#### Trabajo que esta revisión deja abierto, con su dueño y su comprobación de cierre

| Clave | Sev. | Artefacto | Dueño | Qué cierra el defecto — verificación, no promesa |
|---|---|---|---|---|
| `SAD#F5` | Major | Software Architecture Document | Software Architect | La fila «Operación de fichar» de «Size and Performance» describe una sola escritura, la marca. Comprobación: ninguna línea del documento atribuye a la ruta de fichar una escritura en COMP-006, y la tabla coincide con ADR-004, con la tabla de mecanismos y con la tabla de Quality. Lo cierra la lente técnica |
| `Iteration Plan#F2` (gestión) | Major | Iteration Plan | Project Manager | Toda clave abierta del ledger tiene ítem de trabajo y criterio de salida en la tabla de cabecera, y ninguna afirmación del plan declara preservado un artefacto que un defecto abierto alcanza. Comprobación concreta: `SAD#F5`, `Iteration Plan#F2` de la lente técnica y `Test Evaluation Summary#F1` aparecen con dueño y criterio, y O3 e ítem 6 dejan de declarar el Software Architecture Document preservado. Lo cierra esta lente |
| `Iteration Plan#F2` (técnica) | Minor | Iteration Plan | Project Manager | Un solo roadmap y un solo plan fino en el documento. Comprobación: ninguna sección «Roadmap grueso» ni «Iteración en curso» aparece dos veces y ninguna mención de siete iteraciones sobrevive. Lo cierra la lente técnica |
| `Test Evaluation Summary#F1` | Minor | Test Evaluation Summary | Test Manager | La regla del criterio de entrada se enuncia sin dar por pendiente una confirmación ya producida, y la CI se remite al proyecto en lugar de fijar un identificador de ejecución. Lo cierra la lente técnica |
| `Risk List#F2` | Minor | Risk List | Project Manager | La justificación del Impacto 4 no reproduce un total de iteraciones que el plan pueda cambiar. Lo cierra esta lente |

**Los dos Major no se compensan entre sí.** Son defectos de dos documentos distintos, en lentes distintas, y cada uno lo cierra la lente que lo emitió. Corregir la celda del SAD no hace que el plan asigne trabajo, y corregir el plan no hace que la tabla de rendimiento coincida con el ADR.

**Precedencia del rework, y por qué.** Primero el plan, porque es lo que decide la sanción y porque su fallo deja sin destino los otros tres: mientras no asigne trabajo, ningún defecto de este hito tiene dueño ejecutando esta fase. Después el SAD, que es el Major que retiene el criterio (5) y cuyo consumidor —el Test Evaluation Summary— ya construyó su criterio contra la versión correcta de la decisión. Los tres Minor van al final: ninguno lo consume un rol para construir y de ninguno depende un criterio de salida.

### Review Coordinator lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Lo que el stakeholder respondió en esta revisión, registrado literalmente.**

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| Revisión del hito LCO, veredicto No-Go, criterios (4) y (5) no cumplidos, 0 Critical, 2 Major, 3 Minor: ¿sancionas avanzar más allá del LCO hacia Elaboration? | **No** | **Stakeholder sanction: REFUSED** — no hay sanción de avance. El LCO no se alcanza en esta iteración |
| ¿Confirmas que la condición de avance sigue siendo no avanzar hasta que los Major estén corregidos y cerrar los menores si se puede? | **No** | Registrado literalmente: la respuesta es No. No se le atribuye a esa respuesta condición, límite ni prohibición alguna que no haya enunciado, y esta revisión no formula una condición de avance en su nombre |

#### Respuesta del stakeholder a esta consolidación

**Stakeholder finding — nada más que añadir.** Consultado sobre si tenía algo que añadir para la siguiente pasada —un requisito pasado por alto, una corrección, una prioridad entre los tres Major abiertos—, el stakeholder responde que no tiene nada más que añadir. Queda registrado así y sin más: no se le atribuye prioridad entre los tres Major, ni un requisito nuevo, ni una corrección, ni una condición de avance, porque no las enunció. Los tres Major abiertos siguen siendo los del ledger, y el orden de ejecución de la sección anterior es el que esta consolidación ya había arbitrado por razón de proceso, no una preferencia del stakeholder.

**Stakeholder confirmation: CONFIRMED** — el alcance y los objetivos quedaron confirmados en la iteración 1, junto con FR-011 y FR-012; ningún hallazgo de este hito toca una línea de alcance declarado y esta revisión no los ha reabierto.

**La orden de rework que consta en el registro, y de dónde sale.** La condición de que se corrijan los Major antes de avanzar y de que los menores se cierren después si se puede está registrada en este documento como **Stakeholder finding** desde la iteración 2, y sigue siendo la instrucción vigente del stakeholder. No la crea esta consolidación y esta consolidación no la amplía: nombra lo que el ledger ya tiene — tres Major abiertos primero, dos Minor y un Info después. Nada de ese rework toca alcance declarado, y por tanto nada de él se recorta (CON-009 y la condición de la aceptación de riesgos de STK-001).

**Acciones abiertas, en el orden en que deben ejecutarse, con la condición verificable que cierra cada una.**

| Orden | Clave | Sev. | Dueño | Acción | Qué la cierra — verificación, no promesa |
|---|---|---|---|---|---|
| 1 | `Iteration Plan#F2` (gestión) | Major | Project Manager | Extender la tabla de cabecera de objetivos y el plan fino vigente con ítem de trabajo y criterio de salida para cada una de las cinco claves abiertas de este hito, con el dueño que el ledger nombra; reescribir O3 y el ítem 6 para que el Software Architecture Document deje de figurar como preservado | Toda clave abierta del ledger tiene ítem y criterio, y ninguna afirmación del plan declara preservado un artefacto que un defecto abierto alcanza. Lo cierra la lente Management Reviewer, que lo emitió |
| 2 | `Iteration Plan#F2` (técnica) | Major | Project Manager | Dejar un solo roadmap y un solo plan fino en el documento: el de ocho iteraciones y el de la iteración 3; retirar la versión de siete iteraciones y el plan fino de la iteración 2 del artefacto | Ninguna sección titulada «Roadmap grueso» ni «Iteración en curso» aparece dos veces, y ninguna mención de siete iteraciones sobrevive fuera del historial de commits. Lo cierra la lente Reviewer, que lo emitió |
| 3 | `Software Architecture Document#F5` | Major | Software Architect | Corregir la celda «Operación de fichar» de «Size and Performance» para que describa la ruta que ADR-004 fija: un POST, una transacción, un índice único y una sola escritura, la marca; barrer el documento con el criterio de que ninguna línea atribuya a la ruta de fichar una escritura en COMP-006 | La tabla coincide con ADR-004, con la tabla de mecanismos y con la tabla de Quality, y ninguna línea del documento atribuye a la ruta de fichar una escritura en COMP-006. Lo cierra la lente Reviewer, que lo emitió |
| 4 | `Test Evaluation Summary#F1` | Minor | Test Manager | Enunciar el criterio de entrada por la propiedad que no caduca —el escenario se escribe contra la descripción que el baseline declara hoy— sin dar por pendiente una confirmación ya producida; retirar las dos notas del diagrama que la dan por pendiente; remitir la CI al proyecto en lugar de fijar un identificador de ejecución | La regla no afirma el estado de un elemento cuyo registro vive en el grafo, y no queda un identificador de ejecución fijado en el documento. Lo cierra la lente Reviewer |
| 5 | `Risk List#F2` | Minor | Project Manager | Sustituir «el roadmap de siete iteraciones» por una referencia sin cifra al roadmap del Iteration Plan, que es su dueño | La justificación del Impacto 4 no reproduce un total de iteraciones que el plan pueda cambiar. Lo cierra la lente Management Reviewer |
| — | `Development Case#F1` | Info | Process Engineer | Ninguna en esta iteración. Al reevaluar los seis OPTIONAL en la apertura de Elaboration, comprobar el disparador de Glossary contra «categoría del trabajador», «noticia destacada» y los estados del día de fichaje antes de confirmar que no se cumple | No pide rework y no retiene el hito |

**Por qué el plan va primero, y por qué no es una preferencia de esta lente.** Las dos lentes que registraron Major propusieron órdenes distintos —el Reviewer puso primero el SAD porque lo consume un rol que ya construyó su criterio contra la versión correcta de la decisión; el Management Reviewer puso primero el plan—. Se arbitra a favor del plan, por una razón de proceso y no de calidad: el plan es el documento que asigna trabajo, y mientras su tabla de cabecera no nombre cada clave abierta, ninguno de los otros cuatro defectos tiene ítem ni criterio de salida que lo verifique. Corregir el SAD antes deja un criterio de salida que exige algo que el plan no ha recogido; corregir el plan antes deja el trabajo asignado y verificable.

**Los tres Major no se compensan entre sí ni con los siete cierres del hito.** Son defectos independientes en dos documentos, cada uno con la lente que lo emitió y el contenido que lo cierra. Que el hito haya cerrado ocho claves en tres iteraciones no reduce en uno el número de Major abiertos, y que dos de los tres Major vivan en el mismo plan no los convierte en uno.

```plantuml
@startuml
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6
title Ciclo de vida de un hallazgo del hito y precedencia del rework (Inception, iteracion 3)

hide empty description

[*] --> OPEN
state "Abierto - record_artifact_finding" as OPEN
state "Corregido por el dueno del artefacto" as FIXED
state "Verificado por la lente emisora" as VERIF
state "Cerrado - resolve_artifact_finding" as CLOSED

OPEN --> FIXED : hallazgo con dueno y remedio
FIXED --> VERIF : se relee el contenido persistido
VERIF --> CLOSED : la correccion cierra el defecto
VERIF --> OPEN : no lo cierra\nse re-registra bajo la misma clave

state "PRECEDENCIA QUE DESBLOQUEA EL HITO" as SEQ {
  state "1. Project Manager\nIteration Plan F2 (gestion y tecnica)" as S1
  state "2. Software Architect\nSAD F5" as S2
  state "3. Test Manager\nTest Evaluation Summary F1" as S3
  state "4. Project Manager\nRisk List F2" as S4
  state "5. Las lentes emisoras cierran sus cinco claves" as S5
  state "6. Re-sancion del stakeholder" as S6
}
S1 --> S2
S2 --> S3
S3 --> S4
S4 --> S5
S5 --> S6

note bottom of SEQ
  El plan va primero porque su fallo deja sin destino
  los otros cuatro: mientras no asigne item de trabajo
  a cada clave abierta, ningun defecto de este hito
  tiene dueno ejecutando la fase.
end note

note right of CLOSED
  Cierra solo la lente que emitio el hallazgo.
  El ReviewCoordinator consolida el estado:
  no lo altera y no cierra por otros.
end note
@enduml
```

**Escalamiento: ninguno activado, y por qué.** No hay hallazgo fuera de plazo — el ledger no registra vencimientos y la iteración acaba de cerrar. No hay non-compliance de procedimiento: las tres lentes convocadas ejecutaron y los 11 artefactos estaban en su estado persistido. No hay patrón sistémico que elevar al CCB: los defectos están contenidos en dos documentos y tres de los cinco abiertos son consecuencia directa del rework de la iteración anterior, no de una práctica que cruce iteraciones. `Development Case#F1` no se eleva porque no es un defecto.

**Ninguna Change Request abierta por este hito, y la razón consta.** Los cinco defectos y la observación son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance. El ledger de Change Request declara el registro vacío y la tabla de trabajo pendiente no tiene filas.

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
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Veredicto de esta lente: BR-OK-INACTIVE — disciplina NO APLICABLE por §4, sin hallazgo de defecto y sin retención del hito.**

| Artefacto | Disposición desde esta lente |
|---|---|
| Development Case | Aprobado; 1 Info sobre la reevaluación de OPTIONAL en Elaboration, sin rework |
| Vision | Aprobado |
| Use-Case Model | Aprobado desde esta lente. El `#F1` que lo alcanzó es de la lente técnica y consta cerrado por ella |
| Supplementary Specification | Aprobado |
| Glossary | No evaluable: disparador §5.2 no cumplido |
| Casos de uso de negocio, trabajadores y entidades, realizaciones de BUC | No evaluables: disciplina inactiva por `businessProcessLed = false` |

**Lo que esta lente aporta al veredicto del hito, en una frase.** Una confirmación acotada y una negativa explícita: la inactividad de Business Modeling está fundada en los hechos del alcance declarado y no solo declarada en una tabla del Development Case, y su no ejecución no deja ninguna de las siete familias de elemento de negocio sin destino nombrado.

**Lo que esta lente no dice, para que no se lea de más.** No certifica la calidad de los diez casos de uso, ni los umbrales de NFR-001 a NFR-003, ni la arquitectura candidata, ni el plan, ni el registro de riesgos: esas son las lentes técnica y de gestión, y sus hallazgos abiertos siguen en el ledger con su dueño y su remedio. **Esta lente no cierra el hito ni lo desbloquea: retira su propia objeción, que era ninguna.**

```plantuml
@startuml
title Disposicion de la lente de negocio sobre el hito LCO y lo que aporta al veredicto (Inception, iteracion 3)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam noteBackgroundColor #FFFBE6

class "VEREDICTO DE ESTA LENTE\nBR-OK-INACTIVE" as V {
  critical : 0
  major : 0
  minor : 0
  info : 1
  retiene_la_puerta : no
  sancion : no la emite esta lente
}

class "APROBADOS DESDE ESTA LENTE" as OK {
  Development Case — 1 Info, sin rework
  Vision
  Use-Case Model
  Supplementary Specification
}

class "NO EVALUABLES POR ESTA LENTE" as NA {
  Glossary — disparador no cumplido
  BUC — disciplina inactiva
  Trabajadores y entidades — idem
  Realizaciones de BUC — idem
}

class "LO QUE ESTA LENTE NO HACE" as NOT {
  no_registra_hallazgo_de_negocio : no hay defecto de negocio
  no_reabre_el_major_de_otra_lente : es de la lente tecnica
  no_abre_change_request : nada toca alcance declarado
  no_consolida_el_veredicto : es del ReviewCoordinator
}

V --> OK
V --> NA
OK --> NOT
NA --> NOT

note bottom of OK
  Aprobado aqui no significa sin defectos para
  el hito: significa sin defecto de negocio.
end note

note bottom of NOT
  El Info del Development Case no es defecto:
  anota la condicion bajo la cual la
  reevaluacion de OPTIONAL de Elaboration
  podria cambiar de resultado.
end note
@enduml
```

**Ninguna duda consecuente abierta desde esta lente.** No se emite `REQUIRES_USER_INPUT`: esta revisión no abre ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos. El alcance y los objetivos fueron confirmados por el stakeholder en la iteración 1, FR-011 y FR-012 fueron confirmados como suyos, y la sanción de avance se le volvió a preguntar en esta iteración con su respuesta registrada. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya, y esta lente no la reabre ni la convierte en requisito.

### Management Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

#### Veredicto: No-Go

**El hito de Objetivos del Ciclo de Vida no se alcanza en esta iteración.** Dos de los cinco criterios de salida no se cumplen, y cada uno de ellos falla por un Major abierto sobre un artefacto del baseline:

- **Criterio (4) — roadmap de iteraciones con sus revisiones: NO CUMPLIDO.** El Iteration Plan declara dos roadmaps y dos planes finos vigentes a la vez, con siete y ocho iteraciones, y presenta como «en curso» una iteración que ya cerró. El stakeholder decide la sanción sobre ese documento y el ReviewCoordinator consolida el veredicto sobre él: ambos reciben dos respuestas a la misma pregunta. El plan incumple además su propio criterio de salida E7, que exige un roadmap de ocho iteraciones, porque el primer roadmap que un lector encuentra declara siete (`Iteration Plan#F2`, lente técnica).
- **Criterio (5) — arquitectura candidata y traza de todo requisito: NO CUMPLIDO.** La mitad de traza del criterio se cumple y se verificó en el grafo: las cuatro aristas `Realizes` de COMP-004 están sin marca de sospecha y todo requisito declarado tiene elemento que lo realiza. La mitad que falla está dentro del documento: la tabla «Size and Performance» atribuye a la ruta de fichar «un registro de auditoría en la misma transacción» cuando ADR-004 declara que el fichaje normal no produce ninguno de los dos registros, y cuatro secciones más del mismo documento lo repiten correctamente (`SAD#F5`).

**Sanciones y criterios (1), (2) y (3) sí se cumplen.** El alcance está confirmado por STK-001 desde la iteración 1 y ningún hallazgo de este hito lo ha tocado; la arquitectura candidata se ejecuta contra sustitutos bajo control sin recortar ni aplazar alcance ni fijar un tope de gasto; y los ocho riesgos están identificados con la magnitud derivada de su producto, con la aceptación de los cuatro Significant concedida por el stakeholder. Un hito no se cierra con tres criterios de cinco.

**El veredicto no depende de la postura del stakeholder.** Consta arriba que la sanción se pidió y que se negó, y esa negativa no es la razón del No-Go: la razón es que los criterios de salida no se cumplen, y eso esta lente lo determina sobre la evidencia de los artefactos. Si la sanción se hubiera concedido con estos dos Major abiertos, el veredicto de esta lente habría sido el mismo.

#### Salud del proyecto en sus cuatro dimensiones

```plantuml
@startuml
title Estado de salud del proyecto y las cuatro dimensiones — LCO, Inception iteracion 3

hide empty members
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

[*] --> AT_RISK : LCO (4) y (5) no cumplidos

state "EN RIESGO (At-Risk)" as AT_RISK {
  state "Alcance — VERDE" as SCOPE
  state "Calendario — AMBAR" as SCHED
  state "Coste — VERDE" as COST
  state "Calidad — AMBAR" as QUAL
  SCOPE : cero lineas de alcance movidas en tres iteraciones
  SCOPE : cero alcance no declarado
  SCHED : la fase necesita una iteracion que no tenia planificada
  SCHED : el remedio es otra iteracion, nunca alcance recortado
  COST : sin tope de tokens (CON-009); el equipo no fija ninguno
  COST : sin fase cerrada, no hay pronostico que citar
  QUAL : 2 Major y 3 Minor abiertos, todos de lectura de documentos
  QUAL : ninguno toca alcance, seguridad ni frontera de integracion
}

state "SANCIONABLE (Healthy)" as HEALTHY
state "PARADO (Stopped)" as STOPPED

AT_RISK --> HEALTHY : los cinco criterios LCO cumplidos con evidencia verificada
AT_RISK --> STOPPED : se agota el techo de 14 dias del gate humano (R003)
HEALTHY --> [*] : se solicita la sancion al stakeholder

note bottom of AT_RISK
  Una dimension en ambar no es un proyecto
  ambar: es un proyecto con una dimension
  en ambar que exige atencion declarada.
  Aqui son dos, y las dos se cierran con
  correccion de contenido dentro del alcance.
end note

note bottom of HEALTHY
  No es un grado que el equipo se conceda:
  se alcanza cuando ningun criterio de salida
  queda sin cumplir, y lo verifica la revision.
end note
@enduml
```

**Alcance — verde, y es lo más firme de este hito.** Cero líneas de alcance movidas en tres iteraciones, cero elementos no declarados. Las dos derivaciones que llegaron marcadas `[DERIVED]` —FR-011 y FR-012— fueron confirmadas por el stakeholder como requisitos suyos en la iteración 2 y ya no son inferencias: son alcance declarado. Ni el retraso de la fase ni el rework sobre los documentos se ha pagado recortando o aplazando algo, que es la condición que el stakeholder puso a su aceptación de riesgos.

**Calendario — ámbar.** La fase ha necesitado una tercera iteración que no tenía planificada, y este hito pide una cuarta. La causa no es inestabilidad de alcance: es que cada ronda de corrección sobre documentos que se leen enteros produce defectos vecinos, y cada ronda exige su propia solicitud de sanción. El riesgo R003 prevé exactamente esta situación en su escala —Impacto 4— y su remedio es otra iteración, nunca alcance recortado. No se cita aquí ninguna cifra de gasto ni de duración: ninguna fase ha cerrado, y CON-009 prohíbe al equipo fijar un tope desde el que pronosticar.

**Coste — verde, y en verde por ausencia de medición, no por mérito.** No hay presupuesto declarado y CON-009 prohíbe al equipo fijar uno. Lo que se mide es el gasto de la iteración cerrada y sirve para pronosticar la siguiente; como ninguna fase ha cerrado, no hay pronóstico que esta revisión pueda citar y no lo inventa.

**Calidad — ámbar.** Cinco defectos abiertos, dos Major y tres Minor, y los cinco son de lectura de documentos: ninguno toca alcance, seguridad, frontera de integración ni residencia de datos. Lo que los hace materia de gestión y no de estilo es que dos de ellos retienen un criterio de salida del hito y uno de ellos —`Iteration Plan#F2` de esta lente— es un defecto que el rework de la iteración anterior produjo, no un defecto preexistente: la segunda iteración corrigió lo que el ledger de la primera alcanzaba, y el ledger de la segunda trae tres claves que el plan no contempla.

#### Por qué No-Go y no Go condicional

La diferencia entre los dos veredictos está en si las condiciones pendientes pueden formularse como trabajo que el hito no necesita ver terminado. Aquí no pueden: los criterios (4) y (5) no son objetivos, son condiciones de salida, y ambos dependen de una corrección de contenido que se verifica en el propio artefacto. Un Go condicional habría declarado alcanzado un hito cuyos criterios de salida dicen lo contrario, y habría dejado a Elaboration It-1 construyendo sobre un plan que declara dos iteraciones en curso y sobre una tabla de rendimiento que describe un camino que el ADR prohíbe. El gate existe para esto.

**No es una decisión de alcance, y por eso los dos Major no se escalan como duda consecuente.** Los dos se cierran con corrección de contenido dentro de lo ya declarado, con dueño nombrado y remedio escrito en el hallazgo. Lo que se escaló al stakeholder fue la sanción, que es suya; se negó, y el registro no le atribuye condición alguna que no haya enunciado.

**Lo que esta revisión no pide.** No pide producir un artefacto OPTIONAL: los seis están evaluados por el Development Case, ninguno disparado, y esta revisión no reabre esa decisión. No pide recortar alcance para que el hito cierre, que es lo que CON-009 y la condición de la aceptación de riesgos prohíben expresamente. No abre ninguna Change Request: los cinco defectos son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance. No pide la Iteration Assessment: su dueño la escribe en el punto de contacto de la iteración, después de esta revisión.

### Review Coordinator lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Veredicto de este documento: LCO NO ALCANZADO — auto-iteración de la fase requerida.**

**Las condiciones del cierre, comprobadas una a una contra el ledger y contra el registro del stakeholder.**

| Condición | Estado | Dato del que sale |
|---|---|---|
| Cero hallazgos Critical abiertos | Cumple | 0 en los 14 registros del hito |
| Cero hallazgos Major abiertos | **No cumple** | 3 abiertos: `Software Architecture Document#F5`, `Iteration Plan#F2` (gestión), `Iteration Plan#F2` (técnica) |
| Todos los artefactos leídos, ninguno sin leer | Cumple | 11 de 11 persistidos, cobertura 100 % |
| Los objetivos planificados de la iteración, alcanzados | **No cumple** | El plan declara preservado el Software Architecture Document que un defecto abierto alcanza, y no asigna ítem ni criterio de salida a ninguna de las tres claves abiertas por este hito |
| Stakeholder confirmation: CONFIRMED | Cumple | Confirmada en la iteración 1 y no reabierta: ningún hallazgo del hito toca una línea de alcance |
| Stakeholder sanction: GRANTED | **No cumple** | **Stakeholder sanction: REFUSED** |
| Integración del código de la iteración en el baseline con CI verde | No aplica | Inception no produce código de producto: la fase entrega documentación y configuración. La condición pertenece a Construction y Transition |

**Los tres estados posibles del veredicto y por qué este es el que es.** No es escalamiento Critical: cero hallazgos Critical, así que ninguna decisión queda reservada al stakeholder sin preguntar. No es cierre del hito: tres Major abiertos y la sanción denegada. Es el tercer estado — la fase itera. Grabar `requiresIteration: false` con tres Major abiertos abriría falsamente la puerta de la fase: es el peor error que esta lente puede cometer, y es exactamente lo que esta comprobación existe para impedir.

**Los criterios de salida LCO, uno a uno, tal como los reportan las lentes que los verificaron.** (1) acuerdo de alcance, (2) viabilidad y (3) riesgos identificados y clasificados se cumplen. (4) roadmap de iteraciones con sus revisiones no se cumple por `Iteration Plan#F2` (técnica). (5) arquitectura candidata y traza de todo requisito no se cumple por `Software Architecture Document#F5`, aunque la mitad de traza del criterio sí se cumple y se verificó en el grafo: las cuatro aristas `Realizes` de COMP-004 sin marca de sospecha y todo requisito declarado con elemento que lo realiza. Un hito no se cierra con tres criterios de cinco.

**Disposición por artefacto desde esta lente de coordinación.**

| Artefacto | Hallazgos abiertos | Disposición |
|---|---|---|
| Software Architecture Document | 1 Major (`F5`, Reviewer) | Cambios requeridos antes de que un rol dimensione contra su tabla de rendimiento |
| Iteration Plan | 2 Major (`F2` gestión, `F2` técnica), 0 Minor | Cambios requeridos antes de que el plan pueda declarar cerrado su baseline y antes de la re-sanción |
| Test Evaluation Summary | 1 Minor (`F1`, Reviewer) | Cambios requeridos; no retiene el hito |
| Risk List | 1 Minor (`F2`, Management Reviewer) | Cambios requeridos; no retiene el hito |
| Development Case | 0 defectos, 1 Info (`F1`, Business Reviewer) | Aprobado; el Info no pide rework |
| Use-Case Model | 0 | Aprobado; su Major cerrado por la lente que lo emitió |
| Vision | 0 | Aprobado |
| Supplementary Specification | 0 | Aprobado |
| Change Request | 0 | Aprobado |
| Iteration Assessment | 0 | Aprobado; no se le exige describir una iteración que aún no ha cerrado |
| Review Record | 0 | Este documento; su disposición es la de esta sección |

**Efectividad del evento, y su lectura.**

```plantuml
@startuml
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
title Efectividad de la revision del hito LCO — cobertura, ledger y estado de cierre (Inception, iteraciones 1 a 3)

hide empty members

package "Cobertura de este evento de revision" {
  class "Artefactos persistidos\n11" as ART
  class "Artefactos revisados\n11" as REV
  class "Cobertura\n100 %" as COV
  class "Lentes convocadas\n3 de 3 ejecutadas" as LEN
}

package "Ledger del hito — 14 claves" {
  class "Critical\n0" as CR
  class "Major\n6" as MA
  class "Minor\n7" as MI
  class "Info\n1" as INFO
}

package "Estado al cerrar esta consolidacion" {
  class "Cerradas por su lente\n8" as CLO
  class "Abiertas\n6" as OPE
  class "Retienen la puerta\n3 Major" as HOLD
}

package "Distribucion por artefacto" {
  class "Software Architecture Document\n5 — 2 Major, 3 Minor" as A1
  class "Iteration Plan\n4 — 3 Major, 1 Minor" as A2
  class "Risk List\n2 Minor" as A3
  class "Use-Case Model\n1 Major" as A4
  class "Test Evaluation Summary\n1 Minor" as A5
  class "Development Case\n1 Info" as A6
  class "Vision, Supplementary Spec\nChange Request, Iteration Assessment\n0" as A7
}

package "Rework remanente con su dueno" {
  class "Project Manager\nIteration Plan F2 x2, Risk List F2" as R1
  class "Software Architect\nSAD F5" as R2
  class "Test Manager\nTest Evaluation Summary F1" as R3
}

ART --> COV
REV --> COV
LEN --> COV
CR -[hidden]- MA
MA -[hidden]- MI
MI -[hidden]- INFO
CLO -[hidden]- OPE
OPE --> HOLD
A1 -[hidden]- A2
A2 -[hidden]- A3
A3 -[hidden]- A4
A4 -[hidden]- A5
A5 -[hidden]- A6
A6 -[hidden]- A7
R1 -[hidden]- R2
R2 -[hidden]- R3

note bottom of COV
  Numerador y denominador de este evento.
  El hito no se decide sobre un subconjunto.
end note

note bottom of HOLD
  Los tres Major abiertos son contradicciones internas
  de dos documentos. Ninguno toca alcance, presupuesto,
  seguridad, frontera de integracion ni residencia
  de datos.
end note

note bottom of A2
  Concentracion, no patologia sistemica: seis de los
  catorce defectos del hito viven en los dos documentos
  que mas se reescribieron entre iteraciones.
end note

note bottom of R1
  No se reporta esfuerzo de rework en horas ni eficiencia
  de eliminacion de defectos: la primera unidad no la
  produce este sistema y la segunda exige prueba de
  producto que Inception no ejecuta.
end note
@enduml
```

**Lectura de las métricas, que es lo único que las convierte en información.** La cobertura es del 100 % sobre los artefactos persistidos y no es un logro: es la condición de entrada. La distribución dice que el defecto no es sistemático en el baseline sino local a dos documentos —seis de las catorce claves se concentran en el Iteration Plan y el Software Architecture Document, que son los dos que más se reescribieron entre iteraciones—. La correlación que sí importa: tres de las seis claves abiertas son consecuencia de correcciones hechas en este hito o en el anterior, no defectos preexistentes. El rework produce defectos vecinos y el ledger los captura, que es lo que debe ocurrir; lo que se concluye no es que el baseline empeore, sino que reescribir un documento que se lee entero mueve el defecto de sitio, y que corregir una sección exige releer las tablas que la resumen. No se reporta eficiencia de eliminación de defectos ni esfuerzo de rework: la primera exige defectos hallados en prueba frente a defectos hallados en revisión, y en Inception no se ejecuta prueba de producto; el segundo exige horas medidas, unidad que este sistema no produce. Reportarlos con una cifra habría sido inventarlos.

**Lo que este veredicto no dice, para que no se lea de más.** No dice que el proyecto no sea viable: tres criterios de salida LCO se cumplen limpios y el quinto se cumple en su mitad de traza. No dice que el proceso haya fallado: dice que la puerta funciona, y que funciona tres veces seguidas. No dice que el equipo no haya corregido: cerró ocho claves en el hito, entre ellas cuatro Major, y dos de los tres Major abiertos de hoy son la corrección de la iteración anterior vista de cerca. No dice que falte alcance, arquitectura, plan ni riesgos: no falta ninguno, y ningún riesgo nuevo ha aparecido.

**Ninguna duda consecuente abierta desde esta lente.** Los catorce registros del hito y las seis claves abiertas son de lectura de los propios documentos y ninguno toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Las preguntas que eran del stakeholder quedaron preguntadas y respondidas: el alcance y los objetivos en la iteración 1, FR-011 y FR-012 en la iteración 1, y la sanción de avance en esta, con su respuesta registrada. No se le vuelven a preguntar. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta consolidación no la reabre.
