## Document Control
- **Phase:** Inception
- **Status:** Plan vigente de Inception iteración 2 — la fase necesita la iteración que no tenía planificada, y esta es su plan fino
- **Milestone Target:** LCO — no alcanzado; el veredicto de la re-sanción es del ReviewCoordinator y este documento no lo declara

## Iteration Objectives

**Iteración en curso: Inception, iteración 1.** Es la iteración que establece el proyecto: qué se va a construir, con qué riesgos y sobre qué arquitectura candidata. No entrega código ejecutable y no lo pretende — en Inception el incremento verificable es el **baseline de requisitos, la lista de riesgos clasificada y la arquitectura candidata**, sobre los que el hito LCO decide si el proyecto es viable.

Los objetivos, en el orden en que se persiguen:

| # | Objetivo | Por qué en esta iteración y no después |
|---|---|---|
| O1 | Poner el proceso en vigor: Development Case y contrato de contribución | Sin adaptación publicada ningún rol sabe qué leyes aplican a su trabajo. Es la entrada de todo lo demás |
| O2 | Fijar el baseline de requisitos: Vision, Use-Case Model y Supplementary Specification, con los 10 casos de uso identificados y los arquitectónicamente significativos especificados | El alcance de cada iteración posterior se selecciona por caso de uso; sin el modelo no hay unidad de planificación |
| O3 | Levantar y clasificar los riesgos, con estrategia y, donde la magnitud lo exige, la aceptación del stakeholder | El orden de las iteraciones lo dicta el riesgo. Un riesgo sin clasificar no ordena nada |
| O4 | Trazar el roadmap grueso de las seis iteraciones y las cuatro revisiones de hito | El stakeholder necesita saber a qué se está comprometiendo el proyecto antes de aprobarlo |
| O5 | Producir la arquitectura candidata | Es la entrada del Software Architect en Elaboration; sin ella la primera iteración de Elaboration empieza en frío |
| O6 | Levantar el entorno de build y las estrategias de ramas, despliegue y control de cambios | Un proyecto sin CI y sin estrategia de ramas no puede integrar nada en la iteración siguiente |

**No es objetivo de esta iteración** implementar ningún caso de uso, ni medir NFR-001, ni verificar ningún criterio de aceptación con un empleado real. Nada del alcance se construye antes de que la arquitectura candidata exista.

## Plan and Milestones
### Roadmap grueso — seis iteraciones hasta el Product Release

El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y ninguna fase ha cerrado todavía, así que no existe ninguna cifra medida. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

```plantuml
@startgantt
title Portal del Empleado — roadmap: seis iteraciones y sus revisiones de hito. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Inception It-1] lasts 1 day
[Elaboration It-1] lasts 1 day
[Elaboration It-2] lasts 1 day
[Construction It-1] lasts 1 day
[Construction It-2] lasts 1 day
[Transition It-1] lasts 1 day

[Elaboration It-1] starts at [Inception It-1]'s end
[Elaboration It-2] starts at [Elaboration It-1]'s end
[Construction It-1] starts at [Elaboration It-2]'s end
[Construction It-2] starts at [Construction It-1]'s end
[Transition It-1] starts at [Construction It-2]'s end

[LCO — revision de hito] happens at [Inception It-1]'s end
[LCA — revision de hito] happens at [Elaboration It-2]'s end
[IOC — revision de hito] happens at [Construction It-2]'s end
[PR — revision de hito] happens at [Transition It-1]'s end
@endgantt
```

**Por qué seis iteraciones y no otra cifra.** El perfil «goma» del proceso reparte iteraciones como Inception 5 %, Elaboration 20 %, Construction 65 %, Transition 10 %. Aplicado a seis iteraciones daría [0,3 · 1,2 · 3,9 · 0,6], que no son iteraciones; redondeado a la regla 6 ± 3 y corregido contra el perfil de riesgo del proyecto da lo siguiente. La distribución se justifica por circunstancias, no por simetría, y **es una distribución de número de iteraciones, no de gasto**: el gasto no se reparte por este perfil, se mide, y ninguna fase ha cerrado.

