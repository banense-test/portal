## Document Control
- **Phase:** Elaboración
- **Status:** Plan vigente — un único roadmap de diez iteraciones con la fase de Construction baselined, un único plan fino (Elaboration iteración 3, **quince ítems**) y una única numeración compartida por el diagrama y la tabla; **una sola lista de seis criterios de salida de LCA** con dueño, ítem del plan y evidencia, que es la única del proyecto; el gasto se pronostica desde los actuales medidos de Elaboration It-1 e It-2
- **Milestone Target:** LCA — no alcanzado; el veredicto es del ReviewCoordinator y este plan no lo declara
- **Actuales de los que se pronostica:** Elaboration iteración 1 — 96 735 222 tokens y 2:23:15 de trabajo de agente, con 12:06:51 de cola del stakeholder; Elaboration iteración 2 — 100 234 443 tokens y 2:21:51 de trabajo de agente, con 19:52:54 de cola. Los dos relojes de cada iteración se reportan aparte y nunca se suman
## Iteration Objectives
**Iteración que este plan gobierna: Elaboration, iteración 3 — la tercera que la fase consume y no tenía planificada.** En Elaboration el incremento verificable es **la arquitectura ejecutándose contra los sustitutos, sosteniendo los tres casos de uso arquitectónicamente significativos y con la prueba ejecutada en la CI**. Elaboration It-1 especificó los diez casos de uso y no ejecutó ninguno; It-2 corrigió buena parte del ledger y tampoco ejecutó ninguno: las dos cerraron con la prueba bloqueada y el veredicto «LCA: iteration REQUIRED». **Esta iteración existe para recorrer la cadena corregir-integrar-probar-etiquetar, no para ampliarla.**

Los objetivos, en el orden en que se persiguen:

| # | Objetivo | Por qué en esta iteración y no después |
|---|---|---|
| O1 | Bajar al Design Model el contrato que `ADR-008` ya fijó en el SAD —`DiaPresentable` en `Portal.Contracts` y `ElementoAfectado` como `string`— y resolver la contradicción de la regla 1 | El contrato que se compila es el del Design Model, no el del diagrama del SAD. Ejecutar las CR contra la firma de hoy obliga a rehacer `Portal.Audit` y el page model, que es el coste ya pagado dos veces |
| O2 | Ejecutar las siete Change Request del ledger agrupadas por módulo, con la audiencia del token primero | Mientras el nivel privilegiado se resuelva con un token emitido para otro cliente del realm, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada. Es R011 sobre las CR: ninguna queda sin ítem |
| O3 | **Integrar el incremento** hasta que la rama de integración registre una ejecución de CI sobre un árbol que contenga el trabajo | Es el eslabón que se ha detenido dos iteraciones seguidas. It-2 diagnosticó el orden de las piezas del arnés y el problema era la existencia de la fusión: esta vez la fusión es condición de cierre y no etapa intermedia |
| O4 | **Ejecutar** la prueba de arquitectura con UC-001, UC-003 y UC-009 recorriendo su camino completo y las cuatro propiedades de AC-005 medidas por separado | Es el criterio que define la fase. Un resultado y no un bloqueo: `SS-R-09` prohíbe sustituirlo por lectura del código, y una tercera declaración de bloqueo no aporta evidencia |
| O5 | Ejercer R001, R004 y R005 con un escenario, sin confundir «ejercido» con «retirado» | Los cuatro Significant aceptados llevan dos iteraciones sin confrontarse. Ejercer no retira: la causa de R003, R004 y R005 la fija una restricción declarada que el equipo no cambia |
| O6 | Establecer la línea base de arquitectura como primera etiqueta del proyecto | Depende de la integración y por eso no se escribió en ninguna de las dos iteraciones anteriores |
| O7 | Someter la sanción de LCA una sola vez, con el ledger entero y el desvío de gasto dentro de la pregunta | Es el criterio de cierre de la fase. Pedirla con Major abiertos es lo que ha producido un No-Go en cada una de las dos iteraciones anteriores |

**Lo que esta iteración NO hace, y por qué.** No implementa ningún caso de uso de Construction: UC-010 se adelantó y está registrado como `Implementation Model#F10`; adelantar más sería repetir el defecto. No mide NFR-001 contra sus umbrales —eso es criterio de salida de IOC—. No verifica AC-002 ni AC-004 con un empleado real. No añade alcance ni fija un presupuesto de tokens (CON-009 lo prohíbe al equipo). **Y no abre superficie nueva**: la iteración cierra lo abierto y no produce documento nuevo salvo el que la corrección exige, porque el coste de este sistema escala con la superficie viva que cada rol relee.

**El ledger que esta iteración cierra, con su dueño y su ítem.** Dieciséis claves y siete Change Request, y **cada una aparece en la columna «Atiende» de una fila del plan fino**: ninguna queda sin ítem, porque una clave o una CR sin ítem es una que no se cierra y el criterio E1 nombra los dos registros. Major y Minor entran por igual, porque el stakeholder ordenó las dos severidades.

| Registro | Clave o CR | Sev. / prioridad | Dueño | Qué la cierra | Ítem |
|---|---|---|---|---|---|
| Design Model | `#F2` | Major | Designer | `DiaPresentable` en `Portal.Contracts`, sin tipo de dominio en ninguna firma | 1 |
| Design Model | `#F3` | Major | Designer | `ElementoAfectado : string` frente a `varchar(128)`, sin diferir la corrección | 2 |
| Use-Case Model | `#F3` | Major | System Analyst | Las doce aristas hoy en sospecha confirmadas contra el contrato de hoy, retirada del marcador en el grafo | 3 |
| Software Architecture Document · Implementation Model | `#F7` · `#F11` | Minor · Major | Software Architect | La regla 1 cumplible; el cuadro de riesgo duplicado retirado y el de R001 a R012 conservado | 4 |
| Use-Case Model | `#F1` | Minor | System Analyst | La razón de volatilidad de UC-002 y UC-005 sustituida por la que el soporte SS-F-09 sostiene | 3 |
| Implementation Model | `#F12` · CR #4 | Major · `priority:critical` | Implementer | Audiencia del token validada, con el caso negativo probado, bajo CR #4 | 5 |
| Change Request | CR #10 · CR #11 | `priority:high` | Implementer | Solo el grupo exacto eleva el nivel; la corrección resuelve al empleado antes de la transacción | 6 |
| Change Request · Implementation Model | CR #5 · CR #6 · CR #7 · `#F5` · `#F13` | `priority:high` · Major · Minor | Implementer | Reintento con enviador inyectable, acotación en el dominio, categoría con existencia comprobada, adaptador LDAP probado, mapa de siete atributos | 7 |
| Implementation Model | `#F10` | Major | Code Reviewer · Implementer | Un solo enunciado sobre si UC-010 existe en esta iteración | 8 |
| Implementation Model · Change Request | `#F1` · CR #3 | Major | Code Reviewer · Integrator | PR #1 a `APPROVED`, fusión con CI registrada en la rama, etiqueta de línea base | 8 · 9 · 13 |
| Test Evaluation Summary | `#F2` | Minor | Test Manager | La sección que enuncia la propiedad de sus filas en presente | 11 |
| Vision | `#F1` | Minor | System Analyst | `Document Control` en Elaboración iteración 2 | 12 |

