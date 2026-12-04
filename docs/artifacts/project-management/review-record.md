## Document Control
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- **Phase:** Elaboración
- **Status:** Revisión técnica de la iteración Elaboración 1 entregada — 0 Critical, 3 Major, 4 Minor
- **Milestone Target:** LCA — no alcanzado; esta lente no declara cerrado ningún hito ni ninguna iteración

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- **Phase:** Elaboración
- **Status:** Revisión de hito LCA emitida desde la lente de negocio — veredicto **BR-OK-INACTIVE**; 0 Critical, 0 Major, 0 Minor, 0 Info en esta iteración
- **Milestone Target:** LCA — no alcanzado; esta lente no declara cerrado ningún hito ni ninguna iteración
- **Iteración y ciclo:** Elaboración, iteración 1, ciclo 1
- **Lente:** Business Reviewer — aplicabilidad de Business Modeling y, cuando aplica, auditoría de sus artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCA) por el criterio de aplicabilidad de disciplina
- **Artefactos revisados:** Development Case, Vision, Use-Case Model, Supplementary Specification, Glossary (no existente, disparador §5.2 no cumplido)
- **Clasificación leída del registro, no de la prosa:** `isBusinessProcessLed = false`, reevaluada por el Process Engineer al abrir Elaboración
- **Ledger de esta lente:** una sola clave emitida en cuatro iteraciones de Inception — `Development Case#F1`, Info, con evento de resolución. Ninguna abierta

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

- **Phase:** Inception
- **Status:** Revisión de hito LCO emitida por esta lente — veredicto **Go** sobre los cinco criterios de salida; la sanción de avance la concede el stakeholder y consta en «Resolutions and Actions»
- **Milestone Target:** LCO — cinco de cinco criterios de salida cumplidos; este documento no declara cerrado ningún hito ni ninguna iteración
- **Iteración y ciclo:** Inception, iteración 4, ciclo 1
- **Lente:** Management Reviewer — criterios de salida de fase, salud del proyecto en cuatro dimensiones, disciplina de riesgo y de plan
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Dentro de él se sostienen el Project Approval Review y el Project Planning Review, que no se calendarizan como evento separado ni como ítem de trabajo de otro rol
- **Hallazgos de esta lente en esta iteración:** 0 Critical, 0 Major, 1 Minor nuevo; dos claves propias cerradas

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

- **Phase:** Inception
- **Status:** Consolidación de hito emitida — veredicto LCO ALCANZADO; condiciones de cierre cumplidas y sanción del stakeholder registrada
- **Milestone Target:** LCO — cinco de cinco criterios de salida cumplidos; el paso a Elaboration se abre con la sanción ya concedida
- **Iteración y ciclo:** Inception, iteración 4, ciclo 1
- **Lente:** Review Coordinator — consolidación del ledger, arbitraje de conflictos entre lentes, precedencia del rework remanente, cadencia y efectividad; no evalúa la calidad de los artefactos
- **Tipo de revisión:** Lifecycle Milestone Review (LCO). Dentro de él se sostienen el Project Approval Review y el Project Planning Review, que no se calendarizan como evento separado ni como ítem de trabajo de otro rol
- **Lentes que ejecutaron:** Technical/Reviewer, Business/BusinessReviewer, Management/ManagementReviewer — las tres convocadas ejecutaron y sus bloques constan en este documento
- **Lentes inactivas:** ninguna
- **Artefactos revisados:** 11 de 11 persistidos — cobertura 100 %
- **Ledger del hito (iteraciones 1 a 4):** 16 claves — 0 Critical, 6 Major, 9 Minor, 1 Info; 14 cerradas por su lente, 2 abiertas (ambas Minor)
- **Stakeholder sanction: GRANTED**
- **Stakeholder confirmation: CONFIRMED**
- **Veredicto de este documento:** LCO ALCANZADO — la fase puede avanzar a Elaboration

### Code Reviewer lens
<!-- review: Elaboration I1 -->

- **Phase:** Elaboración
- **Status:** Revisión de código del prototipo arquitectónico emitida — disposición **Changes requested** sobre el PR #1; 0 Critical, 5 Major y 4 Minor abiertos de esta lente
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Iteración y ciclo:** Elaboración, iteración 1, ciclo 1
- **Lente:** Code Reviewer — revisión de código contra `docs/CONTRIBUTING.md` §5, conformidad con el Software Architecture Document y el Design Model, cobertura de prueba doble, criterios de aceptación y trazabilidad
- **Tipo de revisión:** Code review por pull request, aplicado al prototipo arquitectónico evolutivo sobre la rama de iteración
- **PR revisado:** PR #1 — `feature/E1-R005` → `iteration/E1`; 50 ficheros, 4.117 líneas añadidas, 43 borradas
- **Build:** `.github/workflows/ci.yml`, ejecución `47293745110` sobre el commit `4337b86`, resultado `success`

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Punto de revisión:** hito LCA, Elaboración iteración 1, ciclo 1. **Lente:** técnica. **Pregunta que responde:** ¿puede Construction empezar sobre esta arquitectura y este diseño, o alguno de los dos se apoya en algo que el árbol de traza no sostiene o en un incremento que no se ejecutó?

**Alcance leído.** Las trece entradas del inventario. Artefactos evaluados con checklist propio: Software Architecture Document, Design Model, Use-Case Model, Supplementary Specification, Test Evaluation Summary, Risk List, Iteration Plan, Test Case, Development Case, Vision, Change Request, Iteration Assessment, y el Implementation Model a través del diff de PR #1. Contexto de SCM: un pull request abierto, el build del proyecto en `success` sobre `main`, siete issues abiertas.

**Estado de partida, antes de esta pasada.** Cinco claves de esta lente sobre el Software Architecture Document (`F1` a `F5`), dos sobre el Iteration Plan (`F1`, `F2`), una sobre el Test Evaluation Summary (`F1`) y una sobre el Use-Case Model (`F1`) constan cerradas con su evento de resolución y se verificaron contra el contenido persistido, no contra el texto del cierre. Una clave seguía abierta al abrir esta pasada: `Test Evaluation Summary#F2`, y su inspección se hace abajo.

**Lo que NO es defecto en esta pasada, dicho antes de los defectos.** El pull request abierto es el mecanismo arquitectónico de la iteración: va de `feature/E1-R005` a `iteration/E1`, que es la línea de integración de la iteración, y no a `main`. No salta la línea de integración y no adelanta alcance de otra fase: es la vía que el proceso prevé y su revisión ya está pedida. Cero aristas `Realizes` de COMP-004 llevan marca de sospecha, y el Use-Case Model las confirma una a una contra el contrato vigente del componente. Las dos restricciones de unicidad que sostienen `AC-005` y el banner único viven en el esquema y no en la pantalla. Y ninguno de los siete defectos de esta pasada exige una decisión que sólo el stakeholder pueda tomar: cero Critical.

**Criterios aplicados, y qué los invalidaría.**

| Criterio | Qué se comprueba | Qué lo invalidaría | Resultado |
|---|---|---|---|
| Partición en subsistemas | Cada `COMP-NNN` mapea a un caso de uso y no a una capa ni a una funcionalidad | Un subsistema nombrado por capa, o uno que no realice ningún caso de uso ni declare la restricción que lo justifica | Pass — COMP-001 a COMP-006 realizan UC-001 a UC-010; COMP-001 y COMP-002 no realizan ninguno y declaran en su razón de existir la restricción que los sostiene |
| Coherencia de las tablas de resumen del SAD | Toda tabla derivada describe la decisión que la fija, no el párrafo vecino | Una celda que contradiga ADR-003, ADR-004 o ADR-006 | Pass — la fila «Operación de fichar» de Size and Performance, la de Rendimiento de Quality y su párrafo describen una sola escritura; el barrido de esta pasada no encuentra otra tabla en desacuerdo |
| Realizaciones de caso de uso | Las cinco `SEQ-NNN` existen y sus lifelines son objetos reales con mensajes con nombre | Un diagrama que resuma en prosa lo que no puede nombrar | Pass — SEQ-001 a SEQ-005, en análisis y en diseño, con la frontera de transacción explícita y la asimetría de SEQ-001 justificada por ADR-004 y ADR-005 leídos juntos |
| Correspondencia análisis a diseño | Toda `ACL-NNN` tiene al menos una `CLS-NNN` que la detalla | Una clase de análisis huérfana, o una de diseño sin origen | Pass — veintitrés de veintitrés, con la tabla de correspondencia fila a fila |
| Mecanismos resueltos | Ningún mecanismo de la arquitectura queda abierto en el nivel de diseño | Un mecanismo sin clase, operación o restricción de esquema que lo realice | Pass — los ocho mecanismos se resuelven a clase y a restricción de esquema, con el índice único y el tipo del instante en la base |
| Forma de los casos de uso | Ningún mecanismo transversal modelado como caso de uso; varios actores de un proceso declarado, un caso de uso | Un caso de uso de autenticación, sincronización, auditoría o similar; o un caso de uso por actor | Pass — FR-011 y FR-012 viven en la Supplementary Specification con `<<include>>`; UC-004 resuelve en dos escenarios el proceso que dos actores consultan |
| Origen declarado de cada caso de uso | Cada `UC-NNN` cita un `FR-NNN` que existe en el alcance | Un caso de uso sin origen, con una cita compuesta, o con una cita que no está en el Work Order | Pass — diez de diez, y los doce requisitos declarados quedan refinados |
| Alcance no declarado | Ningún elemento fuera del alcance sin marca de derivación, y ninguna derivación retirada sin la respuesta del stakeholder | Un elemento nuevo sin marca, o una marca retirada citando una decisión del CCB | Pass — FR-011 y FR-012 constan confirmados por el stakeholder en su propia respuesta, y el cuarto control del directorio se justifica por CON-019 sin añadir actor ni resultado observable |
| Integridad de la traza: aristas con marca de sospecha | Ninguna arista `SUSPECT` al cierre de la fase | Una arista que un rol cambió y su dueño no revisó | **Fail — `Use-Case Model#F2`** |
| Integridad de la traza: fila declarada frente a árbol | Toda fila que un artefacto declara la lleva el árbol, y toda arista del árbol la declara su dueño | Una fila declarada que el árbol no lleva | **Fail — `Design Model#F1`** |
| Cobertura de los criterios de aceptación | Todo `AC-NNN` declarado tiene al menos un caso que lo verifica | Un criterio sin arista `Tests` | **Fail — `Test Case#F1`** (Minor) |
| NFR cuantificados y trazables | Todo `NFR-NNN` es medible, tiene elemento que responde por él y no inventa cifras que nadie declaró | Un NFR sin umbral, o un umbral puesto por el equipo | Pass — NFR-001 con sus dos umbrales y dos puntos de medida; NFR-002 repartido entre el parque de Infraestructura y las dos propiedades del portal, sin objetivo de recuperación inventado; NFR-003 con sus cinco rutas y los dos campos que sólo una lleva |
| Cifras cuantitativas con fuente | Ninguna cifra de negocio o de esfuerzo sin fuente ni marca de supuesto | Un importe, un porcentaje de mercado o una dotación sin origen | Pass — BG-001 se declara no verificable porque el stakeholder declara a la vez el 50 % y la ausencia de línea base; las filas estimadas del esquema derivan aritméticamente de los 200 empleados declarados y lo dicen |
| Cumplimiento del Development Case contra la línea base IARI | No reasigna propiedad de un CORE, no omite CORE, no lista artefacto fuera del universo, no fusiona roles, no desvía intensidad | Cualquiera de las cinco | Pass — sólo deltas; dos roles sin trabajo con su veredicto fundado en hechos del alcance; los seis OPTIONAL reevaluados contra el artefacto persistido |
| Justificación de los OPTIONAL disparados | Todo OPTIONAL declarado disparado cumple su condición de §5.2 contra los hechos del proyecto | Un disparo cuya condición no se cumple | Pass — los seis evaluados uno a uno y ninguno disparado; el recuento de entidades del Data Model se recompone sobre el Design Model persistido y da cinco de doce, no una cifra de la fase anterior |
| Ciclo de vida de la Change Request | Toda CR aprobada lleva ejecutor nombrado; una con impacto arquitectónico no se aprueba sin dictamen | Una aprobada sin `assigned:`, o una arquitectónica aprobada sin `architect:concurs` | Pass — cuatro aprobadas con ejecutor derivado del dueño del artefacto destino; la arquitectónica queda aparcada con `needs-architect-review` y sin `cr:approved`, con el porqué escrito |
| Ejes de severidad y prioridad | La severidad la declara quien abre y la prioridad sólo el CCM; nunca una derivada de la otra | Una prioridad copiada de la severidad, o una severidad reasignada por el CCM | Pass — las cinco CR llevan los dos ejes separados y el triaje razona la prioridad por urgencia, con cuatro `high` justificadas una a una por el criterio de salida que cada una bloquea |
| Preservación contra el ledger | Ningún artefacto se declara preservado si el ledger lo alcanza | Una afirmación de preservación que el ledger contradiga | Pass — el Iteration Plan asigna ítem y criterio de salida a cada clave abierta y enuncia la preservación como propiedad del propio plan |
| Registro de riesgos | Ninguna magnitud elegida; todo retiro cita el artefacto que eliminó la causa | Una banda que no sea el producto probabilidad × impacto, o un retiro sin cita | Pass — ocho bandas recalculadas una a una coinciden; R006 y R007 citan la sección del SAD y la clase del Design Model que eliminan su causa |
| Recuentos de riesgo por banda | El recuento coincide con la tabla y con la escala | Un recuento que no cuadre | **Fail — `Risk List#F1`** (Minor) |
| Coherencia del cuadro de riesgo del SAD con su dueño | Las tablas de riesgo del SAD no enumbran un registro que creció | Un riesgo del Risk List ausente del cuadro | **Fail — `Software Architecture Document#F6`** (Minor) |
| Un artefacto enuncia su verdad actual | Ninguna frase relata la corrección anterior del propio documento, ni cuenta un ledger ajeno, ni fija un identificador de ejecución | Una frase que compara el documento con su versión previa | **Fail — `Test Evaluation Summary#F2`** (Minor, persiste) |
| Evidencia del SCM | El build del proyecto en verde y los pull requests abiertos clasificados por rama base | Un build rojo, o un pull request que salte la línea de integración | Pass parcial — build en `success` sobre `main`; el único PR abierto va a `iteration/E1` y es el mecanismo de la iteración |
| El incremento de la fase se ejecuta y su prueba corre en la CI | La arquitectura funciona contra los sustitutos y el resultado consta | Un árbol integrado sin ejecución de prueba, o un blocker abierto | **Fail — `Implementation Model#F1`** |

**Lo que esta lente no juzga, y por qué.** La Iteration Assessment no se juzga desde aquí: su dueño la escribe en el punto de contacto posterior a esta revisión y su ausencia o su estado no es defecto ni condición de la puerta. La completitud del Design Model como documento de diseño no se mide por su longitud: se mide por si cada realización de caso de uso significativo existe, si cada clase tiene firma y si cada mecanismo queda cerrado, y las tres cosas se comprueban arriba. La capa visual se juzga sólo contra las cuatro propiedades de `SS-U-15`, que es el techo que el stakeholder fijó: no se abre hallazgo por un criterio de un estándar de accesibilidad que nadie declaró.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Evento:** revisión de hito LCA de Elaboración, iteración 1, ciclo 1. **Punto de revisión:** criterios de salida de fase. **Lente:** de negocio.

| Campo | Valor |
|---|---|
| Disciplina evaluada | Business Modeling, **inactiva** por `businessProcessLed = false` |
| Escenario de Business Modeling aplicable | **Ninguno de los seis.** Se examinan uno a uno abajo: Organization Chart, Domain Modeling, One Business Many Systems, Generic Business Model, New Business y Revamp |
| Estándar de profundidad aplicado | El de una disciplina inactiva en Elaboración: aplicabilidad, cobertura por destino de sus siete familias y anclaje de las reglas declaradas. **No** se exigen realizaciones de BUC, trabajadores ni entidades de negocio — exigirlas sería un defecto de esta lente |
| Criterio de entrada | Artefactos persistidos y estables en el baseline de la iteración; ningún artefacto de negocio en reescritura durante esta pasada |
| Umbral de aprobación de esta lente | Cero Critical y cero Major de negocio. Un Minor de negocio no retiene la puerta |

**La inactividad se comprueba por destino, no aceptando la tabla del Development Case.** El proyecto ya adoptó esa regla tras el hito LCO, y esta lente la aplica a sí misma: el veredicto del Process Engineer es una afirmación auditable, y lo que lo sostiene es que las siete familias de elemento de negocio tengan destino nombrado en los artefactos persistidos. Si alguna quedara huérfana, la inactividad sería una omisión con apariencia de decisión.

```plantuml
@startuml
title Business Modeling — aplicabilidad y cobertura por destino de sus siete familias (LCA, Elaboracion iteracion 1)
hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Familias que produciria la disciplina" {
  class "Actores de negocio" as F1 <<familia>>
  class "Casos de uso de negocio" as F2 <<familia>>
  class "Trabajadores de negocio" as F3 <<familia>>
  class "Entidades de negocio" as F4 <<familia>>
  class "Realizaciones de BUC" as F5 <<familia>>
  class "Reglas de negocio" as F6 <<familia>>
  class "Puente negocio a sistema" as F7 <<familia>>
}

package "Destino verificado hoy en el baseline" {
  class "STK-001 y STK-004 como actores\nSTK-002 y STK-003 fuera del sistema" as D1 {
    veredicto : PASS
  }
  class "UC-001 a UC-010" as D2 {
    veredicto : PASS
    evidencia : refinan los 12 FR declarados
  }
  class "Dos niveles de permiso derivados\nde grupos de AD" as D3 {
    veredicto : PASS
    evidencia : SS-F-02, SS-F-03
  }
  class "Cinco clases de entidad persistidas\ny siete proyectadas en lectura" as D4 {
    veredicto : PASS
    evidencia : ACL-012, ACL-016, ACL-020, ACL-021, ACL-022
  }
  class "Sin BUC que realizar" as D5 {
    veredicto : N/A
  }
  class "CON-012, CON-018, CON-021,\nCON-022, CON-023" as D6 {
    veredicto : PASS
    evidencia : cuatro propiedades cada una
  }
  class "12 FR y 3 NFR sin requisito huerfano" as D7 {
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
  Pedir realizaciones de BUC sobre una disciplina
  inactiva seria un defecto de esta lente.
end note

note bottom of D3
  Desplazamiento de nivel de abstraccion, no omision:
  el rol interno de RRHH vive como actor con nivel de
  permiso, y su trabajo como clases del Design Model.
end note

note bottom of D4
  Primera fase en que esta familia tiene destino
  verificable: en Inception el Design Model no
  declaraba clases de entidad.
end note
@enduml
```

