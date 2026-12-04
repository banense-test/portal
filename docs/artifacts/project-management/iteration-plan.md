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

Es el único roadmap del documento, y la fase de Construction queda **baselined** en él: sus dos iteraciones, con el alcance de cada una y su criterio de cierre, no se reabren salvo por una petición de cambio aprobada. El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y el pronóstico se ancla en la fase cerrada, no en una duración. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

```plantuml
@startgantt
title Portal del Empleado - roadmap de nueve iteraciones y sus revisiones de hito. El eje es un tramo ordinal, no una duracion medida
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

[Revision LCO] happens at [Inception It-4]'s end
[Revision de iteracion Elaboration It-1] happens at [Elaboration It-1]'s end
[Revision de hito LCA] happens at [Elaboration It-2]'s end
[Cierre de Construction It-1] happens at [Construction It-1]'s end
[Revision de hito IOC] happens at [Construction It-2]'s end
[Revision de hito PR] happens at [Transition It-1]'s end
@endgantt
```

**Por qué nueve iteraciones.** El perfil «goma» del proceso reparte iteraciones como Inception 5 %, Elaboration 20 %, Construction 65 %, Transition 10 %. Ese perfil es un punto de partida para el **número** de iteraciones, corregido contra el riesgo y contra lo ocurrido; no es un reparto de gasto, que se mide y no se reparte.

| Fase | Iteraciones | Estado | Ajuste sobre el perfil y fundamento |
|---|---|---|---|
| Inception | 4 | **Cerrada** — LCO concedido | Al alza. Necesitó cuatro iteraciones para llegar a la puerta con sus artefactos en pie. La causa no fue alcance inestable —no se movió una línea en cuatro iteraciones— sino que cada ronda de corrección sobre documentos que se leen enteros produjo defectos vecinos, y cada ronda exigió su propia solicitud de sanción |
| Elaboration | 2 | En curso — It-1 es esta iteración | Al alza. Aquí está todo el riesgo real: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente y auditoría de dos juegos de campos— más la proyección de AD sin copia. Además el gate humano de CON-015 llega antes del cierre de la fase, y su cola se absorbe con otra iteración, no recortando alcance |
| Construction | 2 | **Baselined en este plan** | A la baja. Diez casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se confronta en Elaboration |
| Transition | 1 | En el roadmap | Al alza. El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **9** | | En el límite alto de 6 ± 3. Se alcanza por corrección de documentos en Inception y no por alcance: una décima iteración sería sobrecarga de proceso, y el remedio pasaría a ser el examen de por qué el baseline no converge, no otra iteración |

Ninguna de las iteraciones añadidas compra alcance ni adelanta trabajo de otra fase. Si una solicitud de sanción no se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado ni un tope de gasto.

### Hitos y criterios de salida

| Hito | Cierra con | Estado |
|---|---|---|
| **LCO** — Inception It-4 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | **Concedido** — veredicto del ReviewCoordinator registrado en la Iteration Assessment de Inception |
| **LCA** — Elaboration It-2 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | No iniciado — Elaboration It-1 produce parte de su evidencia, no el hito |
| **IOC** — Construction It-2 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | No iniciado |
| **PR** — Transition It-1 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | No iniciado |

Las cuatro revisiones de hito las convoca el ReviewCoordinator y en ellas el Management Reviewer pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Ningún hito se declara cerrado en este documento.

#### Los seis criterios de salida de LCA — la única lista, con dueño y evidencia

Es la lista de criterios que la puerta de LCA evalúa. **No hay otra en este documento ni en el Software Architecture Document**: la sección «Estado de los criterios del hito, desde la arquitectura» de ese documento verifica contra esta tabla y no declara criterios propios. Los dos criterios que el Software Architecture Document nombraba sin que ningún artefacto los recogiera —la credibilidad del plan de Construction y el gasto real frente al planificado— están aquí, con dueño y evidencia, que es lo que los hacía inverificables.

| # | Criterio de salida de LCA | Dueño | Evidencia que lo cierra | Estado al cerrar It-1 |
|---|---|---|---|---|
| LCA-1 | La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009 | Integrator · Tester | Test Case ejecutado; Test Evaluation Summary con la ejecución y sus defectos | **No cumplido** — el incremento no está integrado y la prueba se ha declarado bloqueada |
| LCA-2 | R001, R004 y R005 tienen su tratamiento ejercido contra un escenario, con la causa de R004 y R005 aceptada y no retirada; R003 acotado en el Risk List sin mitigación del lado del equipo | Tester · Project Manager | Risk List; Test Evaluation Summary | **No cumplido** — ninguno de los cuatro Significant se ha ejercido; R009 tiene disparo observado |
| LCA-3 | El resultado de la validación humana de CON-015 está incorporado como entrada | Project Manager · Software Architect | Risk List (R003) con el valor real medido y reportado aparte; Change Request con lo que la validación obligue a cambiar | **Pendiente de la cola humana** — la validación la hacen Infraestructura con RRHH; no es trabajo del equipo y no se planifica. Techo de 14 días en R003, sin estimación |
| LCA-4 | Los diez casos de uso están especificados y el Design Model fija las dos formas de auditoría y la representación del instante | System Analyst · Designer | Use-Case Model; Design Model | **Cumplido en sustancia** — diez casos especificados y las dos formas fijadas; queda `Use-Case Model#F2` (confirmación de aristas) y `Design Model#F1` (traza de INT-011) |
| LCA-5 | **El plan de Construction es creíble** | Project Manager | Esta tabla §«Construction baselined»: dos iteraciones con nombre, casos de uso asignados y criterio de cierre, sin que ninguna dependa de trabajo de otra fase | **Cumplido** para el plan; su credibilidad se confirma al cerrar It-2, cuando se sepa si la arquitectura ejecutada sostiene el reparto |
| LCA-6 | **El gasto real frente al planificado es aceptable** | Project Manager | Esta tabla §«Gasto y relojes»: el gasto medido de la iteración, el ancla de la que se pronosticó y el pronóstico de It-2, en tokens y en tiempo de agente medido, con la cola humana reportada aparte | **Registrado y no aceptable sin explicación** — It-1 gastó 96 735 222 tokens frente a un pronóstico de 33 M. La cifra se registra, su causa se declara, y aceptar o no el desvío es del stakeholder: CON-009 prohíbe al equipo fijar un tope |

