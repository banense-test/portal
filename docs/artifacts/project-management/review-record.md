## Document Control
### Reviewer lens
<!-- review: Elaboration I1 -->

| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Revisión de hito LCA en curso — lente técnica (Reviewer): 0 Críticos, 11 Mayores y 6 Menores abiertos en esta convocatoria; sanción retenida; los tres pull requests abiertos con veredicto terminal |
| Hito objetivo | Elaboration milestone (Lifecycle Architecture) — en curso, no alcanzado |
| Idioma | Español (CON-033), identificadores y valores declarados no se traducen |

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Revisión de hito emitida — lente de negocio: dictamen `BR-OK-INACTIVE` sostenido; 0 hallazgos de esta lente |
| Hito objetivo | Elaboration milestone (Lifecycle Architecture) — en curso, no alcanzado |
| Idioma | Español (CON-033), identificadores y valores declarados no se traducen |
| Lente | Business Reviewer — juicio de calidad sobre Business Modeling y sobre el puente negocio→sistema |
| Escenario de modelado de negocio | Ninguno de los seis aplica — disciplina INACTIVA por §4 del Development Case, re-auditada contra el alcance declarado en esta convocatoria |
| Artefactos auditados | Development Case (§4, Disciplines and Intensity, Optional Artifact Triggers), Vision (Problem Statement, Features, Assumptions and Dependencies), Use-Case Model (Use-Case Survey, Use-Case Specifications, Traceability), Supplementary Specification (Functionality), Change Request (Decisions and Status) |
| Cobertura de modelado de negocio | 0 de 0 — cero BUC, cero trabajadores, cero entidades, cero realizaciones; cada ausencia con sustituto verificado |
| Hallazgos previos de esta lente reconciliados | 0 — el ledger no registra hallazgo de esta lente con resolución nula |
| Hallazgos nuevos de esta lente | 0 Crítico, 0 Mayor, 0 Menor |
| Acciones encomendadas a otros roles | Ninguna |
| Preguntas al stakeholder | Ninguna — no hay decisión de negocio pendiente que responder |

### Management Reviewer lens
<!-- review: Inception I4 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Estado | Revisión de hito emitida — cuarta convocatoria LCO: veredicto Go, sanción del stakeholder concedida |
| Hito objetivo | Lifecycle Objectives (LCO) |

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 4 (Ciclo 1) |
| Estado | Revisión de hito consolidada — GO; el hito LCO queda sancionado por el stakeholder |
| Hito objetivo | Lifecycle Objectives (LCO), cuarta convocatoria |
| Lente | Review Coordinator — coordinación del hito y consolidación de las tres lentes |
| Evento de revisión | REV-04, cuarta convocatoria del hito LCO sobre los artefactos de It-4 |
| Fecha del evento | 2026-12-10 |
| Lentes que evaluaron | Reviewer (técnica), BusinessReviewer (negocio), ManagementReviewer (autoridad de sanción) |
| Lentes inactivas | Ninguna de las tres ejecutó incompleta; CodeReviewer no convocada — Inception no produce código de producto |
| Artefactos en alcance | 11 persistidos; 11 con revisión formal |
| Críticos abiertos | 0 |
| Mayores abiertos | 0 |
| Menores abiertos | 3 |
| Cierres verificados en REV-04 | 3, todos con `resolve_artifact_finding` de la lente emisora |
| Confirmación del stakeholder | `Stakeholder confirmation: CONFIRMED` |
| Sanción para avanzar | `Stakeholder sanction: GRANTED` |

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Revisión de código emitida — disposición terminal en los dos PR: CAMBIOS SOLICITADOS |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
| Lente | Code Reviewer — código de producto de la rama `iteration/E1` |
| PR revisados | PR #3 (`feature/E1-comp002-jornada-auditoria`), PR #4 (`feature/E1-comp005-identidad`) |
| Base de los PR | `iteration/E1`, fijada por esta lente al abrir los PR; la base equivocada nunca es hallazgo contra el Implementer |
| Módulos inspeccionados | COMP-002, COMP-005, COMP-006, `docs/data-model`, `src/Portal`, `tests/Portal.Tests`, CI + `Portal.sln` |
| Criterio de severidad | el de la tabla de criterios; ninguna severidad se elige por sensación |

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I1 -->

Revisión técnica del hito Lifecycle Architecture — los artefactos que Elaboration It-1 produce y los tres pull requests abiertos de la fase. Se evalúan contra los criterios de salida de la fase y contra la evidencia medida en esta convocatoria: árbol de trazas, tracker de issues, estado de build, diffs de PR y contenido persistido de cada artefacto.

**Punto de revisión y lente aplicada.** Revisión de criterios de salida de hito (Lifecycle Milestone), no de completitud de iteración. No se juzga si el equipo terminó su trabajo: se juzga si los artefactos que se llevan a la puerta sostienen la transición de Elaboration a Construction. Un artefacto correcto en su estructura que publica un estado medido que la convocatoria no reproduce falla ese criterio, porque la puerta decide sobre lo que el artefacto afirma.

**Estado de la línea base heredada.** Las cinco entradas de esta lente emitidas en Inception quedaron cerradas: SAD#F1 (partición por eje de cambio), SAD#F2 (aristas copiadas), SAD#F3 (ocho aristas SUSPECT), SAD#F4 (NFR-002 sin arista), SAD#F5 (rótulo de versión en la prosa), Use-Case Model#F1 (columna de volatilidad contradictoria), Supplementary Specification#F1 (auditoría del destacado declinada por el stakeholder), Risk List#F1 (Document Control atrasado), Iteration Plan#F1 (ledger de CR inexistente) e Iteration Plan#F2 (volatilidad reproducida con valores falsos), Test Evaluation Summary#F1 a #F4 y Development Case#F1. En esta iteración se cerraron además las dos que seguían abiertas al final de Inception: `Development Case#F2` y `Test Evaluation Summary#F5`. Ninguna entrada de esta lente queda sin disposición al abrir la convocatoria.

**Checklist aplicada, por tipo de artefacto**

| Artefacto | Checklist | Qué se verifica |
|---|---|---|
| Software Architecture Document | Arquitectura | 4+1 vistas con diagrama válido e incrustado; subsistemas por eje de cambio y no por capa ni familia de datos; mecanismos transversales declarados y no elevados a subsistema; ADR anclados en restricciones declaradas; tabla Traceability con una fila por componente y Traces To solo DependsOn; estado del hito medido sobre el día |
| Design Model | Diseño | Realización por secuencia para cada UC de volatilidad High; firmas completas con precondiciones y postcondiciones; INT-NNN en cada límite de subsistema; entidades y esquema físico inline coherentes con la Vista de Datos del SAD; una fila Traceability por elemento declarado; invariantes de las máquinas de estado correctas en notación UML |
| Use-Case Model | Requisitos | Doce UC derivados uno a uno de requisitos declarados; mecanismos transversales fuera del modelo; columna de volatilidad única y coherente; cobertura de especificación del objetivo de fase verificable en el texto publicado; identificadores citados pertenecientes al alcance declarado |
| Supplementary Specification | No funcionales | FURPS+ acotado a lo declarado; NFR cuantificados, verificables y sin umbral inventado; sin aristas de trazabilidad copiadas de otro artefacto |
| Test Case | Pruebas | Un caso por escenario significativo con datos de regla fija y criterio de fallo adversarial; cobertura de los UC de volatilidad High; veredicto Blocked declarado en vez de verde sin aserto; filas Tests con origen real |
| Test Evaluation Summary | Pruebas | Umbrales de misión con evidencia y estado medido; ninguna cláusula de estado presente que envejezca sola; misión declarada satisfecha solo cuando lo está; recuentos medidos en la convocatoria que los publica |
| Iteration Plan | Gestión | Instancia del proceso IARI de la fase sin nombrar trabajo que la fase no corre; cola humana tratada como riesgo y nunca como estimación; criterios de salida medibles; pronóstico desde el gasto medido real |
| Risk List | Gestión | Escala IARI y magnitud por producto P×I; aceptación citada por CON-032; mitigaciones con etapa que el proceso ejecuta y artefacto que el proyecto produce; retiro de riesgo con evidencia que efectivamente lo retira |
| Development Case | Baseline | Delta sobre la baseline IARI sin redefinir roster, propiedad ni catálogo; disparadores opcionales re-evaluados sobre hechos medidos veraces |
| Change Request | Governance | Régimen `cr:*` vivo, un Issue por CR con su análisis de impacto; estado publicado coincidente con el tracker |
| Pull requests | Fase e integración | Ningún PR fuera de la línea de integración de la iteración; ningún PR con defectos abiertos que se declare integrable |

**Evidencia medida en esta convocatoria**