#### Los seis escenarios, descartados uno a uno

| Escenario §4 | Qué lo habría disparado | Por qué no aplica, sobre los hechos de hoy |
|---|---|---|
| Organization Chart | Reingeniería de la estructura organizativa o de sus roles | Ninguno de los 23 `CON-NNN` toca la estructura: los dos niveles de permiso derivan de grupos de AD **ya existentes** (SS-F-02) y el equipo no los rediseña |
| Domain Modeling | Necesidad de un glosario y un modelo de dominio validado por el stakeholder | El vocabulario es español de oficina corriente; los tres términos con nombre propio están cerrados por el alcance con su origen citado. El Development Case reevaluó el disparador de Glossary al abrir Elaboración y lo confirmó no cumplido **contra los tres términos**, no contra la fila anterior |
| One Business Many Systems | Varios sistemas a construir sobre un mismo modelo de negocio | Un solo sistema. Keycloak y AD se consumen y no se construyen (CON-004, CON-013) |
| Generic Business Model | Modelo de negocio reutilizable entre organizaciones | Un cliente, una organización, 200 empleados en 3 oficinas |
| New Business | Unidades de negocio u operaciones nuevas que modelar antes de sistematizar | El portal sustituye tres rutinas existentes por funciones; no crea ninguna unidad de negocio ni proceso nuevo |
| Revamp | Rediseño de un proceso de negocio existente con mejora medible del proceso | Es el único que merece examen explícito, y falla por su condición: el alcance **no rediseña** el proceso de fichaje, de comunicación ni de directorio — los traslada de soporte, con las mismas reglas que hoy se aplican a mano (CON-021, CON-022, FR-003). BG-001 y BG-002 miden el efecto de dejar Excel, no un proceso nuevo |

#### Las siete comprobaciones, con lo que invalidaría cada una

| # | Comprobación | Qué la invalidaría | Resultado | Evidencia verificada hoy |
|---|---|---|---|---|
| 1 | La clasificación §4 registrada dice `isBusinessProcessLed = false` y es coherente con la prosa del Development Case | Que el registro y el documento dijeran cosas distintas, o que el registro no existiera | Pass | Registro del Process Engineer reevaluado al abrir Elaboración, con cinco criterios disparados escritos; la decisión 1 del Development Case dice lo mismo y remite al registro para que exista una sola fuente |
| 2 | El alcance declarado no modela ni reingenieriza un proceso de negocio | Un as-is o to-be, un rediseño de flujo, ERP, BPM o fusión de organizaciones | Pass | Recorridas las 23 restricciones: ninguna introduce modelado de negocio. Las cinco de categoría `BusinessRule` son reglas de operación del portal, no descripciones de proceso |
| 3 | Cero secciones de negocio a medias en los artefactos que las albergarían | Una sección de casos de uso de negocio, trabajadores o entidades, aunque esté incompleta | Pass | Use-Case Model: actores humanos primarios más dos sistemas externos, y el documento declara expresamente que un mecanismo transversal no es un caso de uso. Supplementary Specification: nueve categorías FURPS+ sin ninguna de negocio; «Estados del fichaje en el histórico» describe el estado de una marca |
| 4 | Ninguna familia de elemento de negocio queda huérfana, ni la rellena otro rol por su cuenta | Un actor, una regla o una entidad que el proyecto necesite y nadie declare | Pass | Mapa de cobertura de arriba: siete familias, siete destinos nombrados |
| 5 | Las cinco reglas de negocio declaradas conservan identificador, origen, anclaje y condición verificable | Una regla sin anclaje o sin condición comprobable | Pass | Auditoría de la sección siguiente; las cinco releídas contra el texto persistido de esta iteración |
| 6 | La invariante derivada de una sola noticia destacada está anclada y es verificable | Una invariante que añada capacidad en lugar de resolver una ambigüedad entre declarados | Pass | Sección propia en la Supplementary Specification, derivada de tres enunciados singulares y de una exclusión declarada, con tres consecuencias que el Tester verifica |
| 7 | La no ejecución de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Requisitos declarados sin caso de uso que los refine, o un `[DERIVED]` sin retirar | Pass | Doce FR declarados, diez UC, ninguna familia sin destino. FR-011 y FR-012 llegaron `[DERIVED]` y el stakeholder los confirmó como suyos: ningún artefacto los trata como pendientes, y el Development Case lo declara |

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Punto de revisión:** hito LCO, Inception iteración 4, ciclo 1. **Pregunta que responde:** ¿se cumplen los cinco criterios de salida de la fase, con evidencia verificable, para sancionar el paso a Elaboration?

**Artefactos revisados en su contenido persistido de hoy:** Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment. **Sin leer:** ninguno.

**Evidencia distinta de los documentos, consultada directamente.** El grafo de traza se leyó por la matriz de trazabilidad completa desde el nivel Business: 58 aristas, cobertura 100 %, ninguna marca de sospecha. El ledger de hallazgos se leyó artefacto por artefacto para las nueve claves que el hito puede alcanzar. El ledger de Change Request se leyó y declara el registro vacío con la tabla de trabajo pendiente sin filas. La evidencia del SCM —pull requests, issues y build del proyecto— es la que registra la lente técnica sobre el mismo baseline.

**Las ocho comprobaciones que esta lente aplica, y qué las invalidaría.**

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

**El plan contra el que se verifica, y por qué es su dueño el que responde de él.** El Iteration Plan de hoy declara un solo roadmap —nueve iteraciones— y un solo plan fino —Inception It-4, once ítems numerados 01 a 11—, y enuncia la unicidad como criterio verificable (E3) y la relación con el ledger como criterio verificable (E4). Eso convierte su conformidad en una propiedad comprobable del documento y no en una promesa, que es la diferencia entre corregir un defecto y volver a redactarlo.

```plantuml
@startuml
title Alcance de esta revision - los ocho controles de gestion y donde se verifico cada uno (LCO, Inception iteracion 4)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Riesgo - controles 1, 2, 3" {
  class "Magnitud recalculada en los ocho riesgos" as R1
  class "Toda evitacion nombra la etapa que retira la causa" as R2
  class "Aceptacion Significant del stakeholder, con su condicion" as R3
}

package "Plan - controles 4, 5, 6" {
  class "Ninguna etapa es trabajo que el proceso no ejecute en la fase" as P1
  class "Ningun item con tamano ni fecha proyectada" as P2
  class "Toda clave del ledger con item y criterio de salida" as P3
}

package "Evidencia - controles 7 y 8" {
  class "Ninguna cifra sin fuente ni pronostico sin fase cerrada" as E1
  class "Cada criterio de salida verificado contra su evidencia" as E2
}

package "Verificado contra" {
  class "Risk List\nmatriz de exposicion y filas de mitigacion" as A1
  class "Iteration Plan\nE3, E4, E5 y el perfil de agentes" as A2
  class "Matriz de trazabilidad\n58 aristas, cobertura 100 por ciento" as A3
  class "SAD\nSize and Performance y Quality" as A4
}

R1 --> A1
R3 --> A1
R2 --> A2
P1 --> A2
P2 --> A2
P3 --> A2
E1 --> A1
E2 --> A3
E2 --> A4

note bottom of A3
  La evidencia de traza no se lee de la tabla de
  trazabilidad de cada documento: se lee del grafo,
  y la tabla se contrasta contra el.
end note

note bottom of A2
  El plan es el documento que asigna trabajo. Su
  conformidad decide si los defectos de otras lentes
  tienen item, criterio y dueno ejecutando la fase.
end note
@enduml
```

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Qué consolida esta lente y qué no.** Consolida el proceso del evento de revisión: que las tres lentes convocadas ejecutaran, que el ledger esté completo con dueño y remedio, que los conflictos entre lentes queden arbitrados, que el rework remanente tenga precedencia declarada y que la decisión del hito salga de datos del ledger. No evalúa la calidad de los artefactos, no re-registra hallazgos ajenos y no cierra ninguno: cada cierre lo materializa la lente que emitió el defecto.

**Punto de revisión:** hito LCO, Inception iteración 4, ciclo 1. **Pregunta que responde:** ¿dejan los hallazgos de este hito al proyecto en condiciones de abrir Elaboration, y qué queda abierto después de la sanción?

**Lentes convocadas y ejecutadas:** las tres. Technical/Reviewer, Business/BusinessReviewer y Management/ManagementReviewer ejecutaron sobre el mismo baseline y sus bloques constan en las cuatro secciones de este documento. Ninguna lente quedó `INACTIVE — did not evaluate this review`; ninguna disposición del hito se apoya en una lente que no ejecutó.

**Artefactos del alcance — 11 de 11, cobertura 100 %:** Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment y este Review Record. Ninguno quedó sin leer: `[FINDINGS] unread=none`.

**Criterios de entrada verificados antes de consolidar.** Los 11 artefactos persistidos, ninguno en marcador de posición. Clasificación de disciplina registrada y reevaluada (`businessProcessLed = false`, `real-time-system = false`). Ledger de Change Request leído: registro vacío, tabla de trabajo pendiente sin filas. Evidencia del SCM leída por la lente técnica: cero pull requests abiertos, cero issues en el registro, build del proyecto `.github/workflows/ci.yml` en `success` sobre `main` en la ejecución 47153986755.

**Criterios de salida aplicados y de dónde sale su veredicto.** El veredicto no es una opinión de esta lente: sale de cinco comprobaciones de datos.

| Condición de cierre | Cómo se verifica | Estado |
|---|---|---|
| Cero hallazgos Critical abiertos | Campo `resolution` nulo en los 16 registros del ledger | Cumple — 0 |
| Cero hallazgos Major abiertos | Campo `resolution` nulo en los 16 registros del ledger | Cumple — 0, los seis Major cerrados por su lente emisora |
| Todos los artefactos leídos, ninguno sin leer | `read_artifact_findings` sobre cada artefacto más este documento | Cumple — 11 de 11 |
| Los objetivos planificados de la iteración, alcanzados | Los cinco criterios de salida LCO verificados por la lente de gestión contra el contenido persistido | Cumple — 5 de 5 |
| Stakeholder confirmation: CONFIRMED | Línea registrada en la sección «Resolutions and Actions» | Cumple |
| Stakeholder sanction: GRANTED | Línea registrada en la sección «Resolutions and Actions», concedida con los dos Minor a la vista | Cumple |
| Integración del código de la iteración en el baseline con CI verde | No aplica en Inception: la fase entrega documentación y configuración, no código de producto. La condición pertenece a Construction y Transition. El build del proyecto sí está en verde y la lente técnica lo verificó | No aplica |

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

**Cadencia del hito en esta iteración.** Un solo evento de revisión para Inception, con las tres lentes en paralelo sobre el mismo baseline y esta consolidación al final. Las cuatro iteraciones de la fase recorrieron el mismo gate: no hubo iteración que cerrara sin revisión de hito, y la auto-iteración no es un evento nuevo sino el rework que la fase ejecuta y que vuelve a pasar por el mismo gate.

```plantuml
@startuml
title Evento de revision del hito LCO al cerrar Inception iteracion 4 - entrada, lentes, consolidacion y veredicto

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Entrada verificada: 11 de 11 artefactos persistidos;
fork
  :Technical/Reviewer
  evidencia del SCM y arbol de traza;
fork again
  :Business/BusinessReviewer
  aplicabilidad de la disciplina de negocio;
fork again
  :Management/ManagementReviewer
  cinco criterios de salida y sancion al stakeholder;
end fork
:Review Coordinator lee el ledger artefacto por artefacto
16 claves: 0 Critical, 6 Major, 9 Minor, 1 Info;
if (Algun Critical abierto?) then (si)
  :Escalamiento al stakeholder
  REQUIRES_USER_INPUT;
  :requiresIteration = true;
  stop
else (no)
endif
if (Algun Major abierto, artefacto sin leer, sancion REFUSED
o confirmacion NOT CONFIRMED?) then (si)
  :Veredicto: contribucion del stakeholder;
  :requiresIteration = true;
  stop
else (no)
  :Veredicto: condiciones de cierre del LCO cumplidas;
  :requiresIteration = false
  la puerta de fase se abre a Elaboration;
  note right
    Los dos Minor abiertos no retienen la puerta:
    cada uno tiene dueno y remedio escritos en su
    hallazgo, y su correccion se verifica releyendo
    la seccion corregida.
  end note
endif
stop
@enduml
```

### Code Reviewer lens
<!-- review: Elaboration I1 -->

**Un PR en la cola, y es la entrega completa del prototipo arquitectónico de la iteración.** La rama `feature/E1-R005` llegó con la etiqueta `ready-for-review` y sin PR: abrí el PR #1 contra `iteration/E1`, que es la base que el Integrator fusiona. El build del proyecto está en verde y el árbol de build del repositorio se descubre a sí mismo —`ci.yml` añade a la solución todo `*.csproj` que aparezca bajo `src/` o `tests/`—, de modo que las 50 rutas del diff entran en la compilación sin que ninguna quede fuera del árbol que la CI cubre. No hubo PR previo ni hallazgo previo de esta lente: el ledger del Implementation Model estaba vacío al abrir la revisión.

**Las reglas que se aplican, y de dónde salen.** `docs/CONTRIBUTING.md` §4 fija las convenciones de código y de prueba y §5 la lista de once comprobaciones en su orden; las cinco reglas de dependencia de §4.3 y las tres unicidades de §4.6 son las que una revisión comprueba «sin leer el diseño». El Software Architecture Document aporta la vista de implementación (módulos, correspondencia uno a uno con los subsistemas, dirección de las dependencias) y el Design Model las 47 clases, las 11 interfaces y los mecanismos ya resueltos, que es contra lo que se mide la conformidad. El Iteration Plan aporta los criterios de salida E1 a E13 de la iteración y, en particular, E2 —el arnés de prueba— y E12 —nada de UC-002 a UC-008 ni de UC-010 en esta fase—.

**Lo que el PR hace bien, y se dice porque también es evidencia.** El mecanismo que más fácil se rompe está intacto: `FicharAsync` recibe el instante y la clave como parámetros y no los genera ni los corrige —CON-021 y ADR-003 convertidos en firma—; el conflicto de la clave devuelve la marca guardada con su hora original en vez de un error; y la validación de la secuencia ocurre después del arbitraje, que es el orden que hace funcionar el reintento. `FicharAsync` no escribe auditoría y `CorregirAsync` sí, dentro de la unidad de trabajo, con la marca y el rastro confirmándose juntos. Las dos formas de auditoría son dos tipos y dos operaciones, con `ValorAnterior` y `Motivo` no anulables, y la migración `001` las separa en dos tablas con `NOT NULL`. Las tres unicidades de §4.6 están en el esquema como restricciones —`uq_marcas_clave_idempotencia`, `uq_marcas_dia_tipo`, el índice parcial `uqx_noticias_una_destacada`— y no como comentarios. El escapado RFC 4515 del filtro LDAP y el RFC 4180 del CSV son correctos. Nada se copia de AD a la base del portal: la tabla de categorías tiene dos columnas.

```plantuml
@startuml
title Matriz de cumplimiento - PR #1 contra las comprobaciones de docs/CONTRIBUTING.md seccion 5 y contra el Design Model
skinparam shadowing false
skinparam classBackgroundColor #F5F5F5

class "PR #1\nfeature/E1-R005 -> iteration/E1\n50 ficheros, 4.117 lineas anadidas" as PR
class "9 comprobaciones superadas" as OK
class "7 comprobaciones no superadas" as KO

PR --> OK
PR --> KO

legend bottom
|= # |= Comprobacion |= Resultado |= Hallazgo |
| 1 | Ejecuta la peticion aprobada y nada mas | SUPERA | - |
| 2 | Conformidad con el SAD y el Design Model: clases, firmas y mecanismos | NO SUPERA | F1 F2 F3 F4 |
| 3 | Las cinco reglas de dependencia de 4.3 | SUPERA | - |
| 4 | Los cuatro paquetes anclados de 4.1 en su linea 10.0.0 | NO SUPERA | F3 |
| 5 | Ningun valor de sistema real en codigo; configuracion con marcadores y arranque que falla si falta (CON-014, 4.9) | NO SUPERA | F4 |
| 6 | Marca del cliente, reintento idempotente y conflicto que devuelve la marca original (CON-021, FR-011) | SUPERA | - |
| 7 | Sin copia del dato del empleado y sin escritura en AD (CON-012, CON-013) | SUPERA | - |
| 8 | Las dos formas de auditoria separadas y ninguna en la ruta de fichar (NFR-003, ADR-004) | SUPERA | - |
| 9 | Las tres unicidades del esquema y el destacado manual (ADR-006) | SUPERA | - |
| 10 | Instantes: timestamptz y exactamente dos puntos de conversion (4.5) | NO SUPERA | F7 |
| 11 | La interfaz implementa el diseno obligatorio y el texto va en espanol (CON-019, CON-023) | NO SUPERA | F2 |
| 12 | Cobertura de prueba doble, caja negra y caja blanca, sobre el codigo anadido | NO SUPERA | F5 |
| 13 | Build y pruebas en verde en la CI, sin credenciales (CON-008) | SUPERA | - |
| 14 | Todo fichero cambiado cae dentro del arbol de build (src/ y tests/) | SUPERA | - |
| 15 | Trazabilidad a caso de uso y a riesgo | SUPERA | - |
| 16 | Ninguna etapa de la iteracion adelanta trabajo de otra fase (criterio E12 del plan) | NO SUPERA | F9 |
endlegend
@enduml
```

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

### Business Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Hallazgos de esta lente en esta iteración: 0 Critical, 0 Major, 0 Minor, 0 Info.** El Info de la iteración 3 sobre la reevaluación de `Glossary` quedó cerrado por su evento de resolución al comprobarse el compromiso persistido en el Development Case; su relato está en «Resolutions and Actions».

