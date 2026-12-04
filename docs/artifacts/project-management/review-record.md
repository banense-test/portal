## Document Control
### Reviewer lens
<!-- review: Elaboration I2 -->

- **Phase:** Elaboración
- **Status:** Revisión de hito LCA — Elaboración iteración 2, lente técnica. Veredicto de esta lente: **No-Go**. Defectos abiertos que emite esta lente: 0 Critical, 4 Major y 3 Minor. El hito no se declara alcanzado
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Alcance de esta pasada:** las seis claves propias de la pasada anterior —`Use-Case Model#F2`, `Risk List#F1`, `Software Architecture Document#F6`, `Design Model#F1`, `Test Case#F1` e `Implementation Model#F1`— quedan conciliadas: cinco cerradas por corrección verificada en el grafo o en el artefacto, y una re-registrada por persistir. Se emiten seis hallazgos nuevos: tres Major de contenido que el Implementer construye y tres Minor de documento desactualizado o de tabla derivada
- **Artefactos con defecto de esta lente:** Use-Case Model, Design Model (dos), Implementation Model, Software Architecture Document, Iteration Plan, Vision
- **Disposición de PR #1:** `CHANGES_REQUESTED` restablecido con sus cuatro Major bloqueantes. El PR permanece abierto y converge en la iteración siguiente

### Business Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

- **Phase:** Elaboración
- **Status:** Revisión de hito LCA emitida desde la lente de negocio — veredicto **BR-OK-INACTIVE** sostenido; 0 Critical, 0 Major, **1 Minor** y 0 Info. El Minor no retiene la puerta
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración, y esta lente no lo declara
- **Iteración y ciclo:** Elaboración, iteración 2, ciclo 1
- **Lente:** Business Reviewer — aplicabilidad de Business Modeling y, cuando aplica, auditoría de sus artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCA) por el criterio de aplicabilidad de disciplina y por la cobertura de destino de sus familias
- **Clasificación leída del registro, no de la prosa:** `isBusinessProcessLed = false`, reevaluada por el Process Engineer al abrir Elaboración iteración 2 contra el alcance declarado y los artefactos persistidos
- **Artefactos revisados:** Development Case, Vision, Use-Case Model, Supplementary Specification; Glossary no producido (disparador §5.2 no cumplido)
- **Ledger de esta lente:** una sola clave anterior —`Development Case#F1`, Info, con evento de resolución de Inception iteración 4—; una clave nueva en esta pasada, `Use-Case Model#F1`, Minor

### Management Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- **Phase:** Elaboración
- **Status:** Revisión de hito LCA emitida por esta lente — veredicto **No-Go**; 0 Critical, 1 Major y 2 Minor nuevos de esta lente; la sanción de avance se niega y consta en «Resolutions and Actions»
- **Milestone Target:** LCA — no alcanzado; cuatro de los seis criterios que el SAD declara se sostienen y el que define Elaboration no se cumple
- **Iteración y ciclo:** Elaboración, iteración 1, ciclo 1
- **Lente:** Management Reviewer — criterios de salida de fase, salud del proyecto en cuatro dimensiones, disciplina de riesgo y de plan
- **Tipo de revisión:** Lifecycle Milestone Review (LCA). Dentro de él se sostienen el Project Planning Review y el PRA Review, que no se calendarizan como evento separado ni como ítem de trabajo de otro rol
- **Hallazgos de esta lente en esta iteración:** 1 Major nuevo, 2 Minor nuevos; una clave propia anterior cerrada contra el contenido

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- **Fase:** Elaboración
- **Estado:** Consolidación del hito LCA emitida — veredicto **LCA NO ALCANZADO**; 0 Critical, 9 Major y 10 Minor abiertos según el campo `resolution` del ledger
- **Objetivo de hito:** LCA — no alcanzado; la sanción de avance fue negada por el stakeholder y consta registrada
- **Iteración y ciclo:** Elaboración, iteración 1, ciclo 1
- **Lente:** Review Coordinator — consolidación del ledger, arbitraje de conflictos entre lentes, precedencia del rework, cadencia de revisiones y efectividad del evento; no evalúa la calidad de los artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCA). Dentro de él se sostienen el Iteration Plan Review, el PRA Review de punto medio y el Iteration Evaluation Criteria Review, que no se calendarizan como evento separado ni como ítem de trabajo de otro rol
- **Lentes convocadas y ejecutadas:** Technical/Reviewer, Business/BusinessReviewer y Management/ManagementReviewer — **las tres ejecutaron** sobre el mismo baseline. Ninguna lente queda `INACTIVE — did not evaluate this review`
- **Lentes inactivas:** ninguna
- **Artefactos revisados:** 13 de 13 persistidos más el Implementation Model leído por la lente de código — cobertura 100 %
- **Ledger del hito:** 34 claves — 0 Critical, 9 Major, 10 Minor, 1 Info; **15 cerradas** por su lente emisora, **19 abiertas**
- **Stakeholder confirmation: CONFIRMED** — el Iteration Plan de Elaboración iteración 1 queda aceptado
- **Stakeholder sanction: REFUSED** — la sanción de avance más allá del LCA se niega; la fase no avanza
- **Veredicto de este documento:** LCA NO ALCANZADO — `requiresIteration: true`

### Code Reviewer lens
<!-- review: Elaboration I2 -->

- **Phase:** Elaboración
- **Status:** Revisión de código de PR #1 cerrada con cambios solicitados — 0 Critical, 4 Major, 1 Minor de esta lente
- **Milestone Target:** LCA — no alcanzado; esta revisión no lo declara

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I2 -->

Esta pasada aplica la lente técnica de la revisión de hito LCA: si la arquitectura puede ejecutarse y probarse, si los contratos que el Software Architecture Document fija han bajado al Design Model con su forma, y si el árbol entregado y el grafo de traza coinciden con lo que los artefactos declaran. No evalúa la conformidad de proceso —esa es la lente del Management Reviewer— ni la validez del alcance declarado.

**Artefactos revisados y criterio aplicado a cada uno.**

| Artefacto | Criterio que se le aplica | Resultado |
|---|---|---|
| Software Architecture Document | Las cuatro más una vistas resueltas, cada mecanismo con paquete, propietario y propiedad; los ADR con contexto, alternativas y consecuencias; y cada tabla derivada coincidente con la fuente que la sostiene | Con defecto Minor |
| Design Model | Toda interfaz con firma completa y módulo; el contrato de cada interfaz igual al que el SAD declara; cada clase persistida con el mismo tipo que su columna; ninguna clase de análisis sin clase de diseño | Con dos defectos Major |
| Use-Case Model | Cada caso de uso con sus flujos, precondiciones y postcondiciones; y cada arista `Realizes` contrastada contra el contrato vigente de su componente, verificada en el grafo y no en la frase | Con defecto Major |
| Implementation Model | El criterio de salida de la fase: la arquitectura integrada en una rama que se construye y se prueba, con el build y la prueba citables | Con defecto Major, re-registrado |
| Iteration Plan | Cada criterio de salida verificable contra un hecho y no contra una afirmación; cada clave del ledger con un ítem que la cierra | Con defecto Minor |
| Risk List | Escala aplicada, banda derivada del producto y no elegida, recuento por banda coincidente con el registro, y disparo observado redactado en presente | Sin defecto |
| Test Case | Cada criterio de aceptación con al menos una arista `Tests` registrada; cada caso con su precondición y su postcondición de fallo | Sin defecto |
| Test Evaluation Summary | La ausencia declarada y no rellenada; ninguna tasa sin ejecución; ninguna cifra en unidad que este sistema no mida | Sin defecto |
| Change Request | Una fila por issue abierta que sea CR, con dueño único; ninguna cerrada sin fusión verificable | Sin defecto |
| Development Case | Los seis disparadores OPTIONAL reevaluados contra los artefactos persistidos y no contra la tabla de la iteración anterior | Sin defecto |

**Lo que esta lente no juzga, y por qué.** Los hallazgos de la lente de código sobre el Implementation Model —`F5` del adaptador LDAP sin prueba, `F10` de UC-010 sobre el criterio E13, `F11` de la regla 1 del SAD y `F12` de la audiencia del token— son de otro lens y no se re-registran aquí: tienen su clave, su criterio y su dueño, y constan abiertos. Esta lente registra sobre ese artefacto un solo defecto, el del estado de la integración, porque es el criterio que define la fase y ninguno de los cuatro anteriores lo cubre.

**Lo que se verifica por consulta y no por lectura.** Las aristas de traza se comprueban con `model_query_traces` sobre los elementos que las declaran, y el estado de la integración con `scm_get_pull_request_review_state`, `scm_get_build_status` y `scm_list_issues`. Una afirmación de un artefacto sobre su propio estado no se acepta como evidencia de ese estado.

```plantuml
@startuml
title Alcance de la revision de hito LCA - que juzga la lente tecnica y que no

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Juzgado por esta lente" {
  class "Arquitectura ejecutable y probada" as J1
  class "Contratos del SAD bajados al Design Model" as J2
  class "Tablas derivadas frente a su fuente" as J3
  class "Arbol y grafo coincidentes" as J4
  class "Criterio de salida verificable contra un hecho" as J5
}

package "Juzgado por otra lente, citado y no re-registrado" {
  class "Conformidad con el baseline IARI" as O1
  class "Alcance declarado y su validez" as O2
  class "Nueve hallazgos de codigo sobre PR 1" as O3
}

J1 --> O3 : el estado de la integracion
J2 --> O3 : F11 y F12 son de codigo
J4 --> O3 : F5 y F10 son de codigo

note right of J1
  Unica superposicion deliberada: el estado
  de la integracion es criterio de fase y
  no defecto de codigo, y por eso si se
  registra aqui.
end note
@enduml
```

### Business Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

**Evento:** revisión de hito LCA de Elaboración, iteración 2, ciclo 1. **Punto de revisión:** criterios de salida de fase y aplicabilidad de la disciplina de negocio. **Lente:** de negocio.

| Campo | Valor |
|---|---|
| Disciplina evaluada | Business Modeling, **inactiva** por `businessProcessLed = false` |
| Escenario de Business Modeling aplicable | **Ninguno de los seis**, examinados abajo uno a uno sobre los hechos de hoy |
| Estándar de profundidad aplicado | El de una disciplina inactiva: aplicabilidad, cobertura por destino de sus familias y anclaje de las reglas declaradas. **No** se exigen realizaciones de BUC, trabajadores ni entidades de negocio — exigirlas sería un defecto de esta lente |
| Criterio de entrada | Artefactos persistidos y estables en el baseline de la iteración; ningún artefacto de negocio en reescritura durante esta pasada |
| Umbral de aprobación de esta lente | Cero Critical y cero Major de negocio. Un Minor de negocio no retiene la puerta |

**La inactividad se comprueba por destino, no aceptando la tabla del Development Case.** El veredicto del Process Engineer es una afirmación auditable, y lo que lo sostiene es que cada familia declarada con contenido de negocio tenga destino nombrado en los artefactos persistidos. Si alguna quedara huérfana, la inactividad sería una omisión con apariencia de decisión.

```plantuml
@startuml
title Cobertura de destino de lo declarado con Business Modeling inactiva - Elaboracion iteracion 2
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Lo declarado con contenido de negocio" {
  class "12 FR-NNN\nrequisitos funcionales" as FR
  class "3 BG-NNN\nobjetivos de negocio" as BG
  class "5 reglas de negocio declaradas\nCON-018 CON-021 CON-022\nNFR-003 FR-008" as BRC
  class "4 STK-NNN\nstakeholders" as STK
}

package "Destino verificado en el baseline" {
  class "Use-Case Model\n10 UC-NNN\n12 de 12 FR con arista Refines" as UC
  class "Supplementary Specification\nSS-F-08 lectura de NFR-003\nSS-R-10 techo agotado\nSS-F-14 y SS-F-15 desenlaces" as SS
  class "Iteration Plan y Risk List\nBG-001 a BG-003\nR001 y R002" as PM
  class "Vision\nstakeholders y alcance" as VIS
}

package "Lo que no existe y no debe existir" {
  class "0 BUC-NNN\n0 business actor\n0 business worker\n0 business entity" as NONE
}

FR --> UC : Refines
BRC --> SS : adjunta por la columna\nRestricciones declaradas
BG --> PM
STK --> VIS
UC ..> NONE : sin capa de negocio

note bottom of NONE
  La inactividad se verifica por destino y no por la
  tabla del Development Case: cada familia declarada
  con contenido de negocio tiene destino en el
  baseline y ninguna quedo huerfana por la ausencia
  de la capa.
end note

note right of UC
  El puente de derivacion no tiene hueco: doce
  requisitos alcanzan diez casos de uso y ninguno
  queda sin origen declarado.
end note
@enduml
```

#### Los seis escenarios, descartados uno a uno sobre los hechos de esta iteración

| Escenario §4 | Qué lo habría disparado | Por qué no aplica, verificado hoy |
|---|---|---|
| Organization Chart | Reingeniería de la estructura organizativa o de sus roles | Ninguna de las 23 `CON-NNN` toca la estructura: los dos niveles de permiso derivan de grupos de AD **ya existentes** (SS-F-02) y el equipo no los rediseña |
| Domain Modeling | Glosario y modelo de dominio validado por el stakeholder | Vocabulario español de oficina corriente; los tres términos con nombre propio están cerrados por el alcance con su origen citado. El Development Case reevaluó el disparador de Glossary **contra los tres términos**, no contra la fila anterior |
| One Business Many Systems | Varios sistemas a construir sobre un mismo modelo de negocio | Un solo sistema. Keycloak y AD se consumen y no se construyen (CON-004, CON-013) |
| Generic Business Model | Modelo de negocio reutilizable entre organizaciones | Un cliente, una organización, 200 empleados en 3 oficinas |
| New Business | Unidades de negocio u operaciones nuevas que modelar antes de sistematizar | El portal sustituye tres rutinas existentes; no crea unidad de negocio ni proceso nuevo (CON-018: no hay migración ni arranque con dato previo) |
| Revamp | Rediseño de un proceso con mejora medible del proceso | Falla por su condición: el alcance **no rediseña** el fichaje, la comunicación ni el directorio — los traslada de soporte con las mismas reglas que hoy se aplican a mano (CON-021, CON-022, FR-003). BG-001 y BG-002 miden el efecto de dejar Excel, no un proceso nuevo |

#### Las siete comprobaciones, y qué invalidaría cada una

| # | Comprobación | Qué la invalidaría | Resultado | Evidencia verificada hoy |
|---|---|---|---|---|
| 1 | La clasificación §4 dice `isBusinessProcessLed = false` y es coherente con la prosa del Development Case | Que el registro y el documento dijeran cosas distintas, o que el registro faltara | Pass | Registro del Process Engineer con cinco criterios disparados escritos; la decisión del Development Case dice lo mismo y remite al registro como única fuente |
| 2 | El alcance no modela ni reingenieriza un proceso de negocio | Un as-is o to-be, un rediseño de flujo, ERP, BPM o fusión de organizaciones | Pass | Recorridas las 23 restricciones: ninguna introduce modelado de negocio. Las cinco de categoría `BusinessRule` son reglas de operación del portal |
| 3 | Cero secciones de negocio a medias en los artefactos que las albergarían | Una sección de casos de uso de negocio, trabajadores o entidades, aunque esté incompleta | Pass | Use-Case Model: actores humanos primarios más dos sistemas externos; declara expresamente que un mecanismo transversal no es un caso de uso. Supplementary Specification: nueve categorías FURPS+, ninguna de negocio |
| 4 | Ninguna familia de elemento de negocio queda huérfana, ni la rellena otro rol por su cuenta | Un actor, una regla o una entidad que el proyecto necesite y nadie declare | Pass | El mapa de arriba: cada familia declarada con contenido de negocio tiene destino nombrado |
| 5 | Las reglas declaradas conservan identificador, origen, anclaje y condición verificable | Una regla sin anclaje o sin condición comprobable | Pass | Las cinco releídas contra el texto persistido: CON-012 en UC-003 y UC-010, CON-018 en UC-008, CON-021 y CON-022 en UC-001, NFR-003 en las cinco rutas auditadas, FR-008 en UC-005 y UC-006 |
| 6 | Ningún mecanismo transversal convertido en caso de uso | Un UC de autenticación, sincronización, registro o auditoría | Pass | Autenticación y los dos niveles de permiso viven en la Supplementary Specification con `<<include>>` (SS-F-01 a SS-F-03, SS-F-15); FR-011 y FR-012 son comportamiento de UC-001, UC-002 y UC-003 |
| 7 | La no ejecución de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Requisitos declarados sin caso de uso que los refine, o un `[DERIVED]` sin retirar | Pass | Doce FR con arista `Refines` hacia los diez UC; ninguno huérfano. FR-011 y FR-012 confirmados por el stakeholder y ningún artefacto los trata como pendientes |

### Management Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Punto de revisión:** hito LCA, Elaboración iteración 1, ciclo 1. **Pregunta que responde:** ¿se cumplen los criterios de salida de la fase, con evidencia verificable, para sancionar el paso a Construction?

**Artefactos revisados en su contenido persistido de hoy:** Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Test Case, Design Model, Iteration Assessment. **Sin leer: ninguno de los doce.** El Implementation Model se lee a través de los hallazgos del Code Reviewer sobre PR #1, que son la lente que lo revisó.

**Evidencia distinta de los documentos, consultada.** El ledger de hallazgos, artefacto por artefacto y por lente: nueve Major y ocho Minor abiertos al abrir esta pasada, más la clave propia que se cierra abajo. El estado de la integración tal como lo registra el hallazgo del Reviewer sobre el Implementation Model: un solo pull request abierto, en `CHANGES_REQUESTED`, la rama de integración sin ninguna ejecución de CI, y un defecto `severity:blocker` con `priority:critical` aparcado sin dictamen. El gasto medido de las fases cerradas, en la tabla que acompaña a esta revisión.

**Las siete comprobaciones que esta lente aplica, y qué las invalidaría.**

| # | Comprobación | Qué la invalidaría | Resultado |
|---|---|---|---|
| 1 | Toda banda de magnitud es el producto probabilidad × impacto, recalculado y no leído | Un solo riesgo que no caiga en su banda | Pass — diez de diez. R001 9, R002 6, R003 12, R004 12, R005 9, R006 6, R007 6, R008 6, R009 9, R010 8 |
| 2 | Toda evitación nombra la etapa que retira la causa, y una etapa que sólo la registra no cuenta | Una evitación que apunte a un documento o a una reunión | Pass con reserva — R006 y R007 nombran la etapa Designer — Design Model y citan la sección que eliminó la causa; R009 y R010 nombran etapa. La reserva es la de `Risk List#F3`: una evitación redactada en futuro cuyo disparo ya ocurrió |
| 3 | La aceptación de los riesgos Significant consta del stakeholder y no del equipo, con su condición | Una aceptación firmada por un rol del proyecto | Pass — la concesión por adelantado de STK-001 cubre R001, R002, R003, R004 y R005 con su condición, y declara expresamente que no cubre R009 ni R010 porque el equipo los evita |
| 4 | Ninguna etapa, rol ni criterio de salida del plan es trabajo que el proceso no ejecuta en la fase | Un ítem, un rol o un criterio que adelante trabajo de otra fase | Pass — los veintiún ítems del plan fino corresponden etapa por etapa a las etapas del proceso para Elaboración; Business Modeling y Capsule Designer no aparecen porque sus disciplinas están inactivas; la puerta CON-015 no aparece ni como etapa ni como recurso |
| 5 | Ningún ítem de trabajo lleva tamaño en una unidad que este sistema no mide, y ninguna fecha se proyecta | Horas, días de esfuerzo, persona-semana, puntos, o una fecha calculada | Pass — ningún ítem lleva tamaño, el «1 day» de los diagramas se declara unidad de trazado del motor, y ninguna fecha se proyecta |
| 6 | Toda clave del ledger tiene ítem y criterio de salida, y ninguna preservación se apoya en el ledger | Una clave sin ítem, o una preservación afirmada leyendo el registro | Pass — la tabla de cabecera nombra seis claves con su ítem y su criterio, y E4 enuncia la preservación como propiedad del propio plan |
| 7 | Cada criterio de salida del hito se verifica contra la evidencia que lo sostiene, y el criterio que falla se nombra | Aceptar un criterio por la prosa de un artefacto en vez de por su contenido, o dar por buena una lista de criterios sin comprobar que sea la única | **Fail — `Iteration Plan#F3`** |

**Lo que esta lente no comprueba.** No rejuzga la arquitectura, la calidad de la especificación de casos de uso, el diseño ni el código: cada uno tiene su lente y sus hallazgos constan con su dueño en este mismo documento. Lo que sí hace es verificar que ningún defecto de otra lente queda sin dueño ni sin trabajo asignado, y que el conjunto de criterios con el que se decide la puerta es uno solo.

**La lista de criterios con la que se mide esta puerta, y por qué importa cuál sea.** El Software Architecture Document enumera seis criterios de LCA en su sección «Estado de los criterios del hito, desde la arquitectura». El Iteration Plan enumera cinco en «Hitos y criterios de salida». Los dos conjuntos coinciden en uno solo. Esta revisión verifica contra el del SAD, que es el más completo, y registra el desacuerdo como defecto de gestión del plan —`Iteration Plan#F3`— porque un criterio de hito del que existen dos listas distintas no se puede dar por cumplido ni por incumplido.

```plantuml
@startuml
title Alcance de esta revision - las siete comprobaciones de gestion y donde se verifico cada una (LCA, Elaboracion iteracion 1)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Riesgo - comprobaciones 1, 2, 3" {
  class "Diez bandas recalculadas, ninguna elegida" as R1
  class "Toda evitacion nombra la etapa que retira la causa" as R2
  class "La aceptacion Significant es del stakeholder, con su condicion" as R3
}

package "Plan - comprobaciones 4, 5, 6" {
  class "Ninguna etapa es trabajo que el proceso no ejecute" as P1
  class "Ningun item con tamano ni fecha proyectada" as P2
  class "Toda clave del ledger con item y criterio de salida" as P3
}

package "Hito - comprobacion 7" {
  class "Cada criterio verificado contra su evidencia,\ny el que falla nombrado" as E2
  class "Y una sola lista de criterios para la puerta" as E3
}

package "Verificado contra" {
  class "Risk List\nmatriz de exposicion\nfichas de mitigacion" as A1
  class "Iteration Plan\nplan fino de 21 items\ncriterios E1 a E13" as A2
  class "Software Architecture Document\nseis criterios del hito\ny el estado de la arquitectura" as A3
  class "Test Evaluation Summary\nveredicto de mision\ny bloqueo de la prueba" as A4
}

R1 --> A1
R3 --> A1
R2 --> A1
P1 --> A2
P2 --> A2
P3 --> A2
E2 --> A4
E2 --> A3
E3 --> A2

note bottom of E3
  El plan declara cinco criterios de LCA y el SAD seis, y
  los dos que el SAD atribuye al plan y a la evaluacion
  no tienen item ni condicion en ninguno. Es el unico
  Major nuevo de esta lente.
end note

note bottom of A4
  Es la evidencia del criterio que define la fase, y su
  veredicto es «mision no cumplida». No se sustituye por
  una lectura del codigo.
end note
@enduml
```

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Qué consolida esta lente y qué no.** Consolida el proceso del evento: que las tres lentes convocadas ejecutaran, que el ledger esté completo con dueño y condición de cierre, que los conflictos entre lentes queden arbitrados, que el rework remanente tenga precedencia declarada y que la decisión del hito salga de datos del ledger. No evalúa la calidad de los artefactos, no re-registra hallazgos ajenos y no cierra ninguno: cada cierre lo materializa la lente que emitió el defecto.

**Punto de revisión:** hito LCA, Elaboración iteración 1, ciclo 1. **Pregunta que responde:** ¿dejan los hallazgos de este hito al proyecto en condiciones de sancionar el paso a Construction, y qué queda abierto?

**Estado de partida, antes de esta consolidación.** El ledger se leyó artefacto por artefacto con `read_artifact_findings`, no por la prosa de los bloques de revisión. Quince claves llevaban objeto de resolución; diecinueve no. Una clave —`Test Evaluation Summary#F2`— persistía desde Inception con dos de las tres correcciones hechas y se re-registró bajo su propia clave en lugar de cerrarse.

**Los siete criterios de entrada, comprobados antes de consolidar.**

