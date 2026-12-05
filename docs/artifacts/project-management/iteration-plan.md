## Document Control
- **Phase:** Elaboración
- **Status:** Plan vigente — un único roadmap de nueve iteraciones con la fase de Construction baselined, un único plan fino (Elaboration iteración 2, **quince ítems**) y una única numeración compartida por el diagrama y la tabla; **una sola lista de seis criterios de salida de LCA** con dueño, ítem del plan y evidencia, que es la única del proyecto; el gasto se pronostica desde el actual medido de Elaboration It-1
- **Milestone Target:** LCA — no alcanzado; el veredicto es del ReviewCoordinator y este plan no lo declara
- **Actual del que se pronostica:** Elaboration iteración 1 — 96 735 222 tokens y 2:23:15 de trabajo de agente, con 12:06:51 de cola del stakeholder, reportados aparte y nunca sumados

## Iteration Objectives
**Iteración que este plan gobierna: Elaboration, iteración 2 — la última que la fase tiene planificada.** En Elaboration el incremento verificable es **la arquitectura ejecutándose contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos y con la prueba ejecutada en la CI**. Elaboration It-1 especificó los diez casos de uso y no ejecutó ninguno: la fase cerró esa iteración con la prueba bloqueada y el veredicto «LCA: se requiere iteración». **Esta iteración existe para producir ese incremento, no para ampliarlo.**

Los objetivos, en el orden en que se persiguen:

| # | Objetivo | Por qué en esta iteración y no después |
|---|---|---|
| O1 | Cerrar el ledger entero de Elaboration It-1 —nueve Major y diez Minor— con el dictamen de arquitectura primero | El stakeholder ordenó corregir todo antes de volver a pedir el paso a otra fase. No es una preferencia de orden: mientras el nivel de permiso se resuelva desde una cabecera que escribe el cliente, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada |
| O2 | Poner en pie el arnés —proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos— **en paralelo con la corrección de código y no detrás de su puerta de revisión** | Es la corrección de fondo del fracaso de It-1. El arnés colgaba del gate de código, y una revisión con cambios solicitados lo dejó sin levantar. Es R009 y se evita aquí o no se evita en la fase |
| O3 | Que la arquitectura **se ejecute** contra los sustitutos y sostenga UC-001, UC-003 y UC-009, con la prueba corriendo en la CI del proyecto | Es el criterio que define la fase y el único que convierte una arquitectura candidata en una arquitectura probada. Sigue siendo la diferencia que It-1 no cruzó |
| O4 | Ejercer los cuatro riesgos Significant aceptados contra un escenario, sin confundir «ejercido» con «retirado» | Los cuatro se quedaron en previsión porque ningún escenario corrió. Ejercer no retira: la causa de R003, R004 y R005 la fija una restricción declarada que el equipo no cambia |
| O5 | Establecer la línea base de arquitectura como primera etiqueta del proyecto | Depende de la integración y por eso no se escribió en It-1. Una fase que produce arquitectura ejecutable y no la etiqueta deja a Construction sin punto de partida reproducible |
| O6 | Someter la sanción de LCA una sola vez, con el ledger entero dentro de la pregunta | Es el criterio de cierre de la fase. Pedirla con Major abiertos es lo que ya ocurrió dos veces en Inception y una en esta fase |

**Lo que esta iteración NO hace, y por qué.** No implementa ningún caso de uso de Construction: UC-010 se adelantó en It-1 y está registrado como `Implementation Model#F9`; adelantar más sería repetir el defecto. No mide NFR-001 contra sus umbrales —eso es criterio de salida de IOC—. No verifica AC-002 ni AC-004 con un empleado real. No añade alcance ni fija un presupuesto de tokens (CON-009 lo prohíbe al equipo). Y no abre superficie nueva: **la iteración cierra lo abierto y no produce documento nuevo salvo el que la corrección exige**, porque el coste de este sistema escala con la superficie viva que cada rol relee.

**El ledger que esta iteración cierra, con su dueño y su ítem.** Diecinueve claves y cinco Change Request, y **cada una de las diecinueve aparece en la columna «Atiende» de una fila del plan fino**: ninguna queda sin ítem, porque una clave sin ítem es una clave que no se cierra y el criterio E1 afirma el cierre del ledger entero. Major y Minor entran por igual, porque el stakeholder ordenó las dos severidades.

| Clave | Sev. | Dueño | Qué la cierra | Ítem |
|---|---|---|---|---|
| `Implementation Model#F3` · CR #4 | Major | Software Architect · Implementer | El dictamen de identidad y, tras él, el nivel de permiso resuelto desde el token validado | 1 · 3 |
| `Use-Case Model#F2` | Major | System Analyst | Las nueve aristas `Realizes` de COMP-005 y COMP-006 contrastadas contra el contrato vigente, verificadas por consulta al grafo | 7 |
| `Design Model#F1` | Major | Designer | `CON-006` y `CON-012` registrados hacia `INT-011`, verificados por consulta al grafo | 8 |
| `Implementation Model#F1` (lente técnica) | Major | Integrator | El incremento integrado y la rama de integración con ejecución de CI | 5 · 6 |
| `Implementation Model#F1`, `#F2`, `#F4` (lente de código) | Major | Implementer | Grafo de módulos conforme al SAD, capa visual de CON-019 y configuración validada al arrancar | 3 |
| `Implementation Model#F5` · CR #5 | Major | Implementer | La cola de reintento como unidad con enviador inyectable y sus tres situaciones | 4 |
| `Software Architecture Document#F6` | Minor | Software Architect | Las dos tablas de riesgo enumeran R009 a R012 y no ocho riesgos | **14** |
| `Test Case#F1` | Minor | Test Designer | La arista `Tests` de AC-001 registrada, con la justificación de su destino | **15** |
| `Test Evaluation Summary#F2` | Minor | Test Manager | La sección que enuncia la propiedad de las filas, en presente y sin comparación con una versión anterior | 10 |
| `Implementation Model#F6` a `#F9` | Minor | Implementer | Reloj inyectable, conversión fuera de la vista, almacén sin singleton, UC-010 sin adelantar más | 3 |
| `Risk List#F1`, `#F3` · `Iteration Plan#F3`, `#F4` | Minor y Major | Project Manager | Recuento por banda contra la escala, R009 sobre el disparo observado, una sola lista de seis criterios de LCA con dueño e ítem, y un ancla de gasto que es un registro de fase y no la suma de dos — **cerradas en el Risk List y en este plan** | — |

