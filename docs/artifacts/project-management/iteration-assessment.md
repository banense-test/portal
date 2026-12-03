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

Los diez ítems de trabajo del plan fino de Inception It-3 se ejecutaron. Ocho produjeron lo que el plan decía. Uno —la confirmación de las cuatro aristas de traza— produjo su efecto y lo produjo bien. Y dos de los ítems que este rol se asignó a sí mismo produjeron el defecto contrario al que el plan afirmaba: la tabla de cabecera quedó escrita contra el ledger de la revisión anterior, y el objetivo de preservación nombró un inventario de artefactos en lugar de un criterio.

```plantuml
@startuml
title Adherencia al plan — los items de Inception iteracion 3 y su desviacion
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

package "Ejecutado como se planifico — 8 items" {
  class "1 · Development Case\nProcess Engineer" as I1
  class "3 · Vision y Supplementary Specification\nSystem Analyst" as I3
  class "6 · Software Architecture Document\nSoftware Architect" as I6
  class "7 · Entorno de build\nIntegrator" as I7
  class "8 · Test Evaluation Summary\nTest Manager" as I8
  class "8 bis · Estrategia de despliegue\nDeployment Manager" as I8B
  class "9 · Estrategia de ramas\nConfiguration Manager" as I9
  class "9 bis · Change Request\nChange Control Manager" as I9B
}

package "Ejecutado con el efecto contrario al que el plan afirmaba — 2 items" {
  class "2 · Confirmacion de las cuatro aristas de COMP-004\nSystem Analyst" as I2 {
    planificado : confirmacion escrita caso por caso
    ocurrido : la confirmacion consta y la lente retiro el marcador
    veredicto : cumplido
  }
  class "4 y 5 · Item y criterio de salida, y ninguna afirmacion de estado ajeno\nProject Manager" as I45 {
    planificado : toda clave del ledger con item y criterio
    ocurrido : la tabla de cabecera cubre las tres claves de la revision anterior
    efecto : el criterio E3 del propio plan queda incumplido al someterse
    veredicto : no cumplido — es Iteration Plan#F2
  }
}

package "Ejecutado, con desviacion registrada — 1 item" {
  class "10 · Revision de hito LCO, tercera solicitud\nReviewer · BusinessReviewer\nManagementReviewer · ReviewCoordinator" as I10 {
    planificado : veredicto y cuarta sancion solicitada
    ocurrido : NO-GO — 0 Critical, 2 Major, 3 Minor
    desviacion : la puerta no se cruza y la sancion se niega por tercera vez
  }
}

class "Producido y no planificado — 1" as IA {
  naturaleza : esta Iteration Assessment
  condicion : el veredicto de hito es «iteracion requerida»
  alcance : no abre trabajo nuevo ni recorta el declarado
}

class "Lo que el plan no preveia y ocurrio" as VAR {
  hecho_1 : el rework del plan produjo dos Major sobre el propio plan
  hecho_2 : una tabla de resumen del SAD contradice una decision del propio SAD
  hecho_3 : el stakeholder no sanciona y no anade condicion nueva
}

I1 --> I10
I2 --> I10
I3 --> I10
I45 --> I10
I6 --> I10
I7 --> I10
I8 --> I10
I8B --> I10
I9 --> I10
I9B --> I10
I10 --> IA
I10 --> VAR

note right of I45
  Es el defecto de esta iteracion. La correccion
  se aplico sobre el ledger de la revision anterior,
  y la revision que sometia el plan traia cinco claves
  que el plan no contemplaba.
end note

note bottom of VAR
  Ninguna desviacion recorta ni aplaza alcance
  declarado, que es la condicion de la aceptacion
  de riesgos de STK-001.
end note
@enduml
```

### Las varianzas de esta iteración, con su causa y el ajuste que fuerzan

Una varianza registrada sin su corrección queda abierta para la revisión siguiente. Se escriben juntas, y cada una nombra el ajuste que ya está aplicado en el Iteration Plan de Inception It-4.

