## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | 26 TC diseñados y primera ronda de ejecución de arquitectura registrada: 26 BLOCKED (incremento sin fusionar en iteration/E1) con defectos F1, F2, F3 y F6 formalizados como Issues #6..#9; pendiente la re-ejecución del propio TC tras la remediación en It-2 |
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

### Resultados de ejecución — Elaboration It-1 (convocatoria 2026-12-10)

Builds contra las que se evalúa — pipeline `.github/workflows/ci.yml`: `main` run 48600980629, success, commit a2a6fe3; `iteration/E1` run 48616718379, success, commit 093dba47. PRs de producto medidos: PR #3 run 48615044531, commit e14aa426 (COMP-002); PR #4 run 48615052671, commit ed26d702 (COMP-005). Humo superado en ambas ramas antes de cualquier trabajo detallado. El incremento de producto no está integrado: los dos PR permanecen abiertos en CHANGES_REQUESTED según el ledger de integración (`docs/integration/iteration-E1.md`, cero merges de producto en iteration/E1).

```plantuml
@startuml Portal_TC_EvalFlowE1
title Flujo de evaluación de la ejecución de pruebas — Elaboration It-1
skinparam shadowing false
skinparam activityDiamondBackgroundColor #FFF2CC

|Tester|
start
:Humo: builds de main y iteration/E1\nmediante scm_get_build_status;
if (¿ambos success?) then (sí)
  :main = run 48600980629 (a2a6fe3e)\niteration/E1 = run 48616718379 (093dba47);
else (no)
  #F8CECC:Detener: sin build estable no hay\nejecución detallada de pruebas;
  stop
endif
:Inspección del incremento integrado:\nárbol de iteration/E1 + Program.cs +\nSanityTests + DDL de docs/data-model;
note right
  El árbol integrado no contiene código de producto:
  COMP-002 y COMP-005 viven solo en PR #3 y PR #4,
  abiertos con CHANGES_REQUESTED según el ledger de
  integración (docs/integration/iteration-E1.md).
end note
if (¿el código bajo cada TC está integrado?) then (no — 26 de 26)
  #F8CECC:Veredicto BLOCKED para los 26 TC;\nnunca Passed sin aserto sobre el\nsistema (regla TC-015);
else (sí)
  #D5E8D4:Ejecutar cada TC por nivel con sus\nasertos y registrar Passed/Failed;
endif
:Contrastar los TC de designación expected-FAIL\ncon los defectos F1..F6 del\nledger del Code Reviewer;
:Formalizar como Peticiones de Cambio los defectos\ncuyo tracking no existe todavía:\nchange-request, cr:logged, nature:defect,\nseverity según consecuencia;
note right
  El FAIL real se registra en It-2: la re-ejecución
  del propio TC contra el código fusionado gira la
  designación a Passed tras la remediación.
end note
:Registrar el veredicto en el Test Case\n(sub-bloque Resultados de ejecución) y\nentregarlo al Test Evaluation Summary;
stop
@enduml
```

**Veredicto global: 26 PASS? No — 26 BLOCKED, 0 ejecutados, 0 fallidos.** El árbol integrado de `iteration/E1` contiene solo el bootstrap: host esqueleto (`Program.cs` sin middleware OIDC), `SanityTests` con un aserto `true` constante y el DDL de línea base. Ninguno de los 26 TC puede ejecutarse contra el sistema; registrar un Passed sería la señal falsa exacta que TC-015 existe para impedir. Los TC de designación expected-FAIL (TC-003, TC-005, TC-006, TC-008, TC-011, TC-015, TC-017, TC-025) contrastados con la inspección del código de los PR mantienen su designación: el código vigente falla por construcción los regímenes CON-007/CON-008, la identidad de CON-004 y la señal de TC-015.

