## Document Control
### Reviewer lens
<!-- review: Inception I1 -->

- **Phase:** Inception
- **Status:** Revisión técnica de hito en curso — esta lente no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado; el veredicto del hito lo emite el ReviewCoordinator
- **Iteración y ciclo:** Inception, iteración 1, ciclo 1
- **Lente:** Reviewer — revisión técnica sobre los artefactos de todas las disciplinas activas en la fase
- **Tipo de revisión:** Revisión de hito con checklist (exit criteria LCO), tras inspección individual de cada artefacto
- **Artefactos revisados:** 9 de 9 persistidos
- **Evidencia de ejecución consultada:** CI de `main` (run 47094234314, success, commit 0a488e8); pull requests abiertas (ninguna); ramas con `ready-for-review` (ninguna); issues del tracker (ninguna, abiertas ni cerradas); `docs/CONTRIBUTING.md`, `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md`, `.github/workflows/ci.yml`
- **Hallazgos de esta lente en esta iteración:** 1 Major, 3 Minor, 0 Critical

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
<!-- review: Inception I1 -->

<!-- review: Inception I1 / ManagementReviewer -->

- **Phase:** Inception
- **Status:** Revisión de hito LCO emitida — sanción de avance NO concedida; este documento no declara alcanzado el hito
- **Milestone Target:** LCO — no alcanzado
- **Iteración y ciclo:** Inception, iteración 1, ciclo 1
- **Lente:** Management Reviewer — punto de revisión de hito: ¿satisfacen los artefactos las condiciones de salida de la fase?
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Dentro de ella se sostienen el Project Approval Review y el Project Planning Review: la pregunta de aprobación es la que esta lente plantea al stakeholder y su respuesta es el registro
- **Artefactos revisados:** los 10 persistidos —Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request y este Review Record
- **Evidencia de grafo consultada:** matriz de trazabilidad del proyecto (67 aristas, cobertura 96 %) y consulta de traza descendente de NFR-002
- **Veredicto de esta lente:** Go condicional — con la sanción del stakeholder no concedida
- **Stakeholder confirmation: CONFIRMED**
- **Stakeholder sanction: REFUSED**
- **Hallazgos de esta lente en esta iteración:** 1 Major, 1 Minor

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

- **Phase:** Inception
- **Status:** Consolidación del hito emitida — el veredicto es NO ALCANZADO; este documento no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado
- **Iteración y ciclo:** Inception, iteración 1, ciclo 1
- **Lente:** Review Coordinator — consolidación de las lentes ejecutadas, no evaluación de artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Sostiene el Project Approval Review y el Project Planning Review, que no se calendarizan como eventos separados
- **Lentes que ejecutaron esta revisión:** Technical/Reviewer, Business/BusinessReviewer, Management/ManagementReviewer — las tres ejecutaron y sus veredictos constan en sus propios bloques
- **Lentes inactivas:** ninguna de las tres convocadas quedó inactiva
- **Artefactos revisados:** 10 de 10 persistidos — cobertura 100 %
- **Hallazgos consolidados de este hito:** 0 Critical, 2 Major, 4 Minor, 0 Info — 6 abiertos, 0 cerrados
- **Sancion del stakeholder:** REFUSED
- **Confirmacion del stakeholder:** CONFIRMED
- **Veredicto de este documento:** LCO NO ALCANZADO — auto-iteración requerida

**Fuente de la cifra de hallazgos.** `read_artifact_findings` sobre los diez artefactos persistidos y sobre este Review Record. Un hallazgo cuenta como abierto si su campo `resolution` es nulo. El texto de un artefacto que dice «resuelto» no es una resolución: no se ha contado ninguna.

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I1 -->

**Lente aplicada.** La del punto de revisión de hito: ¿los artefactos satisfacen colectivamente las condiciones para pasar de fase? No la de completitud de un producto, porque Inception no entrega producto. Cada artefacto se evaluó contra el checklist de su disciplina y contra lo que declara la fase, no contra lo que producirá Elaboration.

**Qué se leyó antes de juzgar.** Los nueve artefactos completos, más las cuatro fuentes de evidencia del SCM. La revisión no es una lectura en serie: cada afirmación verificable de un artefacto se trianguló contra su dueño real. La tabla de trazabilidad del Software Architecture Document se contrastó contra el grafo de traza del proyecto (40 raíces, 128 nodos). Las afirmaciones de ejecución del Test Evaluation Summary y del Change Request se contrastaron contra el estado de construcción y el tracker. Las referencias del Development Case a documentos de repositorio se contrastaron leyendo esos documentos.

**Checklist por tipo de artefacto.**

| Artefacto | Checklist aplicado | Qué se comprobó |
|---|---|---|
| Development Case | Conformidad con la línea base IARI + justificación de disparadores | Que declare solo deltas: ni roster reducido, ni propiedad de un CORE reasignada, ni CORE omitido, ni artefacto fuera del universo CORE+OPTIONAL, ni roles fusionados; y que cada uno de los seis disparadores de OPTIONAL se haya evaluado contra su condición §5.2 y no por costumbre |
| Vision | Forma y fuente de las afirmaciones cuantitativas | Que toda cifra tenga fuente declarada o marca de supuesto, que el problema y la posición del producto no añadan alcance, y que las exclusiones declaradas se respeten |
| Use-Case Model | Forma de los casos de uso y anclaje al alcance declarado | Que cada caso de uso cite su FR, que ningún mecanismo transversal (autenticación, auditoría, sincronización) aparezca como caso de uso, que varios actores sobre un mismo proceso declarado sean un caso de uso y no varios, y que la tabla de trazabilidad cubra los identificadores que el artefacto declara |
| Supplementary Specification | Cobertura de FURPS+ sin invención de umbrales | Que cada NFR se desarrolle sin inventar cifras no declaradas, que las ausencias se declaren como ausencias, y que las restricciones transversales se incluyan desde los casos de uso en lugar de modelarse como procesos |
| Software Architecture Document | Partición en subsistemas + integridad de la vista + trazabilidad de componentes | Que ningún subsistema se llame por capa ni por función; que cada componente realice un caso de uso; que las vistas de despliegue respeten las restricciones de topología; y que todo NFR declarado tenga algo que lo realice en la tabla de trazabilidad |
| Risk List | Escala, adopción de riesgos declarados y estrategia | Que no defina una escala propia, que R001 y R002 conserven identificador y magnitud declarados, que la aceptación de los Significant y High conste con la concesión del stakeholder, que ningún riesgo de Keycloak o AD se registre por contradecir CON-016, y que toda evitación nombre la etapa que retira la causa |
| Iteration Plan | Correspondencia con el proceso que el motor ejecuta | Que ninguna etapa o rol planificado sea trabajo que el proceso no corre en esa fase, que el plan nombre un artefacto solo donde su fase lo produce, que ningún ítem lleve tamaño en una unidad que este sistema no mide, y que ninguna fecha se proyecte desde una estimación |
| Test Evaluation Summary | Verificabilidad declarada frente a evidencia real | Que no declare verificado nada que nadie haya ejecutado, que una tasa de éxito sobre cero ejecuciones no se presente como cero, y que lo que afirma de la CI coincida con la CI |
| Change Request | Contrato de etiquetas y estado del ledger | Que el ciclo de vida sea una issue por CR con transiciones de etiqueta, que severidad y prioridad sean ejes independientes, y que el estado que declara coincida con el tracker |

**Evidencia de ejecución del SCM.** Sin ella la revisión evaluaría lo que se planeó, no lo que ocurrió.

```plantuml
@startuml
title Cobertura de la revision LCO — nueve artefactos y la evidencia del SCM

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Inventario: 9 artefactos persistidos,\n0 pull request abiertos, 0 issues en el tracker;

partition "Lente Environment" {
  :Development Case;
}
partition "Lente Requirements" {
  :Vision;
  :Use-Case Model;
  :Supplementary Specification;
}
partition "Lente Analysis & Design" {
  :Software Architecture Document;
}
partition "Lente Project Management" {
  :Risk List;
  :Iteration Plan;
}
partition "Lente Test" {
  :Test Evaluation Summary;
}
partition "Lente Configuration & Change Management" {
  :Change Request;
}
partition "Evidencia de ejecucion — SCM" {
  :CI de main: run 47094234314, success,\ncommit 0a488e8;
  :Sin ramas ready-for-review pendientes de pull request;
  :Sin issues abiertas ni cerradas;
}

:Triangulacion contra el grafo de traza\n(40 raices, 128 nodos);
:Veredicto por artefacto y por criterio;
:3 hallazgos, todos sobre el Software Architecture Document;
stop
@enduml
```

**Lo que esta revisión no evalúa, y es deliberado.** No evalúa la Iteration Assessment: la escribe el Project Manager después de esta revisión y no puede describir una iteración que aún no ha cerrado. No evalúa la Project Approval ni la Planning review point como artefactos: las sostiene el Management Reviewer dentro de este mismo hito. Y no evalúa el cumplimiento de los cinco criterios de aceptación: ninguno es verificable en Inception y el Test Evaluation Summary lo declara sin disimulo.

### Business Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / BusinessReviewer -->

#### Alcance de esta lente: el disparador de §4, no la profundidad de un modelo que no existe

Esta lente no audita el modelo de negocio contra la calidad de sus realizaciones; audita si la disciplina **debía ejecutarse**. Un veredicto de inactividad mal fundado es tan defectuoso como un modelo ausente, y por eso el veredicto se comprueba contra los hechos del alcance declarado y no se acepta de la tabla del Development Case.

**Lo que se comprueba, en este orden.**

| # | Comprobación | Qué la invalida |
|---|---|---|
| 1 | La clasificación §4 registrada dice `isBusinessProcessLed = false` | Que el registro diga lo contrario, o que no exista |
| 2 | El alcance declarado no modela ni reingenieriza un proceso de negocio | Un `as-is`/`to-be`, rediseño de un flujo de trabajo existente, ERP, BPM o fusión de organizaciones en el alcance |
| 3 | Los casos de uso están anclados a procesos que el stakeholder ya declaró, no descubiertos por modelado | Un caso de uso sin FR declarado del que derive |
| 4 | Cero secciones de negocio en los artefactos que las albergarían (Use-Case Model, Glossary) | Una sección de casos de uso de negocio, trabajadores o entidades, aunque esté a medias |
| 5 | Ninguna familia de elemento de negocio queda huérfana — ni siquiera la cubre otro rol sin declararlo | Un actor de negocio, una regla o una entidad que nadie declara y que el proyecto necesita |
| 6 | Las reglas de negocio declaradas conservan identificador, origen, anclaje y condición verificable | Una regla sin dueño, sin anclaje a un caso de uso o sin condición comprobable |
| 7 | La ausencia de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Requisitos declarados sin caso de uso que los refine |

**Lo que esta lente deliberadamente NO evalúa.** No evalúa la forma de los diez casos de uso, ni la idoneidad de los umbrales no funcionales, ni la arquitectura candidata: son las lentes del Reviewer técnico y del Management Reviewer, y sus hallazgos ya constan en el registro con su dueño. Duplicarlos aquí añadiría una segunda fila al mismo defecto y ensuciaría el panel del stakeholder. Tampoco exige realizaciones de caso de uso de negocio, trabajadores ni entidades: pedirlas en Inception sobre una disciplina inactiva sería un defecto de esta lente, no del proyecto.

**La evidencia de la decisión, en un solo mapa.** Las siete familias que Business Modeling aportaría, y dónde queda cubierta cada una cuando la disciplina no se ejecuta.

```plantuml
@startuml
title Business Modeling — familias de elemento de la disciplina y donde quedan cubiertas (Inception, iteracion 1)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Familias que produce Business Modeling" {
  class "Actores de negocio" as BAC <<modelo de negocio>>
  class "Casos de uso de negocio (BUC)" as BUC <<modelo de negocio>>
  class "Trabajadores de negocio" as BWK <<realizacion>>
  class "Entidades de negocio" as BEN <<realizacion>>
  class "Reglas de negocio BR-NNN" as BR <<reglas>>
  class "Realizaciones de BUC\n(trabajadores por entidades)" as BREAL <<realizacion>>
  class "Puente negocio a sistema\n(dispensacion de automatizacion,\nactor de sistema candidato,\nclase de analisis candidata)" as BRIDGE <<derivacion>>
}

package "Donde queda cubierta cada familia, con evidencia" {
  class "STK-001, STK-004\nactores declarados del sistema" as SK <<declarado>>
  class "UC-001 a UC-010\n10 casos de uso de sistema" as UCM <<Use-Case Model>>
  class "CON-012, CON-018, CON-021, CON-022" as CON <<BusinessRule>>
  class "Keycloak, Active Directory\nactores de soporte" as EXT <<sistemas externos>>
  class "Clases de analisis\n(Elaboration, Designer)" as ACL <<fase siguiente>>
}

BAC ..> SK
BUC ..> UCM
BWK ..> UCM
BEN ..> ACL
BR ..> CON
BREAL ..> UCM
BRIDGE ..> UCM
BRIDGE ..> EXT

note right of BAC
  N/A por disciplina inactiva
  (business-process-led = false).
  La fila «no aplica» es correcta:
  no queda familia huerfana ni
  ningun rol la rellena por otro.
end note

note bottom of BR
  4 reglas declaradas, las 4 con
  identificador, origen, anclaje a un
  caso de uso y condicion verificable.
end note

note bottom of BRIDGE
  El puente ya esta resuelto un nivel
  mas abajo: los 12 FR declarados tienen
  10 casos de uso de sistema que los refinan.
end note
@enduml
```

**Fuentes leídas antes de emitir el veredicto.** El Development Case completo (decisión 1 y su tabla de disparadores), el Use-Case Model completo (diagrama, actores, inventario, las cuatro especificaciones y su tabla de trazabilidad), la Vision completa (posición del producto, frontera, características, exclusiones) y la Supplementary Specification por sus restricciones transversales. La clasificación §4 se leyó del registro, no de la prosa del Development Case.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / ManagementReviewer -->

**Punto de revisión aplicado.** El de hito: ¿satisfacen los artefactos, colectivamente, las condiciones para pasar de fase? No el de completitud de un producto, porque Inception no entrega producto. Cada afirmación verificable se contrastó contra su dueño real y contra el grafo; ninguna se aceptó por lo que el artefacto dice de sí mismo.

**Procedencia de la autoridad de esta lente.** No es una opinión sobre calidad técnica —esa es la lente del Reviewer, y sus hallazgos se leen, no se duplican—. Es la verificación de que el proyecto puede pasar de fase: que el alcance está acordado, que los riesgos están clasificados con magnitud derivada y no elegida, que el plan no promete lo que el registro de riesgos no sostiene, que la arquitectura candidata existe y está completa en su tabla de traza, y que el stakeholder sanciona. La sanción es la pregunta que esta lente formula y su respuesta es el registro.