| Fase | Iteraciones | Ajuste sobre el perfil | Fundamento |
|---|---|---|---|
| Inception | 1 | mínimo, no 0,3 | El alcance llega declarado y completo — 12 requisitos, 23 restricciones, 5 criterios de aceptación, 3 objetivos de negocio, con identificadores. No hay descubrimiento de alcance que hacer, solo su baseline. Una iteración basta para el LCO y estirarla sería ceremonia |
| Elaboration | 2 | al alza, no 1,2 | Aquí está todo el riesgo real del proyecto: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente (CON-021, CON-022, FR-011) y auditoría de dos juegos de campos (NFR-003)— más la proyección de AD sin copia (CON-012). Además el gate humano de CON-015 llega **antes del cierre de Elaboration**, y su cola se absorbe con otra iteración, no recortando alcance |
| Construction | 2 | a la baja, no 3,9 | El alcance son 10 casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se retiró en Elaboration |
| Transition | 1 | al alza, no 0,6 | El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **6** | dentro de 6 ± 3 | Ni menos de 3 (exposición al riesgo insuficiente) ni más de 9 (sobrecarga de proceso) |

### Hitos y criterios de salida

| Hito | Cierra con | Criterios de salida | Estado |
|---|---|---|---|
| **LCO** — Inception It-2 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | (1) Los stakeholders están de acuerdo en el alcance; (2) el proyecto es viable; (3) los riesgos iniciales están identificados y clasificados; (4) existe roadmap de iteraciones con sus revisiones; (5) existe arquitectura candidata y todo requisito declarado tiene elemento que lo realiza en su tabla de traza | No alcanzado — la sanción se negó en It-1; esta iteración produce la evidencia corregida que la re-sanción evalúa |
| **LCA** — Elaboration It-2 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | (1) La arquitectura está ejecutándose contra los sustitutos y sostiene los tres casos de uso significativos; (2) los riesgos R001, R004 y R005 tienen su tratamiento **ejercido** contra un escenario, con la causa de R004 y R005 aceptada y no retirada, y R003 acotado en el Risk List sin mitigación del lado del equipo; (3) el resultado de la validación humana de CON-015 está incorporado como entrada; (4) los 10 casos de uso están especificados; (5) el Design Model fija las dos formas de auditoría y la representación del instante del fichaje | No iniciado |
| **IOC** — Construction It-2 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | (1) Los 10 casos de uso están implementados e integrados contra los sustitutos; (2) las pruebas de iteración pasan; (3) NFR-001 se ha medido contra sus umbrales declarados; (4) la documentación de usuario existe | No iniciado |
| **PR** — Transition It-1 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | (1) AC-001 a AC-005 verificados; (2) notas de entrega y documentación de usuario final; (3) el ledger de Change Request está cerrado; (4) el stakeholder sanciona la entrega | No iniciado |

Las cuatro revisiones de hito las convoca el ReviewCoordinator y en ellas el Management Reviewer pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Ningún hito de este documento se declara cerrado aquí: los escribe el ReviewCoordinator. La revisión LCO se celebra dos veces —una por iteración— y solo la segunda puede conceder la sanción.

### Iteración en curso — Inception iteración 1, plan fino

Los ítems de trabajo son las etapas que el proceso ejecuta en Inception, cada una con el rol que la posee. El orden no es una preferencia: Requirements consume lo que Environment deja, Analysis & Design consume el modelo de requisitos, y las dos últimas disciplinas cierran sobre lo integrado. **Ningún ítem de trabajo lleva tamaño**, ni en horas, ni en días, ni en persona-semana, ni en puntos: esta iteración no tiene gasto medido del que pronosticar, y CON-009 no solo no declara presupuesto en tokens sino que prohíbe al equipo fijar uno. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Inception iteracion 1 — plan fino: items de trabajo y propietario, en orden. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Process Engineer — Development Case y contribucion] lasts 1 day
[System Analyst — Vision, casos de uso, Suppl. Spec] lasts 1 day
[Project Manager — Risk List e Iteration Plan] lasts 1 day
[Software Architect — arquitectura candidata] lasts 1 day
[Integrator — entorno de build] lasts 1 day
[Test Manager — Test Evaluation Summary] lasts 1 day
[Deployment Manager — estrategia de despliegue] lasts 1 day
[Configuration Manager — estrategia de ramas] lasts 1 day
[Change Control Manager — Change Request] lasts 1 day
[Revision LCO — Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator] lasts 1 day

