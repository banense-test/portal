## Document Control
- **Phase:** Inception
- **Status:** Registro de cierre de Inception iteración 2 — emitido con el veredicto de hito ya dictado
- **Milestone Target:** LCO — no alcanzado; el veredicto es del ReviewCoordinator y este documento lo registra, no lo emite
## Iteration Objectives Reached
Cuatro objetivos los fija la fase para esta iteración. Se evalúan contra lo que la revisión de hito encontró y contra lo que el esfuerzo de prueba declaró, no contra la existencia de los artefactos: un artefacto que existe y no se sostiene no cumple su objetivo.

```plantuml
@startuml
title Objetivos de la fase y su veredicto — Inception, iteracion 2
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "OF-1 · Definir el alcance del proyecto" as G1 {
  veredicto : CUMPLIDO
  evidencia : Vision · Use-Case Model · Supplementary Specification
  alcance : los 12 FR refinados en 10 UC
  confirmacion : el stakeholder confirmo alcance y objetivos
  hallazgos : Use-Case Model#F1 (Major) sobre la confirmacion de traza, no sobre el alcance
}

class "OF-2 · Identificar los riesgos criticos" as G2 {
  veredicto : CUMPLIDO
  evidencia : Risk List — 8 riesgos, exposicion P x I recalculada y coincidente en los 8
  aceptacion : 4 Significant con la concesion previa de STK-001
  hallazgos : 0 en esta iteracion
}

class "OF-3 · Adaptar el proceso de desarrollo" as G3 {
  veredicto : CUMPLIDO
  evidencia : Development Case — 6 disparadores OPTIONAL auditados, ninguno disparado
  confirmacion : lente de negocio — la inactividad se comprueba por destino
  hallazgos : 0
}

class "OF-4 · Establecer la viabilidad" as G4 {
  veredicto : NO CUMPLIDO
  evidencia : arquitectura candidata con 6 ADR y sustitutos declarados (CON-014)
  lo_que_falta : criterio de salida LCO (5) — Use-Case Model#F1 sobre la traza de COMP-004
  sancion : REFUSED
}

class "Veredicto del ReviewCoordinator" as RC {
  veredicto : LCO — iteracion requerida
  sancion_stakeholder : REFUSED
  autoridad : ReviewCoordinator, no este documento
}

G1 --> RC : sostiene
G2 --> RC : sostiene
G3 --> RC : sostiene
G4 --> RC : retiene

note right of G4
  La mitad de viabilidad que si se sostiene:
  sustitutos que eliminan la dependencia externa
  (CON-014), stack anclado, CI en verde y seis ADR.
  Lo que falta no es alcance ni plan: es la
  confirmacion escrita de cuatro especificaciones
  contra el componente que las realiza.
end note

note bottom of RC
  Este documento registra el veredicto; no lo emite.
  Ningun objetivo se declara cumplido por el hecho
  de que su artefacto exista.
end note
@enduml
```

| Objetivo de la fase | Veredicto | Qué lo sostiene | Qué lo limita |
|---|---|---|---|
| OF-1 Definir el alcance del proyecto | **Cumplido** | Los 12 FR declarados refinados en 10 UC; la Vision reproduce las exclusiones declaradas sin añadir ni recuperar ninguna; el stakeholder confirmó alcance y objetivos en la iteración 1 y esta revisión no los ha reabierto, porque ningún hallazgo del hito toca una línea de alcance | `Use-Case Model#F1` es un defecto de confirmación de traza, no de alcance: la especificación escrita no cambia, lo que falta es la constancia de que sigue describiendo el componente que la realiza |
| OF-2 Identificar los riesgos críticos | **Cumplido** | 8 riesgos con exposición P × I recalculada y coincidente en los 8; 4 Significant con la concesión previa de STK-001 citada literalmente y con su condición de que el tratamiento nunca recorte ni aplace alcance; cero riesgos de disponibilidad, configuración o propiedad de Keycloak y AD (CON-016). El único hallazgo que esta área tuvo en la iteración anterior —`Risk List#F1`, la fuente de la escala— está cerrado y verificado contra el texto persistido | Nada abierto |
| OF-3 Adaptar el proceso de desarrollo | **Cumplido** | Development Case en vigor que declara solo deltas; los seis disparadores OPTIONAL auditados uno a uno contra su condición, ninguno disparado; la lente de negocio confirma que la inactividad de Business Modeling se comprueba por destino y no se acepta de la tabla | Nada abierto |
| OF-4 Establecer la viabilidad | **No cumplido en esta iteración** | La viabilidad del proyecto se sostiene: los sustitutos eliminan la dependencia de los dos sistemas que el equipo no opera (CON-014), el stack está declarado y anclado (CON-001 a CON-003, CON-007), la CI está en verde sobre `main` y la arquitectura candidata contiene seis ADR con sus alternativas descartadas. El esfuerzo de prueba declaró que los 15 requisitos declarados tienen un elemento del baseline que responde por ellos | El criterio de salida LCO (5) queda retenido por `Use-Case Model#F1`: cuatro aristas `Realizes` de COMP-004 siguen marcadas como sospechosas y nadie ha confirmado por escrito que las cuatro especificaciones sigan siendo ciertas contra el componente que el SAD declara hoy. La sanción de avance no se concede |

**Por qué OF-4 no se cumple y el proyecto sigue siendo viable.** Las dos cosas son compatibles y conviene no confundirlas: la viabilidad es un juicio sobre el proyecto —y tanto la lente de gestión como el esfuerzo de prueba lo emiten en positivo— mientras que el objetivo de la iteración era demostrarla en el baseline que se somete. Lo que falta no es alcance, ni arquitectura, ni plan: es que cuatro especificaciones declaren por escrito que el componente que las realiza cambió y ellas siguen siendo ciertas. Eso se corrige escribiendo esa confirmación, sin decidir nada nuevo.

**Los dos objetivos que la iteración anterior dejó cortos y esta corrige.** OF-1 y OF-3 llegaron aquí ya cumplidos y no son el motivo de la segunda iteración: lo que la primera no pudo cerrar fue OF-4, y dentro de él los dos criterios que retuvieron el hito. De los seis hallazgos abiertos con que se abrió esta iteración, cuatro se cerraron —`SAD#F1` Major, `SAD#F2`, `SAD#F3`, el `Risk List#F1` Minor— y los otros dos —`SAD#F4` Minor e `Iteration Plan#F1` Major— también, con un efecto que el registro captura: la corrección de `SAD#F4` puso cuatro aristas de traza en sospecha y abrió `Use-Case Model#F1`, y la relectura del plan contra el ledger abrió `Iteration Plan#F2` además de cerrar `Iteration Plan#F1` de la lente de gestión. El rework de una iteración produce defectos vecinos; el ledger los capturó y por eso el hito no se sanciona sobre un baseline del que se sabe que tiene dos Major abiertos.
## Adherence to Plan
### Lo planificado frente a lo ocurrido