**Siete Change Request, y las siete tienen fila.** #4 en el ítem 5; #10 y #11 en el ítem 6; #5, #6 y #7 en el ítem 7; #3 en el ítem 9. El plan anterior contaba cinco y dejaba #10 y #11 sin ítem mientras su criterio E1 afirmaba el cierre del ledger entero: es R011, cuyo disparo se ha cumplido dos veces, la segunda sobre las CR y no sobre las claves.

**Una sola cosa se retira en esta fase, y ya está retirada.** R006 y R007 salieron de la exposición en It-1, y su retiro cita la sección del SAD y las clases del Design Model que eliminaron su causa. Esta iteración no retira ningún otro riesgo: los cuatro Significant aceptados tienen la causa fijada por una restricción declarada, y R009, R010, R011 y R012 se evitan con el trabajo de los ítems 1, 3, 9 y 10.

**Los riesgos con el disparo observado se tratan sobre el hecho y no sobre la previsión.** R009 lo tiene cumplido dos veces —las tres piezas del arnés ausentes en It-1 y otra vez en It-2—, R010 en It-2 —`ADR-008` no bajó al Design Model, que es la causa de los ítems 1 y 2— y R011 dos veces. Ninguno cambia de banda: la exposición que describen es la de la iteración que corre. **Si la prueba vuelve a no ejecutarse, el remedio sigue siendo otra iteración y nunca un hito declarado con la prueba bloqueada.**

**Lo que esta iteración no recorta, porque el stakeholder lo ordenó.** Los siete Minor se corrigen aquí y no se difieren: su orden fue corregir todos los findings y cerrar las issues abiertas previamente solucionadas. La condición de la concesión de riesgos de STK-001 —el tratamiento nunca recorta ni aplaza alcance declarado— se cumple sin excepción: ninguna de las dieciséis claves ni de las siete CR toca una línea de alcance.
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
| Elaboration | 2 planificadas · **3 consumidas** | It-1 e It-2 cerradas sin sanción; **la fase requiere Elaboration It-3** | Al alza. Aquí está todo el riesgo real: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente y auditoría de dos juegos de campos— más la proyección de AD sin copia. Además el gate humano de CON-015 llega antes del cierre de la fase, y su cola se absorbe con otra iteración, no recortando alcance. **La tercera iteración se debe a que la cadena corregir-integrar-probar no se ha recorrido**: el incremento de la fase —la arquitectura ejecutándose— sigue sin existir, y el remedio es otra iteración, nunca alcance recortado ni un hito declarado con la prueba bloqueada |
| Construction | 2 | **Baselined en este plan** | A la baja. Diez casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se confronta en Elaboration |
| Transition | 1 | En el roadmap | Al alza. El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **10** | | En el límite alto de 6 ± 3. Se alcanza por corrección de documentos en Inception y por la cadena de integración y prueba que no se recorrió en Elaboration, no por alcance: **una undécima iteración no es sobrecarga de proceso, es la señal de que hay que examinar por qué el baseline no converge** |

**Elaboration It-3 es la iteración que la fase necesita, y su causa está en un solo sitio.** Las dos iteraciones planificadas ejecutaron veintiún ítems cada una y ninguna produjo el incremento: los eslabones que convierten arquitectura escrita en arquitectura probada —corregir, integrar, probar, etiquetar— se detuvieron siempre en el primero. La causa está localizada y no es de alcance: el arnés corría en paralelo a la puerta de código y no detrás de ella, de modo que una revisión con cambios solicitados dejaba el árbol sin integrar y la prueba sin nada que ejecutar. El ajuste que gobierna It-3 es el orden inverso al de It-2: **el contrato primero, después el código, y la prueba como criterio de cierre y no como etapa que puede declararse bloqueada por segunda vez.**

Ninguna de las iteraciones añadidas compra alcance ni adelanta trabajo de otra fase. Si una solicitud de sanción no se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado ni un tope de gasto.

### Hitos y criterios de salida

| Hito | Cierra con | Estado |
|---|---|---|
| **LCO** — Inception It-4 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | **Concedido** — veredicto del ReviewCoordinator registrado en la Iteration Assessment de Inception |
| **LCA** — Elaboration It-3 | Revisión de hito: Reviewer, Business Reviewer, Management Reviewer, ReviewCoordinator | No alcanzado — dos iteraciones produjeron evidencia y no el hito; la tercera lo produce o la pregunta pasa a ser por qué el baseline no converge |
| **IOC** — Construction It-2 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | No iniciado |
| **PR** — Transition It-1 | Revisión de hito: Reviewer, Management Reviewer, ReviewCoordinator | No iniciado |

Las cuatro revisiones de hito las convoca el ReviewCoordinator y en ellas el Management Reviewer pregunta al stakeholder si confirma lo revisado y si sanciona avanzar. Ningún hito se declara cerrado en este documento.

#### Los seis criterios de salida de LCA — la única lista, con dueño, ítem y evidencia

Es la lista de criterios que la puerta de LCA evalúa, y **la única del proyecto**: el Software Architecture Document verifica contra esta tabla y no declara criterios propios. Cada criterio lleva **dueño, ítem del plan fino que lo produce y evidencia que lo cierra**, de modo que ninguno queda sin artefacto que lo evalúe ni sin trabajo que lo mueva. Los dos criterios que el Software Architecture Document nombraba sin que ningún artefacto los recogiera —la credibilidad del plan de Construction y el gasto real frente al planificado— están aquí con las tres columnas pobladas, que es lo que los hacía inverificables.