**Punto de revisión:** hito LCO, Inception iteración 4, ciclo 1. **Lente:** de negocio. **Pregunta que responde:** ¿debía ejecutarse Business Modeling en este proyecto, y su no ejecución deja alguna familia de elemento de negocio sin destino declarado?

La clasificación §4 se leyó del registro del Process Engineer, no de la prosa del Development Case: `isBusinessProcessLed: false`, reevaluada contra el alcance declarado el 2026-12-03 con sus criterios disparados escritos. Ningún hecho de esta iteración la mueve. La inactividad se comprueba abajo por destino, familia por familia, contra el contenido persistido de hoy.

#### Cobertura de las familias de Business Modeling

La evidencia central de esta lente: qué aportaría Business Modeling y dónde queda cubierto cada aporte cuando no se ejecuta.

```plantuml
@startuml
title Cobertura de las familias de Business Modeling frente a su destino verificado (Inception, iteracion 4)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Familias que produciria Business Modeling" {
  class "Actores de negocio" as F1 <<familia>>
  class "Casos de uso de negocio (BUC)" as F2 <<familia>>
  class "Trabajadores de negocio" as F3 <<familia>>
  class "Entidades de negocio" as F4 <<familia>>
  class "Realizaciones de BUC" as F5 <<familia>>
  class "Reglas de negocio" as F6 <<familia>>
  class "Puente negocio a sistema" as F7 <<familia>>
}

package "Destino declarado en el proyecto, contrastado hoy" {
  class "STK-001 y STK-004,\nactores del Use-Case Model" as D1 {
    veredicto : PASS
  }
  class "UC-001 a UC-010,\nuno por proceso declarado" as D2 {
    veredicto : PASS
  }
  class "Design Model del Designer,\nen Elaboration" as D3 {
    veredicto : N/A esta fase
  }
  class "Clases de analisis que el\nDesign Model declare" as D4 {
    veredicto : N/A esta fase
  }
  class "Sin BUC que realizar" as D5 {
    veredicto : N/A disciplina inactiva
  }
  class "CON-012, CON-018, CON-021,\nCON-022, CON-023" as D6 {
    veredicto : PASS, cuatro propiedades
  }
  class "12 FR refinados por 10 UC;\nNFR como restricciones incluidas" as D7 {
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
  Pedir realizaciones de BUC en Inception, sobre una
  disciplina inactiva, seria un defecto de esta lente.
end note

note bottom of D3
  Desplazamiento de nivel de abstraccion, no omision:
  el trabajador y la entidad viven en el Design Model.
end note

note bottom of F7
  Doce requisitos declarados, diez casos de uso:
  ninguna familia se queda sin destino nombrado.
end note
@enduml
```

#### Las siete comprobaciones, con lo que invalidaría cada una

| # | Comprobación | Qué la invalidaría | Resultado | Evidencia verificada hoy |
|---|---|---|---|---|
| 1 | La clasificación §4 registrada dice `isBusinessProcessLed = false` | Que el registro diga lo contrario, que no exista o que contradiga la prosa del Development Case | Pass | Registro del Process Engineer, 2026-12-03T16:31:38Z, reevaluado en esta iteración con seis criterios disparados escritos. La decisión del Development Case dice lo mismo: una sola fuente, no dos |
| 2 | El alcance declarado no modela ni reingenieriza un proceso de negocio | Un as-is o to-be, un rediseño de un flujo existente, ERP, BPM o fusión de organizaciones entre los hechos declarados | Pass | Los tres procesos —fichaje, comunicación interna, directorio— son rutinas manuales sustituidas por funciones de una intranet para 200 empleados. Recorridas las 23 restricciones (CON-001 a CON-023): ninguna introduce modelado de negocio |
| 3 | Los diez casos de uso están anclados a un requisito declarado, no descubiertos por modelado | Un caso de uso sin `FR-NNN` del que derive | Pass | Los diez, en la columna «Origen» del inventario y cada uno con su fila `Refines` en la tabla de trazabilidad. Doce FR declarados, ninguno sin caso de uso |
| 4 | Cero secciones de negocio en los artefactos que las albergarían | Una sección de casos de uso de negocio, trabajadores o entidades, aunque esté a medias | Pass | Use-Case Model: actores humanos primarios y dos sistemas externos, sin trabajadores ni entidades de negocio. Supplementary Specification: categorías FURPS+ sin ninguna de negocio; «Estados del fichaje en el histórico» describe el estado de una marca, no un proceso. Vision: la frontera nombra sistemas consumidos, no roles de la organización. Glossary: no existe y su disparador §5.2 no se cumple |
| 5 | Ninguna familia de elemento de negocio queda huérfana, ni la rellena otro rol por su cuenta | Un actor de negocio, una regla o una entidad que el proyecto necesite y nadie declare | Pass | Mapa de cobertura de arriba: siete familias, siete destinos nombrados, ninguna vacía |
| 6 | Las cinco reglas de negocio declaradas conservan identificador, origen, anclaje y condición verificable | Una regla sin dueño, sin anclaje o sin condición comprobable | Pass | Auditoría de abajo; el anclaje de `CON-021` y `CON-022` se releyó hoy en UC-001 pasos 3 y 4 y rama A1, y sobrevive |
| 7 | La no ejecución de la disciplina no deja sin cubrir la derivación a casos de uso de sistema | Requisitos declarados sin caso de uso que los refine | Pass | Los 12 FR declarados tienen caso de uso; los 3 NFR viven como restricciones incluidas desde cada caso de uso y no como procesos |

#### Auditoría de las cinco reglas de negocio declaradas

Es el único contenido con forma propia que Business Modeling habría producido y que sí existe en el proyecto, así que se audita con sus cuatro propiedades.

| Regla declarada | Identificador | Origen | Anclaje verificado hoy | Condición verificable | Resultado |
|---|---|---|---|---|---|
| El dato del empleado se lee de AD bajo demanda y nunca se copia a la base del portal; solo se guarda «id de usuario de AD → categoría» | CON-012 | Declarada por el stakeholder | UC-003 paso 2 y postcondición; UC-010; actor Active Directory del diagrama; regla de negocio de UC-003 | Sí: la base contiene exclusivamente el par id de AD → categoría; todo lo demás se proyecta en lectura | Pass |
| El portal arranca vacío; el Excel histórico no se importa | CON-018 | Declarada por el stakeholder | UC-007 y UC-008, columna «Restricciones declaradas»; «Not in scope» de la Vision; fila Operación y datos de «Constraints» | Sí: no existe proceso de importación ni dato anterior a la fecha de arranque | Pass |
| La marca de tiempo del fichaje es la hora en que el empleado pulsó el botón, enviada por el cliente | CON-021 | Declarada por el stakeholder | UC-001 pasos 3 y 4, rama A1 y postcondición; UC-004 restricciones; `SS-F-08`; tabla de auditoría de la Supplementary Specification | Sí: la marca registrada es la sellada en el cliente y se conserva a través del reintento | Pass |
| La tolerancia a un corte de red es de un máximo de 5 minutos de reintento del fichaje | CON-022 | Declarada por el stakeholder | UC-001 rama A1 con desenlace a RRHH; columna de restricciones de UC-001; «Fuera de este ciclo» de la Supplementary Specification | Sí: pasado el techo el portal deja de reintentar y remite a RRHH | Pass |
| Todos los artefactos y el texto de interfaz se redactan en español | CON-023 | Declarada por el stakeholder | Vision, Use-Case Model y Supplementary Specification íntegramente en español en su contenido persistido de hoy; `CON-019` fija el texto en español del diseño a medida | Sí: el texto de artefacto y el de interfaz son español | Pass |

**Por qué estas reglas llegan como `CON-NNN` y no como `BR-NNN`, y por qué eso no es un defecto.** El stakeholder las declaró dentro de su conjunto de restricciones, cuatro de ellas con la categoría `BusinessRule`, y el identificador que asignó es el que se cita. Renumerarlas a la familia `BR-NNN` sería una re-identificación que ningún rol está autorizado a hacer.

#### La comprobación de alcance que esta lente no hereda de ninguna otra

`FR-009` declara tres criterios de búsqueda y el diseño a medida añade un cuarto control, el filtro por categoría del trabajador (CON-019). Un control que ningún `FR-NNN` enumera es la forma que toma el crecimiento de alcance no declarado, así que se verifica en lugar de aceptarse: el modelo lo razona en tres sitios —inventario, survey y ficha de UC-003— y el argumento se sostiene: filtra sobre un campo que el propio portal posee por `FR-010`, no proyecta un atributo nuevo de AD, y no añade actor ni resultado observable. Además el diseño es obligatorio por `CON-019`. **No es alcance añadido: es implementación obligatoria de una restricción declarada.**

La misma prueba se aplica a la sección «Estados del fichaje en el histórico» de la Supplementary Specification: los estados —completo, en progreso, corregido— se derivan de `FR-001` y de `FR-003`/`NFR-003`, y la sección declara expresamente que el comportamiento de la mañana siguiente a un fichaje sin salida no se decide en este ciclo. **No añade pantalla ni resultado observable nuevo, y no reabre la pregunta fuera de ciclo.**

#### Matriz de cumplimiento de esta lente

```plantuml
@startuml
title Matriz de cumplimiento de la lente de negocio sobre el baseline de Inception, iteracion 4

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

class "Development Case" as DC {
  clasificacion-registrada-dice-false : PASS
  disciplina-inactiva-con-fundamento : PASS
  seis-OPTIONAL-evaluados-uno-a-uno : PASS
  compromiso-de-reevaluacion-registrado : PASS
}

class "Vision" as VIS {
  tres-procesos-son-los-declarados : PASS
  sistemas-externos-y-frontera : PASS
  exclusiones-no-tratadas-como-huecos : PASS
  sin-tabla-de-traza-por-no-declarar-etiquetas : PASS
}

class "Use-Case Model" as UCM {
  cero-seccion-de-negocio : PASS
  diez-UC-anclados-a-FR-declarado : PASS
  cinco-reglas-ancladas-en-pasos : PASS
  cuarto-control-del-directorio-fundado : PASS
  sin-caso-de-uso-de-mecanismo-transversal : PASS
}

class "Supplementary Specification" as SUP {
  cinco-reglas-con-cuatro-propiedades : PASS
  SS-F-08-sostiene-la-lectura-de-NFR-003 : PASS
  estados-del-dia-sin-pantalla-nueva : PASS
  ausencias-declaradas-como-ausencias : PASS
}

class "Glossary" as GLO {
  disparador-vocabulario-especialista : no disparado
  reevaluacion-comprometida-para-Elaboration : registrada
}

class "VEREDICTO DE LA DISCIPLINA" as V {
  codigo : BR-OK-INACTIVE
  critical : 0
  major : 0
  minor : 0
  info : 0
  retiene_la_puerta : no
}

DC --> V
VIS --> V
UCM --> V
SUP --> V
GLO --> V : sin hallazgo

note bottom of V
  El Info de la iteracion 3 consta cerrado en
  «Resolutions and Actions» con su evento de
  resolucion: esta lente no deja registro abierto.
end note

note bottom of UCM
  Un solo FAIL habria bastado para un Minor.
  No lo hay sobre el contenido de hoy.
end note
@enduml
```

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**1 Minor nuevo registrado por esta lente en esta pasada. 0 Critical y 0 Major emitidos por esta lente.**

```plantuml
@startuml
title Matriz de cumplimiento - lente de gestion, Inception iteracion 4 (LCO)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam classFontStyle bold
skinparam noteBackgroundColor #FFFBE6

package "PASS - los cinco criterios de salida LCO" {
  class "C1 Acuerdo de alcance" as C1
  class "C2 Viabilidad" as C2
  class "C3 Riesgos identificados y clasificados" as C3
  class "C4 Un solo roadmap y un solo plan fino" as C4
  class "C5 Arquitectura candidata, traza completa\ny tablas de resumen coherentes" as C5
}

package "PASS - disciplina de riesgo" {
  class "Las ocho bandas son el producto\nprobabilidad x impacto, recalculado" as K1
  class "Las dos evitaciones nombran la etapa\nque retira la causa" as K2
  class "Los cuatro Significant llevan la\nconcesion de STK-001 con su condicion" as K3
  class "Ningun riesgo retirado por decision\ndel equipo" as K4
}

package "PASS - disciplina de plan" {
  class "Ninguna etapa, rol ni criterio adelanta\ntrabajo de otra fase" as L1
  class "Ningun item con tamano ni fecha proyectada" as L2
  class "Toda clave del ledger con item y criterio" as L3
  class "Ninguna afirmacion de preservacion\napoyada en el ledger" as L4
  class "CON-009 respetado: sin tope de gasto\nni pronostico inventado" as L5
}

package "FAIL - un defecto nuevo, Minor" {
  class "El recuento de rutas auditadas de la\nfila de atomicidad de Quality contradice\na NFR-003 y al parrafo vecino" as F1
}

note bottom of F1
  Software Architecture Document, tabla
  "Quality". No lo consume ningun rol para
  construir: no retiene la puerta.
end note

note right of C4
  Condicion de cierre de Iteration Plan#F2
  de esta lente: E4 la enuncia como propiedad
  del propio plan.
end note

note right of C5
  La mitad de traza se verifica en el grafo;
  la mitad de coherencia, dentro del documento.
end note
@enduml
```

#### Software Architecture Document

Un Minor nuevo, `Software Architecture Document#F1` de esta lente. La fila «Atomicidad de acción y rastro» de la tabla «Quality» enumera seis rutas auditadas donde NFR-003 nombra cinco: «la corrección o inserción de un fichaje por RRHH y las cinco acciones sobre noticias y directorio». Las acciones sobre noticias y directorio son cuatro —publicar, editar, despublicar y asignar la categoría de un trabajador—, y el párrafo que sigue a la tabla lo dice bien: «NFR-003 nombra cinco rutas auditadas y ninguna es la pulsación del empleado». La táctica que la celda describe es la que ADR-004 fija y no cambia; lo que no se sostiene es el recuento, y un Designer que lo lea para saber qué rutas llevan rastro buscaría una quinta acción que ningún requisito declara. Dueño: Software Architect. No retiene la puerta.

**Lo que sí sostiene el criterio (5).** La fila «Operación de fichar» de «Size and Performance» describe una sola escritura —la marca, con el índice único que resuelve el reintento sin una segunda pasada— y concuerda con ADR-004, con la tabla de mecanismos y con la fila de rendimiento de «Quality». El párrafo que sigue a la tabla enuncia la misma decisión. El barrido de las tablas de resumen no deja ninguna que atribuya a la ruta de fichar una escritura en COMP-006.

**La mitad de traza del criterio, verificada en el grafo y no en la tabla.** La matriz de trazabilidad da 58 aristas con cobertura del 100 % desde el nivel Business: los 12 requisitos declarados, las 23 restricciones con arista donde la tienen, los 8 riesgos y los 10 casos de uso. Las cuatro aristas `Realizes` de COMP-004 —UC-001, UC-004, UC-008 y UC-009— aparecen sin marca de sospecha. NFR-002 conserva sus dos aristas, COMP-001 y COMP-006, y su mitad de parque queda declarada de Infraestructura.

#### Iteration Plan

Sin defecto nuevo desde esta lente. El plan cumple las cinco comprobaciones de gestión que le corresponden, y cada una se verificó contra su texto de hoy y no contra la corrección anunciada.

| Comprobación | Resultado | Evidencia en el contenido persistido |
|---|---|---|
| Ninguna etapa, rol ni criterio de salida adelanta trabajo de otra fase | Pass | Los once ítems son las etapas que el proceso ejecuta en Inception, con el rol que las posee. La puerta humana de CON-015 no aparece ni como etapa ni como recurso: el plan declara que «no es trabajo del equipo» y que su cola no se planifica. El perfil de agentes por fase no adelanta iteraciones de otra fase y excluye a los dos roles cuya disciplina el Development Case declara inactiva |
| Ningún ítem lleva tamaño, ni fecha proyectada | Pass | «Ningún ítem de trabajo lleva tamaño, ni en horas, ni en días, ni en persona-semana, ni en puntos», y el «1 day» de los dos diagramas se declara unidad de trazado del motor, no duración. La sección de gasto mantiene los dos relojes separados y nunca sumados, y declara que no hay pronóstico porque ninguna fase había cerrado |
| Toda clave del ledger de esta revisión tiene ítem de trabajo y criterio de salida | Pass | La tabla de cabecera de objetivos nombra seis claves con ítem y criterio: `Iteration Plan#F2` de esta lente (ítems 1 y 2, E4), `Iteration Plan#F2` de la lente técnica (ítem 1, E3), `SAD#F5` (ítem 5, E6), `Test Evaluation Summary#F1` (ítem 7, E7), `Risk List#F2` (ítem 1, E5) y `Development Case#F1` (ítem 3, sin criterio por ser Info sin rework) |
| Ninguna afirmación del plan apoya una declaración de preservación en el ledger | Pass | O2 lo enuncia como objetivo y E4 como propiedad verificable: «ninguna afirmación de este plan apoya una declaración de preservación en ese registro: lo preservado se declara por ausencia de defecto que lo alcance, no por lectura del ledger». El plan declara además que el estado de cada clave vive en el ledger y que él no lo declara |
| Ningún riesgo tratado como retirado, y la distinción ejercido/retirado sostenida | Pass | El objetivo de Elaboration It-1 abre definiendo los dos conceptos y una tabla riesgo por riesgo declara que ninguno de los cuatro Significant se retira allí, con la causa de R004 y R005 nombrada por su restricción y R003 declarado sin mitigación del lado del equipo |

**Lo que el plan no promete, y por eso el hito puede avanzar.** La sanción de avance no se presume por haber corregido los defectos: O5 la vuelve a solicitar y el plan declara que su veredicto es del ReviewCoordinator. Ninguna iteración añadida compra alcance: compran el trabajo que cada revisión de hito registra y una nueva solicitud de sanción.

#### Risk List

Sin defecto nuevo desde esta lente. Recalculé las ocho bandas una a una en vez de leer la columna: R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6 — ocho de ocho caen en la banda de su producto, ninguna magnitud se elige. R001 y R002 conservan identificador y magnitud declarados, como la concesión de riesgo de STK-001 exige.

