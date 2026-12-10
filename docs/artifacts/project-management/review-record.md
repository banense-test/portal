## Document Control
### Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 3 (Ciclo 1) |
| Estado | Revisión de hito emitida — disposición APROBADO CON CAMBIOS; el hito LCO no puede cerrarse mientras los dos hallazgos Mayor de esta lente sigan abiertos |
| Hito objetivo | Lifecycle Objectives (LCO), tercera convocatoria |
| Lente | Reviewer — revisión técnica sobre Requirements, Analysis & Design, Test y Configuration Management |
| Artefactos evaluados | 11 persistidos + estado SCM (build del proyecto, pull requests, tracker de issues, árbol de trazas) |
| Hallazgos de esta lente reconciliados | 5 de 5 cerrados (Resolved) — Vision#F1, Risk List#F1, Iteration Plan#F2, Software Architecture Document#F3, Test Evaluation Summary#F3 |
| Hallazgos nuevos de esta pasada | 2 Mayor (`Software Architecture Document#F4`, `Test Evaluation Summary#F4`), 1 Menor (`Software Architecture Document#F5`) |
| Preguntas al stakeholder | Ninguna — los dos Mayores se cierran publicando una arista que falta y midiendo un estado que ya está medido; ninguna decisión es del stakeholder |

### Business Reviewer lens
<!-- review: Inception I3 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 3 (Ciclo 1) |
| Estado | Revisión de hito emitida — dictamen `BR-OK-INACTIVE` sostenido; 0 hallazgos de esta lente |
| Hito objetivo | Lifecycle Objectives (LCO), tercera convocatoria |
| Lente | Business Reviewer — juicio de calidad sobre Business Modeling |
| Escenario de Business Modeling | Ninguno aplicable — disciplina INACTIVA por §4 del Development Case, re-auditada contra el alcance declarado en esta iteración |
| Artefactos auditados | Development Case (§4 y Disciplinas), Vision (Assumptions and Dependencies), Use-Case Model (Traceability), Supplementary Specification (Functionality), Change Request (Decisions and Status) |
| Hallazgos previos de esta lente reconciliados | 0 abiertos — el ledger no registra ninguno emitido por esta lente en ninguna convocatoria |
| Hallazgos nuevos de esta lente | 0 Crítico, 0 Mayor, 0 Menor |
| Preguntas al stakeholder | Ninguna — no hay decisión de negocio pendiente que responder |

### Management Reviewer lens
<!-- review: Inception I3 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 3 (Ciclo 1) |
| Evento de revisión | Revisión de hito de ciclo de vida (LCO) — tercera convocatoria |
| Lente | Management Reviewer (autoridad de revisión del proyecto) |
| Artefactos evaluados | 11 de 11 |
| Defectos nuevos de esta lente | 0 |
| Defectos heredados cerrados por esta lente | 2 de 2 |
| Defectos abiertos en el hito | 0 Críticos, 2 Mayores, 1 Menor |
| Veredicto | No-Go |
| Sanción del stakeholder | REFUSED |
| Estado | Convocatoria cerrada sin sanción — la fase no avanza a Elaboration |

### Review Coordinator lens
<!-- review: Inception I3 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 3 (Ciclo 1) |
| Estado | Revisión de hito consolidada — NO-GO; el hito LCO no se sanciona y la fase requiere otra iteración de Inception |
| Hito objetivo | Lifecycle Objectives (LCO), tercera convocatoria |
| Lente | Review Coordinator — coordinación del hito y consolidación de las tres lentes |
| Evento de revisión | REV-03, tercera convocatoria del hito LCO sobre los artefactos de It-3 |
| Fecha del evento | 2026-12-10 |
| Lentes que evaluaron | Reviewer (técnica), BusinessReviewer (negocio), ManagementReviewer (autoridad de sanción) |
| Lentes inactivas | Ninguna — las tres ejecutaron y emitieron dictamen |
| Artefactos en alcance | 11 persistidos; 11 con revisión formal |
| Críticos abiertos | 0 |
| Mayores abiertos | 2 |
| Menores abiertos | 1 |
| Cierres verificados en REV-03 | 7, todos con `resolve_artifact_finding` de la lente emisora |
| Confirmación del stakeholder | `Stakeholder confirmation: CONFIRMED` |
| Sanción para avanzar | `Stakeholder sanction: REFUSED` |

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

Tercera convocatoria de la puerta LCO — lente técnica. Se revisan los once artefactos persistidos y el estado observable del SCM. El trabajo de esta pasada fue de cierre, no de reapertura: los cinco defectos que esta lente dejó abiertos en REV-02 están corregidos y se reconcilian en `Resolutions and Actions`. Los tres hallazgos que se emiten ahora nacen de volver a medir el estado real en vez de leer la lista heredada — el grafo de trazas y el SCM —, y ninguno toca una decisión del stakeholder.

**Insumos leídos antes de emitir juicio.** Los once artefactos, el árbol de trazas con raíz en Business (35 raíces, 105 nodos), el ledger de Peticiones de Cambio, el tracker de issues en estado `all`, la build del proyecto y la revisión de PRs abiertos. La columna de volatilidad del Use-Case Model sigue siendo el insumo contra el que se juzgan el Vision, el Iteration Plan, el SAD y el TES: esta pasada verifica que los cuatro la citan sin reescribirla.

**Criterio de este punto del ciclo de vida.** La puerta LCO juzga criterios de salida, no completitud de Elaboration. Se aplica por tanto la lista de comprobaciones técnicas del catálogo de la lente al estado de la baseline, no a la madurez del producto: Inception no produce producto que verificar.

```plantuml
@startuml ReviewerLCO3_ComplianceMatrix
title Matriz de conformidad de la lente tecnica - Inception It-3, tercera convocatoria LCO
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "PASS - artefactos verificados sin defecto nuevo" #D5E8D4 {
  class "Use-Case Model" as UCM {
    12 CU, cada uno citando su FR declarado : PASS
    sin UC huerfano ni FR sin realizacion : PASS
    mecanismos transversales fuera del modelo : PASS
    un actor multiple por proceso declarado : PASS
    columna unica de volatilidad, cuatro High : PASS
    tabla Traceability, 12 filas Refines : PASS
  }
  class "Supplementary Specification" as SS {
    lista de auditoria cerrada del stakeholder : PASS
    destacar fuera del rastro, sin marca pendiente : PASS
    FR-013 como mecanismo, no como CU : PASS
    NFR-001 a NFR-003 con umbrales declarados : PASS
    sin marcador que sobreviva a su respuesta : PASS
  }
  class "Development Case" as DC {
    26 roles sin redefinir : PASS
    propiedad CORE sin reasignar : PASS
    ningun artefacto fuera del universo CORE+OPTIONAL : PASS
    Business Modeling inactiva con razon §4 : PASS
    0 de 6 disparadores, cada uno contra §5.2 : PASS
  }
  class "Change Request" as CR {
    ledger abierto con regimen cr: : PASS
    seccion Decisions and Status operativa : PASS
    estado vivo remitido al Issue del tracker : PASS
  }
  class "Vision, Iteration Plan, Risk List" as VIR {
    Vision sin columna de volatilidad propia : PASS
    Iteration Plan sin valor de volatilidad por fila : PASS
    Risk List con Document Control en It-3 : PASS
    AC-004 y BG-003 fuera del ciclo de vida : PASS
  }
}

package "PASS con defecto contenido - no bloquea el criterio" #FFF2CC {
  class "Software Architecture Document" as SAD {
    Vista Logica por eje de cambio : PASS
    Vista de Despliegue, dos nodos, identidad interna : PASS
    Vista de Datos, una casa por familia : PASS
    tabla Traceability sin arista copiada : PASS
    aristas Realizes sin SUSPECT : PASS
    NFR-002 con camino de verificacion : FAIL
    rotulo de version en Architectural Representation : FAIL
  }
  class "Iteration Plan" as IP {
    8 criterios de salida declarados : PASS
    cobertura AC-001 a AC-005 sin compuerta falsa : PASS
    aristas del grafo declaradas y verificadas : PASS
  }
}

package "FAIL - defecto Mayor que impide leer la cobertura" #F8CECC {
  class "Test Evaluation Summary" as TES {
    verificabilidad de los 21 objetos exigibles : PASS
    insumos de prueba de Elaboration, cuatro High : PASS
    recuento de las tres familias : PASS
    evidencia SCM del estado vigente : FAIL
  }
}

package "Criterios de salida del hito juzgados por esta lente" #DAE8FC {
  class "LCO-2 trazabilidad" as L2 {
    estado : NO MET
    causa : NFR-002 sin arista; NFR-001 y NFR-003 si registrados
  }
  class "LCO-7 gobierno del cambio" as L7 {
    estado : MET
    causa : ledger operativo, cero CR abiertas
  }
  class "LCO-8 baseline sin Mayor abierto" as L8 {
    estado : NO MET
    causa : 2 Mayores abiertos de esta lente
  }
}

UCM --> L2
SS --> L2
SAD --> L2
DC --> L7
CR --> L7
TES --> L8
SAD --> L8

note bottom of SAD
  Los dos FAIL del SAD son de la misma familia:
  el requisito existe y la cualidad esta declarada,
  pero la arista no esta publicada y el rotulo
  fecha el documento en la convocatoria anterior.
end note
note bottom of TES
  Su unico FAIL es de evidencia, no de conclusion:
  la cadena de integracion funciona, pero el
  documento publica un tracker vacio y dos runs
  superados en lugar del estado medido.
end note
@enduml
```

**Estado del SCM, leído como evidencia y no como supuesto.** La build del proyecto está en `success`: pipeline `.github/workflows/ci.yml`, run 48513561171, commit `9b0d4c9f0430fd918bc0dc402acf9c4e2f1d8d12` sobre `main`, completada 2026-12-10T09:21:15Z. Ningún pull request abierto: no hay trabajo sin integrar que la puerta deba disponer, y ninguna rama `ready-for-review` esperando revisión. El tracker contiene una entrada — el Issue #2, cerrada con `cr:complete`, el CR de registro de nomenclatura — y ninguna abierta. En Inception no existe código de producto que juzgar.

**Lo que esta lente no comprueba en esta fase.** El Iteration Assessment se escribe en el punto de evaluación que corre después de esta revisión y no puede describir la iteración que se revisa: su ausencia no es hallazgo ni condición de la puerta, y tampoco lo es que el Iteration Plan no nombre los hallazgos emitidos hoy. Los seis opcionales se auditaron contra su condición §5.2 y ninguno salta en Inception — los tres sujetos a fase se re-evalúan en Elaboration.

### Business Reviewer lens
<!-- review: Inception I3 -->

**Veredicto de lente: BR-OK-INACTIVE sostenido.** Business Modeling no aplicable en esta convocatoria; cero hallazgos. La evaluación es de puerta LCO para la lente de negocio: ¿el estado de la disciplina sostiene el dictamen de inactividad, y el puente negocio→sistema está íntegro?

**Escenario de modelado de negocio: ninguno de los seis aplica.** No se revisa contra estándar de Organization Chart, Domain Modeling, One Business Many Systems, Generic Business Model, New Business ni Revamp. La razón no es que falte el artefacto: es que las tres áreas de alcance sustituyen procesos ya automatizados uno a uno (Excel de fichajes, correo masivo de noticias, PDF de teléfonos) sin rediseñar ningún proceso, y toda decisión de negocio llega fijada por regla declarada (CON-004..CON-013, CON-026). Un escenario elegido aquí sería un escenario inventado, y aplicarle su estándar de completitud produciría defectos falsos.

```plantuml
@startuml BRLCO3_Coverage
title Lente de negocio - mapa de cobertura del modelado de negocio y del puente negocio->sistema (Inception It-3)
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Inventario de modelado de negocio - ausencias con sustituto verificado" #D5E8D4 {
  class "BUC-NNN" as BUC {
    inventario : 0
    cobertura de realizaciones : 0 de 0
    sustituto : UC-001..UC-012 + SAD
  }
  class "Trabajadores y entidades" as WE {
    inventario : 0
    disposicion de automatizacion : no aplica
    sustituto : CON-026, CON-012
  }
  class "Realizaciones de negocio" as REAL {
    inventario : 0
    cobertura N de M : no aplica
    sustituto : Use-Case Specifications
  }
  class "Glosario" as GLO {
    inventario : excluido
    sustituto : CON-033
  }
}

package "Puente negocio->sistema - 13 de 13 FR con arista Refines" #DAE8FC {
  class "FR-001 + FR-013" as P1 {
    uc : UC-001
    link : Refines
  }
  class "FR-002 / FR-003" as P2 {
    uc : UC-002, UC-003
    link : Refines
  }
  class "FR-004 + FR-005" as P3 {
    uc : UC-004, UC-005
    link : Refines
  }
  class "FR-006 a FR-010" as P4 {
    uc : UC-006 a UC-010
    link : Refines
  }
  class "FR-011 + FR-012" as P5 {
    uc : UC-011, UC-012
    link : Refines
  }
  class "Integridad del puente" as P6 {
    FR con fila Refines : 13 de 13
    UC sin FR de origen : 0 de 12
    FR sin UC que lo refine : 0 de 13
  }
}

package "Disposicion de la lente" #FFF2CC {
  class "Veredicto" as V {
    dictamen : BR-OK-INACTIVE sostenido
    criterios seccion 4 re-auditados : 4 de 4
    CR abierta que re-dispare : 0
  }
  class "Hallazgos de esta lente" as H {
    criticos : 0
    mayores : 0
    menores : 0
  }
  class "Efecto en la puerta LCO" as E {
    razon para bloquear : 0
    razon para sancionar : 0
    deuda de negocio para Elaboration : 0
  }
}

BUC -[hidden]- WE
WE -[hidden]- REAL
REAL -[hidden]- GLO
P1 -[hidden]- P3
P3 -[hidden]- P6
V -[hidden]- H

BUC ..> P6 : sustituido por
WE ..> P6 : sustituido por

note bottom of BUC
  Sin BUC no hay realizacion que cuantificar: la cobertura se
  declara 0 de 0 en vez de omitirse, para que la ausencia sea
  un dato auditado y no un hueco.
end note
note bottom of P6
  La tabla Traceability del Use-Case Model tiene doce filas Refines,
  una por UC, con su FR en Traces From. FR-001 y FR-013 convergen en
  UC-001: trece requisitos declarados, doce casos de uso, ninguna
  arista huerfana en ningun sentido.
end note
@enduml
```

