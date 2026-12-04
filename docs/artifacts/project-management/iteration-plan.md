## Document Control
- **Phase:** Elaboración
- **Status:** Plan vigente — un único roadmap de nueve iteraciones con la fase de Construction baselined, un único plan fino (Elaboration iteración 1, veintiún ítems) y una única numeración compartida por el diagrama y la tabla; el gasto se pronostica desde la fase Inception cerrada
- **Milestone Target:** LCA — no alcanzado; el veredicto es del ReviewCoordinator y este plan no lo declara
- **Fase cerrada de la que se pronostica:** Inception, cuatro iteraciones
## Iteration Objectives
**Iteración que este plan gobierna: Elaboration, iteración 1.** En Elaboration el incremento verificable es **la arquitectura ejecutándose contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos y con la prueba ejecutada en la CI**. No es un incremento funcional completo: los diez casos de uso quedan especificados, y los que se ejecutan son UC-001, UC-003 y UC-009, que son los que deciden la estructura.

Los objetivos, en el orden en que se persiguen:

| # | Objetivo | Por qué en esta iteración y no después |
|---|---|---|
| O1 | Que la arquitectura **se ejecute** contra los sustitutos y sostenga UC-001, UC-003 y UC-009, con su prueba corriendo en la CI del proyecto | Es la diferencia entre una arquitectura candidata y una arquitectura probada, y es el propósito entero de Elaboration. Una arquitectura que sólo se describe no retira ningún riesgo |
| O2 | Poner en pie el arnés de prueba —emisor OIDC de prueba, directorio de prueba con huecos y un proyecto de prueba por subsistema que la CI ejecute— antes de que el Tester intente nada | Sin arnés, la prueba se declara bloqueada y el incremento no es verificable. Es R009 y se evita aquí o no se evita |
| O3 | Ejercer los cuatro riesgos Significant contra un escenario, sin confundir «ejercido» con «retirado» | Elaboration es donde los riesgos se convierten en hechos conocidos. Ejercer no retira: la causa de R003, R004 y R005 la fija una restricción declarada que el equipo no cambia |
| O4 | Cerrar el rework que el hito LCO dejó abierto sobre dos artefactos del baseline: el recuento de rutas auditadas del Software Architecture Document y el recuento del ledger del Test Evaluation Summary | Los dos son Minor y los dos los lee un rol para construir o para dimensionar la prueba. Corregirlos cuesta una línea; dejarlos abiertos los convierte en Major al cierre de la fase |
| O5 | Especificar los diez casos de uso y fijar en el Design Model las dos formas de auditoría y la representación del instante sin ambigüedad | Es el trabajo que **retira** R006 y R007 —su causa era la ausencia de esa decisión— y sin él la prueba de las cinco rutas auditadas no tiene contra qué escribir sus casos |
| O6 | Establecer la línea base de arquitectura como primera etiqueta del proyecto | Inception no tuvo ninguna. Una fase que produce arquitectura ejecutable y no la etiqueta deja a Construction sin punto de partida reproducible |

**Lo que esta iteración NO hace, y por qué.** No implementa los casos de uso de noticias, directorio ni la exportación: su implementación es de Construction y adelantarla sería ejecutar fuera de fase. No mide NFR-001 contra sus umbrales —eso es el criterio de salida de IOC— aunque la prueba de arquitectura deje la ruta de fichar medida de forma que la medición tenga donde apoyarse. No verifica AC-002 ni AC-004 con un empleado real. No añade alcance ni fija un presupuesto de tokens (CON-009 lo prohíbe al equipo). No declara cumplido ningún hito: el de esta iteración es una revisión de iteración, y la sanción de LCA se pide en Elaboration It-2.

**Los dos Minor que hereda, con su dueño y su orden.** Se corrigen en el turno siguiente de su dueño, `SAD#F1` primero porque lo lee quien dimensiona la cobertura de rastro, y el segundo después porque nadie lo lee para construir. Ninguno reabre el hito LCO ni exige volver a sancionar la fase.

| Clave | Severidad | Artefacto | Dueño | Qué la cierra | Ítem de este plan |
|---|---|---|---|---|---|
| `Software Architecture Document#F1` (lente de gestión) | Minor | Software Architecture Document | Software Architect | La fila «Atomicidad de acción y rastro» enumera las cinco rutas de NFR-003 y concuerda con el párrafo vecino; ninguna celda del documento cuenta rutas o elementos sin coincidir con el requisito que la sostiene | 5 |
| `Test Evaluation Summary#F2` (lente técnica) | Minor | Test Evaluation Summary | Test Manager | El documento deja de contar los hallazgos del ledger y de relatar sus propias ediciones, conservando la propiedad que esas secciones enuncian | 14 |

