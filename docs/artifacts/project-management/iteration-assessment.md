## Document Control

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 1 (Ciclo 1) |
| Estado | Registrado — evaluación de cierre de la iteración, escrita después de la revisión de la puerta LCO |
| Hito objetivo | Lifecycle Objectives (LCO) |
| Veredicto registrado | LCO: iteration REQUIRED (Review Coordinator, evento REV-01) — el stakeholder confirmó el alcance y negó la sanción de avance; este documento registra la evaluación, no decide ni reabre el veredicto |

## Iteration Objectives Reached

Los cuatro objetivos planificados para la fase, evaluados contra el Review Record (REV-01) y el Test Evaluation Summary — juicio propio del Project Manager, no recálculo del veredicto:

| Objetivo planificado | Resultado | Evidencia |
|---|---|---|
| Definir el alcance del proyecto | **Alcanzado** | 13 FR refinan a UC-001..UC-012 con trazabilidad verificada en el árbol (35 raíces, 109 nodos, 0 aristas SUSPECT, 0 hojas); las once exclusiones publicadas en el Vision; cero derivaciones promovidas en silencio — el único intento (la auditoría del destacado) fue detectado y declinado por el stakeholder |
| Identificar los riesgos críticos | **Alcanzado** | Risk List aprobado por las tres lentes sin hallazgo: R001..R005 puntuados en la escala del Development Case, magnitud como banda del producto P×I, aceptación de R001/R002/R005 anclada en CON-032, R003 con la etapa que elimina su causa, R004 transferida a STK-001 |
| Ajustar el proceso de desarrollo | **Alcanzado con un defecto pendiente** | Development Case aprobado por dos lentes; sus dos veredictos de clasificación (no business-process-led, no real-time) verificados contra el alcance; resta `Development Case#F1` (Menor: fundamentar el disparador del Modelo de Datos sobre las cuatro familias reales), no bloqueante |
| Establecer la viabilidad | **Alcanzado como esbozo factible — no como línea base consumible** | La lente de gestión lo dice en sus términos: "el esbozo es factible y el alcance es el correcto; lo que falta es que la línea base sea consumible". La sanción negada no cuestiona la viabilidad: exige una iteración de corrección |

El objetivo de alcance —el que la puerta juzga primero— cerró limpio. Los tres hallazgos del cierre están en la calidad de los artefactos intermedios (volatilidad, partición de subsistemas, cifras sin fuente) y en el gobierno del cambio (ledger ausente), no en la frontera declarada: el stakeholder la confirmó sin matices.

## Adherence to Plan

**Gasto medido de la fase** (`CON-023` — dos relojes, jamás sumados; sin presupuesto declarado, sin tope impuesto, y el alcance declarado sin recorte ni aplazamiento):

| Moneda | Valor |
|---|---|
| Trabajo del agente — tokens | 12.272.521 |
| Trabajo del agente — tiempo transcurrido | 1:06:52 |
| Participaciones del stakeholder | 22 |
| Cola humana de la puerta LCO | 0,49 días de espera — primer valor medido de R005; el registro excluye la puerta de aprobación de cierre de iteración, que no se mide |
| Superficie de artefactos | 10 artefactos, 105.717 caracteres; Review Record 105.077 |
| Llamadas al agente | 17 |

