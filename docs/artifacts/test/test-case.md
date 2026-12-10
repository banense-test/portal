## Document Control
| Campo | Valor |
|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Diseño de casos de prueba completado — 25 TC con precondiciones, datos de regla fija, resultado esperado y criterio de fallo; cada TC trazado por arista Tests; pendiente de la convocatoria de fin de iteración de Elaboration |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |

## Test Scope
Objetivo de esta iteración, tomado del Test Evaluation Summary (misión de evaluación de Elaboration It-1, umbral M2 «diseño de cobertura de los seis UC significativos … insumo esperado del próximo turno del Test Designer») y del Iteration Plan (tramo 5 de E1: «Test Designer: casos UC volátiles (flujos A1..A3, CON-006, CON-008, R001)»): los 26 casos de prueba de este catálogo diseñan la verificación de los seis casos de uso arquitectónicamente significativos — UC-001 con sus flujos A1 (FR-013, AC-005, R003), A2 (duplicado, FR-013) y A3 (par incompleto, CON-005/CON-007), UC-004 y UC-005 (el bloque de reglas volátiles CON-004..CON-008), UC-009 y UC-010 (invariante CON-009), UC-011 (huecos de R001, CON-011) — más UC-012 y UC-026-guarda de CON-026 en el servidor, cubiertas de forma adversarial. Los siete UC de cobertura estable llevan la cobertura de humo por TC en esta iteración (UC-002 por TC-004, UC-003 por TC-025, UC-006 por TC-026, UC-007/UC-008 guardas por TC-025); su cobertura completa llega en Construction, donde ese código se construye.