Los diez ítems de trabajo del plan fino se ejecutaron. La desviación no está en lo que se hizo, sino en el resultado de la puerta: la revisión de hito se celebró y su veredicto es que la iteración no cierra la fase.

```plantuml
@startuml
title Adherencia al plan — los diez items de Inception iteracion 1 y su desviacion (Inception, iteracion 1)
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

package "Ejecutado como se planifico — 9 items" {
  class "1 · Development Case y CONTRIBUTING\nProcess Engineer" as I1
  class "2 · Baseline de requisitos\nSystem Analyst" as I2
  class "3 · Risk List e Iteration Plan\nProject Manager" as I3
  class "4 · Arquitectura candidata\nSoftware Architect" as I4
  class "5 · Entorno de build\nIntegrator" as I5
  class "6 · Test Evaluation Summary\nTest Manager" as I6
  class "6 bis · Estrategia de despliegue\nDeployment Manager" as I7
  class "7 · Estrategia de ramas\nConfiguration Manager" as I8
  class "7 bis · Change Request\nChange Control Manager" as I9
}

package "Ejecutado, con desviacion registrada — 1 item" {
  class "8 · Revision de hito LCO\nReviewer · BusinessReviewer\nManagementReviewer · ReviewCoordinator" as I10 {
    planificado : un veredicto y sus hallazgos
    ocurrido : veredicto LCO NO ALCANZADO
    hallazgos : 6 emitidos — 2 Major, 4 Minor, 0 Critical
    desviacion : la puerta no se cruza en esta iteracion
  }
}

package "No planificado y producido — 1" {
  class "Iteration Assessment\nProject Manager" as I11 {
    naturaleza : consecuencia del veredicto, no un item del plan
    condicion : se escribe porque la iteracion cierra su turno de evaluacion
    alcance : no abre trabajo nuevo ni recorta el declarado
  }
}

class "Lo que el plan NO preveia y ocurrio" as VAR {
  hecho_1 : la sancion del stakeholder se nego y es la decision del hito
  hecho_2 : la orden de rework alcanza a los Minor, no solo a los Major
  hecho_3 : FR-011 y FR-012 quedan confirmados y pierden su marca de derivacion
  hecho_4 : la validacion HTTPS con certificado corporativo entra en la estrategia de despliegue
}

I1 --> I10
I2 --> I10
I3 --> I10
I4 --> I10
I5 --> I10
I6 --> I10
I7 --> I10
I8 --> I10
I9 --> I10
I10 --> I11
I10 --> VAR

note right of VAR
  Ninguna desviacion recorta ni aplaza alcance declarado,
  que es la condicion de la aceptacion de riesgos de STK-001.
  Las cuatro son registro de lo ocurrido, no cambio de alcance.
end note

note bottom of I10
  Cuatro de los seis hallazgos son del Software Architect y dos
  del Project Manager: el rework tiene dos duenos, no seis.
end note
@enduml
```

### Las cuatro varianzas, con su causa y con el ajuste que fuerzan

Una varianza registrada sin su corrección queda abierta para la revisión siguiente. Se escriben juntas.

| # | Lo que el plan decía | Lo que ocurrió | Causa raíz | Ajuste que fuerza en la iteración siguiente |
|---|---|---|---|---|
| V1 | La revisión de hito entrega un veredicto sobre el que el proyecto avanza | El stakeholder **no sanciona** avanzar y ordena corregir los Major para poder avanzar de fase, y los Minor también en lo posible | Dos defectos de lectura de dos documentos del baseline, ninguno de alcance. `SAD#F1` retiene el criterio LCO-5 y `Iteration Plan#F1` hace que otro rol construya sobre una mitigación que el Risk List declara inexistente | La Elaboration It-1 no se abre hasta que `SAD#F1` tenga la arista a la vista y la lente que lo emitió lo cierre. La re-sanción es la única transición disponible |
| V2 | El plan no menciona ninguna Iteration Assessment en Inception, y sigue siendo correcto | Se produce una, porque la fase itera y la iteración tiene que dejar su registro | El veredicto de hito es «iteración requerida»: sin registro de lo alcanzado, la iteración siguiente se escribe sobre una memoria y no sobre un hecho | Ninguna corrección de alcance. La próxima Iteration Plan se escribe sobre este documento y sobre el gasto medido de la fase cuando cierre |
| V3 | FR-011 y FR-012 figuraban en el alcance con la marca de derivación, pendientes de confirmación | El stakeholder confirma que son requisitos suyos y forman parte del alcance | No es un desvío del plan sino el cierre de una pregunta que el plan ya trataba como abierta | Ninguno. Los dos dejan de contar como inferencia y pasan a contar como alcance declarado en todo hito |
| V4 | La protección del tráfico no estaba fijada por el alcance declarado | El stakeholder decide que el portal se sirve por HTTPS dentro de la red corporativa con certificado emitido por la autoridad de la corporación | El Deployment Manager la preguntó en su turno y la respuesta llegó | Ninguno de alcance. La decisión entra en la estrategia de despliegue y en el prerrequisito de nombre de host |

### Los dos relojes medidos

```plantuml
@startuml
title Los dos relojes medidos de Inception iteracion 1 — nunca sumados
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "RELOJ 1 · trabajo de agente" as A {
  unidad : tiempo transcurrido medido + tokens
  tiempo_agente : 0:53:08.3385184
  gasto_tokens : 20880886
  invocaciones_de_agente : 17
  que_permite_decidir : si el proceso pesa mas que el artefacto que produce
  tope_de_gasto : ninguno — CON-009 prohibe al equipo fijarlo
}

class "RELOJ 2 · cola humana" as H {
  unidad : dias de espera, no de trabajo
  espera_por_el_stakeholder : 1:31:50.6159621
  interacciones_de_usuario : 19
  puerta_de_sancion_final : no medida — queda fuera de la medicion
  que_permite_decidir : donde se consume el calendario, y no es el agente
}

class "LO QUE NO SE PUEDE DECIR TODAVIA" as N {
  pronostico_de_gasto : ninguno — ninguna fase ha cerrado
  tamano_por_item : ninguno, en ninguna unidad de equipo humano
  velocidad_por_iteracion : no se registra
  fecha_proyectada : ninguna
  reparto_por_fase : ninguno — el perfil de iteraciones no es un reparto de gasto
}

A -[hidden]- H
A --> N : el primer pronostico espera al cierre de una fase
H --> N : se acota como riesgo, no como estimacion

note right of A
  La cifra es la del sistema, no una estimacion.
  Su unica lectura admisible es comparativa:
  contra la proxima iteracion, no contra un plan.
end note

note bottom of H
  Sumar los dos relojes daria un numero que no
  corresponde a ninguna magnitud que este sistema
  mida. Se reportan en paralelo y se dejan separados.
end note

note bottom of N
  Ninguna de las cuatro ausencias es un hueco a rellenar
  con criterio: son ausencias declaradas.
end note
@enduml
```