**Los cinco criterios de salida LCO, evaluados uno a uno.**

| # | Criterio | Veredicto | Evidencia verificada |
|---|---|---|---|
| LCO-1 | Los stakeholders están de acuerdo en el alcance | **Cumplido — confirmado** | El stakeholder confirma el alcance y los objetivos declarados. Los 12 FR se refinan en 10 UC con cobertura de traza del 96 % (67 aristas); «Not in scope» de la Vision reproduce la lista de exclusiones declarada sin añadir ni recuperar ninguna. FR-011 y FR-012, que llegaron marcados `[DERIVED]`, quedan confirmados como requisitos del stakeholder |
| LCO-2 | El proyecto es viable | **Cumplido** | Los sustitutos eliminan la dependencia de los dos sistemas que el equipo no opera (CON-014), de modo que ninguna etapa espera a un sistema ajeno; el stack está declarado y anclado (.NET 10, Razor Pages, PostgreSQL 18); la arquitectura candidata contiene seis ADR con sus alternativas descartadas por la restricción que las prohíbe |
| LCO-3 | Los riesgos iniciales están identificados y clasificados | **Cumplido con 1 Minor** | Ocho riesgos registrados. Recalculé P × I en los ocho: R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6 — la banda declarada coincide con la derivada en los ocho, y ninguna magnitud se eligió a mano. Los cuatro Significant llevan la concesión previa de STK-001 citada literalmente. Cero riesgos de disponibilidad, configuración o propiedad de Keycloak y AD (CON-016). Defecto: la escala se atribuye a un «Development Case §9.10» que no existe (MR-F1) |
| LCO-4 | Existe roadmap de iteraciones con sus revisiones | **Cumplido con 1 Major** | Seis iteraciones y cuatro revisiones de hito, cada una con sus propios criterios de salida; cada uno de los cinco AC tiene iteración y evidencia asignadas; ningún ítem de trabajo lleva tamaño en ninguna unidad y ninguna fecha se proyecta. Defecto: el plan afirma que la mitigación de R003 se ejerce en Elaboration cuando el Risk List declara que R003 no tiene mitigación del lado del equipo (MR-F2, Major) |
| LCO-5 | Existe arquitectura candidata | **Retenido** | Los tres puntos que deciden el diseño están nombrados —dónde se sella la marca (ADR-003), cómo se proyecta AD sin copia (ADR-002) y qué forma tiene el rastro de auditoría (ADR-004)—. Pero NFR-002 no tiene ninguna arista en el grafo: `model_get_downstream(NFR-002)` devuelve vacío mientras NFR-001 y NFR-003 sí trazan. El Major `SAD#F1` de la lente Reviewer sigue con `resolution` nula, y un criterio retenido impide la sanción aunque los otros cuatro pasen |

**La sanción, y por qué su resultado es el veredicto.** El stakeholder confirma el alcance y confirma FR-011 y FR-012, y **no sanciona avanzar**. Su respuesta no es una reserva negociable ni una respuesta incompleta: el texto de la sanción es afirmativo y su denegación es la decisión del hito. Además ordena el camino de vuelta — corregir los Major para poder avanzar, y los Minor también si se pueden, porque de lo contrario habrá que cerrarlos en Elaboration. Esa orden es un pedido del stakeholder y se registra como tal; no se reclasifica, no se difiere y no se convierte en una recomendación del equipo.

**Cuadro de mando de salud del proyecto — cuatro ejes, ninguno sustituye a otro.**

```plantuml
@startuml
title Cuadro de mando de salud del proyecto — cuatro ejes, Inception iteracion 1

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "ALCANCE" as ALC {
  estado : VERDE
  medida : 12 FR -> 10 UC; 23 CON citadas; 5 AC con iteracion
  cobertura_traza : 96 por ciento (67 aristas)
  sin_origen : ninguna funcionalidad fuera del alcance declarado
  nota : FR-011 y FR-012 confirmados por el stakeholder
}

class "CALENDARIO" as CAL {
  estado : VERDE
  fechas_proyectadas : ninguna
  tamano_por_item : ninguno, en ninguna unidad
  cola_humana : R003, techo 14 dias, sin estimacion
  gate_humano_en_plan : no — declarado fuera del trabajo del equipo
}

class "COSTE" as COS {
  estado : VERDE por ausencia declarada
  tope_tokens : CON-009 lo prohibe; el plan no lo fija
  gasto_medido : no existe — ninguna fase ha cerrado
  pronostico : ninguno, y no se inventa
  alcance_recortado_para_caber : no
}

class "CALIDAD" as QAL {
  estado : AMBAR — un Major abierto
  verificado_por_ejecucion : nada, y no se declara
  CI : success en main
  hallazgos_major : 1 (SAD#F1, NFR-002 huerfano)
  hallazgos_minor : 6 (4 SAD, 2 de gestion)
}

class "SANIDAD DEL HITO" as HIT {
  criterios_cumplidos : 3 de 5
  criterios_con_defecto : 2
  sancion_stakeholder : REFUSED
  veredicto : LCO NO ALCANZADO
  salida : corregir Major y re-someter la sancion
}

ALC --> HIT : sostiene
CAL --> HIT : sostiene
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
  —no hay pruebas de producto— sino de un
  requisito declarado sin elemento que lo
  realice en el modelo.
end note
@enduml
```

**Tres de los cuatro ejes en verde y el hito no se sanciona: eso es deliberado.** El alcance está acotado y trazado, el calendario no proyecta ninguna fecha ni tamaño, y el coste no incurre en el defecto que esta lente persigue —no hay caja de tokens, ni alcance recortado para caber en una estimación—. Lo que retiene el hito no es un eje de gestión: es un requisito declarado sin elemento que lo realice en el modelo, más la denegación de sanción. Un proyecto puede estar en verde en tres ejes y no pasar la puerta; confundir el color del cuadro de mando con el veredicto es exactamente el error que esta lente existe para no cometer.

**Checklist aplicada por artefacto de gestión.**

| Artefacto | Qué se comprobó | Resultado |
|---|---|---|
| Vision | Que ninguna cifra cuantitativa carezca de fuente o de marca de supuesto | PASS — BG-001 se declara no verificable por falta de línea base declarada, que es la respuesta correcta: inventar una línea base habría sido el defecto |
| Risk List | Que la magnitud sea la banda de la exposición y no una elección; que la aceptación de los Significant conste del stakeholder; que ninguna evitación nombre una etapa que solo registre la causa | PASS salvo la cita de la escala (MR-F1) |
| Iteration Plan | Que ningún ítem lleve tamaño en una unidad que este sistema no mide; que ninguna fecha se proyecte; que el plan no prometa un estado de riesgo que el registro no sostenga | FAIL en lo tercero (MR-F2) |
| Test Evaluation Summary | Que no declare verificado nada que nadie haya ejecutado y que una tasa sobre cero ejecuciones no se presente como cero | PASS — «una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia», y el registro de defectos vacío se declara como ausencia de pruebas |
| Development Case | Que declare solo deltas y que la política de medición no fije un tope de gasto | PASS — sin tope (CON-009), dos relojes nunca sumados, ninguna velocidad por iteración, ninguna unidad de persona-semana |
| Change Request | Que el ledger no duplique el estado vivo del SCM y que severidad y prioridad sean ejes independientes | PASS |
| Use-Case Model | Cobertura de casos de uso: si lo planificado está identificado y si los arquitectónicamente significativos están resueltos | PASS — 10 UC para 12 FR, los tres significativos especificados |

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Qué consolida esta lente y qué no.** Consolida el proceso de la revisión: que las tres lentes convocadas ejecutaran, que sus hallazgos estén en el ledger con dueño y remedio, y que la decisión del hito se apoye en datos de ese ledger. No evalúa la calidad de los artefactos — eso es de la lente Reviewer, Business Reviewer y Management Reviewer — y no re-registra ni cierra sus hallazgos.

**Cadencia de revisiones de la fase.** Inception tiene un único evento de revisión: el LCO. Dentro de él se sostienen los dos puntos de revisión que Inception exige — el Project Approval Review, que es la pregunta de aprobación de alcance y viabilidad, y el Project Planning Review, la lente de factibilidad sobre el Development Case y el roadmap del Iteration Plan. Calendarizarlos como eventos separados, o como ítem de trabajo de otro rol, duplicaría el mismo gate.

```plantuml
@startuml
title Revisiones de Inception — cadencia de lentes y gate LCO

skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:LCO — Lifecycle Objectives Review\nunico evento de revision de la fase;
note right
  Dentro del LCO se sostienen los dos puntos
  de revision de Inception: Project Approval
  Review (alcance y viabilidad frente a
  Vision y Risk List) y Project Planning
  Review (Development Case + roadmap del
  Iteration Plan). No son eventos separados
  ni items de trabajo de otro rol.
end note
fork
  :Reviewer — lente tecnica;
  :9 artefactos + evidencia del SCM;
fork again
  :BusinessReviewer — lente de negocio;
  :4 artefactos + clasificacion de disciplina;
fork again
  :ManagementReviewer — lente de gestion;
  :LCO-1 a LCO-5 + sancion del stakeholder;
end fork
:ReviewCoordinator — consolidacion del hito;
:6 hallazgos: 0 Critical, 2 Major, 4 Minor;
if (Sancion del stakeholder) then (REFUSED)
  :LCO NO ALCANZADO;
  :Auto-iteracion\nrework de 2 Major y 4 Minor;
  :Re-revision y re-sancion;
  stop
else (GRANTED)
  :LCO ALCANZADO;
  :Elaboration;
  stop
endif
@enduml
```

**Participación de las lentes — registro de lo que ocurrió, no de lo que se esperaba.**

| Lente | Estado | Qué cubrió | Hallazgos |
|---|---|---|---|
| Technical / Reviewer | EXECUTED | Los 9 artefactos más la evidencia del SCM: CI de `main`, pull requests, ramas `ready-for-review`, issues, y los cuatro documentos de repositorio | 1 Major, 3 Minor |
| Business / BusinessReviewer | EXECUTED | Veredicto de aplicabilidad de Business Modeling contra la clasificación de disciplina y las cuatro fuentes donde la disciplina dejaría rastro | 0 |
| Management / ManagementReviewer | EXECUTED | Los cinco criterios de salida LCO y la pregunta de sanción al stakeholder | 1 Major, 1 Minor |
| Ninguna lente inactiva | — | Las tres convocadas ejecutaron | — |

**Conflictos entre lentes: ninguno que arbitrar.** Las tres lentes evaluaron sin solaparse y ninguna contradijo a otra en un juicio sobre un artefacto. Los dos artefactos con hallazgos de dos lentes — ninguno — no existen: el Software Architecture Document es de la lente Reviewer y el Iteration Plan y el Risk List son de la lente Management Reviewer. La lente Management Reviewer registró como evidencia el defecto `SAD#F1` sin re-registrarlo bajo su propia clave, que es el comportamiento correcto: un defecto, una fila en el ledger, cerrado por la lente que lo emitió.

**Un solo solapamiento que sí se resolvió, y cómo.** La lente Reviewer y la lente Management Reviewer registraron por separado la misma clase de defecto sobre dos artefactos distintos: el SAD asigna UC-004 y UC-010 a Elaboration It-2 y el Iteration Plan las asigna a Construction It-1. La lente Management Reviewer declinó registrarlo como hallazgo propio y lo anotó como propiedad de la lente Reviewer bajo `SAD#F3`, porque el artefacto sin autoridad sobre la planificación es el SAD y no el plan. La consolidación respeta esa asignación: un dueño, una clave, un cierre.

**Criterio de entrada aplicado.** Las tres lentes leyeron los artefactos en su estado persistido y no en borrador, la evidencia del SCM se consultó directamente y no por lo que un artefacto afirma de sí mismo, y el stakeholder fue consultado por la única lente autorizada a hacerlo. Ninguna lente evaluó una Iteration Assessment ni declaró alcanzado el hito.

## Findings
### Reviewer lens
<!-- review: Inception I1 -->

#### Development Case

Conformidad con la línea base IARI y justificación de disparadores. Los seis disparadores §5.2 se auditaron uno a uno contra su condición, no contra la tabla.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| El documento declara solo deltas y no reproduce el roster de 26 roles ni el catálogo CORE | Pass | «Tailoring Overview»: dice expresamente que reasignar, suprimir o fusionar sería redefinición y que este documento no lo hace |
| No reasigna la propiedad de ningún CORE | Pass | «Roles and Ownership» remite a la línea base y declara que ninguna responsabilidad se redistribuye mientras Business Process Analyst y Capsule Designer no trabajan |
| Business Modeling inactiva con su condición correcta | Pass | Decisión 1, con `business-process-led = false` y el fundamento en el alcance: nada modela ni reingenieriza un proceso de negocio |
| Capsule Designer sin trabajo con su condición correcta | Pass | Decisión 2, con `real-time-system = false` y el fundamento en CON-021, FR-011 y FR-002 |
| Ningún artefacto fuera del universo CORE + OPTIONAL | Pass | «Artifacts and Templates» nombra los 16 CORE; los documentos de repositorio y las rutas de herramienta se referencian por ruta y propietario, que es el formato que la línea base prevé |
| Ningún OPTIONAL declarado disparado | Pass | Los seis evaluados en su tabla; ninguno se declara disparado y ninguno se cumple contra los hechos del proyecto |
| Las ausencias de los OPTIONAL condicionados por fase se declaran como tales, no como «no aplica» | Pass | Architectural Proof-of-Concept y Deployment Model dicen que Inception no cumple la condición de fase **y además** que el hecho no se da; se reevalúan al abrir Elaboration |
| Auditoría de los seis disparadores contra su condición, no aceptación de la tabla | Pass | Glossary: el dominio no tiene vocabulario especialista y los dos términos que exigen precisión los fija el alcance (FR-010, FR-008). Data Model: tres conceptos persistidos, no un sistema centrado en datos, y sin migración (CON-018). Test Plan: NFR-003 audita las acciones del portal, no el proceso de prueba; no hay entrega formal. UI Prototype: la capa visual la fija un diseño con autoridad (CON-019) — es un acierto que el disparador no se dispare aquí. Los otros dos ya cubiertos arriba |
| La política de medición coincide con la línea base | Pass | Sin tope de tokens y sin permitir al equipo fijarlo (CON-009); dos relojes separados y nunca sumados; ninguna velocidad por iteración; ninguna unidad de persona-semana |
| Las referencias a documentos de repositorio son de ruta y propietario, sin registrar su estado | Pass | Las cuatro filas de la tabla de rutas; el estado de esos documentos se leyó del repositorio para esta revisión y ninguno lo contradice |

**[OBSERVACIÓN]** La decisión 8 («sin desviación de intensidad») es correcta y no necesita acción: la matriz canónica se confirma tal cual y una desviación solo la concede el stakeholder.