| # | Lo que el plan decía | Lo que ocurrió | Causa raíz | Ajuste que fuerza en la iteración siguiente |
|---|---|---|---|---|
| V1 | La tabla de cabecera de objetivos asigna ítem y criterio de salida a toda clave que el ledger registre, y el objetivo O3 declara preservado exactamente lo que ningún defecto alcanza | La tabla cubrió las tres claves de la revisión anterior —`Use-Case Model#F1`, `Iteration Plan#F2`, `Iteration Plan#F1`—, y la revisión que sometía el plan registró cinco claves nuevas sobre artefactos del baseline. O3 enumeró el Software Architecture Document entre los «que ningún defecto del ledger alcanza» y el ítem 6 lo produjo «sin revisión pedida» mientras `SAD#F5` lo alcanzaba | El plan se escribió leyendo el ledger de la iteración 2, no el de la revisión que lo sometía. La corrección de un defecto del plan produjo el defecto siguiente porque el insumo estaba vencido | El plan de Inception It-4 se escribe **después** de la revisión y contra el ledger de esa revisión; O3 se enuncia como criterio —«ninguna afirmación apoya una declaración de preservación en el ledger»— y no como inventario de artefactos, y E4 lo verifica. Corrección aplicada |
| V2 | El documento lleva un roadmap de ocho iteraciones y un plan fino de la iteración en curso | Coexistieron dos secciones «Roadmap grueso» —siete y ocho iteraciones, cada una con su justificación— y dos «Iteración en curso» —It-2 e It-3—, con lo que el documento afirmaba dos totales y declaraba en curso una iteración ya cerrada. El primer roadmap que el lector encontraba declaraba siete, y E7 exigía ocho | Al añadir el roadmap de ocho se dejó el de siete en su sitio en lugar de sustituirlo, y el plan fino de It-2 no se retiró al abrirse It-3. La corrección de la iteración anterior se superpuso en vez de reemplazar | Un solo roadmap —nueve iteraciones— y un solo plan fino —Inception It-4— en el Iteration Plan vigente, verificado por E3. Corrección aplicada |
| V3 | El Risk List justifica el Impacto 4 de la escala | La justificación reprodujo «el roadmap de siete iteraciones del Iteration Plan» cuando el roadmap vigente pasaba a ser otro, de modo que un auditor que abre esa sección recibe un total que el plan no sostiene | Una sección que no habla de planificación citó una cifra de planificación. La cifra es de otro artefacto y envejece sin que su dueño lo sepa | La justificación del Impacto 4 se enuncia por lo que la banda significa para el proyecto y no reproduce ningún total de iteraciones, verificado por E5. Corrección aplicada en esta iteración |
| V4 | El plan no prevé ninguna iteración más de Inception | La fase necesita una cuarta: dos Major abiertos sobre el Iteration Plan y el Software Architecture Document, y la sanción negada por tercera vez | Cada ronda de corrección sobre documentos que se leen enteros produce defectos vecinos, y cada ronda exige su propia solicitud de sanción. El alcance no se ha movido: la causa es de lectura, no de contenido | El roadmap de nueve iteraciones asigna Inception It-4 y el plan fino de esa iteración la gobierna. Nueve es el techo de la regla 6 ± 3, y si una cuarta solicitud no se concede, el examen pasa a ser por qué el baseline no converge — no otra iteración indefinida ni alcance recortado |
| V5 | El plan preveía entregar la Iteration Assessment con el cierre | Se produce, y describe el efecto de la revisión sobre los objetivos de la fase | El veredicto de hito es «iteración requerida»: sin registro de lo alcanzado, la iteración siguiente se escribe sobre una memoria y no sobre un hecho | Ninguna corrección de alcance. El próximo Iteration Plan se escribe sobre este documento y sobre el gasto medido de la fase cuando cierre |

