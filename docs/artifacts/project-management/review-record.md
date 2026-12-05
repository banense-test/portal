## Document Control
### Reviewer lens
<!-- review: Elaboration I3 -->

- **Phase:** Elaboración
- **Status:** Revisión de hito LCA de Elaboración iteración 3 — seis defectos abiertos de la lente técnica (cuatro Major, dos Minor, ninguno Critical) y cuatro claves de la pasada anterior cerradas
- **Milestone Target:** LCA — no alcanzado; esta lente no sanciona el hito y no declara cerrado ningún hito ni iteración

### Business Reviewer lens
<!-- review: Elaboration I3 -->

- **Phase:** Elaboration
- **Status:** Revisión de hito LCA — lente de negocio ejecutada. Un hallazgo previo de esta lente cerrado en esta pasada; cero hallazgos nuevos. La disciplina de Business Modeling sigue inactiva y su inactividad queda verificada por destino, no por la tabla del Development Case
- **Milestone Target:** LCA — no alcanzado; esta lente no declara cerrado ningún hito

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

| Campo | Valor |
|---|---|
| Revisión | Revisión de hito LCA — Elaboración, iteración 3, ciclo 1 |
| Fecha de la revisión | 2026-12-05 |
| Lente | Management Reviewer (Project Management) |
| Artefactos revisados | Development Case · Vision · Use-Case Model · Supplementary Specification · Risk List · Iteration Plan · Software Architecture Document · Design Model · Test Case · Test Evaluation Summary · Change Request · Iteration Assessment |
| Defectos de esta lente | 2 registrados en esta pasada (1 Major, 1 Minor); 2 claves previas cerradas |
| Veredicto de esta lente | **No-Go** |
| Hito | LCA — **no alcanzado**; este bloque no declara cerrado ningún hito ni ninguna fase |

### Review Coordinator lens
<!-- review: Elaboration I3 -->

**Phase:** Elaboration — iteración 3, ciclo 1
**Status:** Revisión de hito LCA consolidada — hito no alcanzado, fase no sancionada
**Milestone Target:** LCA — no alcanzado; el remedio es otra iteración de Elaboración, nunca un alcance recortado
**Lentes ejecutadas:** técnica, negocio, gestión y código — cuatro de cuatro; ninguna inactiva
**Ledger de este hito:** 12 claves abiertas — 0 Critical, 7 Major, 5 Minor — y 11 cerradas con verificación
**Orden vigente del stakeholder:** corregir y cerrar los Major; no se avanza a Construction con ningún hallazgo abierto

### Code Reviewer lens
<!-- review: Elaboration I3 -->

- **Phase:** Elaboración
- **Status:** Revisión de código de PR #1 en Elaboration iteración 3 — cuatro claves de esta lente cerradas por corrección verificada, dos Major abiertos (uno de ellos nuevo) y un Minor. PR #1 con `REQUEST_CHANGES`
- **Milestone Target:** LCA — no alcanzado; esta revisión no declara cerrado ningún hito ni ninguna iteración
- **Ledger de esta lente tras esta pasada:** nueve claves emitidas en la fase; siete cerradas, dos abiertas —`Implementation Model#F10` (persistente) e `Implementation Model#F14` (nueva)
- **Evidencia de ejecución:** build del proyecto verde sobre la cabeza de `feature/E1-R005` —run 47499987040, commit `a872fbc`, pipeline `.github/workflows/ci.yml`—; árbol del repositorio a esa rama, 122 entradas

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Revisión de hito LCA — lente técnica.** Doce artefactos evaluados de doce en el inventario, los doce leídos, ninguno evaluado por su descripción. La revisión de los artefactos técnicos producidos en la fase, más el estado del SCM como evidencia: un pull request abierto, catorce issues abiertas y el estado de CI de las dos ramas.

| Dimensión | Lo que esta revisión hace |
|---|---|
| Punto del ciclo de vida | Cierre de fase y puerta de LCA: la pregunta no es si los artefactos están completos, sino si la arquitectura se ejecuta y sostiene los casos de uso que la fase tenía que demostrar |
| Artefactos del inventario | Development Case · Vision · Use-Case Model · Supplementary Specification · Risk List · Iteration Plan · Software Architecture Document · Design Model · Test Case · Test Evaluation Summary · Change Request · Implementation Model (en el SCM) |
| Artefactos fuera del inventario | El Data Model, el Glossary, el Architectural Proof-of-Concept, el Deployment Model, la User-Interface Prototype y el Test Plan no se producen: ningún disparador §5.2 se cumple. La ausencia se comprueba contra el Development Case y no se emite hallazgo por ella |
| Lectura que esta lente no hace | No revisa el contenido de decisión de los ocho ADR ni la sustitución de un mecanismo por su dueño: eso es la lente de arquitectura. Revisa que el contrato que se compila sea el que el SAD y el Design Model declaran |

#### Los ocho criterios de esta lente, y qué defecto detecta cada uno

Un defecto se declara contra el criterio cuyo test incumple, y de ahí sale su severidad. Los ocho se aplicaron a los doce artefactos; los que ninguna fila de la matriz de cumplimiento cubre no están en silencio, están en el bloque de cada artefacto sin defecto.

| # | Criterio | Test que aplica | Nivel del defecto |
|---|---|---|---|
| C1 | Traza sin arista en sospecha al cierre | Toda arista que declara una fila de la tabla de traza se consulta en el grafo y ninguna lleva marca de sospecha | Major — `trace-gap` |
| C2 | El contrato del SAD bajado al Design Model | Toda decisión de arquitectura que cambia la forma de un contrato tiene su forma en la firma del Design Model, y ninguna firma nombra un tipo que la decisión saca de esa capa | Major — `consumed-defect` |
| C3 | Paquete hoja sin tipo de dominio | Ninguna interfaz de `Portal.Contracts` nombra un tipo de un módulo de dominio; el grafo de paquetes implementa la vista de implementación del SAD | Major — `consumed-defect` |
| C4 | Tabla derivada coincide con su registro | Toda tabla que enumere o cuente elementos de un registro ajeno coincide con ese registro, contada en el momento de persistir, y no hay dos versiones consecutivas de la misma tabla | Minor si nadie construye sobre ella, Major si algún rol la consume |
| C5 | Criterio de salida verificable contra el hecho | El criterio nombra la propiedad y su alcance real, de modo que un verificador que lo siga al pie de la letra no puede declararlo cumplido con el defecto vivo | Minor en el criterio, Major cuando el criterio cierra un universo que tiene más elementos |
| C6 | Incremento integrado con CI que signifique algo | El árbol que se construye y se prueba contiene el trabajo de la iteración, y el verde de esa rama ejecuta prueba | Major — `exit-criterion-unmet` |
| C7 | Ausencia declarada y no rellenada | Lo que no se ha podido medir consta como ausencia con su causa, y ninguna cifra se presenta en una unidad que este sistema no mida | Minor, o Major si la fabricación sostiene una decisión |
| C8 | El documento describe la iteración en curso | Los campos de control de versión apuntan a la iteración y al hito que se revisa | Minor — `contained-defect` |

#### Entrada de la revisión: lo que se comprobó antes de empezar

| Condición de entrada | Estado |
|---|---|
| Los doce artefactos del inventario existen y se pueden leer | Cumple — doce de doce |
| El Software Architecture Document existe, que es la base sin la que la puerta de LCA no se puede evaluar | Cumple |
| Los hallazgos de esta lente de la iteración anterior están disponibles con su resolución | Cumple — siete claves abiertas al abrir la pasada, siete dispuestas al cerrarla |
| El estado del SCM es observable: pull requests, revisiones y CI | Cumple — un PR abierto en CHANGES_REQUESTED, catorce issues, dos ramas consultadas |
| El Change Request tiene su tabla «Decisions and Status» para contar las CR abiertas | Cumple — catorce issues con etiqueta de CR o de línea base |
| El Test Evaluation Summary de la iteración existe con su veredicto | Cumple — declara la ejecución bloqueada con su causa medida |
| El Iteration Assessment describe la iteración que se revisa | **No aplica y no es un defecto.** El Project Manager lo escribe en el tramo de evaluación que corre después de esta revisión, de modo que en el momento de revisar no puede describir la iteración revisada |

#### Fuera del alcance de esta lente, con su dueño

| Materia | Dueño | Por qué no la revisa esta lente |
|---|---|---|
| El contenido de decisión de los ocho ADR y la elección de un mecanismo | Software Architect · lente de gestión | Esta lente verifica que el contrato que se compila sea el que se declara; la decisión de qué contrato se declara es de su autor |
| Las cinco CR `priority:high` sin ejecutar y el desvío de gasto | Management Reviewer | Son materia de gestión; esta lente las cita como hecho porque sostienen la sanción, no como defecto propio |
| Los defectos de código de la rama de entrega | Code Reviewer | Su revisión de PR #1 los lleva con su propia clave; aquí constan sólo los dos que impiden que el incremento se demuestre |
| El modelo de casos de uso como negocio | Business Reviewer | La disciplina de negocio está inactiva y ninguna familia `BUC-NNN` existe en el baseline |

### Business Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Revisión de hito LCA — Elaboración iteración 3, lente de negocio.** Cinco artefactos evaluados, cinco criterios por artefacto, un hallazgo previo de esta lente cerrado y ninguno nuevo.

#### Escenario de modelado de negocio y qué exige

| Término | Estado declarado | Consecuencia para esta revisión |
|---|---|---|
| `business-process-led` | `false` | Business Modeling INACTIVA por DC §4. No se exige BUC, business actor, business worker, business entity ni realization de BUC |
| `real-time-system` | `false` | El Capsule Designer no trabaja; ninguna familia de negocio se espera por esta vía |
| Escenario de modelado | Ni Organization Chart, ni Domain Modeling, ni New Business, ni Revamp: no hay proceso que rediseñar | Las expectativas de la lente se desplazan del modelo de negocio a su destino: el puente que la disciplina de requisitos ejerce sobre el modelo de sistema |

**La clasificación no se acepta por tabla: se verifica por destino.** La regla que esta lente aplica es que una disciplina inactiva sólo está justificada si ninguna familia que produciría tiene un consumidor esperándola. Se comprobó consumidor por consumidor, no aceptando la fila del Development Case.

#### Alcance de la revisión

| Artefacto | Por qué entra en el alcance de esta lente | Secciones leídas |
|---|---|---|
| Development Case | Registra la clasificación §4 y la reevaluación de los seis disparadores OPTIONAL | Clasificación, disparadores |
| Vision | Declara los tres objetivos de negocio, las cinco reglas de negocio y las exclusiones | Alcance, objetivos, reglas, exclusiones |
| Use-Case Model | Es el destino que esta lente tiene como consumidor primario: puente de derivación y adjunción de reglas | Use-Case Survey completo, tabla de traza |
| Supplementary Specification | Es donde viven las reglas de negocio del proyecto con identificador propio | Functionality, Auditoría, Validación, Ausencias declaradas, Reliability, Performance, Design Constraints, Applicable Standards |
| Design Model | Sólo una propiedad es de esta lente: que ninguna clase de negocio haya entrado por la puerta de atrás | Vista de clases y estereotipos |

#### Criterios aplicados

| # | Criterio | Test que aplica esta lente |
|---|---|---|
| C1 | Clasificación de disciplina sostenida por los hechos | Que ninguna familia de negocio producida tenga destino esperándola y que ninguna capa de negocio exista pese a estar inactiva la disciplina |
| C2 | Puente de derivación sin hueco | Que todo requisito declarado alcance un elemento que lo realiza, que ninguno quede huérfano, que ningún caso de uso carezca de origen declarado y que los derivados estén confirmados |
| C3 | Regla con identificador, origen, adjunción y condición verificable | Las cuatro propiedades, regla por regla. Una regla sin origen o sin adjunción no es auditable |
| C4 | Mecanismo transversal fuera del modelo de casos de uso | Que autenticación, niveles de permiso, aviso de sin conexión y auditoría vivan como restricción con `<<include>>` y no como casos de uso propios |
| C5 | Ninguna capacidad de negocio no declarada | Que ninguna fila del modelo atribuya al sistema o a un rol una capacidad que el alcance declarado niegue |

```plantuml
@startuml
title Lente de negocio en el hito LCA - Elaboracion iteracion 3: familias de negocio, destino y cobertura por destino
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Inactiva segun DC seccion 4 - ninguna familia de negocio producida" {
  class "BUC-NNN - business use case\nproducidos: 0" as BUC {
    destino : Use-Case Model
    veredicto : nada que exigir
  }
  class "Business worker y business actor\nproducidos: 0" as WK {
    destino : Design Model
    veredicto : nada que exigir
  }
  class "Business entity\nproducidos: 0" as BE {
    destino : no hay Data Model, disparador no cumplido
    veredicto : nada que exigir
  }
  class "Business rule BR-NNN\nproducidos: 0" as BR {
    destino : Supplementary Specification
    veredicto : cubierto por SS-F y SS-R
  }
}

package "Destino verificado contra su contenido persistido, no contra la tabla del DC" {
  class "Use-Case Model" as UCM {
    contiene : UC-001 a UC-010, ninguno de negocio
    puente : 12 FR refinados, 0 huerfanos
    estado : PASS
  }
  class "Supplementary Specification" as SS {
    contiene : SS-F-01 a SS-F-15, SS-R-01 a SS-R-12
    estructura : id, origen, adjuncion, condicion
    estado : PASS
  }
  class "Design Model" as DM {
    contiene : ACL y CLS, ninguno de negocio
    estado : PASS
  }
  class "Vision" as VIS {
    contiene : BG-001 a BG-003, 5 reglas de negocio
    alcance : sin proceso de negocio modelado
    estado : PASS
  }
}

BUC --> UCM : 0 requeridos, ninguno ausente
WK --> DM : 0 requeridos, ninguno ausente
BE --> DM : 0 requeridos, ninguno ausente
BR --> SS : 0 requeridos, sustituidos por SS

class "UNICO DEFECTO DE ESTA LENTE EN LA FASE\nUse-Case Model#F1 - Minor - contained-defect" as F1 {
  defecto : dos filas de volatilidad acreditaban
  una_ampliacion_del_catalogo_que_SS_F_09_niega : si
  estado : CERRADA en esta pasada
  verificado : releyendo la columna, no la prosa
}

F1 --> UCM : columna Volatilidad
F1 --> SS : la regla que la fila contradecia

note bottom of UCM
  La cobertura por destino es lo que sostiene la inactividad:
  si alguna familia de negocio hubiera tenido consumidor
  esperandola, su ausencia seria el defecto. Ninguno la espera.
end note

note right of F1
  UC-002 y UC-005 citan ya CON-019 y SS-F-09 y declaran
  cerrado el catalogo. La capacidad de ampliarlo desaparecio
  de las dos celdas.
end note

note bottom of BR
  El proyecto no usa la familia BR-NNN: las reglas viven en
  la Supplementary Specification con identificador propio y
  su origen declarado. No hay familia huerfana.
end note
@enduml
```

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Criterios de esta revisión

Esta lente evalúa dos cosas y las separa: la **viabilidad y aceptabilidad del plan** (revisión de planificación) y el **cumplimiento de los criterios de salida de LCA** (revisión de hito). No evalúa la corrección técnica de un diagrama ni la calidad del código: eso lo hacen las lentes técnica y de código, y esta lente cita sus claves cuando su estado decide una puerta.

| Criterio de gestión | Qué exige |
|---|---|
| G-1 Los seis criterios de LCA evaluados uno a uno | Cada criterio con veredicto, evidencia y dueño; ninguno huérfano ni afirmado |
| G-2 El plan es viable y está aceptado | Un solo roadmap y un solo plan fino; cada ítem con dueño y criterio de salida; aceptación del stakeholder obtenida preguntando |
| G-3 El criterio de salida mide el hecho que la fase necesita | Un criterio que se puede declarar cumplido sin que el hecho ocurra es un criterio que no verifica |
| G-4 La magnitud de un riesgo es la banda de su exposición | P × I según la escala de la línea base, con tratamiento descrito sobre el hecho y no sobre la intención |
| G-5 Toda cifra sale de un registro medido, con los dos relojes aparte | Ninguna suma de dos registros de la misma fase; ninguna unidad que este sistema no mide; ninguna fecha proyectada |
| G-6 El ledger del plan coincide con sus registros | Ninguna clave del Review Record ni CR de la tabla «Decisions and Status» sin fila que la cierre |
| G-7 El stakeholder es preguntado con los defectos dentro de la pregunta | La sanción se pide una vez, con el veredicto y el recuento de defectos abiertos en el enunciado |

Una aceptación se obtiene preguntando, no leyendo un documento: la conformidad del stakeholder con el plan y su sanción del avance son el registro por sí mismas y no se exige a ningún rol que las fabrique.

### Review Coordinator lens
<!-- review: Elaboration I3 -->

Revisión de hito LCA de Elaboración iteración 3. Evento de revisión de hito (d), con la revisión de aceptación de iteración (f) dentro de él, y la revisión de código del incremento como evento propio sobre PR #1. Los cuatro artefactos que produce el hito son los que se evalúan: los seis criterios de salida de LCA de la lista única del Iteration Plan, y el ledger de defectos de las cuatro lentes.

```plantuml
@startuml
title Eventos de revision de la iteracion y lo que cada uno produjo
skinparam shadowing false
skinparam activityBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

start
:Iteration Plan Review;
note right
  Producto: Stakeholder confirmation CONFIRMED
  Alcance y reparto de agentes aceptados
end note
:PRA Review - cuadro de salud de cuatro ejes;
:Code Review sobre PR #1;
note right
  Conciliacion de 8 claves de la lente de codigo
  4 cerradas, 2 abiertas, 1 Minor abierta
end note
:LCA Milestone Review - lentes convocadas;
fork
  :Lente tecnica
  4 Major y 2 Minor;
fork again
  :Lente de negocio
  0 claves nuevas;
fork again
  :Lente de gestion
  1 Major y 1 Minor
  mas los seis criterios de LCA;
end fork
:Consolidacion del ledger
12 claves abiertas, 11 cerradas;
:Solicitud de sancion al stakeholder;
note right
  Producto: Stakeholder sanction REFUSED
end note
:Veredicto del hito
no se alcanza;
stop
@enduml
```

