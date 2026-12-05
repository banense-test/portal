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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

- **Revisión:** hito de Arquitectura del Ciclo de Vida (LCA), Elaboración iteración 2
- **Veredicto de esta lente:** **No-Go** — el criterio que define la fase no se cumple
- **Sanción del stakeholder:** **REFUSED** — la fase no avanza a Construction
- **Criterios de LCA:** 2 no cumplidos, 1 pendiente de la cola humana, 3 sostenidos
- **Defectos abiertos en el hito:** 0 Critical · 9 Major · 6 Minor, contados por fila del ledger y desglosados en §«Disposition»

### Review Coordinator lens
<!-- review: Elaboration I2 -->

#### Revision de hito LCA — Elaboracion iteracion 2

**Phase:** Elaboration
**Status:** Revision de hito consolidada — hito LCA no alcanzado
**Milestone Target:** LCA — sancion del stakeholder no concedida

### Code Reviewer lens
<!-- review: Elaboration I3 -->

- **Phase:** Elaboración
- **Status:** Revisión de código de PR #1 en Elaboration iteración 3 — cuatro claves de esta lente cerradas por corrección verificada, dos Major abiertos (uno de ellos nuevo) y un Minor. PR #1 con `REQUEST_CHANGES`
- **Milestone Target:** LCA — no alcanzado; esta revisión no declara cerrado ningún hito ni ninguna iteración
- **Ledger de esta lente tras esta pasada:** nueve claves emitidas en la fase; siete cerradas, dos abiertas —`Implementation Model#F10` (persistente) e `Implementation Model#F14` (nueva)
- **Evidencia de ejecución:** build del proyecto verde sobre la cabeza de `feature/E1-R005` —run 47499987040, commit `a872fbc`, pipeline `.github/workflows/ci.yml`—; árbol del repositorio a esa rama, 122 entradas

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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

Esta lente revisa el hito de LCA en su punto de decisión: si los criterios de salida de la fase se cumplen, si el plan que los persigue es viable y aceptado, y si la aceptación de riesgos y el gasto los juzga quien puede juzgarlos. No revisa contenido técnico —eso lo hacen las lentes técnica y de código— ni el modelo de negocio.

#### Criterios evaluados, y contra qué evidencia

| Criterio | Qué se comprueba | Evidencia leída |
|---|---|---|
| C-LCA | Los seis criterios de salida que el Iteration Plan declara como la única lista, uno a uno | Iteration Plan §«Los seis criterios de salida de LCA»; Software Architecture Document; Test Evaluation Summary |
| C-PLAN | El plan es viable en sus tres dimensiones —secuencia, recursos y unidades de medida— y el stakeholder lo acepta | Iteration Plan completo; respuesta del stakeholder a la aceptación |
| C-RISK | La magnitud de cada riesgo es la banda de su exposición y su tratamiento se registra sobre el hecho, no sobre la previsión | Risk List completo, con la escala reproducida y las doce fichas |
| C-GASTO | Toda cifra de gasto procede de un registro medido, con los dos relojes separados y sin suma de registros del mismo hecho | Iteration Plan §«Gasto y relojes»; tabla de actuales medidos del ciclo; respuesta del stakeholder al desvío |
| C-LEDGER | Cada defecto del hito tiene dueño, ítem de trabajo y condición de cierre verificable, y el recuento del plan coincide con el registro que lo posee | Iteration Plan §«El ledger que esta iteración cierra»; Change Request §«Decisions and Status»; Review Record de las otras lentes |
| C-SANCION | El stakeholder es preguntado con los defectos dentro de la pregunta, y su respuesta queda registrada en sus palabras | Respuesta del stakeholder a esta revisión |

#### Alcance negativo, declarado

No se revisa el contenido de decisión del Software Architecture Document ni del Design Model: sus ocho ADR, el contrato de cada interfaz y la forma de las clases son materia de las lentes técnica y de código, que los han revisado con el grafo y el árbol delante. No se revisa el modelo de casos de uso como modelo de negocio: la lente de negocio lo cubrió y su único defecto es de la columna de volatilidad. No se reabre la pregunta fuera de ciclo sobre el día sin salida. Y no se emite ningún juicio sobre la cobertura de prueba más allá de leer lo que el Test Evaluation Summary declara, porque la disciplina de prueba informa de su propio resultado.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

#### Revision de hito LCA — Elaboracion iteracion 2

**Cobertura del evento: catorce artefactos de catorce.** Los trece artefactos persistidos mas el Implementation Model, que vive en el SCM y cuyo ledger de hallazgos se leyo entero. Ninguno quedo sin leer, de modo que el veredicto no se apoya en un subconjunto.

**Lentes que evaluaron, y la que no lo hizo.** Technical/Reviewer, Business/BusinessReviewer y Management/ManagementReviewer ejecutaron y sus bloques constan en este documento; la lente de codigo ejecuto sobre PR #1 con su propia clave. Ninguna disposicion de este bloque se apoya en una lente que no ejecuto. No hay lente inactiva en esta revision.

**Los dieciseis hallazgos abiertos del hito, contados por fila del ledger y por lente.** El recuento se hace contra `read_artifact_findings` artefacto por artefacto, no de memoria.

| Lente | Major abiertos | Minor abiertos | Total |
|---|---|---|---|
| Reviewer | `Use-Case Model#F3`, `Design Model#F2`, `Design Model#F3`, `Implementation Model#F1` | `Software Architecture Document#F7`, `Iteration Plan#F3`, `Vision#F1`, `Test Evaluation Summary#F2` | 8 |
| Business Reviewer | — | `Use-Case Model#F1` | 1 |
| Management Reviewer | `Iteration Plan#F5` | `Risk List#F4` | 2 |
| Code Reviewer | `Implementation Model#F5`, `#F10`, `#F11`, `#F12` | `Implementation Model#F13` | 5 |
| **Total** | **9** | **7** | **16** |

**Cero hallazgos Critical.** Ninguna decision de alcance, de contradiccion declarada ni de aceptacion de riesgo queda reservada al stakeholder por via de escalamiento Critical. Lo que el stakeholder decide en este hito es la sancion de avance, y la nego.

**Los siete cerrados por esta iteracion, verificados contra el contenido y no contra la prosa.** `Use-Case Model#F2`, `Design Model#F1`, `Software Architecture Document#F6`, `Risk List#F1`, `Risk List#F3`, `Test Case#F1`, `Implementation Model#F6` a `#F9`. Cada cierre se comprobo en el grafo o en el artefacto por la lente que lo habia emitido.

```plantuml
@startuml
title Cadencia de revisiones de Elaboracion y el punto en que el hito LCA se detiene

skinparam shadowing false
skinparam activityBackgroundColor #F5F5F5
skinparam activityBorderColor #666666
skinparam noteBackgroundColor #FFFBE6

|#EEEEEE|Elaboracion It-1|
start
:Revision de plan de iteracion al abrir la fase;
:Revision de hito LCA - primera solicitud de sancion;
:Veredicto de la fase - criterio de Elaboration incumplido;
|#F5F5F5|Elaboracion It-2 - iteracion en curso|
:Revision de plan de iteracion - Stakeholder confirmation CONFIRMED;
:Revision de hito LCA - esta revision, consolidada aqui;
note right
  Cada evento se dispara por el cierre de la actividad
  que lo precede y no por una fecha: si la iteracion se
  desplaza, la revision se desplaza con ella.
end note
:Veredicto consolidado - hito no alcanzado;
:Stakeholder sanction REFUSED;
|#EEEEEE|Siguiente iteracion de la fase - no planificada en el roadmap|
:Correccion del ledger y ejecucion de la prueba de arquitectura;
:Revision de criterios de salida antes de cerrar la iteracion;
:Revision de hito LCA - solicitud siguiente de sancion;
stop
@enduml
```

**Los criterios contra los que se evaluo, y su estado uno a uno.**

| Criterio | Estado | Dato del que sale |
|---|---|---|
| Cero hallazgos Critical abiertos | **Cumple** | Cero en las dieciseis filas abiertas |
| Todos los artefactos leidos | **Cumple** | Catorce de catorce, cobertura 100 % |
| Cero hallazgos Major abiertos | **No cumple** | Nueve abiertos, cada uno con su clave y su dueno |
| Objetivos planificados de la iteracion alcanzados | **No cumple** | Tres de los seis criterios de LCA se sostienen —LCA-4, LCA-5 y LCA-6—; LCA-1 y LCA-2 no, y LCA-3 queda pendiente de la cola humana de CON-015 |
| Stakeholder confirmation | **Cumple** | CONFIRMED — el plan de Elaboracion It-2 queda aceptado |
| Stakeholder sanction | **No cumple** | REFUSED — la fase no avanza a Construction |
| Codigo de la iteracion integrado en su rama con CI verde | **No cumple** | PR #1 en CHANGES_REQUESTED, `iteration/E1` sin ninguna fusion y sin ninguna ejecucion de CI |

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

### Management Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

**Dos defectos de gestión en esta iteración — uno Major y uno Minor — y el motivo por el que el hito no se alcanza no está entre ellos.** Los dos son de lectura de documentos y su dueño es el Project Manager. Lo que decide el veredicto es el criterio de la fase, que no depende de ningún hallazgo: se evalúa contra el hecho de si la arquitectura se ejecutó, y no se ejecutó.

[PLAN] management artifacts with NEW defects at LCA: Iteration Plan: [F5 — dos CR sin ítem y el recuento E1], Risk List: [F4 — R009 sin el segundo disparo]. TOTAL defects: 2.

#### Cumplimiento de los seis criterios de salida de LCA