#### Vision

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna cifra cuantitativa sin fuente o sin marca de supuesto | Pass | «Criterios de éxito medibles»: BG-001 se declara **no verificable** porque el stakeholder declara el objetivo y declara a la vez que no hay línea base. Es la respuesta correcta — inventar una línea base habría sido el defecto |
| El problema y la posición del producto no añaden alcance | Pass | Cada elemento citado trae su identificador; los tres procesos son los tres declarados |
| Las exclusiones declaradas se respetan y no se tratan como huecos | Pass | «Not in scope» reproduce las exclusiones del alcance y añade las dos operativas (CON-017, CON-020) |
| La open question del stakeholder se deja fuera sin convertirla en requisito | Pass | «Fuera de este ciclo, por decisión del stakeholder»: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request |
| La frontera identifica los sistemas externos con su topología correcta | Pass | Keycloak descrito como interno a la red corporativa (CON-005), AD como sistema de registro de solo lectura (CON-006, CON-013) |
| No declara un Traceability table siendo un artefacto fuera de la cadena | Pass | El documento no declara etiquetas propias; la ausencia de tabla es lo correcto, no un defecto |

#### Use-Case Model

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Todo caso de uso cita un FR declarado y ese FR está en el alcance | Pass | Los diez; ninguno cita un identificador ausente ni una cita entre comillas en el hueco de origen |
| Ningún mecanismo transversal modelado como caso de uso | Pass | La nota del diagrama y la sección «Mecanismos transversales» declaran autenticación y permisos como restricciones de la Supplementary Specification; FR-011 y FR-012 se declaran comportamiento de UC-001, UC-002 y UC-003 |
| Varios actores sobre el mismo proceso declarado = un caso de uso con varios escenarios | Pass | UC-004 es el caso que se jugaba esto y está resuelto explícitamente: un caso de uso con dos escenarios, y el texto lo razona |
| FR-008, que se refiere a dos momentos (publicar y editar), no se convierte en dos casos de uso | Pass | Es origen de UC-005 y UC-006, que son dos procesos distintos; la bandera de destacado se trata dentro de cada uno |
| La tabla de trazabilidad cubre los identificadores que el artefacto declara y ninguna arista copiada | Pass | Diez filas, una por caso de uso, todas `Refines` con `—` en `Traza hacia`. Ni un identificador declarado falta, ni una fila usa `Traza hacia` para algo que no sea `DependsOn` |
| Las cuatro especificaciones respetan la forma del caso de uso | Pass | Flujo principal, flujos alternativos con condición y curso, precondición y postcondición, reglas de negocio citadas. UC-001 tiene sus cuatro ramas de red, sesión, duplicado y doble pulsación |
| Lo que la fase no debe especificar se declara diferido, no se finge | Pass | «Casos de uso detallados en Elaboración» nombra los seis y da la razón |
| El cuarto criterio de búsqueda del directorio tiene origen a la vista | Pass | Se declara derivado del diseño a medida (CON-019) sobre un campo que el portal posee (FR-010), no de FR-009, y se pide al Tester que lo cubra además de los tres — es exactamente la conducta que R008 exige |

**[OBSERVACIÓN]** La fila de UC-003 cita FR-009 y FR-012, y el grafo lo confirma con dos aristas `Refines` desde `FR-012` hacia `UC-002` y `UC-003`.

#### Supplementary Specification

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Cada NFR se desarrolla sin inventar umbrales no declarados | Pass | NFR-001 da 3 s y 1 s tal como se declararon; NFR-002 se niega a fijar objetivo de recuperación o nivel de redundancia; NFR-003 separa los dos juegos de campos |
| Las ausencias se declaran como ausencias, no se rellenan | Pass | SS-P-04 declara que la exportación **no tiene** umbral y explica por qué no hereda los 3 s de la carga de página. SS-R-08 hace lo mismo con la tolerancia a fallos |
| Los mecanismos transversales viven aquí y no como casos de uso | Pass | El diagrama de restricciones incluidas y la sección «Restricciones transversales incluidas desde cada caso de uso» lo dicen y lo dibujan; un caso de uso «Autenticar» o «Auditar» se rechaza expresamente |
| Los dos niveles de permiso, y solo dos, sin que la categoría del trabajador sea un permiso | Pass | SS-F-02 y SS-F-03, con la regla explícita de que ninguna regla lee la categoría |
| La restricción por ausencia (SS-D-09) lleva identificador | Pass | Es la restricción que un diseño entusiasta rompe primero, y lleva número para poder citarla |
| La interfaz deliberadamente ausente se declara | Pass | «No hay interfaz con el sistema de nóminas», dibujada como un componente sin arista |
| El cambio de hora y la hora repetida de octubre quedan fijados como requisito | Pass | SS-A-04 y la precisión final: el requisito es que ninguna marca quede ambigua; el mecanismo lo decide el Software Architect — y el SAD lo recogió en ADR-003 |

**[OBSERVACIÓN]** La sección «Estados del fichaje en el histórico» remite la open question al stakeholder sin decidirla ni convertirla en requisito.

#### Software Architecture Document

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ningún subsistema se llama por capa ni por función | Pass | Seis subsistemas, y el documento razona explícitamente por qué no se llaman Presentación, Aplicación ni Infraestructura. Cada uno nombra el área de cambio que encapsula |
| Cada componente tiene un caso de uso que realiza o una restricción que lo justifica | Pass | COMP-003 a COMP-006 realizan casos de uso; COMP-001 y COMP-002 se justifican por restricción y el documento lo dice en lugar de disimularlo |
| La vista de despliegue respeta CON-005 | Pass | Keycloak y AD dentro del parque interno, con la nota expresa de que ponerlo en la nube contradiría CON-005. El nodo del proveedor SCM se identifica como cadena de herramientas, no como nodo del portal |
| El mecanismo de idempotencia y el sellado del instante coinciden con CON-021 y FR-011 | Pass | ADR-003: clave por pulsación, índice único en la base, conflicto devuelve la marca existente, instante absoluto. Las tres alternativas descartadas están razonadas contra la restricción que las prohíbe |
| Las dos formas de auditoría son tipos distintos y no un molde con campos anulables | Pass | ADR-004 y su diagrama de clases; la alternativa del molde único se descarta nombrando NFR-003 |
| Ningún componente de sincronización, caché de cliente, reconciliación o integración con nóminas | Pass | «Un mecanismo deliberadamente ausente: la sincronización», más la nota del diagrama de componentes |
| Todo NFR declarado tiene algo que lo realiza en la tabla de trazabilidad | **Fail** | NFR-002 no tiene ninguna arista en el grafo (`model_get_downstream` vacío) mientras NFR-001 y NFR-003 sí. La sección «Quality» la trata, la tabla «Traceability» no. **Hallazgo F1 (Major)** |
| Los identificadores citados pertenecen a una familia del catálogo | **Fail** | «COMP-303» en la sección de UC-003: no existe. **Hallazgo F2 (Minor)** |
| El artefacto no contradice a otro artefacto del baseline | **Fail** | «Iteración propuesta» en «Use-Case View» asigna UC-010 y UC-004 a Elaboration It-2; el Iteration Plan las asigna a Construction It-1. **Hallazgo F3 (Minor)** |
| El diagrama de secuencia no manda trabajo que ningún requisito pide | **Fail** | Auditoría en cada fichaje normal (UC-001), que NFR-003 no exige y la especificación de UC-001 no tiene. **Hallazgo F4 (Minor)** |

Los cuatro hallazgos están registrados con su criterio, su ubicación y su remedio. El Major es el único que retiene el hito desde esta lente: la tabla de trazabilidad es lo que el Test Manager y el Management Reviewer leen para saber qué elemento responde por cada requisito declarado.

#### Risk List

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No define una escala propia | Pass | Reproduce la escala del Development Case y dice expresamente que la magnitud es la banda del producto y no se elige |
| R001 y R002 conservan identificador y magnitud declarados | Pass | 3×3=9 Significant y 3×2=6 Moderate, tal como llegaron |
| La aceptación de los Significant consta con la concesión del stakeholder | Pass | La concesión se cita literal y su condición —el tratamiento nunca recorta ni aplaza alcance— se repite como condición de toda aceptación |
| Ningún riesgo de disponibilidad, configuración o propiedad de Keycloak o AD | Pass | «Riesgos no levantados, y por qué», y el razonamiento de que R003 no contradice CON-016 porque habla del reloj de cola de un gate humano, no de disponibilidad |
| Ningún riesgo con mecanismo de dotación de personas | Pass | Los ejecutantes son agentes; el actor humano que ese riesgo necesitaría no existe. Se declara en lugar de inventarse un riesgo de moral de equipo |
| Toda evitación nombra la etapa que retira la causa | Pass | R006 y R007 nombran la etapa **Designer — Design Model** de Elaboration y qué se fija allí; una etapa que solo registrara la causa no evitaría el riesgo |
| El gate humano se acota aquí y no en el plan | Pass | R003: techo de 14 días de cola, sin estimación y sin fecha proyectada, medición real reportada aparte, y el remedio «otra iteración» si el techo se agota |
| Ningún riesgo se cierra por decisión del equipo | Pass | Los ocho tienen estrategia declarada; ninguno se declara evitado ni cerrado |
| La tabla de trazabilidad usa `Traces To` solo para `DependsOn` | Pass | Las ocho filas, sin excepción |

**[OBSERVACIÓN]** R008 es el riesgo que este proyecto necesita y el más fácil de no levantar: el diseño a medida tiene autoridad sobre la capa visual y puede traer controles que ningún FR declara. Que esté registrado, con su señal de disparo y sin recortar la autoridad del diseño, es un acierto.

#### Iteration Plan

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna etapa ni rol planificado es trabajo que el proceso no ejecuta en esa fase | Pass | Los diez ítems de Inception coinciden con las etapas del proceso; el perfil de agentes por iteración no adelanta trabajo de otra fase |
| La puerta humana no se planifica como trabajo del equipo | Pass | CON-015 aparece declarada como gate de otro dueño y **no** en el plan fino ni en el perfil de agentes |
| El plan nombra un artefacto solo donde su fase lo produce | Pass | El Release Notes no aparece en Inception; la Iteration Assessment no se planifica aquí |
| Ningún ítem de trabajo lleva tamaño | Pass | Se declara en el texto y se repite en el diagrama: el eje es el orden, no la duración. El «1 day» de los diagramas se explicita como unidad de trazado del motor, no como estimación |
| Ninguna fecha proyectada | Pass | Ninguna. La cola humana se mide, no se pronostica |
| Los seis OPTIONAL no se planifican como trabajo | Pass | El plan no los nombra; coincide con el DC |
| Los roles que no trabajan no aparecen produciendo nada | Pass | Business Process Analyst y Capsule Designer llevan «no trabaja» en las seis iteraciones |
| Los criterios de salida de la iteración son verificables y declaran dueño distinto | Pass | E1 a E9, cada uno con su evidencia; y el documento dice que el veredicto LCO lo emite el ReviewCoordinator, no él |
| No contradice el Software Architecture Document | **Fail** | La tabla «Use Cases and Scenarios Addressed» asigna UC-004 y UC-010 a Construction It-1; el SAD las asigna a Elaboration It-2. Registrado como F3 contra el **SAD**, que es el artefacto sin autoridad sobre la planificación. El plan es el dueño y no reworka |

**[OBSERVACIÓN]** La justificación de seis iteraciones se apoya en el perfil de número de iteraciones y no en un reparto de gasto, y lo dice. Es la lectura correcta: repartir gasto sin una fase cerrada sería inventar cifras.

#### Test Evaluation Summary

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No declara verificado nada que nadie haya ejecutado | Pass | «Nada del producto»; ningún AC se declara cumplido |
| Una tasa de éxito sobre cero ejecuciones no se presenta como cero | Pass | «Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia». Y el registro de defectos vacío se declara como ausencia de pruebas, no como ausencia de defectos |
| Lo que afirma de la CI coincide con la CI | Pass | Contrastado: `main` está en success sobre 0a488e8. El documento cita además `ci-run-47084220062` en `baa8b3e…`, el run que el Integrator declaró como build del proyecto. Leído `.github/workflows/ci.yml`, la descripción del paso «Pruebas» es exacta: sale con `exit 0` mientras `tests/` no tenga ningún `.csproj` |
| La verificabilidad se evalúa requisito a requisito, sin inflar | Pass | 12 FR verificables, NFR-002 «parcialmente» con la mitad del parque atribuida a Infraestructura (CON-016), y BG-001 declarado no verificable por falta de línea base declarada |
| No fabrica umbrales ni cuentas de prueba | Pass | Sin cifra de cobertura, sin recuento de casos, sin porcentaje |
| El documento no se atribuye veredictos que no le tocan | Pass | Dice que no bloquea el hito y que el LCO no se alcanza en él |

**[OBSERVACIÓN]** AC-005 invalida como evidencia «un corte provocado deteniendo el proceso del servidor en lugar de la red». Es la precisión que separa una prueba real de AC-005 de una que solo parece una.

#### Change Request

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Una issue por CR, con transiciones de etiqueta y no issues nuevas | Pass | El diagrama de ciclo de vida y la nota «Aprobar, analizar el impacto, dictaminar y cerrar son transiciones de etiqueta sobre esa misma issue, nunca issues nuevas» |
| Severidad y prioridad como ejes independientes, con el CCM como único asignador de prioridad | Pass | Convenio de etiquetas y el ejemplo de la errata trivial con prioridad alta |
| El análisis de impacto tiene sus cuatro partes | Pass | Artefactos y elementos con identificador nombrado, coste en las dos monedas, calendario por iteración y nunca por fecha, y dictamen de arquitectura obligatorio cuando el cambio toca las materias que lo exigen |
| El estado declarado coincide con el tracker | Pass | «Ninguna issue registrada»; `scm_list_issues(state=all)` devuelve vacío |
| Las reglas de admisión están en el orden correcto y la excepción del stakeholder está recogida | Pass | Duplicado, ya corregido, sin traza, trabajo de otra fase, aprobado a mitad de iteración; y la issue «Stakeholder rework: …» nunca es duplicado |
| No cierra un CR por espera de pull request | Pass | Regla 2: la verificación es leer el artefacto y su sección |
| No adelanta trabajo de otra fase ni recorta alcance para caber | Pass | Regla 4 y la referencia a CON-009 |

**[OBSERVACIÓN]** El ledger no duplica estado del SCM y lo declara: lista lo abierto con su rol dueño y remite el estado vivo a la issue. Un ledger que copiara el estado dejaría de coincidir el día en que alguien cerrara una issue.

#### SCM — pull requests y disciplinas de fase

