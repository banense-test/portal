## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — evolución de la línea base de Inception It-4; prepara y no declara la sanción del hito LCA |
| Hito objetivo | Elaboration milestone (Lifecycle Architecture) — en curso, no alcanzado |
## Test Scope
### Objetos exigibles y su verificabilidad

Declaración del Development Case: 13 requisitos funcionales (FR-001 a FR-013), 3 no funcionales (NFR-001 a NFR-003) y 5 criterios de aceptación (AC-001 a AC-005); el conjunto de objetos exigibles suma 21. En el ámbito de la auditoría de destacar/quitar destacado: la auditoría ya no es objeto exigible tras la decisión del stakeholder en la revisión de It-1 (criterio «no auditar»; la función FR-010 y la invariante CON-009 permanecen en alcance, pero su traza de auditoría no).

| Objeto exigible | Reglas fijadas que lo hacen verificable | Fuente | Fase de verificación |
|---|---|---|---|
| FR-001 a FR-013, caso por caso (12 casos de uso derivados) | Flujos principales y alternativos fijados por caso de uso | Work Order (FR) | Cobertura funcional y regresión en cada iteración de Construction; verificación funcional con la CI (CON-022) |
| NFR-001 — carga < 3 s, fichaje < 1 s, como lo vive el empleado | Especificación Complementaria, sección Performance | Suplemento (NFR) | Construction y Transition, medición en la red corporativa |
| NFR-002 — disponibilidad L-V 7:00–19:00 | Especificación Complementaria, sección Reliability | Suplemento (NFR) | Transition y operación de Infraestructura (CON-028) |
| NFR-003 — auditoría de escrituras de gestión: lista cerrada de publicar, editar y despublicar noticias, cambiar la categoría del trabajador y corregir/insertar un fichaje (valor anterior y motivo solo en la corrección/inserto); rastro PostgreSQL escrito en la misma transacción, lectura directa de base de datos | La lista cerrada del objeto es la norma: destacar y quitar el destacado no es un objeto exigible de auditoría (decisión del stakeholder — la función FR-010 y la invariante CON-009 permanecen en alcance, sin traza de auditoría) | Suplemento (NFR) | Construction, verificación directa en base de datos |
| AC-001 — fichar sin ayuda de RRHH ni del equipo | Flujo principal de UC-001 | Work Order (AC) | Transition, con usuarios reales |
| AC-002 — publicar noticia sin asistencia técnica | Flujo principal de UC-007 | Work Order (AC) | Transition, con usuarios reales |
| AC-003 — teléfono o email en menos de 10 segundos | UC-011, búsqueda por nombre, departamento u oficina | Work Order (AC) | Transition, con usuarios reales |
| AC-004 — 80% completa un fichaje sin formación | AC-001 más el hábito adoptado — necesita población real; resultado de negocio posterior al proyecto, medido por Miguel Torres (STK-002) con el equipo de Infraestructura fuera del proyecto — ningún hito del proyecto lo bloquea, ni Transition T1 lo cierra | Work Order (AC); decisión del stakeholder en la revisión de It-1 (Review Record); BG-003 permanece con su ventana de 3 meses | Post-proyecto, medición externa — no es criterio de salida del hito PR ni de ninguna iteración |
| AC-005 — fichaje con red caída hasta 5 min no se pierde | Flujo A1 de UC-001: localStorage, clave de idempotencia, reintento del POST, hora exacta de la pulsación | Work Order (AC); FR-013 fija el mecanismo | Elaboration (PoC: navegador real y red real cortada, CON-025, CON-027); Transition |

