## Document Control

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 4 (Ciclo 1) |
| Estado | Registrado — evaluación de cierre de la iteración, escrita después de REV-04 con la sanción concedida; la fase de Inception queda cerrada |
| Hito objetivo | Lifecycle Objectives (LCO) |
| Veredicto registrado | LCO: Go — ReviewCoordinator REV-04: «no further iteration required»; el stakeholder sanciona avanzar más allá del hito y cerrar Inception para entrar en Elaboration (0 Críticos, 0 Mayores, 3 Menores — ninguno retiene el hito). Este documento registra la evaluación y no redeclara el veredicto |
| Monedas | CON-023 — dos relojes, jamás sumados: trabajo del agente en tokens y tiempo transcurrido; cola humana en tiempo de espera. La puerta de aprobación de cierre de iteración no se mide |

## Iteration Objectives Reached

Los cuatro objetivos declarados de la fase, evaluados contra el Review Record REV-04 (ledger consolidado y veredicto del Management Reviewer: Go) y el Test Evaluation Summary — juicio propio del Project Manager, no recálculo del veredicto:

| Objetivo planificado | Resultado | Evidencia |
|---|---|---|
| Definir el alcance del proyecto | **Alcanzado — confirmado por el stakeholder en las cuatro convocatorias** | Respuesta «Yes» del stakeholder en It-1, It-2, It-3 e It-4 (LCO-1 en MET en las cuatro); 13 FR → UC-001..UC-012 con 12 filas `Refines` sin huérfano; las once exclusiones respetadas; la auditoría del destacado retirada por decisión del stakeholder y fuera de alcance en el Supplementary Specification |
| Identificar los riesgos críticos | **Alcanzado** | Cinco riesgos con probabilidad, impacto y la banda que su producto manda: R001 9 Significativa, R002 6 Moderada, R003 8 Moderada, R004 6 Moderada, R005 12 Significativa; tratamientos estructurados y sin escala propia (LCO-3 MET); el defecto de cita `Risk List#F2` (Menor) corregido en este mismo turno; R004 transferida a STK-001 con captura nula dentro del proyecto |
| Ajustar el proceso de desarrollo | **Alcanzado** | Development Case conforme a la línea base: 26 roles sin redefinir, intensidades por matriz canónica, Business Modeling INACTIVA con veredicto declarado, universo CORE + 6 opcionales; 6 disparadores opcionales no disparados, ninguno sobre-dispara (REV-04, ambas lentes); defecto abierto único `Development Case#F2` (Menor, fundamento del Glosario) que no altera ningún veredicto |
| Establecer la viabilidad | **Alcanzada — la puerta lo acredita al sancionar** | Viabilidad sostenida por: la base de sustitutos OIDC/LDAP operativa desde el primer día (CON-002), la build CI en success (CON-022), la cadena de integración declarada, y la estrategia de sustitución que concentra el riesgo técnico donde el equipo lo puede retirar (R003 en Elaboration). Las cuatro convocatorias previas no cuestionaron nunca la viabilidad: bloqueaban defectos de trazas y de evidencia, todos cerrados en REV-04 |