| # | Criterio de salida de LCA | Dueño | Ítem del plan | Evidencia que lo cierra | Estado al cerrar Elaboration It-2 |
|---|---|---|---|---|---|
| LCA-1 | La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009 | Integrator · Tester | 9 · 10 | Test Case ejecutado; Test Evaluation Summary con la ejecución y sus defectos | **No cumplido** — cero escenarios de producto ejercidos; el incremento no está integrado y la prueba se declaró bloqueada |
| LCA-2 | R001, R004 y R005 tienen su tratamiento ejercido contra un escenario, con la causa de R004 y R005 aceptada y no retirada; R003 acotado en el Risk List sin mitigación del lado del equipo | Tester · Project Manager | 10 · 11 | Risk List; Test Evaluation Summary | **No cumplido** — ninguno de los cuatro Significant aceptados se ha ejercido; R009 y R011 llevan dos disparos observados y R010 el suyo |
| LCA-3 | El resultado de la validación humana de CON-015 está incorporado como entrada | Project Manager · Software Architect | — (no es trabajo del equipo; entra por el ítem 14 y, si obliga a cambiar algo, por una CR) | Risk List (R003) con el valor real medido y reportado aparte; Change Request con lo que la validación obligue a cambiar | **Pendiente de la cola humana** — la validación la hacen Infraestructura con RRHH y no se planifica como trabajo. Techo de 14 días en R003, sin estimación, no consumido |
| LCA-4 | Los diez casos de uso están especificados y el Design Model fija las dos formas de auditoría y la representación del instante | System Analyst · Designer | 1 · 2 · 3 | Use-Case Model; Design Model | **Sostenido en su contenido** — diez casos especificados sin una línea de alcance añadida y las dos formas de auditoría fijadas. Los dos Major del Design Model son del contrato hacia la capa visual y de una columna, no de estas dos decisiones: los ítems 1 y 2 los cierran |
| LCA-5 | **El plan de Construction es creíble** | Project Manager | 14 | La tabla §«Construction baselined» —dos iteraciones con nombre, casos de uso asignados y criterio de cierre, sin que ninguna dependa de trabajo de otra fase— puesta delante del stakeholder dentro de la pregunta del ítem 14, que es donde su credibilidad se contrasta | **Sostenido** — el reparto no depende de trabajo de fase posterior ni de recurso humano del equipo; su credibilidad se confirma cuando la arquitectura ejecutada lo sostenga |
| LCA-6 | **El gasto real frente al planificado es aceptable** | Project Manager | 12 · 14 | La subsección §«Gasto y relojes» —gasto medido de la iteración, ancla de la que se pronosticó y pronóstico de la siguiente, en tokens y en tiempo de agente, con la cola humana aparte— y el desvío declarado con su causa, puestos en la pregunta del ítem 14 | **Aceptado por el stakeholder** — juzgó aceptable el desvío de It-1 (96 735 222 tokens frente a 33 M) y el pronóstico anclado en el actual, con CON-009 vigente y sin declarar tope: el desvío no autoriza recortar ni aplazar alcance |

**Por qué LCA-5 y LCA-6 llevan ítem y no sólo artefacto.** Un criterio que se evalúa leyendo un documento que su propio autor escribe no se verifica: se afirma. Los dos tienen dueño —este rol—, un ítem que los somete a la puerta y evidencia nombrada, y por eso son verificables. **LCA-5 se cierra con el ítem 14 porque es ahí donde el plan de Construction se pone delante de quien tiene que creerlo**, y LCA-6 porque es ahí donde el desvío de gasto se somete a quien decide si el remedio de otra iteración es sostenible.

**Una suma de dos registros de la misma fase no es un ancla, y este plan no la usa.** El marco de medición registra **una fila por fase cerrada**, no por iteración: los dos registros de Inception que constan son **dos tomas de la misma fase**, y sumarlos cuenta la fase dos veces. El ancla de fase es un único registro —**13 728 122 tokens y 26 min de trabajo de agente**, en §«Gasto y relojes»— y sobre él se leen los actuales de Elaboration, que son los que gobiernan el pronóstico de It-3. CON-009 prohíbe al equipo fijar un tope, así que ni el pronóstico ni el desvío autorizan recortar ni aplazar alcance declarado.

### Criterios de aceptación declarados y su iteración

Ninguno de los cinco se verifica en Inception, y ninguno queda huérfano: cada uno tiene una iteración nombrada en la que se verifica y la evidencia que lo cierra. Las iteraciones se nombran sobre el roadmap de este plan.

| AC | Enunciado | Se verifica en | Evidencia que lo cierra |
|---|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo de desarrollo | Elaboration It-3 (primer recorrido contra sustitutos) y PR (con empleado real) | Prueba de UC-001 con un recorrido completo de entrada y salida sin intervención de nadie del proyecto |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica | Construction It-1 | Prueba de UC-005 ejecutada por el actor «RRHH», sin que ningún rol del proyecto toque la pantalla |
| AC-003 | Cualquier empleado encuentra el teléfono o el email de un compañero en menos de 10 segundos | Elaboration It-3 (contra el directorio sustituto) y PR (con empleado real) | Medición de la restricción de usabilidad del directorio: del acceso al directorio al dato encontrado, con UC-003 ejecutándose |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación previa | Construction It-2 y PR | Escenario de primer uso sin instrucción previa en la prueba de cada iteración, que es como se detecta R002 |
| AC-005 | Un fichaje hecho con la red caída hasta 5 minutos no se pierde, y al restablecerse queda registrado con la hora en que el empleado pulsó el botón, sin duplicarse | Elaboration It-3 y se repite en cada iteración | Escenario de corte de red provocado con marca de tiempo del cliente y envío repetido de la misma clave de idempotencia (CON-021, CON-022, FR-011) |

**AC-001 y AC-003 se verifican contra sustitutos y se repiten en el PR con personas reales.** Verificar contra un sustituto no declara el criterio cumplido: prueba que el mecanismo funciona, no que funcione para un empleado.

### Construction baselined — qué construye cada iteración

La fase de Construction es la que este plan deja fijada. Cada una de sus dos iteraciones lleva nombre, alcance de casos de uso y criterio de cierre; el reparto no se reabre salvo por una petición de cambio aprobada, y el orden de sus casos de uso lo fija la significación arquitectónica que el Software Architecture Document declara, no la preferencia de ningún rol.

| Iteración | Casos de uso | Qué cierra | Depende de |
|---|---|---|---|
| Construction It-1 | UC-002, UC-004, UC-005, UC-006, UC-007, UC-010 | Las áreas de noticias y consulta, y la única escritura sobre una persona, con su rastro de una sola forma de auditoría | LCA concedido; la arquitectura ejecutándose de Elaboration It-3 |
| Construction It-2 | UC-008, UC-009 + integración de los diez | La exportación con el borde del mes y la corrección con la segunda forma de auditoría; NFR-001 medido contra sus umbrales | Construction It-1 |
| Transition It-1 | — | AC-001 a AC-005 verificados, documentación de usuario, notas de entrega, ledger de CR cerrado, entrega sancionada | IOC concedido |

