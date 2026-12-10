## Document Control
### Reviewer lens
<!-- review: Inception I2 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Estado | Revisión de hito emitida — disposición APROBADO CON CAMBIOS; el hito LCO no puede cerrarse mientras los cuatro hallazgos Mayor de esta lente sigan abiertos |
| Hito objetivo | Lifecycle Objectives (LCO), segunda convocatoria |
| Lente | Reviewer — revisión técnica sobre Requirements, Analysis & Design y Configuration Management |
| Alcance revisado | 11 artefactos persistidos + estado SCM (build, pull requests, tracker de issues) |
| Hallazgos del ledger REV-01 de esta lente | 8 de 8 cerrados (Resolved), 0 diferidos, 0 rechazados |
| Hallazgos nuevos de esta pasada | 4 Mayor, 1 Menor |
| Preguntas al stakeholder | Ninguna — los cuatro Mayor se cierran corrigiendo citas contra artefactos ya correctos; no hay decisión que solo el stakeholder pueda tomar |

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Estado | Revisión de hito emitida — dictamen `BR-OK-INACTIVE` sostenido; 0 hallazgos de esta lente |
| Hito objetivo | Lifecycle Objectives (LCO), segunda convocatoria |
| Lente | Business Reviewer — juicio de calidad sobre Business Modeling |
| Escenario de Business Modeling | Ninguno aplicable — disciplina INACTIVA por §4 del Development Case, re-verificado esta iteración |
| Artefactos auditados | Development Case (§4, Disciplinas, Disparadores), Vision, Use-Case Model, Supplementary Specification, Change Request (ledger) |
| Hallazgos previos de esta lente reconciliados | 0 abiertos — el ledger no registra ninguno emitido por esta lente |
| Hallazgos nuevos de esta lente | 0 Crítico, 0 Mayor, 0 Menor |
| Preguntas al stakeholder | Ninguna — no hay decisión de negocio pendiente que responder |

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Hito objetivo | Lifecycle Objectives (LCO) |
| Tipo de revisión | Lifecycle Milestone Review (LCO) — segunda convocatoria |
| Estado | Revisión emitida — veredicto No-Go; sanción del stakeholder denegada |
| Fecha | 2026-12-10 |

### Review Coordinator lens
<!-- review: Inception I2 -->

| Campo | Valor |
|---|---|
| Fase | Inception |
| Estado | Revisión de hito consolidada — NO-GO; el hito LCO no se sanciona y la fase requiere otra iteración de Inception |
| Hito objetivo | Lifecycle Objectives (LCO) — segunda convocatoria, iteración It-2 |
| Lente | Review Coordinator — coordinación del hito y consolidación de las tres lentes |
| Evento de revisión | REV-02, segunda convocatoria del hito LCO sobre el conjunto de artefactos de It-2 |
| Lentes que evaluaron | Reviewer (técnica), BusinessReviewer (negocio), ManagementReviewer (autoridad de sanción) |
| Lentes inactivas | Ninguna de las tres — todas ejecutaron y emitieron dictamen |
| Artefactos en alcance | 11 persistidos; 11 con revisión formal |
| Críticos abiertos | 0 |
| Mayores abiertos | 6 |
| Menores abiertos | 1 |
| Cierres verificados en REV-02 | 10, todos con `resolve_artifact_finding` de la lente emisora |
| Confirmación del stakeholder | `Stakeholder confirmation: CONFIRMED` |
| Sanción para avanzar | `Stakeholder sanction: REFUSED` |

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I2 -->

Segunda convocatoria de la puerta LCO — lente técnica. Se revisan los once artefactos persistidos del proyecto y el estado del SCM, con el conjunto de comprobaciones que sigue. La primera convocatoria (REV-01) emitió ocho hallazgos de esta lente; los ocho se reconcilian en `Resolutions and Actions`.

**Insumos leídos antes de emitir juicio:** los once artefactos (Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Iteration Assessment, Software Architecture Document, Test Evaluation Summary, Change Request, Review Record), el árbol de trazas con raíz en Business (35 raíces, 105 nodos), el registro de decisiones de la junta y el estado de build del proyecto. Sin lectura de un artefacto aguas arriba no se emite hallazgo sobre el que depende de él: la columna de volatilidad del Use-Case Model es el insumo contra el que se juzgan el Vision, el Iteration Plan, el SAD y el TES.

```plantuml
@startuml ReviewerLCO2_ComplianceMatrix
title Matriz de cumplimiento — criterios de salida LCO y checklist técnico (Inception It-2, lente técnica)
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "PASS — criterio cumplido" #D5E8D4 {
  class "DC-conformance" as DCON {
    veredicto : PASS
    comprobado : 26 roles sin redefinir, propiedad CORE intacta
    comprobado : 0 artefactos fuera del universo CORE+opcional
    comprobado : 0 de 6 disparadores opcionales justificados
  }
  class "optional-trigger" as OT {
    veredicto : PASS
    comprobado : los 6 veredictos auditados uno a uno
    comprobado : umbral de entidades sobre las 4 familias reales
  }
  class "uc-shape" as UCS {
    veredicto : PASS
    comprobado : 12 UC, 1:1 con FR declarados
    comprobado : auth y auditoria como mecanismos, no como UC
    comprobado : actores multiples del mismo proceso = 1 UC
  }
  class "undeclared-scope" as UND {
    veredicto : PASS
    comprobado : 0 UC sin FR-NNN de origen
    comprobado : 0 marcador DERIVED promovido en silencio
    comprobado : auditoria de destacar retirada de los 4 artefactos
  }
  class "unsourced-figure" as UNS {
    veredicto : PASS
    comprobado : cifra 30-50 por ciento eliminada del TES
    comprobado : Vision marca [ASSUMPTION] en la linea base de BG-001
  }
  class "LCO-7 gobierno del cambio" as LCO7 {
    veredicto : PASS
    comprobado : Change Request publicado con ledger operativo
    comprobado : regimen cr:* vivo en el tracker
    comprobado : Issue #2 con cr:complete
  }
  class "SCM — estado observado" as SCM {
    veredicto : PASS
    comprobado : build CI success, run 48496674117, main
    comprobado : 0 pull requests abiertos
    comprobado : 0 defectos abiertos fuera del registro de CR
  }
}

package "FAIL — defecto abierto de esta lente" #F8CECC {
  class "LCO-2 trazabilidad" as LCO2 {
    veredicto : FAIL
    defecto : 8 aristas Realizes SUSPECT al cierre de fase
    hallazgo : Software Architecture Document F3 (Major)
  }
  class "LCO-8 baseline limpia" as LCO8 {
    veredicto : FAIL
    defecto : 4 Mayores y 1 Menor abiertos de esta lente
    defecto : mas los hallazgos de las otras lentes del hito
  }
  class "single-source volatility" as VOL {
    veredicto : FAIL
    defecto : 3 artefactos republican la columna con valores falsos
    hallazgo : Vision F1, Iteration Plan F2, TES F3 (Major)
  }
}

package "PASS con defecto contenido" #FFF2CC {
  class "LCO-1 alcance y objetivos" as LCO1 {
    veredicto : PASS con reserva
    nota : Vision F1 no toca alcance ni objetivos
    nota : afecta la columna de volatilidad del articulo
  }
  class "LCO-3 riesgos" as LCO3 {
    veredicto : PASS
    nota : escala canonica, magnitud derivada de P x I
    nota : aceptacion anclada en CON-032
    defecto : Risk List F1 (Minor, Document Control)
  }
  class "LCO-4 plan de fases" as LCO4 {
    veredicto : PASS
    nota : criterio de salida 6 materializado por el ledger
    defecto : Iteration Plan F2 (Major, columna reproducida)
  }
  class "LCO-5 arquitectura candidata" as LCO5 {
    veredicto : PASS
    nota : particion rehecha sobre el eje de cambio
    nota : 4 subsistemas + 2 mecanismos transversales
    defecto : trazas sin revisar (SAD F3)
  }
}

LCO1 -[hidden]- LCO2
LCO3 -[hidden]- LCO4
LCO5 -[hidden]- LCO8

note bottom of LCO8
  La puerta no puede cerrarse con Major abierto de esta lente.
  Los 5 hallazgos de It-2 son de contenido consumido:
  tres nacen de la misma causa — la columna de volatilidad
  republicada donde ya no es fuente.
end note
note bottom of VOL
  El Use-Case Model ya es la fuente unica y esta correcto.
  El defecto esta en los tres artefactos que la citan
  y la reescriben con valores incompatibles.
end note
@enduml
```

**Lo que esta lente verifica sobre el estado del SCM, como evidencia y no como suposición.** Build del proyecto en `success`: pipeline `.github/workflows/ci.yml`, run 48496674117, commit `4ca5e91041b2f9f0df9a6173582565e82e40a4ac` sobre `main`. Ningún pull request abierto en este momento, de modo que no hay trabajo sin integrar que la puerta deba disponer. El tracker registra un Issue con estado cerrado y etiqueta `cr:complete` — el CR de registro de nomenclatura del Issue #2 — y ningún defecto abierto de producto. En Inception no existe código de producto que juzgar: estas señales prueban que la cadena de integración declarada funciona y que el gobierno del cambio arranca vacío y operativo, nada más.

**Lo que esta lente NO comprueba en esta fase, y por qué no es una omisión.** El Iteration Assessment se escribe en el punto de evaluación que corre después de esta revisión y no puede describir la iteración que se revisa: su ausencia no es hallazgo ni condición de la puerta. El Test Plan es opcional no disparado (`[OMITTED]` en el Development Case y en el Test Evaluation Summary). Glosario, Modelo de Datos, Modelo de Despliegue, Prueba de Concepto y Prototipo de UI: los cinco restantes del universo opcional se auditaron y sus condiciones §5.2 no se cumplen en Inception — los tres sujetos a fase se re-evalúan en Elaboration.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

La pregunta de esta lente en una puerta LCO es doble y ninguna de las dos es «¿está completo el modelo de negocio?»: **¿sigue siendo correcta la inactivación de Business Modeling contra el alcance declarado, y su ausencia deja algún hueco en la base que Elaboration vaya a consumir?** En Inception la profundidad es de encuesta, no de realización: exigir colaboraciones y flujos de negocio detallados sería un error de fase.

**Insumos leídos antes de emitir juicio.** El veredicto §4 leído del registro de clasificación (`get_dc_classification`), no de la prosa del Development Case; el texto íntegro del Development Case de esta iteración; el Vision; el Use-Case Model completo (diagrama de actores y límite, encuesta de los doce CU, especificaciones de detalle, trazabilidad); la entrada de Auditoría de la Especificación Complementaria; y el ledger de Peticiones de Cambio. Ningún artefacto de negocio se juzga por lo que otro declara sobre él.

**Lo que esta lente sí revisa, contra el estándar de su disciplina:**

```plantuml
@startuml BRLCO2_Coverage
title Lente de negocio — mapa de cobertura de la segunda convocatoria LCO
skinparam shadowing false
left to right direction
skinparam componentStyle rectangle
skinparam packageStyle rectangle

package "Veredicto del Development Case — re-verificado" #D5E8D4 {
  component "business-process-led = FALSE\nno re-triggered this iteration" as DCV #D5E8D4
  component "Disciplina Business Modeling\nINACTIVA — sin trabajo que producir" as BMI #D5E8D4
}

package "Capa de NEGOCIO — inventario en los artefactos" #EEEEEE {
  component "BUC-NNN : 0 casos de uso de negocio" as BUC #EEEEEE
  component "Trabajadores de negocio : 0\n(sin disposicion de automatizacion)" as BW #EEEEEE
  component "Entidades de negocio : 0\n(sin mapeo a clases de analisis)" as BE #EEEEEE
  component "Realizaciones de negocio : 0\n(cobertura N de M no aplica)" as BRZ #EEEEEE
  component "Glosario : excluido por CON-033" as GLO #EEEEEE
}

package "Input declarado que sostiene la derivacion" #DAE8FC {
  component "FR-001 .. FR-013 (13)\nNFR-001 .. NFR-003 (3)" as FR #DAE8FC
  component "CON-004 .. CON-013, CON-026\nreglas de negocio ya fijadas" as CON #DAE8FC
  component "BG-001 .. BG-003 (3)\nAC-001 .. AC-005 (5)" as BG #DAE8FC
  component "STK-001 .. STK-004 (4)" as STK #DAE8FC
}

package "Capa de SISTEMA — Use-Case Model" #D5E8D4 {
  component "UC-001 .. UC-012 (12)\ncada uno citando su FR declarado" as UC #D5E8D4
  component "Actores : Empleado, Personal de RRHH\nKeycloak y AD como participantes" as ACT #D5E8D4
}

package "Puente negocio -> sistema — tres verificaciones de esta lente" #FFF2CC {
  component "V1 Completitud de casos de uso de negocio\nno aplica: 0 BUC, 0 hueco" as V1 #FFF2CC
  component "V2 Cobertura organizativa\nRRHH + empleados + Infraestructura cubiertos" as V2 #FFF2CC
  component "V3 Reglas de negocio auditables\n10 reglas con ID, fuente, adjuncion y condicion" as V3 #FFF2CC
}

component "Defectos abiertos de OTRAS lentes\nVision#F1 · UCM cerrado · SS cerrado\nno se duplican aqui" as OTHER #F8CECC

DCV --> BMI
FR --> UC : Refines (13 FR -> 12 UC)
CON --> UC : regla ya resuelta aguas arriba
BG --> CON : el objetivo mide lo que la regla fija
STK --> ACT : el actor sale del grupo HR de AD (CON-026)
BUC ..> UC : NO MEDIA — ausencia correcta
BW ..> ACT : NO MEDIA — ausencia correcta
BE ..> UC : NO MEDIA — ausencia correcta
BRZ ..> V1 : no hay colaboracion que cubrir
GLO ..> V3 : sin vocabulario de dominio que definir
V1 --> V2
V2 --> V3
V3 --> OTHER : dictamen BR-OK-INACTIVE

note bottom of BUC
  Un puente roto se diagnostica por lo que FALTA aguas abajo.
  Aqui nada falta: los 13 FR declarados refinan a 12 UC
  y cada UC nombra su actor primario.
end note
note bottom of V3
  Esta es la unica verificacion de negocio que si tiene
  portador en el proyecto: CON-004..CON-013 y CON-026
  llegan ya identificadas, con fuente y adjuntas.
end note
@enduml
```

**Lista de verificación de la disciplina, aplicada a una disciplina inactiva:**

| Criterio de Business Modeling | Estándar | Resultado en esta puerta |
|---|---|---|
| Selección del escenario de modelado | El escenario aplicable debe estar identificado y ser el correcto | No aplica — sin disciplina activa no hay escenario; la inactivación está fundada y registrada |
| Veredicto §4 verificado contra el alcance, no aceptado por declaración del autor | Los cuatro criterios deben sostenerse con evidencia del Work Order | Pass — los cuatro re-auditados esta iteración |
| Re-disparo por Petición de Cambio o expansión de alcance | Ninguna CR ni expansión puede introducir rediseño de proceso o decisión de negocio abierta | Pass — el ledger no registra ninguna CR abierta; 0 CR hacia un artefacto |
| Completitud de casos de uso de negocio (iniciado por actor externo, valor medible, extremo a extremo) | Cada BUC evaluado por identificador | No aplica — 0 BUC; su ausencia es correcta |
| Adecuación de realizaciones de CU de negocio (trabajadores + entidades en la colaboración) | N de M BUC significativos con realización completa | No aplica — 0 BUC; exigirlas en Inception sería además un error de fase |
| Puente de derivación negocio → sistema (trabajador → actor de sistema; entidad → clase de análisis) | Las anotaciones de automatización deben existir donde haya trabajadores | Pass por vía alternativa — el puente lo cruzan los 13 FR contra UC-001..UC-012, todos con actor primario |
| Principio de recurso único (un trabajador o entidad por un solo tipo de recurso) | Sin roles solapados ni almacenes incompatibles | Pass — CON-012 fija una casa única por familia de dato; la categoría del trabajador es la única escritura del portal sobre una persona |
| Misma técnica de modelado en el nivel de negocio | Sin estereotipos de software en un modelo de negocio | Pass — no existe capa de negocio donde confluyan niveles; el Use-Case Model usa estereotipos de sistema en un modelo de sistema |
| Cobertura de representación de interesados | Todas las partes significativas de la organización representadas | Pass — STK-001..STK-004 los cuatro declarados; CON-026 cubre los dos niveles reales de autorización |
| Reglas de negocio como restricciones formales (ID, fuente, adjunción, condición verificable) | Cada regla con las cuatro propiedades | Pass — CON-004..CON-013 y CON-026 llevan identificador declarado, fuente en el Work Order, adjunción explícita y condición verificable |
| Presencia de UML | Diagramas como evidencia primaria del modelo | Pass en el modelo de sistema; sin diagramas de negocio porque no hay modelo de negocio que dibujar |

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