| Cantidad | Valor medido | Para qué se mide — la decisión que habilita |
|---|---|---|
| Tiempo de agente | 0:53:08.3385184 | Saber cuánto cuesta una iteración de Inception en trabajo y no en espera. Es la primera cifra y la única con la que la próxima iteración se puede comparar |
| Gasto en tokens | 20880886 | Medir si el proceso pesa más que el artefacto que produce. Con una sola fase sin cerrar no hay tendencia: se registra y no se pronostica |
| Invocaciones de agente | 17 | Detectar si el trabajo se concentra en pocas estapas o se reparte en retrabajo. Se compara contra la próxima iteración, nunca contra un objetivo |
| Espera del stakeholder | 1:31:50.6159621 | Localizar dónde se consume el calendario. La cifra confirma que se consume en la puerta y no en el agente |
| Interacciones de usuario | 19 | Saber cuántas decisiones se le pidieron al stakeholder y cuántas eran evitables por el equipo. Es la señal de si las preguntas están bien acotadas |

**La cifra que falta, y por qué falta.** Ninguna fase ha cerrado, así que no existe gasto medido de fase del que pronosticar. El primer pronóstico se escribe cuando Inception cierre. CON-009 no declara presupuesto de tokens y prohíbe al equipo fijar uno, así que no hay caja contra la que nadie deba caber y ningún ítem de trabajo lleva tamaño.

### Lo comprometido frente a lo ocurrido, objetivo por objetivo

La iteración se abrió con un plan de seis objetivos (O1 a O6) y diez ítems de trabajo. Lo que sigue compara ese plan con lo que la revisión de hito encontró, y nombra la causa de cada desviación con el ajuste que la cierra.

| Objetivo del plan | Comprometido | Ocurrido | Veredicto |
|---|---|---|---|
| O1 — cerrar los dos Major que retenían el hito | `SAD#F1` e `Iteration Plan#F1` | `SAD#F1` cerrado por la lente técnica; `Iteration Plan#F1` cerrado por la lente de gestión. El hito abre con dos Major distintos: `Use-Case Model#F1` e `Iteration Plan#F2` | Cumplido en su enunciado literal, insuficiente en su efecto: los dos Major que el plan nombró se cerraron, y el hito sigue retenido por dos que el plan no previó |
| O2 — cerrar los cuatro Minor | `SAD#F2`, `SAD#F3`, `SAD#F4`, `Risk List#F1` | Los cuatro cerrados y verificados contra el contenido persistido | Cumplido |
| O3 — preservar el baseline que ningún hallazgo alcanza, con el Use-Case Model en la lista | Use-Case Model declarado preservado | El Use-Case Model fue alcanzado: `Use-Case Model#F1` Major. La afirmación del plan era falsa en el momento de escribirla | **No cumplido** — es `Iteration Plan#F2` |
| O4 — volver a someter la sanción | Sanción solicitada por el Management Reviewer | Solicitada y **negada**; el stakeholder ordenó no avanzar hasta corregir los Major | Cumplido en la solicitud, sin sanción: la sanción no es un objetivo que el equipo pueda cumplir |
| O5 — sostener build, ramas, despliegue y control de cambios | CI, `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md`, Change Request | CI en verde sobre `main`, run 47107336896, commit `fb84eae`; ninguna pull request abierta y ninguna issue abierta en el tracker | Cumplido |
| O6 — no añadir alcance ni adelantar trabajo de otra fase | Plan fino acotado a las etapas de Inception | Ninguna etapa planificada pertenece a otra fase; ningún caso de uso se implementa; ningún artefacto fuera del universo CORE | Cumplido |

```plantuml
@startuml
title Variacion entre lo comprometido y lo ocurrido — causa y ajuste que la cierra (Inception, iteracion 2)
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "PLAN O3 — preservar el Use-Case Model\nporque ningun hallazgo lo alcanza" as P {
  comprometido : el baseline de requisitos se preserva entero
  escrito_en : objetivo O3, item 2 del plan fino, fila del System Analyst
}

class "HECHO — el Use-Case Model fue alcanzado" as H {
  ocurrido : Use-Case Model#F1 Major trace-gap
  causa : la correccion de SAD#F4 cambio lo que COMP-004 hace
  consecuencia : cuatro aristas Realizes en sospecha sin confirmar
}

class "VARIACION" as V {
  clase : el propio rework de la iteracion produjo el defecto siguiente
  efecto_1 : ningun item de trabajo cubria ese Major
  efecto_2 : ninguno de los once criterios de salida lo verificaba
  efecto_3 : el plan podia cumplirse con un Major abierto
}

class "AJUSTE EN EL ITERATION PLAN DE ESTA ITERACION" as A {
  objetivo_O3 : acotado a lo que ningun hallazgo alcanza
  item_2 : confirmacion caso por caso de UC-001, UC-004, UC-008 y UC-009
  criterio_E2 : el grafo de traza sin marca SUSPECT sobre las cuatro aristas
  criterio_E3 : ninguna afirmacion del plan describe como preservado lo alcanzado
}

class "AJUSTE QUE GOBIERNA LA ITERACION SIGUIENTE" as N {
  regla : todo hallazgo que el rework de una iteracion produzca entra en su plan fino
  aplicacion : Elaboration It-1 escribe su plan fino despues de leer el ledger
  no_hace : no anade un rol, no recorta alcance, no fija un tope de gasto
}

P --> V
H --> V
V --> A
A --> N

note right of H
  La correccion que cierra un defecto puede abrir
  el siguiente: SAD#F4 quito a COMP-004 una escritura
  y dejo cuatro casos de uso sin contrastar. El ledger
  lo capturo en la misma iteracion, que es lo correcto.
end note

note bottom of A
  El plan corregido se somete a la lente que emitio
  Iteration Plan#F2; el cierre lo materializa esa lente
  sobre el ledger y no una frase de este documento.
end note
@enduml
```

### La desviación que importa, con su causa y su corrección

**El plan declaró preservado el Use-Case Model, y el ledger sostenía lo contrario.** Aparece en tres sitios coordinados del plan anterior —el objetivo O3, el ítem 2 del plan fino y la fila del System Analyst del perfil de agentes— y su causa es concreta: la corrección de `SAD#F4` cambió lo que COMP-004 hace en la ruta de fichar y puso cuatro aristas `Realizes` en sospecha, y el plan se escribió sin releer ese efecto. No es un defecto de alcance ni de calendario: es que la iteración no asignó a nadie el trabajo que su propio rework había creado.

