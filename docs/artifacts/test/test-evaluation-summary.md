## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — evolución de la línea base de Inception It-4; prepara y no declara la sanción del hito LCA |
| Hito objetivo | Elaboration milestone (Lifecycle Architecture) — en curso, no alcanzado |
## Test Scope
### Objetos exigibles y su verificabilidad

Declaración del Development Case: 13 requisitos funcionales (FR-001 a FR-013), 3 no funcionales (NFR-001 a NFR-003) y 5 criterios de aceptación (AC-001 a AC-005); el conjunto de objetos exigibles suma 21. En el ámbito de la auditoría: destacar y quitar el destacado NO son objeto exigible de auditoría tras la decisión del stakeholder (la función FR-010 y la invariante CON-009 permanecen en alcance; la lista cerrada de NFR-003 es la norma).

| Objeto exigible | Reglas fijadas que lo hacen verificable | Fuente | Fase de verificación |
|---|---|---|---|
| FR-001 a FR-013, caso por caso (12 casos de uso derivados) | Flujos principales y alternativos fijados por caso de uso; reglas de negocio CON-004 a CON-011 y CON-026 impuestas en el servidor | Work Order (FR) | Cobertura funcional y regresión en cada iteración de Construction con la CI (CON-022); en Elaboration la verificación alcanza el primer incremento ejecutable — sustitutos de CON-027 y la API de COMP-002 (el código `FichajeService` medido en la Vista de Implementación del SAD) — sin producto desplegado |
| NFR-001 — carga < 3 s, fichaje < 1 s, como lo vive el empleado | Especificación Complementaria, Performance; objetivo de ingeniería del servidor respalda el umbral y no lo sustituye | Suplemento (NFR) | Construction y Transition, medición en la red corporativa; ruta con extremo medida: NFR-001 → COMP-002 [Derives] |
| NFR-002 — disponibilidad L-V 7:00–19:00 | Especificación Complementaria, Reliability | Suplemento (NFR) | Transition y operación de Infraestructura (CON-028); ruta con extremo medida: NFR-002 → COMP-002 [Derives] |
| NFR-003 — auditoría de la lista cerrada: publicar, editar y despublicar noticias, cambiar la categoría del trabajador y corregir/insertar un fichaje (valor anterior y motivo solo en la corrección/inserto) | Lista cerrada como norma; rastro escrito en la misma transacción; lectura directa de la base; destacar NO se audita | Suplemento (NFR) | Construction, verificación directa en la base de datos por SQL — sin pantalla de consulta; ruta con extremo medida: NFR-003 → COMP-006 [Derives] + INT-003 |
| AC-001 — fichar sin ayuda de RRHH ni del equipo | Flujo principal de UC-001 | Work Order (AC) | Transition, con usuarios reales |
| AC-002 — publicar noticia sin asistencia técnica | Flujo principal de UC-007 | Work Order (AC) | Transition, con usuarios reales |
| AC-003 — encontrar teléfono o email en < 10 s | UC-011, búsqueda por nombre, departamento u oficina | Work Order (AC) | Transition, con usuarios reales |
| AC-004 — 80% completa un fichaje sin formación | Resultado de negocio posterior al proyecto; medido por STK-002 con Infraestructura fuera del proyecto — ningún hito lo bloquea (decisión del stakeholder, revisión LCO It-1 de Inception) | Work Order (AC) | Post-proyecto, medición externa |
| AC-005 — fichaje con red caída ≤ 5 min no se pierde: hora exacta de la pulsación, sin duplicados | Flujo A1 de UC-001: localStorage, clave de idempotencia, reintento del POST, hora del cliente aceptada por el servidor | Work Order (AC); FR-013 fija el mecanismo | Elaboration y Transition: TC del flujo A1 sobre Chrome y Edge reales (CON-025) con la red corporativa realmente cortada, contra el primer incremento ejecutable y los sustitutos de CON-027; la deduplicación es un éxito con resultado conocido — el POST repetido recibe LA MISMA confirmación |