Segunda convocatoria de la puerta LCO. Once artefactos en alcance, ocho criterios de salida evaluados uno a uno. Cinco en MET, uno en PARCIAL y dos en NO MET: la línea base no se sanciona.

```plantuml
@startuml MRLCO2_Compliance
title Matriz de cumplimiento de los criterios de salida del hito LCO — Inception It-2
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "MET — 5" #D5E8D4 {
  class "LCO-1 Alcance y objetivos confirmados" as LCO1 {
    estado : MET
    evidencia : 13 FR refinan a UC-001..UC-012 en el arbol
    evidencia : 11 exclusiones publicadas, BG-001..BG-003 declarados
    evidencia : alcance y objetivos confirmados por el stakeholder en REV-02
  }
  class "LCO-4 Plan de fases ejecutable" as LCO4 {
    estado : MET
    evidencia : 8 iteraciones y 4 puertas, sin fecha ni duracion
    evidencia : criterio de salida 6 cumplido por el ledger Change Request
    cierra : Iteration Plan F1 tecnica (Resolved REV-02)
  }
  class "LCO-5 Arquitectura candidata factible" as LCO5 {
    estado : MET
    evidencia : Vista Logica sobre el eje de cambio, 4 subsistemas
    evidencia : Vista de Despliegue de dos nodos confirmada por el stakeholder
    evidencia : Keycloak y AD fuera del despliegue, dentro de la red (CON-021)
    cierra : Software Architecture Document F1 (Resolved REV-02)
  }
  class "LCO-6 Criterios de aceptacion verificables" as LCO6 {
    estado : MET
    evidencia : AC-004/BG-003 fuera del ciclo, medidos por STK-002
    evidencia : AC-001, AC-002, AC-003, AC-005 con evidencia por iteracion
    cierra : Iteration Plan F1 gestion (Resolved REV-02)
  }
  class "LCO-7 Gobierno del cambio en pie" as LCO7 {
    estado : MET
    evidencia : Change Request publicado con el regimen de etiquetas cr:*
    cierra : Iteration Plan F1 tecnica (Resolved REV-02)
  }
}

package "NO MET — 2" #F8CECC {
  class "LCO-2 Frontera del alcance y trazabilidad" as LCO2 {
    estado : NO MET
    defecto : 8 aristas Realizes SUSPECT al cierre de la fase
    defecto : el custodio de trazas no reviso la Vista Logica corregida
    hallazgo : Software Architecture Document F3 (Mayor, otra lente)
  }
  class "LCO-8 Linea base sin Critico ni Mayor abierto" as LCO8 {
    estado : NO MET
    defecto : 4 Mayores abiertos sobre 3 artefactos al cierre
    defecto : Vision F1, SAD F3, TES F3, Risk List F1
    hallazgo : ninguno cerrado en esta convocatoria
  }
}

package "PARCIAL — 1" #FFF2CC {
  class "LCO-3 Riesgos puntuados y aceptados" as LCO3 {
    estado : PARCIAL
    evidencia : R001..R005 con P x I y banda correcta
    evidencia : R001, R002, R005 anclados en CON-032
    defecto : linea base de BG-001 sin punto de captura unico
    hallazgo : Risk List F1 (Mayor, esta lente)
  }
}

LCO2 -[hidden]- LCO8

note bottom of LCO8
  Veredicto de esta convocatoria: NO-GO. Un criterio no se
  cumple por el estado de otro artefacto y otro solo en parte.
  Tres de los cuatro Mayores son correcciones de cita contra
  artefactos ya correctos; el cuarto es la revision del custodio
  de trazas. Son trabajo de un turno, no un replanteo.
end note
note bottom of LCO3
  La puntuacion de R004 como I2 no sobrevive a que la linea base
  de BG-001 no tenga punto de captura: el stakeholder decidio en
  REV-02 que se mide fuera del proyecto, y el registro sigue
  programando la captura en Transicion.
end note
@enduml
```

#### Criterio por criterio

| Criterio | Estado | Evidencia que lo sostiene | Defecto |
|---|---|---|---|
| LCO-1 — Alcance y objetivos confirmados | MET | 13 FR refinan a UC-001..UC-012; 11 exclusiones publicadas; alcance y objetivos confirmados por el stakeholder en esta revisión (`Stakeholder confirmation: CONFIRMED`) | Ninguno |
| LCO-2 — Frontera del alcance y trazabilidad | NO MET | El árbol de trazas recorre las tres familias sin elemento huérfano | Ocho aristas `Realizes` en SUSPECT al cierre (`Software Architecture Document#F3`) |
| LCO-3 — Riesgos puntuados y aceptados | PARCIAL | Cinco riesgos con probabilidad, impacto y banda del producto; R001, R002 y R005 anclados en CON-032; R003 evita con etapa nombrada; R004 transferido | La línea base de BG-001 no tiene punto de captura único (`Risk List#F1`) |
| LCO-4 — Plan de fases ejecutable | MET | Ocho iteraciones y cuatro puertas, sin fecha ni duración inventada; criterio de salida 6 materializado por el ledger Change Request | Ninguno — `Iteration Plan#F1` (técnica) cerrada |
| LCO-5 — Arquitectura candidata factible | MET | Vista Lógica sobre el eje de cambio; Vista de Despliegue de dos nodos confirmada por el stakeholder; Keycloak y AD fuera del despliegue y dentro de la red (CON-021) | Ninguno — `Software Architecture Document#F1` cerrada |
| LCO-6 — Criterios de aceptación verificables en el ciclo de vida | MET | AC-004 y BG-003 fuera del ciclo de vida, medidos por STK-002 con Infraestructura; AC-001, AC-002, AC-003 y AC-005 con evidencia por iteración | Ninguno — `Iteration Plan#F1` (gestión) cerrada |
| LCO-7 — Gobierno del cambio en pie | MET | Change Request publicado con el régimen de etiquetas `cr:*` y el Issue del tracker como estado vivo | Ninguno |
| LCO-8 — Línea base sin Crítico ni Mayor abierto | NO MET | — | Cuatro Mayores abiertos sobre tres artefactos al cierre |

#### Ejes de salud evaluados

```plantuml
@startuml MRLCO2_HealthScorecard
title Scorecard de salud del proyecto — cuatro ejes, puerta LCO Inception It-2
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "VERDE — Alcance" #D5E8D4 {
  class "ScopeAxis" as SCOPE {
    estado : VERDE
    evidencia : 13 FR refinan a UC-001..UC-012
    evidencia : 11 exclusiones publicadas, sin elemento no declarado
    evidencia : alcance y objetivos confirmados por el stakeholder en REV-02
    riesgo : ninguno
  }
}

package "AMARILLO — Calendario" #FFF2CC {
  class "ScheduleAxis" as SCHED {
    estado : AMARILLO
    evidencia : 8 iteraciones y 4 puertas, sin fecha ni duracion inventada
    evidencia : REV-01 denegada abrio una segunda iteracion de Inception
    causa : contingencia declarada de R005, no desvio de alcance
    riesgo : R005 cola humana, registrada al ocurrir
  }
}

package "SIN MEDICION — Coste" #EEEEEE {
  class "CostAxis" as COST {
    estado : SIN MEDICION
    evidencia : CON-023 sin presupuesto ni tope declarado
    evidencia : ninguna fase cerrada, ningun gasto por fase registrado
    regla : tokens y tiempo transcurrido, los dos relojes aparte
    riesgo : ninguno — no hay caja contra la que desviarse
  }
}

package "ROJO — Calidad" #F8CECC {
  class "QualityAxis" as QUAL {
    estado : ROJO
    evidencia : Vision F1 y Risk List F1 de esta lente sin corregir
    evidencia : Software Architecture Document F3 y Test Evaluation
    evidencia : Summary F3 sin corregir
    defecto : LCO-2 y LCO-8 en NO MET, LCO-3 en PARCIAL
    riesgo : ninguna correccion pendiente es de alcance,
    riesgo : calendario ni presupuesto
  }
}

SCOPE -[hidden]- SCHED
SCHED -[hidden]- COST

note bottom of QUAL
  Un proyecto verde en tres ejes y rojo en uno NO es un proyecto
  verde. El eje rojo es el que impide la sancion, y es tambien el
  mas barato de cerrar: las cuatro correcciones son citas contra
  artefactos ya correctos mas la revision del custodio de trazas.
end note
note bottom of SCHED
  El calendario no tiene desvio porque no tiene compromiso de fecha:
  las barras del plan marcan orden y frontera de fase, y la duracion
  de los tramos no esta medida (CON-023).
end note
@enduml
```

#### Riesgos: estado y tratamiento

```plantuml
@startmindmap
title Estado de los riesgos del proyecto en la puerta LCO — Inception It-2
skinparam shadowing false

* Riesgos vigentes\n5 riesgos, exposicion total 39
** Significativa — aceptada por CON-032 #F8CECC
*** R005 P4 x I3 = 12\nCola humana de validacion y revision de hito
**** Estado: abierto, aceptado
**** Evidencia medida: 0,49 dias en la primera convocatoria LCO
**** Contingencia: otra iteracion — materializada en It-2
*** R001 P3 x I3 = 9\nAtributos LDAP vacios en las 3 oficinas
**** Estado: abierto, aceptado
**** Tratamiento: PoC del directorio en Elaboration
**** Tendencia: sin dato previo contra el que comparar
** Moderada #FFF2CC
*** R003 P2 x I4 = 8\nReintento del fichaje sin ensayo en navegador real
**** Estado: abierto, EVITAR
**** Etapa nombrada: PoC del flujo A1 en Elaboration
**** Navegadores reales Chrome/Edge, red real cortada (CON-025)
*** R002 P3 x I2 = 6\nAdopcion del fichaje digital
**** Estado: abierto, aceptado
**** Mitigacion: campana de STK-001, sin trabajo del equipo
**** Verificacion: fuera del proyecto, ventana de BG-003
** Menor #D5E8D4
*** R004 P2 x I2 = 4\nLinea base de BG-001
**** Estado: abierto, TRANSFERIDO a STK-001
**** Decision del stakeholder en REV-02: medicion fuera
**** del proyecto, una vez entregado, retrospectiva
**** DEFECTO: el registro sigue programando la captura
**** en Transicion, con el Project Manager como ejecutor
** Sin abrir — causa cerrada por restriccion declarada
*** Disponibilidad y configuracion de Keycloak y AD\nCON-032 las excluye — operador STK-003
*** Duplicados por reintento concurrente\nla idempotencia de FR-013 es el mecanismo
*** Perdida con la red caida mas de 5 minutos\nfuera de alcance: el empleado comunica a RRHH
*** Huecos del directorio por atributo vacio\nconducta fijada por CON-011 — el riesgo es R001
@endmindmap
```

**Lectura del retiro de riesgos.** Segundo registro, y sigue sin poder leerse una tendencia de retiro: ningún riesgo ha bajado de banda entre las dos convocatorias. Lo que esta puerta sí verifica es la calidad del tratamiento, y el tratamiento es correcto en cuatro de los cinco — R003 evita nombrando la etapa y el navegador real, R001 se acepta con la PoC del directorio como mitigación, R002 se acepta con la campaña de STK-001 fuera del equipo, R005 se acepta y su contingencia declarada («otra iteración») es exactamente lo que la sanción denegada de REV-01 materializó. El quinto, R004, queda desalineado de una decisión que el stakeholder tomó en esta revisión: el registro programa la captura de la línea base en Transición con el Project Manager como ejecutor, y el stakeholder decidió que la medición se hace fuera del proyecto, una vez entregado, como verificación retrospectiva. R004 es el único defecto de riesgo de esta puerta y no es de puntuación sino de tratamiento.

**R005 es el riesgo que esta puerta confirma.** La sanción denegada es su contingencia declarada en acción, no un riesgo nuevo: dos convocatorias de la puerta LCO son dos colas humanas, y la primera está medida (0,49 días). Ninguna decisión nueva se requiere por ello.

### Review Coordinator lens
<!-- review: Inception I2 -->

#### Alcance del evento de revisión

Segunda convocatoria del hito LCO, sobre los once artefactos persistidos del proyecto y el estado del SCM. Criterio de entrada cumplido en 11 de 11: todos los artefactos planificados existen, ninguna lente quedó sin artefacto que evaluar y la agenda se distribuyó antes del evento. La entrada que la primera convocatoria no pudo cumplir — el Change Request ausente — está cubierta en esta.

```plantuml
@startuml PortalLCO2_ReviewCalendar
title Ciclo de revision del hito LCO - dos convocatorias y la ruta que sigue abierta
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightBlue|Inception It-1|
start
|#LightYellow|ReviewCoordinator|
:REV-01 Revision del hito LCO - primera convocatoria\nProject Approval Review + Project Planning Review\nDENTRO del hito;
|#LightGreen|Stakeholder STK-001|
:Confirmar alcance y objetivos - CONFIRMED;
:Sancionar el avance - REFUSED;
|#LightYellow|ReviewCoordinator|
:Registrar iteracion requerida - fase sin sancion;

|#LightBlue|Inception It-2|
:Etapas de correccion ejecutadas por los propietarios;
|#LightYellow|ReviewCoordinator|
:REV-02 Revision del hito LCO - segunda convocatoria;
note right
  Criterio de entrada: 11 de 11 artefactos producidos.
  Tres lentes ejecutadas: tecnica, negocio, gestion.
  Una entrada que REV-01 no pudo cumplir - el ledger
  de Change Request - queda cubierta en esta.
end note
|#LightGreen|Stakeholder STK-001|
:Confirmar alcance y objetivos - CONFIRMED;
:Sancionar el avance - REFUSED;

|#LightYellow|ReviewCoordinator|
:Consolidar el ledger - este documento;
if (Puerta LCO sancionada?) then (no)
  |#LightBlue|Inception It-3|
  :Trabajo de correccion de los siete hallazgos abiertos\nsegún el orden de la seccion Resolutions and Actions;
  |#LightYellow|ReviewCoordinator|
  :Tercera convocatoria del hito LCO;
else (si)
  :LCO cerrado - Elaboration habilitada;
endif
stop

note bottom
  La ruta de salida no la fija la coordinacion: la fija la
  sancion del stakeholder, que en REV-02 esta REFUSED. Lo que
  la coordinacion aporta es que los siete defectos abiertos
  son todos de cita o de registro, ninguno de alcance.
end note
@enduml
```

#### Criterios de salida del hito y su adjudicación consolidada