| Criterio de esta lente | Qué se verificó, y dónde |
|---|---|
| Escenario de modelado | Ninguno de los seis aplica; se verifica el dictamen §4 del Development Case contra el alcance declarado, no contra la declaración de su autor |
| Completitud de casos de uso de negocio | No aplica: cero BUC. La ausencia se declara con sustituto, no se omite |
| Cobertura de realizaciones | 0 de 0 BUC; ninguna realización exigible en Inception y ninguna posible sin BUC |
| Puente de derivación | Trece FR declarados, doce UC, doce filas `Refines` sin huérfano en ningún sentido; sin trabajadores que anotar ni entidades que mapear, por CON-026 y CON-012 |
| Reglas de negocio | Diez reglas declaradas, cada una con ID, fuente, adjunción y condición verificables |
| Cobertura de interesados | Cuatro STK declarados cubren las tres áreas de alcance y las dos partes externas que las habilitan (Infraestructura opera AD y Keycloak) |
| Re-disparo por cambio | Cero Peticiones de Cambio abiertas hacia un artefacto en el ledger de esta iteración |

**Verificación de entrada.** Artefactos leídos en esta convocatoria: Development Case (Disciplines and Intensity), Vision (Assumptions and Dependencies), Use-Case Model (Traceability), Supplementary Specification (Functionality), Change Request (Decisions and Status). Criterio de salida evaluado por esta lente: ninguno propio — el dictamen de negocio no mueve ningún LCO; su efecto es retirar una causa de bloqueo, no aportar una de sanción.

### Management Reviewer lens
<!-- review: Inception I3 -->

Tercera convocatoria de la puerta LCO. La lente de gestión juzga criterios de salida, no la madurez de un producto: Inception no produce producto que verificar. Once artefactos evaluados, ocho criterios de salida adjudicados uno a uno, doce comprobaciones de gestión ejecutadas contra el artefacto y contra el grafo de trazas.

**Insumos leídos.** Development Case (tailoring y disparadores opcionales), Vision, Use-Case Model (columna de volatilidad y Traceability), Supplementary Specification, Software Architecture Document, Iteration Plan (hoja de ruta y criterios de salida), Risk List (registro, puntuación, tratamiento y aristas), Test Evaluation Summary, Change Request (Decisions and Status), Iteration Assessment y el ledger de hallazgos de los once artefactos. El estado de las aristas se verificó consultando el grafo del proyecto, no leyendo la prosa que el artefacto publica sobre él.

**Comprobaciones de gestión aplicadas, además de los ocho criterios de salida.** Conformidad del Development Case con la línea base IARI; justificación de cada disparador opcional contra su condición; puntuación de los cinco riesgos contra la escala del producto y aceptación anclada en CON-032; ausencia de cifras sin fuente; ausencia de unidades de esfuerzo humano y de fechas proyectadas; coherencia entre la decisión del stakeholder sobre la línea base de BG-001 y los tres artefactos que la mencionan; propiedad de medición de cada objetivo de negocio; completitud de las cuatro dimensiones de salud.

```plantuml
@startuml MRLCO3_Compliance
title Criterios de salida del hito LCO - Inception It-3, tercera convocatoria
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "MET - 6 de 8" #D5E8D4 {
  class "LCO-1 Alcance y objetivos" as L1 {
    estado : MET
    13 FR refinan a UC-001..UC-012
    11 exclusiones publicadas
    confirmacion del stakeholder en esta convocatoria
  }
  class "LCO-3 Riesgos puntuados y aceptados" as L3 {
    estado : MET
    5 riesgos con P x I y banda del producto
    R001 9, R002 6, R003 8, R004 6, R005 12
    R004 sin captura en el proyecto, transferida a STK-001
    cierra : Risk List F1 de gestion
  }
  class "LCO-4 Plan de fases" as L4 {
    estado : MET
    9 iteraciones 3+2+3+1 y 4 puertas humanas
    sin fecha ni duracion inventada (CON-023)
    sin recorte de alcance para caber en una estimacion
  }
  class "LCO-5 Arquitectura candidata" as L5 {
    estado : MET
    4 subsistemas sobre el eje de cambio
    topologia de 2 nodos confirmada por el stakeholder
    Keycloak y AD fuera del despliegue, dentro de la red
  }
  class "LCO-6 Aceptacion verificable" as L6 {
    estado : MET
    AC-001, AC-002, AC-003 y AC-005 con evidencia por iteracion
    AC-004 y BG-003 fuera del ciclo, medidos por STK-002
  }
  class "LCO-7 Gobierno del cambio" as L7 {
    estado : MET
    ledger Change Request con regimen cr:*
    ninguna CR abierta hacia un artefacto
  }
}

package "NO MET - 2 de 8" #F8CECC {
  class "LCO-2 Frontera y trazabilidad" as L2 {
    estado : NO MET
    NFR-002 sin enlace en el grafo del proyecto
    tabla Traceability sin NFR-002 en Traces From
    hallazgo : Software Architecture Document F4
  }
  class "LCO-8 Baseline sin Critico ni Mayor" as L8 {
    estado : NO MET
    dos Mayores registrados en esta convocatoria
    hallazgo : Software Architecture Document F4
    hallazgo : Test Evaluation Summary F4
  }
}

L1 -[hidden]- L3
L3 -[hidden]- L4
L4 -[hidden]- L5
L5 -[hidden]- L6
L6 -[hidden]- L7
L2 -[hidden]- L8

note bottom of L2
  Verificado contra el grafo del proyecto y no contra la prosa
  del artefacto: NFR-002 no figura como origen ni como extremo
  de ninguna arista, aunque Quality y ADR-005 la usen como
  criterio de la topologia.
end note
note bottom of L8
  La linea base no esta libre de Mayores, y por eso la fase no
  se sanciona. Los dos hallazgos son de la lente tecnica y no
  se re-emiten aqui: la severidad es del criterio y el criterio
  ya se aplico una vez.
end note
@enduml
```

| Criterio de salida | Estado | Evidencia que lo sostiene |
|---|---|---|
| LCO-1 — Alcance y objetivos confirmados | MET | 13 FR refinan a UC-001..UC-012; doce UC sin huérfano en ningún sentido; once exclusiones publicadas; ninguna funcionalidad no declarada; alcance y objetivos confirmados por el stakeholder en esta convocatoria (`Stakeholder confirmation: CONFIRMED`) |
| LCO-2 — Frontera del alcance y trazabilidad | NO MET | El grafo no registra ninguna arista para NFR-002 — ni de origen ni de destino —, aunque la tabla Quality y ADR-005 la usan como criterio de la topología de dos nodos; el requisito declarado no tiene camino de verificación (`Software Architecture Document#F4`) |
| LCO-3 — Riesgos puntuados y aceptados | MET | Cinco riesgos con probabilidad, impacto y banda del producto (R001 9 Significativa, R002 6 Moderada, R003 8 Moderada, R004 6 Moderada, R005 12 Significativa); R001, R002 y R005 aceptados al amparo de CON-032; R003 evita con etapa nombrada; R004 transferida a STK-001 sin captura en ninguna etapa del ciclo de vida — cierra `Risk List#F1` de esta lente |
| LCO-4 — Plan de fases ejecutable | MET | Nueve iteraciones 3+2+3+1 y cuatro puertas humanas; ninguna fecha de arranque ni duración por tramo proyectada (CON-023); ningún presupuesto de tokens fijado por el equipo; ningún recorte ni aplazamiento de alcance declarado |
| LCO-5 — Arquitectura candidata factible | MET | Cuatro subsistemas nombrados por lo que encapsulan y anclados a su caso de uso o invariante; identidad y auditoría como mecanismos transversales; topología de dos nodos confirmada por el stakeholder; Keycloak y AD fuera del despliegue y dentro de la red (CON-021) |
| LCO-6 — Criterios de aceptación verificables en el ciclo de vida | MET | AC-001, AC-002, AC-003 y AC-005 con producción y evidencia asignadas por iteración; AC-004 y BG-003 como resultado de negocio posterior medido por STK-002 con Infraestructura, fuera del proyecto |
| LCO-7 — Gobierno del cambio en pie | MET | Change Request publicado con el régimen `cr:*` vivo y el Issue del tracker como estado vivo; ninguna Petición de Cambio abierta hacia un artefacto |
| LCO-8 — Línea base sin Crítico ni Mayor abierto | NO MET | Dos Mayores abiertos en dos artefactos al cierre de esta convocatoria (`Software Architecture Document#F4`, `Test Evaluation Summary#F4`); cero Críticos |

**Criterio del punto del ciclo de vida.** Esta es una revisión de criterios de salida, no de completitud del producto ni de retrospectiva de la iteración. El Iteration Assessment se escribe en el punto de evaluación que corre después de esta revisión y no puede describir la iteración que se revisa: su ausencia de contenido de cierre no es hallazgo ni condición de la puerta. Lo mismo vale para el Iteration Plan y lo que nació después de escribirse: los hallazgos y las Peticiones de Cambio abiertos en esta iteración llegan al plan en el punto de evaluación posterior, y que el plan no los nombre no es defecto suyo. Los seis artefactos opcionales se auditaron contra su condición de disparo y ninguno salta en Inception; los sujetos a fase se re-evalúan en Elaboration.

### Review Coordinator lens
<!-- review: Inception I3 -->

Tercera convocatoria del hito LCO sobre los once artefactos persistidos y el estado observable del SCM. El evento se convocó sobre artefactos corregidos, no sobre un plan de corrección: siete de los siete hallazgos que REV-02 dejó abiertos están cerrados en el ledger por la lente que los emitió. Las tres lentes ejecutaron; ninguna quedó inactiva.

```plantuml
@startuml PortalLCO3_GateRoute
title Ciclo de convocatorias de la puerta LCO - tres celebradas y la ruta abierta
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightBlue|Inception It-1|
start
|#LightYellow|ReviewCoordinator|
:REV-01 - primera convocatoria del hito LCO;
|#LightGreen|Stakeholder STK-001|
:Confirmacion CONFIRMED; sancion REFUSED;
|#LightBlue|Inception It-2|
|#LightYellow|ReviewCoordinator|
:REV-02 - segunda convocatoria: 6 Mayor y 1 Menor abiertos;
|#LightGreen|Stakeholder STK-001|
:Confirmacion CONFIRMED; sancion REFUSED;
|#LightBlue|Inception It-3|
|#LightYellow|ReviewCoordinator|
:REV-03 - tercera convocatoria: 2 Mayor y 1 Menor abiertos;
|#LightGreen|Stakeholder STK-001|
:Confirmacion CONFIRMED; sancion REFUSED;
|#LightYellow|ReviewCoordinator|
:Registrar la iteracion requerida - la fase no se sanciona;
|#LightBlue|Inception It-4|
:Correccion de las tres acciones por sus propietarios;
|#LightYellow|ReviewCoordinator|
:REV-04 - cuarta convocatoria sobre los artefactos corregidos;
stop
@enduml
```

#### Participación y asignación de revisores

| Lente | Rol | Dominio que juzga | Ejecutó | Hallazgos propios en REV-03 |
|---|---|---|---|---|
| Técnica | Reviewer | Requirements, Analysis & Design, Test, Configuration Management | Sí | 2 Mayor, 1 Menor |
| Negocio | BusinessReviewer | Business Modeling y el puente negocio→sistema | Sí | 0 |
| Autoridad | ManagementReviewer | Alcance, riesgos, calendario, coste, criterios de salida, sanción | Sí | 0 |
| — | CodeReviewer | Código de producto | No convocada | Inception no produce código |

La experticia está concordada con el artefacto: el diseño se juzga por la lente técnica, el modelado de negocio por la lente de negocio, y la sanción de fase solo por la autoridad que puede concederla. Business Modeling está inactiva por `business-process-led = false`, pero su lente evaluó igualmente: su dictamen de inactividad es una afirmación auditable, no un supuesto.

#### Criterio de entrada aplicado al evento

| Criterio | Estándar | Cumplimiento en REV-03 |
|---|---|---|
| Artefactos en estado objetivo | Producidos, no plantilla | Pass — 11 de 11 producidos; el Iteration Assessment es plantilla por diseño del proceso y no cuenta como defecto |
| Revisores asignados con experticia concordante | Cada lente sobre su dominio | Pass — tres lentes, tres dominios |
| Agenda y criterios distribuidos antes del evento | Anterior a la revisión | Pass |
| Lente inactiva registrada como no evaluada | Nunca como aprobada | Pass — ninguna lente inactiva; CodeReviewer no convocada y sin artefacto en la fase |
| Hallazgos de la convocatoria anterior reconciliados | Cerrados en el artefacto, no en el registro | Pass — 7 de 7 cerrados con la llamada de su lente emisora |

#### Criterios de salida del hito y adjudicación consolidada

| Criterio | Veredicto consolidado | Sustento |
|---|---|---|
| LCO-1 — Alcance y objetivos confirmados | MET | 13 FR refinan a UC-001..UC-012; doce UC sin huérfano en ningún sentido; once exclusiones publicadas y respetadas; alcance y objetivos confirmados por el stakeholder en esta convocatoria |
| LCO-2 — Frontera del alcance y trazabilidad | NO MET | El grafo no registra arista alguna para NFR-002, y la tabla Traceability del SAD no lo cita en `Traces From` — un requisito declarado sin camino de verificación (`Software Architecture Document#F4`) |
| LCO-3 — Riesgos puntuados y aceptados | MET | Cinco riesgos con probabilidad, impacto y banda del producto (R001 9, R002 6, R003 8, R004 6, R005 12); R001, R002 y R005 aceptados al amparo de CON-032; R003 evita con etapa nombrada; R004 transferida a STK-001 sin captura en el ciclo de vida — la condición que en REV-02 lo dejó en PARCIAL está cerrada |
| LCO-4 — Plan de fases ejecutable | MET | Nueve iteraciones 3+2+3+1 y cuatro puertas humanas; ninguna fecha de arranque, duración ni presupuesto de tokens fijado por el equipo (CON-023) |
| LCO-5 — Arquitectura candidata factible | MET | Cuatro subsistemas sobre el eje de cambio y dos mecanismos transversales; topología de dos nodos confirmada por el stakeholder; Keycloak y AD fuera del despliegue y dentro de la red (CON-021) |
| LCO-6 — Criterios de aceptación verificables en el ciclo de vida | MET | AC-001, AC-002, AC-003 y AC-005 con producción y evidencia por iteración; AC-004 y BG-003 como resultado de negocio posterior medido por STK-002 fuera del proyecto |
| LCO-7 — Gobierno del cambio en pie | MET | Change Request publicado con el régimen `cr:*` vivo y el Issue del tracker como estado vivo; cero Peticiones de Cambio abiertas hacia un artefacto |
| LCO-8 — Línea base sin Crítico ni Mayor abierto | NO MET | Dos Mayores abiertos en dos artefactos (`Software Architecture Document#F4`, `Test Evaluation Summary#F4`); cero Críticos |

## Findings
### Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

Tres hallazgos nuevos, dos Mayor y uno Menor, sobre once artefactos evaluados. Ninguno es de reapertura: los cinco defectos que esta lente dejó abiertos en REV-02 se cerraron en los artefactos y su cierre se registra en `Resolutions and Actions`. Los tres de hoy nacen de volver a medir el estado real — el grafo de trazas y el SCM — en vez de comprobar que la lista heredada se hubiera tachado.