No hay nada que disponer. Se inspeccionó el estado real en lugar de darlo por supuesto.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Pull requests abiertas | Ninguna | `scm_list_pull_requests(open)` vacío |
| Ramas esperando pull request | Ninguna | `scm_list_branches_with_label("ready-for-review")` vacío |
| Trabajo de otra fase en el repositorio | Ninguno | Sin ramas de trabajo abiertas; `docs/BRANCHING_STRATEGY.md` §2.2 declara que Inception solo produce documentación y configuración, coherente con RUP Ch.4 |
| Código de producción en Inception | Ninguno | `src/` no recibe trabajo de esta fase; la CI compila el árbol y su paso de pruebas se salta por no haber proyecto de prueba, que es lo que el Test Evaluation Summary declara |
| La CI del proyecto está en pie y en verde | Pass | Run 47094234314, success, `main`, commit 0a488e8. Sin esto habría un Major por `exit-criterion-unmet` con independencia de la calidad de los artefactos |
| Issues abiertas que retengan el hito | Ninguna | Tracker vacío, abiertas y cerradas |
| Las estrategias de ramas y de despliegue cumplen lo que los artefactos les atribuyen | Pass | `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md` y `.github/workflows/ci.yml` existen y son coherentes con lo que el Development Case, el Iteration Plan y el SAD les atribuyen. La decisión del stakeholder sobre HTTPS con certificado de la corporación está incorporada en la estrategia de despliegue y en P5 |

#### Matriz de cumplimiento consolidada

```plantuml
@startuml
title Matriz de cumplimiento — criterio por artefacto (PASS / FAIL)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "Development Case" as DC {
  dc-baseline : PASS
  optional-trigger : PASS
  exit-criterion-unmet : PASS
}

class "Vision" as VIS {
  undeclared-scope : PASS
  unsourced-figure : PASS
  trace-gap : n/a — no declara etiquetas
}

class "Use-Case Model" as UCM {
  undeclared-scope : PASS
  use-case-shape : PASS
  trace-gap : PASS
  trace-copied : PASS
}

class "Supplementary Specification" as SUP {
  use-case-shape : PASS
  unsourced-figure : PASS
  consumed-defect : PASS
}

class "Software Architecture Document" as SAD {
  subsystem-partition : PASS
  trace-gap : FAIL
  consumed-defect : PASS
  contained-defect : FAIL
}

class "Risk List" as RL {
  unsourced-figure : PASS
  exit-criterion-unmet : PASS
  trace-gap : PASS
}

class "Iteration Plan" as IP {
  exit-criterion-unmet : PASS
  unsourced-figure : PASS
  consumed-defect : PASS
}

class "Test Evaluation Summary" as TES {
  unsourced-figure : PASS
  exit-criterion-unmet : PASS
  untested-delivery : n/a — nada entregado
}

class "Change Request" as CRQ {
  exit-criterion-unmet : PASS
  consumed-defect : PASS
}

note bottom of SAD
  Unico artefacto con FAIL: 1 Major
  (trace-gap) y 3 Minor (contained-defect).
end note

note bottom of DC
  Los seis disparadores de OPTIONAL auditados
  uno a uno contra su condicion: ninguno se
  declara disparado y ninguno se cumple.
end note
@enduml
```

#### Distribución de defectos

```plantuml
@startuml
title Distribucion de defectos — severidad por artefacto (LCO, Inception iteracion 1)

hide empty members
skinparam shadowing false
skinparam classBackgroundColor #FFFFFF

class "Software Architecture Document" as SAD <<artefacto revisado>>

class "Critical — 0" as CRIT {
  ninguna decision que solo
  el stakeholder pueda tomar
}

class "Major — 1" as MAJ {
  F1 trace-gap: NFR-002 sin
  elemento que lo realice
}

class "Minor — 3" as MIN {
  F2 contained-defect: COMP-303
  F3 contained-defect: UC-004 y
  UC-010 contra el Iteration Plan
  F4 contained-defect: auditoria
  por fichaje que nadie pide
}

class "Info — 0" as INFO {
  ninguna observacion
  registrada como hallazgo
}

class "Sin hallazgo — 8 artefactos" as CLEAN {
  Development Case
  Vision
  Use-Case Model
  Supplementary Specification
  Risk List
  Iteration Plan
  Test Evaluation Summary
  Change Request
}

SAD *-- MAJ
SAD *-- MIN
CRIT -[hidden]- MAJ
INFO -[hidden]- CLEAN

note bottom of CLEAN
  Silencio = aprobado desde esta lente.
  El artefacto se aprueba por defecto y
  no retiene el hito.
end note

note bottom of MAJ
  Retiene el LCO: otro rol consume la
  tabla de trazabilidad del SAD.
end note
@enduml
```

### Business Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / BusinessReviewer -->

#### Veredicto de aplicabilidad de Business Modeling

Ningún defecto. Esta lente no emite hallazgos: los siete criterios de aplicabilidad pasan y no existe artefacto de negocio que auditar.

**La comprobación, criterio por criterio.**

| # | Comprobación | Resultado | Evidencia |
|---|---|---|---|
| 1 | La clasificación §4 registrada dice `isBusinessProcessLed = false` | Pass | Registro del Process Engineer, 2026-12-03: `isBusinessProcessLed: false`, con los criterios disparados y la fecha. No contradice la prosa del Development Case |
| 2 | El alcance declarado no modela ni reingenieriza un proceso de negocio | Pass | Los tres procesos del alcance —fichaje, comunicación interna, directorio— son rutinas manuales sustituidas por funciones para una sola organización de 200 empleados. No hay ERP, ni BPM, ni `as-is`/`to-be`, ni fusión, ni workflow rediseñado en ninguna restricción de CON-001 a CON-023 |
| 3 | Los casos de uso están anclados a procesos que el stakeholder ya declaró | Pass | Diez casos de uso, cada uno con su FR declarado en la columna de origen y su fila `Refines` en la tabla de trazabilidad. Ninguno se descubre por modelado: ninguno existe sin un FR detrás |
| 4 | Cero secciones de negocio en los artefactos que las albergarían | Pass | Use-Case Model: actores clasificados como humanos primarios y sistemas externos, sin trabajadores ni entidades de negocio. Glossary no existe y su disparador no se cumple. Vision: la frontera nombra sistemas consumidos, no roles de la organización |
| 5 | Ninguna familia de elemento de negocio queda huérfana | Pass | El mapa de cobertura de abajo: actores → STK-001/STK-004 declarados; casos de uso de negocio → UC-001 a UC-010; trabajadores y entidades → desplazados un nivel de abstracción al Design Model de Elaboration; reglas → CON-012, CON-018, CON-021 y CON-022 |
| 6 | Las reglas de negocio declaradas conservan identificador, origen, anclaje y condición verificable | Pass | Las cuatro reglas, con sus cuatro propiedades (tabla siguiente) |
| 7 | La ausencia de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Pass | Los 12 requisitos declarados (FR-001 a FR-012) tienen caso de uso que los refina; los 3 NFR viven como restricciones incluidas desde cada caso de uso, no como procesos |

**Cobertura de la puerta de negocio, familia por familia.** Es la evidencia central de esta lente: qué aportaría la disciplina y dónde queda cubierto cada aporte cuando no se ejecuta.

```plantuml
@startuml
title Cobertura de la puerta de negocio — familias de Business Modeling frente a su destino downstream (Inception, iteracion 1)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0

class "Actores de negocio" as A1
class "Casos de uso de negocio (BUC)" as A2
class "Trabajadores de negocio" as A3
class "Entidades de negocio" as A4
class "Realizaciones de BUC" as A5
class "Reglas de negocio" as A6
class "Puente negocio a sistema" as A7

class "STK-001, STK-004\nactores del sistema" as D1
class "UC-001 a UC-010\nUse-Case Model" as D2
class "Design Model — Designer,\nElaboration" as D3
class "Design Model — clases de\nanalisis, Elaboration" as D4
class "No se produce: sin BUC\nque realizar" as D5
class "CON-012, CON-018,\nCON-021, CON-022\n+ NFR-003" as D6
class "FR-001 a FR-012 refinados\npor 10 UC" as D7

class "COBERTURA POR\nDECLARACION DEL\nSTAKEHOLDER" as S1
class "COBERTURA POR EL\nUSE-CASE MODEL" as S2
class "COBERTURA POR LA\nFASE SIGUIENTE" as S3
class "COBERTURA POR\nCON-NNN DECLARADA" as S4
class "NO HACE FALTA:\ndisciplina inactiva" as S5

A1 --> D1
A2 --> D2
A3 --> D3
A4 --> D4
A5 --> D5
A6 --> D6
A7 --> D7

D1 --> S1
D2 --> S2
D3 --> S3
D4 --> S3
D5 --> S5
D6 --> S4
D7 --> S2

note right of S5
  Ninguna fila queda vacia y
  ninguna se rellena por otro rol.
  Eso es lo que la inactividad
  tenia que demostrar.
end note

note bottom of S3
  Desplazamiento de un nivel de
  abstraccion, no una omision:
  trabajadores y entidades viven
  en el Design Model de Elaboration.
end note

note bottom of D6
  Cuatro reglas declaradas por el
  stakeholder, con identificador
  propio. No se renumeran.
end note
@enduml
```

**Auditoría de las cuatro reglas de negocio declaradas.** Este es el único contenido que la disciplina de Business Modeling habría aportado con forma propia y que sí existe en el proyecto, así que se audita con los cuatro criterios completos.

| Regla declarada | Identificador | Origen | Anclaje a caso de uso | Condición verificable | Resultado |
|---|---|---|---|---|---|
| El dato del empleado se lee de AD bajo demanda y nunca se copia a la base del portal | CON-012 | Declarada por el stakeholder | UC-003, UC-010, y la nota del actor Active Directory | Sí: la base del portal contiene solo «id de usuario de AD → categoría»; todo lo demás se proyecta en lectura | Pass |
| El portal arranca vacío; el Excel histórico no se importa | CON-018 | Declarada por el stakeholder | UC-004, UC-008 (ventana de datos disponible) | Sí: no existe proceso de importación ni dato anterior a la fecha de arranque | Pass |
| La marca de tiempo del fichaje es la hora en que el empleado pulsó el botón, enviada por el cliente | CON-021 | Declarada por el stakeholder | UC-001, paso 4 y rama A1 | Sí: la marca registrada es la sellada en el cliente, no la de recepción del servidor | Pass |
| La tolerancia a un corte de red es de un máximo de 5 minutos de reintento | CON-022 | Declarada por el stakeholder | UC-001, rama A1, con desenlace a UC-009 | Sí: pasado el techo, el portal deja de reintentar y remite a RRHH | Pass |

**Por qué las reglas llegan como `CON-NNN` y no como `BR-NNN`.** No es un defecto: el conjunto de restricciones declaradas incluye cuatro de categoría `BusinessRule` (CON-018, CON-021, CON-022 y la de idioma CON-023), y su identificador es el que el stakeholder asignó. Renumerarlas a la familia `BR-NNN` habría sido una re-identificación que ningún rol puede hacer. Lo que importaba —que cada una tenga origen, anclaje y condición comprobable— se cumple en las cuatro.

**Matriz de cumplimiento.**

```plantuml
@startuml
title Matriz de cumplimiento — lente de negocio sobre el baseline de Inception (PASS / N/A / FAIL)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "Development Case" as DC {
  dc-baseline : PASS
  business-modeling-declaration : PASS
  disciplina-sin-rol-sustituto : PASS
}

class "Vision" as VIS {
  frontera-con-sistemas-externos : PASS
  procesos-son-rutinas-no-reingenieria : PASS
  objetivos-medibles-o-declarados : PASS
}

class "Use-Case Model" as UCM {
  anclaje-a-FR-declarado : PASS
  cero-mecanismo-transversal-como-UC : PASS
  cero-seccion-de-negocio : PASS
  reglas-de-negocio-con-anclaje : PASS
}

class "Supplementary Specification" as SUP {
  reglas-de-negocio-con-anclaje : PASS
  restricciones-transversales-incluidas : PASS
}

class "Glossary" as GLO {
  disparador-vocabulario-especialista : n/a — no disparado
}

class "Casos de uso de negocio (BUC)" as BUC {
  modelo-de-negocio : n/a — disciplina inactiva
}

class "Trabajadores y entidades" as ENT {
  realizacion-de-BUC : n/a — disciplina inactiva
}

note bottom of DC
  Lo unico que esta lente anade sobre
  la revision tecnica: que la inactividad
  este fundada, no solo declarada.
end note

note bottom of BUC
  Ningun FAIL: la ausencia de modelo de
  negocio no deja familia huerfana.
end note
@enduml
```

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / ManagementReviewer -->

[PROGRESS] artifact=Risk List, defect (1/2), criterion=contained-defect.
[PROGRESS] artifact=Iteration Plan, defect (2/2), criterion=consumed-defect.

**Los cinco criterios de salida, con su veredicto y su evidencia, en un solo mapa.**

```plantuml
@startuml
title Cumplimiento de los criterios de salida LCO — criterio, veredicto y evidencia (Inception iteracion 1)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "LCO-1 · Alcance acordado" as C1 {
  estado : CONFIRMADO por el stakeholder
  evidencia_1 : 12 FR -> 10 UC, cobertura 96 por ciento
  evidencia_2 : Vision «Not in scope» reproduce las exclusiones
  evidencia_3 : FR-011 y FR-012 confirmados como declarados
}

class "LCO-2 · Proyecto viable" as C2 {
  estado : PASS — lado de gestion
  evidencia_1 : sustitutos eliminan la dependencia externa (CON-014)
  evidencia_2 : stack declarado y anclado (.NET 10, PG 18)
  evidencia_3 : 6 ADR en la arquitectura candidata
}

class "LCO-3 · Riesgos identificados y clasificados" as C3 {
  estado : PASS con 1 Minor
  evidencia_1 : 8 riesgos, aritmetica P x I verificada en los 8
  evidencia_2 : 4 Significant con concesion previa de STK-001
  defecto : MR-F1 — DC 9.10 citado, no existe
}

class "LCO-4 · Roadmap y revisiones" as C4 {
  estado : PASS con 1 Minor
  evidencia_1 : 6 iteraciones, 4 revisiones con criterios propios
  evidencia_2 : AC-001 a AC-005 cada uno con iteracion
  defecto : MR-F2 — R003 «mitigacion ejercida» inexistente
}

class "LCO-5 · Arquitectura candidata" as C5 {
  estado : RETENIDO por Major abierto de la lente Reviewer
  evidencia_1 : los 3 puntos que deciden el diseno estan nombrados
  evidencia_2 : NFR-002 sin arista en el grafo (verificado)
  defecto : SAD#F1 trace-gap — resolution nula
}

class "Sancion del stakeholder" as SAN {
  alcance y objetivos : CONFIRMADO
  FR-011 y FR-012 : CONFIRMADO
  sancion de avance : REFUSED
  orden de rework : corregir los Major; los Minor tambien si se puede
}

C1 --> SAN : habilita
C2 --> SAN
C3 --> SAN
C4 --> SAN
C5 --> SAN : retiene

note bottom of SAN
  La sancion es afirmativa y no se presume.
  Refused no es una negociacion pendiente:
  es el veredicto del hito.
end note

note bottom of C5
  Un criterio retenido por un Major abierto
  impide la sancion aunque los otros cuatro pasen.
end note
@enduml
```