#### Participación de las lentes

| Lente | Participación en esta revisión | Claves abiertas al cierre |
|---|---|---|
| Técnica (Reviewer) | Ejecutada — 4 Major y 2 Minor | `Use-Case Model#F3`, `Design Model#F4`, `Iteration Plan#F4`, `Implementation Model#F1`, `Software Architecture Document#F7`, `Change Request#F1` |
| Negocio (Business Reviewer) | Ejecutada — 0 claves nuevas, 1 cerrada | Ninguna |
| Gestión (Management Reviewer) | Ejecutada — 1 Major y 1 Minor, más los seis criterios de LCA | `Iteration Plan#F6`, `Risk List#F5` |
| Código (Code Reviewer) | Ejecutada sobre PR #1 — 2 Major y 1 Minor abiertas, 4 cerradas | `Implementation Model#F10`, `#F14`, `#F15` |

Ninguna lente consta como inactiva: las cuatro ejecutaron y cada disposición del ledger se apoya en una lente que evaluó.

#### Criterios de entrada aplicados y su resultado

| Criterio de entrada | Comprobación | Resultado |
|---|---|---|
| Los artefactos a revisar están en su estado persistido y no en borrador de trabajo | 14 de 14 leídos en su versión persistida | Cumple |
| Las cuatro lentes convocadas ejecutaron | Tres lentes de revisión más la de código sobre el incremento | Cumple |
| El ledger del hito anterior está conciliado clave por clave | 11 claves cerradas con verificación sobre el texto persistido o el árbol; 5 re-registradas bajo su propia clave | Cumple |
| La aceptación del plan y la sanción del avance se han preguntado al stakeholder | Las dos preguntas constan con su respuesta | Cumple |
| El incremento está integrado y su CI distingue «las pruebas pasan» de «no hay pruebas» | PR #1 en `CHANGES_REQUESTED`; el flujo de `iteration/E1` conserva el paso que termina en éxito sin ejecutar prueba | **No cumple** |

El criterio de entrada que falla no cancela la revisión: se registra como el hecho que decide el veredicto, que es `Implementation Model#F1`.

#### Criterios de evaluación aplicados a cada artefacto

| Criterio | Qué se comprueba | Se aplicó a |
|---|---|---|
| `trace-gap` | Ninguna arista de traza en sospecha al cierre; tabla y grafo coinciden | Use-Case Model, Design Model, Test Case |
| `consumed-defect` | Ningún contenido que otro rol consuma para construir contradice su fuente | Design Model, Iteration Plan, Software Architecture Document, Change Request, Vision |
| `exit-criterion-unmet` | Un criterio de salida se verifica contra el hecho y no contra la declaración de quien lo escribió | Implementation Model, Iteration Plan |
| `untested-delivery` | Lo entregado se ejerce por la costura que existe en producción | Implementation Model |
| `design-divergence` | El árbol y el diseño que lo gobierna dicen lo mismo | Implementation Model |
| `contained-defect` | El defecto no sale del artefacto y ningún rol construye sobre él | Los doce artefactos restantes |
| Los seis criterios de LCA | Uno a uno, con dueño, ítem y evidencia, sin afirmarlos leyendo el documento de su propio autor | El baseline completo |

#### Artefactos fuera del alcance de esta revisión, y por qué

El **Iteration Assessment** no se evalúa como defecto de esta iteración: el Project Manager lo escribe en el punto de evaluación que corre después de esta revisión, de modo que en el momento de revisar no puede describir la iteración que se revisa. Se usa el objetivo declarado del plan y la evidencia de cada uno, que es lo que la revisión de aceptación de iteración exige.

El **Implementation Model** no se lee con `read_artifact_findings`: es código en el SCM y no un artefacto persistido. Sus claves se toman de las lentes que las emitieron —código y técnica— y constan con su dueño y su condición de cierre en el bloque de cada una.

### Code Reviewer lens
<!-- review: Elaboration I3 -->

**Qué se revisa.** PR #1, «Prototipo arquitectónico E1 — mecanismo de la rama feature/E1-R005», de `feature/E1-R005` a `iteration/E1`. 71 ficheros, 6 552 adiciones y 50 supresiones: los siete módulos de `src/`, sus migraciones SQL, las ocho páginas de `src/Portal.Web` con su hoja de estilo, el arnés de prueba completo en `tests/Portal.Tests` y la guía de contribución. El prototipo de Elaboration es código de producción evolutivo y se revisa como cualquier entrega de la fase.

**Contra qué se revisa.** `docs/CONTRIBUTING.md` a la cabeza de la rama (secciones 4.1, 4.4 a 4.10 y la lista de comprobaciones de la sección 5), la vista de implementación del Software Architecture Document, las once fronteras `INT-NNN` y las clases `CLS-NNN` del Design Model, las siete Change Request aprobadas por la CCB que esta iteración ejecuta, y los criterios de salida E7 y E13 del Iteration Plan.

```plantuml
@startuml
title PR #1 - matriz de cumplimiento de la revisión de código, Elaboration It-3
skinparam objectBackgroundColor #F7F9FB
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

package "Programación y build" {
  class "CI verde en la cabeza de la rama" as CI {
    run 47499987040
    --
    PASS
  }
  class "Grafo de módulos = vista de implementación" as GRAFO {
    Portal.Contracts hoja
    composición solo en Program.cs
    --
    PASS
  }
  class "Todo fichero dentro del árbol de build" as ARBOL {
    122 entradas
    src/ y tests/ cubiertos
    --
    PASS
  }
  class "Guía de contribución contra el código" as GUIA {
    4.4 sitio único del cálculo
    4.9 siete atributos
    4.10 prueba del adaptador
    --
    PASS
  }
}

package "Cobertura dual" {
  class "Caja negra: contrato de UC-001, UC-003, UC-009" as CN {
    Uc001 Uc003 Uc009 DirectorioLdap
    --
    PASS
  }
  class "Caja blanca: ramas por separado" as CB {
    rama de inserción / reintento / validación
    rollback del rastro
    --
    PASS
  }
  class "Costura real de la capa visual" as COSTURA {
    fetch de Fichajes.cshtml
    manejador de la página
    --
    FAIL F14
  }
}

package "Conformidad con diseño y SAD" {
  class "Audiencia del token validada" as AUD {
    ValidateAudience true
    ValidAudience ClientId
    --
    PASS F12 cerrado
  }
  class "Nivel de permiso desde token, no de cabecera" as NIVEL {
    Ordinal exacto
    prueba con cabecera delatora
    --
    PASS
  }
  class "Contrato DiaPresentable sin tipo de dominio" as CONTRATO {
    regla 1 del SAD cumplible
    --
    PASS F11 cerrado
  }
  class "Frontera de iteración del plan" as FRONTERA {
    E13 prohíbe UC-010
    el árbol lo entrega
    --
    FAIL F10
  }
}

package "Capa visual" {
  class "Diseño obligatorio implementado" as DISENO {
    Layout, wwroot, tokens
    foco y objetivo de 40 px
    --
    PASS F2 histórico
  }
  class "Toda clase usada resuelta por la hoja" as CLASES {
    boton-primario sin selector
    --
    FAIL F15
  }
}

CI -right- GRAFO
AUD -right- NIVEL
CN -right- CB
DISENO -right- CLASES

note bottom of FRONTERA
  Un criterio de salida que el plan
  sabe incumplido no se verifica:
  el Tester dimensiona contra el plan.
end note

note bottom of COSTURA
  El 400 de antifalsificación entra
  en el bucle de reintento de CON-022
  y el empleado lee un corte de red
  que no ocurrió.
end note
@enduml
```

**Las once comprobaciones de la matriz, y su resultado.** Siete pasan. Las cuatro que fallan son dos Major —la frontera de iteración del plan y la costura entre la página y su manejador—, un Minor de hoja de estilo, y una cuarta celda que es la misma que la primera vista desde el árbol: `F10` se contabiliza una sola vez.

**Qué no se revisa aquí, y por qué.** La validación contra el Keycloak y el AD reales la hacen Infraestructura con RRHH (CON-015) y no es trabajo del equipo; la ejecución de la prueba de arquitectura es del ítem 10 del plan y no de esta lente; el contenido de los artefactos de requisitos y de arquitectura lo revisan sus propias lentes. Esta revisión juzga el código, su prueba y su conformidad con el diseño declarado.

## Findings
### Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Seis defectos abiertos de esta lente: cuatro Major y dos Minor, ninguno Critical.** Cuatro claves de la revisión anterior se cierran con la corrección verificada contra el texto persistido, tres persisten re-registradas bajo su propia clave y tres son nuevas.

| Producido por esta lente | Clave | Severidad |
|---|---|---|
| Persistente | `Use-Case Model#F3` | Major |
| Persistente | `Implementation Model#F1` | Major |
| Nueva | `Design Model#F4` | Major |
| Nueva | `Iteration Plan#F4` | Major |
| Persistente | `Software Architecture Document#F7` | Minor |
| Nueva | `Change Request#F1` | Minor |

**Lo que los bloques de abajo informan y no es de esta lente.** Los cuatro artefactos donde esta lente no encuentra defecto constan con esa declaración explícita, y el artefacto donde el defecto es de otra lente se informa como hecho, no como hallazgo propio: en el Implementation Model, `#F10`, `#F14` y `#F15` son claves de la lente de código y su cierre es suyo. Constan aquí porque dos de ellas impiden que el incremento se demuestre y la tercera afecta a la sanción, y porque el lector del hito necesita verlas juntas con `#F1`, que sí es de esta lente.

```plantuml
@startuml
title Revision de hito LCA - lente tecnica, Elaboracion iteracion 3: cumplimiento por artefacto y criterio

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "FAIL - Major, retiene la puerta" {
  class "Use-Case Model\n#F3 · diecisiete aristas Realizes\nen sospecha, cuatro familias" as UCM
  class "Design Model\n#F4 · INT-003 nombra Noticia\ndesde Portal.Contracts" as DM4
  class "Iteration Plan\n#F4 · la CR #15 y F14 y F15\nsin fila en Atiende" as IP4
  class "Implementation Model\n#F1 · el incremento sin fusion\nni prueba ejecutada" as IM1
}

package "FAIL - Minor, no retiene" {
  class "Software Architecture Document\n#F7 · dos tablas de riesgo\nvigentes, de diez y de once" as SAD7
  class "Change Request\n#F1 · dos bloques de cierre\ncon siete y con ocho CR" as CR1
}

package "HECHOS DE LA LENTE DE CODIGO - no son claves de esta" {
  class "Implementation Model #F14\nuntested-delivery · el POST muere\nen la antifalsificacion" as IM14
  class "Implementation Model #F10\ndesign-divergence · UC-010\ncontra el criterio E13" as IM10
  class "Implementation Model #F15\ncontained-defect · boton-primario\nsin selector" as IM15
}

package "PASS - sin defecto de esta lente" {
  class "Supplementary Specification\nnueve categorias FURPS+" as SS
  class "Risk List\ntrece fichas, banda como producto" as RL
  class "Test Case\nlos cinco AC con arista Tests" as TC
  class "Test Evaluation Summary\nbloqueo declarado, no rellenado" as TES
  class "Development Case\nseis disparadores reevaluados" as DC
  class "Vision\n#F1 cerrado en esta pasada" as VIS
}

note right of IM14
  Es la costura que ninguna prueba
  ejercia: el enviador sustituido se
  probaba, el manejador real no.
end note

note bottom of UCM
  Cuarta aparicion de la clase: un
  contrato o una clase cambia de forma
  y su dueno no lo contrasta en el
  mismo turno.
end note

note bottom of DM4
  Es el mismo defecto que ADR-008 cerro
  para el dia de fichaje, sobrevivido en
  la frontera de noticias y sin dueno en
  el ledger.
end note

note bottom of IP4
  Tercera aparicion de R011: el recuento
  escrito a mano envejece en el momento
  de persistir.
end note
@enduml
```

#### Use-Case Model

**Major — `trace-gap`.** Diecisiete aristas `Realizes` marcadas «SUSPECT → System Analyst», en cuatro familias: las cuatro de `COMP-004` a UC-001, UC-004, UC-008 y UC-009; las cinco de `COMP-006` a UC-005, UC-006, UC-007, UC-009 y UC-010; la de `INT-001` a UC-001; las tres de `INT-002` a UC-001, UC-004 y UC-009; y —nuevas en esta pasada— las cuatro de `ACL-007` a UC-001, UC-004, UC-008 y UC-009. La tabla de trazabilidad del documento declara exclusivamente filas `UC-NNN | FR-NNN | Refines` y no contiene la confirmación que las aristas exigen. El plan fino ordenó el trabajo en su ítem 3 y no se ha ejecutado. Mientras el marcador siga en pie no consta que los diez casos de uso sigan siendo ciertos contra los contratos y las clases que hoy los realizan. **Remediación:** ejecutar el ítem 3 sobre la propiedad y no sobre una lista —una fila por arista hoy en sospecha contra el contrato vigente de su elemento—, incluir las cuatro de `ACL-007` que su alcance no nombraba, comprobar la retirada del marcador con `model_query_traces` sobre los seis elementos, y añadir la regla de cierre que corta la quinta repetición: quien cambie la forma de un contrato, un componente o una clase de análisis recorre en su mismo turno las aristas que apuntan a él.

#### Design Model

**Major — `consumed-defect` (`#F4`, nueva).** El contrato que el Implementer compila declara una arista de paquete que el SAD prohíbe. `INT-003`, en `Portal.Contracts`, declara `PublicadasAsync(...) : Task<IReadOnlyList<Noticia>>` y `DestacadaAsync(...) : Task<Noticia?>`, y `Noticia` es `CLS-026` de `Portal.News`. El propio documento lo declara en su tabla de tipos que cruzan la frontera —«**Sí: `Noticia`**»— y en su mapa de paquetes —«Nada, salvo el tipo `Noticia` que `INT-003` nombra»—. Con esa firma la hoja del grafo depende de un módulo de dominio, y `Portal.News` depende de `Portal.Contracts` para las otras tres interfaces: el ciclo que el documento declara imposible para el día de fichaje. `NoticiasPageModel` nombra además un tipo de dominio fuera de `Program.cs`, que es la violación que ADR-008 eliminó para la pantalla de fichaje. El criterio E7 del plan fino no puede cumplirse sobre este contrato, y la decisión —que el documento nombra y atribuye al Software Architect— no consta como clave del ledger ni como ítem del plan. **Remediación:** resolver la frontera de `INT-003` en el SAD y bajarla al Design Model en el mismo turno; la salida que menos reabre es la de ADR-008 —un tipo de presentación en `Portal.Contracts`—, y cualquiera de las otras dos es válida si queda escrita y con dueño. Añadir el trabajo como ítem antes de la solicitud de sanción.

**Cerrada — `consumed-defect` (`#F2`).** El contrato de `INT-002` es ya el de ADR-008. `DiaPresentable` se declara en `Portal.Contracts` con los cuatro datos del día, el estado rendido y los tres miembros del botón, sin nombrar ningún tipo de `Portal.Clockings`; las tres operaciones de lectura lo devuelven; `CLS-001` declara `Dias : IReadOnlyList<DiaPresentable>` y selecciona el botón con un campo; `DiaDeFichaje` queda como intermedio privado que no cruza ninguna firma.

**Cerrada — `consumed-defect` (`#F3`).** `CLS-028.ElementoAfectado` es `string` en el diagrama de `Portal.Audit`, coherente con `elemento_afectado : varchar(128) NOT NULL`, y la frase que difería la corrección ya no está. `CLS-029` conserva `Guid` frente a `uuid FK` con la razón escrita: apunta a una sola tabla con una sola forma de identidad.

#### Software Architecture Document

**Minor — `contained-defect` (`#F7`, persiste).** La sección «Traceability» contiene dos tablas de riesgos vigentes consecutivas y se contradice en tres líneas: «Los diez riesgos que esta fase NO retira» enumera diez filas; después la condición de cierre afirma que el registro tiene «trece fichas —R001 a R013—, once vigentes y dos retirados» y que «las dos tablas de arriba suman trece filas»; a continuación «Los once riesgos que esta fase NO retira» enumera once. La condición de cierre se escribió entre las dos versiones en lugar de sobre la equivocada. Es la quinta aparición de R013 en la fase. **Remediación:** conservar el bloque de once vigentes con R011, R012 y R013, retirar el de diez completo, y recomponer el recuento contra el Risk List persistido. El ítem 4 del plan fino ya le asigna este trabajo.

#### Iteration Plan

**Major — `consumed-defect` (`#F4`, nueva).** La tabla del ledger no nombra todo lo abierto y su propio criterio E1 lo prohíbe con esas palabras. Faltan tres: la CR #15 —`severity:major`, `priority:high`, aprobada por la CCB con el Implementer como dueño y **iteración: Elaboración iteración 3**—, que no aparece en ninguna fila ni en el recuento de siete; y las dos claves abiertas en esta misma pasada, `Implementation Model#F14` y `#F15`. El recuento «Dieciséis claves y siete Change Request» tampoco coincide con sus filas, que son trece claves distintas. La consecuencia es la que la iteración anterior pagó con #10 y #11: la sanción puede pedirse con E1 cumplido y una CR `priority:high` asignada a esta iteración sin ejecutar, y el escenario de UC-001 de la prueba de arquitectura recorre el camino del navegador que #15 corrige. Es la tercera aparición de R011. **Remediación:** añadir las tres filas —#15 con la condición de cierre de su CR, `#F14` en la misma fila porque es la misma corrección, `#F15` en el ítem 8— y reescribir el recuento como propiedad contada contra los dos registros en el momento de persistir.