**Una sola cosa se retira en esta fase, y ya está retirada.** R006 y R007 salieron de la exposición en It-1, y su retiro cita la sección del Software Architecture Document y las clases del Design Model que eliminaron su causa. Esta iteración no retira ningún otro riesgo: los cuatro Significant aceptados tienen la causa fijada por una restricción declarada, y R009 y R011 se evitan con el trabajo de los ítems 2, 14 y 15.

**Lo que esta iteración no recorta, porque el stakeholder lo ordenó.** Los diez Minor se corrigen aquí y no se difieren. La condición de la concesión de riesgos de STK-001 —el tratamiento nunca recorta ni aplaza alcance declarado— se cumple sin excepción: ninguna de las diecinueve claves ni de las cinco CR toca una línea de alcance.

## Plan and Milestones
### Roadmap grueso — nueve iteraciones hasta el Product Release

Es el único roadmap del documento, y la fase de Construction queda **baselined** en él: sus dos iteraciones, con el alcance de cada una y su criterio de cierre, no se reabren salvo por una petición de cambio aprobada. El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y el pronóstico se ancla en un actual medido, no en una duración. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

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
| Elaboration | 2 | En curso — **It-1 cerrada sin sanción; It-2 es esta iteración y es la última que la fase tiene planificada** | Al alza. Aquí está todo el riesgo real: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente y auditoría de dos juegos de campos— más la proyección de AD sin copia. Además el gate humano de CON-015 llega antes del cierre de la fase, y su cola se absorbe con otra iteración, no recortando alcance |
| Construction | 2 | **Baselined en este plan** | A la baja. Diez casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se confronta en Elaboration |
| Transition | 1 | En el roadmap | Al alza. El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **9** | | En el límite alto de 6 ± 3. Se alcanza por corrección de documentos en Inception y no por alcance: una décima iteración sería sobrecarga de proceso, y el remedio pasaría a ser el examen de por qué el baseline no converge, no otra iteración |

**Si Elaboration It-2 no cierra la fase, la décima iteración obliga a examinar la convergencia y no sólo a añadir una ronda.** La fase ha consumido dos iteraciones y su incremento —la arquitectura ejecutándose— todavía no existe; el patrón de Inception, donde cada ronda de corrección produjo defectos vecinos, es el riesgo real de esta fase y no el alcance. El ajuste que gobierna It-2 —cerrar lo abierto antes de abrir superficie nueva— es la respuesta a ese patrón, y si tampoco basta, la pregunta pasa a ser por qué el baseline no converge.

Ninguna de las iteraciones añadidas compra alcance ni adelanta trabajo de otra fase. Si una solicitud de sanción no se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado ni un tope de gasto.

### Hitos y criterios de salida

| Hito | Cierra con | Estado |
|---|---|---|
| **LCO** — Inception It-4 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | **Concedido** — veredicto del ReviewCoordinator registrado en la Iteration Assessment de Inception |
| **LCA** — Elaboration It-2 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | No iniciado — Elaboration It-1 produce parte de su evidencia, no el hito |
| **IOC** — Construction It-2 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | No iniciado |
| **PR** — Transition It-1 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | No iniciado |

Las cuatro revisiones de hito las convoca el ReviewCoordinator y en ellas el Management Reviewer pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Ningún hito se declara cerrado en este documento.

#### Los seis criterios de salida de LCA — la única lista, con dueño, ítem y evidencia

Es la lista de criterios que la puerta de LCA evalúa, y **la única del proyecto**: el Software Architecture Document verifica contra esta tabla y no declara criterios propios. Cada criterio lleva **dueño, ítem del plan fino que lo produce y evidencia que lo cierra**, de modo que ninguno queda sin artefacto que lo evalúe ni sin trabajo que lo mueva. Los dos criterios que el Software Architecture Document nombraba sin que ningún artefacto los recogiera —la credibilidad del plan de Construction y el gasto real frente al planificado— están aquí con las tres columnas pobladas, que es lo que los hacía inverificables.

| # | Criterio de salida de LCA | Dueño | Ítem del plan | Evidencia que lo cierra | Estado al abrir It-2 |
|---|---|---|---|---|---|
| LCA-1 | La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009 | Integrator · Tester | 5 · 6 · 9 | Test Case ejecutado; Test Evaluation Summary con la ejecución y sus defectos | **No cumplido** — el incremento no está integrado y la prueba se ha declarado bloqueada |
| LCA-2 | R001, R004 y R005 tienen su tratamiento ejercido contra un escenario, con la causa de R004 y R005 aceptada y no retirada; R003 acotado en el Risk List sin mitigación del lado del equipo | Tester · Project Manager | 9 · 10 | Risk List; Test Evaluation Summary | **No cumplido** — ninguno de los cuatro Significant aceptados se ha ejercido; R009 y R011 tienen disparo observado |
| LCA-3 | El resultado de la validación humana de CON-015 está incorporado como entrada | Project Manager · Software Architect | — (no es trabajo del equipo; entra por el ítem 12 y, si obliga a cambiar algo, por una CR) | Risk List (R003) con el valor real medido y reportado aparte; Change Request con lo que la validación obligue a cambiar | **Pendiente de la cola humana** — la validación la hacen Infraestructura con RRHH y no se planifica como trabajo. Techo de 14 días en R003, sin estimación |
| LCA-4 | Los diez casos de uso están especificados y el Design Model fija las dos formas de auditoría y la representación del instante | System Analyst · Designer | 7 · 8 | Use-Case Model; Design Model | **Cumplido en sustancia** — diez casos especificados y las dos formas fijadas; quedan `Use-Case Model#F2` y `Design Model#F1`, los dos con ítem que los cierra |
| LCA-5 | **El plan de Construction es creíble** | Project Manager | 12 | La tabla §«Construction baselined» —dos iteraciones con nombre, casos de uso asignados y criterio de cierre, sin que ninguna dependa de trabajo de otra fase— puesta delante del stakeholder dentro de la pregunta del ítem 12, que es donde su credibilidad se contrasta | **Cumplido** para el plan; su credibilidad se confirma al cerrar It-2, cuando se sepa si la arquitectura ejecutada sostiene el reparto |
| LCA-6 | **El gasto real frente al planificado es aceptable** | Project Manager | 11 · 12 | La subsección §«Gasto y relojes» —gasto medido de la iteración, ancla de la que se pronosticó y pronóstico de la siguiente, en tokens y en tiempo de agente, con la cola humana aparte— y el desvío declarado con su causa, puestos en la pregunta del ítem 12 | **Registrado y no aceptable sin explicación** — It-1 consumió 96 735 222 tokens frente a los 33 M que su plan pronosticó. La cifra se registra, su causa se declara, y aceptar o no el desvío es del stakeholder: CON-009 prohíbe al equipo fijar un tope |