La corrección está aplicada en el Iteration Plan de esta iteración en los cuatro puntos que la cierran: el objetivo O3 queda acotado a lo que ningún hallazgo alcanza; el ítem 2 del plan fino nombra la confirmación caso por caso de UC-001, UC-004, UC-008 y UC-009 con el System Analyst como dueño; el criterio de salida E2 exige el grafo de traza sin marca `SUSPECT` sobre las cuatro aristas; y el criterio E3 exige que ninguna afirmación del plan describa como preservado un artefacto que un hallazgo abierto alcanza. La sección «Use Cases and Scenarios Addressed» recoge el mismo cambio desde el otro lado: cuatro casos de uso constan como confirmados contra COMP-004 en esta iteración, sin que ninguno se reespecifique.

**El segundo Major sigue abierto y no lo cierra este documento.** `Use-Case Model#F1` es del System Analyst y su cierre lo materializa la lente Reviewer sobre el grafo de traza, no sobre una frase del modelo. Este documento registra que el trabajo está asignado y con criterio verificable; no registra que esté hecho.

### Relojes y medición — lo medido, y la decisión que cada cifra habilita

Se mantienen dos cantidades, siempre en paralelo y **nunca sumadas**.

```plantuml
@startuml
title Medido en esta iteracion — la cifra, su reloj y la decision que habilita (Inception, iteracion 2)
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

package "Reloj 1 — trabajo de agente: tokens y tiempo medido" {
  class "Gasto de tokens\n21 797 839" as T1 {
    habilitada : registrar el gasto de una fase que no cierra
    decision : ningun pronostico todavia — la primera fase cerrada
               aporta la cifra de la que pronosticar
    prohibido : convertirlo en tope (CON-009)
  }
  class "Tiempo de agente\n0:34:11" as T2 {
    decision : saber cuanto reloj consume la cadena de artefactos
               frente al tiempo de cola, sin sumarlos
  }
  class "Superficie de artefacto\n11 artefactos · 358 720 caracteres" as T3 {
    habilitada : medir la superficie viva que cada fase relee
    decision : es el coste dominante de este sistema; una superficie
               que crece sin cerrar fase es la senal de un hito atascado
  }
}

package "Reloj 2 — cola humana: dias de espera, nunca trabajo" {
  class "Espera del stakeholder\n2:33:12" as H1 {
    habilitada : dimensionar la unica puerta que este proyecto no controla
    decision : si la cola domina el reloj, el remedio es preguntar antes
               y en menos preguntas — nunca paralelizar agentes
    no_incluye : el gate de aprobacion de fin de iteracion, no medido
  }
  class "Invocaciones de agente\n17" as I1 {
    decision : distinguir el trabajo del agente del numero de llamadas;
               no es una medida de esfuerzo y no se usa como tal
  }
  class "Interacciones del stakeholder\n17" as I2 {
    decision : medir cuantas decisiones se le piden por iteracion;
               cada una es una cola y un riesgo de espera (R003)
  }
}

package "Lo que NO se mide aqui, y por que" {
  class "Velocidad por iteracion\nninguna" as NO1 {
    razon : el sistema no la registra y una fase aun no ha cerrado
  }
  class "Tasa de exito de prueba\nninguna" as NO2 {
    razon : cero ejecuciones de producto — una tasa sobre cero es una ausencia
  }
  class "Persona-semana · persona-dia\nninguna" as NO3 {
    razon : unidad que este sistema no produce; el tamano del trabajo no se escribe
  }
}

T1 -[hidden]- T2
T2 -[hidden]- T3
H1 -[hidden]- I1
I1 -[hidden]- I2

note bottom of H1
  Los dos relojes se reportan en paralelo y nunca se suman:
  2:33:12 es espera, 0:34:11 es trabajo. Sumarlos daria una
  cifra que no describe ni el coste ni la duracion.
end note
@enduml
```

| Medida | Valor en esta iteración | Reloj | Qué decisión habilita |
|---|---|---|---|
| Gasto de tokens | 21 797 839 | trabajo de agente | Registrar el gasto de una fase que no cierra. **No es un pronóstico**: la primera fase que cierre aportará la cifra de la que pronosticar, y CON-009 prohíbe que el equipo fije un tope |
| Tiempo de agente | 0:34:11 | trabajo de agente | Comparar el reloj de la cadena de artefactos con el de la cola humana, sin sumarlos |
| Espera del stakeholder | 2:33:12 | cola humana | Dimensionar la única puerta que el proyecto no controla. Excluye el gate de aprobación de fin de iteración, que no se ha medido |
| Artefactos persistidos | 11 | superficie | Medir la superficie viva que cada fase relee: es el coste dominante de este sistema, y su crecimiento sin cierre de fase es la señal de un hito atascado |
| Invocaciones de agente | 17 | trabajo de agente | Distinguir el trabajo del número de llamadas. No es una medida de esfuerzo y no se usa como tal |
| Interacciones del stakeholder | 17 | cola humana | Contar cuántas decisiones se le piden por iteración; cada una es una cola y una exposición a R003 |

**Lo que se lee de las dos cifras juntas.** La cola humana (2:33:12) supera con holgura el tiempo de agente (0:34:11) en esta iteración, y eso no es una anomalía: la puerta de sanción de hito es la única transición que abre la fase, y se ha cruzado dos veces sin concederse. La consecuencia para la planificación no es pedir más agentes ni más paralelismo —eso multiplicaría el gasto sin acortar la espera—: es reducir el número de veces que se le pide una decisión, llegando a la puerta con el ledger vacío de Major abiertos.

**Lo que no se reporta, y por qué.** No se reporta velocidad por iteración —el sistema no la registra y ninguna fase ha cerrado—, ni tasa de éxito de prueba —el esfuerzo de prueba de esta iteración no ejecutó nada del producto, y una tasa sobre cero ejecuciones es una ausencia, no un cero—, ni ningún tamaño de trabajo en persona-semana, persona-día o puntos: esa unidad no la produce este sistema, y el plan fino de esta iteración no lleva tamaño en ningún ítem.

## Use Cases and Scenarios Implemented
**Ningún caso de uso se ha implementado en esta iteración, y ningún escenario se ha ejecutado.** Inception no produce un ejecutable: su incremento es el baseline de requisitos, la lista de riesgos clasificada y la arquitectura candidata. Declarar implementado o verificado algo aquí sería declarar verificado lo que nadie ha ejecutado.