| Criterio de entrada | Qué lo invalidaría | Estado |
|---|---|---|
| Los trece artefactos persistidos están en su estado de destino, ninguno en marcador de posición | Un artefacto en borrador vacío o un artefacto ausente del inventario | Cumple — trece de trece, más el Implementation Model leído por la lente de código |
| Las tres lentes convocadas ejecutaron y sus bloques constan | Una lente sin bloque o marcada inactiva | Cumple — las tres, en las cuatro secciones de este documento |
| El ledger está particionado por artefacto y lente emisora | Dos lentes registrando el mismo defecto bajo dos claves, o una clave sin lente | Cumple — 34 claves, cada una con su lente y su criterio |
| Toda clave abierta lleva dueño nombrado y condición de cierre escrita | Una clave abierta sin dueño o sin remedio | Cumple — las 19 abiertas nombran rol y condición verificable |
| La evidencia del SCM se leyó y no se dedujo | Un veredicto sobre integración sin leer el estado del repositorio | Cumple — la lente de código y la técnica lo leyeron; su resultado consta en sus bloques |
| La clasificación de disciplina vigente está registrada | Una clasificación sin reevaluar al abrir la fase | Cumple — `business-process-led = false` y `real-time-system = false`, reevaluadas y comprobadas por la lente de negocio |
| El alcance y los objetivos están confirmados por el stakeholder | Una confirmación retirada o nunca dada | Cumple — confirmados en Inception It-1 y no reabiertos; FR-011 y FR-012 confirmados como requisitos suyos |

**Las siete clases de revisión y la actividad que dispara cada una.** Este hito es un solo evento con las tres lentes en paralelo sobre el mismo baseline y esta consolidación al final; las clases que no son un hito se declaran con su disparador para que no se inventen como eventos sueltos.

| Clase de revisión | Actividad que la dispara | Cuándo aplica | Participantes | Criterio de entrada | Criterio de salida |
|---|---|---|---|---|---|
| Project Approval Review | Project Initiation | Dentro del LCO — ejecutado en Inception, no es evento separado | Management Reviewer, STK-001, Review Coordinator | Vision y Risk List persistidos | Alcance acordado o denegado, con su registro |
| Project Planning Review | Project Initiation | Dentro del LCO — ejecutado en Inception | Management Reviewer, Project Manager | Development Case y roadmap persistidos | Roadmap y tailoring aceptados |
| Iteration Plan Review | Plan for Next Iteration | Al abrir cada iteración de Elaboración | Management Reviewer, Project Manager | Iteration Plan del ciclo con ítem y criterio por clave del ledger | Plan aceptado antes de empezar — **Stakeholder confirmation: CONFIRMED** en esta iteración |
| PRA Review | Manage Iteration | En el punto medio de la iteración | Management Reviewer | Iteration Plan vigente y ledger del ciclo | Salud del proyecto registrada; no sustituye a un hito |
| Iteration Evaluation Criteria Review | Manage Iteration | Antes de cerrar la iteración | Reviewer, Management Reviewer | Criterios de salida con su evidencia | Criterios verificados uno a uno — **seis criterios, cuatro cumplidos, uno falla, uno huérfano** |
| Iteration Acceptance Review | Manage Iteration | Al cerrar la iteración | Management Reviewer, STK-001, Review Coordinator | Entregables de la iteración en su baseline | Aceptación formal — **no convocada**: el incremento no está integrado ni probado, y una aceptación sobre él afirmaría lo que no ocurrió |
| Lifecycle Milestone Review (LCA) | Close-Out Phase | Elaboración, al cerrar la iteración | Reviewer, BusinessReviewer, ManagementReviewer, Review Coordinator | Trece artefactos persistidos; evidencia del SCM | Veredicto del hito y sanción del stakeholder — **No-Go, sanción REFUSED** |
| Project Acceptance Review | Close-Out Phase | Transition, al cerrar el proyecto | Management Reviewer, STK-001, Review Coordinator | Entregables finales en su baseline | Aceptación del proyecto — pertenece a Transition |

**Cadencia del hito en esta iteración, y por qué no hubo iteración sin revisión.** Elaboración It-1 recorrió su gate completo: plan revisado y aceptado al abrir, PRA en el punto medio, criterios de salida verificados antes de cerrar, revisión de código sobre el PR del incremento, y las tres lentes de hito sobre el mismo baseline. La auto-iteración que este veredicto abre no es un evento nuevo: es el rework de la fase, y vuelve a pasar por el mismo gate con las mismas lentes.

**Lo que esta lente no juzga, y por qué.** No rejuzga la arquitectura, el diseño, la especificación de casos de uso ni el código: cada uno tiene su lente y sus hallazgos constan con su dueño. La Iteration Assessment no se juzga desde aquí: su dueño la escribe en el punto de contacto posterior a esta revisión y su estado no es condición de la puerta. La pregunta fuera de ciclo sobre el día sin salida sigue fuera por decisión del stakeholder y esta revisión no la reabre.

### Code Reviewer lens
<!-- review: Elaboration I2 -->

Revisión de código del prototipo arquitectónico de Elaboración iteración 2, sobre el único pull request abierto del proyecto. El prototipo es código de producción evolutivo —no es desechable y pasa por la misma compuerta que una entrega de Construction— porque es el árbol sobre el que se apoya la línea base de arquitectura.

| Elemento | Qué se revisó |
|---|---|
| Pull request | #1 — `feature/E1-R005` → `iteration/E1`, Prototipo arquitectónico E1 |
| Commit revisado | `26504f3e64ec17b9a8ea4c30f6c2d1379cfec589` |
| CI | Ejecución `47315463973` sobre `.github/workflows/ci.yml`, conclusión success |
| Árbol | 117 entradas: 55 bajo `src/`, 12 bajo `tests/`, más `.github/` y `docs/` |
| Artefactos contra los que se contrasta | Software Architecture Document (vista de implementación, vista de despliegue, mecanismos), Design Model (INT-001 a INT-011, CLS-008, tokens de «Patrones de interfaz»), Iteration Plan (plan fino, criterios E1 a E15, tabla «Construction baselined») |
| Reglas invocadas | `docs/CONTRIBUTING.md`, sobre todo las secciones 4.1 a 4.10 y la comprobación 5, que es el checklist de esta revisión |
| Alcance declarado | FR-001 a FR-012, NFR-001 a NFR-003, CON-001 a CON-023, AC-001 a AC-005 |

**Checklist aplicado, y de dónde sale.** La comprobación 5 de `CONTRIBUTING.md` enumera once puntos y es el checklist de esta lente; se evalúan los once y cada hallazgo cita el punto que incumple. Los cinco primeros son de conformidad con el diseño y las reglas de dependencia; el sexto y el séptimo de dato y auditoría; el octavo de esquema; el noveno de capa visual; el décimo de CI; el undécimo de respaldo de lo que la entrega afirma. Se añade la cobertura de prueba de 4.10 —caja negra y caja blanca sobre cada rama— porque el criterio E2 del plan la exige para esta iteración.

**Método, y por qué importa en una iteración de corrección.** Cada hallazgo previo se resolvió leyendo el fichero que nombraba y comprobando la corrección en su contenido, no aceptando el comentario que la anuncia. Tres casos lo justifican: `ServicioDeIdentidad` declara en su comentario de clase que la audiencia se valida y la línea siguiente la desactiva; `Fichajes.cshtml.cs` declara su propio residuo de conformidad en un `<para>`; y el Iteration Plan registra el cierre de claves que el árbol no ha cerrado. Un cierre leído del texto del propio artefacto habría dado los tres por buenos.

**Lo que esta revisión no evalúa.** No emite veredicto de hito ni de fase —eso es del ReviewCoordinator y del stakeholder—, no sustituye la ejecución de la prueba —eso es del Tester, y `SS-R-09` prohíbe sustituirla por una lectura del código—, y no juzga los hallazgos de las otras tres lentes, que constan con su clave y su dueño en este mismo documento.

```plantuml
@startuml
title Alcance de la revision - que se leyo y que queda fuera de esta lente
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Leido y contrastado por esta lente" {
  class "PR #1 diff y arbol completo\n117 entradas" as L1
  class "Software Architecture Document\nvista de implementacion, despliegue, mecanismos" as L2
  class "Design Model\nINT-001 a INT-011, CLS-008, tokens de interfaz" as L3
  class "Iteration Plan\nplan fino, E1 a E15, Construction baselined" as L4
  class "CONTRIBUTING.md\nsecciones 4.1 a 4.10 y comprobacion 5" as L5
  class "Codigo entregado\n14 ficheros leidos linea por linea" as L6
}

package "Fuera de esta lente" {
  class "Veredicto de hito LCA\nReviewCoordinator y stakeholder" as O1
  class "Ejecucion de la prueba\nTester y Test Evaluation Summary" as O2
  class "Hallazgos de las otras tres lentes\nReviewer, Business, Management" as O3
}

L1 --> L6
L5 --> L6 : el checklist que se aplica
L2 --> L6 : la vista que el grafo debe implementar
L3 --> L6 : las firmas y los tokens
L4 --> L6 : la frontera de iteracion

note right of O2
  SS-R-09 prohibe sustituir la ejecucion por
  una lectura del codigo. Esta revision no lo
  hace: no afirma que el incremento funcione,
  solo que el codigo cumple o no las reglas.
end note

note bottom of L6
  Cada cierre se comprobo en el fichero que el
  hallazgo nombraba, no en el comentario que
  anuncia la correccion. Tres artefactos de esta
  entrega declaran un cierre que su contenido
  desmiente.
end note
@enduml

## Findings
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**0 Critical · 3 Major · 4 Minor · 0 Info abiertos de esta lente al cerrar la iteración.** Siete claves nuevas. Una clave anterior, `Test Evaluation Summary#F2`, se inspeccionó en esta pasada, no se cerró y se re-registra bajo su propia clave.

```plantuml
@startuml
title Distribucion de defectos - lente tecnica, Elaboracion iteracion 1 (LCA), severidad x artefacto
skinparam shadowing false
skinparam packageStyle rectangle
skinparam objectBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

object "CRITICAL 0" as CRI
object "MAJOR 3" as MAJ
object "MINOR 4" as MIN

object "Use-Case Model\nF2 · Major\ntrace-gap" as A1
object "Design Model\nF1 · Major\ntrace-gap" as A2
object "Implementation Model\nF1 · Major\nexit-criterion-unmet" as A3

object "Risk List\nF1 · Minor\ncontained-defect" as B1
object "Software Architecture Document\nF6 · Minor\ncontained-defect" as B2
object "Test Evaluation Summary\nF2 · Minor · persiste\ncontained-defect" as B3
object "Test Case\nF1 · Minor\ncontained-defect" as B4

object "SIN HALLAZGO DE ESTA LENTE" as CLEAN {
  Supplementary Specification
  Vision
  Change Request
  Development Case
  Iteration Plan
}

CRI --> MAJ : ninguno escala\nal stakeholder
MAJ --> A1
MAJ --> A2
MAJ --> A3
MIN --> B1
MIN --> B2
MIN --> B3
MIN --> B4

note right of A1
  Nueve aristas Realizes de COMP-005 y
  COMP-006 siguen SUSPECT al cierre de
  la fase. El documento solo confirmo
  las cuatro de COMP-004.
end note

note right of A2
  La fila INT-011 declara tres origenes y
  el arbol lleva uno: faltan CON-006 y
  CON-012.
end note

note right of A3
  PR #1 en CHANGES_REQUESTED, iteration/E1
  sin ejecucion de CI, prueba bloqueada y
  CR #4 blocker abierta.
end note

note left of B1
  El recuento por banda dice 4 Significant
  donde la tabla y la escala dan 5 (R009).
end note

note left of B2
  Las dos tablas de riesgo enumeran ocho;
  el Risk List registra diez.
end note

note left of B3
  Persiste una frase que relata la
  correccion anterior del propio documento.
end note

note left of B4
  AC-001 no tiene ninguna arista Tests en
  el arbol; los otros cuatro AC si.
end note

note bottom of CLEAN
  Un artefacto limpio desde una lente no
  emite hallazgo: no consta por omision
  sino por ausencia de defecto.
end note
@enduml
```

**Los tres Major, en una frase cada uno.** `Use-Case Model#F2` — trece aristas `Realizes` llevan marca de sospecha al cierre de la fase y el documento sólo confirma las cuatro de COMP-004, así que nueve especificaciones de caso de uso afirman un comportamiento de componente que su dueño no ha revisado contra la versión de hoy. `Design Model#F1` — la fila `INT-011` de la tabla de traza declara tres orígenes y el árbol lleva uno. `Implementation Model#F1` — el incremento de la fase no se ejecuta, no se ha integrado y no se ha probado, y lleva un `severity:blocker` abierto.

**Los cuatro Minor, en una frase cada uno.** `Risk List#F1` — el recuento por banda dice cuatro Significant donde la tabla y la escala dan cinco. `Software Architecture Document#F6` — sus dos tablas de riesgo enumeran ocho riesgos de los diez que el registro declara. `Test Evaluation Summary#F2` — persiste una frase que relata la corrección anterior del propio documento. `Test Case#F1` — AC-001 no tiene ninguna arista `Tests` y los otros cuatro criterios sí.

#### Use-Case Model

`Use-Case Model#F2` — Major, criterio `trace-gap`. Al cierre de Elaboración It-1, trece aristas `Realizes` llevan marca «SUSPECT → System Analyst»: las cuatro de COMP-004, las cuatro de COMP-005 y las cinco de COMP-006. El documento confirma únicamente las cuatro de COMP-004, en su sección «Confirmación de las cuatro aristas `Realizes` de COMP-004», contrastándolas caso por caso contra el contrato vigente del componente. Las nueve restantes no tienen contraste equivalente en ninguna parte del baseline.

El cambio que las movió es localizable y es de esta iteración: el Software Architecture Document añade la arista `NFR-003 → COMP-005` —porque al enumerar en Quality las cinco rutas auditadas quedó a la vista que COMP-005 ejecuta tres de ellas y su derivación faltaba desde Inception— y el Design Model fija en `CLS-027`, `CLS-028` y `CLS-029` las dos formas de auditoría y la firma que impide escribir valor anterior donde NFR-003 no lo pide. Eso cambia lo que COMP-005 y COMP-006 hacen respecto de lo declarado en Inception, y deja nueve especificaciones afirmando un comportamiento que nadie contrastó contra la versión de hoy.

La comprobación de cierre es en el grafo y no en la frase: `model_query_traces(COMP-005, upstream)` y `model_query_traces(COMP-006, upstream)` deben devolver sus aristas `Realizes` sin marca. La remediación está en el hallazgo, con el contraste concreto que cada una de las nueve exige. Dueño: System Analyst. **Retiene la puerta.**

#### Design Model

`Design Model#F1` — Major, criterio `trace-gap`. La fila `INT-011` de la tabla «Traceability» declara tres orígenes —CON-006, CON-012 y CON-013— y el árbol lleva uno. `model_query_traces(INT-011, both)` devuelve dos aristas: la implementación en `src/Portal.Directory/IAtributosDeDirectorio.cs` y `CON-013 → INT-011`. Faltan `CON-006 → INT-011` y `CON-012 → INT-011`.

Las dos que faltan no son las menos importantes: son las que sostienen la razón de existir del puerto. CON-006 fija que el directorio se lee de AD por LDAP y que Keycloak no es un directorio que consultar; CON-012 fija que el dato se lee bajo demanda y nunca se copia, de modo que el portal guarda únicamente «id de AD → categoría». INT-011 es exactamente la frontera que hace posible esa segunda propiedad: el puerto devuelve atributos de AD y no fichas, y por eso el portal no tiene tabla de empleados. Con las dos aristas ausentes, quien recorra la traza para responder «¿qué elemento hace verificable que no hay copia local del empleado?» no encuentra el puerto.

La comprobación está acotada y el resto de la tabla se sostiene: la misma llamada sobre INT-005, INT-009 y CLS-047 devuelve sus filas declaradas. Dueño: Designer. **Retiene la puerta.**

**Lo que este documento sí sostiene, y es lo que un Design Model de Elaboración tiene que sostener.** Cuatro casos de uso gobiernan el análisis y los otros seis no añaden clases. Las veintitrés clases de análisis tienen correspondencia declarada con las cuarenta y siete de diseño, y ninguna desaparece entre modelos. Los ocho mecanismos de la arquitectura se resuelven a una clase concreta y a una restricción de esquema: la idempotencia en `CLS-032` con su índice único, el instante en `DateTimeOffset` más `CLS-014`, la auditoría en dos tipos con dos operaciones y sin campos anulables, la proyección sin copia en `CLS-017` y `CLS-019`, el banner único en el índice parcial de `CLS-037`, la persistencia transaccional en `CLS-031`, los dos niveles en `CLS-009` y `CLS-007`, y la exportación en `CLS-015`. La tabla de módulos del SAD se respeta: `Portal.Contracts` queda hoja y las cinco interfaces de persistencia viven en `Portal.Persistence`, con la razón de por qué no pueden vivir en el paquete de contratos escrita y correcta. El único `DateTimeOffset` que baja a la base baja a `timestamptz`, y la columna `fecha_local` denormalizada está justificada por una razón verificable —`date_trunc` con zona es `STABLE` y no `IMMUTABLE`, así que no se puede indexar— y con su condición de mantenimiento explícita.

**Y lo que el esquema sostiene que ninguna prosa puede sostener.** «Como mucho un banner» y «un reintento no crea una segunda marca» se cumplen por índice único en la base y no por una comprobación en la pantalla, que es la diferencia entre una propiedad y una intención. La nota de que `InsertarSiNoExisteAsync` debe usar `ON CONFLICT DO NOTHING` sin designar la restricción —porque designar la de la clave convertiría un doble clic en una violación no atrapada en la operación con umbral de un segundo— es el tipo de consecuencia que un Implementer no puede deducir del esquema y que aquí está escrita.

#### Software Architecture Document

`Software Architecture Document#F6` — Minor, criterio `contained-defect`. Sus dos tablas de riesgo, «Los dos riesgos que esta iteración retira» y «Los riesgos que esta iteración NO retira», enumeran ocho riesgos y el Risk List registra diez. Faltan R009 y R010, que son los dos que esta fase ha levantado y los dos cuyo propietario es la disciplina que esta arquitectura gobierna.

La omisión no es simétrica. R009 —el arnés de prueba no está en pie, Significant, propietario el Integrator— es el único riesgo Significant cuyo disparo esta iteración ha observado de hecho: la prueba de arquitectura no se ejecutó porque el proyecto de prueba, el emisor OIDC de prueba y el directorio de prueba no existen en el árbol integrado. Un lector del SAD recibe un cuadro de riesgo en el que el riesgo que ha detenido el incremento de la fase no aparece, y en el que la arquitectura declara retirados R006 y R007 por decisión estructural sin que el cuadro mencione que la prueba que debía demostrarlo está bloqueada. Es la tercera vez en dos fases que una tabla derivada deja de coincidir con un registro ajeno cuando éste cambia. Dueño: Software Architect. No retiene la puerta.

**El Major `F5` de Inception se verificó cerrado contra el contenido, no contra el texto del cierre.** La fila «Operación de fichar» de Size and Performance describe ahora «un POST, una transacción inducida por la clave de idempotencia y una sola escritura, la marca, con un índice único que resuelve el reintento sin una segunda pasada», y el barrido que la recomendación pedía está hecho: la fila de Rendimiento de Quality dice «un POST, una transacción y una sola escritura: la marca», la celda de atomicidad acota la atomicidad a las rutas auditadas y declara que el fichaje del empleado no entra en esa táctica, y el párrafo y el diagrama que siguen a la tabla enuncian la misma decisión. Ninguna línea del documento atribuye ya a la ruta de fichar una escritura en COMP-006.

**Las cuatro claves anteriores de esta lente se leyeron contra el contenido persistido y se sostienen.** `F1` (NFR-002 con dos aristas, repartido entre el parque de Infraestructura y las dos propiedades del portal) — el grafo devuelve hoy `NFR-002 → COMP-001` y `NFR-002 → COMP-006`, y la subsección que declara el reparto está en el documento. `F2` (el identificador inventado `COMP-303`) — no sobrevive ningún identificador de tres dígitos que no sea de las familias del catálogo. `F3` (la columna «Iteración propuesta» que contradecía el Iteration Plan) — la tabla de Use-Case View tiene las columnas Orden / Caso de uso / Qué decide / Riesgos, y remite la iteración a su dueño. `F4` (la escritura de auditoría por pulsación en el diagrama de UC-001) — el diagrama no tiene participante AUD y la decisión está declarada.

**Los siete subsistemas mapean a casos de uso y no a capas.** COMP-001 a COMP-006 realizan UC-001 a UC-010, y los dos que no realizan ninguno —COMP-001 y COMP-002— declaran en su razón de existir la restricción que los justifica. Ese es el criterio que el proceso nombra y se cumple en la tabla y en el grafo.

#### Test Evaluation Summary

`Test Evaluation Summary#F2` — Minor, criterio `contained-defect`, **persiste**. De las tres cosas que su recomendación ordenaba retirar, dos están hechas: el recuento del ledger desapareció y la sección «La fila que cambió, y por qué» está retitulada por la propiedad que enuncia. Lo que no está hecho es la tercera: la recomendación nombraba expresamente «Las otras catorce filas no se mueven» entre las oraciones a suprimir, y su equivalente sigue en el documento como «Las otras catorce filas se sostienen sin cambio». Sigue siendo un relato de su propia edición —afirma que las demás filas no cambiaron respecto de una versión anterior del documento, que es historia del artefacto y no su verdad actual—. No lo consume ningún rol para construir y ningún criterio de salida depende de ello, así que sigue siendo Minor y no retiene la puerta. Dueño: Test Manager.

**Lo que el documento hace bien y conviene que no se pierda en la corrección.** Su veredicto es «Misión no cumplida» y lo funda en tres hechos comprobados del entorno, no heredados: la rama de integración no registra ninguna ejecución de CI, el árbol integrado es el de `main`, y un verde sobre `main` no es evidencia de ejecución porque el trabajo `Pruebas` termina con éxito sin ejecutar prueba alguna al no haber proyecto bajo `tests/`. Declara que no existe ninguna prueba automatizada de la que extraer una tasa y que «una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia». Y enumera las cuatro piezas del arnés que faltan con su dueño y el escenario que desbloquea cada una. Un informe que compensara la ausencia con una cifra sería el defecto; éste no lo hace.

#### Risk List

`Risk List#F1` — Minor, criterio `contained-defect`. Dos frases de recuento contradicen la escala que el propio documento reproduce y la fila de registro que resumen. La frase de distribución dice «4 Significant (R001, R003, R004, R005) y 4 Moderate (R002, R008, R009, R010)» y el campo Status de Document Control dice «seis vigentes de magnitud Significant y dos Moderate». Contadas sobre la tabla y contra la escala reproducida —Significant 9–12—, cinco vigentes son Significant: R001 9, R003 12, R004 12, R005 9 y **R009 9**, que la fila del registro marca Significant y cuya sección razona «exposición 9». Y tres son Moderate: R002 6, R008 6 y R010 8.

El desacuerdo se concentra en R009, que es precisamente el riesgo cuyo disparo esta iteración ha observado. La magnitud decide si la aceptación la concede el stakeholder y si el riesgo retiene el hito, así que un recuento equivocado impide saber cuánta exposición Significant queda viva al cierre de la fase. No retiene la puerta: la fila operativa y el razonamiento de R009 son correctos y coinciden con la escala, de modo que la clasificación que otro rol consume es la buena. Dueño: Project Manager.

**El resto del registro se sostiene.** Ocho bandas recalculadas una a una son el producto probabilidad × impacto y ninguna magnitud se elige. R001 y R002 conservan identificador, magnitud y la concesión de STK-001 tal como se declararon. Las dos evitaciones que nombran etapa —R006 y R007 en Designer — Design Model— señalan el sitio donde la causa se elimina y no un documento ni una reunión. R009 y R010 se evitan y no se aceptan, con la razón escrita de por qué un riesgo que el equipo puede eliminar no se acepta. La escala se reproduce para que se pueda auditar sin abrir otra fuente y remite el total de iteraciones a su dueño, el roadmap del Iteration Plan, de modo que no envejece cuando el plan ajusta su roadmap.

#### Test Case

`Test Case#F1` — Minor, criterio `contained-defect`. De los cinco criterios de aceptación declarados, cuatro llevan al menos una arista `Tests` en el árbol —AC-002 por TC-036, AC-003 por TC-021, AC-004 por TC-055 y AC-005 por TC-004 a TC-008— y AC-001 no lleva ninguna: `model_query_traces(AC-001, downstream)` no devuelve nada y la tabla de trazabilidad no lo nombra en ninguna de sus cincuenta y siete filas.

La ausencia no es una decisión razonada: para TC-053, TC-054, TC-056 y TC-057 hay un párrafo que justifica por qué trazan a un requisito y no a un caso de uso, y para AC-001 no hay ninguno. Y es el criterio que más importa: «un empleado puede fichar entrada y salida sin ayuda de RRHH ni del equipo de desarrollo», el criterio del caso de uso central de la fase. La cobertura de fondo existe —TC-001 a TC-011 ejercen UC-001 y el Test Evaluation Summary nombra el método de evidencia de AC-001— así que el defecto no es que falte el escenario sino que la arista no está registrada. Dueño: Test Designer. No retiene la puerta.