Fuera de la verificabilidad de esta fase, sin umbrales que inventar: BG-001 (el 50% exige la línea base de la práctica manual actual — la medición se hace fuera del proyecto, una vez entregado, como verificación retrospectiva, decisión del stakeholder en la revisión de It-2; R004 queda transferida a STK-001), BG-002 (exige población real fichando) y BG-003 (ventana de 3 meses, cuyo extremo queda posterior al hito PR, decisión del stakeholder ya registrada). Cobertura por CU: 12 de 12, todos derivados de requisitos declarados obligatorios del Work Order — base suficiente para que Elaboration especifique primero el detalle de los cuatro CU en Volatility: High de la columna única del Use-Case Model (UC-001: los flujos A1, A2 y A3; UC-004 y UC-005: los formatos de CON-006 y el régimen de correcciones de CON-008; UC-011: los huecos de R001) y después el de UC-009 y de UC-010 (la invariante de una sola destacada, CON-009) antes del detalle de los diez restantes. Insumos de prueba previstos en Elaboration: TC-NNN de los cuatro CU en Volatility: High — UC-001 (flujos A1, A2 y A3), UC-004 y UC-005 (formatos de CON-006 y régimen de correcciones de CON-008), UC-011 (huecos de R001) —, además de los de UC-009 y UC-010 por la invariante de una sola destacada (CON-009), y la PoC del flujo A1 contra los navegadores objetivo.

Riesgos que estructuran el esfuerzo (Risk List): R003 (Evitar — dueño Test Designer / Test Manager) fija el objetivo de prueba más importante de Elaboration y vive en el flujo A1 de UC-001, primero de los cuatro CU en Volatility: High de la columna única del Use-Case Model (UC-001, UC-004, UC-005, UC-011); R001 fija la clase del banco del directorio y es el mismo riesgo que da a UC-011 su volatilidad High (entradas de las 3 oficinas con puesto o extensión vacíos, CON-027); R005 condiciona el calendario de la validación humana contra los sistemas reales — CON-032 acepta su cola y el remedio declarado es otra iteración.

```plantuml
@startuml Portal_TES_MisionEvaluacion
title Mision de evaluacion por fase - flujo de prueba del ciclo de vida (Test Manager, Inception)
|#LightBlue|Inception|
start
:Se carga el contexto: Vision, Use-Case Model, Especificacion Complementaria, SAD y Risk List;
if (¿Disparador del Test Plan salta - Development Case §5.2?) then (sí)
  :Se produce el Test Plan (mision, estrategia, recursos, cronograma);
else (no - veredicto registrado)
  :La mision de evaluacion se registra en el Test Evaluation Summary;
endif
:Se valora la verificabilidad de cada requisito declarado (FR-001 a FR-013, NFR-001 a NFR-003, AC-001 a AC-005);
note right
  Riesgos de prueba de la Risk List: R003 encabeza
  (Evitar - dueño Test Designer / Test Manager), vive en el
  flujo A1 de UC-001 (primero de los cuatro CU en
  Volatility: High de la columna del Use-Case Model:
  UC-001, UC-004, UC-005, UC-011);
  R001 condiciona el banco del directorio y el detalle
  de UC-011 (entradas con puesto o extension vacios);
  R005 (cola humana) condiciona el calendario -
  el remedio declarado es otra iteracion (CON-032).
end note
:Infraestructura de prueba: sustitutos OIDC y LDAP (CON-027), navegadores Chrome y Edge (CON-025), PostgreSQL 18 (CON-019), CI del proveedor SCM (CON-022);
|#LightYellow|Elaboration|
:El Test Designer especifica primero el detalle de los cuatro CU en Volatility: High (UC-001: flujos A1, A2 y A3 - el A1 con R003; UC-004 y UC-005: formatos CON-006 y régimen CON-008; UC-011: huecos de R001) y despues el de UC-009 y de UC-010 (invariante CON-009);
if (¿Disparador PoC salta?) then (sí)
  :PoC de R003: red real cortada en Chrome y Edge (CON-025) - primer banco de ensayo del mecanismo;
  :PoC de R001: directorio de prueba (CON-027) con entradas de las 3 oficinas y campos vacios;
else (no)
  :El banco de ensayo se ejecuta con el primer producto de Construction;
endif
|#LightGreen|Construction (cada iteracion)|
repeat
  :Prueba de funcion de los CU de la iteracion (Test Designer);
  :Regresion obligatoria de lo construido en iteraciones previas;
  :Insumo del veredicto: metricas del tracker SCM y estado de la build CI (CON-022);
repeat while (¿Falta cubrir CU o quedan defectos prioritarios abiertos?) is (sí)
-> no;
|#Red|Transition|
:Verificacion de AC-001, AC-002, AC-003 y AC-005 con usuarios reales (despliegue de Infraestructura, CON-028);
:Medicion de NFR-001 como la vive el empleado (carga < 3 s, fichaje < 1 s);
:AC-004 y BG-003: resultado de negocio posterior al proyecto, medido por STK-002 con Infraestructura - ningun hito lo bloquea;
if (¿Mision de evaluacion satisfecha?) then (sí)
  :Recomendacion de despliegue a Infraestructura (CON-028);
else (no)
  :Otra iteracion - remedio declarado (CON-032);
  :El alcance declarado jamas se recorta ni se aplaza;
endif
stop
@enduml
```