```plantuml
@startuml PortalLCO2_CriteriaAdjudication
title Adjudicacion consolidada de los ocho criterios de salida LCO - segunda convocatoria
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "MET - 5 criterios, sin contradiccion entre lentes" #D5E8D4 {
  class "LCO-1 Alcance y objetivos" as L1 {
    veredicto consolidado : MET
    lentes : tecnica y gestion coinciden
    evidencia : 13 FR refinan a UC-001..UC-012
    evidencia : once exclusiones publicadas
    evidencia : confirmacion del stakeholder CONFIRMED
  }
  class "LCO-4 Plan de fases ejecutable" as L4 {
    veredicto consolidado : MET
    lentes : tecnica y gestion coinciden
    evidencia : ocho iteraciones y cuatro puertas
    evidencia : criterio de salida 6 materializado por el ledger
  }
  class "LCO-5 Arquitectura candidata" as L5 {
    veredicto consolidado : MET
    lentes : tecnica y gestion coinciden
    evidencia : cuatro subsistemas sobre el eje de cambio
    evidencia : despliegue de dos nodos confirmado
  }
  class "LCO-6 Criterios de aceptacion verificables" as L6 {
    veredicto consolidado : MET
    lentes : gestion adjudica; tecnica no objeta
    evidencia : AC-004 y BG-003 fuera del ciclo, medidos por STK-002
  }
  class "LCO-7 Gobierno del cambio" as L7 {
    veredicto consolidado : MET
    lentes : tecnica y gestion coinciden
    evidencia : Change Request publicado, regimen cr:* vivo
  }
}

package "NO MET - 2 criterios" #F8CECC {
  class "LCO-2 Frontera y trazabilidad" as L2 {
    veredicto consolidado : NO MET
    lentes : tecnica y gestion coinciden
    defecto : ocho aristas Realizes SUSPECT al cierre
    hallazgo : Software Architecture Document#F3
  }
  class "LCO-8 Linea base sin Critico ni Mayor" as L8 {
    veredicto consolidado : NO MET
    lentes : tecnica y gestion coinciden
    defecto : seis Mayor y un Menor abiertos al cierre
    hallazgo : los siete hallazgos del ledger consolidado
  }
}

package "PARCIAL - 1 criterio, conflicto resuelto" #FFF2CC {
  class "LCO-3 Riesgos puntuados y aceptados" as L3 {
    veredicto consolidado : PARCIAL
    lente tecnica : PASS con defecto contenido
    lente de gestion : PARCIAL
    resolucion : prevalece PARCIAL
    causa : el tratamiento de R004 contradice la decision
    causa : del stakeholder, no su puntuacion
  }
}

L1 -[hidden]- L4
L4 -[hidden]- L5
L2 -[hidden]- L8

note bottom of L8
  Seis Mayor y un Menor abiertos, contados del ledger SCM.
  La narrativa de la lente de gestion cita cuatro Mayor:
  es el conjunto que esa lente adjudica, no el total.
  La consolidacion ancla la cuenta al ledger.
end note
note bottom of L3
  Un criterio que solo se cumple en parte no se declara MET.
  La lente tecnica lo marco PASS por la puntuacion, que es
  correcta; la de gestion lo bajo por el tratamiento de R004,
  que es el defecto abierto. Prevalece la lectura mas estricta
  porque Risk List#F1 (gestion) sigue en el ledger sin resolver.
end note
@enduml
```

| Criterio | Veredicto consolidado | Sustento |
|---|---|---|
| LCO-1 — Alcance y objetivos confirmados | MET | 13 FR refinan a UC-001..UC-012; once exclusiones publicadas; alcance y objetivos confirmados por el stakeholder (`Stakeholder confirmation: CONFIRMED`) |
| LCO-2 — Frontera del alcance y trazabilidad | NO MET | Ocho aristas `Realizes` en SUSPECT al cierre de la fase |
| LCO-3 — Riesgos puntuados y aceptados | PARCIAL | Puntuación y escala conformes en los cinco; el tratamiento de R004 contradice la decisión del stakeholder sobre la línea base de BG-001 |
| LCO-4 — Plan de fases ejecutable | MET | Ocho iteraciones y cuatro puertas sin fecha ni duración inventada; criterio de salida 6 materializado por el ledger |
| LCO-5 — Arquitectura candidata factible | MET | Vista Lógica sobre el eje de cambio; despliegue de dos nodos; Keycloak y AD fuera del despliegue y dentro de la red |
| LCO-6 — Criterios de aceptación verificables en el ciclo de vida | MET | AC-004 y BG-003 medidos por STK-002 fuera del proyecto; AC-001, AC-002, AC-003 y AC-005 con evidencia por iteración |
| LCO-7 — Gobierno del cambio en pie | MET | Change Request publicado con el régimen `cr:*` vivo |
| LCO-8 — Línea base sin Crítico ni Mayor abierto | NO MET | Seis Mayores y un Menor abiertos al cierre |

#### Criterio de entrada y de salida aplicados a este evento

| Criterio | Estándar | Cumplimiento en REV-02 |
|---|---|---|
| Artefactos en estado objetivo | Producidos, no plantilla | Pass — 11 de 11 producidos; el Iteration Assessment es plantilla por diseño del proceso y no se cuenta como artefacto en estado no objetivo |
| Revisores asignados con experticia concordante | Técnica sobre requisitos y diseño; negocio sobre modelado; gestión sobre autoridad de sanción | Pass — tres lentes, cada una sobre su dominio |
| Agenda y criterios de evaluación distribuidos | Antes del evento | Pass |
| Lentes inactivas registradas como no evaluadas | Nunca registradas como aprobadas | Pass — ninguna lente inactiva en este hito |
| Hallazgos con propietario, severidad y plazo | Asignados antes de cerrar el evento | Pass — siete hallazgos, siete propietarios, en la sección Resolutions and Actions |
| Veredicto anclado a la sanción del stakeholder | La sanción no se interpreta, se registra | Pass — `REFUSED`, la fase no avanza |

## Findings
### Reviewer lens
<!-- review: Inception I2 -->

Ocho hallazgos cerrados de la primera convocatoria y cinco nuevos en la segunda, sobre once artefactos evaluados. El mapa de abajo sitúa los nuevos en la cadena de consumo: dónde se sienta cada defecto y qué rol lo hereda si nadie lo corrige.

```plantuml
@startuml ReviewerLCO2_AnnotatedChain
title Dónde se sienta cada hallazgo de It-2 en la cadena de consumo
skinparam shadowing false
left to right direction
skinparam componentStyle rectangle

component "Use-Case Model\ncolumna Volatilidad\nFUENTE ÚNICA — correcta" as UCM #D5E8D4
component "Vision" as V #F8CECC
component "Software Architecture Document" as SAD #F8CECC
component "Iteration Plan" as IP #F8CECC
component "Test Evaluation Summary" as TES #F8CECC
component "Risk List" as RL #FFF2CC
component "Supplementary Specification" as SS #D5E8D4
component "Development Case" as DC #D5E8D4
component "Change Request\nledger operativo" as CR #D5E8D4

UCM --> SAD : UC-NNN y volatilidad (citada, no reproducida)
UCM --> IP : volatilidad por CU
UCM --> TES : volatilidad por CU
SS --> SAD : mecanismos y NFR
DC --> UCM : tailoring
RL --> IP : riesgos
CR --> IP : criterio de salida 6

note bottom of V
  Vision F1 Major — columna Volatilidad propia.
  F-01 y F-02 «Low/Medium» donde UC-001 es High;
  F-04 «Low» donde UC-004 y UC-005 son High;
  F-07 «Medium» donde UC-011 es High.
end note
note bottom of IP
  IP F2 Major — reproduce la columna.
  UC-011 Medium (real High), UC-012 Medium (real Low),
  bajo una frase que afirma no reproducirla.
end note
note bottom of TES
  TES F3 Major — «unico CU en High», cuatro veces.
  Los insumos de prueba de Elaboration omiten
  los tres High restantes.
end note
note right of SAD
  SAD F3 Major — 8 aristas Realizes SUSPECT.
  La Vista Logica cambio COMP-002/003/004 de contenido
  y el custodio de trazas no reviso las aristas.
end note
note bottom of RL
  Risk List F1 Minor — Document Control en Iteracion 1,
  cuerpo ya en It-2; nodo del diagrama rotulado It-1.
end note

V -[hidden]-SAD
@enduml
```

#### Vision — Vision#F1 (Major)

La tabla Features publica una columna Volatilidad propia que contradice el insumo único que el proyecto ya corrigió, y sobrevivió a la corrección sin tocarse. El Use-Case Model declara su columna «la fuente única de volatilidad cuadro por cuadro: es el insumo de la descomposición del arquitecto», y el SAD y el Iteration Plan dicen citarla y no reproducirla. El Vision hace lo contrario: la reproduce por función y con valores incompatibles — F-01 y F-02 declaran Low y Medium cuando el CU que ambas realizan (UC-001) es High; F-04 declara Low cuando UC-004 y UC-005 son High; F-07 declara Medium cuando UC-011 es High. Peor que el desacuerdo es su motivo: F-02 y F-04 se declaran estables porque «el mecanismo está fijado» y «el formato y el régimen están fijados por regla declarada», que es exactamente el criterio que `Use-Case Model#F1` rechazó — la volatilidad se elige por exposición al cambio del proceso, no por la estabilidad del mecanismo que lo implementa. El Vision es el artefacto que el stakeholder lee para confirmar la frontera del alcance (LCO-1 y LCO-2), de modo que la baseline publica ahora dos respuestas distintas a la misma pregunta, y la equivocada está en el documento que se lleva a la confirmación del patrocinador.

**Remediación:** retirar la columna Volatilidad de la tabla Features — es un juicio arquitectónico que este artefacto no posee y que el Use-Case Model ya publica como fuente única — y sustituirla por la remisión al UC que realiza cada función (F-01 y F-02 → UC-001; F-04 → UC-003, UC-004, UC-005; F-07 → UC-011), dejando que la volatilidad se lea donde se declara. Si el Vision necesita conservar la señal, que la copie literal del Use-Case Model sin reescribir su motivo: High en F-01/F-02 (por UC-001), en F-04 (por UC-004 y UC-005) y en F-07 (por UC-011). No repetir el razonamiento «el mecanismo está fijado»: fue el criterio rechazado en `Use-Case Model#F1`.

#### Software Architecture Document — SAD#F3 (Major)

Ocho aristas de realización de la tabla Traceability siguen SUSPECT al cierre de la fase: UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008 y UC-011 apuntan a componentes (COMP-002, COMP-003, COMP-004) cuyo extremo cambió en esta misma iteración, y el rol señalado —System Analyst, custodio del repositorio de trazas— no ha revisado el cambio. La Vista Lógica se rehizo por completo en It-2: COMP-002 pasó de «API de Fichajes» a «Registro de Jornada» absorbiendo cinco UC, COMP-003 de «API de Noticias» a «Ciclo de Vida de Noticias» absorbiendo cinco, y COMP-004 de «API de Directorio» a «Lectura de Directorio»; el Software Architect republicó las aristas sobre los componentes nuevos sin que el dueño de los casos de uso confirmara que cada UC sigue cayendo donde su fila dice. Una arista SUSPECT abierta al cierre de fase es la definición del hallazgo: el grafo no afirma ni niega la cobertura, y el criterio LCO-2 —frontera del alcance y trazabilidad— no puede leerse en MET mientras el propio árbol marque la cadena como no revisada. Las aristas de riesgo hacia UC-001 (R002, R003, R005) sí quedaron verificadas y limpias y no entran en este hallazgo.

**Remediación:** que el System Analyst revise las ocho aristas una a una contra la Vista Lógica corregida y las declare limpias en el registro de trazas — el mapeo es verificable y debería sostenerse: UC-002..UC-005 caen en COMP-002 porque las cuatro tratan el mismo dato de jornada, UC-006..UC-008 en COMP-003 por el ciclo de vida de noticias, y UC-011 en COMP-004 por la lectura del directorio. Si alguna no se sostiene, la arista se corrige en la tabla del componente que la posee, no se deja la marca. Añadir a la tabla Traceability la fecha de la revisión del custodio, para que una redefinición futura de componentes no vuelva a dejar el grafo sin dueño.

#### Iteration Plan — Iteration Plan#F2 (Major)

El plan afirma que ya no reproduce la columna de volatilidad y acto seguido la reproduce con dos valores falsos. Su tabla «Use Cases and Scenarios Addressed» asigna a UC-011 «volatilidad Medium por R001» y a UC-012 «Medium — lista cerrada CON-010», cuando la columna corregida del Use-Case Model declara UC-011 High (el acoplamiento a AD es uno de los cuatro ejes de cambio) y UC-012 Low. La frase que debía impedirlo —«La columna de volatilidad corregida es la fuente única — este plan ya no la reproduce como insumo»— está escrita justo debajo de la tabla que la reproduce, de modo que el plan se autoriza a sí mismo a no repetirla y la repite mal. El daño es de consumo: el plan es el artefacto del que el Project Manager arranca Elaboration (E1 detalla los diez CU restantes), y un UC-011 degradado a Medium sale de la lista de los que conducen la arquitectura, mientras UC-012 sube a Medium sin motivo; el SAD ya había establecido que UC-011 es el eje de cambio del acoplamiento a AD y la superficie de R001.

**Remediación:** sustituir la columna de tratamiento de la tabla por la referencia al Use-Case Model sin reescribir el valor — UC-011 High y UC-012 Low —, o, mejor y coherente con lo que el propio plan declara, eliminar el valor de volatilidad de las filas y dejar solo el tratamiento (detalle completo / encuesta), remitiendo a la columna única. Corregir en el mismo movimiento la frase que declara no reproducirla, para que describa lo que la tabla hace.

#### Test Evaluation Summary — Test Evaluation Summary#F3 (Major)

El documento afirma en cuatro lugares que UC-001 es el único caso de uso en Volatility: High, y esa cifra es falsa contra el artefacto que él mismo cita como fuente única. La columna corregida del Use-Case Model declara cuatro High — UC-001 (flujo offline), UC-004 y UC-005 (el bloque de reglas CON-004, CON-005, CON-006 y CON-008) y UC-011 (el acoplamiento a AD) —, y el SAD construye sobre esos cuatro: su Vista de Casos de Uso declara que «los cuatro primeros conducen la arquitectura de Elaboration». El Test Manager corrigió en esta iteración dos insumos consumidos —el alcance de auditoría y la asignación de AC-004— y no corrigió el tercero, que es el que gobierna qué se prueba primero. La consecuencia es concreta y cae fuera de este artefacto: los «Insumos de prueba previstos en Elaboration» nombran UC-001, UC-009 y UC-010, de modo que los tres High restantes —los dos de la exportación y las correcciones, y el del directorio— no entran en el detalle de prueba de la fase que la columna señala como volátil, mientras UC-009 y UC-010 sí entran siendo Medium. El Test Designer de Elaboration hereda ese recorte como su alcance.

**Remediación:** sustituir las cuatro menciones a «único CU en Volatility: High» por la cifra real de la columna — cuatro: UC-001, UC-004, UC-005 y UC-011 — y corregir los insumos de prueba de Elaboration para que nombren el detalle de los cuatro High (UC-001 por el flujo A1 y R003, UC-004 y UC-005 por los formatos de CON-006 y el régimen de CON-008, UC-011 por los huecos de R001), además de UC-009 y UC-010 por la invariante CON-009. Revisar el resto del documento por la misma causa: las menciones restantes a la volatilidad deben coincidir con la columna del Use-Case Model o remitir a ella sin calificarla.

#### Risk List — Risk List#F1 (Minor)

El Document Control del registro declara Iteración 1 mientras el cuerpo ya contiene decisiones de It-2. La sección de trazabilidad publica el estado de las aristas tras It-2 y la mitigación de R005 registra su primer valor medido en la primera convocatoria de la puerta LCO; el diagrama de clasificación, a su vez, rotula el nodo del registro «Registro de Inception It-1». Ninguna de esas afirmaciones es falsa por separado, pero juntas dejan al lector de la puerta sin saber en qué iteración está el registro que aprueba, y el Document Control es precisamente el campo cuya función es responder eso. No afecta a la puntuación, a la estrategia ni a la aceptación de ningún riesgo, y ningún otro rol construye sobre el campo de iteración.

**Remediación:** actualizar el Document Control a «Iteración 2 (Ciclo 1)» con el estado real — registro vigente, pendiente de la segunda convocatoria LCO — y renombrar el nodo del diagrama de clasificación por lo que el nodo es («Registro de riesgos vigente», sin iteración en el título), de modo que no vuelva a quedar atrás en la siguiente iteración.

#### Lo que esta lente verifica y sostiene — sin hallazgo

**Development Case.** Conformidad con la línea base IARI verificada: 26 roles sin redefinir, propiedad primaria de los artefactos CORE intacta, ningún artefacto fuera del universo CORE más opcionales, ninguna fusión de roles, y los dos veredictos de clasificación — proceso no dirigido por proceso de negocio, sistema no en tiempo real — registrados con su fundamento. Los seis disparadores opcionales se auditaron uno a uno contra su condición §5.2: los seis «sin disparo» se sostienen, y el del Modelo de Datos se sostiene ahora sobre el hecho real — cuatro familias de datos, cinco entidades contadas, sin migración (CON-029) — y no sobre la premisa falsa que `Development Case#F1` señalaba.