**Cerrada — `contained-defect` (`#F3`).** E9 ya no enumera tres elementos: nombra la propiedad y fija el alcance en cada elemento que declara aristas en la tabla de traza del Design Model, con la frase que impide que la lista envejezca. El ítem 3 se amplió a las doce aristas de entonces.

#### Implementation Model

**Major — `exit-criterion-unmet` (`#F1`, persiste y es de esta lente).** PR #1 mantiene su revisión en CHANGES_REQUESTED y no ha recibido ninguna fusión. `iteration/E1` registra ya una ejecución de CI en verde (run 47500937858, commit b483e03), pero ese verde no es evidencia porque el flujo de esa rama conserva la rama de cero proyectos de prueba con `exit 0` —el defecto de CR #3, sin alinear según Issue #14—, así que no distingue «las pruebas pasan» de «no hay pruebas». Se añade Issue #16: la línea base de E3 no se puede escribir porque no existe pull request de cierre hacia `main` ni estado APPROVED que la etiqueta pueda citar. El Test Evaluation Summary declara la ejecución de escenarios de producto bloqueada y los cinco criterios de aceptación sin verificar. La consecuencia es doble: el LCA no tiene la evidencia de ejecución que lo sostiene, y mientras la frontera de identidad no esté integrada ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada.

**Hechos de la lente de código, que esta lente no re-registra.** `#F14` —el POST del fichaje muere en la antifalsificación y la página repite el 400 durante cinco minutos— es la razón por la que el escenario de UC-001 no puede medir un fichaje desde el navegador. `#F10` —UC-010 entregado contra el criterio E13 del plan— es la razón por la que el Tester no puede dimensionar la prueba contra el plan. `#F15` —la clase `boton-primario` de `Correccion.cshtml` que ninguna regla de la hoja resuelve— es un Minor de la capa visual. Las tres tienen dueño y condición de cierre escritos en su propia clave y no se cuentan dos veces en esta.

#### Vision

**Cerrada — `contained-defect` (`#F1`).** Document Control describe la iteración en curso: «Baseline de Elaboración iteración 3 — sin cambio de alcance», el hito que esta revisión evalúa —«LCA — no alcanzado»— y una línea que declara la ausencia de cambio de contenido. La referencia al hito LCO y el recuento duplicado de requisitos y casos de uso ya no están.

#### Risk List

Sin defecto de esta lente. Trece fichas con la banda derivada del producto y no elegida, once vigentes y dos retirados, las claves levantadas en la fase —R011, R012 y R013— con su disparo observado, y la regla de recomposición de toda tabla derivada declarada en Document Control. `Risk List#F4` es de la lente de gestión y no se re-registra aquí.

#### Test Case

Sin defecto de esta lente. Los cinco criterios de aceptación tienen arista `Tests` registrada, AC-005 con sus cuatro propiedades separadas, y ninguna cobertura se declara por lectura del código.

#### Test Evaluation Summary

Sin defecto de esta lente. Las ausencias están declaradas y no rellenadas, no se reporta tasa sobre cero ejecuciones, el bloqueo de la ejecución de escenarios se nombra con su causa medida en el árbol de la rama de integración, y ninguna cifra aparece en una unidad que este sistema no mida.

#### Supplementary Specification

Sin defecto de esta lente. Las nueve categorías FURPS+ están cubiertas, todo umbral que un caso de uso o un criterio de aceptación consume tiene punto de medida o ausencia declarada como tal, y SS-F-08 fija la lectura de NFR-003 sobre la que la arquitectura construye `COMP-004` y `COMP-006`.

#### Change Request

**Minor — `contained-defect` (`#F1`, nueva).** La sección «Decisions and Status» contiene dos versiones consecutivas del mismo bloque de cierre con recuentos distintos: «Por qué ninguna de las siete se cierra en este turno», con un diagrama de siete componentes, y después de una subsección intermedia «Por qué ninguna de las ocho se cierra en este turno», con ocho y con #15 incluida. La cabecera de la sección y su tabla son de ocho, de modo que el bloque de ocho es el correcto y el de siete quedó de la ronda en que #15 aún no había entrado: se escribió al lado del anterior en lugar de sobre él. El segundo diagrama lleva además la nota de compuerta más precisa —«la compuerta es la fusión, no el árbol»—, que el bloque superviviente no contiene. Es la sexta aparición de R013 en la fase y el criterio E16 del plan la nombra. **Remediación:** conservar el bloque de ocho con su diagrama y su nota, retirar el de siete completo, y comprobar al persistir que cabecera, tabla y diagramas cuentan el mismo número contra `scm_list_issues(open)` con el filtro `change-request`.

Lo que la sección hace bien y no cambia: la tabla tiene una fila por CR abierta con un solo dueño, la frontera entre CR y hallazgo está declarada, y las ocho siguen en `cr:approved` porque ninguna tiene implementación que verificar —la compuerta es el pull request fusionado y no hay ninguno—.

#### Development Case

Sin defecto de esta lente. Los seis disparadores OPTIONAL se reevalúan contra los artefactos persistidos y no contra la tabla de la iteración anterior, y las dos disciplinas inactivas lo están por hechos del alcance declarado: `business-process-led = false` y `real-time-system = false`.

#### Matriz de cumplimiento

```plantuml
@startuml
title Matriz de cumplimiento - lente tecnica, LCA Elaboracion iteracion 3

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

class "C1 Traza sin arista en sospecha al cierre" as C1
class "C2 Contrato del SAD bajado al Design Model" as C2
class "C3 Paquete hoja sin tipo de dominio" as C3
class "C4 Tabla derivada coincide con su registro" as C4
class "C5 Criterio de salida verificable contra el hecho" as C5
class "C6 Incremento integrado con CI que signifique algo" as C6
class "C7 Ausencia declarada y no rellenada" as C7
class "C8 Documento describe la iteracion en curso" as C8

class "Use-Case Model" as A1
class "Design Model" as A2
class "Software Architecture Document" as A3
class "Iteration Plan" as A4
class "Implementation Model" as A5
class "Vision" as A6
class "Risk List" as A7
class "Test Case" as A8
class "Test Evaluation Summary" as A9
class "Supplementary Specification" as A10
class "Change Request" as A11
class "Development Case" as A12

C1 --> A1 : FAIL
C2 --> A2 : PASS
C3 --> A2 : FAIL
C4 --> A3 : FAIL
C4 --> A4 : FAIL
C4 --> A11 : FAIL
C5 --> A4 : FAIL
C6 --> A5 : FAIL
C6 --> A4 : PASS
C7 --> A9 : PASS
C7 --> A10 : PASS
C8 --> A6 : PASS
C1 --> A7 : PASS
C1 --> A8 : PASS
C4 --> A12 : PASS

note right of C1
  Un solo FAIL: las diecisiete aristas
  en sospecha son de esta matriz el
  unico defecto que se propaga desde
  cuatro familias.
end note

note bottom of C3
  C2 y C3 se separan a proposito: el dia
  de fichaje bajo al Design Model y la
  frontera de noticias no, asi que el
  mismo criterio tiene PASS y FAIL sobre
  el mismo artefacto.
end note

note bottom of C4
  Tres FAIL en esta pasada y los tres
  son la misma clase: el SAD, el plan y
  el Change Request tienen cada uno dos
  versiones consecutivas o un recuento
  que no coincide con su registro.
end note
@enduml
```

### Business Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Hallazgos de esta lente en esta iteración: 0 Critical, 0 Major, 0 Minor, 0 Info.** Un hallazgo previo cerrado. Los seis candidatos examinados y descartados constan con su razón, para que el silencio no se lea como falta de inspección.

```plantuml
@startuml
title Matriz de cumplimiento y distribucion de defectos - lente de negocio, LCA Elaboracion iteracion 3
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Criterios de la lente" {
  class "C1 Clasificacion de disciplina sostenida por los hechos" as C1
  class "C2 Puente de derivacion sin hueco" as C2
  class "C3 Regla con id, origen, adjuncion y condicion" as C3
  class "C4 Mecanismo transversal fuera del modelo de casos de uso" as C4
  class "C5 Ninguna capacidad de negocio no declarada" as C5
}

package "Artefactos evaluados" {
  class "Development Case" as A1
  class "Vision" as A2
  class "Use-Case Model" as A3
  class "Supplementary Specification" as A4
  class "Design Model" as A5
}

C1 --> A1 : PASS
C1 --> A2 : PASS
C2 --> A3 : PASS
C2 --> A4 : PASS
C3 --> A4 : PASS
C4 --> A3 : PASS
C4 --> A4 : PASS
C5 --> A2 : PASS
C5 --> A3 : PASS tras la correccion de esta pasada
C4 --> A5 : PASS

package "Distribucion de defectos de esta lente en la fase" {
  class "Critical 0" as D0
  class "Major 0" as D1
  class "Minor 1\nUse-Case Model#F1\nCERRADA esta pasada" as D2
  class "Info 0" as D3
}

D0 --> D1 : ninguno escala al stakeholder
D1 --> D2 : nada retiene la puerta
D2 --> D3

note right of D2
  Se cerro releyendo la columna Volatilidad del
  Use-Case Survey persistido: UC-002 y UC-005
  citan CON-019 y SS-F-09 y declaran el catalogo
  cerrado. No se cerro por la prosa que anuncia
  el cambio.
end note

note bottom of C2
  El puente se ejerce directamente sobre el modelo
  de sistema porque BM esta inactiva: 12 FR con
  arista Refines a 10 UC, ninguno huerfano, y los
  dos DERIVED confirmados por el stakeholder.
end note

note bottom of A5
  El Design Model se mira desde esta lente solo en
  una propiedad: que ninguna clase de negocio haya
  aparecido por la puerta de atras. Ninguna lo ha
  hecho. Sus defectos abiertos son de las lentes
  tecnica y de codigo y no se tocan aqui.
end note
@enduml
```

#### Use-Case Model

**Sin defecto de esta lente.** `Use-Case Model#F1` queda cerrada: las dos razones de volatilidad que acreditaban una capacidad de ampliación del catálogo han sido sustituidas por la que el alcance sostiene. UC-002 declara el catálogo como «conjunto cerrado de cuatro valores que fija el diseño a medida (CON-019) y cierra SS-F-09», con la precisión de que lo que varía entre clientes es cuáles son sus valores y no quién puede ampliarlo; UC-005 dice lo mismo y añade que el catálogo lo fija el diseño y no la regla de publicación. La nota que acompaña la tabla lo enuncia de forma explícita: «UC-002 y UC-005 no justifican su nivel con una ampliación del catálogo».

La verificación se hizo sobre la columna persistida de `Use-Case Survey`, no sobre la prosa que anuncia el cambio, y esa distinción importa: el defecto vivía en una celda que el Designer lee como permiso, y una justificación que dijera que RRHH podría ampliar el catálogo invitaría a construir la superficie de ampliación que el alcance excluye.

`Use-Case Model#F3` es de la lente técnica y no se re-registra aquí.

```plantuml
@startuml
title C5 - la capacidad que se retiro de las dos celdas, y donde esta hoy la respuesta correcta
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Lo que las dos filas decian y el alcance niega" {
  class "UC-002 antes\n«dato de presentacion que RRHH podria ampliar»" as ANT2 #FDECEA {
    quien_decide_el_catalogo : RRHH desde la pantalla
    capacidad_construida_si_se_lee_literal : superficie de ampliacion
  }
  class "UC-005 antes\n«los fija el diseno a medida» sin cierre" as ANT5 #FDECEA {
    quien_decide_el_catalogo : el diseno, implicitamente delegable
    capacidad_construida_si_se_lee_literal : idem
  }
}

package "Lo que las dos filas dicen hoy, y lo que las cierra" {
  class "UC-002 hoy" as HOY2 #E8F5E9 {
    quien_decide_el_catalogo : ni el equipo ni RRHH; un quinto valor
    es_cambio_de_alcance_del_stakeholder : si
    reglas_citadas : CON-019, SS-F-09
  }
  class "UC-005 hoy" as HOY5 #E8F5E9 {
    quien_decide_el_catalogo : el diseno a medida, no la regla
    es_cambio_de_alcance_del_stakeholder : si
    reglas_citadas : CON-019, SS-F-09
  }
  class "SS-F-09\n«conjunto cerrado»" as SSF9 {
    valores : General, RRHH, IT, Eventos
    ampliacion : cambio de alcance decidido por el stakeholder
  }
}

ANT2 --> HOY2 : sustituida
ANT5 --> HOY5 : sustituida
SSF9 --> HOY2 : es la regla que cierra
SSF9 --> HOY5 : es la regla que cierra

note bottom of HOY2
  El nivel Medium de las dos filas nunca estuvo en
  discusion: lo que se corrigio fue la razon escrita,
  porque es lo que el Designer lee para decidir que
  mantener separable.
end note
@enduml
```

#### Supplementary Specification

**Sin defecto de esta lente.** Es el artefacto que sostiene el peso de la disciplina en este proyecto, porque con Business Modeling inactiva es donde viven las reglas de negocio. Se auditó regla por regla contra las cuatro propiedades que esta lente exige —identificador, origen citado, adjunción al caso de uso que la consume, condición verificable— y las cuarenta y una reglas declaran las cuatro.

| Propiedad que esta lente exige | Resultado |
|---|---|
| Identificador propio | Las cuarenta y una reglas y restricciones llevan `SS-F`, `SS-U`, `SS-R`, `SS-P`, `SS-S`, `SS-D`, `SS-I` o `SS-A`. Ninguna regla vive sólo en prosa |
| Origen citado | Toda fila nombra el `FR-NNN`, `NFR-NNN`, `CON-NNN` o exclusión declarada de la que procede. No hay una regla sin fuente |
| Adjunción a la entidad que constriñe | El diagrama de `Functionality` y el de `Design Constraints` trazan cada regla al caso de uso que la incluye. El `<<include>>` es explícito y no implícito |
| Condición verificable | Cada umbral declara su punto de medida o declara su ausencia como ausencia. SS-P-04, SS-P-06 y SS-P-07 no rellenan con una cifra inventada un umbral que el stakeholder no fijó |

Las reglas que esta lente vigila con más atención se sostienen. `SS-F-08` conserva las cuatro propiedades y resuelve la lectura de NFR-003 que el diseño a medida contradecía: el fichaje del empleado no es acción auditada, la marca es su propio registro, y la única ruta que escribe marca y rastro juntos es UC-009. `SS-F-10` a `SS-F-13` son cuatro ausencias declaradas con identificador propio, y esa forma es la correcta desde esta lente: una ausencia sin número es la que un diseño entusiasta rompe primero, porque nada la cita al revisar. `SS-F-14` y `SS-F-15` cierran los dos desenlaces que el requisito declaraba y el flujo no. `SS-R-10` fija lo que el portal **no** hace con la marca que falta y deja sin decidir el estado de la pantalla siguiente, que es exactamente el comportamiento correcto.

**La sección «Cuántas noticias pueden estar destacadas a la vez» resuelve una ambigüedad sin añadir capacidad.** Deriva de tres enunciados declarados y de una exclusión: si dos noticias pudieran estar marcadas, alguien tendría que elegir cuál ocupa el banner, y esa elección sería la regla automática que el alcance excluye. Resolver una ambigüedad entre declarados es lo que esta lente espera de un artefacto de requisitos, no lo que le reprocha.

#### Vision

**Sin defecto de esta lente.** Cubre los doce requisitos declarados y las cinco reglas de negocio sin añadir alcance, y las exclusiones se reproducen sin tratarlas como huecos.

Lo que le corresponde a esta lente y se verifica: **BG-001 se declara no verificable** porque el stakeholder declara a la vez el 50 % y la ausencia de línea base. Una lente de negocio descuidada pediría que se inventara la línea base para poder medir. Declarar la no verificabilidad es la respuesta correcta: la medición posterior es de RRHH, fuera del sistema, y una línea base inventada sería una cifra que nadie declaró.

#### Development Case

**Sin defecto de esta lente.** La clasificación §4 está reevaluada contra los hechos del alcance —`business-process-led = false` y `real-time-system = false`, cada uno con su criterio y su rationale fechado— y no heredada de Inception. Los seis disparadores OPTIONAL se reevalúan contra los artefactos persistidos y no contra la tabla de la iteración anterior.

La comprobación que esta lente hace sobre la clasificación no es de forma sino de consumidor, y el diagrama de la sección anterior la recoge: ninguna de las cuatro familias que produciría Business Modeling tiene hoy un destino esperándola.

#### Design Model

**Sin defecto de esta lente.** Se mira una sola propiedad: que ninguna clase de negocio haya entrado por la puerta de atrás. Ninguna lo ha hecho; los estereotipos son de análisis y de diseño, y no hay `<<business worker>>` ni `<<business entity>>` donde no corresponde.

#### Glossary

No evaluado como defecto: disparador §5.2 no cumplido y su reevaluación ejecutada contra los tres términos con nombre propio —categoría del trabajador, noticia destacada y los estados del día de fichaje—, no leyendo la fila previa. Una ausencia declarada y reevaluada no es una omisión.

#### Familias de negocio: BUC, business worker, business entity, realizaciones de BUC

No evaluables: la disciplina está inactiva y ninguna de esas familias existe en el baseline. Exigirlas sería un defecto de esta lente, no del modelo. La verificación que sí se hizo es que ninguna tenga consumidor esperándola.

#### Los seis candidatos examinados que no son defecto

Cada uno tiene la forma de un defecto de negocio, y por eso se comprobó en lugar de aceptarse.