#### Risk List

Revisión contra la escala de magnitud: que la banda salga del producto probabilidad × impacto y no se elija. Recalculé los ocho riesgos uno a uno en lugar de leer la columna «Magnitud».

```plantuml
@startuml
title Verificacion de magnitud del Risk List — P x I recalculado contra la banda declarada (Inception iteracion 1)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "R001 · huecos de atributos en AD" as R1 {
  P : 3 · I : 3
  exposicion : 9
  banda_declarada : Significant
  banda_verificada : Significant (9-12)
  veredicto : OK
  aceptacion : STK-001, concesion previa
}

class "R002 · adopcion del fichaje" as R2 {
  P : 3 · I : 2
  exposicion : 6
  banda_declarada : Moderate
  banda_verificada : Moderate (5-8)
  veredicto : OK
  aceptacion : STK-001, concesion previa
}

class "R003 · cola del gate humano" as R3 {
  P : 3 · I : 4
  exposicion : 12
  banda_declarada : Significant
  banda_verificada : Significant (9-12)
  veredicto : OK
  aceptacion : STK-001, nombrada en el registro
}

class "R004 · divergencia sustituto-real" as R4 {
  P : 3 · I : 4
  exposicion : 12
  banda_declarada : Significant
  banda_verificada : Significant (9-12)
  veredicto : OK
  aceptacion : STK-001, concesion previa
}

class "R005 · hora sellada por el cliente" as R5 {
  P : 3 · I : 3
  exposicion : 9
  banda_declarada : Significant
  banda_verificada : Significant (9-12)
  veredicto : OK
  aceptacion : STK-001, concesion previa
}

class "R006 · molde unico de auditoria" as R6 {
  P : 2 · I : 4
  exposicion : 8
  banda_declarada : Moderate
  banda_verificada : Moderate (5-8)
  veredicto : OK
  estrategia : Evitar, con etapa nombrada
}

class "R007 · hora ambigua de octubre" as R7 {
  P : 2 · I : 3
  exposicion : 6
  banda_declarada : Moderate
  banda_verificada : Moderate (5-8)
  veredicto : OK
  estrategia : Evitar, con etapa nombrada
}

class "R008 · controles del diseno sin FR" as R8 {
  P : 3 · I : 2
  exposicion : 6
  banda_declarada : Moderate
  banda_verificada : Moderate (5-8)
  veredicto : OK
  estrategia : Evitar, con etapa nombrada
}

class "RESULTADO DE LA VERIFICACION" as RES {
  riesgos_declarados : 8
  aritmetica_correcta : 8 de 8
  magnitud_elegida_a_mano : ninguna
  significant_con_aceptacion : 4 de 4
  riesgos_de_keycloak_o_ad : ninguno (CON-016)
  defecto_de_cita : MR-F1 — la escala se atribuye a un DC 9.10 inexistente
}

R1 --> RES
R2 --> RES
R3 --> RES
R4 --> RES
R5 --> RES
R6 --> RES
R7 --> RES
R8 --> RES

note bottom of RES
  La escala aplicada ES la de la linea base IARI.
  El defecto es la cita, no la banda: ninguna
  magnitud queda mal clasificada por el.
end note
@enduml
```

| Comprobación | Resultado | Evidencia |
|---|---|---|
| La banda es la del producto y no una elección | Pass | Ocho de ocho coinciden con la exposición recalculada |
| R001 y R002 conservan identificador y magnitud declarados | Pass | 3×3=9 Significant y 3×2=6 Moderate, tal como llegaron |
| La aceptación de los Significant consta del stakeholder y no del equipo | Pass | Concesión literal de STK-001 reproducida, con su condición de que el tratamiento no recorte ni aplace alcance |
| Ningún riesgo de disponibilidad, configuración o propiedad de Keycloak y AD | Pass | «Riesgos no levantados, y por qué»; y la razón por la que R003 no contradice CON-016 —habla del reloj de cola de un gate humano, no de disponibilidad— es correcta |
| Ningún riesgo de dotación de personas | Pass | Los ejecutantes son agentes; el actor que ese riesgo necesitaría no existe, y se declara en lugar de inventarse un riesgo de moral de equipo |
| Toda evitación nombra la etapa que retira la causa | Pass | R006 y R007 nombran la etapa Designer — Design Model de Elaboration y qué se fija allí |
| El gate humano se acota aquí y no en el plan | Pass | R003: techo de 14 días de cola, sin estimación y sin fecha proyectada, medición real reportada aparte, remedio «otra iteración» |
| La escala tiene fuente localizable | **Fail** | «Risk Classification» la atribuye al «Development Case §9.10», sección inexistente. **MR-F1 (Minor)** |

**MR-F1 — la escala se atribuye a una sección que no existe.** El Development Case tiene siete secciones y ninguna es un §9.10. La consecuencia no es cosmética: las tablas de probabilidad, impacto y banda se presentan como «la escala del Development Case» y no están en él, de modo que la fuente de la clasificación no es localizable, y esas bandas coinciden con la escala de la línea base IARI sin que el documento lo diga. Ninguna magnitud queda mal clasificada por este defecto — es un defecto de cita, no de clasificación — y por eso es Minor y no retiene nada.

#### Iteration Plan

Revisión contra el proceso que el motor ejecuta: que ninguna etapa planificada sea trabajo que el proceso no corre en la fase, que ningún ítem lleve tamaño y que el plan no prometa un estado que otro artefacto no sostenga.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna etapa ni rol planificado es trabajo que el proceso no ejecuta en Inception | Pass | Los diez ítems coinciden con las etapas del proceso, y el perfil de agentes por iteración no adelanta trabajo de otra fase |
| La puerta humana no se planifica como trabajo del equipo | Pass | CON-015 figura declarada como gate de otro dueño y no aparece ni en el plan fino ni en el perfil de agentes |
| El plan nombra un artefacto solo donde su fase lo produce | Pass | Release Notes e Iteration Assessment no aparecen en Inception |
| Ningún ítem de trabajo lleva tamaño en una unidad que este sistema no mide | Pass | Se declara en prosa y en los tres diagramas: el eje es el orden, no la duración; el «1 day» se explicita como unidad de trazado del motor |
| Ninguna fecha proyectada | Pass | Ninguna. La cola humana se mide, no se pronostica |
| Los seis OPTIONAL no se planifican como trabajo | Pass | El plan no los nombra, y coincide con el Development Case |
| Los roles sin trabajo no aparecen produciendo nada | Pass | Business Process Analyst y Capsule Designer llevan «no trabaja» en las seis iteraciones |
| Los criterios de salida de la iteración son verificables y declaran un dueño distinto | Pass | E1 a E9, cada uno con su evidencia; el documento dice que el veredicto lo emite el ReviewCoordinator |
| El estado de riesgo que el plan promete coincide con el que el Risk List sostiene | **Fail** | Afirma que los cuatro Significant «tienen su mitigación ejercida» en Elaboration It-1 y que confronta «R001, R004 y R005 por ejercitación», mientras el Risk List declara para R003 «Mitigación: ninguna que acorte la cola». **MR-F2 (Major)** |

**MR-F2 — el plan promete un estado de riesgo que el registro no respalda.** Es el hallazgo de esta lente que sí retiene, y por la razón que importa: otro rol lo consume. El stakeholder lee el plan para decidir si Elaboration It-1 está bien elegida, y el plan le dice que cuatro riesgos Significant se mitigan allí. Para R003 el propio registro dice lo contrario —no hay mitigación posible del lado del equipo, solo acotación de cola y contingencia—; para R004 y R005 lo que hay es un escenario de prueba que detecta la desviación sin retirar su causa, y la causa de R005 es una regla de negocio declarada que el equipo no puede cambiar. La distinción entre «ejercido» y «retirado» es la que falta, y su ausencia convierte una selección de casos de uso correcta en una promesa de retirada que nadie ha hecho. La selección de UC-001, UC-003 y UC-009 no se toca: sigue siendo la correcta por significación arquitectónica.

#### Vision

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna cifra cuantitativa sin fuente o sin marca de supuesto | Pass | BG-001 se declara no verificable porque el stakeholder declara el objetivo y declara a la vez que no hay línea base; inventarla habría sido el defecto |
| El problema y la posición del producto no añaden alcance | Pass | Cada elemento citado trae su identificador; los tres procesos son los tres declarados |
| Las exclusiones se respetan y no se tratan como huecos | Pass | «Not in scope» reproduce las exclusiones y añade las dos operativas (CON-017, CON-020) |
| La pregunta abierta del ciclo se deja fuera sin convertirla en requisito | Pass | «Fuera de este ciclo, por decisión del stakeholder»: no se decide, no condiciona ningún caso de uso |
| La frontera sitúa los sistemas externos con su topología correcta | Pass | Keycloak interno a la red (CON-005); AD como sistema de registro de solo lectura (CON-006, CON-013) |

Sin hallazgos desde esta lente.

#### Use-Case Model

Cobertura de casos de uso, que es la medida con la que esta lente juzga el valor entregado por una iteración.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Cobertura: los 12 FR declarados se refinan en casos de uso | Pass | Diez UC, cada uno con su columna «Origen»; la matriz de trazabilidad confirma las aristas `Refines` desde FR-001 a FR-012 |
| Los casos de uso arquitectónicamente significativos están resueltos | Pass | UC-001, UC-003 y UC-009 especificados con flujo principal, flujos alternativos con condición y curso, precondición y postcondición |
| Ningún mecanismo transversal modelado como caso de uso | Pass | Autenticación y permisos son restricciones de la Supplementary Specification; FR-011 y FR-012 se declaran comportamiento incluido en UC-001, UC-002 y UC-003 |
| Varios actores sobre el mismo proceso declarado = un caso de uso con varios escenarios | Pass | UC-004, que era el caso que se jugaba esto, está resuelto como un caso con dos escenarios y lo razona |
| Lo que la fase no especifica se declara diferido, no se finge | Pass | «Casos de uso detallados en Elaboración» nombra los seis con su razón |
| FR-011 y FR-012, que llegaron `[DERIVED]`, quedan tratados como requisitos confirmados | Pass | Confirmados por el stakeholder en esta revisión; el modelo ya los usaba como origen declarado sin marcarlos como pendientes |

Sin hallazgos desde esta lente.

#### Supplementary Specification

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Cada NFR se desarrolla sin inventar umbrales no declarados | Pass | NFR-001 da 3 s y 1 s tal como se declararon; NFR-002 se niega a fijar objetivo de recuperación o nivel de redundancia |
| Las ausencias se declaran como ausencias | Pass | SS-P-04 declara que la exportación no tiene umbral y por qué no hereda los 3 s de la carga de página |
| Los dos niveles de permiso, y solo dos, sin que la categoría del trabajador sea un permiso | Pass | SS-F-02 y SS-F-03, con la regla explícita de que ninguna regla lee la categoría |

Sin hallazgos desde esta lente.

#### Software Architecture Document

Esta lente no emite hallazgos sobre este artefacto: los suyos son de la lente Reviewer y su cierre corresponde a esa lente. Lo que esta lente hace es **verificarlo como evidencia del criterio LCO-5**, porque un requisito declarado sin elemento que lo realice es una condición de salida de la fase y no solo una cuestión técnica.

| Verificación de evidencia | Resultado | Cómo se comprobó |
|---|---|---|
| Los tres puntos que deciden el diseño están nombrados | Pass | ADR-003 (dónde se sella la marca), ADR-002 (proyección de AD sin copia), ADR-004 (dos formas de auditoría) |
| Todo NFR declarado tiene algo que lo realice en la tabla de traza | **Fail** | `model_get_downstream(NFR-002)` devuelve vacío; NFR-001 → COMP-004 y NFR-003 → COMP-006 sí trazan. Es la comprobación que retiene LCO-5 |
| La vista de despliegue respeta la topología declarada | Pass | Keycloak y AD dentro del parque interno, con la nota de que situarlo en la nube contradiría CON-005 |
| Ningún componente de sincronización, caché de cliente, reconciliación o integración con nóminas | Pass | «Un mecanismo deliberadamente ausente: la sincronización», más la nota del diagrama de componentes |
| La arquitectura no contradice la planificación | **Fail** | La columna «Iteración propuesta» asigna UC-004 y UC-010 a Elaboration It-2 y el Iteration Plan las asigna a Construction It-1. Propiedad del Reviewer como `SAD#F3`; se anota aquí porque es la otra mitad de la misma clase de defecto que MR-F2 — dos artefactos del mismo baseline afirmando cosas distintas sobre el mismo elemento |

`SAD#F1` sigue con `resolution` nula en el registro. Su remedio es de lectura del propio documento —la sección «Quality» ya dice qué mitad de NFR-002 es del portal— y no exige ninguna decisión del stakeholder, por lo que no es Critical. Pero mientras esté abierto, el criterio LCO-5 no se cumple y no procede pedir la sanción.

#### Test Evaluation Summary

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No declara verificado nada que nadie haya ejecutado | Pass | «Nada del producto»; ningún AC se declara cumplido |
| Una tasa de éxito sobre cero ejecuciones no se presenta como cero | Pass | «Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia» |
| El registro de defectos vacío no se presenta como ausencia de defectos | Pass | «Mide la ausencia de pruebas, no la ausencia de defectos, y este documento no lo presenta como buena noticia» |
| No fabrica umbrales ni cuentas de prueba | Pass | Sin cifra de cobertura, sin recuento de casos, sin porcentaje |
| No se atribuye veredictos que no le tocan | Pass | Declara que no bloquea el hito y que el LCO no se alcanza en él |

Sin hallazgos desde esta lente.

#### Development Case

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Declara solo deltas y no reproduce el roster ni el catálogo CORE | Pass | «Tailoring Overview»: reasignar, suprimir o fusionar sería redefinición y este documento no lo hace |
| No reasigna la propiedad de ningún CORE | Pass | «Roles and Ownership» remite a la línea base |
| Ningún artefacto fuera del universo CORE + OPTIONAL | Pass | Nombra los 16 CORE; los documentos de repositorio se referencian por ruta y propietario |
| Ningún OPTIONAL declarado disparado, y cada uno evaluado contra su condición | Pass | Los seis evaluados; los que dependen de fase declaran además que el hecho no se da, y se reevalúan al abrir Elaboration |
| La política de medición no fija un tope de gasto y no usa unidades de equipo humano | Pass | CON-009 citado; dos relojes separados y nunca sumados; sin velocidad por iteración |
| Las referencias a documentos de repositorio no registran su estado | Pass | Formato de ruta y propietario, coherente con el anti-patrón que esta lente persigue |

Sin hallazgos desde esta lente. La referencia que el Risk List le atribuye —un §9.10— no existe en este documento, y el defecto se registra contra el Risk List, que es quien la hace.