**Use-Case Model.** Cerrado sin defecto. Doce CU, cada uno citando su FR declarado, sin un solo UC huérfano; la autenticación, la auditoría y el reintento viven donde deben — mecanismos transversales especificados en la Especificación Complementaria, no casos de uso — y FR-013 se modela como flujo A1 de UC-001 en vez de abrir un CU de sincronización. Ningún actor múltiple del mismo proceso declarado se partió en CU separados. La columna de volatilidad publica un solo valor por UC, declara su criterio de elección y es la fuente que el resto de la baseline debe citar; es el insumo mejor resuelto de esta puerta.

**Supplementary Specification.** Cerrado sin defecto. La lista de auditoría es la cerrada del stakeholder — publicar, editar, despublicar, asignar categoría y corregir/insertar fichaje, con valor anterior y motivo solo en la corrección — y declara expresamente que destacar no se audita, sin marca `[DERIVED]`, porque la derivación fue declinada y no está pendiente. El arrastre que ese defecto tenía sobre el SAD y el TES se retiró de ambos.

**Software Architecture Document, vistas distintas de la Lógica y la Trazabilidad.** La Vista de Despliegue adopta la topología de dos servidores que el stakeholder confirmó y deja Keycloak y AD en un nodo interno, fuera del despliegue del proyecto — el login no cruza la frontera corporativa (CON-021). La Vista de Datos declara las cuatro familias con una casa por familia, sin migración. La Vista de Casos de Uso prioriza sobre la columna corregida. La Vista Lógica se rehizo sobre el eje de cambio: cuatro subsistemas nombrados por lo que encapsulan (COMP-002 Registro de Jornada, COMP-003 Ciclo de Vida de Noticias, COMP-004 Lectura de Directorio, COMP-007 Categoría del Trabajador), cada uno anclado al UC de volatilidad alta o a la invariante global que soporta, con COMP-005 y COMP-006 declarados mecanismos transversales y las capas degradadas a decisión de empaquetado. `Software Architecture Document#F1` queda cerrado.

**Change Request.** Cerrado sin defecto. El ledger existe, publica el registro de decisiones de la junta con su sección de análisis de impacto, remite al Issue del tracker como estado vivo y opera bajo el régimen de etiquetas `cr:*` que el plan exige en su criterio de salida 6. Es el mecanismo que faltaba en REV-01, y con él el criterio LCO-7 pasa a cumplirse.

**Iteration Assessment.** No evaluada por diseño: el Project Manager la escribe en el punto de evaluación posterior a esta revisión y no podría describir la iteración que se revisa. Su ausencia no es hallazgo ni condición de la puerta.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Ningún hallazgo emitido por esta lente en esta convocatoria.** No es una abstención: es el resultado de auditar. Bajo `business-process-led = false` re-verificado, las clases de defecto que esta lente existe para detectar no tienen portador en este proyecto — no hay caso de uso de negocio que juzgar por completitud, ni trabajador del que exigir una disposición de automatización, ni entidad de la que exigir un mapeo a clase de análisis, ni realización de la que cuantificar cobertura. Lo que abajo se registra es lo que sí se verificó, con la evidencia que lo sostiene, y las cuatro ausencias que sí son revisables.

```plantuml
@startuml BRLCO2_RuleAudit
title Lente de negocio — auditoria de las reglas de negocio declaradas y de las ausencias verificadas
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Reglas de negocio — estandar de audibilidad (ID / fuente / adjuncion / condicion verificable)" #D5E8D4 {
  class "CON-004 sAMAccountName = EmployeeId" as R1 {
    id : PASS
    fuente : PASS — regla declarada por el stakeholder
    adjunta : PASS — UC-004, CON-012
    condicion : PASS — unico id garantizado relleno
  }
  class "CON-005 dia sin salida -> vacio" as R2 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-004, CON-007
    condicion : PASS — ClockOut/HoursWorked vacios
  }
  class "CON-006 formato del CSV" as R3 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-004
    condicion : PASS — 8 columnas en orden fijo
  }
  class "CON-007 granularidad del par" as R4 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-001, UC-004
    condicion : PASS — maximo un par por fecha natural
  }
  class "CON-008 regimen de correcciones" as R5 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-005
    condicion : PASS — quien, cuando, valor anterior, motivo
  }
  class "CON-009 invariante de destacada" as R6 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-009, UC-010
    condicion : PASS — maximo una destacada, nunca automatica
  }
  class "CON-010 categorias cerradas" as R7 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-012, UC-011
    condicion : PASS — exactamente cuatro valores
  }
  class "CON-011 categoria no manda acceso" as R8 {
    id : PASS
    fuente : PASS
    adjunta : PASS — UC-011, UC-004
    condicion : PASS — dos sitios, sin valor por defecto
  }
  class "CON-026 autorizacion en dos niveles" as R9 {
    id : PASS
    fuente : PASS
    adjunta : PASS — todos los UC de gestion
    condicion : PASS — grupo HR de AD frente al resto
  }
}

package "Ausencias verificadas — sustituto declarado, no hueco" #DAE8FC {
  class "Realizaciones de negocio" as A1 {
    inventario : 0 de 0
    cobertura : N de M no aplica
    sustituto : uso de caso de uso de sistema + SAD
  }
  class "Trabajadores y entidades" as A2 {
    inventario : 0
    cobertura : no aplica
    sustituto : CON-026, CON-012
  }
  class "Glosario" as A3 {
    inventario : excluido
    cobertura : no aplica
    sustituto : CON-033, identificadores no traducidos
  }
  class "Modelado de proceso As-Is / To-Be" as A4 {
    inventario : excluido del alcance
    cobertura : no aplica
    sustituto : las once exclusiones del Scope Statement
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
R5 -[hidden]- R9
A1 -[hidden]- A2
A2 -[hidden]- A3
A3 -[hidden]- A4

note bottom of A1
  Las cuatro filas de esta columna son ausencias CORRECTAS:
  cada una tiene sustituto declarado y verificado en el
  alcance. Ninguna deja trabajo de negocio sin dueno.
end note
note bottom of H2
  Veredicto de esta lente: BR-OK-INACTIVE.
  Los defectos abiertos del hito pertenecen a Vision#F1
  y a la lente tecnica; se citan, no se re-emiten.
end note
@enduml
```

#### Development Case — veredicto §4 sostenido (sin hallazgo)

El veredicto «Business Modeling INACTIVA» resiste la auditoría de esta segunda convocatoria, y lo verifiqué contra el alcance declarado en lugar de aceptarlo por declaración de su autor. Los cuatro criterios de §4 se sostienen: los requisitos llegan formulados como casos de uso de sistema (FR-001..FR-013 citan UC01/UC02/UC03 en el propio Work Order); las tres áreas de alcance sustituyen procesos ya automatizados uno a uno (hojas de Excel para fichajes, correo masivo para noticias, PDF de teléfonos para el directorio); el rediseño de proceso está excluido explícitamente; y ninguna decisión de negocio queda abierta, porque CON-004..CON-013 y CON-026 fijan por adelantado granularidad del par, régimen de correcciones, invariante de destacada, lista cerrada de categorías, propiedad del dato del empleado y los dos niveles de autorización. Sin decisión de negocio pendiente no hay trabajo de negocio que producir.

La comprobación de re-disparo que esta lente debe hacer cada iteración da negativo: el ledger de Peticiones de Cambio no registra ninguna CR abierta hacia un artefacto, de modo que ni una CR ni una expansión de alcance han introducido rediseño de proceso desde la convocatoria anterior. El disparador de la disciplina sigue sin saltar.

#### Use-Case Model — cero secciones de negocio, correctamente (sin hallazgo)

Cero casos de uso de negocio, cero trabajadores, cero entidades, cero realizaciones. Esa ausencia es el estado correcto, no el defecto que esta lente persigue. El modelo contiene doce casos de uso de sistema y la comprobación que a esta lente corresponde —que el puente negocio→sistema no quede cortado— pasa: los trece FR declarados refinan a UC-001..UC-012, cada UC nombra su actor primario, y las dos ausencias estructurales tienen sustituto declarado. Los actores no se derivan de trabajadores de negocio porque el modelo de autorización completo son dos niveles de pertenencia a grupos de AD (CON-026). La categoría del trabajador no se deriva de una entidad de negocio porque ya está fijada como lista cerrada de cuatro valores (CON-010) sobre una tabla local de dos columnas (CON-012).

#### Supplementary Specification — la orden prioritaria del stakeholder, verificada ejecutada (sin hallazgo)

La acción que el stakeholder confirmó como primera prioridad —retirar la auditoría del destacado que él declinó— está ejecutada en el artefacto, y la verifiqué en su texto y no en el registro de cierre: la entrada de Auditoría declara la lista cerrada de NFR-003 y afirma expresamente que destacar una noticia o quitarle el destacado no se audita, sin marca `[DERIVED]`, porque la derivación fue declinada y no está pendiente; el diagrama de alcance de auditoría marca esa rama como «NO se audita»; y la frase de Integridad del rastro de noticias deja el destacado en alcance como función (FR-010, CON-009) y fuera de alcance solo su rastro. Desde la lente de negocio esto importa por una razón precisa: una obligación de auditoría que el stakeholder no pidió habría introducido una decisión de negocio inventada dentro de la capa que esta disciplina habría modelado si estuviera activa. Ya no está.

#### Vision — sin hallazgo desde esta lente

Los objetivos de negocio BG-001..BG-003 llegan declarados y cuantificados, que es exactamente lo que esta lente verificaría si hubiera modelado de negocio: BG-001 con su 50 %, BG-002 con su 100 %, BG-003 con su 80 % sobre 200 empleados. No hay sección de contexto de negocio que auditar porque la organización no se modela —el contexto llega como exposición del problema con su causa raíz y sus afectados—. La única cifra sin cuantificar (la línea base del tiempo de gestión de RRHH de la que BG-001 mide el 50 %) está marcada `[ASSUMPTION]` en el artefacto, de modo que no hay hallazgo `unsourced-figure` por esta vía.

El defecto vivo sobre el Vision (`Vision#F1`, Mayor) es la columna Volatilidad republicada con valores incompatibles. Esa columna es un juicio arquitectónico y su emisor es la lente técnica; registrarla aquí la contaría dos veces sobre un artefacto y con dos propietarios. Esta lente no la re-emite.

#### Lo que esta lente NO aprueba ni desaprueba

Los defectos abiertos del hito pertenecen a sus portadores y ya están emitidos: `Vision#F1`, `Software Architecture Document#F3`, `Iteration Plan#F2`, `Test Evaluation Summary#F3` y `Risk List#F1`. Ninguno de los cinco es un defecto de modelado de negocio y ninguno se resuelve activando Business Modeling: los cuatro primeros se cierran corrigiendo citas contra artefactos ya correctos, y el quinto actualizando un campo de Document Control. La severidad es del criterio y el criterio ya se aplicó una vez.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

Dos hallazgos nuevos de esta lente, ambos sobre la misma causa: una decisión que el stakeholder tomó en esta revisión y que dos artefactos todavía contradicen. Los dos defectos de las otras lentes que bloquean la puerta se citan, no se re-emiten — la severidad es del criterio y el criterio ya se aplicó una vez.

```plantuml
@startuml MRLCO2_DefectDistribution
title Hallazgos de la lente de gestión — Inception It-2: 2 cerrados, 2 nuevos
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADOS en REV-02 — 2 de 2 del ledger de gestión" #D5E8D4 {
  class "Iteration Plan F1 gestion" as C1 {
    severidad previa : Mayor
    criterio : consumed-defect
    defecto previo : AC-004 y BG-003 asignados a Transition T1
    cierre : Resolved — resultado de negocio posterior,
    cierre : medido por STK-002 fuera del proyecto
  }
  class "Iteration Plan F2" as C2 {
    severidad previa : Menor
    criterio : contained-defect
    defecto previo : estados «listo» no verificados en los tramos
    cierre : Resolved — la tabla no declara estado de tramo
  }
}

package "NUEVOS en REV-02 — lente de gestión" #F8CECC {
  class "Vision F1" as N1 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : el supuesto de la linea base de BG-001
    defecto : sigue abierto y con punto de captura
    defecto : que el stakeholder no decidio
    decision del stakeholder : medicion fuera del proyecto,
    decision del stakeholder : una vez entregado, retrospectiva
    propietario : System Analyst
  }
  class "Risk List F1" as N2 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : R004 programa la captura en Transicion
    defecto : con el Project Manager como ejecutor
    decision del stakeholder : medicion fuera del proyecto,
    decision del stakeholder : una vez entregado, retrospectiva
    propietario : Project Manager
  }
}

package "Citados, no re-emitidos — otras lentes" #EEEEEE {
  class "Software Architecture Document F3" as O1 {
    severidad : Mayor
    criterio : trace-gap
    defecto : 8 aristas Realizes SUSPECT al cierre
    lente emisora : tecnica
  }
  class "Test Evaluation Summary F3" as O2 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : «unico CU en High» — son cuatro
    lente emisora : tecnica
  }
}

C1 -[hidden]- C2
N1 -[hidden]- N2

note bottom of N1
  Los dos hallazgos nuevos nacen del mismo acto: el stakeholder
  respondio la pregunta de esta lente sobre donde se captura la
  linea base de BG-001, y los dos artefactos que la mencionan
  siguen afirmando otra cosa. La respuesta retira un supuesto;
  ningun artefacto puede seguir marcandolo como pendiente.
end note
note bottom of O1
  Estos dos Mayores no son de esta lente y no se pueden cerrar
  desde ella. Cuentan en LCO-8 — que es un criterio de gestion —
  y por eso la puerta no se sanciona aunque el defecto sea ajeno.
end note
@enduml
```

#### Vision — Vision#F1 (Mayor)

El supuesto que la Vision publica sobre la línea base de BG-001 quedó respondido por el stakeholder en esta revisión y el artefacto lo sigue marcando pendiente, además con un punto de captura contrario al decidido. La línea `[ASSUMPTION] La línea base del tiempo de gestión manual de RRHH (insumo de BG-001) no está cuantificada; se mide al arrancar el proyecto` afirma dos cosas que ya no se sostienen: que la cuestión está abierta —dejó de estarlo cuando el stakeholder decidió que las mediciones se harán fuera del proyecto, una vez entregado, como verificación retrospectiva— y que el punto de captura es el arranque del proyecto, que es una decisión que el stakeholder no tomó. El consumo ya se materializó: la mitigación de R004 en la Lista de Riesgos sitúa la captura en la planificación de Transición, el Iteration Plan remite BG-001 al Vision como su casa y ningún artefacto registra el valor; tres lectores leen tres puntos de captura distintos, y el artefacto que el patrocinador lee para confirmar los objetivos es este.

**Remediación:** retirar el marcador `[ASSUMPTION]` y escribir en su lugar la decisión del stakeholder en sus propias palabras: la medición se hace fuera de este proyecto, una vez entregado, como verificación retrospectiva. Retirar en el mismo movimiento la frase «se mide al arrancar el proyecto». Dejar BG-001 como objetivo declarado y medido fuera del ciclo de vida, en los mismos términos que ya usan el Iteration Plan y este Review Record para AC-004 y BG-003, sin añadir condición, límite ni prohibición que el stakeholder no enunció.

#### Risk List — Risk List#F1 (Mayor)

La mitigación de R004 programa la captura de la línea base que BG-001 mide en un punto que el stakeholder decidió de otro modo, y el tratamiento entero de R004 queda fuera de esa decisión. La mitigación sitúa el trabajo en «la planificación de Transición» con el Project Manager como ejecutor, mientras el stakeholder decidió que esas mediciones se harán fuera del proyecto, una vez entregado, como verificación retrospectiva; el Vision a su vez la sitúa al arrancar el proyecto. Ninguno de los tres puntos coincide y ningún artefacto registra el valor. El consumo es doble: el Project Manager de Elaboration y el de Transition Planning planifican contra una mitigación que ya no es el tratamiento decidido, y la puntuación de R004 como I2 —«trabajo extra dentro de la iteración, objetivos intactos»— se apoya en ese plan; con la medición fuera del proyecto, lo que R004 registra ya no es trabajo del equipo sino la verificación posterior que el stakeholder asume. La contingencia —medición retrospectiva con los registros que STK-001 conserve— describe exactamente lo que el stakeholder decidió, de modo que el registro contiene ya el tratamiento correcto en la casilla equivocada.

