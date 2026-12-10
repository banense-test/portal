## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Estado | Registrado — evaluación de cierre de la iteración, escrita después de la segunda revisión del hito LCO |
| Hito objetivo | Lifecycle Objectives (LCO) |
| Veredicto registrado | LCO: iteration REQUIRED (Review Coordinator, REV-02) — el stakeholder reconfirmó el alcance y negó de nuevo la sanción de avance; este documento registra la evaluación, no decide ni reabre el veredicto |

## Iteration Objectives Reached

Los cuatro objetivos planificados para la fase, evaluados contra el Review Record REV-02 (ledger consolidado) y el Test Evaluation Summary — juicio propio del Project Manager, no recálculo del veredicto:

| Objetivo planificado | Resultado | Evidencia |
|---|---|---|
| Definir el alcance del proyecto | **Alcanzado y reconfirmado** | El stakeholder volvió a declarar «Yes» a la aceptación del alcance en esta revisión (LCO-1 en MET); 13 FR → UC-001..UC-012, 0 CU huérfanos, las once exclusiones publicadas; el Use-Case Model y la Especificación Complementaria cerraron la segunda convocatoria sin defecto abierto |
| Identificar los riesgos críticos | **Alcanzado en escala, corrección pendiente en un tratamiento** | R001..R005 puntuados en la escala del Development Case y magnitud como banda del producto; la lente de gestión levantó el defecto del tratamiento de R004 — programa una captura en Transición que el stakeholder asignó fuera del proyecto (`Risk List#F1`, Mayor) — y la lente técnica un Document Control atrasado (`Risk List#F1`, Menor); la escala y el anclaje en CON-032 quedaron sin hallazgo |
| Ajustar el proceso de desarrollo | **Alcanzado** | Development Case sin hallazgo abierto: los seis disparadores opcionales se auditaron uno a uno contra su condición §5.2 y los seis «sin disparo» se sostienen sobre hechos reales (Modelo de Datos: cuatro familias, cinco entidades, sin migración — CON-029) |
| Establecer la viabilidad | **Alcanzado en esencia, línea base aún no consumible** | Viable sí: la lente de gestión sostiene el alcance correcto y el esbozo factible; la sanción denegada de nuevo no cuestiona la viabilidad — exige que la línea base consumible limpie los cinco Mayores restantes (dos en Vision, uno en el SAD, uno en el TES, el de R004) y el Menor |

La estructura del veredicto cambió de forma: los ocho defectos de REV-01 cerraron (incluido el Crítico `Supplementary Specification#F1`, y con él el gobierno de cambios LCO-7 pasó a MET) y la segunda convocatoria solo levantó defectos de cita o de custodia — la columna de volatilidad republicada con valores falsos en tres artefactos, el supuesto de la línea base de BG-001 que sobrevivió a su respuesta, las ocho aristas Realizes SUSPECT y el Document Control del registro. El fondo (alcance, riesgos en escala, proceso, viabilidad técnica por sustitutos) es estable; quedan las copias.

## Adherence to Plan

**Gasto medido de la fase** (CON-023 — dos relojes, jamás sumados; sin presupuesto declarado, sin tope impuesto, y el alcance declarado sin recorte ni aplazamiento en ninguna decisión de la iteración):

| Moneda | Valor |
|---|---|
| Trabajo del agente — tokens | 15.751.037 |
| Trabajo del agente — tiempo transcurrido | 0:58:38 |
| Llamadas al agente | 17 |
| Interacciones con el stakeholder | 19 |
| Cola humana de la puerta LCO | 0:43:57 de espera en la segunda convocatoria (~0,03 días) — segundo valor medido de R005; el registro excluye siempre la puerta de aprobación de cierre de iteración, que no se mide |
| Superficie de artefactos | 11 artefactos, 289.552 caracteres; Review Record 125.368 |

It-1 cerrada: 12.272.521 tokens, 1:06:52, 17 invocaciones, 22 interacciones, 0,49 días de cola. Dos fases cerradas aportan los únicos datos de previsión que el plan de It-3 construye — sin cifra supuesta en ningún plan (CON-023).