**Por qué LCA-5 y LCA-6 llevan ítem y no sólo artefacto.** Un criterio que se evalúa leyendo un documento que su propio autor escribe no se verifica: se afirma. Los dos tienen dueño —este rol—, un ítem que los somete a la puerta y evidencia nombrada, y por eso son verificables. **LCA-5 se cierra con el ítem 12 porque es ahí donde el plan de Construction se pone delante de quien tiene que creerlo**, y LCA-6 porque es ahí donde el desvío de gasto se somete a quien decide si el remedio de otra iteración es sostenible.

**El desvío de gasto de It-1, y lo que este plan hace con él.** El plan de It-1 pronosticó 33 M tokens y la iteración consumió **96 735 222**: 2,9 veces su propio pronóstico. La causa no es alcance —no se movió una línea— sino que el coste de este sistema escala con la superficie de artefacto viva por las veces que se relee, y esa superficie pasó de 455 723 a 1 016 729 caracteres en una iteración, con el Design Model en 206 726 y el Review Record en 184 523. Cada hallazgo obliga a su dueño a releer un artefacto entero.

**Una suma de dos registros de la misma fase no es un ancla, y este plan no la usa.** Los 33 M de aquel pronóstico salían de 19 141 612 + 13 728 122 = 32 869 734, y esa suma cuenta Inception dos veces: el marco de medición registra **una fila por fase cerrada**, y los dos registros de Inception son **dos tomas de la misma fase**, no dos iteraciones. La cifra de 32 869 734 no la gastó ninguna fase. Por eso el ancla de este plan es un único registro —**13 728 122 tokens y 26 min de trabajo de agente**, en §«Gasto y relojes»— y el pronóstico de It-2 se ancla en el actual medido de It-1, que es la única cifra que describe el trabajo sobre esta superficie. CON-009 prohíbe al equipo fijar un tope, así que ni el pronóstico ni el desvío autorizan recortar ni aplazar alcance declarado; si el stakeholder considera el gasto inaceptable, la decisión es suya y la vía es una petición de cambio.

### Criterios de aceptación declarados y su iteración

Ninguno de los cinco se verifica en Inception, y ninguno queda huérfano: cada uno tiene una iteración nombrada en la que se verifica y la evidencia que lo cierra. Las iteraciones se nombran sobre el roadmap de nueve de este plan.

| AC | Enunciado | Se verifica en | Evidencia que lo cierra |
|---|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo de desarrollo | Elaboration It-2 (primer recorrido contra sustitutos) y PR (con empleado real) | Prueba de UC-001 con un recorrido completo de entrada y salida sin intervención de nadie del proyecto; su arista `Tests` queda registrada por el ítem 15 |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica | Construction It-1 | Prueba de UC-005 ejecutada por el actor «RRHH», sin que ningún rol del proyecto toque la pantalla |
| AC-003 | Cualquier empleado encuentra el teléfono o el email de un compañero en menos de 10 segundos | Elaboration It-2 (contra el directorio sustituto) y PR (con empleado real) | Medición de la restricción de usabilidad del directorio: del acceso al directorio al dato encontrado, con UC-003 ejecutándose |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación previa | Construction It-2 y PR | Escenario de primer uso sin instrucción previa en la prueba de cada iteración, que es como se detecta R002 |
| AC-005 | Un fichaje hecho con la red caída hasta 5 minutos no se pierde, y al restablecerse queda registrado con la hora en que el empleado pulsó el botón, sin duplicarse | Elaboration It-2 y se repite en cada iteración | Escenario de corte de red provocado con marca de tiempo del cliente y envío repetido de la misma clave de idempotencia (CON-021, CON-022, FR-011) |

**AC-001 y AC-003 se verifican aquí contra sustitutos y se repiten en el PR con personas reales.** Verificar contra un sustituto no declara el criterio cumplido: prueba que el mecanismo funciona, no que funcione para un empleado. Inception no verificó ningún criterio de aceptación: su incremento fue el baseline sobre el que las iteraciones siguientes verifican.

### Construction baselined — qué construye cada iteración

La fase de Construction es la que este plan deja fijada. Cada una de sus dos iteraciones lleva nombre, alcance de casos de uso y criterio de cierre; el reparto no se reabre salvo por una petición de cambio aprobada, y el orden de sus casos de uso lo fija la significación arquitectónica que el Software Architecture Document declara, no la preferencia de ningún rol.

| Iteración | Casos de uso | Qué cierra | Depende de |
|---|---|---|---|
| Construction It-1 | UC-002, UC-004, UC-005, UC-006, UC-007, UC-010 | Las áreas de noticias y consulta, y la única escritura sobre una persona, con su rastro de una sola forma de auditoría | LCA concedido; la arquitectura ejecutándose de Elaboration It-2 |
| Construction It-2 | UC-008, UC-009 + integración de los diez | La exportación con el borde del mes y la corrección con la segunda forma de auditoría; NFR-001 medido contra sus umbrales | Construction It-1 |
| Transition It-1 | — | AC-001 a AC-005 verificados, documentación de usuario, notas de entrega, ledger de CR cerrado, entrega sancionada | IOC concedido |