**Remediación:** reescribir el tratamiento de R004 sobre la decisión del stakeholder, sin añadir nada que él no enunció: la línea base de BG-001 se mide fuera de este proyecto, una vez entregado, como verificación retrospectiva; el trabajo de planificación de Transición desaparece de la mitigación y el Project Manager deja de figurar como ejecutor de una captura que no ocurre en el proyecto. Revisar en el mismo movimiento la puntuación de R004 y su propietario: si el riesgo pasa a ser la verificación posterior que asume el stakeholder, la magnitud se recalcula y el propietario es STK-001. Comprobar la coherencia con R002 y R005, que ya citan la medición posterior a la entrega, y no dejar dos puntos de captura distintos para la misma línea base.

### Review Coordinator lens
<!-- review: Inception I2 -->

#### Ledger consolidado del hito

Diez hallazgos cerrados y siete abiertos, copiados del ledger SCM (`read_artifact_findings` sobre los once artefactos). Un finding es abierto mientras no lleve objeto de resolución: ninguno de los siete abiertos lo lleva. Cero Críticos, seis Mayores, un Menor.

```plantuml
@startuml PortalLCO2_ConsolidatedLedger
title Ledger consolidado del hito LCO - segunda convocatoria: 10 cierres y 7 hallazgos abiertos
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADOS en REV-02 - 10 de 10 del ledger REV-01" #D5E8D4 {
  class "Supplementary Specification#F1" as C1 {
    lente : Reviewer
    severidad previa : Critico
    cierre : Resolved - auditoria de destacar retirada
  }
  class "Use-Case Model#F1" as C2 {
    lente : Reviewer
    severidad previa : Mayor
    cierre : Resolved - columna unica, cuatro High
  }
  class "Software Architecture Document#F1" as C3 {
    lente : Reviewer
    severidad previa : Mayor
    cierre : Resolved - Vista Logica por eje de cambio
  }
  class "Iteration Plan#F1 tecnica" as C4 {
    lente : Reviewer
    severidad previa : Mayor
    cierre : Resolved - ledger Change Request publicado
  }
  class "Iteration Plan#F1 y F2 gestion" as C5 {
    lente : Management Reviewer
    severidad previa : Mayor y Menor
    cierre : Resolved - AC-004 fuera del ciclo, sin estados de tramo
  }
  class "Test Evaluation Summary#F1 y F2" as C6 {
    lente : Reviewer
    severidad previa : Mayor y Menor
    cierre : Resolved - cifra eliminada, recuento separado
  }
  class "Software Architecture Document#F2" as C7 {
    lente : Reviewer
    severidad previa : Menor
    cierre : Resolved - tabla reescrita
  }
  class "Development Case#F1" as C8 {
    lente : Reviewer
    severidad previa : Menor
    cierre : Resolved - cuatro familias reales
  }
}

package "ABIERTOS - 6 Mayor" #F8CECC {
  class "Vision#F1 tecnica" as M1 {
    criterio : consumed-defect
    defecto : columna Volatilidad propia con valores falsos
    propietario : System Analyst
  }
  class "Vision#F1 gestion" as M2 {
    criterio : consumed-defect
    defecto : supuesto de la linea base de BG-001 sobrevive a su respuesta
    propietario : System Analyst
  }
  class "Software Architecture Document#F3" as M3 {
    criterio : trace-gap
    defecto : 8 aristas Realizes SUSPECT al cierre
    propietario : System Analyst
  }
  class "Iteration Plan#F2 tecnica" as M4 {
    criterio : consumed-defect
    defecto : UC-011 Medium donde es High, UC-012 Medium donde es Low
    propietario : Project Manager
  }
  class "Test Evaluation Summary#F3" as M5 {
    criterio : consumed-defect
    defecto : unico CU en High donde son cuatro
    propietario : Test Manager
  }
  class "Risk List#F1 gestion" as M6 {
    criterio : consumed-defect
    defecto : R004 programa la captura en Transicion
    propietario : Project Manager
  }
}

package "ABIERTO - 1 Menor" #FFF2CC {
  class "Risk List#F1 tecnica" as m1 {
    criterio : contained-defect
    defecto : Document Control en Iteracion 1
    propietario : Project Manager
  }
}

package "Sin hallazgo abierto en ninguna lente" #D5E8D4 {
  class "Use-Case Model y Supplementary Specification" as OK1 {
    estado : 0 abiertos
  }
  class "Development Case y Change Request" as OK2 {
    estado : 0 abiertos
  }
  class "Iteration Assessment" as OK3 {
    estado : no evaluada por diseno
  }
}

M1 -[hidden]- M2
M3 -[hidden]- M4
M5 -[hidden]- M6

note bottom of M1
  M1, M4 y M5 son el mismo defecto en tres artefactos:
  la columna de volatilidad republicada por quien ya
  no es su fuente. No se fusionan: tres propietarios y
  tres lectores aguas abajo distintos.
end note
note bottom of M2
  M2 y M6 nacen de la misma decision del stakeholder
  sobre la linea base de BG-001 y se cierran juntos,
  cada uno en su artefacto.
end note
@enduml
```

| # | Hallazgo | Lente emisora | Criterio | Severidad | Propietario | Plazo |
|---|---|---|---|---|---|---|
| 1 | `Vision#F1` | Reviewer | `consumed-defect` | Mayor | System Analyst | Inception It-3, antes de la tercera convocatoria |
| 2 | `Vision#F1` | Management Reviewer | `consumed-defect` | Mayor | System Analyst | Inception It-3, antes de la tercera convocatoria |
| 3 | `Iteration Plan#F2` | Reviewer | `consumed-defect` | Mayor | Project Manager | Inception It-3, antes de la tercera convocatoria |
| 4 | `Risk List#F1` | Management Reviewer | `consumed-defect` | Mayor | Project Manager | Inception It-3, tras `Vision#F1` de gestión |
| 5 | `Test Evaluation Summary#F3` | Reviewer | `consumed-defect` | Mayor | Test Manager | Inception It-3, antes de la tercera convocatoria |
| 6 | `Software Architecture Document#F3` | Reviewer | `trace-gap` | Mayor | System Analyst (custodio de trazas) | Inception It-3, tras `Vision#F1` técnica |
| 7 | `Risk List#F1` | Reviewer | `contained-defect` | Menor | Project Manager | Siguiente turno del propietario |

Los siete carecen de objeto de resolución en el ledger SCM. Diez hallazgos del ledger REV-01 llevan la suya y están cerrados por la lente que los emitió: `Supplementary Specification#F1` (Crítico), `Use-Case Model#F1`, `Software Architecture Document#F1` y `#F2`, `Iteration Plan#F1` (técnica y de gestión) y `#F2` (gestión), `Test Evaluation Summary#F1` y `#F2`, `Development Case#F1`.

#### Distribución por artefacto

```plantuml
@startuml PortalLCO2_Density
title Hallazgos abiertos por artefacto al cierre de REV-02 - siete en cinco artefactos, cinco artefactos limpios
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Con dos lentes sobre el mismo artefacto" #F8CECC {
  class "Vision" as V {
    mayores : 2
    lentes : tecnica y gestion
    causa distinta : columna de volatilidad / linea base de BG-001
    criterio : consumed-defect en ambos
  }
  class "Risk List" as RL {
    mayores : 1
    menores : 1
    lentes : gestion y tecnica
    causa distinta : tratamiento de R004 / Document Control
  }
}

package "Con un hallazgo abierto" #FFE0E0 {
  class "Software Architecture Document" as SAD {
    mayores : 1
    lente : tecnica
    criterio : trace-gap
  }
  class "Iteration Plan" as IP {
    mayores : 1
    lente : tecnica
    criterio : consumed-defect
  }
  class "Test Evaluation Summary" as TES {
    mayores : 1
    lente : tecnica
    criterio : consumed-defect
  }
}

package "Cerrados sin defecto abierto" #D5E8D4 {
  class "Use-Case Model" as UCM {
    abiertos : 0
    nota : es la fuente correcta contra la que
    nota : se corrigen los tres artefactos que la citan
  }
  class "Supplementary Specification" as SS {
    abiertos : 0
    nota : cerro su Critico en REV-02
  }
  class "Development Case" as DC {
    abiertos : 0
  }
  class "Change Request" as CR {
    abiertos : 0
  }
  class "Iteration Assessment" as IA {
    abiertos : 0
    nota : no evaluada por diseno
  }
}

V -[hidden]- RL
SAD -[hidden]- IP
IP -[hidden]- TES

note bottom of V
  Dos lentes, dos defectos distintos sobre el mismo
  artefacto. No son duplicado: se corrigen en el mismo
  turno de su propietario, en dos lineas diferentes.
end note
note bottom of UCM
  Que la fuente este limpia y cinco de los once
  artefactos no tengan deuda es lo que hace que las
  siete correcciones sean de cita y no de replanteo.
end note
@enduml
```

#### Conflictos entre lentes resueltos en esta consolidación

**Conflicto 1 — dos Mayores de lentes distintas sobre el mismo artefacto, con la misma clave.** `Vision` lleva un `#F1` de la lente técnica (la columna Volatilidad republicada con valores falsos) y un `#F1` de la lente de gestión (el marcador `[ASSUMPTION]` de la línea base de BG-001 que sobrevive a la respuesta del stakeholder). Son defectos distintos sobre secciones distintas del mismo artefacto, y el servicio los mantiene separados por lente. Resolución: se conservan como dos entradas del ledger, se asignan al mismo propietario (System Analyst) con una sola acción porque se corrigen en el mismo turno, y el cierre requiere dos llamadas — cada lente cierra la suya. Fundirlas dejaría el cierre de una de las dos en manos de la lente equivocada.

**Conflicto 2 — `Risk List` lleva también dos `#F1`, y de severidades distintas.** La lente técnica emitió un Menor (Document Control en Iteración 1) y la lente de gestión un Mayor (tratamiento de R004 desalineado de la decisión del stakeholder). Resolución: no se agregan ni se compensan. El Menor no bloquea la puerta y se corrige en el siguiente turno del propietario; el Mayor bloquea y entra en el grupo de corrección que debe cerrarse antes de la tercera convocatoria. Ambos tienen el mismo propietario, el Project Manager.

**Conflicto 3 — LCO-3 adjudicado PASS por una lente y PARCIAL por otra.** La lente técnica declara LCO-3 en PASS con defecto contenido, apoyándose en que la puntuación, la escala y el anclaje en CON-032 son correctos. La lente de gestión lo declara PARCIAL, porque el tratamiento de R004 contradice la decisión del stakeholder tomada en esta misma revisión. Resolución: prevalece PARCIAL. Las dos lecturas son correctas sobre objetos distintos — la puntuación frente al tratamiento — pero `Risk List#F1` de gestión sigue en el ledger sin resolver, y un criterio con un hallazgo abierto no se declara cumplido. La lectura más estricta es la que el propio criterio LCO-8 hace operativa.

**Conflicto 4 — la cuenta de Mayores abiertos difiere entre la narrativa de una lente y el ledger.** La lente de gestión cita cuatro Mayores abiertos; el ledger SCM registra seis. Los cuatro que la lente cita son el conjunto que esa lente adjudica a la puerta; los otros dos son de la lente técnica y se citan sin re-emitirse, que es lo correcto bajo la regla de una sola aplicación por criterio. Resolución: la consolidación ancla la cuenta al ledger — seis Mayores y un Menor — y registra la diferencia como de universo, no de discrepancia. Contar cuatro habría dejado dos Mayores fuera del veredicto sin que nadie los hubiera cerrado.

**Conflicto 5 — la lente de negocio no emitió hallazgos.** No es abstención ni lente inactiva. Auditó el veredicto §4 del Development Case contra el alcance declarado, inventarió las secciones de negocio de los artefactos, verificó la orden prioritaria del stakeholder en la Especificación Complementaria y cerró con dictamen `BR-OK-INACTIVE`. Bajo `business-process-led = false` verificado, las clases de defecto de esa lente no tienen portador en este proyecto. Resolución: cuenta como lente ejecutada con cero hallazgos y deja escrito que ninguno de los siete abiertos se resolvería activando Business Modeling. No se le atribuye aprobación de los defectos de las otras lentes, que declara expresamente ajenos.

#### Ausencias registradas sin convertirlas en hallazgo

| Ausencia | Por qué no es hallazgo | Dónde queda registrada |
|---|---|---|
| Iteration Assessment en plantilla | Se escribe en el punto de evaluación posterior a esta revisión, por diseño del proceso | Ninguna acción |
| Glosario no producido | Excluido para siempre por CON-033 — decisión declarada, no vacío | Development Case, disparadores opcionales |
| Modelo de Datos, Modelo de Despliegue, Prueba de Concepto, Prototipo de UI y Plan de Pruebas no producidos | Los seis disparadores se auditaron; ninguno salta en Inception, y los sujetos a fase se re-evalúan en Elaboration | Development Case, disparadores opcionales |
| Sin código de producto ni baseline etiquetada | Inception no produce código; no hay nada que integrar todavía | Ninguna acción |

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I2 -->

Las ocho acciones que la primera convocatoria abrió contra esta lente están cerradas, cada una con su `resolve_artifact_finding` y con la evidencia del artefacto corregido. La distribución de abajo cuenta los dos movimientos del ledger: lo que se cierra y lo que esta pasada abre.

```plantuml
@startuml ReviewerLCO2_DefectDistribution
title Distribución de defectos — Inception It-2, lente técnica: 8 cerrados del ledger REV-01, 5 nuevos
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "CERRADOS en It-2 — 8 de 8 del ledger REV-01" #D5E8D4 {
  class "Supplementary Specification#F1" as C1 {
    severidad previa : Critico
    criterio : undeclared-scope
    cierre : Resolved — auditoria de destacar retirada
  }
  class "Use-Case Model#F1" as C2 {
    severidad previa : Mayor
    criterio : consumed-defect
    cierre : Resolved — columna unica, UC-001 High
  }
  class "Software Architecture Document#F1" as C3 {
    severidad previa : Mayor
    criterio : subsystem-partition
    cierre : Resolved — 4 subsistemas por eje de cambio
  }
  class "Iteration Plan#F1 [tecnica]" as C4 {
    severidad previa : Mayor
    criterio : exit-criterion-unmet
    cierre : Resolved — ledger Change Request publicado
  }
  class "Test Evaluation Summary#F1" as C5 {
    severidad previa : Mayor
    criterio : unsourced-figure
    cierre : Resolved — cifra eliminada
  }
  class "Software Architecture Document#F2" as C6 {
    severidad previa : Menor
    criterio : trace-copied
    cierre : Resolved — tabla reescrita
  }
  class "Test Evaluation Summary#F2" as C7 {
    severidad previa : Menor
    criterio : contained-defect
    cierre : Resolved — 16 requisitos, 21 objetos
  }
  class "Development Case#F1" as C8 {
    severidad previa : Menor
    criterio : contained-defect
    cierre : Resolved — 4 familias reales
  }
}

package "NUEVOS en It-2 — lente tecnica" #F8CECC {
  class "Vision#F1" as N1 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : columna Volatilidad propia, valores falsos
    propietario : System Analyst
  }
  class "Iteration Plan#F2" as N2 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : UC-011 Medium (real High), UC-012 Medium (real Low)
    propietario : Project Manager
  }
  class "Software Architecture Document#F3" as N3 {
    severidad : Mayor
    criterio : trace-gap
    defecto : 8 aristas Realizes SUSPECT al cierre
    propietario : System Analyst (custodio de trazas)
  }
  class "Test Evaluation Summary#F3" as N4 {
    severidad : Mayor
    criterio : consumed-defect
    defecto : «unico CU en High» — son cuatro
    propietario : Test Manager
  }
  class "Risk List#F1" as N5 {
    severidad : Menor
    criterio : contained-defect
    defecto : Document Control en Iteracion 1, cuerpo en It-2
    propietario : Project Manager
  }
}

C1 -[hidden]- C2
C3 -[hidden]- C4
N1 -[hidden]- N2
N3 -[hidden]- N4

note bottom of N1
  Tres de los cuatro Mayores nuevos son el MISMO defecto
  visto en tres artefactos: la columna de volatilidad
  republicada por quien ya no es su fuente.
  Se registran por separado porque cada uno tiene
  su propietario y su propio lector aguas abajo.
end note
note bottom of N3
  El unico Major que no nace de la columna.
  Nace de que la Vista Logica cambio de componentes
  y el custodio de las trazas no reviso el cambio.
end note
@enduml
```