```plantuml
@startuml Portal_TC_BlockedMapE1
title Mapa de veredictos — por qué cada uno de los 26 TC no se ejecutó esta iteración
skinparam shadowing false

state "Bloqueados por ausencia de integración\n(código del TC fuera de iteration/E1) — 7 TC" as GROUP_A {
  state "TC-001, TC-002, TC-003, TC-021,\nTC-022, TC-023, TC-024\nnivel sistema — banco físico" as A1
  A1 : requiere el host con middleware OIDC,\nlas páginas Razor reales y el script
  A1 : iteration/E1 solo contiene el skeleton\ny el punto /health
}

state "Bloqueados por ausencia de base de datos de prueba\nen la pipeline (CON-029: instancia vacía) — 17 TC" as GROUP_B {
  state "TC-004..TC-016, TC-019, TC-020,\nTC-025, TC-026\nnivel integración en CI" as B1
  B1 : dotnet test corre sin PORTAL_PG_CONN
  B1 : sin PostgreSQL de prueba el TC es\nBlocked, nunca Passed (regla TC-015)
  B1 : con el código vigente (PR #3 y PR #4)\nlos TC de expected-FAIL fallarían
}

state "Bloqueados por el mismo fondo\n(lógica del par en PR #3, sin integrar) — 2 TC" as GROUP_C {
  state "TC-017, TC-018" as C1
  C1 : la lógica que compone y valida el par\nno está en iteration/E1
}

note bottom of GROUP_A
  TC-002 exige además el corte físico
  de red (DS-09) — no corre en CI.
end note

note bottom of GROUP_B
  Los sustitutos de CON-027 (SustitutoOIDC,
  SustitutoLDAP) son precondición de DS-02 y DS-06.
end note
@enduml
```

**Hallazgos de producto formalizados como Peticiones de Cambio.** De los seis defectos que el Code Reviewer publicó en el ledger del Implementation Model (Elaboration I1), cuatro carecían de entrada en el tracker SCM y se formalizaron hoy; los otros dos (F4, F5) conservan el registro que ya tienen — su hallazgo formal y su remediación viven en el Implementation Model con el Implementer como propietario, y abrir una segunda entrada los contaría dos veces. La falta de tracker de un defecto es lo que hoy convierte en CR; no la gravedad.

| Defecto | Issue | TC que lo registra | Severidad | Regla vulnerada |
|---|---|---|---|---|
| F1 — la corrección de un extremo nunca puede completarse (CON-007 bloquea la fila sustituta de CON-008) | Issue #6 | TC-017, TC-005, TC-009, TC-010 | major | CON-007, CON-008, FR-005 |
| F2 — el inserto del par deja la salida sin rastro propio | Issue #7 | TC-006, TC-005, TC-008 | major | NFR-003, CON-008 |
| F3 — salida verde sin aserto cuando falta la base de prueba | Issue #8 | TC-015 | minor | señal de prueba (regla TC-015) |
| F6 — el CSV cae a Identity.Name sin claim sAMAccountName | Issue #9 | TC-011 | major | CON-004, FR-004 |
| F4 — ContextoIdentidad en ningún camino del producto | — (ledger del Implementation Model, propietario Implementer) | TC-001..TC-003 (bloqueados) | major | untested-delivery |
| F5 — LdapConnection singleton compartida durante la vida del proceso | — (ledger del Implementation Model, propietario Implementer) | afecta a los TC de directorio | major | NFR-002 |

```plantuml
@startuml Portal_TC_DefectClassification
title Clasificación de los defectos hallados hoy — consecuencia × subsistema (criterio RUP Ch.13)
skinparam shadowing false
skinparam classAttributeIconSize 0

package "Formalizados hoy por el Tester — 4" #F8CECC {
  class "F1 — la corrección de un extremo\nnunca puede completarse" as F1 {
    severity : major
    defecto : design-divergence
    subsistema : COMP-002 + índice uq_fichajes_par_empleado_dia
    Issue : #6
  }
  class "F2 — el inserto del par deja\nla salida sin rastro propio" as F2 {
    severity : major
    defecto : consumed-defect
    subsistema : COMP-002 → TBL-002
    Issue : #7
  }
  class "F3 — salida verde sin aserto\ncuando falta la base de prueba" as F3 {
    severity : minor
    defecto : contained-defect
    subsistema : tests/Portal.Tests
    Issue : #8
  }
  class "F6 — el CSV cae a Identity.Name\nsin claim sAMAccountName" as F6 {
    severity : major
    defecto : consumed-defect
    subsistema : COMP-005
    Issue : #9
  }
}

package "Con registro en el ledger del Code Reviewer — no duplico el hallazgo" #FFF2CC {
  class "F4 — ContextoIdentidad en\nningún camino del producto" as F4 {
    severity : major
    subsistema : COMP-005 + Program.cs
    TC afectado hoy : TC-001..TC-003 (Blocked)
    propietario : Implementer
  }
  class "F5 — LdapConnection singleton\ncompartida durante la vida\ndel proceso" as F5 {
    severity : major
    subsistema : COMP-005
    afecta : NFR-002 (200 empleados horario ampliado)
    propietario : Implementer
  }
}

F1 -[hidden]- F2
F2 -[hidden]- F3
F3 -[hidden]- F6
F4 -[hidden]- F5

note bottom of F1
  Major: una función declarada (FR-005, CON-008)
  no se realiza — la corrección cae siempre.
end note

note bottom of F3
  Minor: la función no está afectada dentro de la
  prueba; el daño es la señal del propio TC (TC-015).
end note

note bottom of F6
  Major: el dato exportado es incorrecto
  frente a CON-004 — el informe sale mal.
end note
@enduml
```