**Lo que el catálogo hace bien.** Cincuenta y siete casos con su `Traces From` poblado. Las cuatro propiedades de AC-005 se prueban por separado, como `SS-R-09` exige, y no en un solo escenario compuesto. Los dos grupos de auditoría de NFR-003 tienen casos distintos, de modo que rellenar valor anterior donde no toca sea un fallo visible y no una comodidad. Y las cinco filas transversales están justificadas en lugar de forzadas a un `UC-NNN` inventado.

#### Supplementary Specification, Vision, Change Request, Development Case e Iteration Plan

Sin defecto de esta lente, y el silencio es el resultado, no una omisión.

**Supplementary Specification.** Los tres NFR declarados quedan medibles sin que se invente ninguna cifra: NFR-001 con sus dos umbrales y sus dos puntos de medida, y con el reintento excluido del umbral de un segundo por `SS-P-06` porque dura hasta cinco minutos por decisión declarada; NFR-002 repartido entre la ventana del parque —de Infraestructura— y las dos propiedades del portal, sin objetivo de recuperación; NFR-003 con sus cinco rutas y los dos campos que sólo la corrección de un fichaje lleva. `SS-U-13` es la regla que más valor tiene de todo el documento: un estado vacío por red caída y uno por ausencia real no pueden compartir apariencia, porque el actor lee «no hay compañeros» y `AC-003` falla por una razón que no está en la pantalla. `SS-U-15` es el techo de accesibilidad que el stakeholder fijó —cuatro propiedades y ningún nivel de conformidad formal— y está redactado como techo de verificación y no como mínimo, que es lo que evita que un rol abra hallazgos por criterios que nadie declaró. `SS-U-14` resuelve el conflicto entre el diseño obligatorio y la regla declarada repartiendo la autoridad por materia, y la hace verificable con un caso concreto.

**Vision.** Cubre los doce requisitos declarados y las cinco reglas de negocio sin añadir alcance. BG-001 se declara no verificable porque el stakeholder declara a la vez el 50 % y la ausencia de línea base sobre la que medirlo: inventar la línea base habría sido el defecto y no lo hace. La pregunta fuera de ciclo se deja fuera sin convertirla en requisito, y las exclusiones se reproducen sin tratarlas como huecos.

**Change Request.** El ledger es correcto en lo que más importa: la severidad la declara quien abre la issue y la prioridad la asigna sólo el CCM, como dos ejes que nunca se derivan uno del otro, y las cuatro `priority:high` se justifican una a una por el criterio de salida que cada una bloquea. La guarda de arquitectura funciona: CR #4 es `severity:blocker` con `impact:architectural` y queda aparcada con `needs-architect-review` sin `cr:approved`, con `assigned:software-architect` para que el único rol que puede desbloquearla la vea. La distinción entre «mecanismo ausente» —arquitectónico, porque quién lo construye y dónde vive es una decisión que nadie tomó— y «mecanismo presente cuyo comportamiento no cumple una decisión ya tomada» —local, porque no hay nada que decidir— es la que hace que las cuatro aprobadas y la aparcada estén cada una donde le corresponde. Y el ledger no cierra ninguna CR al aprobarla: `SS-R-09` prohíbe verificar leyendo el código, no hay ninguna fusión, y el ledger lo dice en lugar de dar por corregido lo que nadie corrigió.

**Development Case.** Declara sólo deltas y ninguno redefine la línea base: los dieciséis CORE con su propietario, ninguna propiedad reasignada, ningún artefacto fuera del universo CORE + OPTIONAL, ninguna intensidad desviada de la matriz canónica, y los dos roles sin trabajo con su veredicto fundado en hechos del alcance declarado. La reevaluación de los seis OPTIONAL no hereda el veredicto de Inception: recomputa el recuento de entidades del Data Model sobre el Design Model persistido —cinco de doce— en lugar de arrastrar una cifra de la fase anterior, y deja comprometida esa recomposición para la iteración siguiente porque es el único disparador que el trabajo pendiente puede mover. La decisión de que el Database Designer trabaje sin artefacto propio, con la distinción explícita entre «rol sin trabajo» y «rol cuyo artefacto es una sección de un CORE ajeno», es correcta y está fundada.

**Iteration Plan.** Un solo roadmap y un solo plan fino. Cada clave abierta del ledger tiene ítem de trabajo y criterio de salida, y la preservación se enuncia como propiedad del propio plan —«lo preservado se declara por ausencia de defecto que lo alcance, no por lectura del ledger»— que es lo que la corrige de raíz. El incremento de la fase está bien elegido: la arquitectura ejecutándose contra los sustitutos sosteniendo los tres casos de uso que deciden la estructura, con la prueba corriendo en la CI. O4 hereda los dos Minor de Inception con su dueño y su orden. Y lo que ninguna iteración añadida compra está escrito: compran el trabajo que cada revisión registra y una nueva solicitud de sanción, no alcance.

#### Iteration Assessment

No se juzga desde esta lente. Su dueño la escribe en el punto de contacto posterior a esta revisión y su estado no es defecto ni condición de la puerta. Esta revisión no le exige describir la iteración que revisa.

### Management Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**1 Major y 2 Minor nuevos de esta lente. 0 Critical, y la ausencia de Critical es una afirmación verificable: ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos queda abierta desde aquí.**

```plantuml
@startuml
title Distribucion de defectos - lente de gestion, LCA Elaboracion iteracion 1, severidad x artefacto
skinparam shadowing false
skinparam packageStyle rectangle
skinparam objectBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

object "CRITICAL 0" as CRI
object "MAJOR 1" as MAJ
object "MINOR 2" as MIN

object "Iteration Plan\nF3 · Major\ndos listas de criterios de LCA" as A1

object "Iteration Plan\nF4 · Minor\nancla de gasto sumada dos veces" as B1
object "Risk List\nF3 · Minor\nR009 con disparo observado sin registrar" as B2

object "SIN HALLAZGO DE ESTA LENTE" as CLEAN {
  Software Architecture Document
  Development Case
  Vision
  Use-Case Model
  Supplementary Specification
  Change Request
  Test Evaluation Summary
}

CRI --> MAJ : ninguno escala\nal stakeholder
MAJ --> A1
MIN --> B1
MIN --> B2
A1 --> CLEAN : el defecto esta en el plan,\nno en los documentos que verifica

note right of A1
  El plan declara cinco criterios de LCA y el SAD seis.
  Dos de los seis no tienen item ni condicion en ninguno:
  credibilidad del plan de Construction, y gasto real
  frente al planificado.
end note

note left of B1
  19 141 612 + 13 728 122 = 32 869 734: la aritmetica es
  correcta, la lectura no. Son dos registros de la misma
  fase, no dos iteraciones.
end note

note left of B2
  Su senal de disparo se cumplio: la prueba no se
  ejecuto por falta de las tres piezas del arnes.
  El registro la sigue describiendo en futuro.
end note

note bottom of CLEAN
  Un artefacto limpio desde una lente no emite
  hallazgo: consta por ausencia de defecto, no por
  omision.
end note
@enduml
```

#### Iteration Plan

`Iteration Plan#F3` — Major, criterio `consumed-defect`. El plan declara cinco criterios de salida de LCA y el Software Architecture Document declara seis, y los dos que el SAD atribuye expresamente al plan y a la evaluación no existen en ninguno de los dos artefactos como criterio verificable: **credibilidad del plan de construcción** y **gasto real frente al planificado aceptable**. Los conjuntos coinciden en un solo criterio. El segundo de los huérfanos lo nombra el propio SAD remitiéndolo al Iteration Assessment, que está en estado Inception y no cubre esta fase.

El defecto no es de redacción y no es de alcance. Quien lea el plan para saber qué falta para el LCA —el stakeholder al responder la solicitud de sanción, el ReviewCoordinator al consolidar el veredicto— recibe una lista incompleta y no puede distinguir un criterio cumplido de un criterio que nadie declaró. Y un criterio de hito sin dueño ni ítem es un criterio que no se verificará: el gasto real frente al planificado es justamente el dato con el que el stakeholder decide si el remedio de otra iteración es sostenible bajo CON-009, que prohíbe al equipo fijar un tope pero no le prohíbe informar de lo gastado. Dueño: Project Manager. **Retiene la puerta.**

`Iteration Plan#F4` — Minor, criterio `contained-defect`. El ancla de gasto suma dos registros de la **misma** fase cerrada y presenta el resultado como lo que Inception costó en cuatro iteraciones: «la cifra total sale de los 32 869 734 tokens medidos de Inception» y «la fase cerrada costo 32 869 734 tokens y 59 min de trabajo de agente en dos registros de 33 y 26 min». La aritmética es correcta; la lectura no. El marco de medición lleva un registro por fase cerrada y no por iteración, de modo que sumar dos registros de la misma fase cuenta la misma fase dos veces, y el pronóstico de esta iteración se presenta como anclado en esa suma. No gobierna ninguna puerta —CON-009 prohíbe fijar un tope y el plan declara expresamente que la cifra no lo es—, y por eso no retiene nada; pero afecta a la honestidad del dato que se le da al stakeholder, que es materia de esta lente. Dueño: Project Manager.

**Lo que el plan sí sostiene.** Los veintiún ítems del plan fino corresponden etapa por etapa a las etapas que el proceso ejecuta en Elaboración, y las dos ausencias son las correctas: Business Modeling por `business-process-led = false` y Capsule Designer por `real-time-system = false`. La puerta humana de CON-015 no aparece ni como etapa ni como recurso, y el plan lo declara: «no es trabajo del equipo». Ningún ítem lleva tamaño, el «1 day» de los diagramas se declara unidad de trazado del motor y no duración, y ningún pronóstico se presenta como tope ni como fecha. El objetivo O1 identifica correctamente el incremento de la fase como la arquitectura ejecutándose contra los sustitutos, y O2 nombra el arnés como condición de verificabilidad antes de que el Tester intente nada. La distinción entre «ejercido» y «retirado» que la lente de gestión exigió en Inception se conserva: la tabla riesgo por riesgo declara que ninguno de los cuatro Significant se retira en esta iteración. Y el plan no declara el hito: sitúa la solicitud de sanción de LCA en Elaboración It-2, que es el reparto correcto de una fase de dos iteraciones.

#### Risk List

`Risk List#F3` — Minor, criterio `contained-defect`. El registro describe el tratamiento de R009 en futuro cuando su señal de disparo ya se ha cumplido, y no lo anota. La señal que el propio registro define —«la CI compila un árbol sin proyecto de prueba, o el emisor OIDC de prueba o el directorio de prueba no responden»— se cumplió: el Test Evaluation Summary declara la prueba bloqueada precisamente por esas tres piezas. El registro mantiene R009 con estrategia «Evitar» y una evitación redactada como plan —«la etapa Integrator — Architecture Build de esta iteración levanta las tres piezas que hoy faltan»—, sin anotar que la evitación no se produjo, que la contingencia se activó y que la probabilidad sigue en 3 pese a que el hecho ya no es probable sino observado. La consecuencia es que quien lea el registro para saber cuánta exposición Significant queda viva al cierre recibe un R009 descrito como contenido por una evitación prevista, cuando es el único riesgo del registro cuyo disparo el proyecto ha observado. La magnitud calculada no cambia y la clasificación que otro rol consume es la correcta, así que no retiene la puerta. Dueño: Project Manager.

**Lo que el registro sí sostiene, y es lo que un registro de esta fase tiene que sostener.** Diez bandas recalculadas una a una son el producto probabilidad × impacto y ninguna magnitud se elige. El retiro de R006 y R007 cita la sección del SAD que eliminó la causa y la clase del Design Model que la implementa, y el retiro se sostiene: la decisión es estructural y se verifica leyendo el esquema. Los cuatro Significant aceptados llevan la concesión de STK-001 con su condición, y la concesión declara expresamente que no cubre R009 ni R010 porque el equipo los evita —que es la distinción correcta entre aceptar y evitar—. R003 se acota con techo de 14 días, sin estimación y sin fecha proyectada, que es lo único que un riesgo de cola humana admite. R009 y R010 nacen de hechos de esta fase y no se heredan, con la razón escrita. Y el registro no incluye la disponibilidad, configuración ni propiedad de Keycloak y de AD, como CON-016 exige.

```plantuml
@startuml
title Ficha de R009 - lo que el registro declara frente a lo que la iteracion observo
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Lo que el Risk List declara hoy" {
  class "R009 — el arnes de prueba no esta en pie" as RR {
    probabilidad : 3
    impacto : 3
    exposicion : 9
    magnitud : Significant
    estrategia : Evitar
    dueno : Integrator
  }
  class "Evitacion, en futuro" as EV {
    texto : la etapa Integrator - Architecture Build
    texto2 : de esta iteracion levanta las tres piezas
  }
  class "Contingencia" as CO {
    texto : declarar la prueba bloqueada
    texto2 : y escalar en el mismo turno
  }
}

package "Lo que la iteracion observo" {
  class "Senal de disparo cumplida" as OB {
    hecho : la rama de integracion no registra CI
    hecho2 : no hay proyecto bajo tests/
    hecho3 : emisor OIDC y directorio de prueba ausentes
    fuente : Test Evaluation Summary
  }
}

RR --> EV
RR --> CO
OB ..> EV : la evitacion NO se produjo
OB ..> CO : la contingencia SI se aplico

note bottom of OB
  La prueba no se sustituyo por una lectura del codigo:
  eso, el registro lo acierta. Lo que falta es anotar que
  el disparo ocurrio y recalcular sobre el hecho.
end note

note bottom of CO
  Que la contingencia se aplicara bien no convierte el
  riesgo en contenido: significa que el registro debe
  decirlo en ese estado, no en el previsto.
end note
@enduml
```

#### Software Architecture Document

Sin defecto nuevo de esta lente, y la ausencia es el resultado de una comprobación. La clave propia de Inception, `Software Architecture Document#F1` —la fila «Atomicidad de acción y rastro» de la tabla «Quality», que enumeraba seis rutas auditadas donde NFR-003 nombra cinco—, se cierra en esta pasada contra el contenido persistido: la celda dice ahora «En las cinco rutas auditadas las dos escrituras van en la misma transacción», y el recuento se comprobó además en los otros dos sitios donde el documento cuenta rutas —la tabla «Las cinco rutas auditadas, nombradas una a una», con cinco filas, y la nota del diagrama «Escrituras por ruta», con esas mismas cinco—. La corrección es de contenido y no toca la decisión: ADR-004 sigue excluyendo el fichaje del empleado de las rutas auditadas y el reparto de NFR-002 entre sus dos mitades no cambió.

**Lo que esta lente confirma del documento, porque es materia de gestión.** Las cinco vistas 4+1 están dibujadas y ninguna queda en prosa. Los seis subsistemas no cambiaron de identificador desde Inception, y el documento declara esa permanencia como la prueba de la descomposición. Las cinco interfaces pasaron de nombre a firma, que es lo que el Designer y el Implementer necesitan. R006 y R007 constan retirados con la sección que eliminó su causa. Y el documento declara en su primera sección que no cierra el hito, que es la postura correcta: un SAD que se declarara baselined con la prueba bloqueada sería el defecto.

**Lo que el documento no sostiene, y no es un defecto suyo.** Su sección «Estado de los criterios del hito, desde la arquitectura» es la lista más completa de criterios de LCA que hay en el proyecto, y por eso esta revisión verifica contra ella. Que el plan tenga otra lista distinta es defecto del plan, y consta arriba como `Iteration Plan#F3` con su dueño. Esta lente no lo registra contra el SAD: registrarlo en los dos artefactos contaría dos veces el mismo defecto.

#### Development Case

Sin defecto de esta lente. Declara sólo deltas y ninguno redefine la línea base: los dieciséis CORE con su propietario, ninguna propiedad reasignada, ningún artefacto fuera del universo CORE + OPTIONAL, ninguna intensidad desviada de la matriz canónica, y los dos roles sin trabajo con su veredicto fundado en hechos del alcance declarado. La reevaluación de los seis OPTIONAL no hereda el veredicto de Inception: recomputa el recuento de entidades del Data Model sobre el Design Model persistido en lugar de arrastrar una cifra de la fase anterior. La política de medición respeta CON-009: dos relojes separados y nunca sumados, ninguna velocidad por iteración, ningún tope de gasto.

#### Vision, Use-Case Model y Supplementary Specification

Sin defecto de esta lente, y la razón de que esta lente las mire es una sola: son los documentos contra los que se comprueba que el alcance declarado no se ha movido. Cero líneas de alcance movidas en cinco iteraciones. Los doce requisitos declarados quedan refinados por diez casos de uso. FR-011 y FR-012, que llegaron marcados `[DERIVED]`, constan confirmados por el stakeholder en su propia respuesta y ningún artefacto los trata como pendientes. La Supplementary Specification acota la accesibilidad a las cuatro propiedades de `SS-U-15` que el stakeholder fijó, sin declarar ningún nivel de conformidad formal, que es el techo correcto y no un mínimo.

#### Change Request

Sin defecto de esta lente. La severidad la declara quien abre y la prioridad la asigna sólo el CCM, como dos ejes que nunca se derivan uno del otro. La guarda de arquitectura funciona: una CR `severity:blocker` con `impact:architectural` queda aparcada sin `cr:approved` y con ejecutor nombrado. Y el ledger no cierra ninguna CR al aprobarla: la regla del proyecto prohíbe verificar leyendo el código, no hay ninguna fusión, y el ledger lo dice en lugar de dar por corregido lo que nadie corrigió. El hallazgo del Reviewer sobre el estado de la integración es de esa lente y consta con su clave y su dueño; esta lente no lo re-registra.

#### Test Evaluation Summary

Sin defecto nuevo de esta lente. El documento que esta lente necesita para juzgar el criterio que define la fase existe, es honesto y no compensa la ausencia: declara «Misión no cumplida», funda el veredicto en tres hechos comprobados del entorno —la rama de integración sin ejecución de CI, el árbol integrado sin el prototipo, y un verde sobre `main` que no es evidencia porque el trabajo de pruebas termina con éxito sin ejecutar prueba alguna—, y afirma que «una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia». Enumera las cuatro piezas del arnés que faltan con su dueño. Un informe que hubiera rellenado esa ausencia con una cifra habría sido el defecto; este no lo hace. Su Minor abierto es de otra lente y no retiene la puerta.

#### Iteration Assessment

No se juzga desde esta lente y no se le exige describir la iteración que esta revisión revisa: su dueño la escribe en el punto de contacto posterior. Su estado no es defecto ni condición de la puerta. Lo que esta lente sí registra es que **el criterio de gasto real frente al planificado no tiene hoy artefacto que lo evalúe** —el Iteration Assessment está en estado Inception— y que esa ausencia es parte de `Iteration Plan#F3`, no un defecto del Iteration Assessment.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Línea de hallazgos de la que sale este veredicto, para que sea auditable.**

`[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment, Review Record, Design Model, Test Case, Implementation Model; unread=none; open Critical=0; open Major=9; open Minor=10`

Un hallazgo cuenta como abierto si su campo `resolution` es nulo. El texto de un artefacto que dice «resuelto» no es una resolución y no se ha contado como tal.

**Ledger consolidado del hito.** Copiado de `read_artifact_findings` artefacto por artefacto, sin reclasificar severidad ni reasignar dueño. La columna «Estado» refleja el campo `resolution`.

| # | Clave | Lente | Severidad | Criterio | Artefacto | Dueño del rework | Estado |
|---|---|---|---|---|---|---|---|
| 1 | `Use-Case Model#F2` | Reviewer | Major | `trace-gap` | Use-Case Model | System Analyst | **Abierto** |
| 2 | `Design Model#F1` | Reviewer | Major | `trace-gap` | Design Model | Designer | **Abierto** |
| 3 | `Implementation Model#F1` | Reviewer | Major | `exit-criterion-unmet` | Implementation Model | Integrator · Tester | **Abierto** |
| 4 | `Implementation Model#F1` | Code Reviewer | Major | `design-divergence` | Implementation Model | Implementer | **Abierto** |
| 5 | `Implementation Model#F2` | Code Reviewer | Major | `design-divergence` | Implementation Model | Implementer | **Abierto** |
| 6 | `Implementation Model#F3` | Code Reviewer | Major | `design-divergence` | Implementation Model | Software Architect · Implementer | **Abierto** |
| 7 | `Implementation Model#F4` | Code Reviewer | Major | `design-divergence` | Implementation Model | Implementer | **Abierto** |
| 8 | `Implementation Model#F5` | Code Reviewer | Major | `untested-delivery` | Implementation Model | Implementer | **Abierto** |
| 9 | `Iteration Plan#F3` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | **Abierto** |
| 10 | `Iteration Plan#F4` | Management Reviewer | Minor | `contained-defect` | Iteration Plan | Project Manager | **Abierto** |
| 11 | `Risk List#F1` | Reviewer | Minor | `contained-defect` | Risk List | Project Manager | **Abierto** |
| 12 | `Risk List#F3` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | **Abierto** |
| 13 | `Software Architecture Document#F6` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | **Abierto** |
| 14 | `Test Evaluation Summary#F2` | Reviewer | Minor | `contained-defect` | Test Evaluation Summary | Test Manager | **Abierto** (ocurrencia 2) |
| 15 | `Test Case#F1` | Reviewer | Minor | `contained-defect` | Test Case | Test Designer | **Abierto** |
| 16 | `Implementation Model#F6` | Code Reviewer | Minor | `contained-defect` | Implementation Model | Implementer | **Abierto** |
| 17 | `Implementation Model#F7` | Code Reviewer | Minor | `contained-defect` | Implementation Model | Implementer | **Abierto** |
| 18 | `Implementation Model#F8` | Code Reviewer | Minor | `contained-defect` | Implementation Model | Implementer | **Abierto** |
| 19 | `Implementation Model#F9` | Code Reviewer | Minor | `contained-defect` | Implementation Model | Implementer · Project Manager | **Abierto** |
| 20 | `Use-Case Model#F1` | Reviewer | Major | `trace-gap` | Use-Case Model | System Analyst | Cerrado (Inception It-3) |
| 21 | `Software Architecture Document#F1` | Reviewer | Major | `trace-gap` | Software Architecture Document | Software Architect | Cerrado (Inception It-2) |
| 22 | `Software Architecture Document#F5` | Reviewer | Major | `consumed-defect` | Software Architecture Document | Software Architect | Cerrado (Inception It-4) |
| 23 | `Iteration Plan#F1` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado (Inception It-2) |
| 24 | `Iteration Plan#F2` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado (Inception It-4, ocurrencia 2) |
| 25 | `Iteration Plan#F2` | Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado (Inception It-4) |
| 26 | `Iteration Plan#F1` | Reviewer | Minor | `contained-defect` | Iteration Plan | Project Manager | Cerrado (Inception It-3) |
| 27 | `Software Architecture Document#F1` | Management Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado (Elaboración It-1) |
| 28 | `Software Architecture Document#F2` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado (Inception It-2) |
| 29 | `Software Architecture Document#F3` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado (Inception It-2) |
| 30 | `Software Architecture Document#F4` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado (Inception It-2) |
| 31 | `Risk List#F1` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | Cerrado (Inception It-2) |
| 32 | `Risk List#F2` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | Cerrado (Inception It-4) |
| 33 | `Test Evaluation Summary#F1` | Reviewer | Minor | `contained-defect` | Test Evaluation Summary | Test Manager | Cerrado (Inception It-4) |
| 34 | `Development Case#F1` | Business Reviewer | Info | `observation` | Development Case | Process Engineer | Cerrado (Inception It-4) |

Las claves 3 y 4 comparten `Implementation Model#F1` porque son hallazgos de lentes distintas sobre el mismo artefacto: el ledger está particionado por artefacto y por lente emisora, y un `#F1` de dos lentes son dos hallazgos. La clave 14 figura con ocurrencia 2 porque el defecto se re-registró bajo su clave al persistir; un defecto que persiste se re-registra, no se duplica.