| Comprobación de gestión | Resultado | Evidencia |
|---|---|---|
| La escala tiene fuente localizable y no reproduce el total de iteraciones del plan | Pass | La sección declara la escala de magnitud de la línea base IARI, reproduce sus tres tablas para que la clasificación se audite sin abrir otra fuente, y cierra remitiendo el total de iteraciones a su dueño, el roadmap del Iteration Plan |
| Toda evitación nombra la etapa que retira la causa | Pass | R006 y R007 nombran la etapa **Designer — Design Model** de Elaboration, donde se fijan las dos formas de auditoría y la representación del instante sin ambigüedad. Ninguna evitación apunta a un documento ni a una reunión |
| La aceptación de los cuatro Significant consta del stakeholder, con su condición | Pass | La concesión por adelantado de STK-001 consta con su condición —el tratamiento no recorta ni aplaza alcance declarado— y su cita literal. Ninguna aceptación es del equipo |
| Ningún riesgo de disponibilidad, configuración o propiedad de Keycloak o AD | Pass | CON-016 lo prohíbe y el registro no los incluye. La cola del gate humano se acota con techo de 14 días, sin estimación y sin fecha proyectada |
| Las filas de trazabilidad usan `Traza hacia` solo para `DependsOn` | Pass | Las ocho filas de riesgo declaran su arista de dependencia y ninguna copia una arista de otra familia |

**Por qué ninguna magnitud se ha movido en Inception, y por qué eso no es inacción.** La fase no ejecuta el producto, así que no puede retirar la causa de ningún riesgo. Lo que esta revisión verifica es que cada Significant tiene tratamiento nombrado, etapa que lo ejecuta y retiro declarado como no ocurrido en esta fase. Un registro que declarase un riesgo retirado en Inception sería el defecto, no la prueba de avance.

#### Development Case

Sin defecto desde esta lente.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| No redefine el roster, no reasigna propiedad de un CORE, no omite CORE, no lista artefacto fuera de CORE + OPTIONAL, no fusiona roles | Pass | Declara que reasignar, suprimir o fusionar sería redefinición y no lo hace; nombra los 16 CORE |
| Business Modeling inactiva con su condición correcta | Pass | `business-process-led = false`, fundado en los hechos del alcance declarado |
| Capsule Designer sin trabajo con su condición correcta | Pass | `real-time-system = false` |
| Los seis OPTIONAL auditados uno a uno contra su condición, y no leídos de la tabla | Pass | Los seis evaluados contra su condición, ninguno disparado; los que dependen de fase declaran además que el hecho no se da y se reevalúan al abrir Elaboration |
| La política de medición no fija tope de gasto ni usa unidades de equipo humano | Pass | CON-009 citado; dos relojes separados y nunca sumados; ninguna velocidad por iteración |
| Las referencias a documentos de repositorio son de ruta y propietario, sin registrar su estado | Pass | Las cinco filas de la tabla de rutas |

#### Vision

Sin defecto desde esta lente.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Ninguna cifra cuantitativa sin fuente o sin marca de suposición | Pass | BG-001 se declara no verificable porque el stakeholder declara el 50 % y declara a la vez que no hay línea base. Inventar la línea base habría sido el defecto |
| El problema y la posición del producto no añaden alcance | Pass | Cada elemento citado trae su identificador; los tres procesos son los tres declarados |
| Las exclusiones se respetan y no se tratan como huecos | Pass | Reproduce las exclusiones declaradas y añade las dos operativas (CON-017, CON-020) |
| La pregunta fuera de ciclo se deja fuera sin convertirla en requisito | Pass | No se decide, no condiciona ningún caso de uso y no se eleva a Change Request |

#### Change Request

Sin defecto desde esta lente. El ledger declara el registro vacío y la tabla de trabajo pendiente no tiene filas; la ausencia es la correcta, porque los defectos de esta fase son corrección de contenido sobre artefactos sin etiquetar y ninguno toca una línea de alcance. Severidad y prioridad constan como ejes independientes con el CCM como único asignador de prioridad, y el análisis de impacto tiene sus cuatro partes con la iteración nombrada y nunca una fecha.

#### Test Evaluation Summary e Iteration Assessment

**Test Evaluation Summary** — esta lente no emite defecto nuevo. Su criterio de entrada se ancla en la propiedad del componente y en la decisión que la fija, y la fila de NFR-001 de su tabla de objetos de prueba cita la ruta de una sola escritura, que es la que ADR-004 fija. La cita de CI remite al proyecto y no fija el identificador de una ejecución, que es lo que el criterio E9 del plan verifica sobre la CI del proyecto.

**Iteration Assessment** — no se le exige describir la iteración que este hito revisa. Su dueño la escribe en el punto de contacto posterior a esta revisión y su estado no es defecto ni condición de la puerta. No presenta como logro lo que nadie midió y no convierte ninguna cifra de gasto en pronóstico ni en velocidad.

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Línea de hallazgos de la que sale este veredicto, para que sea auditable.**

`[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Change Request, Iteration Assessment, Review Record; unread=none; open Critical=0; open Major=0; open Minor=2 [Software Architecture Document#F1 (Management Reviewer), Test Evaluation Summary#F2 (Reviewer)]`

Un hallazgo cuenta como abierto si su campo `resolution` es nulo. El texto de un artefacto que dice «resuelto» no es una resolución y no se ha contado como tal.

**Ledger consolidado del hito.** Copiado de `read_artifact_findings` artefacto por artefacto, sin reclasificar severidad ni reasignar dueño. La columna «Estado» refleja el campo `resolution` del ledger, que es su dueño.

| # | Clave | Lente | Severidad | Criterio | Artefacto | Dueño del rework | Estado |
|---|---|---|---|---|---|---|---|
| 1 | `Software Architecture Document#F1` | Reviewer | Major | `trace-gap` | Software Architecture Document | Software Architect | Cerrado |
| 2 | `Software Architecture Document#F2` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado |
| 3 | `Software Architecture Document#F3` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado |
| 4 | `Software Architecture Document#F4` | Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | Cerrado |
| 5 | `Software Architecture Document#F5` | Reviewer | Major | `consumed-defect` | Software Architecture Document | Software Architect | Cerrado |
| 6 | `Software Architecture Document#F1` | Management Reviewer | Minor | `contained-defect` | Software Architecture Document | Software Architect | **Abierto** |
| 7 | `Iteration Plan#F1` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado |
| 8 | `Iteration Plan#F1` | Reviewer | Minor | `contained-defect` | Iteration Plan | Project Manager | Cerrado |
| 9 | `Iteration Plan#F2` | Management Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado (ocurrencia 2) |
| 10 | `Iteration Plan#F2` | Reviewer | Major | `consumed-defect` | Iteration Plan | Project Manager | Cerrado |
| 11 | `Use-Case Model#F1` | Reviewer | Major | `trace-gap` | Use-Case Model | System Analyst | Cerrado |
| 12 | `Risk List#F1` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | Cerrado |
| 13 | `Risk List#F2` | Management Reviewer | Minor | `contained-defect` | Risk List | Project Manager | Cerrado |
| 14 | `Test Evaluation Summary#F1` | Reviewer | Minor | `contained-defect` | Test Evaluation Summary | Test Manager | Cerrado |
| 15 | `Test Evaluation Summary#F2` | Reviewer | Minor | `contained-defect` | Test Evaluation Summary | Test Manager | **Abierto** |
| 16 | `Development Case#F1` | Business Reviewer | Info | `observation` | Development Case | Process Engineer | Cerrado |

Ninguna lente emitió hallazgo sobre Vision, Supplementary Specification, Change Request ni Iteration Assessment: los cuatro tienen el ledger vacío y su ausencia de defecto consta en la sección «Resolutions and Actions».

Las claves 1 y 6, y las claves 8 y 10, comparten identificador porque son hallazgos de lentes distintas sobre el mismo artefacto: el ledger está particionado por artefacto y por lente emisora, y un `#F1` de dos lentes son dos hallazgos. La clave 9 figura con ocurrencia 2 porque el defecto se re-registró bajo su clave al persistir con otro objeto; un defecto que persiste se re-registra, no se duplica.

```plantuml
@startuml
title Ledger consolidado del hito LCO al cerrar Inception iteracion 4 - clave, severidad, lente emisora y estado

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam noteBackgroundColor #FFFBE6

package "Critical - 0" {
  class "Ninguna decision reservada al stakeholder\nqueda sin preguntar" as CR
}

package "Major - 6, ninguno abierto" {
  class "Software Architecture Document F1\nlente tecnica - trace-gap de NFR-002" as M1 {
    estado : cerrado iteracion 2
  }
  class "Software Architecture Document F5\nlente tecnica - celda de fichar contra ADR-004" as M2 {
    estado : cerrado iteracion 4
  }
  class "Iteration Plan F1\nlente de gestion - riesgo ejercido frente a retirado" as M3 {
    estado : cerrado iteracion 2
  }
  class "Iteration Plan F2\nlente de gestion - preservacion y trabajo sin asignar" as M4 {
    estado : cerrado iteracion 4, ocurrencia 2
  }
  class "Iteration Plan F2\nlente tecnica - dos roadmaps y dos planes finos" as M5 {
    estado : cerrado iteracion 4
  }
  class "Use-Case Model F1\nlente tecnica - cuatro aristas Realizes sospechosas" as M6 {
    estado : cerrado iteracion 3
  }
}

package "Minor - 9, dos abiertos" {
  class "Software Architecture Document F2 F3 F4\nlente tecnica - identificador, iteracion, rastro" as m1 {
    estado : cerrados iteracion 2
  }
  class "Software Architecture Document F1\nlente de gestion - recuento de rutas auditadas" as m2 {
    estado : ABIERTO
  }
  class "Iteration Plan F1\nlente tecnica - afirmacion de estado ajeno" as m3 {
    estado : cerrado iteracion 3
  }
  class "Test Evaluation Summary F1\nlente tecnica - anclaje vencido y cita de CI" as m4 {
    estado : cerrado iteracion 4
  }
  class "Test Evaluation Summary F2\nlente tecnica - recuento del ledger y relato propio" as m5 {
    estado : ABIERTO
  }
  class "Risk List F1 F2\nlente de gestion - fuente de la escala y total de iteraciones" as m6 {
    estado : cerrados iteraciones 2 y 4
  }
}

package "Info - 1, cerrado" {
  class "Development Case F1\nlente de negocio - reevaluacion de Glossary" as I1 {
    estado : cerrado iteracion 4
  }
}

class "ESTADO DEL HITO" as S {
  claves_totales : 16
  cerradas : 14
  abiertas : 2 Minor
  retienen_la_puerta : ninguna
  sin_artefacto_propio_el_Review_Record : 0
}

M2 --> S
M4 --> S
M5 --> S
m2 --> S
m5 --> S
I1 --> S

note bottom of m2
  Retiene un rol que lo lea para saber que rutas
  llevan rastro. Dueno: Software Architect.
end note

note bottom of m5
  No lo consume ningun rol para construir.
  Dueno: Test Manager.
end note

note bottom of S
  Un hallazgo cuenta como abierto si su campo
  resolution es nulo. El texto de un artefacto
  que dice resuelto no es una resolucion.
end note
@enduml
```

**Los dos defectos abiertos, en una frase cada uno.**

`Software Architecture Document#F1` (Management Reviewer, Minor) — la fila «Atomicidad de acción y rastro» de la tabla «Quality» enumera seis rutas auditadas donde `NFR-003` nombra cinco: cuenta «la corrección o inserción de un fichaje por RRHH y las cinco acciones sobre noticias y directorio», cuando las acciones sobre noticias y directorio son cuatro —publicar, editar, despublicar y asignar la categoría de un trabajador—. El párrafo que sigue a la tabla lo dice correctamente. La táctica que la celda describe es la que ADR-004 fija y no cambia; lo que no se sostiene es el recuento, y un Designer que lea esa celda buscará una quinta acción sobre noticias o directorio que ningún requisito declarado nombra.

`Test Evaluation Summary#F2` (Reviewer, Minor) — la sección «Defects and Incidents» mantiene un recuento del ledger de hallazgos, cuyo dueño es este documento, y el propio informe relata su corrección anterior en «La fila que cambió, y por qué» y en «Conclusions». Es la clase que el Development Case describe en su comprobación previa a persistir y la regla de que un artefacto se corrige reescribiendo en el sitio sin relato de sus propias ediciones. Ningún rol construye sobre esas frases y el criterio E7 del Iteration Plan —que el criterio de entrada no dé por pendiente nada confirmado y que la cita de CI no quede vencida— se cumple en el texto de hoy.

**Por qué ninguno de los dos retiene la puerta.** El Minor es, por definición del proceso, el defecto que se queda dentro de su artefacto: no lo consume ningún rol para construir y de él no depende ningún criterio de salida. Ambos tienen dueño nombrado y remedio escrito en el propio hallazgo. Se corrigen en el turno siguiente de su dueño y se verifican releyendo la sección corregida; ninguno exige reabrir el hito ni re-sancionar la fase.

**Ninguno de los dos es Critical, y la razón importa.** Ninguno exige una decisión que solo el stakeholder pueda tomar: no tocan alcance declarado —cero líneas movidas en cuatro iteraciones—, ni presupuesto, ni seguridad, ni frontera de integración, ni residencia de datos. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta consolidación no la reabre.

**Conflictos entre lentes: tres, los tres arbitrados, ninguno vivo.**

| Conflicto | Lentes | Arbitraje |
|---|---|---|
| `Iteration Plan#F2` registrado dos veces, con objetos distintos | Management Reviewer y Reviewer | No hay conflicto de juicio: las dos describen defectos independientes del mismo documento y ninguna contradice a la otra. Se consolidaron como dos claves abiertas con dos dueños de cierre distintos —Project Manager para el contenido, cada lente emisora para el cierre— y no se compensaron entre sí. Las dos están cerradas y verificadas contra el contenido persistido |
| Precedencia del rework en la iteración 3 | Reviewer y Management Reviewer | El Reviewer ponía primero el `SAD#F5` porque lo consume un rol que ya construyó su criterio contra la versión correcta de la decisión; el Management Reviewer ponía primero el plan porque su fallo dejaba los otros sin dueño ejecutando la fase. Se arbitró a favor del plan por razón de proceso: mientras el plan no asignara ítem y criterio de salida a cada clave abierta, ninguna los tenía, incluida la del SAD. La precedencia se ejecutó y las cinco claves se cerraron |
| Evaluación de la misma fila de la tabla «Quality» por dos lentes | Reviewer y Management Reviewer | No hay conflicto: la lente técnica cerró allí el defecto que sí retenía la puerta —la contradicción con ADR-004 en «Size and Performance»— y la de gestión registró sobre la misma tabla un recuento equivocado que no la retiene. Son dos defectos distintos, ninguno compensa al otro, y el que queda abierto es el de menor severidad |

Ninguna lente registró un defecto bajo la clave de otra, y ningún defecto del hito quedó registrado por dos lentes con dos claves para el mismo objeto.

**Disposición por artefacto desde esta lente de coordinación.**

| Artefacto | Hallazgos abiertos | Disposición |
|---|---|---|
| Software Architecture Document | 1 Minor (`F1`, Management Reviewer) | Aprobado con cambios; su Major `F5` cerrado y verificado contra el contenido |
| Test Evaluation Summary | 1 Minor (`F2`, Reviewer) | Aprobado con cambios; no retiene la puerta |
| Risk List | 0 | Aprobado; sus dos claves cerradas por su lente emisora |
| Iteration Plan | 0 | Aprobado; sus cuatro claves cerradas y verificadas |
| Use-Case Model | 0 | Aprobado; su Major cerrado por la lente que lo emitió |
| Development Case | 0 | Aprobado; su Info cerrado con evento de resolución |
| Vision | 0 | Aprobado |
| Supplementary Specification | 0 | Aprobado |
| Change Request | 0 | Aprobado; el ledger vacío es el estado correcto |
| Iteration Assessment | 0 | Aprobado; no se le exige describir la iteración que este hito revisa |
| Review Record | — | Este documento; su disposición es la de esta sección |

### Code Reviewer lens
<!-- review: Elaboration I1 -->

#### Implementación del prototipo arquitectónico — PR #1

**Disposición: Changes requested.** 0 Critical, 5 Major, 4 Minor. Los nueve hallazgos están registrados en el Implementation Model con su clave `F1` a `F9`, su criterio y su remediación; aquí consta lo que cada uno alcanza.

```plantuml
@startuml
title Distribucion de defectos - PR #1 por severidad y por seccion del repositorio que los porta
skinparam shadowing false
skinparam objectBackgroundColor #F5F5F5

object "Major 5" as MAJ
object "Minor 4" as MIN
object "Critical 0" as CRI

object "Grafo de proyectos\ny modulos\nF1 Major" as A
object "Capa visual\nF2 Major" as B
object "Portal.Identity\nF3 Major" as C
object "Configuracion y arranque\nF4 Major" as D
object "Pruebas\ny arnes\nF5 Major" as E
object "Portal.Clockings\nF6 Minor" as F
object "Portal.Web / Pages\nF7 Minor" as G
object "Portal.Persistence\nF8 Minor" as H
object "Iteration Plan\nF9 Minor" as I

CRI --> MAJ : ninguna puerta\nla bloquea
MAJ --> A
MAJ --> B
MAJ --> C
MAJ --> D
MAJ --> E
MIN --> F
MIN --> G
MIN --> H
MIN --> I

note right of A
  Major 1 - la tabla de modulos del SAD y las
  reglas 1, 4 y 5 de CONTRIBUTING 4.3
end note

note right of B
  Major 2 - CON-019 y la comprobacion 5.9:
  no hay hoja de estilo, ni documento HTML,
  ni tokens del diseno obligatorio
end note

note right of C
  Major 3 - el mecanismo de autenticacion
  federada no esta resuelto: el proveedor
  sustituto confia en cabeceras del cliente
end note

note right of D
  Major 4 - CONTRIBUTING 4.9 y 5.4: nombres de
  atributo literales en codigo y arranque que
  no falla con configuracion obligatoria ausente
end note

note right of E
  Major 5 - CONTRIBUTING 4.10 y el criterio E2:
  la cola de reintento y cuatro clases de
  produccion no tienen ninguna prueba
end note

note left of F
  Minor 1 - reloj ambiente en una clase
  de dominio estatica
end note

note left of G
  Minor 2 - la vista convierte instantes y
  resuelve la zona por su cuenta
end note

note left of H
  Minor 3 - almacen singleton compartido entre
  peticiones frente a CONTRIBUTING 4.6
end note

note left of I
  Minor 4 - UC-010 adelantado sobre un plan
  que lo situa en Construction It-1
end note
@enduml
```