```plantuml
@startuml PortalIt2_MetricsModel
title Inception It-2 - medicion con proposito: objetivo -> metrica -> medida primitiva, con los unicos datos medidos del proyecto (CON-023); los dos relojes jamas se suman
skinparam shadowing false
skinparam classAttributeIconSize 0

class "It-2: iteracion de correccion, cerrada tras la segunda convocatoria (REV-02)" as IT <<iteracion>> {
  cuatro objetivos de fase
  ocho criterios de salida 1..8
}

class "Objetivo de medicion 1 - cerrar la puerta LCO en la tercera convocatoria" as GO1 <<meta>> {
  decision habilitada: sancionar o repetir la iteracion
}

class "Metrica 1: hallazgos abiertos del hito por severidad" as ME1 <<metrica>> {
  fuente: Review Record REV-02, ledger consolidado (125.368 caracteres)
}

class "Medida 1: 0 Criticos - 6 Mayores - 1 Menor\n7 de 7 con propietario y plazo It-3\ncero preguntas de alcance abiertas" as PR1 <<medida>> {}

class "Objetivo de medicion 2 - mantener R005 como riesgo, nunca como estimacion" as GO2 <<meta>> {
  decision habilitada: registrar la cola al ocurrir (CON-023)
}

class "Metrica 2: dias de cola humano por convocatoria" as ME2 <<metrica>> {
  dias de espera, jamas tiempo de agente
}

class "Medida 2: 2a convocatoria 0:43:57 (~0,03 dias)\n1a convocatoria 0,49 dias - acumulado R005: 0,52 dias\nexcluida la puerta de aprobacion de cierre (no se mide)" as PR2 <<medida>> {}

class "Objetivo de medicion 3 - componer It-3 desde lo medido" as GO3 <<meta>> {
  decision habilitada: plan fino sin caja y sin prevision (CON-023)
}

class "Metrica 3: gasto del agente por iteracion cerrada" as ME3 <<metrica>> {
  tokens + tiempo transcurrido, aparte de la cola humana
}

class "Medida 3: tokens 15.751.037 - tiempo 0:58:38\n17 invocaciones - 19 interacciones\nsuperficie 11 artefactos = 289.552 caracteres" as PR3 <<medida>> {
  It-1, fase cerrada: 12.272.521 tokens - 1:06:52
}

IT -- GO1 : se evalua con
IT -- GO2 : se evalua con
IT -- GO3 : se evalua con
GO1 -- ME1 : se cumple con
ME1 -- PR1 : se lee de
GO2 -- ME2 : se cumple con
ME2 -- PR2 : se lee de
GO3 -- ME3 : se cumple con
ME3 -- PR3 : se lee de
ME2 .. PR3 : jamas se suma al reloj del agente

note bottom of IT
  Cada fila existe porque una decision la usa (medicion con proposito).
  Dos iteraciones cerradas y su gasto medido - sin cifra supuesta en plan alguno.
  El remedio del veredicto es la tercera iteracion: nunca recorte de alcance
  (CON-023, CON-032), nunca aumento de paralelismo como palanca.
end note
@enduml
```

**Tendencia con propósito:** la superficie de artefactos creció de 10 a 11 artefactos y de 105.717 a 289.552 caracteres (+174 %) mientras el gasto del agente creció solo +28 % — la relectura del artefacto acumulado domina el gasto, y el Review Record (125.368 caracteres, el 43 % de la superficie) es su mayor consumidor. Cada puerta adicional cuesta re-lecturas más caras: la evidencia directa de que el remedio del veredicto debe ser cerrar defectos, no abrir convocatorias (el gasto rige la previsión, nunca el alcance: CON-023).

**Desviaciones respecto al plan de It-2, cada una con su causa raíz y el ajuste que fuerza en It-3 — registrado en el mismo paso (`PortalIt3_AdjustmentChain` abajo):**

| Varianza | Desviación | Causa raíz | Ajuste en It-3 |
|---|---|---|---|
| D1 | El criterio de salida 7 del plan de It-2 («los 8 criterios LCO quedan MET en la segunda convocatoria: los tres NO MET de It-1 y los dos PARCIAL») quedó incumplido: LCO-2 sigue parcial (trazabilidad con aristas SUSPECT), LCO-8 y LCO-3 no MET | La fase pasó la segunda puerta con los artefactos re-corregidos pero tres citas nuevas levantadas: la columna de volatilidad se corrigió en el Use-Case Model y se republicó falsa en tres lectores; los componentes re-hechos dejaron sus aristas sin custodiar; y la respuesta del stakeholder sobre la línea base de BG-001 llegó en la misma puerta pero los artefactos que la citan se escribieron antes de ella | Seis Mayores y un Menor, propietarios ya asignados, única precedencia G1 antes de G4: los seis de cita se corrigen leyendo el artefacto fuente (Use-Case Model correcto; la decisión del stakeholder, ya dada) en el mismo turno en que se escriben, y el custodio de trazas revisa las ocho aristas después — no hay una sola pregunta para el stakeholder |
| D2 | Las tres acciones del grupo G2 del plan de It-3 no estaban en su propio ledger — era el plan de otra iteración y este documento no las contiene como criterios | El plan de It-2 no pudo comprometer acciones de una revisión que aún no había ocurrido: su criterio de cierre (8) pedía solo plan, riesgo y gasto medido | El plan fino de It-3 se compone al entrar It-3 por los tres propietarios (System Analyst, Test Manager, Project Manager) — sin caja, sin prevision, sin tamaño por tramo |

