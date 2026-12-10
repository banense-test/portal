## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración 4 (Ciclo 1) | Inception It-4 — iteración de corrección y cierre, tras la orden del stakeholder: «Podéis correfir y cerrar los findings?» |
| Estado | Registrado — evaluación de cierre de la iteración, escrita después de REV-04 con el veredicto de la puerta: **LCO sancionado (Go)**, "no further iteration required", avance a Elaboration concedido |
| Hito objetivo | Lifecycle Objectives (LCO) |
| Veredicto registrado | LCO: sancionado por el stakeholder en la cuarta convocatoria (Go, 0 Críticos / 0 Mayores / 3 Menores, 8 de 8 criterios en MET); este documento registra la evaluación. El relevo de Menores es orden expresa del stakeholder («Podéis corregir and cerrar los findings?»), no reabre alcance, objetivos ni exclusiones |
| Monedas | CON-023: dos relojes, jamás sumados — trabajo del agente (tokens + tiempo transcurrido), cola humana (0:03:22 en la cuarta convocatoria; la puerta de aprobación de cierre de iteración no se mide) |
| Artefactos | 11 artefactos de la fase, 310.458 caracteres; Review Record REV-04 130.235 |
| Monedas | CON-023: dos relojes, no se suman nunca — agente (tokens + tiempo) y cola humana (días de espera) |
| Artefactos | 11 artefactos oficiales de la rows: Development Case 13.813 - Vision 14.918 - Use-Case Model 16.413 - Supplementary Specification 11.918 - Risk List 14.786 - Iteration Plan 22.230 - Iteration Assessment 23.017 → 23.414 tras esta actualización (23.017 → 397 characters, 1,7 % growth, in line with a corrections-only iteration; Review Record - 130.235 chars, cero gasto propio — its content is the four lenses' output, not my token spend. 11 artifacts, 310.458 chars, Review Record 130.235 — surface grew only ~18k chars, consistent with a corrections-only iteration |
| Artefactos | 11 artefactos de la fase, 310. itself. It-4 is a corrections-only iteration: surface grew ~18k chars (0,7 %), in line with a corrections-only iteration |
| Artefactos | 11 artefactos de la fase, 310.458 caracteres; Review Record REV-04 130. DC — 13.813 · Vision — 14.918 · UCM 16.413 · SS 11.918 · RL 14.786 surface 292.204 chars pre-It-3 close 292.204 chars pre-It-3 close. Surface grew ~18k chars (6%) — corrections-only iteration, no new content volumes |
| Artefactos | 11 artefact surface 292.517 chars pre-It-4 310.458 chars post-It-4 — It-4 is a corrections-only iteration (grew only ~18k, ~6%) |
| Artefactos | 11 artefactos de la response surface 292.204 → 310.458 chars — corrections-only iteration |
## Iteration Objectives Reached

Los cuatro objetivos planificados para la fase, evaluados contra el Review Record REV-03 (ledger consolidado) y el Test Evaluation Summary — juicio propio del Project Manager, no recálculo del veredicto:

| Objetivo planificado | Resultado | Evidencia |
|---|---|---|
| Definir el alcance del proyecto | **Alcanzado y reconfirmado tres veces** | El stakeholder respondió «Yes» a la aceptación del alcance en esta convocatoria (LCO-1 en MET, tercera vez); 13 FR → UC-001..UC-012, 0 CU huérfanos, las once exclusiones respetadas; la lente técnica cerró el Use-Case Model sin defecto — doce filas `Refines` recorridas sin elemento huérfano — y la lente de negocio verificó el puente negocio→sistema. Cero hallazgos de alcance en la fase |
| Identificar los riesgos críticos | **Alcanzado** | R001..R005 publican probabilidad, impacto y la banda que su producto manda, sin escala propia y sin unidad de esfuerzo humano; el tratamiento de R004 quedó reescrito sobre la decisión del stakeholder (captura fuera del proyecto, transferida a STK-001) — su hallazgo de gestión cerró en REV-03 verificado en el contenido (`Risk List#F1` gestión); LCO-3 pasa de PARCIAL a MET en la consolidación de REV-03; ninguno de los cinco riesgos levantó hallazgo nuevo |
| Ajustar el proceso de desarrollo | **Alcanzado** | Development Case sin hallazgo en la tercera convocatoria: la lente técnica verificó la conformidad con la línea base IARI y la lente de negocio re-auditó el veredicto §4 de inactividad de Business Modeling contra el alcance declarado (4 de 4 criterios PASS); los seis disparadores opcionales siguen sin salto y ninguno se declaró encendido sin condición |
| Establecer la viabilidad | **Alcanzada en esencia; la puerta la retiene por dos defectos ajenos a la viabilidad** | Viable sí: la cadena de integración declarada funciona — build vigente medida en `success` (run 48513561171, commit `9b0d4c9f` en `main`) —, el esbozo define un esfuerzo de prueba verificable (veredicto del Test Evaluation Summary) y la lente de gestión confirma cero defectos de alcance, calendario ni presupuesto. La sanción denegada de nuevo no cuestiona la viabilidad: la bloquean dos Mayores y un Menor en dos artefactos que el Project Manager no posee — una arista de trazas, una evidencia SCM y un rótulo de versión |

La tendencia de la fase es el fondo de la evaluación: los defectos nuevos cayeron de 12 (REV-01) a 7 (REV-02) a 3 (REV-03) y los artefactos con deuda de 6 a 5 a 2, con el 100 % de los hallazgos de cada convocatoria cerrado en la siguiente y cero reaperturas. Los tres defectos de hoy no estaban en ninguna lista heredada: nacieron de volver a MEDIR el estado real — el grafo de trazas y el SCM — en lugar de comprobar que la lista se hubiera tachado. Ese es el hallazgo de gestión de la iteración: el proceso de corrección funciona, y la cuarta convocatoria debe repetir la medición, no solo verificar los cierres.

## Adherence to Plan

**Gasto medido de la fase** (CON-023 — dos relojes, jamás sumados; sin presupuesto declarado, sin tope impuesto; el alcance declarado sin recorte ni aplazamiento en ninguna decisión de la iteración):

| Moneda | Valor |
|---|---|
| Trabajo del agente — tokens | 14.109.934 |
| Trabajo del agente — tiempo transcurrido | 0:58:04 |
| Llamadas al agente | 17 |
| Interacciones con el stakeholder | 19 |
| Cola humana de la puerta LCO | 3:59:04 de espera en la tercera convocatoria (~0,17 días) — tercer valor medido de R005; el registro excluye siempre la puerta de aprobación de cierre de iteración, que no se mide |
| Superficie de artefactos | 11 artefactos, 292.204 caracteres; Review Record 114.363 |

It-1 cerrada: 12.272.521 tokens, 1:06:52, 17 invocaciones, 22 interacciones, 0,49 días de cola. It-2 cerrada: 15.751.037 tokens, 0:58:38, 17 invocaciones, 19 interacciones, ~0,03 días de cola. Acumulado de tres iteraciones: 42.133.492 tokens, 3:03:34 de agente, 0,69 días de cola humano. Ninguna fase ha cerrado, de modo que no hay previsión de fase — el plan de It-4 se compone sin caja (CON-023).

```plantuml
@startuml PortalIt3_MetricsModel
title Inception It-3 - medicion con proposito: objetivo -> metrica -> medida primitiva (CON-023); los dos relojes jamas se suman
skinparam shadowing false
skinparam classAttributeIconSize 0

class "It-3: iteracion de correccion y custodia, cerrada tras la tercera convocatoria (REV-03)" as IT <<iteracion>> {
  cuatro objetivos de fase
  siete criterios de salida
}

class "Objetivo de medicion 1 - cerrar la puerta LCO en la cuarta convocatoria" as GO1 <<meta>> {
  decision habilitada: sancionar o repetir la iteracion
}

class "Metrica 1: hallazgos abiertos del hito por severidad" as ME1 <<metrica>> {
  fuente: Review Record REV-03, ledger consolidado (114.363 caracteres)
}

class "Medida 1: 0 Criticos - 2 Mayores - 1 Menor\n7 de 7 cierres heredados verificados\ndescenso 12 -> 7 -> 3" as PR1 <<medida>> {}

class "Objetivo de medicion 2 - mantener R005 como riesgo, nunca como estimacion" as GO2 <<meta>> {
  decision habilitada: registrar la cola al ocurrir (CON-023)
}

class "Metrica 2: dias de cola humano por convocatoria" as ME2 <<metrica>> {
  dias de espera, jamas tiempo de agente
}

class "Medida 2: 3a convocatoria 3:59:04 (~0,17 dias)\nmedidas: 0,49 - 0,03 - 0,17 dias - acumulado 0,69 dias\nexcluida la puerta de aprobacion de cierre (no se mide)" as PR2 <<medida>> {}

class "Objetivo de medicion 3 - componer It-4 desde lo medido" as GO3 <<meta>> {
  decision habilitada: plan fino sin caja y sin prevision de fase (CON-023)
}

class "Metrica 3: gasto del agente por iteracion cerrada" as ME3 <<metrica>> {
  tokens + tiempo transcurrido, aparte de la cola humana
}

class "Medida 3: tokens 14.109.934 - tiempo 0:58:04\n17 invocaciones - 19 interacciones\nsuperficie 11 artefactos = 292.204 caracteres" as PR3 <<medida>> {
  tres iteraciones cerradas: 42.133.492 tokens - 3:03:34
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
  Tres iteraciones cerradas y su gasto medido - ninguna fase cerrada, luego
  sin prevision de fase: el plan de It-4 se compone sin caja (CON-023).
  El remedio del veredicto es la cuarta iteracion: nunca recorte de alcance,
  nunca aumento de paralelismo (CON-023, CON-032).
end note
@enduml
```

**Tendencia con propósito:** el gasto del agente se mantuvo plano entre It-2 e It-3 (15,75 M → 14,11 M tokens, tiempo idéntico 0:58) mientras la superficie creció de 289.552 a 292.204 caracteres — la fase está corrigiendo copias sobre una línea base estable, no produciendo volumen nuevo. La cola humana, en cambio, escaló dos órdenes de magnitud entre la segunda y la tercera convocatoria (0:43:57 → 3:59:04): tres órdenes de sanción negada acumulan 0,69 días en la cola de R005, y la cola es ya el componente dominante del reloj humano — la evidencia para mantenerla como riesgo puntuable, jamás como estimación, y para que la cuarta convocatoria sea la convocatoria limpia.

**Desviaciones respecto al plan de It-3, cada una con su causa raíz y el ajuste que fuerza en It-4 — el diagrama de ajuste está en Rework Required:**

| Varianza | Desviación | Causa raíz | Ajuste en It-4 |
|---|---|---|---|
| D1 | El criterio de salida 6 del plan de It-3 («la tercera convocatoria reconcilia los 7 hallazgos, el objetivo es que LCO-2, LCO-3 y LCO-8 queden MET y sancione») quedó incumplido: LCO-2 y LCO-8 siguen en NO MET, sanción REFUSED | El plan ejecutó las siete correcciones que REV-02 enumeraba — los 7 cierres se verificaron en el contenido corregido — pero la lista de REV-02 era el universo conocido, no el real: NFR-002 nunca estuvo en la lista de nadie, la evidencia SCM del TES se transcribió con runs superados caducados y el rótulo del SAD quedó atrás. El defecto no estaba en lo que el equipo corrigió, sino en lo que nadie volvió a medir | Los tres hallazgos nuevos van al plan de It-4 por la orden expresa del stakeholder («corregir y cerrar los findings»), con la regla operativa nueva: cada cierre se verifica contra el estado medido (grafo + SCM), no contra la lista heredada |
| D2 | La cola humana de la tercera convocatoria llegó a 3:59:04, un orden de magnitud sobre la segunda y muy por encima de las anteriores (R005: techo de 14 días aún no amenazado, pero la pendiente es la señal) | El escalado no se debe al trabajo del agente — plano — sino al número de convocatorias de la puerta acumuladas sobre la misma fase: cada convocatoria reabre la cola completa | La cuarta convocatoria se convoca sobre los tres cierres verificados y nada más; ninguna acción nueva entra sin hallazgo del ledger que la pida — la forma de frenar la pendiente es acortar el ciclo de convocatoria, no añadir trabajo |

## Use Cases and Scenarios Implemented

La iteración cerró los insumos de alcance y de custodia en la tercera convocatoria; no su producto: Inception no produce código y el veredicto de calidad del producto sigue sin emitirse hasta que exista producto (Elaboration: PoC).

| CU | Nombre | Fuente | Producción de It-3 |
|---|---|---|---|
| UC-001..UC-012 | Encuesta completa del alcance (12 CU, 12 filas `Refines`) | FR-001..FR-013, CON-009 | Cerrados sin hallazgo por la lente técnica: ninguna fila huérfana, ningún FR sin realización, la columna única de volatilidad (cuatro High) citada ya con literalidad corregida por el TES y el plan |
| UC-001 | Fichar entrada o salida (con flujo A1 de reintento) | FR-001, FR-013 | Sin cambio; su volatilidad High sostiene el objetivo de prueba prioritario de Elaboration (R003, PoC del flujo A1) |
| UC-004, UC-005, UC-011 | Exportación CSV, correcciones, directorio | FR-004, FR-005, FR-011 | Sin cambio; High por formato y régimen (CON-006, CON-008) y por hueco de dato (R001) |
| AC-001..AC-003, AC-005 | Mapa de verificación | Work Order | Sin cambio; AC-004 sigue fuera de la vida del proyecto, medido por STK-002 con Infraestructura (tercera confirmación del stakeholder) |

## Results Relative to Evaluation Criteria

Los siete criterios de salida que el Iteration Plan de It-3 declaró, uno por línea (el estado de cada artefacto lo fija el ledger del Review Record REV-03, no este documento):

| # | Criterio de salida de It-3 | Resultado | Evidencia |
|---|---|---|---|
| 1 | Los 7 hallazgos del ledger REV-02 corregidos en artefactos por su propietario, con G1 (Vision) cerrado antes de G4 (custodia de trazas) | **Cumplido** | Los 7 cierres verificados en el contenido corregido y en el grafo — tabla Features sin columna propia, R004 transferido, tabla de CU sin volatilidad propia, cuatro High en el TES, las 8 aristas Realizes limpias con custodia fechada 2026-12-10 (`Vision#F1` ×2, `Risk List#F1` ×2, `Iteration Plan#F2`, `Software Architecture Document#F3`, `Test Evaluation Summary#F3`) |
| 2 | Los hallazgos en artefactos del Project Manager corregidos en este mismo turno: `Iteration Plan#F2` y los dos `Risk List#F1` | **Cumplido** | Ambos artefactos corregidos en el turno del propietario y cerrados por la lente que los emitió — sin hallazgo de re-emisión en REV-03 sobre ninguno de ellos |
| 3 | El cambio de significado de R004 declarado en el grafo; su arista única verificada limpia; las aristas `DependsOn` del registro sin SUSPECT | **Cumplido** | El cambio declarado, la arista R004 → BG-001 vigente y el registro sin arista en SUSPECT — verificado contra el grafo por el custodio y confirmado por la consolidación de REV-03 |
| 4 | La Visión publica sus dos correcciones antes de la revisión de las ocho aristas | **Cumplido** | Precedencia G1 antes de G4 ejecutada y verificada — las aristas se revisaron contando sobre la columna fuente única ya corregida |
| 5 | El Test Manager corrige las cuatro menciones a «único CU en High» y redirige los insumos de Elaboration | **Cumplido** | Los cuatro High reales (UC-001, UC-004, UC-005, UC-011) en Test Summary, Test Scope, Estrategia de cobertura y el diagrama de misión — cierre verificado en el contenido (`Test Evaluation Summary#F3`) |
| 6 | La tercera convocatoria reconcilia los 7 hallazgos y LCO-2, LCO-3 y LCO-8 quedan MET con sanción | **No cumplido** | La convocatoria reconcilió los 7 — pero LCO-2 quedó NO MET por un hallazgo nuevo (`Software Architecture Document#F4`, NFR-002 sin arista) y LCO-8 por dos (`Software Architecture Document#F4`, `Test Evaluation Summary#F4`); LCO-3 SÍ pasa a MET; sanción REFUSED — **iteration REQUIRED** |
| 7 | El Project Manager registra Plan y Lista de Riesgos como insumo de la evaluación de cierre, con el gasto del agente medido y los días de cola de la tercera convocatoria, cada reloj aparte | **Cumplido** | Este documento — gasto medido arriba (tokens 14.109.934, tiempo 0:58:04), cola humana aparte (3:59:04) |

**Resultados relativos al plan de la iteración:** 6 de 7 criterios cumplidos, 1 no cumplido (el criterio de puerta). La sanción negada por tercera vez materializa otra vez la contingencia declarada de R005 («el remedio es otra iteración», CON-032): la fase abre su cuarta iteración — nunca recorte de alcance declarado (el stakeholder lo confirmó por tercera vez), nunca aumento de paralelismo como remedio.

## Test Results

Del Test Evaluation Summary, sobre el estado SCM medido esta iteración (CON-022) — el hallazgo `Test Evaluation Summary#F4` (Mayor, Test Manager, It-4) exige que su párrafo de señales se reescriba sobre exactamente este estado, que esta evaluación mide en el mismo turno para dejarle la evidencia lista:

- **Señales de calidad observadas (estado medido hoy):** la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171, `success` sobre el commit `9b0d4c9f0430fd918bc0dc402acf9c4e2f1d8d12` en `main`, completada 2026-12-10 09:21:15Z. Los dos runs que el artefacto cita como vigentes (48380359101 y 48379080922) están superados — ese es el contenido de la corrección de `Test Evaluation Summary#F4`.
- **Defecto abierto sobre este artefacto:** `Test Evaluation Summary#F4` (Mayor, Test Manager, It-4, plazo antes de la cuarta convocatoria) — publica como señal vigente un tracker vacío y dos builds superadas, contra lo medido: el tracker registra el Issue #2 cerrado con `cr:complete` y cero abiertas, y la build vigente es la del run 48513561171 sobre `9b0d4c9f`. La conclusión cualitativa — la cadena de integración funciona — sigue siendo cierta; la evidencia está mal transcrita.
- **Verificabilidad (sin cambio):** 13 FR, 3 NFR y 5 AC clasificados con fase y método — 16 requisitos, 21 objetos exigibles; 12 de 12 CU con cobertura declarada. Ningún requisito sin camino de verificación — un camino que LCO-2 exige trazado también en el grafo, y ahí es exactamente donde la arista de NFR-002 falta (`Software Architecture Document#F4`).
- **Objetivo de prueba prioritario de Elaboration (sin cambio):** la PoC del flujo A1 de UC-001 sobre Chrome y Edge reales con la red realmente cortada (R003, Evitar), si su disparador DC §5.2 salta; el banco incluye entradas LDAP con puesto o extensión vacíos (R001, CON-027). Inception sigue sin producto de los 12 CU que verificar: las señales prueban que la cadena de integración funciona, nada más.

## External Changes

Sin Petición de Cambio: la junta registra cero CR abiertas hacia un artefacto (el historial completo contiene la única CR, la Issue #2, cerrada `cr:complete`) — los tres hallazgos nuevos son findings del ledger de revisión, no órdenes de cambio. Las decisiones del stakeholder registradas en esta convocatoria:

| Cambio registrado en esta convocatoria | Efecto sobre el alcance | Propietario del ajuste |
|---|---|---|
| El stakeholder reconfirma el alcance y los objetivos declarados («Yes», tercera vez consecutiva) | Ningún cambio: frontera confirmada tres veces | Sin ajuste |
| El stakeholder rehúsa la sanción por tercera vez (0 Críticos, 2 Mayores del hito, ninguno de su lente propia) y ordena: «Podéis corregir y cerrar los findings?» | Ningún cambio de alcance — orden de corrección y cierre de los tres hallazgos, sin condición, límite ni reordenación de la precedencia ya fijada, y sin reabrir alcance ni objetivos | Software Architect (los dos del SAD), Test Manager (el del TES); cierre por la lente técnica |
| La orden del Review Coordinator de la convocatoria anterior («ejecutar el orden ya priorizado, empezando por el Vision») quedó ejecutada | Sin acción pendiente de esa orden | — |

## Rework Required

Trabajo de corrección para It-4 — los tres hallazgos abiertos del ledger REV-03, ya con la orden del stakeholder de corregirlos y cerrarlos, con la única precedencia que la consolidación fija (los dos del SAD en el mismo turno del propietario; el del TES corre en paralelo):

```plantuml
@startgantt PortalIt4_AdjustmentChain
title It-3 - de la varianza REV-03 al ajuste de It-4: dos Mayores y un Menor en dos propietarios, los tres con la orden del stakeholder de corregir y cerrar
-- Inception --
[It-4: dos Mayores (SAD#F4, TES#F4) y un Menor (SAD#F5), en dos propietarios] lasts 1 day
-- Puerta --
[Cuarta convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] lasts 1 day
[Cuarta convocatoria de la puerta humana LCO — cola registrada al ocurrir (R005)] is colored in #F8CBAD

note bottom
  It-3 cerro los 7 heredados (verificados en contenido y grafo) y la puerta
  encontro 3 nuevos midiendo el estado real - el grafo y el SCM - no la
  lista heredada. Los tres llevan la orden del stakeholder: corregir y cerrar.
  La fase itera una cuarta vez (remedio de CON-032); sin caja y sin prevision
  de fase (CON-023). Puerta humana (salmon): dias de cola REGISTRADOS al
  ocurrir, jamas pronosticados (R005 - medidas: 0,49 - 0,03 - 0,17 dias).
end note
@endgantt
```

| Orden | Hallazgo | Acción que lo cierra | Propietario | Cierra |
|---|---|---|---|---|
| 1 | `Software Architecture Document#F4` (Mayor, `trace-gap`) | Publicar la fila de NFR-002 en la tabla Traceability del SAD — NFR-002 en `Traces From` del componente que la soporta, Link Type `Derives` (el runtime de COMP-002, cuya disponibilidad se mide; y/o el nodo de base de datos de ADR-005 si la cualidad se reparte) — y registrar la arista en el grafo para que el árbol la imprima; comprobar en el mismo movimiento que las filas de `Traces From` cubren los tres NFR declarados | Software Architect | Reviewer — desbloquea LCO-2 y su causa de LCO-8 |
| 2 | `Software Architecture Document#F5` (Menor, `contained-defect`) | Llevar la prosa de Architectural Representation al estado vigente — tercera convocatoria del hito LCO — sin fechar la versión del documento fuera del Document Control; ninguna cifra de iteración en la prosa | Software Architect — mismo turno y artefacto que el orden 1 | Reviewer — no bloquea la puerta |
| 3 | `Test Evaluation Summary#F4` (Mayor, `consumed-defect`) | Reescribir el párrafo de señales SCM sobre el estado medido en It-3 — el tracker contiene el Issue #2 cerrado con `cr:complete` y cero abiertas; la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171, `success` sobre `9b0d4c9f` en `main` (la evidencia de esta evaluación, sección Test Results, deja a Test Manager el estado exacto ya medido) —; retirar los dos números de run superados sin conservarlos como referencia, y contrastar la fila con el Change Request § Decisions and Status antes de publicar | Test Manager | Reviewer — desbloquea su causa de LCO-8 |

El cierre lo materializa la llamada `resolve_artifact_finding` de la lente técnica, después de verificar contra el estado medido — el grafo y el SCM —, no contra la afirmación del propietario. La revisión del orden 1 no depende de ninguna decisión del stakeholder.

**Criterios de salida de It-4, en la forma que la fase requiere:** los tres hallazgos corregidos y cerrados por su lente; LCO-2 legible en MET con los tres NFR cubiertos en la tabla; LCO-8 sin ningún Mayor abierto; la cuarta convocatoria verifica contra el estado medido y sanciona — si rehúsa, el remedio declarado sigue siendo otra iteración (CON-032), jamás recorte de alcance ni aumento de paralelismo.

**Lecciones aprendidas para It-4 y Elaboration:**

1. **Verificar contra el estado medido, no contra la lista heredada.** La tercera convocatoria cerró el 100 % de la lista que heredó y no estuvo limpia: los tres defectos nuevos existían fuera de toda lista — NFR-002 no estaba en la lista de nadie, el TES citaba runs superados, el SAD se rotuló atrasado. La regla operativa que la cuarta convocatoria fija para la puerta: cada cierre se comprueba contra el grafo de trazas y el estado del SCM del día, y la lista heredada es solo el mínimo de lo que se mira.
2. **Aristas del grafo y filas de tabla van juntas.** Una cualidad declarada (NFR-002) condujo decisiones arquitectónicas verosímiles — la tabla Quality y dos ADR la citan — sin tener camino en el grafo; el consumo lo detectó el TES, obligado a asignarle fase sin componente. La regla en It-4: una fila `Traces From` que añada una arista la registra en el grafo en el mismo turno, y ningún requisito declarado queda solo en prosa.
3. **Evidencia SCM: el run vigente se midió, no se releyó de la iteración anterior.** Los dos runs citados caducaron antes de la iteración que el documento describe. La regla: la señal que un artefacto publica se consulta en el turno en que se escribe y se contrasta contra la otra fuente de la misma puerta (Change Request § Decisions and Status) antes de publicar.
4. **La cola humana escala con las convocatorias, no con el trabajo.** Gasto plano (0:58 en It-2 e It-3) y cola multiplicada por dos órdenes de magnitud entre la segunda y la tercera convocatoria: cada convocatoria extra paga la cola entera de nuevo. La palanca de control que este dato arma no es de alcance ni de paralelismo: es cerrar el ciclo de convocatoria — convocatoria limpia, verificación contra lo medido, sanción — y conservar la cola como riesgo puntuable (R005: 0,69 días acumulados).
5. **Los artefactos sin hallazgo no se tocan (preservación).** Use-Case Model, Supplementary Specification, Development Case, Vision, Change Request y los artefactos propios del Project Manager (Iteration Plan, Risk List) cerraron limpios o sin defecto en REV-03: It-4 no los reabre — toca dos artefactos con tres acciones y una precedencia.