**Por qué el reparto es ése y no dos bloques arbitrarios.** UC-008 exporta un informe de fichajes y UC-009 corrige o inserta una marca: los dos dependen de que las marcas existan y de que el rastro de corrección esté en pie. Ponerlos en la primera iteración habría obligado a construir el informe antes de tener qué informar. UC-005 va antes que UC-006 y UC-007 porque la restricción de unicidad del destacado es de esquema. UC-004 va antes que UC-010 porque la categoría del trabajador se lee desde la pantalla del directorio.

**Ninguna de las dos iteraciones depende de trabajo de una fase posterior ni de un recurso humano del equipo.** Es lo que hace el plan creíble y lo que LCA-5 evalúa.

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
| **Trabajo de agente — tokens** | el gasto de un tramo de agente | El ancla de fase es el registro de **Inception: 13 728 122 tokens**, y sobre él se leen los dos actuales de Elaboration: **It-1, 96 735 222** e **It-2, 100 234 443**. El pronóstico de It-3 se apoya en éstos y no en el ancla, porque el hecho ya demostró que la iteración sobre esta superficie cuesta 7,3 veces la fase que producía documentos nuevos |
| **Trabajo de agente — tiempo medido** | el reloj del sistema trabajando, con la espera descontada | It-1, **2:23:15**; It-2, **2:21:51**. El sistema mide la duración de la iteración que ocurra; no se extrapola a una duración esperada |
| **Cola humana** | espera de una persona, en días de cola | It-1, **12:06:51**; It-2, **19:52:54**, reportados aparte y nunca sumados con el reloj de agente, que ya tiene la espera descontada. No se pronostica. El único gate acotado es la validación de CON-015 en R003, con techo de **14 días** de cola, sin estimación y sin fecha proyectada |

**Los dos registros de Inception no se suman.** El marco de medición entrega **un registro por fase cerrada**, no por iteración, y los dos registros de Inception que constan —19 141 612 y 13 728 122 tokens— son **dos tomas de la misma fase**: sumarlos cuenta Inception dos veces y produce una cifra de 32 869 734 que ninguna fase gastó. El ancla es el registro de **13 728 122 tokens y 26 min**; el otro se lee como una toma anterior y no entra en ninguna aritmética.

**Los actuales de Elaboration no son registros de fase, y por eso no son ancla.** Son cifras de dos iteraciones de una fase que no ha cerrado, así que se registran como lo que ocurrió y **no sustituyen al ancla**: la sustituirá el registro de Elaboration cuando la fase cierre. Su lectura sí gobierna el plan, y está escrita en §«Los seis criterios de salida de LCA» como LCA-6.

**La corrección de ancla de It-2 se validó con el hecho, y eso es lo que se conserva.** It-2 pronosticó sobre el actual de It-1 y consumió 100 234 443 tokens: un error del 4 %. Un pronóstico apoyado en el ancla de fase habría vuelto a errar por un factor de siete. **El ancla correcta es la iteración sobre esta superficie**, y por eso It-3 pronostica sobre las dos.

**Lo que este plan no hace con ninguna de estas cifras.** No fija un tope —CON-009 prohíbe al equipo fijar uno, y el stakeholder declaró además que el gasto es ilimitado—, no recorta ni aplaza alcance para caber en ellas, no las presenta como fecha proyectada y no las convierte en velocidad por iteración. Si el stakeholder considera el gasto inaceptable, la decisión es suya y la vía es una petición de cambio; el remedio del equipo ante un retraso sigue siendo otra iteración.

### Elaboration iteración 3 — el plan fino que rige

Es el plan fino vigente. Los ítems son las etapas que el proceso ejecuta en Elaboración y el trabajo que el ledger abierto al cerrar It-2 convierte en obligatorio, cada uno con el rol que lo posee; **la numeración es una sola y la comparten el diagrama y la tabla**. **Ningún ítem lleva tamaño** en horas, días, persona-semana ni puntos: CON-009 prohíbe al equipo fijar un tope de gasto. La unidad del eje del diagrama es el orden, no la duración.

```plantuml
@startgantt
title Elaboration iteracion 3 - plan fino: el contrato primero, despues el codigo, la prueba como criterio de cierre. El eje es un tramo ordinal, no una duracion medida
hide footbox

[01 Designer - DiaPresentable en Portal.Contracts] lasts 1 day
[02 Designer - ElementoAfectado como string en Portal.Audit] lasts 1 day
[03 System Analyst - confirmacion de las doce aristas Realizes] lasts 1 day
[04 Software Architect - regla 1 cumplible y cuadro de riesgo] lasts 1 day
[05 Implementer - audiencia del token bajo CR 4] lasts 1 day
[06 Implementer - CR 10 grupo exacto y CR 11 empleado resuelto] lasts 1 day
[07 Implementer - CR 5 CR 6 CR 7 y adaptador LDAP probado] lasts 1 day
[08 Code Reviewer - PR 1 a APPROVED y UC-010 resuelto] lasts 1 day
[09 Integrator - CR 3 y fusion con CI en la rama] lasts 1 day
[10 Tester - prueba de arquitectura ejecutada] lasts 1 day
[11 Test Manager - Test Evaluation Summary con resultado] lasts 1 day
[12 Project Manager - ledger cerrado por propiedad] lasts 1 day
[13 Configuration Manager - etiqueta de linea base] lasts 1 day
[14 Management Reviewer - solicitud de sancion LCA] lasts 1 day
[15 Revision de hito LCA] lasts 1 day

[03 System Analyst - confirmacion de las doce aristas Realizes] starts at [01 Designer - DiaPresentable en Portal.Contracts]'s end
[04 Software Architect - regla 1 cumplible y cuadro de riesgo] starts at [01 Designer - DiaPresentable en Portal.Contracts]'s end
[02 Designer - ElementoAfectado como string en Portal.Audit] starts at [01 Designer - DiaPresentable en Portal.Contracts]'s end
[05 Implementer - audiencia del token bajo CR 4] starts at [02 Designer - ElementoAfectado como string en Portal.Audit]'s end
[05 Implementer - audiencia del token bajo CR 4] starts at [04 Software Architect - regla 1 cumplible y cuadro de riesgo]'s end
[06 Implementer - CR 10 grupo exacto y CR 11 empleado resuelto] starts at [05 Implementer - audiencia del token bajo CR 4]'s end
[07 Implementer - CR 5 CR 6 CR 7 y adaptador LDAP probado] starts at [06 Implementer - CR 10 grupo exacto y CR 11 empleado resuelto]'s end
[08 Code Reviewer - PR 1 a APPROVED y UC-010 resuelto] starts at [07 Implementer - CR 5 CR 6 CR 7 y adaptador LDAP probado]'s end
[09 Integrator - CR 3 y fusion con CI en la rama] starts at [08 Code Reviewer - PR 1 a APPROVED y UC-010 resuelto]'s end
[10 Tester - prueba de arquitectura ejecutada] starts at [09 Integrator - CR 3 y fusion con CI en la rama]'s end
[10 Tester - prueba de arquitectura ejecutada] starts at [03 System Analyst - confirmacion de las doce aristas Realizes]'s end
[11 Test Manager - Test Evaluation Summary con resultado] starts at [10 Tester - prueba de arquitectura ejecutada]'s end
[12 Project Manager - ledger cerrado por propiedad] starts at [11 Test Manager - Test Evaluation Summary con resultado]'s end
[13 Configuration Manager - etiqueta de linea base] starts at [12 Project Manager - ledger cerrado por propiedad]'s end
[14 Management Reviewer - solicitud de sancion LCA] starts at [13 Configuration Manager - etiqueta de linea base]'s end
[15 Revision de hito LCA] starts at [14 Management Reviewer - solicitud de sancion LCA]'s end
@endgantt
```

