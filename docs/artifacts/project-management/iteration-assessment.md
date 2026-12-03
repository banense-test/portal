## Document Control
- **Phase:** Inception
- **Status:** Registro de cierre de Inception iteración 4 — emitido con el veredicto de hito ya dictado
- **Milestone Target:** LCO — cumplido a juicio del ReviewCoordinator; el veredicto es suyo y este documento lo registra, no lo emite

## Iteration Objectives Reached
Cuatro objetivos fija la fase. Se evalúan contra lo que la revisión de hito encontró y contra lo que el esfuerzo de prueba declaró, no contra la existencia de los artefactos: un artefacto que existe y no se sostiene no cumple su objetivo.

```plantuml
@startuml
title Objetivos de la fase Inception y su veredicto al cerrar la iteracion 4
hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

class "OF-1 Definir el alcance del proyecto" as G1 {
  veredicto : CUMPLIDO
  evidencia : Vision, Use-Case Model, Supplementary Specification
  alcance : 12 FR refinados en 10 UC, sin una linea movida en cuatro iteraciones
}

class "OF-2 Identificar los riesgos criticos" as G2 {
  veredicto : CUMPLIDO
  evidencia : Risk List
  magnitud : las 8 bandas son el producto P x I, recalculado una a una
}

class "OF-3 Adaptar el proceso de desarrollo" as G3 {
  veredicto : CUMPLIDO
  evidencia : Development Case
  tailoring : solo deltas, 6 OPTIONAL evaluados uno a uno, ninguno disparado
}

class "OF-4 Establecer la viabilidad" as G4 {
  veredicto : CUMPLIDO
  evidencia : Software Architecture Document, CI en verde, sustitutos declarados
  criterio_4 : un solo roadmap y un solo plan fino, con una sola numeracion
  criterio_5 : ninguna tabla de resumen contradice la decision que resume
}

class "Veredicto del ReviewCoordinator" as RC {
  veredicto : LCO - no se requiere otra iteracion
  criterios_de_salida : 5 de 5
  hallazgos_que_retienen_la_puerta : ninguno
  sancion_del_stakeholder : concedida sobre esta evidencia
}

G1 --> RC
G2 --> RC
G3 --> RC
G4 --> RC

note bottom of RC
  El veredicto y la sancion no los emite este documento:
  los registra. La evaluacion de los cuatro objetivos es
  de este documento y se hace sobre ese veredicto.
end note

note bottom of G4
  La fase necesito cuatro iteraciones para este objetivo.
  Lo que faltaba no era alcance, arquitectura ni riesgo:
  eran dos correcciones de lectura sobre documentos que
  se leen enteros.
end note
@enduml
```

| Objetivo de la fase | Veredicto | Qué lo sostiene | Qué lo limitó hasta esta iteración |
|---|---|---|---|
| OF-1 Definir el alcance del proyecto | **Cumplido** | Los 12 FR declarados refinados en 10 UC; la Vision reproduce las exclusiones declaradas sin añadir ni recuperar ninguna; FR-011 y FR-012 confirmados por el stakeholder y sin marca de derivación. Ninguna de las dieciséis claves del ledger del hito tocó un requisito, una exclusión ni una restricción | El alcance nunca fue el problema: cero líneas movidas en cuatro iteraciones |
| OF-2 Identificar los riesgos críticos | **Cumplido** | Ocho riesgos con la banda de su producto P × I —R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6—, ninguna magnitud elegida; R001 y R002 con el identificador y la magnitud declarados intactos; los cuatro Significant con la concesión por adelantado de STK-001, su condición y su cita; cero riesgos de disponibilidad, configuración o propiedad de Keycloak y AD (CON-016) | `Risk List#F2` fue un defecto de lectura de una justificación: ninguna banda, umbral ni magnitud cambió al corregirlo |
| OF-3 Adaptar el proceso de desarrollo | **Cumplido** | Development Case que declara solo deltas, sin reasignar propiedad ni omitir CORE; los seis disparadores OPTIONAL evaluados uno a uno contra su condición, ninguno disparado; `business-process-led = false` y `real-time-system = false` fundados en hechos del alcance; el compromiso de reevaluar el disparador de Glossary al abrir Elaboration queda escrito en el propio documento | `Development Case#F1` fue un Info que no pedía rework |
| OF-4 Establecer la viabilidad | **Cumplido en esta iteración** | La arquitectura candidata sostiene los cinco criterios de salida LCO: un solo roadmap —nueve iteraciones— y un solo plan fino, con una única numeración de ítems compartida por diagrama y tabla (criterio 4); la ruta de fichar escribe una sola vez conforme a ADR-004 y ninguna tabla de resumen del SAD contradice la decisión que resume (criterio 5); cobertura de traza del 100 % desde el nivel Business, sin arista con marca de sospecha; CI del proyecto en verde. El proyecto se construye y prueba contra sustitutos que el equipo controla (CON-014), de modo que no depende de los dos sistemas que no opera | Dos criterios de salida no se cumplían al cerrar la iteración 3 —dos roadmaps vigentes y la tabla «Size and Performance» del SAD contra ADR-004—. Se corrigieron en esta iteración y la lente que los emitió los cerró releyendo el contenido persistido |

**Por qué OF-4 se cumple ahora y no se cumplía antes.** La viabilidad del proyecto nunca estuvo en duda: las tres lentes la emitieron en positivo en las tres iteraciones anteriores. Lo que la revisión alcanzaba era el baseline que la sometía, y el baseline llevaba dos contradicciones internas en el mismo documento que las contenía. Lo que faltaba no era alcance, ni arquitectura, ni riesgo, ni presupuesto: eran dos correcciones de lectura con dueño nombrado y remedio escrito, y ambas están hechas sobre el contenido persistido y verificadas por la lente que las emitió.

**El veredicto, y la autoridad que lo emite.** El ReviewCoordinator dictamina «LCO: no se requiere otra iteración», con los cinco criterios de salida cumplidos, 0 Critical y 0 Major abiertos, y dos Minor de lectura de documentos que no retienen la puerta. El stakeholder sancionó avanzar hacia Elaboration sobre la evidencia de esta iteración, con los dos Minor enunciados dentro de la pregunta. Este documento registra ambos actos; no los realiza y no declara cerrado ningún hito.

## Adherence to Plan
### Lo planificado frente a lo ocurrido

Los once ítems de trabajo del plan fino de Inception It-4 se ejecutaron, y los once produjeron lo que el plan decía. Ninguno de los dos ítems que este rol se asignó a sí mismo produjo esta vez el defecto contrario al que afirmaba: el documento quedó con una sola sección de roadmap y una sola de plan fino —nueve iteraciones e It-4— con una única numeración de ítems que el diagrama de Gantt y la tabla comparten literalmente, y la cabecera de objetivos se escribió contra el ledger de la revisión que sometía el plan, no contra el de la anterior.