```plantuml
@startuml
title Mapa anotado del PR #1 - donde aterriza cada hallazgo sobre el grafo de modulos que el SAD fija
skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Arbol entregado por el PR #1" {
  component "Portal.Web\nPages/*.cshtml, Program.cs\nProveedorDeIdentidadDeSustituto.cs" as WEB
  component "Portal.Contracts\nContratos.cs, Tipos.cs" as CONT
  component "Portal.Identity\nServicioDeSesion.cs, MapaDeGruposDeAd.cs" as IDENT
  component "Portal.Directory\nClienteLdapDeAtributos.cs, ServicioDeDirectorio.cs" as DIR
  component "Portal.Clockings\nServicioDeFichajes.cs, CalculadoraDePeriodo.cs" as FIC
  component "Portal.Audit\nServicioDeAuditoria.cs" as AUD
  component "Portal.Persistence\nAlmacenDelPortal.cs, Migraciones/*.sql" as PER
  component "Portal.News\nAUSENTE: CLS-022 a CLS-026, INT-003" as NOT
}

package "Portal.Tests" {
  component "Uc001FicharTests\nUc003DirectorioTests\nUc009CorreccionTests\nInstantesYPeriodoTests" as TEST
}

WEB ..> PER : F1 Major - prohibido por el SAD
WEB ..> FIC : F1 Major
WEB ..> DIR : F1 Major
WEB ..> IDENT : F1 Major
WEB ..> AUD : F1 Major
CONT ..> PER : F1 Major - ciclo
PER ..> CONT
TEST ..> FIC
TEST ..> DIR
TEST ..> AUD

note right of WEB
  F2 Major - sin Layout, sin wwwroot,
  sin hoja de estilo: CON-019 sin cumplir
  F3 Major - el sustituto de identidad lee el
  nivel de una cabecera del cliente
  F7 Minor - la vista convierte instantes
end note

note right of CONT
  F1 Major - declara INT-006 a INT-010, que el
  Design Model fija en Portal.Persistence
end note

note right of IDENT
  F1 Major - IProveedorDeIdentidad no es INT-NNN
  F5 Major - sin ninguna prueba propia
end note

note right of DIR
  F1 Major - IAtributosDeDirectorio no es INT-NNN
  F4 Major - sAMAccountName literal en codigo
  F5 Major - ClienteLdap sin prueba
end note

note right of FIC
  F6 Minor - DelDia lee el reloj ambiente
end note

note right of PER
  F8 Minor - singleton compartido, candado global
end note

note bottom of NOT
  F1 Major - el modulo que el Design Model
  asigna a COMP-005 no existe en el arbol
end note

note bottom of TEST
  F5 Major - la cola de reintento del cliente
  vive en el .cshtml y no se prueba; el proyecto
  ni referencia Portal.Web
end note
@enduml
```

**Major — el grafo de proyectos no implementa la vista de implementación del SAD.** `Portal.Web` referencia `Portal.Persistence` y los cuatro módulos de dominio, y `Program.cs` compone el almacén y lee las claves `Ldap:*`: la tabla de módulos del SAD dice que `Portal.Web` no puede depender de la base ni de un módulo de dominio, y §5.2 manda rechazar sin discusión una referencia que cruce las reglas de §4.3. `Portal.Contracts` declara las cinco interfaces de repositorio que el Design Model fija en `Portal.Persistence` y `Portal.Persistence` las vuelve a declarar, de modo que `Portal.Contracts` —la hoja del grafo— deja de ser hoja. `IAtributosDeDirectorio` e `IProveedorDeIdentidad` son interfaces de frontera sin `INT-NNN`. `Portal.News` no existe.

**Major — la capa visual no implementa el diseño obligatorio.** Páginas que son fragmentos `<section>` sin documento HTML; el diff de `Index.cshtml` borra el documento de arranque y lo sustituye por una sección. Sin `wwwroot/`, sin hoja de estilo, sin `_Layout`, sin `_ViewImports`: los tokens de «Patrones de interfaz» del Design Model no existen y los nombres de clase de las vistas no resuelven a nada. CON-019 da al diseño autoridad sobre la capa visual; §4.8 y §5.9 lo exigen.

**Major — el mecanismo de autenticación federada no está resuelto y su sustituto escala privilegios.** El proveedor sustituto toma sujeto y grupos de cabeceras que envía el cliente; con una cabecera, cualquier portador de la red corporativa obtiene el nivel RRHH y con él las tres operaciones de RRHH. No hay manejador OIDC registrado ni claim validado en ningún punto. El paquete anclado se declara en `Portal.Identity.csproj` y no lo usa nadie.

**Major — la configuración no cumple §4.9 ni §5.4.** El atributo del identificador de AD es literal en código, los seis nombres del mapa son valores por defecto en las propiedades, y el arranque sustituye la configuración obligatoria ausente por cadena vacía sin llamar a `Validar()`, de modo que el fallo aparece en la primera búsqueda del directorio y no al arrancar.

**Major — la cobertura de prueba no alcanza el código entregado.** La cola de reintento completa vive dentro de `Fichajes.cshtml` y no tiene prueba; `CLS-008` —cuya firma el Design Model declara para poder probarla con un enviador falso— no existe como clase; `Portal.Tests` no referencia `Portal.Web`. `ClienteLdapDeAtributos`, `ServicioDeSesion`/`MapaDeGruposDeAd` y `ServicioDeAuditoria` no tienen prueba propia.

**Minor.** El reloj ambiente en `CompositorDeDias`; la conversión de instantes dentro de la vista; el almacén singleton con candado global frente a §4.6; y UC-010 adelantado sobre un plan que lo sitúa en Construction It-1. Ninguno retiene la puerta y los cuatro constan para que su dueño los corrija en su siguiente turno.

## Resolutions and Actions
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Conciliación de las claves anteriores de esta lente, una por una.**

| Clave | Artefacto | Inspección en esta pasada | Disposición |
|---|---|---|---|
| `Software Architecture Document#F1` | Software Architecture Document | NFR-002 tiene hoy dos aristas en el grafo —COMP-001 y COMP-006— y la subsección que reparte la ventana de servicio entre el parque de Infraestructura y las dos propiedades del portal está en el documento | Cerrada en la iteración 2; el contenido se sostiene |
| `Software Architecture Document#F2` | Software Architecture Document | Ningún identificador de tres dígitos fuera de las familias del catálogo sobrevive; `COMP-303` no está | Cerrada en la iteración 2; el contenido se sostiene |
| `Software Architecture Document#F3` | Software Architecture Document | La tabla de Use-Case View tiene las columnas Orden / Caso de uso / Qué decide / Riesgos, y remite la iteración a su dueño | Cerrada en la iteración 2; el contenido se sostiene |
| `Software Architecture Document#F4` | Software Architecture Document | El diagrama de UC-001 no tiene participante AUD y la decisión de que un fichaje normal no escribe rastro está declarada en nota y en párrafo | Cerrada en la iteración 2; el contenido se sostiene |
| `Software Architecture Document#F5` | Software Architecture Document | La fila «Operación de fichar» de Size and Performance describe una sola escritura, la marca; el barrido no encuentra otra tabla que atribuya a esa ruta una escritura en COMP-006 | Cerrada en la iteración 4; el contenido se sostiene |
| `Iteration Plan#F1` | Iteration Plan | El plan distingue ejercido de retirado y la tabla riesgo por riesgo coincide con lo que el Risk List sostiene | Cerrada en la iteración 3; el contenido se sostiene |
| `Iteration Plan#F2` | Iteration Plan | Un solo roadmap, un solo plan fino, toda clave del ledger con ítem y criterio, y la preservación declarada por ausencia de defecto y no por lectura del ledger | Cerrada en la iteración 4; el contenido se sostiene |
| `Test Evaluation Summary#F1` | Test Evaluation Summary | El anclaje del criterio de entrada es la propiedad del componente y la decisión que la fija; el documento ya no fija el identificador de una ejecución de CI | Cerrada en la iteración 4; el contenido se sostiene |
| `Use-Case Model#F1` | Use-Case Model | Las cuatro aristas `Realizes` de COMP-004 se contrastan una a una y el grafo las devuelve sin marca | Cerrada en la iteración 3; el contenido se sostiene |
| `Test Evaluation Summary#F2` | Test Evaluation Summary | Dos de las tres cosas que su recomendación ordenaba están hechas; persiste «Las otras catorce filas se sostienen sin cambio», que relata la corrección anterior del propio documento | **Sigue abierta** y se re-registra bajo su clave en `Findings` |

**Ninguna clave de esta lente se cerró en esta pasada, y la razón importa.** La única que estaba abierta al empezar —`Test Evaluation Summary#F2`— no está corregida: se inspeccionó contra el contenido persistido y el defecto, reducido, sigue ahí. Cerrarla porque dos tercios de su remediación están hechos dejaría el ledger afirmando una corrección que el documento no contiene. La inspección no emite un `resolve_artifact_finding` y la clave se re-registra en `S2` bajo su propio `findingKey`, que es lo que impide que el panel muestre dos filas del mismo defecto.

**Las nueve claves cerradas se verificaron contra el contenido, no contra el texto de su cierre.** Es la comprobación que el Development Case fija en su comprobación previa a persistir: una justificación se comprueba contra el ledger y contra el grafo, no contra la memoria de la iteración anterior. Las nueve pasan, y una de ellas —`Software Architecture Document#F5`— se verificó además con el barrido que su propia recomendación pedía, que era comprobar si el mismo error aparecía en otra tabla de resumen. No aparece.

**Lo que esta lente no cierra, y no es suyo.** Una clave emitida por otra lente no se toca: `Software Architecture Document#F1` de la lente de gestión —el recuento de rutas auditadas de la celda de atomicidad— es de esa lente y su cierre lo verifica ella. Al leerla en esta pasada comprobé que el párrafo vecino y la celda siguen discrepando en el recuento, pero registrarlo aquí como hallazgo propio sería contar dos veces el mismo defecto, y anotar su cierre sería peor. Se deja donde está y con su dueño.

**Acciones que esta lente asigna, con su dueño y su orden.**

| # | Acción | Dueño | Qué la cierra | Retiene la puerta |
|---|---|---|---|---|
| 1 | Confirmar las nueve aristas `Realizes` de COMP-005 y COMP-006 que siguen en sospecha, con el contraste caso por caso de `Use-Case Model#F2` | System Analyst | `model_query_traces(COMP-005, upstream)` y `model_query_traces(COMP-006, upstream)` devuelven sus aristas sin marca | **Sí** |
| 2 | Materializar `CON-006 → INT-011` y `CON-012 → INT-011` en el árbol, o corregir la fila si el puerto no deriva de una de las dos, de `Design Model#F1` | Designer | `model_query_traces(INT-011, both)` devuelve lo que la fila declara | **Sí** |
| 3 | Dictaminar CR #4 —dónde vive el sustituto de CON-014 respecto del mecanismo real y qué contrato de nivel de permiso sobrevive a un token sin claim— y cerrar después el blocker de identidad | Software Architect, y el ejecutor que el dictamen nombre | `cr:approved` en CR #4 con el dictamen en su cuerpo, y el nivel de permiso resuelto sólo desde un token validado | **Sí**, primero en el orden |
| 4 | Corregir `Implementation Model#F1` a `F9` y las tres CR `priority:high` asignadas —#5, #6, #7—, y el Integrator la #3 sobre el trabajo `Pruebas` de la CI | Implementer e Integrator | Los nueve hallazgos cerrados; el trabajo `Pruebas` falla cuando no hay proyecto de prueba | **Sí** |
| 5 | Llevar PR #1 a `APPROVED`, fusionar en `iteration/E1`, comprobar la CI de esa rama tras la fusión y ejecutar la prueba de arquitectura con el arnés en pie | Code Reviewer, Integrator y Tester | Pull request aprobado y fusionado; ejecución de CI en `iteration/E1`; Test Evaluation Summary con resultado en lugar de «bloqueada» | **Sí** |
| 6 | Abrir el pull request de cierre `iteration/E1 → main` y escribir la etiqueta de línea base, que CR #8 registra como bloqueada | Integrator y Configuration Manager | Etiqueta escrita sobre un `main` que contiene el incremento, con ambas compuertas verificadas | **Sí** |
| 7 | Corregir los dos recuentos por banda de `Risk List#F1` y recomponer las dos tablas de riesgo de `Software Architecture Document#F6` sobre el registro persistido | Project Manager y Software Architect | Los recuentos cuadran con la tabla y con la escala; las tablas del SAD no enumbran un riesgo del registro | No |
| 8 | Sustituir la frase de `Test Evaluation Summary#F2` por la afirmación en presente, sin comparación con la versión anterior del documento | Test Manager | La frase sigue siendo verdadera cuando el lector no sabe qué decía el documento antes | No |
| 9 | Registrar la arista `AC-001` en el catálogo de casos y justificar por qué traza a un caso de UC-001 y no a uno propio, de `Test Case#F1` | Test Designer | `model_query_traces(AC-001, downstream)` devuelve al menos un caso; los cinco criterios devuelven algo | No |

**El orden no es una preferencia.** La acción 3 va antes que las demás porque mientras el nivel privilegiado se resuelva desde una cabecera que el cliente escribe, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada: un veredicto de aprobación ahí afirmaría que las rutas de RRHH funcionan cuando lo único que se sabe es que cualquiera las alcanza. Las acciones 4 y 5 van después y en ese orden porque una prueba no se puede ejecutar sobre un árbol que no está integrado, y el árbol no se integra mientras su revisión esté con cambios pedidos. Las acciones 1 y 2 no dependen de las otras y su dueño puede hacerlas en su turno siguiente.

**Ninguna acción de esta tabla toca alcance declarado.** Cero líneas de `FR`, `NFR`, `CON`, `AC` o `BG` se mueven: las nueve son corrección de contenido, de traza o de integración dentro de lo ya declarado. Ninguna exige una decisión del stakeholder, y por eso esta lente no eleva ningún `REQUIRES_USER_INPUT`. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre.

### Business Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

`[PLAN] artifacts × prior BR findings with resolution==null: Development Case: [0]. TOTAL: 1.`
`[PROGRESS] artifact=Development Case (1/1), finding index=0 (1/1 total), decision=Resolved.`
`[EXIT] S_RECONCILE complete: closed=1, deferred=0, rejected=0, left-open=0. Total disposed: 1 of 1.`

#### Reconciliación de los hallazgos previos de esta lente

| Clave | Severidad | Decisión | Qué se verificó contra el contenido persistido de hoy |
|---|---|---|---|
| `Development Case#F1` (iteración 3) | Info | **Resolved — cerrado con su evento de resolución** | La sección «Optional Artifact Triggers» cierra ahora con «Compromiso registrado para la apertura de Elaboration», que obliga a comprobar el disparador de `Glossary` contra los tres términos con nombre propio —«categoría del trabajador» (FR-010, cuatro valores y la posibilidad de quedar vacía), «noticia destacada» (FR-005, FR-008, bandera manual y puede no haber ninguna) y los estados del día de fichaje (FR-001, FR-003, NFR-003)— antes de confirmarlo como no cumplido, y declara expresamente que no es disparador cumplido hoy ni autoriza a producir el Glossary en esta fase. La condición que la observación pedía dejar anotada está registrada en el documento, no solo en esta revisión |

**Ninguna clave de esta lente queda abierta.** El único defecto que esta lente había emitido en tres iteraciones de Inception era la observación de arriba, y se cierra por contenido: lo que pedía —que la reevaluación de Elaboration no resolviera el disparador leyendo solo la fila actual— está escrito en la propia tabla de disparadores.

**Comprobación de deduplicación.** Ningún defecto de negocio se registra bajo clave de otra lente, y ninguna clave de otra lente se re-emite aquí. Los defectos abiertos de este hito sobre `Use-Case Model`, `Software Architecture Document`, `Iteration Plan`, `Risk List` y `Test Evaluation Summary` pertenecen a la lente técnica y a la de gestión; esta lente verificó de ellos una sola cosa que le corresponde —que el anclaje de `CON-021` y `CON-022` sobreviviera a los cambios de esta iteración, y sobrevive— sin re-emitirlos.

#### Acciones que esta lente no ordena, y por qué

No pide corrección de negocio al System Analyst: no hay defecto de negocio que corregir. No pide al Process Engineer revisar la clasificación §4: está registrada y se confirma contra los hechos del alcance en esta misma revisión. No pide al Software Architect, al Project Manager ni al Test Manager nada: sus defectos constan con su dueño y su lente. No abre ninguna Change Request: nada de lo revisado toca una línea de alcance declarado.

**Por qué un cero sostenido cuatro iteraciones no es una lente que no mira.** Cada iteración ejecutó las siete comprobaciones y cada una podía haber fallado: la clasificación registrada podía contradecir la prosa del Development Case, los diez casos de uso podían no citar `FR-NNN`, alguna de las cinco reglas declaradas podía haber perdido su anclaje al moverse `UC-001`, y el cuarto control del directorio podía no ser derivable de la restricción. Ninguna falló sobre el contenido de hoy.

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Reconciliación de los hallazgos previos de esta lente

`[PLAN] artifacts × prior MR findings with resolution==null: Risk List: [1], Iteration Plan: [2]. TOTAL: 2.`
`[PROGRESS] artifact=Risk List (1/2), finding index=1, decision=Resolved.`
`[PROGRESS] artifact=Iteration Plan (2/2), finding index=2, decision=Resolved.`
`[EXIT] S_RECONCILE complete: closed=2, deferred=0, rejected=0, left-open=0. Total disposed: 2 of 2.`

| Clave | Severidad | Decisión | Qué se verificó contra el contenido persistido de hoy |
|---|---|---|---|
| `Risk List#F2` (iteración 3) | Minor | **Resolved** | La justificación de la escala ya no reproduce el total de iteraciones. «Risk Classification» cierra con «Esta sección no reproduce el número de iteraciones de ninguna fase... remite el total de iteraciones a su dueño, el roadmap del Iteration Plan, donde vive y donde cambia», y la justificación del Impacto 4 describe la banda por lo que mide —calendario de fase frente a contenido del producto— sin citar ningún total. Las ocho bandas no cambiaron, y R001 y R002 conservan identificador y magnitud declarados |
| `Iteration Plan#F2` (iteración 2) | Major | **Resolved** | El plan asigna ítem de trabajo y criterio de salida a toda clave del ledger y dejó de apoyar la preservación en él. La tabla de cabecera nombra seis claves con su ítem y su criterio; O2 enuncia el objetivo de no apoyar la preservación en el registro y E4 lo convierte en propiedad verificable; O3 e ítem 5 dejan el Software Architecture Document con trabajo asignado en lugar de declararlo preservado; y la discrepancia entre dos versiones del plan que el hallazgo señalaba como agravante ha desaparecido, porque queda una sola sección de roadmap y una sola de plan fino, ambas declaradas como las únicas del documento |

