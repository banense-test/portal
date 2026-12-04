## Document Control
- **Phase:** Elaboración
- **Status:** Plan vigente — un único roadmap de nueve iteraciones con la fase de Construction baselined, un único plan fino (Elaboration iteración 2, trece ítems) y una única numeración compartida por el diagrama y la tabla; una sola lista de seis criterios de salida de LCA con dueño y evidencia; el gasto se pronostica desde el actual medido de Elaboration It-1
- **Milestone Target:** LCA — no alcanzado; el veredicto es del ReviewCoordinator y este plan no lo declara
- **Actual del que se pronostica:** Elaboration iteración 1 — 96 735 222 tokens y 2:23:15 de trabajo de agente, con 12:06:51 de cola del stakeholder, reportados aparte y nunca sumados

## Iteration Objectives
**Iteración que este plan gobierna: Elaboration, iteración 2 — la última que la fase tiene planificada.** En Elaboration el incremento verificable es **la arquitectura ejecutándose contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos y con la prueba ejecutada en la CI**. Elaboration It-1 especificó los diez casos de uso y no ejecutó ninguno: la fase cerró esa iteración con la prueba bloqueada y el veredicto «LCA: se requiere iteración». **Esta iteración existe para producir ese incremento, no para ampliarlo.**

Los objetivos, en el orden en que se persiguen:

| # | Objetivo | Por qué en esta iteración y no después |
|---|---|---|
| O1 | Cerrar el ledger entero de Elaboration It-1 — nueve Major y diez Minor — con el dictamen de arquitectura primero | El stakeholder ordenó corregir todo antes de volver a pedir el paso a otra fase. No es una preferencia de orden: mientras el nivel de permiso se resuelva desde una cabecera que escribe el cliente, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada |
| O2 | Poner en pie el arnés —proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos— **en paralelo con la corrección de código y no detrás de su puerta de revisión** | Es la corrección de fondo del fracaso de It-1. El arnés colgaba del gate de código, y una revisión con cambios solicitados lo dejó sin levantar. Es R009 y se evita aquí o no se evita en la fase |
| O3 | Que la arquitectura **se ejecute** contra los sustitutos y sostenga UC-001, UC-003 y UC-009, con la prueba corriendo en la CI del proyecto | Es el criterio que define la fase y el único que convierte una arquitectura candidata en una arquitectura probada. Sigue siendo la diferencia que It-1 no cruzó |
| O4 | Ejercer los cuatro riesgos Significant contra un escenario, sin confundir «ejercido» con «retirado» | Los cuatro se quedaron en previsión porque ningún escenario corrió. Ejercer no retira: la causa de R003, R004 y R005 la fija una restricción declarada que el equipo no cambia |
| O5 | Establecer la línea base de arquitectura como primera etiqueta del proyecto | Depende de la integración y por eso no se escribió en It-1. Una fase que produce arquitectura ejecutable y no la etiqueta deja a Construction sin punto de partida reproducible |
| O6 | Someter la sanción de LCA una sola vez, con el ledger entero dentro de la pregunta | Es el criterio LCA-6 y la transición que cierra la fase. Pedirla con Major abiertos es lo que ya ocurrió dos veces en Inception y una en esta fase |

**Lo que esta iteración NO hace, y por qué.** No implementa ningún caso de uso de Construction: UC-010 se adelantó en It-1 y está registrado como `Implementation Model#F9`; adelantar más sería repetir el defecto. No mide NFR-001 contra sus umbrales —eso es criterio de salida de IOC—. No verifica AC-002 ni AC-004 con un empleado real. No añade alcance ni fija un presupuesto de tokens (CON-009 lo prohíbe al equipo). Y no abre superficie nueva: **la iteración cierra lo abierto y no produce documento nuevo salvo el que la corrección exige**, porque el coste de este sistema escala con la superficie viva que cada rol relee.

**El ledger que esta iteración cierra, con su dueño y su ítem.** Diecinueve claves y cinco Change Request. Las tres claves del Project Manager ya están corregidas en el turno en que se emitieron; las demás entran como trabajo de esta iteración, Major y Minor por igual, porque el stakeholder ordenó las dos severidades.