```plantuml
@startuml
title Adherencia al plan — los once items de Inception iteracion 4 y su resultado
hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Ejecutado como se planifico — 9 items, sin defecto pedido" {
  class "03 Development Case\nProcess Engineer" as I3
  class "04 Vision, Use-Case Model y Supplementary Spec.\nSystem Analyst" as I4
  class "06 Entorno de build\nIntegrator" as I6
  class "07 Test Evaluation Summary\nTest Manager" as I7
  class "08 Estrategia de despliegue\nDeployment Manager" as I8
  class "09 Estrategia de ramas\nConfiguration Manager" as I9
  class "10 Change Request\nChange Control Manager" as I10
}

package "Ejecutado y verificado — el defecto que atendia se cerro" {
  class "01 Project Manager\nun solo roadmap, un solo plan fino, una numeracion\ncierra Iteration Plan F2 de la lente tecnica" as I1
  class "02 Project Manager\ncabecera contra el ledger de esta revision\ncierra Iteration Plan F2 de la lente de gestion" as I2
  class "01 bis Risk List\nla escala no reproduce el total de iteraciones\ncierra Risk List F2" as I1B
  class "05 Software Architect\nfila de fichar conforme a ADR-004 y barrido de tablas\ncierra SAD F5" as I5
}

package "Puerta y desviacion" {
  class "11 Revision de hito LCO - cuarta solicitud" as I11 {
    planificado : veredicto y cuarta solicitud de sancion
    ocurrido : GO - 5 de 5 criterios, 0 Critical, 0 Major, 2 Minor
    sancion : CONCEDIDA
  }
}

class "Producido y no planificado — 1" as IA {
  naturaleza : esta Iteration Assessment
  condicion : el veredicto de hito ya esta dictado
  alcance : no abre trabajo nuevo ni recorta el declarado
}

class "Dos defectos nuevos, ambos Minor" as NEW {
  defecto_1 : SAD F1 de la lente de gestion - recuento de rutas auditadas
  defecto_2 : Test Evaluation Summary F2 de la lente tecnica - recuento del ledger
  efecto : ninguno sobre criterio de salida; ambos con dueno y remedio escritos
}

I1 --> I11
I2 --> I11
I3 --> I11
I4 --> I11
I5 --> I11
I6 --> I11
I7 --> I11
I8 --> I11
I9 --> I11
I10 --> I11
I11 --> IA
I11 --> NEW

note right of I5
  El barrido de las tablas de resumen era la mitad del item:
  corregir una celda y dejar el resto era repetir el defecto
  en otro sitio. Se barrieron, y el barrido dejo a la vista
  un recuento equivocado que la lente de gestion registro
  como Minor nuevo sobre la misma tabla.
end note

note bottom of NEW
  Que una pasada de correccion produzca defectos vecinos
  es el hecho de esta fase, no una sorpresa: es la razon
  por la que Inception necesito cuatro iteraciones para
  el mismo objetivo. Ninguno de los dos nuevos toca alcance.
end note
@enduml
```

| # | Ítem planificado | Veredicto | Evidencia |
|---|---|---|---|
| 1 | Un solo roadmap y un solo plan fino, una sola numeración; la escala del Risk List sin cifra de iteraciones | **Cumplido** | El plan contiene una única sección «Roadmap grueso» —nueve iteraciones— y una única «Iteración en curso — Inception iteración 4», con once ítems numerados 01 a 11 que el Gantt y la tabla comparten. No queda el roadmap de siete ni el de ocho, ni el plan fino de It-2 ni el de It-3. `Iteration Plan#F2` de la lente técnica y `Risk List#F2` cerrados por su lente |
| 2 | Cabecera de objetivos contra el ledger de esta revisión, y preservación enunciada como criterio | **Cumplido** | La tabla de cabecera nombra seis claves con su ítem y su criterio de salida; O2 enuncia el objetivo de no apoyar la preservación en el registro y E4 lo convierte en propiedad verificable. `Iteration Plan#F2` de la lente de gestión cerrado por su lente |
| 3 | Development Case en vigor | **Cumplido** | Solo deltas; seis OPTIONAL evaluados; sin delta pedido. `Development Case#F1` cerrado con su evento de resolución |
| 4 | Baseline de requisitos sostenido sin reescritura | **Cumplido** | Vision, Use-Case Model y Supplementary Specification en pie, cubriendo los 12 FR; ninguna lente registra defecto sobre ellos |
| 5 | Fila de fichar conforme a ADR-004 y barrido de las tablas de resumen | **Cumplido** | La celda «Operación de fichar» de «Size and Performance» describe una sola escritura con el índice único que resuelve el reintento sin segunda pasada; la fila Rendimiento de «Quality», la de atomicidad y el párrafo siguiente dicen lo mismo. `SAD#F5` cerrado por la lente técnica. El barrido dejó a la vista un recuento equivocado en otra celda, registrado como Minor y corregible sin reabrir el hito |
| 6 | Entorno de build sostenido y en verde | **Cumplido** | CI del proyecto, `.github/workflows/ci.yml`, run 47153986755, `success`, rama `main`, commit `a7ea815c`, concluido 2026-12-03T16:44:06Z. Comprobado con `scm_get_build_status` en el cierre de esta iteración |
| 7 | Test Evaluation Summary con anclaje vigente y cita de CI no vencida | **Cumplido** | El criterio de entrada se ancla en la propiedad del componente y en la decisión que la fija —ADR-004, `SS-F-08`— y remite a la CI del proyecto sin fijar el identificador de una ejecución. `Test Evaluation Summary#F1` cerrado; se registra un Minor nuevo sobre la misma sección, sin efecto sobre ningún criterio de entrada |
| 8 | Estrategia de despliegue sostenida | **Cumplido** | `docs/DEPLOYMENT_STRATEGY.md` existe y sostiene la topología declarada; Keycloak no aparece como nodo en la nube que el equipo instale (CON-005) |
| 9 | Estrategia de ramas sostenida | **Cumplido** | `docs/BRANCHING_STRATEGY.md`; cero pull requests abiertos |
| 10 | Gestión de Change Request | **Cumplido** | Ledger sin ninguna Change Request abierta; la ausencia es la correcta, porque los defectos de esta fase son corrección de contenido sobre artefactos sin etiquetar |
| 11 | Revisión de hito LCO — cuarta solicitud de sanción | **Cumplido, con sanción concedida** | Veredicto «LCO: no se requiere otra iteración», 5 de 5 criterios, 0 Critical y 0 Major; el stakeholder concedió la sanción de avance con los dos Minor enunciados en la pregunta |

### Las varianzas de esta iteración, con su causa y el ajuste que fuerzan

Una varianza registrada sin su corrección queda abierta para los revisores de la iteración siguiente. Se escriben juntas, y cada una nombra el ajuste que ya está aplicado en el plan de Elaboration It-1.