| Candidato | Por qué se examinó | Por qué no es defecto |
|---|---|---|
| El cuarto criterio del directorio, que ningún `FR-NNN` enumera | FR-009 declara tres criterios de búsqueda y el diseño añade un cuarto: es la forma del crecimiento de alcance no declarado | Filtra sobre un campo que el portal ya posee (FR-010), no proyecta un atributo nuevo de AD, no añade actor ni resultado observable, y CON-019 hace obligatorio el diseño. Consta razonado en el Use-Case Model y en el Design Model |
| Los marcadores `[DERIVED]` de FR-011 y FR-012 | El riesgo real de esta lente es un marcador que sobrevive a su propia respuesta | El stakeholder confirmó ambos como requisitos suyos; ningún artefacto los trata como pendientes. Retirados en su forma y conservados en su contenido |
| La pregunta fuera de ciclo sobre el día sin salida | Un marcador que se cuela como requisito encubierto | La Vision, el Use-Case Model y la Supplementary Specification la declaran fuera y ninguna la resuelve; SS-R-10 fija sólo lo que el portal no hace. No reabrirla es el comportamiento correcto y esta lente no la reabre |
| El invariante de una sola noticia destacada | Una regla derivada por el equipo, sin familia `BR-NNN`, es donde esta lente debe mirar | Los tres enunciados declarados son singulares y la exclusión de promoción automática cierra la lectura alternativa. Resuelve una ambigüedad entre declarados; no añade capacidad |
| La no verificación de BG-001 | Un objetivo de negocio declarado que el proyecto no puede medir | El documento declara la no verificabilidad y no inventa la línea base |
| La ausencia de las familias `BUC` y `BR` | La familia de reglas de negocio del proceso no existe en el baseline | Las reglas viven en la Supplementary Specification con identificador y origen propios; la familia del proceso no tiene consumidor que la espere. Crear `BR-NNN` ahora duplicaría reglas existentes |

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Cumplimiento de los seis criterios de salida de LCA

**Cuatro criterios se sostienen, uno está pendiente de una decisión que no es del equipo y el criterio que define la fase no se cumple por tercera iteración consecutiva.** El hecho que lo decide no es documental: cero escenarios de producto ejercidos.

```plantuml
@startuml
title Cumplimiento de los seis criterios de salida de LCA - Elaboracion iteracion 3
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "NO CUMPLIDO - retiene la puerta" {
  class "LCA-1 La arquitectura se ejecuta y sostiene UC-001 UC-003 y UC-009" as L1 {
    estado : NO CUMPLIDO
    hecho : cero escenarios de producto ejercidos
    arnes : proyecto de prueba escrito y no integrado
  }
  class "LCA-2 R001 R004 y R005 ejercidos y R003 acotado" as L2 {
    estado : NO CUMPLIDO
    hecho : ninguno de los cuatro Significant ejercido
    observado : R009 R010 R011 y R013 con disparo
  }
}

package "PENDIENTE DE UNA DECISION QUE NO ES DEL EQUIPO" {
  class "LCA-3 Resultado de CON-015 incorporado" as L3 {
    estado : PENDIENTE
    causa : cola humana de Infraestructura con RRHH
    acotacion : techo de 14 dias en R003
  }
}

package "SOSTENIDO - con defecto abierto que no lo invalida" {
  class "LCA-4 Diez casos de uso y las dos formas de auditoria" as L4 {
    estado : SOSTENIDO EN SU CONTENIDO
    hecho : diez casos contra doce FR sin alcance anadido
    abierto : frontera de INT-003 en el Design Model
  }
  class "LCA-5 El plan de Construction es creible" as L5 {
    estado : SOSTENIDO
    hecho : dos iteraciones con casos criterio y dependencia
    abierto : el enunciado de E13 lo enmienda su dueno
  }
}

package "ACEPTADO POR EL STAKEHOLDER" {
  class "LCA-6 Gasto real frente al planificado" as L6 {
    estado : ACEPTADO EN IT-1 E IT-2
    hecho : 96 735 222 y 100 234 443 tokens medidos
    limite : CON-009 prohibe al equipo fijar un tope
  }
}

class "Arnes de prueba - cuatro piezas" as H {
  proyecto_de_prueba : NO integrado en la rama
  emisor_oidc_de_prueba : NO medido en este turno
  directorio_con_huecos : NO medido en este turno
  trabajo_que_falla : corre en la rama por defecto y no en la integrada
}

L1 --> H
L2 --> H : sin arnes no hay escenario
L4 --> L1 : el contrato que se compila
L3 --> L6 : la cola no se pronostica

note bottom of H
  El arnes no se mide por la existencia de sus
  piezas sino por su resultado, y el resultado
  es cero escenarios.
end note

note bottom of L6
  El desvio consta aceptado y no autoriza recortar
  ni aplazar alcance declarado. Elaboration no ha
  cerrado: no hay registro de fase.
end note
@enduml
```

| Criterio de LCA | Veredicto | Qué lo sostiene o lo impide |
|---|---|---|
| LCA-1 La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009 | **No cumplido** | El Test Evaluation Summary declara cero escenarios de producto ejecutados y los cinco criterios de aceptación sin verificar. El proyecto de prueba **existe en el incremento y no en la rama de integración**, y el flujo de esa rama conserva el paso que termina en éxito sin ejecutar prueba. El propio informe lo dice con precisión: la pieza que faltaba está escrita, lo que falta es que el árbol que se prueba la contenga |
| LCA-2 R001, R004 y R005 ejercidos con la causa aceptada, R003 acotado | **No cumplido** | Ninguno de los cuatro Significant aceptados se ha confrontado contra un escenario, porque el arnés no alcanza el producto. R006 y R007 siguen retirados con la sección que eliminó su causa, lo que se sostiene. R009 tiene dos disparos observados, R010, R011 y R013 el suyo, todos descritos sobre el hecho |
| LCA-3 El resultado de la validación humana de CON-015 incorporado | **Pendiente** | La validación la hacen Infraestructura con RRHH y su cola no es trabajo del equipo (CON-015). Se acota en R003 con techo de 14 días de cola, sin estimación y sin fecha proyectada; el techo no se ha consumido. No retiene la puerta por sí mismo y no es un defecto del equipo |
| LCA-4 Los diez casos de uso especificados y las dos formas de auditoría fijadas | **Sostenido en su contenido** | Diez casos de uso contra doce requisitos declarados sin una línea de alcance añadido, las dos formas de auditoría sin campos opcionales y el instante con dos puntos de conversión. Su defecto abierto es de otra lente y es de frontera de contrato, no de esta decisión |
| LCA-5 El plan de Construction es creíble | **Sostenido** | Dos iteraciones con nombre, casos de uso asignados y criterio de cierre, y ninguna dependiente de trabajo de una fase posterior ni de un recurso humano del equipo. El reparto está baselined y no se reabre salvo por petición de cambio aprobada |
| LCA-6 El gasto real frente al planificado es aceptable | **Aceptado por el stakeholder** | It-1 consumió 96 735 222 tokens e It-2 100 234 443, con error del 4 % sobre su propio pronóstico, y los dos relojes se reportan aparte y nunca se suman. El stakeholder juzgó aceptable el desvío en esta revisión y en la anterior; CON-009 prohíbe al equipo fijar un tope y el desvío no autoriza recortar ni aplazar alcance |

#### Iteration Plan

**Major — `consumed-defect` (`#F6`, nueva).** El criterio de salida E2 conserva la condición que la fase ya refutó. Exige el arnés en pie «con las tres piezas producidas **antes** de la puerta de revisión de código», y ése es exactamente el diagnóstico equivocado: la Iteration Assessment de It-2 lo dice con esas palabras —«El plan de It-2 diagnosticó el orden de las piezas y el problema era la existencia de la fusión. Un cambio de forma que no cambia el resultado no es una evitación que funcionó»— y el propio plan de esta iteración lo repite en «Resources»: «lo que faltaba no era el orden de las piezas sino el árbol integrado». El plan se contradice consigo mismo: su prosa corrige el diagnóstico y su criterio verificable conserva el viejo, de modo que un verificador que aplique E2 al pie de la letra comprueba la secuencia de tres piezas y puede declarar E2 cumplido sin que exista la fusión — la sustitución que el plan declara estar corrigiendo y la causa del tercer No-Go. La segunda mitad del defecto es que E2 nombra tres piezas que ningún ítem produce: los quince ítems entregan el contrato, las siete CR, la fusión con CI, la prueba ejecutada, el informe, el ledger, la etiqueta y la puerta, y **no hay ítem que produzca el emisor OIDC de prueba ni el directorio de prueba con huecos** — el Test Evaluation Summary los devuelve como «no medido en este turno» y este plan no le da a nadie el trabajo de construirlos. Un criterio con tres piezas nombradas, dos sin ítem y el orden invertido respecto de su propia corrección no se puede evaluar: se afirma, que es lo que el plan prohíbe a LCA-5 y LCA-6 con la frase «un criterio que se evalúa leyendo un documento que su propio autor escribe no se verifica». Lo consume el Test Manager, que evalúa E2 en su informe, y el Tester, que dimensiona la prueba contra el plan. **Remediación:** reescribir E2 sobre su resultado —el arnés está en pie cuando la rama de integración fusionada registra una ejecución que ejecuta la prueba y la prueba alcanza los módulos del producto, que es el resultado del ítem 9 medido por el ítem 10— con las tres piezas nombradas como estado y no como secuencia, y dar ítem a las dos que no lo tienen: añadirlas al ítem 9 con el Integrator como dueño, o abrir un ítem propio en el tramo 3.

**Cerrada — `consumed-defect` (`#F5`).** La CR #10 y la CR #11 tienen ítem y condición de cierre, y E1 dejó de fijar una cifra. El ítem 6 ejecuta «solo el claim del grupo exacto eleva el nivel» con el fixture construido y «la corrección de un fichaje resuelve el identificador contra el directorio antes de abrir la transacción», dependiente del ítem 5 y previo al escenario de UC-009, que era la condición que la clave ponía por delante. E1 nombra los dos registros —el Review Record y la tabla «Decisions and Status»— y se comprueba contra ellos y no contra el recuento del propio plan.

#### Risk List

**Minor — `contained-defect` (`#F5`, nueva).** La enumeración de lo que la concesión de STK-001 no cubre omite dos de los seis riesgos que el registro declara con estrategia evitar. La sección dice «No cubre R009, R011, R012 ni R013, que el equipo evita» y a continuación «Tampoco cubre R006 ni R007»; el Risk Register da estrategia «Evitar» a seis filas, y la misma sección lo razona más abajo con su propia regla —«Por qué R008 a R013 se evitan y no se aceptan»—. Las dos que faltan son R008 y R010, ambas Moderate, y R010 es además el único riesgo no Significant cuyo disparo está observado. Quien use la lista de exclusiones para saber si un riesgo necesita la firma de la patrocinadora recibe una respuesta incompleta para dos filas, y R010 parece cubierto por silencio cuando su mecanismo es del equipo y por tanto no se acepta. No retiene la puerta —E11 se apoya en las cinco aceptaciones Significant, que están completas— y es la misma clase que el registro declara como R013 contra la que fija su propia regla de recomposición. **Remediación:** enumerar las seis filas que se evitan y comprobar al persistir que aceptados más evitados más retirados suman las trece del Risk Register, contado contra la tabla.

**Cerrada — `contained-defect` (`#F4`).** La ficha de R009 registra los dos disparos sobre el hecho observado y en el mismo tiempo verbal: It-1 sin proyecto bajo `tests/` ni ejecución de CI en la rama de integración, e It-2 con las tres piezas ausentes en el Test Evaluation Summary y la prueba declarada bloqueada. Dice «la evitación no se produjo en ninguna de las dos», sustituye la evitación en futuro por su resultado y añade la regla de que una ficha con disparo observado se reescribe cada vez que la señal vuelve a cumplirse. El barrido alcanzó R008, R010, R011, R012 y R013. Banda, propietario y exposición 9 no se movieron.

#### Change Request

**Sin defecto de esta lente.** Ocho CR abiertas, siete sobre el Implementer y una sobre el Integrator, todas `cr:approved` con ejecutor nombrado y la compuerta de cierre declarada en el pull request fusionado. La frontera entre CR y hallazgo está escrita —entra al ledger cuando alguien lo registra como issue del SCM, y así entraron #10, #11 y #15— y la sección no cierra ninguna por la orden del stakeholder, que es la lectura correcta: una orden no crea la verificación que falta. `Change Request#F1` es de la lente técnica y no se re-registra aquí.

#### Test Evaluation Summary

**Sin defecto de esta lente.** Es el artefacto que sostiene el veredicto de esta lente y lo hace sin compensar la ausencia: declara la misión no cumplida en su mitad de ejecución, no reporta tasa sobre cero escenarios, separa lo verificado de lo «no medido en este turno» en vez de declararlo ausente, y nombra las cuatro piezas del arnés con dueño y escenario. Su única ausencia —el emisor OIDC y el directorio de prueba no inspeccionados— está declarada como no medida, que es distinto de ausencia y es la forma correcta.

#### Iteration Assessment

**Su ausencia de esta iteración no es un defecto y no se registra como tal.** Refleja la iteración 2 porque el Project Manager la escribe en el punto de evaluación que corre después de esta revisión; en el momento de la revisión no puede describir la iteración que se revisa. Esta lente usa los objetivos declarados del plan y la evidencia de cada uno, que es lo que la revisión de aceptación de iteración exige cuando el asesoramiento llega después.

#### Vision · Use-Case Model · Supplementary Specification · Development Case · Test Case · Design Model · Software Architecture Document

**Sin defecto de esta lente en los cinco primeros**, y sus claves abiertas son de otras lentes: el alcance declarado no se movió en seis iteraciones, los doce requisitos tienen elemento que los realiza, los dos derivados están confirmados por el stakeholder, y las reglas de negocio viven con identificador, origen, adjunción y condición verificable. El Development Case reevalúa los seis disparadores OPTIONAL contra los artefactos persistidos y declara inactivas las dos disciplinas por hechos del alcance. En el Design Model, en el Software Architecture Document y en el Test Case los defectos abiertos son de las lentes técnica y de código y esta lente los cita como hechos cuando condicionan la sanción, no como claves propias.

#### Matriz de cumplimiento de esta lente

```plantuml
@startuml
title Matriz de cumplimiento de la lente de gestion - LCA Elaboracion iteracion 3
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

class "G-1 seis criterios de LCA uno a uno" as C1
class "G-2 plan viable y aceptado" as C2
class "G-3 el criterio mide el hecho de la fase" as C3
class "G-4 magnitud como banda y tratamiento sobre el hecho" as C4
class "G-5 cifra de un registro medido, relojes aparte" as C5
class "G-6 el ledger coincide con sus registros" as C6
class "G-7 stakeholder preguntado con los defectos dentro" as C7

class "Iteration Plan" as A1
class "Risk List" as A2
class "Change Request" as A3
class "Test Evaluation Summary" as A4
class "Iteration Assessment" as A5
class "Vision" as A6
class "Use-Case Model" as A7
class "Supplementary Specification" as A8
class "Development Case" as A9

C1 --> A1 : PASS
C2 --> A1 : PASS
C3 --> A1 : FAIL
C4 --> A2 : PASS
C5 --> A1 : PASS
C6 --> A1 : PASS
C6 --> A2 : FAIL
C6 --> A3 : PASS
C7 --> A1 : PASS

note right of C3
  Unico FAIL Major de esta lente: E2 comprueba el
  orden de las piezas que la fase ya refuto, y dos
  de las tres piezas no tienen item que las produzca.
end note

note bottom of C6
  Un solo FAIL y es Minor: la enumeracion de lo que
  la concesion no cubre omite dos de las seis filas
  con estrategia evitar.
end note

note bottom of C5
  Las dos anclas son registros medidos, los dos relojes
  van separados y la suma de dos tomas de Inception
  quedo retirada y explicada. Ninguna fecha proyectada.
end note
@enduml
```

### Review Coordinator lens
<!-- review: Elaboration I3 -->

#### Ledger consolidado del hito

**Doce claves abiertas: cero Critical, siete Major y cinco Minor.** Cada fila se copia del registro del artefacto con la clave que su lente le dio; ninguna se renumera y ninguna se cuenta dos veces.

```plantuml
@startuml
title Ledger consolidado del hito LCA - Elaboracion iteracion 3: 12 claves abiertas por artefacto y lente

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "MAJOR abiertos - 7, retienen la puerta" {
  class "Use-Case Model F3\nReviewer · trace-gap\n17 aristas Realizes en sospecha" as M1
  class "Design Model F4\nReviewer · consumed-defect\nINT-003 nombra Noticia" as M2
  class "Iteration Plan F4\nReviewer · consumed-defect\nCR-15 y F14 y F15 sin fila" as M3
  class "Iteration Plan F6\nManagement · consumed-defect\nE2 comprueba el orden refutado" as M4
  class "Implementation Model F1\nReviewer · exit-criterion-unmet\nsin fusion y sin prueba" as M5
  class "Implementation Model F10\nCode · design-divergence\nUC-010 contra E13" as M6
  class "Implementation Model F14\nCode · untested-delivery\nPOST muere en la antifalsificacion" as M7
}

package "MINOR abiertos - 5, no retienen" {
  class "SAD F7\nReviewer\ncuadros de riesgo de diez y once" as m1
  class "Change Request F1\nReviewer\nbloques de cierre de siete y ocho" as m2
  class "Risk List F5\nManagement\nfaltan R008 y R010 en la concesion" as m3
  class "Test Evaluation Summary F2\nReviewer\nrelato de su propia edicion" as m4
  class "Implementation Model F15\nCode\nboton-primario sin selector" as m5
}

package "CERRADAS en esta iteracion - 11" {
  class "Vision F1 · Design Model F2 y F3\nIteration Plan F3 y F5\nUse-Case Model F1" as C1
  class "Risk List F4 · Implementation Model F5 F11 F12 F13" as C2
}

class "Condiciones del cierre" as G {
  critical_abiertos : 0, cumple
  major_abiertos : 7, NO cumple
  artefactos_leidos : 14 de 14, cumple
  objetivos_de_la_iteracion : NO cumplen
  confirmacion_stakeholder : CONFIRMED
  sancion_stakeholder : REFUSED
  codigo_integrado_con_CI : NO cumple
}

M1 --> G
M2 --> G
M3 --> G
M4 --> G
M5 --> G
M6 --> G
M7 --> G

note right of G
  Cuatro condiciones fallan y una ya
  consta negada por el stakeholder.
  Cualquiera basta para descartar el
  estado de alcance completo.
end note

note bottom of M4
  Es la clave que decide la cuarta
  iteracion: E2 se cumple sin fusion y
  la prueba vuelve a no ejecutarse.
end note
@enduml
```