```plantuml
@startuml PortalIt1_MetricsModel
title Inception It-1 - medicion con proposito: objetivo -> metrica -> medida primitiva, con los unicos datos medidos del proyecto (CON-023); los dos relojes jamas se suman
skinparam shadowing false
skinparam classAttributeIconSize 0

class "It-1: linea base de Inception" as IT <<iteracion>> {
  criterios de salida 1..8
}

class "Objetivo de medicion 1 - cerrar la puerta LCO" as GO1 <<meta>> {
  decision habilitada: sancionar o repetir la iteracion
}

class "Metrica 1: hallazgos del Review Record" as ME1 <<metrica>> {
  abiertos por severidad
}

class "Medida 1: 1 Critical + 5 Major + 4 Minor abiertos\nVision y Risk List: 0" as PR1 <<medida>> {
  fuente: Review Record REV-01 - 9946 caracteres
}

class "Objetivo de medicion 2 - validar R005 (cola humana)" as GO2 <<meta>> {
  decision habilitada: acotar el riesgo de las puertas
}

class "Metrica 2: dias de cola humano de la puerta LCO" as ME2 <<metrica>> {
  dias de espera, jamas horas de trabajo
}

class "Medida 2: 0,49 dias de cola del stakeholder en la\nprimera convocatoria (medida, excluida del gasto)" as PR2 <<medida>> {
  fuente: tiempo del agente 1:06:52 - el otro reloj, aparte
}

class "Objetivo de medicion 3 - pronosticar It-2 desde lo medido" as GO3 <<meta>> {
  decision habilitada: plan de It-2 sin caja ni prevision (CON-023)
}

class "Metrica 3: gasto de agente de Inception" as ME3 <<metrica>> {
  tokens y tiempo transcurrido de la fase, aparte de la cola
}

class "Medida 3: 12.272.521 tokens - 1:06:52 de agente -\n17 invocaciones - 22 interacciones del stakeholder" as PR3 <<medida>> {
  fuentes: 10 artefactos (105.717 caracteres), 10 hallazgos,
  build success (run 48380359101), cobertura de revision 90 %
}

IT -- GO1 : se evalua con
IT -- GO2 : se evalua con
IT -- GO3 : se evalua con

GO1 -- ME1 : se cumple con
ME1 -- PR1 : se lee de

GO2 -- ME2 : se cumple con
ME2 -- PR2 : se lee de

GO1 -- GO2 : la sancion negada y la cola humana son fenomenos distintos
ME2 .. PR3 : jamas se suma al gasto del agente

GO3 -- ME3 : se cumple con
ME3 -- PR3 : se lee de

note bottom of IT
  Cada fila existe porque una decision la usa (regla de medicion con proposito).
  Inception cierra y sus datos medidos reemplazan toda cuota supuesta:
  el gasto no se partio por suposicion - se midio (CON-023, politica de dos monedas).
end note
@enduml
```

**Desviaciones respecto al plan, cada una con su causa raíz y el ajuste que fuerza en It-2 — registrado en el mismo paso:**

| Varianza | Desviación | Causa raíz | Ajuste en It-2 |
|---|---|---|---|
| V1 | El criterio de salida 6 del propio plan quedó incumplido: el artefacto Change Request no existe ni como artefacto ni como entrada en el tracker (`Iteration Plan#F1`, lente técnica) | El tramo del Change Control Manager se ejecutó sin materializar su artefacto antes de la puerta: el tramo corrió, el artefacto no | El CCM lo publica en It-2 con el ledger operativo y el régimen `cr:*` (prioridad 3 del orden confirmado); en adelante, cada corrección ordenada por la puerta entra en el ledger en lugar de circular solo como hallazgo |
| V2 | AC-004 y BG-003 quedaron asignados como criterios de salida de Transition T1 — una iteración que termina antes de que empiece la ventana de 3 meses de BG-003, y ningún rol nombrado para medir después de la entrega (`Iteration Plan#F1`, lente de gestión; la planificación ya había deslizado una ventana a un tramo que cierra antes de que empiece) | El plan trató una métrica de negocio posterior al proyecto como verificable dentro del ciclo de vida | Criterio 7 de la tabla de abajo reescrito como se registra más abajo, con la decisión del stakeholder: la adopción la mide STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera del proyecto; ningún hito del ciclo de vida se bloquea por ella — el hito PR cierra sin esperar la ventana |
| V3 | La tabla de tramos declaró estados "listo (comprobado en S1)" para tres artefactos que la puerta rechazó por hallazgos (`Iteration Plan#F2`) | Expectativa publicada como estado dentro del propio plan, sin la verificación que decía haber hecho | It-2 publica el estado verificable de cada tramo o remite al Document Control de cada artefacto y al Review Record, dueños de ese estado |

La sanción negada materializó la contingencia declarada de R005 ("el remedio es otra iteración") por primera vez en el proyecto: la hoja de ruta pasa de 1+2+3+1 a **2+2+3+1** (8 iteraciones en total, dentro de la regla 6±3) y el plan fino de Elaboration se compone al entrar en Elaboration, a partir de este gasto medido.

## Use Cases and Scenarios Implemented

La iteración define el alcance de los CU, no su producto: Inception no produce código de los 12 CU y el Test Evaluation Summary declara expresamente que el veredicto de calidad del producto no se emite en esta fase.

| CU | Nombre | Fuente | Producción de It-1 |
|---|---|---|---|
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Detalle completo: flujo principal + A1 offline + A2 duplicado + A3 par incompleto |
| UC-002..UC-008, UC-010..UC-012 | Encuesta del alcance (10 CU) | FR-002..FR-010, FR-012 | Encuesta con prioridad Must y volatilidad por CU (columna a corregir en It-2: una sola volatilidad, UC-001 en High) |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo: invariante global CON-009 |
| AC-001..AC-003, AC-005 | Mapa de verificación | Work Order | Fase de verificación y método asignados por AC en el plan |
| AC-004, BG-003 | Medición de adopción | Work Order | Decisión del stakeholder registrada: resultado de negocio posterior, medido por STK-002 fuera del proyecto |