**Ninguna clave se re-registra bajo su `findingKey`.** Las dos se cierran por contenido: la propiedad que cada una exigía se cumple en el texto de hoy y se comprobó leyéndolo, no leyendo la corrección anunciada.

#### El veredicto y la sanción

**Veredicto de esta lente: Go.** Los cinco criterios de salida del hito LCO se cumplen. Ningún Critical y ningún Major quedan abiertos sobre artefacto alguno del baseline; dos Minor permanecen, ambos de lectura de documentos, y ninguno retiene la puerta.

```plantuml
@startuml
title Cumplimiento de los criterios de salida LCO - Inception iteracion 4 (LCO)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Criterio (1) acuerdo de alcance - PASS" {
  class "Los cuatro STK y los objetivos declarados\nestan confirmados por STK-001" as C1 {
    evidencia : confirmacion registrada en Inception It-1
    no_se_reabre : ningun hallazgo de este hito toca una linea de alcance
  }
}

package "Criterio (2) viabilidad - PASS" {
  class "La arquitectura candidata se ejecuta contra\nsustitutos bajo control del equipo" as C2 {
    evidencia : SAD, vista de despliegue y CON-014
    no_se_recorta : nada de alcance se recorta ni se aplaza
  }
}

package "Criterio (3) riesgos identificados y clasificados - PASS" {
  class "Ocho riesgos con magnitud derivada de\nprobabilidad x impacto" as C3 {
    evidencia : Risk List, matriz de exposicion
    aceptacion : los cuatro Significant, con la concesion de STK-001
  }
}

package "Criterio (4) un solo roadmap y un solo plan fino - PASS" {
  class "Nueve iteraciones, plan fino de It-4 con once\nitems y una sola numeracion" as C4 {
    evidencia : Iteration Plan, E3 y E4
    cierra : Iteration Plan F2 de las dos lentes
  }
}

package "Criterio (5) arquitectura candidata, traza completa y\ntablas de resumen coherentes - PASS" {
  class "Todo requisito declarado tiene elemento que\nlo realiza; ninguna arista con marca de sospecha" as C5 {
    evidencia : matriz de trazabilidad, cobertura 100 por ciento
    cierra : SAD F5 y Use-Case Model F1
  }
  class "Ninguna tabla de resumen contradice la decision\nque resume" as C5b {
    evidencia : fila de fichar y fila de atomicidad de Quality
    resto : un recuento de rutas, Minor, no retiene la puerta
  }
}

class "VEREDICTO DE ESTA LENTE" as V {
  criterios_cumplidos : 5 de 5
  critical : 0
  major : 0
  minor : 2 abiertos, ninguno retiene
  veredicto : Go
}

C1 --> V
C2 --> V
C3 --> V
C4 --> V
C5 --> V
C5b --> V

note bottom of V
  Go es el veredicto de esta lente sobre los
  criterios de salida. La sancion de avance no
  la emite esta lente: se solicita al stakeholder.
end note

note bottom of C4
  El criterio exigia la unicidad de roadmap, plan
  fino y numeracion. El plan la enuncia como
  propiedad verificable en E3, no como promesa.
end note
@enduml
```

**Lo que el stakeholder respondió.** Esta lente es la que pregunta al stakeholder si sanciona avanzar. Su respuesta es el registro.

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| Revisión del hito LCO, veredicto Go, cinco de cinco criterios cumplidos, 0 Critical y 0 Major abiertos, 2 Minor que no retienen la puerta: ¿sancionas avanzar más allá del LCO hacia Elaboration? | **Yes** | **Stakeholder sanction: GRANTED** — la fase puede avanzar a Elaboration. La pregunta enunció los dos Minor abiertos con su defecto literal, de modo que la sanción se concedió con ellos a la vista |
| ¿Algo que el equipo deba saber antes de que esta puerta se cierre — una decisión, una corrección, una prioridad? | **Sin respuesta** | Nada que registrar. No se le atribuye prioridad, requisito ni condición alguna que no enunciara |

**Stakeholder confirmation: CONFIRMED** — el alcance y los objetivos quedaron confirmados en la iteración 1, junto con FR-011 y FR-012 como requisitos suyos y no como inferencias; ningún hallazgo de este hito ha tocado una línea de alcance declarado y esta revisión no los ha reabierto.

**Stakeholder sanction: GRANTED.** La sanción se pidió con el veredicto y los dos defectos abiertos dentro de la pregunta, y se concedió. No se deduce de ella ninguna condición que el stakeholder no haya enunciado.

```plantuml
@startuml
title Intercambio de sancion de esta revision - pregunta, respuesta y lo que queda registrado (LCO, Inception iteracion 4)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Lo que pregunto esta lente" {
  class "P1 Sancion de avance\ncon veredicto Go,\n5 de 5 criterios, 0 Critical / 0 Major /\n2 Minor enunciados en la pregunta" as Q1
  class "P2 Algo que el equipo deba saber" as Q2
}

package "Lo que el stakeholder responde" {
  class "Yes" as A1
  class "sin respuesta" as A2
}

package "Lo que queda registrado" {
  class "Stakeholder sanction : GRANTED\nla fase puede avanzar a Elaboration" as R1
  class "Nada que registrar" as R2
  class "Stakeholder confirmation : CONFIRMED\nno reabierta en esta revision" as R3
}

Q1 --> A1
Q2 --> A2
A1 --> R1
A2 --> R2
R1 --> R3

note bottom of R1
  La sancion se concede sobre el estado que la
  pregunta describe: los dos Minor abiertos
  constaban en ella con su defecto literal.
  No se le atribuye condicion alguna que no
  haya enunciado.
end note

note bottom of R3
  Confirmar el alcance y sancionar el avance son
  dos actos distintos: el primero quedo hecho en
  la iteracion 1 y esta revision no lo reabre.
end note
@enduml
```

#### Acciones que quedan abiertas, con su dueño y su condición de cierre

| Clave | Sev. | Artefacto | Dueño | Qué cierra el defecto — verificación, no promesa |
|---|---|---|---|---|
| `Software Architecture Document#F1` (esta lente) | Minor | Software Architecture Document | Software Architect | La fila «Atomicidad de acción y rastro» de «Quality» enumera las cinco rutas de NFR-003 y concuerda con el párrafo que sigue a la tabla. Comprobación: ninguna celda de la tabla cuenta rutas o elementos sin coincidir con el requisito que la sostiene |
| `Test Evaluation Summary#F2` (lente técnica) | Minor | Test Evaluation Summary | Test Manager | El documento deja de contar los hallazgos del ledger en «Defects and Incidents» y de relatar su propia corrección en «La fila que cambió, y por qué» y en «Conclusions», dejando la propiedad que esas secciones enuncian. Ninguna fila de la tabla de objetos de prueba y ningún criterio de entrada cambian |

**Ninguno de los dos retiene la puerta y ninguno la retuvo antes de la sanción.** Ambos son corrección de contenido dentro del alcance declarado, con dueño nombrado y remedio escrito en el hallazgo. Su corrección no exige reabrir el hito: se ejecuta en el turno siguiente de su dueño y se verifica releyendo la sección corregida.

**Ninguna Change Request se abre por estos dos defectos.** El ledger de Change Request declara el registro vacío y su ausencia sigue siendo la correcta: son corrección de contenido sobre artefactos sin etiquetar y ninguno toca una línea de alcance. Si el stakeholder ordenara corregirlos, esa orden sí entraría por el registro como cualquier otra.

**Lo que esta revisión no pide.** No pide producir un artefacto OPTIONAL: los seis están evaluados por el Development Case, ninguno disparado, y esta revisión no reabre esa decisión. No pide recortar alcance para que el hito cierre, que es lo que CON-009 y la condición de la aceptación de riesgos de STK-001 prohíben expresamente. No pide la Iteration Assessment: su dueño la escribe en el punto de contacto posterior a esta revisión. No reabre la pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida: sigue fuera de este ciclo por decisión del stakeholder.

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Lo que el stakeholder respondió en esta revisión, registrado literalmente.**

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| Revisión del hito LCO, veredicto Go, cinco de cinco criterios de salida cumplidos, 0 Critical y 0 Major abiertos, 2 Minor que no retienen la puerta: ¿sancionas avanzar más allá del LCO hacia Elaboration? | **Yes** | **Stakeholder sanction: GRANTED** — la fase puede avanzar a Elaboration. La pregunta enunció los dos Minor abiertos con su defecto literal, de modo que la sanción se concedió con ellos a la vista |
| ¿Algo que el equipo deba saber antes de que esta puerta se cierre — una decisión, una corrección, una prioridad? | Sin respuesta | Nada que registrar. No se le atribuye prioridad, requisito ni condición alguna que no enunciara |

**Stakeholder confirmation: CONFIRMED** — el alcance y los objetivos quedaron confirmados en la iteración 1, junto con FR-011 y FR-012 como requisitos suyos y no como inferencias; ningún hallazgo de este hito ha tocado una línea de alcance declarado y esta revisión no los ha reabierto.

**Stakeholder sanction: GRANTED.** La sanción se pidió con el veredicto y los dos defectos abiertos dentro de la pregunta, y se concedió. No se deduce de ella ninguna condición que el stakeholder no haya enunciado.

**La orden de rework de las iteraciones 2 y 3, y su estado.** «Corregid los major findings para poder avanzar fase; los menores si se pueden corregir mejor también» consta como **Stakeholder finding** desde la iteración 2 y fue la instrucción vigente de las iteraciones 3 y 4. Está ejecutada: los seis Major del hito están cerrados y verificados contra el contenido persistido, y siete de los nueve Minor también. Ninguna línea de alcance declarado se movió para pagarla, que es la condición que el stakeholder puso a su aceptación de riesgos (CON-009 y la concesión de STK-001).

**Resoluciones emitidas en esta revisión.** Catorce claves cerradas por su lente emisora, cada una con su evento de resolución en el ledger. En esta pasada se cerraron seis: `SAD#F5` (Major), `Iteration Plan#F2` de las dos lentes (Major), `Test Evaluation Summary#F1` (Minor), `Risk List#F2` (Minor) y `Development Case#F1` (Info). Ninguna se re-registró bajo su `findingKey`, porque ninguna persiste en el contenido de hoy. Dos claves nuevas se registraron en esta pasada, ambas Minor: `SAD#F1` de la lente de gestión y `Test Evaluation Summary#F2` de la lente técnica.

**Acciones que quedan abiertas, con su dueño, su orden y la condición verificable que las cierra.**

| Orden | Clave | Sev. | Dueño | Acción | Qué la cierra — verificación, no promesa |
|---|---|---|---|---|---|
| 1 | `Software Architecture Document#F1` (Management Reviewer) | Minor | Software Architect | Sustituir «las cinco acciones sobre noticias y directorio» por «las cuatro acciones sobre noticias y directorio —publicar, editar, despublicar y asignar la categoría de un trabajador—» en la fila «Atomicidad de acción y rastro» de «Quality», o dejar el recuento al párrafo que ya lo enuncia bien. Barrer al persistir toda celda de la tabla que cuente rutas o elementos, contrastándola contra el requisito que la sostiene | La celda enumera las cinco rutas de `NFR-003` y concuerda con el párrafo que sigue a la tabla. Lo cierra la lente Management Reviewer, que lo emitió |
| 2 | `Test Evaluation Summary#F2` (Reviewer) | Minor | Test Manager | Sustituir en «Defects and Incidents» la frase que cuenta los hallazgos por la cita sin estado; retitular «La fila que cambió, y por qué» por la propiedad que la sección enuncia —el objeto de prueba de FR-001 se ancla en ADR-004 y en `SS-F-08`— y suprimir de su cuerpo y del de «Conclusions» las oraciones que relatan la corrección. Lo que la sección aporta —quince filas de objeto de prueba, cada una anclada en la propiedad del componente— no cambia | El documento deja de contar los hallazgos del ledger y de relatar su propia corrección, conservando la propiedad que esas secciones enuncian. Ninguna fila de la tabla de objetos de prueba y ningún criterio de entrada cambian. Lo cierra la lente Reviewer |

**Por qué el SAD va primero.** Es el único de los dos que un rol consume para construir: el Designer y el Tester leen esa celda para saber qué rutas llevan rastro, y el recuento equivocado los mandaría a buscar una quinta acción sobre noticias o directorio que ningún requisito declara. El otro defecto no lo lee nadie para construir. El orden es de consumo, no de severidad.

**Ninguna Change Request se abre por estos dos defectos.** El ledger de Change Request declara el registro vacío y su ausencia sigue siendo la correcta: son corrección de contenido sobre artefactos sin etiquetar y ninguno toca una línea de alcance. Si el stakeholder ordenara corregirlos, esa orden sí entraría por el registro como cualquier otra.

**Lo que esta revisión no pide.** No pide producir un artefacto OPTIONAL: los seis están evaluados por el Development Case, ninguno disparado, y esta revisión no reabre esa decisión — el compromiso de reevaluar el disparador de `Glossary` contra los tres términos con nombre propio al abrir Elaboration queda registrado en el propio Development Case. No pide recortar alcance para que el hito cierre, que es lo que CON-009 y la condición de la aceptación de riesgos de STK-001 prohíben expresamente. No pide la Iteration Assessment: su dueño la escribe en el punto de contacto posterior a esta revisión. No reabre la pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida: sigue fuera de este ciclo por decisión del stakeholder.

```plantuml
@startuml
title Ciclo de vida de un hallazgo de este hito y precedencia del rework remanente (LCO, Inception iteracion 4)

skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

hide empty description

[*] --> OPEN
state "Abierto - record_artifact_finding" as OPEN
state "Corregido por el dueno del artefacto" as FIXED
state "Verificado por la lente emisora" as VERIF
state "Cerrado - resolve_artifact_finding" as CLOSED

OPEN --> FIXED : hallazgo con dueno y remedio
FIXED --> VERIF : se relee el contenido persistido
VERIF --> CLOSED : la correccion cierra el defecto
VERIF --> OPEN : no lo cierra, se re-registra\nbajo la misma clave

state "PRECEDENCIA REMANENTE" as SEQ {
  state "1. Software Architect\nSoftware Architecture Document F1" as S1
  state "2. Test Manager\nTest Evaluation Summary F2" as S2
  state "3. Las lentes emisoras cierran sus dos claves" as S3
}
S1 --> S2
S2 --> S3

note right of CLOSED
  Cierra solo la lente que emitio el hallazgo.
  El ReviewCoordinator consolida el estado:
  no lo altera y no cierra por otros.
end note

note bottom of SEQ
  Los dos Minor abiertos se ejecutan en el turno
  siguiente de su dueno y ninguno retiene la puerta.
  El orden es por consumo: el recuento de rutas
  auditadas del SAD lo lee quien dimensiona la
  cobertura de prueba.
end note
@enduml
```

**Escalamiento: ninguno activado, y por qué.** No hay hallazgo fuera de plazo — el ledger no registra vencimientos y la iteración acaba de cerrar. No hay non-compliance de procedimiento: las tres lentes convocadas ejecutaron y los 11 artefactos estaban en su estado persistido. No hay patrón sistémico que elevar al CCB: los dos defectos remanentes están contenidos en dos documentos y ninguno es consecuencia de una práctica que cruce iteraciones.

**Efectividad del evento, y su lectura.**

```plantuml
@startuml
title Efectividad del evento de revision del hito LCO - cobertura, ledger y estado al consolidar (Inception, iteraciones 1 a 4)

hide empty members
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Cobertura de este evento" {
  class "Artefactos persistidos\n11" as ART
  class "Artefactos leidos por esta consolidacion\n11" as REV
  class "Cobertura\n100 por ciento" as COV
  class "Lentes convocadas\n3 de 3 ejecutadas" as LEN
}

package "Ledger del hito - 16 claves" {
  class "Critical\n0" as CR
  class "Major\n6" as MA
  class "Minor\n9" as MI
  class "Info\n1" as INFO
}

package "Estado al consolidar" {
  class "Cerradas por su lente\n14" as CLO
  class "Abiertas\n2 Minor" as OPE
  class "Retienen la puerta\n0" as HOLD
}

package "Distribucion por artefacto" {
  class "Software Architecture Document\n6 - 2 Major, 4 Minor" as A1
  class "Iteration Plan\n4 - 3 Major, 1 Minor" as A2
  class "Test Evaluation Summary\n2 Minor" as A3
  class "Risk List\n2 Minor" as A4
  class "Use-Case Model\n1 Major" as A5
  class "Development Case\n1 Info" as A6
  class "Vision, Supplementary Specification\nChange Request, Iteration Assessment\n0" as A7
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

note bottom of COV
  Numerador y denominador de este evento.
  El hito no se decide sobre un subconjunto.
end note

note bottom of HOLD
  Los dos Minor abiertos son correccion de contenido
  dentro del alcance declarado. Ninguno toca alcance,
  presupuesto, seguridad, frontera de integracion
  ni residencia de datos.
end note

note bottom of A1
  Concentracion en los dos documentos que mas se
  reescribieron entre iteraciones: 10 de las 16 claves.
end note
@enduml
```

**Lectura de las métricas, que es lo único que las convierte en información.** La cobertura es del 100 % sobre los artefactos persistidos y no es un logro: es la condición de entrada. La distribución dice que el defecto no es sistemático en el baseline sino local a dos documentos —diez de las dieciséis claves se concentran en el Iteration Plan y el Software Architecture Document, que son los dos que más se reescribieron entre iteraciones—. La tendencia de las cuatro iteraciones es la que importa: las claves abiertas bajan de seis —tres Major y dos Minor, más un Info— al cerrar la iteración 3, a dos Minor al cerrar la 4, y ninguna de las cinco severidades superiores sobrevive. La lección de la fase se sostiene: reescribir un documento que se lee entero mueve el defecto de sitio, y corregir una sección exige releer las tablas que la resumen. No se reporta eficiencia de eliminación de defectos ni esfuerzo de rework: la primera exige defectos hallados en prueba frente a defectos hallados en revisión, y en Inception no se ejecuta prueba de producto; el segundo exige horas medidas, unidad que este sistema no produce. Reportarlos con una cifra habría sido inventarlos.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