Fuera de la verificabilidad de esta fase, sin umbrales que inventar: BG-001 (verificación retrospectiva fuera del proyecto con dueño STK-001 — R004 transferido), BG-002 y BG-003 (exigen población real; BG-003 con ventana de 3 meses posterior al hito PR). Cobertura por CU: 12 de 12 con camino de verificación; el diseño de este ciclo prioriza los seis significativos — UC-001 (flujos A1, A2, A3), UC-004, UC-005 (reglas de CON-006 y CON-008), UC-009 y UC-010 (invariante CON-009) y UC-011 (huecos de R001) —, primero de los cuatro de Volatilidad: High de la columna única del Use-Case Model.

### Infraestructura de prueba

Mínima y declarada: Chrome y Edge actuales (CON-025, las únicas plataformas objetivo), PostgreSQL 18 con el parche flotante y la mayor fijada (CON-019), CI del proveedor SCM que corre build y tests sin guardar datos ni credenciales de producción y sin desplegar (CON-022), y los sistemas de sustitución que el equipo construye y controla (CON-027): emisor OIDC de prueba con el cliente registrado de marcador, y directorio LDAP de prueba con los atributos declarados, incluidas entradas con el puesto o la extensión vacíos. La validación contra el Keycloak y el AD reales la hacen personas — Infraestructura, con RRHH — antes del cierre de Elaboration, trabajo fuera del plan del equipo (CON-027, CON-032): su cola es R005. El backup de la instancia lo cubre la práctica existente de Infraestructura (CON-031); ni backup ni restauración se diseñan aquí.

La verificabilidad del mecanismo de reintento exige la pila entera viva: el flujo A1 cruza script de página, localStorage, idempotencia y marca de tiempo del cliente sobre un servidor completo — un simulador de HTTP no la ejercita. El banco de ensayo de R003 es el primer incremento ejecutable disponible en la rama `iteration/E1` (navegadores objetivo reales y red realmente cortada, no un suplente del navegador ni red simulada), ejecutado por el Test Designer conforme al flujo maestro de prueba de esta sección: el servidor del banco es la aplicación .NET 10 contra PostgreSQL 18 (CON-016, CON-019) — un servidor de respuestas prefabricadas no puede aceptar la marca de tiempo del cliente ni rechazar duplicados como lo hace el comportamiento declarado.

### Estrategia de cobertura y de ejecución

Por niveles, desde el más abstracto: los AC fijan los escenarios que un hito exige (AC-001 a AC-003 y AC-005 en Transition; AC-004 fuera del proyecto, medida por STK-002 con Infraestructura); los 12 CU fijan la cobertura funcional y el diseño de este ciclo prioriza los seis UC significativos — UC-001 (flujos A1, A2 y A3), UC-004 y UC-005 (formatos de CON-006 y régimen de correcciones de CON-008), UC-009 y UC-010 (invariante CON-009) y UC-011 (huecos de R001) — ejecutados contra el primer incremento ejecutable disponible y los sustitutos de CON-027; las reglas fijadas del Work Order fijan los datos de prueba (columnas y formatos de CON-006, régimen de correcciones de CON-008 con valor anterior y motivo, invariante de una sola destacada de CON-009 — verificable en UC-009 y UC-010 en todos los caminos que tocan el destacado —, cuatro valores cerrados de CON-010, granularidad de CON-007). La CI (CON-022) cubre la verificación automática en cada commit; la cobertura de función de los CU y la verificación de los AC exigen TC diseñados y ejecución registrada más allá de la build.

El objetivo de prueba prioritario de Elaboration son los TC del flujo A1 de UC-001 sobre navegadores Chrome y Edge reales (CON-025) con la red corporativa realmente cortada: es la estrategia declarada de R003 (Evitar, dueño Test Designer / Test Manager) y la verificación que AC-005 exige. La regresión es obligación de cierre de cada iteración de Construction desde la primera: ningún cierre sin ella — acumular deuda de defectos sin descubrir es el anti-patrón de la disciplina, y la presión de calendario no la elimina; si el mecanismo de reintento falla su verificación, el remedio declarado es otra iteración (CON-032), nunca saltarse la regresión. La carga de prueba se planifica en cada iteración con los insumos de la misión, sin acotación previa por porcentaje ni cifras de esfuerzo: los umbrales go/no-go por iteración los fijan los Iteration Plan de la fase que ejecuta la verificación, nunca este documento. El gasto se registra y pronostica el siguiente — nunca recorta el alcance declarado (CON-023).

