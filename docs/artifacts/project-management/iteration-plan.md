## Document Control
- **Phase:** Inception
- **Status:** Plan fino vigente de Inception iteración 3 — el plan que asigna el trabajo con que se solicitan los dos Major y el Minor abiertos del hito LCO
- **Milestone Target:** LCO — no alcanzado. Este documento planifica y acota; no concede la sanción ni emite el veredicto de hito, que son del stakeholder y del ReviewCoordinator respectivamente

## Iteration Objectives
**Iteración en curso: Inception, iteración 3.** Es la iteración que el hito LCO necesita y que las dos anteriores no le dieron: la primera produjo el baseline y no obtuvo la sanción; la segunda corrigió seis hallazgos, produjo dos nuevos al corregirlos y tampoco obtuvo la sanción. Esta itera sobre un baseline que ya está completo y sobre un rework que es de lectura, no de contenido funcional. No entrega código ejecutable y no lo pretende — en Inception el incremento verificable es el **baseline de requisitos, la lista de riesgos clasificada y la arquitectura candidata**, con el ledger del hito sin defecto abierto sobre ellos.

Los objetivos, en el orden en que se persiguen:

| # | Objetivo | Por qué en esta iteración y no después |
|---|---|---|
| O1 | Asignar ítem de trabajo y criterio de salida verificable a cada defecto que el ledger del hito registre sobre un artefacto del baseline, y no declarar preservado nada que ese registro alcance | Es la lección que la iteración anterior pagó: un plan que se escribe sin releer el registro puede cumplir todos sus criterios con un defecto abierto, y así llegó a la puerta. La condición de cierre de `Iteration Plan#F2` es exactamente este objetivo |
| O2 | Confirmar por escrito, caso por caso, que UC-001, UC-004, UC-008 y UC-009 siguen describiendo el componente que hoy los realiza, y remitir la retirada del marcador de sospecha a quien la sostiene | Es el trabajo que O1 asigna y la condición de cierre de `Use-Case Model#F1`. Mientras las cuatro aristas lleven la marca, la especificación que Elaboration It-1 hereda descansa sobre una descripción que cambió sin contraste |
| O3 | Sostener sin reescritura exactamente los artefactos que ningún defecto del ledger alcanza: Development Case, Vision, Supplementary Specification, Software Architecture Document, Test Evaluation Summary y Change Request | Reescribir lo que no tiene defecto es retrabajo y contamina el historial. El principio acumulativo de RUP exige evolucionar donde hay defecto y preservar donde no lo hay; la iteración anterior falló al aplicar la segunda mitad a un artefacto que sí estaba alcanzado |
| O4 | Sostener el entorno de build, las estrategias de ramas y despliegue y el ledger de Change Request sobre el baseline corregido | Un baseline que no compila y no tiene estrategia de integración no es un baseline: la revisión de hito se celebra sobre el repositorio, no sobre los documentos solos |
| O5 | Volver a someter la sanción de hito sobre la evidencia corregida | La sanción no se presume por haber corregido los defectos: se solicita de nuevo y su veredicto lo emite el ReviewCoordinator. Es la tercera solicitud y la condición de entrada de Elaboration It-1 |

**Lo que la iteración recibe como trabajo, y por tanto lo que este plan asigna.** El ledger del hito nombra los defectos con su dueño y es el único registro de su estado; este plan los cita por identificador, les asigna ítem de trabajo y enuncia la condición que los cierra como propiedad del contenido del artefacto. Ningún defecto que ese registro alcance sobre un artefacto del baseline queda sin ítem en este plan.

| Clave | Severidad | Artefacto | Dueño | Ítem que lo atiende | Criterio que lo verifica |
|---|---|---|---|---|---|
| `Use-Case Model#F1` | Major | Use-Case Model | System Analyst | 2 | E2 |
| `Iteration Plan#F2` | Major | Iteration Plan | Project Manager | 4 y 5 | E3 |
| `Iteration Plan#F1` | Minor | Iteration Plan | Project Manager | 5 | E4 |

**No es objetivo de esta iteración** implementar ningún caso de uso, ni medir NFR-001, ni verificar ningún criterio de aceptación con un empleado real, ni añadir alcance, ni fijar un presupuesto de tokens (CON-009 lo prohíbe al equipo). Nada del alcance se construye antes de que la arquitectura candidata quede sancionada, y la iteración no compra alcance nuevo: compra el cierre del hito.

## Plan and Milestones
### Roadmap grueso — siete iteraciones hasta el Product Release

El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y ninguna fase ha cerrado todavía, así que no existe ninguna cifra medida de fase. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

```plantuml
@startgantt
title Portal del Empleado — roadmap: siete iteraciones y sus revisiones de hito. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Inception It-1] lasts 1 day
[Inception It-2] lasts 1 day
[Elaboration It-1] lasts 1 day
[Elaboration It-2] lasts 1 day
[Construction It-1] lasts 1 day
[Construction It-2] lasts 1 day
[Transition It-1] lasts 1 day

[Inception It-2] starts at [Inception It-1]'s end
[Elaboration It-1] starts at [Inception It-2]'s end
[Elaboration It-2] starts at [Elaboration It-1]'s end
[Construction It-1] starts at [Elaboration It-2]'s end
[Construction It-2] starts at [Construction It-1]'s end
[Transition It-1] starts at [Construction It-2]'s end

[Revision LCO It-1] happens at [Inception It-1]'s end
[Revision LCO It-2 — re-sancion] happens at [Inception It-2]'s end
[LCA — revision de hito] happens at [Elaboration It-2]'s end
[IOC — revision de hito] happens at [Construction It-2]'s end
[PR — revision de hito] happens at [Transition It-1]'s end
@endgantt
```

**Por qué siete iteraciones y no seis.** El perfil «goma» del proceso reparte iteraciones como Inception 5 %, Elaboration 20 %, Construction 65 %, Transition 10 %. Aplicado a siete iteraciones daría [0,35 · 1,4 · 4,55 · 0,7], que no son iteraciones; redondeado a la regla 6 ± 3 y corregido contra el perfil de riesgo y contra lo ocurrido da lo siguiente. La distribución se justifica por circunstancias, no por simetría, y **es una distribución de número de iteraciones, no de gasto**: el gasto no se reparte por este perfil, se mide, y ninguna fase ha cerrado.

| Fase | Iteraciones | Ajuste sobre el perfil | Fundamento |
|---|---|---|---|
| Inception | 2 | al alza, no 0,35 | La primera iteración produjo el baseline completo y la revisión de hito **no concedió la sanción de avance**: dos defectos Major y cuatro Minor, todos de lectura de los propios documentos y ninguno de alcance. La fase necesita una iteración que no tenía planificada para corregirlos y volver a someter la sanción. El alcance declarado no se recorta para evitarla: el recurso ante un retraso es otra iteración |
| Elaboration | 2 | al alza, no 1,4 | Aquí está todo el riesgo real del proyecto: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente (CON-021, CON-022, FR-011) y auditoría de dos juegos de campos (NFR-003)— más la proyección de AD sin copia (CON-012). Además el gate humano de CON-015 llega **antes del cierre de Elaboration**, y su cola se absorbe con otra iteración, no recortando alcance |
| Construction | 2 | a la baja, no 4,55 | El alcance son 10 casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se retiró en Elaboration |
| Transition | 1 | al alza, no 0,7 | El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **7** | dentro de 6 ± 3 | Ni menos de 3 (exposición al riesgo insuficiente) ni más de 9 (sobrecarga de proceso) |