#### Implementación del prototipo arquitectónico — PR #1

| Clave | Severidad | Criterio | Qué la cierra | Dueño |
|---|---|---|---|---|
| `Implementation Model#F1` | Major | `design-divergence` | El grafo de proyectos coincide con la vista de implementación del SAD: `Portal.Contracts` sin dependencias y sin las cinco interfaces de repositorio, `Portal.Web` sin referencia a `Portal.Persistence` ni a un módulo de dominio, ninguna interfaz de frontera sin `INT-NNN`, y `Portal.News` existente con CLS-022 a CLS-026 | Implementer |
| `Implementation Model#F2` | Major | `design-divergence` | Existe `_Layout.cshtml` con documento HTML completo y una hoja de estilo en `wwwroot/` que implementa los tokens de «Patrones de interfaz» del Design Model, incluidas las cuatro propiedades de accesibilidad declaradas | Implementer |
| `Implementation Model#F3` | Major | `design-divergence` | El manejador OIDC está registrado con las cuatro claves `Oidc:*` y el nivel de permiso se deriva de un claim del token; cualquier sustituto es inerte fuera de desarrollo y no acepta el nivel del cliente | Implementer |
| `Implementation Model#F4` | Major | `design-divergence` | Ningún nombre de atributo de AD es literal en código, el mapa no trae valores por defecto, y el arranque falla de forma explícita ante configuración obligatoria ausente | Implementer |
| `Implementation Model#F5` | Major | `untested-delivery` | Existen pruebas de la cola de reintento con enviador falso, del cliente LDAP con huecos y escapado, de las dos operaciones de auditoría y del nivel de permiso en positivo y en negativo | Implementer |
| `Implementation Model#F6` | Minor | `contained-defect` | `CompositorDeDias.DelDia` no lee el reloj ambiente | Implementer |
| `Implementation Model#F7` | Minor | `contained-defect` | La vista no convierte instantes ni resuelve la zona; los valores llegan rendidos desde el page model | Implementer |
| `Implementation Model#F8` | Minor | `contained-defect` | El almacén sustituto no es una instancia compartida entre peticiones, o el registro declara por escrito que lo es del sustituto y el candado global no cubre la lectura | Implementer |
| `Implementation Model#F9` | Minor | `contained-defect` | UC-010 se retira de la entrega, o el Iteration Plan registra su adelanto y corrige el criterio E12 | Implementer · Project Manager |

**Lo que esta revisión no cierra y no es suyo.** Ningún Critical requiere al stakeholder: los nueve hallazgos son corrección de contenido dentro del alcance ya declarado y ninguna pregunta de alcance, de riesgo o de contradicción en lo declarado queda abierta. El arnés de prueba completo —emisor OIDC de prueba y directorio de prueba— es el ítem 13 del plan fino y etapa del Integrator, no de esta entrega; lo que aquí se exige de prueba es la cobertura del código que el Implementer sí entregó, y por eso `F5` cita `ClienteLdapDeAtributos` y la cola de reintento y no la ausencia del arnés.

**El cierre lo hace esta lente en la revisión siguiente**, sobre el código como esté entonces: `resolve_artifact_finding` con `Resolved` cuando el defecto haya desaparecido del árbol, y `Rejected` si una decisión del Software Architect cambia el Design Model y el defecto deja de serlo.

## Disposition
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Disposición global de esta lente: RECHAZADO.** El LCA no se sanciona desde la lente técnica. 0 Critical, 3 Major y 4 Minor abiertos, y de los tres Major los tres retienen la puerta.

```plantuml
@startuml
title Matriz de cumplimiento - lente tecnica, Elaboracion iteracion 1 (LCA)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6
skinparam classAttributeIconSize 0
skinparam classFontStyle bold

package "PASS - arquitectura y diseno" {
  class "Los siete subsistemas mapean a casos de uso\ny no a capas ni a funcionalidades" as D1
  class "Ninguna tabla de resumen del SAD contradice\nla decision que la fija (ADR-004, ADR-006)" as D2
  class "Las dos formas de auditoria son dos tipos\ny dos operaciones, no un molde con nulos" as D3
  class "El esquema impone la unicidad en la base\ny no en la pantalla (ADR-003, ADR-006)" as D4
  class "La tabla de modulos del SAD se respeta en el\ndiseno: Contracts hoja, Persistence frontera" as D5
  class "Toda ACL tiene su CLS y ninguna desaparece" as D6
  class "El instante es absoluto y sus puntos de\nconversion a hora local son dos" as D7
}

package "PASS - requisitos" {
  class "Los diez casos de uso citan un FR declarado\nen la ranura de origen" as R1
  class "Ningun mecanismo transversal modelado\ncomo caso de uso" as R2
  class "UC-004 resuelve en dos escenarios el proceso\nque dos actores consultan" as R3
  class "FR-011 y FR-012 confirmados por el stakeholder\ny tratados como alcance confirmado" as R4
  class "La Supplementary Specification acota la\naccesibilidad a las cuatro propiedades" as R5
}

package "FAIL - traza" {
  class "Ninguna arista de traza con marca de\nsospecha al cierre de la fase" as T1
  class "Toda fila declarada de la tabla de traza\nla lleva el arbol de traza" as T2
  class "Todo criterio de aceptacion declarado tiene\nal menos un caso que lo verifica" as T3
}

package "FAIL - hito" {
  class "El incremento de la fase se ejecuta\ny su prueba corre en la CI" as H1
  class "Ningun defecto priority:critical o severity:blocker\nabierto sobre el arbol entregado" as H2
}

package "PASS - proceso y registro" {
  class "Development Case declara solo deltas y\nninguno reasigna ni omite CORE" as P1
  class "Los seis OPTIONAL reevaluados contra su\ncondicion, ninguno disparado" as P2
  class "Toda CR aprobada lleva ejecutor nombrado\ny el aparcado no lleva cr:approved" as P3
  class "La severidad la declara el submitter y la\nprioridad solo el CCM, en ejes separados" as P4
  class "Ningun recuento de riesgos por banda\ncontradice la escala ni la tabla" as P5
}

package "PASS - evidencia SCM" {
  class "Build del proyecto en success sobre main\n(.github/workflows/ci.yml)" as S1
  class "Un pull request abierto, en la linea de\nintegracion de la iteracion, no contra main" as S2
}

T1 --> T2 : la misma clase\nde defecto
T2 --> T3
H1 --> H2

note bottom of T1
  Use-Case Model#F2 Major: nueve aristas
  Realizes de COMP-005 y COMP-006 sin
  confirmar por su dueno.
end note

note bottom of T2
  Design Model#F1 Major: la fila INT-011
  declara CON-006, CON-012 y CON-013; el
  arbol lleva solo CON-013.
end note

note bottom of T3
  Test Case#F1 Minor: AC-001 sin arista
  Tests. Los otros cuatro AC la tienen.
end note

note bottom of H1
  Implementation Model#F1 Major: PR #1 en
  CHANGES_REQUESTED, iteration/E1 sin CI,
  prueba de arquitectura bloqueada.
end note

note bottom of H2
  CR #4 severity:blocker + priority:critical,
  impact:architectural, aparcada sin dictamen.
end note

note right of P5
  Risk List#F1 Minor: 4 Significant donde
  la tabla y la escala dan 5. El recuento
  no retiene la puerta; la fila si es buena.
end note

note right of S2
  PR #1 va de feature/E1-R005 a iteration/E1:
  es el mecanismo de la iteracion, no una
  violacion de disciplina de fase.
end note
@enduml
```

**Disposición por artefacto, desde esta lente.**

| Artefacto | Hallazgos abiertos de esta lente | Disposición |
|---|---|---|
| Use-Case Model | 1 Major (`F2`) | **Rechazado** — nueve aristas sin confirmar retienen la puerta |
| Design Model | 1 Major (`F1`) | **Rechazado** — una fila de traza que el árbol no respalda retiene la puerta |
| Implementation Model | 1 Major (`F1`) | **Rechazado** — el incremento no está integrado, no está probado y lleva un blocker abierto |
| Software Architecture Document | 1 Minor (`F6`) | **Aprobado con cambios** — sus cinco claves anteriores cerradas y verificadas; el Minor no retiene la puerta |
| Risk List | 1 Minor (`F1`) | **Aprobado con cambios** — el registro es correcto; sólo el recuento resumen no cuadra |
| Test Evaluation Summary | 1 Minor (`F2`, persiste) | **Aprobado con cambios** — su veredicto de misión no cumplida es correcto y fundado; el Minor es de redacción |
| Test Case | 1 Minor (`F1`) | **Aprobado con cambios** — cincuenta y siete casos y las cuatro propiedades de AC-005 separadas; el Minor es una arista |
| Supplementary Specification | 0 | **Aprobado** |
| Vision | 0 | **Aprobado** |
| Change Request | 0 | **Aprobado** — el ledger y sus guardas de arquitectura funcionan |
| Development Case | 0 | **Aprobado** — sólo deltas, contra la línea base IARI |
| Iteration Plan | 0 | **Aprobado** |
| Iteration Assessment | — | No se juzga desde aquí |

**Por qué los tres Major retienen la puerta y los cuatro Minor no.** La definición del proceso es lo que separa los dos grupos, y no la gravedad aparente. Un Major significa que otro rol construye sobre contenido equivocado o que un criterio de salida del hito falla. Los tres casos son exactamente eso: quien escriba la prueba de Construction It-1 hereda nueve especificaciones de caso de uso sobre un componente cuyo comportamiento cambió sin que su dueño lo confirme; quien recorra la traza para saber qué elemento garantiza que no hay copia local del empleado no encuentra el puerto que lo garantiza; y el criterio que define la fase —la arquitectura ejecutándose y su prueba corriendo en la CI— no se cumple, con un blocker abierto encima. Un Minor, por definición, se queda dentro de su artefacto: no lo consume ningún rol para construir y de él no depende ningún criterio de salida. Los cuatro lo son, cada uno con su dueño y su remedio escritos.

**Ninguno es Critical, y la razón importa.** Ninguno exige una decisión que sólo el stakeholder pueda tomar. Cero líneas de alcance declarado se mueven en las nueve acciones de esta revisión: no tocan un requisito, una exclusión ni una restricción. Ninguno toca presupuesto, seguridad en el sentido de una decisión de política, frontera de integración o residencia de datos. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre. Por eso esta lente no emite ningún `REQUIRES_USER_INPUT`: lo que falta es trabajo de los roles del equipo dentro de lo ya declarado.

**El veredicto sobre el hito, en una frase y sin matices.** El LCA es el punto en que la arquitectura se declara ejecutable y probada, y esa declaración no se puede hacer hoy: no hay ejecución en la rama de integración, el árbol que se construiría no contiene el prototipo, la prueba está bloqueada, y el único blocker del proyecto deja el nivel privilegiado al alcance de cualquiera que escriba una cabecera. Una arquitectura que sólo se describe no retira ningún riesgo, y esta fase tiene dos riesgos declarados retirados por decisión estructural sin la prueba que debía demostrarlo.

**Por qué esto no es un fracaso de la iteración.** El trabajo de Elaboración está hecho en su mayor parte y el diseño está cerrado desde esta lente: veintitrés clases de análisis con correspondencia una a una, cuarenta y siete de diseño con firma, once interfaces con contrato, cinco realizaciones en análisis y en diseño, cinco tipos persistidos con sus tres restricciones de unicidad y dos máquinas de estado. Lo que falta es el último tramo —dictamen, corrección, integración y ejecución— y es trabajo de una iteración, no de una fase. El proceso ya lo tiene previsto: el remedio a un hito que no cierra es otra iteración, nunca alcance recortado ni un hito declarado cerrado sin la prueba.

**Terminal del pull request.** PR #1 (`feature/E1-R005` → `iteration/E1`) sale de esta revisión con **changes requested**, restableciendo el blocker del Code Reviewer: su revisión consolidada sigue en `CHANGES_REQUESTED` y sus nueve hallazgos abiertos no son de esta lente, de modo que aprobar sobre ellos habría borrado la puerta del único rol que los evaluó. Es el único pull request abierto del proyecto. No hay ningún otro que aprobar, corregir ni diferir, y ninguna rama con etiqueta `ready-for-review` espera revisión.

### Business Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Veredicto de esta lente: BR-OK-INACTIVE — disciplina NO APLICABLE por §4, sin hallazgo de defecto y sin retención del hito.**

| Artefacto | Disposición desde esta lente |
|---|---|
| Development Case | Aprobado; la observación de la iteración 3 cerrada por contenido |
| Vision | Aprobado |
| Use-Case Model | Aprobado desde esta lente. Sus defectos abiertos son de la lente técnica y constan con su dueño |
| Supplementary Specification | Aprobado |
| Glossary | No evaluable: disparador §5.2 no cumplido, reevaluación comprometida para Elaboration |
| Casos de uso de negocio, trabajadores y entidades, realizaciones de BUC | No evaluables: disciplina inactiva por `businessProcessLed = false` |

**Lo que esta lente aporta al veredicto del hito, en una frase.** Una confirmación acotada y una negativa explícita: la inactividad de Business Modeling está fundada en los hechos del alcance declarado y no solo en una tabla del Development Case, y su no ejecución no deja ninguna de las siete familias de elemento de negocio sin destino nombrado.

**Lo que esta lente no dice, para que no se lea de más.** No certifica la calidad de los diez casos de uso, ni los umbrales de NFR-001 a NFR-003, ni la arquitectura candidata, ni el plan, ni el registro de riesgos: esas son las lentes técnica y de gestión, y sus hallazgos abiertos siguen en el ledger con su dueño y su remedio. **Esta lente no cierra el hito ni lo desbloquea: retira su propia objeción, que era ninguna.**

```plantuml
@startuml
title Disposicion de la lente de negocio sobre el hito LCO y lo que aporta al veredicto (Inception, iteracion 4)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

class "VEREDICTO DE ESTA LENTE\nBR-OK-INACTIVE" as V {
  critical : 0
  major : 0
  minor : 0
  info : 0
  retiene_la_puerta : no
  sancion : no la emite esta lente
}

class "APROBADOS DESDE ESTA LENTE" as OK {
  Development Case — observacion cerrada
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
  no_reabre_hallazgos_de_otra_lente : tienen su dueno
  no_abre_change_request : nada toca alcance declarado
  no_consolida_el_veredicto : es del ReviewCoordinator
}

V --> OK
V --> NA
OK --> NOT
NA --> NOT

note bottom of OK
  Aprobado aqui no significa sin defectos para el
  hito: significa sin defecto de negocio.
end note

note bottom of NOT
  Cero registros abiertos de esta lente al cerrar
  la cuarta iteracion de Inception.
end note
@enduml
```

**Ninguna duda consecuente abierta desde esta lente.** No se emite `REQUIRES_USER_INPUT`: esta revisión no abre ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos. El alcance y los objetivos fueron confirmados por el stakeholder en la iteración 1, FR-011 y FR-012 fueron confirmados como suyos, y la pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya; esta lente no la reabre ni la convierte en requisito.

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Veredicto: Go

**Los cinco criterios de salida del hito de Objetivos del Ciclo de Vida se cumplen.** Ningún Critical y ningún Major quedan abiertos sobre artefacto alguno del baseline: esta lente cerró sus dos claves pendientes y la lente técnica las cuatro suyas. Quedan dos Minor, ambos de lectura de documentos, y ninguno retiene la puerta.

- **Criterio (1) — acuerdo de alcance: CUMPLIDO.** El alcance, los objetivos y las exclusiones están confirmados por STK-001 desde la iteración 1, junto con FR-011 y FR-012 como requisitos suyos y no como inferencias. Ningún hallazgo de este hito ha tocado una línea de alcance en cuatro iteraciones.
- **Criterio (2) — viabilidad: CUMPLIDO.** La arquitectura candidata existe, se ejecuta contra sustitutos que el equipo controla (CON-014) y no compra viabilidad recortando ni aplazando alcance ni fijando un tope de gasto (CON-009).
- **Criterio (3) — riesgos identificados y clasificados: CUMPLIDO.** Ocho riesgos con magnitud que es la banda de su producto, recalculada; los cuatro Significant con la concesión del stakeholder y su condición; ninguno retirado por decisión del equipo.
- **Criterio (4) — un solo roadmap con sus revisiones: CUMPLIDO.** El Iteration Plan declara un solo roadmap de nueve iteraciones, un solo plan fino —Inception It-4, once ítems— y una sola numeración que el diagrama y la tabla comparten. Enuncia la unicidad como propiedad verificable (E3) y la relación con el ledger como propiedad verificable (E4).
- **Criterio (5) — arquitectura candidata, traza de todo requisito y coherencia de sus tablas de resumen: CUMPLIDO.** Todo requisito declarado tiene elemento que lo realiza en el grafo —58 aristas, cobertura 100 %, ninguna marca de sospecha— y la tabla «Size and Performance» describe en la ruta de fichar la escritura única que ADR-004 fija.

#### Salud del proyecto en sus cuatro dimensiones