**Por qué LCA-5 y LCA-6 son criterios y no observaciones.** Un hito que se concede sobre una arquitectura ejecutada pero con un plan de Construction que nadie cree, o con un gasto que nadie ha mirado, entrega a la fase siguiente un compromiso que no se sostiene. Los dos tienen dueño —este rol— y evidencia nombrada, y por eso son verificables. Antes de esta corrección no lo eran: existían en el Software Architecture Document y en ningún artefacto más, de modo que quien leyera el plan para saber qué faltaba para LCA recibía una lista incompleta y no podía distinguir un criterio cumplido de uno que nadie había declarado.

**El desvío de gasto de It-1, y lo que este plan hace con él.** El pronóstico de la iteración fue de 33 M tokens, anclado en los 32 869 734 medidos de Inception, y la iteración consumió 96 735 222: 2,9 veces el pronóstico. La causa no es alcance —no se movió una línea— sino que el coste de este sistema escala con la superficie de artefacto viva por las veces que se relee, y esa superficie pasó de 455 723 a 1 016 729 caracteres en una iteración, con el Design Model en 206 726 y el Review Record en 184 523. Cada hallazgo obliga a su dueño a releer un artefacto entero. **El pronóstico se corrige, no la cifra**: y como CON-009 prohíbe al equipo fijar un tope, ni el pronóstico ni el desvío autorizan recortar ni aplazar alcance declarado. Si el stakeholder considera el gasto inaceptable, la decisión es suya y la vía es una petición de cambio; el remedio del equipo ante un retraso sigue siendo otra iteración.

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

### Construction baselined — qué construye cada iteración

La fase de Construction es la que este plan deja fijada. Cada una de sus dos iteraciones lleva nombre, alcance de casos de uso y criterio de cierre; el reparto no se reabre salvo por una petición de cambio aprobada, y el orden de sus casos de uso lo fija la significación arquitectónica que el Software Architecture Document declara, no la preferencia de ningún rol.

**Construction It-1 — los tres subsistemas de dominio contra los sustitutos.** Implementa UC-002, UC-004, UC-005, UC-006, UC-007 y UC-010, que son los que cierran las áreas de noticias y de consulta de fichajes, más la única escritura sobre una persona. El orden interno lo decide una dependencia, no un gusto: UC-005 va antes que UC-006 y UC-007 porque la restricción de unicidad del destacado es de esquema, y editar o despublicar una noticia presupone que publicar existe y que el banner ya tiene una sola bandera que retirar. UC-004 va antes que UC-010 porque la categoría del trabajador se lee desde la pantalla del directorio y el histórico de fichajes es lo que RRHH tiene delante al corregir en It-2.

**Construction It-2 — la exportación, la corrección y la integración.** Implementa UC-008 y UC-009, que son los dos casos de uso cuya prueba depende de que existan marcas corregidas y de que la conversión a hora local se ejerza sobre datos reales, y cierra la integración de los diez casos de uso. Lleva además la medición de NFR-001 contra sus umbrales declarados —3 s de carga y 1 s de ficha—, que es criterio de salida de IOC y no de esta fase.

**Por qué el reparto es ése y no dos bloques arbitrarios.** UC-008 exporta un informe de fichajes y UC-009 corrige o inserta una marca: los dos dependen de que las marcas existan y de que el rastro de corrección esté en pie, y los dos son los que hacen que el CSV signifique algo. Ponerlos en la primera iteración habría obligado a construir el informe antes de tener qué informar.

| Iteración | Casos de uso | Qué cierra | Depende de |
|---|---|---|---|
| Construction It-1 | UC-002, UC-004, UC-005, UC-006, UC-007, UC-010 | Las áreas de noticias y consulta, y la única escritura sobre una persona, con su rastro de una sola forma de auditoría | LCA concedido; la arquitectura ejecutándose de Elaboration It-2 |
| Construction It-2 | UC-008, UC-009 + integración de los diez | La exportación con el borde del mes y la corrección con la segunda forma de auditoría; NFR-001 medido | Construction It-1 |
| Transition It-1 | — | AC-001 a AC-005 verificados, documentación de usuario, notas de entrega, ledger de CR cerrado, entrega sancionada | IOC concedido |

### Iteración en curso — Elaboration iteración 1, plan fino

Es el único plan fino del documento. Los ítems son las etapas que el proceso ejecuta en Elaboration, cada una con el rol que la posee, y **la numeración es una sola y la comparten el diagrama y la tabla de abajo**. **Ningún ítem lleva tamaño** en horas, días, persona-semana ni puntos: la fase no ha cerrado y CON-009 prohíbe al equipo fijar un tope de gasto. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Elaboration iteracion 1 - plan fino: etapas del proceso en orden, con su propietario. El eje es un tramo ordinal, no una duracion medida
hide footbox

[01 Project Manager - Elaboration Planning] lasts 1 day
[02 System Analyst - Use-Case Specification de los diez UC] lasts 1 day
[03 Requirements Specifier - detalle de UC y umbrales de NFR] lasts 1 day
[04 User Interface Designer - Use-Case Storyboard] lasts 1 day
[05 Software Architect - Architecture Baseline y SAD F1] lasts 1 day
[06 Designer - clases de analisis y Design Model] lasts 1 day
[07 Database Designer - persistencia en el Design Model] lasts 1 day
[08 User Interface Designer - Boundary Classes y mapa de navegacion] lasts 1 day
[09 Process Engineer - Development Case y Contribution Guide] lasts 1 day
[10 Implementer - arquitectura ejecutable] lasts 1 day
[11 Code Reviewer - revision de los mecanismos arquitectonicos] lasts 1 day
[12 Software Architect - Architecture Baseline Gate] lasts 1 day
[13 Integrator - Architecture Build y arnes de prueba] lasts 1 day
[14 Test Manager - Test Evaluation Summary y TES F2] lasts 1 day
[15 Test Designer - casos de prueba] lasts 1 day
[16 Tester - ejecucion de la prueba de arquitectura] lasts 1 day
[17 Test Analyst - ideas de prueba y cobertura] lasts 1 day
[18 Deployment Manager - topologia de despliegue en el SAD] lasts 1 day
[19 Configuration Manager - linea base de arquitectura] lasts 1 day
[20 Change Control Manager - Change Control] lasts 1 day
[21 Revision de iteracion Elaboration It-1] lasts 1 day