Método de la disciplina — inversión: cada caso no comprueba que el sistema funciona, intenta demonstrar que no funciona. Los objetivos adversariales específicos de esta iteración son los siete defectos que el Code Reviewer publicó en el Review Record de Elaboration It-1 (Implementation Model, PR #3 y PR #4): TC-005/TC-006/TC-008 y TC-025 existen para registrar el fallo del código vigente en F1 y F2 (régimen de correcciones CON-007/CON-008 y transacción), TC-011 para F6 (caída del EmployeeId), TC-003 para F4/F5 (middleware OIDC y LDAP singleton en el host), TC-015 para F3 (verde sin aserto). Un PASS hoy de estos casos ante el código actual sería una señal falsa; sus estados de resultado se registran como Failed esperado en esta iteración y la verificación de la remediación es del Implementer en la re-ejecución del propio TC (ciclo de vida del defecto del Test Evaluation Summary). Los doce casos unitarios e integración se diseñan para regresión desde hoy: precondiciones reproducibles (instancia arrancada VACÍA, CON-029), datos fijos y asertos deterministas.

```plantuml
@startuml Portal_TC_Automation
title Arquitectura de automatización de pruebas (E1) — framework, sustitutos y drivers
skinparam componentStyle rectangle
skinparam shadowing false
top to bottom direction

package "Driver: CI alojada del proveedor SCM (CON-022)" as CI {
  component "Run de build + tests de la solución\n(cada commit sobre iteration/E1)" as CIRUN
  component "tests/Portal.Tests (xUnit v3)\nunit: TC-017, TC-018\nintegración: TC-004..TC-016,\nTC-019, TC-020, TC-025, TC-026" as TESTS
}

package "Sustitutos CON-027 (CLS-018) — situados tras sus interfaces" as SUB {
  component "SustitutoOIDC\nemisor OIDC de prueba + cliente de marcador\nsesiones DS-06: RRHH, empleado, sin token" as SUBOIDC
  component "SustitutoLDAP\ndirectorio de prueba: 3 oficinas\nentradas con puesto/extensión VACÍOS\n(DS-02, R001, CON-027)" as SUBLdap
}

package "Banco de ensayo del equipo — manual (nivel sistema)" as BENCH {
  component "Chrome y Edge actuales (CON-025)\nnavegadores objetivo reales\nTC-001..TC-003, TC-021..TC-024" as BROWSERS
  component "Conmutador de red del banco\nDS-09: enlace interno cortado/restaurado\ncondición física real, no simulada" as NET
}

component "Portal bajo prueba\nsrc/Portal (.NET 10, CON-016)\nhost desplegable + bibliotecas por subsistema" as SUT
database "PostgreSQL 18 de prueba\ninstancia arrancada VACÍA (CON-029)\nparche flotante, mayor fijada (CON-019)" as PGTEST
component "Stub de INT-003 que lanza\npara el aserto de atomicidad\n(TC-005, TC-008)" as AUDSTUB

interface "INT-001 IContextoIdentidad (COMP-005)" as I1
interface "INT-002 ILecturaLdapDirectorio (COMP-005)" as I2

TESTS --> I1 : sesiones de marcador DS-06
TESTS --> I2 : entradas con hueco declarado DS-02
SUT ..> I1 : consume
SUT ..> I2 : consume
SUBOIDC -up- I1
SUBLdap -up- I2

TESTS --> SUT : API REST del portal (CON-017)\ncasos de integración
TESTS --> PGTEST : asertos directos en la base\nTBL-001..TBL-005
SUT --> PGTEST : persistencia CON-015
TESTS --> AUDSTUB : inyecta el fallo del rastro
CIRUN --> TESTS : ejecuta

BROWSERS --> SUT : navegación real (CON-025)
NET --> BROWSERS : corta y restaura el enlace

note bottom of CIRUN
  Nunca guarda datos ni credenciales de producción y nunca despliega (CON-022).
  Regla no-verde-silencioso (lección Implementation Model#F3): sin base de
  datos de prueba o sin sustituto el estado del TC es Blocked, nunca Passed —
  las salidas sin aserto son defecto de infraestructura de prueba.
end note

note bottom of BENCH
  El corte físico de red no corre en CI: TC-002 se ejecuta con el
  conmutador en los DOS navegadores (CFG-1). Los sustitutos de CON-027
  están tras las interfaces INT-001/INT-002 (ADR-007): el resto del
  sistema no los ve.
end note

note as N_DEF
  Todo Failed registra defecto de producto en el tracker SCM (CON-022):
  Nueva, En análisis, Corregida e Verificada por re-ejecución del propio
  TC — ciclo de vida publicado en Test Evaluation Summary.
end note
@enduml
```

Niveles y cobertura: los casos de nivel sistema (TC-001, TC-002, TC-003, TC-021, TC-022, TC-023, TC-024) se ejecutan sobre navegadores Chrome y Edge reales con la red corporativa realmente cortada donde el caso lo exige (CON-025) — un simulador de HTTP no ejercita el flujo A1; los de integración corren en CI contra la API REST completa con asertos directamente sobre TBL-001..TBL-005; los unitarios (TC-017, TC-018) verifican la lógica pura del régimen del par. No se diseñan casos de aceptación en Elaboration: AC-001..AC-003 y AC-005 se verifican con usuarios reales en Transition (Test Evaluation Summary, tabla de objetos exigibles); AC-004 es resultado de negocio posterior al proyecto, medido por STK-002 fuera del proyecto — ningún TC lo cubre. En Elaboration no hay producto desplegado que recibirlos: nivel aceptación no se diseña aquí.

Objetivos medibles, cada uno con umbral: (G1) el fichaje aterriza en menos de 1 s de pulsación a confirmación con red operativa (NFR-001); (G2) el fichaje en cola no se pierde: registro con la marca del cliente, exactamente una vez, dentro de la ventana de 5 min (FR-013, AC-005); (G3) el CSV es byte-fiel al formato de CON-006 con EmployeeId = sAMAccountName (CON-004) y fila vacía en el día incompleto (CON-005); (G4) la corrección/inserto conserva el original, exige motivo, escribe dato y rastro en una misma transacción (CON-008, ADR-003, NFR-003); (G5) como máximo una destacada en cada momento, venga el cambio de UC-007/UC-008/UC-009/UC-010 (CON-009); (G6) los huecos de AD y sin categoría se muestran como «—» sin valor inventado (CON-011, CON-013); (G7) la búsqueda de directorio aterriza en menos de 10 s (AC-003); (G8) las escrituras de gestión son inaccesibles para el rol de empleado (CON-026) — verificado 403, no por ausencia del botón.
## Test Case Catalog
Catálogo completo: 26 casos. Cada TC de aquí abajo lleva precondiciones, datos de entrada (DS-xx del Test Data), pasos del procedimiento, resultado esperado, criterio de fallo (pass/fail adversarial) e interfaz observable del punto de vista del caso, para que la regresión de Construction reutilice tal cual. TC-002 es el objetivo prioritario de la fase (R003, AC-005): su detalle de flujo de trabajo va diagramado después del catálogo.

| TC | Nombre | Fuente UC / regla | Nivel | Objetivo adversarial | Umbral |
|---|---|---|---|---|---|
| TC-001 | Fichar entrada-salida en navegador real | UC-001 (FR-001) | Sistema | Confirmación visible con la hora pulsada; par In-progress en el histórico | < 1 s (NFR-001) |
| TC-002 | Fichar con la red realmente cortada — flujo A1 | UC-001 A1 (FR-013, AC-005, R003) | Sistema | Registro UNA vez con LA marca de pulsación, no la de recepción | Ventana 5 min (FR-013) |
| TC-003 | Doble POST con la misma clave (A2) en navegador real | UC-001 A2 (FR-013) | Sistema | LA MISMA confirmación, UNA fila en la base, sin error al usuario | Determinista |
| TC-004 | Par completo y par incompleto en la base | UC-001/UC-002 (FR-001, CON-007) | Integración | El par de un día natural no cruza medianoche; como máximo un par por empleado y día | Aserto en la fila |
| TC-005 | Corrección atómica: si el rastro cae, todo cae | UC-005 (CON-008, ADR-003) | Integración | Con un stub de INT-003 que lanza en la misma transacción, NADA se escribe: ni fichaje ni rastro — TBL-001, TBL-002 y TBL-005 vacíos | Atomicidad (ADR-003) |
| TC-006 | Inserto del par: dos fichajes, dos rastros (F2) | UC-005 (CON-008, NFR-003, F2) | Integración | El inserto completo deja DOS fichajes y DOS entradas de rastro — la salida insertada sin rastro es el defecto F2 | Dos rastros |
| TC-007 | El original sobrevive a la corrección | UC-005 (CON-008) | Integración | Tras corregir, el CLS-019 original permanece sin sobrescribir ni borrar; el nuevo registro es otra fila | Fila original intacta |
| TC-008 | El rastro cae, la operación cae | UC-005 (ADR-003) | Integración | Con un stub de INT-003 que lanza en la misma transacción, la operación entera se revierte | Atomicidad |
| TC-009 | Corrección exige motivo | UC-005 (CON-008) | Integración | Un motivo vacío RECHAZA la operación — no lo rellena el servidor | Rechazo |
| TC-010 | Corrección valida CON-007 antes de escribir | UC-005 (CON-007, CON-008) | Integración | Un par que cruza medianoche es RECHAZADO en la validación, sin filas escritas | Rechazo |
| TC-011 | EmployeeId es exactamente el sAMAccountName (F6) | UC-004 (CON-004, F6) | Integración | El CSV no compone nunca otra identidad: sin claim, error, no valor inventado — la caída a otro valor es el defecto F6 | Identidad exacta |
| TC-012 | Columnas y formatos exactos del CSV | UC-004 (CON-006) | Integración | Las 8 columnas en orden fijo, Date en ISO 8601, ClockIn/ClockOut en HH:mm, HoursWorked con dos decimales — la diferencia byte a byte con el formato de CON-006 es el criterio | Diferencia byte 0 |
| TC-013 | Día sin salida exporta ClockOut y HoursWorked VACÍOS | UC-004 (CON-005) | Integración | Vacío, no un 0: la fila se exporta igualmente — quitarla escondería el incidente | Celda vacía |
| TC-014 | Corrected por día corregido o insertado | UC-004 (CON-006, CON-008) | Integración | Corrected = Y si el día llevaba corrección o inserto, N en otro caso; sin corrección en el resto del mes | Determinista |
| TC-015 | Los TC no salen verdes sin aserto (F3) | Infra de prueba (F3) | Integración | Sin PostgreSQL de prueba o sin sustituto, el estado del TC es Blocked, nunca Passed — la salida silenciosa por return es el defecto F3 | Estado Blocked |
| TC-016 | Los huecos de AD se muestran como «—» | UC-011 (CON-011, CON-013, R001) | Integración | Con el sustituto LDAP con huecos declarados (DS-02), ninguna tarjeta presenta valor por defecto inventado | Guión |
| TC-017 | Par que cruza la medianoche lanza la validación de CON-007 (F1 en el código vigente) | UC-005 (CON-007, CON-008, F1) | Integración | Un par 23:58→00:03 LANZA — no se guarda. Contra el código vigente el TC FALLA: la remediación de F1 es del Implementer y el TC la verifica en su re-ejecución | Excepción |
| TC-018 | Un solo día natural por par | UC-004 (CON-007) | Unitario | Un par con dos fechas naturales es imposible de componer — el objeto de valor no se construye | Excepción |
| TC-019 | Destacar una desmarca la anterior (CON-009 en transacción) | UC-010 (CON-009) | Integración | Tras destacar la noticia B, la A deja de estar destacada — exactamente UNA | Una única |
| TC-020 | Despublicar la destacada deja NINGUNA | UC-009 (FR-009, CON-009) | Integración | Tras despublicar la destacada, el destacado cae con ella y ninguna otra asciende: el banner desaparece | Cero destacadas |
| TC-021 | La noticia despublicada nunca se borra (FR-009) | UC-009 (FR-009) | Sistema | La fila sigue en la base tras despublicar; visible solo en gestión de RRHH | Fila presente |
| TC-022 | El rastro de auditoría queda intacto tras despublicar | UC-009 (FR-009, NFR-003) | Sistema | Las entradas de rastro de la noticia persisten tras despublicar — nunca se eliminan | Rastro intacto |
| TC-023 | Destacar NO escribe rastro | UC-010 (NFR-003, decisión del stakeholder) | Sistema | Tras destacar y quitar el destacado, TBL-005 NO gana ninguna fila — la lista cerrada de NFR-003 es la norma del stakeholder | Cero filas |
| TC-024 | Los huecos en la UI real del directorio | UC-011 (CON-011, R001) | Sistema | En Chrome y Edge reales contra el sustituto LDAP con huecos, las tarjetas muestran «—» y son legibles — no hay valor inventado ni error en la página | Página renderiza |
| TC-025 | Autorizaciones del servidor — CON-026 | UC-012, UC-004, UC-005, UC-003, UC-007, UC-008, UC-009, UC-010 (CON-026) | Integración | Con sesión de marcador de empleado (no-RRHH), toda operación de gestión responde 403 y NO escribe nada | 403 sin escritura |
| TC-026 | Lectura de noticias — humo (listado, filtro, banner, aviso sin conexión) | UC-006 (FR-006, FR-013) | Integración | Listado de más nueva a más antigua; filtro por categoría; banner solo con destacada vigente (CON-009); con la red caída, el aviso sin copia local (pantallas derivadas 1 y 2 sancionadas) | Página renderiza |

### TC-002 — flujo de trabajo del objetivo prioritario (R003, AC-005)

```plantuml
@startuml Portal_TC_Workflow_UC001
title Flujo de trabajo de prueba — TC-002 (flujo A1 de UC-001), del diseño al aserto (CON-025, AC-005)
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|#D5E8D4|TestDesigner|
start
:Diseño del caso: precondiciones, DS-xx, pasos, umbral y\ncriterio de fallo contra FR-001 y FR-013 (fuente única);
note right
  TC-002 es el caso prioritario de la iteración:
  estrategia declarada de R003 (Evitar) y la
  verificación que AC-005 exige (Test Evaluation
  Summary, objetivo prioritario).
end note
:Preparar el banco: navegador real (CON-025),\nlocalhost de CON-030 y ventana de DevTools;
|TestDesigner|
:Abrir el portal en Chrome y Edge actuales;
:Autenticar con el SustitutoOIDC\n(entrada de marcador, CON-027);
:Ejecutar el paso 4 — pulsar Fichar Entrada;
:ACTIVAR la condición física: cortar el enlace interno\nentre navegador y servidor (DS-09);
:Observar el estado en cola: pulsación guardada en\nlocalStorage (DevTools), página usable — sin copia local\nen el resto (FR-013, CON-018);
:Variante a) restaurar el enlace ANTES de agotar 5 min;\nvariante b) esperar la ventana completa sin restaurar;
if (¿El POST aterriza dentro de la ventana?) then (sí — aterrizó)
  :Assert A: registro UNA vez con LA marca de pulsación\n(UTC en la base, CON-015) — no la hora de recepción (FR-013);
  :Ejecutar paso 9 — re-lanzar el POST con LA MISMA clave\n(idempotencia de DS-03);
  :Assert B: LA MISMA confirmación — ni error ni segundo\nregistro (el POST repetido es un ÉXITO con resultado\nconocido): una fila en TBL-001;
  :Assert C: confirmación visible con la hora pulsada\n«Clock-in recorded …» (CON-030) — dentro de NFR-001;
  if (¿A y B y C cumplen?) then (no — alguno falló)
    #F8CECC:Resultado FAIL — el fallo señala la regla vulnerada\n(FR-013, AC-005, CON-015 o CON-030);
    :Registrar defecto en el tracker SCM (CON-022);
    stop
  else (sí — los tres cumplen)
    #D5E8D4:Resultado PASS — AC-005 y R003 con evidencia registrada;
    :Publicar el resultado en la iteración para el\nTest Evaluation Summary;
    stop
  endif
else (no — no aterrizó)
  if (¿la ventana se agotó con la red realmente caída?) then (sí — agotamiento diseñado)
    :Verificar la conducta de agotamiento: el buffer se retira\ny el empleado recibe el mensaje de comunicar el fichaje\na RRHH (FR-013 hacia UC-005, CON-008);
    :Verificar que NADA se registró y que ningún POST tardío\nguardó la hora de recepción — un registro tardío o con\nhora del servidor es FAIL (FR-013, AC-005);
    #D5E8D4:Resultado PASS de la variante de agotamiento —\nla ruta queda en UC-005 (DS-05, CON-008);
    stop
  else (no — la red ya está restaurada y no aterriza)
    #F8CECC:Resultado FAIL — el POST no aterriza con la red restaurada:\nvulnera FR-013 y AC-005;
    :Registrar defecto en el tracker SCM (CON-022) — estado Nueva;
    stop
  endif
endif
@enduml
```

### Ciclo de vida de cada TC

```plantuml
@startuml Portal_TC_Lifecycle
title Ciclo de vida de cada TC — regresión lista desde el diseño (E1 itera; Construction hereda la suite)
skinparam shadowing false
state "TC diseñado\n— fuente trazada, DS fijado, umbral y\ncriterio de fallo declarados\n(estado inicial de los 26 de esta iteración)" as DESIGNED
state "TC ejecutable contra el\nnivel que le corresponde" as READY
state "TC ejecutado en esta\niteración: Passed o\nFailed en el registro" as EXECUTED
state "TC bloqueado en la\niteración: su infraestructura\nno llegó — Blocked" as BLOCKED

[*] --> DESIGNED
DESIGNED --> READY : la implementación de su nivel existe —\nTC-004..TC-016, TC-019, TC-020, TC-025, TC-026 contra el\nincremento de iteration/E1;\nTC-001..TC-003, TC-021..TC-024 en el banco físico
READY --> EXECUTED : ejecución registrada con su aserto\n— Passed o Failed
READY --> BLOCKED : su infraestructura no existe todavía\n— el estado es Blocked, nunca verde sin aserto\n(lección Implementation Model#F3)
BLOCKED --> READY : la infraestructura llega en la siguiente\niteración — reanuda sin rediseño
EXECUTED --> READY : regresión en cada cierre de iteración\nde Construction — obligación M4\n(Test Evaluation Summary): ningún cierre sin ella
note bottom of DESIGNED
  Todo TC nace regresión-reutilizable: precondiciones
  reproducibles, datos fijos, asertos deterministas.
end note
note bottom of EXECUTED
  Cada Failed abre defecto de producto en el tracker SCM
  (CON-022): Nueva, En análisis, Corregida y Verificada por
  la re-ejecución del propio TC (ciclo publicado en el
  Test Evaluation Summary).
end note
@enduml
```

## Test Data
Datos de regla fija: todos derivados de las declaraciones del Work Order (CON-004..CON-015) — ningún valor inventado. El directorio de prueba de CON-027 construye el DS-02 y el SustitutoOIDC monta las sesiones del DS-06; el Implementer los construye (Vista de Implementación del SAD: Sustitutos de prueba en tests/Portal.Tests, clase CLS-018).

| DS | Contenido | Fuente |
|---|---|---|
| DS-01 | Empleado de marcador `test.emp1` (sAMAccountName), sin categoría asignada — para la verificación del EmployeeId = sAMAccountName exacto y de la celda WorkerCategory vacía | CON-004, CON-011 |
| DS-02 | Directorio LDAP de prueba: entradas de las 3 oficinas; al menos una entrada con el puesto VACÍO y una con la extensión VACÍA; el resto con los seis atributos rellenos | CON-027, R001 |
| DS-03 | Par para idempotencia: clave `clock-test.emp1-<epochMillis>`; dos POST con LA MISMA clave; expectativa: UNA fila, LA MISMA respuesta (éxito con resultado conocido) | FR-013, CLS-004 |
| DS-04 | Mes de exportación con días de regla: 2026-06 con (a) par completo 08:02-17:30 → 9.47, (b) día con entrada sin salida → ClockOut y HoursWorked VACÍOS, Corrected N, (c) un día con corrección de RRHH → Corrected Y, (d) día sin fichaje → SIN fila | CON-006, CON-005, CON-007 |
| DS-05 | Fichaje original 08:02 corregido a 08:20, motivo «Llegada retrasada, olvido de fichaje» — el original queda visible en el rastro (valorAnterior "08:02") | CON-008, NFR-003 |
| DS-06 | Sesiones del SustitutoOIDC: (a) RRHH (miembro del grupo HR de AD), (b) empleado sin grupo HR, (c) token sin claim sAMAccountName — para TC-011, sin valor de caída permitido | CON-026, CON-004, F6 |
| DS-07 | Lista cerrada: Full-time, Part-time, Contractor, Intern — asignación de cada valor y su lectura en exportación y directorio; un quinto valor entra solo por CR (CON-010) | CON-010, CON-011 |
| DS-08 | Cuatro noticias A..D en General/RRHH/IT/Eventos: A destacada, luego B destacada (desmarca A, CON-009); C con errata corregida con edición auditada (FR-008); D despublicada tras destacar (deja cero destacadas, FR-009) | CON-009, FR-008, FR-009, FR-010 |
| DS-09 | Red del banco: enlace navegador-servidor cortado físicamente durante el fichaje y restaurado antes de agotar la ventana de 5 min — la condición física real, no simulada | CON-025, FR-013 |
| DS-10 | Fechas en Europe/Madrid: fichaje 23:58 con salidas 00:03 del día siguiente — la validación de CON-007 lanza (TC-017) | CON-014, CON-015, CON-007 |
## Traceability
| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| TC-001 | UC-001 | Tests | — |
| TC-002 | UC-001, AC-005 | Tests | — |
| TC-003 | UC-001 | Tests | — |
| TC-004 | UC-001, UC-002 | Tests | — |
| TC-005 | UC-005 | Tests | — |
| TC-006 | UC-005 | Tests | — |
| TC-007 | UC-005 | Tests | — |
| TC-008 | UC-005 | Tests | — |
| TC-009 | UC-005 | Tests | — |
| TC-010 | UC-005 | Tests | — |
| TC-011 | UC-004 | Tests | — |
| TC-012 | UC-004 | Tests | — |
| TC-013 | UC-004 | Tests | — |
| TC-014 | UC-004 | Tests | — |
| TC-015 | UC-005 | Tests | — |
| TC-016 | UC-011 | Tests | — |
| TC-017 | UC-001 | Tests | — |
| TC-018 | UC-004 | Tests | — |
| TC-019 | UC-010 | Tests | — |
| TC-020 | UC-009 | Tests | — |
| TC-021 | UC-009 | Tests | — |
| TC-022 | UC-009 | Tests | — |
| TC-023 | UC-010 | Tests | — |
| TC-024 | UC-011 | Tests | — |
| TC-025 | UC-012, UC-004, UC-005, UC-003, UC-007, UC-008, UC-009, UC-010 | Tests | — |
| TC-026 | UC-006 | Tests | — |
