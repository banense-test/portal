## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 3 (Ciclo 1) |
| Estado | Borrador — plan vigente, pendiente de la tercera convocatoria de la revisión de hito (LCO) |
| Hito objetivo | Lifecycle Objectives (LCO) |
## Iteration Objectives
It-3 es la iteración de corrección que la sanción denegada de REV-02 ordenó — su contabilidad está en la Iteration Assessment del cierre, no aquí:

1. Corregir los 7 hallazgos del ledger REV-02 en el orden consolidado del Review Coordinator — tres grupos independientes (G1 System Analyst, G2 Project Manager, G3 Test Manager) y una sola precedencia: G4 (custodia de trazas) cierra después de G1. Los hallazgos en artefactos del Project Manager quedan corregidos en este mismo turno: `Iteration Plan#F2` (la tabla de CU deja el valor de volatilidad propio: solo tratamiento, remitiendo a la columna única del Use-Case Model — UC-011 High y UC-012 Low se leen en la fuente) y los dos `Risk List#F1` (R004 reescrito sobre la decisión del stakeholder — sin captura dentro del proyecto, magnitud Moderada P3×I2=6 y transferida a STK-001; Document Control a It-3 y nodo del diagrama sin iteración en el título).
2. Respetar la precedencia del ciclo: la Visión (G1) publica sus dos correcciones antes de que el custodio de trazas revise las ocho aristas Realizes contra la Vista Lógica corregida (`Software Architecture Document#F3`, G4).
3. Incorporar la decisión del stakeholder de la segunda convocatoria en el plan: la comprobación de BG-001 se hace fuera del proyecto, una vez entregado, como verificación retrospectiva — ninguna etapa del ciclo de vida la alberga; R004 queda como el riesgo de esa comprobación, transferida a STK-001.
4. La Lista de Riesgos mantiene su registro vigente: las siete aristas `DependsOn` de R001..R005 quedan limpias, verificadas contra el árbol de trazas; el cambio de significado de R004 quedó declarado en el grafo y su única arista (R004 → BG-001) sostiene el nuevo tratamiento.
5. La tercera convocatoria de la puerta LCO juzga los artefactos corregidos: el objetivo de It-3 es que la tercera revisión encuentre LCO-2, LCO-3 y LCO-8 en MET con los siete hallazgos cerrados por la lente que los emitió, y sancione el cierre de la fase de Inception.
## Plan and Milestones
Secuencia de hitos a lo largo del proyecto — LCO cierra Inception, LCA cierra Elaboration, IOC cierra Construction, PR cierra Transition.

```plantuml
@startgantt PortalRoadmapUnanchored
title Hoja de ruta del ciclo 3+2+3+1 — la fecha de arranque no existe; las barras marcan orden, no calendario

-- Inception --
[It-1: línea base del proyecto — REV-01: 10 hallazgos, sanción denegada] lasts 1 day
[It-2: corrección REV-01 — REV-02: 10 cierres, 7 abiertos, sanción denegada] lasts 1 day
[It-3: siete correcciones de cita y de custodia — única precedencia G1 antes de G4] lasts 1 day
[Tercera convocatoria de la puerta humana LCO] lasts 1 day
[Tercera convocatoria de la puerta humana LCO] is colored in #F8CBAD
-- Elaboration --
[E1: sustitutos OIDC/LDAP, PoC si dispara (R001, R003), detalle de los 10 CU restantes] lasts 1 day
[E2: arquitectura ejecutable + validación humana CON-027 de Infraestructura y RRHH] lasts 1 day
[Puerta humana LCA] lasts 1 day
[Puerta humana LCA] is colored in #F8CBAD
-- Construction --
[C1: fichajes — UC-001..UC-005, flujo A1 + idempotencia (AC-001, AC-005)] lasts 1 day
[C2: noticias — UC-006..UC-010, ciclo completo + auditoría (AC-002)] lasts 1 day
[C3: directorio — UC-011, UC-012 + rendimiento NFR-001/002 (AC-003)] lasts 1 day
[Puerta humana IOC] lasts 1 day
[Puerta humana IOC] is colored in #F8CBAD
-- Transition --
[T1: despliegue en producción, aceptación y cierre] lasts 1 day
[Puerta humana PR — una sola pregunta al stakeholder] lasts 1 day
[Puerta humana PR — una sola pregunta al stakeholder] is colored in #F8CBAD

note bottom
  AC-004 y BG-003 no esperan ninguna puerta: resultado de negocio posterior,
  medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera
  del proyecto (decisión del stakeholder, primera convocatoria).
  La comprobación de BG-001 se hace fuera del proyecto, una vez entregado,
  como verificación retrospectiva — ninguna etapa del ciclo de vida la
  alberga (decisión del stakeholder, segunda convocatoria; R004).
  Puertas humanas (salmón): días de cola REGISTRADOS al ocurrir, nunca
  pronosticados (R005 — medidos: 0,49 días en la 1a convocatoria;
  0:43:57 en la 2a; la tercera se registra al ocurrir).
  Igual duración de barras = orden y frontera de fase:
  CON-023 prohibe inventar duraciones por tramo.
end note
@endgantt
```