## Use Cases and Scenarios Implemented

La iteración corregió los insumos del alcance, no su producto: Inception no produce código y el veredicto de calidad del producto sigue sin emitirse hasta que exista producto (Elaboration: PoC).

| CU | Nombre | Fuente | Producción de It-2 |
|---|---|---|---|
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Sin cambio de detalle (fijado en It-1); su volatilidad quedó declarada High por la columna fuente única (`Use-Case Model#F1` cerrado en REV-02) |
| UC-002..UC-008 | Encuesta del alcance | FR-002..FR-008 | Encuesta confirmada por REV-02 sin hallazgo |
| UC-009, UC-010 | Despublicar y destacar noticia | FR-009, FR-010 | Sin hallazgo en REV-02; la auditoría del destacado sigue retirada del alcance (decisión del stakeholder en REV-01), la invariante CON-009 queda como en It-1 |
| UC-011 | Buscar empleados en el directorio | FR-011 | Su volatilidad real es High — la columna corregida del Use-Case Model lo declara; el Iteration Plan y el TES la citaron falsa (Medium) y su corrección es It-3 (`Iteration Plan#F2`, `Test Evaluation Summary#F3`) |
| UC-012 | Asignar categoría del trabajador | FR-012 | Su volatilidad real es Low — la columna corregida lo declara; el Iteration Plan la elevó a «Medium» sin motivo y su corrección es It-3 (`Iteration Plan#F2`) |
| AC-001..AC-003, AC-005 | Mapa de verificación | Work Order | Sin cambio de fase ni método; AC-004 sigue fuera de la vida del proyecto, medido por STK-002 con Infraestructura |

## Results Relative to Evaluation Criteria

Los ocho criterios de salida que el Iteration Plan de It-2 declaró, uno por línea (el estado de cada artefacto lo fija el ledger del Review Record REV-02, no este documento):

| # | Criterio de salida de It-2 | Resultado | Evidencia |
|---|---|---|---|
| 1 | Los 10 hallazgos del ledger REV-01 corregidos en artefactos, cada uno por su propietario y en el orden confirmado — el Crítico primero, con su arrastre retirado del SAD y del TES | Cumplido | Los 10 del ledger REV-01 llevan objeto de resolución y están cerrados por la lente que los emitió; la retirada de la auditoría del destacado está verificada ejecutada en la Especificación Complementaria y en su arrastre (SAD, TES) |
| 2 | El Change Request (ledger) existe como artefacto con su régimen `cr:*` — el criterio LCO-7 deja de estar en NO MET | Cumplido | El ledger está operativo, sin Peticiones de Cambio abiertas; el Issue #2 cerró como CR de registro (`cr:complete`) y LCO-7 pasa a MET en esta convocatoria |
| 3 | Una sola volatilidad por UC con UC-001 en High (`Use-Case Model#F1` cerrado) y la Vista Lógica del SAD re-hecha sobre ella después (`Software Architecture Document#F1`) | Cumplido con un defecto de custodia | La columna fuente única está publicada y la Vista Lógica se rehízo sobre ella — pero las ocho aristas Realizes quedaron SUSPECT tras el rehacerse los componentes (`Software Architecture Document#F3`, Mayor) |
| 4 | Ningún criterio del plan coloca AC-004/BG-003 dentro del ciclo de vida | Cumplido | La tabla de cobertura mantiene AC-004 fuera de toda compuerta; el TES corrigió su fila en el mismo sentido |
| 5 | El Project Manager declara el estado verificable de cada tramo — nunca «listo» sin verificación detrás | Cumplido | La tabla de tramos de It-2 declara ningún estado y remite al Document Control de cada artefacto y al Review Record, dueños de ese estado |
| 6 | Los cuatro menores del ledger REV-01 corregidos en los puntos que sus hallazgos nombran | Cumplido | Trazabilidad del SAD (`#F2`), recuento del TES (`#F2`), fundamento del Modelo de Datos en el DevelopmenCase (`#F1`) y estados del plan (PLAN F2): los cuatro cerrados en REV-02 |
| 7 | Los 8 criterios LCO quedan MET en la segunda convocatoria | **No cumplido** | El veredicto de REV-02: LCO-2 en MET parcial (trazabilidad), LCO-3 y LCO-8 NO MET — seis Mayores y un Menor abiertos; sanción REFUSED — **iteration REQUIRED** |
| 8 | El Project Manager registra el Plan de It-2 y la Lista de Riesgos como insumo de la evaluación de cierre, con el gasto del agente y los días de cola humanos, cada reloj aparte | Cumplido | Este documento — el gasto medido arriba (tokens 15.751.037, tiempo 0:58:38), la cola humana aparte (0:43:57) |