#### Major abiertos — retienen la puerta

| Clave | Lente | Criterio | Defecto | Dueño |
|---|---|---|---|---|
| `Design Model#F4` | Reviewer | `consumed-defect` | `INT-003`, en `Portal.Contracts`, declara `PublicadasAsync` y `DestacadaAsync` devolviendo `Noticia`, que es `CLS-026` de `Portal.News`. El paquete hoja pasa a depender de un módulo de dominio, `NoticiasPageModel` nombra un tipo de dominio y el criterio E7 no puede cumplirse sobre esa firma. Las tres salidas que el documento nombra no constan ni como clave de esta lente ni como ítem del plan | Software Architect · Designer |
| `Iteration Plan#F6` | Management Reviewer | `consumed-defect` | El criterio E2 exige el arnés «con las tres piezas producidas **antes** de la puerta de revisión de código», que es el diagnóstico que la fase ya refutó según la varianza V1 del Iteration Assessment de It-2 y la propia sección «Resources» de este plan. Un verificador puede declarar E2 cumplido sin que exista la fusión. Además nombra tres piezas y dos de ellas —emisor OIDC de prueba y directorio de prueba con huecos— no tienen ítem que las produzca | Project Manager |
| `Implementation Model#F14` | Code Reviewer | `untested-delivery` | El cuerpo del `fetch` de `Fichajes.cshtml` no lleva `__RequestVerificationToken`: el manejador responde 400, la página repite el 400 durante cinco minutos y termina con el mensaje que CON-022 reserva a un corte de red. UC-001 y AC-005 quedan fuera del alcance del navegador y la prueba existente no atraviesa el manejador real | Implementer |
| `Iteration Plan#F4` | Reviewer | `consumed-defect` | La tabla del ledger del plan no nombra la CR #15 —`severity:major`, `priority:high`, con esta iteración asignada— ni las claves `Implementation Model#F14` y `#F15`, y su recuento de dieciséis claves no coincide con sus trece filas. E1 lo prohíbe con esas palabras. Tercera aparición de R011 en la fase | Project Manager |
| `Implementation Model#F10` | Code Reviewer | `design-divergence` | UC-010 se entrega implementado y `ServicioDeDirectorio.AsignarCategoriaAsync` es correcto, mientras E13 declara «no hay implementación de UC-002 a UC-008 ni de UC-010» y la tabla «Construction baselined» lo asigna a Construction It-1. El plan reconoce el hecho y no enmienda sus dos enunciados | Project Manager · Implementer |
| `Implementation Model#F1` | Reviewer | `exit-criterion-unmet` | PR #1 mantiene `CHANGES_REQUESTED` sin fusión; el verde de `iteration/E1` no es evidencia porque el flujo conserva la rama de cero proyectos con `exit 0` —el defecto de CR #3—, e Issue #16 bloquea la etiqueta de línea base. El Test Evaluation Summary declara cero escenarios de producto y los cinco criterios de aceptación sin verificar | Integrator |
| `Use-Case Model#F3` | Reviewer | `trace-gap` | Diecisiete aristas `Realizes` en sospecha en cuatro familias: las cuatro de `COMP-004`, las cinco de `COMP-006`, la de `INT-001`, las tres de `INT-002` y las cuatro de `ACL-007`. La tabla de trazabilidad sólo declara filas `UC-NNN | FR-NNN | Refines` y el ítem 3 del plan no se ha ejecutado. Cuarta aparición de esta clase | System Analyst |

#### Minor abiertos — no retienen la puerta

| Clave | Lente | Criterio | Defecto | Dueño |
|---|---|---|---|---|
| `Software Architecture Document#F7` | Reviewer | `contained-defect` | Dos tablas de riesgo vigentes consecutivas, de diez y de once filas, con la condición de cierre entre las dos; el documento se contradice en tres líneas consecutivas | Software Architect |
| `Change Request#F1` | Reviewer | `contained-defect` | Dos bloques de cierre consecutivos, de siete y de ocho CR, sobre una cabecera y una tabla de ocho. La nota de compuerta más precisa —«la compuerta es la fusión, no el árbol»— está en el bloque sobrante | Change Control Manager |
| `Risk List#F5` | Management Reviewer | `contained-defect` | La enumeración de lo que la concesión de STK-001 no cubre omite R008 y R010 de las seis filas con estrategia Evitar, y R010 es además el único riesgo Moderate con disparo observado | Project Manager |
| `Test Evaluation Summary#F2` | Reviewer | `contained-defect` | Persiste «Las otras catorce filas se sostienen sin cambio», que compara con la versión anterior del propio documento en lugar de afirmar el contraste contra el baseline de hoy | Test Manager |
| `Implementation Model#F15` | Code Reviewer | `contained-defect` | `Correccion.cshtml` usa `class="boton-primario"` y `portal.css` no define ese selector: el botón pierde el `min-height: 40px` de SS-U-15 y el color de marca que CON-019 hace obligatorio | Implementer |

#### Claves cerradas en esta iteración, y contra qué se verificaron

| Clave | Lente | Se verificó contra |
|---|---|---|
| `Vision#F1` | Reviewer | Document Control persistido: iteración 3, hito LCA, ausencia de cambio de contenido en una línea |
| `Design Model#F2` | Reviewer | Las tres lecturas de `INT-002` devuelven `DiaPresentable`; `DiaDeFichaje` es intermedio privado que no cruza firma |
| `Design Model#F3` | Reviewer | `CLS-028.ElementoAfectado : string` en el diagrama de `Portal.Audit` frente a `varchar(128) NOT NULL` |
| `Iteration Plan#F3` | Reviewer | E9 nombra la propiedad y ancla el alcance a la tabla de traza del Design Model |
| `Iteration Plan#F5` | Management Reviewer | El ítem 6 ejecuta CR #10 y CR #11 con su condición de cierre; E1 dejó de fijar cifra |
| `Use-Case Model#F1` | Business Reviewer | La columna «Volatilidad» persistida: UC-002 y UC-005 citan CON-019 y SS-F-09 |
| `Risk List#F4` | Management Reviewer | La ficha de R009 enuncia los dos disparos sobre el hecho observado |
| `Implementation Model#F5` | Code Reviewer | `DirectorioLdapTests` ejerce el escapado, los siete atributos y el atributo ausente |
| `Implementation Model#F11` | Code Reviewer | `Fichajes.cshtml.cs` no nombra `Portal.Clockings` ni invoca el cálculo |
| `Implementation Model#F12` | Code Reviewer | `ValidateAudience = true` con `ValidAudience` del cliente; el caso negativo se ejerce |
| `Implementation Model#F13` | Code Reviewer | La guía de 4.9 enumera las siete claves y coincide con `MapaDeAtributosDeAd.Validar()` |

`Implementation Model#F5`, `#F11`, `#F12` y `#F13` están cerradas con evidencia en el árbol y volver a tocarlas sería retrabajo: ninguna acción de este hito las reabre.

#### Duplicados descartados antes de consolidar

| Caso | Razón por la que no se cuenta dos veces |
|---|---|
| `Implementation Model#F14` frente a la CR #15 | Un defecto, una condición de cierre. La CR es el registro en el SCM y la clave es el hallazgo de la lente de código; el plan les da una sola fila |
| `Implementation Model#F10` frente al criterio E13 | Una sola clave. El defecto es la contradicción entre el plan y el árbol, y sus dos dueños posibles constan en su fila |
| `Implementation Model#F15` frente a `Test Evaluation Summary` | El defecto y su consecuencia: el Minor de código es la clase sin selector y la consecuencia sobre SS-U-15 se mide en el hito, no se registra aparte |
| `Implementation Model#F1` de la lente técnica frente a las claves de código | Sin conflicto: `#F1` es el estado de la integración —sin fusión y sin CI significativa— y las claves de código son divergencias del árbol contra el diseño. Alinear el grafo no integra el árbol e integrar el árbol no cierra `#F14` |
| `Risk List#F4` (cerrada) frente a `Risk List#F5` (nueva) | Objetos distintos: el tiempo verbal de la ficha de R009 frente a la enumeración de exclusiones de la concesión. Ninguna compensa a la otra |
| Los cinco candidatos que la lente de negocio examinó y descartó | Constan en su bloque con la razón escrita; no son hallazgos y no entran al ledger |

#### Conflictos entre lentes: cuatro, los cuatro arbitrados, ninguno vivo

| Conflicto | Lentes | Arbitraje |
|---|---|---|
| Qué va primero: el contrato del Design Model o el camino del navegador | Técnica y código | Las tres lentes técnicas coinciden en el contrato primero —es la firma contra la que el Implementer escribe y un módulo escrito contra la firma de hoy se rehace— y `#F14` inmediatamente después, antes de la prueba de arquitectura, porque sin él UC-001 mide un 400. Se adopta ese orden y ninguna lente cede su posición |
| Quién posee la contradicción entre el plan y la entrega de UC-010 | Código y gestión | El Code Reviewer la registra como `Implementation Model#F10`; el Management Reviewer no la re-registra. El dueño de la corrección es el plan —Project Manager— con el Implementer eligiendo la salida, y la clave vive donde el Code Reviewer la puso |
| Que va primero: `Iteration Plan#F4` o la solicitud de sanción | Técnica y gestión | Coinciden: `#F4` antes de abrir la puerta, porque E1 es el criterio que la puerta evalúa y presentar la solicitud con tres filas ausentes repetiría lo que esta revisión registra |
| Si `Iteration Plan#F6` reabre `Risk List#F4`, ya cerrada | Gestión y gestión | No. `#F6` es el criterio E2 del plan y `#F4` era el tiempo verbal de la ficha de R009. Cerrada aquélla, el arnés sigue sin tener ítem que produzca dos de sus piezas: son defectos independientes sobre artefactos distintos |

#### Efectividad del evento, y su lectura

| Indicador | Valor | Lectura |
|---|---|---|
| Cobertura de artefactos | 14 de 14 — 100 % | Es la condición de entrada, no un logro: el hito no se decide sobre un subconjunto |
| Lentes convocadas y ejecutadas | 4 de 4, incluida la de código sobre el incremento | Ninguna disposición se apoya en una lente que no ejecutó; ninguna consta inactiva |
| Hallazgos abiertos por artefacto | Implementation Model 4, Iteration Plan 2, Use-Case Model 1, Design Model 1, Software Architecture Document 1, Change Request 1, Risk List 1, Test Evaluation Summary 1 | La concentración en el Implementation Model se sostiene: es el único artefacto que produce código y se revisa contra un diseño concreto. El Iteration Plan con dos Major es la novedad y su causa es única: el plan y la entrega se separaron y su criterio de salida conservó el diagnóstico viejo |
| Hallazgos cerrados en la iteración | 11 | Siete Major y cuatro Minor, cada cierre verificado por la lente que lo emitió contra el texto persistido o contra el árbol, nunca contra la prosa que anuncia la corrección |
| Tendencia frente a Elaboración It-2 | De 16 abiertos —9 Major y 7 Minor— a 12 —7 Major y 5 Minor— | Bajan los dos recuentos. La bajada no es del proceso de revisión sino del contrato: ADR-008 bajó al Design Model y con él se cerraron las dos claves que lo registraban. Lo que no baja es el hecho que decide la fase: cero escenarios de producto ejecutados, igual que en It-1 e It-2 |
| Densidad de defectos | No calculable | Se exige por página o por KLOC y ninguna de las dos cifras se ha medido en este hito. No se inventa |
| Eficiencia de eliminación de defectos | No calculable | Exige defectos hallados en prueba frente a defectos hallados en revisión, y la prueba no se ejecutó. Una tasa sobre cero ejecuciones es una ausencia, no un cero |
| Esfuerzo de rework | No calculable | Exige horas medidas, unidad que este sistema no produce. No se inventa |
| Reincidencia de la clase «tabla derivada que deja de coincidir con su dueño» | 6 apariciones en la fase —R011 y R013 | No es un defecto de un rol sino de práctica: cada tabla derivada se recompone de memoria al reescribir el documento vecino. Se eleva como riesgo de proceso, con las claves nombradas |

### Code Reviewer lens
<!-- review: Elaboration I3 -->

#### PR #1 — Prototipo arquitectónico E1

**Disposición:** `REQUEST_CHANGES` — revisión 6201777391. Build de la cabeza `a872fbc` en verde (run 47499987040), de modo que la revisión de calidad podía comenzar.

##### Conciliación del ledger de esta lente

Cuatro claves abiertas quedan cerradas en esta pasada, con la corrección verificada en el árbol de la cabeza.

| Clave | Criterio | Qué se verificó en el árbol |
|---|---|---|
| `Implementation Model#F5` | `untested-delivery` | `FiltroLdap` y `MapeoDeEntradas` se separaron del protocolo para poder ejercerse sin red. `DirectorioLdapTests` ejerce el escapado de `\`, `*`, `(` y `)` con la cadena de filtro exacta `(sAMAccountName=a\2ab\28c\29)`, los siete atributos pedidos frente a una lista fija, el atributo ausente devuelto ausente, el atributo en blanco también ausente, la entrada sin identificador descartada y las dos formas del filtro de búsqueda |
| `Implementation Model#F11` | `design-divergence` | `Fichajes.cshtml.cs` nombra solo `Portal.Contracts`, no queda `using Portal.Clockings` ni invocación a `ValidadorDeSecuencia` ni a `CalculadoraDePeriodo`, y el botón se selecciona con `Model.Dia.TipoDeBoton`. La contradicción del SAD está resuelta en la guía: el cálculo del botón es de COMP-004 y la página solo dibuja |
| `Implementation Model#F12` | `design-divergence` | `ValidateAudience = true` con `ValidAudience = configuracion.ClientId`, más `ValidateIssuer` y `ValidateLifetime`. `AudienciaDelTokenTests` lee las opciones que el manejador recibe y exige las tres. El comentario de clase ya no afirma una comprobación que el código desmiente |
| `Implementation Model#F13` | `contained-defect` | La guía de 4.9 enumera las siete claves del mapa con su significación, declara que ninguna tiene valor por defecto y advierte que configurar cinco deja el portal sin arrancar. Coincide con `MapaDeAtributosDeAd.Validar()` y con `appsettings.json` |

##### Hallazgos abiertos

```plantuml
@startuml
title Distribución de defectos por severidad y por zona del árbol — revisión de código Elaboration It-3
skinparam objectBackgroundColor #F7F9FB
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

package "Critical — 0" {
  class "ninguno" as C0 #E8F5E9 {
    ninguna decisión es del stakeholder
  }
}

package "Major — 2 abiertos, 4 cerrados en esta pasada" {
  class "F10 design-divergence" as M1 #FDECEA {
    Iteration Plan E13 vs árbol
    zona: plan / contrato de iteración
  }
  class "F14 untested-delivery" as M2 #FDECEA {
    POST por fetch sin antifalsificación
    zona: Portal.Web / Pages / Fichajes
  }
  class "F5 untested-delivery" as M5 #E8F5E9 {
    adaptador LDAP probado
    CERRADO
  }
  class "F11 design-divergence" as M11 #E8F5E9 {
    regla 1 cumplible
    CERRADO
  }
  class "F12 design-divergence" as M12 #E8F5E9 {
    audiencia del token
    CERRADO
  }
}

package "Minor — 1 abierto, 1 cerrado en esta pasada" {
  class "F15 contained-defect" as m1 #FFF6E2 {
    boton-primario sin selector
    zona: Portal.Web / wwwroot
  }
  class "F13 contained-defect" as m13 #E8F5E9 {
    siete atributos en 4.9
    CERRADO
  }
}

package "Fuera de esta lente" {
  class "F1 exit-criterion-unmet" as O1 {
    lente Reviewer, no se toca
  }
}

M1 -[hidden]- M2
M2 -[hidden]- M5
M5 -[hidden]- M11
M11 -[hidden]- M12
m1 -[hidden]- m13

note bottom of M2
  Zona del árbol donde se concentran
  los dos Major abiertos: la costura
  entre la página y el manejador, y la
  frontera entre lo que el plan declara
  y lo que el árbol entrega. Ninguna
  de las dos es una regla de negocio.
end note

note bottom of m1
  Misma clase que F2 cerró para el resto
  de las vistas: una clase CSS que nadie
  resuelve. Sobrevive en una sola página.
end note
@enduml
```