```plantuml
@startuml
title Ledger consolidado del hito LCA al cerrar Elaboracion iteracion 1 — lente emisora, severidad y estado leido del campo resolution

skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Critical — 0" {
  class "Ninguna decision reservada al stakeholder\nqueda sin preguntar" as CR
}

package "Major — 9, todos abiertos" {
  class "Use-Case Model F2\nReviewer · trace-gap\nnueve aristas Realizes en sospecha" as M1
  class "Design Model F1\nReviewer · trace-gap\nINT-011 declara tres origenes, el arbol lleva uno" as M2
  class "Implementation Model F1\nReviewer · exit-criterion-unmet\nel incremento no esta integrado ni probado" as M3
  class "Implementation Model F1\nCode Reviewer · design-divergence\ngrafo de modulos contra la vista del SAD" as M4
  class "Implementation Model F2\nCode Reviewer · design-divergence\nla capa visual no implementa CON-019" as M5
  class "Implementation Model F3\nCode Reviewer · design-divergence\nnivel de permiso resuelto desde el cliente" as M6
  class "Implementation Model F4\nCode Reviewer · design-divergence\nconfiguracion y arranque" as M7
  class "Implementation Model F5\nCode Reviewer · untested-delivery\ncobertura de prueba insuficiente" as M8
  class "Iteration Plan F3\nManagement Reviewer · consumed-defect\ndos listas de criterios de LCA" as M9
}

package "Minor — 10, todos abiertos" {
  class "Software Architecture Document F6\nReviewer · tablas de riesgo incompletas" as m1
  class "Risk List F1 · Reviewer\nrecuento por banda erroneo" as m2
  class "Risk List F3 · Management Reviewer\nR009 con disparo observado sin registrar" as m3
  class "Iteration Plan F4 · Management Reviewer\nancla de gasto sumada dos veces" as m4
  class "Test Evaluation Summary F2 · Reviewer\nrelato de su propia edicion" as m5
  class "Test Case F1 · Reviewer\nAC-001 sin arista Tests" as m6
  class "Implementation Model F6 a F9\nCode Reviewer · cuatro defectos contenidos" as m7
}

package "Cerradas por su lente — 15" {
  class "Software Architecture Document F1 a F5\nF1 cerrada en Elaboracion por la lente de gestion" as C1
  class "Iteration Plan F1 y F2 de las dos lentes\ncuatro claves cerradas en Inception 2, 3 y 4" as C2
  class "Use-Case Model F1 · Risk List F1 y F2\nTest Evaluation Summary F1 · Development Case F1" as C3
}

class "ESTADO DEL HITO" as S {
  claves_totales : 34
  cerradas : 15
  abiertas_major : 9
  abiertas_minor : 10
  retienen_la_puerta : 9
  lentes_que_ejecutaron : 3 de 3
}

M1 --> S
M9 --> S
m1 --> S
m7 --> S
C1 --> S

note bottom of M6
  Primero en el orden de rework: mientras el nivel
  privilegiado se resuelva desde una cabecera que el
  cliente escribe, ninguna observacion sobre las cinco
  rutas auditadas de NFR-003 significa nada.
end note

note bottom of m5
  Unico Minor que persiste desde Inception: se
  re-registro bajo su propia clave y no se cerro.
end note

note bottom of S
  Un hallazgo cuenta como abierto si su campo
  resolution es nulo. El texto de un artefacto que
  dice resuelto no es una resolucion.
end note
@enduml
```

**Los nueve Major, en una frase cada uno, y qué artefacto construye sobre el defecto.**

| Clave | Qué está mal | Quién construye sobre ello |
|---|---|---|
| `Use-Case Model#F2` | Nueve aristas `Realizes` de COMP-005 y COMP-006 llevan marca de sospecha y el documento sólo confirma las cuatro de COMP-004 | El Test Designer de Construction It-1 hereda nueve especificaciones sobre un componente cuyo comportamiento cambió sin contraste |
| `Design Model#F1` | La fila `INT-011` declara tres orígenes y el árbol lleva uno: faltan `CON-006` y `CON-012 → INT-011` | El Implementer y el Tester que recorren la traza para saber qué hace verificable que no hay copia local del empleado no encuentran el puerto |
| `Implementation Model#F1` (Reviewer) | El incremento no está integrado, no está probado y la rama de integración no registra ejecución de CI | El stakeholder, que decide la sanción leyendo si la arquitectura se ejecutó |
| `Implementation Model#F1` (Code Reviewer) | El grafo de proyectos no implementa la vista de implementación del SAD: `Portal.Web` referencia la persistencia y los módulos de dominio, `Portal.Contracts` deja de ser hoja, `Portal.News` no existe | El Software Architect en la compuerta de arquitectura y cualquier rol que lea el grafo para saber dónde vive una frontera |
| `Implementation Model#F2` (Code Reviewer) | La capa visual no implementa el diseño obligatorio: sin `_Layout`, sin hoja de estilo, sin los tokens de «Patrones de interfaz» | El User Interface Designer y el Tester que verifica las cuatro propiedades de `SS-U-15` |
| `Implementation Model#F3` (Code Reviewer) | El mecanismo de autenticación federada no está resuelto y el sustituto toma el nivel de permiso de una cabecera que escribe el cliente | Todo rol que lea una prueba de las rutas de RRHH: con la cabecera, cualquiera alcanza el nivel privilegiado |
| `Implementation Model#F4` (Code Reviewer) | Nombres de atributo de AD literales en código y arranque que no falla con configuración obligatoria ausente | El Equipo de Infraestructura, que pone los valores reales en el despliegue y descubre el fallo en la primera búsqueda |
| `Implementation Model#F5` (Code Reviewer) | La cola de reintento vive en el `.cshtml` sin prueba, y el cliente LDAP, la auditoría y el nivel de permiso no se prueban contra su implementación real | El Tester que debe demostrar las cuatro propiedades de AC-005 por separado |
| `Iteration Plan#F3` | El plan declara cinco criterios de LCA y el SAD seis; dos de ellos no tienen ítem ni condición en ninguno | El stakeholder al responder la sanción y esta consolidación al emitir el veredicto: reciben dos listas para la misma puerta |

**Los diez Minor, agrupados por la clase de defecto que son.** Cuatro son recuentos o tablas derivadas que dejaron de coincidir con su dueño (`Risk List#F1`, `Risk List#F3`, `Software Architecture Document#F6`, `Iteration Plan#F4`); dos son traza declarada que el árbol no respalda o al revés (`Test Case#F1`, y la mitad contenida de `Design Model#F1`); uno es un documento que relata su propia edición (`Test Evaluation Summary#F2`); y cuatro son defectos contenidos en el código entregado (`Implementation Model#F6` a `F9`). Ninguno retiene la puerta por la definición del proceso: no lo consume ningún rol para construir y de ninguno depende un criterio de salida.

**Ninguno de los diecinueve hallazgos abiertos es Critical, y la razón importa.** Ninguno exige una decisión que sólo el stakeholder pueda tomar: cero líneas de alcance declarado se mueven, y ninguno toca presupuesto, seguridad en el sentido de una decisión de política, frontera de integración ni residencia de datos. La pregunta fuera de ciclo sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta consolidación no la reabre.

### Code Reviewer lens
<!-- review: Elaboration I2 -->

**4 Major y 1 Minor abiertos de esta lente. 0 Critical.** Siete de los nueve hallazgos de la pasada anterior se cierran contra el contenido; cinco quedan abiertos, y tres de ellos son nuevos: los abrió la corrección.

```plantuml
@startuml
title Distribucion de defectos - PR #1 Elaboracion iteracion 2, severidad x seccion del repositorio
skinparam shadowing false
skinparam objectBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

object "CRITICAL 0" as CRI
object "MAJOR 4" as MAJ
object "MINOR 1" as MIN

object "Portal.Identity\nF12 · Major\ndesign-divergence\nValidateAudience = false" as A
object "Portal.Web / Pages\nF11 · Major\ndesign-divergence\nFichajes.cshtml.cs nombra dominio" as B
object "Pruebas\nF5 · Major · persiste\nuntested-delivery\nadaptador LDAP sin prueba" as C
object "Iteration Plan\nF10 · Major\ndesign-divergence\nUC-010 entregado y prohibido" as D
object "docs/CONTRIBUTING.md\nF13 · Minor\ncontained-defect\ncinco atributos donde hay siete" as E

object "CERRADAS EN ESTA PASADA - 7" as CER {
  F1 grafo de modulos
  F2 capa visual CON-019
  F3 identidad federada
  F4 configuracion y arranque
  F6 reloj inyectable
  F7 conversion fuera de la vista
  F8 almacen por peticion
}

CRI --> MAJ : ninguno escala al stakeholder
MAJ --> A
MAJ --> B
MAJ --> C
MAJ --> D
MIN --> E
CER --> MAJ : la correccion de esta iteracion\nprodujo tres de los cuatro

note right of A
  El mas grave: un token del mismo emisor
  emitido para otro cliente del realm se
  acepta aqui. Con el grupo portal-rrhh,
  nivel RRHH y con el UC-008, 009 y 010.
  Es CR #4 abierta por otra puerta.
end note

note right of B
  La regla 1 del SAD se endurecio y el page
  model la incumple en tres puntos. La causa
  es una contradiccion dentro del SAD, no un
  descuido del Implementer.
end note

note right of D
  El plan asigna UC-010 a Construction It-1
  y su criterio E13 lo prohibe aqui. El codigo
  esta en el arbol y es correcto.
end note
@enduml
```

```plantuml
@startuml
title Matriz de conformidad - PR #1, los once puntos de la comprobacion 5 de CONTRIBUTING contra el arbol entregado
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "PASS - 6" {
  class "5.4 Sin valor real en codigo\nmarcadores de CON-014 en appsettings" as P4 {
    resultado : PASS
  }
  class "5.6 Sin copia del empleado, sin escritura en AD\nsolo id de AD -> categoria" as P6 {
    resultado : PASS
  }
  class "5.7 Las dos formas de auditoria separadas\npruebas de las cinco rutas, caso negativo incluido" as P7 {
    resultado : PASS
  }
  class "5.10 Build y pruebas en verde\nrun 47315463973 sobre 26504f3" as P10 {
    resultado : PASS
  }
  class "5.5 Instante del cliente e idempotencia\nReintentoDeFichaje con sus cuatro propiedades" as P5 {
    resultado : PASS
  }
  class "Traza UC-NNN en la entrega\nFR-011 y AC-005 citados en codigo y pruebas" as PT {
    resultado : PASS
  }
}

package "FAIL - 4 Major" {
  class "5.2 Reglas de dependencia\nPortal.Web fuera de Program.cs nombra dominio - F11" as F2 {
    resultado : FAIL
  }
  class "5.9 Diseno obligatorio CON-019\ny el documento que lo contradice por materia" as F9 {
    resultado : PASS en visual / FAIL en regla 1
  }
  class "Validacion del token OIDC\nla audiencia no se comprueba - F12" as F12 {
    resultado : FAIL
  }
  class "5.1 El cambio ejecuta lo pedido y nada mas\nUC-010 adelantado sobre el plan - F10" as F1 {
    resultado : FAIL
  }
}

package "FAIL - 1 Minor" {
  class "5.3/5.4 Documentacion de configuracion\n4.9 enumera cinco de siete claves - F13" as F13 {
    resultado : MINOR
  }
}

package "Cobertura de prueba - 4.10" {
  class "Cola de reintento CLS-008\ncuatro propiedades por separado" as T1 {
    resultado : PASS
  }
  class "Auditoria y sesion\npruebas propias, rama negativa incluida" as T2 {
    resultado : PASS
  }
  class "Identidad\ncabecera delatora enviada de hecho" as T3 {
    resultado : PASS
  }
  class "Adaptador LDAP\nsin ninguna prueba - F5" as T4 {
    resultado : FAIL
  }
}

F1 --> F12 : ambos Major
F2 --> F12
F12 --> T4

note bottom of F12
  Dos de los cuatro Major son de seguridad o de
  frontera, y los dos nacieron de la correccion de
  esta iteracion: el arreglo es correcto y su
  ejecucion abre la puerta vecina.
end note

note bottom of T1
  La cobertura dejo de ser el hallazgo de fondo:
  tres de las cuatro clases antes sin prueba la
  tienen ahora, y con caja negra y caja blanca.
end note
@enduml
```

#### PR #1 — Prototipo arquitectónico E1

**Disposición: cambios solicitados.** Rama `feature/E1-R005` → `iteration/E1`. CI en verde: ejecución `47315463973`, commit `26504f3`, conclusión success.

**Los cuatro Major, uno por uno.**

`Implementation Model#F12` — `design-divergence`. `src/Portal.Identity/ServicioDeIdentidad.cs` fija `ValidateAudience = false` mientras su comentario de clase declara que el manejador valida «firma contra el JWKS del emisor, emisor, audiencia y caducidad». La segunda mitad es falsa en esa misma línea. CON-005 sitúa Keycloak dentro de la red corporativa como proveedor de identidad de la empresa, con varios clientes en el realm, y el nivel de permiso se deriva del claim de grupos: sin comprobar la audiencia, un token emitido por el mismo emisor para otro cliente se acepta aquí, y si porta el grupo `portal-rrhh` la sesión obtiene nivel RRHH con UC-008, UC-009 y UC-010. Es el canal de escalada que CR #4 cerró por la cabecera, abierto por otra puerta. Dueño: Implementer, con el dictamen de CR #6 si la configuración real del cliente impide fijar la audiencia.

`Implementation Model#F11` — `design-divergence`. La sección «Implementation View» del SAD, reescrita en esta iteración, dice «fuera de `Program.cs`, ningún fichero de `Portal.Web` nombra un tipo de un módulo de dominio». `Fichajes.cshtml.cs` lo incumple en tres puntos: `ValidadorDeSecuencia.TipoEsperado`, `CalculadoraDePeriodo.AHoraLocal` y `using Portal.Clockings`. El fichero declara el residuo en un `<para>`, lo cual es correcto y no lo hace conforme. La causa es una contradicción dentro del SAD: la fila «Un cálculo de qué botón de fichaje mostrar» asigna esa responsabilidad a la página y la subsección «Instantes y zonas horarias» prohíbe que una página convierta un instante. Cumplir las dos exige que la página llame a COMP-004, que es lo que la regla 1 prohíbe. Dueño: Software Architect.

`Implementation Model#F5` — `untested-delivery`, **persiste**. `ClienteLdapDeAtributos.cs` construye el filtro RFC 4515, lo escapa, ejecuta el `SearchRequest` y proyecta siete atributos, y ninguna prueba lo ejerce: `DirectorioSustituto` sustituye el puerto entero. Sustituir el adaptador no prueba el adaptador. Las dos de las tres propiedades de 4.7 que sí se prueban se prueban en `ServicioDeDirectorio`, que las recibe ya resueltas. Queda sin ejercer lo que sólo el adaptador puede romper: que `Escape` neutralice `*`, `(` y `)` antes del filtro, y que el `SearchRequest` pida los siete atributos del mapa. Dueño: Implementer.

`Implementation Model#F10` — `design-divergence`. UC-010 se entrega completo —`AsignarCategoriaAsync` con su `RegistroDeAccion`, el POST de `Directorio.cshtml.cs`, y pruebas propias— y el Iteration Plan lo asigna a Construction It-1, con el criterio E13 declarando que «no hay implementación de UC-010». El código es correcto y está dentro de FR-010; lo que falla es la frontera de iteración, y falla contra un criterio de salida que el propio plan enuncia. Esta clave re-registra el antiguo `F9`, cuya consecuencia escaló de contenida a consumida al convertirse el límite en criterio de salida. Dueño: Implementer o Project Manager, según cuál de las dos salidas se elija.

**El Minor.** `Implementation Model#F13` — la fila de `Ldap:AttributeMap` de `CONTRIBUTING 4.9` enumera cinco atributos y `MapaDeAtributosDeAd` exige siete, de modo que quien siga la tabla al pie de la letra deja el portal sin arrancar. El fallo es ruidoso y nombra la clave, así que no retiene nada. Dueño: Implementer.

**Lo que sí cierra esta pasada, y contra el contenido.** `F1` — `Portal.Contracts` vuelve a ser hoja (INT-001 a INT-005), las cinco interfaces de persistencia viven en `Portal.Persistence` (INT-006 a INT-010), `Portal.News` existe con `ServicioEditorial`, y el SAD declara la raíz de composición como excepción explícita de la regla 1 con su razón escrita en ADR-001. `F2` — `_Layout.cshtml` con documento completo, `_ViewImports`, `_ViewStart` y `wwwroot/css/portal.css` con los tokens literales del diseño (`--brand-900: #0B3D5C`, `--accent: #17A398`, rejilla de 1120 px) y las cuatro propiedades de SS-U-15 implementadas en esa hoja. `F3` — el sustituto de identidad está retirado y no declara ningún tipo; `ServicioDeIdentidad` registra el manejador OIDC con PKCE y `MapInboundClaims = false`; `IdentidadDelPrincipal` lee el principal validado; y la prueba envía de hecho `X-Sustituto-Grupos: portal-rrhh` y exige nivel Empleado. `F4` — ningún nombre de atributo de AD es literal en código, `MapaDeAtributosDeAd` no tiene valores por defecto y `Validar()` falla nombrando el que falta, y `Program.cs` valida OIDC y LDAP antes de `Build()`. `F6` — `CompositorDeDias` recibe `DateOnly hoy` por parámetro y no consulta el reloj ambiente. `F7` — la vista pinta `fila.Entrada` y `fila.Salida` ya rendidos; la conversión vive en el page model con la zona inyectada. `F8` — `AlmacenDelPortal` y las cinco interfaces se registran con ámbito de petición, no como singleton compartido.

## Findings
### Reviewer lens
<!-- review: Elaboration I2 -->

Seis defectos nuevos, tres Major y tres Minor, y una distribución que se concentra en el Design Model porque es el artefacto al que un contrato cambiado no ha bajado.

```plantuml
@startuml
title Cumplimiento de la lente tecnica en la revision de hito LCA - Elaboracion iteracion 2

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "FAIL - Major, retiene la puerta" {
  class "Use-Case Model\nDoce aristas Realizes en sospecha\ntras el cambio de contrato de ADR-008" as UCM
  class "Design Model\nINT-002 no entrega el dia presentable\nque ADR-008 fija" as DM1
  class "Design Model\nCLS-028 ElementoAfectado Guid\nfrente a varchar 128 de su tabla" as DM2
  class "Implementation Model\nEl incremento no esta integrado ni probado\nPR 1 en CHANGES_REQUESTED" as IM
}

package "FAIL - Minor, no retiene" {
  class "Software Architecture Document\nDos bloques de riesgo duplicados\nuno con recuento de ocho" as SADM
  class "Iteration Plan\nE9 e item 7 nombran tres de las doce\naristas hoy en sospecha" as IPM
  class "Vision\nDocument Control describe la iteracion 1\ny cita el hito LCO" as VIS
}

package "PASS - sin defecto de esta lente" {
  class "Risk List\nEscala, recuento por banda y disparo de R009\ncoherentes con el registro" as RL
  class "Test Case\nAC-001 con dos aristas Tests\nTC-001 y TC-055" as TC
  class "Change Request\nSiete CR abiertas, dueno unico por fila\nninguna cerrada sin fusion" as CR
  class "Development Case\nSeis disparadores OPTIONAL reevaluados\ncontra los artefactos persistidos" as DC
  class "Test Evaluation Summary\nAusencias declaradas, tasa no reportada\nSS-R-09 respetado" as TES
  class "Supplementary Specification\nNueve categorias FURPS+ cubiertas\numbral ausente declarado como tal" as SS
}

note right of UCM
  Es la tercera aparicion de esta clase:
  un contrato cambia y el dueno de las
  aristas que apuntan a el no lo revisa
  en el mismo turno.
end note

note bottom of DM1
  Misma causa raiz que Use-Case Model F3:
  ADR-008 se persiguio en el SAD y no
  bajo al Design Model.
end note

note bottom of IM
  Es el estado de la integracion, no del
  arbol: el codigo lo revisa el Code
  Reviewer con su propia clave.
end note
@enduml
```

#### Use-Case Model

**Major — `trace-gap`.** El grafo entrega doce aristas `Realizes` marcadas «SUSPECT → System Analyst». Son `COMP-004` a UC-001, UC-004, UC-008 y UC-009; `INT-001` a UC-001; e `INT-002` a UC-001, UC-004 y UC-009. La sección de confirmación de este documento contrasta trece aristas de **subsistema** —las de COMP-004, COMP-005 y COMP-006— y no cubre ninguna de las de interfaz, ni las cuatro de `COMP-004` que el cambio de contrato ha vuelto a marcar. La causa es localizable y es de esta iteración: el SAD añade ADR-008, que cambia lo que `INT-002` entrega, y el dueño de los casos de uso que ese contrato sirve no lo ha contrastado. Mientras el marcador siga en pie no consta que UC-001, UC-004 y UC-009 sigan siendo ciertos contra el `INT-002` de hoy. **Remediación:** extender la confirmación a las aristas de `INT-001` e `INT-002` con una fila por arista y el caso de uso contrastado contra el contrato de hoy —UC-001 recibe el tipo de botón y el estado del día ya resueltos; UC-004 recibe cada día rendido; UC-009 recibe la marca vigente y su valor anterior antes de corregir; UC-001 no lee ningún claim—, repetir el contraste de las cuatro de `COMP-004`, y comprobar el resultado en `model_query_traces` y no en la frase. Si alguna dejara de ser cierta, se corrige la especificación y no el contrato: el contrato lo cerró ADR-008.

#### Design Model

**Major — `consumed-defect`.** El contrato de `INT-002` que este documento fija es el de antes de ADR-008. Declara `EstadoDelDiaAsync` y `MesEnCursoAsync` devolviendo `DiaDeFichaje`, y `CLS-001 FichajePageModel` declara la propiedad `Dia : DiaDeFichaje`; y `DiaDeFichaje` es, por declaración del propio documento, un tipo de valor de `Portal.Clockings` que «vive con la regla, no en el contrato». ADR-008 decide lo contrario: el día llega a la capa visual ya resuelto para presentación, con fecha, entrada, salida, estado, tipo de botón, texto y clase, en un tipo de `Portal.Contracts`, precisamente para que `Portal.Web` deje de nombrar tipos de dominio. Quien implemente contra esta firma reproduce la violación que ADR-008 elimina y no tiene campo donde recibir el tipo de botón. El diagrama de ADR-008 en el SAD declara `DiaPresentable` en `Portal.Contracts`; este modelo no lo declara en ninguna de sus once interfaces. **Remediación:** declarar `DiaPresentable` en `Portal.Contracts` sin que nombre ningún tipo de `Portal.Clockings`, cambiar las tres operaciones de lectura de `INT-002` a ese tipo, y cambiar `CLS-001` para que su día y sus filas sean del tipo del contrato. Comprobar en el mismo paso que ninguna firma de interfaz de `Portal.Contracts` nombra un tipo de dominio.

**Major — `consumed-defect`.** `CLS-028 RegistroDeAccion` declara `ElementoAfectado : Guid` en el diagrama de `Portal.Audit`, mientras la vista de datos, la tabla de mapeo y la tabla de restricciones del mismo documento lo declaran `elemento_afectado : varchar(128) NOT NULL`. El documento reconoce la contradicción y la difiere al Designer —que es su propio autor—, y reconocerla no la cierra. No existe conversión de `Guid` a `varchar(128)`, y la columna no puede ser `uuid` porque la cuarta acción auditada nombra un empleado de AD y las otras tres una noticia. Un Implementer que escriba el bloque contra la firma del diagrama o no compila, o guarda solo el UUID y pierde el identificador de AD en la ruta de la categoría, con lo que el rastro de NFR-003 dejaría de nombrar a la persona sobre la que se actuó. **Remediación:** declarar `ElementoAfectado : string` en el diagrama de `Portal.Audit`, quitar la frase que difiere la corrección al siguiente turno, y comprobar que `CLS-029` —`MarcaAfectada : Guid` frente a `marca_afectada : uuid FK`— sí es coherente, porque apunta a una sola tabla.

#### Implementation Model

**Major — `exit-criterion-unmet`.** El incremento verificable que el criterio que define Elaboration exige no está integrado en ninguna rama que se construya ni se pruebe. PR #1 es el único pull request abierto, va de `feature/E1-R005` a `iteration/E1` y su revisión consolidada es `CHANGES_REQUESTED`; `iteration/E1` no registra ninguna ejecución de CI y no ha recibido ninguna fusión; el build que se informa en verde es el de `main`, sobre un árbol sin el incremento. A los tres `severity:blocker` que constaban se suman cinco CR `priority:high` aprobadas y sin ejecutar —#11, #10, #7, #6 y #5—. El Test Evaluation Summary declara la prueba bloqueada y los cinco criterios de aceptación sin verificar, y R009 y R011 constan disparados por eso. **Remediación:** el orden de cierre es el de la sección «Resolutions and Actions»: las cinco CR `priority:high` y los tres Major de código abiertos, la resolución de la contradicción que `F11` señala en el SAD, el trabajo `Pruebas` que falla sin proyecto de prueba, la revisión a `APPROVED`, la fusión con CI en la rama, la prueba ejecutada, y sólo entonces el pull request de cierre y la etiqueta.

#### Software Architecture Document

**Minor — `contained-defect`.** La sección «Traceability» contiene dos versiones consecutivas de su cuadro de riesgo: el bloque «Los dos riesgos que esta iteración retira» con «Los riesgos que esta iteración NO retira» describe ocho vigentes y cita «los diez riesgos del Risk List», y el bloque siguiente describe diez vigentes y cita «los doce riesgos del Risk List». El registro tiene doce, diez vigentes y dos retirados, así que el segundo bloque es el correcto y el primero quedó de una recomposición a medio consolidar: al añadirse R011 y R012 se reescribió el cuadro al lado del anterior en lugar de sobre él. **Remediación:** conservar el bloque que enumera los doce y retirar el anterior completo; y añadir como condición de cierre de la sección la comprobación de que el número de filas coincide con el del Risk List persistido.