### Lo comprometido frente a lo ocurrido, objetivo por objetivo

| Objetivo del plan de It-3 | Comprometido | Ocurrido | Veredicto |
|---|---|---|---|
| O1 — corregir sobre su propia escritura los dos defectos que la revisión alcanza sobre el plan | Un solo roadmap, un solo plan fino, cabecera contra el ledger vigente | Un solo plan fino se escribió, pero el roadmap anterior no se retiró; la cabecera se escribió contra el ledger de It-2 | **No cumplido** — es `Iteration Plan#F2` en sus dos lentes |
| O2 — asignar ítem y criterio a toda clave del ledger y no apoyar en él ninguna declaración de preservación | Tabla de cabecera por clave, objetivo de preservación como criterio | La tabla cubrió tres claves vencidas y O3 enumeró artefactos, uno de ellos alcanzado por un Major | **No cumplido** — misma clave, otra mitad |
| O3 — corregir la contradicción entre una tabla del SAD y la decisión que resume | Barrido de las tablas de resumen contra sus decisiones | El ítem se ejecutó como «Software Architecture Document sostenido: sin revisión pedida», que es lo contrario de lo que hacía falta | **No cumplido** — `SAD#F5` es del Software Architect y queda asignado en It-4 |
| O4 — sostener build, ramas, despliegue y control de cambios | CI, `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md`, Change Request | CI en verde sobre `main`; ninguna pull request abierta; tracker de issues vacío; ledger de Change Request sin entradas abiertas | Cumplido |
| O5 — volver a someter la sanción | Solicitud por el Management Reviewer | Solicitada y **negada**; el stakeholder no añadió condición ni prioridad | Cumplido en la solicitud, sin sanción: la sanción no es un objetivo que el equipo pueda cumplir |

```plantuml
@startuml
title Variacion entre lo comprometido y lo ocurrido en Inception iteracion 3 — causa y ajuste que la cierra
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

class "PLAN — tres claves con item y criterio\nlas tres de la iteracion anterior" as P {
  comprometido_en_la_tabla_de_cabecera : Use-Case Model#F1 · Iteration Plan#F2 · Iteration Plan#F1
  afirmado_en_O3 : el SAD entre los artefactos que ningun defecto alcanza
  afirmado_en_el_item_6 : el SAD se produce sin revision pedida
}

class "HECHO — el ledger de esta revision registra cinco claves nuevas" as H {
  major : SAD#F5 · Iteration Plan#F2 tecnica
  minor : Test Evaluation Summary#F1 · Risk List#F2
  re_registrado : Iteration Plan#F2 de la lente de gestion, con otro objeto
}

class "VARIACION" as V {
  clase : el plan se cumplia entero con tres defectos nuevos abiertos
  causa_raiz : se escribio leyendo el ledger de la iteracion anterior, no el de la revision que lo sometia
  efecto_1 : el criterio E3 del propio plan quedaba incumplido al someterse
  efecto_2 : el SAD se dio por preservado mientras un Major lo alcanzaba
}

class "AJUSTE QUE GOBIERNA Inception It-4" as A {
  regla : el plan se escribe DESPUES de la revision y contra el ledger de esa revision
  aplicacion : toda clave abierta con item y criterio en la tabla de cabecera
  prohibicion : ninguna afirmacion declara preservado nada apoyandose en el ledger
  consecuencia : O3 enuncia el criterio, no el inventario
}

P --> V
H --> V
V --> A

note right of H
  El ledger de una revision no es el de la anterior.
  Escribir el plan contra el ledger viejo produjo dos
  Major nuevos sobre el propio plan.
end note

note bottom of A
  El criterio que sobrevive a que aparezcan defectos
  nuevos es «ninguna afirmacion declara preservado lo
  que un defecto abierto alcanza», no «asignar trabajo
  a los defectos conocidos».
end note
@enduml
```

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