[02 System Analyst - Use-Case Specification de los diez UC] starts at [01 Project Manager - Elaboration Planning]'s end
[03 Requirements Specifier - detalle de UC y umbrales de NFR] starts at [02 System Analyst - Use-Case Specification de los diez UC]'s end
[04 User Interface Designer - Use-Case Storyboard] starts at [03 Requirements Specifier - detalle de UC y umbrales de NFR]'s end
[05 Software Architect - Architecture Baseline y SAD F1] starts at [04 User Interface Designer - Use-Case Storyboard]'s end
[06 Designer - clases de analisis y Design Model] starts at [05 Software Architect - Architecture Baseline y SAD F1]'s end
[07 Database Designer - persistencia en el Design Model] starts at [06 Designer - clases de analisis y Design Model]'s end
[08 User Interface Designer - Boundary Classes y mapa de navegacion] starts at [06 Designer - clases de analisis y Design Model]'s end
[09 Process Engineer - Development Case y Contribution Guide] starts at [07 Database Designer - persistencia en el Design Model]'s end
[10 Implementer - arquitectura ejecutable] starts at [09 Process Engineer - Development Case y Contribution Guide]'s end
[11 Code Reviewer - revision de los mecanismos arquitectonicos] starts at [10 Implementer - arquitectura ejecutable]'s end
[12 Software Architect - Architecture Baseline Gate] starts at [11 Code Reviewer - revision de los mecanismos arquitectonicos]'s end
[13 Integrator - Architecture Build y arnes de prueba] starts at [12 Software Architect - Architecture Baseline Gate]'s end
[14 Test Manager - Test Evaluation Summary y TES F2] starts at [13 Integrator - Architecture Build y arnes de prueba]'s end
[18 Deployment Manager - topologia de despliegue en el SAD] starts at [13 Integrator - Architecture Build y arnes de prueba]'s end
[15 Test Designer - casos de prueba] starts at [14 Test Manager - Test Evaluation Summary y TES F2]'s end
[16 Tester - ejecucion de la prueba de arquitectura] starts at [15 Test Designer - casos de prueba]'s end
[17 Test Analyst - ideas de prueba y cobertura] starts at [16 Tester - ejecucion de la prueba de arquitectura]'s end
[19 Configuration Manager - linea base de arquitectura] starts at [17 Test Analyst - ideas de prueba y cobertura]'s end
[20 Change Control Manager - Change Control] starts at [19 Configuration Manager - linea base de arquitectura]'s end
[21 Revision de iteracion Elaboration It-1] starts at [20 Change Control Manager - Change Control]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Elaboration Planning: roadmap con Construction baselined, plan fino de la iteración y reapreciación del Risk List | Project Manager | **este** Iteration Plan · Risk List | — | — |
| 2 | Especificación de los diez casos de uso contra los requisitos ya declarados | System Analyst | Use-Case Model · Supplementary Specification · Vision | — | 1 |
| 3 | Detalle de casos de uso y umbrales de los NFR | Requirements Specifier | Use-Case Model · Supplementary Specification | — | 2 |
| 4 | Storyboard de los casos de uso | User Interface Designer | Use-Case Model · Supplementary Specification | — | 3 |
| 5 | Architecture Baseline y corrección del recuento de rutas auditadas | Software Architect | Software Architecture Document | `Software Architecture Document#F1` | 4 |
| 6 | Clases de análisis y Design Model, con las dos formas de auditoría y el instante sin ambigüedad | Designer | Design Model | — | 5 |
| 7 | Persistencia de las cinco clases de entidad como sección del Design Model | Database Designer | Design Model | — | 6 |
| 8 | Boundary classes y mapa de navegación | User Interface Designer | Design Model | — | 6 |
| 9 | Development Case y contrato de contribución | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | — | 7 |
| 10 | Arquitectura ejecutable contra los sustitutos | Implementer | Implementation Model en el SCM | — | 9 |
| 11 | Revisión de código de los mecanismos arquitectónicos | Code Reviewer | Review Record | — | 10 |
| 12 | Architecture Baseline Gate | Software Architect | Software Architecture Document | — | 11 |
| 13 | Architecture Build y **arnés de prueba**: emisor OIDC de prueba, directorio de prueba con huecos y un proyecto de prueba por subsistema que la CI ejecute | Integrator | Implementation Model en el SCM | R009 | 12 |
| 14 | Test Evaluation Summary, sin recuento del ledger ajeno ni relato de sus propias ediciones | Test Manager | Test Evaluation Summary | `Test Evaluation Summary#F2` | 13 |
| 15 | Casos de prueba, con los cuatro de AC-005 por separado y la noche del cambio de hora | Test Designer | Test Case | R005, R007, R009 | 14 |
| 16 | Ejecución de la prueba de arquitectura contra los sustitutos | Tester | Test Case | R001, R005, R009 | 15 |
| 17 | Ideas de prueba y análisis de cobertura | Test Analyst | Test Case | — | 16 |
| 18 | Topología de despliegue como sección del Software Architecture Document | Deployment Manager | Software Architecture Document | — | 13 |
| 19 | Línea base de arquitectura — primera etiqueta del proyecto | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | — | 17 |
| 20 | Change Control | Change Control Manager | Change Request | — | 19 |
| 21 | Revisión de iteración Elaboration It-1 | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de iteración; hallazgos en el Review Record | — | 20 |

**Los ítems 2 a 4 van en serie aunque los tres toquen los mismos documentos, y es deliberado.** El System Analyst escribe la especificación de los diez casos de uso; el Requirements Specifier detalla los umbrales de los NFR sobre esa especificación; el User Interface Designer dibuja el storyboard sobre umbrales que ya existen. Invertir el orden haría que el storyboard se dibujara contra umbrales que después cambian.

**El ítem 13 es el que convierte esta iteración en verificable.** Sin el arnés —las tres piezas— el ítem 16 no ejecuta nada, y una prueba que no ejecuta no sostiene un criterio de salida. Por eso el arnés es etapa propia del Integrator y no una tarea escondida dentro de la prueba: si falta, se ve en el plan y no en el informe.

**El ítem 21 no declara el hito.** Cierra la iteración; la sanción de LCA se pide en Elaboration It-2 sobre la arquitectura ejecutándose y probada. Pedirla aquí sería pedirla sobre una arquitectura que acaba de empezar a moverse.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio hasta la puerta. Cada tramo lleva su pronóstico de gasto, anclado en la fase cerrada: la cifra total sale de los 32 869 734 tokens medidos de Inception, y el reparto entre tramos es `[ASSUMPTION — requires validation]` porque es la primera iteración de la fase y no hay actual medido de Elaboration del que repartir. El reparto sigue la superficie viva que cada tramo relee —Analysis & Design es la disciplina Critical y la que más documento produce y relee— y no un reparto por número de roles.