**Por qué el reparto es ése y no dos bloques arbitrarios.** UC-008 exporta un informe de fichajes y UC-009 corrige o inserta una marca: los dos dependen de que las marcas existan y de que el rastro de corrección esté en pie, y los dos son los que hacen que el CSV signifique algo. Ponerlos en la primera iteración habría obligado a construir el informe antes de tener qué informar. UC-005 va antes que UC-006 y UC-007 porque la restricción de unicidad del destacado es de esquema, y editar o despublicar una noticia presupone que publicar existe y que el banner ya tiene una sola bandera que retirar. UC-004 va antes que UC-010 porque la categoría del trabajador se lee desde la pantalla del directorio.

**Ninguna de las dos iteraciones depende de trabajo de una fase posterior ni de un recurso humano del equipo.** Es lo que hace el plan creíble y lo que LCA-5 evalúa: diez casos de uso repartidos en dos iteraciones, con los dos únicos gates externos —la validación de CON-015 y la sanción de hito— situados fuera de la secuencia de trabajo y acotados en el Risk List, no en este plan.

### Iteración en curso — Elaboration iteración 2, plan fino

Es el único plan fino del documento. Los ítems son las etapas que el proceso ejecuta en Elaboración y el trabajo que el ledger abierto de Elaboration It-1 convierte en obligatorio, cada uno con el rol que lo posee; **la numeración es una sola y la comparten el diagrama y la tabla**. **Ningún ítem lleva tamaño** en horas, días, persona-semana ni puntos: la fase no ha cerrado y CON-009 prohíbe al equipo fijar un tope de gasto. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Elaboration iteracion 2 - plan fino: quince items en orden, con su propietario. El eje es un tramo ordinal, no una duracion medida
hide footbox

[01 Software Architect - dictamen de identidad CR 4] lasts 1 day
[02 Integrator - arnes sin depender de la puerta de codigo] lasts 1 day
[03 Implementer - grafo capa visual identidad configuracion] lasts 1 day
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
[14 Software Architect - las dos tablas de riesgo del SAD] lasts 1 day
[15 Test Designer - arista Tests de AC-001] lasts 1 day

[02 Integrator - arnes sin depender de la puerta de codigo] starts at [01 Software Architect - dictamen de identidad CR 4]'s end
[03 Implementer - grafo capa visual identidad configuracion] starts at [01 Software Architect - dictamen de identidad CR 4]'s end
[14 Software Architect - las dos tablas de riesgo del SAD] starts at [01 Software Architect - dictamen de identidad CR 4]'s end
[15 Test Designer - arista Tests de AC-001] starts at [01 Software Architect - dictamen de identidad CR 4]'s end
[04 Implementer - cola de reintento con enviador inyectable] starts at [03 Implementer - grafo capa visual identidad configuracion]'s end
[05 Integrator - integracion del incremento y CI en la rama] starts at [02 Integrator - arnes sin depender de la puerta de codigo]'s end
[05 Integrator - integracion del incremento y CI en la rama] starts at [04 Implementer - cola de reintento con enviador inyectable]'s end
[06 Code Reviewer - revision del PR de cierre] starts at [05 Integrator - integracion del incremento y CI en la rama]'s end
[07 System Analyst - confirmacion de las aristas Realizes] starts at [06 Code Reviewer - revision del PR de cierre]'s end
[08 Designer - traza de INT-011] starts at [07 System Analyst - confirmacion de las aristas Realizes]'s end
[09 Tester - ejecucion de la prueba de arquitectura] starts at [08 Designer - traza de INT-011]'s end
[10 Test Manager - Test Evaluation Summary] starts at [09 Tester - ejecucion de la prueba de arquitectura]'s end
[11 Configuration Manager - primera etiqueta del proyecto] starts at [10 Test Manager - Test Evaluation Summary]'s end
[12 Management Reviewer - solicitud de sancion LCA] starts at [11 Configuration Manager - primera etiqueta del proyecto]'s end
[12 Management Reviewer - solicitud de sancion LCA] starts at [14 Software Architect - las dos tablas de riesgo del SAD]'s end
[12 Management Reviewer - solicitud de sancion LCA] starts at [15 Test Designer - arista Tests de AC-001]'s end
[13 Revision de hito LCA] starts at [12 Management Reviewer - solicitud de sancion LCA]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Dictaminar dónde vive el sustituto de CON-014 respecto del mecanismo real y qué contrato de nivel de permiso sobrevive a un token sin claim | Software Architect | Software Architecture Document | `Implementation Model#F3` · CR #4 | — |
| 2 | Levantar las tres piezas del arnés **antes** de la puerta de código: proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos | Integrator | Implementation Model en el SCM | R009 · CR #3 | 1 |
| 3 | Grafo de módulos conforme a la vista de implementación del SAD, capa visual conforme a CON-019, nivel de permiso resuelto desde el token, configuración validada al arrancar, y los cuatro Minor de código | Implementer | Implementation Model en el SCM | `Implementation Model#F1`, `#F2`, `#F4`, `#F6` a `#F9` · CR #5, #6, #7 | 1 |
| 4 | Cola de reintento como unidad con enviador inyectable, y sus tres situaciones sin red real: red cortada, POST repetido con la misma clave y techo de cinco minutos agotado | Implementer | Implementation Model en el SCM | `Implementation Model#F5` · CR #5 | 3 |
| 5 | Integrar el incremento y hacer que la rama de integración registre ejecución de CI | Integrator | Implementation Model en el SCM | `Implementation Model#F1` (lente técnica) · CR #3 | 2, 4 |
| 6 | Revisión del PR de cierre | Code Reviewer | Review Record | — | 5 |
| 7 | Confirmar las nueve aristas `Realizes` de COMP-005 y COMP-006 contra el contrato vigente de cada componente, verificando por consulta al grafo | System Analyst | Use-Case Model | `Use-Case Model#F2` · R012 | 6 |
| 8 | Registrar `CON-006` y `CON-012` hacia `INT-011` en la tabla de traza, verificando por consulta al grafo | Designer | Design Model | `Design Model#F1` · R012 | 7 |
| 9 | Ejecución de la prueba de arquitectura contra los sustitutos: UC-001, UC-003 y UC-009 | Tester | Test Case | R001, R005, R009 · LCA-1, LCA-2 | 8 |
| 10 | Test Evaluation Summary con la ejecución, sus defectos y la propiedad que sus secciones enuncian | Test Manager | Test Evaluation Summary | `Test Evaluation Summary#F2` | 9 |
| 11 | Primera etiqueta del proyecto como línea base de arquitectura | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | LCA-6 | 10 |
| 12 | Solicitud de sanción de LCA con el ledger entero, el plan de Construction y el desvío de gasto dentro de la pregunta | Management Reviewer | veredicto de hito; hallazgos en el Review Record | LCA-5, LCA-6 | 11, 14, 15 |
| 13 | Revisión de hito LCA | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito | — | 12 |
| 14 | Recomponer las dos tablas de riesgo del Software Architecture Document contra el Risk List, de modo que enumeren R009 a R012 | Software Architect | Software Architecture Document | `Software Architecture Document#F6` · R011 | 1 |
| 15 | Registrar la arista `Tests` de AC-001 en el catálogo y justificar por qué traza a un caso de UC-001 y no a uno propio | Test Designer | Test Case | `Test Case#F1` · R011 | 1 |