```plantuml
@startuml ReviewerLCO3_DefectDistribution
title Distribucion de defectos de la lente tecnica - Inception It-3: 5 cerrados, 3 nuevos
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADOS en REV-03 - 5 de 5 del ledger de esta lente" #D5E8D4 {
  class "Vision F1" as C1 {
    severidad previa : Mayor
    criterio : consumed-defect
    defecto : columna Volatilidad propia
    cierre : Resolved - tabla sin columna, remite al UCM
  }
  class "Risk List F1" as C2 {
    severidad previa : Menor
    criterio : contained-defect
    defecto : Document Control en Iteracion 1
    cierre : Resolved - Iteracion 3, nodo sin iteracion
  }
  class "Iteration Plan F2" as C3 {
    severidad previa : Mayor
    criterio : consumed-defect
    defecto : UC-011 Medium donde es High
    cierre : Resolved - tabla sin volatilidad por fila
  }
  class "Software Architecture Document F3" as C4 {
    severidad previa : Mayor
    criterio : trace-gap
    defecto : 8 aristas Realizes SUSPECT
    cierre : Resolved - arbol sin SUSPECT, custodia fechada
  }
  class "Test Evaluation Summary F3" as C5 {
    severidad previa : Mayor
    criterio : consumed-defect
    defecto : unico CU en High donde son cuatro
    cierre : Resolved - cuatro High en todo el documento
  }
}

package "NUEVOS en REV-03 - lente tecnica" #F8CECC {
  class "Software Architecture Document F4" as N1 {
    severidad : Mayor
    criterio : trace-gap
    defecto : NFR-002 sin arista en el grafo
    defecto : ni en la tabla Traceability
    consumo : LCO-2 no puede leerse en MET
    consumo : el TES le asigna fase sin componente
    propietario : Software Architect
  }
  class "Test Evaluation Summary F4" as N2 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : publica el tracker vacio y dos runs superados
    defecto : contra el estado medido en esta iteracion
    consumo : contradice el Change Request del mismo hito
    consumo : sobre si el ledger de cambios existe
    propietario : Test Manager
  }
  class "Software Architecture Document F5" as N3 {
    severidad : Menor
    criterio : contained-defect
    defecto : prosa rotulada IT-2 y segunda convocatoria
    defecto : frente a un Document Control en It-3
    consumo : ninguno - el DC es dueno del campo
    propietario : Software Architect
  }
}

package "Criterios LCO que mueven los nuevos" #FFF2CC {
  class "LCO-2" as L2 {
    antes : NO MET - cero SUSPECT ya resuelto
    ahora : NO MET - NFR-002 sin arista
  }
  class "LCO-8" as L8 {
    antes : NO MET - 4 mayores
    ahora : NO MET - 2 mayores de esta lente
  }
}

C1 -[hidden]- C2
C2 -[hidden]- C3
C3 -[hidden]- C4
C4 -[hidden]- C5

N1 --> L2
N2 --> L8
N3 --> L8

note bottom of N1
  Los cinco cierres despejaron el camino pero no
  cubrieron el universo: las ocho aristas SUSPECT
  se revisaron y NFR-002, que nunca estuvo en la
  lista de nadie, seguia sin arista.
end note
note bottom of N2
  Dos de los tres nuevos nacen de mirar el estado
  medido en vez de la lista heredada: el grafo y el
  SCM. El defecto no estaba en lo que el equipo
  corrigio, sino en lo que nadie volvio a medir.
end note
@enduml
```

#### Software Architecture Document — Software Architecture Document#F4 (Major)

NFR-002 queda fuera del grafo de trazas y de la tabla Traceability: es el único requisito declarado sin arista alguna. El árbol de trazas imprime NFR-001 → COMP-002 y NFR-003 → COMP-006, pero NFR-002 no aparece ni como raíz ni como extremo de ninguna arista — la consulta de sus enlaces descendentes devuelve vacío —, y la tabla Traceability del SAD tiene seis filas, COMP-002 a COMP-007, y ninguna lo cita en `Traces From`. El artefacto sí afirma la cualidad: la tabla Quality dedica su primera fila a «Disponibilidad (NFR-002)» y ADR-001 y ADR-005 la usan como criterio de la topología de dos nodos, de modo que un requisito declarado conduce decisiones arquitectónicas sin que el grafo registre dónde se realiza. El criterio de salida LCO-2 — frontera del alcance y trazabilidad — no puede leerse en MET mientras un requisito declarado no tenga camino de verificación, y el Test Evaluation Summary ya se ve obligado a asignarle fase de verificación sin poder decir qué componente lo soporta.

**Remediación:** añadir la arista que falta a la tabla Traceability del SAD, con NFR-002 en la columna `Traces From` del componente que la soporta y Link Type `Derives` — el runtime de COMP-002, cuya disponibilidad se mide, y/o el nodo de base de datos de ADR-005 si el arquitecto juzga que la cualidad se reparte —, y registrarla en el grafo para que el árbol la imprima. No basta con nombrarla en Quality: la tabla publica las aristas, y hasta que la fila exista el requisito declarado no tiene camino de verificación. Revisar en el mismo movimiento que las filas de `Traces From` cubren los tres NFR — NFR-001 y NFR-003 ya están; NFR-002 es el que falta — y que ninguna otra cualidad declarada queda solo en prosa.

#### Test Evaluation Summary — Test Evaluation Summary#F4 (Major)

La evidencia SCM que el documento publica como señal de calidad no corresponde al estado observable. Afirma que «el tracker de issues no registra ninguna entrada (consulta en estado all, sin filtro de etiquetas)» cuando el tracker registra el Issue #2, cerrado con `cr:complete`, y cita dos builds — run 48380359101 y, como referencia del proyecto, run 48379080922 — superadas por el run vigente 48513561171 sobre el commit `9b0d4c9f`. El error no es cosmético: el artefacto Change Request de este mismo hito declara «cero Issues abiertas en el tracker; el historial completo contiene una única CR (Issue #2) cerrada con cr:complete» y apoya en ello la materialización del criterio de salida 6 del Iteration Plan. Dos artefactos de la misma puerta publican hechos contradictorios sobre estado observable, y quien lee el Test Evaluation Summary para juzgar la cadena de integración concluye que el ledger de cambios no existe, que es exactamente lo que ese criterio exige que exista. La conclusión cualitativa del documento — la cadena de integración funciona — sigue siendo cierta; la evidencia que la sostiene está mal transcrita y desactualizada, y el dato caducado es anterior a la iteración que el documento describe.

**Remediación:** reescribir el párrafo de señales SCM sobre el estado medido en esta iteración: el tracker contiene una entrada, el Issue #2, cerrada con `cr:complete` y cero abiertas; la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171, `success` sobre el commit `9b0d4c9f` en `main`. Retirar los dos números de run superados sin conservarlos como referencia y no volver a citar como vigente una consulta que no se ha repetido en la iteración que el documento describe. Contrastar la fila con el Change Request § Decisions and Status antes de publicar, para que las dos fuentes de la puerta no discrepen sobre el mismo hecho observable.

#### Software Architecture Document — Software Architecture Document#F5 (Minor)

El SAD se rotula a sí mismo en una convocatoria anterior a la que lo juzga. Architectural Representation abre con «Versión Inception IT-2» y cierra el párrafo con «Esta es la arquitectura candidata para la segunda convocatoria del hito LCO», mientras el Document Control del mismo artefacto declara Iteración 3 y estado «pendiente de la tercera convocatoria LCO», y la sección Custodia de trazas ya registra trabajo fechado en It-3. La arquitectura que se lleva a la puerta incluye la revisión de la custodia de trazas de esta iteración, de modo que la cifra de la prosa la sitúa en la convocatoria equivocada. Ningún otro rol construye sobre ese rótulo y ningún criterio de salida depende de él: el estado verificable de la iteración es el que registra el Document Control.

**Remediación:** llevar la prosa de Architectural Representation al estado vigente — nombrar la arquitectura candidata de la tercera convocatoria del hito LCO — y hacer que cualquier referencia a IT-2 describa solo lo que se estableció entonces, sin fechar la versión del documento en la prosa. El Document Control es el dueño del campo de iteración; ninguna otra línea del artefacto debe publicar una cifra distinta.

#### Lo que esta lente verifica y sostiene — sin hallazgo

**Use-Case Model.** Cerrado sin defecto. Doce CU, cada uno citando su FR declarado, sin un solo UC huérfano ni un FR sin realización; la autenticación, la auditoría y el reintento viven donde deben — mecanismos transversales, no casos de uso — y FR-013 se modela como flujo A1 de UC-001 en vez de abrir un CU de sincronización. La columna de volatilidad publica un solo valor por CU, con su criterio de elección, y los cuatro High (UC-001, UC-004, UC-005, UC-011) son los que el SAD declara como eje de cambio. La tabla Traceability tiene doce filas `Refines`, una por UC, cada una con su FR en `Traces From`; el árbol de trazas las recorre sin elemento huérfano.

**Supplementary Specification.** Cerrado sin defecto. La lista de auditoría es la cerrada del stakeholder — publicar, editar, despublicar, asignar categoría y corregir/insertar fichaje, con valor anterior y motivo solo en la corrección — y declara expresamente que destacar no se audita, sin marca `[DERIVED]` y sin presentar la decisión como pendiente. El arrastre que ese defecto tenía sobre el SAD, el Use-Case Model y el TES se retiró de los tres.

**Development Case.** Conformidad con la línea base IARI verificada: 26 roles sin redefinir, propiedad primaria de los artefactos CORE intacta, ningún artefacto fuera del universo CORE más opcionales, ninguna fusión de roles, y los dos veredictos de clasificación registrados con su fundamento. Los seis disparadores opcionales se auditaron uno a uno contra su condición §5.2 y los seis «sin disparo» se sostienen contra los hechos del proyecto: cuatro familias de datos con cinco entidades contadas y sin migración (CON-029) mantienen el Modelo de Datos bajo el umbral, y el Prototipo de UI no dispara porque CON-030 fija la capa visual sin decisión pendiente.

**Change Request.** Cerrado sin defecto. El ledger existe, publica el registro de decisiones de la junta con su análisis de impacto, remite al Issue del tracker como estado vivo y opera bajo el régimen de etiquetas `cr:*`. Cero Peticiones de Cambio abiertas hacia un artefacto: los tres hallazgos de hoy se registran como findings de esta lente y no como órdenes de cambio, porque ninguno excede el contenido que su propietario ya posee.

**Vision, Iteration Plan y Risk List.** Los tres cerrados en las secciones donde esta lente los halló. El Vision retiró la columna de volatilidad y cada función remite al UC que la realiza. El Iteration Plan eliminó el valor de volatilidad por fila y su prosa describe lo que la tabla hace. El Risk List está en Iteración 3, con el nodo del diagrama rotulado por lo que el nodo es.

**Software Architecture Document, vistas distintas de las que portan hallazgo.** La Vista Lógica sigue el eje de cambio con cuatro subsistemas nombrados por lo que encapsulan y dos mecanismos transversales. La Vista de Despliegue mantiene la topología de dos servidores confirmada por el stakeholder y deja Keycloak y AD en un nodo interno, fuera del despliegue del proyecto — el login no cruza la frontera corporativa (CON-021). La Vista de Datos declara las cuatro familias con una casa por familia. La tabla Traceability no copia ninguna arista: los inputs declarados figuran en `Traces From` y `Traces To` contiene solo `DependsOn`.

### Business Reviewer lens
<!-- review: Inception I3 -->

**Ningún hallazgo emitido por esta lente en esta convocatoria.** No es abstención: es el resultado de auditar. Bajo `business-process-led = false` re-verificado, las clases de defecto que esta lente existe para detectar no tienen portador — no hay caso de uso de negocio que juzgar por completitud, ni trabajador del que exigir una disposición de automatización, ni entidad de la que exigir un mapeo a clase de análisis, ni realización de la que cuantificar cobertura. Lo que se registra abajo es lo que sí se verificó y la evidencia que lo sostiene.

```plantuml
@startuml BRLCO3_RuleAudit
title Reglas de negocio declaradas - estandar de audibilidad (ID / fuente / adjuncion / condicion verificable) y decision del stakeholder incorporada
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Diez reglas declaradas - cuatro propiedades PASS cada una" #D5E8D4 {
  class "CON-004 sAMAccountName = EmployeeId" as R1 {
    id : PASS
    fuente : PASS - declarada por el stakeholder
    adjuncion : UC-004, CON-012
    condicion : PASS - unico identificador garantizado
  }
  class "CON-005 dia sin salida -> vacio" as R2 {
    id : PASS
    fuente : PASS
    adjuncion : UC-004, CON-007
    condicion : PASS - ClockOut y HoursWorked vacios
  }
  class "CON-006 formato del CSV" as R3 {
    id : PASS
    fuente : PASS
    adjuncion : UC-004
    condicion : PASS - ocho columnas en orden fijo
  }
  class "CON-007 granularidad del par" as R4 {
    id : PASS
    fuente : PASS
    adjuncion : UC-001, UC-004
    condicion : PASS - un par por fecha natural
  }
  class "CON-008 regimen de correcciones" as R5 {
    id : PASS
    fuente : PASS
    adjuncion : UC-005
    condicion : PASS - quien, cuando, valor anterior, motivo
  }
  class "CON-009 invariante de destacada" as R6 {
    id : PASS
    fuente : PASS
    adjuncion : UC-009, UC-010
    condicion : PASS - una destacada, nunca automatica
  }
  class "CON-010 cuatro categorias cerradas" as R7 {
    id : PASS
    fuente : PASS
    adjuncion : UC-011, UC-012
    condicion : PASS - lista cerrada, no configurable
  }
  class "CON-011 categoria no manda acceso" as R8 {
    id : PASS
    fuente : PASS
    adjuncion : UC-004, UC-011
    condicion : PASS - dos sitios, sin valor por defecto
  }
  class "CON-013 solo datos corporativos" as R9 {
    id : PASS
    fuente : PASS
    adjuncion : UC-011
    condicion : PASS - sin informacion personal privada
  }
  class "CON-026 autorizacion en dos niveles" as R10 {
    id : PASS
    fuente : PASS
    adjuncion : todos los UC de gestion
    condicion : PASS - grupo HR de AD frente al resto
  }
}

package "Decision del stakeholder ya escrita en el artefacto" #DAE8FC {
  class "Auditar destacar - NO" as D1 {
    estado : decidido, no pendiente
    texto en Specification : lista cerrada de NFR-003
    marca DERIVED : ausente, correcto
    diagrama de alcance : rama marcada NO se audita
  }
}

package "Hallazgos de esta lente en la convocatoria" #F8CECC {
  class "Criticos" as H1 {
    cuenta : 0
  }
  class "Mayores" as H2 {
    cuenta : 0
  }
  class "Menores" as H3 {
    cuenta : 0
  }
}

R1 -[hidden]- R5
R5 -[hidden]- R10
H1 -[hidden]- H2

D1 ..> R10 : retira una obligacion no declarada
note bottom of D1
  La obligacion de auditar el destacado que el artefacto anadia por su
  cuenta fue declinada por el stakeholder y ya no figura en el texto ni
  como derivacion pendiente. Verificado en la seccion Functionality, no
  en el registro de cierre.
end note
note bottom of H2
  Cero hallazgos no es abstencion: es el resultado de auditar diez reglas,
  trece aristas FR->UC y cuatro ausencias, todas con sustituto declarado.
end note
@enduml
```