Estados de defecto adoptados: Nueva, En análisis, Corregida, Verificada, Rechazada, Aplazada — tal como los imprime el diagrama de ciclo de vida del defecto de esta sección; transición única de Corregida a Verificada a cargo de la re-ejecución del caso que lo descubrió. El tracker SCM del repositorio (CON-022) es la única fuente de verdad del conteo de defectos; ningún registro paralelo duplica sus números.

### Misión de evaluación de Elaboration It-1

Dar a la convocatoria de revisión del hito LCA la medición de que la arquitectura candidata es verificable: que las tres NFR declaradas tengan ruta de verificación con extremo, que la cobertura de los casos de uso arquitectónicamente significativos esté diseñada con datos de regla fija, que el entorno de prueba declarado esté en pie y que la regresión quede declarada como obligación de cierre de las iteraciones de Construction. La misión es de arquitectura, no de producto: el veredicto de calidad sobre cada UC llega en Construction, cuando exista producto que lo reciba. El artefacto prepara la evaluación de la puerta y no la declara: la sanción del hito es de la convocatoria de revisión.

`[OMITTED: Test Plan — trigger not fired; per-iteration testing scope lives in the Iteration Plan]`

El disparador del artefacto opcional Test Plan —entrega formal, auditoría regulatoria o informe contractual de pruebas— no salta para este proyecto. Re-evaluado con el oráculo del Development Case en Elaboration It-1: `fired: false`. El alcance de prueba por iteración lo declara el Iteration Plan del Project Manager; este documento publica la misión, la estrategia, las configuraciones, los umbrales aceptables y el ciclo de vida del defecto, y sus umbrales go/no-go por iteración los fijan las puertas que ejecutan la verificación, nunca este documento.

### Configuraciones de prueba

| Configuración | Piezas | Restricción declarada |
|---|---|---|
| CFG-1 Navegación | Chrome y Edge actuales, única zona Europe/Madrid (CON-014), red corporativa operativa y red corporativa realmente cortada — solo para los TC del flujo A1 | CON-025 |
| CFG-2 Servidor de identidad y directorio | Emisor OIDC de prueba con el cliente registrado de marcador; directorio LDAP de prueba con los atributos declarados, incluidas entradas de las 3 oficinas con puesto o extensión vacíos | CON-027 — jamais los sistemas reales durante construcción y verificación automática; la validación contra los reales la hacen personas (CON-027, CON-032) |
| CFG-3 Base de datos | PostgreSQL 18 con el parche flotante y la mayor fijada, instancia que arranca vacía | CON-019, CON-029; backup por la práctica existente de Infraestructura (CON-031) |
| CFG-4 CI | Run de build y tests de toda la solución en la CI alojada del proveedor; nunca guarda datos ni credenciales de producción y nunca despliega | CON-022 |

### Umbrales aceptables de la misión (M1..M5)

La misión de esta fase se satisface — criterio de la disciplina: alcanzar una misión aceptable, no cobertura perfecta — con estos cinco umbrales medibles, todos con estado medido y sin valor FALSE a su cierre:

| Umbral | Afirmación que el umbral exige | Estado medido | Evidencia |
|---|---|---|---|
| M1 | Las tres NFR declaradas tienen ruta de verificación con extremo | MET | Grafo de trazas re-medido esta iteración: 46 raíces Business, 198 nodos, cero UNKNOWN — NFR-001 → COMP-002, NFR-002 → COMP-002, NFR-003 → COMP-006 [Derives] |
| M2 | Diseño de cobertura de los seis UC significativos producido con datos de regla fija (TC-NNN del Test Designer) | En curso — insumo esperado del próximo turno del Test Designer | Sin FAIL |
| M3 | Entorno de prueba en pie: sustitutos CON-027 construidos y CI success | En curso — CI success medida esta iteración; sustitutos pendientes del Implementer | Build run 48600980629, success sobre el commit `a2a6fe3e` en `main`, completado 2026-12-10T17:12:54Z |
| M4 | Regresión declarada como obligación de cierre de cada iteración de Construction | MET | La declara la estrategia de cobertura de este documento y el flujo maestro de prueba |
| M5 | Ningún defecto de producto de severidad crítica o alta abierto en el tracker al cierre de la fase | MET hoy sobre el estado medido del tracker — su veredicto final compete a la convocatoria | Tracker: una entrada, la Issue #2 de registro, cerrada con `cr:complete`; cero Issues abiertas — consulta en estado all, esta iteración |