La iteración añadida no compra alcance ni adelanta trabajo de otra fase: compra la corrección de los hallazgos que retienen el hito y una segunda solicitud de sanción. Si la segunda solicitud tampoco se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado.

### Hitos y criterios de salida

| Hito | Cierra con | Criterios de salida | Estado |
|---|---|---|---|
| **LCO** — Inception It-3 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | (1) Los stakeholders están de acuerdo en el alcance; (2) el proyecto es viable; (3) los riesgos iniciales están identificados y clasificados; (4) existe roadmap de iteraciones con sus revisiones; (5) existe arquitectura candidata y todo requisito declarado tiene elemento que lo realiza en su tabla de traza, con las aristas que un cambio de componente dejó en revisión confirmadas contra el componente de hoy | No alcanzado — a la espera del veredicto que emite el ReviewCoordinator sobre la evidencia de esta iteración |
| **LCA** — Elaboration It-2 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | (1) La arquitectura está ejecutándose contra los sustitutos y sostiene los tres casos de uso significativos; (2) los riesgos R001, R004 y R005 tienen su tratamiento **ejercido** contra un escenario, con la causa de R004 y R005 aceptada y no retirada, y R003 acotado en el Risk List sin mitigación del lado del equipo; (3) el resultado de la validación humana de CON-015 está incorporado como entrada; (4) los 10 casos de uso están especificados; (5) el Design Model fija las dos formas de auditoría y la representación del instante del fichaje | No iniciado |
| **IOC** — Construction It-2 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | (1) Los 10 casos de uso están implementados e integrados contra los sustitutos; (2) las pruebas de iteración pasan; (3) NFR-001 se ha medido contra sus umbrales declarados; (4) la documentación de usuario existe | No iniciado |
| **PR** — Transition It-1 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | (1) AC-001 a AC-005 verificados; (2) notas de entrega y documentación de usuario final; (3) el ledger de Change Request está cerrado; (4) el stakeholder sanciona la entrega | No iniciado |

Las cuatro revisiones de hito las convoca el ReviewCoordinator y en ellas el Management Reviewer pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Ningún hito de este documento se declara cerrado aquí: los escribe el ReviewCoordinator. La revisión LCO se celebra por tercera vez y solo una de las tres solicitudes puede conceder la sanción.

### Iteración en curso — Inception iteración 2, plan fino