Lo que sí se movió en los casos de uso es su **confirmación contra la arquitectura**, y es trabajo de esta iteración: `Use-Case Model#F1` exige que el System Analyst confirme por escrito, caso por caso, que UC-001, UC-004, UC-008 y UC-009 siguen siendo ciertos contra el COMP-004 que el Software Architecture Document declara hoy —una única escritura por pulsación, sin registro de auditoría en la ruta de fichar—. Ninguno de los cuatro cambia su flujo, su precondición ni su postcondición: lo que se verifica es que la especificación escrita siga describiendo el componente que la realiza.

| Caso de uso | Origen | Especificado | Confirmado contra COMP-004 en esta iteración | Implementado |
|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Sí, desde It-1 | **Sí** — es una de las cuatro aristas en sospecha | No |
| UC-002 Leer Noticias | FR-004, FR-012 | No; se especifica en Elaboración | No aplica | No |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Sí, desde It-1 | No aplica: su arista es con COMP-003 | No |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | Sí, desde It-1 | **Sí** — es una de las cuatro aristas en sospecha | No |
| UC-005 Publicar Noticia | FR-005, FR-008 | No; se especifica en Elaboración | No aplica | No |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | No; se especifica en Elaboración | No aplica | No |
| UC-007 Despublicar Noticia | FR-007 | No; se especifica en Elaboración | No aplica | No |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | No; se especifica en Elaboración | **Sí** — es una de las cuatro aristas en sospecha | No |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Sí, desde It-1 | **Sí** — es una de las cuatro aristas en sospecha | No |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | No; se especifica en Elaboración | No aplica | No |

```plantuml
@startuml
title Estado de los diez casos de uso al cierre de Inception iteracion 2
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

package "Especificados y arquitectonicamente significativos" {
  class "UC-001 Fichar Entrada/Salida\nconfirmacion contra COMP-004 pendiente de la lente" as U1
  class "UC-003 Buscar Companeros\nsu arista es con COMP-003: sin sospecha" as U3
  class "UC-009 Corregir o Insertar\nconfirmacion contra COMP-004 pendiente de la lente" as U9
}

package "Especificado por tener dos escenarios" {
  class "UC-004 Consultar Fichajes\nconfirmacion contra COMP-004 pendiente de la lente" as U4
}

package "Identificados — se especifican en Elaboracion" {
  class "UC-002 Leer Noticias" as U2
  class "UC-005 Publicar Noticia" as U5
  class "UC-006 Editar Noticia y su Destacado" as U6
  class "UC-007 Despublicar Noticia" as U7
  class "UC-008 Exportar CSV\nconfirmacion contra COMP-004 pendiente de la lente" as U8
  class "UC-010 Asignar la Categoria" as U10
}

class "Ninguno implementado\nNingun escenario ejecutado" as NONE

U1 --> NONE
U3 --> NONE
U9 --> NONE
U4 --> NONE
U2 --> NONE
U5 --> NONE
U6 --> NONE
U7 --> NONE
U8 --> NONE
U10 --> NONE

note right of NONE
  Inception no entrega ejecutable. La columna
  «implementado» de esta iteracion es cero
  para los diez, y eso no es un defecto:
  es la forma del incremento de la fase.
end note

note bottom of U8
  UC-008 esta identificado y no especificado,
  y aun asi figura entre los cuatro cuya arista
  quedo en sospecha: la sospecha es sobre la
  traza, no sobre la especificacion. Se confirma
  la traza ahora y se especifica en Elaboracion.
end note
@enduml
```

**Por qué cuatro casos de uso aparecen en la columna de confirmación y seis no.** La corrección de `SAD#F4` cambió lo que COMP-004 hace, y COMP-004 es el componente que realiza esos cuatro. Los otros seis no dependen de él: UC-003 lo realiza COMP-003 y los de noticias COMP-005 con COMP-006 para el rastro. La sospecha es una propiedad de la arista, no del caso de uso: por eso UC-008, que todavía no está especificado, figura entre los cuatro y no entre los seis — lo que se confirma es que la arista siga siendo cierta, y eso se puede afirmar de un caso de uso identificado.

**Ningún caso de uso entra ni sale de la selección por causa de estos hallazgos.** La selección de Elaboration It-1 —UC-001, UC-003 y UC-009 por significación arquitectónica, con UC-004 especificado por sus dos escenarios— no cambia. Ninguno de los hallazgos de esta iteración toca un requisito, un flujo, una precondición ni una postcondición.
## Results Relative to Evaluation Criteria
Una línea por criterio de salida que el Iteration Plan de esta iteración declaró, cada una apuntando al artefacto o al resultado que la evidencia. Doce criterios: diez cumplidos, uno no cumplido y uno atendido sin sanción.