```plantuml
@startuml
title Cumplimiento de los seis criterios de salida de LCA - Elaboracion iteracion 2

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "NO CUMPLIDO - retiene la puerta" {
  class "LCA-1 La arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009" as L1 {
    estado : NO CUMPLIDO
    hecho : cero escenarios de producto ejercidos
    arnes : una pieza de cuatro en pie
    claves : Use-Case Model#F3
    claves2 : Design Model#F2 y #F3
    claves3 : Implementation Model#F1
  }
  class "LCA-2 Riesgos ejercidos y ninguno declarado retirado" as L2 {
    estado : NO CUMPLIDO
    hecho : R001, R004 y R005 sin confrontar
    observado : R009 con segundo disparo
    claves : Risk List#F4
  }
}

package "SOSTENIDO, con defecto abierto que no lo invalida" {
  class "LCA-4 Casos de uso especificados y las dos auditorias fijadas" as L4 {
    estado : SOSTENIDO EN SU CONTENIDO
    abierto : el contrato del dia y la columna afectada
    claves : Design Model#F2 y #F3
  }
  class "LCA-5 El plan de Construction es creible" as L5 {
    estado : SOSTENIDO
    evidencia : dos iteraciones con casos de uso y criterio de cierre
    abierto : dos CR de prioridad alta sin item
    claves : Iteration Plan#F5
  }
}

package "PENDIENTE DE UNA DECISION QUE NO ES DEL EQUIPO" {
  class "LCA-3 Resultado de CON-015 incorporado" as L3 {
    estado : PENDIENTE
    causa : cola humana de Infraestructura con RRHH
    acotacion : techo de 14 dias en R003
  }
}

package "ACEPTADO POR EL STAKEHOLDER EN ESTA REVISION" {
  class "LCA-6 Gasto real frente al planificado" as L6 {
    estado : ACEPTADO
    hecho : 96 735 222 tokens, 2,9 veces el pronostico
    respuesta : aceptable con el pronostico anclado en el actual
  }
}

class "Arnes de prueba - cuatro piezas" as H {
  trabajo_pruebas : EN PIE
  proyecto_de_prueba : NO referencia el producto
  emisor_oidc : NO EXISTE
  directorio_con_huecos : NO EXISTE
}

L1 --> H
L2 --> H : sin arnes no hay escenario

note bottom of H
  Tres de las cuatro piezas faltan y la que existe
  no alcanza el producto: por eso LCA-1 y LCA-2
  fallan juntos y no por separado.
end note

note bottom of L6
  El desvio consta y su causa esta declarada. La
  aceptacion es del stakeholder en esta revision,
  y no autoriza recortar ni aplazar alcance.
end note
@enduml
```

| Criterio de LCA | Veredicto | Qué lo sostiene o lo impide |
|---|---|---|
| LCA-1 La arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009 | **No cumplido** | El Test Evaluation Summary declara cero escenarios de producto ejercidos: el proyecto que la CI ejecuta no referencia ningún módulo del producto (`tests/Portal.Harness`), `tests/Portal.Tests` no está en el árbol, y el emisor OIDC de prueba y el directorio de prueba no existen. De las cuatro piezas del arnés, una está en pie y tres no |
| LCA-2 R001, R004 y R005 ejercidos con la causa aceptada, R003 acotado | **No cumplido** | Ninguno de los cuatro Significant aceptados se ha confrontado contra un escenario, porque el arnés que debía ejercerlos no alcanza el producto. R006 y R007 siguen retirados con la sección que eliminó su causa, y eso se sostiene |
| LCA-3 Resultado de la validación humana de CON-015 incorporado | **Pendiente** | La validación la hacen Infraestructura con RRHH y no es trabajo del equipo (CON-015). Su cola se acota en R003 con techo de 14 días y sin estimación; no se ha consumido el techo. No es un defecto del equipo y no retiene la puerta por sí mismo |
| LCA-4 Los diez casos de uso especificados y las dos formas de auditoría fijadas | **Sostenido en su contenido** | Diez casos especificados contra doce FR declarados sin una línea de alcance añadida; las dos formas de auditoría en `CLS-027`, `CLS-028` y `CLS-029` sin campos opcionales; el instante en dos puntos de conversión. Los dos defectos Major del Design Model son del contrato hacia la capa visual y de una columna, no de estas dos decisiones |
| LCA-5 El plan de Construction es creíble | **Sostenido** | Dos iteraciones con nombre, casos de uso asignados y criterio de cierre, ninguna dependiente de trabajo de otra fase ni de un recurso humano del equipo. Su defecto es que dos CR de prioridad alta no tienen ítem —`Iteration Plan#F5`— y eso no invalida el reparto de Construction |
| LCA-6 El gasto real frente al planificado es aceptable | **Aceptado por el stakeholder** | It-1 consumió 96 735 222 tokens frente a los 33 M que su plan pronosticó, con la causa declarada: la superficie de artefacto viva pasó de 455 723 a 1 016 729 caracteres y cada hallazgo obliga a releer un artefacto entero. El stakeholder juzgó el desvío aceptable en esta revisión, con el pronóstico de It-2 anclado en ese actual |

#### Los dos defectos de esta lente

**`Iteration Plan#F5` — Major, criterio `consumed-defect`.** El plan fino declara «diecinueve claves y cinco Change Request» y su criterio E1 cierra el universo sobre esas cinco, mientras la tabla «Decisions and Status» del Change Request devuelve siete abiertas y aprobadas con ejecutor nombrado. Las dos que faltan son #10 —solo el claim del grupo exacto eleva el nivel— y #11 —corregir un fichaje resuelve al empleado contra el directorio antes de abrir la transacción—, las dos `priority:high`, que retiene la entrega, y las dos sin fila en la columna «Atiende» de las quince. La consecuencia se puede leer en dos puntos: la sanción podría pedirse con E1 cumplido y dos CR de prioridad alta sin corregir, y el escenario de UC-009 que el ítem 9 ejecuta recorre precisamente la corrección de un fichaje cuya comprobación de existencia del empleado es el objeto de #11, de modo que la prueba acreditaría un camino con un defecto aprobado y sin asignar. Es la misma clase que este plan ya registró como R011 —una clave del ledger sin ítem que la cierre— reaparecida sobre las CR en vez de sobre las claves, y va contra la contingencia que el propio registro fija para R011: una clave nueva entra como ítem antes de la solicitud de sanción, y no después. **Remediación:** #10 se ejecuta en el ítem 3, que ya lleva el nivel de permiso desde el token, con la condición de que solo el grupo exacto eleve el nivel y de que el fixture de capitalización variante se construya; #11 en el ítem 4, que es donde vive el servicio de dominio, con la condición de que un identificador que no resuelve contra el directorio no escriba ni la marca ni el registro de corrección, y esa condición precede al ítem 9. Sustituir en E1 la cifra por la propiedad —ninguna clave ni ninguna CR que la tabla del Change Request enumere como abierta queda sin cerrar, y cada una tiene fila en «Atiende»— y barrer las dos menciones de «cinco Change Request».

**`Risk List#F4` — Minor, criterio `contained-defect`.** La ficha de R009 registra el disparo de It-1 y describe la evitación de It-2 en futuro, sin anotar que la misma señal se ha vuelto a cumplir en la iteración que corre. La señal que el propio registro define —la CI compila un árbol sin proyecto de prueba, o el emisor OIDC de prueba o el directorio de prueba no responden— se cumple otra vez según el Test Evaluation Summary, que devuelve las tres piezas ausentes y la prueba bloqueada. La ficha cierra su epígrafe de It-2 afirmando que su condición de salida es que la prueba se ejecute, sin el segundo hecho observado. La banda, la estrategia, el propietario y la exposición 9 no cambian y ningún rol construye sobre el tiempo verbal, así que no retiene la puerta; pero la ficha de un riesgo es el único sitio donde el stakeholder lee su exposición y su tratamiento. **Remediación:** anotar el segundo disparo con la cita del hecho observado, en el mismo tiempo verbal que el primero, sustituir la evitación en futuro por su estado —se nombró como ítem 2 del plan fino y no produjo las tres piezas—, añadir la regla de que una ficha con disparo observado se reescribe cada vez que la señal vuelve a cumplirse, y barrer R008, R010, R011 y R012 para comprobar que ninguna describe como pendiente una evitación cuya señal ya conste observada.

#### Matriz de cumplimiento

```plantuml
@startuml
title Matriz de cumplimiento de la lente de gestion - seis criterios por artefacto
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

class "C-LCA criterios de salida evaluados uno a uno" as C1
class "C-PLAN plan viable y aceptado" as C2
class "C-RISK magnitud como banda y tratamiento sobre el hecho" as C3
class "C-GASTO cifra de un registro medido, relojes aparte" as C4
class "C-LEDGER recuento del plan coincide con su registro" as C5
class "C-SANCION stakeholder preguntado con los defectos dentro" as C6

class "Iteration Plan" as A1
class "Risk List" as A2
class "Change Request" as A3
class "Test Evaluation Summary" as A4
class "Iteration Assessment" as A5

C1 --> A1 : PASS
C1 --> A4 : PASS
C2 --> A1 : PASS
C3 --> A2 : FAIL
C4 --> A1 : PASS
C5 --> A1 : FAIL
C5 --> A3 : PASS
C6 --> A1 : PASS
C6 --> A5 : PASS

note right of C5
  Unico FAIL cruzado: el plan cuenta cinco CR
  donde el registro tiene siete, y las dos que
  faltan son priority:high.
end note

note bottom of C3
  La escala, el recuento por banda y las doce
  magnitudes se sostienen. Lo que falla es el
  tiempo verbal de una ficha, no su banda.
end note

note bottom of C4
  El ancla es un unico registro de fase y los dos
  relojes van separados. La suma de dos registros
  de Inception quedo retirada y explicada.
end note
@enduml
```

### Review Coordinator lens
<!-- review: Elaboration I2 -->