```plantuml
@startuml PortalIt4_CloseoutArc
title Inception It-4 — arco de cierre: de los 3 hallazgos heredados a la sanción del hito y el relevo a Elaboration
|#LightBlue|ProjectManager|
start
:Registrar la evaluación de cierre (este artefacto)
— dos relojes aparte: agente 12.818.459 tokens / 0:46:55,
cola humana 0:03:22, jamás sumados (CON-023);
|#LightGreen|Propietarios — Software Architect · Test Manager|
:Corregir los 3 hallazgos heredados de REV-03:
SAD#F4 y SAD#F5 (mismo turno y artefacto) y
TES#F4 (en paralelo) — orden del stakeholder;
|#LightYellow|Lentes — Reviewer · Management Reviewer|
:REV-04: verificar los cierres contra lo MEDIDO
— árbol de trazas (36 raíces, 107 nodos, 0 SUSPECT),
tracker (Issue #2 cerrada, 0 abiertas),
build (run 48565934430, success, e5063c4e) —
y cerrar los 3 con la lente que los emitió;
:Lente de gestión halla 1 Menor nuevo:
Risk List#F2 — la mitigación de R003 cita el Plan de Pruebas,
artefacto que el Development Case excluye;
if (¿Sanciona la puerta el avance más allá de LCO?) then (sí)
  |#LightBlue|ProjectManager|
  :Corregir Risk List#F2 en el turno del propietario:
  R003 cita los insumos de prueba de Elaboration del
  Test Evaluation Summary — Plan de Pruebas retirado;
else (no)
  |#LightBlue|ProjectManager|
  :It-5 de Inception — remedio declarado (CON-032);
  stop
endif
|#LightYellow|Elaboration (E1)|
:Relévo con propietario: los dos Menores restantes
— TES#F5 (Test Manager: medición fechada, no estado presente)
y Development Case#F2 (Process Engineer: Glosario por §5.2) —
más las condiciones de verificación de LCA;
:E1 compone su plan fino al entrar en fase
— PoC del flujo A1 (R003) si el disparador §5.2 salta,
detalle de los 10 CU restantes;
stop
@enduml
```

**Varianza contra los tres objetivos no cubiertos por la tabla:** ninguno. El alcance quedó confirmado cuatro veces sin una sola petición de cambio hacia el alcance; el ajuste del proceso no abrió desviación de baseline; la viabilidad no generó decisión del stakeholder nueva — la única decisión de esta convocatoria es la sanción misma, ya registrada arriba.

## Adherence to Plan

**Gasto medido de la iteración** (CON-023 — dos relojes, jamás sumados; sin presupuesto declarado ni tope fijado; el alcance declarado sin recorte ni aplazamiento en ninguna decisión de la iteración):

| Moneda | Valor medido |
|---|---|
| Trabajo del agente — tokens | 12.818.459 |
| Trabajo del agente — tiempo transcurrido | 0:46:55,0972143 |
| Llamadas al agente | 17 |
| Interacciones con el stakeholder | 18 |
| Cola humana de la cuarta convocatoria (R005) | 0:03:22,4734808 (~0,02 días) — la menor de las cuatro; excluida siempre la puerta de aprobación de cierre de iteración, que no se mide |
| Superficie de artefactos | 11 artefactos, 310.458 caracteres; Review Record REV-04: 130.235 |

**La fase cierra — primera fase con gasto real de fase en el proyecto.** Suma de las cuatro iteraciones cerradas de Inception: 54.951.951 tokens (12.272.521 + 15.751.037 + 14.109.934 + 12.818.459), tiempo de agente 3:50:29, 70 llamadas, 78 interacciones. Esta cifra sustituye toda cuota supuesta: es la única base sobre la que el Iteration Plan de Elaboration pronostica (CON-023) — a nivel de fase, nunca por iteración. Las dos monedas siguen sin sumarse en ninguna línea.