**Veredicto por caso de prueba — Elaboration It-1**

| TC | Veredicto | Motivo registrado |
|---|---|---|
| TC-001 | BLOCKED | Código UC-001 en PR #3/#4 sin fusionar; host sin middleware OIDC |
| TC-002 | BLOCKED | Código UC-001 sin fusionar + banco físico con conmutador de red (DS-09) — no corre en CI |
| TC-003 | BLOCKED | ídem; designación expected-FAIL (A2 del código vigente) |
| TC-004 | BLOCKED | Sin base de prueba en la pipeline; código de persistencia sin fusionar |
| TC-005 | BLOCKED | ídem; designación expected-FAIL contra F1/F2 (Issue #6, Issue #7) |
| TC-006 | BLOCKED | ídem; designación expected-FAIL contra F2 (Issue #7) |
| TC-007 | BLOCKED | Sin base de prueba; código sin fusionar |
| TC-008 | BLOCKED | ídem; designación expected-FAIL (atomicidad ADR-003) |
| TC-009 | BLOCKED | ídem; designación expected-FAIL (corrección cae por F1, Issue #6) |
| TC-010 | BLOCKED | ídem; designación expected-FAIL (validación CON-007) |
| TC-011 | BLOCKED | ídem; designación expected-FAIL contra F6 (Issue #9) |
| TC-012 | BLOCKED | Sin base de prueba; exportación sin fusionar |
| TC-013 | BLOCKED | ídem; designación esperada PASS tras remediación |
| TC-014 | BLOCKED | ídem |
| TC-015 | BLOCKED | El propio estado que el caso declara está activo: la suite verde actual no ejecuta asertos — defecto F3 (Issue #8) |
| TC-016 | BLOCKED | Sin base de prueba ni SustitutoLDAP con huecos (DS-02) |
| TC-017 | BLOCKED | Lógica del par en PR #3 sin fusionar; designación expected-FAIL contra F1 (Issue #6) |
| TC-018 | BLOCKED | ídem |
| TC-019..TC-023 | BLOCKED | Sin base de prueba ni subsistemas COMP-003/COMP-006 construidos |
| TC-024 | BLOCKED | Banco físico + SustitutoLDAP con huecos — no corre en CI |
| TC-025 | BLOCKED | Sin base de prueba; designación expected-FAIL (CON-026 no guardada en el servidor según el Code Reviewer) |
| TC-026 | BLOCKED | Sin base de prueba; COMP-003 sin construir |

**Acoplamiento tracker-veredicto exigido a It-2.** Ningún TC puede girar a Passed sin: (1) código fusionado en `iteration/E1` con CI verde sobre el merge, (2) base de prueba o sustituto presente (fin de la salida por `return` — Issue #8), y (3) para los TC de designación expected-FAIL, la re-ejecución del propio TC tras la remediación de su Issue. Un verde de CI que cumpla solo (1) sigue sin validar los asertos de producto: la pipeline actual no provisiona la base de prueba de CON-029 y su job de test ejecuta un único aserto constante.

**Cobertura de regreso de la iteración.** Cero casos de regreso que ejecutar: no existe resultado Passed previo de ninguna iteración de Elaboration (primera ejecución de arquitectura); la suite de Inception era solo `SanityTests`. Los 26 casos diseñados quedan preparados como suite de regreso de Construction sin rediseño (precondiciones reproducibles, datos fijos DS-01..DS-10, asertos deterministas).

**Materialización del código de prueba.** Co-owned `tests/Portal.Tests/` contiene hoy un único `SanityTests` sin rastro a TC alguno; ningún archivo de prueba materializa el procedimiento de sus TC. La capacidad de push de código no es herramienta de este rol: la materialización queda señalada al Implementer junto con la remediación de F3 — cada archivo debe citar el ID de su TC.

**Consumo downstream.** El Test Evaluation Summary (Test Manager) publica este bloque como las ejecuciones y veredictos de Elaboration It-1; el Iteration Assessment evalúa la misión de evaluación contra estos veredictos; el Project Manager lee la designación expected-FAIL como el costo conocido de It-2, no como defecto nuevo.

## Test Data
| DS | Contenido | Fuente |
|---|---|---|
| DS-01 | Empleado de marcador `test.emp1` (sAMAccountName), sin categoría asignada — para la verificación del EmployeeId = sAMAccountName exacto y de la celda WorkerCategory vacía | CON-004, CON-011 |
| DS-02 | Directorio LDAP de prueba: entradas de las 3 oficinas; al menos una entrada con el puesto VACÍO y una con la extensión VACÍA; el resto con los seis atributos rellenos | CON-027, R001 |
| DS-03 | Par para idempotencia: clave `clock-test.emp1-<epochMillis>`; dos POST con LA MISMA clave; expectativa: UNA fila, LA MISMA respuesta (éxito con resultado conocido) | FR-013, CLS-004 |
| DS-04 | Mes de exportación con días de regla: 2026-06 con (a) par completo 08:02–17:30 → 9.47, (b) día con entrada sin salida → ClockOut y HoursWorked VACÍOS, Corrected N, (c) un día con corrección de RRHH → Corrected Y, (d) día sin fichaje → SIN fila | CON-006, CON-005, CON-007 |
| DS-05 | Fichaje original 08:02 corregido a 08:20, motivo «Llegada retrasada, olvido de fichaje» — el original queda visible en el rastro (valorAnterior "08:02") | CON-008, NFR-003 |
| DS-06 | Sesiones del SustitutoOIDC: (a) RRHH (miembro del grupo HR de AD), (b) empleado sin grupo HR, (c) token sin claim sAMAccountName — para TC-011, sin valor de caída permitido | CON-026, CON-004, F6 |
| DS-07 | Lista cerrada: Full-time, Part-time, Contractor, Intern — asignación de cada valor y su lectura en exportación y directorio; un quinto valor entra solo por CR (CON-010) | CON-010, CON-011 |
| DS-08 | Cuatro noticias A..D en General/RRHH/IT/Eventos: A destacada, luego B destacada (desmarca A, CON-009); C con errata editada con edición auditada (FR-008); D despublicada tras destacar (deja cero destacadas, FR-009) | CON-009, FR-008, FR-009, FR-010 |
| DS-09 | Red del banco: enlace navegador-servidor cortado físicamente durante el fichaje y restaurado antes de agotar la ventana de 5 min — la condición física real, no simulada | CON-025, FR-013 |
| DS-10 | Fechas en Europe/Madrid: fichaje 23:58 con salida 00:03 del día siguiente — la validación de CON-007 lanza (TC-017) | CON-014, CON-015, CON-007 |
| DS-11 | Provisión de la base de prueba: variable `PORTAL_PG_CONN` apuntando a la instancia PostgreSQL 18 arrancada VACÍA (CON-029) aplicando `docs/data-model/001_baseline.sql`; sin ella el estado de todo TC de nivel integración es Blocked, nunca Passed | CON-019, CON-029, Issue #8 |

**Hecho medido sobre la infraestructura de prueba de esta iteración.** El job de test de la pipeline (`dotnet test Portal.sln -c Release`, run 48616718379 sobre iteration/E1) ejecuta un único aserto constante (`SanityTests`) y no provisiona ninguna instancia de PostgreSQL de prueba — la suite sale verde sin haber afirmado nada de producto. Es el estado exacto que TC-015 declara deficiente y la razón por la que el build verde de esta iteración no valida ningún aserto de producto: registro en Issue #8 (F3), precondición formalizada como DS-11.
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
| TC-017 | UC-005 | Tests | — |
| TC-018 | UC-004 | Tests | — |
| TC-019 | UC-010 | Tests | — |
| TC-020 | UC-009 | Tests | — |
| TC-021 | UC-009 | Tests | — |
| TC-022 | UC-009 | Tests | — |
| TC-023 | UC-010 | Tests | — |
| TC-024 | UC-011 | Tests | — |
| TC-025 | UC-012, UC-004, UC-005, UC-003, UC-007, UC-008, UC-009, UC-010 | Tests | — |
| TC-026 | UC-006 | Tests | — |