```plantuml
@startuml
title Elaboration iteracion 1 - cadena critica: tramos de agente secuenciales, con su pronostico de gasto anclado en la fase cerrada
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Fase Inception cerrada y sancionada;
note right
  Ancla medida, no velocidad: la fase cerrada costo
  32 869 734 tokens y 59 min de trabajo de agente
  en dos registros de 33 y 26 min. De esa cifra se
  pronostica esta iteracion. La cola del stakeholder
  en la fase cerrada fue de 23 min y 1,5 h, aparte.
end note

partition "Tramo 1 - Project Management | pronostico 2 M tokens" {
  :Project Manager - Elaboration Planning;
  :Iteration Plan con el cronograma de Construction baselined y el plan fino de esta iteracion;
  :Risk List - R006 y R007 retirados con la seccion que elimino su causa, y R009 y R010 levantados;
}

partition "Tramo 2 - Requirements (High) | pronostico 5 M tokens" {
  :System Analyst - Use-Case Specification de los diez UC;
  :Requirements Specifier - detalle de UC y umbrales de NFR;
  :User Interface Designer - Use-Case Storyboard;
}

partition "Tramo 3 - Analysis and Design (Critical) | pronostico 14 M tokens" {
  :Software Architect - Architecture Baseline y correccion de SAD F1;
  :Designer - clases de analisis y Design Model con las dos formas de auditoria;
  :Database Designer - cinco clases de entidad persistidas en el Design Model;
  :User Interface Designer - Boundary Classes y mapa de navegacion;
}

partition "Tramo 4 - Environment (Medium) | pronostico 1,5 M tokens" {
  :Process Engineer - Development Case y docs/CONTRIBUTING.md;
}

partition "Tramo 5 - Implementation (Medium) | pronostico 5 M tokens" {
  :Implementer - arquitectura ejecutable en el SCM;
  :Code Reviewer - revision de los mecanismos arquitectonicos;
  :Software Architect - Architecture Baseline Gate;
  :Integrator - Architecture Build y arnes de prueba;
}

partition "Tramo 6 - Test (Medium) y Deployment (Low) | pronostico 4 M tokens" {
  fork
    :Test Manager - Test Evaluation Summary sin recuento del ledger;
    :Test Designer - casos de prueba, los cuatro de AC-005 por separado;
    :Tester - ejecucion de la prueba de arquitectura contra los sustitutos;
  fork again
    :Deployment Manager - topologia de despliegue como seccion del SAD;
  end fork
}

partition "Tramo 7 - Config y Change Management (Medium) | pronostico 1,5 M tokens" {
  fork
    :Configuration Manager - linea base de arquitectura, primera etiqueta del proyecto;
  fork again
    :Change Control Manager - Change Control;
  end fork
}

partition "Puerta - revision de iteracion Elaboration It-1" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :ReviewCoordinator;
}

:Veredicto de la revision de iteracion;
note right
  Total pronosticado de la iteracion: 33 M tokens,
  anclado en los 32 869 734 medidos de la fase
  cerrada, y en el reparto la superficie viva que
  cada tramo relee. El reparto por tramo es
  ASSUMPTION - requires validation: la primera
  iteracion de Elaboration que cierre lo sustituye.

  La sancion de LCA se pide en Elaboration It-2,
  no aqui: esta puerta cierra la iteracion.

  El gate humano CON-015 no aparece: no es trabajo
  del equipo. Su cola se acota en el Risk List (R003)
  con techo de 14 dias, y vive en DIAS DE COLA, que
  no se suman a los tokens ni al tiempo de agente.
end note
stop
@enduml
```

### Gasto y relojes — lo que se pronostica y lo que no

Se mantienen dos cantidades, siempre **en paralelo y nunca sumadas**.

| Cantidad | Qué es | Estado en esta iteración |
|---|---|---|
| **Trabajo de agente — tokens** | el gasto medido de la fase cerrada, del que se pronostica | **Ancla medida:** Inception cerró con **32 869 734 tokens** en sus cuatro iteraciones. Pronóstico de esta iteración: **33 M tokens**, con el reparto por tramo del diagrama marcado `[ASSUMPTION — requires validation]` hasta que una iteración de la fase cierre. CON-009 prohíbe fijar un tope a partir de esta cifra |
| **Trabajo de agente — tiempo transcurrido medido** | el reloj del trabajo del sistema, sin la espera | **Ancla medida:** la fase cerrada registra **33 min** y **26 min** de trabajo de agente en sus dos últimas iteraciones. No se extrapola a una duración de esta iteración: el sistema mide la que ocurra |
| **Cola humana** | espera de una persona, en días de cola | **Un solo gate acotado:** la validación de CON-015 (Infraestructura con RRHH) antes del cierre de Elaboration, con techo de 14 días en el Risk List (R003), sin estimación y sin fecha proyectada. En la fase cerrada la cola del stakeholder fue de 23 min y 1,5 h, y esa cifra describe lo ocurrido, no lo que ocurrirá. **No se suma con los tokens ni con el tiempo de agente** |

El alcance declarado no se recorta ni se aplaza para caber en una estimación: si el proyecto se retrasa, el recurso es **otra iteración**, y reducir alcance es una petición de cambio que decide el stakeholder.

**Por qué el pronóstico es casi el de la fase cerrada y no un múltiplo mayor.** Inception costó 32,8 M tokens corrigiendo documentos que se releen enteros, cuatro veces. Elaboration produce más documento nuevo —el Design Model es la superficie más grande de la fase— pero relee menos veces, porque el trabajo de esta iteración es construir sobre una decisión en vez de corregirla. Un pronóstico muy por encima del de la fase cerrada sería una estimación disfrazada; uno muy por debajo ignoraría que el Design Model es más grande que cualquier documento de Inception. La cifra se corrige en cuanto una iteración de Elaboration cierre.

### Iteración siguiente, en construcción — Elaboration iteración 2

Se enuncia en grueso; su plan fino se escribe cuando esta iteración cierre y su resultado se lea. Planificarla en detalle ahora sería especulación sobre un resultado que aún no existe.

**Objetivo:** cerrar la fase con la arquitectura ejecutándose, probada y sancionada, y con la validación humana de CON-015 incorporada como entrada.