**R006 y R007 se retiran en esta iteración, y el retiro cita el artefacto.** No se «aceptan mejor» ni se aplazan: la decisión que eliminaba su causa es trabajo de la etapa Designer de esta iteración, y una vez persistida en el Design Model el riesgo sale de la exposición. La Iteration Assessment de la fase registrará si el retiro se sostuvo; este plan no lo declara por su cuenta.

## Plan and Milestones
### Roadmap grueso — nueve iteraciones hasta el Product Release

Es el único roadmap del documento. El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y ninguna fase ha cerrado todavía, así que no existe ninguna cifra medida de fase. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

```plantuml
@startgantt
title Portal del Empleado — roadmap: nueve iteraciones y sus revisiones de hito. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Inception It-1] lasts 1 day
[Inception It-2] lasts 1 day
[Inception It-3] lasts 1 day
[Inception It-4] lasts 1 day
[Elaboration It-1] lasts 1 day
[Elaboration It-2] lasts 1 day
[Construction It-1] lasts 1 day
[Construction It-2] lasts 1 day
[Transition It-1] lasts 1 day

[Inception It-2] starts at [Inception It-1]'s end
[Inception It-3] starts at [Inception It-2]'s end
[Inception It-4] starts at [Inception It-3]'s end
[Elaboration It-1] starts at [Inception It-4]'s end
[Elaboration It-2] starts at [Elaboration It-1]'s end
[Construction It-1] starts at [Elaboration It-2]'s end
[Construction It-2] starts at [Construction It-1]'s end
[Transition It-1] starts at [Construction It-2]'s end

[Revision LCO It-1] happens at [Inception It-1]'s end
[Revision LCO It-2] happens at [Inception It-2]'s end
[Revision LCO It-3] happens at [Inception It-3]'s end
[Revision LCO It-4 — cuarta solicitud] happens at [Inception It-4]'s end
[LCA — revision de hito] happens at [Elaboration It-2]'s end
[IOC — revision de hito] happens at [Construction It-2]'s end
[PR — revision de hito] happens at [Transition It-1]'s end
@endgantt
```

**Por qué nueve iteraciones.** El perfil «goma» del proceso reparte iteraciones como Inception 5 %, Elaboration 20 %, Construction 65 %, Transition 10 %. Ese perfil es un punto de partida para el **número** de iteraciones, corregido contra el riesgo y contra lo ocurrido; no es un reparto de gasto, que se mide y no se reparte.

| Fase | Iteraciones | Ajuste sobre el perfil | Fundamento |
|---|---|---|---|
| Inception | 4 | al alza | La fase ha necesitado cuatro iteraciones para llegar a la puerta con sus artefactos en pie. La causa no es alcance inestable —el alcance no se ha movido ni una línea desde que se declaró— sino que cada ronda de corrección sobre documentos que se leen enteros produce defectos vecinos, y cada ronda exige su propia solicitud de sanción. It-1 produjo el baseline; It-2 trabajó los defectos de la primera revisión; It-3 los de la segunda, y su propia corrección produjo defectos nuevos sobre este plan; It-4 los trabaja. El recurso ante el retraso es otra iteración, nunca alcance recortado |
| Elaboration | 2 | al alza | Aquí está todo el riesgo real del proyecto: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente (CON-021, CON-022, FR-011) y auditoría de dos juegos de campos (NFR-003)— más la proyección de AD sin copia (CON-012). Además el gate humano de CON-015 llega **antes del cierre de Elaboration**, y su cola se absorbe con otra iteración, no recortando alcance |
| Construction | 2 | a la baja | El alcance son 10 casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se retiró en Elaboration |
| Transition | 1 | al alza | El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **9** | en el límite alto de 6 ± 3 | Ni menos de 3 (exposición al riesgo insuficiente) ni más de 9 (sobrecarga de proceso). Nueve es el techo de la regla, y se alcanza por corrección de documentos y no por alcance: **una décima iteración de Inception sería sobrecarga de proceso y el remedio pasaría a ser el examen de por qué el baseline no converge**, no otra iteración |

Ninguna de las iteraciones añadidas compra alcance ni adelanta trabajo de otra fase: compran el trabajo que cada revisión de hito registra sobre los artefactos del baseline y una nueva solicitud de sanción. Si una solicitud de sanción no se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado ni un tope de gasto.