#### Cierres de la primera convocatoria — uno por hallazgo

| Hallazgo | Severidad previa | Qué lo cierra | Evidencia en el artefacto corregido |
|---|---|---|---|
| `Supplementary Specification#F1` | Crítico | La frase que obligaba a auditar destacar y quitar el destacado desapareció; la entrada de Auditoría enumera la lista cerrada del stakeholder, sin marca `[DERIVED]` | Sección Functionality, entrada Auditoría: «La lista es cerrada y es la del stakeholder: destacar una noticia o quitarle el destacado NO se audita» |
| `Use-Case Model#F1` | Mayor | Un solo valor de volatilidad por UC; UC-001 High en la encuesta y en su especificación, cuatro High declarados con su criterio de elección | Use-Case Survey: «| UC-001 | Fichar entrada o salida | Empleado | Must | High | FR-001, FR-013 |» |
| `Software Architecture Document#F1` | Mayor | Vista Lógica rehecha sobre el eje de cambio: cuatro subsistemas por lo que encapsulan, dos mecanismos transversales, capas degradadas a empaquetado | Logical View: «Cuatro subsistemas nombrados por lo que encapsulan, más dos mecanismos transversales»; paquete de Presentación rotulado «empaquetado, no subsistema» |
| `Iteration Plan#F1` (técnica) | Mayor | El artefacto Change Request existe con su ledger operativo y el régimen `cr:*` vivo en el tracker | Change Request, Decisions and Status: «el criterio de salida 6 del Iteration Plan … queda materializado»; Issue #2 con `cr:complete` |
| `Test Evaluation Summary#F1` | Mayor | La cifra de esfuerzo relativo fue eliminada, no reetiquetada; la carga se planifica por iteración con los umbrales de cada Iteration Plan | Estrategia de cobertura: «sin acotación previa por porcentaje» |
| `Software Architecture Document#F2` | Menor | Una fila por elemento, inputs declarados solo en Traces From, Traces To únicamente `DependsOn`, sin fila vacía | Traceability: seis filas, ninguna vacía |
| `Test Evaluation Summary#F2` | Menor | Recuento separado en sus tres familias: 13 FR, 3 NFR, 5 AC — 16 requisitos y 21 objetos exigibles | Test Summary: «16 requisitos declarados, 21 objetos exigibles» |
| `Development Case#F1` | Menor | El veredicto del Modelo de Datos se funda sobre las cuatro familias reales y cuenta cinco entidades; una sola viñeta de Business Modeling | Optional Artifact Triggers, Modelo de Datos: «cuatro familias … cinco, bajo el umbral de diez» |

#### Acciones abiertas que esta pasada abre

| Hallazgo | Severidad | Propietario | Acción que lo cierra |
|---|---|---|---|
| `Vision#F1` | Mayor | System Analyst | Retirar la columna Volatilidad de Features o copiarla literal del Use-Case Model, con la remisión al UC de cada función |
| `Software Architecture Document#F3` | Mayor | System Analyst (custodio de trazas) | Revisar las ocho aristas `Realizes` SUSPECT contra la Vista Lógica corregida y declararlas limpias en el registro |
| `Iteration Plan#F2` | Mayor | Project Manager | Corregir UC-011 a High y UC-012 a Low, o retirar el valor de la tabla; ajustar la frase que declara no reproducir la columna |
| `Test Evaluation Summary#F3` | Mayor | Test Manager | Sustituir «único CU en High» por los cuatro High reales y corregir los insumos de prueba de Elaboration |
| `Risk List#F1` | Menor | Project Manager | Document Control a Iteración 2 y nodo del diagrama sin iteración en el título |

**Precedencia entre las cuatro Mayores.** Las tres que nacen de la columna — `Vision#F1`, `Iteration Plan#F2` y `Test Evaluation Summary#F3` — se resuelven contra el Use-Case Model, que ya está correcto: son correcciones de cita, no de juicio, y no dependen entre sí. `Software Architecture Document#F3` va después: la revisión de las aristas debe hacerse sobre la Vista Lógica ya corregida, que es el estado actual, de modo que puede ejecutarse en el mismo ciclo sin esperar a las otras tres. El Menor del Risk List no bloquea nada y se corrige en el siguiente turno de su propietario.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Acciones abiertas de esta lente: ninguna.** No hay hallazgo propio que cerrar —el ledger no registra ninguno emitido por esta lente en la convocatoria anterior— y no hay trabajo pendiente del Business Process Analyst que bloquee la puerta, ni acción que encomendar a otro rol por causa de esta disciplina.

**Reconciliación de la convocatoria anterior.** Cero cierres por esta lente, y por una razón que conviene dejar escrita: los defectos de REV-01 los emitieron las lentes técnica y de gestión, y solo la lente que los emitió puede cerrarlos. Esta lente no toca hallazgos ajenos, ni los re-emite, ni los rebaja.

```plantuml
@startuml BRLCO2_Disposition
title Disposicion de la lente de negocio — segunda convocatoria LCO
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "VEREDICTO: BR-OK-INACTIVE sostenido" #D5E8D4 {
  class "Business Modeling NO APLICABLE" as V {
    veredicto 4 : re-verificado contra el alcance
    veredicto 10 : no afecta a esta lente
    CR abierta que re-dispare : 0
    hallazgos de esta lente : 0
    preguntas al stakeholder : 0
  }
}

package "Aprobados desde la lente de negocio" #D5E8D4 {
  class "Development Case" as DC {
    veredicto : APROBADO
    fundamento : 4 criterios de la seccion 4 auditados
  }
  class "Vision" as VIS {
    veredicto : APROBADO
    fundamento : BG-001..BG-003 cuantificados, base marcada
  }
  class "Use-Case Model" as UCM {
    veredicto : APROBADO
    fundamento : 0 secciones de negocio, estado correcto
  }
  class "Supplementary Specification" as SS {
    veredicto : APROBADO
    fundamento : 9 reglas con ID, fuente, adjuncion
  }
}

package "Fuera del alcance de esta lente" #EEEEEE {
  class "Glossary" as GL {
    estado : excluido por CON-033
    disposicion : no aplica
  }
  class "Vision#F1 columna Volatilidad" as F1 {
    lente emisora : tecnica
    esta lente : no la re-emite
  }
  class "SAD#F3 · IP#F2 · TES#F3 · RL#F1" as OTHER {
    lente emisora : tecnica
    esta lente : no los re-emite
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
    nota : ningun modelado de negocio puede aflorar
    nota : mas tarde como trabajo no planificado
  }
}

V --> DC
V --> VIS
V --> UCM
V --> SS
F1 --> NO
OTHER --> NO
DEBT --> YES

note bottom of V
  La orden prioritaria del stakeholder — retirar la auditoria
  del destacado — esta verificada ejecutada en el artefacto:
  la entrada de Auditoria declara la lista cerrada y el
  diagrama de alcance marca la rama como NO se audita.
end note
note bottom of DEBT
  Dictamen de esta lente en la puerta: ni bloquea ni sanciona.
  Llega sin hallazgos y con la disciplina correctamente fuera
  de alcance, que es todo lo que el modelado de negocio
  puede aportar a este hito.
end note
@enduml
```

**Acciones que esta lente deja a los demás, sin emitirlas como propias.** El orden de corrección confirmado por el stakeholder —empezar retirando la auditoría del destacado— está ejecutado en la Especificación Complementaria y arrastrado fuera del Software Architecture Document y del Test Evaluation Summary, que es lo que esta lente podía verificar por su cuenta. Lo que queda abierto son las cuatro citas de la columna de volatilidad y las ocho aristas de trazabilidad, con propietario y lente emisora ya asignados. Business Modeling no participa en ninguna de ellas: activarla para corregir una columna de volatilidad sería exactamente el error que el veredicto §4 existe para evitar.

**Condición de re-disparo, registrada para que no se pierda.** Esta lente vuelve a tener trabajo si una Petición de Cambio o una expansión de alcance introduce rediseño de proceso, exige validación de vocabulario de dominio, o deja una decisión de negocio sin resolver que hoy llega resuelta. En ese momento el veredicto §4 deja de sostenerse, Business Modeling pasa a activa y su ausencia se convierte en el defecto principal, con la exigencia del modelo de negocio completo —casos de uso de negocio, realizaciones con trabajadores y entidades, y anotaciones de automatización—. Mientras el ledger no registre tal CR, la condición no se cumple.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

#### Cierres de esta lente en REV-02

Los dos hallazgos de gestión de la primera convocatoria están cerrados, verificados en el artefacto corregido y no en la declaración de su autor.

| Hallazgo | Severidad previa | Qué lo cierra | Evidencia en el artefacto corregido |
|---|---|---|---|
| `Iteration Plan#F1` (gestión) | Mayor | La fila AC-004 declara que no es compuerta de ningún hito: resultado de negocio posterior, medido por STK-002 con Infraestructura fuera del proyecto; BG-003 comparte ese destino y la nota del Gantt lo repite | «no es compuerta de ningún hito del proyecto: resultado de negocio posterior al proyecto, medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera del proyecto; el hito PR se cierra sin esperar la ventana de 3 meses» |
| `Iteration Plan#F2` | Menor | La tabla de tramos no declara estado de terminación de ningún tramo y remite al Document Control de cada artefacto y al Review Record, dueños de ese estado; la columna «Estado» y la afirmación «listo (comprobado en S1)» desaparecieron | «Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record REV-02 … esta tabla no declara ninguno» |

#### Acciones abiertas que esta convocatoria deja

| Acción | Propietario | Severidad | Cierra cuando |
|---|---|---|---|
| Retirar el marcador `[ASSUMPTION]` de la línea base de BG-001 y escribir la decisión del stakeholder: medición fuera del proyecto, una vez entregado, retrospectiva | System Analyst | Mayor | La Vision no afirma ningún punto de captura dentro del proyecto |
| Reescribir el tratamiento de R004 sobre esa decisión; retirar la planificación de Transición y al Project Manager como ejecutor; recalcular magnitud y propietario | Project Manager | Mayor | El registro no programa captura dentro del proyecto y R004 deja de figurar como riesgo moderado propio del equipo |
| Revisar las ocho aristas `Realizes` SUSPECT contra la Vista Lógica corregida y declararlas limpias | System Analyst (custodio de trazas) | Mayor | El árbol no marca SUSPECT en ninguna arista de realización — `Software Architecture Document#F3` |
| Sustituir «único CU en Volatility: High» por los cuatro reales y corregir los insumos de prueba de Elaboration | Test Manager | Mayor | Las menciones coinciden con la columna del Use-Case Model — `Test Evaluation Summary#F3` |
| Actualizar el Document Control del registro de riesgos y el rótulo del nodo del diagrama | Project Manager | Menor | `Risk List#F1` (lente técnica) cerrado |

**Precedencia.** Los dos hallazgos de esta lente se cierran juntos y contra la misma decisión: el Vision deja de marcar el supuesto y la Lista de Riesgos deja de programar la captura. No dependen de los otros dos Mayores, ni éstos de ellos. El Menor del registro de riesgos pertenece a la lente técnica y se corrige en el turno de su propietario.

**Lo que esta puerta verifica y sostiene — sin hallazgo de esta lente.**

**Change Request.** El ledger existe, su registro de decisiones declara que no hay Peticiones de Cambio abiertas hacia un artefacto, y remite al Issue del tracker como estado vivo bajo el régimen `cr:*` que el plan exige en su criterio de salida 6. Con él, LCO-7 pasa a MET.

**Iteration Plan, además de los dos cierres.** Ocho iteraciones y cuatro puertas sin fecha de arranque ni duración inventada por tramo; las puertas humanas figuran como sucesos de cola medida y no como estimación (R005, CON-023); no se recorta ni se aplaza alcance declarado en ningún criterio de salida.

**Risk List, además del defecto de R004.** Cinco riesgos con probabilidad e impacto en la escala del Development Case y magnitud igual a la banda de su producto, sin escala propia; R001, R002 y R005 anclados en la concesión previa de la patrocinadora citando su párrafo; R003 evita nombrando la etapa que elimina su causa —la PoC del flujo A1 sobre Chrome y Edge reales con red real cortada— y R004 transfiere al propietario correcto. Ninguna mitigación ni contingencia recorta o aplaza alcance declarado. Las aristas `DependsOn` de R001..R005 hacia UC-001, UC-004, UC-011, BG-001 y BG-003 están en el árbol y limpias.

**Development Case.** Conformidad con la línea base verificada por esta lente: la disciplina de Business Modeling figura inactiva con su veredicto fundado, la de Discovery no aplica por regla del proyecto, la propiedad primaria de los artefactos CORE está intacta y no se lista ningún artefacto fuera del universo CORE más opcionales.

**Iteration Assessment.** No evaluada por diseño: el Project Manager la escribe en el punto de evaluación posterior a esta revisión y no podría describir la iteración que se revisa. Su ausencia no es hallazgo ni condición de la puerta.

#### Decisiones del stakeholder en esta revisión

| Pregunta | Respuesta registrada | Efecto |
|---|---|---|
| ¿Sigue aceptando el alcance y los objetivos declarados? | Sí | `Stakeholder confirmation: CONFIRMED` — LCO-1 se mantiene en MET; la frontera del alcance sigue acordada |
| ¿Sanciona avanzar más allá del hito LCO? | No | `Stakeholder sanction: REFUSED` — la fase no avanza; el remedio es otra iteración de Inception, contingencia declarada de R005 |
| ¿Dónde se captura la línea base que BG-001 mide? | Las mediciones se harán fuera de este proyecto, una vez entregado, como verificación retrospectiva | Retira el supuesto del Vision y obliga a reescribir el tratamiento de R004 — los dos hallazgos nuevos de esta lente |

**Stakeholder acceptance:** el stakeholder confirmó el alcance y los objetivos declarados en esta revisión; su respuesta es la aceptación registrada.

### Review Coordinator lens
<!-- review: Inception I1 -->

#### Orden de corrección para la segunda convocatoria

Cinco acciones bloquean la puerta y cuatro no. El orden no es una preferencia de estilo: dos
precedencias, si se invierten, reproducen el defecto que la corrección persigue.

```plantuml
@startuml PortalCorrectionChainIt2
title Orden de correccion para la segunda convocatoria del hito LCO - precedencias que no deben romperse
skinparam shadowing false

|#LightYellow|ReviewCoordinator|
start
:Prioridad 1 - desbloquear el Critico;
|#MediumSpringGreen|System Analyst|
:Eliminar de la Supplementary Specification la auditoria de\ndestacar y quitar el destacado;\nalinear la entrada de NFR-003 con la lista cerrada;

fork
  |#LightBlue|Software Architect|
  :Retirar del diseno la auditoria heredada\nque COMP-003 escribia en cada operacion;
fork again
  |#LightBlue|Test Manager|
  :Retirar de los objetos verificables\nla auditoria heredada de NFR-003;
end fork

|#MediumSpringGreen|System Analyst|
:Publicar una sola volatilidad por UC,\ncon UC-001 en High;
|#LightBlue|Software Architect|
:PRIORIDAD 2 - rehacer la Vista Logica sobre el eje de cambio\n(solo despues de la columna de volatilidad);

fork
  |#LightBlue|Change Control Manager|
  :Prioridad 3 - publicar el artefacto Change Request\ncon el ledger operativo y las etiquetas cr:*;
fork again
  |#LightBlue|Project Manager|
  :Prioridad 4 - incorporar al Iteration Plan la decision\nsobre AC-004 y BG-003, medida por STK-002 fuera del proyecto;
fork again
  |#LightBlue|Test Manager|
  :Prioridad 5 - retirar o marcar como supuesto\nla cifra de esfuerzo de prueba;
end fork

|#LightYellow|ReviewCoordinator|
:Segmento 6 - menores, sin bloquear:\ntrazabilidad del SAD, recuento del TES,\nfundamento del Modelo de Datos en el DC,\nestados del plan;
:Segunda convocatoria del hito LCO\ncon los hallazgos reconciliados uno a uno;
stop

note right
  Las dos flechas que importan: la Vista Logica
  consume la columna de volatilidad, y el retrabajo
  del Critico no se agota en el artefacto que lo
  contiene. Reordenarlas reproduce el defecto.
end note
@enduml
```