### Infraestructura de prueba

Mínima y declarada: Chrome y Edge actuales (CON-025, las únicas plataformas objetivo), PostgreSQL 18 con el parche flotante y la mayor fijada (CON-019), CI del proveedor SCM que corre build y tests sin guardar datos ni credenciales de producción y sin desplegar (CON-022), y los sistemas de sustitución que el equipo construye y controla (CON-027): emisor OIDC de prueba con el cliente registrado de marcador, y directorio LDAP de prueba con los atributos declarados, incluidas entradas con el puesto o la extensión vacíos. La validación contra el Keycloak y el AD reales la hacen personas — Infraestructura, con RRHH — antes del cierre de Elaboration, trabajo fuera del plan del equipo (CON-027, CON-032): su cola es R005. El backup de la instancia lo cubre la práctica existente de Infraestructura (CON-031); ni backup ni restauración se diseñan aquí.

La verificabilidad del mecanismo de reintento exige la pila entera viva: el flujo A1 cruza script de página, localStorage, idempotencia y marca de tiempo del cliente sobre un servidor completo — un simulador de HTTP no la ejercita. Para R003 el banco de ensayo es en consecuencia la PoC de Elaboration (navegadores objetivo reales y red realmente cortada, no un suplente del navegador ni red simulada). El servidor de la PoC es la aplicación .NET 10 contra PostgreSQL 18 (CON-016, CON-019): un servidor de respuestas prefabricadas no puede aceptar la marca de tiempo del cliente ni rechazar duplicados como lo hace el comportamiento declarado.

### Estrategia de cobertura y de ejecución

Por niveles, desde el más abstracto: los AC fijan los escenarios que un hito exige (AC-001 a AC-003 y AC-005 en Transition, AC-005 en Elaboration y Transition; AC-004 fuera del proyecto, medida por STK-002 con Infraestructura); los 12 CU fijan la cobertura funcional y el detalle se especifica primero en los cuatro CU en Volatility: High de la columna única del Use-Case Model — UC-001 con su flujo A1, ancla por R003 y AC-005; UC-004 y UC-005 por los formatos de CON-006 y el régimen de correcciones de CON-008; UC-011 por los huecos de R001; las reglas fijadas del Work Order fijan los datos de prueba (columnas y formatos de CON-006, régimen de correcciones de CON-008 con valor anterior y motivo, invariante de una sola destacada de CON-009 — verificable en UC-009 y UC-010 en todos los caminos que tocan el destacado —, cuatro valores cerrados de CON-010, granularidad de CON-007); los sistemas de sustitución de CON-027 fijan el entorno, con entradas de campo vacío incluidas para R001. La CI (CON-022) cubre la verificación automática en cada commit durante Construction; la cobertura de función de los CU y la verificación de los AC exigen casos de prueba diseñados y ejecución registrada más allá de la build.

La regresión es obligación de cierre de cada iteración de Construction y objetivo prioritario junto con la PoC del flujo A1 en Elaboration: ningún cierre sin ella — acumular deuda de defectos sin descubrir es el anti-patrón de la disciplina, y la presión de calendario no la elimina (si el mecanismo de reintento falla en la PoC, el remedio declarado es otra iteración, CON-032, nunca saltarse la regresión). La carga de prueba se planifica en cada iteración con los insumos de la misión, sin acotación previa por porcentaje: los umbrales go/no-go por iteración los fijan los Iteration Plan de la fase que ejecuta la verificación, nunca este documento. El gasto se registra y pronostica el siguiente — nunca recorta el alcance declarado (CON-023).