| # | Lo que el plan decía | Lo que ocurrió | Causa raíz | Ajuste que fuerza en Elaboration It-1 |
|---|---|---|---|---|
| V1 | El ítem 5 corrige una celda y barre las tablas de resumen contra la decisión que cada una resume | El barrido corrigió la contradicción de ADR-004 y **produjo por su cuenta** un recuento equivocado en la fila de atomicidad: seis rutas auditadas donde `NFR-003` nombra cinco. La lente de gestión lo registró como `SAD#F1`, Minor | Reescribir una tabla dentro de un documento que se lee entero mueve el defecto de sitio: la celda corregida quedó bien y la vecina quedó peor. Es el mismo mecanismo que en las tres iteraciones anteriores | La corrección entra como primer ítem de rework de Elaboration It-1, antes de que el Designer dimensione la cobertura de rastro sobre un recuento equivocado. **Ajuste de práctica del rol:** un barrido no se declara terminado por haber recorrido las tablas, sino por contrastar cada celda que cuenta rutas o elementos contra el requisito que la sostiene. Aplicado ya en la comprobación de esta iteración |
| V2 | Corregir el plan no produce defectos nuevos, porque sus dos ítems se corrigen sobre su propia escritura antes de que nadie los consuma | Cierto para el plan: sus cuatro claves se cerraron y ninguna se re-registró. Falso para el informe de prueba, que en su corrección de `Test Evaluation Summary#F1` introdujo un recuento del ledger y un relato de su propia corrección: `Test Evaluation Summary#F2`, Minor | La corrección de un anclaje vencido se hizo añadiendo texto que cuenta el estado de un registro ajeno, que es la clase que el Development Case describe en su comprobación previa a persistir | Entra como segundo ítem de rework de Elaboration It-1. **Ajuste de práctica:** la comprobación previa a persistir del Development Case se aplica a toda sección que se reescriba, incluida la que se reescribe para corregir otra cosa |
| V3 | El plan no preveía una cuarta iteración de Inception cuando se escribió el de It-1 | La fase necesitó cuatro iteraciones para el mismo objetivo, y la cuarta la compró el cierre de dos Major de lectura | Cada ronda de corrección sobre documentos que se leen enteros produce defectos vecinos, y cada ronda exige su propia solicitud de sanción. La causa es de lectura, no de contenido: el alcance no se movió | El roadmap de nueve iteraciones —techo de la regla 6 ± 3— se sostiene y no se amplía. **Si Elaboration necesitara una tercera iteración por defectos vecinos y no por riesgo, el examen pasa a ser por qué el baseline no converge, no otra iteración indefinida.** El recurso ante el retraso sigue siendo otra iteración; nunca alcance recortado ni un tope de gasto |
| V4 | El plan asignaba a esta iteración el cierre de la fase | Cierra con la sanción concedida y dos Minor abiertos sobre dos artefactos del baseline | Los dos Minor son, por definición del proceso, defectos que se quedan dentro de su artefacto: no los consume ningún rol para construir y de ellos no depende ningún criterio de salida | Elaboration It-1 los corrige en el turno siguiente de su dueño, el SAD primero por orden de consumo. **Ninguno se corrige reabriendo el hito ni volviendo a sancionar la fase** |
| V5 | Las cifras de gasto de esta iteración no existían al escribir el plan, y el plan no pronosticó ninguna | El sistema midió la iteración: 13 728 122 tokens y 0:25:31.6 de trabajo de agente, y 1:28:01.4 de espera del stakeholder | CON-009 prohíbe fijar un tope y el plan no inventó una cifra; el sistema mide y reporta, y el plan no la convierte en velocidad | La fase Inception cierra con gasto medido, y desde ahora Elaboration puede pronosticarse desde una fase cerrada en lugar de desde una asunción. **El pronóstico se hace en el Iteration Plan de Elaboration It-1, no aquí**, y no fija ningún tope |

```plantuml
@startuml
title Varianza entre lo comprometido y lo ocurrido en Inception iteracion 4 — causa y ajuste
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

class "PLAN — once items, dos de ellos del Project Manager\nsobre su propio documento" as P {
  claves_atendidas : Iteration Plan F2 en sus dos lentes, SAD F5,
                     Test Evaluation Summary F1, Risk List F2, Development Case F1
  afirmado : corregir sobre la propia escritura, con barrido donde el defecto es una clase
  no_previsto : ningun defecto nuevo, porque los dos items del plan se
                corrigen antes de que nadie los consuma
}

class "HECHO — los cinco criterios de salida se cumplen\ny se registran dos defectos nuevos" as H {
  cerradas : las seis claves que el plan atendia, por su lente emisora
  nuevas : SAD F1 (lente de gestion, Minor), Test Evaluation Summary F2 (lente tecnica, Minor)
  veredicto : GO - 5 de 5, 0 Critical, 0 Major
  sancion : concedida
}

class "VARIACION" as V {
  clase : la prediccion de cero defectos nuevos fallo en dos de siete documentos tocados
  causa_raiz : reescribir una tabla o un anclaje dentro de un documento que se lee entero mueve el defecto de sitio
  efecto : dos Minor, ninguno sobre criterio de salida, ambos con dueno y remedio
}

class "AJUSTE QUE GOBIERNA Elaboration It-1" as A {
  regla_1 : un barrido termina contrastando cada celda que cuenta rutas o elementos
            contra el requisito que la sostiene, no por haber recorrido las tablas
  regla_2 : la comprobacion previa a persistir se aplica a toda seccion reescrita,
            incluida la que se reescribe para corregir otra cosa
  regla_3 : los dos Minor se corrigen en el turno de su dueno, el SAD primero por consumo
  limite : si una tercera iteracion de Elaboration viniera de defectos vecinos
           y no de riesgo, el examen es la convergencia del baseline
}

P --> V
H --> V
V --> A

note right of H
  Que la fase cierre con dos Minor abiertos no retrasa
  Elaboration: el Minor no retiene la puerta, y el
  stakeholder sanciono con los dos a la vista.
end note

note bottom of A
  Ningun ajuste recorta ni aplaza alcance declarado,
  que es la condicion de la aceptacion de riesgos de
  STK-001 y lo que CON-009 prohibe.
end note
@enduml
```

### Lo comprometido frente a lo ocurrido, objetivo por objetivo

| Objetivo del plan de It-4 | Comprometido | Ocurrido | Veredicto |
|---|---|---|---|
| O1 — corregir sobre su propia escritura los defectos que la revisión alcanza sobre el plan | Un solo roadmap, un solo plan fino, una sola numeración que diagrama y tabla comparten | Una única sección de roadmap —nueve iteraciones— y una única de plan fino —It-4—; once ítems numerados 01 a 11 compartidos por el Gantt y la tabla | **Cumplido** — `Iteration Plan#F2` de la lente técnica, cerrado |
| O2 — asignar ítem y criterio a toda clave del ledger y no apoyar en él ninguna declaración de preservación | Tabla de cabecera por clave contra el ledger vigente; preservación como criterio | Seis claves con ítem y criterio; O2 como objetivo y E4 como propiedad verificable | **Cumplido** — `Iteration Plan#F2` de la lente de gestión, cerrado |
| O3 — corregir la contradicción entre una tabla de resumen del SAD y la decisión que resume, y barrer las demás | Barrido de todas las tablas de resumen contra su decisión | La contradicción de ADR-004 está corregida y el barrido hecho; el barrido dejó a la vista un recuento equivocado en otra celda, registrado como Minor | **Cumplido, con rework remanente** — `SAD#F5` cerrado; `SAD#F1` (Minor) abierto con dueño |
| O4 — sostener build, ramas, despliegue y control de cambios sobre el baseline | CI en verde, las dos estrategias, el ledger de Change Request | CI en verde sobre `main`; `docs/BRANCHING_STRATEGY.md` y `docs/DEPLOYMENT_STRATEGY.md` en pie; cero pull requests abiertos; ledger de Change Request sin entradas abiertas | **Cumplido** |
| O5 — volver a someter la sanción de hito sobre la evidencia de esta iteración | Solicitud por el Management Reviewer; el veredicto lo emite el ReviewCoordinator | Solicitada y **concedida**; el veredicto es «LCO: no se requiere otra iteración» | **Cumplido, con sanción** |