```plantuml
@startuml PortalIt4_MetricsModel
title Inception It-4 — medición con propósito: objetivo → métrica → medida primitiva (CON-023); los dos relojes jamás se suman
skinparam shadowing false
skinparam classAttributeIconSize 0

class "It-4: iteración de cierre — la puerta sancionó y la fase concluye" as IT <<iteracion>> {
  cuatro objetivos de fase reevaluados
  seis criterios de salida propios
}

class "Objetivo de medición 1 - confirmar el cierre del hito con la sanción dada" as GO1 <<meta>> {
  decisión habilitada: relevo de Inception a Elaboration
}

class "Metrica 1: hallazgos abiertos del hito por severidad" as ME1 <<metrica>> {
  fuente: Review Record REV-04, ledger consolidado
}

class "Medida 1: 0 Críticos - 0 Mayores - 3 Menores\nheredados REV-03: 3 de 3 cerrados por su lente\nnuevos: 1 (Risk List#F2, corregido en este turno)\nseveridad retenedora: 2 -> 4 -> 2 -> 0" as PR1 <<medida>> {}

class "Objetivo de medición 2 - registrar la cola de la cuarta convocatoria al ocurrir (R005)" as GO2 <<meta>> {
  decisión habilitada: la convocatoria limpia frena la pendiente
}

class "Metrica 2: cola humana por convocatoria" as ME2 <<metrica>> {
  días de espera, jamás tiempo de agente
}

class "Medida 2: 4a convocatoria 0:03:22 (~0,02 días)\nserie: 0,49 - 0,03 - 0,17 - 0,02 días\nacumulado de la fase: ~0,71 días\nla 4a, sobre convocatoria limpia, es la menor de las cuatro" as PR2 <<medida>> {}

class "Objetivo de medición 3 - pronosticar Elaboration desde lo medido de la fase cerrada" as GO3 <<meta>> {
  decisión habilitada: plan fino de E1 sin caja (CON-023)
}

class "Metrica 3: gasto del agente de la FASE CERRADA" as ME3 <<metrica>> {
  tokens + tiempo transcurrido, aparte de la cola humana
}

class "Medida 3 de Inception cerrada: tokens 54.951.951 - tiempo 3:50:29\n70 llamadas - 78 interacciones - superficie 11 artefactos" as PR3 <<medida>> {}

IT -- GO1 : se evalúa con
IT -- GO2 : se evalúa con
GO2 -- ME2 : se cumple con
ME2 -- PR2 : se lee de
GO3 -- ME3 : se cumple con
ME3 -- PR3 : se lee de
ME2 .. PR3 : jamás se suma al reloj del agente
GO1 -- ME1 : se cumple con
ME1 -- PR1 : se lee de

note bottom of IT
  Cada fila existe porque una decisión la usa (medición con propósito).
  Inception CIERRA sancionada: es la primera fase cerrada — su gasto medido
  (54.951.951 tokens, 3:50:29, 70 llamadas) sustituye toda cuota supuesta y
  es la única base del pronóstico de Elaboration (CON-023). Serie de
  severidad retenedora: 2 Críticos en REV-01 a cero sostenido desde REV-04.
end note
@enduml
```

**Tendencia con propósito:** el gasto del agente cayó de 14,11 M a 12,82 M tokens y el tiempo de 0:58 a 0:47 — la iteración más barata del ciclo de correcciones, coherente con el menor universo de trabajo (3 hallazgos en 2 propietarios) y con la convocatoria limpia: la cola humana cayó dos órdenes de magnitud (3:59:04 → 0:03:22), confirmando la lección de It-3 — la cola escala con las convocatorias reabiertas, no con el trabajo. R005 conserva su registro para Elaboration: son cuatro los datos de la serie.

**Desviaciones respecto al plan de It-4, cada una con su causa raíz y el ajuste que fuerza en Elaboration:**