#### Revision de hito LCA — Elaboracion iteracion 2

**Ledger consolidado: dieciseis hallazgos abiertos, nueve Major y siete Minor, ninguno Critical.** Cada fila se copia del registro del artefacto con la clave que su lente le dio; ninguno se renumera y none se registra dos veces.

```plantuml
@startuml
title Ledger consolidado del hito LCA - dieciseis hallazgos abiertos por artefacto y lente, ninguno Critical

skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Major abiertos - 9, retienen la puerta" {
  class "Use-Case Model - F3\nReviewer\ndoce aristas Realizes en sospecha" as M1
  class "Design Model - F2\nReviewer\nINT-002 sin el contrato de ADR-008" as M2
  class "Design Model - F3\nReviewer\nCLS-028 Guid frente a varchar 128" as M3
  class "Iteration Plan - F5\nManagement Reviewer\ndos CR de prioridad alta sin item" as M4
  class "Implementation Model - F1\nReviewer\nincremento sin integrar ni probar" as M5
  class "Implementation Model - F5\nCode Reviewer\nadaptador LDAP sin prueba" as M6
  class "Implementation Model - F10\nCode Reviewer\nUC-010 frente al criterio E13" as M7
  class "Implementation Model - F11\nCode Reviewer\nregla 1 del SAD incumplible" as M8
  class "Implementation Model - F12\nCode Reviewer\naudiencia del token sin validar" as M9
}

package "Minor abiertos - 7, no retienen" {
  class "Use-Case Model - F1\nBusiness Reviewer\nrazon de volatilidad" as m1
  class "Software Architecture Document - F7\nReviewer\ncuadro de riesgo duplicado" as m2
  class "Iteration Plan - F3\nReviewer\nE9 nombra tres de doce" as m3
  class "Risk List - F4\nManagement Reviewer\nR009 sin el segundo disparo" as m4
  class "Vision - F1\nReviewer\ncontrol de version atrasado" as m5
  class "Test Evaluation Summary - F2\nReviewer\nrelato de su propia edicion" as m6
  class "Implementation Model - F13\nCode Reviewer\nmapa de siete atributos" as m7
}

class "Critical abiertos - 0" as C {
  decision_reservada_al_stakeholder : ninguna
  consecuencia : no hay estado de escalamiento Critical
}

class "Condiciones del cierre" as G {
  critical_abiertos : cumple
  major_abiertos : NO cumple
  artefactos_leidos : cumple, catorce de catorce
  objetivos_de_la_iteracion : NO cumple
  confirmacion_stakeholder : CONFIRMED
  sancion_stakeholder : REFUSED
  codigo_integrado_con_CI_verde : NO cumple
}

M1 --> G
M2 --> G
M3 --> G
M4 --> G
M5 --> G
M6 --> G
M7 --> G
M8 --> G
M9 --> G
C --> G : descarta un unico estado del veredicto

note right of G
  Cuatro condiciones fallan, y la sancion del
  stakeholder ya consta negada. Cada una basta
  por si sola para descartar el estado de
  alcance completo.
end note

note bottom of C
  El recuento se hace por fila del ledger y lente,
  que es como el ledger numera, y no de memoria.
end note
@enduml
```

#### Hallazgos Major — retienen la puerta

| Clave | Lente | Criterio | Defecto | Dueño |
|---|---|---|---|---|
| `Use-Case Model#F3` | Reviewer | `trace-gap` | Doce aristas `Realizes` en sospecha tras ADR-008: las cuatro de `COMP-004`, la de `INT-001` y las tres de `INT-002`. La seccion de confirmacion del documento solo contrasta las aristas de subsistema | System Analyst |
| `Design Model#F2` | Reviewer | `consumed-defect` | El contrato de `INT-002` es el anterior a ADR-008: declara `DiaDeFichaje` de `Portal.Clockings` donde ADR-008 fija un tipo de `Portal.Contracts`, y `CLS-001` nombra el tipo de dominio desde el page model | Designer |
| `Design Model#F3` | Reviewer | `consumed-defect` | `CLS-028.ElementoAfectado : Guid` frente a `elemento_afectado : varchar(128) NOT NULL` en su propia vista de datos, sin conversion posible y con la cuarta ruta auditada nombrando un identificador de AD | Designer |
| `Iteration Plan#F5` | Management Reviewer | `consumed-defect` | El plan fino cuenta cinco Change Request y E1 cierra el universo sobre esa cifra, mientras el ledger tiene siete abiertas; #10 y #11 son `priority:high`, tienen dueno y no tienen fila que las atienda | Project Manager |
| `Implementation Model#F1` | Reviewer | `exit-criterion-unmet` | El incremento no esta integrado en ninguna rama que se construya ni se pruebe: PR #1 en CHANGES_REQUESTED, `iteration/E1` sin fusion y sin ejecucion de CI, y el verde que se informa es el de `main` sobre un arbol sin el incremento | Integrator |
| `Implementation Model#F5` | Code Reviewer | `untested-delivery` | El adaptador LDAP no tiene prueba propia y es donde vive R001: el filtro escapado, la lista de siete atributos del `SearchRequest` y el atributo ausente devuelto ausente no se ejercen | Implementer |
| `Implementation Model#F10` | Code Reviewer | `design-divergence` | UC-010 se entrega implementado y el criterio E13 del plan lo declara prohibido; el codigo es correcto y esta en alcance, y la frontera entre plan y entrega se contradice | Code Reviewer · Implementer |
| `Implementation Model#F11` | Code Reviewer | `design-divergence` | El page model de fichaje nombra dos tipos de `Portal.Clockings`, y la regla 1 del SAD lo prohibe mientras su fila «Donde vive cada cosa» le asigna el calculo: una regla que el codigo natural incumple siempre | Software Architect |
| `Implementation Model#F12` | Code Reviewer | `design-divergence` | `ValidateAudience = false` desactiva la comprobacion de audiencia del token mientras el comentario de clase afirma que se valida: un token emitido para otro cliente del realm eleva el nivel de RRHH | Implementer |

#### Hallazgos Minor — no retienen la puerta, se corrigen en el turno siguiente de su dueño

| Clave | Lente | Criterio | Defecto | Dueño |
|---|---|---|---|---|
| `Use-Case Model#F1` | Business Reviewer | `contained-defect` | UC-002 y UC-005 justifican su volatilidad con una ampliacion del catalogo que SS-F-09 niega | System Analyst |
| `Software Architecture Document#F7` | Reviewer | `contained-defect` | Dos versiones consecutivas del cuadro de riesgo: una describe ocho vigentes y otra diez, y la primera cita un total que el registro no tiene | Software Architect |
| `Iteration Plan#F3` | Reviewer | `contained-defect` | E9 y el item 7 acotan la correccion de traza a tres elementos donde el hecho alcanza doce, de modo que el criterio puede declararse cumplido con doce aristas en sospecha | Project Manager |
| `Risk List#F4` | Management Reviewer | `contained-defect` | La ficha de R009 registra el disparo de It-1 y describe la evitacion de It-2 en futuro, sin anotar que la misma senal se ha vuelto a cumplir | Project Manager |
| `Vision#F1` | Reviewer | `contained-defect` | El Document Control describe Elaboracion iteracion 1 y cita el hito LCO | System Analyst |
| `Test Evaluation Summary#F2` | Reviewer | `contained-defect` | Persiste el relato de su propia edicion: «Las otras catorce filas se sostienen sin cambio» compara con la version anterior del documento en vez de afirmar el contraste contra el baseline de hoy | Test Manager |
| `Implementation Model#F13` | Code Reviewer | `contained-defect` | La tabla de la guia de contribucion enumera cinco atributos de AD donde el codigo exige siete, y quien la siga deja el portal sin arrancar | Implementer |

#### Conflictos entre lentes: cinco, los cinco arbitrados, ninguno vivo

| Conflicto | Lentes | Arbitraje |
|---|---|---|
| `Implementation Model#F1` consta con dos criterios distintos | Reviewer y Code Reviewer | No hay conflicto de juicio. El del Reviewer es el estado de la integracion —sin fusion y sin CI— y las cinco claves del Code Reviewer son divergencias del arbol contra el SAD y contra el diseno. Son defectos independientes y ninguna compensa a la otra: alinear el grafo no integra el arbol, e integrar el arbol no cierra `F12` |
| Que va primero: `Implementation Model#F12` o la ejecucion de las CR de codigo | Reviewer, Management Reviewer y Code Reviewer | Las tres lentes coinciden y la razon es la misma desde tres angulos: mientras la audiencia del token no se valide, ninguna observacion sobre las cinco rutas auditadas de NFR-003 significa nada, porque el nivel RRHH se alcanza con un token de otro cliente. Se arbitra `F12` primero, sin cambios |
| Que va primero: el contrato del Design Model o la ejecucion de las CR | Reviewer y Management Reviewer | Ambas coinciden en el contrato primero, y la razon es que el contrato que se compila es el del Design Model: ejecutar las CR contra la firma de hoy obliga a rehacer `Portal.Audit` y el page model. Se arbitra en ese orden |
| `Use-Case Model#F3` frente a `Design Model#F2`: cual es la causa | Reviewer, ambas claves de la misma lente | No hay conflicto entre lentes; son dos caras del mismo defecto y se ordenan por dependencia: sin el contrato bajado al Design Model no hay nada que contrastar, de modo que `Design Model#F2` precede a `Use-Case Model#F3` y ninguna se cierra por la otra |
| Quien posee el defecto de la regla 1 incumplible | Code Reviewer y Reviewer | Ambas coinciden y la particion se respeta: el Code Reviewer lo registra como `Implementation Model#F11` y el Reviewer lo trata como evidencia de `Implementation Model#F1`. Un solo defecto, una sola clave, y su dueno es el Software Architect porque la contradiccion esta en el SAD y no en el codigo |