**Los ítems 14 y 15 existen porque el plan anterior dejó dos claves del ledger sin ítem.** El plan de It-1 declaró trece ítems para diecinueve claves, y `Software Architecture Document#F6` y `Test Case#F1` quedaron sin fila que las ejecutara mientras el criterio E1 afirmaba el cierre del ledger entero: una clave sin ítem es una clave que no se cierra. Está registrado como R011, con su disparo observado al abrir esta iteración y su evitación aplicada aquí. Los dos corren en paralelo desde el ítem 1 y no retardan la secuencia, y el ítem 12 depende de ellos porque la sanción no se pide sobre un ledger incompleto.

**Los ítems 2 y 3 corren en paralelo con el ítem 1 ya resuelto, y el 2 no espera al 4.** Es la corrección de fondo del fracaso de It-1: el arnés colgaba de la puerta de código, así que una revisión con cambios solicitados dejaba al arnés sin levantar y la prueba sin nada que ejecutar. El arnés es condición de la prueba y no consecuencia del código aprobado, y por eso se levanta en paralelo con la corrección de los defectos de código y no después.

**El ítem 1 va primero porque desbloquea cuatro de los siete hallazgos de código.** `Implementation Model#F3` —el nivel de permiso resuelto desde una cabecera que escribe el cliente— es el primero del orden de rework por una razón verificable: mientras el nivel privilegiado se resuelva desde el cliente, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada. Es también la CR #4, `severity:blocker`, aparcada con `needs-architect-review` y sin `cr:approved`: el dictamen es previo a la aprobación, no parte de ella.

**La traza y la prueba van después de la integración, y ese orden no es negociable.** El System Analyst no puede confirmar una arista `Realizes` contra un componente cuya versión no está integrada, y el Tester no puede ejecutar contra un árbol que no compila. Poner la prueba antes sería pedirle a la disciplina de prueba que sustituya la ausencia de ejecución por una lectura del código, que es justo lo que el Test Evaluation Summary de It-1 se negó a hacer y lo que `SS-R-09` prohíbe.

**Cadena crítica de la iteración.** Los tramos son las etapas de agente que van en serie desde el inicio hasta la puerta, con su extrapolación de gasto. **La extrapolación es `[ASSUMPTION — requires validation]`:** Elaboration no ha cerrado, así que no existe registro de fase del que pronosticar, y lo único medido es la iteración It-1 —96 735 222 tokens y 2:23:15 de trabajo de agente—. De ese actual se extrapola, y el reparto sigue la superficie viva que cada tramo relee.