**Resultados relativos al plan de la iteración:** 7 de 8 criterios cumplidos, 1 no cumplido (el criterio de puerta). La sanción negada de nuevo materializa otra vez la contingencia declarada de R005: la fase abre su tercera iteración — nunca recorte de alcance declarado, nunca aumento de paralelismo como remedio.

## Test Results

Del Test Evaluation Summary (insumo que REV-02 evaluó y sobre el que quedó un Mayor):

- **Verificabilidad:** todos los requisitos declarados clasificados con fase y método — 13 FR, 3 NFR, 5 AC; 16 requisitos y 21 objetos exigibles; 12 de 12 CU con cobertura declarada. Ningún requisito sin camino de verificación.
- **Señales de calidad:** build de `main` en success (run 48380359101, commit 48267f79294c5880da48677f9e8038be45f71cde, 2026-12-09T18:59:30Z) y el tracker sin issues — la misma señal de Inception: la cadena de integración funciona; nada de producto que verificar todavía.
- **Defecto abierto sobre este artefacto:** `Test Evaluation Summary#F3` (Mayor, Test Manager, It-3) — el documento declara UC-001 «único CU en Volatility: High» y son cuatro (UC-001, UC-004, UC-005, UC-011 en la columna fuente única), y sus insumos de prueba de Elaboration detallan solo el 001 más los 009/010 Medium: los tres High restantes quedan fuera del detalle de la fase que la columna señala volátil.
- **Objetivo de prueba prioritario de Elaboration (sin cambio):** la PoC del flujo A1 de UC-001 sobre Chrome y Edge reales con la red realmente cortada (R003, Evitar), si su disparador DC §5.2 salta; el banco incluye entradas LDAP con puesto o extensión vacíos (R001, CON-027).

## External Changes

Sin Petición de Cambio: la junta registra ninguna abierta y ninguna nueva en esta convocatoria — los tres cambios registrados por el stakeholder en REV-01 quedan ya integrados y esta revisión añadió dos decisiones, ambas ya integradas o en camino de corrección:

| Cambio registrado en esta revisión | Efecto sobre el alcance | Propietario del ajuste |
|---|---|---|
| El stakeholder reconfirma el alcance y los objetivos declarados («Yes» en la misma pregunta de REV-01) | Ningún cambio: frontera confirmada dos veces | Sin ajuste |
| El stakeholder decide dónde se captura la línea base que BG-001 mide: «esas mediciones las haremos fuera de este proyecto una vez entregado como verificación retrospectiva» | Se estrecha el alcance del equipo: ninguna captura dentro del proyecto — el supuesto del Vision y el tratamiento de R004 se reescriben (`Vision#F1` gestión, `Risk List#F1` gestión, ambos en It-3) | System Analyst y Project Manager |
| El stakeholder rehúsa la sanción de avance (0 Críticos, 4 Mayores de su lente: 0 Críticos de lente propia) | Ningún cambio de alcance — orden de ejecución: la tercera iteración de Inception | Review Coordinator — orden confirmado sin observaciones |

La lista cerrada de auditoría de NFR-003 quedó fijada por decisión del stakeholder en la revisión anterior («no vamos a auditar destacar una noticia o quitarle el destacado») y REV-02 la verificó ejecutada: la función FR-010 y la invariante CON-009 permanecen en alcance, solo su rastro de auditoría está fuera.