#### Duplicados descartados antes de consolidar

| Caso | Razon por la que no se cuenta dos veces |
|---|---|
| `Implementation Model#F9` | Rechazada por su lente con la razon escrita: su consecuencia escalo de contenida a consumida y el mismo defecto vive ahora en `F10`. Contarla seria contar el mismo defecto dos veces |
| `Test Evaluation Summary#F1` | Cerrada; su sucesora `F2` recoge lo que queda del defecto con clave propia |
| `Implementation Model#F6` a `#F9` | Cerradas y verificadas contra el arbol, no contra el texto del cierre |
| Los cinco candidatos que la lente de negocio examino y no son defecto | Constan en su bloque con la razon escrita; no son hallazgos y no entran al ledger |
| `Use-Case Model#F1` de la lente de negocio frente a `#F3` de la tecnica | Objetos distintos —una columna de volatilidad frente a doce aristas de traza— sobre el mismo artefacto, con dueno distinto por clave |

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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Reconciliación de los hallazgos previos de esta lente

`[PLAN] artifacts × prior MR findings with resolution==null: Risk List: [3], Iteration Plan: [4, 5]. TOTAL: 3.`
`[EXIT] S_RECONCILE complete: closed=3, deferred=0, rejected=0, left-open=0. Total: 3 of 3.`

Las tres claves que esta lente dejó abiertas al cerrar Elaboration iteración 1 quedan cerradas, cada una contra el contenido persistido y no contra la prosa que lo anuncia. Los índices son los del ledger: en el Iteration Plan, el 4 corresponde a `#F3` y el 5 a `#F4`.

| Clave | Sev. | Decisión | Qué se verificó contra el contenido de hoy |
|---|---|---|---|
| `Risk List#F3` | Minor | **Resolved** | La ficha de R009 se titula «DISPARO OBSERVADO», enuncia que la señal se cumplió en It-1 con la cita del hecho —rama de integración sin ejecución de CI, ningún proyecto bajo `tests/`, ni emisor OIDC ni directorio de prueba en el árbol—, anota que la evitación no se produjo y que la contingencia se aplicó declarando la prueba bloqueada, y razona por qué la banda no se mueve sin heredarla. El barrido que la recomendación pedía está hecho sobre R008, R010 y R012: las tres describen su evitación como trabajo de la iteración que corre y ninguna tiene señal de disparo cumplida |
| `Iteration Plan#F3` | Major | **Resolved** | Existe una sola lista de criterios de LCA —«la única del proyecto»—, con LCA-5 credibilidad del plan de Construction y LCA-6 gasto real frente al planificado, cada uno con dueño, ítem y evidencia poblados; el SAD «verifica contra esta tabla y no declara criterios propios», y E15 exige que los seis se evalúen uno a uno y que LCA-5 y LCA-6 pasen por la puerta del ítem 12 en vez de quedar afirmados |
| `Iteration Plan#F4` | Minor | **Resolved** | La subsección «Gasto y relojes» enuncia la propiedad —«una suma de dos registros de la misma fase no es un ancla, y este plan no la usa»—, nombra la cifra retirada y su causa, fija el ancla en un único registro de 13 728 122 tokens y 26 min, y declara que el otro registro se lee como toma anterior y no entra en aritmética alguna. El pronóstico de It-2 se ancla en el actual medido de It-1 y va marcado `[ASSUMPTION — requires validation]` |

La única clave nueva de esta lente sobre el Iteration Plan es `#F5` —las dos CR de prioridad alta sin ítem y el recuento de E1—, registrada en §«Findings» de esta misma revisión. No se confunde con los índices anteriores: el ledger numera por artefacto y por lente, y `#F5` es la clave de esta iteración.

#### Lo que el stakeholder respondió en esta revisión

Esta lente es la que pregunta al stakeholder si acepta el plan, si sanciona el avance y si el gasto le parece aceptable. Sus respuestas son el registro.

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| ¿Aceptas el Iteration Plan de esta iteración — su alcance (el ledger de It-1 como trabajo obligatorio, tres casos de uso ejecutados contra sustitutos y ninguno implementado) y el reparto de agentes que declara (22 roles en Elaboración, sin recurso humano del equipo más allá del gate CON-015 y de esta sanción)? | **Yes** | **Stakeholder confirmation: CONFIRMED** — el plan de Elaboración iteración 2 queda aceptado, con el alcance y los recursos que la pregunta enunció |
| Revisión del hito LCA, veredicto No-Go, el criterio que define la fase incumplido y los defectos abiertos enunciados dentro de la pregunta: ¿sancionas avanzar más allá del hito de Arquitectura del Ciclo de Vida? | **No** | **Stakeholder sanction: REFUSED** — la fase no avanza. La negativa se dio con el veredicto y la causa del veredicto dentro de la pregunta |
| El desvío de gasto de It-1 es 2,9 veces su pronóstico, con la causa declarada y con el pronóstico de It-2 anclado en ese actual: ¿lo consideras aceptable, sabiendo que CON-009 prohíbe al equipo fijar un tope y que si la fase no cierra el remedio es otra iteración y nunca un alcance recortado? | **Yes** | **Desvío de gasto ACEPTADO.** Cierra LCA-6: el stakeholder juzgó aceptable el desvío y el pronóstico anclado en el actual |
| Algo que el equipo deba saber — una decisión, una corrección, una prioridad. | «El gasto de tokens es ilimitado. Debemos corregir todos los findings y cerrar las issues abiertas previamente solucionadas.» | **Orden registrada**, en sus palabras: el gasto de tokens es ilimitado, hay que corregir todos los hallazgos y cerrar las issues abiertas que ya estén solucionadas |

**Stakeholder confirmation: CONFIRMED** — el plan de Elaboración iteración 2 queda aceptado por el stakeholder en esta revisión.

**Stakeholder sanction: REFUSED** — la sanción de avance más allá del hito de Arquitectura del Ciclo de Vida no se concede. El hito no se alcanza y la fase no avanza a Construction.

**La orden, y qué abarca.** «Corregir todos los findings y cerrar las issues abiertas previamente solucionadas» abarca los quince hallazgos abiertos del hito —nueve Major y seis Minor entre las cuatro lentes— y las siete Change Request abiertas del ledger, cada una con el rol dueño que su fila nombra. El gasto de tokens ilimitado coincide con lo que CON-009 ya declara y no cambia ninguna cifra de este informe: ningún pronóstico se convierte en tope. La orden se registra en sus palabras y sin ampliarla; no se le atribuye condición, límite ni prohibición que el stakeholder no enunciara, y no autoriza a tocar una línea de alcance declarado.

#### El veredicto, y por qué no se compensa con el alcance intacto

**Veredicto de esta lente: No-Go.** El criterio que define Elaboration —la arquitectura ejecutándose contra los sustitutos y sosteniendo los tres casos de uso arquitectónicamente significativos— no se cumple, y el hecho que lo decide no es un defecto documental que pudiera corregirse con una relectura: **cero escenarios de producto ejercidos.** Una arquitectura que se describe y no se ejecuta es una propuesta, y la diferencia entre las dos es el propósito entero de la fase.

```plantuml
@startuml
title Cuadro de salud del proyecto en el hito LCA - cuatro ejes y el defecto abierto de cada uno

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "ALCANCE - verde" {
  class "Scope" as S {
    estado : VERDE
    lineas_de_alcance_movidas : cero en cinco iteraciones
    requisitos_sin_realizar : ninguno, doce de doce con arista
    derivados_confirmados : FR-011 y FR-012
    alcance_anadido_por_el_equipo : ninguno
  }
}

package "CALENDARIO - rojo" {
  class "Schedule" as S2 {
    estado : ROJO
    fase : Elaboration necesita una iteracion que no tenia planificada
    roadmap : nueve iteraciones, It-2 era la ultima de la fase
    criterio_de_la_fase : la arquitectura ejecutandose, no alcanzado
    consecuencia : el LCA no se sanciona
  }
}

package "COSTE - ambar, ya juzgado" {
  class "Cost" as C {
    estado : AMBAR
    hecho : 96 735 222 tokens en It-1, 2,9 veces su pronostico
    causa : la superficie de artefacto viva se duplico y cada hallazgo la relee
    decision : el stakeholder acepta el desvio y el pronostico
    limite : CON-009 prohibe al equipo fijar un tope
  }
}

package "CALIDAD - rojo" {
  class "Quality" as Q {
    estado : ROJO
    escenarios_de_producto : cero
    criterios_de_aceptacion_verificados : cero de cinco
    major_abiertos : nueve
    minor_abiertos : seis
    tasa_de_exito : no se reporta, no hubo ejecucion
  }
}

package "Los nueve Major abiertos, por artefacto" {
  class "Use-Case Model" as A1 {
    clave : F3
    defecto : doce aristas Realizes en sospecha
  }
  class "Design Model" as A2 {
    clave : F2 y F3
    defecto : el contrato del dia y la columna afectada
  }
  class "Implementation Model" as A3 {
    clave : F1 y F5 y F10 y F11 y F12
    defecto : el incremento sin integrar ni probar
  }
  class "Iteration Plan" as A4 {
    clave : F5
    defecto : dos CR de prioridad alta sin item
  }
}

S --> Q : ninguno de los dos ejes rojos se compensa con el verde
S2 --> Q
C --> Q : el coste no se uso para recortar
A1 --> Q
A2 --> Q
A3 --> Q
A4 --> Q

note bottom of S
  El unico eje en verde, y no es menor: el equipo no ha
  comprado progreso con alcance no declarado y no ha
  recortado una linea para caber en una estimacion.
end note

note bottom of S2
  El calendario es rojo por la misma causa que la calidad:
  la cadena que convierte arquitectura escrita en
  arquitectura probada no se ha recorrido.
end note
@enduml
```