**Qué lleva:** el rework que esta iteración deje abierto; el Architecture Build completo sobre los tres casos de uso significativos; la repetición de la prueba con el escenario de corte de red y el de reloj desviado ya sobre el arnés estable; la incorporación del resultado de CON-015 cuando llegue; y la **solicitud de sanción de LCA** por el Management Reviewer, con su veredicto del ReviewCoordinator.

**Qué no lleva:** ningún caso de uso de Construction. Si la validación de CON-015 no ha llegado al abrirse, el remedio es esperar dentro del techo de 14 días acotado en R003 —el equipo sigue trabajando contra sustitutos— y, agotado el techo, escalar y abrir otra iteración; nunca cerrar la fase sin el gate ni recortar alcance.

### Iteración en curso — Elaboration iteración 2, plan fino

Es el único plan fino del documento. Los ítems son las etapas que el proceso ejecuta en Elaboration y el trabajo que el ledger abierto de Elaboration It-1 convierte en obligatorio, cada uno con el rol que lo posee; **la numeración es una sola y la comparten el diagrama y la tabla**. **Ningún ítem lleva tamaño** en horas, días, persona-semana ni puntos: la fase no ha cerrado y CON-009 prohíbe al equipo fijar un tope de gasto. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Elaboration iteracion 2 - plan fino: items en orden, con su propietario. El eje es un tramo ordinal, no una duracion medida
hide footbox

[01 Software Architect - dictamen de identidad, CR 4] lasts 1 day
[02 Integrator - arnes de prueba sin depender de la puerta de codigo] lasts 1 day
[03 Implementer - grafo, capa visual, identidad, configuracion] lasts 1 day
[04 Implementer - cola de reintento con enviador inyectable] lasts 1 day
[05 Integrator - integracion del incremento y CI en la rama] lasts 1 day
[06 Code Reviewer - revision del PR de cierre] lasts 1 day
[07 System Analyst - confirmacion de las aristas Realizes] lasts 1 day
[08 Designer - traza de INT-011] lasts 1 day
[09 Tester - ejecucion de la prueba de arquitectura] lasts 1 day
[10 Test Manager - Test Evaluation Summary] lasts 1 day
[11 Configuration Manager - primera etiqueta del proyecto] lasts 1 day
[12 Management Reviewer - solicitud de sancion LCA] lasts 1 day
[13 Revision de hito LCA] lasts 1 day

[02 Integrator - arnes de prueba sin depender de la puerta de codigo] starts at [01 Software Architect - dictamen de identidad, CR 4]'s end
[03 Implementer - grafo, capa visual, identidad, configuracion] starts at [01 Software Architect - dictamen de identidad, CR 4]'s end
[04 Implementer - cola de reintento con enviador inyectable] starts at [03 Implementer - grafo, capa visual, identidad, configuracion]'s end
[05 Integrator - integracion del incremento y CI en la rama] starts at [02 Integrator - arnes de prueba sin depender de la puerta de codigo]'s end
[05 Integrator - integracion del incremento y CI en la rama] starts at [04 Implementer - cola de reintento con enviador inyectable]'s end
[06 Code Reviewer - revision del PR de cierre] starts at [05 Integrator - integracion del incremento y CI en la rama]'s end
[07 System Analyst - confirmacion de las aristas Realizes] starts at [06 Code Reviewer - revision del PR de cierre]'s end
[08 Designer - traza de INT-011] starts at [07 System Analyst - confirmacion de las aristas Realizes]'s end
[09 Tester - ejecucion de la prueba de arquitectura] starts at [08 Designer - traza de INT-011]'s end
[10 Test Manager - Test Evaluation Summary] starts at [09 Tester - ejecucion de la prueba de arquitectura]'s end
[11 Configuration Manager - primera etiqueta del proyecto] starts at [10 Test Manager - Test Evaluation Summary]'s end
[12 Management Reviewer - solicitud de sancion LCA] starts at [11 Configuration Manager - primera etiqueta del proyecto]'s end
[13 Revision de hito LCA] starts at [12 Management Reviewer - solicitud de sancion LCA]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Dictaminar dónde vive el sustituto de CON-014 respecto del mecanismo real y qué contrato de nivel de permiso sobrevive a un token sin claim | Software Architect | Software Architecture Document | `Implementation Model#F3` · CR #4 | — |
| 2 | Levantar las tres piezas del arnés **antes** de la puerta de código: proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos | Integrator | Implementation Model en el SCM | R009 · CR #3 | 1 |
| 3 | Grafo de módulos conforme a la vista de implementación del SAD, capa visual conforme a CON-019, nivel de permiso resuelto desde el token, configuración validada al arrancar | Implementer | Implementation Model en el SCM | `Implementation Model#F1`, `#F2`, `#F4` · CR #5, #6, #7 | 1 |
| 4 | Cola de reintento como unidad con enviador inyectable, y sus tres situaciones sin red real: red cortada, POST repetido con la misma clave y techo de cinco minutos agotado | Implementer | Implementation Model en el SCM | `Implementation Model#F5` · CR #5 | 3 |
| 5 | Integrar el incremento y hacer que la rama de integración registre ejecución de CI | Integrator | Implementation Model en el SCM | `Implementation Model#F1` (lente técnica) · CR #3 | 2, 4 |
| 6 | Revisión del PR de cierre | Code Reviewer | Review Record | — | 5 |
| 7 | Confirmar las nueve aristas `Realizes` de COMP-005 y COMP-006 contra el contrato vigente de cada componente | System Analyst | Use-Case Model | `Use-Case Model#F2` | 6 |
| 8 | Registrar `CON-006` y `CON-012` hacia `INT-011` en la tabla de traza | Designer | Design Model | `Design Model#F1` | 7 |
| 9 | Ejecución de la prueba de arquitectura contra los sustitutos: UC-001, UC-003 y UC-009 | Tester | Test Case | R001, R005, R009 · LCA-1, LCA-2 | 8 |
| 10 | Test Evaluation Summary con la ejecución, sus defectos y la propiedad que sus secciones enuncian | Test Manager | Test Evaluation Summary | `Test Evaluation Summary#F2` | 9 |
| 11 | Primera etiqueta del proyecto como línea base de arquitectura | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | LCA-5 | 10 |
| 12 | Solicitud de sanción de LCA con el ledger entero dentro de la pregunta | Management Reviewer | veredicto de hito; hallazgos en el Review Record | LCA-6 | 11 |
| 13 | Revisión de hito LCA | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito | — | 12 |