#### Iteration Plan

**Minor — `contained-defect`.** El criterio de salida E9 y el ítem 7 del plan fino acotan la corrección de traza a tres elementos —COMP-005, COMP-006 e `INT-011`— y a «las nueve aristas `Realizes` de COMP-005 y COMP-006». El grafo entrega hoy doce aristas en sospecha, y las tres que el criterio no nombra son las de interfaz, que han aparecido en esta iteración. Un verificador que siga el criterio al pie de la letra consulta los tres elementos nombrados, los encuentra limpios y declara E9 cumplido con doce aristas todavía en sospecha — y E9 es el criterio que el propio plan declara verificable «como consulta y no como afirmación». **Remediación:** sustituir la enumeración cerrada por la propiedad y su alcance real —la consulta se hace sobre las aristas declaradas en la tabla de traza del Design Model, no sobre una lista escrita en el plan— y ampliar el ítem 7 a las doce aristas hoy en sospecha, nombrando las tres de interfaz y las cuatro de `COMP-004`.

#### Risk List

Sin defecto de esta lente. La escala reproducida es la de la línea base, la banda de cada fila es el producto y no una elección, el recuento por banda —seis Significant y cuatro Moderate— coincide con la matriz y con Document Control, y R009 se describe sobre el disparo que la iteración observó sin mover su banda.

#### Test Case

Sin defecto de esta lente. AC-001 tiene dos aristas `Tests` registradas con la mitad del criterio que cada una mide, y los otros cuatro criterios siguen cubiertos. El defecto anterior queda cerrado.

#### Test Evaluation Summary

Sin defecto de esta lente. Las ausencias están declaradas y no rellenadas, no se reporta ninguna tasa sobre cero ejecuciones, y ninguna cifra aparece en una unidad que este sistema no mida.

#### Change Request

Sin defecto de esta lente. Siete filas, una por issue abierta que sea CR, con un solo dueño por fila y ninguna cerrada por lectura del código —la condición de cierre de las siete es el PR fusionado, y el único PR está abierto.

#### Development Case

Sin defecto de esta lente. Los seis disparadores OPTIONAL se reevalúan contra los artefactos persistidos y no contra la tabla de la iteración anterior, con el recuento de entidades leído del Design Model.

#### Matriz de cumplimiento

```plantuml
@startuml
title Matriz de cumplimiento de la lente tecnica - diez artefactos por siete criterios de la revision LCA

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

class "C1 Traza sin arista en sospecha al cierre" as C1
class "C2 Contrato del SAD bajado al Design Model" as C2
class "C3 Tabla derivada coincide con su dueno" as C3
class "C4 Artefacto y grafo coinciden en sus filas" as C4
class "C5 Criterio de salida verificable contra el hecho" as C5
class "C6 Ausencia declarada y no rellenada" as C6
class "C7 Documento describe la iteracion en curso" as C7

class "Use-Case Model" as A1
class "Design Model" as A2
class "Software Architecture Document" as A3
class "Implementation Model" as A4
class "Iteration Plan" as A5
class "Risk List" as A6
class "Test Case" as A7
class "Test Evaluation Summary" as A8
class "Change Request" as A9
class "Vision" as A10

C1 --> A1 : FAIL
C1 --> A3 : PASS
C2 --> A2 : FAIL
C2 --> A3 : PASS
C3 --> A3 : FAIL
C3 --> A5 : PASS
C3 --> A6 : PASS
C4 --> A2 : FAIL
C4 --> A7 : PASS
C5 --> A5 : FAIL
C5 --> A9 : PASS
C6 --> A8 : PASS
C7 --> A10 : FAIL
C7 --> A5 : PASS
C7 --> A4 : PASS

note right of C1
  Use-Case Model es el unico FAIL: doce
  aristas, tres familias, una sola causa.
end note

note bottom of C2
  El Design Model es el unico artefacto al
  que un contrato del SAD no ha bajado, y
  de ahi sale el FAIL de C1 en el Use-Case
  Model: es un solo defecto con dos caras.
end note

note bottom of C5
  E9 nombra tres elementos donde el hecho
  alcanza doce, y por eso el criterio no
  verifica lo que afirma verificar.
end note

note bottom of C7
  Vision es el unico documento cuyo control
  de version apunta a una iteracion y un
  hito anteriores.
end note
@enduml
```

No se registra ningún hallazgo sobre el Software Architecture Document por su contenido de decisión: sus ocho ADR están completos, cada mecanismo tiene paquete, propietario y propiedad, y ADR-007 y ADR-008 resuelven las dos preguntas que el árbol dejaba abiertas. El único defecto que esta lente le encuentra es el de la tabla duplicada, y el defecto de fondo que el contrato de ADR-008 no haya bajado al Design Model se registra donde se compila: en el Design Model.

#### Vision

**Minor — `contained-defect`.** El Document Control describe la iteración anterior: declara «Baseline de Elaboration iteración 1», su campo de alcance enumera lo que se actualizó en esa iteración, y su campo de trabajo de defecto cita «la revisión del hito LCO», que es el hito de Inception. Ningún rol construye sobre estos campos y el contenido del documento no cambió, así que no retiene la puerta; pero es la primera cosa que un auditor lee para saber qué versión tiene delante, y hoy le dice que está ante un artefacto que no refleja la iteración en curso. **Remediación:** actualizar los tres campos a Elaboración iteración 2 y, si el documento no se ha modificado porque ninguna revisión de hito de Elaboración registró un hallazgo sobre él, decirlo así en una línea en lugar de repetir el trabajo de una iteración pasada.

#### Supplementary Specification

Sin defecto de esta lente. Las nueve categorías FURPS+ están cubiertas, todo umbral que un caso de uso o un criterio de aceptación consume tiene punto de medida o ausencia declarada como tal, y SS-F-08 fija la lectura de NFR-003 sobre la que se contrastan los casos de uso y contra la que la arquitectura construye COMP-004 y COMP-006.

### Business Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

**Hallazgos de esta lente en esta iteración: 0 Critical, 0 Major, 1 Minor, 0 Info.** Los cinco candidatos que se examinaron y no son defecto constan más abajo con su razón escrita, para que el silencio no se lea como falta de inspección.

```plantuml
@startuml
title Distribucion de defectos - lente de negocio, LCA Elaboracion iteracion 2
skinparam shadowing false
skinparam objectBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

object "CRITICAL 0" as CRI
object "MAJOR 0" as MAJ
object "MINOR 1" as MIN
object "INFO 0" as INF

object "Use-Case Model\nF1 · Minor · contained-defect\nla razon de volatilidad de UC-002 y UC-005\nacredita una ampliacion del catalogo que\nSS-F-09 niega" as A1

object "SIN DEFECTO DE ESTA LENTE" as CLEAN {
  Development Case
  Vision
  Supplementary Specification
  Glossary — no producido
  BUC, trabajadores y entidades — no existen
}

CRI --> MAJ : ninguno escala al stakeholder
MAJ --> MIN
MIN --> A1
A1 --> CLEAN : el defecto es de la columna,\nno del modelo de casos de uso

note right of A1
  El nivel Medium de las dos filas se sostiene;
  lo que no se sostiene es la razon escrita, que
  es lo que el Designer lee.
end note

note bottom of CLEAN
  Un artefacto limpio desde una lente no emite
  hallazgo: consta por ausencia de defecto, no
  por omision de inspeccion.
end note
@enduml
```

#### Use-Case Model

`Use-Case Model#F1` — Minor, criterio `contained-defect`. Dos filas de la columna «Volatilidad» de la tabla de casos de uso justifican su nivel con una capacidad que el alcance declarado niega. UC-002 dice «Medium — el catálogo de categorías es un dato de presentación que RRHH podría ampliar»; UC-005 dice «Medium — el catálogo de categorías y el conjunto de campos del formulario los fija el diseño a medida», lo que atribuye al diseño lo que SS-F-09 fija al alcance.

La Supplementary Specification dice lo contrario en su sección «Validación del contenido de una noticia»: «El catálogo de categorías es un conjunto cerrado y sus cuatro valores los fija el diseño a medida… Un quinto valor no lo puede añadir el equipo ni RRHH desde la pantalla: es un cambio de alcance y lo decide el stakeholder». Y en «Categoría del trabajador» repite que el conjunto de valores «no se amplía por iniciativa del equipo: un valor nuevo es un cambio de alcance, no una decisión de diseño». Las dos afirmaciones no pueden ser ciertas a la vez.

El nivel Medium de las dos filas no es lo que se discute: lo que está mal es la razón escrita, y la razón es lo que el Designer lee cuando la columna le dice qué debe mantener separable. Una justificación que dice que RRHH podría ampliar el catálogo invita a construir la superficie de ampliación, que es precisamente la capacidad que el alcance excluye. No se registra como `consumed-defect` porque el nivel sigue siendo defendible sin esa razón y no consta que el Design Model haya construido sobre ella.

**Remediación.** Sustituir la razón de las dos filas por la que el alcance sostiene. En UC-002: el catálogo es un conjunto cerrado que fija el diseño a medida (CON-019) y un quinto valor es un cambio de alcance decidido por el stakeholder; lo que varía entre clientes no es quién puede ampliarlo sino cuáles son sus valores. En UC-005: el catálogo y el conjunto de campos del formulario los fija el diseño a medida (CON-019) y no la regla de publicación, sin añadir que el diseño pueda delegar la ampliación en nadie. Añadir en las dos filas la cita de SS-F-09, que es la regla que cierra el catálogo. Dueño: **System Analyst**. No retiene la puerta.

#### Supplementary Specification

Sin defecto de esta lente. Las nueve categorías FURPS+ están cubiertas y ninguna queda de negocio. `SS-F-08` fija la lectura de NFR-003 sobre la que se contrastan los casos de uso —el fichaje del empleado no es acción auditada, la marca es su propio registro— y es la regla de negocio declarada mejor anclada del baseline: identificador propio, origen citado (NFR-003, CON-021, FR-003), anclaje en las dos operaciones de COMP-006 y condición verificable por la lente de prueba. `SS-F-14` y `SS-F-15` cierran los dos desenlaces que el requisito declaraba y el flujo no: los dos rechazos de la asignación de categoría y dónde es observable que el nivel «empleado» acota. `SS-R-10` fija lo que el portal **no** hace con la marca que falta, y deja sin decidir el estado de la pantalla siguiente, que es el comportamiento correcto: la pregunta fuera de ciclo no se convierte en requisito.

#### Vision

Sin defecto de esta lente. Cubre los doce requisitos declarados y las cinco reglas de negocio sin añadir alcance, y su `Document Control` es materia de la lente técnica —`Vision#F1` consta con su dueño y esta lente no la re-registra—. Lo que sí le corresponde a esta lente y se verifica: BG-001 se declara **no verificable** porque el stakeholder declara a la vez el 50 % y la ausencia de línea base, y el documento no inventa la línea base; declarar la no verificabilidad es la respuesta correcta y no un defecto. Las exclusiones se reproducen sin tratarlas como huecos.

#### Development Case

Sin defecto de esta lente. Los seis disparadores OPTIONAL se reevalúan contra los artefactos persistidos y no contra la tabla de la iteración anterior. La reevaluación del disparador de Glossary cumple el compromiso que la clave `Development Case#F1` de esta lente dejó registrado en Inception: se comprueba contra los tres términos con nombre propio —«categoría del trabajador», «noticia destacada» y los estados del día de fichaje— y no leyendo la fila previa. Business Modeling y Capsule Designer no trabajan, y las dos razones están fundadas en hechos del alcance declarado y no en una preferencia de tailoring.

#### Glossary

No evaluable: disparador §5.2 no cumplido, y su reevaluación está ejecutada contra los tres términos que el compromiso obligaba a mirar. No se emite hallazgo por su ausencia: una ausencia declarada y reevaluada no es una omisión.

#### Casos de uso de negocio, trabajadores, entidades y realizaciones de BUC

No evaluables: la disciplina está inactiva y ninguna de esas familias existe en el baseline. Exigirlas sería un defecto de esta lente, no del modelo.

#### Matriz de cumplimiento

```plantuml
@startuml
title Matriz de cumplimiento de la lente de negocio - cinco criterios sobre cuatro artefactos
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

class "C1 Clasificacion de disciplina sostenida por los hechos" as C1
class "C2 Puente de derivacion sin hueco" as C2
class "C3 Regla declarada con identificador y adjuncion" as C3
class "C4 Mecanismo transversal fuera del modelo de casos de uso" as C4
class "C5 Sin capacidad de negocio no declarada" as C5

class "Development Case" as A1
class "Vision" as A2
class "Use-Case Model" as A3
class "Supplementary Specification" as A4

C1 --> A1 : PASS
C1 --> A2 : PASS
C2 --> A3 : PASS
C2 --> A4 : PASS
C3 --> A3 : PASS
C3 --> A4 : PASS
C4 --> A3 : PASS
C4 --> A4 : PASS
C5 --> A3 : FAIL

note right of C5
  Unico FAIL de la lente: dos filas de la tabla de
  casos de uso atribuyen el catalogo de categorias
  a duenos distintos, y una de ellas nombra una
  capacidad de RRHH que nada declara.
end note

note bottom of C1
  La clasificacion no se acepta por tabla: se
  comprueba que las familias declaradas con
  contenido de negocio tengan destino y que no
  exista ninguna capa de negocio producida.
end note

note bottom of C4
  Autenticacion, los dos niveles de permiso y el
  aviso de sin conexion viven en la especificacion
  con include, no como casos de uso.
end note
@enduml
```

#### Los cinco candidatos examinados que no son defecto

Cada uno tiene la forma de un defecto de negocio, y por eso se comprobó en lugar de aceptarse.

| Candidato | Por qué se examinó | Por qué no es defecto |
|---|---|---|
| El cuarto criterio del directorio, que ningún `FR-NNN` enumera | FR-009 declara tres criterios de búsqueda y el diseño añade un cuarto: es la forma del crecimiento de alcance no declarado | Filtra sobre un campo que el portal ya posee (FR-010), no proyecta un atributo nuevo de AD, no añade actor ni resultado observable, y CON-019 hace obligatorio el diseño. Consta razonado en tres sitios y el Design Model lo trata como filtro |
| Los marcadores `[DERIVED]` de FR-011 y FR-012 | El riesgo real de esta lente es un marcador que sobrevive a su propia respuesta | El stakeholder confirmó ambos como requisitos suyos; el Development Case lo declara y ningún artefacto los trata como pendientes. Retirados en su forma y conservados en su contenido, que es lo correcto |
| La pregunta fuera de ciclo sobre el día sin salida | Un marcador que se cuela como requisito encubierto | El Use-Case Model, la Supplementary Specification y la Vision la declaran fuera tres veces y ninguna la resuelve: SS-R-10 fija solo lo que el portal no hace. No reabrir es el comportamiento correcto |
| El invariante de una sola noticia destacada | Una regla derivada por el equipo, sin familia `BR-NNN`, es donde esta lente debe mirar | Los tres enunciados declarados son singulares y la exclusión de promoción automática cierra la lectura alternativa. Resuelve una ambigüedad entre declarados; no añade capacidad |
| La no verificación de BG-001 en la Vision | Un objetivo de negocio declarado que el proyecto no puede medir | El documento declara la no verificabilidad y no inventa la línea base; la medición posterior es de RRHH, fuera del sistema. Declarar la ausencia es la respuesta correcta |

## Resolutions and Actions
### Reviewer lens
<!-- review: Elaboration I2 -->

#### Conciliación de las claves de esta lente de la pasada anterior

Las seis claves que la revisión de Elaboración iteración 1 emitió desde esta lente quedan dispuestas. Cinco se cierran con la corrección verificada en el grafo o en el artefacto, no en la prosa; una se re-registra porque el defecto persiste.

| Clave anterior | Disposición | Qué la cierra, verificado |
|---|---|---|
| `Use-Case Model#F2` (Major) | **Resuelta** | La sección de confirmación cubre ya las trece aristas `Realizes` de COMP-004, COMP-005 y COMP-006, con una fila por arista y el veredicto «Coincide»; `model_query_traces(COMP-005, upstream)` y `(COMP-006, upstream)` devuelven sus aristas sin marca de sospecha |
| `Risk List#F1` (Minor) | **Resuelta** | Los dos recuentos por banda concuerdan con la matriz y con la escala: seis Significant —R001, R003, R004, R005, R009, R011— y cuatro Moderate —R002, R008, R010, R012—; la fila de R009 no se tocó |
| `Software Architecture Document#F6` (Minor) | **Resuelta** | Las tablas de riesgo citan R001 a R012, con R009 y R010 incluidos con lo que la arquitectura aporta y con el dueño que el Risk List ya les asigna; ningún propietario se reasignó |
| `Design Model#F1` (Major) | **Resuelta** | `model_query_traces(INT-011, both)` devuelve cuatro aristas: CON-006 y CON-012 hacia `INT-011`, además de CON-013 y la implementación |
| `Test Case#F1` (Minor) | **Resuelta** | `model_query_traces(AC-001, both)` devuelve TC-001 y TC-055, cada una con la mitad del criterio que mide |
| `Implementation Model#F1` (Major) | **Re-registrada, sigue abierta** | El defecto persiste y se ha ampliado: PR #1 sigue en `CHANGES_REQUESTED`, `iteration/E1` no registra ninguna ejecución de CI, y cinco CR `priority:high` aprobadas siguen sin ejecutar. Se re-registra bajo la misma clave `F1` |

La única clave que no se cierra es la que depende de que el árbol se integre. Ninguna de las cinco cerradas se cerró por lectura de la frase que la declaraba corregida: las cuatro que se verifican en el grafo se comprobaron con `model_query_traces` sobre el elemento que declara la arista, y la del Risk List contrastando el recuento contra la tabla que lo sostiene.

#### Acciones que retienen el hito, en el orden en que pueden ejecutarse

El orden no es una preferencia: es el que hace que cada paso signifique algo. Ninguno toca alcance declarado, ninguno recorta ni aplaza una exigencia del stakeholder, y ninguno fija un tope de gasto (CON-009).

| # | Acción | Dueño | Qué la cierra | Qué desbloquea |
|---|---|---|---|---|
| 1 | Declarar `DiaPresentable` en `Portal.Contracts` y cambiar las tres operaciones de lectura de `INT-002` y `CLS-001` a ese tipo | Designer | `Design Model#F2` | `Use-Case Model#F3`: sin el contrato bajado no hay nada que contrastar |
| 2 | Declarar `ElementoAfectado : string` en el diagrama de `Portal.Audit` y quitar la nota que difiere la corrección | Designer | `Design Model#F3` | El bloque `Portal.Audit` se puede escribir sin decidir por cuenta propia |
| 3 | Ejecutar las cinco CR `priority:high` aprobadas —#11, #10, #7, #6, #5— y los tres Major de código abiertos sobre PR #1 —`F12` audiencia, `F11` regla 1, `F10` UC-010— | Implementer | Las cinco CR y las claves de la lente de código | La puerta de revisión de PR #1 |
| 4 | Resolver la contradicción interna del SAD que `F11` señala: la regla 1 prohíbe que `Portal.Web` nombre un tipo de dominio y la fila «Dónde vive cada cosa» asigna a la página un cálculo de dominio | Software Architect | `Implementation Model#F11` | Una regla cumplible; ADR-008 ya fija la forma de la solución |
| 5 | Hacer que el trabajo `Pruebas` falle cuando no encuentre proyecto de prueba | Integrator | CR #3 | Un verde de CI que signifique algo |
| 6 | Confirmar las doce aristas hoy en sospecha contra el contrato de hoy y comprobar la retirada del marcador en el grafo | System Analyst | `Use-Case Model#F3` | El criterio E9 verificable |
| 7 | Corregir E9 y el ítem 7 del plan fino para que nombren la propiedad y su alcance, no tres elementos | Project Manager | `Iteration Plan#F3` | Que la puerta evalúe lo que el criterio afirma |
| 8 | Retirar el bloque de riesgo duplicado del SAD y dejar el que enumera los doce | Software Architect | `Software Architecture Document#F7` | Un cuadro derivado que coincide con su registro |
| 9 | Llevar PR #1 a `APPROVED`, fusionar en `iteration/E1` y comprobar la CI de esa rama después de la fusión | Code Reviewer · Integrator | `Implementation Model#F1` | El incremento integrado y construido |
| 10 | Ejecutar la prueba de arquitectura y sustituir «bloqueada» por un resultado con los escenarios y las cuatro propiedades de AC-005 medidas por separado | Tester · Test Manager | E3 y E5 | La evidencia que el LCA necesita |
| 11 | Abrir el pull request de cierre `iteration/E1 → main` y escribir la etiqueta de línea base | Integrator · Configuration Manager | CR #12 y E8 | El hito evaluable |

**Por qué las acciones 1 y 2 van antes que las 3.** El contrato que se compila es el del Design Model, no el del diagrama del SAD. Un Implementer que ejecute las cinco CR contra la firma de hoy escribe el bloque `Portal.Audit` con un `Guid` que su tabla no admite y un page model que nombra un tipo de dominio, y las dos correcciones tendrían que rehacerse — que es exactamente el coste que este proyecto ya ha pagado dos veces por recomponer una capa después de la de arriba.

**Por qué la acción 4 es del Software Architect y no del Implementer.** La contradicción está en el SAD: dos de sus secciones piden cosas incompatibles y ninguna de las dos es un descuido. Mientras no se resuelva, la regla 1 no es cumplible por ningún código y el criterio E7 no se puede verificar sobre la pantalla de fichaje. ADR-008 ya contiene la respuesta —el contrato entrega lo resuelto— y lo que falta es que la fila «Dónde vive cada cosa» deje de asignar a la página el cálculo que la regla 1 le prohíbe.

#### Lo que esta lente no pide

No pide recortar alcance, ni aplazar casos de uso, ni reducir la cobertura de prueba. Los diez casos de uso siguen especificados y los cinco criterios de aceptación siguen en pie; lo que falta es corrección e integración dentro de lo ya declarado. No pide tampoco un tope de gasto: CON-009 lo prohíbe al equipo, y el desvío de It-1 consta registrado en el Iteration Plan como LCA-6 para que lo juzgue el stakeholder. No abre ninguna Change Request: todo lo que estas once acciones ejecutan es trabajo ya admitido en el ledger o corrección de contenido dentro del alcance declarado.

#### Los tres Minor, que no entran en el orden de cierre

No retienen la puerta y no bloquean ninguna de las once acciones anteriores, pero se corrigen en el siguiente turno de su dueño porque el stakeholder ordenó cerrar los menores si se pueden corregir.

| Clave | Dueño | Qué la cierra |
|---|---|---|
| `Software Architecture Document#F7` | Software Architect | Retirar el bloque de riesgo duplicado y dejar el que enumera R001 a R012, comprobando el número de filas contra el Risk List persistido |
| `Iteration Plan#F3` | Project Manager | Sustituir en E9 la enumeración de tres elementos por la propiedad con su alcance real, y ampliar el ítem 7 a las doce aristas hoy en sospecha |
| `Vision#F1` | System Analyst | Poner los tres campos de Document Control en Elaboración iteración 2, con una línea que declare que el contenido no cambió en esta iteración |

Los dos primeros los nombra un artefacto que forma parte de la evidencia del hito —E9 es el criterio con el que la puerta comprueba la traza, y el cuadro de riesgo del SAD es lo que un lector abre para saber cuánta exposición queda viva—, y por eso conviene corregirlos antes de la solicitud de sanción aunque no la retengan: un criterio que no alcanza a ver el defecto que existe es peor que un criterio ausente, porque afirma haberlo comprobado.

### Business Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

`[PLAN] artifacts × prior BR findings with resolution==null: Development Case: [], Vision: [], Use-Case Model: [], Supplementary Specification: []. TOTAL: 0.`
`[EXIT] S_RECONCILE complete: closed=0, deferred=0, rejected=0, left-open=0. Total disposed: 0 of 0.`

#### Conciliación de las claves previas de esta lente

```plantuml
@startuml
title Conciliacion de las claves previas de esta lente y la accion unica de esta pasada
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Claves previas leidas en el ledger - 1" {
  class "Development Case#F1\nInfo · observation\nemitida en Inception iteracion 3" as K1 {
    evento_de_resolucion : Inception iteracion 4
    decision : sin accion
    verificacion : la reevaluacion de Elaboration\ncomprueba los tres terminos
  }
}

package "Claves abiertas de otras lentes - no cerrables desde aqui" {
  class "Vision#F1 · Reviewer\nUse-Case Model#F3 · Reviewer" as K2 {
    regla : solo la lente que emitio\nuna clave puede cerrarla
    decision : se citan y no se tocan
  }
}

package "Accion que esta lente ordena - 1, no retiene la puerta" {
  class "Use-Case Model#F1\nMinor · contained-defect\nDueno : System Analyst" as A1 {
    que_la_cierra : la razon de volatilidad de UC-002\ny UC-005 sustituida por la que el alcance sostiene,\ncon cita de SS-F-09 en las dos filas
  }
}

K1 --> A1 : ninguna clave previa\nqueda abierta
K2 --> A1 : el Minor se suma al trabajo\ndel mismo dueno

note bottom of A1
  Se corrige en el siguiente turno de su dueno
  porque el stakeholder ordeno cerrar los menores
  si se pueden corregir. No condiciona la sancion.
end note

note bottom of K2
  Las dos claves ajenas son Major y constan con su
  dueno. Esta lente no las re-registra ni las cierra.
end note
@enduml
```