### Los dos relojes medidos

```plantuml
@startuml
title Medido en Inception iteracion 3 — la cifra, su reloj y la decision que habilita
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

package "Reloj 1 — trabajo de agente: tokens y tiempo medido" {
  class "Gasto de tokens\n19 141 612" as T1 {
    decision : registrar el gasto de una fase que no cierra
    lectura : por debajo de las dos iteraciones anteriores
    prohibido : convertirlo en tope — CON-009
  }
  class "Tiempo de agente\n0:33:25" as T2 {
    decision : comparar la cadena de artefactos con la cola, sin sumarlas
  }
  class "Superficie de artefacto\n11 artefactos · 466 640 caracteres" as T3 {
    decision : es el coste dominante de este sistema;
               una superficie que crece sin cerrar fase es un hito atascado
    lectura : el Review Record paso de 34 000 a 127 000 caracteres en una iteracion
  }
}

package "Reloj 2 — cola humana: dias de espera, nunca trabajo" {
  class "Espera del stakeholder\n0:22:54" as H1 {
    decision : dimensionar la unica puerta que el proyecto no controla
    no_incluye : el gate de aprobacion de fin de iteracion, no medido
  }
  class "Interacciones del stakeholder\n18" as I1 {
    decision : cada decision pedida es una cola y una exposicion a R003
  }
  class "Invocaciones de agente\n17" as I2 {
    decision : distinguir el trabajo del numero de llamadas
  }
}

package "Lo que NO se mide aqui, y por que" {
  class "Velocidad por iteracion\nninguna" as NO1 {
    razon : el sistema no la registra y ninguna fase ha cerrado
  }
  class "Tasa de exito de prueba\nninguna" as NO2 {
    razon : cero ejecuciones de producto — una tasa sobre cero es una ausencia
  }
  class "Persona-semana · persona-dia\nninguna" as NO3 {
    razon : unidad que este sistema no produce
  }
}

T1 -[hidden]- T2
T2 -[hidden]- T3
H1 -[hidden]- I1
I1 -[hidden]- I2

note bottom of H1
  Los dos relojes se reportan en paralelo y nunca se suman:
  0:33:25 es trabajo y 0:22:54 es espera. Su suma no
  describe ni el coste ni la duracion.
end note

note bottom of T3
  Con la fase sin cerrar tras tres iteraciones, el crecimiento
  de la superficie de revision es la senal a vigilar: cada
  ronda relee mas y produce defectos vecinos.
end note
@enduml
```

| Medida | Valor medido | Reloj | Qué decisión habilita |
|---|---|---|---|
| Gasto de tokens | 19 141 612 | trabajo de agente | Registrar el gasto de una iteración de una fase que no cierra. **No es un pronóstico**: la primera fase que cierre aportará la cifra de la que pronosticar, y CON-009 prohíbe que el equipo fije un tope |
| Tiempo de agente | 0:33:25.1734525 | trabajo de agente | Comparar el reloj de la cadena de artefactos con el de la cola humana, sin sumarlos |
| Espera del stakeholder | 0:22:54.4550499 | cola humana | Dimensionar la única puerta que el proyecto no controla. Excluye el gate de aprobación de fin de iteración, que no se ha medido |
| Artefactos persistidos | 11 · 466 640 caracteres | superficie | Medir la superficie viva que cada fase relee: es el coste dominante de este sistema. El Review Record creció de 34 000 a 126 937 caracteres en una iteración |
| Invocaciones de agente | 17 | trabajo de agente | Distinguir el trabajo del número de llamadas. No es una medida de esfuerzo y no se usa como tal |
| Interacciones del stakeholder | 18 | cola humana | Contar cuántas decisiones se le piden por iteración; cada una es una cola y una exposición a R003 |

**Lo que se lee de las dos cifras juntas.** La espera del stakeholder y el trabajo de agente están ahora en el mismo orden de magnitud, y no es una anomalía: la puerta de sanción de hito es la única transición que abre la fase y se ha cruzado tres veces sin concederse. La consecuencia para la planificación no es añadir agentes ni paralelismo —eso multiplicaría el gasto sin acortar la espera—: es llegar a la puerta con el ledger sin Major abiertos.

**Lo que no se reporta, y por qué.** No se reporta velocidad por iteración —el sistema no la registra y ninguna fase ha cerrado—, ni tasa de éxito de prueba —el esfuerzo de prueba de esta iteración no ejecutó nada del producto, y una tasa sobre cero ejecuciones es una ausencia, no un cero—, ni ningún tamaño de trabajo en persona-semana, persona-día o puntos: esa unidad no la produce este sistema, y el plan fino de esta iteración no lleva tamaño en ningún ítem.

## Use Cases and Scenarios Implemented
**Ningún caso de uso se ha implementado en esta iteración, y ningún escenario se ha ejecutado.** Inception no produce un ejecutable: su incremento es el baseline de requisitos, la lista de riesgos clasificada y la arquitectura candidata. Declarar implementado o verificado algo aquí sería declarar verificado lo que nadie ha ejecutado.

Lo que sí se movió es la **coherencia de la arquitectura** contra los diez casos de uso que realiza: el barrido de las tablas de resumen del SAD dejó la ruta de fichar describiendo una sola escritura, que es lo que UC-001, UC-004 y UC-009 necesitan para especificarse en Elaboration sobre una decisión estable. Ningún caso de uso cambió su flujo, su precondición ni su postcondición en esta iteración, y ninguno se reespecificó.

| Caso de uso | Origen | Especificado | Traza hacia el componente que lo realiza | Implementado |
|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Sí, desde It-1 | COMP-004, arista sin marca de sospecha | No |
| UC-002 Leer Noticias | FR-004, FR-012 | No; se especifica en Elaboration It-1 | Sin marca de sospecha | No |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Sí, desde It-1 | Sin marca de sospecha; es caso significativo de Elaboration It-1 | No |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | Sí, desde It-1 | COMP-004, sin marca de sospecha | No |
| UC-005 Publicar Noticia | FR-005, FR-008 | No; se especifica en Elaboration It-1 | Sin marca de sospecha | No |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | No; se especifica en Elaboration It-1 | Sin marca de sospecha | No |
| UC-007 Despublicar Noticia | FR-007 | No; se especifica en Elaboration It-1 | Sin marca de sospecha | No |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | No; se especifica en Elaboration It-1 | COMP-004, sin marca de sospecha | No |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Sí, desde It-1 | COMP-004, sin marca de sospecha; caso significativo de Elaboration It-1 | No |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | No; se especifica en Elaboration It-1 | Sin marca de sospecha | No |