#### Development Case — veredicto §4 sostenido, sin hallazgo

El veredicto «Business Modeling INACTIVA» resiste la auditoría de esta tercera convocatoria. Los cuatro criterios de §4 se sostienen contra el alcance declarado y no contra la declaración de su autor: los requisitos llegan formulados como casos de uso de sistema (FR-001..FR-013 nombran UC01/UC02/UC03 en el propio Work Order); las tres áreas de alcance sustituyen procesos ya automatizados uno a uno; el rediseño de proceso está excluido explícitamente por las once exclusiones del Scope Statement; y ninguna decisión de negocio queda abierta, porque CON-004..CON-013 y CON-026 fijan por adelantado granularidad del par, régimen de correcciones, invariante de destacada, lista cerrada de categorías, propiedad del dato del empleado y los dos niveles de autorización. Sin decisión de negocio pendiente no hay trabajo de negocio que producir.

La comprobación de re-disparo que esta lente debe repetir cada iteración da negativo: el ledger de Peticiones de Cambio de esta iteración registra cero CR abiertas hacia un artefacto. Ni una CR ni una expansión de alcance han introducido rediseño de proceso desde la convocatoria anterior, de modo que el disparador de la disciplina sigue sin saltar. La sección Disciplines and Intensity mantiene una sola viñeta de Business Modeling, con el trabajo de la disciplina y su rol declarados inactivos en todas las fases.

#### Use-Case Model — cero secciones de negocio, correctamente, sin hallazgo

Cero casos de uso de negocio, cero trabajadores, cero entidades, cero realizaciones. Esa ausencia es el estado correcto, no el defecto que esta lente persigue. El puente negocio→sistema que a esta lente corresponde verificar está íntegro: la tabla Traceability publica doce filas `Refines`, una por UC, cada una con su FR declarado en `Traces From`; los trece FR declarados tienen camino y ningún UC queda sin origen. FR-001 y FR-013 convergen en UC-001, que es la forma correcta de modelar dos requisitos sobre el mismo proceso — una acción, una cola, una entidad — sin abrir un caso de uso de sincronización.

Las dos ausencias estructurales tienen sustituto declarado y verificado. Los actores no se derivan de trabajadores de negocio porque el modelo de autorización completo son dos niveles de pertenencia a grupos de AD (CON-026). La categoría del trabajador no se deriva de una entidad de negocio porque ya está fijada como lista cerrada de cuatro valores (CON-010) sobre una tabla local de dos columnas (CON-012).

#### Supplementary Specification — la orden prioritaria del stakeholder, verificada ejecutada, sin hallazgo

La acción que el stakeholder confirmó como primera prioridad —retirar la auditoría del destacado que él declinó— está ejecutada en el texto del artefacto, verificado en la sección Functionality y no en el registro de cierre: la entrada de Auditoría declara la lista cerrada de NFR-003 y afirma que destacar una noticia o quitarle el destacado no se audita, sin marca `[DERIVED]` porque la derivación fue declinada y no está pendiente; el diagrama de alcance de auditoría marca esa rama como «NO se audita» con la respuesta del stakeholder en su nota; y la frase de Integridad del rastro de noticias deja el destacado en alcance como función (FR-010, CON-009) y fuera de alcance solo su rastro.

Esto importa desde la lente de negocio por una razón precisa: una obligación de auditoría que el stakeholder no pidió habría sido una decisión de negocio inventada dentro de la capa que esta disciplina habría modelado si estuviera activa. Ya no está.

#### Vision — sin hallazgo desde esta lente

Los objetivos de negocio llegan declarados y cuantificados —BG-001 con su 50 %, BG-002 con su 100 %, BG-003 con su 80 % sobre 200 empleados—, que es lo que esta lente verificaría si hubiera modelado de negocio. El supuesto de la línea base de BG-001 que esta lente habría marcado `unsourced-figure` ya no existe: la sección Assumptions and Dependencies abre con la decisión del stakeholder —medición fuera de este proyecto, una vez entregado, como verificación retrospectiva— y la lista de supuestos provisionales no la contiene, de modo que no hay cifra cuantitativa sin fuente ni como cifra ni como marcador superviviente.

El defecto abierto sobre las reglas de negocio del Vision pertenece a la lente de gestión y su portador es el propio Vision, no un elemento de modelado de negocio. Esta lente no lo re-emite.

#### Riesgos — R001 y R002, leídos desde la lente de negocio, sin hallazgo

R001 (atributos LDAP no rellenos en las tres oficinas) es el único riesgo de esta disciplina: afecta a la calidad del dato de directorio que el portal lee, no a un modelado de negocio inexistente. Su tratamiento ya está en el registro y anclado en la concesión previa de la patrocinadora (CON-032), y la validación contra el AD real la hacen Infraestructura con RRHH antes del cierre de Elaboration (CON-027), fuera del trabajo planificable del equipo. R002 (adopción del fichaje digital) es un riesgo de resultado de negocio posterior a la entrega y comparte destino con BG-003 y AC-004, medidos fuera del proyecto. Ninguno de los dos exige activar Business Modeling: activarla no rellenaría un atributo de AD ni cambiaría un hábito de uso.

#### Lo que esta lente no aprueba ni desaprueba

Los defectos abiertos del hito pertenecen a sus portadores y ya están emitidos por la lente que los puede cerrar. Ninguno es un defecto de modelado de negocio y ninguno se resuelve activando Business Modeling. La severidad es del criterio y el criterio ya se aplicó una vez; re-emitirlos desde aquí contaría el mismo defecto dos veces sobre el mismo artefacto con dos propietarios.

### Management Reviewer lens
<!-- review: Inception I3 -->

**Cero hallazgos nuevos emitidos por esta lente.** Doce comprobaciones de gestión ejecutadas, ningún defecto que reúna un criterio de severidad. Los dos defectos que esta lente dejó abiertos en la convocatoria anterior están corregidos en los artefactos y su cierre se materializa en `Resolutions and Actions`. No se re-emite ningún defecto de otra lente: la severidad es del criterio y el criterio ya se aplicó una vez, de modo que los dos Mayores que impiden la sanción se citan aquí por su efecto sobre los criterios de salida y no se registran como hallazgos de esta lente.

```plantuml
@startuml MRLCO3_Findings
title Lente de gestion en REV-03 - dos cierres, cero defectos nuevos, dos hallazgos ajenos citados en el veredicto
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADOS por esta lente en REV-03 - 2 de 2 de su ledger" #D5E8D4 {
  class "Vision F1 de gestion" as C1 {
    severidad previa : Mayor
    criterio : consumed-defect
    defecto previo : el supuesto de la linea base de BG-001
    supervivia a la decision del stakeholder
    cierre : Resolved - decision escrita en dos secciones
  }
  class "Risk List F1 de gestion" as C2 {
    severidad previa : Mayor
    criterio : consumed-defect
    defecto previo : R004 programaba la captura en Transicion
    con el Project Manager como ejecutor
    cierre : Resolved - tratamiento, puntuacion y propietario
  }
}

package "NUEVOS de esta lente - 0" #EEEEEE {
  class "Ninguno" as N0 {
    comprobaciones ejecutadas : 12
    defectos : 0
    criterios de salida movidos : LCO-2 y LCO-8
    causa : los dos defectos son de otra lente
  }
}

package "CITADOS en el veredicto, no re-emitidos" #F8CECC {
  class "Software Architecture Document F4" as O1 {
    lente emisora : tecnica
    criterio : trace-gap
    defecto : NFR-002 fuera del grafo y de la tabla
    mueve : LCO-2 y LCO-8
  }
  class "Test Evaluation Summary F4" as O2 {
    lente emisora : tecnica
    criterio : consumed-defect
    defecto : evidencia SCM contra el estado medido
    mueve : LCO-8
  }
  class "Software Architecture Document F5" as O3 {
    lente emisora : tecnica
    criterio : contained-defect
    defecto : rotulo de version en Architectural Representation
    mueve : ningun criterio
  }
}

package "Criterios que el veredicto de esta lente adjudica" #DAE8FC {
  class "LCO-2" as L2 {
    veredicto : NO MET
  }
  class "LCO-8" as L8 {
    veredicto : NO MET
  }
  class "LCO-1 y LCO-3" as L13 {
    veredicto : MET
    nota : los dos que esta lente tenia en PARCIAL o condicionados
  }
}

C1 -[hidden]- C2
N0 -[hidden]- O1
O1 -[hidden]- O2
O2 -[hidden]- O3

O1 --> L2
O2 --> L8
O1 --> L8

note bottom of N0
  Cero defectos nuevos no es abstencion: es el resultado de auditar
  doce comprobaciones de gestion contra el artefacto y contra el
  grafo, incluida la que esta lente habia dejado en PARCIAL.
end note
note bottom of O2
  El unico defecto que esta lente podria haber emitido por su cuenta
  ya lo emitio la lente tecnica sobre el mismo portador. Re-emitirlo
  contaria dos veces el mismo defecto con dos propietarios.
end note
@enduml
```

#### Ledger del hito — lo que impide la sanción

| Hallazgo | Lente emisora | Criterio | Severidad | Propietario | Efecto sobre los criterios de salida |
|---|---|---|---|---|---|
| `Software Architecture Document#F4` | Reviewer | `trace-gap` | Mayor | System Analyst (custodio de trazas) | LCO-2 NO MET y LCO-8 NO MET |
| `Test Evaluation Summary#F4` | Reviewer | `consumed-defect` | Mayor | Test Manager | LCO-8 NO MET |
| `Software Architecture Document#F5` | Reviewer | `contained-defect` | Menor | Software Architect | Ninguno — no bloquea la puerta |

Cero Críticos. Ningún defecto abierto es de alcance, de calendario ni de presupuesto, y ninguno exige una decisión del stakeholder: los tres son correcciones de una línea en artefactos cuyo contenido ya es correcto, dentro de lo que su propietario ya posee. No se abre Petición de Cambio por ninguno, coherente con el ledger del Change Control Manager.

#### Lo que esta lente verificó y sostiene — sin hallazgo

**Alcance y objetivos.** Trece requisitos declarados, doce casos de uso, ninguna funcionalidad no declarada en ningún artefacto de la línea base, ninguna derivación promovida silenciosamente a alcance declarado y ninguna marca de derivación pendiente de respuesta. Las once exclusiones se publican y se respetan: los tres artefactos que podrían haberlas invadido — autoservicio de correcciones, archivo histórico de noticias, sincronización del dato del empleado — declaran su exclusión en lugar de rodearla. La auditoría del destacado, que la Especificación Complementaria había añadido por su cuenta, fue retirada y no reaparece en ningún artefacto.

**Riesgos.** Los cinco riesgos publican probabilidad, impacto y la banda que su producto manda, sin escala propia: R001 9 Significativa, R002 6 Moderada, R003 8 Moderada, R004 6 Moderada, R005 12 Significativa. La aceptación está anclada donde corresponde — R001, R002 y R005 en la concesión previa de la patrocinadora (CON-032) — sin invocar esa concesión para recortar o aplazar alcance declarado. Ningún riesgo usa una unidad de esfuerzo humano ni una fecha proyectada; los días de cola humanos figuran como riesgo y se registran al ocurrir. En Inception ningún riesgo baja de banda, y eso no es una lista estática: no hay producto ni prototipo en la fase que pueda retirar la causa de ninguno, de modo que lo que esta puerta juzga es la estructura del tratamiento — mitigación con etapa nombrada, evitación con etapa nombrada, o transferencia con propietario — y los cinco la tienen.

**Coste.** CON-023 declara que no hay presupuesto ni tope, y el equipo no ha fijado ninguno: ni el Iteration Plan ni el Test Evaluation Summary contienen una caja de tokens, un porcentaje de esfuerzo ni una cifra de gasto por tramo. Ninguna fase ha cerrado, de modo que no hay gasto medido que pronosticar, y ninguna decisión de alcance se ha tomado contra una estimación. Los dos relojes — tiempo de agente y días de cola humana — se mantienen separados y no se suman en ninguna línea.

**Calendario.** Nueve iteraciones y cuatro puertas humanas, sin fecha de arranque, sin duración por tramo y sin fecha de fin proyectada. La tercera iteración de Inception no es un desvío de alcance: es la contingencia declarada de R005 y el remedio que CON-032 nombra para un hito que se retrasa.

**Criterios de aceptación y objetivos de negocio.** Cada uno de los cinco criterios tiene producción y evidencia asignadas. AC-004 y BG-003 no son compuerta de ningún hito: son resultado de negocio posterior, medido por STK-002 con Infraestructura fuera del proyecto, y el hito PR se cierra sin esperar la ventana de tres meses. BG-001 se comprueba como verificación retrospectiva del stakeholder, una vez entregado, fuera de este proyecto — y esa decisión está ahora escrita en los tres artefactos que la mencionan, con un único punto de medición.

**Development Case.** Conformidad con la línea base IARI verificada: 26 roles sin redefinir, propiedad primaria de los artefactos CORE intacta, ningún artefacto fuera del universo CORE más opcionales, ninguna fusión de roles, ninguna disciplina activa declarada inactiva sin su condición. Los seis disparadores opcionales se auditaron uno a uno contra su condición y los seis «sin disparo» se sostienen contra los hechos del proyecto: cuatro familias de datos con cinco entidades y sin migración (CON-029) mantienen el Modelo de Datos bajo el umbral, el Prototipo de UI no dispara porque CON-030 fija la capa visual sin decisión pendiente, y el Plan de Pruebas no dispara porque el Iteration Plan fija el alcance de prueba por iteración. Ningún disparador se declaró encendido sin que su condición se sostenga.

**Gobierno del cambio.** El ledger de Peticiones de Cambio está publicado, con el régimen `cr:*` vivo y el Issue del tracker como estado vivo. Cero Peticiones de Cambio abiertas hacia un artefacto: los tres hallazgos de esta convocatoria son finding del ledger de revisión y no órdenes de cambio, porque ninguno excede el contenido que su propietario ya posee.

### Review Coordinator lens
<!-- review: Inception I3 -->