```plantuml
@startuml
title Elaboration iteracion 2 - cadena critica: el arnes deja de colgar de la puerta de codigo, con el gasto anclado en el actual medido de It-1
skinparam ActivityBackgroundColor #F5F5F5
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
  :Desbloquea CR 4, que es severity blocker y no esta aprobada;
}

partition "Tramo 2 - arnes en paralelo con la correccion, mas las dos claves sin item | extrapolacion 34 M" {
  fork
    :Integrator - proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos;
  fork again
    :Implementer - grafo de modulos conforme al SAD, capa visual conforme a CON-019, configuracion validada al arrancar, nivel de permiso desde el token;
  end fork
  :Implementer - cola de reintento con enviador inyectable y sus tres situaciones;
  :Software Architect - recomponer las dos tablas de riesgo del SAD contra el Risk List;
  :Test Designer - registrar la arista Tests de AC-001 en el catalogo;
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
| **Trabajo de agente — tokens** | el gasto de un tramo de agente | El registro de fase cerrada que se toma como ancla es el de **Inception**: **13 728 122 tokens**. Los dos registros de Inception que constan son dos tomas de la misma fase y se lee uno solo, porque sumarlos cuenta la fase dos veces |
| **Trabajo de agente — tiempo medido** | el reloj del sistema trabajando, con la espera descontada | El mismo registro: **26 min**. El sistema mide la duración de la iteración que ocurra; no se extrapola a una duración esperada |
| **Cola humana** | espera de una persona, en días de cola | No se pronostica. El único gate acotado es la validación de CON-015 en R003, con techo de **14 días** de cola, sin estimación y sin fecha proyectada. Su valor real se mide y se reporta aparte, y **excluye el gate de aprobación de fin de iteración, que no está medido** |

**Los dos registros de Inception no se suman.** El marco de medición entrega **un registro por fase cerrada**, no por iteración, y los dos registros de Inception que constan —19 141 612 y 13 728 122 tokens— son **dos tomas de la misma fase**: sumarlos cuenta Inception dos veces y produce una cifra de 32 869 734 que ninguna fase gastó. El ancla es el registro de **13 728 122 tokens y 26 min**, y el pronóstico de esta iteración se apoya en él. El otro registro se lee como lo que es —una toma anterior de la misma fase— y no entra en ninguna aritmética.

**El actual de Elaboration It-1 no es un registro de fase, y por eso no es ancla.** La iteración consumió **96 735 222 tokens** y **2:23:15** de trabajo de agente, con **12:06:51** de cola del stakeholder. Es la cifra de una iteración de una fase que no ha cerrado, así que se registra como lo que la iteración ocurrió y **no sustituye al ancla**: la sustituirá el registro de Elaboration cuando la fase cierre. Su lectura sí gobierna el plan, y está escrita en §«Los seis criterios de salida de LCA» como LCA-6: el pronóstico de It-2 se corrige al alza sobre el hecho, y ninguna corrección autoriza recortar ni aplazar alcance declarado.

**Por qué el pronóstico de It-2 se parece a It-1 y no al ancla de Inception.** It-1 gastó 2,9 veces su pronóstico y 7,0 veces el ancla, y la causa está localizada: la superficie de artefacto viva pasó de 455 723 a 1 016 729 caracteres en una iteración, y cada hallazgo obliga a su dueño a releer un artefacto entero. It-2 corrige defectos sobre esa misma superficie, de modo que su coste se parece al de It-1 y no al de una fase que producía documentos nuevos sobre un baseline pequeño. Un pronóstico apoyado sólo en el ancla de Inception sería una estimación que el hecho ya desmintió.

**Lo que este plan no hace con ninguna de las dos cifras.** No fija un tope —CON-009 prohíbe al equipo fijar uno, y ninguna de estas cifras es un límite—, no recorta ni aplaza alcance para caber en ellas, no las presenta como fecha proyectada y no las convierte en velocidad por iteración. Si el stakeholder considera el gasto inaceptable, la decisión es suya y la vía es una petición de cambio; el remedio del equipo ante un retraso sigue siendo otra iteración.

## Resources
**Perfil de roles de agente por fase.** El perfil no adelanta trabajo de otra fase y no incluye a ningún rol cuya disciplina el Development Case declare inactiva. Business Modeling no aparece: `business-process-led = false`. Tampoco el Capsule Designer: `real-time-system = false`. La puerta humana de CON-015 no es un recurso del equipo.

| Fase | Roles de agente que trabajan | Iteraciones |
|---|---|---|
| Inception | Process Engineer · System Analyst · Project Manager · Software Architect · Integrator · Test Manager · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 4 |
| Elaboration | System Analyst · Requirements Specifier · User Interface Designer · Software Architect · Designer · Database Designer · Process Engineer · Project Manager · Implementer · Code Reviewer · Integrator · Test Manager · Test Designer · Tester · Test Analyst · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Construction | Process Engineer · System Analyst · Requirements Specifier · Designer · Database Designer · User Interface Designer · Software Architect · Implementer · Code Reviewer · Integrator · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Technical Writer · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Transition | Process Engineer · Deployment Manager · Technical Writer · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Implementer · Code Reviewer · Integrator · System Analyst · Designer · Database Designer · Software Architect · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 1 |

**Dos roles con trabajo y sin artefacto propio, y no son una omisión.** El **Database Designer** trabaja y su salida es la sección de persistencia del Design Model: el disparador de Data Model no se cumple —cinco clases de entidad persistidas, por debajo de diez— y su propiedad del CORE no se reasigna. El **User Interface Designer** aparece dos veces en Elaboración porque ejecuta dos etapas distintas —el storyboard y las boundary classes— y ninguna de las dos produce un artefacto propio: la primera toca el Use-Case Model y la segunda el Design Model.

**Roles de esta iteración.** El reparto del trabajo concreto está en la tabla del plan fino y las dependencias son las de su diagrama. **Esta iteración trabaja sobre el ledger y no abre etapas nuevas**: los roles que aparecen son los dueños de las diecinueve claves y de las cinco CR.

| Tramo | Disciplina (intensidad) | Rol | Ítems que ejecuta |
|---|---|---|---|
| 1 | Analysis & Design (Critical) | Software Architect | 1 · 14 — el dictamen de identidad, que desbloquea CR #4, y las dos tablas de riesgo del SAD |
| 2 | Analysis & Design (Critical) · Implementation (Medium) · Test (Medium) | Integrator · Implementer · Test Designer | 2 · 3 · 4 · 15 — el arnés en paralelo con la corrección de código, y la arista `Tests` de AC-001 |
| 3 | Implementation (Medium) · Code Review | Integrator · Code Reviewer | 5 · 6 |
| 4 | Analysis & Design (Critical) · Test (Medium) | System Analyst · Designer · Tester · Test Manager | 7 · 8 · 9 · 10 |
| 5 | Configuration & Change Management (Medium) · puerta | Configuration Manager · Management Reviewer · Reviewer · Business Reviewer · ReviewCoordinator | 11 · 12 · 13 |

Un rol que figura en el perfil de la fase y no en esta tabla no trabaja en esta iteración: Requirements, Environment y Deployment no producen nada aquí porque el baseline de requisitos y el Development Case se sostienen sin cambio y la topología ya está en el Software Architecture Document. **Eso no es un recorte de alcance**: es que su trabajo de la fase está hecho y ninguno de los diecinueve hallazgos los alcanza.

**Paralelismo, y el que esta iteración corrige.** Los ítems 2, 3, 14 y 15 corren en paralelo con el ítem 1 ya resuelto: el arnés, la corrección de código, las dos tablas de riesgo del SAD y la arista de AC-001 son cuatro trabajos con dueños distintos y ninguno lee el del otro. **El ítem 2 no depende del ítem 6**, y ésa es la corrección de fondo del fracaso de It-1: el arnés colgaba de la puerta de revisión de código, así que una revisión con cambios solicitados dejaba el arnés sin levantar y la prueba sin nada que ejecutar. El arnés es condición de la prueba y no consecuencia del código aprobado.

**No se añade ningún rol a la iteración para acortarla.** El gasto de It-1 fue 96 735 222 tokens con 30 invocaciones de agente, y la superficie de artefacto viva —1 016 729 caracteres— es el coste dominante porque cada rol la relee. Añadir agentes multiplicaría el gasto y no acortaría la espera, que está en la puerta humana de CON-015 y en la revisión. Lo que acorta esta iteración es llegar a la puerta con el ledger cerrado, y eso se consigue con menos superficie abierta, no con más agentes.

**Reparto del pronóstico por tramo.** Sobre el actual de It-1, y marcado `[ASSUMPTION — requires validation]` porque Elaboración no ha cerrado: Tramo 1, 6 M tokens; Tramo 2, 34 M —es donde vive el trabajo pesado, con el arnés, nueve de los hallazgos de código y las dos claves que el plan anterior dejó sin ítem—; Tramo 3, 12 M; Tramo 4, 24 M —la traza, la prueba y su informe—; Tramo 5, 9 M. El reparto sigue la superficie viva que cada tramo relee y no un reparto por número de roles.

## Use Cases and Scenarios Addressed
**Esta iteración ejecuta tres casos de uso y no implementa ninguno.** Los tres son los arquitectónicamente significativos, y siguen siendo los mismos que It-1 especificó y no llegó a ejecutar: la selección es por significación arquitectónica y no por lo que quedó pendiente.

| Caso de uso | Origen | Estado al abrir la iteración | Qué hace esta iteración |
|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Especificado; no ejecutado | Ejecuta el recorrido de entrada y salida contra los sustitutos: la marca con la hora del clic, el corte de red con reintento hasta cinco minutos y el rechazo del duplicado por clave de idempotencia, con las cuatro propiedades de AC-005 probadas por separado |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Especificado; no ejecutado | Ejecuta la búsqueda por nombre, departamento y oficina contra el directorio de prueba con puesto y extensión vacíos, y el aviso de «sin conexión» distinto de «sin resultados» |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Especificado; no ejecutado | Ejecuta la corrección con autor, marca del acto, valor anterior y motivo, y el rechazo con motivo vacío; es el único escenario de fichaje que espera fila de rastro, y la escritura va en la misma transacción que la marca |

**Los otros siete casos de uso no se tocan, y por una razón que ya costó un hallazgo.** UC-002, UC-004, UC-005, UC-006, UC-007 y UC-010 son de Construction It-1; UC-008 es de Construction It-2. `Implementation Model#F9` registra que UC-010 se adelantó en It-1; esta iteración no repite el defecto. Lo que sí hace con UC-002, UC-005, UC-006, UC-007 y UC-010 es **confirmar sus aristas `Realizes`** contra el contrato vigente de su componente —ítem 7—, que es verificación de traza y no implementación.