#### Change Request

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Una issue por CR, con transiciones de etiqueta y no issues nuevas | Pass | El diagrama de ciclo de vida y su nota |
| Severidad y prioridad como ejes independientes, con el CCM como único asignador de prioridad | Pass | Convenio de etiquetas y el ejemplo de la errata trivial con prioridad alta |
| El análisis de impacto tiene sus cuatro partes | Pass | Artefactos y elementos con identificador, coste en las dos monedas, calendario por iteración, dictamen de arquitectura obligatorio |
| El ledger no duplica el estado vivo del SCM | Pass | «Ninguna issue registrada», y declara que el estado vivo lo lleva la issue |
| No cierra un CR por espera de pull request | Pass | Regla 2: la verificación es leer el artefacto y su sección |

Sin hallazgos desde esta lente.

#### Distribución de los defectos del hito

```plantuml
@startuml
title Distribucion de defectos del hito LCO — severidad, lente y artefacto (Inception iteracion 1)

hide empty members
skinparam shadowing false
skinparam classBackgroundColor #FFFFFF
skinparam classFontStyle bold

class "CRITICAL — 0" as CRIT {
  ninguna decision reservada al stakeholder
  que quede sin preguntar
}

class "MAJOR — 1" as MAJ {
  SAD#F1 · trace-gap · lente Reviewer
  NFR-002 sin elemento que lo realice
  retiene LCO-5 y por tanto el hito
}

class "MINOR — 6" as MIN {
  SAD#F2 contained-defect · COMP-303 inventado
  SAD#F3 contained-defect · iteracion contradictoria
  SAD#F4 contained-defect · auditoria no pedida
  MR-F1 contained-defect · DC 9.10 inexistente
  MR-F2 consumed-defect · R003 mitigacion inexistente
}

class "INFO — 0" as INFO {
  ninguna observacion registrada como hallazgo
}

class "SIN HALLAZGO — 4 artefactos" as CLEAN {
  Vision
  Use-Case Model
  Supplementary Specification
  Change Request
}

class "CON OBSERVACION — 3 artefactos" as OBS {
  Development Case — 8 comprobaciones PASS
  Iteration Plan — 9 PASS, 1 Fail (MR-F2)
  Test Evaluation Summary — 6 PASS
}

CRIT -[hidden]- MAJ
MAJ -[hidden]- MIN
MIN -[hidden]- INFO
CLEAN -[hidden]- OBS

note bottom of MAJ
  La orden del stakeholder cubre este
  hallazgo: corregir los Major para
  poder avanzar de fase.
end note

note bottom of MIN
  Los cinco primeros son correcciones de
  lectura del propio documento. MR-F2 es
  el unico que hace que un rol construya
  sobre una mitigacion que no existe.
end note

note bottom of OBS
  Un artefacto sin hallazgo no es un
  artefacto elogiado: es uno que paso
  el checklist de su disciplina.
end note
@enduml
```

**Sobre la severidad de MR-F2.** El registro lo fijó en Major al pasarle el criterio `consumed-defect`, y es coherente: otro rol —el Stakeholder al leer el plan, y el Project Manager al escribir Elaboration It-1— construye sobre una mitigación que el Risk List declara inexistente. La orden del stakeholder de corregir los Major alcanza por tanto a dos artefactos y no a uno: este y el `SAD#F1` de la lente Reviewer.

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Ledger consolidado del hito.** Seis hallazgos abiertos, copiados de `read_artifact_findings` sin reclasificar severidad ni reasignar dueño. El ledger es la fuente de verdad del estado: la columna «Estado» de esta lente no lo sustituye.

| # | Clave | Severidad | Criterio | Artefacto | Lente emisora | Dueño del rework |
|---|---|---|---|---|---|---|
| 1 | `SAD#F1` | Major | `trace-gap` | Software Architecture Document | Reviewer | Software Architect |
| 2 | `Iteration Plan#F1` | Major | `consumed-defect` | Iteration Plan | Management Reviewer | Project Manager |
| 3 | `SAD#F2` | Minor | `contained-defect` | Software Architecture Document | Reviewer | Software Architect |
| 4 | `SAD#F3` | Minor | `contained-defect` | Software Architecture Document | Reviewer | Software Architect |
| 5 | `SAD#F4` | Minor | `contained-defect` | Software Architecture Document | Reviewer | Software Architect |
| 6 | `Risk List#F1` | Minor | `contained-defect` | Risk List | Management Reviewer | Project Manager |

**Ninguno es Critical.** Ninguno de los seis exige una decisión que solo el stakeholder pueda tomar: no tocan alcance declarado, ni presupuesto, ni seguridad, ni frontera de integración, ni residencia de datos. Cinco son lectura del propio documento y el sexto —`Iteration Plan#F1`— alinea una descripción con lo que el Risk List ya declara. Por eso el veredicto no escala al stakeholder por duda consecuente.

**Priorización de la acción.** El orden no es por severidad sino por lo que desbloquea la puerta: los dos Major retienen el hito, y de ellos uno —`Iteration Plan#F1`— es el que consume un rol. Los cuatro Minor se corrigen en el mismo paso porque el stakeholder lo ordenó y porque de lo contrario viajan a Elaboration, donde habría que cerrarlos igualmente.

```plantuml
@startuml
title Ciclo de vida de los hallazgos del hito LCO y su estado en esta iteracion

hide empty description
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

state "Registrado\nrecord_artifact_finding" as REC
state "Abierto — rework en curso" as OPEN
state "Corregido por el dueno del artefacto" as FIXED
state "Verificado por la lente emisora" as VERIF
state "Cerrado\nresolve_artifact_finding" as CLOSED

[*] --> REC : la lente evalua el artefacto
REC --> OPEN : severidad y dueño asignados
OPEN --> FIXED : el dueño del artefacto corrige
FIXED --> VERIF : la lente relee el artefacto
VERIF --> CLOSED : la correccion es adecuada
VERIF --> OPEN : la correccion no cierra el defecto\nse re-registra bajo la misma findingKey

state "ABIERTO — 6 hallazgos de este hito" as NOW {
  state "SAD#F1 Major trace-gap" as S1
  state "Iteration Plan#F1 Major consumed-defect" as S2
  state "SAD#F2 Minor contained-defect" as S3
  state "SAD#F3 Minor contained-defect" as S4
  state "SAD#F4 Minor contained-defect" as S5
  state "Risk List#F1 Minor contained-defect" as S6
}

NOW --> OPEN : 2 Major + 4 Minor\nsin resolution registrada

note bottom of NOW
  Los seis tienen dueño nombrado y remedio escrito.
  Ninguno es Critical: ninguno exige una decision
  que solo el stakeholder pueda tomar.
end note

note right of CLOSED
  Cierra solo la lente que lo emitio.
  Un cierre escrito en prosa no cierra nada:
  el estado vive en el ledger, no en el texto.
end note
@enduml
```

**Dos dependencias que el orden de rework debe respetar.**

La primera: `SAD#F2`, `SAD#F3` y `SAD#F4` son tres defectos del mismo documento y del mismo dueño, así que se corrigen en un solo turno del Software Architect junto con `SAD#F1`. Separarlos no aporta nada y multiplica el coste de relectura del artefacto.

La segunda: `SAD#F3` y `Iteration Plan#F1` son la misma clase de defecto sobre dos artefactos — dos documentos del baseline afirmando cosas distintas sobre el mismo elemento. Se corrigen por sus dos dueños en paralelo, pero se verifican juntos: si solo se corrige uno, el baseline sigue en desacuerdo consigo mismo.

**Densidad de defectos por artefacto.** Es la métrica que esta revisión puede reportar con datos propios. No hay revisión anterior en el proyecto, así que no se calcula tendencia alguna: una segunda revisión no ha ocurrido todavía.

```plantuml
@startuml
title Metricas de esta revision — cobertura y densidad de defectos (LCO, Inception iteracion 1)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam packageStyle rectangle

package "Cobertura de la revision" {
  class "Artefactos planificados\n10" as P
  class "Artefactos revisados\n10" as R
  class "Cobertura\n100 %" as COV
}

package "Hallazgos por severidad" {
  class "Critical\n0" as CR
  class "Major\n2" as MA
  class "Minor\n4" as MI
  class "Info\n0" as IN
}

package "Densidad por artefacto" {
  class "Software Architecture Document\n4 hallazgos (1 Major, 3 Minor)" as D1
  class "Iteration Plan\n1 hallazgo (1 Major)" as D2
  class "Risk List\n1 hallazgo (1 Minor)" as D3
  class "7 artefactos\n0 hallazgos" as D4
}

P --> COV
R --> COV
CR -[hidden]- MA
MA -[hidden]- MI
MI -[hidden]- IN

note right of COV
  Numerador y denominador de esta
  revision unicamente. No hay revision
  anterior: no se calcula tendencia.
end note

note bottom of D4
  Development Case, Vision, Use-Case Model,
  Supplementary Specification, Test Evaluation
  Summary, Change Request y este Review Record.
end note
@enduml
```

**Lectura de las métricas, que es lo único que las convierte en información.** La cobertura es del 100 % sobre los artefactos persistidos y no es un logro: es la condición de entrada, y el hito no puede decidirse sobre un subconjunto. La concentración de cuatro de los seis hallazgos en un solo artefacto —el Software Architecture Document— dice que el defecto no es sistemático en el baseline sino local a un documento, y que tres de los cuatro son de la misma naturaleza: identificadores y afirmaciones que se separaron de su dueño real. No se reporta eficiencia de eliminación de defectos ni esfuerzo de rework: la primera requiere defectos hallados en prueba frente a defectos hallados en revisión, y en Inception no se ejecuta prueba de producto; el segundo requiere horas medidas, unidad que este sistema no produce. Reportarlos con una cifra habría sido inventarlos.

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I1 -->

**Prior findings of this lens.** Ninguno: esta es la primera revisión de esta lente sobre el proyecto. `read_artifact_findings` devolvió lista vacía en los nueve artefactos, así que no hubo cierre que materializar en esta iteración.

**Qué exige cada hallazgo, quién lo cierra y cuándo.**

| Clave | Criterio | Severidad | Dueño del rework | Qué se necesita para cerrarlo | Cuándo |
|---|---|---|---|---|---|
| F1 | `trace-gap` | Major | Software Architect | Que la tabla «Traceability» del SAD registre qué elemento realiza la mitad del portal de NFR-002, o declare con fila y nota que la ventana 7:00–19:00 es del parque (CON-016) y no de un componente. El texto debe coincidir con la sección «Quality», que hoy remite a SS-R-01 y SS-R-08 sin nombrar componente | Antes de que cualquier rol consuma la tabla de trazabilidad — es decir, antes de Elaboration It-1, en la revisión de la iteración siguiente |
| F2 | `contained-defect` | Minor | Software Architect | Sustituir «COMP-303» por «COMP-003» en la sección de UC-003, y barrer el documento por el mismo patrón de tres dígitos | En su siguiente turno, después de F1 |
| F3 | `contained-defect` | Minor | Software Architect | Quitar la columna «Iteración propuesta» de «Use-Case View» —o alinearla con el Iteration Plan— conservando el orden por significación arquitectónica, que sí es aportación de la arquitectura | En su siguiente turno, después de F1 |
| F4 | `contained-defect` | Minor | Software Architect | Quitar la escritura de auditoría por fichaje normal del diagrama de secuencia de UC-001, o justificarla como decisión declarada con su efecto sobre SS-P-02 | En su siguiente turno, después de F1 |

**Lo que esta lente NO pide, y conviene decirlo para que no se convierta en trabajo.** No pide añadir la Iteration Assessment —su dueño la escribe después de esta revisión—, ni producir artefactos OPTIONAL, ni levantar riesgos nuevos, ni recortar alcance para que el hito cierre. Ninguna corrección de las cuatro anteriores toca una sola línea de alcance declarado.

**Acciones de seguimiento de esta lente.** Una: releer, en la próxima iteración de este Reviewer, la tabla «Traceability» del SAD contra el grafo para cerrar F1 con la evidencia del elemento registrado —no con la promesa de registrarlo— y verificar F2, F3 y F4 en el contenido del documento. El cierre se materializa con `resolve_artifact_finding`; una corrección que solo se anuncia en prosa no cierra nada.

**Hallazgos de otras lentes.** No se tocan. Esta lente escribe y cierra solo los suyos, y el estado de los demás se lee de `read_artifact_findings` sobre cada artefacto.

### Business Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / BusinessReviewer -->

**Hallazgos previos de esta lente.** Ninguno. Primera revisión de la lente de negocio sobre el proyecto: `read_artifact_findings` devolvió lista vacía en Development Case, Vision, Use-Case Model y Supplementary Specification. Cero cierres que materializar con `resolve_artifact_finding` en esta iteración.

**Nada que se pida a otro rol, y por qué.** Esta lente no emite hallazgos y no pide rework. Los cuatro hallazgos abiertos del Reviewer técnico sobre el Software Architecture Document pertenecen a su lente: los cierra su dueño o los re-registra su dueño. Duplicar aquí uno de esos cuatro añadiría una segunda fila al mismo defecto en el panel del stakeholder sin añadir información. Del mismo modo, esta lente no pide producir un Glossary, ni un Business Use Case, ni una realización de negocio: las tres serían peticiones de trabajo que el Development Case no sanciona y que el alcance declarado no justifica.

**Estado del cierre y del rework.**

```plantuml
@startuml
title Cierre y rework — estado de la lente de negocio en Inception iteracion 1

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0

class "Hallazgos previos de ESTA lente" as PRIOR <<4 artefactos consultados>>
class "Cierres materializados\nresolve_artifact_finding" as CLOSE <<0>>
class "Hallazgos nuevos registrados\nrecord_artifact_finding" as NEWF <<0>>
class "Rework pedido a otro rol" as REWORK <<0>>
class "Seguimiento de la lente\nproxima iteracion" as FOLLOW <<1>>

class "Development Case" as A1
class "Vision" as A2
class "Use-Case Model" as A3
class "Supplementary Specification" as A4

class "Releer la clasificacion §4 y las\ncuatro fuentes si el DC, un CR o\nel alcance declarado pudieran cambiarlas" as F1

A1 --> PRIOR
A2 --> PRIOR
A3 --> PRIOR
A4 --> PRIOR

PRIOR --> CLOSE
PRIOR --> NEWF
NEWF --> REWORK
FOLLOW --> F1

note right of PRIOR
  Primera revision de esta lente:
  lista vacia en los cuatro
  artefactos consultados.
end note

note bottom of REWORK
  Ninguna correccion se pide a otro rol.
  Los cuatro hallazgos del Reviewer
  tecnico no se duplican ni se cierran
  desde aqui.
end note

note bottom of F1
  Condicion de reapertura declarada:
  si business-process-led pasa a true,
  la disciplina vuelve a trabajar y
  esta lente audita sus artefactos.
end note
@enduml
```