**Ningún caso de uso entra ni sale de la selección por causa de esta iteración.** La selección de Elaboration It-1 —UC-001, UC-003 y UC-009 por significación arquitectónica, con UC-004 especificado por sus dos escenarios— no cambia: los dos Minor abiertos son de contenido documental, no tocan un requisito, un flujo, una precondición ni una postcondición de caso de uso alguno, y por tanto no mueven la frontera entre esta fase y Elaboration.

**Los cinco criterios de aceptación quedan sin verificar, y cada uno tiene su iteración.** AC-001 y AC-005 en Elaboration It-1 y repetidos en cada iteración; AC-002 en Construction It-1; AC-003 en Elaboration It-1 contra el directorio sustituto y en el PR con empleado real; AC-004 en Construction It-2 y en el PR. Ninguno queda huérfano y ninguno se declara verificado en Inception: el incremento de la fase es el baseline sobre el que las iteraciones siguientes verifican.

## Results Relative to Evaluation Criteria
Una línea por criterio de salida que el Iteration Plan de esta iteración declaró, cada una apuntando al artefacto o al resultado que la evidencia. Catorce criterios: catorce cumplidos, ninguno no cumplido y ninguno sin abordar.

| # | Criterio de salida | Resultado | Evidencia |
|---|---|---|---|
| E1 | El Development Case declara solo deltas, con los seis disparadores OPTIONAL evaluados contra su condición y Business Modeling inactiva fundada en los hechos del alcance | **Cumplido** | Development Case: «Tailoring Overview» y «Roles and Ownership» declaran que reasignar, suprimir o fusionar sería redefinición; los seis OPTIONAL evaluados uno a uno, ninguno disparado; `business-process-led = false` y `real-time-system = false` con su fundamento. Verificado por las lentes técnica, de negocio y de gestión |
| E2 | Vision, Use-Case Model y Supplementary Specification siguen cubriendo los 12 requisitos declarados y ningún defecto de esta revisión los alcanza | **Cumplido** | Los 12 FR con caso de uso que los refina; la lente de negocio releyó hoy el anclaje de CON-021 y CON-022 en UC-001 pasos 3 y 4 y rama A1, y sobrevive; ninguna de las dieciséis claves del hito se registró sobre estos tres artefactos |
| E3 | Existe un solo roadmap, un solo plan fino vigente y una sola numeración de ítems, y la tabla de cabecera cita esa numeración | **Cumplido** | Iteration Plan: una sola sección «Roadmap grueso — nueve iteraciones» y una sola «Iteración en curso — Inception iteración 4», con once ítems 01 a 11 que el Gantt y la tabla comparten literalmente. No queda el roadmap de siete, ni el de ocho, ni los planes finos de It-2 e It-3. `Iteration Plan#F2` de la lente técnica cerrado por su lente |
| E4 | Toda clave del ledger tiene ítem y criterio de salida, y ninguna afirmación del plan apoya una declaración de preservación en él | **Cumplido** | Tabla de cabecera con seis claves, cada una con su ítem y su criterio; O2 lo enuncia como objetivo y E4 como propiedad verificable. `Iteration Plan#F2` de la lente de gestión cerrado por su lente |
| E5 | La escala de magnitud del Risk List se justifica sin reproducir el total de iteraciones, y R001 y R002 conservan identificador y magnitud | **Cumplido** | Risk Classification remite el total de iteraciones a su dueño; las ocho bandas recalculadas una a una por la lente de gestión y coincidentes; R001 9 y R002 6 intactos. `Risk List#F2` cerrado |
| E6 | Ninguna tabla de resumen del SAD describe un comportamiento que una decisión del documento contradiga; la ruta de fichar escribe una sola vez conforme a ADR-004 | **Cumplido** | La celda «Operación de fichar» de «Size and Performance» describe una sola escritura —la marca, con el índice único que resuelve el reintento sin segunda pasada—; la fila Rendimiento de «Quality», la de atomicidad y el párrafo siguiente dicen lo mismo. `SAD#F5` cerrado por la lente técnica. El recuento equivocado de la fila de atomicidad es `SAD#F1` (Minor): no contradice ninguna decisión, cuenta mal una ruta |
| E7 | El criterio de entrada del Test Evaluation Summary no da por pendiente nada ya confirmado y su referencia a la CI no queda vencida | **Cumplido** | El anclaje se hace en la propiedad del componente y en la decisión que la fija —ADR-004, `SS-F-08`—; las notas que daban por pendiente la confirmación no están; la cita remite al proyecto y no fija una ejecución. `Test Evaluation Summary#F1` cerrado por su lente |
| E8 | Los riesgos siguen identificados y clasificados, y toda aceptación Significant consta con la concesión del stakeholder y su condición | **Cumplido** | Ocho riesgos; los cuatro Significant con la concesión por adelantado de STK-001, su condición —el tratamiento no recorta ni aplaza alcance— y su cita literal; ninguna aceptación es del equipo |
| E9 | Existe entorno de build en la CI del proveedor SCM y está en verde | **Cumplido** | `.github/workflows/ci.yml`, run 47153986755, `success`, rama `main`, commit `a7ea815c`, concluido 2026-12-03T16:44:06Z. Comprobado con `scm_get_build_status` en este cierre |
| E10 | Existen las estrategias de ramas y de despliegue, y el ledger de Change Request está abierto | **Cumplido** | `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md` y Change Request; cero pull requests abiertos, cero issues en el registro, ledger sin ninguna CR abierta — estado correcto porque los defectos de la fase son contenido sobre artefactos sin etiquetar |
| E11 | Los 12 requisitos declarados tienen caso de uso que los refina, y las aristas de traza que un cambio de componente puso en revisión siguen sin marca de sospecha | **Cumplido** | Doce FR, diez UC, cada uno con su fila `Refines`; las cuatro aristas `Realizes` de COMP-004 —UC-001, UC-004, UC-008, UC-009— sin marca de sospecha; cobertura de traza del 100 % desde el nivel Business sobre 58 aristas |
| E12 | Ningún riesgo se ha cerrado por decisión del equipo, y ningún ítem del plan declara un tamaño en una unidad que este sistema no mide | **Cumplido** | Ninguna banda elegida y ningún riesgo retirado en Inception: la fase no ejecuta el producto y no puede retirar la causa de ninguno. El plan fino no lleva tamaño en ningún ítem y el «1 day» de los diagramas está declarado como unidad de trazado del motor, no duración |
| E13 | Ninguna aceptación de riesgo Significant o High es del equipo | **Cumplido** | Las cuatro aceptaciones Significant constan con la concesión de STK-001 en sus palabras y con su condición; R003 se acota con techo de 14 días de cola, sin estimación ni fecha proyectada |
| E14 | La sanción de avance se ha vuelto a solicitar sobre la evidencia de esta iteración, y el veredicto consta como del ReviewCoordinator | **Cumplido** | Cuarta solicitud presentada por el Management Reviewer con el veredicto y los dos defectos abiertos dentro de la pregunta; stakeholder: **Yes**; veredicto del ReviewCoordinator: «LCO — no se requiere otra iteración» |