### Hoja de ruta gruesa: secuencia de iteraciones y puertas humanas

- **Total: 9 iteraciones (3+2+3+1)** — dentro de la regla 6±3. La sanción denegada de REV-02 materializó otra vez la contingencia declarada de R005 («el remedio es otra iteración») y abre la tercera iteración de Inception; las demás fronteras quedan como en It-2 — los 7 hallazgos del ledger son correcciones de cita y de custodia, no replanteo del proyecto (el stakeholder confirmó el alcance sin matices: LCO-1 MET, dos veces confirmado).
- Regla de perfil de goma aplicada al RECUENTO (no al gasto): 3 en Inception porque dos convocatorias de la puerta dejaron siete defectos de cita y de custodia con la línea base estable; 2 en Elaboration porque la arquitectura es el único frente técnico nuevo (OIDC+LDAP con sustitutos y el flujo offline A1 de UC-001); 3 en Construction por tres familias de CU con un ciclo de vida estable cada una; 1 en Transition porque el despliegue lo opera Infraestructura y no hay formación de usuarios.
- La comprobación de BG-001 la mide el stakeholder fuera de este proyecto, una vez entregado, como verificación retrospectiva: ninguna etapa del ciclo de vida la alberga y ningún criterio de este plan la programa (R004).
- El plan fino de Elaboration E1 se compone al entrar en Elaboration — no se planifica más allá del horizonte; la frontera de fase del Gantt es el compromiso grueso.

### Cadena crítica de Inception It-2: los tramos del Project Manager

```plantuml
@startuml PortalIt2_ManagementChain
title Inception It-2 — cadena del tramo del Project Manager: prioridades del orden confirmado del Review Record REV-01 que tocan este plan, hasta la segunda convocatoria de la puerta LCO

|#LightBlue|ProjectManager|
start
:Incorpora la decisión del stakeholder al Iteration Plan:
AC-004/BG-003 resultado de negocio posterior, medido por STK-002
fuera del proyecto — ningún hito del ciclo de vida se bloquea (PLAN F1, gestión);
:Retira del plan los estados «listo» no verificados:
la tabla de tramos remite al Document Control de cada artefacto
y al Review Record, dueños de ese estado (PLAN F2, Menor);
:Actualiza la hoja de ruta gruesa a 2+2+3+1 (8 iteraciones totales):
la sanción denegada materializó la contingencia declarada de R005;
:Registra en la Lista de Riesgos lo ya cerrado por restricción declarada:
la cola humana de la segunda convocatoria es R005, no un riesgo nuevo;
|#LightYellow|ReviewCoordinator|
:Segunda convocatoria de la puerta LCO — las 10 acciones del ledger
reconciliadas una a una en el orden confirmado (cola humana se registra al ocurrir, R005);
stop

note right
  El Review Record fija la precedencia global de It-2 (el Crítico va
  primero; la Vista Lógica consume la columna de volatilidad) — tramos
  del System Analyst, Software Architect, Change Control Manager y
  Test Manager, en la tabla de tramos de abajo. Ningún gasto por tramo
  anotado: CON-023 — sin presupuesto declarado, sin tope impuesto, el
  gasto se mide al ocurrir y la Iteration Assessment lo registra.
end note
@enduml
```

Profundidad de la cadena: 4 estiramientos secuenciales del agente más el tramo humano de revisión, cada reloj aparte (CON-023). Sin cifras de gasto anotadas: ningún tramo de It-2 ha medido su consumo y ninguna fase de corrección ha cerrado — el gasto se registra al ocurrir, en la Iteration Assessment del cierre.