**Tres ejes y no uno.** El alcance está en verde y no es un consuelo menor: cero líneas movidas en cinco iteraciones, doce requisitos declarados con elemento que los realiza, FR-011 y FR-012 confirmados y ningún alcance añadido por el equipo. El calendario y la calidad están en rojo por la misma causa, y el coste está en ámbar con el juicio del stakeholder ya emitido. Un proyecto que puntúa verde en el eje que nadie discute y rojo en los dos que definen la fase no es un proyecto verde: la fase necesita una iteración que no tenía planificada, y eso es exactamente lo que el Impacto 4 de la escala de riesgo describe.

**Lo que esta lente no hace con el veredicto.** No lo suaviza a «Go condicional» por presión de calendario: el roadmap declara nueve iteraciones y Elaboration It-2 era la última de la fase, de modo que la tentación de sancionar para no mover el roadmap es máxima, y es precisamente la que la puerta existe para resistir. No convierte la orden del stakeholder en una condición nueva. Y no declara el hito: el veredicto consolidado es del ReviewCoordinator y esta lente registra el suyo con su razón.

#### Acciones que quedan abiertas, con dueño y condición de cierre verificable

El orden no es una preferencia: es el que hace que cada paso signifique algo. Ninguna acción toca alcance declarado y ninguna convierte el gasto en un tope.

| Orden | Clave | Sev. | Dueño | Qué cierra el defecto — verificación, no promesa |
|---|---|---|---|---|
| 1 | `Design Model#F2` y `#F3` | Major | Designer | `DiaPresentable` declarado en `Portal.Contracts` sin nombrar tipos de dominio y las tres lecturas de `INT-002` y `CLS-001` sobre él; `ElementoAfectado : string` en el diagrama de `Portal.Audit` frente a su `varchar(128)`. Primero porque es el contrato que se compila: ejecutar las CR contra la firma de hoy obligaría a rehacerlas |
| 2 | CR #10, #11, #7, #6, #5 y los Major de código abiertos `#5`, `#10`, `#11`, `#12` | Major | Implementer | Cada una contra su PR fusionado. #10 y #11 entran aquí por la orden del stakeholder y por el `Iteration Plan#F5` de esta revisión: sin ítem no se cerraban |
| 3 | `Implementation Model#F11` — la regla 1 del SAD se contradice con su fila «Dónde vive cada cosa» | Major | Software Architect | Una regla cumplible; ADR-008 ya fija la forma de la solución. No es del Implementer: el defecto está en el SAD |
| 4 | CR #3 — el trabajo `Pruebas` falla sin proyecto de prueba | Major | Integrator | Un verde de CI que signifique algo |
| 5 | `Use-Case Model#F3` — doce aristas `Realizes` en sospecha | Major | System Analyst | `model_query_traces` sobre los elementos que declaran las aristas, sin marca |
| 6 | `Implementation Model#F1` — el incremento no está integrado ni probado | Major | Code Reviewer · Integrator | PR #1 a `APPROVED`, fusionado en `iteration/E1`, CI de esa rama registrada después de la fusión, etiqueta de línea base escrita |
| 7 | `Iteration Plan#F5` — dos CR de prioridad alta sin ítem y E1 contando cinco de siete | Major | Project Manager | #10 en el ítem 3 y #11 en el ítem 4 con sus condiciones, E1 reescrito sobre la tabla del Change Request y no sobre un recuento propio |
| 8 | LCA-1, LCA-2 y LCA-3 | Criterio de hito | Tester · Test Manager · Project Manager | La prueba de arquitectura ejecutada con UC-001, UC-003 y UC-009 recorriendo su camino completo y las cuatro propiedades de AC-005 medidas por separado; R001, R004 y R005 ejercidos; el resultado de CON-015 incorporado cuando llegue |
| 9 | `Software Architecture Document#F7`, `Iteration Plan#F3` de la lente técnica, `Vision#F1`, `Use-Case Model#F1` de la lente de negocio, `Risk List#F4`, `Test Evaluation Summary#F2` | Minor | Software Architect · Project Manager · System Analyst · Test Manager | Cada uno con la condición que su propio hallazgo escribe. No retienen la puerta; la orden del stakeholder los abarca y se corrigen en el turno siguiente de su dueño |

**Por qué las acciones 1 a 7 van antes de volver a solicitar la sanción.** La orden vigente del stakeholder es corregir todos los hallazgos y cerrar las issues ya solucionadas antes de pedir el paso a otra fase. Una solicitud de sanción presentada con nueve Major abiertos repetiría exactamente lo que esta revisión registra, y una prueba ejecutada sobre un árbol sin integrar volvería a declararse bloqueada.

**El criterio que decide la próxima revisión, y que hoy no se cumple.** No es un hallazgo documental ni un recuento: es que la prueba de arquitectura se ejecute y su resultado conste. Si vuelve a no ejecutarse, el remedio sigue siendo otra iteración y no un alcance recortado —ni un hito declarado con la prueba bloqueada, que es la sustitución que `SS-R-09` prohíbe y que el Test Evaluation Summary de esta iteración se negó a hacer.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

#### Revision de hito LCA — Elaboracion iteracion 2

**Las dieciseis acciones de cierre, en el orden en que pueden ejecutarse.** El orden no es una preferencia: es el que hace que cada paso signifique algo. Ninguna toca alcance declarado, ninguna recorta ni aplaza una exigencia del stakeholder y ninguna fija un tope de gasto (CON-009). La orden vigente del stakeholder —corregir todos los hallazgos y cerrar las issues abiertas ya solucionadas— abarca las dieciseis filas y las siete Change Request abiertas.

```plantuml
@startuml
title Ciclo de vida de un hallazgo en el ledger de este hito

skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam stateBorderColor #666666
skinparam noteBackgroundColor #FFFBE6

[*] --> Registrado : una lente emite el hallazgo con criterio, severidad y dueno
Registrado --> Abierto : sin objeto resolution en el ledger
Abierto --> EnCorreccion : su dueno corrige el artefacto o el arbol
EnCorreccion --> Verificado : el contenido persistido o el grafo lo sostiene
EnCorreccion --> Abierto : la correccion no toca el defecto
Verificado --> Cerrado : solo la lente que lo emitio lo cierra
Verificado --> ReRegistrado : el defecto persiste, con la misma clave

state "Rechazada con razon escrita" as Rechazada
Abierto --> Rechazada : la consecuencia escalo y el criterio cambia
Rechazada --> [*] : el defecto vive en la clave nueva

Abierto --> Escalado : severidad Critical
Escalado --> EnCorreccion : el stakeholder aporta la decision

Cerrado --> [*]
ReRegistrado --> Abierto

note right of Cerrado
  Un cierre exige llamada de resolucion de la lente
  emisora. Una frase del Review Record que diga
  resuelto no cierra nada.
end note

note bottom of Rechazada
  F9 del Implementation Model: un criterio que cambia
  de consecuencia no conserva su clave, de modo que
  el mismo defecto se re-registro como F10.
end note

note bottom of Escalado
  Cero hallazgos Critical en este hito, de modo que
  ninguna decision quedo reservada al stakeholder.
end note
@enduml
```

#### Bloque 1 — El contrato que se compila, antes de cualquier codigo

| # | Accion | Clave | Dueño | Que la cierra |
|---|---|---|---|---|
| 1 | Declarar `DiaPresentable` en `Portal.Contracts` sin nombrar ningun tipo de `Portal.Clockings`, cambiar las tres operaciones de lectura de `INT-002` y la propiedad y las filas de `CLS-001` a ese tipo | `Design Model#F2` | Designer | Ninguna firma de interfaz de `Portal.Contracts` nombra un tipo de dominio y ningun page model nombra un tipo fuera de `Portal.Contracts` |
| 2 | Declarar `ElementoAfectado : string` en el diagrama de `Portal.Audit`, retirar la frase que difiere la correccion y comprobar que `CLS-029` y su columna `uuid` siguen coherentes | `Design Model#F3` | Designer | Toda clase persistida declara, por columna, el mismo tipo que su tabla |
| 3 | Confirmar las doce aristas hoy en sospecha contra el contrato de hoy —una fila por arista de `INT-001` e `INT-002`—, repetir el contraste de las cuatro de `COMP-004` y comprobar la retirada del marcador en el grafo | `Use-Case Model#F3` | System Analyst | `model_query_traces` sobre los elementos que declaran las aristas devuelve todas sin marca de sospecha |
| 4 | Resolver la contradiccion interna del SAD que hace la regla 1 incumplible: la fila «Donde vive cada cosa» no puede asignar a la pagina el calculo que la regla 1 le prohibe | `Implementation Model#F11` | Software Architect | Una regla cumplible y verificable sobre el page model de fichaje; ADR-008 ya fija la forma de la solucion |

**Por que el bloque 1 va antes que el codigo.** El contrato que se compila es el del Design Model, no el del diagrama del SAD. Quien ejecute las CR contra la firma de hoy escribe el bloque de auditoria con un `Guid` que su tabla no admite y un page model que nombra un tipo de dominio, y las dos correcciones habrian que rehacerse: es el coste que este proyecto ya ha pagado dos veces por recomponer una capa despues de la de arriba.

#### Bloque 2 — El codigo y su prueba