## Results Relative to Evaluation Criteria

Los ocho criterios de salida que It-1 declaró, uno por línea (los primeros dos criterios se cumplen; el estado de cada artefacto lo fija la Disposition del Review Record, no este documento):

| # | Criterio de salida de It-1 | Resultado | Evidencia |
|---|---|---|---|
| 1 | Vision, Use-Case Model y Especificación Complementaria en línea base: 12 CU trazados 1:1, mecanismos transversales fuera del modelo | Parcial — el Vision aprobado sin hallazgo; el modelo tiene una contradicción de volatilidad (`Use-Case Model#F1`) y la especificación un Crítico (`Supplementary Specification#F1`) | Review Record, Disposition |
| 2 | Risk List registra R001..R005 con puntuación, magnitud, estrategia, mitigación y contingencia; la cola humana como riesgo, nunca como estimación | Cumplido | Risk List aprobado por las tres lentes sin hallazgo |
| 3 | SAD candidato: esqueleto de componentes, mecanismos transversales y vista de despliegue interna, política de versiones fijada | Parcial — las vistas existen y son coherentes con las restricciones; la partición por capa no da eje de cambio a Elaboration (`Software Architecture Document#F1`) | Review Record, criterio LCO-5: Parcial |
| 4 | Build corre en la CI del proveedor: una build verde o su estado medido en cada run | Cumplido | Build de la rama por defecto: success — pipeline `.github/workflows/ci.yml`, run 48380359101 sobre `main` |
| 5 | Contratos de repositorio: CONTRIBUTING, BRANCHING_STRATEGY, DEPLOYMENT_STRATEGY | Cumplido | Los tres presentes y legibles en el repositorio |
| 6 | Change Request (ledger) abierto con estados `cr:*` en el SCM | **No cumplido** | Ni el artefacto ni una entrada en el tracker — hallazgo `Iteration Plan#F1` (lente técnica) |
| 7 | El model y el SAD pasan la revisión de la puerta LCO y el Management Reviewer recibe la confirmación del stakeholder | **No cumplido** | `Stakeholder confirmation: CONFIRMED` y `Stakeholder sanction: REFUSED` — tres criterios LCO en NO MET; el remedio declarado por CON-032 es otra iteración |
| 8 | El Project Manager registra el plan y los riesgos como insumo de la evaluación de cierre, con el gasto de agente y los días de cola, cada reloj aparte | Cumplido | Este documento — ambas monedas separadas, ninguna suma |

**Resultados relativos al plan de la iteración:** 3 de 8 criterios cumplidos, 2 parciales, 3 no cumplidos. Ninguna de las tres no-conformidades requiere una nueva decisión del stakeholder — la única decisión pendiente ("¿se audita destacar?") ya fue respondida y su corrección está ordenada —, de modo que It-2 es ejecución de equipo, no reconsideración del proyecto: el alcance declarado queda intacto.

## Test Results

Del Test Evaluation Summary (veredicto de disciplina de pruebas en Inception: misión de proceso satisfecha; el esbozo define un esfuerzo de prueba verificable):

- **Verificabilidad:** los 16 requisitos declarados (13 FR, 3 NFR, 5 AC) quedaron todos clasificados con fase y método de verificación; los 12 CU son verificables contra sus reglas fijadas. Ningún requisito sin camino de verificación.
- **Señales de calidad:** la build de `main` en success (run 48380359101) y el tracker sin issues — el tracker arranca vacío y la cadena de integración funciona; es la única señal de calidad disponible en Inception, que no produce producto.
- **Corrección ordenada sobre este artefacto:** `Test Evaluation Summary#F1` (Mayor) — la cifra "30–50 % del esfuerzo del proyecto" sin fuente se retira o se marca como supuesto en It-2 (prioridad 5); `Test Evaluation Summary#F2` (Menor) — el recuento "13 requisitos" se separa en las tres familias: 13 FR, 3 NFR, 5 AC.
- **Objetivo de prueba prioritario de Elaboration:** la PoC del flujo A1 de UC-001 sobre Chrome y Edge reales con la red realmente cortada (R003, Evitar), si su disparador DC §5.2 salta; el banco incluye entradas LDAP con puesto o extensión vacíos (R001, CON-027).

## External Changes

Sin Petición de Cambio formal: el artefacto Change Request no existe aún (V1) y se publica en It-2 — su ausencia no aplaza el registro de los tres cambios de alcance de esta revisión, que quedan aquí con su decisión:

| Cambio registrado en esta revisión | Efecto sobre el alcance | Propietario del ajuste |
|---|---|---|
| El stakeholder declina la auditoría de destacar y quitar el destacado — «No vamos a auditar destacar una noticia o quitarle el destacado» | Se estrecha: la lista cerrada de NFR-003 queda como la fijó el stakeholder; destacar sigue en alcance como función (FR-010, CON-009), solo su auditoría sale | System Analyst (prioridad 1); arrastre: Software Architect y Test Manager retiran el rastro heredado de COMP-003 y de los objetos verificables |
| El stakeholder fija cómo se verifica AC-004 y BG-003 — el hito PR cierra con la adopción como resultado de negocio posterior, medido por Miguel Torres (STK-002) con el equipo de Infraestructura | Se reasigna fuera del ciclo de vida: ningún hito se bloquea por la ventana de 3 meses | Project Manager (prioridad 4); aviso al Test Manager: AC-004 no es una compuerta de Transition |
| El stakeholder confirma el orden del Review Record tal como está priorizado, empezando por la retirada de la auditoría del destacado | Ningún cambio de alcance: orden de ejecución | Review Coordinator — el orden de Rework Required lo recoge tal cual |

El alcance declarado (13 FR, 3 NFR, 5 AC, 3 BG y las once exclusiones) queda confirmado por el stakeholder sin modificación.

## Rework Required

Trabajo de corrección para It-2 en el orden confirmado por el stakeholder — la cadena de la izquierda registra cada varianza con su corrección; el gantt de abajo fija el orden de ejecución (barras = precedencia del Review Record, no calendario: ninguna duración por tramo está medida y CON-023 prohíbe inventarla, y la cola humana de la puerta se registra al ocurrir — primer valor medido: 0,49 días de cola en la primera convocatoria):

```plantuml
@startuml PortalIt1_AdjustmentChain
title Inception It-1 - de la varianza registrada al ajuste de It-2: cada desviacion con su causa raiz y su correccion en el mismo paso
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

start
:Registrar el veredicto del Review Coordinator (Review Record REV-01):\nsancion del stakeholder REFUSED - Inception requiere otra iteracion;
partition "V1 - gobierno del cambio ausente" #F8CECC {
  :Criterio de salida 6 incumplido:\nel artefacto Change Request no existe (Iteration Plan F1, lente tecnica);
  :Causa raiz - el tramo del Change Control Manager se ejecuto\nsin materializar su artefacto antes de la puerta: el tramo corrio, el artefacto no;
  :Ajuste It-2 - el Change Control Manager publica el Change Request\ncon el ledger operativo y el regimen cr:* (prioridad 3 del orden confirmado);
}
partition "V2 - metrica de negocio asignada dentro del ciclo de vida" #FFF2CC {
  :AC-004 y BG-003 quedaron asignados a Transition T1,\nuna iteracion que termina antes de que empiece la ventana de 3 meses (CON-028);
  :Causa raiz - el plan mapeo un resultado de negocio posterior al proyecto\ncomo si fuera verificable dentro del ciclo de vida;
  :Ajuste It-2 - ninguna compuerta del proyecto se bloquea:\nla adopcion la mide STK-002 (Miguel Torres) con el equipo de\nInfraestructura, fuera del proyecto (decision del stakeholder);
}
partition "V3 - estados publicados sin verificacion" #FFF2CC {
  :La tabla de tramos del plan declaro estados "listo"\nque la puerta no habia verificado (Iteration Plan F2);
  :Causa raiz - expectativa publicada como estado dentro del propio plan;
  :Ajuste It-2 - estado verificable por tramo o remision\nal Document Control de cada artefacto y al Review Record;
}
:La hoja de ruta pasa de 1+2+3+1 a 2+2+3+1 (8 iteraciones en total);\nla Lista de Riesgos recibe el primer valor medido de R005: 0,49 dias de cola;
:Segunda convocatoria de la puerta LCO - las 10 acciones del ledger\nreconciliadas una a una con la lente que las emitio, en el orden confirmado;
stop
@enduml
```

**Acciones con propietario y precedencia** (`CON-023` — sin recorte ni aplazamiento de alcance declarado en ninguna):