## Rework Required

Trabajo de corrección para It-3 en el orden consolidado del Review Coordinator (tres grupos independientes, una sola precedencia G1 antes de G4) — el diagrama registra cada varianza con su causa raíz y su corrección en el mismo paso:

```plantuml
@startuml PortalIt3_AdjustmentChain
title It-2 - de la varianza registrada al ajuste de It-3: una sola precedencia, tres grupos independientes, ninguna duracion por tramo medida
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

start
:Registrar el veredicto de REV-02 en el punto de evaluacion posterior:\nsancion REFUSED (lens: 0 Criticos, 4 Mayores), fase necesita It-3;
partition "Ajuste A - hoja de ruta" #FFF2CC {
  :La ruta pasa de 2+2+3+1 a 3+2+3+1 (9 iteraciones, regla 6+-3):\nla tercera iteracion de Inception es la materializacion de R005;
  :It-3 repite las tres acciones de G2; sin accion propia, el plan de It-3\nqueda en manos de sus tres propietarios (corrector de citas);
}
partition "Ajuste B - citas de este plan (Iteration Plan#F2)" #F8CECC {
  :La seccion UC deja el valor de volatilidad de sus filas:\nsolo tratamiento, remitiendo a la columna unica del Use-Case Model\n(UC-011 High y UC-012 Low - valores que la cita dejo falsos);
  :La frase que decia no reproducir la columna se reescribe\npara describir lo que la tabla hace;
}
:It-3 - tercera convocatoria del hito LCO con los 7 hallazgos del ledger reconciliados;\nG1 cierra antes de G4: la precedencia entre grupos manda;
stop
@enduml
```

**Acciones con propietario y precedencia** (CON-023 — sin recorte ni aplazamiento de alcance declarado en ninguna):

| Grupo | Hallazgo | Acción que lo cierra | Propietario |
|---|---|---|---|
| G1 | `Vision#F1` (lente técnica) | Retirar la columna Volatilidad de la tabla Features del Vision — juicio arquitectónico que ese artefacto no posee — y sustituirla por la remisión al UC que realiza cada función (F-01/F-02 → UC-001; F-04 → UC-003..UC-005; F-07 → UC-011) | System Analyst |
| G1 | `Vision#F1` (lente de gestión) | Retirar el `[ASSUMPTION]` de la línea base de BG-001 y escribir la decisión del stakeholder: medición fuera de este proyecto, una vez entregado, como verificación retrospectiva — sin frase «se mide al arrancar el proyecto» | System Analyst |
| G2 | `Iteration Plan#F2` | Eliminar el valor de volatilidad de las filas de la tabla de CU (solo tratamiento: detalle completo / encuesta), remitiendo a la columna única del Use-Case Model; corregir la frase que declara no reproducirla | Project Manager |
| G2 | `Risk List#F1` (lente de gestión) | Reescribir el tratamiento de R004 sobre la decisión del stakeholder: sin captura dentro del proyecto, sin planificación de Transición en la mitigación, sin el Project Manager como ejecutor; recalcular magnitud y propietario (STK-001) | Project Manager |
| G2 | `Risk List#F1` (lente técnica, Menor) | Document Control a la iteración vigente y nodo del diagrama de clasificación rotulado por lo que es (sin iteración en el título) | Project Manager |
| G3 | `Test Evaluation Summary#F3` | Sustituir «único CU en Volatility: High» por los cuatro reales (UC-001, UC-004, UC-005, UC-011) y corregir los insumos de prueba de Elaboration para que nombren el detalle de los cuatro High, además de UC-009/UC-010 por la invariante CON-009 | Test Manager |
| G4 | `Software Architecture Document#F3` | Revisar las ocho aristas Realizes SUSPECT (UC-002..UC-005, UC-006..UC-008, UC-011 contra COMP-002, COMP-003, COMP-004) contra la Vista Lógica corregida y declararlas limpias, con fecha de revisión del custodio en la tabla — **solo después de G1** | System Analyst (custodio de trazas) |