| # | Accion | Clave | Dueño | Que la cierra |
|---|---|---|---|---|
| 5 | Validar la audiencia del token: `ValidateAudience = true` con `ValidAudience` del cliente, prueba del caso negativo con un token de otro cliente, y corregir el comentario que hoy afirma lo que el codigo desmiente. Se ejecuta bajo CR #4 | `Implementation Model#F12` | Implementer | Un token firmado por el mismo emisor con `aud` de otro cliente no produce nivel RRHH |
| 6 | Elegir una de las dos salidas de UC-010 y dejarla escrita —retirarlo de la entrega o corregir E13 y la tabla «Construction baselined»— de modo que plan y entrega digan lo mismo | `Implementation Model#F10` | Code Reviewer · Implementer | Un solo enunciado sobre si UC-010 existe en esta iteracion, verificado contra el arbol |
| 7 | Probar `ClienteLdapDeAtributos` contra un directorio sustituto: el escapado de `*`, `(` y `)` en el filtro, la lista exacta de siete atributos y el atributo ausente devuelto ausente | `Implementation Model#F5` | Implementer | Tres pruebas propias del adaptador, sin red real; es donde vive R001 |
| 8 | Ejecutar las seis CR del Implementer —#4 incluida la audiencia— y las restantes `priority:high`: #5, #6, #7, #10, #11, cada una con la condicion de cierre que su fila escribe | Siete CR del ledger | Implementer | El PR enlazado fusionado, nunca la lectura del codigo (SS-R-09) |
| 9 | Corregir #3: el trabajo `Pruebas` falla cuando no encuentra proyecto de prueba en lugar de informar de exito | CR #3 | Integrator | Un verde de CI que signifique algo |
| 10 | Asignar item a #10 y #11 en el plan fino, reescribir E1 sobre la tabla del Change Request y no sobre un recuento propio, y barrer las dos menciones de «cinco Change Request» | `Iteration Plan#F5` | Project Manager | Ninguna CR que la tabla enumere como abierta queda sin fila en «Atiende», y E1 se comprueba contra esa tabla |

#### Bloque 3 — La integracion y la prueba que definen la fase

| # | Accion | Clave | Dueño | Que la cierra |
|---|---|---|---|---|
| 11 | Llevar PR #1 a APPROVED despues de los pasos 5 a 8; fusionar en `iteration/E1` y comprobar la CI de esa rama despues de la fusion | `Implementation Model#F1` | Code Reviewer · Integrator | La rama de integracion registra una ejecucion de CI en verde, sobre un arbol que contiene el incremento |
| 12 | Ejecutar la prueba de arquitectura con el arnes en pie: UC-001, UC-003 y UC-009 recorriendo su camino completo contra los sustitutos, y las cuatro propiedades de AC-005 medidas por separado | LCA-1 y LCA-2 | Tester · Test Manager | Un resultado en lugar de un bloqueo; SS-R-09 prohibe sustituirlo por lectura del codigo |
| 13 | Ejercer R001, R004 y R005 con un escenario y declarar cual se retira y cual no, distinguiendo ejercido de retirado | LCA-2 | Test Manager · Test Designer | La tabla de riesgos del plan coincide con el Risk List |
| 14 | Abrir el pull request de cierre `iteration/E1 -> main` y escribir la etiqueta de linea base | CR #12 y E8 | Integrator · Configuration Manager | La linea base existe y su pedigree consta |
| 15 | Anotar el segundo disparo de R009 con la cita del hecho observado y barrer R008, R010, R011 y R012 | `Risk List#F4` | Project Manager | La ficha describe el hecho observado y no una evitacion en futuro |
| 16 | Corregir los cinco Minor de lectura de documento: el cuadro de riesgo duplicado del SAD, E9 sobre la propiedad y su alcance real, el Document Control de la Vision, la razon de volatilidad de UC-002 y UC-005, la frase de edicion del Test Evaluation Summary y el mapa de siete atributos de la guia de contribucion | `Software Architecture Document#F7`, `Iteration Plan#F3`, `Vision#F1`, `Use-Case Model#F1`, `Test Evaluation Summary#F2`, `Implementation Model#F13` | Software Architect · Project Manager · System Analyst · Test Manager · Implementer | Cada uno releyendo el contenido corregido en el artefacto, no el anuncio del cambio |

**Por que el bloque 3 va al final y no puede adelantarse.** Una prueba no se ejecuta sobre un arbol que no esta integrado, y el arbol no se integra mientras su revision este con cambios pedidos. La cadena que el hito mide —corregir, integrar, probar, etiquetar— se detuvo en el primer eslabon en It-1 y otra vez en It-2; el plan ya tiene la causa localizada: el arnes corre en paralelo a la puerta de codigo y no detras de ella.

#### Escalamiento

| Comprobacion | Resultado | Accion |
|---|---|---|
| Hallazgo fuera de plazo | Ninguno — la iteracion acaba de cerrar y el ledger no registra vencimientos | Sin escalamiento por plazo |
| Non-compliance de procedimiento | Ninguna — las tres lentes convocadas ejecutaron y los catorce artefactos estaban en su estado persistido | Sin escalamiento por procedimiento |
| Hallazgo Critical | Cero | Ningun estado de escalamiento al stakeholder por esta via |
| Patron sistemico | **Si.** Quinta aparicion de la clase «tabla derivada que deja de coincidir con su dueño cuando este cambia»: `Software Architecture Document#F7` la registra por tercera vez en el mismo cuadro, y `Iteration Plan#F5` reproduce sobre las CR la misma forma que R011 fijo sobre las claves | **Se eleva al Configuration and Change Management Board como riesgo de proceso**, con las claves nombradas. La causa es de practica y no de rol: cada tabla derivada se recompone de memoria al reescribir el documento vecino. El remedio propuesto es una comprobacion previa a persistir —toda tabla que enumere o cuente elementos de un registro ajeno se recompone contra ese registro— y no un cambio de alcance |
| Hallazgo de seguridad | `Implementation Model#F12` — audiencia del token sin validar, sobre el canal del que sale el nivel privilegiado | Escalado en el propio ledger con prioridad de ejecucion 5, primera del bloque de codigo. No asciende a Critical porque el producto no esta desplegado y ninguna sesion real existe; asciende a primera accion de codigo porque mientras este abierto ninguna observacion sobre las rutas auditadas es interpretable |

#### Efectividad del evento, y su lectura

| Indicador | Valor | Lectura |
|---|---|---|
| Cobertura de artefactos | 14 de 14 — 100 % | Es la condicion de entrada, no un logro: el hito no se decide sobre un subconjunto |
| Lentes convocadas y ejecutadas | 3 de 3, mas la lente de codigo sobre el PR | Ninguna disposicion se apoya en una lente que no ejecuto |
| Hallazgos abiertos por artefacto | Implementation Model 6, Design Model 2, Use-Case Model 2, Iteration Plan 2, Software Architecture Document 1, Risk List 1, Vision 1, Test Evaluation Summary 1 | La concentracion en el Implementation Model se sostiene: es el unico artefacto que produce codigo, y el codigo se revisa contra un diseno concreto. El Design Model con dos Major es nuevo y su causa es una sola: ADR-008 no bajo al contrato |
| Hallazgos cerrados en la iteracion | 7 | Cinco Major del Implementation Model, uno de traza y dos Minor. Cada cierre verificado en el arbol o en el grafo por la lente que lo emitio |
| Tendencia frente a Elaboracion It-1 | De 19 abiertos —9 Major y 10 Minor— a 16 —9 Major y 7 Minor— | Los Major no bajan y los Minor bajan en tres. No es deterioro del proceso de revision: es que el contrato del Design Model entro en crisis al cambiar ADR-008, y las dos claves Major que lo registran son nuevas. Lo que no bajo es lo que decide la fase: el estado de la integracion y de la prueba, que es el mismo que en It-1 |
| Densidad de defectos | No calculable — se exige por pagina o por KLOC y ninguna de las dos cifras se ha medido en este hito | No se inventa |
| Eficiencia de eliminacion de defectos | No calculable — exige defectos hallados en prueba frente a defectos hallados en revision, y la prueba no se ejecuto. Una tasa sobre cero ejecuciones es una ausencia, no un cero | No se inventa |
| Esfuerzo de rework | No calculable — exige horas medidas, unidad que este sistema no produce | No se inventa |
| Gasto de la iteracion | No se declara: la fase no ha cerrado y su gasto medido se registra en el Iteration Assessment cuando cierre. El desvio de It-1 —96 735 222 tokens frente a los 33 M que su plan pronostico— y el pronostico de It-2 anclado en ese actual fueron juzgados aceptables por el stakeholder en esta revision, con la cola humana reportada aparte y sin suma de relojes | No se convierte en tope: CON-009 lo prohibe al equipo |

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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

**Veredicto: No-Go.** El hito de Arquitectura del Ciclo de Vida no se alcanza. El criterio que define la fase —la arquitectura ejecutándose contra los sustitutos y sosteniendo los tres casos de uso arquitectónicamente significativos— no se cumple: cero escenarios de producto ejercidos, y tres de las cuatro piezas del arnés de prueba sin existir en el árbol integrado.

**Sanción del stakeholder: REFUSED.** La fase no avanza a Construction.

```plantuml
@startuml
title Estado de la puerta de LCA y la transicion unica que puede abrirla

hide empty description
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

[*] --> LedgerCerrado : Elaboration It-1 cierra con nueve Major y diez Minor
LedgerCerrado : la tarea del ledger es trabajo obligatorio de It-2
LedgerCerrado --> ContratoBajado : el Design Model recibe el contrato de ADR-008
ContratoBajado --> CodigoCorregido : las siete CR y los tres Major de codigo
CodigoCorregido --> ArnesEnPie : proyecto de prueba, emisor OIDC y directorio
ArnesEnPie --> IncrementoIntegrado : PR 1 aprobado y fusionado en iteration/E1
IncrementoIntegrado --> PruebaEjecutada : la prueba corre y su resultado consta
PruebaEjecutada --> LCASancionado : el stakeholder sanciona con el ledger cerrado
LCASancionado --> [*]

ArnesEnPie --> PruebaBloqueada : alguna pieza no se levanta
PruebaBloqueada : se declara bloqueada y se escala en el mismo turno
PruebaBloqueada --> OtraIteracion : nunca se sustituye por leer el codigo
IncrementoIntegrado --> PruebaBloqueada : el arbol no compila
PruebaEjecutada --> OtraIteracion : el resultado muestra defectos
OtraIteracion : la fase necesita una iteracion que no tenia planificada
OtraIteracion --> LedgerCerrado : el remedio es otra iteracion, nunca alcance recortado

note right of PruebaBloqueada
  Es el estado en el que esta iteracion se detuvo:
  cero escenarios de producto y tres de las cuatro
  piezas del arnes ausentes.
end note

note bottom of OtraIteracion
  CON-009 y la concesion de riesgos de STK-001
  prohiben pagar el retraso con alcance declarado.
  El gasto de tokens no es el limite: lo es la
  prueba ejecutada.
end note
@enduml
```