```plantuml
@startuml
title Portal del Empleado — roadmap de nueve iteraciones y la autoridad de cada transicion
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

package "Inception — Objetivos del Ciclo de Vida (LCO)" {
  class "It-1\nbaseline de requisitos, riesgos y arquitectura" as I1
  class "It-2\ntrabajo de los defectos de la primera revision" as I2
  class "It-3\ntrabajo de los defectos de la segunda revision" as I3
  class "It-4\ntrabajo de los defectos de la tercera revision" as I4
}

package "Elaboration — Arquitectura del Ciclo de Vida (LCA)" {
  class "It-1\narquitectura ejecutandose contra sustitutos" as E1
  class "It-2\nbaseline de arquitectura y revision LCA" as E2
}

package "Construction — Capacidad Operativa Inicial (IOC)" {
  class "It-1\ncomponentes de fichaje, noticias y directorio" as C1
  class "It-2\nintegracion y prueba, revision IOC" as C2
}

package "Transition — Product Release (PR)" {
  class "It-1\naceptacion, documentacion y entrega" as T1
}

class "La sancion que este documento NO concede" as NOSANCTION {
  autoridad_de_la_sancion : stakeholder, preguntado por el Management Reviewer
  autoridad_del_veredicto : ReviewCoordinator
  que_hace_este_documento : planifica, asigna y acota
}

I1 --> I2
I2 --> I3
I3 --> I4
I4 --> E1 : condicionada a la sancion
E1 --> E2
E2 --> C1 : condicionada a la sancion
C1 --> C2
C2 --> T1 : condicionada a la sancion

I4 --> NOSANCTION
E2 --> NOSANCTION
C2 --> NOSANCTION
T1 --> NOSANCTION

note bottom of I4
  Cada solicitud de sancion se hace sobre el baseline
  corregido. Si no se concede, el remedio es otra
  iteracion de la misma fase: nunca alcance recortado
  ni un tope de gasto.
end note

note bottom of NOSANCTION
  Nueve iteraciones, dentro de la regla 6 +/- 3.
  La distribucion es de numero de iteraciones,
  no de gasto: el gasto se mide, no se reparte.
end note
@enduml
```

### Hitos y criterios de salida

| Hito | Cierra con | Criterios de salida | Estado |
|---|---|---|---|
| **LCO** — Inception It-4 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | (1) Los stakeholders están de acuerdo en el alcance; (2) el proyecto es viable; (3) los riesgos iniciales están identificados y clasificados; (4) existe un único roadmap de iteraciones con sus revisiones, un único plan fino vigente y una única numeración de ítems compartida por su diagrama y su tabla; (5) existe arquitectura candidata, todo requisito declarado tiene elemento que lo realiza en su tabla de traza, y toda tabla de resumen del documento de arquitectura describe el comportamiento que sus propias decisiones fijan | A la espera del veredicto que emite el ReviewCoordinator sobre la evidencia de esta iteración; este documento no declara cerrado ningún hito |
| **LCA** — Elaboration It-2 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | (1) La arquitectura está ejecutándose contra los sustitutos y sostiene los tres casos de uso significativos; (2) los riesgos R001, R004 y R005 tienen su tratamiento **ejercido** contra un escenario, con la causa de R004 y R005 aceptada y no retirada, y R003 acotado en el Risk List sin mitigación del lado del equipo; (3) el resultado de la validación humana de CON-015 está incorporado como entrada; (4) los 10 casos de uso están especificados; (5) el Design Model fija las dos formas de auditoría y la representación del instante del fichaje | No iniciado |
| **IOC** — Construction It-2 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | (1) Los 10 casos de uso están implementados e integrados contra los sustitutos; (2) las pruebas de iteración pasan; (3) NFR-001 se ha medido contra sus umbrales declarados; (4) la documentación de usuario existe | No iniciado |
| **PR** — Transition It-1 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | (1) AC-001 a AC-005 verificados; (2) notas de entrega y documentación de usuario final; (3) el ledger de Change Request está cerrado; (4) el stakeholder sanciona la entrega | No iniciado |

Las cuatro revisiones de hito las convoca el ReviewCoordinator y en ellas el Management Reviewer pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Ningún hito de este documento se declara cerrado aquí: los escribe el ReviewCoordinator.

### Iteración en curso — Inception iteración 4, plan fino

Es el único plan fino del documento. Los ítems de trabajo son las etapas que el proceso ejecuta en Inception, cada una con el rol que la posee. **La numeración es una sola y la comparten el diagrama y la tabla de abajo**, y es la que cita la tabla de cabecera de objetivos: no hay ítems con sufijo ni dos secuencias paralelas. Esta iteración **no rehace el baseline**: lo que ningún defecto alcanza se preserva tal como está, y el trabajo se concentra en lo que el ledger del hito registra sobre artefactos del baseline y en volver a someter la sanción. **Ningún ítem de trabajo lleva tamaño**, ni en horas, ni en días, ni en persona-semana, ni en puntos: la fase no tiene gasto medido del que pronosticar, y CON-009 no solo no declara presupuesto en tokens sino que prohíbe al equipo fijar uno. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Inception iteracion 4 — plan fino: items de trabajo en orden, con su propietario. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[01 Project Manager — un solo roadmap y un solo plan fino] lasts 1 day
[02 Project Manager — cabecera contra el ledger de esta revision] lasts 1 day
[03 Process Engineer — Development Case] lasts 1 day
[04 System Analyst — baseline de requisitos sin trabajo pedido] lasts 1 day
[05 Software Architect — SAD F5 y barrido de las tablas de resumen] lasts 1 day
[06 Integrator — entorno de build sostenido] lasts 1 day
[07 Test Manager — Test Evaluation Summary] lasts 1 day
[08 Deployment Manager — estrategia de despliegue] lasts 1 day
[09 Configuration Manager — estrategia de ramas] lasts 1 day
[10 Change Control Manager — Change Request] lasts 1 day
[11 Revision de hito LCO — cuarta solicitud de sancion] lasts 1 day