| # | Ítem de trabajo | Propietario | Produce | Atiende | Depende de |
|---|---|---|---|---|---|
| 1 | Declarar `DiaPresentable` en `Portal.Contracts` sin nombrar ningún tipo de `Portal.Clockings`, cambiar las tres operaciones de lectura de `INT-002` y la propiedad y las filas de `CLS-001` a ese tipo | Designer | Design Model | `Design Model#F2` | — |
| 2 | Declarar `ElementoAfectado : string` en el diagrama de `Portal.Audit`, retirar la frase que difiere la corrección y comprobar que `CLS-029` y su columna `uuid` siguen coherentes | Designer | Design Model | `Design Model#F3` | 1 |
| 3 | Confirmar **las doce aristas `Realizes` hoy en sospecha** contra el contrato de hoy —con una fila por arista de `INT-001` e `INT-002` y repitiendo el contraste de las cuatro de `COMP-004`—, comprobar la retirada del marcador **en el grafo**, y sustituir la razón de volatilidad de UC-002 y UC-005 | System Analyst | Use-Case Model | `Use-Case Model#F3` · `Use-Case Model#F1` · R012 | 1 |
| 4 | Resolver la contradicción interna del SAD que hace la regla 1 incumplible —la fila «Dónde vive cada cosa» no puede asignar a la página el cálculo que la regla 1 le prohíbe— y retirar el bloque de riesgo duplicado dejando el que enumera R001 a R012 | Software Architect | Software Architecture Document | `Implementation Model#F11` · `Software Architecture Document#F7` | 1 |
| 5 | Validar la audiencia del token —`ValidateAudience = true` con `ValidAudience` del cliente—, prueba del caso negativo con un token de otro cliente y corrección del comentario que hoy afirma lo que el código desmiente. Se ejecuta bajo **CR #4** | Implementer | Implementation Model en el SCM | `Implementation Model#F12` · CR #4 | 2, 4 |
| 6 | **CR #10:** solo el claim del grupo exacto eleva el nivel, con el fixture `ID-05` de `TC-060` construido. **CR #11:** la corrección de un fichaje resuelve el identificador contra el directorio antes de abrir la transacción, y uno que no resuelve no escribe ni la marca ni el registro de corrección | Implementer | Implementation Model en el SCM | CR #10 · CR #11 | 5 |
| 7 | **CR #5, #6 y #7** y la prueba propia del adaptador LDAP: el reintento como unidad con enviador inyectable y sus tres situaciones, la acotación por dueño en el servicio de dominio, la categoría comprobando existencia en AD, las tres pruebas del adaptador —escapado de `*`, `(`, `)`, la lista exacta de siete atributos y el atributo ausente devuelto ausente— y el mapa de siete atributos de la guía de contribución | Implementer | Implementation Model en el SCM | CR #5 · CR #6 · CR #7 · `Implementation Model#F5` · `Implementation Model#F13` | 6 |
| 8 | Llevar PR #1 a `APPROVED` con las siete CR ejecutadas y los tres Major de código cerrados, y dejar **un solo enunciado** sobre si UC-010 existe en esta iteración | Code Reviewer | Review Record | `Implementation Model#F1` (lente de código) · `Implementation Model#F10` | 7 |
| 9 | **CR #3:** el trabajo `Pruebas` falla cuando no encuentra proyecto de prueba; y fusionar en `iteration/E3` con ejecución de CI registrada después de la fusión | Integrator | Implementation Model en el SCM | CR #3 · `Implementation Model#F1` (lente técnica) · R009 | 8 |
| 10 | Ejecutar la prueba de arquitectura con el arnés en pie: UC-001, UC-003 y UC-009 recorriendo su camino completo contra los sustitutos, y las cuatro propiedades de AC-005 medidas por separado | Tester | Test Case | LCA-1 · LCA-2 · R001 · R005 | 9, 3 |
| 11 | Test Evaluation Summary con un resultado en lugar de un bloqueo, y la sección que enuncia la propiedad de sus filas en presente | Test Manager | Test Evaluation Summary | `Test Evaluation Summary#F2` | 10 |
| 12 | Cerrar el ledger por **propiedad y no por recuento**: ninguna clave del Review Record ni ninguna CR de la tabla «Decisions and Status» queda abierta sin fila en «Atiende», y actualizar el `Document Control` de la Vision | Project Manager | Iteration Plan · Risk List · Review Record | E1 · R011 | 11 |
| 13 | Primera etiqueta del proyecto como línea base de arquitectura | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | E8 · LCA-6 | 12 |
| 14 | Solicitud de sanción de LCA con el ledger entero, el plan de Construction y el desvío de gasto dentro de la pregunta, una sola vez | Management Reviewer | veredicto de hito; hallazgos en el Review Record | LCA-5 · LCA-6 · E14 | 13 |
| 15 | Revisión de hito LCA | Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | veredicto de hito | E15 | 14 |