#### Los quince defectos abiertos, contados por fila del ledger

El recuento se hace por fila y por lente, que es como el ledger numera, y no de memoria. Nueve Major y seis Minor, ningún Critical.

| Lente | Major abiertos | Minor abiertos | Total |
|---|---|---|---|
| Reviewer | `Use-Case Model#F3`, `Design Model#F2`, `Design Model#F3`, `Implementation Model#F1` | `Software Architecture Document#F7`, `Iteration Plan#F3`, `Vision#F1` | 7 |
| Business Reviewer | — | `Use-Case Model#F1` | 1 |
| Management Reviewer | `Iteration Plan#F5` | `Risk List#F4` | 2 |
| Code Reviewer | `Implementation Model#F5`, `#F10`, `#F11`, `#F12` | `Implementation Model#F13` | 5 |
| **Total** | **9** | **6** | **15** |

**Por qué el recuento se publica con su desglose.** Porque el hito no se sanciona sobre una cifra agregada sino sobre lo que cada fila dice, y una cifra sin desglose no se puede auditar. El recuento que esta lente llevó dentro de la pregunta al stakeholder fue menor que el del ledger —enunciaba seis Major y cinco Minor—, y esta tabla es la cifra correcta: la sanción se negó de todos modos, de modo que la respuesta no depende de la diferencia, y la diferencia se declara aquí en lugar de corregirse en silencio.

#### El hito, en una fila

| Concepto | Determinación |
|---|---|
| Veredicto de esta lente | **No-Go** |
| Sanción del stakeholder | **REFUSED** — la fase no avanza |
| Criterios de LCA cumplidos | 3 sostenidos —LCA-4, LCA-5 y LCA-6— de 6 |
| Criterios de LCA incumplidos | 2 —LCA-1 y LCA-2—, más LCA-3 pendiente de la cola humana de CON-015 |
| Hallazgos de esta lente | `Iteration Plan#F5` Major y `Risk List#F4` Minor, los dos con dueño y condición de cierre |
| Hallazgos abiertos del hito | 9 Major y 6 Minor; ningún Critical |
| Hallazgos cerrados por esta lente | 3, todos de la iteración anterior, verificados contra el contenido persistido |
| Alcance declarado movido | Cero líneas en cinco iteraciones |
| Gasto | Desvío de It-1 y pronóstico de It-2 aceptados por el stakeholder en esta revisión |
| Qué abre la puerta | La prueba de arquitectura ejecutada y su resultado constando, con el ledger cerrado — no una corrección documental |
| Qué no la abre | Sancionar por presión de calendario, declarar el hito con la prueba bloqueada, o pagar el retraso con alcance declarado |

**Lo que el proyecto tiene a su favor, y esta lente lo registra porque un No-Go no es un informe de fracaso.** El alcance declarado no se ha movido una línea en cinco iteraciones. Los doce requisitos declarados tienen elemento que los realiza. Los diez casos de uso están especificados sin añadir alcance, y FR-011 y FR-012 están confirmados por el stakeholder. R006 y R007 se retiraron con la sección que eliminó su causa. El Design Model fija las dos formas de auditoría sin campos opcionales y el instante en dos puntos de conversión. El Test Evaluation Summary se negó a compensar la ausencia de ejecución con una cifra, que es el defecto que un informe de esta fase comete por defecto. Y el rework del código cerró siete de las doce claves de la lente de código en una sola pasada.

**Lo que impide sancionar.** Que ese trabajo, todo él real, no ha cruzado la frontera que define la fase: nada de lo construido se ha ejecutado contra el producto. Los tres ítems que fallaron en It-1 —el arnés, la prueba y la etiqueta— son una cadena, y esta iteración ha vuelto a detenerse en el primer eslabón. La causa está localizada y su remedio también: el arnés deja de colgar de la puerta de código —corre en paralelo, ítem 2 del plan— y la prueba no se puede sustituir por una lectura del código. Lo que no puede repetirse es presentar la sanción sobre una prueba bloqueada.

**La orden vigente del stakeholder, en sus palabras.** El gasto de tokens es ilimitado; hay que corregir todos los hallazgos y cerrar las issues abiertas que ya estén solucionadas. Esta lente registra la orden sin ampliarla y sin convertirla en condición nueva: se cumple releyendo el contenido corregido y el PR fusionado, no leyendo el texto de un cierre.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

#### Revision de hito LCA — Elaboracion iteracion 2

**Veredicto consolidado de este documento: LCA NO ALCANZADO.** Cuatro de las siete condiciones del cierre no se cumplen, la sancion de avance consta negada por el stakeholder y la fase debe auto-iterar. Nueve Major abiertos, ninguno Critical, y el criterio que define Elaboration incumplido.

```plantuml
@startuml
title Veredicto consolidado del hito LCA en Elaboracion iteracion 2 - siete condiciones del cierre

skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "CUMPLEN - 3" {
  class "C1 Cero hallazgos Critical abiertos" as C1 {
    dato : cero en las dieciseis filas abiertas
  }
  class "C2 Todos los artefactos leidos" as C2 {
    dato : catorce de catorce, ninguno sin leer
  }
  class "C6 Stakeholder confirmation" as C6 {
    dato : CONFIRMED, el plan de la iteracion aceptado
  }
}

package "NO CUMPLEN - 4" {
  class "C3 Cero hallazgos Major abiertos" as C3 {
    dato : nueve abiertos
    retiene : la puerta
  }
  class "C4 Objetivos planificados alcanzados" as C4 {
    dato : tres de seis criterios de LCA sostenidos
    retiene : la puerta
  }
  class "C5 Stakeholder sanction" as C5 {
    dato : REFUSED
    retiene : la puerta
  }
  class "C7 Codigo integrado con CI verde en la rama de iteracion" as C7 {
    dato : ninguna fusion y ninguna ejecucion de CI
    retiene : la puerta
  }
}

class "VEREDICTO CONSOLIDADO" as V {
  hito : LCA NO ALCANZADO
  critical : 0
  major : 9
  minor : 7
  lentes_que_evaluaron : 3 de 3, mas la lente de codigo
  requiresIteration : true
  alcance_declarado_movido : cero lineas
}

C1 --> V
C2 --> V
C6 --> V
C3 --> V
C4 --> V
C5 --> V
C7 --> V

note right of V
  Ninguna condicion se compensa con otra: el alcance
  intacto y la confirmacion del plan no abren la
  puerta que cuatro condiciones mantienen cerrada.
end note

note bottom of C7
  Es la condicion que el codigo de esta fase existe
  para satisfacer. El build en verde que se informa
  es el de main, sobre un arbol sin el incremento,
  de modo que no es evidencia de nada.
end note
@enduml
```

**Los tres estados posibles del veredicto, y por que este es el que es.** No es el estado de escalamiento Critical: cero hallazgos Critical, de modo que ninguna decision queda reservada al stakeholder sin preguntar. No es el estado de alcance completo: nueve Major abiertos, dos criterios de LCA incumplidos, la integracion sin ejecucion y la sancion negada, cada uno por si solo suficiente para descartarlo. Es el estado intermedio: los hallazgos de este hito dejan al proyecto en condiciones de corregir y volver a intentar, no de avanzar. Grabar `requiresIteration: false` habria abierto falsamente la puerta de fase.

#### Lo que el stakeholder respondio en esta revision

| Pregunta | Respuesta | Que queda registrado |
|---|---|---|
| ¿Aceptas el Iteration Plan de esta iteracion — su alcance (el ledger de It-1 como trabajo obligatorio, tres casos de uso ejecutados contra sustitutos y ninguno implementado) y el reparto de agentes que declara (22 roles en Elaboracion, sin recurso humano del equipo mas alla del gate CON-015 y de esta sancion)? | **Yes** | **Stakeholder confirmation: CONFIRMED** — el plan de Elaboracion iteracion 2 queda aceptado |
| Revision del hito LCA, veredicto No-Go, el criterio que define la fase incumplido y los defectos abiertos enunciados dentro de la pregunta: ¿sancionas avanzar mas alla del hito de Arquitectura del Ciclo de Vida? | **No** | **Stakeholder sanction: REFUSED** — la fase no avanza. La negativa se dio con el veredicto y su causa dentro de la pregunta |
| El desvio de gasto de It-1 es 2,9 veces su pronostico, con la causa declarada y el pronostico de It-2 anclado en ese actual: ¿lo consideras aceptable, sabiendo que CON-009 prohibe al equipo fijar un tope y que si la fase no cierra el remedio es otra iteracion y nunca un alcance recortado? | **Yes** | **Desvio de gasto ACEPTADO** — cierra LCA-6: el stakeholder juzgo aceptable el desvio y el pronostico anclado en el actual |
| Algo que el equipo deba saber — una decision, una correccion, una prioridad. | «El gasto de tokens es ilimitado. Debemos corregir todos los findings y cerrar las issues abiertas previamente solucionadas.» | **Orden registrada, en sus palabras** |
| Cierre de esta consolidacion — enunciados el hito no alcanzado, las condiciones que fallan, el orden de las dieciseis acciones de cierre y que ninguna toca alcance declarado: ¿algo que anadir para la siguiente pasada — un requisito que se paso por alto, una correccion, una prioridad entre las nueve Major? | «Nada mas que anadir» | **Stakeholder finding: ninguno.** El stakeholder no anade requisito, correccion ni prioridad a las dieciseis acciones de cierre. El orden publicado queda como el vigente y no se le atribuye condicion, limite ni prohibicion que no enunciara |