| Prioridad | Acción | Propietario | Hallazgo | Enmienda a It-2 |
|---|---|---|---|---|
| 1 | Retirar de la Supplementary Specification la auditoría del destacado; alinear NFR-003 con la lista cerrada del stakeholder, sin marca `[DERIVED]` — la derivación fue declinada, no pendiente | System Analyst | `Supplementary Specification#F1` (Crítico) | Rework Required |
| 1 | Retirar del diseño y de los objetos verificables la auditoría heredada (COMP-003, TES) | Software Architect, Test Manager | Arrastre de `Supplementary Specification#F1` | Rework Required |
| 1b | Publicar una sola volatilidad por UC, UC-001 en High, y avisar al Software Architect | System Analyst | `Use-Case Model#F1` (Mayor) | Rework Required |
| 2 | Rehacer la Vista Lógica sobre el eje de cambio — solo después de la columna de volatilidad | Software Architect | `Software Architecture Document#F1` (Mayor) | Rework Required |
| 3 | Publicar el artefacto Change Request con el ledger operativo y el régimen `cr:*` | Change Control Manager | `Iteration Plan#F1` (lente técnica, Mayor) | Rework Required |
| 4 | Incorporar al Iteration Plan la decisión AC-004/BG-003 — medición por STK-002 fuera del proyecto, ningún hito bloqueado | Project Manager | `Iteration Plan#F1` (lente de gestión, Mayor) | Rework Required |
| 5 | Retirar del Test Evaluation Summary la cifra de esfuerzo de prueba o marcarla `[ASSUMPTION — requires validation]` | Test Manager | `Test Evaluation Summary#F1` (Mayor) | Rework Required |
| 6 | Menores, sin bloqueo: tabla de trazabilidad del SAD (`Software Architecture Document#F2`), recuento del TES (`Test Evaluation Summary#F2`), fundamento del disparador del Modelo de Datos (`Development Case#F1`), estados de tramo del plan (`Iteration Plan#F2`) | Software Architect, Test Manager, Process Engineer, Project Manager | Menores ×4 | Rework Required |

**Lecciones aprendidas para It-2 y Elaboration:** los resultados en verde — Vision, Risk List, Development Case, build, contratos, alcance — no se re-hacen; la corrección toca los cuatro artefactos que la puerta rechazó y nada más. Las dos precedencias del orden (la Vista Lógica consume la columna de volatilidad; el Crítico se corrige antes del resto) invierten su ejecución solo si se quiere reproducir el defecto corregido. El gasto medido de esta fase —la primera del proyecto— es la base de la previsión de It-2 en el plan que la construye: sin caja, sin cifra inventada, sin recorte de alcance declarado. El cambio de régimen operativo que It-2 introduce es que toda corrección ordenada por la puerta entra en el ledger del Change Request: la puerta no vuelve a juzgar una iteración cuyo gobierno de cambios no existe todavía.

@startgantt PortalIt2_CorrectionChain
title Inception It-2 - cadena de correccion hacia la segunda convocatoria de la puerta LCO: barras = orden de ejecucion, no calendario; ninguna duracion medida prevista por tramo

-- Correccion de la linea base --
[Prioridad 1: System Analyst - retirar la auditoria del destacado de la Especializacion Complementaria (Critico SS F1)] lasts 1 day
[Retirada heredada en paralelo: Software Architect y Test Manager quitan la auditoria del destacado de su diseno y de sus objetos verificables] lasts 1 day
[Prioridad 1b: System Analyst - una sola volatilidad por UC, UC-001 en High (Major UCM F1)] lasts 1 day
[Prioridad 2: Software Architect - rehacer la Vista Logica sobre el eje de cambio (Major SAD F1, consume la columna de volatilidad)] lasts 1 day
[Prioridad 3: Change Control Manager - artefacto Change Request con ledger operativo y etiquetas cr:* (Major IP F1)] lasts 1 day
[Prioridad 4: Project Manager - incorporar al Iteration Plan la decision AC-004/BG-003: la mide STK-002 fuera del proyecto (Major IP F1 gestion)] lasts 1 day
[Prioridad 5: Test Manager - retirar o marcar como supuesto la cifra de esfuerzo de prueba (Major TES F1)] lasts 1 day
[Segmento 6 - menores sin bloqueo: trazabilidad del SAD F2, recuento del TES F2, fundamento del Modelo de Datos DC F1, estados del plan IP F2] lasts 1 day

-- Puerta humana --
[Segunda convocatoria de la puerta LCO] lasts 1 day
[Segunda convocatoria de la puerta LCO] is colored in #F8CBAD

note bottom
  Barras de igual duracion = orden del Review Record (confirmado por el stakeholder), no calendario:
  ninguna duracion por tramo esta medida y CON-023 prohibe inventarla. La precedencia no es negociable:
  la Vista Logica consume la columna de volatilidad corregida; el Crtico se corrige antes del resto.
  La cola humana de la puerta (R005) se REGISTRA al ocurrir, nunca se pronostica - primer valor medido:
  la primera convocatoria cerro con 0,49 dias de cola del stakeholder.
end note
@endgantt