### Tramos y propietarios de It-2 (instancia del proceso del Development Case, orden confirmado del Review Record REV-01)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record REV-02, dueños de ese estado; esta tabla no declara ninguno (corrección del hallazgo PLAN F2).

| Orden | Trabajo (etapa del proceso de Inception) | Propietario | Produce |
|---|---|---|---|
| 1 | Retirar de la Supplementary Specification la auditoría del destacado y alinear NFR-003 con la lista cerrada del stakeholder | System Analyst | Supplementary Specification corregido |
| 1 | Retirar el rastro heredado: COMP-003 del SAD y el objeto verificable del TES | Software Architect, Test Manager | SAD y TES sin la auditoría declinada |
| 1b | Publicar una sola volatilidad por UC, UC-001 en High, columna fuente única | System Analyst | Use-Case Model corregido |
| 2 | Rehacer la Vista Lógica del SAD sobre el eje de cambio — después de la columna de volatilidad | Software Architect | SAD corregido |
| 3 | Publicar el artefacto Change Request: ledger operativo y régimen de etiquetas cr:* | Change Control Manager | Change Request |
| 4 | Incorporar al Iteration Plan la decisión AC-004/BG-003 y los estados verificables de los tramos (este documento) | Project Manager | Iteration Plan corregido |
| 5 | Retirar la cifra de esfuerzo de prueba o marcarla `[ASSUMPTION]` con la base nombrada | Test Manager | Test Evaluation Summary corregido |
| 6 | Menores sin bloqueo: trazabilidad del SAD (`#F2`), recuento del TES (`#F2`), fundamento del Modelo de Datos en el DC (`#F1`), estados del plan (PLAN F2) | Software Architect, Test Manager, Process Engineer, Project Manager | Cada artefacto corregido en los puntos que su hallazgo nombra |
| 7 | Segunda convocatoria de la puerta LCO: los 10 hallazgos reconciliados uno a uno | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record REV-02; cola humana registrada al ocurrir (R005) |

### Cadena crítica de Inception It-3: los tramos del Project Manager

```plantuml
@startuml PortalIt3_ManagementChain
title Inception It-3 — cadena crítica del tramo del Project Manager: de la varianza REV-02 a la tercera convocatoria de la puerta LCO

|#LightBlue|ProjectManager|
start
:Cargar el Review Record REV-02 de forma dirigida:
ledger consolidado — 7 hallazgos; dos en artefactos propios
(Iteration Plan#F2, Risk List#F1 gestión y Menor);
:Reescribir el tratamiento de R004 sobre la decisión del stakeholder:
sin captura dentro del proyecto, magnitud recalculada (Moderada, P3×I2=6),
transferida a STK-001 (Risk List#F1 gestión);
:Actualizar Document Control del registro y nodo del diagrama:
It-3, sin iteración en el título (Risk List#F1 técnica, Menor);
:Actualizar el ciclo a 3+2+3+1 y componer el plan fino de It-3:
siete tramos, una sola precedencia, ningún gasto anotado (CON-023);

fork
  |#MediumSpringGreen|SystemAnalyst|
  :G1 — Visión: retirar la columna Volatilidad de Features
  y el supuesto de la línea base de BG-001
  (dos correcciones, mismo turno);
fork again
  |#LightBlue|ProjectManager|
  :G2 — citas propias ya corregidas: tabla de CU sin valor de
  volatilidad (UC-011 High, UC-012 Low leídos en la columna única)
  y registro de riesgos reescrito;
fork again
  |#LightBlue|TestManager|
  :G3 — cuatro High reales (UC-001, UC-004, UC-005, UC-011)
  en los insumos de prueba de Elaboration;
end fork

|#MediumSpringGreen|SystemAnalyst|
:G4 — única precedencia: revisar las 8 aristas Realizes SUSPECT
contra la Vista Lógica corregida, con fecha de custodia en la tabla
(Software Architecture Document#F3 — solo después de G1);

|#LightYellow|ReviewCoordinator|
:Tercera convocatoria de la puerta humana LCO:
los 7 hallazgos del ledger reconciliados uno a uno
— cola registrada al ocurrir, jamás pronosticada (R005, CON-023);
stop

note right
  Sin duración por tramo ni gasto por tramo: CON-023 — se mide al ocurrir
  y la Iteration Assessment del cierre lo registra.
  Un solo remedio si la puerta rehúsa: otra iteración — nunca recorte de
  alcance declarado ni aumento de paralelismo (CON-023, CON-032).
end note
@enduml
```