**Los ítems 2 y 3 corren en paralelo con el ítem 1 ya resuelto, y el 2 no espera al 4.** Es la corrección de fondo del fracaso de It-1: el arnés colgaba de la puerta de código, así que una revisión con cambios solicitados dejaba al arnés sin levantar y la prueba sin nada que ejecutar. El arnés es condición de la prueba y no consecuencia del código aprobado, y por eso se levanta en paralelo con la corrección de los defectos de código y no después.

**El ítem 1 va primero porque desbloquea cuatro de los siete hallazgos de código.** `Implementation Model#F3` —el nivel de permiso resuelto desde una cabecera que escribe el cliente— es el primero del orden de rework por una razón verificable: mientras el nivel privilegiado se resuelva desde el cliente, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada. Es también la CR #4, `severity:blocker`, aparcada con `needs-architect-review` y sin `cr:approved`: el dictamen es previo a la aprobación, no parte de ella.

**La traza y la prueba van después de la integración, y ese orden no es negociable.** El System Analyst no puede confirmar una arista `Realizes` contra un componente cuya versión no está integrada, y el Tester no puede ejecutar contra un árbol que no compila. Poner la prueba antes sería pedirle a la disciplina de prueba que sustituya la ausencia de ejecución por una lectura del código, que es justo lo que el Test Evaluation Summary de It-1 se negó a hacer y lo que `SS-R-09` prohíbe.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio hasta la puerta, con su extrapolación de gasto. **La extrapolación es `[ASSUMPTION — requires validation]`:** Elaboration no ha cerrado, así que no existe registro de fase del que pronosticar, y lo único medido es la iteración It-1 —96 735 222 tokens y 2:23:15 de trabajo de agente—. De ese actual se extrapola, y el reparto sigue la superficie viva que cada tramo relee.

```plantuml
@startuml
title Elaboration iteracion 2 - cadena critica: el arnes deja de colgar de la puerta de codigo, con el gasto anclado en el actual medido de It-1
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Elaboration iteracion 1 cerrada sin sancion - LCA requiere otra iteracion;
note right
  Actual medido de It-1: 96 735 222 tokens y 2:23:15 de
  trabajo de agente, con 12:06:51 de cola del stakeholder.
  De esa cifra se extrapola, y la extrapolacion lleva
  ASSUMPTION - requires validation porque Elaboration no
  ha cerrado: no hay registro de fase del que pronosticar.
  No es un tope - CON-009 prohibe fijarlo - y no se suma
  con la cola.
end note

partition "Tramo 1 - Software Architect | extrapolacion 6 M" {
  :Dictamen de donde vive el sustituto de CON-014 y que contrato de nivel de permiso sobrevive a un token sin claim;
  :Desbloquea CR 4, que es severity:blocker y no esta aprobada;
}

partition "Tramo 2 - Implementation, el arnes en paralelo con la correccion | extrapolacion 34 M" {
  fork
    :Integrator - proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos;
  fork again
    :Implementer - grafo de modulos conforme al SAD, capa visual conforme a CON-019, configuracion validada al arrancar, nivel de permiso desde el token;
  end fork
  :Implementer - cola de reintento con enviador inyectable y sus tres situaciones;
}

partition "Tramo 3 - integracion y revision | extrapolacion 12 M" {
  :Integrator - integracion del incremento y CI en la rama de integracion;
  :Code Reviewer - revision del PR de cierre;
}

partition "Tramo 4 - traza y prueba | extrapolacion 24 M" {
  :System Analyst - confirmacion de las aristas Realizes de COMP-005 y COMP-006;
  :Designer - traza de INT-011;
  :Tester - ejecucion de la prueba de arquitectura contra los sustitutos;
  :Test Manager - Test Evaluation Summary con la ejecucion y sus defectos;
}

partition "Tramo 5 - linea base y puerta | extrapolacion 9 M" {
  :Configuration Manager - primera etiqueta del proyecto;
  :Management Reviewer - solicitud de sancion LCA, con el ledger entero dentro de la pregunta;
}

:Sancion de LCA evaluada por el stakeholder;
note right
  Esta iteracion si pide la sancion, y la pide una sola vez.
  La puerta humana CON-015 no aparece como etapa ni como
  recurso: no es trabajo del equipo. Su cola se acota en
  R003 con techo de 14 dias, en DIAS DE COLA.
end note
stop
@enduml
```

## Resources
**Perfil de roles de agente por fase.** El perfil no adelanta trabajo de otra fase y no incluye a ningún rol cuya disciplina el Development Case declare inactiva. Business Modeling no aparece: `business-process-led = false`. Tampoco el Capsule Designer: `real-time-system = false`. La puerta humana de CON-015 no es un recurso del equipo.

| Fase | Roles de agente que trabajan | Iteraciones |
|---|---|---|
| Inception | Process Engineer · System Analyst · Project Manager · Software Architect · Integrator · Test Manager · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 4 |
| Elaboration | System Analyst · Requirements Specifier · User Interface Designer · Software Architect · Designer · Database Designer · Process Engineer · Project Manager · Implementer · Code Reviewer · Integrator · Test Manager · Test Designer · Tester · Test Analyst · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Construction | Process Engineer · System Analyst · Requirements Specifier · Designer · Database Designer · User Interface Designer · Software Architect · Implementer · Code Reviewer · Integrator · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Technical Writer · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Transition | Process Engineer · Deployment Manager · Technical Writer · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Implementer · Code Reviewer · Integrator · System Analyst · Designer · Database Designer · Software Architect · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 1 |

**Dos roles con trabajo y sin artefacto propio, y no son una omisión.** El **Database Designer** trabaja y su salida es la sección de persistencia del Design Model: el disparador de Data Model no se cumple —cinco clases de entidad persistidas, por debajo de diez— y su propiedad del CORE no se reasigna. El **User Interface Designer** aparece dos veces en Elaboration porque ejecuta dos etapas distintas —el storyboard y las boundary classes— y ninguna de las dos produce un artefacto propio: la primera toca el Use-Case Model y la segunda el Design Model.

**Roles por tramo de esta iteración.** El perfil de arriba es el de la fase; el reparto del trabajo concreto está en la tabla del plan fino, y las dependencias entre ítems son las de su diagrama.