**Por qué esta iteración invierte el orden de It-2, y no es una preferencia.** En It-2 el contrato del Design Model se corrigió después de que el código estuviera escrito contra la firma vieja, y hubo que rehacerlo. El contrato que se compila es el del Design Model y no el del diagrama del SAD, así que los ítems 1 y 2 van antes que cualquier línea de código: un Implementer que ejecute las CR contra la firma de hoy escribe el bloque `Portal.Audit` con un `Guid` que su tabla no admite y un page model que nombra un tipo de dominio. Es el coste que este proyecto ya ha pagado dos veces por recomponer una capa después de la de arriba.

**El ítem 3 se escribe sobre la propiedad y no sobre una lista, y su defecto anterior era exactamente ése.** El plan de It-2 acotaba la corrección de traza a tres elementos —`COMP-005`, `COMP-006` e `INT-011`— y a «las nueve aristas de COMP-005 y COMP-006». El grafo devuelve hoy **doce** aristas en sospecha sobre cinco elementos y tres familias, y las tres que aquel criterio no nombraba son las de interfaz, que aparecieron cuando `ADR-008` cambió lo que `INT-002` entrega. Un verificador que hubiera seguido el criterio al pie de la letra habría consultado los tres elementos nombrados, los habría encontrado limpios y habría declarado E9 cumplido con doce aristas todavía en sospecha. Por eso el criterio E9 y este ítem nombran la propiedad y enumeran los cinco elementos hoy alcanzados como estado, no como alcance.

**Los ítems 5, 6 y 7 no son tres trabajos distintos: son las siete CR del ledger agrupadas por módulo.** #4 y #10 viven en `Portal.Identity`; #6 y #11 en `Portal.Clockings`; #7 en `Portal.Directory`; #5 en `Portal.Web`; #3 en el flujo de CI. Agruparlas por módulo evita que un rol relea el mismo fichero cuatro veces, que es el coste dominante de este sistema.

**#4 va primero dentro del bloque de código y su razón es verificable.** Mientras el nivel privilegiado se resuelva con un valor que el cliente escribe o con un token emitido para otro cliente del realm, ninguna observación sobre las cinco rutas auditadas de NFR-003 significa nada. Es la única `priority:critical` del registro.

**#10 y #11 tienen ítem propio en esta iteración porque no lo tuvieron en la anterior.** El plan de It-2 contaba cinco Change Request y cerraba su criterio E1 sobre esa cifra mientras la tabla del Change Request devolvía siete abiertas; las dos que faltaban eran `priority:high`, tenían dueño y no tenían fila. La consecuencia se podía leer en dos puntos: la sanción podía pedirse con E1 cumplido y dos CR de prioridad alta sin corregir, y el escenario de UC-009 que el plan de It-2 ejecutaba recorría precisamente la comprobación de existencia del empleado que #11 corrige — de modo que la prueba habría acreditado un camino con un defecto aprobado y sin asignar. Es la misma clase que R011 fijó sobre las claves del ledger, reaparecida sobre las CR, y su disparo se ha cumplido dos veces. **Su contingencia se aplica aquí y no después de la solicitud de sanción:** una CR que la tabla enumere como abierta entra como ítem antes de pedir la sanción.

**La cadena crítica de esta iteración, y por qué su forma es distinta de la de It-2.** El arnés de It-2 se levantó en paralelo y llegó tarde igualmente: lo que faltaba no era el orden de sus piezas sino el árbol integrado. Esta iteración pone el arnés donde su resultado se mide —el ítem 10, sobre la rama fusionada del ítem 9— y adelanta a la cabeza de la cadena lo único que puede hacer que ese árbol compile correctamente: el contrato.

```plantuml
@startuml
title Elaboration iteracion 3 - cadena critica: el contrato primero, la prueba como criterio de cierre
skinparam ActivityBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Elaboration iteracion 2 cerrada sin sancion - LCA requiere otra iteracion;
note right
  Actuales medidos: It-1 96 735 222 tokens y 2:23:15 de agente;
  It-2 100 234 443 tokens y 2:21:51, con 19:52:54 de cola del
  stakeholder, nunca sumada. La extrapolacion de It-3 lleva
  ASSUMPTION - requires validation: Elaboration no ha cerrado y
  no hay registro de fase del que pronosticar. No es un tope.
end note

partition "Tramo 1 - el contrato que se compila" {
  :DiaPresentable en Portal.Contracts, sin tipo de dominio;
  :ElementoAfectado como string, coherente con su varchar 128;
  :las doce aristas Realizes confirmadas contra el contrato de hoy;
  :la regla 1 del SAD cumplible y el cuadro de riesgo unico;
}

partition "Tramo 2 - el codigo, siete CR por modulo" {
  :Audiencia del token validada bajo CR 4;
  :CR 10 - solo el grupo exacto eleva el nivel;
  :CR 11 - la correccion resuelve al empleado antes de la transaccion;
  :CR 5, 6 y 7, con el adaptador LDAP probado;
  :PR 1 a APPROVED y UC-010 resuelto en un solo enunciado;
}

partition "Tramo 3 - integracion y prueba" {
  :CR 3 - el trabajo Pruebas falla sin proyecto de prueba;
  :fusion en iteration E3 con CI registrada;
  :UC-001, UC-003 y UC-009 recorriendo su camino completo;
  :las cuatro propiedades de AC-005 medidas por separado;
  :Test Evaluation Summary con un resultado y no con un bloqueo;
}

partition "Tramo 4 - ledger, etiqueta y puerta" {
  :El ledger cerrado por propiedad, contra su registro;
  :etiqueta de linea base escrita;
  :sancion de LCA solicitada una sola vez;
}

:Sancion de LCA evaluada por el stakeholder;
note right
  La puerta humana CON-015 no aparece como etapa ni como recurso:
  no es trabajo del equipo. Su cola se acota en R003 con techo de
  14 dias, en DIAS DE COLA, sin estimacion.
end note
stop
@enduml
```

### Roadmap grueso — diez iteraciones hasta el Product Release

Es el único roadmap del documento, y la fase de Construction queda **baselined** en él: sus dos iteraciones, con el alcance de cada una y su criterio de cierre, no se reabren salvo por una petición de cambio aprobada. El eje del diagrama es el **orden de iteración**, no el calendario: cada tramo ocupa una unidad ordinal porque este sistema no mide la duración de una iteración — mide su gasto en tokens y su tiempo transcurrido, y el pronóstico se ancla en un actual medido, no en una duración. La unidad «1 day» es la unidad de trazado que exige el motor del diagrama, no un tamaño estimado de ninguna iteración ni de ningún ítem de trabajo.