[02 Project Manager — cabecera contra el ledger de esta revision] starts at [01 Project Manager — un solo roadmap y un solo plan fino]'s end
[03 Process Engineer — Development Case] starts at [02 Project Manager — cabecera contra el ledger de esta revision]'s end
[04 System Analyst — baseline de requisitos sin trabajo pedido] starts at [03 Process Engineer — Development Case]'s end
[05 Software Architect — SAD F5 y barrido de las tablas de resumen] starts at [04 System Analyst — baseline de requisitos sin trabajo pedido]'s end
[06 Integrator — entorno de build sostenido] starts at [05 Software Architect — SAD F5 y barrido de las tablas de resumen]'s end
[07 Test Manager — Test Evaluation Summary] starts at [06 Integrator — entorno de build sostenido]'s end
[08 Deployment Manager — estrategia de despliegue] starts at [06 Integrator — entorno de build sostenido]'s end
[09 Configuration Manager — estrategia de ramas] starts at [07 Test Manager — Test Evaluation Summary]'s end
[10 Change Control Manager — Change Request] starts at [09 Configuration Manager — estrategia de ramas]'s end
[11 Revision de hito LCO — cuarta solicitud de sancion] starts at [10 Change Control Manager — Change Request]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Retirar la sección de roadmap y la de plan fino que no rigen —queda una sola de cada, la de nueve iteraciones y la de Inception It-4—, unificar la numeración de los ítems, y sustituir en el Risk List la referencia cifrada al total de iteraciones por una remisión sin cifra al roadmap | Project Manager | **este** Iteration Plan · Risk List | `Iteration Plan#F2` (técnica) · `Risk List#F2` | — |
| 2 | Escribir la tabla de cabecera de objetivos contra el ledger de la revisión que somete el plan, con ítem y criterio de salida por clave, y enunciar el objetivo de preservación como criterio y no como inventario de artefactos | Project Manager | **este** Iteration Plan | `Iteration Plan#F2` (gestión) | 1 |
| 3 | Development Case en vigor — sin delta pedido | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | `Development Case#F1` (Info) | 2 |
| 4 | Baseline de requisitos sostenido sin reescritura: Vision, Use-Case Model y Supplementary Specification | System Analyst | Vision · Use-Case Model · Supplementary Specification | — | 3 |
| 5 | Corregir la fila «Operación de fichar» de la tabla «Size and Performance» para que describa una sola escritura, conforme a ADR-004, y barrer las demás tablas de resumen del documento contra la decisión que cada una resume | Software Architect | Software Architecture Document | `SAD#F5` | 4 |
| 6 | Entorno de build sostenido y en verde | Integrator | Implementation Model en el SCM | — | 5 |
| 7 | Test Evaluation Summary: criterio de entrada que no dé por pendiente lo ya confirmado, y cita de la ejecución de CI vigente o remisión a ella por identificador del proyecto | Test Manager | Test Evaluation Summary | `Test Evaluation Summary#F1` | 6 |
| 8 | Estrategia de despliegue sostenida | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | — | 6 |
| 9 | Estrategia de ramas sostenida | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | — | 7 |
| 10 | Gestión de Change Request | Change Control Manager | Change Request | — | 9 |
| 11 | Revisión de hito LCO — cuarta solicitud de sanción | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito; hallazgos en el Review Record | — | 10 |

**Los ítems 1 y 2 se ejecutan sobre este mismo documento y en ese orden.** El ítem 1 deja una sola versión vigente y una sola numeración; el ítem 2 la llena con el ledger de la revisión que la somete. Hacerlos al revés deja una cabecera correcta en un documento que declara dos roadmaps, y hacerlos leyendo el ledger anterior es exactamente lo que produjo los Major de la revisión precedente. El ítem 1 toca además el Risk List porque la referencia cifrada que hay que retirar de su escala está en ese documento y su dueño es el mismo rol.

**El ítem 5 barre, no parchea.** Corregir una celda y dejar el resto sin contraste repetiría el defecto en otro sitio: una tabla de resumen que contradice la decisión que resume es una clase de defecto, no una errata.