Profundidad de la cadena: 4 estiramientos secuenciales del agente del Project Manager más el fork de las tres correcciones y el tramo humano de revisión, cada reloj aparte (CON-023). Sin cifras de gasto por tramo: ningún tramo de It-3 ha medido su consumo y ninguna fase ha cerrado desde el comienzo de It-3 — el gasto se registra al ocurrir, en la Iteration Assessment del cierre.

### Tramos y propietarios de It-3 (instancia del proceso del Development Case, orden consolidado del Review Record REV-02)

Estado de los tramos: la puerta juzga el artefacto, no el tramo — el estado verificable de cada artefacto es el que registran su Document Control y el Review Record, dueños de ese estado; esta tabla no declara ninguno.

| Orden | Trabajo (etapa del proceso de Inception) | Propietario | Produce |
|---|---|---|---|
| 1 | Corregir la tabla de CU de este plan: sin valor de volatilidad propio — solo tratamiento, remitiendo a la columna única del Use-Case Model (UC-011 High, UC-012 Low se leen en la fuente); corregir la frase que declara no reproducirla | Project Manager (hecho en este turno) | Iteration Plan corregido — `Iteration Plan#F2` |
| 1 | Reescribir el tratamiento de R004 y el Document Control del registro (tramos de riesgo ya ejecutados en este turno — ver secciones de la Lista de Riesgos) | Project Manager | Risk List corregido — `Risk List#F1` (gestión y técnica) |
| 2 (G1) | Retirar la columna Volatilidad de la tabla Features del Vision — juicio arquitectónico que ese artefacto no posee — y sustituirla por la remisión al UC que realiza cada función; retirar el `[ASSUMPTION]` de la línea base de BG-001 y escribir la decisión del stakeholder (dos correcciones, mismo turno) | System Analyst | Vision corregido |
| 3 (G2, paralelo) | Sustituir las cuatro menciones a «único CU en Volatility: High» por los cuatro reales (UC-001, UC-004, UC-005, UC-011) y corregir los insumos de prueba de Elaboration para que nombren el detalle de los cuatro High, además de UC-009 y UC-010 por la invariante CON-009 | Test Manager | Test Evaluation Summary corregido |
| 4 (G4, tras G1) | Revisar las ocho aristas `Realizes` SUSPECT (UC-002..UC-005 → COMP-002, UC-006..UC-008 → COMP-003, UC-011 → COMP-004) contra la Vista Lógica corregida y declararlas limpias, con fecha de revisión del custodio en la tabla | System Analyst (custodio de trazas) | Software Architecture Document — `Software Architecture Document#F3` |
| 5 | Tercera convocatoria de la puerta LCO: los 7 hallazgos del ledger reconciliados uno a uno | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record REV-03; cola humana registrada al ocurrir (R005) |
| 6 | Iteration Assessment del cierre de It-3 (punto de evaluación posterior a la revisión, por diseño del proceso) | Project Manager | Iteration Assessment actualizada |

### Plan fino de It-3: los siete tramos hasta la puerta

```plantuml
@startgantt PortalIt3_FinePlan
title Plan fino de Inception It-3 — siete correcciones de cita y custodia; sin fecha de arranque, sin duración inventada (CON-023)

-- Correcciones de cita (G2 del Project Manager, G3 del Test Manager) --
[**Iteration Plan#F2** — tabla de CU sin valor de volatilidad propio: UC-011 High, UC-012 Low en la columna única] lasts 1 day
[**Risk List#F1 gestión** — R004 sin captura dentro del proyecto; magnitud y propietario recalculados] lasts 1 day
[**Risk List#F1 técnica** — Document Control a It-3; nodo del diagrama sin iteración en el título] lasts 1 day
[**Test Evaluation Summary#F3** — los cuatro High reales en los insumos de Elaboration] lasts 1 day
-- Visión (G1, System Analyst) --
[**Vision#F1** — columna de volatilidad retirada de Features; supuesto de BG-001 sustituido por la decisión] lasts 1 day
-- Custodia de trazas (G4, después de G1) --
[**Software Architecture Document#F3** — revisión de las ocho aristas Realizes SUSPECT contra la Vista Lógica corregida] lasts 1 day
-- Puerta --
[Tercera convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] lasts 1 day
[Tercera convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] is colored in #F8CBAD

note bottom
  Sin fecha de arranque (CON-023): CON-032 declara el remedio — otra iteración;
  los días de cola de la puerta se REGISTAN al ocurrir, jamás pronosticados
  (R005: 0,49 días en la 1a convocatoria; 0:43:57 en la 2a).
  El orden de las filas es la única precedencia del Review Record: G1 cierra
  antes de G4; los demás tramos son correcciones de cita independientes.
  Ningún gasto por tramo anotado: CON-023 — se mide al ocurrir,
  la Iteration Assessment del cierre lo registra.
end note
@endgantt
```