```plantuml
@startuml
title Resultado de los catorce criterios de salida que el Iteration Plan de Inception iteracion 4 declaro
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "CUMPLIDOS - 14 de 14" {
  class "E1 Development Case en deltas, 6 OPTIONAL evaluados" as E1
  class "E2 baseline de requisitos cubriendo los 12 FR declarados" as E2
  class "E3 un solo roadmap, un solo plan fino, una sola numeracion" as E3
  class "E4 toda clave con item y criterio, sin preservacion apoyada en el ledger" as E4
  class "E5 la escala de riesgo sin reproducir el total de iteraciones" as E5
  class "E6 ninguna tabla de resumen contradice su decision" as E6
  class "E7 criterio de entrada del informe de prueba con anclaje vigente" as E7
  class "E8 riesgos clasificados, aceptaciones con la concesion del stakeholder" as E8
  class "E9 entorno de build en la CI del proveedor, en verde" as E9
  class "E10 estrategias de ramas y despliegue, ledger de CR abierto" as E10
  class "E11 los 12 FR con caso de uso, sin arista con marca de sospecha" as E11
  class "E12 ningun riesgo cerrado por el equipo, ningun item con tamano" as E12
  class "E13 ninguna aceptacion Significant es del equipo" as E13
  class "E14 la sancion se solicito sobre esta evidencia y se concedio" as E14
}

class "Criterios no atendidos" as NONE {
  no_cumplidos : 0
  no_abordados : 0
}

E1 --> NONE
E4 --> NONE
E6 --> NONE
E9 --> NONE
E11 --> NONE
E14 --> NONE

note bottom of E14
  E14 se cumple por el acto del stakeholder y no por el
  trabajo del equipo: la solicitud es del equipo, la
  concesion no. El equipo solo puede volver a preguntar.
end note

note bottom of NONE
  Ninguna linea de alcance declarado se movio en cuatro
  iteraciones: ningun criterio se cumplio por recorte ni
  por aplazamiento.
end note
@enduml
```

### Las dos monedas medidas, nunca sumadas

```plantuml
@startuml
title Lo medido en la fase Inception - la cifra, su reloj y la decision que habilita
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classFontStyle bold
skinparam noteBackgroundColor #FFFBE6

package "RELOJ 1 - trabajo de agente: tokens y tiempo medido" {
  class "Gasto de tokens\n13 728 122 esta iteracion\n19 141 612 en las 3 anteriores" as T1 {
    decision : sustituir todo reparto asumido de gasto por la forma medida
    lectura : el coste no escala con lo que una fase emite sino con la
              superficie de artefacto viva que cada fase relee
    prohibido : convertirlo en tope - CON-009
  }
  class "Tiempo de agente\n0:25:31.6 esta iteracion" as T2 {
    decision : comparar con la cola humana sin sumarlas jamas
  }
  class "Superficie de artefacto viva\n11 artefactos, 455 723 caracteres" as T3 {
    decision : es el coste dominante de este sistema
    lectura : el Review Record solo son 115 353 caracteres, casi un cuarto
              de la superficie; releerlo entero cuesta mas que emitirlo
  }
}

package "RELOJ 2 - cola humana: espera, nunca trabajo" {
  class "Espera del stakeholder\n1:28:01.4 esta iteracion" as H1 {
    decision : dimensionar la unica puerta que el proyecto no controla
    no_incluye : el gate de aprobacion de fin de iteracion, no medido
  }
  class "Interacciones del stakeholder\n17 esta iteracion" as I1 {
    decision : cada decision pedida es una cola y una exposicion a R003
  }
}

package "NO SE MIDE, Y NO SE REPORTA" {
  class "Velocidad por iteracion\nninguna" as NO1 {
    razon : el sistema no la registra; solo se miden fases cerradas
  }
  class "Tasa de exito de prueba\nninguna" as NO2 {
    razon : cero ejecuciones de producto en Inception
  }
  class "Persona-semana, persona-dia, puntos\nninguna" as NO3 {
    razon : unidad que este sistema no produce; el tag no la habilita
  }
}

T1 -[hidden]- T2
T2 -[hidden]- T3
H1 -[hidden]- I1

note bottom of H1
  Los dos relojes se reportan en paralelo. 0:25:31.6 es trabajo
  y 1:28:01.4 es espera: su suma no describe ni el coste ni la duracion.
  La segunda cifra excluye el gate de aprobacion, que no se ha medido.
end note
@enduml
```

| Medida | Valor medido | Reloj | Qué decisión habilita |
|---|---|---|---|
| Gasto de tokens, iteración 4 | 13 728 122 | trabajo de agente | Registrar el coste de la iteración que cierra la fase. **Con Inception cerrada hay por primera vez una fase completa medida**, y es la base desde la que se pronostica Elaboration; no es una velocidad y no se cita como tal |
| Gasto de tokens, Inception completa | 19 141 612 en las iteraciones 1 a 3, más 13 728 122 en la 4 | trabajo de agente | Sustituir, en el plan de Elaboration, todo reparto de gasto asumido por la forma medida. CON-009 prohíbe que el equipo fije un tope a partir de ella |
| Tiempo de agente | 0:25:31.6 | trabajo de agente | Comparar el reloj de la cadena de artefactos con el de la cola humana, sin sumarlos |
| Espera del stakeholder | 1:28:01.4 | cola humana | Dimensionar la única puerta que el proyecto no controla. Excluye el gate de aprobación de fin de iteración, no medido |
| Superficie de artefactos | 11 artefactos · 455 723 caracteres | trabajo de agente | Medir la superficie viva que cada fase relee: es el coste dominante de este sistema. El Review Record es 115 353 de esos caracteres |
| Artefactos persistidos | 11 | trabajo de agente | Confirmar que el baseline que la revisión lee entero está completo: ningún artefacto CORE falta y ningún OPTIONAL se produjo |
| Invocaciones de agente | 17 | trabajo de agente | Distinguir el trabajo del número de llamadas. No es una medida de esfuerzo y no se usa como tal |
| Interacciones del stakeholder | 17 | cola humana | Contar cuántas decisiones se le piden por iteración; cada una es una cola y una exposición a R003 |

**Lo que se lee de las dos cifras juntas, y lo que cambia al cerrar la fase.** En esta iteración el trabajo de agente fue 0:25:31.6 y la espera del stakeholder 1:28:01.4: la cola humana pesó más que el trabajo, y no es una anomalía sino la consecuencia de que la sanción de hito sea la única transición que abre la fase y se haya solicitado cuatro veces. La consecuencia para la planificación **no** es añadir agentes ni paralelismo —eso multiplica el gasto sin acortar la espera, y la superficie de revisión ya es el coste dominante—: es llegar a cada puerta con el ledger sin Major abiertos y los Minor corregidos antes de someterla. Esa es la lección de las cuatro iteraciones de Inception y el ajuste que gobierna Elaboration.