Los ítems 3, 4, 6, 8, 9 y 10 no tienen defecto que corregir y se ejecutan para que la revisión de hito se celebre sobre el baseline completo y en pie, no sobre un subconjunto.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio de la iteración hasta la puerta. Ninguno lleva cifra de gasto de esta iteración: el gasto medido se registra en la Iteration Assessment cuando la fase cierre.

```plantuml
@startuml
title Inception iteracion 4 — cadena critica: tramos de agente secuenciales hasta la puerta de sancion LCO
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Baseline de Inception iteracion 3;
note right
  Punto de partida: la sancion se ha negado
  tres veces. Nada se reabre salvo lo que el
  ledger del hito alcanza.
end note

partition "Tramo 1 — Project Management: el plan se corrige sobre su propia escritura" {
  :Project Manager — un solo roadmap, un solo plan fino y una sola numeracion de items;
  :Project Manager — toda clave del ledger con item y criterio, y ninguna afirmacion declara preservado un artefacto apoyandose en el ledger;
  :Project Manager — Risk List: la justificacion de la escala no reproduce el total de iteraciones del plan;
}

partition "Tramo 2 — Environment (High)" {
  :Process Engineer — Development Case sin delta pedido;
}

partition "Tramo 3 — Requirements (Critical)" {
  :System Analyst — Vision, Use-Case Model y Supplementary Specification sin trabajo pedido;
}

partition "Tramo 4 — Analysis & Design (Medium)" {
  :Software Architect — la fila de Size and Performance describe una sola escritura en la ruta de fichar;
  :Software Architect — barrido de toda tabla de resumen contra la decision que resume;
}

partition "Tramo 5 — Implementation (Medium)" {
  :Integrator — entorno de build: Implementation Model en el SCM;
}

partition "Tramo 6 — Test (Low) y Deployment (Low)" {
  fork
    :Test Manager — Test Evaluation Summary con criterio de entrada y cita de CI vigentes;
  fork again
    :Deployment Manager — docs/DEPLOYMENT_STRATEGY.md;
  end fork
}

partition "Tramo 7 — Configuration & Change Management (Medium)" {
  fork
    :Configuration Manager — docs/BRANCHING_STRATEGY.md;
  fork again
    :Change Control Manager — Change Request;
  end fork
}

partition "Puerta — revision de hito LCO, cuarta solicitud" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :ReviewCoordinator;
}

:Sancion evaluada por el stakeholder;
note right
  Ningun tramo lleva cifra de gasto de esta
  iteracion: la fase no ha cerrado y su gasto
  medido se registra en la Iteration Assessment
  cuando cierre. La puerta humana CON-015 no
  aparece: no es trabajo del equipo.
end note
stop
@enduml
```

### Gasto y relojes — lo que este plan no puede decir todavía

Se mantienen dos cantidades, siempre **en paralelo y nunca sumadas**:

| Cantidad | Qué es | Estado en esta iteración |
|---|---|---|
| **Trabajo de agente** | tokens gastados y tiempo transcurrido medido | **Sin pronóstico.** Ninguna fase ha cerrado, así que no hay gasto medido de fase del que pronosticar, y CON-009 prohíbe al equipo fijar un presupuesto. Las cifras medidas de las iteraciones anteriores constan en la Iteration Assessment como registro de esas iteraciones; no se convierten en pronóstico y no se citan como velocidad. Ningún ítem de trabajo lleva tamaño |
| **Cola humana** | espera de una persona, en días de cola | **Un solo gate acotado:** la validación de CON-015 (Infraestructura con RRHH) antes del cierre de Elaboration, con techo de 14 días en el Risk List (R003), sin estimación y sin fecha proyectada. Su valor real se mide y se reporta aparte. No aparece en esta iteración porque no es trabajo del equipo. La sanción de hito es la otra espera y no se cuantifica |

El alcance declarado no se recorta ni se aplaza para caber en una estimación: si el proyecto se retrasa, el recurso es **otra iteración**, y reducir alcance es una petición de cambio que decide el stakeholder.

### Iteración siguiente, en construcción — Elaboration iteración 1

Se enuncia en grueso; su plan fino se escribe cuando la sanción de hito abra la fase, y se escribe **después de leer el ledger de la revisión que la sanciona**. Planificarla en detalle ahora sería especulación: no hay arquitectura sancionada ni gasto medido de fase.

**Objetivo:** que la arquitectura empiece a ejecutarse contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos. **Casos de uso:** UC-001 (el mecanismo de marca de tiempo del cliente y el reintento idempotente), UC-003 (la proyección de AD sin copia, con los huecos de R001 a la vista) y UC-009 (la forma del rastro de auditoría que NFR-003 exige). La selección es por significación arquitectónica y no cambia.

