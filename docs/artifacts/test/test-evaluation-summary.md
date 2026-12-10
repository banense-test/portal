## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Estado | Borrador — pendiente de la segunda revisión del hito LCO |
| Hito objetivo | Lifecycle Objectives (LCO) |
## Test Scope

### Misión de evaluación de Inception IT-1

Evaluar, para la revisión del hito Lifecycle Objectives, si el esbozo de fase define un esfuerzo de prueba verificable: que los 12 casos de uso derivados de los requisitos declarados sean verificables contra sus reglas fijadas, que los riesgos identificados conduzcan el objetivo de cada iteración subsiguiente y que la infraestructura de prueba declarada baste para las verificaciones previstas. La misión de esta fase es de proceso, no de producto: en Inception no se ejecutan casos contra el producto ni se emite su veredicto de calidad — ese veredicto llega en Elaboration y Construction.

Criterios de salida de esta fase (aceptables, no perfectos — sin 100% de cobertura esperado): misión registrada, riesgos de prueba identificados con dueño, cada requisito declarado clasificado según su verificabilidad, infraestructura de prueba identificada con los sistemas de sustitución declarados y veredicto por cada AC registrable sin producto. Los umbrales go/no-go por iteración se fijan en la fase que ejecuta la verificación, no aquí.

[OMITTED: Test Plan — el artefacto opcional no se produce: su disparador DC §5.2 (entrega formal / auditoría regulatoria / informe contractual de pruebas) no salta en este proyecto y el Development Case lo decide; el alcance de prueba por iteración lo declara el Iteration Plan del Project Manager. Esta sección conserva la misión de evaluación y la estrategia iniciales.]

### Objetos exigibles y su verificabilidad

| Objeto exigible | Reglas fijadas que lo hacen verificable | Fuente | Fase de verificación |
|---|---|---|---|
| AC-001 — fichar sin ayuda de RRHH ni del equipo | Flujo principal de UC-001 | Work Order (AC) | Transition, con usuarios reales |
| AC-002 — publicar noticia sin asistencia técnica | Flujo principal de UC-007 | Work Order (AC) | Transition, con usuarios reales |
| AC-003 — teléfono o email en menos de 10 segundos | UC-011, búsqueda por nombre, departamento u oficina | Work Order (AC) | Transition, con usuarios reales |
| AC-004 — 80% completa un fichaje sin formación | AC-001 más el hábito adoptado — necesita población real | Work Order (AC); BG-003 fija la ventana de 3 meses | Transition, medición en producción |
| AC-005 — fichaje con red caída hasta 5 min no se pierde | Flujo A1 de UC-001: localStorage, clave de idempotencia, reintento del POST, hora exacta de la pulsación | Work Order (AC); FR-013 fija el mecanismo | Elaboration (PoC: navegador real y red real cortada, CON-025, CON-027); Transition |
| NFR-001 — carga < 3 s, fichaje < 1 s, como lo vive el empleado | Especificación Complementaria, sección Performance | Suplemento (NFR) | Construction y Transition, medición en la red corporativa |
| NFR-002 — disponibilidad L-V 7:00–19:00 | Especificación Complementaria, sección Reliability | Suplemento (NFR) | Transition y operación de Infraestructura (CON-028) |
| NFR-003 — auditoría de escrituras de gestión | Rastro PostgreSQL escrito en la misma transacción, lectura directa de base de datos | Suplemento (NFR) | Construction, verificación directa en base de datos |

Fuera de la verificabilidad de esta fase, sin umbrales que inventar: BG-001 (el 50% exige la línea base de la práctica manual actual, cuyo registro transferió la Risk List a STK-001 — R004), BG-002 (exige población real fichando) y BG-003 (ventana de 3 meses).

Cobertura por CU: 12 de 12, todos derivados de requisitos declarados obligatorios del Work Order — base suficiente para que Elaboration especifique el detalle de UC-001 (los flujos A1, A2 y A3) y de UC-009 (la invariante de una sola destacada, CON-009) antes del detalle de los diez restantes. Insumos de prueba previstos en Elaboration: TC-NNN de UC-001 y de UC-009, y la PoC del flujo A1 contra los navegadores objetivo.

Riesgos que estructuran el esfuerzo (Risk List): R003 (Evitar — dueño Test Designer / Test Manager) fija el objetivo de prueba más importante de Elaboration; R001 fija la clase del banco del directorio (entradas de las 3 oficinas con puesto o extensión vacíos, CON-027); R005 condiciona el calendario de la validación humana contra los sistemas reales — CON-032 acepta su cola y el remedio declarado es otra iteración.