## Resources
El perfil de roles por fase sale del proceso del Development Case (fases y etapas del IARI DEVELOPMENT PROCESS, con las inactividades registradas: BusinessProcessAnalyst y CapsuleDesigner no trabajan en este proyecto).

```plantuml
@startuml PortalRoleProfileRoadmap
title Perfil de roles por ciclo — los roles del proceso se abren fase a fase; ninguno se asigna antes de su fase
left to right direction
skinparam packageStyle rectangle

package "Inception (It-1-It-2)" {
  [ProjectManager]
  [SystemAnalyst]
  [ProcessEngineer]
  [SoftwareArchitect]
  [Integrator]
  [DeploymentManager]
  [ConfigurationManager]
  [ChangeControlManager]
  [TestManager]
  [Reviewer]
  [BusinessReviewer]
  [ManagementReviewer]
  [ReviewCoordinator]
}
package "Elaboration (E1-E2)" {
  [ReqSpec]
  [UIDesigner]
  [Designer]
  [Implementer]
  [CodeReviewer]
  [TestDesigner]
  [TestAnalyst]
  [Tester]
}
package "Construction (C1-C3)" {
  [TechnicalWriter]
}
[ProjectManager] .> [SystemAnalyst] : sigue en todas las fases
[SoftwareArchitect] .> [Designer] : E y C
[Integrator] .> [Implementer] : E y C
[TestManager] .> [TestDesigner] : E, C y T
@enduml
```

- Inception: los roles de la cadena crítica y de los tramos listados en Plan and Milestones. Sin Implementer: el trabajo de SCM de Inception lo ejecuta el Integrator (etapa Acondicionamiento del entorno de build); el Implementer entra en Elaboration (arquitectura ejecutable). Sin Tester: la fase de Test de Inception trabaja a intensidad Low con Test Manager (el Plan de Pruebas no disparó — el alcance de pruebas de cada iteración lo fija el plan); Test Designer y Tester entran en Elaboration. Sin Deployment Manager ni Configuration Manager como tramos de It-2: sus documentos (DEPLOYMENT_STRATEGY, BRANCHING_STRATEGY) quedaron en línea base en It-1 — sus roles vuelven en Elaboration y Construction conforme al proceso.
- Elaboration y Construction: los roles de la secuencia del proceso en cada fase (Elaboration añade Requirements Specifier, UI Designer, Designer, Implementer, Code Reviewer y la cadena de Test; Construction añade Technical Writer; el Database Designer solo entra si el disparador del Modelo de Datos salta en su re-evaluación por iteración — It-2 lo re-evaluó y no salta: ORACLE en la verificación de este mismo ciclo).
- No hay sizing: el único reloj del proyecto es el gasto de agente medido en tokens y tiempo transcurrido por fase cerrada, y los días de cola humanos de cada puerta (R005) — ambos se registran al ocurrir, nunca se presupuestan (CON-023).

## Use Cases and Scenarios Addressed
La iteración analiza la totalidad del alcance declarado — el conjunto seleccionado es la lista completa. Los 12 CU quedaron detallados o encuestados en It-1; la única modificación en It-2 es la columna de volatilidad (una sola volatilidad por UC, UC-001 en High — `Use-Case Model#F1`, System Analyst):