```plantuml
@startgantt PortalRoadmapUnanchored
title Hoja de ruta del ciclo tras REV-02 - 3+2+3+1: la cola humana esta medida y la fase abre una tercera iteracion; las barras marcan orden, no calendario

-- Inception --
[It-1: linea base - REV-01: 10 hallazgos, sancion denegada] lasts 1 day
[It-2: correccion REV-01 - REV-02: 10 cierres, 7 abiertos, sancion denegada] lasts 1 day
[It-3: siete correcciones de cita y custodia en el orden consolidado - precedencia unica G1 antes de G4] lasts 1 day
[Tercera convocatoria de la puerta humana LCO] lasts 1 day
[Tercera convocatoria de la puerta humana LCO] is colored in #F8CBAD
-- Elaboration --
[E1: sustitutos OIDC/LDAP, PoC si dispara (R001, R003), detalle de los 10 CU restantes] lasts 1 day
[E2: arquitectura ejecutable + feedback CON-027 de Infraestructura y RRHH] lasts 1 day
[Puerta humana LCA] lasts 1 day
[Puerta humana LCA] is colored in #F8CBAD
-- Construction --
[C1: fichajes - UC-001..UC-005, flujo A1 + idempotencia (AC-001, AC-005)] lasts 1 day
[C2: noticias - UC-006..UC-010, ciclo completo + auditoria (AC-002)] lasts 1 day
[C3: directorio - UC-011, UC-012 + rendimiento NFR-001/002 (AC-003)] lasts 1 day
[Puerta humana IOC] lasts 1 day
[Puerta humana IOC] is colored in #F8CBAD
-- Transition --
[T1: despliegue en produccion, aceptacion y cierre] lasts 1 day
[Puerta humana PR - una sola pregunta al stakeholder] lasts 1 day
[Puerta humana PR - una sola pregunta al stakeholder] is colored in #F8CBAD

note bottom
  AC-004 y BG-003 no esperan ninguna puerta: resultado de negocio posterior,
  medido por STK-002 (Miguel Torres) con el equipo de Infraestructura, fuera
  del proyecto (decision del stakeholder en la primera convocatoria).
  La linea base de BG-001 se mide fuera del proyecto, una vez entregado, como
  verificacion retrospectiva (decision del stakeholder en la segunda convocatoria).
  Puertas humanas (salmon): dias de cola REGISTRADOS al ocurrir, nunca pronosticados
  (R005 - valores medidos: 0,49 dias en la 1a convocatoria; 0:43:57 en la 2a).
  Igual duracion de barras = orden y frontera de fase: CON-023 prohibe inventar duraciones.
end note
@endgantt
```

**Lecciones aprendidas para It-3 y Elaboration:**

1. **Corregir la fuente y citar, no reproducir, el juicio que la fuente posee.** La columna de volatilidad se corrigió en su fuente (Use-Case Model) y tres artefactos la republicaron con valores propios falsos — el defecto se materializa en el que cita. La regla operativa para el resto del proyecto: el que consume un juicio declarado en otro artefacto lo cita por identificador (UC-011, columna única) y no transcribe su valor con motivo propio; si su tabla necesita la señal, la remite. Cuando el consumidor necesite un valor escrito, la copia es literal de la fuente que ya corrigió.
2. **La decisión del stakeholder llega en la puerta; los artefactos que la citan no pueden haberse escrito antes.** El supuesto de la línea base BG-001 y el tratamiento de R004 se escribieron antes de la respuesta y la sobrevivieron — leen tres puntos de captura distintos. La regla en It-3: la pregunta ya respondida se retira del artefacto en el turno siguiente a la puerta y con las palabras del stakeholder, sin punto de captura que el declarante no enunció.
3. **El custo de las trazas se paga después de cada rehacerse del vendedor de las aristas.** Cambiado el contenido de un componente, las aristas quedan sin dueño (SUSPECT) hasta que su custodio las revise contra el estado corregido — con el defecto de cita cerrado primero: la precedencia G1 antes de G4.
4. **El gasto medido manda la previsión y nunca el alcance.** Dos fases cerradas: 27,0 millones de tokens, 2:05:30 de agente y 0,52 días de cola acumulados; cada convocatoria relee una superficie cada vez mayor (el Review Record ya es el 43 % de la superficie). It-3 es cerrar siete defectos de cita — la convocatoria de cierre de la fase, no una re-lectura completa; el remedio al slip es la iteración, nunca recortar alcance ni añadir paralelismo.
5. **Los diez artefactos que REV-02 cerró limpios no se rehacen:** Use-Case Model, Supplementary Specification, Development Case, Change Request, y los correctos de las demás lentes; It-3 toca cinco artefactos con siete acciones y una precedencia.