```plantuml
@startuml Portal_TES_MisionEvaluacion
title Misión de evaluación por iteración — flujo de prueba del ciclo de vida (Test Manager, Inception IT-1)
|#LightBlue|Inception (IT-1)|
start
:Se carga el contexto: Visión, Use-Case Model, Especificación Complementaria, SAD y Risk List;
if (¿Disparador del Test Plan salta — Development Case §5.2?) then (sí)
  :Se produce el Test Plan (misión, estrategia, recursos, cronograma);
else (no — veredicto registrado)
  :La misión de evaluación se registra en el Test Evaluation Summary;
endif
:Se valora la verificabilidad de cada requisito declarado (FR-001 a FR-013, NFR-001 a NFR-003, AC-001 a AC-005);
note right
  Riesgos de prueba de la Risk List: R003 encabeza
  (Evitar — dueño Test Designer / Test Manager);
  R001 condiciona el banco del directorio;
  R005 (cola humana) condiciona el calendario —
  el remedio declarado es otra iteración (CON-032).
end note
:Infraestructura de prueba: sustitutos OIDC y LDAP (CON-027), navegadores Chrome y Edge (CON-025), PostgreSQL 18 (CON-019), CI del proveedor SCM (CON-022);
|#LightYellow|Elaboration (siguiente fase)|
:El Test Designer especifica los casos de UC-001 (flujo A1) y UC-009 (invariante CON-009);
if (¿Disparador PoC salta?) then (sí)
  :PoC de R003: red real cortada en Chrome y Edge (CON-025) — primer banco de ensayo del mecanismo;
  :PoC de R001: directorio de prueba (CON-027) con entradas de las 3 oficinas y campos vacíos;
else (no)
  :El banco de ensayo se ejecuta con el primer producto de Construction;
endif
|#LightGreen|Construction (cada iteración)|
repeat
  :Prueba de función de los CU de la iteración (Test Designer);
  :Regresión obligatoria de lo construido en iteraciones previas;
  :Insumo del veredicto: métricas del tracker SCM y estado de la build CI (CON-022);
repeat while (¿Falta cubrir CU o quedan defectos prioritarios abiertos?) is (sí)
-> no;
|#Red|Transition|
:Verificación de AC-001 a AC-005 con usuarios reales (despliegue de Infraestructura, CON-028);
:Medición de NFR-001 como la vive el empleado (carga < 3 s, fichaje < 1 s);
if (¿Misión de evaluación satisfecha?) then (sí)
  :Recomendación de despliegue a Infraestructura (CON-028);
else (no)
  :Otra iteración — remedio declarado (CON-032);
  :El alcance declarado jamás se recorta ni se aplaza;
endif
stop
@enduml
```

### Infraestructura de prueba

Mínima y declarada: Chrome y Edge actuales (CON-025, las únicas plataformas objetivo), PostgreSQL 18 con el parche flotante y la mayor fijada (CON-019), CI del proveedor SCM que corre build y tests sin guardar datos ni credenciales de producción y sin desplegar (CON-022), y los sistemas de sustitución que el equipo construye y controla (CON-027): emisor OIDC de prueba con el cliente registrado de marcador, y directorio LDAP de prueba con los atributos declarados, incluidas entradas con el puesto o la extensión vacíos. La validación contra el Keycloak y el AD reales la hacen personas — Infraestructura, con RRHH — antes del cierre de Elaboration, trabajo fuera del plan del equipo (CON-027, CON-032): su cola es R005. El backup de la instancia lo cubre la práctica existente de Infraestructura (CON-031); ni backup ni restauración se diseñan aquí.

La verificabilidad del mecanismo de reintento exige la pila entera viva: el flujo A1 cruza script de página, localStorage, idempotencia y marca de tiempo del cliente sobre un servidor completo — un simulador de HTTP no la ejercita. Para R003 el banco de ensayo es en consecuencia la PoC de Elaboration (navegadores objetivo reales y red realmente cortada, no un suplente del navegador ni red simulada). El servidor de la PoC es la aplicación .NET 10 contra PostgreSQL 18 (CON-016, CON-019): un servidor de respuestas prefabricadas no puede aceptar la marca de tiempo del cliente ni rechazar duplicados como lo hace el comportamiento declarado.

### Estrategia de cobertura y de ejecución

Por niveles, desde el más abstracto: los AC fijan los escenarios que un hito exige (AC-001 a AC-004 en Transition, AC-005 en Elaboration y Transition); los 12 CU fijan la cobertura funcional (el flujo A1 de UC-001 es el ancla por R003 y AC-005); las reglas fijadas del Work Order fijan los datos de prueba (columnas y formatos de CON-006, régimen de correcciones de CON-008 con valor anterior y motivo, invariante de una sola destacada de CON-009, cuatro valores cerrados de CON-010, granularidad de CON-007); los sistemas de sustitución de CON-027 fijan el entorno, con entradas de campo vacío incluidas para R001. La CI (CON-022) cubre la verificación automática en cada commit durante Construction; la cobertura de función de los CU y la verificación de los AC exigen casos de prueba diseñados y ejecución registrada más allá de la build.