Ledger consolidado del hito, copiado del ledger SCM (`read_artifact_findings` sobre los once artefactos). Un finding está abierto mientras no lleve objeto de resolución: los siete heredados de REV-02 llevan la suya y están cerrados; los tres de esta convocatoria no. Cero Críticos, dos Mayores, un Menor.

```plantuml
@startuml PortalLCO3_ConsolidatedLedger
title Ledger consolidado del hito LCO - tercera convocatoria: 3 abiertos con propietario, 7 cierres verificados
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "ABIERTOS al cierre de REV-03" #F8CECC {
  class "Software Architecture Document#F4" as A1 {
    lente : Reviewer
    criterio : trace-gap
    severidad : Mayor
    defecto : NFR-002 sin arista ni fila
    propietario : Software Architect
    verifica : System Analyst (custodia)
    mueve : LCO-2 y LCO-8
  }
  class "Test Evaluation Summary#F4" as A2 {
    lente : Reviewer
    criterio : consumed-defect
    severidad : Mayor
    defecto : evidencia SCM contra el estado medido
    propietario : Test Manager
    mueve : LCO-8
  }
  class "Software Architecture Document#F5" as A3 {
    lente : Reviewer
    criterio : contained-defect
    severidad : Menor
    defecto : rotulo de version en la prosa
    propietario : Software Architect
    mueve : ningun criterio
  }
}

package "CERRADOS en REV-03 - 7 de 7 heredados de REV-02" #D5E8D4 {
  class "Lente tecnica - 5 cierres" as C1 {
    Vision F1 : columna de volatilidad retirada
    Risk List F1 : Document Control y nodo sin iteracion
    Iteration Plan F2 : sin volatilidad por fila
    Software Architecture Document F3 : 8 aristas limpias
    Test Evaluation Summary F3 : cuatro High
  }
  class "Lente de gestion - 2 cierres" as C2 {
    Vision F1 : decision de BG-001 escrita
    Risk List F1 : R004 transferida a STK-001
  }
}

package "Lentes ejecutadas en esta convocatoria" #DAE8FC {
  class "Reviewer - tecnica" as L1 {
    hallazgos : 2 Mayor y 1 Menor
    disposicion : APROBADO CON CAMBIOS
  }
  class "BusinessReviewer - negocio" as L2 {
    hallazgos : 0
    dictamen : BR-OK-INACTIVE
  }
  class "ManagementReviewer - autoridad" as L3 {
    hallazgos propios : 0
    veredicto : No-Go
    sancion : REFUSED
  }
}

package "Criterios de salida del hito" #FFF2CC {
  class "MET - 6 de 8" as K1 {
    LCO-1 Alcance y objetivos
    LCO-3 Riesgos puntuados y aceptados
    LCO-4 Plan de fases
    LCO-5 Arquitectura candidata
    LCO-6 Aceptacion verificable
    LCO-7 Gobierno del cambio
  }
  class "NO MET - 2 de 8" as K2 {
    LCO-2 : NFR-002 sin camino de verificacion
    LCO-8 : dos Mayor abiertos
  }
}

A1 -[hidden]- A2
A2 -[hidden]- A3
C1 -[hidden]- C2
K1 -[hidden]- K2

A1 --> K2
A2 --> K2
L1 --> A1
L3 --> K2

note bottom of A1
  Propietario resuelto en esta consolidacion: el Software Architect
  publica la fila por ser dueno del artefacto; el System Analyst la
  declara vigente como custodio de trazas.
end note
note bottom of L2
  Cero hallazgos no es abstencion: la lente audito el veredicto de
  inactividad y el puente negocio->sistema, y no re-emite defectos
  ajenos ni los aprueba.
end note
@enduml
```

#### Ledger consolidado del hito

| # | Hallazgo | Lente emisora | Criterio | Severidad | Propietario | Plazo | Efecto |
|---|---|---|---|---|---|---|---|
| 1 | `Software Architecture Document#F4` | Reviewer | `trace-gap` | Mayor | Software Architect | Inception It-4, antes de la cuarta convocatoria | LCO-2 NO MET y LCO-8 NO MET |
| 2 | `Test Evaluation Summary#F4` | Reviewer | `consumed-defect` | Mayor | Test Manager | Inception It-4, antes de la cuarta convocatoria | LCO-8 NO MET |
| 3 | `Software Architecture Document#F5` | Reviewer | `contained-defect` | Menor | Software Architect | Siguiente turno del propietario | Ninguno — no bloquea la puerta |

Ninguno de los tres exige una decisión del stakeholder: los tres son correcciones de contenido que su propietario ya posee. Ninguno es de alcance, de calendario ni de presupuesto, y ninguno abre Petición de Cambio — coherente con el ledger del Change Control Manager, que registra cero CR abiertas hacia un artefacto.

#### Software Architecture Document — Software Architecture Document#F4 (Major)

NFR-002 es el único requisito declarado sin arista en el grafo ni fila en la tabla `Traces From`. El árbol de trazas imprime NFR-001 → COMP-002 y NFR-003 → COMP-006; NFR-002 no aparece ni como raíz ni como extremo. El artefacto sí afirma la cualidad —la tabla Quality le dedica su primera fila y ADR-001 y ADR-005 la usan como criterio de la topología de dos nodos—, de modo que un requisito declarado conduce decisiones arquitectónicas sin que el grafo registre dónde se realiza. Mientras la arista no exista, LCO-2 no puede leerse en MET y el Test Evaluation Summary se ve obligado a asignarle fase de verificación sin poder nombrar el componente que la soporta.

**Remediación.** Publicar la fila de NFR-002 en la tabla Traceability del SAD con NFR-002 en `Traces From` del componente que la soporta y Link Type `Derives` —el runtime de COMP-002, cuya disponibilidad se mide, y/o el nodo de base de datos de ADR-005 si el arquitecto juzga que la cualidad se reparte—, registrarla en el grafo para que el árbol la imprima, y comprobar en el mismo movimiento que las filas de `Traces From` cubren los tres NFR declarados. No basta con nombrarla en Quality: la tabla publica las aristas.

**Propietario y verificación.** El Software Architect publica la fila por ser dueño del artefacto; el System Analyst la declara vigente como custodio de trazas, y el cierre lo materializa la llamada `resolve_artifact_finding` de la lente técnica. La lente de gestión asignó el mismo defecto al custodio de trazas: la consolidación lo resuelve abajo, en Conflictos, sin duplicar el hallazgo.

#### Test Evaluation Summary — Test Evaluation Summary#F4 (Major)

La evidencia SCM que el documento publica no corresponde al estado observable. Afirma que el tracker de issues no registra ninguna entrada cuando registra el Issue #2, cerrado con `cr:complete`, y cita dos builds superadas por el run vigente 48513561171 sobre el commit `9b0d4c9f`. El defecto alcanza a la puerta entera: el artefacto Change Request del mismo hito declara cero Issues abiertas con una única CR cerrada y apoya en ello la materialización de LCO-7, de modo que dos artefactos de la misma convocatoria publican hechos contradictorios sobre si el ledger de cambios existe. La conclusión cualitativa —la cadena de integración funciona— sigue siendo cierta; la evidencia que la sostiene está mal transcrita.

**Remediación.** Reescribir el párrafo de señales SCM sobre el estado medido: el tracker contiene el Issue #2 cerrado con `cr:complete` y ninguna abierta; la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171 en `success` sobre `9b0d4c9f` en `main`. Retirar los dos números de run superados sin conservarlos como referencia, y contrastar la fila con el Change Request § Decisions and Status antes de publicar.

**Propietario.** Test Manager; cierra la lente técnica.

#### Software Architecture Document — Software Architecture Document#F5 (Minor)

Architectural Representation abre con «Versión Inception IT-2» y cierra con «arquitectura candidata para la segunda convocatoria del hito LCO», mientras el Document Control del mismo artefacto declara Iteración 3 y la sección Custodia de trazas registra trabajo fechado en It-3. La arquitectura que se lleva a la puerta incluye la revisión de esta iteración, de modo que la cifra de la prosa la sitúa en la convocatoria equivocada. Ningún otro rol construye sobre ese rótulo y ningún criterio de salida depende de él: el campo de iteración pertenece al Document Control.

**Remediación.** Llevar la prosa al estado vigente y hacer que cualquier referencia a IT-2 describa solo lo que se estableció entonces, sin fechar la versión del documento en la prosa. Se corrige en el mismo turno y sobre el mismo artefacto que el hallazgo 1.

**Propietario.** Software Architect; cierra la lente técnica. No bloquea la puerta.

#### Conflictos entre lentes resueltos en esta consolidación

**Conflicto 1 — el propietario del `Software Architecture Document#F4` difiere entre dos lentes.** La lente técnica lo asigna al Software Architect; la lente de gestión, al System Analyst como custodio de trazas. Ambas lecturas describen trabajo real y distinto: uno es dueño del artefacto y de su tabla, el otro es dueño del grafo. Resolución: el Software Architect publica la fila en la tabla —es su sección y ninguna otra lente puede escribirla—, el System Analyst declara vigente la arista como custodio, y el cierre pertenece a la lente que emitió el hallazgo, la técnica. Se registra un solo propietario de la acción y un verificador nombrado, no dos propietarios del mismo defecto.

**Conflicto 2 — la lente de gestión cita dos Mayores y el ledger registra dos Mayores, pero no el mismo conjunto.** La lente de gestión cita `Software Architecture Document#F4` y `Test Evaluation Summary#F4`; el ledger SCM coincide exactamente. No hay discrepancia de universo en esta convocatoria, a diferencia de REV-02, donde la narrativa citaba cuatro y el ledger seis. Resolución: la cuenta de la consolidación se ancla al ledger —dos Mayores y un Menor— y se verifica que coincide con la que la autoridad adjudica a la puerta. Que coincidan es lo que permite afirmar que ningún Mayor quedó fuera del veredicto.

**Conflicto 3 — LCO-3 pasa de PARCIAL a MET.** En REV-02 la lente técnica lo declaraba PASS y la de gestión PARCIAL, y prevaleció PARCIAL porque `Risk List#F1` de gestión seguía abierto. Ese hallazgo está cerrado: el tratamiento de R004 declara «Ninguna dentro del proyecto», R004 figura transferida a STK-001 con P3×I2, y ninguna etapa del ciclo de vida alberga la captura. Resolución: LCO-3 pasa a MET, y el cambio de adjudicación se sostiene en un cierre verificado en el artefacto, no en una relectura del criterio. Es la única adjudicación que se mueve de PARCIAL a MET en esta convocatoria.

**Conflicto 4 — LCO-2 y LCO-8 siguen en NO MET por una causa distinta de la de REV-02.** En REV-02 se debían a ocho aristas `Realizes` en SUSPECT y a seis Mayores. Las ocho aristas están limpias y verificadas contra el grafo, y seis de los siete hallazgos están cerrados. Resolución: el veredicto se mantiene en NO MET, pero no por arrastre: NFR-002 nunca estuvo en la lista heredada de nadie y sigue sin arista. Se registra explícitamente que un criterio puede seguir incumplido por una causa nueva, para que la cuarta convocatoria no se lea como una repetición de la tercera.

**Conflicto 5 — la lente de negocio no emitió hallazgos.** No es abstención ni lente inactiva: auditó el veredicto §4 del Development Case contra el alcance declarado, verificó el puente negocio→sistema con trece FR, doce UC y doce filas `Refines`, y comprobó en el texto de la Especificación Complementaria que la orden prioritaria del stakeholder —retirar la auditoría del destacado— está ejecutada. Resolución: cuenta como lente ejecutada con cero hallazgos; no se le atribuye aprobación ni desaprobación de los defectos de las otras lentes, que declara expresamente ajenos, y no se le pide cerrar ninguno.

#### Ausencias registradas sin convertirlas en hallazgo

| Ausencia | Por qué no es hallazgo | Dónde queda registrada |
|---|---|---|
| Iteration Assessment en plantilla | Se escribe en el punto de evaluación posterior a esta revisión, por diseño del proceso | Ninguna acción |
| Iteration Plan no nombra los hallazgos de It-3 | Llegan al plan en el punto de evaluación posterior | Ninguna acción |
| Glosario no producido | Excluido por CON-033 — decisión declarada, no vacío | Development Case, disparadores opcionales |
| Modelo de Datos, Modelo de Despliegue, Prueba de Concepto, Prototipo de UI y Plan de Pruebas no producidos | Los seis disparadores se auditaron contra su condición; ninguno salta en Inception y los sujetos a fase se re-evalúan en Elaboration | Development Case, disparadores opcionales |
| Sin código de producto ni baseline etiquetada | Inception no produce código; no hay nada que integrar | Ninguna acción |
| CodeReviewer no convocada | No hay código de producto que revisar en la fase | Document Control, participación |

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

Cinco cierres de esta lente, todos verificados en el contenido corregido y no en el registro de cierre. Los tres hallazgos abiertos de hoy se asignan con propietario y se ordenan por precedencia única.

```plantuml
@startuml ReviewerLCO3_ResolutionLedger
title Cierres y acciones abiertas de la lente tecnica - Inception It-3
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADOS en REV-03 - verificados en el contenido" #D5E8D4 {
  class "Vision F1 - Resolved" as R1 {
    evidencia : tabla Features sin columna Volatilidad
    evidencia : nota que remite al UC de cada funcion
    verificado en : seccion Features leida
  }
  class "Risk List F1 - Resolved" as R2 {
    evidencia : Document Control en Iteracion 3
    evidencia : nodo «Registro de riesgos vigente»
    verificado en : Document Control y Risk Classification
  }
  class "Iteration Plan F2 - Resolved" as R3 {
    evidencia : tabla de CU con columnas CU, Nombre, Fuente, Tratamiento
    evidencia : UC-011 y UC-012 sin valor de volatilidad
    verificado en : Use Cases and Scenarios Addressed
  }
  class "Software Architecture Document F3 - Resolved" as R4 {
    evidencia : arbol de trazas sin SUSPECT en las 8 aristas
    evidencia : custodia fechada 2026-12-10 en la tabla Traceability
    verificado en : get_trace_chain + seccion Traceability
  }
  class "Test Evaluation Summary F3 - Resolved" as R5 {
    evidencia : cuatro High nombrados en Test Summary, Test Scope,
    evidencia : Estrategia de cobertura y diagrama de mision
    evidencia : insumos de Elaboration redirigidos a los cuatro
    verificado en : secciones Test Summary y Test Scope leidas
  }
}

package "ABIERTOS en REV-03 - lente tecnica" #F8CECC {
  class "Software Architecture Document F4 - Mayor" as A1 {
    criterio : trace-gap
    defecto : NFR-002 sin arista en el grafo ni en la tabla
    propietario : Software Architect
    plazo : antes de la tercera convocatoria del hito
    accion : publicar la fila Derives de NFR-002
  }
  class "Test Evaluation Summary F4 - Mayor" as A2 {
    criterio : consumed-defect
    defecto : evidencia SCM contra el estado medido
    propietario : Test Manager
    plazo : antes de la tercera convocatoria del hito
    accion : reescribir la fila sobre el run 48513561171
  }
  class "Software Architecture Document F5 - Menor" as A3 {
    criterio : contained-defect
    defecto : prosa rotulada IT-2 y segunda convocatoria
    propietario : Software Architect
    plazo : siguiente turno del propietario
    accion : llevar el rotulo a la tercera convocatoria
  }
}

package "Precedencia" #FFF2CC {
  class "Orden de ejecucion" as P {
    paso 1 : SAD F4 - la arista que falta mueve LCO-2
    paso 2 : SAD F5 - mismo artefacto, mismo turno, sin coste
    paso 3 : TES F4 - independiente, se ejecuta en paralelo
    ninguna : requiere decision del stakeholder
  }
}

R1 --> A1 : mismo turno distinto, sin dependencia
A1 --> A3 : mismo artefacto, se corrigen juntos
A2 --> P
A1 --> P
A3 --> P

note bottom of R4
  Este cierre no se apoya en el registro de la custodia:
  se apoya en que el arbol de trazas, consultado hoy,
  no imprime una sola marca SUSPECT en las ocho aristas
  de realizacion. Es el grafo el que confirma la revision.
end note
note bottom of P
  Ningun hallazgo abierto de esta lente pide una decision
  que solo el stakeholder pueda tomar. Por eso esta lente
  no emite REQUIRES_USER_INPUT.
end note
@enduml
```