**Qué se hace con cada riesgo Significant, sin confundir «ejercido» con «retirado».** «Ejercido» significa que la iteración confronta el riesgo con un escenario y lo convierte en un hecho conocido. «Retirado» significa que su causa deja de existir. Ninguno de los cuatro Significant se retira en Elaboration It-1, y este plan no promete lo contrario: dos de los cuatro tienen la causa fijada por una regla declarada que el equipo no puede cambiar, y el tercero no tiene mitigación posible del lado del equipo.

| Riesgo | Magnitud | Tratamiento registrado en el Risk List | Qué hace Elaboration It-1 | Qué NO hace |
|---|---|---|---|---|
| R001 — huecos de puesto y extensión en AD | Significant | Aceptado, con mitigación declarada | **Se ejerce:** el directorio de prueba trae puesto y extensión vacíos desde la primera ejecución (CON-014) y UC-003 se prueba contra él antes de construir la UI del directorio | No rellena AD: el relleno es de la organización y el proyecto no escribe en AD (CON-013) |
| R003 — cola del gate humano de validación (CON-015) | Significant | Aceptado, sin mitigación del lado del equipo | **Nada:** la cola no es trabajo del equipo y no se planifica. El equipo no la espera parado —construye y prueba contra sustitutos (CON-014)— y el gate no aparece en esta iteración ni como etapa ni como recurso | No tiene mitigación, y este plan no le atribuye ninguna. Se acota en el Risk List: techo de 14 días de cola, sin estimación. Si retrasa el hito, el remedio es otra iteración |
| R004 — divergencia entre sustitutos y sistemas reales | Significant | Aceptado, mecanismo fijado por CON-013 y CON-014 | **Se confronta por escenario, con la causa aceptada:** los valores de conexión y los nombres de atributo viven en configuración y nunca en código, y la prueba corre entera contra los sustitutos | No elimina la divergencia: su causa es que el equipo no opera los sistemas reales. Convierte un fallo tardío en un cambio de configuración |
| R005 — hora del fichaje sellada por el cliente | Significant | Aceptado, mecanismo fijado por CON-021 | **Se confronta por escenario, con la causa aceptada:** reloj de cliente desviado en la prueba, para que la magnitud del desvío sea un hecho conocido, y la hora sellada conservada a través del reintento | No cambia la regla: que la marca sea la hora del clic y no la de recepción es una regla declarada, y cambiarla no es del equipo |

**Los dos Moderate que Elaboration It-1 evita por decisión de diseño.** R006 (un molde único de auditoría para dos juegos de campos) y R007 (la hora local ambigua del cambio de hora de octubre) se evitan en la etapa **Designer — Design Model**: allí se fijan las dos formas de registro de auditoría y la representación del instante sin ambigüedad, que es el trabajo que retira la causa de cada uno. R002 y R008 son Moderate aceptados o evitados por trazabilidad y no son objeto de esta iteración.

**Condición de entrada, no un ítem de trabajo.** Elaboration It-1 no se abre hasta que la sanción se conceda. Construir sobre un baseline que la revisión alcanza es construir sobre una promesa. La sanción de hito es la única transición que abre la fase.

### Criterios de aceptación declarados y su iteración

Ninguno de los cinco se verifica en Inception, y ninguno queda huérfano: cada uno tiene una iteración nombrada en la que se verifica y la evidencia que lo cierra. Las iteraciones se nombran sobre el roadmap de nueve de este plan.

| AC | Enunciado | Se verifica en | Evidencia que lo cierra | Lugar de este criterio en Inception |
|---|---|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo de desarrollo | Elaboration It-1 (primer recorrido) y PR | Prueba de UC-001 contra los sustitutos, con un recorrido completo de entrada y salida sin intervención de nadie del proyecto | Fuera del alcance de la fase: Inception no ejecuta el producto |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica | Construction It-1 | Prueba de UC-005 ejecutada por el actor «RRHH», sin que ningún rol del proyecto toque la pantalla | Fuera del alcance de la fase |
| AC-003 | Cualquier empleado encuentra el teléfono o el email de un compañero en menos de 10 segundos | Elaboration It-1 (contra el directorio sustituto) y PR (con empleado real) | Medición de la restricción de usabilidad del directorio: del acceso al directorio al dato encontrado, con UC-003 ejecutándose | Fuera del alcance de la fase |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación previa | Construction It-2 y PR | Escenario de primer uso sin instrucción previa en la prueba de cada iteración, que es como se detecta R002 | Fuera del alcance de la fase |
| AC-005 | Un fichaje hecho con la red caída hasta 5 minutos no se pierde, y al restablecerse queda registrado con la hora en que el empleado pulsó el botón, sin duplicarse | Elaboration It-1 y se repite en cada iteración | Escenario de corte de red provocado con marca de tiempo del cliente y envío repetido de la misma clave de idempotencia (CON-021, CON-022, FR-011) | Fuera del alcance de la fase |

Inception no verifica ningún criterio de aceptación: su incremento es el baseline sobre el que las iteraciones siguientes verifican. Declarar verificado alguno aquí sería declarar verificado lo que nadie ha ejecutado.