Lo que sí se movió es la **confirmación de traza** de cuatro casos de uso contra el componente que los realiza, y esa confirmación consta: es la condición que cerró `Use-Case Model#F1`. Ninguno de los cuatro cambió su flujo, su precondición ni su postcondición, y ninguno se reespecificó. El grafo de traza ya no conserva marca de sospecha sobre las cuatro aristas `Realizes` de COMP-004.

| Caso de uso | Origen | Especificado | Confirmado contra el componente que lo realiza | Implementado |
|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Sí, desde It-1 | **Sí** — una única escritura por pulsación, sin registro de auditoría en la ruta de fichar | No |
| UC-002 Leer Noticias | FR-004, FR-012 | No; se especifica en Elaboración | No aplica: su arista no depende de COMP-004 | No |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Sí, desde It-1 | No aplica: su arista es con COMP-003 | No |
| UC-004 Consultar Fichajes — 2 escenarios | FR-001 | Sí, desde It-1 | **Sí** | No |
| UC-005 Publicar Noticia | FR-005, FR-008 | No; se especifica en Elaboración | No aplica | No |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | No; se especifica en Elaboración | No aplica | No |
| UC-007 Despublicar Noticia | FR-007 | No; se especifica en Elaboración | No aplica | No |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | No; se especifica en Elaboración | **Sí** — la sospecha era de la arista, no de la especificación | No |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Sí, desde It-1 | **Sí** | No |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | No; se especifica en Elaboración | No aplica | No |

**Por qué cuatro casos de uso se confirman y seis no.** La confirmación no la decide la significación arquitectónica sino la arista: los cuatro que COMP-004 realiza son los cuatro cuya traza quedó en revisión. UC-008 está entre ellos aunque su especificación se aplace a Elaboración, porque lo que se afirma es que la arista sigue siendo cierta.

**Ningún caso de uso entra ni sale de la selección por causa de los defectos del hito.** La selección de Elaboration It-1 —UC-001, UC-003 y UC-009 por significación arquitectónica, con UC-004 especificado por sus dos escenarios— no cambia. Ninguno de los defectos toca un requisito, un flujo, una precondición ni una postcondición de caso de uso alguno, y por tanto ninguno mueve la frontera entre esta fase y Elaboration.

## Results Relative to Evaluation Criteria
Una línea por criterio de salida que el Iteration Plan de esta iteración declaró, cada una apuntando al artefacto o al resultado que la evidencia. Once criterios: ocho cumplidos, dos no cumplidos y uno atendido sin sanción.