**`Implementation Model#F10` — Major, `design-divergence`. Persiste, y su corrección no es de código.** `ServicioDeDirectorio.AsignarCategoriaAsync` está completo y es correcto: exige nivel RRHH, resuelve la existencia del empleado contra el directorio antes de abrir la unidad de trabajo, escribe categoría y rastro en la misma transacción, y tiene pruebas propias. El defecto está en la frontera que lo declara. El criterio E13 del Iteration Plan dice «no hay implementación de UC-002 a UC-008 ni de UC-010» y la tabla «Construction baselined» asigna UC-010 a Construction It-1, mientras el árbol lo entrega. El plan reconoce el hecho en la sección «Lo que esta iteración NO hace» y lo registra como esta misma clave, pero no enmienda E13 ni la tabla: reconocer el incumplimiento no lo convierte en cumplimiento, y el ítem 8 del plan fino se había comprometido a «dejar un solo enunciado sobre si UC-010 existe en esta iteración». Un criterio de salida que el artefacto que lo enuncia sabe incumplido en el árbol que revisa no puede verificarse, porque el Tester dimensiona la prueba contra el plan y el plan y la entrega dicen cosas distintas.

**`Implementation Model#F14` — Major, `untested-delivery`. Nueva, y rompe el fichaje desde el navegador.** `Fichajes.cshtml` intercepta el envío, llama a `evento.preventDefault()` y hace el POST por `fetch` con un cuerpo que lleva solo `tipo`, `instantePulsado` y `clave`. Razor Pages valida la antifalsificación en todo POST y el testigo solo viaja dentro del formulario que el script neutraliza, así que el manejador responde 400; `enviar` devuelve `r.ok` falso, la página entra en `reintentar` y repite el mismo 400 durante cinco minutos para acabar mostrando «No se pudo registrar el fichaje. Comuníqueselo a RRHH». Es el desenlace que CON-022 reserva a un corte de red, aplicado a un fichaje que el servidor nunca llegó a mirar, y deja UC-001 y AC-005 fuera del alcance del navegador. La consecuencia sobre la cobertura es la misma que sobre el producto: «ReintentoDeFichajeTests» ejerce `IEnviadorDeFichaje` con `EnviadorQueCorta` y nunca atraviesa el manejador, de modo que la costura que se prueba no es la que existe en producción.

**`Implementation Model#F15` — Minor, `contained-defect`.** `Correccion.cshtml` declara `class="boton-primario"` y `portal.css` no define ese selector: define `.btn`, `.btn-primary`, `.btn-ghost`, `.btn-in` y `.btn-out`. El botón de la corrección de RRHH cae en el estilo nativo del navegador y pierde el `min-height: 40px` que SS-U-15 declara y el color de marca que CON-019 hace obligatorio. Es la misma clase de defecto que F2 cerró para el resto de las vistas, sobrevivida en una sola página.

##### Observaciones

**El defecto cerrado `F12` tenía un gemelo, y esta pasada lo busca y no lo encuentra.** La escalada que CR #4 cerró por la cabecera reapareció por la audiencia del token; se ha comprobado que no queda una tercera vía: el nivel se deriva únicamente del claim de grupos del principal validado, la comparación del nombre de grupo es `Ordinal` y el fixture de variantes de capitalización, espacios y un carácter de más no eleva el nivel.

**La rama de la entrega que más riesgo corre no es la que más prueba tiene.** Los siete módulos de dominio tienen prueba de caja negra y de caja blanca por separado; el punto donde el mecanismo se convierte en algo que un empleado usa —el `fetch` de la página contra su manejador— no tenía ninguna, y es exactamente donde F14 aparece. No es una falta de cobertura por volumen: es una costura elegida al revés, y conviene que la iteración siguiente la cubra como propiedad y no como caso.

**El hallazgo `Implementation Model#F1` de la lente técnica no se toca desde aquí.** Sigue abierto, es de otra lente, y mientras conste en `CHANGES_REQUESTED` esta no aprueba por encima de él: las dos lentes revisan bajo una sola identidad de SCM y el último veredicto gana. El veredicto que se emite restablece los bloqueantes propios y no borra los ajenos.

## Resolutions and Actions
### Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Reconciliación del ledger de esta lente: cuatro claves cerradas, tres re-registradas bajo su propia clave, tres nuevas.** Ninguna clave de esta lente queda sin disposición y ninguna se ha cerrado por lectura del código: cada cierre cita el texto persistido del artefacto que la corrección tocaba.

| Clave | Severidad | Disposición | Qué la cierra |
|---|---|---|---|
| `Vision#F1` | Minor | **Resuelta** | Document Control en «Baseline de Elaboración iteración 3», hito destino «LCA — no alcanzado», y el campo de alcance declara la ausencia de cambio de contenido en una línea |
| `Design Model#F2` | Major | **Resuelta** | `DiaPresentable` en `Portal.Contracts` con los tres miembros del botón; las tres lecturas de `INT-002` lo devuelven; `CLS-001.Dias` es `IReadOnlyList<DiaPresentable>`; `DiaDeFichaje` es intermedio privado |
| `Design Model#F3` | Major | **Resuelta** | `CLS-028.ElementoAfectado : string` en el diagrama de `Portal.Audit`, coherente con `varchar(128)`; la frase que difería la corrección retirada |
| `Iteration Plan#F3` | Minor | **Resuelta** | E9 nombra la propiedad y el alcance de la consulta sobre cada elemento que declara aristas; el ítem 3 se amplió a las aristas de interfaz y a las de `COMP-004` |
| `Use-Case Model#F3` | Major | **Persiste, re-registrada** | Diecisiete aristas en sospecha, cuatro familias; el ítem 3 del plan no se ha ejecutado |
| `Software Architecture Document#F7` | Minor | **Persiste, re-registrada** | Dos tablas de riesgo vigentes consecutivas —diez y once filas— con la condición de cierre entre las dos |
| `Implementation Model#F1` | Major | **Persiste, re-registrada** | PR #1 en CHANGES_REQUESTED, sin fusión; el verde de `iteration/E1` no es evidencia por el `exit 0` de cero proyectos; Issue #16 bloquea la etiqueta |
| `Design Model#F4` | Major | **Nueva** | `INT-003` nombra `Noticia` de `Portal.News` desde `Portal.Contracts`: la hoja del grafo depende de un módulo de dominio y E7 no puede cumplirse |
| `Iteration Plan#F4` | Major | **Nueva** | La CR #15, `Implementation Model#F14` y `#F15` sin fila en «Atiende», y un recuento de dieciséis claves sobre trece filas |
| `Change Request#F1` | Minor | **Nueva** | Dos bloques de cierre consecutivos, de siete y de ocho CR, sobre una cabecera y una tabla de ocho |

**Lo que esta lente no ha cerrado y por qué no lo cierra.** `Implementation Model#F14` y `#F15` las abrió la lente de código en su revisión de PR #1 de esta misma pasada y su cierre es suyo; aquí constan como hechos del árbol que afectan a la sanción, no como claves que esta lente pueda cerrar. `Test Evaluation Summary#F2`, `Risk List#F4`, `Use-Case Model#F1` de la lente de negocio e `Implementation Model#F10` pertenecen a sus lentes respectivas.

#### Las cuatro correcciones verificadas, y contra qué se verificaron

Cada cierre se comprobó contra el texto que el artefacto tiene hoy persistido, no contra la descripción de su propia corrección —la regla que el Code Reviewer aplicó a `#F5` y a `#F12` en esta misma iteración y que esta lente aplica a los cuatro suyos—.

| Clave | Se leyó | Y se comprobó |
|---|---|---|
| `Vision#F1` | La sección `Document Control` entera | Que los tres campos apuntan al hito que esta revisión evalúa y a la iteración en curso, y que el recuento de requisitos no se repite fuera de su sección de cobertura |
| `Design Model#F2` | Las secciones de interfaces, el mapa de paquetes y `Portal.Clockings` | Que ninguna de las tres lecturas de `INT-002` nombra `DiaDeFichaje`, que `DiaPresentable` no nombra ningún tipo de `Portal.Clockings`, y que `CLS-001` selecciona el botón leyendo un campo |
| `Design Model#F3` | El diagrama de `Portal.Audit`, el mapeo objeto-relacional y la tabla de restricciones | Que la clase y la columna dicen lo mismo, que no queda la frase que difería la corrección, y que `CLS-029` y su columna `uuid` siguen siendo coherentes |
| `Iteration Plan#F3` | Los criterios de salida E1 a E16 y el plan fino | Que E9 nombra la propiedad, que el alcance de la consulta se ancla a la tabla de traza del Design Model y no a una lista escrita en el plan, y que el ítem 3 cubre las aristas de interfaz |

#### Defectos que esta pasada no cierra, y el orden en que se cierran

El orden no es una preferencia: cada paso es condición de entrada del siguiente y ninguno se puede saltar sin dejar una observación sin significado.

1. **El contrato antes que el código.** `Design Model#F4` decide la forma de las firmas contra las que el Implementer escribe. Un módulo escrito contra la firma de hoy se rehace, que es el coste que este proyecto ya pagó dos veces.
2. **La frontera de identidad antes que cualquier observación sobre las rutas auditadas.** Ya cerrada en el árbol por `#F12` y su cierre se mantiene verificado: la audiencia se valida y el caso negativo se ejerce.
3. **El camino del navegador antes que la prueba de arquitectura.** `Implementation Model#F14` impide que la pulsación llegue al servidor; sin él, el escenario de UC-001 mide un 400 y no un fichaje.
4. **El plan antes de la solicitud de sanción.** `Iteration Plan#F4` se corrige antes de abrir la puerta, porque E1 es el criterio que la puerta evalúa.
5. **La traza cuando el contrato esté decidido.** `Use-Case Model#F3` no se puede confirmar contra un contrato que aún cambia: las diecisiete aristas se contrastan cuando la frontera de noticias esté resuelta.
6. **La fusión y la ejecución, que no se sustituyen por nada.** `Implementation Model#F1` se cierra fusionando y ejecutando la prueba, nunca por una declaración de bloqueo ni por lectura del código.

Los tres Minor —`Software Architecture Document#F7`, `Change Request#F1` y `Implementation Model#F15`— no entran en el orden porque no lo condicionan: se corrigen en el turno de su dueño y ninguna acción de las seis depende de ellos. Los tres son, sin embargo, la misma clase de defecto y conviene tratarlos juntos: un documento con dos versiones consecutivas de su propio cuadro. Es la sexta aparición de R013 en la fase y el criterio E16 del plan fino es su comprobación de cierre.

### Business Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

`[PLAN] artifacts × prior BR findings with resolution==null: Use-Case Model: [3]. TOTAL: 1.`
`[PROGRESS] artifact=Use-Case Model (1/1), finding index=3 (1/1 total), decision=Resolved.`
`[EXIT] S_RECONCILE complete: closed=1, deferred=0, rejected=0, left-open=0. Total: 1 of 1.`

#### Conciliación de la clave previa de esta lente

| Clave | Severidad | Disposición | Qué se verificó contra el contenido persistido de hoy |
|---|---|---|---|
| `Use-Case Model#F1` | Minor | **Resuelta** | La columna «Volatilidad» de `Use-Case Survey`, releída en el artefacto y no en la prosa que anuncia el cambio. UC-002 dice «el catálogo es un conjunto cerrado de cuatro valores que fija el diseño a medida (CON-019) y cierra SS-F-09; un quinto valor es un cambio de alcance decidido por el stakeholder. Lo que varía entre clientes es cuáles son sus valores, no quién puede ampliarlo». UC-005 dice «el catálogo de categorías y el conjunto de campos del formulario los fija el diseño a medida (CON-019) y no la regla de publicación; el catálogo está cerrado por SS-F-09 y un quinto valor es un cambio de alcance». Las dos citan SS-F-09 y CON-019, y la frase que atribuía a RRHH o al diseño la facultad de ampliar el catálogo ha desaparecido |

**Por qué esta clave se cierra releyendo la celda y no la prosa.** El defecto no vivía en una afirmación general sino en una justificación concreta que el Designer lee para decidir qué mantener separable. Un párrafo que anunciara la corrección sin haber cambiado las dos celdas habría dejado el defecto intacto y el hallazgo abierto; por eso la verificación se hizo sobre el texto de las dos filas. La nota que acompaña la tabla confirma además la corrección desde el propio documento: «UC-002 y UC-005 no justifican su nivel con una ampliación del catálogo». La regla que la fila contradecía —SS-F-09, «conjunto cerrado», con el quinto valor declarado como cambio de alcance del stakeholder— se leyó en su sección persistida y sostiene hoy exactamente lo que las dos filas dicen.

**Ninguna clave de esta lente queda abierta.** La lente ha emitido dos claves en la fase —`Development Case#F1` en Inception, cerrada entonces, y `Use-Case Model#F1` en Elaboración It-2— y ninguna tiene hoy `resolution == null`. Esta pasada no emite clave nueva.

**Las claves abiertas de otras lentes sobre los mismos artefactos no se tocan.** `Use-Case Model#F3`, `Design Model#F4`, `Iteration Plan#F4`, `Implementation Model#F1` y las tres Minor de documento son de sus lentes y constan con su dueño y su condición. La invariante de cierre es de propiedad: sólo la lente que emitió un hallazgo puede cerrarlo.

#### Acciones que esta lente ordena

**Ninguna.** Esta lente no deja trabajo abierto para la iteración siguiente.

#### Puente de derivación: lo que la disciplina de negocio debía entregar y lo que la disciplina de requisitos tiene hoy

Con Business Modeling inactiva, el puente se ejerce directamente sobre el modelo de sistema. Es la comprobación que el hito exige y la que justifica la inactividad desde el punto de vista del consumidor.

| Propiedad que el puente debe sostener | Verificado hoy | Evidencia |
|---|---|---|
| Todo requisito declarado alcanza un elemento que lo realiza | Sí | 12 `FR-NNN` refinados por 10 `UC-NNN`, uno por proceso declarado; 3 `NFR-NNN` como restricciones incluidas desde cada caso de uso |
| Ningún requisito declarado queda huérfano | Sí | Doce de doce con arista `Refines` en la tabla de traza del Use-Case Model |
| Ningún caso de uso sin origen declarado | Sí | Los diez citan al menos un `FR-NNN` presente en el alcance |
| Los dos derivados están confirmados y no tratados como pendientes | Sí | FR-011 y FR-012 confirmados por el stakeholder; ningún artefacto pide confirmarlos otra vez |
| Ningún mecanismo transversal convertido en caso de uso | Sí | Autenticación y los dos niveles de permiso viven en la Supplementary Specification con `<<include>>` (SS-F-01 a SS-F-03, SS-F-15); FR-011 y FR-012 son comportamiento de UC-001, UC-002 y UC-003 |
| Toda regla de negocio declarada tiene lectura implementable | Sí | NFR-003 y CON-021 quedan resueltas en SS-F-08 y SS-R-05, con la distinción entre las dos formas de auditoría y el instante sellado por el cliente |

**Gaps de puente que la disciplina de requisitos deba cerrar antes de derivar: ninguno desde esta lente.** El hueco que existe en el hito no es de derivación ni de negocio: son `Use-Case Model#F3` de la lente técnica —diecisiete aristas `Realizes` en sospecha tras el cambio de contrato— y los Major del Design Model y del Implementation Model, y su cierre es trabajo del System Analyst, del Designer y del Implementer sobre la traza, el contrato y el árbol, no una decisión de negocio. Esta lente los deja donde están, con su dueño.

#### Veredicto de esta lente

**Aprobado sin condiciones desde la lente de negocio.** Los cinco artefactos del alcance de esta revisión pasan los cinco criterios, no queda ningún hallazgo de esta lente abierto y el puente de derivación no tiene hueco que la disciplina de negocio deba cerrar. Business Modeling permanece correctamente INACTIVA.

**Lo que este veredicto no dice.** No declara el hito LCA: la sanción es del Review Coordinator y el criterio que decide la fase —la arquitectura ejecutándose contra los sustitutos— es ajeno a esta lente y hoy no se cumple. Un artefacto limpio desde la lente de negocio no compensa un criterio de fase incumplido, y esta lente no lo presenta como si lo hiciera.

#### Lo que esta lente no pide

- **No pide reabrir la clasificación §4.** Está registrada, reevaluada al abrir la fase contra los hechos del alcance, y esta revisión la confirma comprobando quién consume cada familia que la disciplina produciría, no aceptando la tabla.
- **No pide producir el Glossary.** Su disparador §5.2 no se cumple y su reevaluación está ejecutada contra los tres términos que el compromiso obligaba a mirar.
- **No pide crear la familia `BR-NNN`.** Las reglas de negocio del proyecto viven en la Supplementary Specification con identificador, origen, adjunción y condición verificable. Crear una segunda familia ahora duplicaría reglas existentes y daría dos identificadores al mismo invariante, que es el defecto contrario al que esta lente persigue.
- **No abre ninguna Change Request.** No hay defecto de negocio que corregir y el ledger no tiene trabajo que recibir de aquí.
- **No emite `REQUIRES_USER_INPUT`.** Ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos queda abierta desde esta lente. La pregunta fuera de ciclo sobre el día sin salida sigue fuera por decisión del stakeholder y esta lente no la reabre.
- **No recorta ni aplaza alcance** para que el hito cierre: es la condición que la aceptación de riesgos de STK-001 y CON-009 prohíben al equipo.

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Conciliación de las claves previas de esta lente

`[PLAN] artifacts × prior MR findings with resolution==null: Risk List: [4], Iteration Plan: [7]. TOTAL: 2.`
`[PROGRESS] artifact=Risk List (1/2), finding index=4 (1/2 total), decision=Resolved.`
`[PROGRESS] artifact=Iteration Plan (2/2), finding index=7 (2/2 total), decision=Resolved.`
`[EXIT] S_RECONCILE complete: closed=2, deferred=0, rejected=0, left-open=0. Total: 2 of 2.`