## Resources
**Perfil de roles de agente por fase.** El perfil no adelanta trabajo de otra fase y no incluye a ningún rol cuya disciplina el Development Case declare inactiva. Business Modeling no aparece: `business-process-led = false`. Tampoco el Capsule Designer: `real-time-system = false`. La puerta humana de CON-015 no es un recurso del equipo.

| Fase | Roles de agente que trabajan | Iteraciones |
|---|---|---|
| Inception | Process Engineer · System Analyst · Project Manager · Software Architect · Integrator · Test Manager · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 4 |
| Elaboration | System Analyst · Requirements Specifier · User Interface Designer · Software Architect · Designer · Database Designer · Process Engineer · Project Manager · Implementer · Code Reviewer · Integrator · Test Manager · Test Designer · Tester · Test Analyst · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Construction | Process Engineer · System Analyst · Requirements Specifier · Designer · Database Designer · User Interface Designer · Software Architect · Implementer · Code Reviewer · Integrator · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Technical Writer · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Transition | Process Engineer · Deployment Manager · Technical Writer · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Implementer · Code Reviewer · Integrator · System Analyst · Designer · Database Designer · Software Architect · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 1 |

**Roles por tramo de esta iteración.** El perfil de arriba es el de la fase; el reparto del trabajo concreto está en la tabla del plan fino de Inception It-4, y las dependencias entre ítems son las de su diagrama.

| Tramo | Disciplina (intensidad) | Rol | Ítems que ejecuta |
|---|---|---|---|
| 1 | Project Management (High) | Project Manager | 1, 2 |
| 2 | Environment (High) | Process Engineer | 3 |
| 3 | Requirements (Critical) | System Analyst | 4 |
| 4 | Analysis & Design (Medium) | Software Architect | 5 |
| 5 | Implementation (Medium) | Integrator | 6 |
| 6 | Test (Low) · Deployment (Low) | Test Manager · Deployment Manager | 7 · 8 |
| 7 | Configuration & Change Management (Medium) | Configuration Manager · Change Control Manager | 9 · 10 |
| Puerta | Revisión de hito LCO | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 11 |

Un rol que figura en el perfil de la fase y no en esta tabla no trabaja en esta iteración: su trabajo es de otra etapa de la fase.

**Paralelismo.** Los ítems 7 y 8 corren en paralelo porque no comparten artefacto, y los ítems 9 y 10 se encadenan al 7. No se añade ningún rol a la iteración para acortarla: con la fase en su cuarto intento de sanción, el paralelismo multiplicaría el gasto sin reducir la espera, que está en la puerta humana y no en la cadena de agente.
## Use Cases and Scenarios Addressed
**En esta iteración no se especifica ni se implementa ningún caso de uso, y es deliberado.** Inception iteración 4 no produce incremento funcional: cierra la condición de los defectos que el hito registra sobre el baseline y vuelve a someter la sanción de avance. La identificación de casos de uso que dejó Inception It-1 no se reabre, la especificación no se reescribe y ninguna arista de traza se pone en revisión: la corrección de esta iteración está en el plan y en una tabla de resumen de la arquitectura.

| Caso de uso | Origen | Qué hace esta iteración con él | Iteración en que este plan lo implementa |
|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Nada. Arquitectónicamente significativo: obliga a decidir dónde se sella la marca y cómo se rechaza un duplicado (CON-021, AC-005) | Elaboration It-1 |
| UC-002 Leer Noticias | FR-004, FR-012 | Nada | Construction It-1 |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Nada. Arquitectónicamente significativo: obliga a decidir cómo se proyecta un dato que no se copia y qué se muestra cuando falta (CON-012, R001) | Elaboration It-1 |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | Nada; su forma escrita hace falta antes de que se detalle el resto, por ser el primero con dos escenarios sobre un mismo proceso | Construction It-1 |
| UC-005 Publicar Noticia | FR-005, FR-008 | Nada | Construction It-1 |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | Nada | Construction It-1 |
| UC-007 Despublicar Noticia | FR-007 | Nada | Construction It-1 |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | Nada | Construction It-2 |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Nada. Arquitectónicamente significativo: obliga a decidir la forma del rastro de auditoría que NFR-003 exige | Elaboration It-1 |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | Nada | Construction It-1 |

**Por qué estos tres y no otros deciden la arquitectura.** UC-001, UC-003 y UC-009 fijan lo que el Software Architect no puede cambiar después sin coste: la marca de tiempo del cliente con reintento idempotente, la proyección de AD sin copia y el rastro de auditoría de dos formas distintas. UC-004 entra en la especificación porque tiene dos escenarios sobre un mismo proceso. Los seis restantes se detallan en Elaboración, cuando la arquitectura y la prueba puedan consumirlos.