#### Estado de cada hallazgo y su verificación de cierre

Ningún hallazgo se cierra en esta revisión: cerrar exige la corrección del propietario y la
comprobación de la lente que lo emitió, y ninguna de las dos ha ocurrido. La columna de cierre
nombra la lente que debe llamar a `resolve_artifact_finding`, no un estado que este documento
pueda declarar por su cuenta.

| Hallazgo | Acción ordenada | Propietario | Verifica el cierre |
|---|---|---|---|
| `Supplementary Specification#F1` | Eliminar la auditoría del destacado y alinear NFR-003 con la lista cerrada del stakeholder | System Analyst | Reviewer (lente técnica) |
| Arrastre de `Supplementary Specification#F1` | Retirar del diseño y de los objetos verificables la auditoría heredada | Software Architect, Test Manager | Reviewer, sobre los artefactos que la heredaron |
| `Use-Case Model#F1` | Una sola volatilidad por UC, UC-001 en High, columna publicada como fuente única | System Analyst | Reviewer (lente técnica) |
| `Software Architecture Document#F1` | Rehacer la Vista Lógica sobre el eje de cambio | Software Architect | Reviewer (lente técnica) |
| `Iteration Plan#F1` (técnica) | Publicar el artefacto Change Request con el ledger operativo | Change Control Manager | Reviewer (lente técnica) |
| `Iteration Plan#F1` (gestión) | Incorporar la decisión sobre AC-004 y BG-003; ningún hito se bloquea por esa medición | Project Manager | Management Reviewer |
| `Test Evaluation Summary#F1` | Retirar la cifra de esfuerzo de prueba o marcarla como supuesto | Test Manager | Reviewer (lente técnica) |
| `Software Architecture Document#F2` | Reescribir la tabla de trazabilidad con una arista por fila y eliminar la fila vacía | Software Architect | Reviewer (lente técnica) |
| `Iteration Plan#F2` | Sustituir los estados «listo» por el estado verificable de cada tramo | Project Manager | Management Reviewer |
| `Test Evaluation Summary#F2` | Separar las tres familias del recuento: 13 FR, 3 NFR, 5 AC | Test Manager | Reviewer (lente técnica) |
| `Development Case#F1` | Fundamentar el disparador del Modelo de Datos sobre las cuatro familias reales | Process Engineer | Reviewer (lente técnica) |

#### Ciclo de vida del hallazgo y ruta de escalado

```plantuml
@startuml PortalFindingLifecycleLCO
title Ciclo de vida del hallazgo y ruta de escalado - estado de los 10 hallazgos del hito LCO
skinparam shadowing false

[*] --> Registrado : record_artifact_finding\n(criterio y severidad declarados)
Registrado --> ConPropietario : ReviewCoordinator asigna\npropietario y plazo
ConPropietario --> Critico : severidad Critico
ConPropietario --> BloqueaPuerta : severidad Mayor
ConPropietario --> RegistradoMenor : severidad Menor o Info

Critico --> EscaladoStakeholder : REQUIRES_USER_INPUT\ninmediato - el equipo no puede desbloquearlo solo
EscaladoStakeholder --> EnCorreccion : el stakeholder decide
EnCorreccion --> Resuelto

BloqueaPuerta --> EnCorreccion : el propietario repara
RegistradoMenor --> EnCorreccion : en el turno siguiente del propietario,\ndespues de Critico y Mayor

EnCorreccion --> Resuelto : el propietario declara la correccion
Resuelto --> Verificado : la lente que lo emitio comprueba\nresolve_artifact_finding
Verificado --> Cerrado
Cerrado --> [*]

Critico --> Vencido : plazo incumplido
BloqueaPuerta --> Vencido : plazo incumplido
Vencido --> EscaladoStakeholder : aviso escrito al\nProject Manager en 1 dia habil
Vencido --> CcbProceso : defecto sistemico repetido\n-> Configuration and Change Management Board

state "Estado real en esta puerta" as Real {
  Real : Critico SS#F1 - EnCorreccion, decision recibida
  Real : Mayores UCM/SAD/IP/TES - BloqueaPuerta
  Real : Menores SAD/IP/TES/DC - RegistradoMenor
  Real : Vencidos - ninguno: primera revision, plazos fijados hoy
}

note right of Verificado
  Solo cierra la lente que lo emitio. Una frase del Review
  Record que diga "resuelto" no cierra nada: cierra la
  llamada resolve_artifact_finding de esa lente.
end note
@enduml
```

#### Métricas de efectividad de este evento de revisión

Primer evento de revisión del proyecto: se reportan los indicadores actuales. No hay tendencia que
calcular y este documento no la inventa — no existen iteraciones ni ciclos anteriores de revisión
contra los que compararse.

```plantuml
@startuml PortalLCO_Effectiveness
title Efectividad de la revision en la puerta LCO - primer evento del proyecto, metricas actuales sin tendencia
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Cobertura de revision - 90 por ciento" #D5E8D4 {
  class "Artefactos elegibles planificados" as PLAN {
    total : 10
    detalle : Development Case, Vision, Use-Case Model,
    detalle : Supplementary Specification, Risk List,
    detalle : Iteration Plan, SAD, Test Evaluation Summary,
    detalle : Change Request, Review Record
  }
  class "Artefactos con revision formal" as DONE {
    total : 9
    lentes : Reviewer, BusinessReviewer, ManagementReviewer
  }
  class "Artefactos sin revision" as MISS {
    total : 1
    artefacto : Change Request
    motivo : no producido, luego no revisable
  }
}

package "Densidad de defectos por artefacto revisado" #FFF2CC {
  class "Iteration Plan" as D1 {
    hallazgos : 3
    mayor : 2 - tecnica y gestion
    menor : 1
  }
  class "Software Architecture Document" as D2 {
    hallazgos : 2
    mayor : 1
    menor : 1
  }
  class "Test Evaluation Summary" as D3 {
    hallazgos : 2
    mayor : 1
    menor : 1
  }
  class "Supplementary Specification" as D4 {
    hallazgos : 1
    critico : 1
  }
  class "Use-Case Model" as D5 {
    hallazgos : 1
    mayor : 1
  }
  class "Development Case" as D6 {
    hallazgos : 1
    menor : 1
  }
  class "Vision y Risk List" as D7 {
    hallazgos : 0
    estado : aprobados
  }
}

package "Indicadores no calculables en este evento" #EEEEEE {
  class "Densidad por pagina o por KLOC" as N1 {
    estado : NO CALCULABLE
    causa : ninguna magnitud de tamano de artefacto
    causa : ha sido medida en esta revision
  }
  class "Eficiencia de retirada de defectos" as N2 {
    estado : NO CALCULABLE
    causa : Inception no produce producto ejecutable
    causa : no hay defectos hallados en prueba con los
    causa : que comparar los 10 hallados en revision
  }
  class "Esfuerzo de retrabajo" as N3 {
    estado : NO MEDIDO
    causa : ningun tramo ha medido su consumo todavia
    causa : se registra al cerrar la iteracion
  }
}

PLAN --> DONE
DONE --> MISS
D1 -[hidden]- D7

note bottom of MISS
  Un artefacto planificado que no se produce no cuenta como
  cobertura: la cobertura es 9 de 10, no 9 de 9. Su ausencia
  es Iteration Plan F1 (tecnica).
end note
note bottom of N2
  Un indicador que este evento no puede calcular se declara
  NO CALCULABLE con su causa. No se estima ni se sustituye
  por una impresion: la primera revision del proyecto no
  tiene contra que compararse.
end note
note bottom of D1
  La mayor densidad no senala una disciplina debil: el plan
  es donde afloran las incoherencias entre artefactos, y su
  criterio de salida 6 depende de un artefacto de otro rol.
end note
@enduml
```

**Lectura de los indicadores actuales.** La cobertura es 90 % (9 de 10 artefactos elegibles
revisados por las tres lentes). Diez hallazgos sobre nueve artefactos revisados: uno Crítico, cinco
Mayores, cuatro Menores. La densidad se concentra en el Iteration Plan (3), y ese dato no señala un
plan mal escrito sino la posición del plan en la cadena: es el artefacto donde afloran las
incoherencias entre los demás, y es el único cuyo criterio de salida depende de un artefacto
producido por otro rol. Vision y Risk List cierran con cero hallazgos en las tres lentes: dos de
los nueve artefactos revisados no generaron deuda.

**Eficiencia de retirada de defectos: no calculable en este evento.** Inception no produce código
ejecutable y esta revisión no ha corrido ningún test, de modo que no existe denominador contra el
que comparar los diez defectos hallados en revisión. El indicador se calculará cuando Construction
produzca defectos hallados en prueba. No se reporta una cifra estimada: una eficiencia inventada
es peor que la ausencia declarada.

**Esfuerzo de retrabajo: no medido.** Las cuatro acciones bloqueantes y las cuatro menores se
ejecutan en Inception It-2, y su gasto se registrará al cerrar esa iteración, en tokens y tiempo
transcurrido, con los dos relojes separados (`CON-023`). No hay presupuesto ni tope declarado y
esta revisión no fija ninguno.

## Disposition
### Reviewer lens
<!-- review: Inception I2 -->

**Disposición de esta lente: APROBADO CON CAMBIOS.** Los ocho defectos de la primera convocatoria están corregidos de verdad — no reetiquetados — y las dos correcciones de mayor peso, la retirada de la auditoría declinada y la reconstrucción de la Vista Lógica sobre el eje de cambio, se ejecutaron en todos los artefactos a los que arrastraban, no solo en el que portaba el hallazgo. Lo que impide el cierre limpio es un defecto nuevo, y su forma es lo que lo hace reseñable: el Use-Case Model publicó por fin la columna de volatilidad como fuente única y correcta, y tres artefactos que la citan la reescribieron con valores incompatibles mientras declaraban no reproducirla. La corrección de fondo funcionó; su propagación no.

**Lo que esta lente aporta al veredicto del hito.** Cuatro Mayores abiertos, ninguno Crítico. Ninguno exige una decisión del stakeholder: los cuatro se cierran corrigiendo una cita contra un artefacto que ya está bien, o revisando un registro de trazas contra una vista ya corregida. No hay pregunta que elevar — y por eso esta lente no emite `REQUIRES_USER_INPUT`.

**Los criterios de salida del hito que esta lente puede juzgar.** LCO-2 (frontera del alcance y trazabilidad) en NO MET por las ocho aristas SUSPECT: el grafo marca la cadena como no revisada y la puerta no puede afirmar cobertura que el propio árbol no confirma. LCO-7 (gobierno del cambio) pasa a MET: el Change Request existe, el ledger opera y el régimen `cr:*` está vivo en el tracker. LCO-8 (baseline sin Crítico ni Mayor abierto) en NO MET por los cuatro Mayores de arriba, además de lo que registren las otras lentes. LCO-1, LCO-3, LCO-4 y LCO-5 se sostienen con los defectos contenidos que la matriz de `Review Scope and Criteria` detalla.

```plantuml
@startuml ReviewerLCO2_Disposition
title Disposición de la lente técnica ante la segunda convocatoria LCO
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0

package "Lo que la corrección de It-2 logró" #D5E8D4 {
  class "8 de 8 cerrados" as CLOSED {
    sin reetiquetar : cifra de esfuerzo eliminada, no marcada
    sin reetiquetar : auditoria retirada de los 4 artefactos
    sin reetiquetar : Vista Logica rehecha, no renombrada
  }
  class "Arrastres ejecutados" #D5E8D4 {
    SS#F1 arrastro : retirado del SAD Data View
    SS#F1 arrastro : retirado de COMP-003 y del TES
    UCM#F1 arrastro : SAD, IP y TES citan la columna nueva
  }
  class "Gobierno del cambio en pie" as CRG {
    Change Request : ledger + cr:* vivo
    Issue #2 : cr:complete
    criterio de salida 6 : materializado
  }
}

package "Lo que impide el cierre limpio" #F8CECC {
  class "4 Mayores abiertos" as OPEN {
    Vision#F1 : columna republicada con valores falsos
    IP#F2 : UC-011 Medium donde es High
    TES#F3 : «unico High» donde son cuatro
    SAD#F3 : 8 aristas SUSPECT
  }
  class "1 Menor abierto" as MINOR {
    Risk List#F1 : Document Control atrasado
  }
  class "0 Criticos" as CRIT {
    ninguna pregunta al stakeholder
    los 4 se cierran corrigiendo citas
  }
}

package "Criterios LCO juzgados por esta lente" #FFF2CC {
  class "LCO-2 trazabilidad" as LCO2 {
    estado : NO MET
    causa : 8 aristas SUSPECT
  }
  class "LCO-7 gobierno del cambio" as LCO7 {
    estado : MET
    causa : ledger operativo publicado
  }
  class "LCO-8 baseline limpia" as LCO8 {
    estado : NO MET
    causa : 4 Mayores + 1 Menor de esta lente
  }
}

CLOSED -[hidden]- OPEN
LCO2 -[hidden]- LCO7

note bottom of OPEN
  Tres de los cuatro son el mismo defecto:
  la columna de volatilidad republicada
  por quien ya no es su fuente.
  Se cierran contra el Use-Case Model,
  que ya esta correcto.
end note
note bottom of CRIT
  Ningun hallazgo de esta lente exige
  decision del stakeholder.
  No se emite REQUIRES_USER_INPUT.
end note
@enduml
```

**Por qué no es un veredicto de rechazo.** Un rechazo devolvería la baseline al punto de partida; los defectos que quedan son de cita y de registro, y la sustancia que la primera convocatoria puso en duda — el alcance de auditoría, la partición en subsistemas, la fuente de la volatilidad, la cifra de esfuerzo, el ledger de cambios — está resuelta y verificable en los artefactos. Lo que falta es que el resto de la baseline lea la fuente corregida en vez de rescribirla, y que el custodio de trazas revise una vista que cambió de componentes. Eso es trabajo de una pasada corta, no de otra iteración de replanteo.

**Por qué no es un veredicto de aprobación.** Los cuatro Mayores son de contenido consumido: cada uno tiene un rol aguas abajo que hereda el valor equivocado. El Test Designer de Elaboration hereda un recorte de insumos de prueba que omite tres de los cuatro casos de uso volátiles; el Project Manager hereda un UC-011 degradado que sale de la lista de los que conducen la arquitectura; el stakeholder lee en el Vision una volatilidad que contradice la del modelo; y el grafo de trazas no confirma la cobertura que la puerta debe leer. Aprobar con esos cuatro abiertos sería declarar cumplido un criterio — LCO-8 — que no lo está.

### Business Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Dictamen de esta lente: `BR-OK-INACTIVE` — Business Modeling NO APLICABLE, veredicto §4 sostenido. Sin hallazgos, sin acciones, sin bloqueo de la puerta por causa de esta disciplina, y sin razón que esta lente pueda oponer a la sanción de las otras.**

**Veredicto del hito desde el ángulo de negocio.** Esta lente no aporta ninguna de las dos cosas que una lente aporta en una puerta: ni una razón para bloquear —porque no hay defecto de negocio que registrar— ni una razón para sancionar —porque el dictamen del hito lo componen las tres lentes y la de negocio llega sin reservas propias—. Lo que sí deja establecido, y es lo único que su disciplina puede dar a este hito, es que **no queda deuda de modelado de negocio pendiente que pueda aflorar más tarde como trabajo no planificado**: ni un caso de uso de negocio sin realizar, ni un trabajador sin disposición de automatización, ni una entidad sin dueño, ni una decisión de negocio sin resolver que Elaboration vaya a descubrir por su cuenta.