**Un caso de uso está en la frontera y conviene decirlo.** UC-004 —Consultar Fichajes— es de Construction It-1 y su histórico del mes en curso es lo que RRHH tiene delante al corregir. Esta iteración no lo implementa: el escenario de UC-009 se ejecuta sobre las marcas que la prueba de UC-001 deja, que es suficiente para ejercer el rastro de la corrección. Construir UC-004 para probar UC-009 sería adelantar una fase para ahorrar un escenario.

**Los cinco criterios de aceptación siguen su curso y tres se verifican aquí contra sustitutos.** AC-001, AC-003 y AC-005 se verifican en esta iteración contra los sustitutos y se repiten en el PR con personas reales; AC-002 en Construction It-1; AC-004 en Construction It-2 y en el PR. **Verificar contra un sustituto no declara el criterio cumplido**: prueba que el mecanismo funciona, no que funcione para un empleado.

## Evaluation Criteria
**La iteración cierra cuando todos se cumplen.** Los evalúan los revisores de la iteración; el veredicto de hito lo emite el ReviewCoordinator y la sanción la concede el stakeholder. Ninguno se declara cumplido en este documento.

| # | Criterio de salida | Evidencia |
|---|---|---|
| E1 | El ledger de Elaboration It-1 está cerrado: **ninguna clave que el Review Record enumere como abierta y ninguna Change Request que la tabla «Decisions and Status» del Change Request enumere como abierta queda sin cerrar, y cada una tiene una fila del plan fino que la nombra en «Atiende»**, Major y Minor por igual | Review Record con la resolución de cada clave por su lente emisora; la tabla «Decisions and Status» del Change Request, recompuesta contra `scm_list_issues(open)` con el filtro `change-request`; la columna «Atiende» del plan fino. Se escribe como propiedad y no como recuento: una cifra dentro del criterio deja de coincidir con su registro el día en que se abre una CR, y ese día llegó —#10 y #11— sin que el criterio se diera por incumplido |
| E2 | El arnés está en pie y la CI del proyecto **ejecuta** la prueba: proyecto de prueba por subsistema, emisor OIDC de prueba y directorio de prueba con huecos, con las tres piezas producidas **antes** de la puerta de revisión de código | Implementation Model en el SCM; la ejecución de CI de la rama de integración; Test Evaluation Summary |
| E3 | La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009, con los tres recorriendo su camino completo | Test Case ejecutado; Test Evaluation Summary con la ejecución y sus defectos |
| E4 | Los cuatro riesgos Significant aceptados están ejercidos contra un escenario y ninguno se declara retirado: R001 con huecos de puesto y extensión, R004 con los valores de conexión en configuración, R005 con reloj de cliente desviado, y R003 acotado en el Risk List sin mitigación del lado del equipo | Risk List; Test Evaluation Summary |
| E5 | Las cuatro propiedades de AC-005 y las de AC-001 y AC-003 están verificadas contra los sustitutos, cada propiedad por separado | Test Case; Test Evaluation Summary |
| E6 | El nivel de permiso se resuelve desde un token validado y ninguna cabecera que escriba el cliente alcanza el nivel RRHH; el dictamen de arquitectura consta antes que su corrección | Software Architecture Document; Implementation Model; CR #4 cerrada contra el PR fusionado |
| E7 | El grafo de módulos implementa la vista de implementación del SAD y la capa visual implementa CON-019 con su documento, su hoja de estilo y los tokens del diseño | Implementation Model; Software Architecture Document |
| E8 | Existe la primera etiqueta del proyecto como línea base de arquitectura, y el ledger de Change Request está abierto | `docs/BRANCHING_STRATEGY.md`; Change Request; el repositorio |
| E9 | **Ninguna arista de traza lleva marca de sospecha al cierre, y ninguna fila de tabla de traza declara una arista que el grafo no devuelva**: la comprobación es la consulta al grafo sobre **cada elemento que declara aristas en la tabla de traza del Design Model** —hoy `COMP-004`, `COMP-005`, `COMP-006`, `INT-001` e `INT-002`— y no la relectura de la tabla; la arista `Tests` de AC-001 está registrada | `model_query_traces` sobre cada uno de esos cinco elementos; Test Case. El alcance de la consulta es la propiedad —toda arista que la tabla declare— y no una lista cerrada escrita aquí: una lista cerrada deja fuera precisamente la arista que aparece después, y en esta iteración aparecieron las de interfaz cuando `ADR-008` cambió lo que `INT-002` entrega |
| E10 | Todo defecto de prueba se ha observado ejecutando, y el Test Evaluation Summary informa de una tasa sólo si ha habido ejecuciones | Test Evaluation Summary |
| E11 | Los riesgos siguen clasificados con su banda derivada del producto, toda aceptación Significant consta con la concesión de STK-001 y su condición, y ningún riesgo se ha cerrado por decisión del equipo | Risk List |
| E12 | Ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide, y ningún pronóstico de gasto se presenta como tope ni como fecha proyectada | este Iteration Plan |
| E13 | Ninguna etapa ni criterio de salida adelanta trabajo de una fase posterior: no hay implementación de UC-002 a UC-008 ni de UC-010, ni medición de NFR-001 contra sus umbrales, ni verificación de AC-002 ni AC-004 con usuarios | Test Case; Test Evaluation Summary; este Iteration Plan |
| E14 | La sanción de LCA se solicita **una sola vez**, con el ledger entero, el plan de Construction y el desvío de gasto dentro de la pregunta, y el veredicto consta como del ReviewCoordinator | Review Record; el acta de la revisión de hito |
| E15 | Los seis criterios de LCA de §«Hitos y criterios de salida» están evaluados uno a uno, con su evidencia nombrada, y ninguno queda huérfano: LCA-5 y LCA-6 han pasado por la puerta del ítem 12 en vez de quedar afirmados en un documento que su autor escribe | el acta de la revisión de hito; Review Record; esta tabla |