| Señal | Medición | Instrumento |
|---|---|---|
| Árbol de trazas | 47 raíces Business, 268 nodos, cero SUSPECT, cero UNKNOWN LABEL | `get_trace_chain(rootLevel=Business)` |
| Tracker de cambios | 6 Issues: 5 abiertas (#6, #7, #8, #9, #10) y #2 cerrada con `cr:complete` | `scm_list_issues(state=all)` |
| Build de `main` | run 48600980629, success, commit `a2a6fe3e`, completado 2026-12-10T17:12:54Z | `scm_get_build_status` |
| PR #3 (COMP-002) y PR #4 (COMP-005) | ambos abiertos en CHANGES_REQUESTED, sin fusionar en `iteration/E1` | `scm_get_pull_request_review_state` |
| PR #5 (cierre de iteration/E1) | abierto en CHANGES_REQUESTED | `scm_get_pull_request_review_state` |
| Ejecución de prueba | 26 TC diseñados, 26 BLOCKED, 0 ejecutados, 0 fallidos | Test Case, § Resultados de ejecución |
| Riesgos | R001..R005; ninguno tiene evidencia de retiro en esta fase | Risk List, § Risk Register |

**Método de verificación de la trazabilidad.** Para cada artefacto que declara etiquetas se contrastó su tabla Traceability contra el árbol de trazas, arista a arista, y contra la consulta directa de enlaces de los elementos declarados que la tabla no publica. Cuatro elementos se consultaron por separado: INT-005 e INT-004 devuelven su `DependsOn` al componente que los ofrece; CLS-016 devuelve su `Implements` a código; CLS-009 no devuelve enlace alguno. Este último resultado es el que sostiene `Design Model#F2`.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Revisión de criterios de salida de hito (Lifecycle Milestone), lente de negocio. Se juzgan dos cosas y ninguna otra: si sigue sin haber trabajo de modelado de negocio que producir, y si el puente negocio→sistema está íntegro sin él. Ambas se responden midiendo el alcance declarado y el modelo de casos de uso de esta convocatoria, no releyendo la declaración de inactividad de su autor.

**Escenario de modelado de negocio: ninguno de los seis aplica.** No se revisa contra estándar de Organization Chart, Domain Modeling, One Business Many Systems, Generic Business Model, New Business ni Revamp. Las tres áreas de alcance sustituyen procesos ya automatizados uno a uno —Excel de fichajes, correo masivo de noticias, PDF de teléfonos— sin rediseñar ninguno, y toda decisión de negocio llega fijada por regla declarada (CON-004 a CON-013, CON-026). Aplicar aquí un estándar de completitud de negocio produciría defectos falsos sobre un modelado que el alcance no pide.

```plantuml
@startuml BR_LCA_BMCoverage
title Cobertura del modelado de negocio — puente negocio a sistema medido en la convocatoria LCA (Elaboration It-1)
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Exigible solo con la disciplina activa — inventario medido" #F8CECC {
  class "BUC-NNN casos de uso de negocio" as BUC {
    cuenta : 0
    prueba de completitud por actor iniciador,
    valor entregado y proceso extremo a extremo : no aplica
  }
  class "Trabajadores de negocio" as BW {
    cuenta : 0
    reparto de automatizacion por trabajador : no aplica
  }
  class "Entidades de negocio" as BE {
    cuenta : 0
    candidato a clase de analisis : no aplica
  }
  class "Realizaciones de BUC" as REAL {
    cuenta : 0
    cobertura cuantificada : 0 de 0
  }
}

package "Lo que ocupa su lugar y se midio en esta convocatoria" #D5E8D4 {
  class "13 requisitos declarados" as FR {
    con caso de uso descendiente : 13 de 13
    filas Refines publicadas : 12
    UC sin requisito de origen : 0
  }
  class "10 reglas de negocio declaradas" as BR {
    CON-004 005 006 007 008 009 010 011 013 026
    con identificador y fuente : 10 de 10
    con adjuncion a UC o entidad : 10 de 10
    con condicion verificable : 10 de 10
  }
  class "4 interesados declarados" as STK {
    STK-001 RRHH · STK-002 ingenieria
    STK-003 infraestructura · STK-004 empleados
    partes de la organizacion sin representar : 0
  }
  class "3 objetivos de negocio" as BG {
    BG-001 50 por ciento · BG-002 100 por ciento
    BG-003 80 por ciento de 200 empleados
    cifra sin fuente o sin dueno de medicion : 0
  }
}

package "Re-disparo auditado sobre el ledger de cambios" #FFF2CC {
  class "Issue #6 forma del dato" as CR6 {
    CON-007 frente a CON-008 : dos reglas declaradas
    decision nueva de negocio : ninguna
    re-dispara la disciplina : no
  }
  class "Issue #7 rastro por fichaje" as CR7 {
    forma de TBL-002 frente a NFR-003
    decision nueva de negocio : ninguna
    re-dispara la disciplina : no
  }
  class "Issue #8, Issue #9, Issue #10" as CR8910 {
    #8 provision de base de pruebas
    #9 EmployeeId sin caida a Identity.Name
    #10 escritura del tag de baseline
    re-dispara la disciplina : no, ninguna de las tres
  }
}

package "Veredicto de esta lente" #D5E8D4 {
  class "BR-OK-INACTIVE sostenido" as V {
    escenario de modelado aplicable : ninguno de los seis
    hallazgos : 0 critico · 0 mayor · 0 menor
    efecto sobre LCA : retira una causa de bloqueo,
    no aporta ninguna
  }
}

FR --> BW : sustituye la derivacion desde trabajador
BR --> BUC : la regla llega fijada antes de modelar
CR6 ..> BUC : auditado, no re-dispara
CR7 ..> BE : auditado, no re-dispara
CR8910 ..> REAL : auditado, no re-dispara
REAL ..> V : ausencia con sustituto verificado

note bottom of REAL
  Una cobertura de 0 de 0 no es cobertura incompleta: es la
  forma que toma la ausencia cuando cada decision que el
  modelado de negocio habria resuelto llega resuelta por
  una regla declarada antes de modelar.
end note
note bottom of V
  Esta lente no adjudica los criterios de salida del hito:
  su dictamen retira una causa de bloqueo, no aporta una
  de sancion.
end note
@enduml
```

**Entrada medida en esta convocatoria.** Releídos para esta revisión: la clasificación del Development Case desde el registro del proyecto —`isBusinessProcessLed = false`, con los cuatro criterios de §4 evaluados y sin disparar—, el Use-Case Model completo (Use-Case Survey, Use-Case Specifications, Traceability), la Especificación Complementaria en Functionality, las cinco Peticiones de Cambio abiertas con su contenido, y el ledger de hallazgos de los cuatro artefactos que esta lente toca. El cero de esta lente es una medición con método: cada clase del inventario tiene su recuento y cada ausencia su sustituto verificado.

| Criterio de esta lente | Método aplicado | Artefacto donde se verificó |
|---|---|---|
| Criterio de activación | Re-auditar los cuatro criterios de §4 contra el alcance declarado y comprobar que ninguno salta | Development Case, Disciplines and Intensity; clasificación §4 releída del registro |
| Escenario de modelado | Comprobar cuál de los seis aplica y juzgar contra ese estándar, no contra otro | Work Order, Scope Statement; Vision |
| Completitud de casos de uso de negocio | Inventario de BUC, trabajadores y entidades con sustituto declarado por cada ausencia (0 de 0) | Use-Case Model, Use-Case Survey |
| Cobertura de realizaciones | Cobertura declarada 0 de 0 BUC; ninguna realización exigible sin BUC | Use-Case Model, Use-Case Specifications |
| Puente de derivación negocio→sistema | Trece requisitos declarados, doce casos de uso, doce filas `Refines` sin huérfano en ningún sentido | Use-Case Model, Traceability |
| Reglas de negocio | Cada una de las diez reglas declaradas evaluada por sus cuatro propiedades de auditabilidad | Supplementary Specification, Functionality; Work Order, Constraints |
| Objetivos de negocio | Cuantificación presente y dueño de la medición declarado; ninguna cifra sin fuente | Vision, Problem Statement y Assumptions and Dependencies |
| Cobertura de interesados | Las partes de la organización relevantes al alcance representadas por los cuatro STK declarados | Work Order, Stakeholders; Vision, Stakeholder Summary |
| Re-disparo por cambio | Cada una de las cinco CR abiertas leída por su contenido, no contada | Change Request, Decisions and Status |
| Forma del modelo de casos de uso | Mecanismos transversales fuera del modelo; FR-013 como flujo y no como caso de uso de sincronización | Use-Case Model, Use-Case Survey y Traceability |
| Artefactos de negocio ausentes | Cada ausencia con sustituto declarado y verificado, ninguna convertida en defecto por no producirse | Development Case, Optional Artifact Triggers |

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Actividad de revisión:** Lifecycle Milestone Review — hito LCO, cuarta convocatoria. Verificación de los ocho criterios de salida de la fase contra los artefactos y contra el estado medido, no contra el registro de cierre de la convocatoria anterior.

**Autoridad que ejerce esta lente:** representación de la organización ante la que responde el Project Manager. El veredicto es una sanción o su negativa — no una opinión sobre la calidad del trabajo.

**Alcance:** los once artefactos de la fase. La lente de gestión no re-emite ni cierra defectos de las otras lentes: la severidad es del criterio y el criterio ya se aplicó una vez.

```plantuml
@startuml MRLCO4_ComplianceMatrix
title Matriz de cumplimiento LCO - cuarta convocatoria, lente de gestion
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Criterios de salida del hito - veredicto de esta lente" #D5E8D4 {
  class "LCO-1 Alcance y objetivos" as K1 {
    criterio : frontera y objetivos confirmados por el stakeholder
    evidencia : 13 FR, 3 NFR, 5 AC, 3 BG, 11 exclusiones
    sin elemento no declarado en ningun artefacto
    veredicto : MET
  }
  class "LCO-2 Trazabilidad" as K2 {
    medicion : arbol de trazas, raiz Business
    raices : 36 ; nodos : 107
    SUSPECT : 0 ; UNKNOWN LABEL : 0
    FR con UC : 13 de 13
    NFR con componente : 3 de 3
    veredicto : MET
  }
  class "LCO-3 Riesgos" as K3 {
    medicion : Risk Register, cinco riesgos
    puntuados con P x I y banda del producto : 5 de 5
    aceptacion anclada en CON-032 : R001, R002, R005
    tratamiento con etapa nombrada : 5 de 5
    veredicto : MET
  }
  class "LCO-4 Plan de fases" as K4 {
    medicion : Iteration Plan, hoja de ruta y Gantt
    iteraciones : nueve ; puertas humanas : cuatro
    sin fecha proyectada ; sin duracion por tramo
    veredicto : MET
  }
  class "LCO-5 Arquitectura candidata" as K5 {
    medicion : SAD, Vista Logica y ADR
    subsistemas : cuatro por eje de cambio
    mecanismos transversales : COMP-005, COMP-006
    veredicto : MET
  }
  class "LCO-6 Aceptacion verificable" as K6 {
    medicion : cinco AC con produccion y evidencia
    AC-004 y BG-003 : resultado de negocio posterior
    AC-004 y BG-003 : medidos por STK-002 fuera del proyecto
    veredicto : MET
  }
  class "LCO-7 Gobierno del cambio" as K7 {
    medicion : Change Request y tracker del SCM
    regimen cr:* vivo ; una CR historica, cerrada
    CR abiertas : 0
    veredicto : MET
  }
  class "LCO-8 Linea base sin Mayores" as K8 {
    medicion : ledger de findings de los once artefactos
    Criticos abiertos : 0
    Mayores abiertos : 0
    Menores abiertos : 3
    veredicto : MET
  }
}

package "Menores abiertos - no retienen el hito" #FFF2CC {
  class "Test Evaluation Summary#F5" as M1 {
    propietario : Test Manager
    defecto : clausula de estado presente
    efecto sobre los criterios : ninguno
  }
  class "Development Case#F2" as M2 {
    propietario : Process Engineer
    defecto : fundamento del Glosario en CON-033
    efecto sobre los criterios : ninguno
  }
  class "Risk List#F2" as M3 {
    propietario : Project Manager
    defecto : cita al Plan de Pruebas en R003
    efecto sobre los criterios : ninguno
  }
}

K1 -[hidden]- K2
K2 -[hidden]- K3
K3 -[hidden]- K4
K4 -[hidden]- K5
K5 -[hidden]- K6
K6 -[hidden]- K7
K7 -[hidden]- K8
M1 -[hidden]- M2
M2 -[hidden]- M3

M1 ..> K8 : no lo mueve
M2 ..> K8 : no lo mueve
M3 ..> K8 : no lo mueve

note bottom of K2
  La cobertura se lee en el arbol, no en la prosa:
  NFR-002 hacia COMP-002 [Derives] es lo que la
  tercera convocatoria no podia imprimir.
end note
note bottom of K8
  Ocho de ocho criterios en MET es el resultado de
  medir cada uno en esta convocatoria, no de leer
  la lista de la anterior tachada.
end note
@enduml
```

#### Criterio de severidad aplicado

| Nivel | Qué significa en esta puerta | Cuántos hay abiertos |
|---|---|---|
| Critical | Solo el stakeholder puede desbloquearlo: alcance, contradicción en lo declarado, o un riesgo que solo él puede aceptar | 0 |
| Major | Otro rol construye sobre contenido erróneo, o un criterio de salida del hito falla | 0 |
| Minor | El defecto queda dentro de su artefacto: ningún rol construye sobre la parte errónea y ningún criterio depende de ella | 3 |

#### Qué se midió en esta convocatoria y con qué

| Señal | Instrumento de medición | Resultado |
|---|---|---|
| Cobertura del grafo de trazas | `get_trace_chain`, raíz Business, profundidad 10 | 36 raíces, 107 nodos, cero SUSPECT, cero UNKNOWN LABEL |
| Arista de NFR-002 | `model_query_traces` descendente desde NFR-002 | `NFR-002 → COMP-002 [Derives]` |
| Ledger de findings de los once artefactos | `read_artifact_findings` artefacto por artefacto | 0 Críticos, 0 Mayores, 3 Menores abiertos |
| Estado del ledger de cambios | Change Request, Decisions and Status | régimen `cr:*` operativo, una CR histórica cerrada, cero abiertas |
| Puntuación y aceptación de riesgos | Risk List, Risk Register y Risk Mitigation | cinco riesgos, cinco con P×I y banda, cinco con tratamiento |
| Disparadores opcionales | Development Case, Optional Artifact Triggers | 0 de 6 disparados, auditados uno a uno |

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Alcance, participantes y criterios de entrada del evento

Cuarta convocatoria del hito Lifecycle Objectives sobre los once artefactos persistidos y el estado medido del proyecto. El evento se convocó sobre artefactos corregidos por sus propietarios, no sobre un plan de corrección: los tres hallazgos que REV-03 dejó abiertos están cerrados en el ledger por la lente que los emitió. Las tres lentes convocadas ejecutaron; ninguna quedó inactiva.

| Lente | Rol | Dominio que juzga | Ejecutó | Hallazgos propios en REV-04 |
|---|---|---|---|---|
| Técnica | Reviewer | Requirements, Analysis & Design, Test, Configuration & Change Management | Sí | 0 Crítico, 0 Mayor, 2 Menor |
| Negocio | BusinessReviewer | Business Modeling y el puente negocio→sistema | Sí | 0 Crítico, 0 Mayor, 0 Menor |
| Autoridad | ManagementReviewer | Alcance, riesgos, calendario, coste, criterios de salida y sanción | Sí | 0 Crítico, 0 Mayor, 1 Menor |
| — | CodeReviewer | Código de producto | No convocada — Inception no produce código | No aplica |

**Concordancia experticia–artefacto.** El diseño se juzga por la lente técnica, el modelado de negocio por la lente de negocio, y la sanción de fase solo por la autoridad que puede concederla. Business Modeling está inactiva por `business-process-led = false`, y su lente evaluó igualmente: su dictamen de inactividad es una afirmación auditable, no un supuesto heredado.

| Criterio de entrada | Estándar | Cumplimiento en REV-04 |
|---|---|---|
| Artefactos en estado objetivo | Producidos, no plantilla | Pass — 11 de 11 producidos |
| Revisores asignados con experticia concordante | Cada lente sobre su dominio | Pass — tres lentes, tres dominios |
| Agenda y criterios distribuidos antes del evento | Anterior a la revisión | Pass |
| Lente inactiva registrada como no evaluada | Nunca como aprobada | Pass — ninguna lente inactiva; CodeReviewer no convocada y sin artefacto en la fase |
| Hallazgos de la convocatoria anterior reconciliados | Cerrados en el artefacto, no en el registro de cierre | Pass — 3 de 3 cerrados con la llamada de su lente emisora |

#### Calendario del evento y secuencia de convocatorias

```plantuml
@startuml PortalLCO4_ReviewSchedule
title Calendario de revisiones del hito LCO - cuatro convocatorias sobre el mismo evento de fase
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightBlue|Inception It-1|
|#LightYellow|ReviewCoordinator|
:REV-01 convocada sobre once artefactos producidos;
|#LightGreen|Lentes|
:Reviewer, BusinessReviewer y ManagementReviewer evaluan en ese orden;
|#LightYellow|ReviewCoordinator|
:Consolidar y elevar la pregunta de sancion;
|#LightPink|Stakeholder|
:Confirmacion CONFIRMED ; sancion REFUSED;
|#LightBlue|Inception It-2|
|#LightYellow|ReviewCoordinator|
:REV-02 sobre los artefactos corregidos;
|#LightGreen|Lentes|
:Las tres lentes reevaluan y miden de nuevo;
|#LightPink|Stakeholder|
:Confirmacion CONFIRMED ; sancion REFUSED;
|#LightBlue|Inception It-3|
|#LightYellow|ReviewCoordinator|
:REV-03 sobre los artefactos corregidos;
|#LightGreen|Lentes|
:Las tres lentes reevaluan y miden de nuevo;
|#LightPink|Stakeholder|
:Confirmacion CONFIRMED ; sancion REFUSED;
|#LightBlue|Inception It-4|
|#LightYellow|ReviewCoordinator|
:REV-04 sobre los artefactos corregidos;
|#LightGreen|Lentes|
:Tres lentes ejecutan ; CodeReviewer no convocada, sin codigo en la fase;
|#LightPink|Stakeholder|
:Confirmacion CONFIRMED ; sancion GRANTED;
|#LightYellow|ReviewCoordinator|
:Consolidacion final y veredicto de alcance de la fase;
stop
@enduml
```

Las cuatro convocatorias son eventos del mismo hito de fase, no iteraciones de revisión independientes: cada una se convocó sobre los artefactos corregidos por la anterior y ninguna sustituyó un criterio de salida por otro. El número de convocatorias no es un indicador de proceso fallido — REV-01 y REV-02 hallaron defectos de fondo y los propietarios los corrigieron; REV-03 halló dos defectos nuevos midiendo el grafo y el SCM en lugar de verificar la lista heredada; REV-04 los encontró cerrados y solo dejó defectos de cita.

#### Criterios de salida adjudicados en esta consolidación

La adjudicación se ancla a la medición de las tres lentes, no a una lectura del criterio. La lente de autoridad midió los ocho y la lente técnica midió de nuevo los tres que dependen del grafo y del SCM; ambas mediciones coinciden.

| Criterio | Veredicto consolidado | Sustento medido |
|---|---|---|
| LCO-1 — Alcance y objetivos confirmados | MET | 13 FR, 3 NFR, 5 AC, 3 BG y 11 exclusiones declaradas; ningún artefacto añade área funcional no declarada; alcance y objetivos confirmados por el stakeholder en esta convocatoria |
| LCO-2 — Frontera del alcance y trazabilidad | MET | Árbol de trazas con raíz Business: 36 raíces, 107 nodos, cero SUSPECT, cero etiquetas UNKNOWN; 13 FR con UC descendiente y 3 NFR con componente, incluida la arista NFR-002 → COMP-002 que REV-03 no podía imprimir |
| LCO-3 — Riesgos puntuados y aceptados | MET | Cinco riesgos con P×I y banda del producto (R001 9, R002 6, R003 8, R004 6, R005 12), cinco con tratamiento estructurado; R001, R002 y R005 aceptados al amparo de CON-032 sin recortar alcance |
| LCO-4 — Plan de fases ejecutable | MET | Hoja de ruta de nueve iteraciones y cuatro puertas humanas; ninguna fecha proyectada, ninguna duración por tramo y ninguna caja de tokens (CON-023) |
| LCO-5 — Arquitectura candidata factible | MET | Cuatro subsistemas por eje de cambio y dos mecanismos transversales declarados como tales; topología de dos nodos confirmada por el stakeholder; Keycloak y AD dentro de la red y fuera del despliegue (CON-021) |
| LCO-6 — Criterios de aceptación verificables | MET | AC-001 a AC-005 con producción y evidencia asignadas; AC-004 y BG-003 situados como resultado de negocio posterior, medido por STK-002 fuera del proyecto |
| LCO-7 — Gobierno del cambio en pie | MET | Régimen `cr:*` operativo con una CR histórica cerrada y cero abiertas; Change Request y Test Evaluation Summary publican el mismo hecho observable sobre el tracker |
| LCO-8 — Línea base sin Crítico ni Mayor abierto | MET | Cero Críticos y cero Mayores abiertos en el ledger de los once artefactos; tres Menores, ninguno con consumidor ni con efecto sobre un criterio |

#### Criterio de severidad aplicado

| Nivel | Qué significa en esta puerta | Abiertos al cierre |
|---|---|---|
| Critical | Solo el stakeholder puede desbloquearlo: alcance, contradicción en lo declarado, o un riesgo que solo él puede aceptar | 0 |
| Major | Otro rol construye sobre contenido erróneo, o un criterio de salida del hito falla | 0 |
| Minor | El defecto queda dentro de su artefacto: ningún rol construye sobre la parte errónea y ningún criterio depende de ella | 3 |

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

#### PR #3 — jornada laboral y auditoría de fichajes (COMP-002)

**Disposición: CAMBIOS SOLICITADOS** (review 6285750462). 2 Mayores, 2 Menores. CI en verde: run 48614629143 sobre `e14aa426`, 50 s.

Módulos de la Vista de Implementación del SAD que el PR toca, inspeccionados uno a uno — 6 de 6:

| Módulo | Archivos | Resultado |
|---|---|---|
| COMP-006 Registro de Auditoría | `Portal.Auditoria/*` | Sin defecto |
| COMP-005 Integración de Identidad | `Portal.Identidad/*` | F7 (autoría duplicada) |
| COMP-002 Registro de Jornada | `Portal.Jornada/*` | F1, F2, F3 |
| Vista de Datos | `docs/data-model/001_baseline.sql` | F1 |
| Host desplegable | `src/Portal/{Program.cs,Portal.csproj,appsettings.json}` | Integración correcta |
| CI y solución | `.github/workflows/ci.yml`, `Portal.sln` | Sin defecto |

#### PR #4 — identidad y autorización AD/Keycloak (COMP-005)

**Disposición: CAMBIOS SOLICITADOS** (review 6285750851). 3 Mayores, 1 Menor. CI en verde: run 48610021602 sobre `ed26d702`, 44 s.

| Módulo | Archivos | Resultado |
|---|---|---|
| COMP-005 Integración de Identidad | `Portal.Identidad/*` | F4, F5, F6 |
| Host desplegable | `src/Portal/{Program.cs,Portal.csproj,appsettings.json}` | F4 |
| Sustitutos de prueba | `tests/Portal.Tests/*` | F7 |

#### Checklist aplicado

```plantuml
@startuml CR_ElaborationE1_ComplianceMatrix
title Matriz de cumplimiento — checklist de revisión de código, PR #3 y PR #4 (base iteration/E1)
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "PR #3 — COMP-002 / COMP-005 / COMP-006 + DDL + host" as P3 #DAE8FC {
  class "Guías de contribución\ndocs/CONTRIBUTING.md" as A1 <<PASA>>
  class "Cobertura dual\ncaja negra + caja blanca" as A2 <<PASA con Menor F3>>
  class "Conformidad SAD\n+ Design Model" as A3 <<FALLA — F1>>
  class "Criterios de aceptación\nde NFR-003" as A4 <<FALLA — F2>>
  class "Trazabilidad UC-NNN\nen cuerpo y commits" as A5 <<PASA>>
  class "Cobertura del árbol\nde build (src/ + tests/)" as A6 <<PASA>>
  class "Elemento entregado\nen el camino del producto" as A7 <<PASA>>
  class "CI en verde\nrun 48614629143" as A8 <<PASA>>
}

package "PR #4 — COMP-005 + host + tests" as P4 #D5E8D4 {
  class "Guías de contribución\ndocs/CONTRIBUTING.md" as B1 <<PASA>>
  class "Cobertura dual\ncaja negra + caja blanca" as B2 <<FALLA — F4>>
  class "Conformidad SAD\n+ Design Model" as B3 <<FALLA — F5>>
  class "Criterios de aceptación\nde CON-004" as B4 <<FALLA — F6>>
  class "Trazabilidad UC-NNN\nen cuerpo y commits" as B5 <<PASA>>
  class "Cobertura del árbol\nde build (src/ + tests/)" as B6 <<PASA>>
  class "Elemento entregado\nen el camino del producto" as B7 <<FALLA — F4>>
  class "CI en verde\nrun 48610021602" as B8 <<PASA>>
}

note bottom of A3
  F1: la corrección de un extremo de UC-005 choca con
  uq_fichajes_par_empleado_dia y la prueba consagra el fallo.
end note
note bottom of A4
  F2: el inserto del par escribe dos filas en TBL-001
  y una sola en rastro_correcciones (NFR-003).
end note
note bottom of B2
  F4: las pruebas de identidad se aprueban sobre un
  principal fabricado dentro de la prueba; el producto
  nunca lo produce.
end note
note bottom of B3
  F5: LdapLector singleton con LdapConnection compartida,
  sin seguridad de hilos, sostiene INT-002 para 200 empleados.
end note
note bottom of B4
  F6: RequiereSAM cae a Identity.Name y escribe en el CSV
  un EmployeeId distinto del sAMAccountName que fija CON-004.
end note
@enduml
```

**Guías de contribución.** `docs/CONTRIBUTING.md` se cargó una vez antes de leer los diffs y cada hallazgo de estilo se contrasta contra él; no se emite ningún hallazgo de gusto personal. Las cuatro convenciones que el PR podía violar se cumplen: `.NET 10` en todos los proyectos (CON-016), una biblioteca por subsistema con las dependencias sólo por interfaz (INT-001/INT-002/INT-003), las reglas de negocio en el núcleo del servidor y no en la pantalla, y los valores OIDC/LDAP en configuración con marcadores (CON-027).

**Cobertura del árbol de build.** Todo archivo cambiado en los dos PR cae dentro de `src/` o `tests/`, el árbol que compila `Portal.sln` y que la CI cubre entera. No hay segundo manifiesto ni árbol paralelo.

**Elemento entregado.** Cada prueba nombra el elemento que ejerce. La excepción es la que produce F4: las pruebas de identidad ejercen `ContextoIdentidad` sobre un principal que la prueba construye y que el producto no produce, porque el host no instala middleware OIDC. La regla que aplico — lo verificado es lo que el producto ejecuta — no se cumple allí.

**Lo que no es hallazgo.** La ausencia de pantalla de consulta de auditoría es correcta (NFR-003: se lee de la base). La ausencia de migración de datos históricos es correcta (CON-029). Que los PR apunten a `iteration/E1` y no a `main` es correcto, y la base la fijé yo: no es materia de hallazgo contra el Implementer.

## Findings
### Reviewer lens
<!-- review: Elaboration I1 -->

Total de la convocatoria: **0 Críticos · 11 Mayores · 6 Menores = 17 hallazgos**. Cada entrada lleva el criterio con el que se juzgó y por qué alcanza ese nivel.

**Matriz de cumplimiento — checklist por artefacto**

```plantuml
@startuml RR_Elab_ComplianceMatrix
title Matriz de cumplimiento — checklist tecnico por artefacto (Revision LCA, Elaboration It-1)
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

package "Software Architecture Document" #F8CECC {
  class "4+1 vistas con diagrama e incrustadas" as A1 <<Pass>>
  class "Subsistemas por eje de cambio, no por capa" as A2 <<Pass>>
  class "Mecanismos transversales declarados" as A3 <<Pass>>
  class "ADR anclados en restricciones declaradas" as A4 <<Pass>>
  class "Tabla Traceability casa arista a arista" as A5 <<Pass>>
  class "Estado del hito medido sobre el dia" as A6 <<Fail>>
  class "Riesgos mayores con evidencia de retiro" as A7 <<Fail>>
  class "Recuento del grafo re-ejecutado" as A8 <<Fail>>
  class "Sin duplicacion de parrafos" as A9 <<Fail>>
}

package "Design Model" #F8CECC {
  class "Realizaciones para los UC High" as B1 <<Pass>>
  class "Clases con firmas y pre/postcondiciones" as B2 <<Pass>>
  class "INT-001..INT-007 en cada limite" as B3 <<Pass>>
  class "Entidades y esquema fisico inline" as B4 <<Pass>>
  class "Coherencia CON-007 frente a CON-008" as B5 <<Fail>>
  class "Una fila Traceability por clase declarada" as B6 <<Fail>>
  class "Maquinas de estado con invariantes correctas" as B7 <<Fail>>
}

package "Use-Case Model" #F8CECC {
  class "12 UC derivados uno a uno de FR declarados" as C1 <<Pass>>
  class "Mecanismos transversales fuera del modelo" as C2 <<Pass>>
  class "Columna de volatilidad unica y coherente" as C3 <<Pass>>
  class "Cobertura de especificacion >= 80 por ciento" as C4 <<Fail>>
  class "Identificadores citados del alcance declarado" as C5 <<Fail>>
}

package "Supplementary Specification" #FFF2CC {
  class "FURPS+ acotado a lo declarado" as D1 <<Pass>>
  class "NFR cuantificados y verificables" as D2 <<Pass>>
  class "Sin aristas copiadas del SAD" as D3 <<Fail>>
}

package "Test Case" #FFF2CC {
  class "26 TC con datos de regla fija y criterio de fallo" as E1 <<Pass>>
  class "Cobertura de los seis UC significativos" as E2 <<Pass>>
  class "Veredicto Blocked en vez de verde sin aserto" as E3 <<Pass>>
  class "Filas Tests con origen real" as E4 <<Fail>>
  class "Recuento de defectos del ledger unico" as E5 <<Fail>>
}

package "Test Evaluation Summary" #F8CECC {
  class "Umbrales M1..M5 con evidencia declarada" as F1 <<Pass>>
  class "Medicion fechada en vez de estado presente" as F2 <<Pass>>
  class "Mision declarada satisfecha solo si lo esta" as F3 <<Fail>>
  class "Recuento del tracker medido esta convocatoria" as F4 <<Fail>>
}

package "Iteration Plan" #F8CECC {
  class "Instancia del proceso IARI de la fase" as G1 <<Pass>>
  class "Cola humana como riesgo, no como estimacion" as G2 <<Pass>>
  class "Criterios de salida declarados y medibles" as G3 <<Pass>>
  class "Pronostico desde el gasto medido real" as G4 <<Fail>>
}

package "Risk List" #F8CECC {
  class "Escala IARI, magnitud por producto" as H1 <<Pass>>
  class "Aceptacion por CON-032 citada" as H2 <<Pass>>
  class "Mitigaciones con etapa que el proceso ejecuta" as H3 <<Pass>>
  class "Retiro de riesgo con evidencia que lo retira" as H4 <<Fail>>
}

package "Development Case" #F8CECC {
  class "Delta sobre la baseline, sin redefinirla" as I1 <<Pass>>
  class "26 roles sin fusion ni reasignacion" as I2 <<Pass>>
  class "Disparadores opcionales re-evaluados" as I3 <<Pass>>
  class "Re-evaluacion sobre hecho medido veraz" as I4 <<Fail>>
}

package "Change Request" #D5E8D4 {
  class "Regimen cr vivo, un Issue por CR" as J1 <<Pass>>
  class "Analisis de impacto por CR" as J2 <<Pass>>
  class "Estado publicado coincide con el tracker" as J3 <<Pass>>
}

note bottom of A6
  27 Pass · 18 Fail sobre 45 items de checklist.
  Todo Fail cae donde el artefacto publica un estado
  medido que la convocatoria no reproduce, o donde una
  regla declarada no esta decidida.
end note
@enduml
```

**Distribución de defectos — severidad por artefacto**

```plantuml
@startuml RR_Elab_DefectDistribution
title Distribucion de defectos — severidad por artefacto (Revision LCA, Elaboration It-1)
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

class "Critico — 0" as CRIT {
  Solo el stakeholder desbloquea
  Rework: si
}
class "Mayor — 11" as MAJ {
  Otro rol construye sobre el defecto
  o un criterio de salida falla
  Rework: si
}
class "Menor — 6" as MIN {
  Contenido contenido en el artefacto
  Rework: no
}

package "Software Architecture Document — 3 Mayor · 1 Menor" #F8CECC {
  class "F6 recuento de CR abiertas falso" as SAD6 <<Major>>
  class "F7 riesgos declarados retirados sin prueba" as SAD7 <<Major>>
  class "F8 grafo medido: 42/114 y tres SUSPECT inexistentes" as SAD8 <<Major>>
  class "F9 parrafo de apertura duplicado" as SAD9 <<Minor>>
}

package "Design Model — 2 Mayor · 1 Menor" #F8CECC {
  class "F1 CON-007 y CON-008 sin decision de forma del dato" as DM1 <<Major>>
  class "F2 trece clases sin fila de trazabilidad" as DM2 <<Major>>
  class "F3 transicion NUNCA a estado final" as DM3 <<Minor>>
}

package "Use-Case Model — 1 Mayor · 1 Menor" #F8CECC {
  class "F2 cobertura 80 por ciento declarada, una de doce especificaciones" as UCM2 <<Major>>
  class "F3 NPR-003 no pertenece al catalogo" as UCM3 <<Minor>>
}

package "Test Evaluation Summary — 2 Mayor" #F8CECC {
  class "F6 mision satisfecha con dos umbrales en curso" as TES6 <<Major>>
  class "F7 tracker vacio contra cinco CR abiertas" as TES7 <<Major>>
}

package "Iteration Plan — 1 Mayor" #F8CECC {
  class "F3 gasto medido de Inception inflado por dos" as IP3 <<Major>>
}

package "Risk List — 1 Mayor" #F8CECC {
  class "F2 retiro de R001 contra el sustituto que no lo retira" as RL2 <<Major>>
}

package "Development Case — 1 Mayor" #F8CECC {
  class "F3 disparadores evaluados sobre cero CR inexistente" as DC3 <<Major>>
}

package "Supplementary Specification — 1 Menor" #FFF2CC {
  class "F2 aristas del SAD copiadas en el diagrama" as SS2 <<Minor>>
}

package "Test Case — 2 Menor" #FFF2CC {
  class "F1 TC-015 trazado a UC-005" as TC1 <<Minor>>
  class "F2 recuento de defectos: seis frente a siete" as TC2 <<Minor>>
}

package "Vision · Change Request — limpios" #D5E8D4 {
  class "Sin hallazgos nuevos de esta lente" as CLEAN <<Pass>>
}

MAJ --> SAD6
MAJ --> SAD7
MAJ --> SAD8
MAJ --> DM1
MAJ --> DM2
MAJ --> UCM2
MAJ --> TES6
MAJ --> TES7
MAJ --> IP3
MAJ --> RL2
MAJ --> DC3
MIN --> SAD9
MIN --> DM3
MIN --> UCM3
MIN --> SS2
MIN --> TC1
MIN --> TC2

note bottom of MAJ
  Los once Mayores retienen la sancion LCA: cada uno es un estado
  publicado que la medicion de la convocatoria no reproduce, un
  criterio de salida leido en MET sin la evidencia que lo sostiene,
  o una regla declarada sin decidir.
end note
@enduml
```

**Mapa anotado — dónde cae cada hallazgo sobre la cadena**

```plantuml
@startuml RR_Elab_AnnotatedMap
title Mapa anotado — donde cae cada hallazgo sobre la cadena de artefactos de Elaboration It-1
skinparam componentStyle rectangle
skinparam shadowing false
top to bottom direction

package "Requirements (High)" #DAE8FC {
  component "Use-Case Model\n12 UC · columna de volatilidad unica" as UCM
  component "Supplementary Specification\nNFR-001..NFR-003 · FURPS+" as SUPS
}

package "Analysis & Design (Critical)" #D5E8D4 {
  component "Software Architecture Document\n4+1 vistas · ADR-001..ADR-008 · COMP-002..COMP-007" as SAD
  component "Design Model\nACL-001..ACL-011 · CLS-001..CLS-023 · INT-001..INT-007" as DMOD
}

package "Implementation (Medium) — en el SCM" #E8F5E9 {
  component "PR #3 · COMP-002\nCHANGES_REQUESTED" as PR3
  component "PR #4 · COMP-005\nCHANGES_REQUESTED" as PR4
  component "PR #5 · cierre de iteration/E1\nCHANGES_REQUESTED" as PR5
}

package "Test (Medium)" #FFE0B2 {
  component "Test Case\n26 TC · 26 BLOCKED" as TC
  component "Test Evaluation Summary\nM1..M5" as TES
}

package "Project Management (Medium)" #F5F5F5 {
  component "Iteration Plan\nE1 · 7 criterios de salida" as IP
  component "Risk List\nR001..R005" as RL
}

package "Environment (Medium)" #FFF2CC {
  component "Development Case\n6 disparadores · 0 disparados" as DC
}

package "Configuration & Change Management (Medium)" #F3E5F5 {
  component "Change Request\n5 CR abiertas · 1 en park" as CR
}

UCM --> SAD : contratos V3 citados
SAD --> DMOD : limites e INT
DMOD --> PR3 : implementado
DMOD --> PR4 : implementado
TC --> PR3 : 26 BLOCKED
TC --> PR4 : 26 BLOCKED
PR3 --> PR5 : sin fusionar
PR4 --> PR5 : sin fusionar
TES --> TC : veredictos
IP --> TES : criterios de salida
RL --> SAD : evidencia de retiro
DC --> CR : disparadores
CR --> PR5 : bloquea el tag

note right of UCM
  UCM F2 · F3 — la cobertura de especificacion
  declarada no esta en el texto: una de doce.
end note
note right of SAD
  SAD F6 · F7 · F8 · F9 — el estado del hito,
  el retiro de riesgos y el recuento del grafo
  no coinciden con la medicion de la convocatoria.
end note
note left of DMOD
  DM F1 · F2 · F3 — CON-007 frente a CON-008
  sin decision; trece clases sin fila de traza.
end note
note left of TES
  TES F6 · F7 — mision declarada satisfecha con
  M2 y M3 en curso; tracker vacio contra cinco CR.
end note
note bottom of PR5
  Los tres PR abiertos en CHANGES_REQUESTED: el
  incremento de producto no esta integrado y la
  sancion LCA se retiene.
end note
note bottom of IP
  IP F3 — el pronostico parte de 54.951.951 tokens
  cuando lo medido de Inception es 26.928.393.
end note
@enduml
```

#### Software Architecture Document

**Veredicto de esta lente: no aprobado.** 3 Mayores y 1 Menor. La arquitectura en sí es sólida —la partición por eje de cambio se sostiene, los ocho ADR están anclados en restricciones declaradas y la tabla Traceability casa arista a arista con el grafo— y los tres defectos caen en las secciones que publican estado, no en las que publican diseño.

**SAD#F6 — `consumed-defect`, Mayor.** La tabla de preparación del hito da «Pass» a la estabilidad de la visión sobre «cero Peticiones de Cambio abiertas en el tracker», y el tracker registra cinco abiertas. El Management Reviewer y el Review Coordinator leen el criterio contra un ledger que el artefacto declara vacío, mientras el Change Request de la misma puerta publica las cinco. Remediación: publicar el estado medido y defender el Pass por la razón que lo sostiene —ninguna CR toca el alcance declarado—, nunca por un cero inexistente.

**SAD#F7 — `exit-criterion-unmet`, Mayor.** La fila de riesgos mayores se lee «Pass, por diseño y estrategia declarada» con R003 «evitada» y R001 «confinada». La evidencia que los retiraría no existe: 26 de 26 casos cerrados en BLOCKED, cero ejecutados, y el incremento de producto sin integrar. El Risk List sujeta el retiro a «la prueba ejecutada» y el criterio de salida 4 del Iteration Plan exige productos reales y un veredicto con evidencia. Remediación: leer esa fila en Open hasta que exista la ejecución; rellenarla con los hechos medidos.

**SAD#F8 — `consumed-defect`, Mayor.** Las mediciones de custodia publican «42 raíces, 114 nodos, cero UNKNOWN» y a continuación «las tres marcas SUSPECT vigentes — R001 → UC-004 y R001 → UC-011», anunciando tres y nombrando dos. La medición de esta convocatoria da 47 raíces, 268 nodos y cero SUSPECT. El criterio de salida 5 del plan exige «sin SUSPECT ni UNKNOWN»: quien lee el SAD para juzgarlo concluye lo contrario de lo medido. Remediación: re-medir en el turno que escribe y no publicar recuentos de marcas no re-ejecutados.

**SAD#F9 — `contained-defect`, Menor.** La Vista de Casos de Uso abre con el mismo párrafo dos veces, la segunda intercalando una referencia a un hallazgo cerrado. No cambia ninguna afirmación y ningún rol construye sobre ese párrafo. Remediación: dejar una sola apertura y retirar la referencia histórica.

#### Design Model

**Veredicto de esta lente: no aprobado.** 2 Mayores y 1 Menor. Es el artefacto técnicamente más completo de la fase —cinco realizaciones por secuencia, veintitrés clases con firmas, siete contratos con precondiciones y postcondiciones— y su defecto mayor es el único que ya tiene consecuencia medida en código.

**DM#F1 — `consumed-defect`, Mayor.** El modelo declara satisfacibles a la vez las dos reglas que la implementación demostró incompatibles: la realización de UC-005 escribe fila nueva conservando el original (CON-008) mientras CLS-019 impone «máximo un par por empleado y fecha_natural» (CON-007). El resultado medido es que toda corrección de un extremo revierte —defecto F1 de código, Issue #6, en park esperando la ratificación del Software Architect—. El artefacto que debe contener la decisión de la forma del dato no la contiene. Remediación: resolverla aquí y en el DDL, con una de las dos opciones sobre la mesa, y registrarla en Issue #6 para que la junta levante el park.

**DM#F2 — `trace-gap`, Mayor.** Trece de las veintitrés clases declaradas no tienen fila en su propia tabla Traceability: CLS-004, CLS-005, CLS-006, CLS-008, CLS-009, CLS-010, CLS-013, CLS-014, CLS-015, CLS-016, CLS-017 y CLS-018. Entre las ausentes están los dos mecanismos que el SAD declara como anclaje de R001 y de NFR-003 (CLS-016, CLS-017, CLS-013), el objeto de valor que porta CON-007 (CLS-005) y el servicio de la única escritura del portal sobre una persona (CLS-009). La consulta directa de CLS-009 no devuelve enlace alguno. Remediación: una fila por clase con su vínculo y su extremo, verificada después contra el grafo.

**DM#F3 — `contained-defect`, Menor.** La máquina de estados de CLS-021 dibuja una transición de la noticia despublicada a estado final etiquetada «NUNCA». En UML una arista a `[*]` afirma que ese final es alcanzable: el diagrama publica lo contrario de FR-009. Nadie construye sobre esa arista —CLS-014 no tiene DELETE y el Implementer ya lo implementó así—. Remediación: eliminar la transición y portar la invariante en la nota.

#### Use-Case Model

**Veredicto de esta lente: no aprobado.** 1 Mayor y 1 Menor. Los doce casos de uso siguen derivándose uno a uno de requisitos declarados, ningún mecanismo transversal se modeló como UC y la columna de volatilidad sigue siendo única y coherente — los tres defectos de esta lente en Inception están cerrados.

**UCM#F2 — `exit-criterion-unmet`, Mayor.** La sección Use-Case Specifications abre declarando que «quedan especificados aquí los doce CU» con el objetivo ~80 % de la fase alcanzado, y contiene exactamente una especificación: UC-008. Faltan once, incluidas las tres cuya «V3» el SAD, el Design Model y el Test Case citan como fuente de ocho contratos. El criterio de salida 1 del Iteration Plan —12 UC con flujos principales, alternativos y precondiciones— no puede leerse en MET. Remediación: publicar las once o declarar el estado real y retirar de los tres artefactos consumidores la cita a unos contratos que el modelo no contiene.

**UCM#F3 — `contained-defect`, Menor.** La nota del diagrama de UC-008 cita «NPR-003», identificador que no pertenece a ninguna familia del alcance declarado. El requisito que la nota quiere citar es NFR-003. Remediación: corregir el identificador y revisar el resto de los diagramas por la misma causa.

#### Supplementary Specification

**Veredicto de esta lente: aprobado con un Menor.** Los NFR están cuantificados, acotados a lo declarado y verificables; la lista cerrada de auditoría del stakeholder está correctamente ejecutada tras el cierre de `Supplementary Specification#F1`.

**SS#F2 — `trace-copied`, Menor.** El diagrama «Cobertura de compatibilidad con el SAD» dibuja las aristas Derives y Realizes que pertenecen a la tabla del SAD, inmediatamente después de declarar en una nota que no las redefine. Una arista se escribe una sola vez, en la fila del elemento que deriva o realiza —aquí el componente—; la Especificación no declara familias de etiquetas y no alberga tabla Traceability. Remediación: dejar el diagrama como remisión, sin Link Type ni extremo trazado.

#### Test Case

**Veredicto de esta lente: aprobado con dos Menores.** Los 26 casos están bien diseñados —datos de regla fija, criterio de fallo adversarial, umbral por objetivo— y el veredicto 26 BLOCKED con cero ejecutados es exactamente la conducta que la disciplina exige frente a una suite que no puede aserta nada. Ese veredicto es, además, la evidencia que sostiene SAD#F7 y TES#F6.

**TC#F1 — `contained-defect`, Menor.** TC-015 figura trazado a UC-005 cuando verifica la señal de la infraestructura de prueba (F3, Issue #8), como su propia columna «Fuente UC / regla» declara. La arista da a UC-005 una cobertura que no tiene. Remediación: retirar la fila y alinear las demás filas cuyo origen no es un UC.

**TC#F2 — `contained-defect`, Menor.** El artefacto fija en «siete» y en «seis» el número de defectos del ledger de código, y su tabla enumera seis; el Change Request cita siete. Remediación: tomar el número del ledger del Implementation Model y usarlo en las dos apariciones con su lista de claves.

#### Test Evaluation Summary

**Veredicto de esta lente: no aprobado.** 2 Mayores. La reescritura de las señales SCM como medición fechada —la remediación de `Test Evaluation Summary#F5`, cerrada en esta convocatoria— está bien hecha; los dos defectos nuevos son de otra materia.

**TES#F6 — `exit-criterion-unmet`, Mayor.** El documento declara satisfecha la misión de evaluación mientras su propia tabla deja M2 y M3 «En curso» y ninguno de los 26 casos se ejecutó, y añade que «el portal es viable para continuar hacia Construction». Un umbral abierto declarado abierto no retiene el hito; un umbral abierto declarado cerrado descalifica el resumen, y el Management Reviewer lee este documento como la evidencia de verificabilidad de la arquitectura en la puerta. Remediación: publicar el veredicto como misión no alcanzada en esta iteración, con M1 y M4 en MET, M5 sobre estado medido y M2 y M3 abiertos con dueño, y retirar la afirmación de viabilidad.

**TES#F7 — `consumed-defect`, Mayor.** El umbral M5 y las señales de calidad afirman «cero Issues abiertas» y una entrada histórica única; el tracker registra cinco abiertas, entre ellas la Issue #10 con `severity:blocker` y `priority:critical`. M5 es precisamente «ningún defecto de producto de criticidad alta o crítica abierto», y su evidencia publicada lo deja cumplido por ausencia de entradas. Remediación: sustituir el recuento por lo medido y sostener M5 por la naturaleza de las CR abiertas —el bloqueo del tag es de proceso—, no por su ausencia.

#### Iteration Plan

**Veredicto de esta lente: no aprobado.** 1 Mayor. El plan es una instancia correcta del proceso IARI de la fase, la cola humana está tratada como riesgo y los siete criterios de salida están bien declarados y son medibles.

**IP#F3 — `consumed-defect`, Mayor.** El plan publica en tres lugares, como única base de pronóstico, «Inception: 54.951.951 tokens, 3:50:29, 70 llamadas»; lo medido es 26.928.393 tokens, 1:45:00 y 34 llamadas —el doble en las tres magnitudes—. CON-023 hace que el pronóstico de la fase siguiente salga del gasto medido: con esta base, el pronóstico que leen el Project Manager de Elaboration y el de Construction está inflado por un factor de dos, y el Management Reviewer compara el gasto real contra un número que no existió. Remediación: sustituir las tres apariciones por el gasto medido, con la cola humana aparte y nunca sumada.

#### Risk List

**Veredicto de esta lente: no aprobado.** 1 Mayor. Cinco riesgos con escala IARI, magnitud por producto P×I y aceptación citada por CON-032; el tratamiento de R004 ya no programa captura dentro del proyecto.

**RL#F2 — `consumed-defect`, Mayor.** La mitigación de R001 declara que el retiro o la reclasificación de la banda se pronuncia «contra la evidencia de esa prueba ejecutada» —la ejecución contra el directorio de sustitución con entradas vacías—. R001 no es un riesgo de mecanismo sino del dato real: que los atributos de puesto y extensión estén rellenos en las tres oficinas. Un directorio de sustitución contiene por definición los huecos que se le ponen y confirma la conducta ante el hueco (CON-011), no el estado del AD. La única evidencia que puede retirar R001 es la validación humana de CON-027 con Infraestructura y RRHH, que el registro nombra solo como cola de R005. El SAD comete la misma atribución. Remediación: separar los dos tramos y nombrar la validación real como la evidencia de R001; si no llega antes del hito, el remedio de CON-032 es otra iteración, nunca una reclasificación sin evidencia.

#### Development Case

**Veredicto de esta lente: no aprobado.** 1 Mayor. El delta no redefine la baseline: 26 roles sin fusión ni reasignación, propiedad CORE intacta, catálogo sin añadidos, y el veredicto del Glosario ya se sostiene sobre su condición §5.2 real —`Development Case#F2` cerrado en esta convocatoria—.

**DC#F3 — `consumed-defect`, Mayor.** La re-evaluación de los seis disparadores opcionales se apoya tres veces en «cero CRs abiertas en el tracker», y hay cinco, una con `impact:architectural` en park y otra `blocker`/`critical`. El Development Case es el oráculo que los demás roles leen: un cambio de alcance introducido por una CR es precisamente el camino por el que un disparador puede volver a saltar, y el artefacto cierra esa puerta con un cero que no existe. La conclusión —cero de seis— puede seguir siendo correcta, pero no sobre esta premisa. Remediación: reescribir con el estado medido y su efecto real sobre cada disparador —ninguna CR amplía ni recorta alcance—, de modo que la re-evaluación se sostenga sobre esa razón.

#### Change Request

**Veredicto de esta lente: aprobado.** Régimen `cr:*` vivo con un Issue por CR y su análisis de impacto en el cuerpo; las cinco CR abiertas están clasificadas con los ejes de la junta, cuatro con ejecutor nombrado y una en park arquitectónico con la guarda declarada; el estado publicado coincide con el tracker medido. El artefacto no tiene defecto de esta lente.

#### Vision

**Veredicto de esta lente: aprobado.** Sin hallazgos nuevos. El artefacto está en fase Inception y no cambió en esta iteración; sus dos entradas históricas están cerradas y la columna de volatilidad ya no se reproduce en él. No se le exige nada en Elaboration: su contenido alimenta el criterio «la visión del producto es estable», que esta lente juzga en el SAD y no aquí.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Ningún hallazgo emitido por esta lente en esta convocatoria: 0 Crítico, 0 Mayor, 0 Menor.** No es abstención: es el resultado de auditar diez reglas de negocio, trece aristas requisito→caso de uso, cuatro interesados, tres objetivos de negocio y cinco Peticiones de Cambio antes de firmar el cero.

```plantuml
@startuml BR_LCA_Compliance
title Matriz de cumplimiento — checklist de la lente de negocio en la puerta LCA
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Criterio de activacion" #DAE8FC {
  class "business-process-led = false, releido del registro" as A1 <<Pass>>
  class "Cuatro criterios de la seccion 4 del Development Case" as A2 <<Pass>>
  class "Escenario de modelado elegido entre los seis" as A3 <<Pass>>
  class "Re-disparo por Peticion de Cambio" as A4 <<Pass>>
}

package "Puente negocio a sistema" #D5E8D4 {
  class "Requisito declarado con caso de uso que lo refina" as B1 <<Pass>>
  class "Caso de uso sin requisito de origen" as B2 <<Pass>>
  class "Mecanismos transversales fuera del modelo de UC" as B3 <<Pass>>
  class "Multiples actores sobre un mismo proceso declarado" as B4 <<Pass>>
}

package "Reglas de negocio" #D5E8D4 {
  class "Identificador unico por regla" as C1 <<Pass>>
  class "Fuente citada por regla" as C2 <<Pass>>
  class "Adjuncion al UC o a la entidad que constrine" as C3 <<Pass>>
  class "Condicion verificable" as C4 <<Pass>>
  class "Lista cerrada de auditoria de NFR-003 ejecutada" as C5 <<Pass>>
}

package "Interesados y objetivos" #D5E8D4 {
  class "Partes de la organizacion representadas" as D1 <<Pass>>
  class "Objetivo de negocio cuantificado con dueno de medicion" as D2 <<Pass>>
}

package "Disposicion de esta lente" #EEEEEE {
  class "Hallazgos propios" as E1 {
    critico : 0 · mayor : 0 · menor : 0
  }
  class "Deuda de negocio transferida a Construction" as E2 {
    cuenta : 0
  }
  class "Criterios LCA adjudicados por esta lente" as E3 {
    ninguno : autoridad del Management Reviewer
  }
  class "Hallazgos de otras lentes re-emitidos" as E4 {
    cuenta : 0 : se citan, no se duplican
  }
}

A1 -[hidden]- A2
A2 -[hidden]- A3
A3 -[hidden]- A4
B1 -[hidden]- B2
B2 -[hidden]- B3
B3 -[hidden]- B4
C1 -[hidden]- C2
C2 -[hidden]- C3
C3 -[hidden]- C4
C4 -[hidden]- C5

note bottom of A4
  Las cinco Peticiones de Cambio de la convocatoria se leyeron
  una a una por su contenido: ninguna introduce rediseno de
  proceso ni deja una decision de negocio sin resolver. Todas
  deciden forma del dato, rastro, infraestructura de prueba,
  identidad o baseline — materia de otras lentes.
end note
note bottom of D1
  Cuatro interesados declarados cubren las tres areas de alcance
  y las dos partes externas que las habilitan; el modelo de
  autorizacion completo son dos niveles de grupo de AD.
end note
@enduml
```

#### Criterio de activación — auditado, no heredado

El veredicto `isBusinessProcessLed = false` se releyó del registro del proyecto, no de la prosa del Development Case, y se re-auditó contra el alcance declarado. Los cuatro criterios de §4 resisten: los trece requisitos llegan formulados como casos de uso de sistema —FR-001 a FR-013 nombran UC01/UC02/UC03 en el propio Work Order—; las tres áreas de alcance sustituyen procesos ya automatizados uno a uno; el rediseño de proceso está excluido por las once exclusiones del Scope Statement; y ninguna decisión de negocio queda abierta, porque CON-004 a CON-013 y CON-026 fijan por adelantado granularidad del par, régimen de correcciones, invariante de destacada, lista cerrada de categorías, propiedad del dato del empleado y los dos niveles de autorización. Sin decisión de negocio pendiente no hay trabajo de negocio que producir.

#### Cobertura de interesados — verificada contra la organización, no contra la afirmación del modelador

Las tres áreas de alcance tienen dueño declarado y las dos partes externas que las habilitan también: STK-001 es a la vez patrocinadora y usuario de gestión de RRHH (noticias, correcciones, categorías, exportaciones); STK-004 son los 200 empleados de las tres oficinas que fichan, leen noticias y consultan el directorio; STK-003 opera Active Directory y Keycloak —las dos dependencias externas del portal— y STK-002 resuelve las dudas de ingeniería. Ninguna parte de la organización que el alcance toca queda sin representar, y ninguna ausencia de representación tiene consecuencia sobre un requisito declarado.

#### Auditoría de las reglas de negocio — cuatro propiedades por regla

Las diez reglas declaradas pasan las cuatro propiedades de auditabilidad. Ninguna queda sin fuente ni sin adjunción, y todas tienen condición verificable:

| Regla | Identificador y fuente | Adjunta a | Condición verificable |
|---|---|---|---|
| CON-004 | Declarada por el stakeholder; EmployeeId = `sAMAccountName` | UC-004 | El campo escrito coincide con el login de red de la sesión |
| CON-005 | Declarada; día sin salida se exporta vacío | UC-004 | ClockOut y HoursWorked vacíos, fila presente |
| CON-006 | Declarada; especificación del CSV | UC-004 | Ocho columnas en orden fijo, formatos de fecha, hora y horas decimales |
| CON-007 | Declarada; granularidad del par | UC-001, UC-004 | Un par por empleado y fecha natural, ninguno cruza medianoche |
| CON-008 | Declarada; régimen de correcciones | UC-005 | Original conservado, autor, cuándo, valor anterior y motivo |
| CON-009 | Declarada; invariante de destacada | UC-009, UC-010 | Como máximo una destacada, nunca automática |
| CON-010 | Declarada; lista cerrada de cuatro valores | UC-011, UC-012 | Solo Full-time, Part-time, Contractor, Intern; no configurables |
| CON-011 | Declarada; categoría descriptiva | UC-004, UC-011 | No manda en acceso; vacía se muestra en blanco, sin valor por defecto |
| CON-013 | Declarada; sin información personal privada | UC-011, UC-012 | Solo datos corporativos |
| CON-026 | Declarada; dos niveles de grupo de AD | Todos los de gestión | Grupo HR gestiona; el resto lee |

Una regla que el stakeholder no fijó habría sido una decisión de negocio inventada dentro de la capa que esta disciplina modelaría si estuviera activa. La lista cerrada de auditoría de NFR-003 es la suya exacta —publicar, editar, despublicar, cambiar categoría, corregir/insertar fichaje, con valor anterior y motivo solo en la corrección—, destacar figura expresamente como no auditado sin marca de derivación pendiente, y la decisión está escrita en el texto del artefacto, verificada en Functionality y no en un registro de cierre.

#### Defectos del hito ajenos a esta lente — citados, no re-emitidos

Cinco hallazgos abiertos tienen portador y lente propios: `Use-Case Model#F2` (Mayor, cobertura de especificación 1 de 12), `Use-Case Model#F3` (Menor, identificador `NPR-003`), `Supplementary Specification#F2` (Menor, aristas del SAD copiadas), `Development Case#F3` (Mayor, disparadores apoyados en un cero de CR inexistente) y `Risk List#F2` (Mayor, retiro de R001 sin la evidencia que lo retira). Ninguno es un defecto de modelado de negocio y ninguno se resuelve activando Business Modeling. La severidad es del criterio y el criterio ya se aplicó una vez: re-emitirlos desde aquí contaría el mismo defecto dos veces con dos propietarios, y el segundo propietario no podría cerrarlo.

```plantuml
@startuml BR_LCA_LedgerAttribution
title Atribucion del ledger de la convocatoria LCA — que hallazgo pertenece a que lente y por que ninguno es de negocio
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Hallazgos abiertos de la lente tecnica — citados, no re-emitidos" #F8CECC {
  class "Use-Case Model#F2" as T1 {
    criterio : exit-criterion-unmet · Mayor
    materia : cobertura de especificacion 1 de 12
    lente de negocio : no lo porta ni lo cierra
  }
  class "Use-Case Model#F3" as T2 {
    criterio : contained-defect · Menor
    materia : NPR-003 no pertenece a ninguna familia
    lente de negocio : identificador, no modelado
  }
  class "Supplementary Specification#F2" as T3 {
    criterio : trace-copied · Menor
    materia : aristas del SAD copiadas en un diagrama
    lente de negocio : arista, no regla de negocio
  }
}

package "Hallazgo que si toca dos reglas declaradas" #FFF2CC {
  class "Design Model#F1 y Issue #6" as D1 {
    materia : CON-007 frente a CON-008
    dos reglas declaradas en tension
    resolucion : mecanismo tecnico que el Architect ratifica
    lente de negocio : verifica que existe camino de
    resolucion, no adjudica la forma del dato
  }
}

package "Hallazgos propios de la lente de negocio" #D5E8D4 {
  class "Critico" as B1 {
    cuenta : 0
    ninguna contradiccion en lo declarado
    exige decision del stakeholder
  }
  class "Mayor" as B2 {
    cuenta : 0
    ningun rol construye sobre un modelado
    de negocio inexistente
  }
  class "Menor" as B3 {
    cuenta : 0
    ninguna regla sin fuente, sin adjuncion
    o sin condicion verificable
  }
}

package "Regla de atribucion aplicada" #EEEEEE {
  class "Un defecto, una lente, un propietario" as R {
    re-emitir desde aqui un defecto ajeno
    lo contaria dos veces con dos duenos
    y el segundo dueno no podria cerrarlo
  }
  class "Cero no es abstencion" as R2 {
    se auditaron 10 reglas, 13 aristas FR a UC,
    4 interesados, 3 objetivos y 5 Peticiones
    de Cambio antes de firmar el cero
  }
}

T1 -[hidden]- T2
T2 -[hidden]- T3
B1 -[hidden]- B2
B2 -[hidden]- B3
D1 ..> R : su forma de dato no es de esta lente
R --> R2
T3 ..> B3 : retirado del inventario propio

note bottom of D1
  La tension es real y esta declarada, pero su resolucion
  es una decision de forma del dato: indice unico parcial
  sobre filas vivas o valor corregido sin fila nueva. La
  ratifica el Software Architect en Issue #6. Esta lente
  confirma que el camino existe; no elige el mecanismo.
end note
note bottom of R2
  El cero de esta lente es una medicion con metodo, no la
  ausencia de medicion: cada clase del inventario tiene su
  recuento y cada ausencia su sustituto verificado.
end note
@enduml
```

#### Development Case

Sin hallazgo desde esta lente. El veredicto «Business Modeling INACTIVA» resiste la auditoría en su doble dirección: la conclusión es correcta y el fundamento que esta convocatoria publica también — el no-disparo del Glosario se apoya en la condición §5.2 real y la atribución a CON-033 ha desaparecido, que es lo que `Development Case#F2` exigía. La re-evaluación de disparadores sí tiene un defecto de premisa —el cero de CR que `Development Case#F3` registra— pero su conclusión, cero de seis, es la que esta lente alcanzaría por su cuenta y ninguna Petición de Cambio de la convocatoria re-dispara la disciplina.

#### Vision

Sin hallazgo desde esta lente. Los tres objetivos de negocio llegan cuantificados —BG-001 con su 50 %, BG-002 con su 100 %, BG-003 con el 80 % sobre 200 empleados— y ninguno conserva un marcador de supuesto que haya sobrevivido a su propia respuesta: la línea base de BG-001 tiene la decisión escrita en Problem Statement y en Assumptions and Dependencies —medición fuera del proyecto, una vez entregado, como verificación retrospectiva— y la frase que situaba la captura en el arranque no figura en ninguna línea. La tabla Features no publica columna de volatilidad propia y remite a la columna única del Use-Case Model, de modo que el documento que el patrocinador lee para confirmar la frontera no da una segunda respuesta a una pregunta que el modelo de casos de uso ya responde.

#### Use-Case Model

Sin hallazgo desde esta lente. Cero casos de uso de negocio, cero trabajadores, cero entidades, cero realizaciones — y esa ausencia es el estado correcto, no el defecto que esta lente persigue. El puente está íntegro: la tabla Traceability publica doce filas `Refines`, una por caso de uso, cada una con su requisito declarado en `Traces From`; los trece requisitos tienen camino y ningún caso de uso queda sin origen. FR-001 y FR-013 convergen en UC-001, que es la forma correcta de modelar dos requisitos sobre el mismo proceso —una acción, una cola, una entidad— sin abrir un caso de uso de sincronización. Las dos ausencias estructurales tienen sustituto declarado: los actores no derivan de trabajadores de negocio porque el modelo de autorización completo son dos niveles de grupo de AD (CON-026), y la categoría del trabajador no deriva de una entidad de negocio porque ya está fijada como lista cerrada de cuatro valores (CON-010) sobre una tabla local de dos columnas (CON-012).

Los dos defectos abiertos del artefacto —`#F2` de cobertura y `#F3` del identificador `NPR-003`— son de la lente técnica y de su propietario. Esta lente no los re-emite ni los cierra.

#### Supplementary Specification

Sin hallazgo desde esta lente. La lista cerrada de auditoría de NFR-003 se corresponde exactamente con lo que el stakeholder fijó, verificada en el texto de Functionality y no en un registro de cierre, y destacar figura como no auditado por decisión suya, sin marca de derivación pendiente porque la derivación fue declinada. Las diez reglas declaradas pasan las cuatro propiedades de auditabilidad (arriba). El `#F2` de este artefacto —aristas del SAD copiadas en un diagrama de remisión— es de la lente técnica: es un defecto de trazabilidad, no de regla de negocio.

#### Change Request

Sin hallazgo desde esta lente. Las cinco Peticiones de Cambio abiertas se leyeron por su contenido, que es lo que la condición de re-disparo exige —no por su recuento—: la Issue #6 decide la forma del dato entre CON-007 y CON-008, ambas reglas declaradas; la #7 la forma del rastro por fichaje contra NFR-003; la #8 la provisión de base de pruebas; la #9 el EmployeeId sin caída a `Identity.Name`; la #10 la escritura del tag de línea base. Ninguna introduce rediseño de proceso, ninguna deja una decisión de negocio sin resolver y ninguna amplía alcance hacia vocabulario de dominio que exigiera definiciones validadas. El veredicto §4 no se mueve.

#### Riesgos leídos desde la lente de negocio

R001 —atributos LDAP no rellenos de forma consistente en las tres oficinas— es el único riesgo con contenido de negocio de esta disciplina: afecta a la calidad del dato de directorio que el portal lee, no a un modelado de negocio inexistente. Su tratamiento está anclado en la concesión previa de la patrocinadora (CON-032) y su retiro exige la validación contra el AD real, que hacen Infraestructura con RRHH antes del cierre de Elaboration (CON-027), fuera del trabajo planificable del equipo; el `Risk List#F2` de la lente de gestión registra precisamente que el directorio de sustitución no puede retirarlo. R002 —adopción del fichaje digital— es un resultado de negocio posterior a la entrega y comparte destino con BG-003 y AC-004, medidos fuera del proyecto por STK-002. Ninguno de los dos exige activar Business Modeling: activarla no rellenaría un atributo de AD ni cambiaría un hábito de uso.

#### Glosario — ausencia registrada, no defecto

El Glosario es un artefacto opcional cuya condición de disparo no se cumple: el dominio no usa vocabulario especializado que exija definiciones validadas por el stakeholder. No es una ausencia por omisión ni una prohibición de ninguna regla declarada. Un Glosario de términos comunes sería un objeto sin usuario.

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

**Un defecto nuevo emitido por esta lente: `Risk List#F2`, Menor.** Los dos hallazgos que esta lente dejó abiertos en convocatorias anteriores están cerrados y su cierre se materializa abajo, en Resolutions and Actions. Los tres defectos que impidieron la sanción en la tercera convocatoria pertenecen a la lente técnica: se citan en el veredicto por su efecto sobre los criterios de salida y no se re-emiten aquí.

```plantuml
@startuml MRLCO4_ManagementFindings
title Lente de gestion en la cuarta convocatoria - un defecto nuevo, dos criterios que pasan a MET por medicion
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Medido y conforme - sin hallazgo" #D5E8D4 {
  class "Traceabilidad LCO-2" as V1 {
    arbol : 36 raices, 107 nodos
    SUSPECT : 0 ; UNKNOWN : 0
    NFR-002 hacia COMP-002 : presente
    resultado : MET
  }
  class "Riesgos LCO-3" as V2 {
    cinco riesgos con P x I y banda
    tratamiento con etapa nombrada : 5 de 5
    aceptacion : CON-032, R001 R002 R005
    resultado : MET
  }
  class "Coste y calendario" as V3 {
    caja de tokens : ninguna
    CON-023 : sin tope, el equipo no fija
    fecha proyectada : ninguna
    dos relojes : nunca sumados
    resultado : Pass
  }
  class "Gobierno del cambio LCO-7" as V4 {
    regimen cr:* : operativo
    CR abiertas : 0
    resultado : MET
  }
  class "Criterios de aceptacion LCO-6" as V5 {
    AC-001 a AC-005 : produccion y evidencia
    AC-004 y BG-003 : fuera del proyecto, STK-002
    resultado : MET
  }
  class "Conformidad del Development Case" as V6 {
    roles : 26 sin redefinir
    propiedad CORE : intacta
    universo : CORE y seis opcionales
    resultado : Pass
  }
}

package "Defecto nuevo de esta lente - 1" #FFF2CC {
  class "Risk List#F2" as N1 {
    criterio : contained-defect
    severidad : Menor
    defecto : R003 cita el Plan de Pruebas,
    artefacto que el DC declara no disparado
    portador : Risk Mitigation and Contingency
    propietario : Project Manager
    retiene el hito : no
  }
}

V1 -[hidden]- V2
V2 -[hidden]- V3
V3 -[hidden]- V4
V4 -[hidden]- V5
V5 -[hidden]- V6

N1 ..> V2 : no mueve LCO-3

note bottom of N1
  El tratamiento de R003 es correcto y su etapa existe:
  lo que falla es a que artefacto apunta la cita. El
  escenario ya esta cubierto por los insumos de prueba
  de Elaboration del Test Evaluation Summary.
end note
note bottom of V1
  NFR-002 es lo que la tercera convocatoria no podia
  imprimir en el arbol: ahora se imprime, y por eso
  LCO-2 y LCO-8 pasan de NO MET a MET.
end note
@enduml
```

#### Risk List

Un defecto nuevo, Menor. El registro sostiene LCO-3.

`#F2` (Menor, `contained-defect`) — **abierto**. La mitigación de R003 apoya su etapa nombrada en un artefacto que la selección del proyecto excluye en todas las fases: declara que «la cobertura de la fase Test de Inception (Test Manager — Plan de Pruebas) ya nombra el escenario», mientras el Development Case audita el disparador del Plan de Pruebas como no disparado — sin entrega formal, sin auditoría regulatoria, sin reporte contractual — y el artefacto no figura en el proyecto. El defecto es de cita, no de tratamiento: el escenario sí está nombrado en Inception, por los insumos de prueba de Elaboration del Test Evaluation Summary, que detallan UC-001 con sus flujos A1, A2 y A3 y sitúan R003 en el A1. La sustancia de la mitigación es correcta y verificable. Lo que falla es que el registro apunta a su lector —el Test Manager y el Test Designer de Elaboration, que leen este tratamiento como su work order— hacia un artefacto que no se va a producir, o que creerá que debe producirlo contra la selección declarada.

**Remediación.** Sustituir la cita por los insumos de prueba de Elaboration del Test Evaluation Summary, que ya nombran el escenario, y retirar toda referencia al Plan de Pruebas. Mantener intactas las dos etapas correctas: el Test Designer diseña los casos del flujo A1 sobre Chrome y Edge actuales con la red real cortada, y la Prueba de Concepto Arquitectónica de Elaboration es el primer banco de ensayo si su disparador salta. No se corrige produciendo el Plan de Pruebas — se corrige citando el artefacto que ya cubre el escenario.

**Propietario.** Project Manager. No retiene el hito: ningún rol construye hoy sobre la cita y ningún criterio de salida depende de ella.

Lo que el registro sostiene sin hallazgo:

- **Puntuación.** Cinco riesgos, cada uno con probabilidad, impacto y la banda que su producto manda, sin escala propia: R001 9 Significativa, R002 6 Moderada, R003 8 Moderada, R004 6 Moderada, R005 12 Significativa. Ninguna magnitud es elegida; todas son el producto declarado.
- **Aceptación.** Anclada donde corresponde — R001, R002 y R005 en la concesión previa de la patrocinadora (CON-032) — sin invocar esa concesión para recortar ni aplazar alcance declarado. R003 se evita y R004 se transfiere a STK-001, de modo que ninguno de los dos requiere aceptación.
- **Estructura del tratamiento.** En Inception ningún riesgo puede bajar de banda: no hay producto ni prototipo en la fase que retire la causa de ninguno. Lo que esta puerta juzga es la estructura, y los cinco la tienen — mitigación con etapa que el proceso ejecuta, evitación con etapa nombrada, o transferencia con propietario. `#F2` es precisamente el único punto donde esa regla falla, y falla en la cita, no en la estrategia.
- **Transferencia de R004.** Ninguna captura dentro del proyecto, propietario STK-001, magnitud recalculada y coherente con R002 y R005. La arista R004 → BG-001 se mantiene y apunta al objetivo que la comprobación retrospectiva verifica.

```plantuml
@startmindmap
title Tratamiento de riesgos en Inception - estructura, no tendencia
skinparam shadowing false

* Registro vigente\ncinco riesgos, cinco tratamientos
** Aceptar (CON-032)
*** R001 Integracion AD\nP3 x I3 = 9 Significativa
**** evita : Software Architect valida LDAP\ncontra el directorio de pruebas en Elaboration
**** transferencia : no ; la acepta STK-001
*** R002 Adopcion del fichaje\nP3 x I2 = 6 Moderada
**** evita : campana de STK-001, no trabajo del equipo
**** medida : fuera del proyecto, STK-002
*** R005 Cola humana\nP4 x I3 = 12 Significativa
**** evita : no se evita, es estructural del proceso
**** remedio declarado : otra iteracion (CON-032)
** Evitar
*** R003 Mecanismo de reintento\nP2 x I4 = 8 Moderada
**** etapa : Test Designer, casos del flujo A1\nsobre Chrome y Edge con red real cortada
**** banco de ensayo : PoC de Elaboration
** Transferir
*** R004 Linea base de BG-001\nP3 x I2 = 6 Moderada
**** a : STK-001
**** captura dentro del proyecto : ninguna

left side
** Retirados, no aplicables
*** rotacion y competencias del equipo
**** no hay personas que asignar, formar o retener
*** moral y fatiga del equipo
**** no hay grupo humano con moral que descienda
*** curva de aprendizaje de la pila
**** los roles ejecutan con el conocimiento disponible
** Nombrados y cerrados por su cadena causal
*** disponibilidad de Keycloak y AD
**** CON-032 las excluye ; su cola es R005
*** duplicados por reintentos concurrentes
**** la idempotencia es el mecanismo, no el riesgo
*** huecos del directorio
**** el hueco es R001, la conducta esta fijada
@endmindmap
```

#### Vision

Aprobado por esta lente. Ningún defecto nuevo y ningún hallazgo propio reabierto.

- **Alcance y objetivos.** Trece requisitos declarados, tres objetivos de negocio y cinco criterios de aceptación figuran con su identificador. Las once exclusiones se publican verbatim y se respetan: los tres artefactos que podrían haberlas invadido — autoservicio de correcciones, archivo histórico de noticias, sincronización del dato del empleado — declaran su exclusión en lugar de rodearla. Ninguna funcionalidad no declarada aparece en el artefacto que el patrocinador lee para confirmar la frontera.
- **Línea base de BG-001.** La decisión del stakeholder está escrita en Problem Statement y en Assumptions and Dependencies, en los mismos términos en las dos secciones: medición fuera del proyecto, una vez entregado, como verificación retrospectiva. No queda marcador de supuesto que haya sobrevivido a su respuesta ni frase que sitúe la captura dentro del proyecto. Es exactamente la corrección que esta lente exigió en su `#F1`.
- **Volatilidad.** La tabla Features no publica columna propia: remite a la columna única del Use-Case Model y nombra el UC que realiza cada función. El documento que el patrocinador lee para confirmar el alcance no da una segunda respuesta a una pregunta que el modelo de casos de uso ya responde.
- **Document Control.** Declara Iteración 4, estado pendiente de esta convocatoria, hito LCO. Al día.

#### Iteration Plan

Aprobado por esta lente. Ningún defecto nuevo.

- **Criterios de aceptación.** La tabla de cobertura asigna producción y evidencia a los cinco, y separa correctamente los que quedan fuera del ciclo de vida: AC-004 y BG-003 no son compuerta de ningún hito, los mide STK-002 con Infraestructura fuera del proyecto, y el hito PR se cierra sin esperar la ventana de tres meses. BG-001 se comprueba como verificación retrospectiva del stakeholder. Es la corrección de mi `#F1` y se sostiene en el texto.
- **Coste y calendario.** Nueve iteraciones y cuatro puertas humanas, sin fecha de arranque, sin duración por tramo y sin fecha de fin proyectada. Ninguna caja de tokens: CON-023 declara que no hay presupuesto ni tope y el equipo no ha fijado ninguno. Los dos relojes — tiempo de agente y días de cola humana — se mantienen separados y no se suman en ninguna línea. La cuarta iteración de Inception no es un desvío: es la contingencia declarada de R005 y el remedio que CON-032 nombra para un hito que se retrasa.
- **Criterios de salida propios de It-4.** Los seis que el plan se fija coinciden con las correcciones ordenadas y con esta convocatoria. Ninguno rebaja un criterio del hito para hacerlo pasar.
- **Lo que el plan no nombra y no debe nombrar.** Los hallazgos de esta convocatoria y el Iteration Assessment llegan al plan en el punto de evaluación posterior, por diseño del proceso. Su ausencia no es defecto.

#### Iteration Assessment

Aprobado por esta lente y fuera de su alcance de evaluación. El artefacto se escribe en el punto de evaluación posterior a esta revisión: no puede describir la iteración que esta lente está juzgando, y su estado actual no es una señal sobre el resultado. No se registra hallazgo por su contenido ni por su fecha. Lo que esta lente juzga son los objetivos de la iteración contra la evidencia de cada uno, y esa evidencia está en los artefactos y en el estado medido, arriba.

#### Development Case

Aprobado con cambios. Un Menor abierto, ajeno a esta lente.

- **Conformidad con la línea base.** 26 roles sin redefinir, propiedad primaria de los artefactos CORE intacta, ningún artefacto fuera del universo CORE más opcionales, ninguna fusión de roles, ninguna disciplina activa declarada inactiva sin su condición. Las intensidades se declaran por matriz canónica sin desviaciones y Business Modeling figura INACTIVA con su veredicto declarado. Cero hallazgos `dc-baseline`.
- **Disparadores opcionales.** Los seis veredictos no disparados se comprobaron uno a uno contra su condición y contra los hechos del proyecto, y ninguno sobre-dispara ni sub-dispara. El Modelo de Datos se sostiene sobre las cuatro familias reales con cinco entidades, bajo el umbral de diez, y sobre la ausencia de migración (CON-029). El Prototipo de UI no dispara porque CON-030 fija la capa visual. El Plan de Pruebas no dispara porque no hay entrega formal ni régimen externo de cumplimiento. El Modelo de Despliegue y la Prueba de Concepto están sujetos a fase y se re-evalúan en Elaboration.
- `Development Case#F2` (Menor, `contained-defect`) pertenece a la lente técnica, que lo mantiene abierto con el Process Engineer como propietario. Esta lente no lo re-emite ni lo cierra. Su veredicto — el Glosario no dispara — coincide con el que esta lente alcanzaría por la condición real: el dominio no usa vocabulario especializado.
- El `#F2` de esta lente sobre el Risk List **no** es el mismo defecto: aquel es el fundamento del Glosario, éste la cita al Plan de Pruebas dentro de la mitigación de R003. Dos portadores distintos, dos propietarios distintos.

#### Change Request

Aprobado por esta lente. El ledger está operativo con el régimen `cr:*` y su estado vivo en las etiquetas del tracker: una única entrada histórica —la Issue #2, cerrada con `cr:complete`— y cero Peticiones de Cambio abiertas hacia un artefacto. La sección Decisions and Status publica ese hecho y coincide con lo que publica el Test Evaluation Summary de esta misma puerta, de modo que las dos fuentes de LCO-7 no discrepan. Ninguno de los hallazgos de esta convocatoria abrió una CR: los cuatro son correcciones de contenido que su propietario ya posee y ninguno amplía alcance declarado ni exige decisión del stakeholder.

#### Software Architecture Document

Aprobado por esta lente, que cita el cierre de la lente técnica en lugar de re-emitirlo. Los dos defectos que la tercera convocatoria dejó abiertos están corregidos y verificados en esta convocatoria:

- `Software Architecture Document#F4` (Mayor, `trace-gap`) — cerrado. La fila de COMP-002 cita NFR-002 en `Traces From` con `Derives` y la medición descendente sobre NFR-002 devuelve `NFR-002 → COMP-002`. Las tres NFR declaradas tienen ahora componente: NFR-001 y NFR-002 sobre COMP-002, NFR-003 sobre COMP-006. Es lo que hace pasar LCO-2 y LCO-8 a MET.
- `Software Architecture Document#F5` (Menor, `contained-defect`) — cerrado. Architectural Representation no publica cifra de versión propia y declara el Document Control como dueño único del campo.

Esta lente no re-emite ninguno de los dos ni los da por cerrados: los cerró la lente que los emitió. Aquí se verifica su efecto sobre los criterios de salida, que es el trabajo de esta lente.

#### Test Evaluation Summary

Aprobado con cambios. Un Menor abierto, ajeno a esta lente; el Mayor que movía LCO-8 está cerrado.

- `Test Evaluation Summary#F4` (Mayor, `consumed-defect`) — cerrado por la lente técnica y verificado en esta pasada. La evidencia SCM ya coincide con el estado medido y con el Change Request de la misma puerta: el tracker contiene la Issue #2 cerrada con `cr:complete` y cero abiertas. Era el defecto que impedía leer LCO-7 y LCO-8 en MET.
- `Test Evaluation Summary#F5` (Menor, `contained-defect`) pertenece a la lente técnica y sigue abierto con el Test Manager como propietario. Esta lente no lo re-emite ni lo cierra. No retiene el hito.
- **Verificabilidad de los requisitos.** Las tres familias están separadas — 13 FR, 3 NFR, 5 AC: 16 requisitos declarados, 21 objetos exigibles — y cada objeto tiene fase y método de verificación. AC-004 y BG-003 figuran correctamente como resultado de negocio posterior, medido por STK-002 fuera del proyecto. La cobertura es coherente con la de la tabla del Iteration Plan.
- **Cifras de esfuerzo.** Ninguna. La acotación porcentual que el artefacto traía en It-1 no reapareció, de modo que el artefacto no publica una cifra de esfuerzo que el proyecto no puede producir.

#### Use-Case Model, Supplementary Specification

Aprobados por esta lente; ninguno porta defecto nuevo ni reabre un hallazgo propio.

- **Use-Case Model.** Doce casos de uso, cada uno con su requisito declarado y su fila `Refines`; ninguna fila huérfana y ningún UC sin origen declarado. Los mecanismos transversales quedan fuera del modelo: autenticación y auditoría en la Especificación Complementaria, y FR-013 como flujo A1 de UC-001 en lugar de un caso de uso de sincronización. La columna de volatilidad es única y coherente.
- **Supplementary Specification.** La lista cerrada de auditoría de NFR-003 coincide exactamente con lo que el stakeholder fijó — publicar, editar, despublicar, cambiar la categoría del trabajador y corregir/insertar un fichaje, con valor anterior y motivo solo en la corrección — y destacar figura expresamente como no auditado, sin marca de derivación pendiente. La orden prioritaria del stakeholder de retirar la auditoría del destacado está ejecutada en el texto, verificada en Functionality.

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Ledger consolidado del hito

Ledger copiado de `read_artifact_findings` sobre los once artefactos persistidos en esta convocatoria. Un finding está abierto mientras no lleve objeto de resolución. Cero Críticos, cero Mayores y tres Menores abiertos al cierre.

```plantuml
@startuml PortalLCO4_ConsolidatedLedger
title Ledger consolidado del hito LCO - cuarta convocatoria: cero abiertos de severidad retenedora
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "ABIERTO al cierre de REV-04 - 3 Menores, 3 propietarios" #FFF2CC {
  class "Test Evaluation Summary#F5" as M1 {
    lente : Reviewer
    criterio : contained-defect ; severidad : Menor
    defecto : clausula de estado presente en la senal de build
    propietario : Test Manager
    consumidor : ninguno
  }
  class "Development Case#F2" as M2 {
    lente : Reviewer
    criterio : contained-defect ; severidad : Menor
    defecto : veredicto del Glosario apoyado en CON-033
    propietario : Process Engineer
    consumidor : ninguno
  }
  class "Risk List#F2" as M3 {
    lente : Management Reviewer
    criterio : contained-defect ; severidad : Menor
    defecto : mitigacion de R003 cita el Plan de Pruebas
    propietario : Project Manager
    consumidor : ninguno
  }
}

package "CERRADOS en REV-04 - 3 de 3 heredados de REV-03" #D5E8D4 {
  class "Software Architecture Document#F4" as C1 {
    lente : Reviewer ; criterio : trace-gap ; Mayor
    verificado : fila de COMP-002 y arbol NFR-002 hacia COMP-002
    resultado : Resolved
  }
  class "Test Evaluation Summary#F4" as C2 {
    lente : Reviewer ; criterio : consumed-defect ; Mayor
    verificado : tracker y build medidos, cotejados con Change Request
    resultado : Resolved
  }
  class "Software Architecture Document#F5" as C3 {
    lente : Reviewer ; criterio : contained-defect ; Menor
    verificado : Architectural Representation sin cifra de version
    resultado : Resolved
  }
}

package "Lentes ejecutadas en esta convocatoria" #DAE8FC {
  class "Reviewer - tecnica" as L1 {
    hallazgos : 0 Critico, 0 Mayor, 2 Menor
    disposicion : APROBADO CON CAMBIOS
  }
  class "Business Reviewer - negocio" as L2 {
    hallazgos : 0
    dictamen : BR-OK-INACTIVE
  }
  class "Management Reviewer - autoridad" as L3 {
    hallazgos : 0 Critico, 0 Mayor, 1 Menor
    veredicto : Go ; sancion GRANTED
  }
}

package "Criterios de salida adjudicados" #D5E8D4 {
  class "MET - 8 de 8" as K1 {
    LCO-1 alcance y objetivos
    LCO-2 trazabilidad
    LCO-3 riesgos
    LCO-4 plan de fases
    LCO-5 arquitectura candidata
    LCO-6 aceptacion verificable
    LCO-7 gobierno del cambio
    LCO-8 linea base sin Mayores
  }
}

M1 -[hidden]- M2
M2 -[hidden]- M3
C1 -[hidden]- C2
C2 -[hidden]- C3
L1 -[hidden]- L2
L2 -[hidden]- L3

C1 --> K1 : mueve LCO-2 y LCO-8 a MET
C2 --> K1
L3 --> K1

note bottom of M1
  Los tres Menores comparten forma y ninguno tiene
  consumidor: su correccion no mueve ningun criterio
  de salida ni requiere decision del stakeholder.
end note
@enduml
```

| # | Hallazgo | Lente emisora | Criterio | Severidad | Propietario | Plazo | Efecto sobre la puerta |
|---|---|---|---|---|---|---|---|
| 1 | `Test Evaluation Summary#F5` | Reviewer | `contained-defect` | Menor | Test Manager | Siguiente turno del propietario, dentro de Elaboration | Ninguno — no retiene el hito |
| 2 | `Development Case#F2` | Reviewer | `contained-defect` | Menor | Process Engineer | Siguiente turno del propietario, dentro de Elaboration | Ninguno — no retiene el hito |
| 3 | `Risk List#F2` | Management Reviewer | `contained-defect` | Menor | Project Manager | Siguiente turno del propietario, dentro de Elaboration | Ninguno — no retiene el hito |

**Hallazgos cerrados en esta convocatoria.** `Software Architecture Document#F4` (Mayor, `trace-gap`), `Test Evaluation Summary#F4` (Mayor, `consumed-defect`) y `Software Architecture Document#F5` (Menor, `contained-defect`), los tres con resolución emitida por la lente que los registró. Ninguno se cerró por orden recibida, por decisión del CCB ni por el paso de la iteración: cada cierre se apoya en una lectura del artefacto corregido y en una medición repetida en esta convocatoria.

**Un defecto no es una remediación.** Los tres Menores citados son obligaciones de corrección de sus propietarios y no abren Petición de Cambio: ninguno amplía, recorta ni aplaza alcance declarado, y ninguno requiere una decisión del stakeholder. Coincide con el ledger del Change Control Manager, que en esta convocatoria registra cero CR abiertas hacia un artefacto.

#### Conflictos entre lentes resueltos en esta consolidación

**Conflicto 1 — la atribución de los tres Menores al cierre.** Las lentes técnica y de autoridad coinciden en el universo —dos Menores de la lente técnica más uno de la lente de gestión—, pero la lente de negocio afirmó en su Disposición que «los tres Menores abiertos del hito pertenecen a la lente técnica». Es una afirmación de atribución, no de severidad, y es incorrecta contra el ledger: `Risk List#F2` lo registró la lente de gestión y su propietario es el Project Manager. **Resolución:** la consolidación se ancla al ledger, que atribuye dos Menores a la lente técnica y uno a la de gestión; cada propietario figura en la tabla de arriba y ninguno queda duplicado. La afirmación de la lente de negocio no se propaga al veredicto y no se convierte en hallazgo: no describe un defecto de artefacto y ningún rol construye sobre ella.

**Conflicto 2 — la lente técnica y la de gestión declaran disposiciones distintas sobre los mismos artefactos.** La lente técnica deja `Test Evaluation Summary#F5` y `Development Case#F2` abiertos y considera aprobados por esta lente el SAD y el Use-Case Model; la lente de gestión no re-emite ni cierra ninguno de los dos y declara en cambio abierto uno propio, `Risk List#F2`. **Resolución:** no hay conflicto de contenido sino de competencia. Cada hallazgo pertenece a la lente que lo emitió y solo ella lo cierra; la consolidación no adjudica a una lente el defecto de otra. El recuento del hito suma las tres aportaciones sin fusionarlas.

**Conflicto 3 — REV-03 declaraba dos criterios en NO MET y REV-04 los declara en MET.** No es una relectura del criterio: LCO-2 y LCO-8 estaban en NO MET por dos Mayores concretos, y esta convocatoria mide que ambos están cerrados y que la arista NFR-002 → COMP-002 se imprime en el árbol. **Resolución:** el cambio de adjudicación se sostiene en un cierre verificado en el artefacto y en el grafo, no en la desaparición del defecto por el paso de la iteración. Es el único movimiento de NO MET a MET de esta puerta y afecta a dos de los ocho criterios.

**Conflicto 4 — la lente de negocio no emitió hallazgos en ninguna de las cuatro convocatorias.** No es abstención ni lente inactiva: re-auditó los cuatro criterios de §4 del Development Case contra el alcance declarado, verificó el puente negocio→sistema con trece FR y doce filas `Refines`, y comprobó en el texto de la Especificación Complementaria que la lista cerrada de auditoría es la del stakeholder. **Resolución:** cuenta como lente ejecutada con cero hallazgos y sin condición; no se le atribuye aprobación ni desaprobación de los defectos de las otras lentes, que declara expresamente ajenos.

#### Ausencias registradas sin convertirlas en hallazgo

| Ausencia | Por qué no es hallazgo | Dónde queda registrada |
|---|---|---|
| `Iteration Assessment` en plantilla | Se escribe en el punto de evaluación posterior a esta revisión, por diseño del proceso | Ninguna acción |
| `Iteration Plan` no nombra los hallazgos de It-4 | Llegan al plan en el punto de evaluación posterior | Ninguna acción |
| `Glossary` no producido | Su condición §5.2 no se cumple — el dominio no usa vocabulario especializado. La prohibición que el Development Case le atribuía a CON-033 es `Development Case#F2` y no convierte la ausencia en defecto | Development Case, disparadores opcionales |
| `Data Model`, `Deployment Model`, `Architectural Proof-of-Concept`, `User-Interface Prototype` y `Test Plan` no producidos | Los seis disparadores se auditaron contra su condición; ninguno salta en Inception y los sujetos a fase se re-evalúan en Elaboration | Development Case, disparadores opcionales |
| Sin código de producto ni línea base etiquetada | Inception no produce código; no hay nada que integrar ni que revisar por la lente de código | Document Control, participación |

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

#### Defectos del código revisado

Siete defectos, ninguno Crítico: ningún defecto de esta lente exige una decisión del stakeholder ni reabre alcance u objetivos. Los siete están en el ledger del Implementation Model con su `findingKey`, su criterio y su propietario.

| # | Criterio | Sev. | PR | Ubicación | Defecto |
|---|---|---|---|---|---|
| F1 | `design-divergence` | Mayor | #3 | `FichajeService.CorregirOInsertar` + `uq_fichajes_par_empleado_dia` | La corrección de un extremo existente no puede completarse: la fila sustituta que exige CON-008 es rechazada por el índice único que impone CON-007. Toda corrección cae; sólo el inserto puro funciona. El comentario «PUNTO DE REWORK» no es la marca `[DEFERRED]` que el proceso admite, y la prueba consagra el fallo como conducta esperada |
| F2 | `consumed-defect` | Mayor | #3 | `FichajeService.CorregirOInsertar` → `InsertarCorreccion(..., idsEscritos[0], ...)` | El inserto del par escribe dos filas en TBL-001 y una sola en `rastro_correcciones`: la salida insertada queda sin rastro propio, contra NFR-003 y contra la forma de TBL-002. El comentario del método afirma lo contrario de lo que el código hace |
| F3 | `contained-defect` | Menor | #3 | `BddPruebas.HayBase()` en las pruebas de integración | Sin `PORTAL_PG_CONN` las pruebas salen por `return` y la ejecución se registra en verde sin haber afirmado nada |
| F4 | `untested-delivery` | Mayor | #4 | `src/Portal/Program.cs` + `IdentidadWhiteBoxTests.ContextoDe` | El host no instala middleware OIDC: `Emisor`/`ClientId` se validan y nadie los consume, `ClientSecret` ni se valida, y ningún camino del producto alcanza `ContextoIdentidad`. Las pruebas se aprueban sobre un principal fabricado dentro de la prueba |
| F5 | `consumed-defect` | Mayor | #4 | `LdapLector` registrado `AddSingleton` | Una `LdapConnection` perezosa compartida durante toda la vida del proceso, sin seguridad de hilos, sirviendo a 200 empleados en horario ampliado (NFR-002) |
| F6 | `consumed-defect` | Mayor | #4 | `ContextoIdentidad.RequiereSAM` | Cae a `user.Identity?.Name` cuando falta el claim `sAMAccountName`, escribiendo en el CSV un EmployeeId distinto del declarado en CON-004, en vez de exponer la carencia |
| F7 | `contained-defect` | Menor | #3, #4 | `src/Portal.Identidad/*`, cuatro archivos de `tests/Portal.Tests` | Las dos ramas publican el mismo subsistema COMP-005: el segundo merge deja de ser un cambio verificable |

```plantuml
@startuml CR_ElaborationE1_DefectDistribution
title Distribución de defectos — severidad x módulo de la Vista de Implementación (Elaboration E1)
skinparam shadowing false
skinparam classAttributeIconSize 0

package "Severidad (criterio, no sensación)" #EEEEEE {
  class "Mayor — 5\nrework obligatorio antes de consumirse" as MAJ #F8CECC
  class "Menor — 2\ndentro del propio artefacto" as MIN #FFF2CC
  class "Crítico — 0\nninguna decisión del stakeholder" as CRI #D5E8D4
}

package "Módulo donde vive el defecto" #DAE8FC {
  class "COMP-002 Portal.Jornada\nF1 design-divergence\nF2 consumed-defect\nF3 contained-defect" as M2
  class "COMP-005 Portal.Identidad\nF4 untested-delivery\nF5 consumed-defect\nF6 consumed-defect" as M5
  class "Host src/Portal\nF4 untested-delivery\n(Program.cs sin middleware OIDC)" as MH
  class "docs/data-model\nF1 design-divergence\n(uq_fichajes_par_empleado_dia)" as MD
  class "Autoría entre ramas\nF7 contained-defect\n(COMP-005 en dos PR)" as MA
  class "COMP-006 Portal.Auditoria\nsin defecto" as M6 #D5E8D4
  class "CI / Portal.sln\nsin defecto" as MCI #D5E8D4
}

MAJ --> M2
MAJ --> M5
MAJ --> MH
MAJ --> MD
MIN --> M2
MIN --> MA

note bottom of M5
  F4 tiene dos extremos: el contrato INT-001 no se conecta
  al pipeline y la prueba no lo ejerce. Se cuenta una vez.
end note
note bottom of MD
  F1 se cuenta en COMP-002 (el código que no puede completar
  la operación) y en el DDL (el índice que la bloquea):
  un defecto lógico, dos sedes, una sola remediación.
end note
note bottom of M6
  Lo que no tiene defecto también se mide: COMP-006 impone
  ADR-003 y la lista cerrada de NFR-003 dentro del mecanismo.
end note
@enduml
```

**F1 y el límite que no cruzo.** La contradicción entre CON-007 y CON-008 la decide una Petición de Cambio sobre el DDL o el Design Model; no es mía. Lo que sí es mío es que el código no puede presentar UC-005 como entregado mientras la corrección no se complete, y que una prueba verde sobre esa caída no es cobertura: es un aserto sobre un defecto.

**F2 y la lectura de NFR-003.** NFR-003 dice «de cada fichaje que RRHH corrige o inserta». Un inserto completo del par inserta dos fichajes; TBL-002 declara `id_fichaje_corregido NOT NULL` y una fila por fichaje corregido. Quien lee la auditoría directamente de la base no ve la salida insertada. No es interpretación: es la forma del dato contra el requisito.

**F4 y la regla que lo decide todo.** Un test cubre un elemento sólo cuando el producto construye ese elemento y lo llama en el camino que su escenario recorre. `ContextoIdentidad` no está en ningún camino del producto: ningún `HttpContext.User` lo puebla el portal. Las pruebas de identidad miden la clase, que es correcta en sí misma; no miden la entrega, que no existe todavía. Es la diferencia entre un subsistema probado y un subsistema conectado, y este PR entrega el primero sin el segundo.

**Lo que esta lente no hace.** No revisa código sobre un CI rojo: los dos builds están en success y la revisión procedió. No elige severidades por sensación: cada fila cita el criterio que cumple. No emite hallazgo de estilo que `docs/CONTRIBUTING.md` no establezca. No convierte una preferencia de diseño mía en defecto del Implementer.

## Resolutions and Actions
### Reviewer lens
<!-- review: Elaboration I1 -->

**Cerrado en esta convocatoria — dos entradas de esta lente que seguían abiertas al cerrar Inception**

| Hallazgo | Disposición | Evidencia de la corrección |
|---|---|---|
| `Development Case#F2` (Menor, `contained-defect`) | Resuelto | El veredicto del Glosario ya no atribuye a CON-033 prohibición alguna; el no-disparo se sostiene sobre su condición §5.2 real —vocabulario común y términos técnicos definidos en el Work Order— y el diagrama de disparadores declara que ninguna regla declarada altera la evaluación |
| `Test Evaluation Summary#F5` (Menor, `contained-defect`) | Resuelto | La cláusula «la build vigente es» desapareció: las señales SCM se publican como medición fechada —run 48600980629, commit `a2a6fe3e`, 2026-12-10T17:12:54Z, medido en esta convocatoria— más el hecho estable que no envejece |

Ninguna entrada de esta lente queda sin disposición al abrir la convocatoria LCA.

**Acciones ordenadas para la siguiente iteración, en el orden en que deben ejecutarse**

El orden no es de preferencia: cada tramo desbloquea el siguiente.

1. **Decidir la forma del dato de UC-005 — `Design Model#F1`, y con él la Issue #6.** Es el único defecto que bloquea a la vez el diseño, el esquema físico, los dos PR de producto y el cierre de UC-005. El Software Architect ratifica la opción en el Issue #6 —índice único parcial sobre filas vigentes, o valor corregido en TBL-002 sin fila nueva—, la junta levanta el park y el Design Model y el DDL recogen la decisión. Propietarios: Software Architect (ratificación), Designer y Database Designer (artefacto), Change Control Manager (levantar el park).
2. **Cerrar los tres pull requests y las cinco CR abiertas — Issues #7, #8, #9 y #10.** El Implementer remedia F2 (un rastro por fichaje insertado), F6 (sin caída de identidad), F4 (middleware OIDC en el camino del producto) y F5 (ciclo de vida de la conexión LDAP); el Integrator provisiona la instancia vacía de PostgreSQL en el job de test para que la suite ejecute asertos de producto. Solo cuando las CR estén `cr:complete` procede el merge en `iteration/E1`, y solo con `iteration/E1` y `main` en verde procede el tag `baseline-elaboration-E1-v1` (Issue #10).
3. **Ejecutar la prueba de arquitectura — Test Designer y Tester.** Los 26 casos están diseñados y hoy están todos BLOCKED. Es la evidencia que retira o reclasifica R001, R003 y el criterio de salida 4; sin ella la puerta no tiene nada que medir en materia de prueba.
4. **Re-medir y republicar todo estado — `Software Architecture Document#F6`, `#F7`, `#F8`, `Test Evaluation Summary#F6`, `#F7`, `Iteration Plan#F3`, `Development Case#F3`, `Risk List#F2`.** Cada uno de estos ocho artefactos publica hoy una cifra o un veredicto que esta convocatoria no reproduce; en cinco casos el número publicado es el doble, el cero o el contrario del medido. La regla que comparten las correcciones: **un estado se mide en el turno que lo escribe, y lo que no se ha re-ejecutado no se publica en presente**.
5. **Completar la cobertura de especificación y la trazabilidad del diseño — `Use-Case Model#F2` y `Design Model#F2`.** Once especificaciones por publicar, o la declaración del estado real más la retirada de la cita a la «V3» en los tres artefactos que la consumen; y una fila Traceability por cada una de las trece clases declaradas que hoy no la tienen, verificada contra el grafo.
6. **Cerrar los seis Menores en el turno de su propietario — `Software Architecture Document#F9`, `Design Model#F3`, `Use-Case Model#F3`, `Supplementary Specification#F2`, `Test Case#F1` y `Test Case#F2`.** Ninguno retiene el hito; se corrigen después de los Mayores.

**Lo que esta lente no ordena.** Ninguna corrección recorta ni aplaza alcance declarado, y ninguna es una decisión reservada al stakeholder: los diecisiete hallazgos tienen propietario interno y remedio interno. CON-032 fija que si las correcciones consumen más tiempo del que queda a la fase, el remedio declarado es otra iteración — nunca un recorte. El patrón que esta convocatoria muestra no es de diseño: la arquitectura, el modelo de diseño y los casos de prueba son sólidos; lo que falla es la disciplina de publicar estado medido, que es la única cosa que la puerta no puede corregir por su cuenta.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Cierres de esta lente en esta convocatoria: 0.** No hay ningún hallazgo emitido por la lente de negocio con resolución nula —ni en las cuatro convocatorias LCO ni en el hito LCA—, de modo que no hay nada que cerrar y no se ha re-emitido ningún defecto ajeno para tener algo que cerrar. La orden del stakeholder de corregir y cerrar los hallazgos alcanza a los defectos abiertos del hito, que pertenecen a otras lentes y a otros propietarios.

```plantuml
@startuml BR_LCA_Actions
title Registro de acciones de la lente de negocio — cierres propios y defectos ajenos que solo se citan
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Cierres de esta lente en la convocatoria" #D5E8D4 {
  class "Hallazgos propios con resolucion nula" as C1 {
    cuenta : 0 — en las cuatro convocatorias LCO
    ni en el hito LCA
    nada que cerrar, nada que re-emitir
  }
  class "Correcciones encomendadas por esta lente" as C2 {
    cuenta : 0
    ninguna regla sin fuente o sin adjuncion
    ninguna decision de negocio sin resolver
  }
}

package "Abierto en el ledger, ajeno a esta lente" #F8CECC {
  class "Use-Case Model#F2 · Mayor" as A1 {
    propietario : System Analyst
    materia : once especificaciones sin publicar
    consumidores : SAD, Design Model, Test Case
  }
  class "Use-Case Model#F3 · Menor" as A2 {
    propietario : System Analyst
    materia : NPR-003 en la nota de UC-008
  }
  class "Supplementary Specification#F2 · Menor" as A3 {
    propietario : Requirements Specifier
    materia : aristas del SAD copiadas
  }
  class "Development Case#F3 · Mayor" as A4 {
    propietario : Process Engineer
    materia : disparadores sobre cero CR inexistente
  }
  class "Risk List#F2 · Mayor" as A5 {
    propietario : Project Manager
    materia : retiro de R001 sin la evidencia que lo retira
  }
}

package "Lo que esta lente declara para el cierre de fase" #FFF2CC {
  class "Criterio de salida con lectura de negocio" as D1 {
    ninguno depende de esta lente
    el puente negocio a sistema no tiene defecto abierto
    su cierre no esta condicionado por negocio
  }
  class "Re-disparo vigente para Construction" as D2 {
    condicion : CR o expansion de alcance que
    introduzca rediseno de proceso o deje una
    decision de negocio sin resolver
    estado en esta convocatoria : no se cumple
  }
}

C1 -[hidden]- C2
A1 -[hidden]- A2
A2 -[hidden]- A3
A3 -[hidden]- A4
A4 -[hidden]- A5

A1 ..> D1 : se cita, no se duplica
A4 ..> D2 : ninguno de los cinco re-dispara

note bottom of C1
  Un defecto tiene una lente y un propietario. Re-emitir
  desde aqui cualquiera de los cinco lo contaria dos veces
  con dos duenos, y el segundo no podria cerrarlo: el
  manejador rechaza el cierre entre lentes.
end note
note bottom of D2
  La condicion se re-audita en cada convocatoria contra el
  contenido de cada Peticion de Cambio, no contra su recuento.
end note
@enduml
```

#### Hallazgos propios cerrados en esta convocatoria

Ninguno. Esta lente no tenía ninguno abierto al abrir la convocatoria: sus dos hallazgos de Inception quedaron cerrados con resolución emitida por ella misma en su momento, y no ha emitido ninguno nuevo. Cerrar un hallazgo exige la llamada de la lente que lo emitió; escribir «Resolved» aquí sin esa llamada dejaría el estado inconsistente.

#### Hallazgos ajenos que esta lente cita y no cierra

Los cinco hallazgos abiertos del hito figuran en el diagrama con su propietario y su materia. Esta lente no los cierra —solo la lente emisora puede— ni los re-emite —el manejador rechaza el cierre entre lentes y el defecto quedaría contado dos veces con dos dueños, el segundo incapaz de cerrarlo—. Su corrección es trabajo de sus propietarios en el tramo de remediación que el hito ya abrió.

| Hallazgo | Propietario | Cómo lo verifica su lente emisora |
|---|---|---|
| `Use-Case Model#F2` (Mayor) | System Analyst | Las doce especificaciones publicadas en el texto, o la apertura corregida y la cita a la V3 retirada del SAD, del Design Model y del Test Case |
| `Use-Case Model#F3` (Menor) | System Analyst | `NPR-003` sustituido por `NFR-003` y el resto de los diagramas revisado por la misma causa |
| `Supplementary Specification#F2` (Menor) | Requirements Specifier | El diagrama de remisión sin Link Type ni extremo trazado |
| `Development Case#F3` (Mayor) | Process Engineer | Las tres apariciones del cero de CR sustituidas por el estado medido y su efecto real sobre cada disparador |
| `Risk List#F2` (Mayor) | Project Manager | El retiro de R001 apoyado en la validación de CON-027, separado de la conducta frente al hueco que el sustituto sí prueba |

#### Lo que esta lente encomienda para el cierre de fase

Nada que dependa de ella. Ningún criterio de salida del hito tiene lectura de negocio pendiente: el puente negocio→sistema no tiene defecto abierto —trece requisitos con camino, doce filas `Refines`, ningún huérfano—, las diez reglas declaradas son auditables, y la cobertura de modelado de negocio es 0 de 0 con sustituto verificado. El cierre de Elaboration no queda condicionado por esta lente.

#### Condición de re-disparo trasladada a Construction

La disciplina vuelve a tener trabajo si una Petición de Cambio o una expansión de alcance introduce rediseño de proceso, exige validación de vocabulario de dominio, o deja sin resolver una decisión de negocio que hoy llega resuelta. En esta convocatoria la condición no se cumple, medida contra el contenido de las cinco CR abiertas y no contra su recuento. Es una condición viva: una CR de Construction que amplíe alcance la reabre, y el Development Case es el oráculo que los demás roles leen para saberlo.

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

Ningún hallazgo emitido por esta lente tenía resolución nula al abrir esta convocatoria: los dos Mayores que esta lente emitió en convocatorias anteriores fueron cerrados por ella misma al verificar el artefacto corregido. Esta convocatoria no tuvo por tanto cierre propio que materializar, y su trabajo fue medir de nuevo en lugar de comprobar que la lista estuviera tachada.

```plantuml
@startuml MRLCO4_ClosureAndActions
title Cierres verificados por la lente de gestion y acciones que deja abiertas
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADO por esta lente - ledger propio a cero" #D5E8D4 {
  class "Vision#F1 de gestion" as C1 {
    severidad : Mayor ; criterio : consumed-defect
    verificado en : Problem Statement y Assumptions
    decision escrita en dos secciones
    marcador de supuesto : ausente
    estado : Resolved
  }
  class "Risk List#F1 de gestion" as C2 {
    severidad : Mayor ; criterio : consumed-defect
    verificado en : Risk Mitigation y Risk Register
    captura dentro del proyecto : ninguna
    propietario : STK-001
    estado : Resolved
  }
}

package "Abierto al cerrar esta convocatoria - 3 Menores, 3 propietarios" #FFF2CC {
  class "Risk List#F2" as N1 {
    lente : gestion ; severidad : Menor
    defecto : cita al Plan de Pruebas en R003
    propietario : Project Manager
    retiene el hito : no
  }
  class "Test Evaluation Summary#F5" as N2 {
    lente : tecnica ; severidad : Menor
    defecto : clausula de estado presente
    propietario : Test Manager
    retiene el hito : no
  }
  class "Development Case#F2" as N3 {
    lente : tecnica ; severidad : Menor
    defecto : fundamento del Glosario en CON-033
    propietario : Process Engineer
    retiene el hito : no
  }
}

package "Ajena a esta lente - no se re-emite" #EEEEEE {
  class "Los tres defectos de REV-03" as X1 {
    Software Architecture Document#F4 : cerrado
    Software Architecture Document#F5 : cerrado
    Test Evaluation Summary#F4 : cerrado
    emisor : lente tecnica
    esta lente : solo verifica su efecto
  }
}

C1 -[hidden]- C2
N1 -[hidden]- N2
N2 -[hidden]- N3
N3 -[hidden]- X1

note bottom of C1
  Un cierre se sostiene en la lectura del artefacto
  corregido, nunca en la afirmacion de cierre de su
  propietario ni en el paso de la iteracion.
end note
note bottom of N1
  Los tres Menores comparten forma: una cita que
  apunta a un hecho que envejecio o a un artefacto
  que el proyecto no produce. Ninguno tiene consumidor.
end note
@enduml
```

#### Cierres verificados de esta lente

| Hallazgo | Criterio | Cómo se verificó el cierre | Resultado |
|---|---|---|---|
| `Vision#F1` (gestión, Mayor) | `consumed-defect` | La decisión del stakeholder sobre la línea base de BG-001 está escrita en Problem Statement y en Assumptions and Dependencies, en los mismos términos; ningún marcador `[ASSUMPTION]` sobrevive y la frase que situaba la captura en el proyecto no figura en ninguna línea | Resolved |
| `Risk List#F1` (gestión, Mayor) | `consumed-defect` | La mitigación de R004 declara «Ninguna dentro del proyecto», R004 figura transferida a STK-001 con P3×I2=6, no queda planificación de Transición ni el Project Manager como ejecutor, y la arista R004 → BG-001 se mantiene | Resolved |

Los dos se cerraron contra la sección corregida del artefacto, no contra el registro de cierre del propietario. `Risk List#F1` lleva dos ocurrencias: se re-registró una vez bajo su misma clave mientras el defecto persistía y se cerró cuando dejó de existir.

#### Acciones abiertas al cerrar esta convocatoria

| Hallazgo | Lente emisora | Propietario | Acción ordenada | Retiene el hito |
|---|---|---|---|---|
| `Risk List#F2` (Menor, `contained-defect`) | Gestión | Project Manager | Sustituir en la mitigación de R003 la cita al Plan de Pruebas por los insumos de prueba de Elaboration del Test Evaluation Summary, que ya nombran el escenario, y retirar toda referencia a un artefacto que la selección del proyecto excluye en todas las fases | No |
| `Test Evaluation Summary#F5` (Menor, `contained-defect`) | Técnica | Test Manager | Sustituir la cláusula «la build vigente es …» por una medición fechada o por el hecho estable que la sección necesita, y hacer lo mismo con la fila del tracker | No |
| `Development Case#F2` (Menor, `contained-defect`) | Técnica | Process Engineer | Apoyar el veredicto del Glosario en su condición real —el dominio no usa vocabulario especializado— y retirar la atribución a CON-033 | No |

Ninguna de las tres exige una decisión del stakeholder, ninguna amplía, recorta ni aplaza alcance declarado, y ninguna abre Petición de Cambio: son correcciones de contenido que su propietario ya posee. Los tres comparten forma — una cita que apunta a un hecho que envejeció o a un artefacto que el proyecto no produce — y ninguno tiene consumidor: ningún rol construye sobre la parte errónea y ningún criterio de salida depende de ella. Por eso son Menores por el criterio y no por indulgencia, y por eso no retienen la puerta.

#### Lo que esta lente no ordena y no puede ordenar

- **No reabre el alcance ni los objetivos.** El stakeholder los confirmó en esta convocatoria como en las tres anteriores.
- **No ordena corregir el Iteration Plan** por no nombrar los hallazgos de esta iteración: llegan al plan en el punto de evaluación posterior, por diseño del proceso.
- **No ordena producir el Iteration Assessment**: se escribe después de esta revisión.
- **No ordena trabajo para Keycloak ni para Active Directory**: están fuera de este proyecto por CON-020, CON-021 y CON-032.
- **No fija fecha, duración ni presupuesto** para Elaboration. CON-023 declara que no hay tope y que el equipo no debe fijarlo; el gasto medido de Inception se pronostica, no se convierte en caja.
- **No re-emite ni cierra los hallazgos de las otras lentes.** Los tres Menores citados arriba pertenecen a sus emisores; esta lente solo declara su efecto sobre los criterios de salida.

#### Condiciones que esta lente verificará en el hito LCA

| Condición | Qué se medirá | Por qué queda registrada ahora |
|---|---|---|
| Los tres Menores, corregidos en el siguiente turno de su propietario | La sección corregida de cada artefacto, no el registro de cierre | Un Menor que sobrevive a su turno deja de ser Menor cuando la fase que lo consume empieza a construir sobre él |
| NFR-002 con arista vigente y sin redefinición de componentes que la rompa | El árbol de trazas, raíz NFR-002, repetido en la convocatoria | La arista se publicó en esta convocatoria; una re-partición de subsistemas en Elaboration puede dejarla sin extremo |
| Riesgos con tendencia decreciente, no solo con estructura correcta | Las bandas de R001, R002, R003 y R005 contra las de esta convocatoria | En Inception ningún riesgo puede bajar de banda porque no hay producto que retire su causa. En LCA sí hay prototipo y arquitectura ejecutable: una lista que no se mueve en LCA es una lista estática, y ésa es la señal que esta puerta perseguirá entonces |
| Sin caja de tokens ni recorte de alcance contra una estimación | Iteration Plan de la fase, Risk List y Test Evaluation Summary | CON-023 no cambia de fase a fase |
| AC-004 y BG-003 siguen fuera del ciclo de vida | El Iteration Plan de Elaboration y el Test Evaluation Summary | Es la decisión del stakeholder y ninguna fase la revisa por su cuenta |

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Cierres verificados en esta convocatoria

Tres hallazgos de REV-03 cerrados por la lente que los emitió, verificados en el contenido corregido y en el estado medido, no en el registro de cierre.

| Hallazgo | Lente | Severidad previa | Qué se corrigió, y dónde se verificó |
|---|---|---|---|
| `Software Architecture Document#F4` | Reviewer | Mayor | La fila de COMP-002 de la tabla Traceability cita NFR-002 en `Traces From` con `Derives`, y el árbol de trazas con raíz NFR-002 devuelve `NFR-002 → COMP-002`. Las filas de `Traces From` cubren ya los tres NFR declarados —NFR-001 y NFR-002 sobre COMP-002, NFR-003 sobre COMP-006— y ninguna arista existente se retiró. Verificado en Traceability y en el grafo. |
| `Test Evaluation Summary#F4` | Reviewer | Mayor | El párrafo de señales SCM se reescribió sobre el estado medido: el tracker contiene una entrada —el Issue #2, cerrada con `cr:complete`— y cero abiertas, coincidente con el Change Request de esta misma convocatoria. Retirados los dos números de run superados y con ellos la afirmación de un tracker vacío. Verificado en Test Summary y contra el Change Request. |
| `Software Architecture Document#F5` | Reviewer | Menor | Architectural Representation abre declarando que el campo de iteración y el estado los publica el Document Control y que ninguna otra sección fecha la versión; el rótulo de una convocatoria anterior desapareció de la prosa. Verificado en Architectural Representation. |

#### Acciones que se traspasan a sus propietarios

Las tres acciones siguientes no exigen una decisión del stakeholder, no reabren alcance ni objetivos, y ninguna retiene el hito: un Menor no sostiene una sanción y su propietario lo corrige en su siguiente turno.

| Hallazgo | Propietario | Acción ordenada | Efecto si no se corrige |
|---|---|---|---|
| `Risk List#F2` (Menor, `contained-defect`) | Project Manager | Sustituir en la mitigación de R003 la cita al Plan de Pruebas por los insumos de prueba de Elaboration del Test Evaluation Summary, que ya nombran UC-001 con sus flujos A1, A2 y A3 y sitúan R003 en el A1; mantener intactas las dos etapas correctas —casos del flujo A1 sobre Chrome y Edge con la red real cortada, y la Prueba de Concepto de Elaboración como primer banco de ensayo— y retirar toda referencia a un artefacto que el Development Case excluye en todas las fases | El Test Manager y el Test Designer de Elaboration, que leen ese tratamiento como su work order, buscarán un artefacto que no se produce o creerán que deben producirlo contra la selección declarada |
| `Test Evaluation Summary#F5` (Menor, `contained-defect`) | Test Manager | Sustituir la cláusula «la build vigente es …» por una medición fechada o por el hecho estable que la sección necesita —que el pipeline construye y prueba `main`—, y aplicar el mismo tratamiento a la fila del tracker citando el Issue #2 y su estado de cierre | La sección vuelve a quedar desactualizada sola entre turnos; la conclusión cualitativa sigue siendo cierta y ningún criterio de salida depende de ella |
| `Development Case#F2` (Menor, `contained-defect`) | Process Engineer | Apoyar el veredicto NOT-FIRED del Glosario en su condición §5.2 —el dominio no usa vocabulario especializado— y retirar la atribución a CON-033, que solo gobierna el idioma de la prosa y la no traducción de identificadores | Una re-evaluación del disparador en una fase posterior leería una prohibición que CON-033 no contiene; el veredicto NOT-FIRED es correcto y no cambia |

#### Precedencia de las tres acciones

```plantuml
@startuml PortalLCO4_CorrectionChain
title Ruta de correccion de los tres Menores - sin dependencia entre si ni decision del stakeholder
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightYellow|ReviewCoordinator|
start
:Traspasar los tres Menores con propietario y plazo;
fork
  |#LightBlue|Test Manager|
  :Reescribir la senal SCM como medicion fechada;
  note right
    Test Evaluation Summary#F5
    Menor, contained-defect
  end note
fork again
  |#LightGreen|Process Engineer|
  :Apoyar el Glosario en su condicion 5.2;
  note right
    Development Case#F2
    Menor, contained-defect
  end note
fork again
  |#LightBlue|Project Manager|
  :Sustituir la cita al Plan de Pruebas en R003;
  note right
    Risk List#F2
    Menor, contained-defect
  end note
end fork
|#LightGreen|Reviewer|
:Cerrar los dos de la lente tecnica con resolve_artifact_finding;
|#LightGreen|Management Reviewer|
:Cerrar el de la lente de gestion con resolve_artifact_finding;
|#LightYellow|ReviewCoordinator|
:Verificar en la primera convocatoria de Elaboration que los tres no sobreviven a su turno;
stop
@enduml
```

**Precedencia.** Ninguna. Las tres acciones viven en artefactos distintos, tienen propietarios distintos y fuentes distintas: el estado del SCM, la condición §5.2 de un disparador y el contenido de una mitigación. Corren en paralelo y ninguna bloquea a otra. El orden de ejecución es el de la disponibilidad de cada propietario, no una prioridad técnica.

**Cierre.** Cada hallazgo lo cierra la lente que lo emitió mediante `resolve_artifact_finding`, después de comprobar que el defecto dejó de existir en el artefacto. La coordinación no declara cerrado ningún hallazgo por el paso de la iteración ni por la sanción del hito.

#### Riesgos de la revisión que esta convocatoria deja abiertos

| Riesgo | Condición que lo materializa | Tratamiento |
|---|---|---|
| Un cierre verificado como texto puede volverse falso por el paso del tiempo | `Test Evaluation Summary#F5` nació de una corrección correcta en su turno que envejeció entre turnos | Las señales SCM se publican como mediciones fechadas o como hechos estables, nunca como estado presente — es el remedio que la acción del Test Manager ordena |
| Una lente puede declarar limpio un artefacto por no volver a medir | Los dos Mayores de REV-03 nacieron de medir el grafo y el SCM, no de la lista heredada | La primera convocatoria de LCA debe repetir las tres mediciones —árbol de trazas, tracker, build— antes de adjudicar LCO-2 y LCO-8 |
| La arista de NFR-002 puede quedar sin extremo en una re-partición de subsistemas | El SAD se repartió por eje de cambio una vez y puede volver a hacerlo en Elaboration | El Software Architect la republica si reparte, y el System Analyst la declara vigente como custodio de trazas |

Ninguno de los tres es un riesgo del proyecto: son condiciones de la revisión. No se escalan al CCB porque no describen un fallo del proceso sino la razón por la que se vuelve a medir.

#### Métricas de efectividad de la revisión

| Indicador | REV-01 | REV-02 | REV-03 | REV-04 | Lectura |
|---|---|---|---|---|---|
| Artefactos en alcance con revisión formal | 11 de 11 | 11 de 11 | 11 de 11 | 11 de 11 | Cobertura completa en las cuatro convocatorias; ningún artefacto de la fase llega a la puerta sin revisión formal |
| Hallazgos heredados cerrados en la convocatoria siguiente | — | 10 de 10 | 7 de 7 | 3 de 3 | El cierre se mantiene en el 100 %: ningún defecto de una convocatoria sobrevive a la siguiente |
| Hallazgos nuevos por convocatoria | 7 | 7 | 3 | 3 | Descenso y estabilización: los nuevos de REV-04 son los tres Menores de cita, ninguno de fondo |
| Hallazgos nuevos con propietario y plazo asignados | 7 de 7 | 7 de 7 | 3 de 3 | 3 de 3 | Ningún hallazgo queda sin dueño ni sin plazo al cerrar el evento |
| Críticos abiertos al cierre | 2 | 0 | 0 | 0 | El Crítico de la fase —la auditoría del destacado— se cerró en REV-02 y no ha reabierto |
| Mayores abiertos al cierre | 4 | 4 | 2 | 0 | Camino monótono a cero: es la señal que habilita la sanción |
| Hallazgos vencidos al cierre | 0 | 0 | 0 | 0 | Ninguna deuda de revisión escalada al Project Manager |
| Artefactos con hallazgo abierto al cierre | 6 | 5 | 2 | 3 | Los tres Menores viven en tres artefactos distintos y ninguno tiene consumidor |
| Defectos de reapertura (mismo defecto re-emitido) | — | 0 | 0 | 0 | Los cierres se verifican en el contenido, no en el registro: ninguna corrección resultó cosmética |

```plantuml
@startuml PortalLCO4_Effectiveness
title Efectividad de la revision por convocatoria - cuatro eventos reales, ningun dato proyectado
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Hallazgos nuevos por convocatoria" #F8CECC {
  class "REV-01" as R1 {
    Criticos : 2
    Mayores : 4
    Menores : 1
    total : 7
  }
  class "REV-02" as R2 {
    Criticos : 0
    Mayores : 6
    Menores : 1
    total : 7
  }
  class "REV-03" as R3 {
    Criticos : 0
    Mayores : 2
    Menores : 1
    total : 3
  }
  class "REV-04" as R4 {
    Criticos : 0
    Mayores : 0
    Menores : 3
    total : 3
  }
}

package "Cierres y reaperturas" #D5E8D4 {
  class "Cierres verificados" as C {
    REV-02 : 10 heredados, 10 cerrados
    REV-03 : 7 heredados, 7 cerrados
    REV-04 : 3 heredados, 3 cerrados
    reaperturas del mismo defecto : 0
  }
  class "Deuda vencida" as D {
    hallazgos vencidos al cierre : 0 en las cuatro
    escalados al Project Manager : 0
  }
}

package "Cobertura y concentracion" #DAE8FC {
  class "Cobertura" as V {
    artefactos en alcance : 11
    con revision formal : 11 de 11 en las cuatro
  }
  class "Artefactos con deuda abierta" as W {
    REV-01 : 6
    REV-02 : 5
    REV-03 : 2
    REV-04 : 3, todos Menores
  }
}

package "Lectura" #FFF2CC {
  class "Interpretacion" as I {
    Mayores y Criticos : cero sostenido desde REV-04
    defectos nuevos : 7, 7, 3, 3
    forma dominante en REV-04 : cita que envejece
    proceso : convergente, no laxo
  }
}

R1 -[hidden]- R2
R2 -[hidden]- R3
R3 -[hidden]- R4
C -[hidden]- D
V -[hidden]- W

note bottom of I
  Un Menor de cita no es un hito retenido, y no se
  cuenta como exito: se traspasa con propietario al
  siguiente turno dentro de la fase que empieza.
end note
@enduml
```

**Interpretación.** El proceso converge: los Críticos y Mayores abiertos cayeron de 6 en REV-01 a 0 en REV-04, y el 100 % de los hallazgos de cada convocatoria se cerró en la siguiente sin reapertura. La estabilización de los defectos nuevos en tres no es una meseta de rigor sino el agotamiento del universo de defectos de fondo: los tres que quedan son de cita, comparten forma —una referencia a un hecho que envejece o a un artefacto que el proyecto no produce— y ninguno tiene consumidor. Ese patrón es la señal que la primera convocatoria de LCA debe vigilar: un artefacto puede quedar aprobado con defectos menores y acumularlos entre fases hasta que alguien construya sobre ellos.

El coste de la revisión se mantiene fuera de toda unidad de esfuerzo humano. El proyecto no declara presupuesto de tokens (CON-023) y el equipo no fija ninguno; los días de cola humana de las cuatro sanciones se registran al ocurrir en el Risk List, no aquí, y los dos relojes nunca se suman.

#### Orden del stakeholder para esta convocatoria

La orden recibida fue «Podéis corregir y cerrar los findings?». Alcanzó a los tres hallazgos abiertos de REV-03 y a nada más: no añadió condición, límite ni prohibición, no reordenó la precedencia ya fijada y no reabrió alcance ni objetivos. Los dos propietarios la ejecutaron en esta convocatoria —el Software Architect sobre `#F4` y `#F5`, el Test Manager sobre `Test Evaluation Summary#F4`— y la lente técnica materializó los tres cierres con `resolve_artifact_finding` después de verificar que el defecto dejó de existir.

La orden no sustituye la verificación: corregir es trabajo del propietario sobre su artefacto, cerrar es la llamada de la lente que emitió el hallazgo. Esta consolidación no declara cerrado ningún hallazgo que el ledger no materialice, y los tres que quedan abiertos lo están porque el ledger no registra su resolución.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

#### Remediaciones y quién las ejecuta

| # | Remediación que el autor puede aplicar sin preguntar | Propietario | Verificación en la próxima pasada |
|---|---|---|---|
| F1 | Llevar CON-007 / CON-008 a una Petición de Cambio que decida entre (a) índice único parcial sólo sobre filas vigentes o (b) valor corregido en TBL-002 sin fila nueva en TBL-001. Mientras no se decida, marcar `[DEFERRED — requiere actualización del Design Model en la próxima iteración]` y no presentar UC-005 como entregado | Implementer con el Database Designer y el Designer; la decisión de alcance del dato, por Change Request | La corrección de un extremo existente termina con éxito y la prueba ya no fija el fallo como esperado |
| F2 | Una fila en `rastro_correcciones` por cada fila escrita en TBL-001 — o declarar en el Design Model que el inserto del par es una única operación auditada y ajustar TBL-002 en la misma cadena. En ambos casos, sustituir el aserto que cuenta una sola corrección | Implementer | El inserto completo del par deja dos fichajes y dos rastros, o la forma de TBL-002 publica la operación única |
| F3 | `Assert.Skip` explícito (xUnit v3) o fallo cuando no hay base | Implementer | Un verde fuera de CI no puede confundirse con cobertura |
| F4 | Registrar el cliente OIDC contra el emisor de prueba de CON-027 (`AddAuthentication` + `AddOpenIdConnect` con Emisor/ClientId/ClientSecret en configuración, más `UseAuthentication`/`UseAuthorization`) y probar `ContextoIdentidad` sobre el principal que produce ese middleware | Implementer | Una petición al host produce un `HttpContext.User` que `ContextoIdentidad` lee, sin principal fabricado en la prueba |
| F5 | Conexión (o pool acotado) por operación, con bind y dispose en la misma unidad de trabajo, más una prueba de peticiones concurrentes contra el sustituto | Implementer | El registro deja de ser singleton con estado compartido; la prueba concurrente pasa |
| F6 | Eliminar la caída a `Identity.Name` y fallar cuando el claim no llega; si el host configura `nameType = sAMAccountName`, declararlo en esa configuración y cubrirlo | Implementer | Un token sin sAMAccountName produce error, no un EmployeeId inventado |
| F7 | Integrar primero PR #4 y rebasar PR #3 sobre él, o declarar que los archivos de COMP-005 llegan por merge de PR #4 | Integrator e Implementer | El segundo merge es un no-op confirmado |

**Lo que NO es remediación de esta lente.** Ninguna de las siete toca alcance, objetivos ni exclusiones: el stakeholder los confirmó por cuarta vez en el cierre de Inception y esta revisión no los reabre. Ninguna exige una estimación en tokens ni una fecha de entrega — CON-023 prohíbe fijar un tope de gasto y el pronóstico lo escribe el Project Manager. Ninguna introduce trabajo para Keycloak ni para AD: son externos al proyecto y el equipo prueba contra los sustitutos de CON-027 (CON-020, CON-021, CON-027, CON-032).

```plantuml
@startuml CR_ElaborationE1_RemediationFlow
title De la revisión de código a la línea base de iteration/E1 — que desbloquea cada paso
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightYellow|Code Reviewer|
start
:PR #3 y PR #4 abiertos contra iteration/E1;
:Diff y estado de CI leidos por modulo;
if (CI en rojo?) then (si)
  :request_changes con el unico hallazgo del build;
  stop
else (no)
  :Aplicar el checklist a cada modulo tocado;
endif
:Registrar los siete defectos en el Implementation Model;
:request_changes en los dos PR;
|#LightBlue|Implementer|
:F3 y F7 — corregibles de inmediato;
:F2 y F6 — corregibles en el codigo;
:F4 y F5 — exigen conectar y rehacer el registro;
|#Pink|Change Request|
:F1 — decidir la forma del dato entre CON-007 y CON-008;
|#LightBlue|Implementer|
:Nueva rama ready-for-review sobre iteration/E1;
|#LightYellow|Code Reviewer|
:Reconciliar los siete findingKey en el ledger;
if (alguna correccion deja el defecto?) then (si)
  :Re-registrar bajo el MISMO findingKey;
  stop
else (no)
  :Resolver los siete y aprobar;
endif
|#LightGreen|Integrator|
:scm_get_pull_request_review_state = APPROVED;
:merge a iteration/E1;
stop
@enduml
```

#### Plazo

El siguiente turno de cada propietario, dentro de esta iteración de Elaboration. Ningún defecto de esta lente es de los que se difieren a la fase siguiente: los cinco Mayores están en código que otro rol consumirá —la exportación CSV, el directorio del Test Designer, la auditoría de la base— y un Mayor que sobrevive a la fase que construye sobre él deja de ser Mayor.

#### Lo que el estado medido aporta a esta disposición

| Hecho observado | Valor | De dónde |
|---|---|---|
| Build de PR #3 | success, run 48614629143, `e14aa426` | `scm_get_build_status` |
| Build de PR #4 | success, run 48610021602, `ed26d702` | `scm_get_build_status` |
| PR abiertos antes de esta revisión | 0 — las dos ramas esperaban PR; los abrí yo con base `iteration/E1` | `scm_list_pull_requests`, `scm_list_branches_with_label` |
| Estado de revisión previo de los PR | `NONE` en ambos — ninguna otra lente había dictaminado, nada que esta lente pudiera borrar al aprobar | `scm_get_pull_request_review_state` |
| Hallazgos previos de esta lente en el Implementation Model | 0 — el ledger se abre con esta revisión | `read_artifact_findings` |

## Disposition
### Reviewer lens
<!-- review: Elaboration I1 -->

**Veredicto de la lente técnica: el hito Lifecycle Architecture no se sanciona en esta convocatoria. 0 Críticos, 11 Mayores, 6 Menores.**

No hay defecto Crítico: ninguno de los diecisiete hallazgos exige una decisión del stakeholder, ninguno abre una contradicción en lo declarado y ninguno pide aceptar un riesgo que solo él pueda aceptar. Las dos cuestiones que en Inception lo eran —la auditoría del destacado y la medición de AC-004— están cerradas por sus respuestas y ningún artefacto las reabre. Que no haya Críticos no levanta la sanción: la levanta cerrar los Mayores.

**Veredicto por artefacto**

| Artefacto | Lente técnica | Mayores | Menores |
|---|---|---|---|
| Software Architecture Document | No aprobado | 3 | 1 |
| Design Model | No aprobado | 2 | 1 |
| Use-Case Model | No aprobado | 1 | 1 |
| Test Evaluation Summary | No aprobado | 2 | — |
| Iteration Plan | No aprobado | 1 | — |
| Risk List | No aprobado | 1 | — |
| Development Case | No aprobado | 1 | — |
| Supplementary Specification | Aprobado con Menores | — | 1 |
| Test Case | Aprobado con Menores | — | 2 |
| Change Request | Aprobado | — | — |
| Vision | Aprobado | — | — |

**Lectura de los criterios de salida de la fase**

| Criterio LCA | Veredicto medido | Fundamento |
|---|---|---|
| La visión del producto es estable | Pass | Vision sancionada en las cuatro convocatorias LCO y sin cambios en esta fase; las cinco CR abiertas no tocan el alcance declarado — la Issue #6 decide la forma del dato, las #7, #8 y #9 son defectos de implementación y la #10 es el bloqueo del tag |
| La arquitectura es estable | Pass | La partición por eje de cambio absorbió la especificación de los UC volátiles sin re-partición; seis vistas con diagrama incrustado y ocho ADR anclados en restricciones declaradas; la tabla Traceability del SAD casa con el grafo |
| Los riesgos mayores están crediblemente resueltos | **Open** | R001 y R003 tienen estrategia y mecanismo, y ninguno tiene la evidencia que los retira: 26 de 26 casos en BLOCKED, incremento sin integrar. El retiro de R001 exige además la validación humana de CON-027 que no ha ocurrido (`Risk List#F2`) |
| El plan de construcción está suficientemente detallado | **Open** | La priorización de la Vista de Casos de Uso es un insumo válido, pero el pronóstico de la fase que lo sostiene parte de un gasto medido inflado por dos (`Iteration Plan#F3`) |
| Hay acuerdo de todos los stakeholders | Open | No es de esta lente: la pregunta de sanción es del Management Reviewer |
| El gasto real frente al planificado es aceptable | Open | Sin caja de tokens (CON-023) el criterio se lee sobre el gasto medido, y la base publicada no es la medida (`Iteration Plan#F3`) |
| Cobertura de especificación ≥ 80 % y realizaciones limpias | **Fail** | Una de doce especificaciones publicadas (`Use-Case Model#F2`); trece clases sin fila de trazabilidad (`Design Model#F2`) |
| Prueba de arquitectura ejecutada con productos reales | **Fail** | Cero de veintiséis casos ejecutados; la suite publica verde sin asertos de producto (Issue #8) |

**Disposición de los pull requests — los tres llevan veredicto terminal, ninguno queda sin él**

| PR | Rama → base | Estado al revisar | Veredicto de esta convocatoria | Motivo |
|---|---|---|---|---|
| #3 | `feature/E1-comp002-jornada-auditoria` → `iteration/E1` | CHANGES_REQUESTED | Cambios solicitados | F1 (Issue #6, park arquitectónico), F2 (Issue #7) y F3 (Issue #8) abiertos en el diff |
| #4 | `feature/E1-comp005-identidad` → `iteration/E1` | CHANGES_REQUESTED | Cambios solicitados | F6 (Issue #9), F4 y F5 abiertos en el diff |
| #5 | `iteration/E1` → `main` | CHANGES_REQUESTED | Cambios solicitados — sanción retenida | Los criterios de salida de la fase no se sostienen sobre lo medido; el detalle por artefacto va en la reseña de la PR |

Los tres PR pertenecen a la línea de integración de la iteración —los dos primeros apuntan a `iteration/E1` y el tercero cierra la iteración contra `main`— y ninguno se juzga como violación de disciplina de fase: son el mecanismo arquitectónico evolutivo que Elaboration ejecuta. Lo que no procede es aprobarlos: los tres están en CHANGES_REQUESTED por defectos que siguen en el diff, y un APPROVED sobre un CHANGES_REQUESTED abierto lo borra, porque todos los roles revisan bajo una sola identidad en el SCM y el último veredicto gana.

**Sobre el tag de línea base.** La Issue #10 declara que `baseline-elaboration-E1-v1` no se escribe mientras PR #5 esté en CHANGES_REQUESTED, y esta convocatoria mantiene ese estado. El razonamiento del Configuration Manager es correcto y esta lente lo confirma: una etiqueta sobre una PR con cambios solicitados alegaría una firma arquitectónica que no existe. Ninguna corrección de esta lente pide escribir el tag.

**Qué haría falta para sancionar.** No una reescritura: los artefactos de diseño están en pie y la arquitectura no cambia. Hace falta que cada uno de los once Mayores se corrija en el artefacto que lo porta y que la fase produzca la evidencia que hoy declara tener —la prueba de arquitectura ejecutada sobre el incremento integrado y la validación humana de CON-027—. Eso es trabajo de una iteración, con dueños internos y sin decisión del stakeholder pendiente; CON-032 fija que el remedio si el hito se retrasa es otra iteración.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Veredicto de la lente de negocio: `BR-OK-INACTIVE` — Business Modeling no aplicable. Sin hallazgos, sin condiciones y sin preguntas al stakeholder.**

Business Modeling sigue correctamente INACTIVA. El proyecto no exhibe características de proceso de negocio: los trece requisitos declarados llegan ya formulados como casos de uso de sistema, las tres áreas de alcance sustituyen procesos ya automatizados uno a uno sin rediseñar ninguno, y no queda ninguna decisión de negocio abierta que el modelado de negocio tendría que resolver. Ninguna sección de modelado de negocio se produjo durante Elaboration, y su ausencia es el estado correcto.

**Ningún criterio de salida se apoya en esta lente y ninguno queda retenido por ella.** El puente negocio→sistema está íntegro sin modelado de negocio: trece requisitos declarados con camino, doce casos de uso con su fila `Refines`, ninguno huérfano, diez reglas de negocio auditables en sus cuatro propiedades. Su dictamen retira una causa de bloqueo; no aporta ninguna de sanción.

```plantuml
@startuml BR_LCA_Disposition
title Disposicion de la lente de negocio — hito LCA, Elaboration It-1
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "VEREDICTO: BR-OK-INACTIVE sostenido" #D5E8D4 {
  class "Business Modeling NO APLICABLE" as V {
    causa : business-process-led = false, seccion 4 del DC
    criterios seccion 4 re-auditados : 4 de 4 sin disparar
    escenario de modelado aplicable : ninguno de los seis
    secciones de negocio producidas en Elaboration : 0
  }
}

package "Disposicion por artefacto" #D5E8D4 {
  class "Development Case" as DC {
    disposicion : sin hallazgo desde negocio
    fundamento : los cuatro criterios de la seccion 4
  }
  class "Vision" as VIS {
    disposicion : sin hallazgo desde negocio
    fundamento : tres BG cuantificados, BG-001 decidido
  }
  class "Use-Case Model" as UCM {
    disposicion : sin hallazgo desde negocio
    fundamento : doce filas Refines, cero huerfanas
  }
  class "Supplementary Specification" as SS {
    disposicion : sin hallazgo desde negocio
    fundamento : diez reglas auditables, NFR-003 respetada
  }
  class "Change Request" as CR {
    disposicion : sin hallazgo desde negocio
    fundamento : cinco CR leidas por contenido, cero re-disparo
  }
}

package "Fuera de esta lente - citados, no re-emitidos" #F8CECC {
  class "Defectos de otras lentes" as OTH {
    Use-Case Model F2 Mayor · F3 Menor
    Supplementary Specification F2 Menor
    Development Case F3 Mayor · Risk List F2 Mayor
    esta lente : no los re-emite ni los cierra
  }
  class "Glosario" as GLO {
    estado : disparador sin cumplir
    condicion : el dominio no usa vocabulario especializado
    disposicion : no aplica, no es defecto
  }
}

package "Estado medido del puente" #D5E8D4 {
  class "Requisito declarado con camino" as M1 {
    13 de 13 con caso de uso descendiente
  }
  class "Caso de uso sin origen declarado" as M2 {
    0 de 12
  }
  class "Regla de negocio con las cuatro propiedades" as M3 {
    10 de 10
  }
  class "Interesado declarado" as M4 {
    4 de 4 cubren las tres areas y las dos partes externas
  }
  class "Peticion de Cambio que re-dispare" as M5 {
    0 de 5 leidas por contenido
  }
}

V --> DC
V --> VIS
V --> UCM
V --> SS
V --> CR
M1 --> M2
M2 --> M3
M3 --> M4
M4 --> M5

note bottom of GLO
  El Glosario no se produce porque su condicion de disparo no
  se cumple — el vocabulario del dominio es de uso comun y los
  identificadores llegan definidos en el Work Order —, no porque
  ninguna regla lo prohiba.
end note
note bottom of OTH
  Re-emitir desde aqui cualquiera de los cinco contaria el mismo
  defecto dos veces con dos duenos, y el segundo no podria
  cerrarlo. Se citan con su propietario y su materia.
end note
@enduml
```

| Criterio de disposición | Resultado |
|---|---|
| Escenario de modelado de negocio | Ninguno de los seis aplica; el dictamen §4 se re-auditó contra el alcance declarado, no contra la declaración de su autor |
| Hallazgos de esta lente en esta convocatoria | 0 Crítico, 0 Mayor, 0 Menor, 0 Info |
| Hallazgos de esta lente con resolución nula | 0 — ninguna en las cuatro convocatorias LCO ni en el hito LCA |
| Acciones encomendadas por esta lente | 0 |
| Preguntas al stakeholder emitidas por esta lente | 0 — ninguna decisión de negocio pendiente |
| Efecto sobre los criterios de salida del hito | 0 — esta lente no adjudica los criterios de LCA; su dictamen retira una causa de bloqueo, no aporta una de sanción |
| Deuda de negocio transferida a Construction | 0, con la condición de re-disparo registrada en Resolutions and Actions |

**Lo que esta disposición afirma y lo que no.** Afirma que el proyecto no tiene trabajo de modelado de negocio que producir, que el puente entre lo declarado y el modelo de casos de uso está íntegro sin él, y que ninguna de las decisiones de negocio que el proyecto consume queda sin resolver. No afirma que los artefactos estén libres de defectos: los cinco hallazgos abiertos del hito pertenecen a otras lentes y a otros propietarios, y esta lente no los avala ni los obstruye. No afirma tampoco que la puerta LCA pueda sancionarse: eso lo adjudica la autoridad de revisión sobre los criterios de salida, y la lente de negocio llega sin hallazgo y sin condición, que es todo lo que puede aportar.

### Management Reviewer lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Veredicto del hito

<!-- review: Inception I4 -->

**Go — hito sancionado. El stakeholder concedió la sanción y el alcance y los objetivos quedan confirmados.**

Ocho de ocho criterios de salida del hito en MET, medidos en esta convocatoria. Cero defectos Críticos y cero Mayores abiertos en los once artefactos de la fase. Tres Menores abiertos, cada uno con propietario, ninguno con consumidor y ninguno con efecto sobre un criterio de salida. El incumplimiento que retuvo las tres convocatorias anteriores —NFR-002 sin camino de verificación y una línea base con Mayores abiertos— ya no existe: se midió de nuevo en lugar de leerlo en el ledger.

La sanción no es un reconocimiento a la calidad del trabajo. Es la habilitación de la fase siguiente, y su condición era que los criterios se sostuvieran. Se sostuvieron, y el stakeholder la concedió sabiendo cuáles eran los tres defectos que quedaban abiertos.

```plantuml
@startuml MRLCO4_ProjectHealth
title Maquina de estados de la salud del proyecto - medido en la cuarta convocatoria LCO
skinparam shadowing false
skinparam stateBackgroundColor #F8F8F8

state "Healthy" as H #D5E8D4
state "At-Risk" as A #FFF2CC
state "Critical" as C #F8CECC

[*] --> C : convocatoria 1\n2 Criticos, 4 Mayores, sancion REFUSED
C --> A : convocatoria 2\n0 Criticos, 4 Mayores, sancion REFUSED
A --> A : convocatoria 3\n0 Criticos, 2 Mayores, sancion REFUSED
A --> H : convocatoria 4\n0 Criticos, 0 Mayores, 8 de 8 criterios en MET\nsancion GRANTED
H --> A : un Mayor abierto en Elaboration

H : alcance - verde
H : calendario - verde
H : coste - verde
H : calidad - verde con tres Menores de cita

A : alcance - verde
A : calendario - verde
A : coste - verde
A : calidad - ambar

C : alcance - ambar
C : calendario - ambar
C : coste - verde
C : calidad - rojo

note right of H
  Las cuatro dimensiones se miden por separado:
  un proyecto no es verde por estarlo en tres.
  La cuarta convocatoria no mueve alcance, calendario
  ni coste: mueve la dimension de calidad, porque
  es la unica que tenia deuda abierta.
end note
note bottom of H
  Dos convocatorias consecutivas en At-Risk con
  descenso monotono de defectos no es estancamiento:
  es convergencia. La fase se cierra cuando la
  causa desaparece, no cuando el calendario lo pide.
end note
@enduml
```

#### Salud del proyecto en sus cuatro dimensiones

| Dimensión | Estado | Evidencia medida | Qué la mueve |
|---|---|---|---|
| Alcance | Verde | Trece requisitos declarados, doce casos de uso, ninguna funcionalidad no declarada en ningún artefacto; once exclusiones publicadas y respetadas; ninguna derivación promovida silenciosamente ni marca de derivación pendiente de respuesta | Nada. El stakeholder confirmó alcance y objetivos en las cuatro convocatorias |
| Calendario | Verde | Nueve iteraciones y cuatro puertas humanas, sin fecha proyectada, sin duración por tramo, sin fecha de fin. La cuarta iteración de Inception es la contingencia declarada de R005 y el remedio que CON-032 nombra para un hito que se retrasa | Un hito que se retrase se absorbe con otra iteración — nunca recortando alcance, nunca aumentando paralelismo |
| Coste | Verde | Ninguna caja de tokens en ningún artefacto: CON-023 declara que no hay presupuesto ni tope y que el equipo no debe fijarlo. Ninguna decisión de alcance tomada contra una estimación. Los dos relojes — tiempo de agente y días de cola humana — se mantienen separados y no se suman en ninguna línea | Nada. El gasto medido de Inception se pronostica, no se convierte en límite |
| Calidad | Verde con deuda de cita | Cero Críticos y cero Mayores abiertos; tres Menores abiertos, todos de la misma forma — una cita que apunta a un hecho que envejeció o a un artefacto que el proyecto no produce —, ninguno con consumidor | Los tres se corrigen en el siguiente turno de su propietario. Si uno sobrevive a la fase que empieza a construir sobre él, deja de ser Menor |

Tres dimensiones en verde y una con deuda no hacen un proyecto verde por sí mismas: hacen un proyecto verde porque la dimensión con deuda está medida, su deuda está enumerada, cada elemento tiene propietario y ninguno de ellos toca un criterio de salida. Un Menor que no retiene el hito no es indulgencia: es el criterio aplicado — el defecto queda dentro de su artefacto, ningún rol construye sobre la parte errónea y ningún criterio depende de ella.

#### Lo que este veredicto verifica, criterio por criterio

| Criterio | Veredicto | Base de la medición |
|---|---|---|
| LCO-1 Alcance y objetivos | MET | Trece FR, tres NFR, cinco AC, tres BG y once exclusiones declaradas; el stakeholder los confirmó y ningún artefacto añade un área funcional que no haya declarado |
| LCO-2 Trazabilidad | MET | Árbol de trazas con 36 raíces y 107 nodos, cero SUSPECT, cero etiquetas inventadas; trece FR con caso de uso y tres NFR con componente, incluida la arista NFR-002 → COMP-002 que faltaba |
| LCO-3 Riesgos | MET | Cinco riesgos, cinco puntuados con la banda que su producto manda, cinco con tratamiento estructurado; aceptación anclada en CON-032 sin recortar alcance |
| LCO-4 Plan de fases | MET | Hoja de ruta de nueve iteraciones con cuatro puertas humanas; ninguna fecha proyectada, ninguna duración inventada, ninguna unidad de esfuerzo humano |
| LCO-5 Arquitectura candidata | MET | Cuatro subsistemas por eje de cambio, dos mecanismos transversales declarados como tales, topología de dos nodos aprobada por el stakeholder y decisiones arquitectónicas registradas |
| LCO-6 Aceptación verificable | MET | Cinco criterios con producción y evidencia asignadas; AC-004 y BG-003 correctamente situados fuera del ciclo de vida, medidos por STK-002 |
| LCO-7 Gobierno del cambio | MET | Régimen `cr:*` operativo, una CR histórica cerrada con su ciclo completo, cero CR abiertas; el ledger y el Test Evaluation Summary publican el mismo hecho |
| LCO-8 Línea base sin Mayores | MET | Cero Críticos y cero Mayores abiertos en el ledger de los once artefactos; tres Menores, ninguno con efecto sobre un criterio |

#### Riesgos que este veredicto asume y no puede retirar

| Riesgo | Por qué no lo retira esta puerta | Dónde se trata |
|---|---|---|
| R005 — la cola humana de validación y de revisiones retrasa el calendario | Es estructural del proceso: toda iteración cierra con una cola humana | Aceptado por CON-032; los días de cola se registran al ocurrir, nunca se pronostican |
| R003 — el mecanismo de reintento puede fallar en navegador real | En Inception no hay producto que lo pruebe: ningún riesgo puede bajar de banda en esta fase | Evitado: casos del flujo A1 sobre Chrome y Edge con red real cortada, con la Prueba de Concepto de Elaboration como primer banco de ensayo |
| R001 — atributos LDAP no rellenos de forma consistente | Su validación contra el AD real es de Infraestructura con RRHH, fuera del trabajo planificable del equipo | Aceptado en CON-032; el directorio muestra el campo vacío sin inventar valor |
| R002 — adopción del fichaje digital | No es una entrega del proyecto: es un resultado de negocio posterior, medido fuera del ciclo de vida | Aceptado por CON-032; la comunicación la conduce STK-001 y la medición la hace STK-002 |

Ninguno de los cuatro es un riesgo que esta lente introduzca: los cuatro están en el registro con propietario y tratamiento, y el veredicto los cita porque una sanción que se concediera fingiendo que no existen no sería una sanción, sería una omisión.

#### La sanción no es de esta lente

El veredicto es mío; la sanción no. El stakeholder es la única autoridad que puede conceder el paso a Elaboration, y la pregunta se le formuló con el veredicto y con los tres defectos abiertos dentro de la pregunta, no fuera de ella. La respuesta llegó: confirmó el alcance y concedió la sanción, y esa respuesta es el hecho que decide el hito. Un veredicto favorable sin sanción no abre la fase, y una sanción sin veredicto favorable no la habría abierto tampoco; aquí concurren las dos.

#### Sanción del stakeholder

<!-- review: Inception I4 -->

Stakeholder confirmation: CONFIRMED
Stakeholder sanction: GRANTED

| Pregunta | Respuesta del stakeholder |
|---|---|
| ¿Sigue aceptando el alcance y los objetivos del proyecto tal como están declarados (13 requisitos funcionales, 3 no funcionales, 5 criterios de aceptación, 3 objetivos de negocio y las once exclusiones)? | Yes |
| Revisión LCO (cuarta convocatoria) — veredicto Go, 0 Críticos y 0 Mayores abiertos, tres Menores que no retienen el hito, LCO-2 y LCO-8 en MET medidos en esta convocatoria: ¿sanciona avanzar más allá del hito Lifecycle Objectives y cerrar Inception para entrar en Elaboration? | Yes |

**Stakeholder acceptance:** Yes a las dos preguntas, con los tres Menores abiertos y el veredicto Go dentro de la pregunta. La aceptación del alcance y de los objetivos queda confirmada por cuarta vez consecutiva, y la sanción del hito queda concedida por la única autoridad que puede darla.

La pregunta sobre la corrección de los tres Menores antes de cerrar Inception no recibió respuesta. No se le atribuye ninguna: el silencio no es una orden, y los tres siguen con el propietario y el plazo que les asignó `Resolutions and Actions` — el siguiente turno de cada uno, dentro de la fase que ahora empieza. Ninguno requiere una decisión del stakeholder para corregirse.

La sanción se registra tal como se dio, sin condición, límite ni prohibición añadida: el stakeholder no enunció ninguna y este documento no las inventa. El hito LCO queda sancionado y la fase de Elaboration queda habilitada. El cierre formal de Inception y la consolidación del ledger son del Review Coordinator; el Iteration Assessment y el gasto medido de la iteración son del Project Manager. Esta lente no los escribe ni los declara.

#### Lo que Elaboration hereda

La fase que empieza recibe tres Menores en el ledger y cinco condiciones verificables que esta lente medirá en su hito:

| Lo heredado | Propietario | Cómo se verifica en Elaboration |
|---|---|---|
| `Risk List#F2` — la mitigación de R003 cita el Plan de Pruebas, artefacto que el proyecto no produce | Project Manager | La mitigación de R003 cita los insumos de prueba de Elaboration del Test Evaluation Summary y ningún artefacto no disparado |
| `Test Evaluation Summary#F5` — cláusula de estado presente («la build vigente es») | Test Manager | La sección publica una medición fechada o el hecho estable, no una cláusula de estado que envejece entre turnos |
| `Development Case#F2` — el veredicto del Glosario se apoya en una prohibición que CON-033 no contiene | Process Engineer | El veredicto NOT-FIRED se apoya en su condición real y la atribución a CON-033 ha desaparecido |
| La arista de NFR-002 | Software Architect, declarada vigente por el System Analyst | El árbol de trazas, raíz NFR-002, repetido en la convocatoria: una re-partición de subsistemas puede dejarla sin extremo |
| La tendencia de los riesgos | Project Manager | En LCA ya hay prototipo y arquitectura ejecutable: una lista que no se mueva en LCA es una lista estática, y ésa es la señal que esta puerta perseguirá entonces |
| La regla de coste y de calendario | Project Manager | Ninguna caja de tokens y ningún recorte de alcance contra una estimación (CON-023); ninguna fecha proyectada desde un supuesto |
| AC-004 y BG-003 fuera del ciclo de vida | Project Manager | Siguen siendo resultado de negocio posterior, medido por STK-002 fuera del proyecto |

### Review Coordinator lens
<!-- review: Inception I4 -->

<!-- review: Inception I4 -->

#### Disposición del hito: GO — sancionado

**Veredicto consolidado: GO.** Ocho de ocho criterios de salida en MET, medidos en esta convocatoria por las tres lentes que ejecutaron. Cero Críticos y cero Mayores abiertos en el ledger de los once artefactos. Tres Menores abiertos, cada uno con propietario y plazo, ninguno con consumidor y ninguno con efecto sobre un criterio de salida. La sanción del stakeholder está concedida y el alcance y los objetivos quedan confirmados por cuarta vez consecutiva.

```plantuml
@startuml PortalLCO4_GateClosure
title Cierre del hito LCO - cuarta convocatoria: de la consolidacion a la decision de fase
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightYellow|ReviewCoordinator|
start
:Ledger del hito copiado de read_artifact_findings sobre los once artefactos;
:Reconciliar los cierres de las tres lentes y los conflictos entre ellas;
if (Critico abierto en el ledger?) then (si)
  :Escalar al stakeholder y registrar la fase como iterativa;
  stop
else (no)
  :Continuar la consolidacion;
endif
if (Mayor abierto, o sancion o confirmacion ausentes?) then (si)
  :Solicitar la contribucion del stakeholder y registrar la fase como iterativa;
  stop
else (no)
  :Adjudicar LCO-1 a LCO-8 sobre la medicion de las tres lentes;
endif
|#LightGreen|Stakeholder STK-001|
:Confirmacion CONFIRMED y sancion GRANTED en esta convocatoria;
|#LightYellow|ReviewCoordinator|
:Registrar el veredicto de alcance de fase completo;
:Traspasar los tres Menores a sus propietarios dentro de Elaboration;
stop
@enduml
```

#### Base de la decisión, medida no juzgada

| Condición del veredicto | Estado medido en esta consolidación | Fuente de la medición |
|---|---|---|
| Artefactos del proyecto leídos en el ledger de findings | 11 de 11, ninguno sin leer | `read_artifact_findings` sobre los once artefactos persistidos |
| Críticos abiertos | 0 | Ledger del hito, tabla de Findings |
| Mayores abiertos | 0 | Ledger del hito, tabla de Findings; los dos de REV-03 con resolución emitida por la lente técnica |
| Menores abiertos | 3, tres propietarios, ninguno con consumidor | Ledger del hito, tabla de Findings |
| Alcance planificado de la fase | Completo: 13 FR, 3 NFR, 5 AC, 3 BG y 11 exclusiones, sin área funcional no declarada | Vision, Use-Case Model, Supplementary Specification, Iteration Plan |
| Criterios de salida del hito | 8 de 8 en MET | Adjudicación de Review Scope and Criteria; medición de las tres lentes |
| `Stakeholder confirmation` | `CONFIRMED` | Disposición de la lente de autoridad, emitida en esta convocatoria |
| `Stakeholder sanction` | `GRANTED` | Disposición de la lente de autoridad, emitida en esta convocatoria |
| Código integrado en una línea base de iteración | No aplica en Inception — la fase no produce código de producto; el Implementation Model solo registra el entorno de construcción | Implementation Model, estado medido |

#### Participación de lentes y su efecto

| Lente | Ejecutó | Aportación al veredicto | Efecto |
|---|---|---|---|
| Reviewer (técnica) | Sí | 0 Crítico, 0 Mayor, 2 Menor; los tres cierres de REV-03 verificados en el contenido y en el grafo | Habilita LCO-2 y LCO-8 en MET |
| BusinessReviewer (negocio) | Sí | 0 hallazgos en las cuatro convocatorias; dictamen `BR-OK-INACTIVE` re-auditado contra el alcance declarado | Retira una causa de bloqueo, no aporta ninguna |
| ManagementReviewer (autoridad) | Sí | 0 Crítico, 0 Mayor, 1 Menor; veredicto Go y sanción del stakeholder concedida | Es la autoridad que abre la fase siguiente |
| CodeReviewer | No convocada | Inception no produce código de producto que revisar | INACTIVA — did not evaluate this review |

#### Lo que este veredicto no hace

- **No fija fecha, duración ni presupuesto** para Elaboration. CON-023 declara que no hay presupuesto ni tope y que el equipo no debe fijarlo; el gasto medido de Inception se mide y se pronostica, no se convierte en caja.
- **No reabre alcance, objetivos ni exclusiones.** El stakeholder los confirmó en esta convocatoria como en las tres anteriores.
- **No declara cerrado ningún hallazgo.** Los tres Menores siguen abiertos en el ledger con su propietario y su plazo; los cierra la lente que los emitió, no la sanción del hito.
- **No sustituye la sanción del stakeholder.** El veredicto es de esta coordinación; la habilitación de la fase siguiente la concede únicamente la autoridad que puede darla, y la concedió.
- **No escribe el Iteration Assessment ni el gasto medido de la iteración.** Corresponden al Project Manager en el punto de evaluación posterior.

#### Herencia que Elaboration recibe

| Elemento heredado | Propietario | Cómo se verifica en la primera convocatoria de LCA |
|---|---|---|
| `Test Evaluation Summary#F5` — cláusula de estado presente | Test Manager | La sección publica una medición fechada o el hecho estable, no una cláusula de la forma «la build vigente es» |
| `Development Case#F2` — el veredicto del Glosario se apoya en una prohibición que CON-033 no contiene | Process Engineer | El veredicto NOT-FIRED se apoya en su condición §5.2 y la atribución a CON-033 ha desaparecido |
| `Risk List#F2` — la mitigación de R003 cita un artefacto que el proyecto no produce | Project Manager | La mitigación cita los insumos de prueba de Elaboration del Test Evaluation Summary y ningún artefacto no disparado |
| La arista NFR-002 → COMP-002 | Software Architect, declarada vigente por el System Analyst | El árbol de trazas, raíz NFR-002, repetido en la convocatoria: una re-partición de subsistemas puede dejarla sin extremo |
| La tendencia de los riesgos | Project Manager | En LCA ya hay prototipo y arquitectura ejecutable: una lista que no se mueva en LCA es una lista estática |
| AC-004 y BG-003 fuera del ciclo de vida | Project Manager | Siguen siendo resultado de negocio posterior, medido por STK-002 fuera del proyecto |
| Ninguna caja de tokens, ninguna fecha proyectada | Project Manager | CON-023 no cambia de fase a fase |

#### Registro del veredicto

| Campo | Valor |
|---|---|
| Evento | REV-04, cuarta convocatoria del hito Lifecycle Objectives |
| Veredicto consolidado | GO |
| Criterios de salida | 8 de 8 en MET |
| Defectos de severidad retenedora abiertos | 0 Críticos, 0 Mayores |
| Defectos traspasados | 3 Menores, 3 propietarios, plazo el siguiente turno dentro de Elaboration |
| `Stakeholder confirmation` | `CONFIRMED` |
| `Stakeholder sanction` | `GRANTED` |
| Alcance planificado de la fase | Completo |

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Disposición de esta lente: CAMBIOS SOLICITADOS en los dos PR — ningún código de producto entra en `iteration/E1` por esta revisión.**

Cinco Mayores y dos Menores. Cero Críticos: ningún defecto exige una decisión del stakeholder y por eso esta lente no emite `REQUIRES_USER_INPUT`. El mecanismo es bueno y el defecto es de entrega: COMP-006 impone ADR-003 y la lista cerrada de NFR-003 dentro del propio mecanismo —incluida la ausencia de auditoría del destacado que el stakeholder declinó—, COMP-002 impone CON-007 y la deduplicación de FR-013 en el servidor y no en la pantalla, y la conversión horaria vive en la frontera REST como ADR-008 manda. Lo que impide aprobar es que dos de los tres mecanismos entregados no están todavía donde el producto los ejecuta: COMP-005 no se conecta al pipeline y la corrección de UC-005 no puede completarse.

```plantuml
@startuml CR_ElaborationE1_Disposition
title Disposición de la lente de código — qué se verificó, qué impide aprobar, qué no decide
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Entregado y verificado en el producto" #D5E8D4 {
  class "COMP-006 AuditoriaService" as G1 {
    ADR-003 : se niega a escribir fuera de transaccion
    NFR-003 : lista cerrada, destacar no audita
    prueba : transaccion abandonada no deja rastro
  }
  class "COMP-002 regimen del par" as G2 {
    CON-007 : un par por empleado y dia, sin medianoche
    FR-013 : misma clave, misma confirmacion
    ADR-008 : Madrid a UTC en la frontera REST
  }
  class "Sustitutos de prueba CON-027" as G3 {
    puesto y extension vacios plantados (R001)
    escape de metacaracteres LDAP cubierto
  }
}

package "Rechazado: lo que impide aprobar" #F8CECC {
  class "F4 COMP-005 sin conectar" as R1 {
    criterio : untested-delivery
    efecto : ninguna ruta del producto alcanza INT-001
  }
  class "F1 UC-005 no completa" as R2 {
    criterio : design-divergence
    efecto : la correccion de un extremo cae siempre
  }
  class "F2 rastro del inserto del par" as R3 {
    criterio : consumed-defect
    efecto : una fila de dos queda sin rastro
  }
  class "F5 y F6" as R4 {
    F5 : LdapConnection compartida sin seguridad de hilos
    F6 : EmployeeId sustituido por Identity.Name
  }
}

package "Lo que esta lente no decide" #EEEEEE {
  class "La forma del dato" as N1 {
    CON-007 contra CON-008 : Peticion de Cambio
    esta lente no la adjudica
  }
  class "Sancion del hito LCA" as N2 {
    autoridad : Management Reviewer y stakeholder
    esta lente aporta disposición, no veredicto de fase
  }
  class "Gasto y cierre de iteracion" as N3 {
    propietario : Project Manager
    CON-023 : ninguna caja de tokens
  }
}

G1 --> R1
G2 --> R2
G3 --> R3
R1 --> N1
R2 --> N1
R3 --> N2
R4 --> N3

note bottom of R1
  Un subsistema probado y un subsistema conectado no son
  lo mismo: este PR entrega el primero sin el segundo.
end note
note bottom of N1
  Mientras la Peticion de Cambio no se decida, la marca
  [DEFERRED] es lo que el proceso admite, no un comentario.
end note
@enduml
```

**Qué significa esta disposición para la iteración.** El gate está cerrado en los dos PR hasta que los siete defectos tengan resolución. No es un retraso del calendario —CON-032 nombra otra iteración como remedio de un hito que se retrasa— ni un recorte de alcance: es el criterio aplicado, un Mayor en código que otro rol va a consumir. La exportación CSV consumirá F6; el Test Designer construirá sobre F5; el Database Designer tendrá que decidir F1. Aprobar con esos tres dentro propagaría el defecto a un artefacto que ningún PR de código puede corregir después.

**Qué no hace esta lente.** No reabre alcance, objetivos ni exclusiones. No fija fecha, duración ni coste. No adjudica la forma del dato entre CON-007 y CON-008 — eso es de una Petición de Cambio. No revisa código sobre un CI rojo, y los dos builds están en success. No sustituye la sanción del hito LCA ni el cierre de la iteración.

**Estado de la fase.** Elaboration no cierra por esta revisión: cinco Mayores abiertos en el Implementation Model. La iteración tiene trabajo de corrección con propietario y plazo, y esta lente vuelve sobre los mismos siete `findingKey` en la próxima convocatoria.