Los ítems de trabajo son las etapas que el proceso ejecuta en Inception, cada una con el rol que la posee. Esta iteración **no rehace el baseline**: lo que ningún hallazgo ni ninguna orden del stakeholder alcanza se preserva tal como está, y el trabajo se concentra en los hallazgos que el ledger del hito registra sobre artefactos del baseline y en volver a someter la sanción. **Ningún ítem de trabajo lleva tamaño**, ni en horas, ni en días, ni en persona-semana, ni en puntos: la fase no tiene gasto medido del que pronosticar, y CON-009 no solo no declara presupuesto en tokens sino que prohíbe al equipo fijar uno. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Inception iteracion 2 — plan fino: items de trabajo y propietario, en orden. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Process Engineer — Development Case] lasts 1 day
[System Analyst — Use-Case Model#F1: confirmacion por caso de uso] lasts 1 day
[System Analyst — Vision y Supplementary Specification preservados] lasts 1 day
[Project Manager — Iteration Plan#F1 y #F2, Risk List] lasts 1 day
[Software Architect — SAD#F1 Major y SAD#F2 a SAD#F4] lasts 1 day
[Integrator — entorno de build] lasts 1 day
[Test Manager — Test Evaluation Summary] lasts 1 day
[Deployment Manager — estrategia de despliegue] lasts 1 day
[Configuration Manager — estrategia de ramas] lasts 1 day
[Change Control Manager — Change Request] lasts 1 day
[Revision LCO It-2 — re-sancion] lasts 1 day

[System Analyst — Use-Case Model#F1: confirmacion por caso de uso] starts at [Process Engineer — Development Case]'s end
[System Analyst — Vision y Supplementary Specification preservados] starts at [System Analyst — Use-Case Model#F1: confirmacion por caso de uso]'s end
[Project Manager — Iteration Plan#F1 y #F2, Risk List] starts at [System Analyst — Vision y Supplementary Specification preservados]'s end
[Software Architect — SAD#F1 Major y SAD#F2 a SAD#F4] starts at [Project Manager — Iteration Plan#F1 y #F2, Risk List]'s end
[Integrator — entorno de build] starts at [Software Architect — SAD#F1 Major y SAD#F2 a SAD#F4]'s end
[Test Manager — Test Evaluation Summary] starts at [Integrator — entorno de build]'s end
[Deployment Manager — estrategia de despliegue] starts at [Integrator — entorno de build]'s end
[Configuration Manager — estrategia de ramas] starts at [Test Manager — Test Evaluation Summary]'s end
[Change Control Manager — Change Request] starts at [Configuration Manager — estrategia de ramas]'s end
[Revision LCO It-2 — re-sancion] starts at [Change Control Manager — Change Request]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Development Case en vigor — sin delta nuevo | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | — | — |
| 2 | Confirmación caso por caso de `UC-001`, `UC-004`, `UC-008` y `UC-009` contra el COMP-004 que el Software Architecture Document declara, con el marcador de sospecha retirado de las cuatro aristas del grafo de traza | System Analyst | Use-Case Model | `Use-Case Model#F1` | 1 |
| 3 | Vision y Supplementary Specification sostenidos sin reescritura | System Analyst | Vision · Supplementary Specification | — | 2 |
| 4 | Plan fino con el ítem que cierra `Use-Case Model#F1` y su criterio de salida; objetivo de preservación acotado a lo que ningún hallazgo alcanza; cita del identificador en lugar de la afirmación de estado | Project Manager | **este** Iteration Plan | `Iteration Plan#F2` · `Iteration Plan#F1` | 3 |
| 5 | Condición de cierre de `SAD#F1` y de `SAD#F2`, `SAD#F3`, `SAD#F4` en el Software Architecture Document | Software Architect | Software Architecture Document | `SAD#F1` · `SAD#F2` · `SAD#F3` · `SAD#F4` | 4 |
| 6 | Entorno de build sostenido | Integrator | Implementation Model en el SCM | — | 5 |
| 7 | Plan de prueba de la iteración | Test Manager | Test Evaluation Summary | — | 6 |
| 7 bis | Estrategia de despliegue sostenida | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | — | 6 |
| 8 | Estrategia de ramas sostenida | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | — | 7 |
| 8 bis | Gestión de Change Request | Change Control Manager | Change Request | — | 8 |
| 9 | Revisión de hito LCO — re-sanción | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito; hallazgos en el Review Record | — | 8 bis |

**Los ítems 2 y 4 son el mismo trabajo en dos mitades y se cierran juntos.** El ítem 4 asigna el trabajo y el ítem 2 es el trabajo: corregir solo el plan deja un criterio de salida que exige algo que nadie ha hecho, y corregir solo el modelo deja el plan describiendo como preservado lo que ya cambió. El ítem 5 conserva su lugar porque la corrección del Software Architecture Document es la que puso las cuatro aristas en sospecha y su verificación es la entrada del ítem 2.

Los ítems 7, 7 bis, 8 y 8 bis no tienen defecto que corregir y se ejecutan para que la revisión de hito se celebre sobre el baseline completo, no sobre un subconjunto.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio de la iteración hasta la puerta. Ninguno lleva cifra de gasto de esta iteración: el gasto medido se registra en la Iteration Assessment cuando la fase cierre.

```plantuml
@startuml
title Inception iteracion 2 — cadena critica: tramos de agente secuenciales hasta la puerta de re-sancion LCO
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Baseline de Inception iteracion 1
con los hallazgos del hito registrados;
note right
  Punto de partida: la sancion de avance
  se nego en la revision LCO de It-1.
  Nada se reabre salvo lo que un hallazgo
  o una orden del stakeholder alcanza.
end note

partition "Tramo 1 — Environment (High)" {
  :Process Engineer
  Development Case — sin delta pedido;
}

partition "Tramo 2 — Requirements (Critical)" {
  :System Analyst
  Use-Case Model — Use-Case Model#F1:
  confirmacion caso por caso de
  UC-001, UC-004, UC-008 y UC-009
  contra el COMP-004 declarado en el SAD;
  :System Analyst
  Vision y Supplementary Specification sostenidos;
}

partition "Tramo 3 — Project Management (High)" {
  :Project Manager
  Iteration Plan — Iteration Plan#F1 y #F2
  Risk List — sin correccion pedida;
}

partition "Tramo 4 — Analysis & Design (Medium)" {
  :Software Architect
  condicion de cierre de SAD#F1 y de
  SAD#F2 · SAD#F3 · SAD#F4;
}

partition "Tramo 5 — Implementation (Medium)" {
  :Integrator
  entorno de build — Implementation Model en el SCM;
}

partition "Tramo 6 — Test (Low) y Deployment (Low)" {
  fork
    :Test Manager
    Test Evaluation Summary;
  fork again
    :Deployment Manager
    docs/DEPLOYMENT_STRATEGY.md;
  end fork
}

partition "Tramo 7 — Configuration & Change Management (Medium)" {
  fork
    :Configuration Manager
    docs/BRANCHING_STRATEGY.md;
  fork again
    :Change Control Manager
    Change Request;
  end fork
}

partition "Puerta — revision de hito LCO, re-sancion" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :ReviewCoordinator;
}

:Re-sancion evaluada por el stakeholder;
note right
  Ningun tramo lleva cifra de gasto de
  esta iteracion: la fase no ha cerrado y
  su gasto medido se registra en la
  Iteration Assessment cuando cierre.
  La puerta humana CON-015 no aparece:
  no es trabajo del equipo.
end note
stop
@enduml
```

### Gasto y relojes — lo que este plan no puede decir todavía

Se mantienen dos cantidades, siempre **en paralelo y nunca sumadas**:

| Cantidad | Qué es | Estado en esta iteración |
|---|---|---|
| **Trabajo de agente** | tokens gastados y tiempo transcurrido medido | **Sin pronóstico.** Ninguna fase ha cerrado, así que no hay gasto medido de fase del que pronosticar, y CON-009 prohíbe al equipo fijar un presupuesto. Las cifras medidas de Inception It-1 e It-2 constan en la Iteration Assessment como registro de esas iteraciones; no se convierten en pronóstico y no se citan como velocidad. Ningún ítem de trabajo lleva tamaño |
| **Cola humana** | espera de una persona, en días de cola | **Un solo gate acotado:** la validación de CON-015 (Infraestructura con RRHH) antes del cierre de Elaboration, con techo de 14 días en el Risk List (R003), sin estimación y sin fecha proyectada. Su valor real se mide y se reporta aparte. No aparece en esta iteración porque no es trabajo del equipo. La sanción de hito es la otra espera y no se cuantifica |

El alcance declarado no se recorta ni se aplaza para caber en una estimación: si el proyecto se retrasa, el recurso es **otra iteración**, y reducir alcance es una petición de cambio que decide el stakeholder.

### Iteración siguiente, en construcción — Elaboration iteración 1

Se enuncia en grueso; su plan fino se escribe cuando la sanción de hito abra la fase. Planificarla en detalle ahora sería especulación: no hay arquitectura sancionada ni gasto medido de fase.

**Objetivo:** que la arquitectura empiece a ejecutarse contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos. **Casos de uso:** UC-001 (el mecanismo de marca de tiempo del cliente y el reintento idempotente), UC-003 (la proyección de AD sin copia, con los huecos de R001 a la vista) y UC-009 (la forma del rastro de auditoría que NFR-003 exige). La selección es por significación arquitectónica y no cambia.

**Qué se hace con cada riesgo Significant, sin confundir «ejercido» con «retirado».** «Ejercido» significa que la iteración confronta el riesgo con un escenario y lo convierte en un hecho conocido. «Retirado» significa que su causa deja de existir. Ninguno de los cuatro Significant se retira en Elaboration It-1, y este plan no promete lo contrario: dos de los cuatro tienen la causa fijada por una regla declarada que el equipo no puede cambiar, y el tercero no tiene mitigación posible del lado del equipo.

| Riesgo | Magnitud | Tratamiento registrado en el Risk List | Qué hace Elaboration It-1 | Qué NO hace |
|---|---|---|---|---|
| R001 — huecos de puesto y extensión en AD | Significant | Aceptado, con mitigación declarada | **Se ejerce:** el directorio de prueba trae puesto y extensión vacíos desde la primera ejecución (CON-014) y UC-003 se prueba contra él antes de construir la UI del directorio | No rellena AD: el relleno es de la organización y el proyecto no escribe en AD (CON-013) |
| R003 — cola del gate humano de validación (CON-015) | Significant | Aceptado, sin mitigación del lado del equipo | **Nada:** la cola no es trabajo del equipo y no se planifica. El equipo no la espera parado —construye y prueba contra sustitutos (CON-014)— y el gate no aparece en esta iteración ni como etapa ni como recurso | No tiene mitigación, y este plan no le atribuye ninguna. Se acota en el Risk List: techo de 14 días de cola, sin estimación. Si retrasa el hito, el remedio es otra iteración |
| R004 — divergencia entre sustitutos y sistemas reales | Significant | Aceptado, mecanismo fijado por CON-013 y CON-014 | **Se confronta por escenario, con la causa aceptada:** los valores de conexión y los nombres de atributo viven en configuración y nunca en código, y la prueba corre entera contra los sustitutos | No elimina la divergencia: su causa es que el equipo no opera los sistemas reales. Convierte un fallo tardío en un cambio de configuración |
| R005 — hora del fichaje sellada por el cliente | Significant | Aceptado, mecanismo fijado por CON-021 | **Se confronta por escenario, con la causa aceptada:** reloj de cliente desviado en la prueba, para que la magnitud del desvío sea un hecho conocido, y la hora sellada conservada a través del reintento | No cambia la regla: que la marca sea la hora del clic y no la de recepción es una regla declarada, y cambiarla no es del equipo |

**Los dos Moderate que Elaboration It-1 evita por decisión de diseño.** R006 (un molde único de auditoría para dos juegos de campos) y R007 (la hora local ambigua del cambio de hora de octubre) se evitan en la etapa **Designer — Design Model**: allí se fijan las dos formas de registro de auditoría y la representación del instante sin ambigüedad, que es el trabajo que retira la causa de cada uno. R002 y R008 son Moderate aceptados o evitados por trazabilidad y no son objeto de esta iteración.

**Condición de entrada, no un ítem de trabajo.** Elaboration It-1 no se abre hasta que la sanción se conceda. El criterio de salida LCO (5) depende de que todo requisito declarado tenga elemento que lo realice en la tabla de traza y de que las aristas que un cambio de componente dejó en revisión estén confirmadas contra el componente de hoy; construir sobre una tabla en revisión es construir sobre una promesa. La sanción de hito es la única transición que abre la fase.

**Lo que Elaboration It-1 hará primero en su propio plan fino, y esta iteración lo deja escrito como regla.** Escribe su plan fino después de leer el ledger de hallazgos, y asigna ítem de trabajo y criterio de salida a todo defecto que encuentre abierto. Es la lección de esta fase: el rework que cierra un defecto puede producir el siguiente, y un plan que se escribe sin releer el registro puede cumplirse entero con un defecto abierto. Por eso el criterio E3 de esta iteración no enuncia «asignar trabajo a los defectos conocidos» sino «ninguna afirmación de este plan describe como preservado un artefacto que un defecto abierto alcanza», que es la propiedad que sobrevive a que aparezcan defectos nuevos.

### Roadmap grueso — ocho iteraciones hasta el Product Release

El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y ninguna fase ha cerrado todavía, así que no existe ninguna cifra medida de fase desde la que pronosticar. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

```plantuml
@startgantt
title Portal del Empleado — roadmap: ocho iteraciones y sus revisiones de hito. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Inception It-1] lasts 1 day
[Inception It-2] lasts 1 day
[Inception It-3] lasts 1 day
[Elaboration It-1] lasts 1 day
[Elaboration It-2] lasts 1 day
[Construction It-1] lasts 1 day
[Construction It-2] lasts 1 day
[Transition It-1] lasts 1 day

[Inception It-2] starts at [Inception It-1]'s end
[Inception It-3] starts at [Inception It-2]'s end
[Elaboration It-1] starts at [Inception It-3]'s end
[Elaboration It-2] starts at [Elaboration It-1]'s end
[Construction It-1] starts at [Elaboration It-2]'s end
[Construction It-2] starts at [Construction It-1]'s end
[Transition It-1] starts at [Construction It-2]'s end

[Revision LCO It-1] happens at [Inception It-1]'s end
[Revision LCO It-2] happens at [Inception It-2]'s end
[LCO It-3 — re-sancion] happens at [Inception It-3]'s end
[LCA — revision de hito] happens at [Elaboration It-2]'s end
[IOC — revision de hito] happens at [Construction It-2]'s end
[PR — revision de hito] happens at [Transition It-1]'s end
@endgantt
```

**Por qué ocho iteraciones y no siete.** El perfil «goma» del proceso reparte iteraciones como Inception 5 %, Elaboration 20 %, Construction 65 %, Transition 10 %. Ese perfil es un punto de partida para el **número** de iteraciones, corregido contra el riesgo y contra lo ocurrido; no es un reparto de gasto, que se mide y no se reparte. Lo ocurrido obliga a una tercera iteración de Inception que el plan anterior no tenía: la fase ha necesitado dos iteraciones para producir el baseline y una tercera para llegar a la puerta con el ledger del hito limpio de defectos sobre sus artefactos.

| Fase | Iteraciones | Ajuste sobre el perfil | Fundamento |
|---|---|---|---|
| Inception | 3 | al alza | El baseline quedó completo en It-1 y la sanción no se concedió: dos Major y cuatro Minor. It-2 cerró seis defectos y su propio rework produjo dos Major nuevos sobre cuatro aristas de traza y sobre este plan. It-3 es la iteración que cierra esos dos. La causa de las tres no es alcance inestable —el alcance no se ha movido ni una línea— sino que cada ronda de corrección sobre documentos que se leen entero produce defectos vecinos. El recurso ante el retraso es otra iteración, nunca alcance recortado |
| Elaboration | 2 | al alza | Aquí está todo el riesgo real del proyecto: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente (CON-021, CON-022, FR-011) y auditoría de dos juegos de campos (NFR-003)— más la proyección de AD sin copia (CON-012). Además el gate humano de CON-015 llega **antes del cierre de Elaboration**, y su cola se absorbe con otra iteración, no recortando alcance |
| Construction | 2 | a la baja | El alcance son 10 casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se retiró en Elaboration |
| Transition | 1 | al alza | El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **8** | dentro de 6 ± 3 | Ni menos de 3 (exposición al riesgo insuficiente) ni más de 9 (sobrecarga de proceso) |

Ninguna de las iteraciones añadidas compra alcance ni adelanta trabajo de otra fase: compran la corrección de los defectos que retienen el hito y una nueva solicitud de sanción. Si la tercera solicitud tampoco se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado ni un tope de gasto.

```plantuml
@startuml
title Portal del Empleado — roadmap de ocho iteraciones y la autoridad de cada transicion
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

package "Inception — Objetivos del Ciclo de Vida (LCO)" {
  class "It-1\nbaseline completo" as I1
  class "It-2\nrework de 6 hallazgos: sancion negada" as I2
  class "It-3\ncierre de los 2 Major: tercera solicitud" as I3
}

package "Elaboration — Arquitectura del Ciclo de Vida (LCA)" {
  class "It-1\narquitectura ejecutandose contra sustitutos" as E1
  class "It-2\nbaseline de arquitectura · revision LCA" as E2
}

package "Construction — Capacidad Operativa Inicial (IOC)" {
  class "It-1\ncomponentes de fichaje, noticias y directorio" as C1
  class "It-2\nintegracion y prueba · revision IOC" as C2
}

package "Transition — Product Release (PR)" {
  class "It-1\naceptacion, documentacion y entrega" as T1
}

class "Transicion que este documento NO concede" as NOSANCTION {
  autoridad_de_la_sancion : stakeholder, preguntado por el Management Reviewer
  autoridad_del_veredicto : ReviewCoordinator
  que_hace_este_documento : planifica, asigna y acota; no concede
}

I1 --> I2
I2 --> I3
I3 --> E1 : condicionada a la sancion
E1 --> E2
E2 --> C1 : condicionada a la sancion
C1 --> C2
C2 --> T1 : condicionada a la sancion

I3 --> NOSANCTION
E2 --> NOSANCTION
C2 --> NOSANCTION
T1 --> NOSANCTION

note bottom of I3
  La tercera solicitud se hace sobre un ledger
  con cero Major abiertos. Si tampoco se concede,
  el remedio es otra iteracion de la misma fase:
  nunca alcance recortado ni un tope de gasto.
end note

note bottom of NOSANCTION
  Ocho iteraciones, dentro de la regla 6 +/- 3.
  La distribucion es de numero de iteraciones,
  no de gasto: el gasto se mide, no se reparte.
end note
@enduml
```

### Iteración en curso — Inception iteración 3, plan fino

Los ítems de trabajo son las etapas que el proceso ejecuta en Inception, cada una con el rol que la posee. Esta iteración **no rehace el baseline**: lo que ningún defecto del ledger alcanza se preserva tal como está, y el trabajo se concentra en los defectos que ese registro alcanza y en volver a someter la sanción. **Ningún ítem de trabajo lleva tamaño**, ni en horas, ni en días, ni en persona-semana, ni en puntos: la fase no tiene gasto medido del que pronosticar, y CON-009 no solo no declara presupuesto en tokens sino que prohíbe al equipo fijar uno. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Inception iteracion 3 — plan fino: items de trabajo en orden, con su propietario. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[01 Process Engineer — Development Case] lasts 1 day
[02 System Analyst — confirmacion de UC-001 UC-004 UC-008 UC-009 contra COMP-004] lasts 1 day
[03 System Analyst — Vision y Supplementary Specification sostenidos] lasts 1 day
[04 Project Manager — item y criterio de salida que cierran Use-Case Model F1] lasts 1 day
[05 Project Manager — Iteration Plan F2 y F1: el plan no afirma estado ajeno] lasts 1 day
[06 Software Architect — SAD sostenido sin revision pedida] lasts 1 day
[07 Integrator — entorno de build sostenido] lasts 1 day
[08 Test Manager — Test Evaluation Summary] lasts 1 day
[09 Deployment Manager — estrategia de despliegue sostenida] lasts 1 day
[10 Configuration Manager — estrategia de ramas sostenida] lasts 1 day
[11 Change Control Manager — Change Request] lasts 1 day
[12 Revision de hito LCO — tercera solicitud de sancion] lasts 1 day

[02 System Analyst — confirmacion de UC-001 UC-004 UC-008 UC-009 contra COMP-004] starts at [01 Process Engineer — Development Case]'s end
[03 System Analyst — Vision y Supplementary Specification sostenidos] starts at [02 System Analyst — confirmacion de UC-001 UC-004 UC-008 UC-009 contra COMP-004]'s end
[04 Project Manager — item y criterio de salida que cierran Use-Case Model F1] starts at [03 System Analyst — Vision y Supplementary Specification sostenidos]'s end
[05 Project Manager — Iteration Plan F2 y F1: el plan no afirma estado ajeno] starts at [04 Project Manager — item y criterio de salida que cierran Use-Case Model F1]'s end
[06 Software Architect — SAD sostenido sin revision pedida] starts at [05 Project Manager — Iteration Plan F2 y F1: el plan no afirma estado ajeno]'s end
[07 Integrator — entorno de build sostenido] starts at [06 Software Architect — SAD sostenido sin revision pedida]'s end
[08 Test Manager — Test Evaluation Summary] starts at [07 Integrator — entorno de build sostenido]'s end
[09 Deployment Manager — estrategia de despliegue sostenida] starts at [07 Integrator — entorno de build sostenido]'s end
[10 Configuration Manager — estrategia de ramas sostenida] starts at [08 Test Manager — Test Evaluation Summary]'s end
[11 Change Control Manager — Change Request] starts at [10 Configuration Manager — estrategia de ramas sostenida]'s end
[12 Revision de hito LCO — tercera solicitud de sancion] starts at [11 Change Control Manager — Change Request]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Development Case en vigor — sin delta nuevo | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | — | — |
| 2 | Confirmación escrita, caso por caso, de que `UC-001`, `UC-004`, `UC-008` y `UC-009` siguen describiendo el componente que hoy los realiza —una única escritura por pulsación, sin registro de auditoría en la ruta de fichar—, con la retirada del marcador de sospecha remitida a la lente que lo sostiene | System Analyst | Use-Case Model | `Use-Case Model#F1` | 1 |
| 3 | Vision y Supplementary Specification sostenidos sin reescritura | System Analyst | Vision · Supplementary Specification | — | 2 |
| 4 | Condición de cierre de `Use-Case Model#F1` enunciada como propiedad verificable del contenido, con la evidencia que la satisface, y trazada a este plan | Project Manager | **este** Iteration Plan | `Iteration Plan#F2` | 3 |
| 5 | Reenunciado del objetivo de preservación para que obligue a asignar trabajo a todo defecto registrado, y barrido de toda frase que afirme el estado de un elemento cuyo registro pertenece a otro artefacto | Project Manager | **este** Iteration Plan · Risk List | `Iteration Plan#F2` · `Iteration Plan#F1` | 4 |
| 6 | Software Architecture Document sostenido: sin revisión pedida, sin reapertura de sus decisiones de arquitectura | Software Architect | Software Architecture Document | — | 5 |
| 7 | Entorno de build sostenido y en verde | Integrator | Implementation Model en el SCM | — | 6 |
| 8 | Plan de prueba de la iteración | Test Manager | Test Evaluation Summary | — | 7 |
| 8 bis | Estrategia de despliegue sostenida | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | — | 7 |
| 9 | Estrategia de ramas sostenida | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | — | 8 |
| 9 bis | Gestión de Change Request | Change Control Manager | Change Request | — | 9 |
| 10 | Revisión de hito LCO — tercera solicitud de sanción | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito; hallazgos en el Review Record | — | 9 bis |

**Los ítems 2 y 4 son el mismo trabajo en dos mitades y se cierran juntos.** El ítem 4 enuncia como propiedad verificable la condición que cierra el defecto sobre el Use-Case Model; el ítem 2 es el trabajo que la satisface. Enunciar solo la condición deja un criterio de salida que exige algo que nadie ha hecho; hacer solo la confirmación deja el plan sin el criterio que la verifica en el siguiente hito.

**El ítem 5 se ejecuta sobre este mismo documento y sobre el Risk List en el mismo paso.** El defecto que lo origina no está en un artefacto ajeno: está en cómo este plan habla del estado de elementos cuyo registro vive en el ledger. Se cierra barriendo el plan entero, no corrigiendo una frase, y por eso el ítem lleva su propia condición de cierre como criterio E4.

Los ítems 3, 6, 8, 8 bis, 9 y 9 bis no tienen defecto que corregir y se ejecutan para que la revisión de hito se celebre sobre el baseline completo y en pie, no sobre un subconjunto.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio de la iteración hasta la puerta. Ninguno lleva cifra de gasto de esta iteración: el gasto medido se registra en la Iteration Assessment cuando la fase cierre.

```plantuml
@startuml
title Inception iteracion 3 — cadena critica: tramos de agente secuenciales hasta la puerta de sancion LCO
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Baseline de Inception iteracion 2
con los hallazgos del hito citados por identificador;
note right
  Punto de partida: la sancion de avance
  se solicito dos veces y no se concedio.
  Nada se reabre salvo lo que el ledger
  del hito alcanza o el stakeholder ordena.
end note

partition "Tramo 1 — Environment (High)" {
  :Process Engineer
  Development Case — sin delta pedido;
}

partition "Tramo 2 — Requirements (Critical)" {
  :System Analyst
  Use-Case Model — confirmacion escrita
  caso por caso de UC-001, UC-004,
  UC-008 y UC-009 contra el COMP-004
  que el SAD declara hoy;
  :System Analyst
  Vision y Supplementary Specification sostenidos;
}

partition "Tramo 3 — Project Management (High)" {
  :Project Manager
  Iteration Plan — item de trabajo y
  criterio de salida que verifican
  el cierre de Use-Case Model#F1;
  :Project Manager
  ninguna afirmacion del plan describe
  el estado de un elemento cuyo registro
  pertenece a otro artefacto;
}

partition "Tramo 4 — Analysis & Design (Medium)" {
  :Software Architect
  Software Architecture Document sostenido;
}

partition "Tramo 5 — Implementation (Medium)" {
  :Integrator
  entorno de build — Implementation Model en el SCM;
}

partition "Tramo 6 — Test (Low) y Deployment (Low)" {
  fork
    :Test Manager
    Test Evaluation Summary;
  fork again
    :Deployment Manager
    docs/DEPLOYMENT_STRATEGY.md;
  end fork
}

partition "Tramo 7 — Configuration & Change Management (Medium)" {
  fork
    :Configuration Manager
    docs/BRANCHING_STRATEGY.md;
  fork again
    :Change Control Manager
    Change Request;
  end fork
}

partition "Puerta — revision de hito LCO, tercera solicitud" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :ReviewCoordinator;
}

:Sancion evaluada por el stakeholder;
note right
  Ningun tramo lleva cifra de gasto de
  esta iteracion: la fase no ha cerrado y
  su gasto medido se registra en la
  Iteration Assessment cuando cierre.
  La puerta humana CON-015 no aparece:
  no es trabajo del equipo.
end note
stop
@enduml
```

## Resources
El plan se construye sobre el proceso que el motor ejecuta, adaptado por el Development Case. Lo que sigue es el **perfil de agentes por iteración**: qué rol trabaja en qué iteración y qué produce. Un rol aparece en una iteración sólo si el proceso ejecuta su etapa en la fase de esa iteración y el Development Case no lo ha apagado.

| Rol | Inception It-1 | Inception It-2 | Inception It-3 | Elaboration It-1 | Elaboration It-2 | Construction It-1 | Construction It-2 | Transition It-1 |
|---|---|---|---|---|---|---|---|---|
| Process Engineer | DC · CONTRIBUTING | DC | DC | DC | DC | DC · CONTRIBUTING | DC | DC · CONTRIBUTING |
| System Analyst | Vision · UCM · Suppl. Spec | UCM — primer rework de traza | **UCM — confirmación escrita, caso por caso, de `UC-001`, `UC-004`, `UC-008` y `UC-009` contra el componente que hoy los realiza** · Vision y Suppl. Spec sostenidos | Use-Case Specification | Use-Case Specification | Use-Case Refinement | Use-Case Refinement | Requirements Closure |
| Requirements Specifier | — | — | — | Detalle de UC y umbrales NFR | Detalle de UC y umbrales NFR | Requirements Update | Requirements Update | — |
| User Interface Designer | — | — | — | Storyboard de UC | Storyboard de UC | Boundary classes · mapa de navegación | Boundary classes | — |
| Software Architect | Arquitectura candidata | Rework de los cuatro defectos del SAD | **SAD sostenido — sin revisión pedida** | Architecture Baseline | Architecture Baseline · gate | Architecture Refinement | Iteration Baseline Review | Design Closure |
| Designer | — | — | — | Analysis classes · Design Model | Design Model | Design Model | Design Model | Design Model |
| Database Designer | — | — | — | Data Model en el Design Model | Data Model en el Design Model | Data Model en el Design Model | Data Model en el Design Model | Data Model |
| Capsule Designer | **no trabaja** (`real-time-system = false`) | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja |
| Implementer | — | — | — | Executable Architecture | Executable Architecture | Component Implementation | Component Implementation | Defect Resolution |
| Code Reviewer | — | — | — | Code Review | Code Review | Code Review | Code Review | Code Review (release) |
| Integrator | Entorno de build | Entorno de build sostenido | Entorno de build sostenido | Architecture Build | Architecture Build | Iteration Build | Iteration Build | Release Build |
| Test Manager | Test Evaluation Summary | Test Evaluation Summary | Test Evaluation Summary | Test Plan · Test Evaluation Summary | Test Evaluation Summary | Test Evaluation Summary | Test Evaluation Summary | Final Test Evaluation Summary |
| Test Designer | — | — | — | Test Cases | Test Cases | Test Cases | Test Cases | Acceptance Test Design |
| Tester | — | — | — | Prueba de arquitectura | Prueba de arquitectura | Test Execution | Test Execution | Acceptance Test Execution |
| Test Analyst | — | — | — | Coverage Analysis | Coverage Analysis | Test Results Analysis | Test Results Analysis | Final Test Analysis |
| Deployment Manager | Estrategia de despliegue | Estrategia de despliegue sostenida | Estrategia de despliegue sostenida | Deployment Topology | Deployment Topology | — | — | Production Deployment |
| Technical Writer | — | — | — | — | — | User Documentation | User Documentation | User Documentation final |
| Configuration Manager | Estrategia de ramas | Estrategia de ramas sostenida | Estrategia de ramas sostenida | Architecture Baseline | Architecture Baseline | Baseline de la iteración | Baseline de la iteración | Release Baseline |
| Change Control Manager | Change Request | Change Request | Change Request | Change Control | Change Control | Change Request Management | Change Request Management | Change Request Closure |
| Project Manager | Iteration Plan · Risk List | Iteration Plan · Risk List · Iteration Assessment | **Iteration Plan · Risk List · Iteration Assessment** — ítem y criterio que cierran `Use-Case Model#F1`, y barrido de toda afirmación de estado ajeno en el plan | Elaboration Planning | Elaboration Planning | Construction Iteration Planning | Construction Iteration Planning | Transition Planning · Closure |
| Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | Revisión de hito LCO | Revisión de hito LCO | Revisión de hito LCO — tercera solicitud | — | Revisión de hito LCA | — | Revisión de hito IOC | Revisión de hito PR |
| Business Process Analyst | **no trabaja** (`business-process-led = false`) | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja |

**Lectura del perfil.** El paralelismo se concentra donde no añade coordinación —prueba y despliegue, ramas y control de cambios corren en paralelo dentro de su tramo— y se evita donde la contienda de artefactos lo haría caro: Requirements, Project Management y Analysis & Design van en serie porque cada uno lee entero el artefacto del anterior. Añadir roles en paralelo no adelanta esta iteración: su reloj lo marca la cadena de artefactos, no el número de agentes.

**Por qué Inception It-3 mantiene el reparto y no lo estrecha.** Nueve de los diez roles no tienen defecto que corregir y su paso es de sostenimiento, no de producción: el Design Model no existe todavía y ningún rol de Analysis & Design salvo el Software Architect tiene trabajo. El reparto se mantiene porque la revisión de hito necesita el baseline completo en pie, no porque haya trabajo nuevo que hacer en cada casilla. Lo que sí cambia respecto a It-2 es la **naturaleza** del paso del System Analyst y de este rol: en It-2 el System Analyst rehacía traza y este rol reescribía su plan; en It-3 el System Analyst cierra el trabajo de traza y este rol enuncia la condición que lo verifica y barre de su plan toda afirmación sobre el estado de elementos ajenos.

**Ningún rol de este perfil declara preservado un artefacto que un defecto abierto alcanza.** La única casilla que en It-2 lo hacía era la del System Analyst, y su producto en It-3 es trabajo sobre el Use-Case Model, no preservación. Las demás casillas de sostenimiento se refieren a artefactos que el ledger del hito no alcanza.

**Puertas humanas, fuera del perfil de agentes.** Ninguna de las dos se planifica como recurso ni se le asigna un tramo:

| Puerta | Quién | Cuándo | Cómo se acota |
|---|---|---|---|
| Validación contra los sistemas reales (CON-015) | Equipo de Infraestructura (STK-003) con RRHH (STK-001) | Antes del cierre de Elaboration | Acotada en el Risk List como R003: techo de 14 días de cola, sin estimación, sin fecha proyectada. Si se agota el techo, el proceso se suspende y se escala; el remedio es otra iteración |
| Sanción de hito | Stakeholder, preguntado por el Management Reviewer | En cada revisión de hito — en esta fase, tres veces | No se cuantifica |

## Use Cases and Scenarios Addressed
**En esta iteración no se especifica ni se implementa ningún caso de uso, y es deliberado.** Inception iteración 3 no produce incremento funcional: enuncia y satisface la condición de cierre de los defectos que el hito registra sobre el baseline, y vuelve a someter la sanción de avance. La identificación y la especificación de casos de uso que dejó Inception It-1 se preservan, y el plan no las reabre.

Lo que sí se toca de cuatro de ellos es su **confirmación contra la arquitectura**, y es el trabajo del ítem 2: cuatro aristas `Realizes` quedaron en revisión cuando un cambio del Software Architecture Document cambió lo que hace el componente que realiza esos cuatro casos de uso. No se reescribe su flujo, su precondición ni su postcondición: se verifica que la especificación escrita siga describiendo el componente que la realiza hoy, y la retirada del marcador de sospecha se remite a la lente que lo sostiene.

| Caso de uso | Origen | Estado de su especificación en esta iteración | Trabajo de esta iteración | Iteración en que se implementa |
|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Especificado desde It-1 — arquitectónicamente significativo: obliga a decidir dónde se sella la marca y cómo se rechaza un duplicado (CON-021, AC-005). Sostenido sin reescritura | **Objeto del ítem 2:** confirmar que la especificación escrita sigue describiendo el componente que hoy la realiza —una única escritura por pulsación, sin registro de auditoría en la ruta de fichar | Elaboration It-1 |
| UC-002 Leer Noticias | FR-004, FR-012 | Identificado (actor, disparador, resultado); se especifica en Elaboración | No aplica: su arista no depende del componente que cambió | Construction It-1 |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Especificado desde It-1 — arquitectónicamente significativo: obliga a decidir cómo se proyecta un dato que no se copia y qué se muestra cuando falta (CON-012, R001). Sostenido sin reescritura | No aplica: lo realiza otro componente, cuya descripción no cambió | Elaboration It-1 |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | Especificado desde It-1 — es el primero con dos escenarios y el Tester necesita ver escrita su forma antes de que se detalle el resto. Sostenido sin reescritura | **Objeto del ítem 2:** confirmación de traza contra el componente de hoy | Construction It-1 |
| UC-005 Publicar Noticia | FR-005, FR-008 | Identificado; se especifica en Elaboración | No aplica: su arista no depende del componente que cambió | Construction It-1 |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | Identificado; se especifica en Elaboración | No aplica: su arista no depende del componente que cambió | Construction It-1 |
| UC-007 Despublicar Noticia | FR-007 | Identificado; se especifica en Elaboración | No aplica: su arista no depende del componente que cambió | Construction It-1 |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | Identificado; se especifica en Elaboración | **Objeto del ítem 2:** confirmación de traza. La sospecha es sobre la arista, no sobre la especificación, así que se puede afirmar de un caso de uso identificado | Construction It-2 |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Especificado desde It-1 — arquitectónicamente significativo: obliga a decidir la forma del rastro de auditoría que NFR-003 exige. Sostenido sin reescritura | **Objeto del ítem 2:** confirmación de traza contra el componente de hoy | Elaboration It-1 |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | Identificado; se especifica en Elaboración | No aplica: su arista no depende del componente que cambió | Construction It-1 |

**Por qué estos cuatro y no otros.** UC-001, UC-003 y UC-009 son los que deciden la arquitectura: la marca de tiempo del cliente con reintento idempotente, la proyección de AD sin copia y el rastro de auditoría de dos formas distintas. Especificarlos fija lo que el Software Architect no puede cambiar después sin coste. UC-004 se especifica porque tiene dos escenarios sobre un mismo proceso y el Tester necesita su forma escrita antes de que se detalle el resto. Los seis restantes se detallan en Elaboración, cuando la arquitectura y la prueba puedan consumirlos. De los siete que quedan fuera de la confirmación de esta iteración, UC-008 entra en ella porque comparte con los tres primeros el componente que cambió, no porque su especificación se adelante: lo que se confirma es la arista.

**Ningún caso de uso entra ni sale de la selección por causa de los defectos del hito.** Los defectos abiertos son de lectura de documentos: ninguno toca un requisito, un flujo, una precondición ni una postcondición de caso de uso alguno, y por tanto ninguno mueve la frontera entre esta iteración y Elaboration. Los cuatro cuya arista quedó en revisión se confirman; ninguno se reespecifica.

**Casos de uso que no se planifican, y por qué.** No se planifica ningún caso de uso de autenticación, de auditoría ni de sincronización: son restricciones transversales de la Supplementary Specification, incluidas desde cada caso de uso, y tratarlos como procesos de usuario sería añadir alcance que el stakeholder no declaró. No se planifica ningún caso de uso de arranque, de siembra de datos ni de estado del sistema: el portal arranca vacío (CON-018) y no hay nada que cargar.

## Evaluation Criteria
Dos capas, deliberadamente separadas: los criterios de aceptación que el stakeholder declaró y que el proyecto entero debe satisfacer, y los criterios de salida de **esta** iteración.

### Capa A — los cinco criterios declarados, cada uno con su iteración

Ninguno de los cinco se verifica en Inception, y ninguno queda huérfano: cada uno tiene una iteración nombrada en la que se verifica y la evidencia que lo cierra. Las iteraciones se nombran sobre el roadmap de siete de este plan.

| AC | Enunciado | Se verifica en | Evidencia que lo cierra | Estado en esta iteración |
|---|---|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo de desarrollo | Elaboration It-1 (primer recorrido) y PR | Prueba de UC-001 contra los sustitutos, con un recorrido completo de entrada y salida sin intervención de nadie del proyecto | No verificable aún — UC-001 no está implementado |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica | Construction It-1 | Prueba de UC-005 ejecutada por el actor «RRHH», sin que ningún rol del proyecto toque la pantalla | No verificable aún — UC-005 no está especificado |
| AC-003 | Cualquier empleado encuentra el teléfono o el email de un compañero en menos de 10 segundos | Elaboration It-1 (contra el directorio sustituto) y PR (con empleado real) | Medición de SS-P-03: del acceso al directorio al dato encontrado, con UC-003 ejecutándose | No verificable aún — UC-003 no está implementado |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación previa | Construction It-2 y PR | Escenario de primer uso sin instrucción previa en la prueba de cada iteración (SS-U-03), que es como se detecta R002 | No verificable aún — no hay pantalla de fichaje |
| AC-005 | Un fichaje hecho con la red caída hasta 5 minutos no se pierde, y al restablecerse queda registrado con la hora en que el empleado pulsó el botón, sin duplicarse | Elaboration It-1 y se repite en cada iteración | Escenario de corte de red provocado con marca de tiempo del cliente y envío repetido de la misma clave de idempotencia (SS-R-04, SS-R-05, SS-R-06) | No verificable aún — el mecanismo no está construido |

```plantuml
@startuml
title Cobertura de los criterios declarados por iteracion — ninguno se verifica en Inception
skinparam shadowing false
skinparam packageStyle rectangle

package "Inception It-2 — esta iteracion" {
  class "Baseline corregido\nhallazgos del hito con dueno y criterio\narquitectura candidata con traza completa" as INC <<incremento>>
}

package "Elaboration It-1" {
  class "AC-001 primer recorrido\nAC-003 contra sustituto\nAC-005 corte de red" as EL1 <<verificacion>>
}

package "Elaboration It-2" {
  class "Arquitectura ejecutandose\ncontra sustitutos\n(LCA)" as EL2 <<hito>>
}

package "Construction It-1" {
  class "AC-002 publicar sin\nasistencia tecnica" as CO1 <<verificacion>>
}

package "Construction It-2" {
  class "AC-004 primer uso\nsin formacion" as CO2 <<verificacion>>
}

package "Transition It-1" {
  class "AC-001 a AC-005\ncon empleado real\n(PR)" as TR1 <<verificacion>>
}

INC --> EL1 : hace posible
EL1 --> EL2 : alimenta
EL2 --> CO1 : arquitectura sostenida
CO1 --> CO2 : pantallas construidas
CO2 --> TR1 : producto completo

note bottom of INC
  Inception no verifica ningun AC:
  su incremento es el baseline sobre el
  que las iteraciones siguientes verifican.
  Declararlo cerrado aqui seria declarar
  verificado lo que nadie ha ejecutado.
end note
@enduml
```

### Capa B — criterios de salida de esta iteración

La iteración cierra cuando **todos** se cumplen. Los evalúan los revisores de hito; el veredicto LCO lo emite el ReviewCoordinator, no este documento. Cada criterio que se refiere a un hallazgo lo cita por su identificador y enuncia **la condición que lo cierra como propiedad del contenido del artefacto**: el estado de un hallazgo vive en el ledger y este plan no lo declara.

| # | Criterio de salida | Evidencia |
|---|---|---|
| E1 | La tabla de trazabilidad del Software Architecture Document registra qué elemento realiza NFR-002, o declara con fila y nota que la ventana 7:00–19:00 es del parque (CON-016) y no de un componente, coincidiendo con la sección «Quality» — condición de cierre de `SAD#F1` | Software Architecture Document, «Traceability»; la arista en el grafo de traza |
| E2 | El Use-Case Model declara por escrito, caso por caso, que UC-001, UC-004, UC-008 y UC-009 siguen siendo ciertos contra el COMP-004 que el SAD declara hoy, y el grafo de traza no conserva marca de sospecha sobre las cuatro aristas `Realizes` de COMP-004 — condición de cierre de `Use-Case Model#F1` | Use-Case Model; el grafo de traza |
| E3 | Este plan asigna ítem de trabajo al `Use-Case Model#F1` con criterio de salida que lo verifica, y ninguna de sus afirmaciones describe como preservado un artefacto que un hallazgo abierto alcanza — condición de cierre de `Iteration Plan#F2` | este Iteration Plan |
| E4 | Ninguna frase de este plan afirma el estado de un elemento cuyo registro pertenece a otro artefacto; los hallazgos se citan por identificador y su estado se remite al ledger — condición de cierre de `Iteration Plan#F1` | este Iteration Plan |
| E5 | El Software Architecture Document no conserva identificador de tres dígitos inventado, ni columna de iteración que contradiga a este plan, ni trabajo de auditoría por fichaje que NFR-003 no exige — condición de cierre de `SAD#F2`, `SAD#F3` y `SAD#F4` | Software Architecture Document |
| E6 | El baseline que ningún hallazgo alcanza se preserva y sigue cubriendo los 12 requisitos declarados: 10 casos de uso, los 3 arquitectónicamente significativos y UC-004 especificados. El Use-Case Model evoluciona en la confirmación de traza y no en la especificación, que es lo que este criterio protege | Development Case; Vision; Supplementary Specification; Use-Case Model |
| E7 | Los riesgos siguen identificados y clasificados, R001 y R002 conservan identificador y magnitud declarados, y toda aceptación Significant consta con la concesión del stakeholder | Risk List |
| E8 | Existe roadmap de siete iteraciones con las revisiones de hito y sus criterios de salida; cada criterio de aceptación declarado tiene una iteración asignada | este Iteration Plan |
| E9 | Existe entorno de build en la CI del proveedor SCM y está en verde | Implementation Model en el SCM; la ejecución de CI del proyecto |
| E10 | Existen las estrategias de ramas y de despliegue, y el ledger de Change Request está abierto | `docs/BRANCHING_STRATEGY.md`; `docs/DEPLOYMENT_STRATEGY.md`; Change Request |
| E11 | Ningún riesgo se ha cerrado por decisión del equipo, y ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide | Risk List; este Iteration Plan |
| E12 | La sanción de avance se ha vuelto a solicitar sobre la evidencia corregida, y el veredicto consta como del ReviewCoordinator | Review Record; acta de sanción del Management Reviewer |

E1 a E5 son las condiciones de cierre de los cinco hallazgos del hito sobre artefactos del baseline, una por una, con la evidencia que cada una exige. E6 y E7 declaran explícitamente lo que **no** se reabre: corregir un documento no autoriza a reescribir el baseline entero.

**Ninguna Change Request se abre por estos hallazgos.** Todos son corrección de contenido dentro del alcance declarado y ninguno toca una línea de alcance; el ledger de Change Request no tiene por tanto entrada que los cubra, y esa ausencia es la correcta.