| Clave | Sev. | Decisión | Qué se verificó contra el contenido persistido |
|---|---|---|---|
| `Risk List#F4` | Minor | **Resolved** | La ficha de R009 se titula «DISPARO OBSERVADO DOS VECES», enuncia los dos hechos con su cita —It-1 sin proyecto bajo `tests/` ni ejecución de CI en la rama de integración; It-2 con las tres piezas ausentes en el Test Evaluation Summary y la prueba declarada bloqueada—, afirma que «la evitación no se produjo en ninguna de las dos» y describe la evitación de la iteración que corre por su resultado. La regla de reescritura de toda ficha con disparo observado consta en Document Control, y el barrido alcanzó R008, R010, R011, R012 y R013 |
| `Iteration Plan#F5` | Major | **Resolved** | El ítem 6 ejecuta CR #10 —solo el grupo exacto eleva el nivel, con el fixture `ID-05` de `TC-060`— y CR #11 —la corrección resuelve el identificador contra el directorio antes de abrir la transacción—, dependiente del ítem 5 y previo al escenario de UC-009; la tabla del ledger les da fila propia. E1 nombra los dos registros y deja de contar una cifra. Ningún ítem existente cambió de dueño |

La verificación se hizo sobre el texto persistido y no sobre la prosa que anuncia la corrección, que es la regla que las otras lentes aplicaron a sus propios cierres en esta misma pasada.

#### Lo que el stakeholder respondió en esta revisión

| Pregunta | Respuesta | Qué queda registrado |
|---|---|---|
| ¿Aceptas el Iteration Plan de esta iteración —su alcance, su plan fino de quince ítems con el contrato del Design Model antes que el código, y el reparto de 22 roles de agente sin recurso humano del equipo más allá del gate CON-015 y de esta sanción? | **Yes** | **Stakeholder confirmation: CONFIRMED** — el plan de Elaboración iteración 3 queda aceptado en su alcance y en su reparto de agentes |
| Revisión del hito LCA, veredicto No-Go, los seis criterios con su estado y los defectos abiertos enunciados dentro de la pregunta: ¿sancionas avanzar más allá del hito de Arquitectura del Ciclo de Vida? | **No** | **Stakeholder sanction: REFUSED** — la fase no avanza a Construction. La negativa se dio con el veredicto y el recuento de defectos dentro de la pregunta |
| Algo que el equipo deba saber | «dije de cerrar los major findings luego de corregirlos sin eso no avanzamos lo dije en la iteración pasada esta ve no vamos a construcción con ningún findings abierto si necesitas de mi me lanzas un cuestionario ok» | **Orden registrada en sus palabras:** corregir los Major y cerrarlos; no se avanza a Construction con ningún hallazgo abierto. Y la vía para consultarle queda fijada: se le lanza un cuestionario |

**Stakeholder confirmation: CONFIRMED** — el plan de esta iteración queda aceptado.

**Stakeholder sanction: REFUSED** — el hito LCA no se sanciona y la fase no avanza a Construction.

**Qué abarca la orden, y qué no se le añade.** Abarca los Major abiertos del hito, cada uno con el rol dueño que su fila nombra, y su condición de avance es que estén corregidos y cerrados. La orden no enuncia severidad distinta de los Major ni fija un orden entre ellos, así que este bloque no le atribuye ninguna de las dos cosas: ordena el trabajo por dependencia técnica, que es lo que el propio plan hace, y no convierte la orden en una prioridad que el stakeholder no dio. Tampoco enuncia un tope de gasto, de modo que la cifra de tokens sigue rigiéndose por CON-009 y no se recorta alcance para caber en una estimación.

#### Cuadro de salud del proyecto en este hito

```plantuml
@startuml
title Cuadro de salud del proyecto en el hito LCA - Elaboracion iteracion 3 - cuatro ejes
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "ALCANCE - verde" {
  class "Scope" as S {
    estado : VERDE
    lineas_de_alcance_movidas : cero en seis iteraciones
    requisitos_sin_realizar : ninguno, doce de doce con arista
    derivados : FR-011 y FR-012 confirmados
  }
}

package "CALENDARIO - rojo" {
  class "Schedule" as S2 {
    estado : ROJO
    fase : Elaboration consume su tercera iteracion
    roadmap : diez iteraciones, It-3 no planificada
    criterio_de_la_fase : no alcanzado por tercera vez
  }
}

package "COSTE - ambar, juzgado por el stakeholder" {
  class "Cost" as C {
    estado : AMBAR
    it1 : 96 735 222 tokens
    it2 : 100 234 443 tokens, error del 4 por ciento
    regla : CON-009 prohibe al equipo fijar un tope
  }
}

package "CALIDAD - rojo" {
  class "Quality" as Q {
    estado : ROJO
    escenarios_de_producto : cero
    criterios_verificados : cero de cinco
    major_abiertos : siete
    minor_abiertos : cuatro
    tasa_de_exito : no se reporta, no hubo ejecucion
  }
}

package "LAS DOS CAUSAS, Y NO SON LA MISMA" {
  class "Causa 1 - la cadena se detiene en la fusion" as K1 {
    evidencia : arbol sin el incremento
    efecto : la prueba no tiene que ejecutar
  }
  class "Causa 2 - el criterio de salida conserva el diagnostico viejo" as K2 {
    evidencia : E2 exige el orden que la fase ya refuto
    efecto : E2 se puede declarar cumplido sin fusion
  }
}

S --> Q : el verde no compensa los dos rojos
S2 --> Q
C --> Q : el coste no se uso para recortar
K1 --> Q
K2 --> Q

note bottom of S
  Cero lineas de FR NFR CON AC o BG movidas en seis
  iteraciones, y ninguna compra de progreso con alcance
  que el stakeholder no declaro.
end note

note bottom of K2
  Es el defecto nuevo de esta lente y la razon por la que
  la cuarta iteracion puede volver a fallar igual: un
  criterio que comprueba el orden equivocado se cumple sin
  que el arbol se integre.
end note
@enduml
```

**Tres ejes y no uno.** El alcance está en verde y no es un consuelo menor: cero líneas movidas en seis iteraciones, doce requisitos declarados con elemento que los realiza, los dos derivados confirmados y ningún alcance añadido por el equipo. El calendario y la calidad están en rojo por la misma causa, y el coste está en ámbar con el juicio del stakeholder ya emitido dos veces. Un proyecto que puntúa verde en el eje que nadie discute y rojo en los dos que definen la fase no es un proyecto verde: Elaboration consume una tercera iteración que su roadmap no tenía, y las dos anteriores se detuvieron en el mismo eslabón.

#### El veredicto de esta lente

**No-Go.** El criterio que define Elaboration —la arquitectura ejecutándose contra los sustitutos y sosteniendo los tres casos de uso arquitectónicamente significativos— no se cumple, y el hecho que lo decide no es documental: cero escenarios de producto ejercidos, con el proyecto de prueba escrito en el incremento y ausente de la rama que el hito mira. Una arquitectura que se describe y no se ejecuta es una propuesta, y la diferencia entre las dos es el propósito entero de la fase.

Lo que este veredicto no hace: no lo suaviza a «Go condicional» por presión de calendario, porque el roadmap declara diez iteraciones y Elaboration It-3 es la última de la fase, y ésa es precisamente la tentación que la puerta existe para resistir. No declara el hito —el veredicto consolidado es del ReviewCoordinator y éste es el de una lente. Y no registra como defecto la ausencia de una aceptación: la conformidad del plan y la sanción del avance se han obtenido preguntando, y sus respuestas son el registro.

#### Acciones de cierre que esta lente ordena

Ordenadas por dependencia técnica y no por severidad, porque cada paso es condición de entrada del siguiente.

| Orden | Clave | Sev. | Dueño | Qué la cierra — verificación, no promesa |
|---|---|---|---|---|
| 1 | `Design Model#F4` | Major | Software Architect · Designer | La frontera de `INT-003` resuelta en el SAD y bajada al Design Model en el mismo turno: ninguna firma de `Portal.Contracts` nombra un tipo de un módulo de dominio. Primero porque es el contrato que se compila |
| 2 | `Iteration Plan#F6` — de esta lente | Major | Project Manager | E2 reescrito sobre su resultado —la rama de integración fusionada con una ejecución que ejecuta la prueba y alcanza los módulos del producto— y las dos piezas sin ítem con dueño en el tramo 3 |
| 3 | `Implementation Model#F14` y CR #15 | Major | Implementer | El cuerpo del `fetch` incluye `__RequestVerificationToken` y una prueba atraviesa el manejador real con y sin testigo: 200 y marca en la rama A, 400 sin marca en la B. Antes que la prueba de arquitectura, porque sin él el escenario de UC-001 mide un 400 |
| 4 | `Implementation Model#F10` | Major | Project Manager · Implementer | E13 y la tabla «Construction baselined» dicen lo mismo que el árbol sobre si UC-010 existe en esta iteración |
| 5 | `Iteration Plan#F4` | Major | Project Manager | La CR #15 y `#F14` y `#F15` con fila en «Atiende», y el recuento reescrito como propiedad contada contra los dos registros. Antes de la solicitud de sanción, porque E1 es el criterio que la puerta evalúa |
| 6 | `Implementation Model#F1` y CR #3 | Major | Integrator · Code Reviewer | PR #1 a `APPROVED`, fusionado, con la CI de la rama registrada sobre un árbol que contiene el incremento y la etiqueta de línea base escrita |
| 7 | `Use-Case Model#F3` | Major | System Analyst | Las diecisiete aristas confirmadas contra el contrato ya decidido, con la retirada del marcador comprobada en el grafo |
| 8 | LCA-1 y LCA-2 | Criterio de hito | Tester · Test Manager | La prueba de arquitectura **ejecutada** con UC-001, UC-003 y UC-009 recorriendo su camino completo y las cuatro propiedades de AC-005 medidas por separado; R001, R004 y R005 ejercidos con la causa aceptada y sin declararlos retirados |
| 9 | `Risk List#F5`, `Software Architecture Document#F7`, `Change Request#F1`, `Implementation Model#F15` | Minor | Project Manager · Software Architect · Change Control Manager · Implementer | Cada uno con la condición que su propia clave escribe. No retienen la puerta |

**Por qué el orden 1 a 5 va antes de volver a solicitar la sanción.** La orden vigente del stakeholder es no avanzar con ningún hallazgo abierto. Una solicitud presentada con siete Major abiertos repetiría lo que esta revisión registra, y una prueba ejecutada sobre un árbol sin integrar volvería a declararse bloqueada por cuarta vez.

**El criterio que decide la próxima revisión, y que hoy no se cumple.** No es un hallazgo documental: es que la prueba de arquitectura se ejecute y su resultado conste. Si vuelve a no ejecutarse, el remedio sigue siendo otra iteración y no un alcance recortado ni un hito declarado con la prueba bloqueada, que es la sustitución que `SS-R-09` prohíbe y que el Test Evaluation Summary de esta iteración se negó a hacer.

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
<!-- review: Elaboration I3 -->

Las acciones de cierre de esta lente, en orden, con dueño y condición de cierre verificable. Ninguna toca alcance declarado: cero líneas de FR, NFR, CON, AC o BG se mueven.

| # | Acción | Dueño | Cierra | Condición de cierre |
|---|---|---|---|---|
| 1 | Enmendar el Iteration Plan: E13 exceptúa UC-010 con su motivo —CR #7, aprobada por la CCB, toca exactamente esa operación y retirarla la dejaría sin corregir— y su fila pasa de «Construction baselined» a «adelantado en Elaboration It-3». Si se prefiere la otra salida, retirar UC-010 de la entrega y dejarlo en Construction It-1 | Project Manager · Implementer | `Implementation Model#F10` | E13 y el árbol dicen lo mismo sobre si UC-010 existe en esta iteración |
| 2 | Añadir `__RequestVerificationToken` al cuerpo del `fetch` de `Fichajes.cshtml`, leído del campo oculto que el FormTagHelper ya emite | Implementer | `Implementation Model#F14` | El POST por `fetch` responde 200 y crea la marca |
| 3 | Añadir la prueba que atraviesa el manejador real de la página de fichaje con y sin testigo: 200 y marca creada en el primero, 400 en el segundo | Implementer | `Implementation Model#F14` | La prueba existe, se ejecuta en la CI y mide la costura que existe en producción |
| 4 | Cambiar `class="boton-primario"` por `class="btn btn-primary"` en `Correccion.cshtml` | Implementer | `Implementation Model#F15` | El botón resuelve el `min-height: 40px` y el color de marca de la hoja |
| 5 | Añadir a la lista de comprobaciones de la revisión que toda clase usada en un `.cshtml` existe como selector en `portal.css` o se declara inerte con su razón | Implementer | `Implementation Model#F15` (prevención) | La comprobación consta en la guía de contribución |
| 6 | Volver a revisar PR #1 con las acciones 1 a 4 ejecutadas y llevarlo a `APPROVED` | Code Reviewer | `Implementation Model#F1` de la lente técnica · `Implementation Model#F10` · `Implementation Model#F14` | Revisión emitida con estado `APPROVED` y cero Major propios abiertos |

**El orden importa y no es el de severidad.** Las acciones 2 y 3 van antes que la 1 aunque las dos sean Major, porque F14 impide que el incremento de la fase se demuestre desde el navegador y ninguna otra cosa de esta iteración importa mientras UC-001 no llegue al servidor. La acción 1 es de contenido del plan y su dueño natural es el Project Manager, con el Implementer eligiendo la salida: es corrección de un criterio, no de una línea de código.

**Lo que la acción 4 no puede llevarse por delante.** Ninguna de estas acciones reabre `Implementation Model#F5`, `#F11`, `#F12` ni `#F13`: las cuatro están cerradas con evidencia en el árbol y volver a tocarlas es retrabajo. La acción 3 añade una prueba; no retira ninguna de las que ya pasan.

**Lo que esta lente no cierra y no es suyo.** El defecto de ejecución de la CI sin proyecto de prueba lo posee el Integrator bajo CR #3; la ejecución de la prueba de arquitectura es del Tester; la etiqueta de línea base es del Configuration Manager. La revisión de código es una puerta y no el cierre de la iteración.

## Disposition
### Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Disposición de esta lente: NO CONFORME para la puerta de LCA.** Cuatro Major propios y dos Minor propios abiertos, ninguno Critical. El hito no se sanciona desde esta lente, y la razón no está en la cuenta de hallazgos: está en que el criterio que define Elaboration —la arquitectura ejecutándose y sosteniendo los casos de uso significativos— no tiene todavía un hecho que lo sostenga. Tres iteraciones han producido corrección de artefactos y ninguna ha producido la ejecución.

```plantuml
@startuml
title Disposicion de la lente tecnica en la puerta de LCA - Elaboracion iteracion 3

skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

[*] --> Revision
state "Revision de los doce artefactos\ny del estado del SCM" as Revision
state "Conciliacion del ledger propio\n7 abiertas: 4 cerradas, 3 persisten" as Recon
state "Deteccion\n3 defectos nuevos" as Deteccion
state "Veredicto de la lente\n6 abiertos: 4 Major y 2 Minor" as Veredicto
state "NO CONFORME\nel criterio de la fase no tiene hecho" as NoConf
state "PR #1\nCHANGES_REQUESTED restablecido" as PR

Revision --> Recon : las 7 claves de la pasada anterior
Recon --> Deteccion : leidas las secciones que las claves nombran
Deteccion --> Veredicto : contados contra los 12 artefactos
Veredicto --> NoConf : ningun Critical que escalar
Veredicto --> PR : el veredicto se emite donde vive la entrega
NoConf --> [*]
PR --> [*]

note right of NoConf
  Cuatro condiciones fallan a la vez y cada
  una basta: cero escenarios de producto
  ejercidos, los Major de contrato en pie,
  una CR priority:high sin item, y el
  incremento sin fusion en la rama que se
  construye.
end note

note bottom of PR
  Aprobar por encima del CHANGES_REQUESTED
  borraria el bloqueante de la lente de
  codigo: una sola identidad de SCM, el
  ultimo veredicto gana.
end note
@enduml
```

#### Veredicto por artefacto

| Artefacto | Veredicto de esta lente | Lo que lo sostiene |
|---|---|---|
| Use-Case Model | **Rechazado con cambios** | Un Major propio: diecisiete aristas `Realizes` en sospecha, cuatro familias, ninguna cubierta por la tabla de trazabilidad del documento |
| Design Model | **Rechazado con cambios** | Un Major propio: `INT-003` nombra `Noticia` de `Portal.News` desde la hoja del grafo. Las dos claves de la pasada anterior están cerradas y verificadas |
| Iteration Plan | **Rechazado con cambios** | Un Major propio: la CR #15 y dos claves de esta pasada sin fila, sobre un recuento que no coincide con sus filas. `#F3` cerrada |
| Implementation Model | **Rechazado con cambios** | Un Major propio: el incremento sin integrar y sin prueba ejecutada. La lente de código mantiene además tres claves sobre el mismo artefacto, y dos de ellas son condición de esta |
| Software Architecture Document | **Aprobado con cambios** | Un Minor propio: dos tablas de riesgo vigentes consecutivas. El contenido de decisión está completo y `#F7` se corrige en el turno de su dueño |
| Change Request | **Aprobado con cambios** | Un Minor propio: dos bloques de cierre consecutivos, de siete y de ocho CR. La tabla de trabajo y su frontera con el ledger de hallazgos están bien |
| Vision | **Aprobado** | `#F1` cerrada en esta pasada; sin defecto pendiente de esta lente |
| Supplementary Specification | **Aprobado** | Sin defecto de esta lente: nueve categorías FURPS+ y toda ausencia declarada |
| Risk List | **Aprobado** | Sin defecto de esta lente: banda como producto, disparo observado anotado, trece fichas |
| Test Case | **Aprobado** | Sin defecto de esta lente: los cinco criterios de aceptación con arista `Tests` |
| Test Evaluation Summary | **Aprobado con cambios** | Sin defecto de esta lente, y su veredicto de bloqueo es correcto: declara la ausencia en lugar de rellenarla |
| Development Case | **Aprobado** | Sin defecto de esta lente: seis disparadores reevaluados contra los artefactos persistidos |