| Clave | Severidad | Decisión | Qué se verificó contra el contenido persistido de hoy |
|---|---|---|---|
| `Development Case#F1` (Inception iteración 3) | Info | **Sin acción — ya cerrada** por su evento de resolución de Inception iteración 4 | El compromiso que la observación pedía está **ejecutado**: la reevaluación de Elaboración comprueba el disparador de Glossary contra los tres términos con nombre propio —«categoría del trabajador» con sus cuatro valores y la posibilidad de quedar vacía (FR-010), «noticia destacada» como bandera manual que puede no existir (FR-005, FR-008) y los estados del día de fichaje (FR-001, FR-003, NFR-003)— y no leyendo la fila anterior de la tabla |

**Ninguna clave de esta lente quedaba abierta.** La única que esta lente ha emitido en cinco iteraciones llevaba su evento de resolución desde Inception iteración 4, de modo que esta pasada no tiene nada que cerrar y no cierra nada.

**Las claves abiertas de otras lentes sobre los mismos artefactos no se tocan.** `Vision#F1` y `Use-Case Model#F3` son Major de la lente técnica; se citan para que conste que se leyeron y quedan donde están, con su dueño y su condición. La invariante de cierre es de propiedad: solo la lente que emitió un hallazgo puede cerrarlo, y un cierre cruzado lo rechaza el propio servicio.

#### Acciones que esta lente ordena

**Una, y no retiene la puerta.**

| # | Clave | Sev. | Dueño | Qué cierra el defecto — verificación, no promesa |
|---|---|---|---|---|
| 1 | `Use-Case Model#F1` | Minor | System Analyst | Las razones de volatilidad de UC-002 y UC-005 sustituidas por la que el alcance sostiene, con cita de SS-F-09 en las dos filas. Se comprueba releyendo la columna, no la frase que anuncie el cambio |

**Por qué se ordena aunque no retenga.** El stakeholder ordenó corregir todos los hallazgos abiertos antes de volver a pedir el paso a otra fase, y su instrucción anterior pedía cerrar los menores si se pueden corregir. Una columna que atribuye al diseño la facultad de ampliar un catálogo cerrado es barata de corregir y cara de propagar: el Designer la lee como permiso.

#### Puente de derivación: lo que la disciplina de negocio debía entregar y lo que la disciplina de requisitos tiene hoy

Con Business Modeling inactiva, el puente se ejerce directamente sobre el modelo de sistema. Es la comprobación que el hito exige y la que justifica la inactividad desde el punto de vista del consumidor.

| Propiedad que el puente debe sostener | Verificado hoy | Evidencia |
|---|---|---|
| Todo requisito declarado alcanza un elemento que lo realiza | Sí | 12 `FR-NNN` refinados por 10 `UC-NNN`, uno por proceso declarado; 3 `NFR-NNN` como restricciones incluidas desde cada caso de uso |
| Ningún requisito declarado queda huérfano | Sí | Doce de doce con arista `Refines` en la tabla de traza del Use-Case Model; el recuento cuadra con el Work Order |
| Ningún caso de uso sin origen declarado | Sí | Los diez citan al menos un `FR-NNN` presente en el alcance |
| Los dos derivados están confirmados y no tratados como pendientes | Sí | FR-011 y FR-012 confirmados por el stakeholder; el Development Case y la Vision lo declaran y ningún artefacto pide confirmarlos otra vez |
| Ningún mecanismo transversal convertido en caso de uso | Sí | Autenticación y los dos niveles de permiso viven en la Supplementary Specification con `<<include>>` (SS-F-01 a SS-F-03, SS-F-15); FR-011 y FR-012 son comportamiento de UC-001, UC-002 y UC-003 |

**Gaps de puente que la disciplina de requisitos deba cerrar antes de derivar: ninguno desde esta lente.** El hueco que existe en el hito no es de derivación: son `Use-Case Model#F3` de la lente técnica —doce aristas `Realizes` en sospecha tras el cambio de contrato de ADR-008— y los dos Major del Design Model, y su cierre es trabajo del System Analyst y del Designer sobre la traza y el contrato, no una decisión de negocio. Esta lente los deja donde están, con su dueño.

#### Lo que esta lente no pide

- **No pide reabrir la clasificación §4.** Está registrada, reevaluada al abrir la fase contra los hechos del alcance, y esta revisión la confirma comprobando sus siete criterios uno a uno contra el contenido persistido, no aceptando la tabla.
- **No pide producir el Glossary.** Su disparador §5.2 no se cumple y su reevaluación está ejecutada contra los tres términos que el compromiso obligaba a mirar.
- **No abre ninguna Change Request.** El único defecto que emite esta lente es corrección de contenido dentro de lo declarado, y el ledger de Change Request no tiene trabajo que recibir de aquí.
- **No emite `REQUIRES_USER_INPUT`.** Ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos queda abierta desde esta lente. La pregunta fuera de ciclo sobre el día sin salida sigue fuera por decisión del stakeholder y esta lente no la reabre.
- **No recorta ni aplaza alcance** para que el hito cierre: es la condición que la aceptación de riesgos de STK-001 y CON-009 prohíben al equipo.

### Management Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

#### Reconciliación de los hallazgos previos de esta lente

`[PLAN] artifacts × prior MR findings with resolution==null: Software Architecture Document: [5], Iteration Plan: [], Risk List: []. TOTAL: 1.`
`[PROGRESS] artifact=Software Architecture Document (1/1), finding index=5 (1/1 total), decision=Resolved.`
`[EXIT] S_RECONCILE complete: closed=1, deferred=0, rejected=0, left-open=0. Total: 1 of 1.`

| Clave | Severidad | Decisión | Qué se verificó contra el contenido persistido de hoy |
|---|---|---|---|
| `Software Architecture Document#F1` (iteración 1 de Inception) | Minor | **Resolved** | La fila «Atomicidad de acción y rastro» de la tabla «Quality» ya no enumera seis rutas: dice «En las cinco rutas auditadas las dos escrituras van en la misma transacción y la abre el subsistema de dominio, no la capa visual», y concuerda con el párrafo que sigue a la tabla. Comprobado además en los otros dos sitios donde el documento cuenta rutas: la tabla «Las cinco rutas auditadas, nombradas una a una» tiene cinco filas y la nota del diagrama «Escrituras por ruta» repite esas mismas cinco. La corrección es de contenido y no toca la decisión: ADR-004 sigue excluyendo el fichaje del empleado de las rutas auditadas |

`Iteration Plan#F1`, `Iteration Plan#F2` y `Risk List#F1`, `Risk List#F2` de esta lente ya constaban cerradas con su evento de resolución y se releyeron contra el contenido de hoy: las cuatro se sostienen. Ninguna clave se re-registra bajo su `findingKey`, porque ninguna persiste. Las claves de las otras lentes no se tocan: su cierre lo verifica la lente que las emitió.

#### El veredicto y la sanción

**Veredicto de esta lente: No-Go.** El criterio que define Elaboration no se cumple: la arquitectura no se ha integrado, no se ha ejecutado y su prueba está bloqueada. De los seis criterios de LCA que el Software Architecture Document declara, cuatro se sostienen y dos no: el del prototipo ejecutable falla, y el de gasto real frente al planificado no tiene criterio ni ítem en el plan.

```plantuml
@startuml
title Cumplimiento de los criterios de salida LCA en Elaboracion iteracion 1 - seis criterios, cuatro sostenidos y dos no

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "PASS" {
  class "C1 Vision del producto estable" as C1 {
    evidencia : confirmada en el LCO
    ninguna decision de esta iteracion la mueve
  }
  class "C2 Arquitectura estable y baselined" as C2 {
    evidencia : cinco vistas dibujadas
    seis subsistemas sin cambio de identificador
    cinco interfaces con firma, ADR-001 a ADR-006
  }
  class "C3 Los riesgos mayores tienen tratamiento asignado" as C3 {
    evidencia : R006 y R007 retirados con la seccion citada
    seis vigentes con dueno, mitigacion y contingencia
  }
  class "C5 Los stakeholders acuerdan vision, plan y arquitectura" as C5 {
    evidencia : el plan se acepta en esta revision
    la sancion de avance se niega y consta
  }
}

package "FAIL" {
  class "C4 El prototipo ejecutable muestra los riesgos mayores resueltos" as C4 {
    estado : NO SE CUMPLE
    la prueba de arquitectura esta bloqueada
    el arnes no esta en pie
    iteration/E1 sin ejecucion de CI
    el arbol integrado no contiene el prototipo
  }
}

package "SIN CRITERIO QUE LO EVALUE" {
  class "C6 Gasto real frente al planificado aceptable" as C6 {
    estado : HUERFANO
    el SAD lo remite al Iteration Assessment
    el plan no lo declara entre sus criterios
    Iteration Assessment en estado Inception
  }
}

package "El plan anade dos criterios que el SAD no nombra" {
  class "P4 Los diez casos de uso especificados" as P4 {
    estado : CUMPLE
  }
  class "P5 Design Model fija las dos auditorias y el instante" as P5 {
    estado : CUMPLE
  }
}

class "VEREDICTO DE ESTA LENTE" as V {
  criterios_del_hito : 6
  cumplen : 4
  falla : 1
  huerfano : 1
  major_abiertos : 9
  critical_abiertos : 0
  veredicto : No-Go
}

C1 --> V
C2 --> V
C3 --> V
C5 --> V
C4 --> V
C6 --> V
P4 ..> V : cumplen y no compensan
P5 ..> V

note bottom of C4
  Una arquitectura que solo se describe no retira ningun
  riesgo, y el plan lo declara asi en su objetivo O1:
  la diferencia entre una arquitectura candidata y una
  probada es el proposito entero de Elaboration.
end note

note bottom of C6
  Un criterio de hito sin dueno ni item no se verificara.
  El gasto real es el dato con el que el stakeholder
  decide si el remedio de otra iteracion es sostenible.
end note
@enduml
```

**Lo que el stakeholder respondió en esta revisión.** Esta lente es la que pregunta al stakeholder si acepta el plan y si sanciona el avance. Sus respuestas son el registro.

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| ¿Aceptas el Iteration Plan de esta iteración — su alcance declarado (los diez casos de uso especificados, tres ejecutados contra sustitutos), su secuencia de 21 ítems de trabajo y los compromisos de recursos que declara (22 roles de agente en Elaboración, sin recurso humano del equipo más allá del gate CON-015 y de esta sanción)? | **Yes** | **Stakeholder confirmation: CONFIRMED** — el plan de la iteración queda aceptado. La aceptación es del plan de Elaboración iteración 1, con el alcance y los recursos que la pregunta enunció |
| Revisión del hito LCA, veredicto No-Go, 0 Critical y 9 Major abiertos, el criterio que define la fase incumplido: ¿sancionas avanzar más allá del hito de Arquitectura del Ciclo de Vida (LCA)? | **No** | **Stakeholder sanction: REFUSED** — la fase no avanza. La pregunta enunció los nueve Major con su defecto literal y su lente emisora, de modo que la negativa se dio con todos a la vista |
| Algo que el equipo deba saber — una decisión, una corrección, una prioridad. | «Vamos a corregir todo antes de pedir ir a otra fase» | **Orden registrada**: corregir todos los hallazgos abiertos antes de volver a solicitar el paso a otra fase. Es la instrucción vigente del rework |

**Stakeholder confirmation: CONFIRMED** — el plan de Elaboración iteración 1 queda aceptado por el stakeholder en esta revisión.

**Stakeholder sanction: REFUSED** — la sanción de avance más allá del hito de Arquitectura del Ciclo de Vida no se concede. El hito no se alcanza y la fase no avanza a Construction.

**La orden de rework, y qué abarca.** «Vamos a corregir todo antes de pedir ir a otra fase» es la instrucción del stakeholder y esta revisión la registra tal cual, sin ampliarla: abarca todos los hallazgos abiertos del hito —nueve Major y ocho Minor entre las cuatro lentes— y su cumplimiento se verifica releyendo el contenido corregido, no leyendo el texto del cierre. No se le atribuye condición, límite ni prohibición que el stakeholder no enunciara.

```plantuml
@startuml
title Intercambio de sancion de esta revision - dos preguntas, dos respuestas y lo que queda registrado

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Lo que pregunto esta lente" {
  class "P1 Aceptacion del Iteration Plan\ncon su alcance y sus recursos" as Q1
  class "P2 Sancion de avance mas alla del LCA\ncon veredicto No-Go, 0 Critical y\n9 Major enunciados en la pregunta" as Q2
  class "P3 Algo que el equipo deba saber" as Q3
}

package "Lo que el stakeholder responde" {
  class "Yes" as A1
  class "No" as A2
  class "corregir todo antes de pedir\nir a otra fase" as A3
}

package "Lo que queda registrado" {
  class "Stakeholder confirmation : CONFIRMED\nel plan de la iteracion queda aceptado" as R1
  class "Stakeholder sanction : REFUSED\nla fase no avanza" as R2
  class "Orden de rework vigente\nsobre los hallazgos abiertos del hito" as R3
}

Q1 --> A1
Q2 --> A2
Q3 --> A3
A1 --> R1
A2 --> R2
A3 --> R3

note bottom of R2
  La negativa se dio con los nueve Major enunciados
  dentro de la pregunta, cada uno con su defecto literal
  y su lente emisora. No se deduce de ella ninguna
  condicion que el stakeholder no enunciara.
end note

note bottom of R3
  Se registra la orden en sus palabras y sin ampliarla:
  corregir todo antes de volver a pedir el avance.
  El alcance declarado no se toca para pagarla.
end note
@enduml
```

#### Acciones que quedan abiertas, con su dueño y su condición de cierre

| Orden | Clave | Sev. | Dueño | Qué cierra el defecto — verificación, no promesa |
|---|---|---|---|---|
| 1 | `Implementation Model#F3` (Code Reviewer) | Major | Software Architect, y después Implementer | El nivel de permiso se resuelve sólo desde un token validado y el sustituto es inerte fuera de desarrollo. Es primero porque mientras el nivel privilegiado se resuelva desde una cabecera que el cliente escribe, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada |
| 2 | `Implementation Model#F1`, `#F2`, `#F4`, `#F5` (Code Reviewer) | Major | Implementer · Integrator | El grafo de proyectos coincide con la vista de implementación del SAD; la capa visual implementa CON-019; ningún nombre de atributo de AD es literal y el arranque falla con configuración obligatoria ausente; la cola de reintento y las cuatro clases sin prueba tienen su caso. Comprobación de F5: el escenario de AC-005 es ejecutable |
| 3 | `Use-Case Model#F2` (Reviewer) | Major | System Analyst | `model_query_traces(COMP-005, upstream)` y `model_query_traces(COMP-006, upstream)` devuelven sus nueve aristas `Realizes` sin marca de sospecha |
| 4 | `Design Model#F1` (Reviewer) | Major | Designer | `model_query_traces(INT-011, both)` devuelve lo que la fila declara: las tres derivaciones y la implementación |
| 5 | `Iteration Plan#F3` (esta lente) | Major | Project Manager | Una sola lista de criterios de LCA, con ítem de trabajo y condición verificable para la credibilidad del plan de Construction y para el gasto real frente al planificado |
| 6 | `Implementation Model#F1` (Reviewer) | Major | Integrator · Tester · Configuration Manager | El incremento se integra, la CI de la rama de integración registra una ejecución, la prueba de arquitectura corre y el Test Evaluation Summary informa de un resultado en lugar de un bloqueo. Sin ejecución no se declara ninguna misión cumplida |
| 7 | `Iteration Plan#F4`, `Risk List#F3`, `Implementation Model#F6` a `#F9`, `Test Evaluation Summary#F2`, `Test Case#F1` | Minor | Project Manager · Implementer · Test Manager · Test Designer | Cada uno con la condición que su propio hallazgo escribe. No retienen la puerta; la orden del stakeholder los abarca y se corrigen en el turno siguiente de su dueño |

**El orden no es una preferencia y se sostiene en dos razones.** La acción 1 va antes que todas porque un veredicto de aprobación sobre un árbol donde cualquiera alcanza el nivel de RRHH afirmaría que las rutas de RRHH funcionan cuando lo único que se sabe es que cualquiera las alcanza. Y las acciones 5 y 6 van antes de volver a solicitar la sanción, porque el stakeholder ha pedido corregir todo antes de pedir el paso a otra fase, y una solicitud de sanción sobre una lista de criterios incompleta o sobre un incremento sin ejecutar repetiría exactamente lo que esta revisión registra.

**Ninguna acción de esta tabla toca alcance declarado.** Cero líneas de `FR`, `NFR`, `CON`, `AC` o `BG` se mueven: las siete son corrección de contenido, de traza, de integración o de prueba dentro de lo ya declarado. Ninguna exige una decisión que el stakeholder no haya tomado ya, y por eso esta lente no eleva ninguna pregunta nueva.

#### El gasto medido, y lo que esta revisión no convierte en cifra

| Cantidad | Qué se registra | Lo que no se hace |
|---|---|---|
| Trabajo de agente | El gasto medido de las fases cerradas consta en la tabla de medición del proyecto, en tokens y en tiempo transcurrido | No se suma con la cola humana, no se convierte en velocidad por iteración y no se usa para fijar un tope: CON-009 lo prohíbe al equipo |
| Cola humana | La espera del stakeholder en esta revisión y el techo de 14 días del gate CON-015, medidos y reportados aparte | No se estima y no se proyecta una fecha |
| Gasto de esta iteración | No se declara: la fase no ha cerrado y su gasto medido se registra en el Iteration Assessment cuando cierre | No se inventa un valor de avance, y el pronóstico del plan consta como `[ASSUMPTION — requires validation]` |

Lo que sí se registra como defecto es `Iteration Plan#F4`: el ancla de gasto del plan suma dos registros de la misma fase cerrada. Es materia de esta lente porque la cifra que se le da al stakeholder tiene que poder auditarse, y una suma de dos registros del mismo hecho no es una medición de fase.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Lo que el stakeholder respondió en esta revisión, registrado literalmente.**

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| ¿Aceptas el Iteration Plan de esta iteración — su alcance declarado (los diez casos de uso especificados, tres ejecutados contra sustitutos), su secuencia de 21 ítems de trabajo y los compromisos de recursos que declara (22 roles de agente en Elaboración, sin recurso humano del equipo más allá del gate CON-015 y de esta sanción)? | **Yes** | **Stakeholder confirmation: CONFIRMED** — el plan de Elaboración iteración 1 queda aceptado, con el alcance y los recursos que la pregunta enunció |
| Revisión del hito LCA, veredicto No-Go, 0 Critical y 9 Major abiertos, el criterio que define la fase incumplido: ¿sancionas avanzar más allá del hito de Arquitectura del Ciclo de Vida (LCA)? | **No** | **Stakeholder sanction: REFUSED** — la fase no avanza. La negativa se dio con los nueve Major enunciados |
| Algo que el equipo deba saber — una decisión, una corrección, una prioridad. | «Vamos a corregir todo antes de pedir ir a otra fase» | **Orden de rework registrada**, que es la instrucción vigente |

**Stakeholder confirmation: CONFIRMED** — el plan de Elaboración iteración 1 queda aceptado por el stakeholder en esta revisión.

**Stakeholder sanction: REFUSED** — la sanción de avance más allá del hito de Arquitectura del Ciclo de Vida no se concede. El hito no se alcanza y la fase no avanza a Construction.

**La orden de rework, y qué abarca exactamente.** «Vamos a corregir todo antes de pedir ir a otra fase» abarca los diecinueve hallazgos abiertos del hito —nueve Major y diez Minor entre las cuatro lentes— y su cumplimiento se verifica releyendo el contenido corregido, no leyendo el texto del cierre. No se le atribuye condición, límite ni prohibición que el stakeholder no enunciara, y no autoriza a tocar una línea de alcance declarado para pagarla.

**Conflictos entre lentes: cuatro, los cuatro arbitrados, ninguno vivo.**

| Conflicto | Lentes | Arbitraje |
|---|---|---|
| `Implementation Model#F1` registrado por dos lentes con objetos distintos | Reviewer y Code Reviewer | No hay conflicto de juicio: el del Reviewer es el estado de la integración —el incremento no está fusionado ni probado— y el del Code Reviewer es la divergencia del grafo de módulos contra el SAD. Son defectos independientes sobre el mismo artefacto y se consolidaron como dos claves con dos condiciones de cierre. Ninguna compensa a la otra: cerrar el grafo no integra el árbol, e integrar el árbol no corrige el grafo |
| Quién va primero: `Implementation Model#F3` (identidad) o el conjunto de correcciones de código | Reviewer y Management Reviewer | Ambas lentes coinciden en la identidad primero y la razón es la misma desde dos ángulos: mientras el nivel privilegiado se resuelva desde una cabecera que el cliente escribe, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada. Se arbitró a favor de esa precedencia sin cambios |
| Quién va primero entre los Minor: `Software Architecture Document#F6` o `Risk List#F1` | Reviewer y Management Reviewer | Las dos lentes registran la omisión del cuadro de riesgo del SAD y el recuento por banda del registro, y discrepan sólo en el orden. Se arbitra por **consumo**: el recuento por banda del Risk List lo lee el stakeholder para saber cuánta exposición Significant queda viva, así que va primero; el cuadro del SAD lo lee quien dimensiona la prueba y va después |
| `Iteration Plan#F3` registrado contra el plan y no contra el SAD | Management Reviewer y Reviewer | No hay conflicto: la lente de gestión identificó que la lista incompleta es del plan, que es su dueño, y declaró expresamente que no lo registra también contra el SAD para no contar dos veces el mismo defecto. Se respeta la partición |

Ninguna lente registró un defecto bajo la clave de otra, y ningún defecto del hito quedó registrado por dos lentes con dos claves para el mismo objeto.

**Acciones abiertas: dueño, orden y condición verificable de cierre.**

| Orden | Clave | Sev. | Dueño | Qué cierra el defecto — verificación, no promesa |
|---|---|---|---|---|
| 1 | `Implementation Model#F3` (Code Reviewer) | Major | Software Architect, después Implementer | El manejador OIDC está registrado con las cuatro claves `Oidc:*` y el nivel de permiso se deriva de un claim del token; cualquier sustituto es inerte fuera de desarrollo y no acepta el nivel del cliente |
| 2 | `Implementation Model#F1`, `#F2`, `#F4`, `#F5` (Code Reviewer) | Major | Implementer · Integrator | El grafo de proyectos coincide con la vista de implementación del SAD; la capa visual implementa CON-019; ningún nombre de atributo de AD es literal y el arranque falla con configuración obligatoria ausente; la cola de reintento y las cuatro clases sin prueba tienen su caso |
| 3 | `Iteration Plan#F3` (esta lente de gestión) | Major | Project Manager | Una sola lista de criterios de LCA, con ítem de trabajo y condición verificable para la credibilidad del plan de Construction y para el gasto real frente al planificado |
| 4 | `Use-Case Model#F2` (Reviewer) | Major | System Analyst | `model_query_traces(COMP-005, upstream)` y `model_query_traces(COMP-006, upstream)` devuelven sus nueve aristas `Realizes` sin marca de sospecha |
| 5 | `Design Model#F1` (Reviewer) | Major | Designer | `model_query_traces(INT-011, both)` devuelve lo que la fila declara: las tres derivaciones y la implementación |
| 6 | `Implementation Model#F1` (Reviewer) | Major | Integrator · Tester · Configuration Manager | El incremento se integra, la CI de la rama de integración registra una ejecución, la prueba de arquitectura corre y el Test Evaluation Summary informa de un resultado en lugar de un bloqueo |
| 7 | `Risk List#F1` (Reviewer) | Minor | Project Manager | Los dos recuentos por banda cuadran con la tabla y con la escala: cinco Significant y tres Moderate vigentes |
| 8 | `Risk List#F3` y `Software Architecture Document#F6` (Management Reviewer y Reviewer) | Minor | Project Manager · Software Architect | La ficha de R009 registra que su señal de disparo se cumplió y aplica la contingencia; las dos tablas de riesgo del SAD no enumbran un registro de diez |
| 9 | `Iteration Plan#F4`, `Test Evaluation Summary#F2`, `Test Case#F1`, `Implementation Model#F6` a `#F9` | Minor | Project Manager · Test Manager · Test Designer · Implementer | Cada uno con la condición que su propio hallazgo escribe. Ninguno retiene la puerta; la orden del stakeholder los abarca |