[System Analyst — Vision, casos de uso, Suppl. Spec] starts at [Process Engineer — Development Case y contribucion]'s end
[Project Manager — Risk List e Iteration Plan] starts at [System Analyst — Vision, casos de uso, Suppl. Spec]'s end
[Software Architect — arquitectura candidata] starts at [Project Manager — Risk List e Iteration Plan]'s end
[Integrator — entorno de build] starts at [Software Architect — arquitectura candidata]'s end
[Test Manager — Test Evaluation Summary] starts at [Integrator — entorno de build]'s end
[Deployment Manager — estrategia de despliegue] starts at [Integrator — entorno de build]'s end
[Configuration Manager — estrategia de ramas] starts at [Test Manager — Test Evaluation Summary]'s end
[Change Control Manager — Change Request] starts at [Configuration Manager — estrategia de ramas]'s end
[Revision LCO — Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator] starts at [Change Control Manager — Change Request]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Depende de |
|---|---|---|---|---|
| 1 | Development Case y contrato de contribución | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | — |
| 2 | Baseline de requisitos | System Analyst | Vision · Use-Case Model · Supplementary Specification | 1 |
| 3 | Iniciación del proyecto | Project Manager | **este** Iteration Plan · Risk List | 2 |
| 4 | Arquitectura candidata | Software Architect | Software Architecture Document | 3 |
| 5 | Entorno de build | Integrator | Implementation Model en el SCM | 4 |
| 6 | Plan de prueba de la iteración | Test Manager | Test Evaluation Summary | 5 |
| 6 bis | Estrategia de despliegue | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | 5 |
| 7 | Estrategia de ramas | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | 6 |
| 7 bis | Gestión de Change Request | Change Control Manager | Change Request | 7 |
| 8 | Revisión de hito LCO | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito; hallazgos en el Review Record | 7 bis |

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio de la iteración hasta la puerta. Ninguno lleva cifra de gasto: el primer pronóstico de gasto se escribe cuando una fase cierre y su gasto medido exista.

```plantuml
@startuml
title Iteracion 1 de Inception — cadena critica: tramos de agente secuenciales hasta la puerta LCO
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Repositorio del proyecto listo\n(README, docs/inputs/employee-portal-design.html, estructura de carpetas);
note right
  Punto de partida: ningun rol ha
  producido todavia un artefacto.
end note

partition "Tramo 1 — Environment (High)" {
  :Process Engineer\nDevelopment Case · docs/CONTRIBUTING.md;
}

partition "Tramo 2 — Requirements (Critical)" {
  :System Analyst\nVision · Use-Case Model · Supplementary Specification;
}

partition "Tramo 3 — Project Management (High)" {
  :Project Manager\nRisk List · Iteration Plan;
}

partition "Tramo 4 — Analysis & Design (Medium)" {
  :Software Architect\nSoftware Architecture Document\n(arquitectura candidata);
}

partition "Tramo 5 — Implementation (Medium)" {
  :Integrator\nentorno de build — Implementation Model en el SCM;
}

partition "Tramo 6 — Test (Low) y Deployment (Low)" {
  fork
    :Test Manager\nTest Evaluation Summary;
  fork again
    :Deployment Manager\ndocs/DEPLOYMENT_STRATEGY.md;
  end fork
}

partition "Tramo 7 — Configuration & Change Management (Medium)" {
  fork
    :Configuration Manager\ndocs/BRANCHING_STRATEGY.md;
  fork again
    :Change Control Manager\nChange Request;
  end fork
}

partition "Puerta — revision de hito LCO" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :ReviewCoordinator;
}

:LCO evaluado por el ReviewCoordinator;
note right
  Ningun tramo lleva cifra de gasto:
  ninguna fase ha cerrado, asi que no
  existe gasto medido del que pronosticar.
  El primer pronostico se escribe cuando
  Inception cierre, con su gasto medido.
  La puerta humana CON-015 no aparece aqui:
  no es trabajo del equipo (CON-015).
end note
stop
@enduml
```