**Lo que no se reporta, y por qué.** No se reporta velocidad por iteración —el sistema no la registra y sólo se miden fases cerradas—, ni tasa de éxito de prueba —el esfuerzo de prueba de esta iteración no ejecutó nada del producto, y una tasa sobre cero ejecuciones es una ausencia, no un cero—, ni ningún tamaño de trabajo en persona-semana, persona-día o puntos: esa unidad no la produce este sistema, y el plan fino de esta iteración no lleva tamaño en ningún ítem. Tampoco se reporta eficiencia de eliminación de defectos: exigiría defectos hallados en prueba frente a defectos hallados en revisión, y en Inception no se ejecuta prueba de producto.

## Test Results
**Nada del producto se ha ejecutado en esta iteración.** Inception no entrega un ejecutable, esta iteración corrige documentos y la misión de evaluación no pedía ejecución. Ningún escenario de AC-001 a AC-005 se ha ejecutado y NFR-001 no se ha medido.

Lo que sí existe como evidencia de ejecución es la CI del proyecto, y no es evidencia de que el producto funcione: compila un árbol en el que todavía no hay proyecto de prueba.

```plantuml
@startuml
title Lo ejecutado y lo no ejecutado en Inception iteracion 4 - la diferencia entre una ausencia y un cero
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Ejecutado - evidencia obserwada" {
  class "CI del proyecto\nrun 47153986755 · success · main · a7ea815c" as CI {
    que_prueba : que el arbol de src y tests compila
    que_no_prueba : ningun proyecto de prueba bajo tests
  }
}

package "No ejecutado - y por que no es un cero" {
  class "Escenarios de AC-001 a AC-005\nninguno ejecutado" as AC {
    razon : no hay ejecutable - Inception no entrega producto
    lectura : una tasa sobre cero ejecuciones es una ausencia
  }
  class "NFR-001 · umbrales de 3 s y 1 s\nno medidos" as NFR {
    razon : no hay pantalla que medir
  }
  class "Registro de defectos del SCM\nvacio" as DEF {
    razon : cero ejecuciones de producto
    lectura : mide la ausencia de pruebas, no la de defectos
  }
}

class "Lo que la disciplina de prueba si aporto" as OBJ {
  objeto_de_prueba : 15 requisitos declarados con el componente que responde por ellos
  limite : NFR-002 parcial en su mitad del parque (CON-016)
  fuera_del_esfuerzo : BG-001, sin linea base declarada
}

CI --> DEF
AC --> DEF
NFR --> DEF
OBJ --> DEF

note bottom of DEF
  Un registro vacio sobre cero ejecuciones no es
  buena noticia y no se presenta como tal.
end note
@enduml
```

| Qué | Estado en esta iteración | Lectura correcta |
|---|---|---|
| CI del proyecto | Verde: run 47153986755, `success`, `main`, commit `a7ea815c`, 2026-12-03T16:44:06Z | El árbol compila. No es evidencia de que el producto funcione: no hay producto |
| Escenarios de AC-001 a AC-005 | Ninguno ejecutado | Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia |
| NFR-001 — 3 s de carga y 1 s de fichaje | No medido | Ningún umbral declarado se declara cumplido en Inception |
| Registro de defectos del SCM | Vacío | Mide la ausencia de pruebas, no la ausencia de defectos |
| Objeto de prueba de los requisitos declarados | Quince filas con el componente que responde por cada requisito; NFR-002 **Parcial**, con la ventana L–V 7:00–19:00 atribuida al parque (CON-016) | Es la aportación sostenida de la disciplina de prueba: cada requisito tiene el elemento que responde por él, no solo la declaración de que es verificable |
| BG-001, BG-002, BG-003 | Fuera del esfuerzo de prueba | BG-001 no tiene línea base declarada; BG-002 y BG-003 se observan en producción a lo largo del tiempo |

**Ninguno de los dos defectos abiertos al cerrar la iteración es un defecto del esfuerzo de prueba.** Son defectos de contenido de los documentos que los contienen: `SAD#F1` del Software Architect y `Test Evaluation Summary#F2` del Test Manager, los dos Minor, los dos con remedio escrito en el hallazgo. `Test Evaluation Summary#F1` —el anclaje vencido y la cita de CI anterior— se cerró en esta iteración.

**La consecuencia para la planificación de Elaboration It-1 es concreta y no es una cifra.** El arnés —emisor OIDC de prueba, directorio de prueba con huecos de puesto y extensión, y un proyecto de prueba que la CI ejecute— es la entrada de la primera ejecución, y sin él la prueba se declara bloqueada y se escala. Ninguna de las tres piezas está hoy en pie y ninguna es un bloqueo de este hito: el incremento de esta iteración es el baseline corregido, no un ejecutable. Las tres son entrada de Elaboration It-1 y su ausencia es el primer riesgo de ejecución de esa iteración, no de ésta.

## External Changes
Ninguno de los cambios externos que siguen es una decisión de alcance: el alcance declarado no se ha tocado en cuatro iteraciones, y ningún defecto del hito abre una Change Request.

| Qué cambió | Quién lo decidió | Efecto sobre el plan |
|---|---|---|
| La sanción de avance se concedió sobre la evidencia de esta iteración, con los dos Minor de lectura enunciados dentro de la pregunta | Stakeholder (STK-001), preguntado por el Management Reviewer | Elaboration It-1 queda abierta. La sanción no añade condición, prioridad ni requisito: no se le atribuye ninguno que no enunciara |
| El veredicto de hito es «LCO: no se requiere otra iteración», con los cinco criterios de salida cumplidos, 0 Critical y 0 Major | ReviewCoordinator | La fase cierra su baseline y el roadmap de nueve iteraciones pasa a Elaboration. El plan de Elaboration It-1 se escribe contra el ledger de esta revisión y sobre el gasto medido de Inception, que cierra por primera vez con cifra |
| Dos defectos nuevos se registraron en esta pasada, ambos Minor: `SAD#F1` de la lente de gestión y `Test Evaluation Summary#F2` de la lente técnica | Management Reviewer y Reviewer, al releer el contenido corregido | Entran como primer y segundo ítem de rework de Elaboration It-1, con dueño nombrado y remedio escrito. Ninguno retiene la puerta ni altera ningún criterio de salida |
| El barrido de las tablas de resumen del SAD, ordenado para corregir una clase de defecto y no una errata, encontró el recuento equivocado de la fila de atomicidad | Reviewer y Management Reviewer, al verificar `SAD#F5` | Confirma que la instrucción del plan —barrer, no parchear— era la correcta, y deja la corrección en manos del Software Architect dentro de Elaboration It-1 |
| La orden de rework de las iteraciones 2 y 3 queda ejecutada: los seis Major del hito cerrados y siete de los nueve Minor | Stakeholder, en su respuesta de Inception It-2 | No hay trabajo de Inception pendiente que Elaboration herede. Lo que queda abierto son los dos Minor de esta pasada, que son nuevos y no la cola de aquella orden |