**Ningún caso de uso entra ni sale de la selección por causa de los defectos del hito.** Los defectos abiertos son de lectura de documentos: ninguno toca un requisito, un flujo, una precondición ni una postcondición de caso de uso alguno, y por tanto ninguno mueve la frontera entre esta fase y Elaboration.

**Casos de uso que no se planifican, y por qué.** No se planifica ningún caso de uso de autenticación, de auditoría ni de sincronización: son restricciones transversales de la Supplementary Specification, incluidas desde cada caso de uso, y tratarlos como procesos de usuario sería añadir alcance que el stakeholder no declaró. No se planifica ningún caso de uso de arranque, de siembra de datos ni de estado del sistema: el portal arranca vacío (CON-018) y no hay nada que cargar.

## Evaluation Criteria
La iteración cierra cuando **todos** se cumplen. Los evalúan los revisores de hito; el veredicto LCO lo emite el ReviewCoordinator, no este documento. Cada criterio que se refiere a un defecto lo cita por su identificador y enuncia **la condición que lo cierra como propiedad del contenido del artefacto**: el estado de un defecto vive en el ledger y este plan no lo declara.

| # | Criterio de salida | Evidencia |
|---|---|---|
| E1 | El Development Case declara solo deltas, con los seis disparadores de artefacto opcional evaluados contra su condición y Business Modeling inactiva fundada en los hechos del alcance | Development Case |
| E2 | Vision, Use-Case Model y Supplementary Specification siguen cubriendo los 12 requisitos declarados y ningún defecto de esta revisión los alcanza | Vision; Use-Case Model; Supplementary Specification |
| E3 | Existe **un solo** roadmap de iteraciones, **un solo** plan fino vigente y **una sola** numeración de ítems de trabajo en este documento: el diagrama del plan fino y su tabla nombran los mismos ítems con los mismos números, sin sufijos ni secuencias paralelas, y la tabla de cabecera de objetivos cita esa numeración — condición de cierre de `Iteration Plan#F2` de la lente técnica | este Iteration Plan |
| E4 | Toda clave que el ledger del hito registre sobre un artefacto del baseline tiene ítem de trabajo y criterio de salida, y **ninguna afirmación de este plan apoya una declaración de preservación en ese registro**: lo preservado se declara por ausencia de defecto que lo alcance, no por lectura del ledger — condición de cierre de `Iteration Plan#F2` de la lente de gestión | este Iteration Plan |
| E5 | La escala de magnitud del Risk List se justifica sin reproducir el total de iteraciones de este plan, y R001 y R002 conservan identificador y magnitud declarados — condición de cierre de `Risk List#F2` | Risk List |
| E6 | Ninguna tabla de resumen del Software Architecture Document describe un comportamiento que una decisión del propio documento contradiga; en particular, la ruta de fichar escribe una sola vez y no produce registro de auditoría, conforme a ADR-004 — condición de cierre de `SAD#F5` | Software Architecture Document |
| E7 | El criterio de entrada del Test Evaluation Summary no da por pendiente nada ya confirmado, y su referencia a la ejecución de CI no queda vencida por una ejecución posterior — condición de cierre de `Test Evaluation Summary#F1` | Test Evaluation Summary |
| E8 | Los riesgos siguen identificados y clasificados, y toda aceptación Significant consta con la concesión del stakeholder y su condición | Risk List |
| E9 | Existe entorno de build en la CI del proveedor SCM y está en verde | Implementation Model en el SCM; la ejecución de CI del proyecto |
| E10 | Existen las estrategias de ramas y de despliegue, y el ledger de Change Request está abierto | `docs/BRANCHING_STRATEGY.md`; `docs/DEPLOYMENT_STRATEGY.md`; Change Request |
| E11 | Los 12 requisitos declarados tienen caso de uso que los refina, y las aristas de traza que un cambio de componente puso en revisión siguen sin marca de sospecha | Use-Case Model; el grafo de traza |
| E12 | Ningún riesgo se ha cerrado por decisión del equipo, y ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide | Risk List; este Iteration Plan |
| E13 | Ninguna aceptación de riesgo Significant o High es del equipo: la del stakeholder consta en sus palabras, con su condición | Risk List |
| E14 | La sanción de avance se ha vuelto a solicitar sobre la evidencia de esta iteración, y el veredicto consta como del ReviewCoordinator | Review Record; acta de sanción del Management Reviewer |

E3 a E7 son las condiciones de cierre de las cinco claves que el hito registra sobre artefactos del baseline, una por una, con la evidencia que cada una exige. E2, E8 y E11 declaran explícitamente lo que **no** se reabre: corregir un documento no autoriza a reescribir el baseline entero.

**Ninguna Change Request se abre por estos defectos.** Todos son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance; el ledger de Change Request no tiene por tanto entrada que los cubra, y esa ausencia es la correcta.