### Gasto y relojes — lo que este plan no puede decir todavía

Se mantienen dos cantidades, siempre **en paralelo y nunca sumadas**:

| Cantidad | Qué es | Estado en esta iteración |
|---|---|---|
| **Trabajo de agente** | tokens gastados y tiempo transcurrido medido | **Sin pronóstico.** Ninguna fase ha cerrado, así que no hay gasto medido de fase del que pronosticar, y CON-009 prohíbe fijar un presupuesto. Las cifras medidas de Inception It-1 constan en la Iteration Assessment como registro de esa iteración; no se convierten en pronóstico y no se citan como velocidad. Ningún ítem de trabajo lleva tamaño |
| **Cola humana** | espera de una persona, en días de cola | **Un solo gate acotado:** la validación de CON-015 (Infraestructura con RRHH) antes del cierre de Elaboration, con techo de 14 días en el Risk List (R003), sin estimación y sin fecha proyectada. Su valor real se mide y se reporta aparte. No aparece en esta iteración porque no es trabajo del equipo. La sanción de hito es la segunda espera y no se cuantifica |

El alcance declarado no se recorta ni se aplaza para caber en una estimación: si el proyecto se retrasa, el recurso es **otra iteración**, y reducir alcance es una petición de cambio que decide el stakeholder.

### Iteración siguiente, en construcción — Elaboration iteración 1

Se enuncia en grueso; su plan fino se escribe cuando la re-sanción de hito abra la fase. Planificarla en detalle ahora sería especulación: no hay arquitectura aprobada ni gasto medido de fase. Elaboration It-1 no se abre mientras `SAD#F1` siga abierto o la sanción siga negada.

**Objetivo:** que la arquitectura empiece a ejecutarse contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos. **Casos de uso:** UC-001 (el mecanismo de marca de tiempo del cliente y el reintento idempotente), UC-003 (la proyección de AD sin copia, con los huecos de R001 a la vista) y UC-009 (la forma del rastro de auditoría que NFR-003 exige). La selección es por significación arquitectónica y no cambia.

**Qué se hace con cada riesgo Significant, sin confundir «ejercido» con «retirado».** «Ejercido» significa que la iteración confronta el riesgo con un escenario y lo convierte en un hecho conocido. «Retirado» significa que su causa deja de existir. Ninguno de los cuatro Significant se retira en Elaboration It-1, y el plan no promete lo contrario: tres de los cuatro tienen la causa fijada por una restricción declarada o fuera del control del equipo, y el cuarto se acota en el Risk List, no aquí.

| Riesgo | Magnitud | Estado en el Risk List | Qué hace Elaboration It-1 | Qué NO hace |
|---|---|---|---|---|
| R001 — huecos de puesto y extensión en AD | Significant | Aceptado, con mitigación declarada | **Se ejerce:** el directorio de prueba trae puesto y extensión vacíos desde la primera ejecución (CON-014) y UC-003 se prueba contra él antes de construir la UI del directorio | No rellena AD: el relleno es de la organización y el proyecto no escribe en AD (CON-013) |
| R003 — cola del gate humano de validación (CON-015) | Significant | Aceptado, **sin mitigación del lado del equipo** | **Nada:** la cola no es trabajo del equipo y no se planifica. El equipo no la espera parado —construye y prueba contra sustitutos (CON-014)— y el gate no aparece en esta iteración ni como etapa ni como recurso | No tiene mitigación, y este plan no le atribuye ninguna. Se acota en el Risk List: techo de 14 días de cola, sin estimación. Si retrasa el hito, el remedio es otra iteración |
| R004 — divergencia entre sustitutos y sistemas reales | Significant | Aceptado, mecanismo fijado por CON-013 y CON-014 | **Se confronta por escenario, con la causa aceptada:** los valores de conexión y los nombres de atributo viven en configuración y nunca en código (SS-F-06), y la prueba corre entera contra los sustitutos | No elimina la divergencia: su causa es que el equipo no opera los sistemas reales. Convierte un fallo tardío en un cambio de configuración |
| R005 — hora del fichaje sellada por el cliente | Significant | Aceptado, mecanismo fijado por CON-021 | **Se confronta por escenario, con la causa aceptada:** reloj de cliente desviado en la prueba, para que la magnitud del desvío sea un hecho conocido, y la hora sellada conservada a través del reintento | No cambia la regla: que la marca sea la hora del clic y no la de recepción es una regla declarada, y cambiarla no es del equipo |