| # | Criterio de salida | Resultado | Evidencia |
|---|---|---|---|
| E1 | El Development Case declara solo deltas, con los seis disparadores OPTIONAL evaluados contra su condición y Business Modeling inactiva fundada en los hechos del alcance | **Cumplido** | Development Case: «Tailoring Overview» y «Roles and Ownership» declaran que reasignar, suprimir o fusionar sería redefinición; los seis OPTIONAL evaluados uno a uno; `business-process-led = false` y `real-time-system = false` con su fundamento. Verificado por las lentes técnica y de negocio |
| E2 | El Use-Case Model declara por escrito, caso por caso, que UC-001, UC-004, UC-008 y UC-009 siguen describiendo el componente que hoy los realiza, y el grafo de traza no conserva marca de sospecha sobre las cuatro aristas `Realizes` de COMP-004 | **Cumplido** | Use-Case Model, «Confirmación de las cuatro aristas `Realizes` de COMP-004»: cuatro veredictos «Se mantiene» anclados a `SS-F-08`. La lente técnica lo cerró verificando el grafo: `model_query_traces(COMP-004, upstream)` devuelve las cuatro aristas sin marca y `get_trace_chain` del nivel Logical no marca ninguna `SUSPECT` |
| E3 | Este plan asigna ítem de trabajo a todo defecto que el ledger del hito registre sobre un artefacto del baseline, con criterio de salida que lo verifica, y ninguna de sus afirmaciones describe como preservado un artefacto que un defecto abierto alcanza | **No cumplido** | La tabla de cabecera cubrió las tres claves de la revisión anterior y ninguna de las cinco que la revisión de esta iteración registró; el objetivo O3 enumeró el Software Architecture Document entre los artefactos no alcanzados y el ítem 6 lo produjo «sin revisión pedida» mientras `SAD#F5` lo alcanzaba. Es `Iteration Plan#F2` de la lente de gestión. Corrección aplicada en el Iteration Plan de It-4, verificada por su E4 |
| E4 | Ninguna frase de este plan afirma el estado de un elemento cuyo registro pertenece a otro artefacto; los defectos se citan por identificador y su estado se remite al ledger | **Cumplido** | La frase que afirmaba el estado de `SAD#F1` no está: el plan cita los defectos por identificador y remite su estado al ledger. La lente técnica cerró `Iteration Plan#F1` verificándolo contra el texto persistido |
| E5 | El baseline que ningún defecto alcanza se preserva y sigue cubriendo los 12 requisitos declarados: 10 casos de uso, los 3 arquitectónicamente significativos y UC-004 especificados | **Cumplido** | Development Case, Vision, Supplementary Specification y Use-Case Model en pie y cubriendo los 12 FR; la lente de negocio releyó las cuatro aristas `Refines` tras la confirmación de COMP-004 y ninguna cambió. Corregir un documento no autorizó a reescribir el baseline |
| E6 | Los riesgos siguen identificados y clasificados, R001 y R002 conservan identificador y magnitud declarados, y toda aceptación Significant consta con la concesión del stakeholder | **Cumplido** | Risk List: ocho riesgos, la lente de gestión recalculó los ocho productos y los ocho caen en la banda de su exposición —R001 9, R002 6, R003 12, R004 12, R005 9, R006 8, R007 6, R008 6—; la concesión literal de STK-001 con su condición consta; ningún riesgo de disponibilidad, configuración ni propiedad de Keycloak o AD (CON-016) |
| E7 | Existe roadmap de ocho iteraciones con las revisiones de hito y sus criterios de salida; cada criterio de aceptación declarado tiene una iteración asignada | **No cumplido** | El documento contenía un roadmap de ocho y el de siete sin retirar, cada uno con su justificación, y el primero que un lector encontraba declaraba siete: el criterio no se cumplía con E7 y la primera sección en desacuerdo. Es `Iteration Plan#F2` de la lente técnica. El roadmap vigente pasa a nueve iteraciones y es único, verificado por el nuevo E3 |
| E8 | Existe entorno de build en la CI del proveedor SCM y está en verde | **Cumplido** | CI del proyecto: `.github/workflows/ci.yml`, run 47142641989, `success`, rama `main`, commit `943f2958`, concluido 2026-12-03T15:47:19Z. Comprobado con `scm_get_build_status` en el cierre de esta iteración |
| E9 | Existen las estrategias de ramas y de despliegue, y el ledger de Change Request está abierto | **Cumplido** | `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md` y Change Request; el ledger no tiene ninguna Change Request abierta, lo que coincide con el tracker, y ninguna pull request está abierta |
| E10 | Ningún riesgo se ha cerrado por decisión del equipo, y ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide | **Cumplido** | Risk List: ninguna banda elegida y ninguna aceptación Significant sin la concesión de STK-001. Iteration Plan: ningún ítem lleva tamaño, y el «1 day» de los diagramas está declarado como unidad de trazado del motor |
| E11 | La sanción de avance se ha vuelto a solicitar sobre la evidencia de esta iteración, y el veredicto consta como del ReviewCoordinator | **Atendido, sin sanción** | El Management Reviewer la solicitó y el stakeholder respondió que no; el stakeholder no añadió condición ni prioridad. El veredicto del ReviewCoordinator es «LCO: iteración requerida» |