| Clave | Sev. | Dueño | Qué la cierra | Ítem |
|---|---|---|---|---|
| `Implementation Model#F3` · CR #4 | Major | Software Architect · Implementer | El dictamen de identidad y, tras él, el nivel de permiso resuelto desde el token validado | 1 · 3 |
| `Use-Case Model#F2` | Major | System Analyst | Las nueve aristas `Realizes` de COMP-005 y COMP-006 contrastadas contra el contrato vigente | 7 |
| `Design Model#F1` | Major | Designer | `CON-006` y `CON-012` registrados hacia `INT-011` | 8 |
| `Implementation Model#F1` (técnica) | Major | Integrator | El incremento integrado y la rama de integración con ejecución de CI | 5 · 6 |
| `Implementation Model#F1`, `#F2`, `#F4` (código) | Major | Implementer | Grafo de módulos, capa visual de CON-019 y configuración validada al arrancar | 3 |
| `Implementation Model#F5` · CR #5 | Major | Implementer | La cola de reintento como unidad con enviador inyectable y sus tres situaciones | 4 |
| `Risk List#F1`, `#F3` · `Iteration Plan#F3`, `#F4` | Minor | Project Manager | **Corregidas en el turno de su dueño, al cerrar It-1** | — |
| `Software Architecture Document#F6` | Minor | Software Architect | Las dos tablas de riesgo enumeran R009 y R010 | — |
| `Test Evaluation Summary#F2` | Minor | Test Manager | La frase que relata la corrección anterior del propio documento, retirada | 10 |
| `Test Case#F1` | Minor | Test Designer | La arista `Tests` de AC-001 registrada | — |
| `Implementation Model#F6` a `#F9` | Minor | Implementer | Reloj inyectable, conversión fuera de la vista, almacén sin singleton, UC-010 sin adelantar más | 3 |

**Una sola cosa se retira en esta fase, y ya está retirada.** R006 y R007 salieron de la exposición en It-1, y su retiro cita la sección del Software Architecture Document y las clases del Design Model que eliminaron su causa. Esta iteración no retira ningún otro riesgo: los cuatro Significant tienen la causa fijada por una restricción declarada, y R009 y R010 se evitan con el trabajo de los ítems 2 y 3.

**Lo que esta iteración no recorta, porque el stakeholder lo ordenó.** Los diez Minor se corrigen aquí y no se difieren. La condición de la concesión de riesgos de STK-001 —el tratamiento nunca recorta ni aplaza alcance declarado— se cumple sin excepción: ninguna de las diecinueve claves ni de las cinco CR toca una línea de alcance.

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

### Gasto y relojes — de qué actual se pronostica y qué no se suma

Se mantienen **dos monedas, siempre en paralelo y nunca sumadas**: el trabajo de agente en tokens y en tiempo medido, y la cola humana en días de espera.

| Moneda | Qué es | De dónde sale el número |
|---|---|---|
| **Trabajo de agente — tokens** | el gasto de un tramo de agente | El único actual de fase cerrada es el registro de **Inception** de **13 728 122 tokens** y **26 min** de trabajo de agente. Es el registro de la fase cerrada que se toma como ancla |
| **Trabajo de agente — tiempo medido** | el reloj del sistema trabajando, con la espera descontada | El mismo registro: **26 min**. El sistema mide la duración de la iteración que ocurra; no se extrapola a una duración esperada |
| **Cola humana** | espera de una persona, en días de cola | No se pronostica. El único gate acotado es la validación de CON-015 en R003, con techo de **14 días** de cola, sin estimación y sin fecha proyectada. Su valor real se mide y se reporta aparte, y **excluye el gate de aprobación de fin de iteración, que no está medido** |

**Los dos registros de Inception no se suman.** El marco de medición entrega **un registro por fase cerrada**, no por iteración, y los dos registros de Inception que constan —19 141 612 y 13 728 122 tokens— son **dos tomas de la misma fase**: sumarlos cuenta Inception dos veces y produce una cifra de 32 869 734 que ninguna fase gastó. El ancla es el registro de **13 728 122 tokens y 26 min**, y el pronóstico de esta iteración se apoya en él. El otro registro se lee como lo que es —una toma anterior de la misma fase— y no entra en ninguna aritmética.

**El actual de Elaboration It-1 no es un registro de fase, y por eso no es ancla.** La iteración consumió **96 735 222 tokens** y **2:23:15** de trabajo de agente, con **12:06:51** de cola del stakeholder. Es la cifra de una iteración de una fase que no ha cerrado, así que se registra como lo que la iteración ocurrió y **no sustituye al ancla**: la sustituirá el registro de Elaboration cuando la fase cierre. Su lectura sí gobierna el plan, y está escrita en §«Los seis criterios de salida de LCA» como LCA-6: el pronóstico de It-2 se corrige al alza sobre el hecho, y ninguna corrección autoriza recortar ni aplazar alcance declarado.

**Por qué el pronóstico de It-2 se parece a It-1 y no al ancla de Inception.** It-1 gastó 2,9 veces su pronóstico y 7,0 veces el ancla, y la causa está localizada: la superficie de artefacto viva pasó de 455 723 a 1 016 729 caracteres en una iteración, y cada hallazgo obliga a su dueño a releer un artefacto entero. It-2 corrige defectos sobre esa misma superficie, de modo que su coste se parece al de It-1 y no al de una fase que producía documentos nuevos sobre un baseline pequeño. Un pronóstico apoyado en el ancla de Inception sería una estimación que el hecho ya desmintió.

**Lo que este plan no hace con ninguna de las dos cifras.** No fija un tope —CON-009 prohíbe al equipo fijar uno, y ninguna de estas cifras es un límite—, no recorta ni aplaza alcance para caber en ellas, no las presenta como fecha proyectada y no las convierte en velocidad por iteración. Si el stakeholder considera el gasto inaceptable, la decisión es suya y la vía es una petición de cambio; el remedio del equipo ante un retraso sigue siendo otra iteración.