**E1 nombra los dos registros y no un recuento, y ese cambio de forma es la corrección de un defecto real.** El plan contaba «cinco Change Request» y cerraba el universo sobre esa cifra mientras la tabla «Decisions and Status» devolvía siete abiertas y aprobadas con ejecutor nombrado. Las dos que faltaban —#10, «solo el claim del grupo exacto eleva el nivel», y #11, «corregir un fichaje resuelve al empleado contra el directorio antes de abrir la transacción»— son `priority:high`, y las dos quedaban sin fila en «Atiende». La consecuencia era verificable: la sanción podía pedirse con E1 cumplido y dos CR de prioridad alta sin corregir, sobre un escenario —UC-009— que recorre precisamente la comprobación de existencia del empleado que #11 corrige. Es la misma clase que R011 fijó sobre las claves del ledger, reaparecida sobre las CR, y por eso el criterio deja de contar: cuenta el registro que tiene dueño.

**E9 nombra el alcance real de la consulta, y su defecto era el mismo.** El criterio anterior mandaba consultar tres elementos —`COMP-005`, `COMP-006` e `INT-011`— y las aristas de `COMP-004` y de las dos interfaces no estaban en la lista. Un verificador que siguiera el criterio al pie de la letra los habría encontrado limpios y habría declarado E9 cumplido con aristas todavía en sospecha: un criterio que no alcanza a ver el defecto que existe es peor que un criterio ausente, porque afirma haberlo comprobado. Hoy el grafo devuelve aristas en sospecha sobre cinco elementos y tres familias, y las de `INT-001` e `INT-002` son de esta iteración: aparecieron cuando `ADR-008` cambió lo que `INT-002` entrega. La comprobación es la consulta sobre los cinco, y el ítem 7 del plan fino se ha ampliado a la misma propiedad.

**E2, E3, E4 y E5 son los criterios que esta iteración puede volver a fallar de forma honesta.** Si el arnés no está en pie, la prueba se declara **bloqueada** y se escala, y no se sustituye por una lectura del código —eso ya se hizo bien en It-1 y se vuelve a exigir aquí—. Si el ledger no se cierra, la solicitud de sanción no se presenta: presentarla con Major abiertos es lo que produjo el No-Go anterior.

**E9 y E15 están escritos como consulta y como evaluación, no como afirmación.** Las condiciones de cierre de las claves de traza y la evaluación de los seis criterios de LCA son operaciones que un rol ejecuta sobre el grafo y sobre la tabla, no frases que un documento declara. Está registrado como R012: una fila de tabla que declara una arista que el grafo no devuelve es el defecto, y la verificación es la consulta.

**E15 existe porque dos criterios de hito vivían sin artefacto que los evaluara.** La credibilidad del plan de Construction y el gasto real frente al planificado los nombraba el Software Architecture Document remitiéndolos a artefactos que no los recogían. Ahora son LCA-5 y LCA-6 con dueño e ítem, y E15 comprueba que la puerta los evaluó en vez de darlos por buenos.

**Ninguna Change Request se abre por estos criterios.** Todo lo que esta iteración hace es trabajo ya admitido en el ledger o corrección de contenido dentro del alcance declarado. Si la validación de CON-015 obligara a cambiar algo del baseline, entraría como Change Request con su alcance declarado y la decide el Change Control Manager.