**Los dos Moderate que Elaboration It-1 evita por decisión de diseño.** R006 (un molde único de auditoría para dos juegos de campos) y R007 (la hora local ambigua del cambio de hora de octubre) se evitan en la etapa **Designer — Design Model**: allí se fijan las dos formas de registro de auditoría y la representación del instante sin ambigüedad, que es el trabajo que retira la causa de cada uno.

**Condición de entrada, no un ítem de trabajo.** Elaboration It-1 no se abre mientras `SAD#F1` siga abierto: el criterio de salida LCO (5) depende de que todo requisito declarado tenga elemento que lo realice en la tabla de traza, y construir sobre una tabla a la que le falta un requisito es construir sobre una promesa. La re-sanción de hito es la única transición que abre la fase.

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

[Revision LCO It-1 — sancion no concedida] happens at [Inception It-1]'s end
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

### Iteración en curso — Inception iteración 2, plan fino

Los ítems de trabajo son las etapas que el proceso ejecuta en Inception, cada una con el rol que la posesiona. Esta iteración **no rehace el baseline**: lo que ningún hallazgo ni ninguna orden del stakeholder alcanza se preserva tal como está, y el trabajo se concentra en los seis hallazgos abiertos y en volver a someter la sanción. **Ningún ítem de trabajo lleva tamaño**, ni en horas, ni en días, ni en persona-semana, ni en puntos: la fase no tiene gasto medido del que pronosticar, y CON-009 no solo no declara presupuesto en tokens sino que prohíbe al equipo fijar uno. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Inception iteracion 2 — plan fino: items de trabajo y propietario, en orden. La unidad del eje es un tramo ordinal, no una duracion medida
hide footbox