Estados de defecto adoptados: Nueva, En análisis, Corregida, Verificada, Rechazada, Aplazada — con transición única de Corregida a Verificada a cargo de la verificación que re-ejecuta el caso. El tracker SCM (issues del repositorio, CON-022) es la única fuente de verdad del conteo de defectos; ningún registro paralelo duplica sus números.

### Misión de evaluación de Inception

Evaluar, para la revisión del hito Lifecycle Objectives, si el esbozo de fase define un esfuerzo de prueba verificable: que los 12 casos de uso derivados de los requisitos declarados sean verificables contra sus reglas fijadas, que los riesgos identificados conduzcan el objetivo de cada iteración subsiguiente y que la infraestructura de prueba declarada baste para las verificaciones previstas. La misión de esta fase es de proceso, no de producto: en Inception no se ejecutan casos contra el producto ni se emite su veredicto de calidad — ese veredicto llega en Elaboration y Construction.

Criterios de salida de esta fase (aceptables, no perfectos — sin 100% de cobertura esperado): misión registrada, riesgos de prueba identificados con dueño, cada requisito declarado clasificado según su verificabilidad, infraestructura de prueba identificada con los sistemas de sustitución declarados y veredicto por cada AC registrable sin producto. Los umbrales go/no-go por iteración se fijan en la fase que ejecuta la verificación, no aquí.

[OMITTED: Test Plan — el artefacto opcional no se produce: su disparador DC §5.2 (entrega formal / auditoría regulatoria / informe contractual de pruebas) no salta en este proyecto y el Development Case lo decide; el alcance de prueba por iteración lo declara el Iteration Plan del Project Manager. Esta sección conserva la misión de evaluación y la estrategia iniciales.]

## Test Summary
Veredicto de la misión de esta fase:

- Todos los requisitos declarados son verificables: 13 funcionales (FR-001 a FR-013), 3 no funcionales (NFR-001 a NFR-003) y 5 criterios de aceptación (AC-001 a AC-005) — 16 requisitos declarados, 21 objetos exigibles (13 FR + 3 NFR + 5 AC). Los 12 casos de uso los refinan con reglas fijadas y la tabla de objetos exigibles de la sección Test Scope asigna fase y método de verificación a cada objeto. Ningún requisito declarado queda sin camino de verificación.
- Señales de calidad observadas en esta iteración (SCM, CON-022), medidas en It-4: el tracker de issues del repositorio contiene una entrada, el Issue #2 — cerrada con `cr:complete`, cero Issues abiertas (consulta en estado all, sin filtro de etiquetas, esta iteración) —, y la build vigente del pipeline `.github/workflows/ci.yml` es el run 48513561171, success sobre el commit 9b0d4c9f0430fd918bc0dc402acf9c4e2f1d8d12 en `main`, completado 2026-12-10T09:21:15Z. En Inception no hay producto de los 12 CU que verificar: las señales prueban que la cadena de integración declarada funciona y que el tracker alberga su único registro ya cerrado, nada más. Este estado coincide con el que publica el artefacto Change Request § Decisions and Status de la misma convocatoria de la puerta.
- La misión de proceso de esta fase se satisface con el contenido de este documento: misión registrada, riesgos de prueba con dueño (R003, R001, R005), verificabilidad clasificada por objeto exigible, infraestructura de sustitución declarada (CON-027) y veredicto por cada objeto sin producto. El veredicto de calidad del producto no se emite en esta fase: no existe aún un producto que lo reciba.
- Insumo consumido corregido — volatilidad: la columna única del Use-Case Model declara cuatro CU en Volatility: High — UC-001 (el flujo offline, con R003 en su flujo A1), UC-004 y UC-005 (el bloque de formatos de CON-006 y del régimen de correcciones de CON-008) y UC-011 (el acoplamiento a AD, con los huecos de R001) —; este documento los cita como insumo, no los vuelve a declarar. R003 sigue viviendo en el flujo A1 de UC-001 y el ancla de prueba no cambia; el detalle de los cuatro encabeza el que Elaboration especificará.
- Insumo consumido corregido — AC-004 y BG-003: resultado de negocio posterior al proyecto. Ningún hito del proyecto se bloquea por su medición; la mide Miguel Torres (STK-002) con el equipo de Infraestructura, fuera del proyecto y fuera de cualquier iteración — este documento no la asigna a la iteración T1 de Transición ni a ninguna otra. La decisión del stakeholder queda registrada y ejecutada en la tabla de objetos exigibles.
## Defects and Incidents
- Defectos de producto: ninguno. El tracker SCM del repositorio registra una entrada, el Issue #2 — change request de registro cerrada con `cr:complete`, cero Issues abiertas (consulta en estado all, sin filtro de etiquetas, esta iteración) —, que no es un defecto de producto: el conteo de defectos arranca vacío. Los primeros defectos de producto se esperan en Elaboration, a partir de la PoC del flujo A1 de UC-001 (R003), y desde entonces el conteo de esta sección se alimenta del tracker — única fuente de verdad (CON-022).
- Incidentes: ninguno registrado. La cola humana de validación contra los sistemas reales (CON-027) permanece como riesgo R005 — no como incidente; se registrará como incidente solo si el calendario la materializa. La sanción REFUSED de la tercera convocatoria del hito ya llevó su remedio declarado: esta cuarta convocatoria es la materialización de «otra iteración» (CON-032) — proceso, no incidente.
- La build vigente de la CI terminó en success (run 48513561171, commit 9b0d4c9f0430fd918bc0dc402acf9c4e2f1d8d12 en `main`, completado 2026-12-10T09:21:15Z): señal de calidad recogida en Test Summary, no un incidente. Nada en el tracker ni en la build constituye defecto abierto ni incidente en esta iteración.
## Conclusions
- Veredicto de la disciplina de pruebas para esta fase: el esbozo de Inception define un esfuerzo de prueba verificable — la misión de evaluación de proceso se satisface, los riesgos de prueba tienen dueño y estrategia (R003 Evitar sobre el flujo A1 de UC-001, primero de los cuatro CU en Volatility: High de la columna única del Use-Case Model — UC-001, UC-004, UC-005, UC-011; R001 sobre el banco del directorio, el mismo riesgo que da su volatilidad High a UC-011; R005 sobre el calendario de validación humana), y la infraestructura declarada basta para las verificaciones previstas bajo el régimen de sistemas de sustitución de CON-027. El portal es viable desde la óptica de pruebas para continuar a Elaboration.
- Recomendaciones que el Iteration Plan de la siguiente fase debe recoger: (1) el objetivo de prueba prioritario de Elaboration es la PoC del flujo A1 de UC-001 sobre Chrome y Edge reales con la red realmente cortada (R003, Evitar) — si su disparador DC §5.2 salta; (2) los umbrales go/no-go de cada iteración de Construction quedan en los Iteration Plan (el Test Plan es opcional no disparado); (3) la regresión es obligación de cierre de cada iteración de Construction desde la primera; (4) la medición que BG-001 exige — la línea base del tiempo manual de RRHH — se hace fuera del proyecto, una vez entregado, como verificación retrospectiva: la registra el Risk List con dueño STK-001 (R004) y ninguna etapa del proyecto programa su captura; (5) la validación contra el Keycloak y el AD reales corre por el calendario de Infraestructura con RRHH antes del cierre de Elaboration (CON-027, R005) — si retrasa un hito, el remedio declarado es otra iteración (CON-032).
- Alcance restablecido: la auditoría que los objetos exigibles cubren es la lista cerrada de NFR-003 — publicar, editar y despublicar noticias, cambiar la categoría del trabajador y corregir/insertar un fichaje (valor anterior y motivo solo en la corrección/inserto); destacar y quitar el destacado no es objeto de auditoría (la función FR-010 y la invariante CON-009 permanecen en alcance). Ningún hito del proyecto queda bloqueado por la medición de AC-004/BG-003: resultado de negocio posterior al proyecto, medido por STK-002 con Infraestructura fuera del proyecto.
- El hito Lifecycle Objectives sigue sin sanción para avanzar más allá de él tras tres revisiones: este documento es insumo de la cuarta convocatoria del hito, no el veredicto — el estado del proyecto sigue sin sanción, y la producción de esta iteración es lo que la cuarta convocatoria juzgará.