**Lo que no ha cambiado y conviene dejar escrito.** El alcance y los objetivos declarados quedaron confirmados en la iteración 1 y ninguna revisión posterior los ha reabierto; FR-011 y FR-012 quedaron confirmados como requisitos del stakeholder y no llevan marca de derivación. No hay presupuesto de tokens declarado y CON-009 prohíbe al equipo fijar uno: la cifra medida de la fase se registra y sirve de base al pronóstico de Elaboration, no de tope. La validación contra los sistemas reales (CON-015) sigue siendo de Infraestructura con RRHH, antes del cierre de Elaboration, y no se planifica como trabajo del equipo. Ninguna de las seis condiciones de disparo de artefacto opcional se cumple para esta fase, y la reevaluación del disparador de Glossary queda comprometida al abrir Elaboration en el propio Development Case.

**Ninguna marca abierta desde este rol.** La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request. Ningún `[SCOPE_QUESTION]`, ningún `[DERIVED]` y ningún `[ASSUMPTION]` sobre alcance, presupuesto, seguridad, frontera de integración o residencia de datos queda pendiente en los artefactos de este rol.

## Rework Required
Al cierre de esta iteración el ledger del hito registra cinco defectos abiertos —dos Major y tres Minor— y una observación que no pide rework. Ninguno es de alcance. Los tres Major de la puerta se atienden primero; los dos Minor van detrás porque no los consume ningún rol y de ellos no depende ningún criterio de salida.

```plantuml
@startuml
title Rework abierto al cierre de Inception iteracion 3 — dueno, condicion de cierre y efecto sobre la puerta
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

class "Project Manager\nIteration Plan#F2 (lente tecnica)" as PM2T {
  severidad : Major · consumed-defect
  defecto : dos roadmaps y dos planes finos vigentes a la vez
  remedia : un solo roadmap, el de nueve, y un solo plan fino, el de It-4
  retiene_el_hito : si
  cierra_la_lente : Reviewer, sobre la seccion unica
}

class "Project Manager\nIteration Plan#F2 (lente de gestion)" as PM2M {
  severidad : Major · consumed-defect · ocurrencia 2
  defecto : el plan declara preservado el SAD y cubre solo las claves de It-2
  remedia : cabecera contra el ledger de esta revision, y O3 sin inventario
  retiene_el_hito : si
  cierra_la_lente : Management Reviewer, sobre el plan corregido
}

class "Project Manager\nRisk List#F2" as PMRL {
  severidad : Minor · contained-defect
  defecto : la justificacion del Impacto 4 cita el roadmap de siete
  remedia : la escala se justifica sin reproducir el total de iteraciones
  retiene_el_hito : no
  cierra_la_lente : Management Reviewer
}

class "Software Architect\nSAD#F5" as SA {
  severidad : Major · consumed-defect
  defecto : la fila de Size and Performance atribuye a fichar una escritura de auditoria
  remedia : una sola escritura en la ruta de fichar, conforme a ADR-004
  retiene_el_hito : si
  cierra_la_lente : Reviewer
}

class "Test Manager\nTest Evaluation Summary#F1" as TM {
  severidad : Minor · contained-defect
  defecto : justificacion vencida y cita de CI anterior
  remedia : criterio de entrada sin dar por pendiente lo ya confirmado
  retiene_el_hito : no
  cierra_la_lente : Reviewer
}

class "Lo que cierra la puerta" as GATE {
  que : cero Major abiertos y la sancion concedida
  quien : el ReviewCoordinator emite el veredicto
          el stakeholder concede la sancion
  no_es_remedio : anadir roles · recortar alcance · fijar un tope de gasto
}

class "Lo que NO se abre por estos defectos" as NOTOPEN {
  change_request : ninguno — los cinco son contenido dentro del alcance
  scope_question : ninguna — ninguno toca alcance, presupuesto,
                   seguridad, frontera de integracion ni residencia
}

PM2T --> GATE
PM2M --> GATE
SA --> GATE
PMRL --> GATE
TM --> GATE
GATE --> NOTOPEN

note right of GATE
  De los cinco, dos son de este rol, y se cierran en
  la misma pasada sobre el mismo documento.
end note

note bottom of NOTOPEN
  Ningun defecto de este hito abre una Change Request:
  los cinco son correccion de contenido dentro del
  alcance declarado y ninguno toca una linea de alcance.
end note
@enduml
```

| Clave | Sev. | Artefacto | Dueño | Qué remedia | Qué la cierra | Quién la cierra |
|---|---|---|---|---|---|---|
| `Iteration Plan#F2` (lente técnica) | Major | Iteration Plan | Project Manager | Retirar la sección de roadmap y la de plan fino que no rigen, dejando un único roadmap y un único plan fino vigentes | Una sola sección de roadmap y una sola de plan fino en el documento, con las revisiones de hito y un criterio de aceptación declarado asignado a cada iteración | Lente Reviewer |
| `Iteration Plan#F2` (lente de gestión) | Major | Iteration Plan | Project Manager | Tabla de cabecera contra el ledger de la revisión que somete el plan, y objetivo de preservación enunciado como criterio de contenido y no como inventario de artefactos | Toda clave registrada con ítem y criterio de salida, y ninguna declaración de preservación apoyada en el ledger | Lente Management Reviewer |
| `SAD#F5` | Major | Software Architecture Document | Software Architect | La fila «Operación de fichar» de «Size and Performance» describe dos escrituras y llama a la segunda registro de auditoría; ADR-004 declara que el fichaje del empleado no produce ninguno de los dos registros. Barrido del resto de tablas de resumen contra la decisión que cada una resume | Ninguna tabla de resumen describe un comportamiento que una decisión del propio documento contradiga | Lente Reviewer |
| `Test Evaluation Summary#F1` | Minor | Test Evaluation Summary | Test Manager | La justificación del criterio de entrada da por pendiente una confirmación que ya se produjo, y la cita de CI fija una ejecución anterior a la vigente | El criterio de entrada se sostiene sin dar por pendiente lo confirmado, y la referencia a la ejecución de CI no queda vencida | Lente Reviewer |
| `Risk List#F2` | Minor | Risk List | Project Manager | La justificación del Impacto 4 reproduce «el roadmap de siete iteraciones del Iteration Plan» cuando el roadmap vigente es otro | La escala se justifica por lo que la banda significa para el proyecto, sin reproducir el total de iteraciones de ningún plan | Lente Management Reviewer |

**La condición de cierre de cada clave es una propiedad del contenido del artefacto, no una frase sobre su estado.** El estado vive en el ledger del hito, y este documento no lo replica: escribe la propiedad que lo cierra y la evidencia que la satisface.

**Ninguno de los cinco defectos abre una Change Request ni una duda para el stakeholder.** Los cinco son corrección de contenido dentro del alcance declarado y ninguno toca alcance, presupuesto, seguridad, frontera de integración ni residencia de datos. El ledger de Change Request no tiene ninguna entrada abierta, y esa ausencia es la correcta.