| Tramo | Disciplina (intensidad) | Rol | Ítems que ejecuta |
|---|---|---|---|
| 1 | Project Management (Medium) | Project Manager | 1 |
| 2 | Requirements (High) | System Analyst · Requirements Specifier · User Interface Designer | 2 · 3 · 4 |
| 3 | Analysis & Design (Critical) | Software Architect · Designer · Database Designer · User Interface Designer | 5 · 6 · 7 · 8 |
| 4 | Environment (Medium) | Process Engineer | 9 |
| 5 | Implementation (Medium) | Implementer · Code Reviewer · Software Architect · Integrator | 10 · 11 · 12 · 13 |
| 6 | Test (Medium) · Deployment (Low) | Test Manager · Test Designer · Tester · Test Analyst · Deployment Manager | 14 · 15 · 16 · 17 · 18 |
| 7 | Configuration & Change Management (Medium) | Configuration Manager · Change Control Manager | 19 · 20 |
| Puerta | Revisión de iteración | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 21 |

Un rol que figura en el perfil de la fase y no en esta tabla no trabaja en esta iteración: su trabajo es de otra etapa de la fase.

**Paralelismo.** Los ítems 7 y 8 corren en paralelo porque son dos secciones distintas del Design Model con dueños distintos y ninguna lee la de la otra. El ítem 18 corre en paralelo con la cadena de prueba porque produce una sección del Software Architecture Document que la prueba no lee. No se añade ningún rol a la iteración para acortarla: la espera de esta fase está en la puerta humana de CON-015 y en la revisión, no en la cadena de agente, y añadir agentes multiplicaría el gasto sin acortar ninguna de las dos esperas.

**Reparto de la iteración por disciplina, y el peso de Analysis & Design.** Analysis & Design es la disciplina Critical de la fase y consume el 42 % del pronóstico de la iteración —14 de 33 M tokens— porque es la que produce y relee el documento más grande: el Design Model, con 47 clases de diseño, 11 interfaces y 5 clases de entidad persistidas. Requirements consume el 15 %, Implementation el 15 %, Test y Deployment el 12 %, Project Management el 6 %, Environment el 5 % y Configuration & Change Management el 5 %. Ese reparto es `[ASSUMPTION — requires validation]`: es la primera iteración de la fase y el gasto real de Elaboration lo sustituye cuando cierre.

## Use Cases and Scenarios Addressed
**Los diez casos de uso quedan especificados en esta iteración. Tres se ejecutan contra los sustitutos, y la selección no cambia.** La elige la significación arquitectónica que el Software Architecture Document declara en su vista de casos de uso, no la preferencia de ningún rol: son los que deciden dónde se sella la marca, cómo se proyecta un dato que no se copia y qué forma tiene el rastro de auditoría. Los siete restantes se implementan en Construction, con su iteración nombrada.

| Caso de uso | Origen | Esta iteración | Qué ejerce | Iteración que lo implementa |
|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | **Especificado y ejecutado** | El instante sellado por el cliente (CON-021), el rechazo del duplicado por clave de idempotencia y el reintento de hasta cinco minutos (CON-022, AC-005). R005 y R004 | Elaboration It-1 |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | **Especificado y ejecutado** | La segunda forma de auditoría —autor, instante del acto, valor anterior y motivo— y la atomicidad de acción más rastro. R006 | Elaboration It-1 |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | **Especificado y ejecutado** | La proyección de AD sin copia (CON-012) y el comportamiento con puesto o extensión vacíos. R001, R004 | Elaboration It-1 |
| UC-002 Leer Noticias | FR-004, FR-012 | Especificado, no ejecutado | El filtro por categoría y el aviso de sin conexión sin caché local. R008 | Construction It-1 |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | Especificado, no ejecutado | El estado del día como consulta sobre fichajes abiertos. R005 | Construction It-1 |
| UC-005 Publicar Noticia | FR-005, FR-008 | Especificado, no ejecutado | El destacado como restricción de unicidad sobre una bandera manual. R006, R008 | Construction It-1 |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | Especificado, no ejecutado | La ruta auditada de la edición, sin valor anterior ni motivo. R006 | Construction It-1 |
| UC-007 Despublicar Noticia | FR-007 | Especificado, no ejecutado | Despublicar como cambio de estado, nunca borrado. R006 | Construction It-1 |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | Especificado, no ejecutado | El borde del mes natural en Europe/Madrid y la conversión única. R007 | Construction It-2 |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | Especificado, no ejecutado | La única escritura sobre una persona y su rastro de una sola forma. R006, R008 | Construction It-1 |

**Por qué UC-009 se ejecuta y no sólo se especifica.** Es la única ruta del portal que escribe marca y rastro en la misma transacción, y es donde NFR-003 y ADR-004 se juegan el resultado. Si la atomicidad se descubre rota en Construction, el rastro ya tiene marcas escritas sin su registro de corrección, y eso no se arregla con código: se arregla con datos. Se ejerce en la fase donde corregirlo es barato.

**Por qué UC-008 no se ejecuta en esta fase aunque su riesgo (R007) ya esté retirado.** Retirar el riesgo significa que la decisión sobre la representación del instante está tomada; no significa que el CSV exista. El caso de prueba de la noche del cambio de hora se escribe en esta iteración —ítem 15— y se ejecuta en Construction It-2, sobre la exportación construida. Ejecutarlo ahora sería probar un informe que no se ha construido.

**Casos de uso que no se planifican, y por qué.** No se planifica ningún caso de uso de autenticación, de auditoría ni de sincronización: son restricciones transversales de la Supplementary Specification, incluidas desde cada caso de uso, y tratarlos como procesos de usuario sería añadir alcance que el stakeholder no declaró. No se planifica ningún caso de uso de arranque, de siembra de datos ni de estado del sistema: el portal arranca vacío (CON-018) y no hay nada que cargar.

## Evaluation Criteria
Dos capas, y se mantienen separadas: **los cinco criterios de aceptación declarados**, cada uno con la iteración en la que se verifica y la evidencia que lo cierra; y **los criterios de salida de esta iteración**, que son los que la revisión evalúa. Un criterio de aceptación que no se verifica aquí no queda huérfano: tiene su iteración nombrada sobre el roadmap de este documento.

### Los cinco criterios de aceptación declarados

Ninguno se verifica por completo en Elaboration It-1, y tres empiezan a verificarse aquí. Declarar verificado uno de ellos sería declarar verificado lo que nadie ha ejecutado con un empleado real.