**Disposición por artefacto, desde esta lente:**

| Artefacto | Disposición | Fundamento |
|---|---|---|
| Development Case | Aprobado | Veredicto §4 correcto y re-verificado contra el alcance; inactividad declarada con razón; ninguna CR lo re-dispara |
| Vision | Aprobado desde la lente de negocio | BG-001..BG-003 cuantificados; su único supuesto de cuantificación marcado `[ASSUMPTION]`; el defecto `Vision#F1` es de la lente técnica |
| Use-Case Model | Aprobado desde la lente de negocio | 0 secciones de negocio, que es el estado correcto; el puente negocio→sistema lo cruzan 13 FR contra UC-001..UC-012 |
| Supplementary Specification | Aprobado desde la lente de negocio | Las reglas de negocio llegan identificadas, con fuente y adjuntas; la auditoría del destacado está retirada, que era la orden prioritaria del stakeholder |
| Change Request | Sin hallazgo desde esta lente | El ledger no registra CR abierta; ninguna introduce rediseño de proceso que active la disciplina |
| Glossary | No aplica | Excluido para siempre por CON-033 — decisión declarada, no vacío |

**Sobre la puerta LCO.** Los cuatro hallazgos Mayores y el Menor que el hito tiene abiertos pertenecen a la lente técnica y a sus propietarios; esta lente los cita y no los duplica, porque la severidad es del criterio y cada criterio se aplica una sola vez. Ninguno de ellos se resolvería activando Business Modeling: los cuatro primeros se cierran corrigiendo citas contra artefactos ya correctos, y el quinto actualizando un campo de Document Control. La disciplina de negocio no tiene nada que aportar a su corrección, y decirlo es el contenido de esta disposición.

**Lo que esta lente verificó de la orden del stakeholder.** La única instrucción que el stakeholder dio para esta pasada —ejecutar el orden de corrección empezando por retirar la auditoría del destacado que él declinó— está ejecutada allí donde esta lente alcanza a comprobarlo: la entrada de Auditoría de la Especificación Complementaria declara la lista cerrada de NFR-003 y afirma que destacar no se audita, sin marca `[DERIVED]`; su diagrama de alcance marca esa rama como no auditada; y el Use-Case Model dejó de exigir esa auditoría en UC-010. Destacar sigue en alcance como función (FR-010, CON-009); lo que salió del alcance es únicamente su rastro, que es exactamente lo que el stakeholder decidió.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Veredicto: NO-GO. La línea base del hito Lifecycle Objectives no se sanciona.**

```plantuml
@startuml MRLCO2_HealthState
title Estado de salud del proyecto en la puerta LCO — Inception It-2
skinparam shadowing false

[*] --> Healthy : linea base entregada en REV-01

state "Healthy" as Healthy {
  Healthy : los 8 criterios LCO en MET
  Healthy : sin Critico ni Mayor abierto
}

state "At-Risk" as AtRisk {
  AtRisk : un criterio de salida deja de cumplirse
  AtRisk : Mayores abiertos, con propietario y plazo
}

state "No-Go" as NoGo {
  NoGo : criterio de salida NO MET al cierre de la fase
  NoGo : la sancion del stakeholder se deniega
}

state "Stopped" as Stopped {
  Stopped : la sancion se deniega dos veces sin correccion
  Stopped : el proceso se suspende hasta decision del stakeholder
}

Healthy --> AtRisk : un artefacto entra en revision con defecto abierto
AtRisk --> NoGo : la fase cierra con un Mayor sin cerrar
NoGo --> AtRisk : los hallazgos se cierran con resolve_artifact_finding
AtRisk --> Healthy : los ocho criterios pasan a MET
NoGo --> NoGo : nueva convocatoria sin las correcciones
NoGo --> Stopped : el stakeholder deniega y no hay correccion en la fase
Stopped --> [*] : el stakeholder decide el destino del proyecto

note right of NoGo
  Estado actual: NO-GO (Inception It-2). La fase cierra con cuatro
  Mayores abiertos y LCO-2 y LCO-8 en NO MET. El stakeholder es la
  unica autoridad que sanciona y su respuesta fija el estado.
end note
note bottom of AtRisk
  El proyecto no esta en Healthy desde REV-01: los cuatro Mayores
  son tres correcciones de cita contra artefactos ya correctos
  mas la revision del custodio de trazas. Ningun criterio falla
  por alcance, calendario ni presupuesto.
end note
@enduml
```

#### Fundamento del veredicto

El hito no se sanciona por dos razones objetivas y una de forma.

**LCO-8 — la línea base tiene cuatro Mayores abiertos al cierre.** `Vision#F1`, `Software Architecture Document#F3`, `Test Evaluation Summary#F3` y `Risk List#F1`. El criterio exige una línea base sin Crítico ni Mayor abierto y no se cumple: es el criterio que el hito aplica a sí mismo, y declararlo MET con cuatro defectos abiertos sería exactamente la capitulación ante la presión del calendario que esta puerta existe para resistir.

**LCO-2 — la trazabilidad no se puede leer.** Ocho aristas de realización —UC-002 a UC-008 y UC-011— siguen marcadas SUSPECT en el árbol al cierre de la fase. Mientras el propio árbol marque la cadena como no revisada, la frontera del alcance no está verificada: la cubre un grafo que no afirma ni niega la cobertura. Las aristas de riesgo hacia UC-001 y hacia los objetivos de negocio sí quedaron verificadas y limpias, y esa parte del criterio se sostiene.

**LCO-3 — los riesgos están puntuados pero su tratamiento quedó desalineado en un riesgo.** Cuatro de los cinco se tratan correctamente. R004 no: el registro programa la captura de la línea base de BG-001 en la planificación de Transición con el Project Manager como ejecutor, y el stakeholder decidió en esta revisión que la medición se hace fuera del proyecto, una vez entregado, como verificación retrospectiva. Un criterio que sólo se cumple en parte no se declara MET.

**Lo que NO bloquea la puerta, y conviene decirlo.** Ninguno de los cuatro Mayores es un defecto de alcance, de calendario ni de presupuesto. Tres son correcciones de cita contra artefactos ya correctos —la columna de volatilidad del Use-Case Model, la cifra de cuatro casos de uso en volatilidad alta— y el cuarto es una revisión de aristas cuyo mapeo el propio hallazgo declara verificable. No hay replanteo de arquitectura, ni requisito retirado, ni objetivo de negocio abandonado. El eje rojo del scorecard es el más barato de cerrar de los cuatro.

#### Condiciones que el hito pone para la siguiente convocatoria

1. Las ocho aristas `Realizes` revisadas contra la Vista Lógica corregida y declaradas limpias en el registro de trazas, con la fecha de la revisión del custodio en la tabla.
2. `Vision#F1` cerrado: el supuesto de la línea base de BG-001 retirado y sustituido por la decisión del stakeholder en sus propias palabras.
3. `Risk List#F1` cerrado: el tratamiento de R004 reescrito sobre esa decisión, sin captura dentro del proyecto y sin el Project Manager como ejecutor.
4. `Test Evaluation Summary#F3` cerrado: los cuatro casos de uso en volatilidad alta nombrados, y los insumos de prueba de Elaboration ajustados a ellos.
5. `Risk List#F1` de la lente técnica cerrado: Document Control del registro en la iteración vigente y el nodo del diagrama sin iteración en el título.
6. Los ocho criterios de salida evaluados de nuevo, con LCO-2, LCO-3 y LCO-8 en MET.

Ninguna de estas condiciones recorta ni aplaza alcance declarado, y ninguna exige una decisión que el stakeholder no haya tomado ya: las cinco son trabajo de los roles propietarios.

#### Estado de la fase

Inception no cierra. La sanción denegada es la contingencia declarada de R005 —«si un hito se retrasa, el remedio declarado es otra iteración»— y no requiere decisión nueva alguna. La tercera convocatoria de la puerta LCO juzga los artefactos corregidos.

`Stakeholder confirmation: CONFIRMED` · `Stakeholder sanction: REFUSED` · Veredicto de esta lente: **NO-GO**.

### Review Coordinator lens
<!-- review: Inception I1 -->

#### Veredicto de la puerta LCO: el hito no se sanciona — la fase requiere otra iteración

La sanción del stakeholder está registrada como `REFUSED` y esta consolidación no la reinterpreta:
el hito Lifecycle Objectives no se cierra en el estado revisado, y el remedio es otra iteración de
Inception, que es exactamente el que `CON-032` declara para este caso. El alcance declarado no se
recorta ni se aplaza para que la puerta pase (`CON-023`).

```plantuml
@startuml PortalLCO_VerdictPath
title Veredicto de la puerta LCO - la ruta que se ejecuto y la que no
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#LightYellow|ReviewCoordinator|
start
:Leer el ledger de hallazgos de los artefactos de la fase;
:Leer las lentes que evaluaron y las que no;
note right
  Reviewer EXECUTED
  BusinessReviewer EXECUTED
  ManagementReviewer EXECUTED
  Ninguna lente inactiva en este hito.
end note
if (Hay algun Critico sin resolver?) then (si)
  if (La pregunta que lo elevo ya fue respondida\npor el stakeholder?) then (si)
    :No se reabre: la decision esta registrada\ny lo que queda es trabajo del equipo;
    :Ruta de contribucion;
  else (no)
    :Ruta de escalado al stakeholder\n(REQUIRES_USER_INPUT obligatorio);
    :El hito no se registra como completo;
    stop
  endif
else (no)
  :Ruta de contribucion;
endif

if (Algun Mayor abierto?) then (si)
  :Ruta de contribucion;
else (no)
  if (El alcance planificado esta completo?) then (no)
    :Ruta de contribucion;
  else (si)
    if (El stakeholder sanciona el avance?) then (no)
      :Ruta de contribucion;
    else (si)
      :Ruta de cierre - registro de hito completado;
      stop
    endif
  endif
endif

:Ruta de contribucion - ESTADO ACTUAL;
:Registrar la iteracion como requerida\nsin decidir por el stakeholder;
:Preguntar que falta o que corregir para la siguiente pasada;
note right
  Lo que se registra aqui: la fase necesita
  otra iteracion de Inception. No se recorta
  alcance ni se aplaza trabajo para que quepa.
end note
stop
@enduml
```

#### Hechos sobre los que se apoya el veredicto

| Hecho | Valor | Fuente |
|---|---|---|
| Artefactos de la iteración leídos en el ledger | 10 | `read_artifact_findings` sobre los diez artefactos |
| Artefactos sin leer | ninguno | igual |
| Críticos abiertos | 1 — `Supplementary Specification#F1` | igual |
| Mayores abiertos | 5 | igual |
| Menores abiertos | 4 | igual |
| Hallazgos cerrados en esta revisión | 0 — ninguna lente ha verificado corrección alguna | igual |
| Lentes que evaluaron | 3 de 3 — técnica, negocio, gestión | participación registrada en el Work Order |
| Lentes inactivas | ninguna | igual |
| Confirmación del alcance por el stakeholder | `Stakeholder confirmation: CONFIRMED` | respuesta registrada en esta revisión |
| Sanción para avanzar | `Stakeholder sanction: REFUSED` | respuesta registrada en esta revisión |
| Orden de corrección de la siguiente pasada | el de este documento, priorizado | respuesta registrada en esta revisión |
| Artefacto CORE ausente | Change Request | `Iteration Plan#F1` (técnica) |
| Alcance planificado de la fase | incompleto — la puerta que lo cierra no está sancionada | igual |

#### Por qué el Crítico no se reabre como pregunta al stakeholder

`Supplementary Specification#F1` sigue abierto y es Crítico, pero la pregunta que lo elevó ya fue
respondida dos veces —una al declinar la auditoría del destacado, y otra al confirmar que la
corrección se ejecuta empezando por ahí—. La premisa del escalado, que el equipo no puede
desbloquear el defecto por sí mismo, no se cumple: lo que resta es una corrección ordenada del
System Analyst, más la retirada del rastro heredado en el Software Architect y en el Test Manager.
Volver a preguntarlo reabriría una decisión tomada y haría retroceder la revisión. Lo que sí se hace
es no registrar la fase como completa mientras el hallazgo siga abierto, y eso es precisamente lo
que este veredicto registra.

#### Disposición por artefacto

| Artefacto | Disposición | Fundamento |
|---|---|---|
| Vision | Aprobado | Cero hallazgos en las tres lentes |
| Risk List | Aprobado | Cero hallazgos; puntuación, aceptación y transferencia conformes |
| Development Case | Aprobado por defecto | Un Menor que su dueño corrige en su siguiente turno; no bloquea la puerta |
| Use-Case Model | Rechazado — requiere reelaboración | Mayor: es el insumo del reparto arquitectónico y hoy se contradice |
| Software Architecture Document | Rechazado — requiere reelaboración | Mayor en la partición; el Menor de trazabilidad lo acompaña |
| Iteration Plan | Rechazado — requiere reelaboración | Dos Mayores con propietarios distintos: el ledger CR ausente y la asignación de AC-004 |
| Test Evaluation Summary | Rechazado — requiere reelaboración | Mayor: cifra de esfuerzo sin fuente; el Menor de recuento lo acompaña |
| Supplementary Specification | Rechazado | Crítico: la corrección ordenada por el stakeholder sigue sin ejecutar |
| Change Request | No producido | Artefacto CORE ausente; su ausencia es `Iteration Plan#F1` (técnica) |
| Iteration Assessment | No evaluado | Se escribe tras esta revisión, por diseño del proceso |

Cuatro de los nueve artefactos revisados no se sancionan, y cada uno por un defecto propio. El
umbral del hito no lo fija el número de hallazgos: lo fija que ninguno de esos cuatro puede
consumirse aguas abajo en su estado actual.

#### Lo que esta revisión deja establecido como base de la siguiente iteración

El esbozo de Inception es factible y el alcance es el correcto; lo que falta es que la línea base
sea consumible. Queda verificado y no se rehace: los 13 requisitos declarados se modelan en 12
casos de uso sin una sola derivación promovida en silencio y sin mecanismos transversales
convertidos en casos de uso; ningún requisito ni caso de uso queda hoja en el árbol de trazas; la
Lista de Riesgos puntúa sus cinco riesgos en la escala declarada, ancla la aceptación en la
concesión previa de la patrocinadora y nombra la etapa que evita el riesgo técnico principal
(`R003`); el Development Case sostiene sus dos veredictos de clasificación y los seis disparadores
opcionales contra los hechos del proyecto; y la cadena de integración declarada está en pie, con la
build de la rama por defecto en verde, ningún pull request abierto y ningún defecto en el tracker.

#### Estado de la revisión en el proceso

Registro de esta convocatoria: hito no sancionado, fase no completa, iteración de Inception
requerida. La segunda convocatoria (REV-02 → REV-01) reconcilia los diez hallazgos uno a uno con su
lente emisora antes de volver a someter la puerta al stakeholder, y ejecuta las correcciones en el
orden confirmado por el stakeholder.

#### Confirmación del stakeholder en esta convocatoria

Preguntado por lo que quisiera añadir a la siguiente pasada, el stakeholder respondió:

> Sin observaciones: ejecutar el orden de corrección del Review Record tal como está priorizado,
> empezando por retirar la auditoría del destacado que yo decliné.

**Stakeholder finding:** el orden de corrección de la sección Resolutions and Actions se ejecuta tal
como está priorizado, y la primera acción es retirar del artefacto la auditoría del destacado, que
el propio stakeholder declinó. La prioridad 1 de la cadena de corrección queda así confirmada por
quien la ordenó, no solo asignada por esta coordinación.

La respuesta no introduce ninguna condición, límite ni prohibición adicional, y no contradice
ningún artefacto: la retirada de la auditoría del destacado ya figuraba, como primera prioridad,
en `Supplementary Specification#F1` y en el arrastre hacia el Software Architect y el Test Manager.
No hay por tanto corrección que aplicar distinta de la ya ordenada, ni marcador que retirar en
ningún artefacto.