La regresión es obligatoria en cada iteración de Construction: ningún cierre sin ella — acumular deuda de defectos sin descubrir es el anti-patrón de la disciplina, y la presión de calendario no la elimina (si el mecanismo de reintento falla en la PoC, el remedio declarado es otra iteración, CON-032, nunca saltarse la regresión). El coste de prueba se planifica en el rango 30–50% del esfuerzo del proyecto; orden de magnitud por fase: despreciable en Inception (sin producto verificado), moderado en Elaboration (detalle de UC-001 y UC-009 más PoC), mayor en Construction (función y regresión por iteración) y concentrado sin desviarse todo ahí en Transition (verificación de AC con usuarios reales). El gasto se registra y pronostica el siguiente — nunca recorta el alcance declarado (CON-023).

Estados de defecto adoptados: Nueva, En análisis, Corregida, Verificada, Rechazada, Aplazada — con transición única de Corregida a Verificada a cargo de la verificación que re-ejecuta el caso. El tracker SCM (issues del repositorio, CON-022) es la única fuente de verdad del conteo de defectos; ningún registro paralelo duplica sus números.

## Test Summary

Veredicto de la misión de esta fase:

- Los 13 requisitos declarados (FR-001 a FR-013, NFR-001 a NFR-003, más AC-001 a AC-005 como objetos de aceptación) son todos verificables: los 12 CU los refinan con reglas fijadas y la tabla de objetos exigibles de la sección Test Scope asigna fase y método de verificación a cada uno. Ningún requisito declarado queda sin camino de verificación.
- Señales de calidad observadas este iteración (SCM, CON-022): la build del pipeline `.github/workflows/ci.yml` reporta success — run 48379080922, commit 6e9020bab7b42bdd8dc29366ed19746c9eb928ad en `main` — y el tracker de issues no registra ninguna entrada. En Inception no hay producto de los 12 CU que verificar: las señales prueban que la cadena de integración declarada funciona y que el tracker arranca vacío, nada más.
- La misión de proceso de esta fase se satisface con el contenido de este documento: misión registrada, riesgos de prueba con dueño (R003, R001, R005), verificabilidad clasificada por requisito, infraestructura de sustitución declarada (CON-027) y veredicto por objeto exigible sin producto. El veredicto de calidad del producto no se emite en esta fase: no existe aún un producto que lo reciba.

## Defects and Incidents

- Defectos: ninguno. El tracker SCM del repositorio no registra ninguna issue (consulta en estado all, sin filtro de etiquetas) — observación directa, no suposición. Los primeros defectos de producto se esperan en Elaboration, a partir de la PoC del flujo A1 de UC-001 (R003), y desde entonces el conteo de esta sección se alimenta del tracker — única fuente de verdad (CON-022).
- Incidentes: ninguno registrado. La cola humana de validación contra los sistemas reales (CON-027) permanece como riesgo R005 — no como incidente; se registrará como incidente solo si el calendario la materializa.
- El run 48379080922 de la CI terminó en success: la build es una señal de calidad recogida en Test Summary, no un incidente.

## Conclusions

- Veredicto de la disciplina de pruebas para esta fase: el esbozo de Inception define un esfuerzo de prueba verificable — la misión de evaluación de proceso se satisface, los riesgos de prueba tienen dueño y estrategia, y la infraestructura declarada basta para las verificaciones previstas bajo el régimen de sistemas de sustitución de CON-027. El portal es viable desde la óptica de pruebas para continuar a Elaboration.
- Recomendaciones que el Iteration Plan de la siguiente fase debe recoger: (1) el objetivo de prueba prioritario de Elaboration es la PoC del flujo A1 de UC-001 sobre Chrome y Edge reales con la red realmente cortada (R003, Evitar) — si su disparador DC §5.2 salta; (2) los umbrales go/no-go de cada iteración de Construction quedan en los Iteration Plan (el Test Plan es opcional no disparado); (3) la regresión es obligación de cierre de cada iteración de Construction desde la primera; (4) la medición de la línea base de BG-001 es insumo de entrada de la verificación de Transición y su dueño es STK-001 (R004, transferida); (5) la validación contra el Keycloak y el AD reales corre por el calendario de Infraestructura con RRHH antes del cierre de Elaboration (CON-027, R005) — si retrasa un hito, el remedio declarado es otra iteración (CON-032).
- El hito Lifecycle Objectives sigue pendiente de revisión: este documento es insumo del veredicto, no el veredicto del hito.