| # | Criterio de salida | Resultado | Evidencia |
|---|---|---|---|
| E1 | `SAD#F1` cerrado: la tabla de trazabilidad registra qué elemento realiza NFR-002 | **Cumplido** | Software Architecture Document, «Traceability»: NFR-002 con dos aristas `Derives` —COMP-001 y COMP-006— y la subsección que reparte las dos mitades entre el portal y el parque (CON-016, CON-017). La lente técnica lo verificó contra el texto persistido y lo cerró |
| E2 | `Use-Case Model#F1` cerrado: confirmación caso por caso de UC-001, UC-004, UC-008 y UC-009 contra COMP-004, con el grafo sin marca `SUSPECT` | **No cumplido** | El grafo de traza conserva la marca de sospecha sobre las cuatro aristas `Realizes` de COMP-004. La confirmación escrita no consta. Es el criterio que retiene el hito, y su dueño es el System Analyst |
| E3 | `Iteration Plan#F2` cerrado: el plan asigna ítem de trabajo al `Use-Case Model#F1` y un criterio que lo verifica, y ninguna afirmación describe como preservado lo alcanzado | **Cumplido en la parte de este rol** | Este Iteration Plan: el ítem 2 del plan fino nombra la confirmación caso por caso con su dueño; el criterio E2 la verifica; el objetivo O3 queda acotado a lo que ningún hallazgo alcanza y la fila del System Analyst del perfil de agentes ya no declara el baseline preservado. El cierre lo materializa la lente ManagementReviewer sobre el plan y no esta línea |
| E4 | `Iteration Plan#F1` cerrado: ninguna frase afirma el estado de un elemento cuyo registro pertenece a otro artefacto | **Cumplido en la parte de este rol** | Este Iteration Plan cita los hallazgos por identificador. La afirmación sobre el estado de `SAD#F1` y las dos apariciones del mismo patrón al final de la sección de Elaboration It-1 han sido sustituidas por la remisión al criterio de salida. El cierre lo materializa la lente Reviewer |
| E5 | `SAD#F2`, `SAD#F3` y `SAD#F4` corregidos | **Cumplido** | Los tres cerrados por la lente técnica: sin identificador de tres dígitos inventado, sin columna de iteración propuesta, y sin participante AUD en el diagrama de secuencia de UC-001, con la decisión en ADR-004 |
| E6 | El baseline que ningún hallazgo alcanza se preserva y sigue cubriendo los 12 requisitos: 10 UC, los 3 significativos y UC-004 especificados | **Cumplido** | Development Case, Vision, Supplementary Specification y Use-Case Model en pie; el Use-Case Model evoluciona en la confirmación de traza y no en la especificación, que es lo que el criterio protege |
| E7 | Los riesgos siguen identificados y clasificados; R001 y R002 conservan identificador y magnitud; toda aceptación Significant consta con la concesión del stakeholder | **Cumplido** | Risk List: ocho riesgos con la banda de su producto P × I, R001 9 y R002 6 con sus valores declarados intactos, y la concesión literal de STK-001 con su condición. Ambas lentes de revisión lo verificaron por separado |
| E8 | Roadmap de siete iteraciones con las revisiones de hito y sus criterios; cada AC con iteración asignada | **Cumplido** | Este Iteration Plan: cuatro hitos con criterios propios y AC-001 a AC-005 cada uno con su iteración y su evidencia |
| E9 | Existe entorno de build en la CI del proveedor SCM y está en verde | **Cumplido** | CI del proyecto: `.github/workflows/ci.yml`, run 47107336896, success, rama `main`, commit `fb84eae` |
| E10 | Existen las estrategias de ramas y de despliegue, y el ledger de Change Request está abierto | **Cumplido** | `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md` y Change Request; el ledger no tiene ninguna Change Request abierta, lo que coincide con el tracker |
| E11 | Ningún riesgo cerrado por decisión del equipo; ningún ítem del plan declara tamaño en una unidad que este sistema no mide | **Cumplido** | Risk List: ninguna banda elegida y ninguna aceptación Significant sin la concesión de STK-001. Este Iteration Plan: ningún ítem lleva tamaño, y el «1 day» de los diagramas está declarado como unidad de trazado del motor |
| E12 | La sanción de avance se ha vuelto a solicitar y el veredicto consta como del ReviewCoordinator | **Atendido, sin sanción** | El Management Reviewer la solicitó y el stakeholder respondió que no: no se avanza hasta corregir los Major. El veredicto del ReviewCoordinator es «LCO: iteración requerida» |

```plantuml
@startuml
title Resultado de los doce criterios de salida de la iteracion (Inception, iteracion 2)
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "CUMPLIDOS — 10" as OK {
  E1 traza de NFR-002 en el SAD
  E3 item de trabajo y criterio en este plan
  E4 citas de identificador sin afirmar estado
  E5 SAD#F2 F3 F4 corregidos
  E6 baseline preservado en lo no alcanzado
  E7 riesgos clasificados · R001 y R002 intactos
  E8 roadmap de siete iteraciones con hitos
  E9 CI en verde sobre main
  E10 estrategias y ledger de Change Request
  E11 sin riesgo cerrado por el equipo · sin tamano
}

class "NO CUMPLIDO — 1" as FAIL {
  E2 el grafo de traza conserva la marca SUSPECT
  sobre las cuatro aristas Realizes de COMP-004
  la confirmacion caso por caso no consta escrita
}

class "ATENDIDO SIN SANCION — 1" as SANCTION {
  E12 la sancion se volvio a solicitar
  el stakeholder respondio NO
  el veredicto de hito es del ReviewCoordinator
}

class "Consecuencia sobre el hito" as HIT {
  un criterio no cumplido impide declarar
  cumplidos los doce
  el hito no se sanciona — iteracion requerida
}

OK --> HIT
FAIL --> HIT
SANCTION --> HIT

note bottom of FAIL
  El criterio no depende de este rol: su dueno
  es el System Analyst y su cierre lo materializa
  la lente que emitio el hallazgo, sobre el grafo
  y no sobre una frase del modelo.
end note

note bottom of SANCTION
  La sancion no es un objetivo que el equipo pueda
  cumplir: se solicita y se concede o se niega.
  Negada dos veces, el remedio es otra iteracion,
  nunca alcance recortado.
end note
@enduml
```

**Un criterio no cumplido impide declarar cumplidos los doce, y la causa es de un solo rol.** De los doce, diez están cumplidos y verificados contra el contenido persistido, uno —E2— no lo está porque el grafo de traza conserva la marca de sospecha, y uno —E12— se atendió en su solicitud sin obtener la sanción. Los tres criterios que dependen de este rol —E3, E4 y E11— tienen su corrección aplicada; su cierre formal pertenece a las lentes que emitieron los hallazgos y esta tabla no lo sustituye.

**Lo que esta iteración sí entrega, y no es poco.** El baseline llega a la re-sanción con cuatro de los seis hallazgos de apertura cerrados, con la disciplina de prueba nombrando por componente el objeto de prueba de los 15 requisitos declarados, y con la CI en verde. Lo que falta es un defecto de lectura con dueño nombrado y remedio escrito: confirmar cuatro especificaciones contra un componente cuya descripción cambió. Ninguna decisión de alcance, presupuesto, seguridad, frontera de integración ni residencia de datos queda pendiente de una respuesta del stakeholder.
## Test Results
**Nada del producto se ha ejecutado en esta iteración.** Inception no entrega un ejecutable, esta iteración corrige documentos y la misión de evaluación no pedía ejecución. Ningún caso de uso está implementado, ningún escenario de AC-001 a AC-005 se ha ejecutado y NFR-001 no se ha medido. Declarar lo contrario sería declarar verificado lo que nadie ha ejecutado.

Lo que sí existe como evidencia de ejecución es la CI del proyecto: `.github/workflows/ci.yml`, run 47107336896, estado success sobre la rama `main`, commit `fb84eae`. Esa ejecución compila el árbol completo de `src/` y `tests/`. Su paso «Pruebas» busca proyectos de prueba bajo `tests/` y, mientras no encuentre ninguno, sale por la rama que no ejecuta prueba alguna; ningún trabajo de esta iteración añade proyectos de prueba, y el arnés entra con la selección de paquetes de Elaboration.