```plantuml
@startuml
title Resultado de los once criterios de salida que el plan de Inception iteracion 3 declaro
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

class "CUMPLIDOS — 8" as OK {
  E1 Development Case: deltas y seis OPTIONAL auditados
  E2 las cuatro aristas Realizes de COMP-004 confirmadas y sin marca
  E4 el plan cita identificadores sin afirmar su estado
  E5 baseline preservado cubriendo los 12 requisitos
  E6 R001 y R002 con identificador y magnitud declarados
  E8 CI en verde sobre main
  E9 estrategias de ramas y despliegue, ledger abierto
  E10 ningun riesgo cerrado por el equipo, ningun tamano
}

class "NO CUMPLIDO — 2" as FAIL {
  E3 toda clave del ledger con item y criterio, y ninguna
     afirmacion declara preservado lo que un defecto alcanza
  E7 un solo roadmap de ocho iteraciones, con revisiones
     de hito y un AC asignado a cada uno
}

class "ATENDIDO SIN SANCION — 1" as SANCTION {
  E11 la tercera solicitud de sancion se presento
      y se nego
}

class "Consecuencia sobre el hito" as HIT {
  dos criterios no cumplidos impiden declarar
  cumplidos los once
  el hito no se sanciona — iteracion requerida
}

OK --> HIT
FAIL --> HIT
SANCTION --> HIT

note bottom of FAIL
  Los dos son defectos de lectura del mismo documento y
  estan en el mismo artefacto: el Iteration Plan se corrige
  a si mismo en una sola pasada.
end note

note bottom of SANCTION
  La sancion no es un objetivo que el equipo pueda cumplir:
  se solicita y se concede o se niega. Negada tres veces,
  el remedio es otra iteracion, nunca alcance recortado.
end note
@enduml
```

**Dos criterios no cumplidos impiden declarar cumplidos los once, y los dos están en el mismo artefacto y en el mismo rol.** Junto a ellos, tres claves del ledger quedan fuera del alcance de este rol: `SAD#F5` es del Software Architect y los dos Minor de lectura de `Test Evaluation Summary` y del Risk List tienen dueño propio. De las cinco claves abiertas, dos son de este rol y su corrección está aplicada en el Iteration Plan de It-4.

## Test Results
**Nada del producto se ha ejecutado en esta iteración.** Inception no entrega un ejecutable, esta iteración corrige documentos y la misión de evaluación no pedía ejecución. Ningún caso de uso está implementado, ningún escenario de AC-001 a AC-005 se ha ejecutado y NFR-001 no se ha medido. Declarar lo contrario sería declarar verificado lo que nadie ha ejecutado.

Lo que sí existe como evidencia de ejecución es la CI del proyecto, y no es evidencia de que el producto funcione: compila un árbol en el que todavía no hay proyecto de prueba.

```plantuml
@startuml
title Lo ejecutado y lo no ejecutado en Inception iteracion 3 — la diferencia entre una ausencia y un cero
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classFontStyle bold
skinparam packageStyle rectangle

package "Ejecutado — evidencia observada" {
  class "CI del proyecto\nrun 47142641989 · success · main · 943f2958" as CI {
    que_prueba : que el arbol de src y tests compila
    que_no_prueba : ningun proyecto de prueba bajo tests
  }
}

package "No ejecutado — y por que no es un cero" {
  class "Escenarios de AC-001 a AC-005\nninguno ejecutado" as AC {
    razon : no hay ejecutable — Inception no entrega producto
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
| CI del proyecto | Verde: run 47142641989, `success`, `main`, commit `943f2958` | El árbol compila. No es evidencia de que el producto funcione: no hay producto |
| Escenarios de AC-001 a AC-005 | Ninguno ejecutado | Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia |
| NFR-001 — 3 s de carga y 1 s de fichaje | No medido | Ningún umbral declarado se declara cumplido en Inception |
| Registro de defectos del SCM | Vacío | Mide la ausencia de pruebas, no la ausencia de defectos |
| Objeto de prueba de los 15 requisitos declarados | Quince filas con el componente que responde por cada requisito; NFR-002 **Parcial**, con la ventana L–V 7:00–19:00 atribuida al parque (CON-016) | Es la aportación sostenida de la disciplina de prueba: cada requisito tiene el elemento que responde por él, no solo la declaración de que es verificable |
| BG-001, BG-002, BG-003 | Fuera del esfuerzo de prueba | BG-001 no tiene línea base declarada; BG-002 y BG-003 se observan en producción a lo largo del tiempo |

**Los cinco defectos que la revisión registró no son defectos del esfuerzo de prueba.** Son defectos de contenido de los documentos que los contienen, tienen dueño distinto y se cierran en el ledger de hallazgos. Uno solo se registró contra el Test Evaluation Summary —`Test Evaluation Summary#F1`, una justificación vencida y una cita de CI anterior— y es Minor: no lo consume ningún rol para construir y de él no depende ningún criterio de salida.