**Stakeholder confirmation: CONFIRMED** — el plan de Elaboracion iteracion 2 queda aceptado por el stakeholder en esta revision.

**Stakeholder sanction: REFUSED** — la sancion de avance mas alla del hito de Arquitectura del Ciclo de Vida no se concede. El hito no se alcanza y la fase no avanza a Construction.

**La orden, y que abarca.** Corregir todos los hallazgos y cerrar las issues abiertas ya solucionadas abarca las dieciseis filas de este ledger y las siete Change Request abiertas, cada una con el rol dueno que su fila nombra. El gasto de tokens ilimitado coincide con lo que CON-009 ya declara y no cambia ninguna cifra: ningun pronostico se convierte en tope. La orden se registra en sus palabras y sin ampliarla: no se le atribuye condicion, limite ni prohibicion que el stakeholder no enunciara, y no autoriza a tocar una linea de alcance declarado.

**La pregunta de cierre quedo respondida y nada queda preguntandose en este hito.** No hay `[SCOPE_QUESTION]`, ni `[DERIVED]` pendiente de confirmacion, ni `[ASSUMPTION]` sobre una decision que afecte alcance, presupuesto, seguridad, frontera de integracion o residencia de datos. Las tres que eran del stakeholder —el plan, la sancion y el gasto— se preguntaron y se respondieron; la cuarta, abierta al consolidar el veredicto, se respondio sin anadir nada. La pregunta fuera de ciclo sobre que ve el empleado la manana siguiente a un fichaje sin salida sigue fuera por decision suya y esta consolidacion no la reabre.

#### Disposicion por artefacto desde esta lente de coordinacion

| Artefacto | Hallazgos abiertos | Disposicion |
|---|---|---|
| Use-Case Model | 1 Major (`F3`, Reviewer) y 1 Minor (`F1`, Business Reviewer) | **Rechazado** — doce aristas `Realizes` sin contrastar contra el contrato de hoy retienen la puerta |
| Design Model | 2 Major (`F2` y `F3`, Reviewer) | **Rechazado** — el contrato que se compila contradice ADR-008 en una firma y contradice su propia tabla en una columna |
| Implementation Model | 5 Major (`F5`, `F10`, `F11`, `F12` del Code Reviewer y `F1` del Reviewer) y 1 Minor (`F13`) | **Rechazado** — el incremento no esta integrado ni probado, y lleva un control de seguridad desactivado sobre el canal del nivel privilegiado |
| Iteration Plan | 1 Major (`F5`, Management Reviewer) y 1 Minor (`F3`, Reviewer) | **Rechazado** — dos CR de prioridad alta sin item y un criterio de traza que no alcanza a ver lo que afirma comprobar |
| Software Architecture Document | 1 Minor (`F7`, Reviewer) | **Aprobado con cambios** — su contenido de decision esta completo y sus ocho ADR son coherentes; el Minor es suyo y no retiene |
| Risk List | 1 Minor (`F4`, Management Reviewer) | **Aprobado con cambios** — escala, bandas y recuento por banda concuerdan; lo que falta es anotar el segundo disparo de R009 |
| Vision | 1 Minor (`F1`, Reviewer) | **Aprobado con cambios** — cubre los doce requisitos y las cinco reglas sin anadir alcance; su Document Control es de la iteracion anterior |
| Test Case | 0 | **Aprobado** — AC-001 tiene sus dos aristas y los cinco criterios siguen cubiertos |
| Test Evaluation Summary | 1 Minor (`F2`, Reviewer) | **Aprobado con cambios** — su veredicto de mision no cumplida es correcto y fundado; se nego a rellenar la ausencia con una cifra |
| Supplementary Specification | 0 | **Aprobado** — las nueve categorias FURPS+ cubiertas y todo umbral con punto de medida o ausencia declarada |
| Development Case | 0 | **Aprobado** — solo deltas contra la linea base, y los seis disparadores OPTIONAL reevaluados contra los artefactos persistidos |
| Change Request | 0 | **Aprobado** — siete filas, un dueno por fila, y ninguna cerrada por lectura del codigo |
| Iteration Assessment | — | No se juzga desde aqui; su dueno la escribe en el punto de contacto posterior |

#### Lo que este veredicto no dice, para que no se lea de mas

No dice que el producto este mal: dice que no se ha ejecutado. No dice que la arquitectura este mal elegida: sus cinco vistas estan dibujadas, sus seis subsistemas no han cambiado de identificador, y ADR-007 y ADR-008 resolvieron las dos preguntas que el arbol dejaba abiertas. No dice que el plan este mal elegido: sus seis criterios de LCA son una sola lista con dueno, item y evidencia, y su reparto de Construction no depende de trabajo de otra fase. No declara verificado ningun criterio de aceptacion, ni retirado ningun riesgo, ni cerrada la iteracion.

#### Lo que el proyecto tiene a su favor, y se registra porque un No-Go no es un informe de fracaso

El alcance declarado no se ha movido una linea en seis iteraciones. Los doce requisitos declarados tienen elemento que los realiza. Los diez casos de uso estan especificados sin anadir alcance, y FR-011 y FR-012 estan confirmados por el stakeholder. La lente de negocio no encontro un solo defecto de negocio y sostuvo la inactividad de Business Modeling sobre los hechos del alcance y no solo sobre una fila del Development Case. El rework del codigo cerro siete claves en una sola pasada, incluidas la capa visual completa con sus tokens y el proveedor de identidad de sustituto retirado —que es la respuesta correcta y no una correccion cosmetica—. Y el Test Evaluation Summary se nego a compensar la ausencia de ejecucion con una cifra, que es el defecto que un informe de esta fase comete por omision.

**Lo que impide sancionar.** Que ese trabajo, todo el real, no ha cruzado la frontera que define la fase: nada de lo construido se ha ejecutado contra el producto. Una arquitectura que se describe y no se ejecuta es una propuesta, y la diferencia entre las dos es el proposito entero de Elaboration.

#### La condicion que hace cambiar este veredicto

No es un hallazgo documental ni un recuento. Es que la prueba de arquitectura se ejecute y su resultado conste, con el ledger de Major cerrado y el incremento integrado en `iteration/E1` con su CI registrada despues de la fusion. Si vuelve a no ejecutarse, el remedio sigue siendo otra iteracion y nunca un alcance recortado —ni un hito declarado con la prueba bloqueada, que es la sustitucion que SS-R-09 prohibe.

**Requiere iteracion: si.** La fase necesita una iteracion que el roadmap no tenia planificada. El remedio a un hito que no cierra es otra iteracion, nunca alcance recortado ni un hito declarado cerrado sin la prueba.

### Code Reviewer lens
<!-- review: Elaboration I2 -->

**PR #1 — cambios solicitados.** Terminado con veredicto terminal: `scm_request_changes_on_pull_request(1)` devolvió la revisión `6187362713`. El pull request no queda sin disposición y el Integrator no puede fusionarlo en este estado.

**Lo que esta lente sostiene como veredicto de gate.** El árbol entregado no entra en `iteration/E1` todavía, y no por su calidad general sino por un defecto concreto: la comprobación de audiencia del token está desactivada y el nivel de permiso de RRHH se deriva del claim de grupos de ese token. Mientras eso siga así, ninguna afirmación sobre las rutas privilegiadas del portal es verificable, porque el nivel se alcanza con un token emitido por el mismo emisor para otro cliente del realm. Es la misma razón por la que CR #4 bloqueó la entrega anterior por la cabecera: el vector cambió de sitio y no desapareció.

**Lo que el árbol sí tiene, y merece decirse porque cambia el punto de partida de la iteración siguiente.** Siete de los nueve hallazgos anteriores están cerrados contra el contenido, y no son cosmética: el grafo de módulos se alineó con la vista de implementación y `Portal.Contracts` volvió a ser hoja; la capa visual implementa el diseño obligatorio con sus tokens literales y las cuatro propiedades de SS-U-15; el proveedor de identidad de sustitución no se corrigió, se retiró, que es la respuesta correcta; la configuración dejó de tener literales y el arranque falla antes de construir cuando falta un valor; y la cobertura de prueba pasó de tres clases de producción sin ejercer a una sola, con caja negra y caja blanca sobre las cuatro propiedades de AC-005. Ese trabajo es Evolutionary y sostiene Construction.

**Lo que este veredicto no dice.** No dice que el incremento de la fase esté probado: eso es del Tester y del Test Evaluation Summary, y esta revisión no lo sustituye. No dice que el ledger del hito esté cerrado: los hallazgos de las otras tres lentes siguen con su dueño y su clave. Y no dice que el LCA se haya alcanzado: ningún artefacto de este proyecto lo declara, y esta revisión no lo declara tampoco.

**Condición de la siguiente pasada, y es acotada.** Cuatro remediaciones, todas dentro del alcance declarado y ninguna de ellas una decisión del stakeholder: comprobar la audiencia del token y probarlo con un token de otro cliente; resolver en el SAD la contradicción que hace la regla 1 incumplible en el page model de fichaje; elegir una de las dos salidas de UC-010 y dejarla escrita; y probar el adaptador LDAP o sus dos funciones puras. Cuando las cuatro estén, esta lente vuelve a revisar el pull request y su disposición puede ser aprobado.