```plantuml
@startuml
title Estado de salud del proyecto y sus cuatro dimensiones - LCO, Inception iteracion 4

hide empty members
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}
skinparam noteBackgroundColor #FFFBE6

[*] --> SANCIONABLE : los cinco criterios de salida se cumplen

state "SANCIONABLE (Healthy)" as SANCIONABLE {
  state "Alcance - VERDE" as SCOPE
  state "Calendario - AMBAR" as SCHED
  state "Coste - VERDE" as COST
  state "Calidad - VERDE" as QUAL
  SCOPE : cero lineas de alcance movidas en cuatro iteraciones
  SCOPE : cero alcance no declarado
  SCHED : cuarta iteracion de la fase, no planificada
  SCHED : el remedio ha sido otra iteracion, nunca alcance recortado
  COST : sin tope de tokens, el equipo no fija ninguno
  COST : sin pronostico inventado sobre fase no cerrada
  QUAL : 0 Critical y 0 Major abiertos
  QUAL : 2 Minor abiertos, de lectura de documentos
}

state "EN RIESGO (At-Risk)" as AT_RISK
state "PARADO (Stopped)" as STOPPED

SANCIONABLE --> AT_RISK : un Major abierto sobre un criterio de salida
SANCIONABLE --> STOPPED : se agota el techo de 14 dias del gate humano (R003)
SANCIONABLE --> [*] : la sancion de avance se concede

note bottom of SANCIONABLE
  La dimension de calendario sigue en ambar y no se
  disimula: la fase ha consumido una cuarta iteracion.
  Lo que la revision declara es que ningun criterio de
  salida queda sin cumplir, no que el coste de llegar
  haya sido el previsto.
end note

note bottom of QUAL
  Minor abierto no retiene la puerta: no lo consume
  ningun rol para construir y ningun criterio de salida
  depende de el. El stakeholder puede ordenar su
  correccion, y entonces se corrige.
end note

note bottom of AT_RISK
  Estado al que se vuelve si la correccion de un Minor
  abre un defecto vecino que alcance un criterio de
  salida: es la clase de defecto que ha caracterizado
  las tres iteraciones anteriores.
end note
@enduml
```

**Alcance — verde, y es lo más firme de este hito.** Cero líneas de alcance movidas en cuatro iteraciones y cero elementos no declarados. Las dos derivaciones que llegaron marcadas `[DERIVED]` fueron confirmadas por el stakeholder como requisitos suyos y ya no son inferencias. Ni el retraso de la fase ni el rework se ha pagado recortando o aplazando algo, que es la condición que el stakeholder puso a su aceptación de riesgos.

**Calendario — ámbar, y no se disimula.** La fase ha necesitado una cuarta iteración que no estaba planificada, y la causa no ha sido inestabilidad de alcance: ha sido que cada ronda de corrección sobre documentos que se leen enteros produjo defectos vecinos. El remedio aplicado ha sido otra iteración y nunca alcance recortado. Es la situación que el Impacto 4 de la escala de riesgo describe, y su tratamiento es el que la concesión de riesgo de STK-001 autoriza. No se cita ninguna cifra de gasto de esta iteración: el gasto medido se registra en la Iteration Assessment cuando la fase cierre, y esta revisión no lo inventa ni lo convierte en velocidad.

**Coste — verde por ausencia de tope, no por mérito.** No hay presupuesto declarado y CON-009 prohíbe al equipo fijar uno. Ningún ítem de trabajo de esta iteración llevó tamaño, y ninguna fecha se proyectó.

**Calidad — verde al cerrar la iteración.** Cuatro claves cerradas por la lente técnica y dos por esta, ninguna re-registrada. Los dos Minor abiertos son corrección de contenido, tienen dueño nombrado y remedio escrito, y no los consume ningún rol para construir.

#### Estado de los riesgos al cerrar la fase

```plantuml
@startuml
title Estado de los ocho riesgos del Risk List - magnitud y tratamiento al cerrar Inception iteracion 4

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Significant - 4, aceptados por el stakeholder" {
  class "R001 huecos de puesto y extension en AD" as R1 {
    magnitud : Significant 3x3
    tendencia : estable desde It-1
    tratamiento : se ejerce en Elaboration It-1
    retirado : no, el relleno es de la organizacion
  }
  class "R003 cola del gate humano de validacion" as R3 {
    magnitud : Significant 3x4
    tendencia : estable desde It-1
    tratamiento : ninguna del lado del equipo
    acotacion : techo de 14 dias, sin estimacion
  }
  class "R004 divergencia entre sustitutos y reales" as R4 {
    magnitud : Significant 3x4
    tendencia : estable desde It-1
    tratamiento : se confronta por escenario
    retirado : no, el equipo no opera los sistemas reales
  }
  class "R005 hora del fichaje sellada por el cliente" as R5 {
    magnitud : Significant 3x3
    tendencia : estable desde It-1
    tratamiento : se confronta con reloj desviado
    retirado : no, es una regla declarada
  }
}

package "Moderate - 4, gestionados por el equipo" {
  class "R006 molde unico de auditoria" as R6 {
    magnitud : Moderate 3x2
    tratamiento : evitar en Designer - Design Model
  }
  class "R007 hora local ambigua de octubre" as R7 {
    magnitud : Moderate 2x3
    tratamiento : evitar en Designer - Design Model
  }
  class "R002 adopcion del fichaje digital" as R2 {
    magnitud : Moderate 3x2
    tratamiento : aceptar, se detecta en el escenario de primer uso
  }
  class "R008 controles del diseno sin FR declarado" as R8 {
    magnitud : Moderate 3x2
    tratamiento : evitar, se registran donde viven
  }
}

class "TENDENCIA DE LA FASE" as T {
  retirados_en_Inception : 0
  escalados : 0
  identidad_y_magnitud_declaradas : R001 y R002 intactas
  retiro_planificado : Elaboration It-1 y Design Model
}

R1 -[hidden]- R3
R3 -[hidden]- R4
R4 -[hidden]- R5
R5 -[hidden]- R6
R6 -[hidden]- R7
R7 -[hidden]- R2
R2 -[hidden]- R8
R8 -[hidden]- T

note bottom of T
  Que la magnitud no se mueva en Inception es correcto
  y no prueba inaccion: la fase no ejecuta el producto,
  asi que no puede retirar la causa de ningun riesgo.
  Lo que esta revision verifica es que cada Significant
  tiene tratamiento nombrado, etapa que lo ejecuta y
  retiro declarado como no ocurrido en esta fase.
end note

note bottom of R3
  Un riesgo aceptado sin mitigacion del lado del equipo
  no es un riesgo olvidado: es uno cuya causa fija una
  restriccion declarada o lo opera otro equipo.
end note
@enduml
```

**Ningún riesgo se ha retirado en Inception, y eso es lo correcto.** La fase no ejecuta el producto, así que no puede retirar la causa de ninguno. Lo que esta revisión verifica es que cada Significant tiene tratamiento nombrado, etapa que lo ejecuta y retiro declarado como no ocurrido; que las dos evitaciones nombran la etapa que retira la causa —Designer, Design Model— y no una que solo la registre; y que ninguno de los ocho se ha cerrado por decisión del equipo. Un registro que declarase un riesgo retirado al cerrar Inception sería el defecto, no la prueba de avance.

#### Por qué Go y no Go condicional

Los cinco criterios de salida son condiciones de salida, no objetivos, y los cinco se verifican en el contenido de los artefactos. Un Go condicional habría declarado alcanzado un hito dejando por escrito que algo falta; aquí nada falta en los criterios. Lo que queda son dos Minor que por definición no retienen la puerta: no los consume ningún rol para construir y de ninguno depende un criterio de salida.

**Por qué no No-Go en consideración al calendario.** La fase ha consumido cuatro iteraciones y ese coste es real, pero no es un criterio de salida. Aprobar o negar el avance por el calendario es exactamente la inversión que el gate existe para impedir: la fase termina cuando sus criterios se cumplen, no cuando el calendario dice que debería haber terminado ni cuando el gasto acumulado hace incómodo seguir. La dimensión de calendario consta en ámbar precisamente para que no se lea como verde.

#### Disposición por artefacto

| Artefacto | Hallazgos abiertos | Disposición desde esta lente |
|---|---|---|
| Software Architecture Document | 1 Minor (`F1`, esta lente) | Aprobado con cambios; su Major `F5` cerrado y verificado |
| Iteration Plan | 0 | Aprobado; sus dos claves `F2` cerradas por su lente emisora y verificadas aquí |
| Risk List | 0 | Aprobado; `F2` cerrada y las ocho bandas recalculadas |
| Development Case | 1 Info (`F1`, Business Reviewer) | Aprobado; el Info no pide rework |
| Test Evaluation Summary | 1 Minor (`F2`, lente técnica) | Aprobado con cambios; no retiene la puerta |
| Use-Case Model | 0 | Aprobado |
| Supplementary Specification | 0 | Aprobado |
| Vision | 0 | Aprobado |
| Change Request | 0 | Aprobado; el ledger vacío es el estado correcto |
| Iteration Assessment | 0 | Aprobado; no se le exige describir la iteración que este hito revisa |
| Review Record | — | Este documento; su disposición es la de esta sección |

#### Lo que este veredicto no dice

No dice que el proyecto haya costado lo previsto: la fase ha consumido una cuarta iteración y la dimensión de calendario sigue en ámbar. No declara cerrado el hito ni cerrada la iteración: eso consta como veredicto consolidado del ReviewCoordinator. No declara verificado ningún criterio de aceptación —Inception no entrega ejecutable y AC-001 a AC-005 se verifican en las iteraciones que el Iteration Plan nombra— ni retirado ningún riesgo. No sustituye la sanción del stakeholder: la registra.

**Ninguna duda consecuente abierta desde esta lente.** Las preguntas que eran del stakeholder quedaron preguntadas y respondidas: el alcance y los objetivos en la iteración 1, FR-011 y FR-012 en la iteración 1, y la sanción de avance en esta, concedida. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta revisión no la reabre. No se emite `REQUIRES_USER_INPUT`: no queda abierta ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos.

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Veredicto consolidado de este documento: LCO ALCANZADO — las condiciones de cierre se cumplen y la fase queda sancionada para avanzar a Elaboration.**

**Las condiciones del cierre, comprobadas una a una contra el ledger y contra el registro del stakeholder.**

| Condición | Estado | Dato del que sale |
|---|---|---|
| Cero hallazgos Critical abiertos | Cumple | 0 en los 16 registros del hito |
| Cero hallazgos Major abiertos | Cumple | 0: los seis Major cerrados por su lente emisora y verificados contra el contenido persistido |
| Todos los artefactos leídos, ninguno sin leer | Cumple | 11 de 11 persistidos, cobertura 100 % |
| Los objetivos planificados de la iteración, alcanzados | Cumple | Los cinco criterios de salida LCO verificados por la lente de gestión contra el contenido de hoy |
| Stakeholder confirmation: CONFIRMED | Cumple | Confirmada en la iteración 1 y no reabierta: ningún hallazgo del hito toca una línea de alcance |
| Stakeholder sanction: GRANTED | Cumple | Concedida en esta revisión, con los dos Minor abiertos enunciados dentro de la pregunta |
| Integración del código de la iteración en el baseline con CI verde | No aplica | Inception no produce código de producto: la fase entrega documentación y configuración. La condición pertenece a Construction y Transition |

**Los tres estados posibles del veredicto y por qué este es el que es.** No es escalamiento Critical: cero hallazgos Critical, así que ninguna decisión queda reservada al stakeholder sin preguntar. No es contribución del stakeholder: ningún Major abierto, ningún artefacto sin leer, la sanción concedida y la confirmación vigente. Es el tercer estado — la fase puede avanzar. Grabar `requiresIteration: false` es correcto aquí y no abre falsamente la puerta: las siete condiciones se comprobaron contra datos del ledger, no contra la prosa de ningún artefacto.

**Los criterios de salida LCO, uno a uno, tal como los reportan las lentes que los verificaron.** (1) acuerdo de alcance, (2) viabilidad y (3) riesgos identificados y clasificados se cumplen. (4) roadmap de iteraciones con sus revisiones se cumple: un solo roadmap de nueve iteraciones, un solo plan fino —Inception It-4, once ítems—, una sola numeración que el diagrama y la tabla comparten, y `Iteration Plan#F2` de las dos lentes cerrada. (5) arquitectura candidata, traza de todo requisito y coherencia de las tablas de resumen se cumple: todo requisito declarado tiene elemento que lo realiza en el grafo —58 aristas, cobertura 100 %, ninguna marca de sospecha— y la tabla «Size and Performance» describe en la ruta de fichar la escritura única que ADR-004 fija.

```plantuml
@startuml
title Condiciones de cierre del hito LCO y el veredicto que de ellas sale (Inception, iteracion 4)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam noteBackgroundColor #FFFBE6

package "Condiciones de cierre - las siete, comprobadas" {
  class "Critical abiertos\n0" as C1 {
    dato : ledger del hito, 16 registros
  }
  class "Major abiertos\n0" as C2 {
    dato : los seis cerrados por su lente
  }
  class "Artefactos sin leer\n0 de 11" as C3 {
    dato : read_artifact_findings artefacto por artefacto
  }
  class "Objetivos de la iteracion\n5 de 5 criterios LCO" as C4 {
    dato : verificacion de la lente de gestion
  }
  class "Stakeholder confirmation\nCONFIRMED" as C5 {
    dato : linea registrada, no reabierta
  }
  class "Stakeholder sanction\nGRANTED" as C6 {
    dato : concedida con los dos Minor a la vista
  }
  class "Codigo integrado con CI verde\nno aplica en Inception" as C7 {
    dato : la fase no produce codigo de producto
  }
}

package "Lo que queda abierto, y por que no retiene" {
  class "Software Architecture Document F1\nMinor - recuento de rutas auditadas" as O1 {
    dueno : Software Architect
    consume_la_puerta : no
  }
  class "Test Evaluation Summary F2\nMinor - recuento del ledger y relato propio" as O2 {
    dueno : Test Manager
    consume_la_puerta : no
  }
}

class "VEREDICTO CONSOLIDADO\nLCO ALCANZADO" as V {
  critical : 0
  major : 0
  minor_abiertos : 2
  retienen_la_puerta : 0
  requiresIteration : false
  avance : la puerta de fase se abre a Elaboration
}

C1 --> V
C2 --> V
C3 --> V
C4 --> V
C5 --> V
C6 --> V
C7 --> V
O1 --> V : registrado, no retiene
O2 --> V : registrado, no retiene

note bottom of V
  El veredicto es de las condiciones, no del calendario.
  La fase ha consumido cuatro iteraciones y ese coste es
  real, pero no es un criterio de salida.
end note

note bottom of O1
  Se corrige en el turno siguiente de su dueno y se
  verifica releyendo la celda. No exige otra iteracion
  ni otra sancion.
end note
@enduml
```

**Por qué el calendario no mueve el veredicto.** La fase ha consumido cuatro iteraciones y ese coste es real, pero no es un criterio de salida. Aprobar o negar el avance por el calendario sería la inversión que esta puerta existe para impedir: la fase termina cuando sus condiciones se cumplen, no cuando el calendario dice que debería haber terminado ni cuando el gasto acumulado hace incómodo seguir. Las cuatro iteraciones compraron el trabajo que cada revisión de hito registró y una nueva solicitud de sanción; ninguna compró alcance, porque ninguna movió una línea de lo declarado.

**Lo que este veredicto no dice, para que no se lea de más.** No declara verificado ningún criterio de aceptación: Inception no entrega ejecutable y AC-001 a AC-005 se verifican en las iteraciones que el Iteration Plan nombra. No declara retirado ningún riesgo: R001, R003, R004 y R005 se ejercen en Elaboration It-1 y este registro no afirma su estado. No declara cerrada la Iteration Assessment: su dueño la escribe en el punto de contacto posterior a esta revisión. No convierte en verde la dimensión de calendario, que sigue en ámbar.

**Ninguna duda consecuente abierta desde esta lente.** Los dieciséis registros del hito y las dos claves abiertas son de lectura de los propios documentos y ninguno toca alcance declarado, presupuesto, seguridad, frontera de integración ni residencia de datos. Las preguntas que eran del stakeholder quedaron preguntadas y respondidas en esta revisión: la sanción de avance, concedida. La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión suya y esta consolidación no la reabre.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

**Disposición de esta lente: Changes requested sobre el PR #1.** Registrada con `scm_request_changes_on_pull_request` (revisión `6185527299`) y reflejada en el estado consolidado del PR.

```plantuml
@startuml
title Disposicion del PR #1 - de la cola a la decision terminal
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:Rama feature/E1-R005 con etiqueta ready-for-review, sin PR abierto;
note right
  La base la fija esta lente y no el autor: iteration/E1,
  que es la unica que el Integrator fusiona.
end note
:scm_create_pull_request -> PR #1;
:scm_get_pull_request_diff: 50 ficheros, 4.117 lineas anadidas;
:scm_get_build_status: run 47293745110, success;
if (la CI esta en verde?) then (no)
  :request_changes con un unico hallazgo de pipeline;
  stop
else (si)
endif
:Arbol de build del repositorio: src/ y tests/, descubierto por ci.yml;
:Toda ruta cambiada cae dentro del arbol de build;
:Comprobacion contra CONTRIBUTING 5, SAD, Design Model y criterios de salida;
:Registro de nueve hallazgos en el Implementation Model;
if (hay algun Critical o Major abierto?) then (si)
  :scm_request_changes_on_pull_request;
  note right
    5 Major: grafo de modulos, capa visual,
    identidad, configuracion y cobertura
    de prueba. 4 Minor no retienen la puerta
    pero constan con su dueno.
  end note
  :El PR no entra en iteration/E1 en esta pasada;
else (no)
  :scm_approve_pull_request;
endif
:Review Record con la disposicion y sus hallazgos;
stop
@enduml
```

**Por qué no se aprueba.** Los cinco Major no son de estilo ni de acabado: el primero deja el grafo de módulos en contradicción con la vista de implementación que el SAD fija y que §5.2 manda rechazar sin discusión; el segundo entrega una capa visual que no implementa el diseño que CON-019 declara obligatorio, y sin él la comprobación 5.9 no se puede sostener; el tercero deja el mecanismo de autenticación sin resolver y convierte el sustituto en un canal de escalada de privilegios sobre las tres operaciones de RRHH; el cuarto incumple dos reglas explícitas —§4.9 y §5.4— que existen porque el fallo aparece en el despliegue cuando ya nadie lo busca; y el quinto deja sin prueba la ruta que el criterio E2 de la iteración nombra como condición de cierre. Cualquiera de los cinco, por separado, basta para el veredicto: los cuatro primeros los lee el Software Architect en la compuerta de arquitectura y el quinto lo lee el Tester al dimensionar la prueba.

**Lo que el PR sí deja en pie y no hay que rehacer.** Los seis mecanismos que el Design Model declara resueltos y que el código respeta —instante sin ambigüedad, idempotencia por clave, auditoría de dos formas, proyección sin copia, las tres unicidades del esquema y los dos niveles de permiso como concepto—, con sus pruebas de UC-001, UC-003 y UC-009 y el caso de la hora repetida de octubre con el CSV comprobado. La corrección tiene por delante cuatro Major estructurales y uno de prueba; no un replanteamiento.