| Varianza | Desviación | Causa raíz | Ajuste forzado |
|---|---|---|---|
| D1 | El plan de It-4 citaba como build vigente el run 48513561171 sobre `9b0d4c9f`; la REV-04 midió el run 48565934430 sobre `e5063c4e` — la señal envejeció entre el turno de escritura y la convocatoria | La cláusula de estado presente («la build vigente es…») es falsa por construcción en el turno siguiente a su escritura — es el defecto que REV-04 registró como `Test Evaluation Summary#F5` (Menor, Test Manager) | Regla para Elaboration: las señales SCM se publican como mediciones fechadas o como hechos estables (el pipeline construye y prueba `main`), nunca como estado presente; el Iteration Plan de la fase no copia número de run ni SHA de ningún artefacto |
| D2 | El plan de It-4 no portaba los 3 Menores que la convocatoria abrió (citas que envejecen o apuntan a artefactos que el proyecto no produce) | Los defectos restantes son de cita, no de fondo: nacen del tiempo que pasa entre la escritura de una referencia y su lectura | Propietarios y plazo ya traspasados por el RC: los dos restantes (TES#F5, Development Case#F2) se corrigen en el siguiente turno de cada uno dentro de Elaboration; el propietario del tercero (Risk List#F2) lo corrigió en este turno |

Ninguna desviación recortó ni aplazó alcance declarado; ninguna abrió Petición de Cambio (cero CR abiertas en el tracker).

## Use Cases and Scenarios Implemented

Inception no produce código; no existen escenarios implementados ni veredicto de calidad que emitir — la tabla registra el estado de cobertura con el que la fase entrega a Elaboration:

| CU | Nombre | Fuente | Estado de entrega de Inception |
|---|---|---|---|
| UC-001 | Fichar entrada o salida (con flujo A1 de reintento) | FR-001, FR-013 | Detalle completo; ancla de prueba por R003 y AC-005; primer objetivo de Elaboration (PoC del flujo A1 si su disparador §5.2 salta) |
| UC-002..UC-008, UC-010..UC-012 | Resto del alcance | FR-002..FR-012 | Encuestados con reglas fijadas; detalle completo en Elaboration E1 |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo (invariante global CON-009) |
| — | Auditoría de destacar/quitar destacado | (retirada) | Fuera de alcance por decisión del stakeholder (It-1); la función FR-010 y la invariante CON-009 permanecen en alcance sin traza de auditoría |

Los 12 CU conservan su fila `Refines` hacia su FR declarado y camino a componente — 36 raíces Business, 107 nodos, cero marcas SUSPECT en el árbol de trazas medido por REV-04 (LCO-2 en MET).

## Results Relative to Evaluation Criteria

Los seis criterios de salida del Iteration Plan de It-4, uno por línea (el estado de cada hallazgo lo fija el ledger de REV-04, no este documento):

| # | Criterio de salida de It-4 | Resultado | Evidencia |
|---|---|---|---|
| 1 | Los 3 hallazgos del ledger REV-03 corregidos por su propietario con la precedencia consolidada (los dos del SAD en el mismo turno; el del TES en paralelo) | **Cumplido** | REV-04 cierra los tres: `Software Architecture Document#F4` y `#F5` (Software Architect, mismo turno y artefacto) y `Test Evaluation Summary#F4` (Test Manager, en paralelo) — cerrados por la lente que los emitió, verificados en el contenido corregido y contra lo medido |
| 2 | La fila de NFR-002 publicada en la tabla Traceability del SAD y la arista registrada en el grafo | **Cumplido** | Fila de COMP-002 con NFR-002 en `Traces From` y `Derives`; el árbol imprime `NFR-002 → COMP-002 [Derives]`; verificada descendente y ascendente por la lente técnica y por la de gestión (LCO-2 pasa a MET) |
| 3 | El custodio de trazas declara vigente la arista después de publicada | **Cumplido** | La lente técnica verificó la fila y el árbol en esta misma convocatoria; cero marcas SUSPECT en el grafo |
| 4 | Las señales SCM del TES reescritas sobre el estado medido y contrastadas con el Change Request | **Cumplido** | Párrafo reescrito: tracker con el Issue #2 cerrada `cr:complete` y cero abiertas; runs superados retirados; `Test Evaluation Summary#F4` cerrado (LCO-7 y LCO-8 pasan a MET); el defecto de cita restante (`#F5`, Menor) queda traspasado al Test Manager para su siguiente turno |
| 5 | La cuarta convocatoria verifica cada cierre contra lo medido y se pronuncia sobre LCO-2 y LCO-8 | **Cumplido** | REV-04 repitió las tres mediciones (árbol: 36 raíces, 107 nodos, 0 SUSPECT; tracker: 1 entrada cerrada; build en success) y adjudicó LCO-2 y LCO-8 en MET; veredicto del Management Reviewer: Go; el stakeholder sanciona |
| 6 | El Project Manager registra Plan y Risk List como insumo de la evaluación de cierre, con gasto medido y cola humana aparte | **Cumplido** | Este documento — fila por fila arriba; cola 0:03:22 aparte del reloj del agente |

**Criterio extra del hito, en su línea propia:** LCO-1..LCO-8 se leen en MET en la adjudicación de REV-04 (8 de 8, con LCO-2 y LCO-8 movidos de NO MET en REV-03 por los dos cierres verificados en contenido y grafo) — es lo que sustenta la sanción, que este documento registra y no emite.

## Test Results

Del Test Evaluation Summary (estado SCM medido por REV-04, CON-022; sin cifras propias de esta evaluación):

- **Señales de calidad:** el tracker del repositorio contiene una entrada — el Issue #2, cerrada con `cr:complete`, cero abiertas — y la build del pipeline `.github/workflows/ci.yml` terminó en success en `main` (REV-04 la midió en el run 48565934430 sobre `e5063c4e`; el artefacto del Test Manager la publica ya como medición fechada por su defecto `#F5`, no como estado presente).
- **Defectos abiertos sobre este artefacto:** `Test Evaluation Summary#F5` (Menor, `contained-defect`, Test Manager) — sustituir la cláusula «la build vigente es…» y la fila del tracker por medición fechada o por el hecho estable. No retiene el hito; ningún consumidor construye sobre la parte errónea.
- **Verificabilidad:** 16 requisitos declarados (13 FR + 3 NFR + 5 AC), 21 objetos exigibles, cada uno con fase y método de verificación; 12 de 12 CU con cobertura; AC-004 y BG-003 fuera del ciclo de vida, medidos por STK-002 fuera del proyecto. Ningún requisito declarado sin camino de verificación — ahora también en el grafo, con NFR-002 → COMP-002 impreso.
- **Veredicto de la disciplina:** el esbozo de Inception define un esfuerzo de prueba verificable — la cadena de integración funciona y el tracker alberga su único registro ya cerrado. El veredicto de calidad del producto no se emite: no existe aún producto que lo reciba; llega en Elaboration con la PoC.

## External Changes

Registro de cambios externos de la iteración; el ledger no entra aquí (su estado lo publica el Change Request § Decisions and Status, que esta evaluación lee y no duplica):

| Cambio externo registrado en esta convocatoria | Efecto sobre el alcance | Propietario del ajuste |
|---|---|---|
| El stakeholder reconfirma el alcance y los objetivos por cuarta vez («Yes») | Ninguno — frontera confirmada en las cuatro convocatorias, 0 CR hacia el alcance | Sin ajuste |
| El stakeholder sanciona avanzar más allá de LCO y cerrar Inception para entrar en Elaboration | La fase concluye; Elaboration abre con el plan de su Iteration Plan | Project Manager — relevo registrado en este documento |
| El stakeholder ordena (It-3): «Podéis corregir y cerrar los findings?» | Ninguno de alcance — orden de corrección y cierre ejecutada en It-4 por sus propietarios | Software Architect, Test Manager, Project Manager (Risk List#F2) |
| Defectos abiertos traspasados a Elaboration | Ninguno de alcance — correcciones de cita sin consumidor: `Test Evaluation Summary#F5` (Test Manager), `Development Case#F2` (Process Engineer) | Test Manager, Process Engineer |
| Sin Petición de Cambio nueva en el tracker | Cero CR abiertas — los cuatro defectos de la convocatoria son del ledger de revisión, no órdenes de cambio | Sin ajuste |

## Rework Required

Trabajo de corrección traspasado a Elaboration — los dos Menores restantes del ledger REV-04, cada uno en el siguiente turno de su propietario dentro de la fase que lo consume; ninguna precedencia entre ellos (el tercero, `Risk List#F2`, se corrigió en este turno y ya no figura):

| Orden | Hallazgo | Acción que lo cierra | Propietario |
|---|---|---|---|
| 1 | `Test Evaluation Summary#F5` (Menor, `contained-defect`) | Sustituir la cláusula «la build vigente es…» por una medición fechada o por el hecho estable que la sección necesita (el pipeline construye y prueba `main`), y aplicar el mismo tratamiento a la fila del tracker citando el Issue #2 y su estado de cierre | Test Manager — siguiente turno dentro de Elaboration |
| 2 | `Development Case#F2` (Menor, `contained-defect`) | Apoyar el veredicto NOT-FIRED del Glosario en su condición §5.2 — el dominio no usa vocabulario especializado — y retirar la atribución a CON-033, que solo gobierna el idioma de la prosa y la no traducción de identificadores | Process Engineer — siguiente turno dentro de Elaboration |

**Ajustes que este cierre fuerza en el Iteration Plan de Elaboration** (los recoge el plan de la fase, no este documento):

```plantuml
@startgantt PortalIt4_IntoElaboration
title It-4 — del cierre de Inception a la carga de Elaboration: relevo sin dependencias entre los dos Menores
-- Elaboration --
[E1: correcciones de cita de los dos propietarios + sustitutos OIDC/LDAP + PoC del flujo A1 si dispara + detalle de los 10 CU] lasts 1 day
[E2: arquitectura ejecutable + validación humana CON-027 de Infraestructura y RRHH] lasts 1 day
[Puerta humana LCA] lasts 1 day
[Puerta humana LCA] is colored in #F8CBAD

note bottom
  El relevo parte de la fase CERRADA: gasto medido de Inception
  54.951.951 tokens y 3:50:29 de agente — base única del pronóstico de
  Elaboration (CON-023), sin caja por iteración ni fecha de arranque.
  En E1, los dos Menores se corrigen en el turno de cada propietario y
  sin precedencia entre sí (TES#F5: Test Manager; Development Case#F2:
  Process Engineer). La puerta LCA repite las tres mediciones de REV-04
  (árbol de trazas, tracker, build) antes de adjudicar criterio alguno.
  Puerta humana (salmón): días de cola REGISTRADOS al ocurrir, jamás
  pronosticados — serie de R005 en Inception: 0,49 · 0,03 · 0,17 · 0,02 días.
end note
@endgantt
```

1. **Pronóstico de fase desde lo medido de Inception.** El plan de Elaboration pronostica con el gasto real de la fase cerrada (54.951.951 tokens, 3:50:29, 70 llamadas), a nivel de fase y en los mismos dos relojes; ninguna cifra por iteración, ninguna caja, ningún recorte de alcance contra estimación (CON-023).
2. **Señales SCM como medición fechada, jamás estado presente.** El defecto dominante de la fase (tres Menores de cita con la misma forma) nace de cláusulas del tipo «la build vigente es…» que envejecen entre turnos. El plan de fase recoge la regla como práctica de redacción de toda señal SCM.
3. **La puerta LCA repite las mediciones antes de adjudicar.** Los dos Mayores de REV-03 nacieron de no volver a medir; REV-04 midió árbol, tracker y build y encontró el hito limpio. La condición de verificación queda armada para LCA.
4. **E1 corre en paralelo la corrección de sus dos Menores entrantes y su carga propia** (sustitutos OIDC/LDAP, PoC del flujo A1 de UC-001 si su disparador §5.2 salta, detalle de los 10 CU restantes): ninguna precedencia entre correcciones entrantes — dos propietarios, dos artefactos, cero dependencia.
5. **R005 entra en Elaboration con su serie completa** (0,49 · 0,03 · 0,17 · 0,02 días): cuatro mediciones reales de las cuatro convocatorias; el registro de su cola en LCA continúa la serie al ocurrir.

**Lecciones aprendidas para Elaboration:**

1. **La convocatoria limpia frena la cola.** Tres convocatorias reabiertas acumularon 0,69 días de cola; la cuarta, convocada sobre cierres verificados contra lo medido, registró 0:03:22. La palanca de control no es de alcance ni de paralelismo: es entrar a cada convocatoria con el universo de defectos medido el mismo día.
2. **Las citas apuntan a hechos estables o llevan fecha.** Los tres Menores finales comparten forma — una referencia a un hecho que envejece o a un artefacto que el proyecto no produce (el Plan de Pruebas en `Risk List#F2`). La regla de redacción: señales SCM fechadas; citas a artefactos solo si la selección del proyecto los produce.
3. **El 100 % de cierre no exonera la re-medición.** REV-03 cerró todos sus heredados y aun así el hito no estaba limpio: los defectos vivían fuera de toda lista. Es la lección ya armada como regla operativa y ahora como condición de LCA.
4. **La preservación sostuvo la convergencia.** It-4 tocó exactamente los artefactos con hallazgo (SAD, TES, Risk List) y nada más; el gasto cayó y la cola con él. Reabrir artefactos limpios es retraso que no compra nada.
5. **El costo del ciclo de corrección fue tres iteraciones más barato en cada paso.** 12,82 M tokens y 0:47 en cerrar la fase frente a los 15,75 M de la iteración más cara: corregir sobre una base estable es la forma más barata de avanzar que ha medido este proyecto hasta la fecha.