## Resources
**Perfil de roles de agente por fase.** El perfil no adelanta trabajo de otra fase y no incluye a ningún rol cuya disciplina el Development Case declare inactiva. Business Modeling no aparece: `business-process-led = false`. Tampoco el Capsule Designer: `real-time-system = false`. La puerta humana de CON-015 no es un recurso del equipo.

| Fase | Roles de agente que trabajan | Iteraciones |
|---|---|---|
| Inception | Process Engineer · System Analyst · Project Manager · Software Architect · Integrator · Test Manager · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 4 |
| Elaboration | System Analyst · Requirements Specifier · User Interface Designer · Software Architect · Designer · Database Designer · Process Engineer · Project Manager · Implementer · Code Reviewer · Integrator · Test Manager · Test Designer · Tester · Test Analyst · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Construction | Process Engineer · System Analyst · Requirements Specifier · Designer · Database Designer · User Interface Designer · Software Architect · Implementer · Code Reviewer · Integrator · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Technical Writer · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Transition | Process Engineer · Deployment Manager · Technical Writer · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Implementer · Code Reviewer · Integrator · System Analyst · Designer · Database Designer · Software Architect · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 1 |

**Dos roles con trabajo y sin artefacto propio, y no son una omisión.** El **Database Designer** trabaja y su salida es la sección de persistencia del Design Model: el disparador de Data Model no se cumple —cinco clases de entidad persistidas, por debajo de diez— y su propiedad del CORE no se reasigna. El **User Interface Designer** aparece dos veces en Elaboration porque ejecuta dos etapas distintas —el storyboard y las boundary classes— y ninguna de las dos produce un artefacto propio: la primera toca el Use-Case Model y la segunda el Design Model.

**Roles de esta iteración.** El reparto del trabajo concreto está en la tabla del plan fino y las dependencias son las de su diagrama. **Esta iteración trabaja sobre el ledger y no abre etapas nuevas**: los roles que aparecen son los dueños de las diecinueve claves y de las cinco CR.

| Tramo | Disciplina (intensidad) | Rol | Ítems que ejecuta |
|---|---|---|---|
| 1 | Analysis & Design (Critical) | Software Architect | 1 — el dictamen de identidad, que desbloquea CR #4 |
| 2 | Analysis & Design (Critical) · Implementation (Medium) | Integrator · Implementer | 2 · 3 · 4 — el arnés en paralelo con la corrección de código |
| 3 | Implementation (Medium) · Code Review | Integrator · Code Reviewer | 5 · 6 |
| 4 | Analysis & Design (Critical) · Test (Medium) | System Analyst · Designer · Tester · Test Manager | 7 · 8 · 9 · 10 |
| 5 | Configuration & Change Management (Medium) · puerta | Configuration Manager · Management Reviewer · Reviewer · Business Reviewer · ReviewCoordinator | 11 · 12 · 13 |

Un rol que figura en el perfil de la fase y no en esta tabla no trabaja en esta iteración: Requirements, Environment y Deployment no producen nada aquí porque el baseline de requisitos y el Development Case se sostienen sin cambio y la topología ya está en el Software Architecture Document. **Eso no es un recorte de alcance**: es que su trabajo de la fase está hecho y ninguno de los diecinueve hallazgos los alcanza.

**Paralelismo, y el que esta iteración corrige.** Los ítems 2 y 3 corren en paralelo con el ítem 1 ya resuelto: el arnés y la corrección de código son dos trabajos con dueños distintos y ninguno lee el del otro. **El ítem 2 no depende del ítem 6**, y ésa es la corrección de fondo del fracaso de It-1: el arnés colgaba de la puerta de revisión de código, así que una revisión con cambios solicitados dejaba el arnés sin levantar y la prueba sin nada que ejecutar. El arnés es condición de la prueba y no consecuencia del código aprobado.

**No se añade ningún rol a la iteración para acortarla.** El gasto de It-1 fue 96 735 222 tokens con 30 invocaciones de agente, y la superficie de artefacto viva —1 016 729 caracteres— es el coste dominante porque cada rol la relee. Añadir agentes multiplicaría el gasto y no acortaría la espera, que está en la puerta humana de CON-015 y en la revisión. Lo que acorta esta iteración es llegar a la puerta con el ledger cerrado, y eso se consigue con menos superficie abierta, no con más agentes.

**Reparto del pronóstico por tramo.** Sobre el actual de It-1, y marcado `[ASSUMPTION — requires validation]` porque Elaboration no ha cerrado: Tramo 1, 6 M tokens; Tramo 2, 34 M —es donde vive el trabajo pesado, con el arnés y nueve de los hallazgos de código—; Tramo 3, 12 M; Tramo 4, 24 M —la traza, la prueba y su informe—; Tramo 5, 9 M. El reparto sigue la superficie viva que cada tramo relee y no un reparto por número de roles.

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