#### Cierres verificados de esta lente

| Hallazgo | Severidad previa | Criterio | Qué se corrigió, y dónde se verificó |
|---|---|---|---|
| `Vision#F1` | Mayor | `consumed-defect` | La columna Volatilidad desapareció de la tabla Features: sus columnas son `#`, Función, Trazabilidad, Casos de uso que la realizan y Criterio de éxito observable; la nota que cierra la tabla declara que la volatilidad se lee en la columna única del Use-Case Model y que el artefacto no publica valores propios. Los motivos rechazados («el mecanismo está fijado», «formato y régimen fijados por regla declarada») ya no aparecen. Verificado en la sección Features. |
| `Risk List#F1` | Menor | `contained-defect` | El Document Control declara «Iteración 3 (Ciclo 1)» con el estado real, y el nodo del diagrama de clasificación pasó a «Registro de riesgos vigente», sin iteración en el título, de modo que no volverá a quedar atrás. Verificado en Document Control y Risk Classification. |
| `Iteration Plan#F2` | Mayor | `consumed-defect` | La tabla «Use Cases and Scenarios Addressed» ya no publica valor de volatilidad: sus columnas son CU, Nombre, Fuente y Tratamiento. Los dos valores falsos desaparecieron (UC-011 donde es High, UC-012 donde es Low) y la frase que autorizaba al plan a no reproducir la columna ahora describe lo que la tabla hace. Verificado en esa sección. |
| `Software Architecture Document#F3` | Mayor | `trace-gap` | Las ocho aristas de realización dejaron de estar SUSPECT: el árbol de trazas devuelve UC-002 a UC-005 → COMP-002, UC-006 a UC-008 → COMP-003 y UC-011 → COMP-004, todas `Realizes` limpias, sin marca ni rol pendiente. La tabla Traceability y la sección Custodia de trazas registran la revisión del custodio fechada 2026-12-10. Verificado en el grafo y en ambas secciones. |
| `Test Evaluation Summary#F3` | Mayor | `consumed-defect` | Las cuatro menciones a un único CU en Volatility: High se sustituyeron por la cifra real — cuatro: UC-001 (flujos A1, A2 y A3, con R003 en el A1), UC-004 y UC-005 (formatos de CON-006 y régimen de CON-008) y UC-011 (huecos de R001) — en Test Summary, Test Scope, Estrategia de cobertura y el diagrama de misión. Los insumos de prueba de Elaboration se corrigieron en consecuencia. Verificado en esas secciones. |

#### Acciones abiertas de esta lente

| # | Hallazgo | Criterio | Severidad | Propietario | Acción | Plazo |
|---|---|---|---|---|---|---|
| 1 | `Software Architecture Document#F4` | `trace-gap` | Mayor | Software Architect | Publicar la fila de NFR-002 en la tabla Traceability con el Link Type `Derives` y registrarla en el grafo, de modo que el árbol la imprima | Antes de la tercera convocatoria del hito |
| 2 | `Test Evaluation Summary#F4` | `consumed-defect` | Mayor | Test Manager | Reescribir la evidencia SCM sobre el estado medido: Issue #2 cerrado con `cr:complete` y cero abiertas; run 48513561171 en `success` sobre `9b0d4c9f`. Retirar los dos runs superados | Antes de la tercera convocatoria del hito |
| 3 | `Software Architecture Document#F5` | `contained-defect` | Menor | Software Architect | Llevar el rótulo de Architectural Representation a la tercera convocatoria; ninguna cifra de iteración fuera del Document Control | Siguiente turno del propietario |

**Precedencia.** El hallazgo 1 va primero: es el único que mueve un criterio de salida — LCO-2 no puede leerse en MET mientras un requisito declarado no tenga camino en el grafo — y su corrección es una fila en la tabla más el registro de la arista. El hallazgo 3 se corrige en el mismo turno del mismo propietario y sobre el mismo artefacto, sin coste añadido y sin dependencia con el primero. El hallazgo 2 es independiente de los otros dos y se ejecuta en paralelo: no toca ningún artefacto compartido y su fuente es el estado del SCM, no el SAD.

**Ninguna de las tres acciones requiere una decisión del stakeholder**, y por eso esta lente no emite `REQUIRES_USER_INPUT`: las tres son trabajo de sus propietarios sobre contenido que ya poseen. Ninguna recorta, aplaza ni reabre alcance declarado, y ninguna contradice la instrucción del stakeholder de no reabrir el alcance ni los objetivos ya confirmados — la confirmación de esta convocatoria se mantiene y LCO-1 sigue en MET.

### Business Reviewer lens
<!-- review: Inception I3 -->

**Acciones abiertas de esta lente: ninguna.** El ledger no registra ningún hallazgo emitido por esta lente con resolución nula, de modo que no hay cierre propio que verificar y no hay trabajo del Business Process Analyst que bloquee la puerta. Esta lente no encomienda acción a ningún rol.

```plantuml
@startuml BRLCO3_Disposition
title Disposicion de la lente de negocio - tercera convocatoria LCO
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "VEREDICTO: BR-OK-INACTIVE sostenido" #D5E8D4 {
  class "Business Modeling NO APLICABLE" as V {
    criterios seccion 4 re-auditados : 4 de 4 PASS
    CR abierta que re-dispare : 0
    hallazgos propios con resolucion nula : 0
    acciones encomendadas a otros roles : 0
    preguntas al stakeholder : 0
  }
}

package "Aprobados desde la lente de negocio" #D5E8D4 {
  class "Development Case" as DC {
    disposicion : sin hallazgo
    fundamento : 4 criterios de la seccion 4
  }
  class "Vision" as VIS {
    disposicion : sin hallazgo
    fundamento : BG cuantificados, linea base decidida
  }
  class "Use-Case Model" as UCM {
    disposicion : sin hallazgo
    fundamento : 12 filas Refines, 0 huerfanas
  }
  class "Supplementary Specification" as SS {
    disposicion : sin hallazgo
    fundamento : 10 reglas auditables, orden ejecutada
  }
  class "Change Request" as CR {
    disposicion : sin hallazgo
    fundamento : 0 CR abiertas hacia un artefacto
  }
}

package "Fuera del alcance de esta lente - citados" #EEEEEE {
  class "Hallazgos abiertos del hito" as OTH {
    portadores : Vision, SAD, TES
    lentes emisoras : tecnica y de gestion
    esta lente : no los re-emite ni los cierra
  }
  class "Glosario" as GL {
    estado : excluido por CON-033
    disposicion : no aplica
  }
}

package "Efecto sobre la puerta LCO" #FFF2CC {
  class "Razon para bloquear" as NO {
    cuenta : 0
  }
  class "Razon para sancionar" as YES {
    cuenta : 0
    nota : el dictamen lo componen las tres lentes
  }
  class "Deuda de negocio para Elaboration" as DEBT {
    cuenta : 0
  }
}

V --> DC
V --> VIS
V --> UCM
V --> SS
V --> CR
OTH --> NO
DEBT --> YES

note bottom of NO
  La orden prioritaria del stakeholder - no reabrir alcance ni
  objetivos ya confirmados - se respeta: esta lente no emite
  hallazgo que toque alcance, objetivos ni exclusiones.
end note
note bottom of DEBT
  Dictamen de esta lente: ni bloquea ni sanciona. Llega sin
  hallazgos y con la disciplina correctamente fuera de alcance.
end note
@enduml
```

**Reconciliación de la convocatoria anterior.** Cero cierres por esta lente, y por una razón que conviene dejar escrita: los defectos de REV-02 los emitieron las lentes técnica y de gestión, y solo la lente que los emitió puede cerrarlos. Esta lente no toca hallazgos ajenos, ni los re-emite, ni los rebaja.

**Condición de re-disparo, registrada para que no se pierda.** Esta lente vuelve a tener trabajo si una Petición de Cambio o una expansión de alcance introduce rediseño de proceso, exige validación de vocabulario de dominio, o deja una decisión de negocio sin resolver que hoy llega resuelta. En ese momento el veredicto §4 deja de sostenerse, Business Modeling pasa a activa y su ausencia se convierte en el defecto principal, con la exigencia del modelo de negocio completo —casos de uso de negocio, realizaciones con trabajadores y entidades, y anotaciones de automatización—. Mientras el ledger no registre tal CR, la condición no se cumple.

### Management Reviewer lens
<!-- review: Inception I3 -->

**Los dos hallazgos de esta lente, cerrados en el ledger.** Ambos se verificaron contra la sección corregida del artefacto y, donde el hallazgo lo pedía, contra el grafo de trazas — no contra la afirmación de cierre del propietario.

| Hallazgo | Verificación que sostiene el cierre | Evidencia |
|---|---|---|
| `Vision#F1` (gestión, Mayor) | El marcador `[ASSUMPTION]` desapareció y la decisión del stakeholder está escrita en dos secciones del artefacto; la frase «se mide al arrancar el proyecto» no figura en ninguna línea, y ninguna otra línea sitúa la captura dentro del proyecto | Problem Statement y Assumptions and Dependencies abren con la medición fuera del proyecto, una vez entregado, como verificación retrospectiva; BG-001 sigue declarado |
| `Risk List#F1` (gestión, Mayor) | El tratamiento de R004 se reescribió sobre la decisión; la puntuación se recalculó y el propietario se transfirió; no queda la planificación de Transición ni el Project Manager como ejecutor, ni un segundo punto de captura | Risk Mitigation and Contingency, R004: «Ninguna dentro del proyecto»; Risk Register: R004 transferida a STK-001, P3×I2=6 |

**Los siete hallazgos heredados de la convocatoria anterior, reconciliados.** Se verificaron en el artefacto, no en el registro de cierre: los cinco de la lente técnica y los dos de esta lente están corregidos y cerrados por la lente que los emitió.

```plantuml
@startuml MRLCO3_ClosureOrder
title Cierre de los siete hallazgos heredados y verificacion de esta lente - orden consolidado de REV-02
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#MediumSpringGreen|System Analyst|
start
:Cerrar Vision F1 tecnica y Vision F1 de gestion en el mismo turno (G1);
|#LightBlue|Project Manager|
:Cerrar Iteration Plan F2, Risk List F1 de gestion y Risk List F1 tecnica (G2);
|#LightGreen|Test Manager|
:Cerrar Test Evaluation Summary F3 (G3);
|#MediumSpringGreen|System Analyst|
:Cerrar Software Architecture Document F3 contra la Vista Logica corregida (G4, tras G1);
|#LightYellow|Management Reviewer|
:Verificar los siete contra la seccion del artefacto, no contra el registro de cierre;
note right
  La precedencia G1 antes de G4 existe porque el custodio de trazas
  cuenta sobre la columna de volatilidad que la Vision cita: revisar
  las aristas antes de esa correccion habria sellado una cobertura
  medida contra un valor viejo.
end note
if (los siete estan corregidos?) then (si)
  :Resolver los dos hallazgos de esta lente en el ledger;
  :Adjudicar los ocho criterios de salida del hito;
else (no)
  :Re-registrar el defecto bajo su findingKey, sin duplicarlo;
  note right
    La verificacion fue contra la seccion corregida y contra el grafo,
    no contra la afirmacion del propietario.
  end note
endif
stop

@enduml
```

**Acciones que esta lente ordena para la siguiente pasada.** Ninguna sobre artefactos propios: esta lente no deja defecto abierto. Las dos condiciones de la puerta tienen propietario y no dependen de una decisión del stakeholder.

| Orden | Acción | Propietario | Cierra |
|---|---|---|---|
| 1 | Publicar en la tabla Traceability del SAD la arista que falta para NFR-002, con NFR-002 en `Traces From` del componente que la soporta y `Derives` como tipo de enlace, y registrarla en el grafo para que el árbol la imprima | System Analyst (custodio de trazas) | `Software Architecture Document#F4` — LCO-2 |
| 2 | Reescribir el párrafo de señales SCM del Test Evaluation Summary sobre el estado medido: el tracker contiene la Issue #2 cerrada con `cr:complete` y ninguna abierta, y la build vigente es la del run 48513561171 sobre el commit `9b0d4c9f`; retirar los dos números de run superados | Test Manager | `Test Evaluation Summary#F4` — LCO-8 |
| 3 | Llevar la prosa de Architectural Representation al estado vigente, sin fechar la versión del documento en la prosa | Software Architect | `Software Architecture Document#F5` (Menor) |
| 4 | Convocar la cuarta convocatoria de la puerta LCO sobre los artefactos corregidos | Review Coordinator | Cierre de la fase |

**Lo que esta lente no ordena y no puede ordenar.** No ordena reabrir el alcance ni los objetivos: el stakeholder los confirmó en esta convocatoria, como en las dos anteriores. No ordena corregir el Iteration Plan por no nombrar los hallazgos de esta iteración — llegan al plan en el punto de evaluación posterior, por diseño del proceso. No ordena producir el Iteration Assessment, que se escribe después de esta revisión. No ordena ningún trabajo para Keycloak ni para Active Directory, que están fuera de este proyecto. No fija fecha, duración ni presupuesto para la siguiente pasada.

### Review Coordinator lens
<!-- review: Inception I3 -->

Siete cierres verificados y tres acciones abiertas en dos propietarios. Una sola precedencia: las dos acciones del SAD se ejecutan en el mismo turno y la del TES corre en paralelo porque no comparte artefacto ni fuente.