**La consecuencia para la planificación de Elaboration It-1 sigue siendo concreta y no es una cifra.** El arnés —emisor OIDC de prueba, directorio de prueba con huecos de puesto y extensión, y un proyecto de prueba que la CI ejecute— es la entrada de la primera ejecución, y sin él la prueba se declara bloqueada y se escala. Ninguna de las tres piezas está hoy en pie y ninguna es un bloqueo de este hito: el incremento de esta iteración es el baseline corregido, no un ejecutable.

## External Changes
Ninguno de los cambios externos que siguen es una decisión de alcance: el alcance declarado no se ha tocado, y ningún defecto del hito abre una Change Request.

| Qué cambió | Quién lo decidió | Efecto sobre el plan |
|---|---|---|
| La sanción de avance se denegó por tercera vez; el stakeholder no añadió condición, prioridad ni corrección nueva a lo ya ordenado en las dos iteraciones anteriores | Stakeholder (STK-001), preguntado por el Management Reviewer y por el ReviewCoordinator | El rework que retiene el hito es el trabajo de la fase y Elaboration It-1 no se abre hasta que la sanción se conceda. El remedio ante el retraso es otra iteración de la misma fase; el alcance declarado no se recorta ni se aplaza |
| El veredicto de hito es «LCO: iteración requerida», con 0 Critical, 2 Major y 3 Minor abiertos | ReviewCoordinator | La fase abre una cuarta iteración de corrección. Ninguno de los cinco exige una decisión reservada al stakeholder, así que no se escala como duda consecuente; los tres Minor no retienen la puerta y se corrigen en la misma pasada porque su dueño ya tiene trabajo en ella |
| La revisión arbitró la precedencia del rework a favor del Iteration Plan | ReviewCoordinator, sobre el criterio de las dos lentes | El orden del plan fino de It-4 pone los dos ítems del Project Manager primero: mientras el plan no asigne ítem y criterio a cada clave abierta, ninguna la tiene, incluida la del Software Architecture Document |
| La corrección de una tabla de resumen del Software Architecture Document dejó de ser trabajo opcional y pasó a retener el criterio LCO (5) | Reviewer, al registrar `SAD#F5` | `SAD#F5` entra en el plan fino de It-4 con barrido de todas las tablas de resumen del documento, no con la corrección de una celda |

**Lo que no ha cambiado y conviene dejar escrito.** El alcance y los objetivos declarados quedaron confirmados en la iteración 1 y ninguna revisión posterior los ha reabierto; FR-011 y FR-012 quedaron confirmados como requisitos del stakeholder y no llevan marca de derivación. No hay presupuesto de tokens declarado y CON-009 prohíbe al equipo fijar uno. La validación contra los sistemas reales (CON-015) sigue siendo de Infraestructura con RRHH, antes del cierre de Elaboration, y no se planifica como trabajo del equipo.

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