Ningún artefacto del inventario queda sin veredicto y ninguno se aprueba por omisión: los seis artefactos limpios constan con la declaración de que esta lente no les encuentra defecto, que es distinto de no haberlos leído.

#### Lo que falta para que esta lente diga conforme

La lista es corta y no toca una línea de alcance declarado. Lo que la separa de la conformidad es trabajo de corrección e integración dentro de lo ya declarado.

| # | Acción | Dueño | Condición de cierre |
|---|---|---|---|
| 1 | Decidir la frontera de `INT-003` en el SAD y bajarla al Design Model, con ítem en el plan fino | Software Architect · Designer · Project Manager | La hoja del grafo no nombra ningún tipo de dominio; `NoticiasPageModel` no nombra `Portal.News`; E7 verificable sobre el grafo |
| 2 | Añadir al plan la CR #15 y las claves de código de esta pasada, y sustituir el recuento por la propiedad contada contra los dos registros | Project Manager | Ninguna clave del Review Record ni CR abierta sin fila en «Atiende», contadas en el momento de persistir |
| 3 | Enviar el testigo de antifalsificación en el POST del fichaje y probar el manejador real con y sin él | Implementer | 200 y una marca con testigo; 400 y ninguna sin él; la prueba en la CI |
| 4 | Un solo enunciado sobre UC-010: retirarlo de la entrega o exceptuarlo en E13 y en la tabla de Construction | Code Reviewer · Project Manager | E13 y el árbol dicen lo mismo |
| 5 | Alinear el flujo de CI de `iteration/E1` con la versión corregida de `main` y fusionar PR #1 con la CI ejecutada sobre el árbol que contiene el trabajo | Integrator | La rama de integración registra una ejecución cuya prueba se ha ejecutado de verdad |
| 6 | Ejecutar la prueba de arquitectura y sustituir el bloqueo del Test Evaluation Summary por un resultado | Tester · Test Manager | UC-001, UC-003 y UC-009 recorriendo su camino; las cuatro propiedades de AC-005 medidas por separado |
| 7 | Confirmar las diecisiete aristas contra los contratos ya decididos y comprobar la retirada del marcador en el grafo | System Analyst | `model_query_traces` sobre los seis elementos sin marca de sospecha |
| 8 | Retirar la tabla de riesgo duplicada del SAD, el bloque de siete del Change Request y el selector inexistente de `Correccion.cshtml` | Software Architect · Change Control Manager · Implementer | Un solo cuadro por documento, contado contra su registro; toda clase de un `.cshtml` es un selector de la hoja |

**Ninguna de las ocho acciones mueve un requisito, una restricción ni un criterio de aceptación.** `FR-001` a `FR-012`, `NFR-001` a `NFR-003`, las 23 restricciones y los cinco criterios siguen siendo exactamente los declarados. Lo que falta es corrección de contenido y ejecución, y la condición de la concesión de riesgos de `STK-001` —que el tratamiento nunca recorte ni aplace alcance declarado— se cumple sin excepción.

#### Por qué este hito no se sanciona aunque el ledger se cierre

Cerrar los defectos es necesario y no es suficiente. El criterio que define Elaboration no se cumple porque el hecho no existe: cero escenarios de producto ejercidos en tres iteraciones, y el artefacto que debía informarlos declara el bloqueo con su causa medida. Un hito declarado con la prueba bloqueada por tercera vez sería el defecto que esta lente existe para impedir, y por eso la sanción se retiene aquí y no se difiere a la lectura del ledger. **Si la prueba vuelve a no ejecutarse, el remedio sigue siendo otra iteración y nunca un hito declarado con la prueba bloqueada.**

#### Veredicto emitido al pull request

PR #1 lleva restablecido `CHANGES_REQUESTED` —revisión 6202002121— con los cinco bloqueantes nombrados por su clave y su condición de cierre: la antifalsificación del POST del fichaje con CR #15, UC-010 contra E13, la frontera de `INT-003`, las diecisiete aristas en sospecha y el incremento sin fusionar con un verde que no significa nada. No se aprueba por encima del `CHANGES_REQUESTED` que la lente de código dejó en esta misma pasada: las dos lentes revisan bajo una sola identidad de SCM y el último veredicto gana, de modo que aprobar aquí habría borrado sus bloqueantes. El pull request sigue abierto y converge cuando los cinco estén cerrados; withholding es un veredicto y no una omisión.

### Business Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Veredicto de la lente de negocio: Aprobado.** Cinco artefactos evaluados contra cinco criterios, cero hallazgos nuevos, la única clave abierta de esta lente cerrada con verificación sobre el contenido persistido, y ninguna acción de negocio abierta para la iteración siguiente.

```plantuml
@startuml
title Disposicion de la lente de negocio en el hito LCA - Elaboracion iteracion 3
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Puerta de negocio - APROBADA" {
  class "Puente de derivacion\nsin hueco" as P1 #E8F5E9 {
    requisitos_realizados : 12 de 12
    huerfanos : 0
    derivados_confirmados : 2 de 2
    mecanismos_como_uc : 0
  }
  class "Reglas de negocio\nestructura completa" as P2 #E8F5E9 {
    reglas_auditadas : 41
    sin_identificador : 0
    sin_origen_citado : 0
    sin_adjuncion : 0
    sin_condicion_verificable : 0
  }
  class "Inactividad de Business Modeling\nverificada por destino" as P3 #E8F5E9 {
    familias_producidas : 0
    familias_con_consumidor_esperando : 0
    clasificacion : business-process-led = false
  }
  class "Alcance no excedido desde la lente de negocio" as P4 #E8F5E9 {
    capacidad_no_declarada_en_el_modelo : 0
    clave_que_la_acreditaba : Use-Case Model#F1, cerrada
  }
}

package "Lo que esta lente NO declara" {
  class "El hito LCA no queda declarado por esta lente" as N1 #FFF6E2 {
    razon : la sancion es del Review Coordinator
    criterio_de_fase : la arquitectura ejecutandose
    estado_del_criterio : no cumplido, ajeno a esta lente
  }
  class "Las claves de otras lentes no se tocan" as N2 #FFF6E2 {
    Use_Case_Model_F3 : lente tecnica
    Design_Model_F4 : lente tecnica
    Implementation_Model_F1 : lente tecnica
    Iteration_Plan_F4 : lente de gestion
  }
}

P1 --> N1
P2 --> N1
P3 --> N1
P4 --> N1
N2 --> N1 : ninguna clave ajena\nse re-registra aqui

note bottom of N1
  Un artefacto limpio desde la lente de negocio no
  compensa un criterio de fase incumplido. Esta lente
  registra su aprobacion y no la extiende al hito.
end note

note bottom of P3
  La inactividad se sostiene porque ninguna familia de
  negocio tiene hoy un destino esperandola: no porque
  la tabla del Development Case lo diga.
end note
@enduml
```

| Comprobación de la puerta de negocio | Resultado | Evidencia |
|---|---|---|
| Escenario de modelado identificado y aplicado | Pass | Business Modeling INACTIVA por DC §4; la revisión se desplaza al puente sobre el modelo de sistema |
| Puente de derivación sin hueco | Pass | 12 `FR-NNN` a 10 `UC-NNN`; 3 `NFR-NNN` incluidas; 0 huérfanos; FR-011 y FR-012 confirmados |
| Reglas de negocio con las cuatro propiedades | Pass | 41 reglas con identificador, origen, adjunción e condición verificable, o ausencia declarada como ausencia |
| Mecanismos transversales fuera del modelo de casos de uso | Pass | OIDC, los dos niveles de permiso, el aviso de sin conexión y la auditoría viven como restricción con `<<include>>` |
| Ninguna capacidad no declarada en el modelo | Pass tras corrección | `Use-Case Model#F1` cerrada; UC-002 y UC-005 citan CON-019 y SS-F-09 |
| Inactividad verificada por destino | Pass | Cero familias de negocio producidas y cero consumidores esperándolas |
| Hallazgos de esta lente abiertos | 0 | Ninguno Critical, Major ni Minor |
| Acciones de negocio abiertas | 0 | Esta lente no deja trabajo para la iteración siguiente |

**Lo que queda abierto en el hito y no es de esta lente.** Las claves que impiden la sanción son de las lentes técnica, de gestión y de código: `Use-Case Model#F3` —diecisiete aristas `Realizes` en sospecha—, `Design Model#F4` —`INT-003` nombrando un tipo de dominio desde `Portal.Contracts`—, `Iteration Plan#F4` y la CR #15 sin fila, e `Implementation Model#F1`, `#F10`, `#F14` y `#F15`. Ninguna toca una línea de alcance declarado y ninguna es de negocio.

**La condición de avance desde esta lente.** Es una sola y ya se cumple: que Business Modeling permanezca inactiva mientras ninguna familia de negocio tenga consumidor, y que las reglas de negocio sigan viviendo en la Supplementary Specification con identificador y origen. Si en Construction alguna familia de negocio apareciera con un destino esperándola, la clasificación §4 sería el defecto y no la ausencia del artefacto.

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

**Disposición de esta lente: No-Go — la arquitectura del ciclo de vida no se acepta en esta iteración.**

| Campo | Valor |
|---|---|
| Artefactos revisados | 12 — Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Design Model, Test Case, Test Evaluation Summary, Change Request, Iteration Assessment |
| Criterios de gestión evaluados | 7, de los cuales 5 pasan y 2 fallan (`G-3` el criterio de salida mide el hecho de la fase; `G-6` el ledger coincide con sus registros) |
| Criterios de salida de LCA | 4 sostenidos, 1 pendiente de una decisión que no es del equipo, **1 no cumplido** — el que define la fase |
| Defectos registrados en esta pasada | 2 — `Iteration Plan#F6` (Major) y `Risk List#F5` (Minor) |
| Claves previas de esta lente cerradas | 2 — `Risk List#F4`, `Iteration Plan#F5` |
| Claves de esta lente que quedan abiertas | 2 — `Iteration Plan#F6` (Major, rework), `Risk List#F5` (Minor, se corrige en el turno de su dueño) |
| Veredicto | **No-Go** |
| Hito | LCA — **no alcanzado**. Este bloque no declara cerrado ningún hito ni ninguna fase |

**Stakeholder confirmation: CONFIRMED** — el Iteration Plan de Elaboración iteración 3 queda aceptado por el stakeholder en su alcance, en su plan fino de quince ítems y en su reparto de agentes.

**Stakeholder sanction: REFUSED** — no se concede el avance más allá del hito de Arquitectura del Ciclo de Vida. La fase no pasa a Construction.

**Stakeholder acceptance:** el stakeholder confirmó el plan y negó la sanción de avance; su orden fue corregir los Major y cerrarlos, y no avanzar a Construction con ningún hallazgo abierto, y fijó que la vía para consultarle es un cuestionario. Se registra en sus palabras y sin ampliarla: no se le atribuye condición, severidad ni prioridad que no enunciara.

#### Por qué No-Go y no Go condicional

Tres razones, y ninguna es de calendario.

1. **El criterio que define la fase no se cumple, y no es un defecto documental.** Elaboration existe para convertir una arquitectura escrita en una arquitectura probada. Cero escenarios de producto ejercidos significa que la fase ha producido una propuesta durante tres iteraciones consecutivas, y ninguna corrección de documento cambia ese hecho: sólo ejecutar lo cambia.
2. **La causa se ha repetido y el plan conserva una de sus dos formas.** El eslabón que falla es la integración, y el criterio E2 de este plan todavía comprueba el orden de las piezas que la fase ya refutó — es `Iteration Plan#F6`, el Major de esta lente. Sancionar ahora sería sancionar sobre un criterio que se puede declarar cumplido sin que el hecho ocurra.
3. **El stakeholder negó la sanción con el veredicto y los siete Major dentro de la pregunta.** La negativa no es una consecuencia del veredicto: es su propia decisión, ya emitida, y esta lente no la reinterpreta.

#### Condiciones que un Go posterior exigiría, y que hoy no se cumplen

No son condiciones nuevas impuestas al equipo: son los criterios de salida de LCA que el plan ya declara, con el estado que esta revisión les da.

| Condición | Estado hoy | Qué la cumpliría |
|---|---|---|
| La arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009 | No cumplida — cero escenarios | La prueba de arquitectura ejecutada sobre la rama de integración fusionada, con las cuatro propiedades de AC-005 medidas por separado |
| Los riesgos Significant aceptados se ejercen sin declararlos retirados | No cumplida — ninguno ejercido | R001 con huecos de puesto y extensión, R004 con los valores en configuración, R005 con reloj de cliente desviado, R003 acotado en el Risk List |
| Ningún Major abierto al solicitar la sanción | No cumplida — siete | El cierre de las siete claves por su lente emisora, verificado contra el contenido persistido |

#### Lo que esta lente no hace con el veredicto

- **No lo convierte en una orden de alcance.** Ninguna de las nueve acciones toca una línea de `FR`, `NFR`, `CON`, `AC` o `BG`. Es la condición que la concesión de riesgos de STK-001 pone al tratamiento, y se cumple sin excepción.
- **No recorta ni aplaza alcance para que el hito cierre.** El recurso de este proyecto ante un retraso es otra iteración, nunca un alcance recortado y nunca un tope de gasto (CON-009).
- **No registra como defecto la ausencia de una aceptación.** La conformidad del plan y la sanción del avance se obtuvieron preguntando al stakeholder en esta revisión, y sus respuestas son el registro.
- **No declara el hito.** El veredicto consolidado es del ReviewCoordinator; éste es el de una lente y consta con su razón para que la consolidación lo lea.
- **No reabre la pregunta fuera de ciclo sobre el día sin salida.** Sigue fuera por decisión del stakeholder, no la resuelve ningún artefacto y esta lente no la eleva a Change Request.

**Un artefacto limpio desde una lente no compensa un criterio de fase incumplido.** Los cuatro criterios de LCA que se sostienen —los diez casos de uso especificados contra doce requisitos sin una línea añadida, las dos formas de auditoría, la credibilidad del plan de Construction y el gasto aceptado por el stakeholder— no se pierden si la fase itera, y no bastan para sancionarla.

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
<!-- review: Elaboration I3 -->

**Disposición de esta lente: `REQUEST_CHANGES` sobre PR #1.** La revisión 6201777391 consta en el SCM y el PR queda con decisión terminal. Cero Critical, dos Major y un Minor propios; cuatro claves anteriores cerradas en la misma pasada.

```plantuml
@startuml
title PR #1 - módulos tocados por la entrega, con la anotación de la revisión
skinparam componentBackgroundColor #F7F9FB
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

package "src/" {
  [Portal.Contracts] as CON
  [Portal.Persistence] as PER
  [Portal.Audit] as AUD
  [Portal.Clockings] as CLO
  [Portal.Directory] as DIR
  [Portal.Identity] as IDE
  [Portal.News] as NEW
  [Portal.Web] as WEB
}

package "tests/" {
  [Portal.Tests] as TST
}

CON <-- PER
CON <-- AUD
CON <-- CLO
CON <-- DIR
CON <-- IDE
CON <-- NEW
CON <-- WEB
PER <-- AUD
PER <-- CLO
PER <-- DIR
PER <-- IDE
PER <-- NEW
PER <-- WEB
WEB ..> AUD : composición en Program.cs
WEB ..> CLO : composición en Program.cs
WEB ..> DIR : composición en Program.cs
WEB ..> IDE : composición en Program.cs
WEB ..> NEW : composición en Program.cs

TST ..> WEB : referencia de proyecto
TST ..> CON
TST ..> DIR
TST ..> IDE

note right of WEB
  F14 — la ruta de la pulsación
  sella instante y clave y hace POST
  por fetch sin el testigo de
  antifalsificación: 400 y bucle de
  reintento. La costura probada
  (IEnviadorDeFichaje) no es la que
  existe en producción.
end note

note left of DIR
  F5 CERRADO — FiltroLdap y
  MapeoDeEntradas separados del
  protocolo para poder ejercerse
  contra un diccionario.
end note

note bottom of IDE
  F12 CERRADO — audiencia validada
  contra el ClientId del portal.
end note

note top of CON
  F11 CERRADO — DiaPresentable
  entrega el día rendido: la regla 1
  del SAD deja de tener excepciones
  fuera de Program.cs.
end note
@enduml
```

**Qué sostiene la entrega.** El grafo de módulos implementa la vista de implementación: `Portal.Contracts` es hoja y las cinco fronteras de persistencia viven en `Portal.Persistence`, sin el ciclo que F1 cerró; la composición está confinada a `Program.cs` como excepción declarada en el SAD y en la guía; los siete módulos, las tres migraciones y el arnés de prueba caen dentro del árbol que el build compila. El mecanismo de identidad valida emisor, audiencia, caducidad y firma, y el nivel de permiso no se resuelve desde nada que el cliente escriba. El contrato entrega el día rendido y la capa visual no calcula un dato de dominio. Las dos formas de auditoría se distinguen por tipo y no por columnas anulables, y la marca del empleado no escribe rastro.

**Por qué no es `APPROVED`.** F14 impide que el incremento que la fase tiene que demostrar se demuestre: la pulsación no llega al servidor desde el navegador y la página lo interpreta como un corte de red. F10 no es un defecto de la entrega sino de la frontera que la declara, y su corrección es de contenido del plan. Ninguna de las dos exige una decisión de arquitectura nueva, un cambio de alcance ni una línea de un requisito declarado.

**Efecto sobre el hito.** Esta lente no declara alcanzado el LCA ni cerrada la iteración. Con dos Major abiertos, el hito no está en condiciones de someterse a sanción; ejecutadas las seis acciones de §«Resolutions and Actions», PR #1 se puede aprobar y el resto de la cadena —fusión con CI registrada, prueba ejecutada, etiqueta— queda expedita.