```plantuml
@startuml PortalLCO3_CorrectionChain
title Ruta de correccion para la cuarta convocatoria del hito LCO
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightYellow|ReviewCoordinator|
start
:Consolidar el ledger de REV-03: 7 cerrados y 3 abiertos;
:Tres acciones, dos propietarios, una sola precedencia;
|#LightBlue|Software Architect|
:Paso 1 - publicar la fila de NFR-002 en la tabla Traceability con Link Type Derives\ny registrarla en el grafo para que el arbol la imprima;
note right
  Software Architecture Document#F4
  Mayor, trace-gap: mueve LCO-2 y LCO-8
end note
:Paso 2 - llevar el rotulo de Architectural Representation al estado vigente,\nsin cifra de iteracion en la prosa;
note right
  Software Architecture Document#F5
  Menor, contained-defect: mismo turno, coste cero
end note
|#MediumSpringGreen|System Analyst|
:Declarar vigente la arista nueva como custodio de trazas;
|#LightGreen|Test Manager|
:Paso 3 - reescribir la evidencia SCM sobre el estado medido de la iteracion;
note right
  Test Evaluation Summary#F4
  Mayor, consumed-defect: independiente, en paralelo
end note
|#LightGreen|Reviewer|
:Cerrar los tres con resolve_artifact_finding de la lente que los emitio;
|#LightYellow|ReviewCoordinator|
if (Queda algun Critico o Mayor abierto?) then (si)
  :La convocatoria siguiente no se sanciona\ny la fase itera de nuevo;
else (no)
  :LCO-2 y LCO-8 pueden leerse en MET\ny la sancion vuelve al stakeholder;
endif
stop
@enduml
```

#### Cierres verificados en esta convocatoria

Siete hallazgos de REV-02 cerrados por la lente que los emitió, verificados en el contenido corregido y no en el registro de cierre.

| Hallazgo | Lente | Severidad previa | Qué se corrigió, y dónde se verificó |
|---|---|---|---|
| `Vision#F1` | Reviewer | Mayor | La columna Volatilidad desapareció de la tabla Features: sus columnas son `#`, Función, Trazabilidad, Casos de uso que la realizan y Criterio de éxito observable, y la nota que cierra la tabla declara que la volatilidad se lee en la columna única del Use-Case Model. Los motivos rechazados («el mecanismo está fijado», «formato y régimen fijados por regla declarada») ya no aparecen. Verificado en Features. |
| `Vision#F1` | Management Reviewer | Mayor | El marcador `[ASSUMPTION]` de la línea base de BG-001 desapareció y la decisión del stakeholder está escrita en Problem Statement y en Assumptions and Dependencies. «Se mide al arrancar el proyecto» no figura en ninguna línea. Verificado en ambas secciones. |
| `Risk List#F1` | Reviewer | Menor | Document Control en «Iteración 3 (Ciclo 1)» con el estado real, y el nodo del diagrama de clasificación rotulado «Registro de riesgos vigente», sin iteración en el título. Verificado en Document Control y Risk Classification. |
| `Risk List#F1` | Management Reviewer | Mayor | Mitigación de R004 en «Ninguna dentro del proyecto»; R004 transferida a STK-001 con P3×I2=6; sin planificación de Transición y sin el Project Manager como ejecutor; la arista R004 → BG-001 se mantiene. Verificado en Risk Mitigation and Contingency y Risk Register. |
| `Iteration Plan#F2` | Reviewer | Major | La tabla «Use Cases and Scenarios Addressed» tiene columnas CU, Nombre, Fuente y Tratamiento, sin valor de volatilidad por fila; UC-011 y UC-012 figuran como «Encuesta (Must)». La prosa ahora describe lo que la tabla hace. Verificado en esa sección. |
| `Software Architecture Document#F3` | Reviewer | Mayor | Las ocho aristas de realización dejaron de estar SUSPECT: UC-002..UC-005 → COMP-002, UC-006..UC-008 → COMP-003 y UC-011 → COMP-004, todas `Realizes` limpias, sin rol pendiente. La tabla Traceability y Custodia de trazas registran la revisión fechada 2026-12-10. Verificado en el grafo y en ambas secciones. |
| `Test Evaluation Summary#F3` | Reviewer | Mayor | Las cuatro menciones a un único CU en High se sustituyeron por los cuatro reales —UC-001, UC-004, UC-005 y UC-011— en Test Summary, Test Scope, Estrategia de cobertura y el diagrama de misión; los insumos de prueba de Elaboration nombran el detalle de los cuatro y después UC-009 y UC-010 por CON-009. Verificado en esas secciones. |

#### Acciones abiertas y orden de corrección

| Orden | Hallazgo | Acción que lo cierra | Propietario | Cierra |
|---|---|---|---|---|
| 1 | `Software Architecture Document#F4` | Publicar la fila de NFR-002 en la tabla Traceability con NFR-002 en `Traces From` del componente que la soporta y Link Type `Derives`, registrarla en el grafo y comprobar que las filas cubren los tres NFR declarados | Software Architect | Reviewer |
| 2 | `Software Architecture Document#F5` | Llevar la prosa de Architectural Representation a la tercera convocatoria, sin cifra de iteración fuera del Document Control | Software Architect | Reviewer |
| 3 | `Test Evaluation Summary#F4` | Reescribir la evidencia SCM sobre el estado medido: Issue #2 cerrado con `cr:complete` y ninguna abierta; run 48513561171 en `success` sobre `9b0d4c9f`; retirar los dos runs superados | Test Manager | Reviewer |

**Precedencia.** El orden 1 va primero: es el único que mueve un criterio de salida y su corrección es una fila de tabla más el registro de la arista. El orden 2 se ejecuta en el mismo turno y sobre el mismo artefacto, sin coste añadido y sin dependencia con el primero. El orden 3 es independiente y corre en paralelo: no toca artefacto compartido y su fuente es el estado del SCM. El System Analyst, como custodio de trazas, declara vigente la arista del orden 1 después de publicada — no publica la fila, y esa distinción es la que evita que el mismo defecto tenga dos propietarios.

**Ninguna de las tres acciones requiere una decisión del stakeholder.** Las tres son trabajo de sus propietarios sobre contenido que ya poseen, ninguna recorta, aplaza ni reabre alcance declarado, y ninguna contradice la instrucción del stakeholder de ejecutar el orden priorizado sin reabrir el alcance ni los objetivos ya confirmados.

#### Métricas de efectividad de la revisión

| Indicador | REV-01 | REV-02 | REV-03 | Lectura |
|---|---|---|---|---|
| Artefactos en alcance con revisión formal | 11 de 11 | 11 de 11 | 11 de 11 | Cobertura completa en las tres convocatorias; ningún artefacto de la fase llega a la puerta sin revisión formal |
| Hallazgos heredados cerrados en la convocatoria siguiente | — | 10 de 10 | 7 de 7 | El cierre se mantiene en el 100 %: ningún defecto de una convocatoria sobrevive a la siguiente |
| Hallazgos nuevos por convocatoria | 12 | 7 | 3 | Defectos nuevos en descenso monótona a lo largo de la fase |
| Hallazgos nuevos con propietario y plazo asignados | 12 de 12 | 7 de 7 | 3 de 3 | Ningún hallazgo queda sin dueño ni sin plazo al cerrar el evento |
| Hallazgos vencidos al cierre | 0 | 0 | 0 | Ninguna deuda de revisión escalada al Project Manager |
| Críticos abiertos al cierre | 1 | 0 | 0 | El único Crítico de la fase —la auditoría del destacado— se cerró en REV-02 y no ha reabierto |
| Artefactos con hallazgo abierto al cierre | 6 | 5 | 2 | Concentración decreciente de la deuda de revisión |
| Defectos de reapertura (mismo defecto re-emitido) | — | 0 | 0 | Los cierres se verifican en el contenido, no en el registro: ninguna corrección resultó cosmética |

**Interpretación.** La fase converge: en tres convocatorias los defectos nuevos cayeron de 12 a 3, los artefactos con deuda de 6 a 2, y el 100 % de los hallazgos de cada convocatoria se cerró en la siguiente sin reapertura. La caída no es señal de un proceso que pierde rigor sino de un proceso que se está agotando el universo de defectos: los dos Mayores que quedan no estaban en ninguna lista heredada y se encontraron midiendo el estado real —el grafo y el SCM— en lugar de comprobar que la lista se hubiera tachado. Eso es precisamente lo que la tercera convocatoria probó que se puede hacer; también es la razón por la que la cuarta debe repetir la medición y no limitarse a verificar los tres cierres.

El coste de la revisión se mantiene fuera de toda unidad de esfuerzo humano: el proyecto no tiene presupuesto declarado de tokens (CON-023) y ninguna fase ha cerrado, de modo que no hay gasto medido que pronosticar y no se reporta ninguno. Los días de cola humana de las tres sanciones se registran al ocurrir en la Risk List, no aquí.

#### Orden del stakeholder para la cuarta convocatoria

El stakeholder ordena sobre esta convocatoria: «Podéis corregir y cerrar los findings?»

La orden alcanza a los tres hallazgos abiertos y a nada más. No añade condición, límite ni prohibición, no reordena la precedencia ya fijada y no reabre alcance ni objetivos. Los dos propietarios la ejecutan así:

| Orden | Hallazgo | Lo que la orden pide | Propietario |
|---|---|---|---|
| 1 | `Software Architecture Document#F4` | Corregir la ausencia de arista de NFR-002 y cerrar el hallazgo | Software Architect |
| 2 | `Software Architecture Document#F5` | Corregir el rótulo de versión y cerrar el hallazgo | Software Architect |
| 3 | `Test Evaluation Summary#F4` | Corregir la evidencia SCM y cerrar el hallazgo | Test Manager |

**La orden no sustituye la verificación.** Corregir es trabajo del propietario sobre su artefacto; cerrar es la llamada `resolve_artifact_finding` de la lente que emitió el hallazgo, después de comprobar que el defecto dejó de existir. La coordinación no declara cerrado ningún hallazgo por orden recibida, y este documento no registrará un cierre que el ledger SCM no materialice.

## Disposition
### Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Disposición de esta lente: APROBADO CON CAMBIOS.** Los cinco defectos que esta lente dejó abiertos en REV-02 están corregidos de verdad — verificados en el contenido, no en el registro de cierre —, y las dos correcciones de mayor peso, la fuente única de volatilidad y la revisión de las aristas de traza, se ejecutaron hasta el final: los cuatro artefactos que citaban la columna dejaron de reescribirla, y el árbol de trazas ya no imprime una sola marca SUSPECT. Lo que impide un cierre limpio son dos defectos que ninguna lista heredada contenía, y su forma es lo que los hace reseñables: los cinco cierres despejaron el camino pero no barrieron el universo. NFR-002 nunca estuvo en la lista de nadie y sigue sin arista; y la evidencia SCM del Test Evaluation Summary se escribió contra un estado que ya no era el vigente.

**Lo que esta lente aporta al veredicto del hito.** Dos Mayores y un Menor abiertos, ningún Crítico. Ninguno exige una decisión del stakeholder: uno se cierra publicando una fila que falta, otro midiendo un estado que ya está medido, y el tercero llevando un rótulo al día. No hay pregunta que elevar, y por eso esta lente no emite `REQUIRES_USER_INPUT`.

```plantuml
@startuml ReviewerLCO3_Disposition
title Disposicion de la lente tecnica ante la tercera convocatoria LCO
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0

package "Lo que los cierres de It-3 lograron" #D5E8D4 {
  class "5 de 5 cerrados" as CLOSED {
    sin reetiquetar : columna de volatilidad retirada de los 4 artefactos
    sin reetiquetar : Document Control con nodo sin iteracion
    sin reetiquetar : aristas revisadas, no solo declaradas
    verificacion : contenido leido, arbol de trazas consultado
  }
  class "Fuente unica restablecida" as SSOT {
    Use-Case Model : cuatro High publicados
    Vision : sin columna propia
    Iteration Plan : sin valor por fila
    Test Evaluation Summary : cuatro High en todo el documento
  }
  class "Gobierno del cambio en pie" as CRG {
    Change Request : ledger + cr:* vivo
    Issue #2 : cr:complete, cero abiertas
    build del proyecto : success, run 48513561171
    pull requests abiertos : ninguno
  }
}

package "Lo que impide el cierre limpio" #F8CECC {
  class "2 Mayores abiertos" as OPEN {
    SAD F4 : NFR-002 sin arista en el grafo
    TES F4 : evidencia SCM contra el estado medido
  }
  class "1 Menor abierto" as MINOR {
    SAD F5 : rotulo IT-2 frente a un DC en It-3
  }
  class "0 Criticos" as CRIT {
    ninguna pregunta al stakeholder
    las tres acciones son de sus propietarios
  }
}

package "Criterios LCO juzgados por esta lente" #FFF2CC {
  class "LCO-2 trazabilidad" as LCO2 {
    estado : NO MET
    causa : NFR-002 sin camino de verificacion
    nota : las 8 aristas SUSPECT ya no existen
  }
  class "LCO-7 gobierno del cambio" as LCO7 {
    estado : MET
    causa : ledger operativo, cero CR abiertas
  }
  class "LCO-8 baseline limpia" as LCO8 {
    estado : NO MET
    causa : 2 Mayores y 1 Menor de esta lente
  }
}

CLOSED -[hidden]- OPEN
LCO2 -[hidden]- LCO7

note bottom of CLOSED
  Este es el cambio de fondo respecto de REV-02:
  alli los cierres eran de cita y la propagacion fallaba;
  aqui la propagacion se ejecuto y la fuente unica
  vuelve a ser el Use-Case Model en los cuatro artefactos.
end note
note bottom of CRIT
  Ningun hallazgo de esta lente exige decision del
  stakeholder ni reabre alcance u objetivos.
  No se emite REQUIRES_USER_INPUT.
end note
@enduml
```

**Por qué no es un veredicto de rechazo.** Un rechazo devolvería la baseline al punto de partida por dos defectos que son una fila de tabla y un párrafo. La sustancia que las dos convocatorias anteriores pusieron en duda — el alcance de auditoría, la partición en subsistemas, la fuente de la volatilidad, la cifra de esfuerzo, el ledger de cambios, la revisión de las aristas — está resuelta y verificable. Lo que falta es que el grafo registre un requisito que ya conduce decisiones arquitectónicas, y que la evidencia SCM de un artefacto se mida en la iteración que ese artefacto describe.

**Por qué no es un veredicto de aprobación.** Los dos Mayores son de contenido consumido. El de NFR-002 es el más caro de los dos: mientras la arista no exista, LCO-2 no puede declararse cumplido, y la puerta no puede afirmar que todo requisito declarado tiene camino de verificación cuando el árbol no lo muestra para uno de los tres NFR. El del TES alcanza a la puerta entera: dos artefactos del mismo hito publican hechos contradictorios sobre si el ledger de cambios existe, y ese es precisamente el hecho del que depende LCO-7. Aprobar con esos dos abiertos sería declarar cumplidos dos criterios que los propios artefactos del hito no sostienen.