| CU | Nombre | Fuente | Tratamiento |
|---|---|---|---|
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Detalle completo (flujo principal + A1 offline + A2 duplicado + A3 par incompleto). Volatilidad High (corrección REV-01: es el objeto de R003 y el único comportamiento distribuido del sistema) — el insumo de la Vista Lógica del SAD |
| UC-002..UC-008 | Fichajes y noticias: encuesta | FR-002..FR-008 | Encuesta (prioridad Must) |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo (invariante global CON-009); volatilidad Medium |
| UC-010 | Destacar noticia | FR-010 | Encuesta (Must); volatilidad Medium — misma invariante CON-009 |
| UC-011 | Buscar empleados en el directorio | FR-011 | Encuesta (Must); volatilidad Medium por R001 |
| UC-012 | Asignar categoría del trabajador | FR-012 | Encuesta (Must); volatilidad Medium — lista cerrada CON-010 |

La columna de volatilidad corregida es la fuente única — este plan ya no la reproduce como insumo; la cita (UC-001 High es el ancla que la Vista Lógica del SAD consume, SAD F1). Los detalles de Inception fijan la frontera: UC-001 y UC-009 son los dos CU arquitectónicamente significativos; los 10 restantes reciben detalle en Elaboration (E1). El mapeo de la implementación por iteración de Construction está en la hoja de ruta gruesa.

## Evaluation Criteria

### Cobertura de los criterios de aceptación declarados (AC-001..AC-005)

| AC | Evidencia que lo cierra | Producción iterativa |
|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda ni de RRHH ni del equipo — demostración del sistema desplegado | Construction C1 (ejecutable + Test) y Transition T1 (verificación final) |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica — demostración en el sistema desplegado | Construction C2 (ejecutable + Test) y Transition T1 |
| AC-003 | Cualquier empleado encuentra teléfono o email de un compañero en menos de 10 s — medición en el sistema desplegado | Construction C3 (rendimiento + Test) y Transition T1 |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación — **no es compuerta de ningún hito del proyecto**: resultado de negocio posterior al proyecto, medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera del proyecto; el hito PR se cierra sin esperar la ventana de 3 meses (decisión del stakeholder, incorporada en It-2 — corrección de `Iteration Plan#F1`, lente de gestión) | Fuera del ciclo de vida — ventana posterior a la entrega (CON-028); se registra en la revisión del hito PR como seguimiento de negocio |
| AC-005 | Un fichaje con la red caída hasta 5 min no se pierde, con la hora exacta de la pulsación y sin duplicados — Test de integración del flujo A1 contra navegador real (R003) | Elaboration E1/E2 (si el PoC dispara, primer banco de ensayo del mecanismo) y Construction C1 (cobertura de Test); verificación final en Transition T1 |

BG-003 comparte el destino de AC-004 (medición por STK-002 fuera del proyecto); BG-001 (menor, transferido a STK-001 — R004) y BG-002 (criterio operable dentro de Construction) conservan su lugar en el Vision, no en este plan.

### Criterios de salida propios de Inception It-2

1. Los 10 hallazgos del ledger REV-01 quedan corregidos en artefactos, cada uno por su propietario y en el orden confirmado — el Crítico (Supplementary Specification#F1) primero, con su arrastre retirado del SAD y del TES.
2. El Change Request (ledger) existe como artefacto con su régimen de etiquetas `cr:*` — el criterio LCO-7 deja de estar en NO MET.
3. La columna de volatilidad publica una sola volatilidad por UC con UC-001 en High (`Use-Case Model#F1` cerrado) y la Vista Lógica del SAD re-hecha sobre ella después (`Software Architecture Document#F1`).
4. Ningún criterio de este plan coloca AC-004/BG-003 dentro del ciclo de vida — cerrado por la decisión del stakeholder arriba.
5. El Project Manager declara el estado verificable de cada tramo (nunca «listo» sin la verificación detrás — PLAN F2 cerrado).
6. Los cuatro menores (SAD #F2, TES #F2, DC #F1, PLAN F2) corregidos en los puntos que sus hallazgos nombran.
7. Los 8 criterios LCO de la revisión quedan MET en la segunda convocatoria: los tres NO MET de It-1 (LCO-6, LCO-7, LCO-8) y los dos PARCIAL (LCO-4, LCO-5) — el Review Record REV-02 lo registra.
8. El Project Manager registra el Plan de It-2 y la Lista de Riesgos como insumo de la evaluación de cierre It-2, con el gasto de agente medido (tokens + tiempo) y los días de cola humanos de la segunda convocatoria, cada reloj aparte (CON-023).