```plantuml
@startuml
title Lo ejecutado y lo no ejecutado en esta iteracion — y la diferencia entre una ausencia y un cero (Inception, iteracion 2)
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

package "Ejecutado — evidencia observada" {
  class "CI del proyecto\nrun 47107336896 · success · main · fb84eae" as CI {
    que_prueba : que el arbol de src y tests compila
    que_no_prueba : el trabajo «Pruebas» sale por la rama
                   que no ejecuta prueba alguna mientras
                   tests no tenga proyecto
  }
}

package "No ejecutado — y por que no es un cero" {
  class "Escenarios de AC-001 a AC-005\nninguno ejecutado" as AC {
    razon : no hay ejecutable — Inception no entrega producto
    lectura : una tasa sobre cero ejecuciones es una ausencia
  }
  class "NFR-001 · umbrales de 3 s y 1 s\nno medidos" as NFR {
    razon : no hay pantalla que medir
    lectura : ningun umbral declarado se declara cumplido
  }
  class "Registro de defectos del SCM\nvacio" as DEF {
    razon : cero ejecuciones, cero ocasiones de observar desviacion
    lectura : mide la ausencia de pruebas, no la de defectos
  }
}

package "Lo que el esfuerzo de prueba si produjo" {
  class "Objeto de prueba de los 15 requisitos\ndeclarados: 12 FR y 3 NFR" as OBJ {
    resultado : 14 completos · NFR-002 parcial en su mitad del portal
    limite : BG-001 fuera del esfuerzo — sin linea base declarada
  }
  class "Cuatro reglas de estrategia\ncada una derivada de una restriccion o un riesgo" as STR {
    ejemplos : sustitutos (CON-014) · tres escenarios obligatorios
               regresion acumulativa · la prueba no posee la calidad
  }
}

CI --> DEF
AC --> DEF
NFR --> DEF
OBJ --> STR

note bottom of DEF
  Un registro vacio sobre cero ejecuciones no es
  buena noticia y no se presenta como tal.
end note

note bottom of OBJ
  Es la aportacion real de la iteracion a la prueba:
  el baseline ya dice contra que elemento se ejecuta
  cada requisito, no solo que es verificable.
end note
@enduml
```

| Qué | Estado en esta iteración | Lectura correcta |
|---|---|---|
| CI del proyecto | Verde: run 47107336896, success, `main`, commit `fb84eae` | El árbol compila. No es evidencia de que el producto funcione: no hay producto |
| Escenarios de AC-001 a AC-005 | Ninguno ejecutado | Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia |
| NFR-001 — 3 s de carga y 1 s de fichaje | No medido | Ningún umbral declarado se declara cumplido en Inception |
| Registro de defectos del SCM | Vacío | Mide la ausencia de pruebas, no la ausencia de defectos |
| Objeto de prueba de los 15 requisitos declarados | 14 completos; NFR-002 parcial, con la ventana L-V 7:00–19:00 atribuida al parque (CON-016) | Es la aportación real de la iteración a la prueba: cada requisito tiene el elemento que responde por él, no solo la declaración de que es verificable |
| BG-001, BG-002, BG-003 | Fuera del esfuerzo de prueba | BG-001 no tiene línea base declarada; BG-002 y BG-003 se observan en producción a lo largo del tiempo |

**Los seis hallazgos que la revisión de hito registró no son defectos de este esfuerzo de prueba.** Son defectos de contenido de los documentos que los contienen, tienen dueño distinto y se cierran en el ledger de hallazgos. Ninguno se registró contra el Test Evaluation Summary, y este documento no mantiene un recuento paralelo de ningún registro del SCM.

**La consecuencia para la planificación de Elaboration It-1 es concreta y no es una cifra.** El arnés —emisor OIDC de prueba, directorio de prueba con huecos de puesto y extensión, y un proyecto de prueba que la CI ejecute— es la entrada de la primera ejecución, y sin él la prueba se declara bloqueada y se escala. Ninguna de las tres piezas está hoy en pie y ninguna es un bloqueo de este hito: el incremento de esta iteración es el baseline corregido, no un ejecutable.
## External Changes
**Cambios externos al equipo que afectan a la planificación.** Ninguno de ellos es una decisión de alcance: el alcance declarado no se ha tocado en esta iteración, y ningún hallazgo del hito abre una Change Request.

| Qué cambió | Quién lo decidió | Efecto sobre el plan |
|---|---|---|
| La sanción de avance se denegó por segunda vez, con la orden de no avanzar hasta corregir los hallazgos Major y de cerrar los Minor si se puede tras corregirlos | Stakeholder (STK-001), preguntado por el Management Reviewer | El rework pendiente es el trabajo del hito y no se abre Elaboration It-1 hasta que la sanción se conceda. La orden se registra como del stakeholder y no se reclasifica |
| El veredicto de hito es «LCO: iteración requerida», con 0 Critical y 2 Major abiertos | ReviewCoordinator | El remedio ante el retraso es otra iteración de la misma fase, nunca alcance recortado. Ninguno de los dos Major exige una decisión reservada al stakeholder, así que no se escala como duda consecuente |
| El esfuerzo de prueba pasó de evaluar «verificable sí o no» a nombrar el elemento del baseline que responde por cada requisito | Test Manager, dentro de la misión de evaluación de esta iteración | Habilita la ejecución de Elaboration It-1 sin heredar quince declaraciones de verificabilidad sin objeto. No crea trabajo para este rol |
| La corrección de `SAD#F4` retiró la escritura de auditoría de la ruta de fichar y dejó cuatro aristas de traza en sospecha | Software Architect, ejecutando `SAD#F4` | Es la causa de `Use-Case Model#F1`. Un rework que cierra un defecto puede abrir el siguiente; el ledger lo capturó en la misma iteración y por eso el plan de esta iteración le asigna dueño y criterio |

**Lo que no ha cambiado y conviene dejar escrito.** El alcance y los objetivos declarados quedaron confirmados en la iteración 1 y esta revisión no los ha reabierto; FR-011 y FR-012 quedaron confirmados como requisitos del stakeholder en esa misma respuesta y ya no llevan marca de derivación. No hay presupuesto de tokens declarado y CON-009 prohíbe al equipo fijar uno. La validación contra los sistemas reales (CON-015) sigue siendo de Infraestructura con RRHH, antes del cierre de Elaboration, y no se planifica como trabajo del equipo.

**Ninguna marca abierta desde este rol.** La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request. Ningún `[SCOPE_QUESTION]`, ningún `[DERIVED]` y ningún `[ASSUMPTION]` sobre alcance, presupuesto, seguridad, frontera de integración o residencia de datos queda pendiente en los artefactos de este rol.
## Rework Required
Los seis hallazgos abiertos del hito, con su dueño y la condición verificable que cierra cada uno. Dos Major y cuatro Minor, ninguno Critical. Los cuatro Minor entran en el rework de esta fase en lugar de viajar a Elaboration porque el stakeholder lo ordenó, y se registran por tanto como trabajo de ahora y no de después.