```plantuml
@startgantt
title Portal del Empleado - roadmap de diez iteraciones y sus revisiones de hito. El eje es un tramo ordinal, no una duracion medida
hide footbox

[Inception It-1] lasts 1 day
[Inception It-2] lasts 1 day
[Inception It-3] lasts 1 day
[Inception It-4] lasts 1 day
[Elaboration It-1] lasts 1 day
[Elaboration It-2] lasts 1 day
[Elaboration It-3] lasts 1 day
[Construction It-1] lasts 1 day
[Construction It-2] lasts 1 day
[Transition It-1] lasts 1 day

[Inception It-2] starts at [Inception It-1]'s end
[Inception It-3] starts at [Inception It-2]'s end
[Inception It-4] starts at [Inception It-3]'s end
[Elaboration It-1] starts at [Inception It-4]'s end
[Elaboration It-2] starts at [Elaboration It-1]'s end
[Elaboration It-3] starts at [Elaboration It-2]'s end
[Construction It-1] starts at [Elaboration It-3]'s end
[Construction It-2] starts at [Construction It-1]'s end
[Transition It-1] starts at [Construction It-2]'s end

[Revision LCO] happens at [Inception It-4]'s end
[Revision de iteracion Elaboration It-1] happens at [Elaboration It-1]'s end
[Revision de iteracion Elaboration It-2] happens at [Elaboration It-2]'s end
[Revision de hito LCA] happens at [Elaboration It-3]'s end
[Revision de hito IOC] happens at [Construction It-2]'s end
[Revision de hito PR] happens at [Transition It-1]'s end
@endgantt
```

**Por qué diez iteraciones.** El perfil «goma» del proceso reparte iteraciones como Inception 5 %, Elaboration 20 %, Construction 65 %, Transition 10 %. Ese perfil es un punto de partida para el **número** de iteraciones, corregido contra el riesgo y contra lo ocurrido; no es un reparto de gasto, que se mide y no se reparte.

| Fase | Iteraciones | Estado | Ajuste sobre el perfil y fundamento |
|---|---|---|---|
| Inception | 4 | **Cerrada** — LCO concedido | Al alza. Necesitó cuatro iteraciones para llegar a la puerta con sus artefactos en pie. La causa no fue alcance inestable —no se movió una línea en cuatro iteraciones— sino que cada ronda de corrección sobre documentos que se leen enteros produjo defectos vecinos, y cada ronda exigió su propia solicitud de sanción |
| Elaboration | 3 | It-1 e It-2 cerradas sin sanción; **It-3 es esta iteración y la fase la necesita** | Al alza. Aquí está todo el riesgo real: los dos mecanismos que el Development Case marca como estrictos —marca de tiempo del cliente con reintento idempotente y auditoría de dos juegos de campos— más la proyección de AD sin copia. Además el gate humano de CON-015 llega antes del cierre de la fase, y su cola se absorbe con otra iteración, no recortando alcance. **La tercera iteración se debe a que la cadena corregir-integrar-probar no se ha recorrido**: el incremento de la fase —la arquitectura ejecutándose— sigue sin existir, y el remedio es otra iteración, nunca alcance recortado ni un hito declarado con la prueba bloqueada |
| Construction | 2 | **Baselined en este plan** | A la baja. Diez casos de uso para 200 empleados en un único destino de despliegue: sin migración (CON-018), sin topología distribuida, sin integración con nóminas, sin app móvil. La superficie de artefactos es pequeña y el código de agente es barato; lo caro es releer la superficie, y con dos iteraciones basta. El riesgo no está aquí: se confronta en Elaboration |
| Transition | 1 | En el roadmap | Al alza. El feedback de la validación humana (CON-015) llega antes del cierre de Elaboration, así que Transition no espera a nadie: lleva las pruebas de aceptación, la documentación de usuario, las notas de entrega y el PR |
| **Total** | **10** | | En el límite alto de 6 ± 3. Se alcanza por corrección de documentos en Inception y por la cadena de integración y prueba que no se recorrió en Elaboration, no por alcance: **una undécima iteración no es sobrecarga de proceso, es la señal de que hay que examinar por qué el baseline no converge** |

**Elaboration It-3 es la iteración que la fase necesita, y su causa está en un solo sitio.** Las dos iteraciones anteriores ejecutaron veintiún y quince ítems y ninguna produjo el incremento: los eslabones que convierten arquitectura escrita en arquitectura probada —corregir, integrar, probar, etiquetar— se detuvieron siempre antes de la integración. It-2 diagnosticó el orden de las piezas del arnés y el problema era la existencia de la fusión. El ajuste que gobierna It-3 es por tanto distinto: **el contrato primero, después el código, y la fusión y la prueba ejecutada como condición de cierre del ledger y no como etapa que pueda declararse bloqueada por tercera vez.**

Ninguna de las iteraciones añadidas compra alcance ni adelanta trabajo de otra fase. Si una solicitud de sanción no se concede, el remedio vuelve a ser otra iteración, nunca alcance recortado ni un tope de gasto.

## Resources
**Perfil de roles de agente por fase.** El perfil no adelanta trabajo de otra fase y no incluye a ningún rol cuya disciplina el Development Case declare inactiva. Business Modeling no aparece: `business-process-led = false`. Tampoco el Capsule Designer: `real-time-system = false`. La puerta humana de CON-015 no es un recurso del equipo.

| Fase | Roles de agente que trabajan | Iteraciones |
|---|---|---|
| Inception | Process Engineer · System Analyst · Project Manager · Software Architect · Integrator · Test Manager · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 4 |
| Elaboration | System Analyst · Requirements Specifier · User Interface Designer · Software Architect · Designer · Database Designer · Process Engineer · Project Manager · Implementer · Code Reviewer · Integrator · Test Manager · Test Designer · Tester · Test Analyst · Deployment Manager · Configuration Manager · Change Control Manager · Reviewer · Business Reviewer · Management Reviewer · ReviewCoordinator | 3 |
| Construction | Process Engineer · System Analyst · Requirements Specifier · Designer · Database Designer · User Interface Designer · Software Architect · Implementer · Code Reviewer · Integrator · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Technical Writer · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 2 |
| Transition | Process Engineer · Deployment Manager · Technical Writer · Test Designer · Tester · Test Analyst · Test Manager · Project Manager · Implementer · Code Reviewer · Integrator · System Analyst · Designer · Database Designer · Software Architect · Configuration Manager · Change Control Manager · Reviewer · Management Reviewer · ReviewCoordinator | 1 |

**Dos roles con trabajo y sin artefacto propio, y no son una omisión.** El **Database Designer** trabaja y su salida es la sección de persistencia del Design Model: el disparador de Data Model no se cumple —cinco clases de entidad persistidas, por debajo de diez— y su propiedad del CORE no se reasigna. El **User Interface Designer** aparece dos veces en Elaboración porque ejecuta dos etapas distintas —el storyboard y las boundary classes— y ninguna de las dos produce un artefacto propio.