**Estado de la fase.** Inception no cierra con esta revisión. La tercera convocatoria del hito LCO juzga los artefactos corregidos, y la sanción sigue siendo del stakeholder: esta lente no la interpreta ni la sustituye.

### Business Reviewer lens
<!-- review: Inception I3 -->

**Disposición de la lente de negocio: BR-OK-INACTIVE sostenido.** Business Modeling no aplicable en esta convocatoria por el veredicto §4 del Development Case, re-auditado contra el alcance declarado y contra el ledger de esta iteración. Cero hallazgos, cero acciones encomendadas, cero preguntas al stakeholder.

| Dimensión | Resultado | Fundamento |
|---|---|---|
| Escenario de modelado de negocio | Ninguno de los seis aplica | Procesos sustituidos uno a uno sin rediseño; decisiones de negocio ya fijadas por CON-004..CON-013 y CON-026 |
| Completitud de casos de uso de negocio | No aplica, 0 BUC | La ausencia tiene sustituto declarado y verificado, no es un hueco |
| Cobertura de realizaciones | 0 de 0 | Ninguna exigible en Inception y ninguna posible sin BUC |
| Puente de derivación negocio→sistema | Íntegro | 13 FR declarados, 12 UC, 12 filas `Refines`, 0 huérfanas en ningún sentido; trabajadores y entidades no aplican por CON-026 y CON-012 |
| Reglas de negocio | 10 de 10 auditables | Cada una con ID, fuente, adjunción a UC y condición verificable |
| Cobertura de interesados | Completa para el alcance | Los cuatro STK cubren las tres áreas y a las dos partes que las habilitan |
| Orden prioritaria del stakeholder | Ejecutada y verificada en el texto | La auditoría del destacado está retirada; nada queda marcado pendiente |

**Efecto sobre la puerta LCO.** Esta lente no aporta razón para bloquear ni razón para sancionar: el dictamen de la puerta lo componen las tres lentes y el de negocio llega sin defecto. Lo que aporta es la retirada de una causa de bloqueo que en la primera convocatoria sí existía —la obligación de auditoría no declarada— y la constancia de que ninguno de los defectos abiertos del hito se resolvería activando esta disciplina.

**Deuda de negocio para Elaboration: cero.** Ningún modelado de negocio puede aflorar más tarde como trabajo no planificado mientras el ledger no registre la condición de re-disparo descrita en `Resolutions and Actions`.

### Management Reviewer lens
<!-- review: Inception I3 -->

**Veredicto: No-Go.** Seis de los ocho criterios de salida se cumplen; LCO-2 y LCO-8 no. La línea base no está libre de Mayores y la fase no avanza a Elaboration.

Stakeholder confirmation: CONFIRMED

Stakeholder sanction: REFUSED

Stakeholder acceptance: Yes — el stakeholder acepta el alcance y los objetivos del proyecto tal como están declarados (13 requisitos funcionales, 3 no funcionales, 5 criterios de aceptación, 3 objetivos de negocio y las once exclusiones), y responde No a la pregunta de sanción sabiendo el veredicto y los dos defectos Mayores abiertos. Sin observaciones adicionales para el equipo.

**Qué mueve el veredicto.** Dos Mayores y ningún Crítico. La puerta no escala al stakeholder por ambigüedad ni por contradicción: los dos defectos son correcciones de una línea en artefactos cuyo contenido es correcto, y ninguno depende de una decisión suya. La sanción se deniega por el estado de la línea base, no por el estado del proyecto: el alcance está confirmado por tercera vez, el plan es ejecutable, la arquitectura es factible, los riesgos están puntuados y aceptados, y el gobierno del cambio funciona.

```plantuml
@startuml MRLCO3_HealthScorecard
title Scorecard de salud del proyecto - cuatro ejes, puerta LCO Inception It-3
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "VERDE - Alcance" #D5E8D4 {
  class "Eje de alcance" as SCOPE {
    estado : VERDE
    13 FR refinan a UC-001..UC-012 ; 12 UC sin huerfano
    11 exclusiones publicadas ; ningun elemento no declarado
    cero defectos de alcance en las tres convocatorias
    alcance y objetivos confirmados por el stakeholder
  }
}

package "AMARILLO - Calendario" #FFF2CC {
  class "Eje de calendario" as SCHED {
    estado : AMARILLO
    9 iteraciones 3+2+3+1 y 4 puertas humanas
    sin fecha de arranque ni duracion por tramo (CON-023)
    tercera convocatoria LCO : contingencia declarada de R005
    desvio de alcance : ninguno
  }
}

package "SIN MEDICION - Coste" #EEEEEE {
  class "Eje de coste" as COST {
    estado : SIN MEDICION
    CON-023 : sin presupuesto ni tope declarado
    ninguna fase cerrada ; ningun gasto por fase medido
    tokens y tiempo transcurrido, los dos relojes aparte
    nada que recortar para caber en una estimacion
  }
}

package "ROJO - Calidad" #F8CECC {
  class "Eje de calidad" as QUAL {
    estado : ROJO
    LCO-2 NO MET : NFR-002 sin arista en el grafo
    LCO-8 NO MET : 2 Mayores abiertos en 2 artefactos
    cero Criticos : la puerta no escala, se deniega
    LCO-1 LCO-3 LCO-4 LCO-5 LCO-6 LCO-7 en MET
  }
}

package "Riesgos - tratamiento por estructura, no por tendencia" #DAE8FC {
  class "Retiro de riesgos" as RISK {
    R001 9 Significativa aceptada CON-032
    R002 6 Moderada aceptada CON-032
    R003 8 Moderada evitar, etapa nombrada
    R004 6 Moderada transferida a STK-001
    R005 12 Significativa aceptada CON-032
    ninguna banda mejora : sin producto que retire causa
  }
}

SCOPE -[hidden]- SCHED
SCHED -[hidden]- COST
COST -[hidden]- QUAL

note bottom of QUAL
  Un proyecto verde en tres ejes y rojo en uno no es un proyecto
  verde. El eje rojo es el que impide la sancion, y es el mas
  barato de cerrar: dos correcciones de una linea en artefactos
  ya correctos, ninguna de alcance, calendario ni presupuesto.
end note
note bottom of RISK
  En Inception ningun riesgo mejora de banda porque no hay
  producto ni prototipo que retire su causa: el juicio del hito
  es sobre la estructura del tratamiento, y los cinco la tienen
  - mitigacion con etapa nombrada o transferencia con propietario.
end note
@enduml
```

| Eje | Estado | Sustento |
|---|---|---|
| Alcance | VERDE | Trece requisitos declarados y doce casos de uso sin huérfano en ningún sentido; once exclusiones publicadas y respetadas; ningún elemento no declarado; alcance y objetivos confirmados por el stakeholder en las tres convocatorias |
| Calendario | AMARILLO | Nueve iteraciones y cuatro puertas humanas sin fecha de arranque ni duración por tramo (CON-023); la tercera iteración de Inception es la contingencia declarada de R005 materializada, no un desvío de alcance |
| Coste | SIN MEDICIÓN | CON-023 no declara presupuesto ni tope y el equipo no ha fijado ninguno; ninguna fase ha cerrado, de modo que no hay gasto medido que pronosticar; no hay caja contra la que desviarse y no se ha recortado alcance para caber en una estimación |
| Calidad | ROJO | LCO-2 y LCO-8 en NO MET por dos Mayores abiertos; ningún defecto de calidad es de alcance, calendario o coste |

**Ruta de salida.** Cuarta convocatoria de la puerta LCO sobre los artefactos corregidos, tras las acciones de `Resolutions and Actions`. El remedio para un hito que se retrasa es otra iteración, declarado por CON-032 y consistente con la contingencia de R005; el alcance declarado no se recorta ni se aplaza para acortar la fase, y no se añade una fecha ni un presupuesto que el proyecto no tiene declarados. Si la cuarta convocatoria encuentra LCO-2 y LCO-8 en MET, la fase de Inception se sanciona y Elaboration queda habilitada.

**Alcance de este juicio.** El veredicto se pronuncia sobre los once artefactos persistidos y sobre el grafo de trazas del proyecto en esta convocatoria. No se pronuncia sobre la Iteration Assessment, que se escribe después de esta revisión. El Iteration Assessment, el Review Coordinator y el Project Manager registran el cierre de la iteración y el gasto medido; esta lente registra la puerta.

### Review Coordinator lens
<!-- review: Inception I3 -->

**Disposición del hito: NO-GO.** Seis de los ocho criterios de salida se cumplen; LCO-2 y LCO-8 no. La línea base no está libre de Mayores y la fase no avanza a Elaboration. El stakeholder confirmó el alcance y los objetivos y denegó la sanción sabiendo el veredicto.

Stakeholder confirmation: CONFIRMED

Stakeholder sanction: REFUSED

**Fundamento de la disposición.** Dos Mayores y ningún Crítico. La puerta no escala al stakeholder por ambigüedad ni por contradicción: los tres defectos son correcciones de contenido que su propietario ya posee, y ninguno depende de una decisión suya. La sanción se deniega por el estado de la línea base, no por el estado del proyecto: el alcance está confirmado por tercera vez, el plan es ejecutable, la arquitectura es factible, los riesgos están puntuados y aceptados, y el gobierno del cambio funciona.

**Lo que esta convocatoria probó, y lo que la siguiente debe repetir.** Los siete hallazgos heredados se cerraron en el artefacto y no en el registro, y eso despejó el camino sin barrer el universo: NFR-002 nunca estuvo en la lista de nadie y sigue sin arista, y la evidencia SCM del Test Evaluation Summary se escribió contra un estado que ya no era el vigente. La cuarta convocatoria no puede limitarse a comprobar que los tres cierres se produjeron — tiene que volver a medir el grafo y el SCM, que es de donde salieron los dos Mayores de hoy.

**Orden del stakeholder.** El stakeholder ordena corregir y cerrar los tres hallazgos abiertos. La orden y su reparto por propietario están en `Resolutions and Actions`; esta sección registra el efecto que tiene sobre la puerta, que es ninguno por sí misma: la disposición se mantiene en NO-GO hasta que los tres defectos dejen de existir en los artefactos y la lente que los emitió los cierre en el ledger.

#### Deuda de revisión al cierre de la convocatoria

| Indicador | Valor | Estado |
|---|---|---|
| Hallazgos abiertos con propietario asignado | 3 de 3 | Pass |
| Hallazgos abiertos con plazo asignado | 3 de 3 | Pass |
| Hallazgos vencidos | 0 de 3 | Pass — no procede escalado al Project Manager |
| Hallazgos que exigen decisión del stakeholder | 0 de 3 | Pass — la orden recibida confirma que no la requieren |
| Críticos abiertos | 0 | Pass |
| Criterio de salida `LCO-8` | NO MET | Fail — dos Mayores abiertos |

La deuda de revisión es de tres hallazgos, ninguno vencido y ninguno sin dueño. La regla de escalado no se activa: un hallazgo vencido se escala al Project Manager en un día hábil y se registra como riesgo de revisión; un defecto que reaparece sin corrección se eleva como riesgo de proceso al CCB. Ninguna de las dos condiciones se cumple aquí.

#### Riesgo de revisión que esta convocatoria deja abierto

| Riesgo | Condición que lo materializa | Tratamiento |
|---|---|---|
| El universo de defectos no se agota midiendo solo lo corregido | Dos de los tres hallazgos de hoy nacieron de volver a medir, no de la lista heredada | La cuarta convocatoria repite la medición del grafo y del SCM, no solo la verificación de los tres cierres |
| Un criterio puede seguir en NO MET por causa nueva y leerse como repetición | LCO-2 y LCO-8 ya no se deben a las ocho aristas SUSPECT ni a los seis Mayores de REV-02 | El fundamento de cada criterio se registra contra la causa vigente, no contra la de la convocatoria anterior |

Ninguno de los dos es un riesgo del proyecto: son condiciones de la revisión, y su tratamiento es la forma en que se convoca la siguiente. No se escalan al CCB porque no describen un fallo del proceso sino la razón por la que la fase itera.

#### Ruta de salida

Cuarta convocatoria de la puerta LCO sobre los artefactos corregidos, tras las tres acciones de `Resolutions and Actions` y la orden de corrección y cierre que el stakeholder acaba de dar. El remedio para un hito que se retrasa es otra iteración, declarado por CON-032 y consistente con la contingencia de R005; el alcance declarado no se recorta ni se aplaza para acortar la fase, y no se añade una fecha ni un presupuesto que el proyecto no tiene declarados (CON-023). Si la cuarta convocatoria encuentra LCO-2 y LCO-8 en MET con la línea base libre de Críticos y Mayores, la sanción vuelve al stakeholder y Elaboration queda habilitada.

#### Alcance de este juicio

La disposición se pronuncia sobre los once artefactos persistidos y sobre el grafo de trazas del proyecto en esta convocatoria, con las tres lentes que ejecutaron. No se pronuncia sobre el Iteration Assessment, que se escribe después de esta revisión, ni sobre el Iteration Plan en lo que respecta a los hallazgos de esta iteración, que llegan al plan en el punto de evaluación posterior por diseño del proceso.

#### Orden del stakeholder sobre esta convocatoria

El stakeholder responde a la consolidación de REV-03: «Podéis corregir y cerrar los findings?»

La orden se registra tal como se enuncia: corregir los tres hallazgos abiertos y cerrarlos. No añade condición, límite ni prohibición, no reordena las prioridades ya fijadas y no reabre alcance ni objetivos — coherente con su instrucción de las dos convocatorias anteriores de ejecutar el orden priorizado.

Qué significa en la práctica para cada propietario:

| Hallazgo | Acción ordenada | Propietario | Cierre |
|---|---|---|---|
| `Software Architecture Document#F4` (Mayor) | Corregir: publicar la fila de NFR-002 con `Derives` y registrarla en el grafo | Software Architect | Reviewer, con `resolve_artifact_finding` tras verificar la arista en el árbol |
| `Test Evaluation Summary#F4` (Mayor) | Corregir: reescribir la evidencia SCM sobre el estado medido | Test Manager | Reviewer, con `resolve_artifact_finding` tras cotejar con el Change Request |
| `Software Architecture Document#F5` (Menor) | Corregir: llevar el rótulo de Architectural Representation al estado vigente | Software Architect | Reviewer, con `resolve_artifact_finding` |

La orden del stakeholder no sustituye la verificación: un hallazgo se cierra cuando el defecto deja de existir en el artefacto y la lente que lo emitió lo materializa en el ledger. Escribir «corregido» en este documento no cierra nada, y la coordinación no declara cerrado ningún hallazgo por orden recibida.