```plantuml
@startuml
title Rework requerido y ajustes para la iteracion siguiente — dueno, criterio y condicion de cierre
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold

class "Software Architect\n4 hallazgos, un solo turno" as SA {
  SAD_F1 : Major trace-gap — NFR-002 sin elemento que lo realice
  SAD_F2 : Minor contained-defect — COMP-303 inventado
  SAD_F3 : Minor contained-defect — iteracion propuesta contra el plan
  SAD_F4 : Minor contained-defect — auditoria por fichaje que NFR-003 no pide
}

class "Project Manager\neste mismo turno" as PM {
  IP_F1 : Major consumed-defect — el plan promete una mitigacion de R003 que el Risk List declara inexistente
  RL_F1 : Minor contained-defect — la escala se cita a una seccion del DC que no existe
}

class "Condicion de cierre — la pone la lente que lo emitio" as CLOSE {
  quien_cierra : Reviewer para los 4 del SAD; ManagementReviewer para los 2 de gestion
  como : resolve_artifact_finding sobre el ledger
  que_no_cierra : una correccion anunciada en prosa
  cuando : en la re-revision de esta fase, antes de re-someter la sancion
}

class "Ajustes que esta iteracion fuerza en la siguiente" as NEXT {
  ajuste_1 : la re-sancion es la unica transicion que abre Elaboration
  ajuste_2 : la Iteration Plan de Elaboration It-1 distingue «ejercido» de «retirado»
  ajuste_3 : Elaboration It-1 no se abre hasta que SAD#F1 tenga la arista a la vista
  ajuste_4 : el rework no consume iteracion nueva — cabe en el turno de esta fase
}

SA --> CLOSE
PM --> CLOSE
CLOSE --> NEXT

note right of PM
  Los dos hallazgos de gestion son de lectura del propio documento.
  Ninguno toca alcance, presupuesto ni frontera de integracion.
end note

note bottom of NEXT
  No se anade un rol, no se recorta alcance y no se abre
  un Change Request: los seis son correccion de contenido
  dentro del alcance ya declarado. El stakeholder lo ordeno
  y su orden se registra como suya, no como recomendacion.
end note
@enduml
```

| Clave | Sev. | Artefacto | Dueño del rework | Qué se requiere | Qué lo cierra |
|---|---|---|---|---|---|
| `SAD#F1` | Major | Software Architecture Document | Software Architect | Registrar en la tabla de traza qué elemento realiza la mitad del portal de NFR-002, o declarar con fila y nota que la ventana L-V 7:00–19:00 es del parque (CON-016) y no de un componente, coincidiendo con lo que la sección «Quality» ya afirma | La arista existe en el grafo de traza para NFR-002, o la fila con su nota está escrita. Lo verifica la lente Reviewer y lo materializa la misma lente |
| `Iteration Plan#F1` | Major | Iteration Plan | Project Manager | Distinguir «ejercido» de «retirado» en la descripción de Elaboration It-1: R001 se ejerce contra el directorio sustituto; R004 y R005 se confrontan por escenario de prueba con causa aceptada; R003 no tiene mitigación del lado del equipo. La selección de UC-001, UC-003 y UC-009 no cambia | El plan afirma del riesgo lo mismo que el Risk List. Lo verifica la lente ManagementReviewer |
| `SAD#F2` | Minor | Software Architecture Document | Software Architect | Sustituir «COMP-303» por «COMP-003» y barrer el documento por el mismo patrón de tres dígitos | El identificador inventado no aparece en el documento |
| `SAD#F3` | Minor | Software Architecture Document | Software Architect | Quitar o alinear con el Iteration Plan la columna «Iteración propuesta», conservando el orden por significación arquitectónica | El SAD y el Iteration Plan dicen lo mismo sobre UC-004 y UC-010 |
| `SAD#F4` | Minor | Software Architecture Document | Software Architect | Quitar la escritura de auditoría por fichaje normal del diagrama de secuencia de UC-001, o justificarla como decisión declarada con su efecto sobre SS-P-02 | El diagrama no manda trabajo que NFR-003 no exige, o la decisión consta con su efecto |
| `Risk List#F1` | Minor | Risk List | Project Manager | Sustituir la cita a una sección del Development Case que no existe por la fuente real de la escala. Ninguna banda ni valor numérico cambia | La escala tiene una fuente localizable que un auditor puede abrir |

### Orden de ejecución

Los cuatro hallazgos del Software Architecture Document tienen el mismo dueño y el mismo documento: se corrigen en un solo turno, porque separarlos multiplica el coste de relectura sin añadir nada. Los dos del Project Manager se corrigen en paralelo con ellos. `SAD#F3` e `Iteration Plan#F1` son la misma clase de defecto sobre dos artefactos —dos documentos del mismo baseline afirmando cosas distintas sobre el mismo elemento— así que se corrigen por sus dos dueños y se verifican juntos: si solo se corrige uno, el baseline sigue en desacuerdo consigo mismo.

### Ajustes que esta iteración impone a la siguiente

1. **La re-sanción es la única transición que abre Elaboration.** No es un trámite: el veredicto de hito es «iteración requerida» y ninguna otra secuencia es válida.
2. **El rework no consume una iteración nueva.** Cabe en el turno de esta misma fase, porque los seis hallazgos son lectura de los propios documentos y ninguno exige decidir nada nuevo.
3. **Elaboration It-1 no se abre hasta que `SAD#F1` tenga la arista a la vista.** Construir sobre una tabla de traza a la que le falta un requisito declarado es construir sobre una promesa.
4. **Ningún ajuste recorta ni aplaza alcance declarado.** No se añade un rol, no se recorta alcance, no se abre un Change Request y no se fija ningún tope de gasto: CON-009 lo prohíbe y la condición de la aceptación de riesgos de STK-001 lo exige. Si el proyecto se retrasa, el recurso es otra iteración.

### Estado de los dos hallazgos de gestión

Los dos hallazgos cuyo dueño es este rol tienen su corrección aplicada en el artefacto, y eso no los cierra: el cierre lo materializa la lente que los emitió con `resolve_artifact_finding` sobre el ledger, y ninguna frase escrita aquí sustituye esa llamada.

| Clave | Corrección aplicada dónde | Qué la verifica | Quién la cierra |
|---|---|---|---|
| `Iteration Plan#F1` | «Plan and Milestones», bloque de Elaboration It-1: los cuatro riesgos Significant constan con lo que la iteración hace y con lo que no hace, R003 declarado sin mitigación del lado del equipo, R004 y R005 como escenario de prueba con causa aceptada | Que el plan afirme del riesgo lo mismo que el Risk List | Lente ManagementReviewer |
| `Risk List#F1` | «Risk Classification»: la escala se atribuye a la escala de magnitud de la línea base IARI, fuente localizable | Que la escala tenga fuente que un auditor pueda abrir | Lente ManagementReviewer |

Las cuatro del Software Architecture Document siguen sin corrección aplicada al cierre de este documento y son del Software Architect.