### Flujo maestro de prueba

```plantuml
@startuml Portal_TES_FlujoMaestroE1
title Flujo maestro de prueba por iteración — del diseño del TC al insumo de veredicto (sin PoC: el primer incremento ejecutable es el banco)
|#D5E8D4|Test Designer|
start
:Consume la especificación del caso de uso\ny diseña los TC-NNN con datos de regla fija\n— los seis UC arquitectónicamente significativos:\nUC-001 (flujos A1, A2, A3), UC-004, UC-005,\nUC-009, UC-010, UC-011;
|#FFF2CC|Implementer|
:Construye los sustitutos de CON-027 —\nemisor OIDC de prueba y directorio LDAP de prueba\ncon entradas de las 3 oficinas y campos vacíos;
:Publica el incremento en iteration/E1;
|#EEEEEE|CI (CON-022)|
:Build y tests automáticos de la solución;
if (¿build success?) then (no)
  :Devolución al Implementer con el único hallazgo del build;
  stop
else (sí)
endif
repeat
|#D5E8D4|Test Designer|
  :Ejecuta el TC contra los sustitutos\nsobre Chrome y Edge actuales (CON-025);
  if (¿defecto de producto?) then (sí)
    :Registra el defecto en el tracker SCM (CON-022)\ncon entrada en estado Nueva;
    |#FFF2CC|Implementer|
    :Corrige el defecto;
    |#D5E8D4|Test Designer|
    :Re-ejecuta el caso que lo descubrió —\nverificación (Corregida → Verificada);
  else (no)
  endif
|#D5E8D4|Test Designer|
  :Regresión obligatoria de lo construido\nen las iteraciones previas;
|#F8CECC|Test Manager|
  :Coteja los veredictos M1..M5 de la misión\nde evaluación contra la evidencia;
repeat while (¿algún umbral aceptable sin alcanzar?) is (sí) not (no)
|Test Manager|
:Publica el veredicto de la misión como insumo\nde la puerta — Test Evaluation Summary;
stop
@enduml
```

### Ciclo de vida del defecto

Vocabulario adoptado: Nueva, En análisis, Corregida, Verificada, Rechazada, Aplazada — con transición única de Corregida a Verificada a cargo de la re-ejecución del caso que lo descubrió. El tracker SCM del repositorio (CON-022) es la única fuente de verdad del conteo de defectos; ningún registro paralelo duplica sus números. El diagrama lo imprime con su mapeo al ciclo canónico de la disciplina (New → Assigned → Fixed → Verified → Closed).

```plantuml
@startuml Portal_TES_CicloVidaDefecto
title Ciclo de vida del defecto — el tracker SCM del repositorio como única fuente de verdad (CON-022)
state "En análisis" as Analisis
[*] --> Nueva : defecto observado al ejecutar el TC
Nueva --> Analisis : tríage — severidad y propietario asignados
Nueva --> Rechazada : el tríage juzga que no es defecto de producto\n(duplicada; funciona según especificación)
Analisis --> Corregida : corrección registrada por el Implementer\n— Assigned → Fixed del ciclo canónico
Analisis --> Aplazada : aplazamiento registrado con su decisión —\nnunca recorta ni aplaza alcance declarado (CON-032)
Analisis --> Rechazada : análisis en profundidad confirma la no incidencia
Corregida --> Verificada : única transición Corregida → Verificada —\nla re-ejecución del caso que lo descubrió
Verificada --> Analisis : la re-ejecución vuelve a fallar — se reabre
Verificada --> Cerrada : verificación confirmada y registrada
Rechazada --> Cerrada : cierre con la justificación del tríage en el registro
Aplazada --> Analisis : la iteración que la recoge la reabre
Cerrada --> [*]
note bottom of Verificada
  El tracker SCM es la única fuente del conteo de defectos
  (CON-022); ningún registro paralelo duplica sus números.
end note
note as N_Map
  Equivale al ciclo canónico de la disciplina:
  Nueva = New, En análisis = Assigned, Corregida = Fixed,
  Verificada = Verified, Cerrada = Closed;
  Rechazada y Aplazada son las salidas laterales de
  tríage y aplazo que este proyecto ya declaró adoptadas.
end note
@enduml
```