**Roles de esta iteración.** El reparto está en la tabla del plan fino y las dependencias son las de su diagrama. **Esta iteración trabaja sobre el ledger y no abre etapas nuevas**: los roles que aparecen son los dueños de las dieciséis claves y de las siete CR.

| Tramo | Disciplina (intensidad) | Rol | Ítems que ejecuta |
|---|---|---|---|
| 1 | Analysis & Design (Critical) | Designer · System Analyst · Software Architect | 1 · 2 · 3 · 4 — el contrato que se compila, la confirmación de traza y la regla 1 del SAD |
| 2 | Implementation (Medium) · Code Review | Implementer · Code Reviewer | 5 · 6 · 7 · 8 — las siete CR agrupadas por módulo y la puerta de revisión |
| 3 | Implementation (Medium) · Test (Medium) | Integrator · Tester · Test Manager | 9 · 10 · 11 — la fusión con CI registrada, la prueba ejecutada y su informe |
| 4 | Configuration & Change Management (Medium) · puerta | Project Manager · Configuration Manager · Management Reviewer · Reviewer · Business Reviewer · ReviewCoordinator | 12 · 13 · 14 · 15 |

Un rol que figura en el perfil de la fase y no en esta tabla no trabaja en esta iteración: Requirements, Environment y Deployment no producen nada aquí porque el baseline de requisitos y el Development Case se sostienen sin cambio y la topología ya está en el Software Architecture Document. **Eso no es un recorte de alcance**: es que su trabajo de la fase está hecho y ninguno de los dieciséis hallazgos los alcanza.

**Paralelismo, y la corrección que esta iteración hace sobre el de It-2.** Los ítems 2, 3 y 4 corren en paralelo con el ítem 1: son tres trabajos con dueños distintos y ninguno lee el del otro. **Lo que no corre en paralelo es la integración: el ítem 9 es condición de la prueba del ítem 10 y no su alternativa.** En It-2 el arnés se levantó en paralelo con la corrección y llegó tarde igualmente, porque lo que faltaba no era el orden de las piezas sino el árbol integrado. Poner la fusión al final de la cadena y no como etapa intermedia es la corrección de fondo.

**No se añade ningún rol a la iteración para acortarla.** It-2 gastó 100 234 443 tokens con 30 invocaciones de agente, y la superficie viva —1 032 000 caracteres en trece artefactos— es el coste dominante porque cada rol la relee. Añadir agentes multiplicaría el gasto y no acortaría la espera, que está en la puerta humana de CON-015 y en la revisión. Lo que acorta esta iteración es llegar a la puerta con el ledger cerrado, y eso se consigue con menos superficie abierta, no con más agentes. **El número de iteraciones es el recurso, no el número de agentes.**

**Reparto del pronóstico por tramo.** Sobre el actual de It-2 y marcado `[ASSUMPTION — requires validation]` porque Elaboración no ha cerrado: Tramo 1, 14 M tokens —el contrato y la traza, que exigen releer el Design Model entero y el SAD—; Tramo 2, 38 M —siete CR en cuatro módulos y la puerta de revisión—; Tramo 3, 30 M —la integración, la prueba ejecutada y su informe, que es donde el sistema relee el árbol y los escenarios—; Tramo 4, 18 M —el ledger, la etiqueta y la puerta—. El reparto sigue la superficie viva que cada tramo relee y no un reparto por número de roles. Ninguna de estas cifras es un tope: CON-009 lo prohíbe.
## Use Cases and Scenarios Addressed
**Esta iteración ejecuta tres casos de uso y no implementa ninguno.** Los tres son los arquitectónicamente significativos, y siguen siendo los mismos que It-1 especificó y que It-1 e It-2 no llegaron a ejecutar: la selección es por significación arquitectónica y no por lo que quedó pendiente.

| Caso de uso | Origen | Estado al abrir la iteración | Qué hace esta iteración |
|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Especificado; dos iteraciones sin ejecutar | Ejecuta el recorrido de entrada y salida contra los sustitutos: la marca con la hora del clic, el corte de red con reintento hasta cinco minutos y el rechazo del duplicado por clave de idempotencia, con las cuatro propiedades de AC-005 probadas por separado |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Especificado; dos iteraciones sin ejecutar | Ejecuta la búsqueda por nombre, departamento y oficina contra el directorio de prueba con puesto y extensión vacíos, y el aviso de «sin conexión» distinto de «sin resultados» |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Especificado; dos iteraciones sin ejecutar | Ejecuta la corrección con autor, marca del acto, valor anterior y motivo, y el rechazo con motivo vacío; es el único escenario de fichaje que espera fila de rastro, y la escritura va en la misma transacción que la marca. **Su comprobación de existencia del empleado es el objeto de CR #11**, y por eso el ítem 6 la ejecuta antes que el ítem 10 |

**Los otros siete casos de uso no se tocan, y por una razón que ya costó un hallazgo.** UC-002, UC-004, UC-005, UC-006, UC-007 y UC-010 son de Construction It-1; UC-008 es de Construction It-2. `Implementation Model#F10` registra que UC-010 se adelantó; esta iteración no repite el defecto y el ítem 8 deja un solo enunciado sobre si UC-010 existe en esta entrega. Lo que sí hace con UC-002, UC-004, UC-005, UC-006, UC-007, UC-008 y UC-010 es **confirmar sus aristas `Realizes`** contra el contrato vigente de su componente —ítem 3—, que es verificación de traza y no implementación.

**Un caso de uso está en la frontera y conviene decirlo.** UC-004 —Consultar Fichajes— es de Construction It-1 y su histórico del mes en curso es lo que RRHH tiene delante al corregir. Esta iteración no lo implementa: el escenario de UC-009 se ejecuta sobre las marcas que la prueba de UC-001 deja, que es suficiente para ejercer el rastro de la corrección.

**Los cinco criterios de aceptación siguen su curso y tres se verifican aquí contra sustitutos.** AC-001, AC-003 y AC-005 se verifican en esta iteración contra los sustitutos y se repiten en el PR con personas reales; AC-002 en Construction It-1; AC-004 en Construction It-2 y en el PR. **Verificar contra un sustituto no declara el criterio cumplido**: prueba que el mecanismo funciona, no que funcione para un empleado. Es la tercera iteración en que estos tres criterios se intentan verificar, y la primera con la fusión como condición de cierre.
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