[Process Engineer — Development Case] lasts 1 day
[System Analyst — baseline de requisitos sin cambios] lasts 1 day
[Project Manager — Risk List#F1 y Iteration Plan#F1] lasts 1 day
[Software Architect — SAD#F1 Major y SAD#F2 a SAD#F4] lasts 1 day
[Integrator — entorno de build] lasts 1 day
[Test Manager — Test Evaluation Summary] lasts 1 day
[Deployment Manager — estrategia de despliegue] lasts 1 day
[Configuration Manager — estrategia de ramas] lasts 1 day
[Change Control Manager — Change Request] lasts 1 day
[Revision LCO It-2 — re-sancion] lasts 1 day

[System Analyst — baseline de requisitos sin cambios] starts at [Process Engineer — Development Case]'s end
[Project Manager — Risk List#F1 y Iteration Plan#F1] starts at [System Analyst — baseline de requisitos sin cambios]'s end
[Software Architect — SAD#F1 Major y SAD#F2 a SAD#F4] starts at [Project Manager — Risk List#F1 y Iteration Plan#F1]'s end
[Integrator — entorno de build] starts at [Software Architect — SAD#F1 Major y SAD#F2 a SAD#F4]'s end
[Test Manager — Test Evaluation Summary] starts at [Integrator — entorno de build]'s end
[Deployment Manager — estrategia de despliegue] starts at [Integrator — entorno de build]'s end
[Configuration Manager — estrategia de ramas] starts at [Test Manager — Test Evaluation Summary]'s end
[Change Control Manager — Change Request] starts at [Configuration Manager — estrategia de ramas]'s end
[Revision LCO It-2 — re-sancion] starts at [Change Control Manager — Change Request]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Depende de |
|---|---|---|---|---|
| 1 | Development Case en vigor — sin delta nuevo | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | — |
| 2 | Baseline de requisitos preservado | System Analyst | Vision · Use-Case Model · Supplementary Specification, sin hallazgo ni CR que los alcance | 1 |
| 3 | Cierre de `Risk List#F1` e `Iteration Plan#F1` | Project Manager | Risk List · **este** Iteration Plan | 2 |
| 4 | Cierre de `SAD#F1` (Major) y `SAD#F2`, `SAD#F3`, `SAD#F4` (Minor) | Software Architect | Software Architecture Document | 3 |
| 5 | Entorno de build sostenido | Integrator | Implementation Model en el SCM | 4 |
| 6 | Plan de prueba de la iteración | Test Manager | Test Evaluation Summary | 5 |
| 6 bis | Estrategia de despliegue sostenida | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | 5 |
| 7 | Estrategia de ramas sostenida | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | 6 |
| 7 bis | Gestión de Change Request | Change Control Manager | Change Request | 7 |
| 8 | Revisión de hito LCO — re-sanción | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito; hallazgos en el Review Record | 7 bis |

El ítem 4 es el que retiene el hito: `SAD#F1` mantiene sin cumplir el criterio de salida (5). Los ítems 6, 6 bis, 7 y 7 bis no tienen defecto que corregir y se ejecutan para que la revisión de hito se celebre sobre el baseline completo, no sobre un subconjunto.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio de la iteración hasta la puerta. Ninguno lleva cifra de gasto de esta iteración: el gasto medido se registra en la Iteration Assessment cuando la fase cierre.

```plantuml
@startuml
title Inception iteracion 2 — cadena critica: tramos de agente secuenciales hasta la puerta de re-sancion LCO
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Baseline de Inception iteracion 1
con dos hallazgos Major y cuatro Minor abiertos;
note right
  Punto de partida: la sancion de avance
  se nego en la revision LCO de It-1.
  Nada se reabre salvo lo que un hallazgo
  o una orden del stakeholder alcanza.
end note

partition "Tramo 1 — Environment (High)" {
  :Process Engineer
  Development Case — sin cambios pedidos;
}

partition "Tramo 2 — Requirements (Critical)" {
  :System Analyst
  Vision · Use-Case Model · Supplementary Specification
  — sin hallazgo ni CR que los alcance;
}

partition "Tramo 3 — Project Management (High)" {
  :Project Manager
  Risk List — Risk List#F1 (fuente de la escala)
  Iteration Plan — Iteration Plan#F1 (ejercido vs retirado)
  y el plan de esta iteracion;
}

partition "Tramo 4 — Analysis & Design (Medium)" {
  :Software Architect
  SAD#F1 Major — NFR-002 con elemento que lo realiza
  SAD#F2 · SAD#F3 · SAD#F4 Minor;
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

## Resources

El plan se construye sobre el proceso que el motor ejecuta, adaptado por el Development Case. Lo que sigue es el **perfil de agentes por iteración**: qué rol trabaja en qué iteración y qué produce. Un rol aparece en una iteración sólo si el proceso ejecuta su etapa en la fase de esa iteración y el Development Case no lo ha apagado.

| Rol | Inception It-1 | Elaboration It-1 | Elaboration It-2 | Construction It-1 | Construction It-2 | Transition It-1 |
|---|---|---|---|---|---|---|
| Process Engineer | DC · CONTRIBUTING | DC | DC | DC · CONTRIBUTING | DC | DC · CONTRIBUTING |
| System Analyst | Vision · UCM · Suppl. Spec | Use-Case Specification | Use-Case Specification | Use-Case Refinement | Use-Case Refinement | Requirements Closure |
| Requirements Specifier | — | Detalle de UC y umbrales NFR | Detalle de UC y umbrales NFR | Requirements Update | Requirements Update | — |
| User Interface Designer | — | Storyboard de UC | Storyboard de UC | Boundary classes · mapa de navegación | Boundary classes | — |
| Software Architect | Arquitectura candidata | Architecture Baseline | Architecture Baseline · gate | Architecture Refinement | Iteration Baseline Review | Design Closure |
| Designer | — | Analysis classes · Design Model | Design Model | Design Model | Design Model | Design Model |
| Database Designer | — | Data Model en el Design Model | Data Model en el Design Model | Data Model en el Design Model | Data Model en el Design Model | Data Model |
| Capsule Designer | **no trabaja** (`real-time-system = false`) | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja |
| Implementer | — | Executable Architecture | Executable Architecture | Component Implementation | Component Implementation | Defect Resolution |
| Code Reviewer | — | Code Review | Code Review | Code Review | Code Review | Code Review (release) |
| Integrator | Entorno de build | Architecture Build | Architecture Build | Iteration Build | Iteration Build | Release Build |
| Test Manager | Test Evaluation Summary | Test Plan · Test Evaluation Summary | Test Evaluation Summary | Test Evaluation Summary | Test Evaluation Summary | Final Test Evaluation Summary |
| Test Designer | — | Test Cases | Test Cases | Test Cases | Test Cases | Acceptance Test Design |
| Tester | — | Prueba de arquitectura | Prueba de arquitectura | Test Execution | Test Execution | Acceptance Test Execution |
| Test Analyst | — | Coverage Analysis | Coverage Analysis | Test Results Analysis | Test Results Analysis | Final Test Analysis |
| Deployment Manager | Estrategia de despliegue | Deployment Topology | Deployment Topology | — | — | Production Deployment |
| Technical Writer | — | — | — | User Documentation | User Documentation | User Documentation final |
| Configuration Manager | Estrategia de ramas | Architecture Baseline | Architecture Baseline | Baseline de la iteración | Baseline de la iteración | Release Baseline |
| Change Control Manager | Change Request | Change Control | Change Control | Change Request Management | Change Request Management | Change Request Closure |
| Project Manager | **Iteration Plan · Risk List** | Elaboration Planning | Elaboration Planning | Construction Iteration Planning | Construction Iteration Planning | Transition Planning · Closure |
| Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | Revisión de hito LCO | — | Revisión de hito LCA | — | Revisión de hito IOC | Revisión de hito PR |
| Business Process Analyst | **no trabaja** (`business-process-led = false`) | no trabaja | no trabaja | no trabaja | no trabaja | no trabaja |

**Lectura del perfil.** El paralelismo se concentra donde no añade coordinación —prueba y despliegue, ramas y control de cambios corren en paralelo dentro de su tramo— y se evita donde la contienda de artefactos lo haría caro: Requirements, Project Management y Analysis & Design van en serie porque cada uno lee entero el artefacto del anterior. Añadir roles en paralelo no adelanta esta iteración: su reloj lo marca la cadena de artefactos, no el número de agentes.

**Puertas humanas, fuera del perfil de agentes.** Ninguna de las dos se planifica como recurso ni se le asigna un tramo:

| Puerta | Quién | Cuándo | Cómo se acota |
|---|---|---|---|
| Validación contra los sistemas reales (CON-015) | Equipo de Infraestructura (STK-003) con RRHH (STK-001) | Antes del cierre de Elaboration | Acotada en el Risk List como R003: techo de 14 días de cola, sin estimación, sin fecha proyectada. Si se agota el techo, el proceso se suspende y se escala; el remedio es otra iteración |
| Sanción de hito | Stakeholder, preguntado por el Management Reviewer | En cada revisión de hito | No se cuantifica |

## Use Cases and Scenarios Addressed

**En esta iteración no se implementa ningún caso de uso.** Inception no entrega un ejecutable: entrega el baseline que hace posible seleccionar casos de uso por iteración. Lo que sí queda hecho sobre el alcance es su identificación y, sobre cuatro de ellos, su especificación.

| Caso de uso | Origen | Estado al final de esta iteración | Iteración en que se implementa |
|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | **Especificado** — arquitectónicamente significativo: obliga a decidir dónde se sella la marca y cómo se rechaza un duplicado (CON-021, AC-005) | Elaboration It-1 |
| UC-002 Leer Noticias | FR-004, FR-012 | Identificado (actor, disparador, resultado); se especifica en Elaboración | Construction It-1 |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | **Especificado** — arquitectónicamente significativo: obliga a decidir cómo se proyecta un dato que no se copia y qué se muestra cuando falta (CON-012, R001) | Elaboration It-1 |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | **Especificado** — es el primero con dos escenarios y el Tester necesita ver escrita su forma antes de que se detalle el resto | Construction It-1 |
| UC-005 Publicar Noticia | FR-005, FR-008 | Identificado; se especifica en Elaboración | Construction It-1 |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | Identificado; se especifica en Elaboración | Construction It-1 |
| UC-007 Despublicar Noticia | FR-007 | Identificado; se especifica en Elaboración | Construction It-1 |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | Identificado; se especifica en Elaboración | Construction It-2 |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | **Especificado** — arquitectónicamente significativo: obliga a decidir la forma del rastro de auditoría que NFR-003 exige | Elaboration It-1 |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | Identificado; se especifica en Elaboración | Construction It-1 |

**Por qué estos cuatro y no otros.** UC-001, UC-003 y UC-009 son los que deciden la arquitectura: la marca de tiempo del cliente con reintento idempotente, la proyección de AD sin copia y el rastro de auditoría de dos formas distintas. Especificarlos ahora fija lo que el Software Architect no puede cambiar después sin coste. UC-004 se especifica porque tiene dos escenarios sobre un mismo proceso y el Tester necesita su forma escrita antes de que se detalle el resto. Los seis restantes se detallan en Elaboración, cuando la arquitectura y la prueba puedan consumirlos.

**Casos de uso que no se planifican, y por qué.** No se planifica ningún caso de uso de autenticación, de auditoría ni de sincronización: son restricciones transversales de la Supplementary Specification, incluidas desde cada caso de uso, y tratarlos como procesos de usuario sería añadir alcance que el stakeholder no declaró. No se planifica ningún caso de uso de arranque, de siembra de datos ni de estado del sistema: el portal arranca vacío (CON-018) y no hay nada que cargar.

## Evaluation Criteria

Dos capas, deliberadamente separadas: los criterios de aceptación que el stakeholder declaró y que el proyecto entero debe satisfacer, y los criterios de salida de **esta** iteración.

### Capa A — los cinco criterios declarados, cada uno con su iteración

Ninguno de los cinco se verifica en Inception, y ninguno queda huérfano: cada uno tiene una iteración nombrada en la que se verifica y la evidencia que lo cierra.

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

package "Inception It-1 — esta iteracion" {
  class "Baseline de requisitos\nriesgos clasificados\narquitectura candidata" as INC <<incremento>>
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

La iteración cierra cuando **todos** se cumplen. Los evalúan los revisores de hito; el veredicto LCO lo emite el ReviewCoordinator, no este documento.

| # | Criterio de salida | Evidencia |
|---|---|---|
| E1 | El Development Case está en vigor y declara sus deltas: Business Modeling inactiva, ningún OPTIONAL disparado, idioma español, sustitutos primero | Development Case, secciones «Disciplines and Intensity» y «Optional Artifact Triggers» |
| E2 | El baseline de requisitos existe y cubre los 12 requisitos declarados: 10 casos de uso identificados, los 3 arquitectónicamente significativos y UC-004 especificados | Use-Case Model; Supplementary Specification; Vision |
| E3 | Los riesgos están identificados y clasificados con probabilidad, impacto, magnitud, estrategia, mitigación y contingencia; R001 y R002 conservan su identificador y su magnitud declarados | Risk List |
| E4 | Toda aceptación de un riesgo Significant o High consta con la concesión del stakeholder, no con una decisión del equipo | Risk List, «Risk Mitigation and Contingency» |
| E5 | Existe roadmap de seis iteraciones con las cuatro revisiones de hito y sus criterios de salida; cada criterio de aceptación declarado tiene una iteración asignada | este Iteration Plan |
| E6 | Existe arquitectura candidata y nombra los tres puntos que deciden el diseño: dónde se sella la marca del fichaje, cómo se proyecta AD sin copia y qué forma tiene el rastro de auditoría | Software Architecture Document |
| E7 | Existe entorno de build en la CI del proveedor SCM | Implementation Model en el SCM |
| E8 | Existen las estrategias de ramas y de despliegue, y el ledger de Change Request está abierto | `docs/BRANCHING_STRATEGY.md`; `docs/DEPLOYMENT_STRATEGY.md`; Change Request |
| E9 | Ningún riesgo se ha cerrado por decisión del equipo, y ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide | Risk List; este Iteration Plan |