## Test Summary
Veredicto de la misión de Elaboration It-1 (hito LCA):

- La misión de arquitectura de esta fase se satisface con la evidencia del documento: las tres NFR declaradas tienen ruta de verificación con extremo (M1 MET) — NFR-001 → COMP-002, NFR-002 → COMP-002, NFR-003 → COMP-006 [Derives] — y la arista NFR-002 → COMP-002 verificada en la tabla Traceability del SAD; la cobertura de los seis UC significativos (UC-001 con flujos A1/A2/A3, UC-004, UC-005, UC-009, UC-010, UC-011) está fijada como objetivo de diseño del Test Designer con datos de regla fija (M2 En curso); el entorno de prueba está declarado y la cadena de integración funciona (M3 En curso — CI success medida); la regresión queda obligación de cierre de cada iteración de Construction (M4 MET); y el tracker alberga cero defectos de producto abiertos de severidad crítica o alta (M5 MET hoy — su veredicto final compete a la convocatoria de la puerta). Sin FAIL en ningún umbral; la misión es aceptable, no perfecta — criterio de la disciplina.
- Todos los requisitos declarados son verificables: 13 funcionales (FR-001 a FR-013), 3 no funcionales (NFR-001 a NFR-003) y 5 criterios de aceptación (AC-001 a AC-005) — 16 requisitos declarados, 21 objetos exigibles (13 FR + 3 NFR + 5 AC). Los doce casos de uso los refinan con reglas fijadas y la tabla de objetos exigibles de la sección Test Scope asigna fase y método de verificación a cada objeto. Ningún requisito declarado queda sin camino de verificación.
- Señales de calidad (SCM, CON-022). Medición fechada de esta iteración: el pipeline `.github/workflows/ci.yml` dio success en la convocatoria de Elaboration It-1 — run 48600980629, commit `a2a6fe3e` en `main`, completado 2026-12-10T17:12:54Z — y el tracker de issues registra cero Issues abiertas en su estado all, con una entrada histórica única cerrada con `cr:complete` (la Issue #2 de registro). El hecho estable que la fase necesita: la cadena de integración declarada funciona y el tracker alberga su registro de cambio ya resuelto. Este estado coincide con el que publica el artefacto Change Request § Decisions and Status de la misma convocatoria.
- Veredicto de calidad del producto: no se emite en esta fase sobre producto desplegado — en Elaboration lo que se verifica es la arquitectura; el veredicto por caso de uso llega en Construction, cuando exista producto que lo reciba. Los TC del flujo A1 de UC-001 (R003, AC-005) sobre Chrome y Edge con la red corporativa realmente cortada son el objetivo prioritario de esta fase y su verificación se ejecuta contra el primer incremento ejecutable disponible y los sustitutos de CON-027.
- Insumo consumido — volatilidad: la columna única del Use-Case Model declara cuatro UC en Volatilidad High — UC-001 (el flujo offline, con R003 en su flujo A1), UC-004 y UC-005 (el bloque de formatos de CON-006 y del régimen de correcciones de CON-008) y UC-011 (el acoplamiento a AD, con los huecos de R001) —; este documento los cita como insumo, no los vuelve a declarar.
- Insumo consumido — AC-004 y BG-003: resultado de negocio posterior al proyecto. Ningún hito del proyecto se bloquea por su medición; la mide STK-002 con el equipo de Infraestructura, fuera del proyecto y fuera de cualquier iteración. La decisión del stakeholder queda registrada y ejecutada en la tabla de objetos exigibles.
## Defects and Incidents
- Defectos de producto: ninguno. El conteo arranca vacío y se alimenta del tracker SCM del repositorio — única fuente de verdad (CON-022), la única fuente declarada del conteo. Medición de esta iteración: el tracker registra una entrada total, la Issue #2 de registro de nomenclatura, cerrada con `cr:complete` — registro de proceso, no defecto de producto. Cero Issues abiertas, ninguna de severidad crítica o alta. Los primeros defectos de producto se esperan a partir de la ejecución de los TC en Elaboration y Construction: primero los del Test Designer sobre el primer incremento ejecutable (flujos A1/A2/A3 de UC-001 y el sustituto de directorio de R001), después la verificación del arreglo del defecto mayor `Implementation Model#F1` que el Code Reviewer remedió.
- Incidentes: ninguno registrado en esta iteración. Las dos señales de calidad posibles — CI y tracker — están medidas y no constituyen incidente (ver Test Summary). La cola humana de la validación contra el AD y el Keycloak reales permanece registrada como riesgo R005 (CON-027, CON-032); se registrará como incidente solo si el calendario la materializa. El remedio declarado si la validación retrasa un hito es otra iteración — nunca el recorte de alcance.
- La cadena de integración funciona (build success medida en esta iteración — ver Test Summary): señal de calidad, no incidente. El hallazgo `Test Evaluation Summary#F5` de la lente técnica es un defecto de cita en este artefacto, no de producto: su remediación — cláusulas de estado presente sustituidas por medición fechada y hechos estables — está materializada en Test Summary y en esta sección.
## Conclusions
- Veredicto de la disciplina de pruebas para Elaboration It-1: la misión de arquitectura se satisface sobre evidencia medida y sin FAIL — las tres NFR con ruta de verificación con extremo (M1 MET), la regresión obligatoria declarada (M4 MET), cero defectos de producto críticos o altos abiertos en el tracker (M5 MET hoy) y los dos umbrales restantes (M2 diseño de TC de los seis UC significativos, M3 sustitutos en pie) en curso con dueño y sin bloqueo. La arquitectura candidata es verificable desde la óptica de pruebas: el portal es viable para continuar hacia Construction. Este documento es insumo de la convocatoria de revisión del hito LCA y no la sanciona — el hito sigue en curso y no alcanzado.
- Recomendaciones que el Iteration Plan de Elaboration sigue portando (ya registradas; ninguna nueva en esta convocatoria): (1) el objetivo de prueba prioritario es el TC del flujo A1 de UC-001 sobre Chrome y Edge reales con la red realmente cortada — R003 (Evitar) y AC-005, ejecutado contra el primer incremento ejecutable; (2) los umbrales go/no-go de cada iteración de Construction quedan en los Iteration Plan (el Test Plan es opcional no disparado — re-evaluado con el oráculo DC §5.2 en Elaboration It-1, `fired: false`); (3) la regresión es obligación de cierre de cada iteración de Construction desde la primera; (4) la medición que BG-001 exige se hace fuera del proyecto como verificación retrospectiva con dueño STK-001 (R004) — ninguna etapa del proyecto programa su captura; (5) la validación contra el Keycloak y el AD reales corre por el calendario de Infraestructura con RRHH antes del cierre de Elaboration (CON-027, R005) — si retrasa un hito, el remedio declarado es otra iteración (CON-032).
- Alcance restablecido y vigente: la auditoría que los objetos exigibles cubren es la lista cerrada de NFR-003 — publicar, editar y despublicar noticias, cambiar la categoría del trabajador y corregir/insertar un fichaje (valor anterior y motivo solo en la corrección/inserto); destacar y quitar el destacado no es objeto de auditoría (decisión del stakeholder; la función FR-010 y la invariante CON-009 permanecen en alcance y su verificación es de comportamiento, no de rastro). Ningún hito del proyecto queda bloqueado por la medición de AC-004/BG-003: resultado de negocio posterior al proyecto, medido por STK-002 con Infraestructura fuera del proyecto.
- Remediación del hallazgo propio `Test Evaluation Summary#F5` (Menor, `contained-defect`, lente técnica): materializada en esta iteración — las señales SCM se publican como medición fechada o como hecho estable (run 48600980629 success sobre `a2a6fe3e`, completado 2026-12-10T17:12:54Z, medido en esta convocatoria; el hecho estable: la cadena de integración funciona y el tracker alberga su registro ya resuelto) y ninguna cláusula de la forma «la build vigente es» queda en el documento, con la fila del tracker citada por identificador y estado de cierre. El cierre del hallazgo compete a la lente que lo emitió.
- Consumido del flujo maestro de prueba: la corrección del defecto en el diagrama de actividad del flujo maestro es de Test Designer para el TC del flujo A1 y de Implementer para el defecto que el Code Reviewer remedió — el insumo de la misión de evaluación queda publicado en Test Scope de este documento.