**La única acción de seguimiento de esta lente.** Releer la clasificación §4 registrada y las cuatro fuentes en la revisión de la iteración siguiente, y reabrir el veredicto si cambia alguno de los tres hechos que lo sostienen: la clasificación, el alcance declarado (un proceso de negocio que entre por Change Request) o la existencia de una sección de negocio en el Use-Case Model o en un Glossary que llegue a dispararse.

**La condición que reabriría la disciplina, escrita para que nadie tenga que deducirla.** Si `business-process-led` pasara a `true`, el Business Process Analyst vuelve a trabajar y esta lente audita sus artefactos con los criterios completos de la disciplina: actores de negocio externos a la organización, casos de uso de negocio completos extremo a extremo, realizaciones con trabajadores y entidades, y el puente de derivación a casos de uso de sistema. Hoy ninguno de esos criterios tiene objeto sobre el que aplicarse, y esa es exactamente la afirmación que esta lente sostiene.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / ManagementReviewer -->

**Hallazgos previos de esta lente.** Ninguno. Primera revisión de esta lente sobre el proyecto: `read_artifact_findings` devolvió lista vacía en Vision, Iteration Plan y Risk List. Cero cierres que materializar con `resolve_artifact_finding` en esta iteración.

#### La consulta al stakeholder, y lo que respondió

Esta lente es la única que pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Su respuesta es el registro; no se le pide firma a ninguna otra persona ni se anota como documentación ausente.

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| ¿Confirmas el alcance y los objetivos declarados del proyecto, con las exclusiones tal como se declararon? | **Sí** | **Stakeholder confirmation: CONFIRMED** — el alcance de LCO-1 queda acordado por quien lo declara |
| FR-011 y FR-012 llegaron `[DERIVED]`: ¿confirmas que ambos son requisitos tuyos y forman parte del alcance? | **Sí** | Los dos requisitos quedan confirmados como declarados. Retiran su marca de derivación y dejan de estar pendientes de confirmación en cualquier hito |
| Sabiendo que el veredicto es Go condicional con 1 Major abierto, ¿sancionas avanzar más allá del LCO hacia Elaboration? | **No** | **Stakeholder sanction: REFUSED** — no hay sanción de avance. El LCO no se alcanza en esta iteración |
| ¿Algo que el equipo deba saber? | «corregid los major findings para poder avanzar fase. Los menores si se pueden corregir mejor también porque sino en elaboración se debe cerrar» | Orden de rework: corregir los Major para poder avanzar de fase, y los Minor en lo posible porque de lo contrario habrá que cerrarlos en Elaboration |

**Lo que la respuesta negativa significa, y lo que no significa.** Significa que el hito no se cierra: la sanción es afirmativa, no se presume por silencio ni por haber cumplido cuatro de cinco criterios. No significa que el proceso haya fallado ni que falte un trámite — significa que la puerta funciona. Los tres artefactos de gestión de esta lente no tienen ningún defecto que exija una decisión del stakeholder y no queda ninguna duda consecuente que escalar: lo que falta es corregir dos defectos de lectura de los propios documentos y volver a preguntar.

**Estado del hito y la única transición disponible.**

```plantuml
@startuml
title Estado del hito LCO y la unica transicion disponible (Inception iteracion 1)

hide empty description
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

[*] --> Evaluando : los 9 artefactos y la evidencia\ndel SCM estan inspeccionados

state "Evaluando criterios de salida" as Evaluando
Evaluando : LCO-1 y LCO-2 PASS · LCO-3 y LCO-4 PASS con Minor\nLCO-5 retenido por SAD#F1

state "Consultando al stakeholder" as Consultando
Consultando : alcance CONFIRMADO\nFR-011 y FR-012 CONFIRMADOS\nsancion de avance REFUSED

state "LCO NO ALCANZADO" as NoAlcanzado
NoAlcanzado : sancion no concedida\nel hito no cierra en esta iteracion

state "Major corregido y verificado" as Corregido
Corregido : el dueño del artefacto escribe\nel elemento que realiza NFR-002\nla lente que lo emitio lo verifica

state "Re-someter la sancion" as ReSometer
ReSometer : se vuelve a preguntar al stakeholder\nsobre la evidencia corregida

state "LCO ALCANZADO" as Alcanzado
Alcanzado : sancion concedida

Evaluando --> Consultando : la evaluacion esta completa
Consultando --> NoAlcanzado : el stakeholder responde No
Consultando --> Alcanzado : el stakeholder responde Si
NoAlcanzado --> Corregido : el equipo ejecuta la orden\nde rework del stakeholder
Corregido --> ReSometer
ReSometer --> Alcanzado : sancion concedida
ReSometer --> NoAlcanzado : sancion no concedida

note right of NoAlcanzado
  Estado real de esta iteracion.
  No es un fallo del proceso: es el
  proceso funcionando como puerta.
end note

note bottom of Corregido
  El cierre del hallazgo lo materializa la
  lente que lo emitio. Un cambio anunciado
  en prosa no cierra nada.
end note
@enduml
```

**Las acciones, con dueño y con la condición que cierra cada una.**

| Clave | Criterio | Severidad | Artefacto | Dueño del rework | Qué cierra la acción |
|---|---|---|---|---|---|
| SAD#F1 | `trace-gap` | Major | Software Architecture Document | Software Architect | Que la tabla «Traceability» registre qué elemento realiza NFR-002 —o declare con fila y nota que la ventana 7:00–19:00 es del parque (CON-016) y no de un componente—, coincidiendo con lo que la sección «Quality» ya afirma. La verificación es la arista en el grafo, no la frase en el documento |
| MR-F2 | `consumed-defect` | Major | Iteration Plan | Project Manager | Que la descripción del objetivo de Elaboration It-1 distinga «ejercido» de «retirado» y no afirme una mitigación que el Risk List declara inexistente para R003, y que el tratamiento de R004 y R005 se describa como escenario de prueba sobre causas aceptadas. La selección de UC-001, UC-003 y UC-009 no cambia |
| MR-F1 | `contained-defect` | Minor | Risk List | Project Manager | Sustituir la cita al «Development Case §9.10» por la fuente real de la escala. Ninguna banda ni ningún valor numérico cambia: la aritmética de los ocho riesgos ya es correcta |
| SAD#F2 | `contained-defect` | Minor | Software Architecture Document | Software Architect | Sustituir «COMP-303» por «COMP-003». Propiedad de la lente Reviewer |
| SAD#F3 | `contained-defect` | Minor | Software Architecture Document | Software Architect | Quitar o alinear la columna «Iteración propuesta» con el Iteration Plan. Propiedad de la lente Reviewer |
| SAD#F4 | `contained-defect` | Minor | Software Architecture Document | Software Architect | Quitar la escritura de auditoría por fichaje normal del diagrama de secuencia de UC-001, o justificarla como decisión con su efecto sobre SS-P-02. Propiedad de la lente Reviewer |

**Qué se pide desde esta lente y qué no se toca.** Esta lente registra dos hallazgos y ninguna corrección suya toca una línea de alcance declarado. No pide producir artefactos OPTIONAL, ni levantar riesgos nuevos, ni recortar alcance para que el hito cierre, ni añadir la Iteration Assessment —su dueño la escribe después de esta revisión y no puede describir una iteración que aún no ha cerrado—. Los hallazgos de las lentes Reviewer y Business Reviewer se leen y no se duplican: los tres defectos marcados `SAD#F2`, `SAD#F3` y `SAD#F4` pertenecen a la lente Reviewer, que es la que los cierra.

**Secuencia de la corrección.** Los dos Major son de lectura del propio documento y no exigen decidir nada nuevo, así que pueden corregirse en paralelo por sus dos dueños. Cuando estén corregidos y su lente los haya cerrado con la evidencia a la vista, esta lente vuelve a evaluar LCO-5 sobre el grafo y re-somete la sanción al stakeholder. Los Minor se corrigen en el mismo paso si se puede: de lo contrario viajan a Elaboration, donde habrá que cerrarlos igualmente.

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Cierres materializados en esta revisión: cero.** `read_artifact_findings` devolvió lista vacía de hallazgos previos en los diez artefactos antes de las lentes — esta es la primera revisión del proyecto — y los seis hallazgos que emitieron las lentes en esta misma revisión siguen todos con `resolution` nula. Ningún rework se ha ejecutado todavía: la revisión encontró los defectos, no los corrigió. Un cierre que solo se anuncia en prosa no cierra nada, y esta lente no escribe cierres de otras lentes en cualquier caso.

**La orden del stakeholder, registrada como suya.** Ante la pregunta de si algo debía saber el equipo, respondió que se corrigieran los hallazgos Major para poder avanzar de fase, y los Minor también si se pueden corregir, porque de lo contrario habría que cerrarlos en Elaboration. Se registra como **Stakeholder finding** — es su orden, no una recomendación del equipo: no se reclasifica, no se difiere y no se convierte en prioridad del coordinador. Su efecto es que los cuatro Minor entran en el rework de esta iteración en lugar de viajar a Elaboration.

**Acciones, con dueño y con la condición verificable que cierra cada una.**

| Clave | Sev. | Dueño | Acción | Qué la cierra — verificación, no promesa |
|---|---|---|---|---|
| `SAD#F1` | Major | Software Architect | Registrar en la tabla «Traceability» el elemento que realiza NFR-002, o declarar con fila y nota que la ventana 7:00–19:00 es del parque (CON-016) y no de un componente. El texto debe coincidir con la sección «Quality» | La arista existe en el grafo de traza para NFR-002, o la fila con su nota está escrita. Lo verifica la lente Reviewer y lo materializa con `resolve_artifact_finding` |
| `Iteration Plan#F1` | Major | Project Manager | Reformular la descripción de Elaboration It-1 para distinguir «ejercido» de «retirado»: R001 se ejerce contra el directorio sustituto; R004 y R005 se confrontan por escenario de prueba con causa aceptada; R003 no tiene mitigación del lado del equipo. La selección UC-001, UC-003 y UC-009 no cambia | El plan afirma del riesgo lo mismo que el Risk List. Lo verifica la lente Management Reviewer |
| `SAD#F2` | Minor | Software Architect | Sustituir «COMP-303» por «COMP-003» y barrer el documento por el mismo patrón de tres dígitos | El identificador inventado no aparece en el documento |
| `SAD#F3` | Minor | Software Architect | Quitar o alinear la columna «Iteración propuesta» con el Iteration Plan, conservando el orden por significación arquitectónica | El SAD y el Iteration Plan dicen lo mismo sobre UC-004 y UC-010 |
| `SAD#F4` | Minor | Software Architect | Quitar la escritura de auditoría por fichaje normal del diagrama de secuencia de UC-001, o justificarla como decisión declarada con su efecto sobre SS-P-02 | El diagrama no manda trabajo que NFR-003 no exige, o la decisión consta con su efecto |
| `Risk List#F1` | Minor | Project Manager | Sustituir la cita al «Development Case §9.10» por la fuente real de la escala. Ninguna banda ni valor numérico cambia | La escala tiene fuente localizable que un auditor puede abrir |

**Orden de ejecución.** Los cuatro hallazgos del Software Architecture Document se corrigen en un solo turno del Software Architect — mismo dueño, mismo documento, y separarlos multiplica el coste de relectura sin añadir nada. Los dos del Project Manager se corrigen en paralelo con ellos. `SAD#F3` y `Iteration Plan#F1` se verifican juntos aunque se corrijan por dueños distintos: si solo se corrige uno, el baseline sigue en desacuerdo consigo mismo sobre el mismo elemento, que es exactamente el defecto.

**Escalamiento: ninguno activado, y por qué.** No hay hallazgo fuera de plazo — la revisión acaba de emitirlos y no ha vencido ningún plazo. No hay non-compliance de procedimiento: las tres lentes convocadas ejecutaron y los diez artefactos estaban en su estado persistido. No hay hallazgo de fallo sistémico que elevar al CCB: cuatro de los seis hallazgos están en un solo documento y tres de esos cuatro son la misma clase de defecto local —identificadores y afirmaciones separados de su dueño real—, lo que es un defecto contenido y no un patrón que cruce iteraciones. Ninguno de los seis abre una Change Request: los seis son corrección de contenido dentro del alcance declarado, y ninguna toca una línea de alcance.

**Lo que esta lente no pide.** No pide producir artefactos OPTIONAL — los seis están evaluados y ninguno disparado, y esta revisión no reabre esa decisión. No pide la Iteration Assessment: su dueño la escribe después de esta revisión y no puede describir una iteración que aún no ha cerrado. No pide recortar alcance para que el hito cierre, que es lo que CON-009 y la condición de aceptación de riesgos prohíben expresamente. No reabre la pregunta que el stakeholder dejó fuera de este ciclo sobre el fichaje sin salida.

## Disposition
### Reviewer lens
<!-- review: Inception I1 -->

**Disposición de esta lente: Approved with Changes — para el conjunto del baseline de Inception.**

Ocho de los nueve artefactos se aprueban sin reserva desde esta lente: Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Test Evaluation Summary y Change Request. El noveno, el Software Architecture Document, se aprueba con cambios: un Major que retiene el hito mientras esté abierto y tres Minor que no lo retienen.

**Por qué un Major no veta el hito y a la vez lo retiene.** La condición que falla es que un requisito declarado —NFR-002— no tenga nada que lo realice en la tabla de trazabilidad que otro rol va a leer. Eso es un criterio de salida del LCO que no se cumple con el documento tal como está. No es un defecto que solo el stakeholder pueda desbloquear, así que no es Critical: se corrige leyendo el propio documento, porque la sección «Quality» ya dice qué mitad de NFR-002 es del portal. Pero mientras esté abierto, ningún rol construye sobre esa tabla, y el hito no se sanciona.

**Lo que sí se aprueba, y en qué se apoya.**

| Artefacto | Veredicto de esta lente | Base |
|---|---|---|
| Development Case | Approved | Conformidad con la línea base verificada punto por punto; los seis disparadores auditados contra su condición, ninguno declarado disparado |
| Vision | Approved | Ninguna cifra sin fuente; BG-001 declarado no verificable en lugar de inventarle una línea base |
| Use-Case Model | Approved | Diez casos de uso anclados a su FR; ningún mecanismo transversal como caso de uso; UC-004 resuelto como un caso con dos escenarios |
| Supplementary Specification | Approved | Umbrales solo los declarados; las dos ausencias declaradas como ausencias; las restricciones transversales viven aquí y se incluyen desde los casos de uso |
| Risk List | Approved | Los declarados con su identificador y magnitud; aceptación del stakeholder citada; cero riesgos de Keycloak o AD por CON-016; toda evitación nombra la etapa que retira la causa |
| Iteration Plan | Approved | Plan fino alineado con las etapas que la fase ejecuta; ningún ítem con tamaño; ninguna fecha proyectada; el gate humano acotado en el Risk List y no en el plan |
| Test Evaluation Summary | Approved | No declara ejecutado nada que no se ejecutara; ni una cifra sobre cero ejecuciones |
| Change Request | Approved | Ciclo de vida como transiciones de etiqueta sobre una issue; estado declarado coincide con el tracker |