| AC | Enunciado | Qué hace esta iteración | Dónde se verifica por completo | Evidencia que lo cierra |
|---|---|---|---|---|
| AC-001 | Un empleado puede fichar entrada y salida sin ayuda de RRHH ni del equipo de desarrollo | **Primer recorrido contra los sustitutos:** UC-001 se especifica y se ejecuta en la prueba de arquitectura, entrada y salida, sin intervención de nadie del proyecto (ítems 15 y 16) | Elaboration It-1 (recorrido contra sustitutos) y PR (con empleado real) | Prueba de UC-001 contra los sustitutos, con el recorrido completo y sin intervención manual |
| AC-002 | Un Administrador de RRHH puede publicar una noticia sin asistencia técnica | **Nada.** UC-005 se especifica, no se ejecuta: no hay pantalla de publicar en esta fase | Construction It-1 | Prueba de UC-005 ejecutada por el actor «RRHH», sin que ningún rol del proyecto toque la pantalla |
| AC-003 | Cualquier empleado encuentra el teléfono o el email de un compañero en menos de 10 segundos | **Verificado contra el directorio sustituto:** UC-003 se ejecuta con entradas que traen puesto y extensión vacíos, y se mide del acceso al directorio al dato encontrado (ítems 15 y 16) | Elaboration It-1 (contra el sustituto) y PR (con empleado real) | Medición del recorrido sobre la proyección de UC-003, con los cuatro estados vacíos de SS-U-13 |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación previa | **Parcial:** el escenario de primer uso sin instrucción previa se escribe como caso de prueba (ítem 15) y se ejecuta contra el sustituto; el 80 % sobre 200 empleados no se mide en una fase sin usuarios | Construction It-2 y PR | Escenario de primer uso sin instrucción previa en la prueba de cada iteración, que es como se detecta R002; la cifra sobre la plantilla, en producción |
| AC-005 | Un fichaje hecho mientras la red corporativa está caída hasta 5 minutos no se pierde, y al restablecerse queda registrado con la hora en que el empleado pulsó el botón, sin duplicarse | **Verificado contra los sustitutos, y con sus cuatro propiedades por separado:** el corte de red, el reintento dentro de los cinco minutos, la hora del cliente conservada y el rechazo del duplicado (ítems 15 y 16) | Elaboration It-1 y se repite en cada iteración | Los cuatro casos de prueba de SS-R-09, uno por propiedad, con clave de idempotencia repetida y reloj de cliente desviado |

**AC-001, AC-003 y AC-005 se verifican aquí contra sustitutos y se repiten en el PR con personas reales.** La diferencia importa: contra el sustituto se prueba que el mecanismo funciona; con un empleado real se prueba que funciona para él. Lo primero es de esta fase, lo segundo no.

### Los criterios de salida de esta iteración

La iteración cierra cuando **todos** se cumplen. Los evalúan los revisores de la iteración; ninguno de ellos declara el hito LCA, que se pide en Elaboration It-2.

| # | Criterio de salida | Evidencia |
|---|---|---|
| E1 | La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009: los tres recorren su camino completo en la prueba de arquitectura | Test Case ejecutado; Test Evaluation Summary |
| E2 | El arnés de prueba está en pie y la CI del proyecto **ejecuta** la prueba: existe un proyecto de prueba por subsistema, un emisor OIDC de prueba y un directorio de prueba con entradas de puesto y extensión vacíos desde la primera ejecución — condición de cierre de R009 | Implementation Model en el SCM; la ejecución de CI del proyecto; Test Evaluation Summary |
| E3 | Los cuatro riesgos Significant están ejercidos contra un escenario y **ninguno se declara retirado**: R001 con huecos de puesto y extensión reales en la prueba, R004 con los valores de conexión en configuración, R005 con reloj de cliente desviado, y R003 acotado en el Risk List sin mitigación del lado del equipo | Risk List; Test Evaluation Summary |
| E4 | R006 y R007 constan retirados en el Risk List con la cita de la sección y del artefacto que eliminó su causa, y no por decisión del equipo | Risk List; Design Model; Software Architecture Document |
| E5 | Los diez casos de uso están especificados, cada uno contra un requisito declarado, y ninguno introduce alcance que un FR no declare | Use-Case Model; Supplementary Specification |
| E6 | El Design Model fija las dos formas de auditoría sin campos opcionales compartidos, y la representación del instante sin ambigüedad con sus dos únicos puntos de conversión | Design Model |
| E7 | Ninguna celda del Software Architecture Document cuenta rutas o elementos sin coincidir con el requisito que la sostiene; en particular la fila de atomicidad enumera las cinco rutas de NFR-003 — condición de cierre de `Software Architecture Document#F1` | Software Architecture Document |
| E8 | El Test Evaluation Summary no cuenta los hallazgos del ledger ni relata sus propias ediciones, y conserva la propiedad que esas secciones enuncian — condición de cierre de `Test Evaluation Summary#F2` | Test Evaluation Summary |
| E9 | Existe la primera etiqueta del proyecto como línea base de arquitectura, y el ledger de Change Request está abierto | `docs/BRANCHING_STRATEGY.md`; Change Request; el repositorio |
| E10 | Los riesgos siguen clasificados con su banda derivada del producto, toda aceptación Significant consta con la concesión de STK-001 y su condición, y ningún riesgo se ha cerrado por decisión del equipo | Risk List |
| E11 | Ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide, y ningún pronóstico de gasto se presenta como tope ni como fecha proyectada | este Iteration Plan |
| E12 | Ninguna etapa, rol ni criterio de salida de esta iteración adelanta trabajo de una fase posterior: no hay implementación de UC-002 a UC-008 ni de UC-010, ni medición de NFR-001 contra sus umbrales, ni verificación de AC-002 ni de AC-004 con usuarios | Test Case; Test Evaluation Summary; este Iteration Plan |
| E13 | El resultado de la iteración se somete a revisión por las cuatro lentes y su veredicto consta como del ReviewCoordinator; la sanción de LCA **no** se solicita en esta iteración | Review Record; el acta de la revisión de iteración |

E2 y E3 son los dos criterios que esta iteración puede fallar de forma honesta: si el arnés no está en pie, la prueba se declara **bloqueada** y se escala, y no se sustituye por una lectura del código. E7 y E8 son las condiciones de cierre de los dos Minor que el hito LCO dejó abiertos, cada una con su artefacto.

**Ninguna Change Request se abre por estos criterios.** Todo lo que esta iteración hace es trabajo planificado de la fase dentro del alcance declarado; ninguno toca una línea de alcance. Si un control del diseño a medida apareciera sin FR que lo declare, entraría por la vía que R008 fija —registrado en el artefacto donde vive su elemento, y escalado como `[SCOPE_QUESTION]` sólo si añade una capacidad— y no por una CR de iniciativa del equipo.