**El orden no es una preferencia y se sostiene en tres razones.** La acción 1 va antes que todas porque un veredicto de aprobación sobre un árbol donde cualquiera alcanza el nivel de RRHH afirmaría que las rutas de RRHH funcionan cuando lo único que se sabe es que cualquiera las alcanza. La acción 3 va antes de volver a pedir la sanción porque una solicitud sobre una lista de criterios incompleta repetiría exactamente lo que esta revisión registra. Y las acciones 4 a 6 van al final del bloque Major pero antes de la nueva solicitud, porque una prueba no se ejecuta sobre un árbol que no está integrado y el árbol no se integra mientras su revisión esté con cambios pedidos.

**Ninguna acción de esta tabla toca alcance declarado.** Cero líneas de `FR`, `NFR`, `CON`, `AC` o `BG` se mueven: las nueve son corrección de contenido, de traza, de integración o de prueba dentro de lo ya declarado.

**Escalamiento: uno activado, al canal que le corresponde.**

| Comprobación | Resultado | Acción |
|---|---|---|
| Hallazgo fuera de plazo | Ninguno — la iteración acaba de cerrar y el ledger no registra vencimientos | Sin escalamiento por plazo |
| Non-compliance de procedimiento | Ninguna — las tres lentes convocadas ejecutaron y los trece artefactos estaban en su estado persistido | Sin escalamiento por procedimiento |
| Patrón sistémico | **Sí.** Es la tercera vez en dos fases que una tabla derivada deja de coincidir con su dueño cuando éste cambia: `Software Architecture Document#F6` (cuadro de riesgo de ocho frente a diez), `Risk List#F1` (recuento por banda) y `Iteration Plan#F4` (ancla de gasto), más los dos recuentos que Inception ya registró en la misma clase | **Se eleva al Configuration and Change Management Board como riesgo de proceso**, con las claves nombradas. La causa es de práctica, no de rol: cada tabla derivada se recompone de memoria al reescribir el documento vecino. El remedio propuesto al tablero es una comprobación de cierre —toda tabla que enumere o cuente elementos de un registro ajeno se recompone contra ese registro antes de persistir— y no un cambio de alcance ni una reapertura de ninguna decisión |

**Lo que esta revisión no pide.** No pide producir un artefacto OPTIONAL: los seis están evaluados por el Development Case, ninguno disparado, y esta revisión no reabre esa decisión. No pide recortar alcance para que el hito cierre, que es lo que CON-009 y la condición de la aceptación de riesgos de STK-001 prohíben. No pide la Iteration Assessment: su dueño la escribe en el punto de contacto posterior. No reabre la pregunta fuera de ciclo.

**El gasto medido, y lo que esta revisión no convierte en cifra.**

| Cantidad | Qué se registra | Lo que no se hace |
|---|---|---|
| Trabajo de agente | El gasto de las fases cerradas consta en la tabla de medición del proyecto, en tokens y en tiempo transcurrido, con los relojes separados | No se suma con la cola humana, no se convierte en velocidad por iteración y no se usa para fijar un tope: CON-009 lo prohíbe al equipo |
| Cola humana | La espera del stakeholder en esta revisión y el techo de 14 días del gate CON-015, medidos y reportados aparte | No se estima y no se proyecta una fecha |
| Gasto de esta iteración | No se declara: la fase no ha cerrado y su gasto medido se registra en el Iteration Assessment cuando cierre | No se inventa un valor de avance |

No se reporta eficiencia de eliminación de defectos: exige defectos hallados en prueba frente a defectos hallados en revisión, y la prueba de esta iteración no se ejecutó —una tasa sobre cero ejecuciones no es un cero, es una ausencia—. No se reporta esfuerzo de rework: exige horas medidas, unidad que este sistema no produce.

### Code Reviewer lens
<!-- review: Elaboration I2 -->

Cada cierre de esta pasada se hizo contra el contenido del árbol y no contra el texto del cierre: el código de la rama `feature/E1-R005` se leyó fichero por fichero antes de resolver, y la resolución cita la línea o la prueba que la sostiene.

| Clave previa | Criterio | Decisión | Qué lo sostiene |
|---|---|---|---|
| `Implementation Model#F1` | `design-divergence` | **Resuelta** | `Portal.Contracts` es hoja (INT-001 a INT-005); las cinco de persistencia en `Portal.Persistence` (INT-006 a INT-010); `Portal.News` presente; el SAD declara la raíz de composición como excepción de la regla 1 con su razón en ADR-001 |
| `Implementation Model#F2` | `design-divergence` | **Resuelta** | `_Layout.cshtml`, `_ViewImports`, `_ViewStart` y `wwwroot/css/portal.css` con los tokens literales del diseño y SS-U-15 |
| `Implementation Model#F3` | `design-divergence` | **Resuelta** | Sustituto retirado sin declarar tipo; manejador OIDC registrado; nivel sólo desde el principal validado; prueba con cabecera delatora |
| `Implementation Model#F4` | `design-divergence` | **Resuelta** | Ningún literal de atributo en código; mapa sin valores por defecto con `Validar()`; arranque valida antes de `Build()` |
| `Implementation Model#F5` | `untested-delivery` | **Re-registrada, persiste** | Tres de las cuatro clases ya se prueban; el adaptador LDAP no, y es donde vive R001 |
| `Implementation Model#F6` | `contained-defect` | **Resuelta** | `CompositorDeDias` recibe `DateOnly hoy`; no consulta el reloj ambiente |
| `Implementation Model#F7` | `contained-defect` | **Resuelta** | La vista pinta `FilaDeHistorico`; la conversión está en el page model |
| `Implementation Model#F8` | `contained-defect` | **Resuelta** | `AlmacenDelPortal` y las cinco interfaces con ámbito de petición |
| `Implementation Model#F9` | `contained-defect` | **Rechazada y re-registrada como F10** | El defecto no era inválido: su consecuencia escaló de contenida a consumida al convertirse el límite en el criterio de salida E13 |

**Por qué F9 se rechaza en lugar de cerrarse.** El defecto sigue vivo en el árbol y la corrección no lo tocó. Lo que cambió es su consecuencia: cuando la única consecuencia era un desajuste entre la entrega y un plan que asignaba UC-010 a Construction It-1, el defecto no lo consumía ningún rol y era Minor. En esta iteración el plan convirtió ese límite en criterio de salida —E13—, de modo que ahora el Tester dimensiona la prueba contra un criterio que el árbol incumple. Un criterio no puede cambiar de severidad conservando su clave, así que se rechaza la clave con la razón escrita y se re-registra el mismo defecto bajo su criterio correcto.

**Los tres Major nuevos y de dónde salen.** `F12`, `F11` y buena parte de `F10` no vienen de trabajo descuidado: vienen de que esta iteración hizo lo correcto. Endurecer la regla 1 del SAD para que nombre lo que la frontera necesita —quién valida el token y de dónde puede salir el nivel— es lo que hace visible que el page model nombra dominio; y activar el mecanismo OIDC real es lo que deja la comprobación de audiencia a la vista. Un arreglo que no abriera la puerta vecina habría sido un arreglo que no tocó el fondo. Lo que no puede pasar es que los dos queden abiertos: el de audiencia, porque es un control de seguridad desactivado sobre el canal del que sale el nivel privilegiado; el de la regla 1, porque mientras el SAD se contradiga consigo mismo el criterio E7 no es verificable por nadie.

```plantuml
@startuml
title Estado del ledger de esta lente sobre el Implementation Model al cerrar la revision de PR #1
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Cerradas en esta pasada - 7" {
  class "F1 grafo de modulos\nResuelta" as C1
  class "F2 capa visual CON-019\nResuelta" as C2
  class "F3 identidad federada\nResuelta" as C3
  class "F4 configuracion y arranque\nResuelta" as C4
  class "F6 reloj inyectable\nResuelta" as C5
  class "F7 conversion fuera de la vista\nResuelta" as C6
  class "F8 almacen por peticion\nResuelta" as C7
}

package "Abiertas - 5, cuatro Major" {
  class "F12 audiencia del token\nMajor · nuevo\nbloquea el nivel privilegiado" as O1
  class "F11 regla 1 fuera de Program.cs\nMajor · nuevo\nSAD se contradice consigo mismo" as O2
  class "F5 adaptador LDAP\nMajor · persiste\ndonde vive R001" as O3
  class "F10 UC-010 sobre E13\nMajor · re-registrada\nfrontera de iteracion" as O4
  class "F13 4.9 enumera cinco de siete\nMinor · nuevo\nderiva documental" as O5
}

package "Sustituida - 1" {
  class "F9 contained-defect\nRechazada: su consecuencia escalo\nel defecto vive en F10" as S1
}

C1 --> O1 : el arreglo endurecio\nla regla 1 y activo\nel mecanismo real
O1 --> S1 : un criterio que cambia\nde consecuencia no conserva su clave

note right of O1
  Primero en el orden de rework: mientras el
  valor de audiencia no se compruebe, ninguna
  observacion sobre las rutas de RRHH significa
  nada, porque el nivel se alcanza con un token
  ajeno al portal.
end note

note right of O2
  Su dueño no es el Implementer: es el Software
  Architect. La regla 1 pide algo que las dos
  filas del SAD se prohiben entre si.
end note

note bottom of O3
  Cierra el ultimo hueco de cobertura real. Las
  otras tres clases que F5 nombraba ya tienen
  prueba propia, de caja negra y de caja blanca.
end note
@enduml
```

**Orden de cierre recomendado, y por qué ese.** `F12` primero: es un control de seguridad desactivado sobre el canal del que sale el nivel privilegiado, y mientras esté abierto ninguna observación sobre las cinco rutas auditadas de NFR-003 es interpretable, porque el nivel RRHH se alcanza con un token emitido para otro cliente del realm. `F11` segundo, y su dueño es el Software Architect y no el Implementer: la regla 1 pide algo que dos filas del SAD se prohíben entre sí, y el arreglo es una decisión de contrato —que `INT-002` entregue el día ya resuelto para presentación— o una excepción tan explícita como la de la raíz de composición. `F10` tercero y es el más barato de los cuatro: una línea de código o una línea de plan, y las dos son correctas. `F5` cuarto, porque es el único que no bloquea ninguna interpretación y sí cierra el último hueco de cobertura real. `F13` al final, con `F5`, porque es documentación.

**Ninguno de los cinco exige una decisión del stakeholder.** Los cinco son corrección de contenido dentro del alcance declarado: no tocan requisito, exclusión ni restricción. `F10` podría parecerlo —cambia qué se construye en qué iteración— pero las dos salidas que propone están dentro de lo declarado y la elección es del equipo, no del patrocinador.

## Disposition
### Reviewer lens
<!-- review: Elaboration I2 -->

**Disposición de la lente técnica: No-Go.** El hito LCA no se alcanza en esta iteración. Cuatro Major y tres Minor abiertos, ninguno Critical.

```plantuml
@startuml
title Distribucion de defectos de la lente tecnica - severidad por artefacto, LCA Elaboracion iteracion 2

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Major - 4" {
  class "Use-Case Model\n1 Major\nF3 doce aristas en sospecha" as M1
  class "Design Model\n2 Major\nF2 INT-002 sin contrato de ADR-008\nF3 CLS-028 Guid frente a varchar" as M2
  class "Implementation Model\n1 Major\nF1 integracion no probada" as M3
}

package "Minor - 3" {
  class "Software Architecture Document\n1 Minor\nF7 cuadro de riesgo duplicado" as m1
  class "Iteration Plan\n1 Minor\nF3 E9 nombra tres de doce" as m2
  class "Vision\n1 Minor\nF1 control de version atrasado" as m3
}

class "Causa comun de tres de los cuatro Major" as CAUSA {
  adr008 : cambio la forma de INT-002
  sad : se persiguio el contrato nuevo
  design : no bajo al Design Model
  usecase : nadie reviso las aristas
  efecto : tres artefactos, un solo defecto
}

M2 --> CAUSA
M1 --> CAUSA

note right of CAUSA
  No son tres defectos independientes: son
  un cambio de contrato que no se propago.
  Corregir el Design Model y confirmar las
  aristas cierra los tres Major de contenido.
  El cuarto Major es de estado de la
  integracion y se cierra integrando.
end note

note bottom of M3
  Es el unico Major que no se cierra
  escribiendo un documento: exige que el
  arbol se construya, se pruebe y se fusione.
end note
@enduml
```

#### Disposición por artefacto

| Artefacto | Disposición de esta lente | Base |
|---|---|---|
| Use-Case Model | **No aprobado** — 1 Major abierto | `F3`: doce aristas `Realizes` en sospecha, tres familias, una causa |
| Design Model | **No aprobado** — 2 Major abiertos | `F2`: `INT-002` no entrega el contrato que ADR-008 fija. `F3`: `CLS-028` con dos tipos para la misma columna |
| Implementation Model | **No aprobado** — 1 Major abierto, más los de la lente de código | `F1`: el incremento no está integrado, no se construye en ninguna rama y no se ha probado |
| Software Architecture Document | **Aprobado con cambios** — 1 Minor | `F7`: cuadro de riesgo duplicado. El contenido de decisión está completo y es coherente |
| Iteration Plan | **Aprobado con cambios** — 1 Minor | `F3`: E9 nombra tres elementos donde el hecho alcanza doce |
| Vision | **Aprobado con cambios** — 1 Minor | `F1`: su control de versión describe la iteración anterior y cita el hito LCO |
| Risk List | **Aprobado** | Sin defecto de esta lente |
| Supplementary Specification | **Aprobado** | Sin defecto de esta lente |
| Test Case | **Aprobado** | Sin defecto de esta lente; `AC-001` ya tiene sus dos aristas |
| Test Evaluation Summary | **Aprobado** | Sin defecto de esta lente; declara la ausencia y no la rellena |
| Change Request | **Aprobado** | Sin defecto de esta lente |
| Development Case | **Aprobado** | Sin defecto de esta lente |

**Un Minor no retiene la puerta y un aprobado no es una opinión favorable.** Los seis artefactos aprobados lo están porque esta lente no les encontró defecto, no porque su contenido sea exhaustivo: los tres que llevan Minor abierto tienen dueño y se corrigen en su siguiente turno, sin que el hito espere por ellos.

#### Veredicto de disposición sobre PR #1

`scm_get_pull_request_review_state(1)` devolvió `CHANGES_REQUESTED` antes de esta pasada, con los cuatro Major de la lente de código abiertos —`F12` audiencia, `F11` regla 1, `F10` UC-010, `F5` adaptador LDAP sin prueba—. **Esta pasada no aprueba sobre esos bloqueantes**: se ha emitido `request_changes` restableciendo el bloqueo con su lista, porque la revisión consolidada es una sola y aprobar habría borrado el dictamen del Code Reviewer. El PR permanece abierto y converge en la iteración siguiente; retener no es omitir.

**Lo que la retención no dice.** No dice que el diff esté mal construido ni que el trabajo de la iteración no haya avanzado: cinco claves Major de esta lente están cerradas por verificación en el árbol —el grafo de módulos, la capa visual con su Layout y sus tokens, el mecanismo OIDC con el sustituto retirado, la configuración validada al arrancar sin nombres de atributo en código, y el reloj fuera de la clase de dominio—. Dice que el criterio que define la fase no se cumple mientras el incremento no esté integrado y probado, y que dos artefactos que fijan la forma de lo que se compila tienen defectos que un Implementer tendría que decidir por su cuenta.

#### Qué hará que esta lente cambie su veredicto

1. `Design Model#F2` y `F3` corregidos, con el contrato presentable declarado en `Portal.Contracts` y `ElementoAfectado : string`.
2. Los cuatro Major de código de PR #1 cerrados con su condición escrita, y las cinco CR `priority:high` ejecutadas.
3. La contradicción interna del SAD que `F11` señala resuelta por el Software Architect.
4. PR #1 en `APPROVED`, fusionado en `iteration/E1`, con la CI de esa rama verde después de la fusión.
5. El Test Evaluation Summary con una ejecución real de los escenarios de producto y las cuatro propiedades de AC-005 medidas por separado.
6. `Use-Case Model#F3` cerrado con las doce aristas contrastadas y el marcador retirado en el grafo.

Con los cinco primeros, esta lente levanta el `No-Go` sobre el criterio de fase aunque quede algún Minor. Con el sexto, además, deja de haber arista en sospecha al cierre — que es el criterio E9 del plan y la condición que R012 registra.

#### Lo que el stakeholder tiene que decidir, y lo que no

Nada de lo que retiene este hito requiere una decisión suya: son correcciones de contenido dentro del alcance ya declarado, y ningún Critical ha escalado desde esta lente. Lo único que esta pasada somete a su juicio es lo que el Iteration Plan ya declara como LCA-6 y que el Management Reviewer pondrá en la pregunta de sanción: el gasto de Elaboración It-1 —96 735 222 tokens frente a los 33 M que su plan pronosticó— y si el remedio de otra iteración es sostenible. CON-009 prohíbe al equipo fijar un tope y ninguna corrección de esta lista recorta alcance para caber en una estimación.

### Business Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

**Veredicto de esta lente: BR-OK-INACTIVE — disciplina NO APLICABLE por §4, sostenido. 0 Critical, 0 Major, 1 Minor. Esta lente no retiene el hito y no lo desbloquea.**

```plantuml
@startuml
title Veredicto de la lente de negocio - BR-OK-INACTIVE sostenido en el LCA de Elaboracion iteracion 2
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

class "Lo que esta lente comprueba" as C {
  c1 : la clasificacion de seccion 4 sostenida por hechos
  c2 : ninguna familia de negocio huerfana
  c3 : el puente de derivacion sin hueco
  c4 : las reglas declaradas con sus cuatro propiedades
  c5 : ningun mecanismo transversal como caso de uso
}

class "Lo que esta lente encuentra" as F {
  critical : 0
  major : 0
  minor : 1
  info : 0
  defectos_de_negocio : ninguno
}

class "Lo que esta lente NO hace" as N {
  no_desbloquea_el_LCA : retira su objecion, que era ninguna
  no_certifica_calidad : casos de uso, umbrales,\narquitectura y codigo son de otras lentes
  no_declara_el_hito : el veredicto consolidado\nes del Review Coordinator
  no_abre_CR : el ledger no recibe trabajo de aqui
  no_emite_pregunta : ninguna duda consecuente queda abierta
}

class "El hito sigue retenido por" as R {
  lente_tecnica : 4 Major
  lente_de_codigo : 4 Major
  lente_de_gestion : el criterio que define la fase
}

C --> F
F --> N
N --> R

note bottom of F
  Un Minor de negocio no retiene la puerta por la
  definicion del proceso: no lo consume ningun rol
  para construir.
end note

note bottom of R
  La inactividad de Business Modeling no libera nada
  que otra lente este reteniendo: son ejes distintos.
end note
@enduml
```

#### Disposición por artefacto desde esta lente

| Artefacto | Disposición | Base |
|---|---|---|
| Development Case | **Aprobado** | Su única clave de esta lente cerrada; la reevaluación de OPTIONAL ejecutada contra los tres términos y contra los artefactos persistidos |
| Vision | **Aprobado** | Cubre los doce requisitos y las cinco reglas sin añadir alcance; BG-001 se declara no verificable en lugar de inventar la línea base. `Vision#F1` es de la lente técnica y no se re-registra |
| Use-Case Model | **Aprobado con cambios** — 1 Minor | `F1`: dos razones de volatilidad acreditan una ampliación del catálogo que SS-F-09 niega. Su Major abierto es de la lente técnica (`F3`) y consta con su dueño |
| Supplementary Specification | **Aprobado** | Sin defecto de esta lente; `SS-F-08`, `SS-F-14`, `SS-F-15` y `SS-R-10` sostienen las reglas declaradas con sus cuatro propiedades |
| Glossary | No evaluable | Disparador §5.2 no cumplido; reevaluación ejecutada |
| BUC, trabajadores, entidades de negocio y realizaciones de BUC | No evaluables | La disciplina está inactiva y ninguna de esas familias existe en el baseline |

**Un Minor no retiene la puerta y un aprobado no es una opinión favorable.** Los tres artefactos aprobados lo están porque esta lente no les encontró defecto de negocio, no porque su contenido sea exhaustivo: la calidad del modelo de casos de uso, de los umbrales no funcionales, de la arquitectura y del código son materia de las lentes técnica, de gestión y de código, y sus hallazgos abiertos constan en este mismo documento con su clave y su dueño.

#### Lo que esta lente aporta al veredicto del hito

Una confirmación acotada y una negativa explícita. La inactividad de Business Modeling está fundada en los hechos del alcance declarado y no solo en una fila del Development Case: los seis escenarios de §4 se descartaron uno a uno sobre el contenido de esta iteración, y la no ejecución de la disciplina no deja ninguna familia declarada con contenido de negocio sin destino nombrado en el baseline. **El puente de derivación no tiene hueco: doce requisitos declarados alcanzan diez casos de uso y ninguno queda sin origen.**

#### Lo que este veredicto no dice, para que no se lea de más

- **No desbloquea el LCA.** Retira su propia objeción, que era ninguna. El hito sigue retenido por cuatro Major de la lente técnica, cuatro de la lente de código y el criterio que define la fase, que la lente de gestión declara incumplido.
- **No certifica la calidad** de los diez casos de uso, ni los umbrales de NFR-001 a NFR-003, ni la arquitectura, ni el plan, ni el registro de riesgos, ni el incremento de código.
- **No declara alcanzado ningún criterio de salida ni cerrado el hito.** El veredicto consolidado es del Review Coordinator y la sanción es del stakeholder.
- **No libera nada de lo que otra lente retiene**, porque son ejes distintos: la inactividad de una disciplina no es un juicio sobre la calidad de las demás.

#### Ninguna duda consecuente abierta desde esta lente

El alcance y los objetivos fueron confirmados por el stakeholder, y FR-011 y FR-012 fueron confirmados como requisitos suyos. Ninguno de los defectos abiertos del hito toca una línea de alcance declarado. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder, y esta lente ni la reabre ni la convierte en requisito. **No se emite `REQUIRES_USER_INPUT`.**

### Management Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

#### Veredicto: No-Go

**El criterio que define Elaboration no se cumple, y por eso la fase no avanza.** De los seis criterios de salida de LCA que el Software Architecture Document declara, cuatro se sostienen y dos no. El que falla es el que da sentido a la fase entera: el prototipo ejecutable no muestra nada porque no se ha ejecutado. Los nueve Major abiertos del hito, ninguno Critical, y la negativa del stakeholder a sancionar el avance, confirman el veredicto desde tres lentes y desde la autoridad que lo concede.

**Los cuatro criterios que se sostienen, con su evidencia.**

- **C1 — visión del producto estable: CUMPLIDO.** Confirmada por el stakeholder en el LCO, con los doce requisitos y las cinco reglas de negocio intactos. Cero líneas de alcance movidas en cinco iteraciones.
- **C2 — arquitectura estable: CUMPLIDO.** Las cinco vistas 4+1 dibujadas, los seis subsistemas sin cambio de identificador desde Inception, las cinco interfaces con firma y seis decisiones estructurales documentadas con sus alternativas y sus consecuencias. La prueba de la estabilidad es que el despiece no cambió: ningún requisito llegado después de Inception pidió un séptimo subsistema.
- **C3 — los riesgos mayores tienen tratamiento asignado: CUMPLIDO.** R006 y R007 retirados con la sección del SAD y la clase del Design Model que eliminaron su causa. Los seis vigentes con dueño, mitigación y contingencia, y los cuatro Significant con la concesión de STK-001 y su condición. R009 se levanta con magnitud Significant y se evita, que es la distinción correcta: un riesgo que el equipo puede eliminar no se acepta.
- **C5 — los stakeholders acuerdan visión, plan y arquitectura: CUMPLIDO, y con un matiz que importa.** El stakeholder acepta el plan de la iteración y niega la sanción de avance. Las dos respuestas son compatibles: aceptar el plan de Elaboración iteración 1 es aceptar cómo se trabaja esta iteración; negar la sanción es negar que el hito esté cumplido. La revisión registra las dos y no interpreta la primera como aprobación del producto.

**Los dos que no se sostienen, y por qué son distintos.**

- **C4 — el prototipo ejecutable muestra los riesgos mayores resueltos: NO CUMPLIDO.** No hay ejecución, así que no hay nada que muestre nada. La prueba de arquitectura se declara bloqueada; el árbol integrado no contiene el prototipo; la rama de integración no registra ninguna ejecución de CI; y el trabajo de pruebas de la CI termina en verde sin ejecutar prueba alguna porque no hay proyecto de prueba bajo `tests/`. R006 y R007 constan retirados por decisión estructural y la decisión se sostiene —se verifica leyendo el esquema— pero el criterio no es «la decisión está tomada», es «el prototipo ejecutable lo muestra», y eso no ha ocurrido.
- **C6 — gasto real frente al planificado aceptable: SIN CRITERIO QUE LO EVALÚE.** No es que falle: es que no existe como criterio verificable en ninguna parte. El SAD lo remite al Iteration Assessment y el plan no lo declara entre sus cinco. Y el Iteration Assessment está en estado Inception, de modo que tampoco hay artefacto que lo cubra. Esta lente no lo declara cumplido ni incumplido: declara que la puerta tiene un criterio sin dueño, y lo registra como `Iteration Plan#F3`.