**Lo que el hito tiene que mirar además de esta lente.** El veredicto del LCO lo emite el ReviewCoordinator, no esta revisión, y le faltan las otras lentes del hito. Desde la técnica, lo que queda dicho es lo siguiente: los ocho artefactos del baseline sostienen los criterios de salida de la fase que dependen de un artefacto, la CI del proyecto está en verde y no hay trabajo abierto en el repositorio ni en el tracker que contradiga el alcance de la fase. Lo que no queda dicho —y esta lente no lo dirá— es que el proyecto sea viable comercialmente, ni que el stakeholder sancione avanzar: eso es del Management Reviewer y del stakeholder.

**Ninguna duda consecuente abierta desde esta lente.** Las cuatro correcciones que se piden no necesitan una decisión del stakeholder: son lectura del propio documento, y ninguna toca alcance, presupuesto, seguridad, frontera de integración ni residencia de datos. La open question del stakeholder sobre el fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre.

**Un Major pendiente, no un veredicto en suspenso.** La corrección de F1 es pequeña y está acotada. Si el Software Architect la ejecuta antes de que el ReviewCoordinator emita el veredicto, esta lente vuelve a leer la tabla y cierra F1 el mismo turno con la evidencia a la vista. Si no, el Major viaja abierto al veredicto, y el hito se decide sabiendo que hay un requisito declarado sin elemento que lo realice en el modelo.

### Business Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / BusinessReviewer -->

**Veredicto de esta lente: BR-OK-INACTIVE — disciplina NO APLICABLE por §4.**

Evaluación del disparador de §4: el proyecto no presenta características de negocio que exijan modelado de proceso. No hay señal de ERP, ni de BPM, ni de rediseño de workflow, ni de fusión de organizaciones en el alcance declarado. El portal sustituye tres rutinas manuales —fichaje en Excel, noticias por correo, PDF de teléfonos— por tres funciones para una sola organización de 200 empleados, y sus diez casos de uso están anclados a procesos que el stakeholder ya declaró, no descubiertos por modelado. Cero secciones de casos de uso de negocio, trabajadores o entidades en el Use-Case Model. Cero términos de vocabulario especialista en un Glossary, que además no se dispara.

**Conclusión:** el Business Process Analyst y esta lente están correctamente INACTIVOS en esta iteración. Ninguna familia de elemento de negocio queda huérfana: la cobertura está demostrada familia a familia en la sección de hallazgos. Sin hallazgos, sin acciones, sin rework. Los revisores downstream —Management Reviewer y ReviewCoordinator— pueden tratar la disciplina de Business Modeling como fuera de alcance para el hito LCO.

**Distribución de defectos de esta lente.**

```plantuml
@startuml
title Distribucion de defectos — lente de negocio (LCO, Inception iteracion 1)

hide empty members
skinparam shadowing false
skinparam classBackgroundColor #FFFFFF

class "Critical — 0" as CRIT {
  ninguna decision reservada
  al stakeholder
}

class "Major — 0" as MAJ {
  ningun contenido sobre el
  que otro rol construya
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

class "N/A por disciplina inactiva — 3" as NA {
  Business Use Cases
  Trabajadores y entidades
  Realizaciones de BUC
}

CRIT -[hidden]- MAJ
MAJ -[hidden]- MIN
MIN -[hidden]- INFO
CLEAN -[hidden]- NA

note bottom of CLEAN
  Silencio = aprobado desde esta lente.
  El veredicto de la disciplina lo
  emite el ReviewCoordinator.
end note

note bottom of NA
  Pedir estos tres en Inception
  seria un defecto de la lente,
  no del proyecto.
end note
@enduml
```

**Lo que esta lente aporta al veredicto del hito.** Una confirmación acotada y una negativa explícita. Lo confirmado: la inactividad de Business Modeling está fundada en los hechos del alcance declarado y no solo declarada en una tabla, y su ausencia no deja ningún hueco de negocio que otro rol esté rellenando por su cuenta. Lo que esta lente no dice: no certifica la calidad de los diez casos de uso, ni los umbrales no funcionales, ni la arquitectura candidata — esas son las lentes del Reviewer técnico y del Management Reviewer, y sus hallazgos ya constan con su dueño.

**Ninguna duda consecuente abierta desde esta lente.** Ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos queda pendiente de esta revisión. La pregunta abierta del stakeholder sobre el fichaje sin salida sigue fuera de este ciclo por decisión suya y esta lente no la reabre.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 / ManagementReviewer -->

**Veredicto de esta lente: Go condicional — con la sanción del stakeholder NO concedida. El hito LCO NO se alcanza en esta iteración.**

Go condicional es el veredicto sobre el estado del proyecto: es viable, el alcance está acordado, los riesgos están clasificados con magnitud derivada y no elegida, y el plan no proyecta fechas ni tamaños en unidades que este sistema no mide. Condicional porque dos defectos retienen la puerta: un Major de la lente Reviewer (NFR-002 sin elemento que lo realice) y uno de esta lente (el plan promete una mitigación de R003 que el registro declara inexistente). Y no concedida porque la sanción que el hito requiere no se otorgó: el stakeholder confirmó el alcance y confirmó FR-011 y FR-012, y negó la sanción de avance, ordenando corregir los Major para poder avanzar de fase.

**Lo que se aprueba desde esta lente, y en qué se apoya.**

| Artefacto | Veredicto de esta lente | Base |
|---|---|---|
| Vision | Aprobado | Ninguna cifra sin fuente; BG-001 declarado no verificable en lugar de inventarle una línea base; las exclusiones respetadas |
| Use-Case Model | Aprobado | Diez casos de uso que refinan los doce requisitos declarados, cobertura de traza del 96 %; el caso con dos actores resuelto como un caso con dos escenarios |
| Supplementary Specification | Aprobado | Umbrales solo los declarados; las dos ausencias declaradas como ausencias |
| Test Evaluation Summary | Aprobado | No declara ejecutado nada que no se ejecutara; ni una cifra sobre cero ejecuciones |
| Development Case | Aprobado | Solo deltas, sin reasignar propiedad ni omitir CORE; política de medición sin tope de gasto |
| Change Request | Aprobado | Severidad y prioridad como ejes independientes; el ledger no duplica el estado del SCM |
| Risk List | Aprobado con cambios | Los ocho con magnitud derivada correctamente y los cuatro Significant con la aceptación del stakeholder; un Minor de cita (MR-F1) |
| Iteration Plan | Aprobado con cambios | Alineado con las etapas de la fase y sin tamaños ni fechas; un Major que retiene (MR-F2) |
| Software Architecture Document | Retenido como evidencia de LCO-5 | Nombra los tres puntos que deciden el diseño, pero NFR-002 no traza; el Major es de la lente Reviewer |

**Los cinco criterios de salida, en una línea cada uno.** LCO-1 alcance acordado: cumplido y confirmado por el stakeholder. LCO-2 viabilidad: cumplida. LCO-3 riesgos clasificados: cumplido con un Minor de cita. LCO-4 roadmap y revisiones: cumplido con un Major. LCO-5 arquitectura candidata: existente y retenida por un requisito declarado sin elemento que lo realice.

**Lo que el hito tiene que mirar además de esta lente.** El veredicto formal lo emite el ReviewCoordinator, y le faltan las otras lentes. Desde la de gestión queda dicho esto: tres de los cuatro ejes de salud están en verde, el cuarto está en ámbar por un defecto que se corrige leyendo el propio documento, no hay trabajo abierto en el repositorio ni en el tracker que contradiga el alcance de la fase, y la CI está en verde. Lo que no queda dicho —y esta lente no lo dirá— es que el stakeholder sancione avanzar: no lo hace, y por eso el hito no cierra.

**Ninguna duda consecuente abierta desde esta lente.** Las seis correcciones que se piden no necesitan una decisión del stakeholder: son lectura de los propios documentos y ninguna toca alcance, presupuesto, seguridad, frontera de integración ni residencia de datos. Las dos preguntas que sí eran suyas —el alcance y la confirmación de FR-011 y FR-012— quedaron preguntadas y respondidas en esta revisión, y sus marcas de derivación quedan retiradas por su respuesta. La pregunta de qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre.

**Qué haría falta para que el hito cierre.** Dos correcciones de lectura, sus dos dueños, y una segunda sanción. Nada más: no falta alcance, no falta arquitectura, no falta plan, y ningún riesgo nuevo ha aparecido. Si el Software Architect escribe el elemento que realiza NFR-002 y el Project Manager alinea la descripción del riesgo con el registro, esta lente vuelve a evaluar LCO-5 sobre el grafo —con la arista a la vista, no con la promesa de escribirla— y re-somete la sanción.

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Veredicto de esta lente: LCO NO ALCANZADO — auto-iteración de la fase requerida.**

**La línea de hallazgos de la que sale este veredicto, para que sea auditable.**

`[FINDINGS] read=Risk List, Iteration Plan, Review Record, Supplementary Specification, Use-Case Model, Vision, Development Case, Software Architecture Document, Test Evaluation Summary, Change Request; unread=none; open Critical=0; open Major=2 [Software Architecture Document#F1, Iteration Plan#F1]`

**Los tres estados posibles y por qué este no es ninguno de los otros dos.** No es escalamiento Critical: cero hallazgos Critical, así que ninguna decisión queda reservada al stakeholder sin preguntar. No es cierre del hito: dos Major abiertos, cero resueltos, y la sanción del stakeholder es REFUSED. Es el tercer estado — la fase itera.

**Las cuatro condiciones del cierre, comprobadas una a una contra el ledger y contra el registro del stakeholder.**

| Condición | Estado | Dato del que sale |
|---|---|---|
| Cero hallazgos Major abiertos | **FALSE** | 2 abiertos: `Software Architecture Document#F1` y `Iteration Plan#F1` |
| Cero hallazgos Critical abiertos | TRUE | 0 |
| Todos los artefactos leídos, ninguno sin leer | TRUE | 10 de 10 |
| Sanción del stakeholder concedida | **FALSE** | **Stakeholder sanction: REFUSED** — el stakeholder negó avanzar a Elaboration |

No se ha evaluado el estado de integración en baselina porque Inception no produce código de producto: la fase entrega documentación y configuración, y la CI de `main` está en verde sobre el árbol que la fase sí produce. Esa condición pertenece a Construction y Transition y no se aplica aquí.

**La sanción negada es la decisión del hito, y no se negocia.** El stakeholder confirmó el alcance y confirmó FR-011 y FR-012 como requisitos propios, retirando su marca de derivación. Y respondió que no sanciona avanzar más allá del LCO, ordenando corregir los Major para poder avanzar de fase y los Minor también en lo posible. Un `requiresIteration: false` grabado con dos Major abiertos y la sanción denegada abriría falsamente la puerta de la fase: es el peor error que esta lente puede cometer, y es exactamente el error que la prueba de las cuatro condiciones existe para impedir.

**El estado del hito y la única transición disponible.**

```plantuml
@startuml
title Estado del hito LCO y la unica transicion disponible (Inception iteracion 1)

hide empty description
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

[*] --> Evaluando : 10 artefactos leidos,\n6 hallazgos en el ledger

state "Evaluando criterios de salida" as Evaluando
Evaluando : LCO-1 a LCO-4 PASS o PASS con Minor\nLCO-5 retenido por Major SAD#F1

state "Consultando al stakeholder" as Consultando
Consultando : alcance CONFIRMADO\nFR-011 y FR-012 CONFIRMADOS\nsancion de avance REFUSED

state "LCO NO ALCANZADO" as NoAlcanzado
NoAlcanzado : 2 Major abiertos\nsancion no concedida

state "Rework de la fase" as Rework
Rework : 4 hallazgos del Software Architect\n2 hallazgos del Project Manager\n6 de 6, Minor incluidos por orden del stakeholder

state "Re-revision de las lentes" as ReRev
ReRev : cada lente verifica y cierra\nlos suyos con resolve_artifact_finding

state "Re-sancion del stakeholder" as ReSan
ReSan : se vuelve a preguntar sobre la evidencia corregida

state "LCO ALCANZADO" as Alcanzado
Alcanzado : 0 Major abiertos + sancion GRANTED

Evaluando --> Consultando : la evaluacion de las tres lentes esta completa
Consultando --> NoAlcanzado : el stakeholder responde No
NoAlcanzado --> Rework : auto-iteracion de la fase
Rework --> ReRev
ReRev --> ReSan
ReSan --> Alcanzado : sancion concedida
ReSan --> NoAlcanzado : sancion no concedida

note right of NoAlcanzado
  Estado real de esta iteracion.
  No es un fallo del proceso: es el
  proceso funcionando como puerta.
end note

note bottom of Rework
  Ninguna correccion toca una linea de
  alcance declarado. El tratamiento del
  riesgo no recorta ni aplaza alcance,
  que es la condicion de la aceptacion.
end note
@enduml
```

**Disposición por artefacto desde esta lente de coordinación.**

| Artefacto | Hallazgos abiertos | Disposición |
|---|---|---|
| Software Architecture Document | 1 Major (`F1`), 3 Minor (`F2`, `F3`, `F4`) | Cambios requeridos antes de que otro rol consuma su tabla de trazabilidad |
| Iteration Plan | 1 Major (`F1`) | Cambios requeridos antes de que se escriba el objetivo de Elaboration It-1 |
| Risk List | 1 Minor (`F1`) | Cambio requerido en el mismo paso; no retiene el hito por sí solo |
| Development Case | 0 | Aprobado |
| Vision | 0 | Aprobado |
| Use-Case Model | 0 | Aprobado |
| Supplementary Specification | 0 | Aprobado |
| Test Evaluation Summary | 0 | Aprobado |
| Change Request | 0 | Aprobado |
| Review Record | 0 | Este documento; su disposición es la de esta sección |

**Lo que este veredicto no dice, para que no se lea de más.** No dice que el proyecto no sea viable: la lente de gestión lo declara viable, y el alcance, los riesgos y el plan están en pie. No dice que el proceso haya fallado: dice que la puerta funciona. No dice que falte alcance, arquitectura o plan, ni que haya aparecido un riesgo nuevo. Dice que dos defectos de lectura de dos documentos, más cuatro menores del mismo origen, deben corregirse antes de volver a preguntar — y que hasta que se corrijan y la lente que los emitió los cierre con la evidencia a la vista, el hito no cierra.

**Ninguna duda consecuente abierta desde esta lente.** Los seis hallazgos son de lectura de los propios documentos y ninguno toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Las dos preguntas que eran del stakeholder —el alcance y la confirmación de FR-011 y FR-012— quedaron preguntadas y respondidas. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre.