#### Salud del proyecto en las cuatro dimensiones

```plantuml
@startuml
title Salud del proyecto al cerrar Elaboracion iteracion 1 - cuatro dimensiones y el estado global

hide empty members
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

[*] --> NO_SANCIONABLE : el criterio que define la fase no se cumple

state "NO SANCIONABLE" as NO_SANCIONABLE {
  state "Alcance - VERDE" as SCOPE
  state "Calendario - AMBAR" as SCHED
  state "Coste - VERDE" as COST
  state "Calidad - ROJO" as QUAL
  SCOPE : cero lineas de alcance movidas
  SCOPE : cero elementos no declarados
  SCHED : la fase necesitara It-2, que el roadmap preve
  SCHED : el remedio es otra iteracion, no alcance recortado
  COST : sin tope de gasto, ninguno fijado por el equipo
  COST : el ancla del plan suma dos registros de la misma fase
  QUAL : el incremento no se ejecuta
  QUAL : el nivel privilegiado se resuelve desde el cliente
  QUAL : nueve Major abiertos
}

state "SANCIONABLE" as OK
state "PARADO" as STOP

NO_SANCIONABLE --> OK : los nueve Major corregidos\ny la prueba ejecutada
NO_SANCIONABLE --> STOP : el stakeholder retira el encargo
OK --> [*] : la sancion de avance se concede

note bottom of QUAL
  Tres dimensiones verdes y una roja no se compensan:
  un proyecto rojo en una dimension no es un proyecto
  verde. La dimension roja exige compromiso de
  tratamiento antes de que la revision concluya, y el
  compromiso consta como orden del stakeholder.
end note

note bottom of COST
  Verde por ausencia de tope, no por merito: no hay
  presupuesto declarado y CON-009 prohibe al equipo
  fijar uno. El Minor F4 del plan no lo vuelve ambar
  porque ninguna decision se apoya en esa cifra.
end note
@enduml
```

**Alcance — verde, y es lo más firme del hito.** Cero líneas de alcance movidas en cinco iteraciones y cero elementos no declarados. Los doce requisitos declarados quedan refinados por diez casos de uso y los tres NFR tienen componente que responde por ellos. Las dos derivaciones que llegaron marcadas `[DERIVED]` fueron confirmadas por el stakeholder como requisitos suyos y ya no son inferencias. Ni el retraso ni el rework se ha pagado recortando o aplazando algo, que es la condición que el stakeholder puso a su aceptación de riesgos.

**Calendario — ámbar.** La fase necesitará su segunda iteración para entregar el incremento, y eso no es una desviación del roadmap: el plan de la fase tiene dos iteraciones y sitúa la solicitud de sanción de LCA en la segunda. Lo que sí es ámbar es que Elaboración It-1 no haya producido la arquitectura ejecutándose, que era su objetivo O1. El remedio aplicado es el que el proceso prevé —otra iteración dentro de la fase— y no alcance recortado.

**Coste — verde por ausencia de tope.** No hay presupuesto declarado y CON-009 prohíbe al equipo fijar uno. Ningún ítem de trabajo lleva tamaño, ninguna fecha se proyecta y ningún pronóstico se presenta como tope. El Minor F4 del plan no mueve esta dimensión: la cifra no gobierna ninguna decisión, pero se registra porque el dato que se le da al stakeholder tiene que poder auditarse.

**Calidad — rojo, y es la dimensión que gobierna el veredicto.** El incremento no se ejecuta; el nivel de permiso privilegiado se resuelve desde una cabecera que el cliente escribe, con un defecto `severity:blocker` y `priority:critical` aparcado sin dictamen; la capa visual no implementa el diseño que CON-019 declara obligatorio; y nueve Major están abiertos entre tres lentes.

#### Estado de los riesgos al cerrar la iteración

```plantuml
@startuml
title Diez riesgos al cerrar Elaboracion iteracion 1 - magnitud, tratamiento y tendencia

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "RETIRADOS - 2, con la seccion que elimino su causa" {
  class "R006 6 Moderate\nmolde unico de auditoria" as R6 {
    retira : dos entidades y dos operaciones
    cita : SAD ADR-004 y Design Model Portal.Audit
    sigue_vigente : la prueba que lo demuestra, no el riesgo
  }
  class "R007 6 Moderate\nhora ambigua de octubre" as R7 {
    retira : timestamptz y dos puntos de conversion
    cita : SAD ADR-003 y Design Model Portal.Clockings
    sigue_vigente : el caso de la noche del cambio, no el riesgo
  }
}

package "SIGNIFICANT VIGENTES - 5" {
  class "R001 9 huecos de atributos en AD" as R1 {
    estrategia : aceptar, con la concesion de STK-001
    tendencia : estable, se ejerce contra el sustituto
  }
  class "R003 12 cola del gate humano" as R3 {
    estrategia : aceptar, sin mitigacion del equipo
    acotacion : techo de 14 dias, sin estimacion
    tendencia : estable
  }
  class "R004 12 divergencia sustituto-real" as R4 {
    estrategia : aceptar, causa fijada por CON-014
    tendencia : estable
  }
  class "R005 9 hora sellada por el cliente" as R5 {
    estrategia : aceptar, causa fijada por CON-021
    tendencia : estable
  }
  class "R009 9 el arnes de prueba no esta en pie" as R9 {
    estrategia : evitar, el equipo lo controla
    tendencia : DISPARO OBSERVADO
    contingencia : aplicada, prueba bloqueada
  }
}

package "MODERATE VIGENTES - 3" {
  class "R002 6 adopcion del fichaje" as R2 {
    estrategia : aceptar
  }
  class "R008 6 controles del diseno sin FR" as R8 {
    estrategia : evitar por trazabilidad
  }
  class "R010 8 superficie del Design Model" as R10 {
    estrategia : evitar, sin disparo observado
  }
}

class "LECTURA DE LA TENDENCIA" as T {
  retirados_en_el_proyecto : 2, ambos en esta iteracion
  levantados_en_esta_fase : 2, R009 y R010
  disparos_observados : 1, R009
  significant_vivos : 5
  significant_aceptados_por_STK_001 : 4
}

R6 --> T
R7 --> T
R9 --> T

note bottom of T
  Un registro que solo envejece no es un registro vivo.
  Que Inception no retirara ninguno es correcto: la fase
  no ejecutaba el producto. Que esta fase haya retirado
  dos y levantado dos es la prueba de que el registro se
  trabaja. Lo que falta es el estado del disparo de R009.
end note

note bottom of R9
  Unico riesgo cuyo disparo el proyecto ha observado de
  hecho. La contingencia del propio registro se aplico:
  la prueba se declaro bloqueada y se escalo, en lugar de
  sustituirse por una lectura del codigo.
end note
@enduml
```

**La tendencia es favorable en el registro y desfavorable en la ejecución, y las dos cosas son verdad a la vez.** El registro se ha trabajado: dos riesgos retirados con cita verificable, dos levantados con dueño y magnitud calculada, cinco Significant vivos con tratamiento nombrado y cuatro de ellos con la concesión del stakeholder. Lo que no se ha movido es la ejecución: ningún riesgo se ha ejercido contra un escenario porque no hubo escenario que correr.

**Lo que esta revisión no declara.** No declara retirado ningún riesgo por decisión del equipo: R006 y R007 los retiró el diseño con el artefacto citado, que es la vía correcta. No declara contenido R009: su disparo ocurrió y su ficha todavía lo describe en futuro, y eso consta como `Risk List#F3`. No declara que ningún riesgo Significant haya dejado de estar aceptado por el stakeholder: los cinco vivos siguen en su banda y cuatro llevan la concesión.

#### Disposición por artefacto

| Artefacto | Hallazgos abiertos en el hito | Disposición desde esta lente |
|---|---|---|
| Software Architecture Document | 0 de esta lente; 1 Minor de la lente técnica (`F6`) | **Aprobado con cambios** — su clave propia de Inception cerrada y verificada contra el contenido; el Minor ajeno no retiene la puerta |
| Iteration Plan | 1 Major (`F3`) y 1 Minor (`F4`) de esta lente | **Rechazado** — dos listas de criterios de LCA dejan la puerta sin medida única |
| Risk List | 1 Minor (`F3`) de esta lente; 1 Minor de la lente técnica (`F1`) | **Aprobado con cambios** — las diez bandas se sostienen; falta el estado del disparo de R009 |
| Development Case | 0 | **Aprobado** — sólo deltas, contra la línea base IARI |
| Vision | 0 | **Aprobado** |
| Use-Case Model | 1 Major (`F2`) de la lente técnica | **Rechazado desde la lente técnica**; esta lente no lo re-registra |
| Supplementary Specification | 0 | **Aprobado** |
| Design Model | 1 Major (`F1`) de la lente técnica | **Rechazado desde la lente técnica**; esta lente no lo re-registra |
| Test Evaluation Summary | 1 Minor (`F2`) de la lente técnica | **Aprobado con cambios** — su veredicto de misión no cumplida es correcto y fundado |
| Test Case | 1 Minor de la lente técnica (`F1`) | **Aprobado con cambios** — no retiene la puerta |
| Implementation Model | 5 Major del Code Reviewer y 1 Major del Reviewer | **Rechazado desde esas lentes**; esta lente verifica que todos tienen dueño y trabajo asignado |
| Change Request | 0 | **Aprobado** — el ledger y sus guardas de arquitectura funcionan |
| Iteration Assessment | — | No se juzga desde aquí. Su ausencia de cobertura de esta fase es parte de `Iteration Plan#F3`, no un defecto suyo |
| Review Record | — | Este documento; su disposición es la de esta sección |

#### Por qué No-Go y no Go condicional

Un Go condicional habría declarado alcanzado un hito dejando por escrito que el criterio central falta. Aquí el criterio central no falta parcialmente: falta entero. La arquitectura no se ha ejecutado ni una vez en la rama sobre la que se emitiría el veredicto, y una arquitectura que sólo se describe no retira ningún riesgo — que es la definición del criterio, y la razón por la que el plan declara Elaboration como la fase que convierte una arquitectura candidata en una probada.

**Por qué no Critical.** Los nueve Major son corrección de contenido, de traza, de integración o de prueba dentro del alcance ya declarado. Ninguno exige una decisión que sólo el stakeholder pueda tomar: cero líneas de alcance se mueven, y ninguna toca presupuesto, seguridad en el sentido de una decisión de política, frontera de integración ni residencia de datos. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder, y esta revisión no la reabre.

**Por qué esto no es un fracaso de la fase.** El trabajo de Elaboración está hecho en su mayor parte: las cinco vistas, los seis subsistemas estables, las cinco interfaces con firma, el Design Model con las dos formas de auditoría y el instante sin ambigüedad, los diez casos de uso especificados, y dos riesgos retirados con cita. Lo que falta es el último tramo —dictamen, corrección, integración y ejecución— y es trabajo de la segunda iteración de la fase, que el roadmap ya prevé. El proceso tiene previsto el remedio: otra iteración, nunca alcance recortado ni un hito declarado cerrado sin la prueba.

**Lo que este veredicto no dice.** No dice que el producto esté mal: dice que no se ha ejecutado. No dice que el plan esté mal elegido: dice que su lista de criterios de hito está incompleta. No declara verificado ningún criterio de aceptación, ni retirado ningún riesgo, ni cerrada la iteración. No convierte en verde la dimensión de calendario, que sigue en ámbar.

**Ninguna duda consecuente abierta desde esta lente.** Las dos preguntas que eran del stakeholder se preguntaron y se respondieron en esta revisión: el plan, aceptado; la sanción de avance, negada. La orden de corregir todo antes de volver a pedir el paso a otra fase consta registrada. No se emite `REQUIRES_USER_INPUT`.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Veredicto consolidado de este documento: LCA NO ALCANZADO.** Las condiciones de cierre no se cumplen, la sanción de avance fue negada por el stakeholder, y la fase debe auto-iterar. Nueve Major abiertos, ninguno Critical, y el criterio que define Elaboration incumplido.

**Las condiciones del cierre, comprobadas una a una contra el ledger y contra el registro del stakeholder.**

| Condición | Estado | Dato del que sale |
|---|---|---|
| Cero hallazgos Critical abiertos | Cumple | 0 en los 34 registros del hito |
| Cero hallazgos Major abiertos | **No cumple** | 9 abiertos: campo `resolution` nulo en las nueve claves |
| Todos los artefactos leídos, ninguno sin leer | Cumple | 13 de 13 persistidos más el Implementation Model, cobertura 100 % |
| Los objetivos planificados de la iteración, alcanzados | **No cumple** | Cuatro de los seis criterios de LCA se sostienen; el del prototipo ejecutable falla y el de gasto real no tiene criterio que lo evalúe |
| Stakeholder confirmation: CONFIRMED | Cumple | El plan de la iteración queda aceptado |
| Stakeholder sanction: GRANTED | **No cumple** | Sanción negada; consta `REFUSED` en `Resolutions and Actions` |
| Integración del código de la iteración en el baseline con CI verde | **No cumple** | El PR del incremento está en `CHANGES_REQUESTED`; la rama de integración no registra ninguna ejecución de CI; el incremento no contiene el prototipo |

**Los tres estados posibles del veredicto y por qué este es el que es.** No es escalamiento Critical: cero hallazgos Critical, así que ninguna decisión queda reservada al stakeholder sin preguntar. No es el estado de alcance completo: nueve Major abiertos, un criterio de salida incumplido, la integración sin ejecución y la sanción negada, cada uno por sí solo suficiente para descartarlo. Es el estado intermedio: los hallazgos de este hito dejan al proyecto en condiciones de corregir y volver a intentar, no de avanzar. Grabar `requiresIteration: true` es lo que la evidencia sostiene; grabar `false` habría abierto falsamente la puerta de fase.

```plantuml
@startuml
title Veredicto del hito LCA en Elaboracion iteracion 1 — seis criterios de salida, cuatro sostenidos, uno incumplido y uno huerfano

skinparam shadowing false
skinparam classBackgroundColor #F5F5F5
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "CUMPLEN — 4" {
  class "C1 Vision del producto estable" as C1 {
    evidencia : cero lineas de alcance movidas
  }
  class "C2 Arquitectura estable y baselined" as C2 {
    evidencia : cinco vistas, seis subsistemas sin cambio de identificador
  }
  class "C3 Los riesgos mayores tienen tratamiento asignado" as C3 {
    evidencia : R006 y R007 retirados con la seccion citada
  }
  class "C5 Los stakeholders acuerdan vision, plan y arquitectura" as C5 {
    evidencia : el plan se acepta; la sancion se niega
  }
}

package "NO CUMPLE — 1" {
  class "C4 El prototipo ejecutable muestra los riesgos mayores resueltos" as C4 {
    estado : NO SE CUMPLE
    la prueba esta bloqueada
    iteration/E1 sin ejecucion de CI
    el arbol integrado no contiene el prototipo
  }
}

package "SIN CRITERIO QUE LO EVALUE — 1" {
  class "C6 Gasto real frente al planificado aceptable" as C6 {
    estado : HUERFANO
    el plan no lo declara
    el Iteration Assessment cubre Inception, no esta fase
  }
}

class "VEREDICTO CONSOLIDADO" as V {
  critical_abiertos : 0
  major_abiertos : 9
  minor_abiertos : 10
  criterios_cumplidos : 4 de 6
  sancion_stakeholder : REFUSED
  requiresIteration : true
  avance_a_Construction : NO
}

C1 --> V
C2 --> V
C3 --> V
C5 --> V
C4 --> V
C6 --> V

note bottom of C4
  Una arquitectura que solo se describe no retira
  ningun riesgo, y el plan lo declara asi en su
  objetivo O1: la diferencia entre una arquitectura
  candidata y una probada es el proposito entero
  de Elaboration.
end note

note bottom of C6
  No falla: no existe como criterio verificable en
  ninguna parte. El gasto real es el dato con el que
  el stakeholder decide si el remedio de otra
  iteracion es sostenible bajo CON-009.
end note

note bottom of V
  El veredicto sale de las condiciones, no del
  calendario. La fase necesitara su segunda iteracion
  y el roadmap ya la preve.
end note
@enduml
```

**Disposición por artefacto desde esta lente de coordinación.**

| Artefacto | Hallazgos abiertos | Disposición |
|---|---|---|
| Use-Case Model | 1 Major (`F2`, Reviewer) | **Rechazado** — nueve aristas `Realizes` sin confirmar retienen la puerta |
| Design Model | 1 Major (`F1`, Reviewer) | **Rechazado** — una fila de traza que el árbol no respalda retiene la puerta |
| Implementation Model | 6 Major y 4 Minor (5 Major y 4 Minor del Code Reviewer, 1 Major del Reviewer) | **Rechazado** — el incremento no está integrado, no está probado, diverge del SAD y lleva un blocker abierto |
| Iteration Plan | 1 Major (`F3`, Management Reviewer) y 1 Minor (`F4`) | **Rechazado** — dos listas de criterios de LCA dejan la puerta sin medida única |
| Software Architecture Document | 1 Minor (`F6`, Reviewer) | **Aprobado con cambios** — sus cinco claves de Inception cerradas y verificadas contra el contenido; el Minor no retiene la puerta |
| Risk List | 2 Minor (`F1` Reviewer, `F3` Management Reviewer) | **Aprobado con cambios** — las diez bandas se sostienen; el recuento y el estado de R009 no |
| Test Evaluation Summary | 1 Minor (`F2`, Reviewer, ocurrencia 2) | **Aprobado con cambios** — su veredicto de misión no cumplida es correcto y fundado; el Minor es de redacción |
| Test Case | 1 Minor (`F1`, Reviewer) | **Aprobado con cambios** — cincuenta y siete casos con las cuatro propiedades de AC-005 separadas; el Minor es una arista |
| Supplementary Specification | 0 | **Aprobado** |
| Vision | 0 | **Aprobado** |
| Development Case | 0 | **Aprobado** — sólo deltas, contra la línea base IARI |
| Change Request | 0 | **Aprobado** — el ledger y sus guardas de arquitectura funcionan |
| Iteration Assessment | — | No se juzga desde aquí; su dueño la escribe en el punto de contacto posterior |

**Cuatro lentes con disposición, ninguna inactiva.** Technical/Reviewer, Business/BusinessReviewer y Management/ManagementReviewer ejecutaron y sus bloques constan. La Business Reviewer aporta una confirmación acotada —la inactividad de Business Modeling está fundada en los hechos del alcance y no sólo en una fila del Development Case— y una negativa explícita: no desbloquea el LCA, retira su propia objeción, que era ninguna. El hito está retenido por las lentes técnica, de gestión y de código.

**Lo que este veredicto no dice, para que no se lea de más.** No dice que el producto esté mal: dice que no se ha ejecutado. No dice que la arquitectura esté mal elegida: sus cinco vistas están dibujadas y sus seis subsistemas no han cambiado de identificador en cinco iteraciones. No dice que el plan esté mal elegido: dice que su lista de criterios de hito está incompleta. No declara verificado ningún criterio de aceptación, ni retirado ningún riesgo, ni cerrada la iteración.

**Por qué esto no es un fracaso de la fase.** El trabajo de Elaboración está hecho en su mayor parte: las cinco vistas, los seis subsistemas estables, las cinco interfaces con firma, el Design Model con las dos formas de auditoría y el instante sin ambigüedad, los diez casos de uso especificados, y dos riesgos retirados con cita verificable. Lo que falta es el último tramo —dictamen, corrección, integración y ejecución— y es trabajo de la segunda iteración de la fase, que el roadmap ya prevé. El remedio a un hito que no cierra es otra iteración, nunca alcance recortado ni un hito declarado cerrado sin la prueba.

**Efectividad del evento, y su lectura.**

| Indicador | Valor | Lectura |
|---|---|---|
| Cobertura de artefactos | 13 de 13 persistidos, más el Implementation Model — 100 % | No es un logro: es la condición de entrada. El hito no se decide sobre un subconjunto |
| Lentes convocadas y ejecutadas | 3 de 3 | Ninguna disposición se apoya en una lente que no ejecutó |
| Defectos por artefacto | Implementation Model 10, Iteration Plan 2, Risk List 2, Software Architecture Document 1, Use-Case Model 1, Design Model 1, Test Evaluation Summary 1, Test Case 1 | La concentración en el Implementation Model es la esperada: es el único artefacto que esta iteración produjo desde cero, y una revisión de código sobre una entrega nueva encuentra más que una relectura de un documento evolucionado |
| Densidad de defectos | No calculable — se exige por página o por KLOC y ninguna de las dos cifras se ha medido en este hito | No se inventa |
| Eficiencia de eliminación de defectos | No calculable — exige defectos hallados en prueba frente a defectos hallados en revisión, y la prueba no se ejecutó. Una tasa sobre cero ejecuciones es una ausencia, no un cero | No se inventa |
| Esfuerzo de rework | No calculable — exige horas medidas, unidad que este sistema no produce | No se inventa |
| Tendencia frente a Inception | De 2 Minor abiertos al cerrar Inception a 19 abiertos (9 Major, 10 Minor) al cerrar Elaboración It-1 | No es un deterioro del proceso de revisión: es el efecto de que Elaboración produce código ejecutable por primera vez, y el código se revisa contra un diseño concreto. Donde el proceso sí falló es en la ejecución: el incremento llegó al hito sin integrar y sin probar, de modo que la revisión fue el único control que operó |

**Escalamiento al CCB, registrado como riesgo de proceso.** La clase de defecto «tabla derivada que deja de coincidir con su dueño cuando éste cambia» se repite por tercera vez en dos fases y consta elevada al Configuration and Change Management Board con sus claves. No se resuelve desde aquí y no reabre ninguna decisión: se surface con la evidencia del ledger, que es lo que el protocolo de escalamiento manda.

**Ninguna duda consecuente abierta desde esta lente.** Las tres preguntas que eran del stakeholder se preguntaron y se respondieron en esta revisión: el plan, aceptado; la sanción de avance, negada; la orden de rework, registrada. Ninguno de los diecinueve hallazgos abiertos toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. La pregunta fuera de ciclo sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta consolidación no la reabre.

### Code Reviewer lens
<!-- review: Elaboration I2 -->

**PR #1 — cambios solicitados.** Terminado con veredicto terminal: `scm_request_changes_on_pull_request(1)` devolvió la revisión `6187362713`. El pull request no queda sin disposición y el Integrator no puede fusionarlo en este estado.

**Lo que esta lente sostiene como veredicto de gate.** El árbol entregado no entra en `iteration/E1` todavía, y no por su calidad general sino por un defecto concreto: la comprobación de audiencia del token está desactivada y el nivel de permiso de RRHH se deriva del claim de grupos de ese token. Mientras eso siga así, ninguna afirmación sobre las rutas privilegiadas del portal es verificable, porque el nivel se alcanza con un token emitido por el mismo emisor para otro cliente del realm. Es la misma razón por la que CR #4 bloqueó la entrega anterior por la cabecera: el vector cambió de sitio y no desapareció.

**Lo que el árbol sí tiene, y merece decirse porque cambia el punto de partida de la iteración siguiente.** Siete de los nueve hallazgos anteriores están cerrados contra el contenido, y no son cosmética: el grafo de módulos se alineó con la vista de implementación y `Portal.Contracts` volvió a ser hoja; la capa visual implementa el diseño obligatorio con sus tokens literales y las cuatro propiedades de SS-U-15; el proveedor de identidad de sustitución no se corrigió, se retiró, que es la respuesta correcta; la configuración dejó de tener literales y el arranque falla antes de construir cuando falta un valor; y la cobertura de prueba pasó de tres clases de producción sin ejercer a una sola, con caja negra y caja blanca sobre las cuatro propiedades de AC-005. Ese trabajo es Evolutionary y sostiene Construction.

**Lo que este veredicto no dice.** No dice que el incremento de la fase esté probado: eso es del Tester y del Test Evaluation Summary, y esta revisión no lo sustituye. No dice que el ledger del hito esté cerrado: los hallazgos de las otras tres lentes siguen con su dueño y su clave. Y no dice que el LCA se haya alcanzado: ningún artefacto de este proyecto lo declara, y esta revisión no lo declara tampoco.

**Condición de la siguiente pasada, y es acotada.** Cuatro remediaciones, todas dentro del alcance declarado y ninguna de ellas una decisión del stakeholder: comprobar la audiencia del token y probarlo con un token de otro cliente; resolver en el SAD la contradicción que hace la regla 1 incumplible en el page model de fichaje; elegir una de las dos salidas de UC-010 y dejarla escrita; y probar el adaptador LDAP o sus dos funciones puras. Cuando las cuatro estén, esta lente vuelve a revisar el pull request y su disposición puede ser aprobado.
