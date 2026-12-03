## Document Control
- **Phase:** Elaboration
- **Status:** Baseline de Elaboration iteración 1 — sin cambio de alcance; la declaración de cobertura se actualiza porque los diez casos de uso quedan especificados
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Alcance de esta iteración:** ninguna necesidad, característica, restricción ni exclusión cambia. Los 12 requisitos declarados siguen siendo los mismos y las cinco restricciones de negocio siguen citadas con su identificador. Lo que se actualiza es lo que la sección Features afirma sobre el estado de los casos de uso que realizan cada capacidad.
- **Sin trabajo de defecto:** la revisión del hito LCO no registró ningún hallazgo sobre este documento, y esta iteración no lo reabre más allá de la declaración de cobertura.
## Problem Statement

| | |
|---|---|
| **El problema de** | que tres rutinas del portal del empleado —fichaje de entrada/salida, comunicación interna de RRHH y directorio de personal— se sostienen hoy en hojas de Excel compartidas, correos masivos y un PDF de teléfonos desactualizado |
| **Afecta a** | los 200 empleados de Cuba Corp en sus 3 oficinas (STK-004), que fichan y buscan compañeros a diario; y a la Dirección de RRHH (STK-001), que consolida fichajes y comunica internamente |
| **Cuyo impacto es** | que no existe un registro único ni verificable del tiempo trabajado, que la corrección de un fichaje olvidado no deja rastro de quién la hizo ni por qué, que una noticia enviada por correo no se puede corregir ni retirar, y que el directorio en PDF envejece desde el día en que se genera |
| **Y una solución exitosa sería** | una única aplicación web interna, accesible desde el navegador corporativo, en la que el empleado ficha y consulta su mes, lee y filtra las noticias de RRHH y encuentra a un compañero por nombre, departamento u oficina en menos de 10 segundos (AC-003), y en la que RRHH publica, edita, despublica y destaca noticias y corrige fichajes dejando autor y marca de tiempo en cada acción |

El portal arranca vacío: no importa las hojas de Excel históricas (CON-018). El problema que resuelve es el registro hacia delante, no la recuperación del pasado.

## Product Position Statement

| | |
|---|---|
| **Para** | los empleados y el equipo de RRHH de Cuba Corp |
| **Que** | necesitan registrar jornada, recibir comunicación interna y localizar compañeros sin depender de ficheros compartidos ni de correo masivo |
| **El Portal del Empleado** | es una aplicación web interna sobre .NET 10, Razor Pages y PostgreSQL, autenticada con Keycloak y alimentada de personal desde Active Directory por LDAP |
| **Que** | reúne las tres rutinas en una sola aplicación, deja rastro de auditoría con autor y marca de tiempo en cada acción sensible (NFR-003) y registra el fichaje con la hora en que el empleado pulsó el botón, tolerando hasta 5 minutos de corte de red sin perderlo ni duplicarlo (CON-021, CON-022, AC-005) |
| **Al contrario que** | las hojas de Excel compartidas, los correos masivos y el PDF de teléfonos, que se copian, se desactualizan y no dejan rastro de quién cambió qué |
| **Nuestro producto** | no sustituye a Active Directory ni a Keycloak ni al sistema de nóminas: consume los dos primeros y no habla con el tercero. No es una app móvil, no funciona fuera de la red corporativa y no guarda copia local del dato del empleado |

## Stakeholder Summary

| ID | Stakeholder | Representa | Papel en el proyecto | Necesidades clave |
|---|---|---|---|---|
| STK-001 | Laura Gómez | Dirección de RRHH | Patrocinadora; concede por adelantado la aceptación de riesgos del proyecto | Publicar, corregir y retirar comunicación interna sin asistencia técnica (AC-002); corregir e insertar fichajes con motivo y auditoría; exportar el informe mensual; asignar la categoría del trabajador; reducir un 50% el tiempo de gestión (BG-001) |
| STK-002 | Miguel Torres | Ingeniería de software | No construye el sistema; resuelve las dudas de ingeniería a los roles técnicos | Que las decisiones técnicas que se le consulten sean coherentes con las restricciones declaradas y con los sustitutos (CON-014) |
| STK-003 | Equipo de Infraestructura | Operación de Active Directory y Keycloak, y del parque Windows Server | Opera los dos sistemas externos y el hosting; hace la validación humana contra los sistemas reales (CON-015, CON-017) | Que no se le pida modificar AD ni escribir en él (CON-013); que no se asuma una plataforma de tipo nuevo fuera del parque interno (CON-007); que Keycloak no aparezca como algo que este proyecto despliega (CON-004, CON-005) |
| STK-004 | Empleados de Cuba Corp | 200 personas en 3 oficinas | Usuarios finales | Fichar sin ayuda (AC-001) y sin formación previa (AC-004); consultar su mes en curso; leer y filtrar noticias; encontrar el teléfono o el email de un compañero en menos de 10 segundos (AC-003) |

**No son stakeholders de este proyecto:** el sistema de nóminas, el proveedor de identidad como plataforma y Active Directory como sistema a administrar. Se consumen o se excluyen; no se les satisface una necesidad.

## Product Overview
### Frontera del sistema

Dentro del portal: el fichaje de entrada/salida con histórico propio del mes en curso, el reintento del fichaje pulsado durante un corte de red, la corrección e inserción de fichajes por RRHH con su auditoría, el informe mensual de fichajes en CSV, la publicación, edición, despublicación y destacado manual de noticias con lectura y filtro por categoría, y el directorio de empleados con búsqueda y asignación de la categoría del trabajador. La capa visual implementa el diseño a medida de `docs/inputs/employee-portal-design.html` (CON-019).

```plantuml
@startuml
title Portal del Empleado — frontera del sistema, actores y casos de uso

left to right direction
skinparam shadowing false
skinparam packageStyle rectangle

actor "Empleado\n(STK-004)" as EMP
actor "Administrador de RRHH\n(STK-001)" as RRHH
actor "Active Directory\n«sistema externo»" as AD
actor "Keycloak\n«sistema externo»" as KC

rectangle "Portal del Empleado — Cuba Corp\n200 empleados · 3 oficinas · red interna" {
  usecase "UC-001 (UC01)\nFichar Entrada/Salida" as UC001
  usecase "UC-002 (UC02)\nLeer Noticias" as UC002
  usecase "UC-003 (UC03)\nBuscar Compañeros\nen el Directorio" as UC003
  usecase "UC-004\nConsultar Fichajes" as UC004
  usecase "UC-005\nPublicar Noticia" as UC005
  usecase "UC-006\nEditar Noticia\ny su Destacado" as UC006
  usecase "UC-007\nDespublicar Noticia" as UC007
  usecase "UC-008\nExportar Informe Mensual\nde Fichajes en CSV" as UC008
  usecase "UC-009\nCorregir o Insertar\nun Fichaje" as UC009
  usecase "UC-010\nAsignar la Categoría\nde un Trabajador" as UC010
}

EMP --> UC001
EMP --> UC002
EMP --> UC003
EMP --> UC004
RRHH --> UC004
RRHH --> UC005
RRHH --> UC006
RRHH --> UC007
RRHH --> UC008
RRHH --> UC009
RRHH --> UC010

UC003 --> AD : atributos del empleado bajo demanda (CON-006)
UC001 --> KC : OIDC (CON-004)

note bottom of UC001
  UC-001 incluye FR-011: reintento de la pulsación
  desde el navegador hasta 5 minutos, con marca de
  tiempo del cliente (CON-021) y clave de idempotencia.
end note

note bottom of KC
  La autenticación (CON-004, CON-005) y los dos niveles de
  permiso derivados de grupos de AD son restricciones
  transversales de la Supplementary Specification,
  no casos de uso.
end note

note right of AD
  AD es el sistema de registro de los atributos del empleado
  (CON-006). El portal no escribe en AD ni copia el dato a su
  base (CON-012, CON-013).
end note
@enduml
```

### Sistemas externos consumidos

| Sistema | Qué se le pide | Qué NO se le pide |
|---|---|---|
| Keycloak | Autenticación OIDC: registrar un cliente, redirigir para el login, validar el token y leer los roles de sus claims (CON-004). Corre dentro de la red corporativa, en el parque que opera Infraestructura (CON-005) | Ningún trabajo: ni realms, ni aprovisionamiento de clientes, ni hosting, ni el despliegue de Keycloak |
| Active Directory | Lectura por LDAP de puesto, departamento, oficina, email y extensión, bajo demanda y en tiempo de lectura (CON-006, CON-012) | Ninguna escritura ni edición de campos del empleado en ningún sitio del portal (CON-013) |

### Not in scope

Lo que sigue es lo que el stakeholder declaró fuera del alcance. No se diseña para ello, no se abre un Change Request para recuperarlo y no se trata como un hueco.

- App móvil nativa (solo web responsive).
- notificaciones push.
- integración con el sistema de nóminas.
- gestión de vacaciones ni de bajas (sistema aparte).
- fichaje biométrico (solo usuario/contraseña de AD).
- cualquier trabajo sobre Keycloak (ni diseño de realms, ni scripts de aprovisionamiento de clientes, ni hosting, ni Keycloak en el diagrama de despliegue como algo que instalamos: es un sistema externo que consumimos).
- escritura de vuelta en Active Directory ni edición de campos del empleado en ningún sitio del portal.
- copia local del empleado, proceso de sincronización, pantalla de reconciliación o resolución de conflictos.
- pantalla de archivo de noticias (lo más nuevo primero más el filtro de categoría es toda la navegación).
- borrado físico de una noticia (despublicar la oculta y el registro se queda para el rastro de auditoría).
- modo offline más allá del reintento del fichaje (ni PWA, ni service worker, ni app instalable, ni caché de cliente del directorio o de las noticias).
- modelo de permisos más allá de los dos niveles derivados de grupos de AD (ni matriz de roles, ni pantalla de administración de permisos, ni regla que lea la categoría del trabajador).
- regla alguna que destaque una noticia por su cuenta (ni «la más reciente», ni «la más leída», ni fecha de caducidad del banner: RRHH la marca y RRHH la desmarca).
- migración de datos: el Excel histórico no se importa.
- diseño, herramientas ni procedimiento de backup o restauración: los cubre Infraestructura.

Tampoco son trabajo de este proyecto, aunque estén dentro de la red corporativa: el despliegue, la monitorización y el parcheo del portal una vez entregado (CON-017), y la práctica de backup de la instancia de PostgreSQL (CON-020).

### Fuera de este ciclo, por decisión del stakeholder

El comportamiento del portal la mañana siguiente a un fichaje que quedó sin salida —día nuevo con normalidad, o bloqueo hasta que RRHH resuelva el día anterior— no se decide en este ciclo y no condiciona ningún caso de uso: el día incompleto se resuelve por la vía manual ya declarada (FR-003, CON-022). Vuelve al stakeholder al cierre del ciclo.

## Features
Cada capacidad del producto realiza un requisito declarado. Los identificadores `UC01`, `UC02` y `UC03` son los que el stakeholder declara dentro de FR-001, FR-004 y FR-009; el resto se numera a continuación. La columna «Necesidad» nombra al stakeholder que la origina. La última columna cita las restricciones declaradas que acotan cada capacidad: son el material con el que el Software Architect compone la descomposición, en lugar de una puntuación de volatilidad.

| Requisito declarado | Capacidad del producto | Caso de uso | Necesidad | Prioridad | Restricciones declaradas |
|---|---|---|---|---|---|
| FR-001 | Fichar entrada/salida con un único botón según el estado actual, con confirmación, histórico del mes en curso y vista de todos los fichajes para RRHH | UC-001 (UC01), UC-004 | STK-004, STK-001 | Must | CON-021, CON-022, CON-002 |
| FR-002 | Exportar el informe mensual de fichajes en CSV de un mes natural, en hora local de Europe/Madrid | UC-008 | STK-001 | Must | CON-021, CON-018 |
| FR-003 | Corregir o insertar un fichaje, solo por RRHH, auditado con autor, momento, valor anterior y motivo en texto libre | UC-009 | STK-001 | Must | NFR-003, CON-022 |
| FR-004 | Leer las noticias ordenadas por fecha, filtrar por categoría (General, RRHH, IT, Eventos) y ver la destacada en un banner | UC-002 (UC02) | STK-004, STK-001 | Must | CON-019, CON-004 |
| FR-005 | Publicar una noticia con título, cuerpo, fecha y categoría, y marcarla como destacada al publicar | UC-005 | STK-001 | Must | NFR-003, CON-019 |
| FR-006 | Editar una noticia publicada, auditando cada edición igual que la publicación original | UC-006 | STK-001 | Must | NFR-003, CON-019 |
| FR-007 | Despublicar una noticia: ocultarla sin borrarla, conservando el rastro | UC-007 | STK-001 | Must | NFR-003, CON-018 |
| FR-008 | Destacar manualmente una noticia o quitar el destacado y dejar ninguna, en cuyo caso el banner no aparece | UC-005, UC-006 | STK-001 | Must | CON-019 |
| FR-009 | Buscar compañeros por nombre, departamento u oficina, mostrando nombre, puesto, departamento, oficina, email, extensión y categoría del trabajador | UC-003 (UC03) | STK-004 | Must | CON-006, CON-012, CON-013, CON-019 |
| FR-010 | Asignar la categoría de un trabajador, o dejarla vacía, desde la pantalla del directorio, con auditoría | UC-010 | STK-001 | Must | CON-012, CON-013, NFR-003 |
| FR-011 | Reintentar en el navegador el fichaje pulsado durante un corte de red hasta 5 minutos, con marca de tiempo del cliente y rechazo de duplicados en el servidor | UC-001 (incluye) | STK-004, STK-001 | Must | CON-021, CON-022, CON-002 |
| FR-012 | Avisar de «sin conexión» en directorio y noticias, sin copiar nada en local | UC-002, UC-003 (incluye) | STK-004 | Should | CON-012, CON-019 |

**Estado de la cobertura.** Los 12 requisitos declarados están realizados por los 10 casos de uso de esta tabla, y en Elaboration iteración 1 los 10 quedan especificados con su flujo de eventos y sus flujos alternativos en el Use-Case Model. Ninguno de los cinco criterios de aceptación se ha verificado todavía: su verificación se hace contra el producto en ejecución y el Iteration Plan nombra la iteración de cada uno.

**Criterios de éxito medibles.** BG-002 es medible desde el primer día: ningún fichaje nuevo se registra fuera del portal. AC-001 y AC-004 se verifican con un empleado real por primera vez; AC-003 se mide como tiempo hasta encontrar teléfono o email; AC-005 se verifica provocando el corte de red en la prueba de cada iteración. BG-003 se observa sobre 200 empleados durante 3 meses.

BG-001 (reducción del 50% del tiempo de gestión de RRHH) no es verificable con lo declarado: el stakeholder declara el objetivo y declara a la vez que no hay línea base de partida sobre la que medir ese 50%. El portal no lo empeora ni se compromete a medirlo; la medición posterior corresponde a RRHH, fuera del sistema. Lo que sí puede verificarse del lado del portal es que la gestión que hoy se hace en Excel deja de hacerse ahí (BG-002).
## Assumptions and Dependencies

### Dependencias

| Dependencia | De quién | Qué aporta al portal | Si falta |
|---|---|---|---|
| Keycloak operativo dentro de la red corporativa, con el cliente OIDC del portal ya registrado y sus credenciales en manos del equipo | STK-003 | Login OIDC y los dos niveles de permiso derivados de sus claims (CON-004, CON-005) | El equipo no se detiene: trabaja contra un emisor OIDC de prueba que controla (CON-014) |
| Active Directory como sistema de registro de los atributos del empleado | STK-003 | Puesto, departamento, oficina, email, extensión, leídos bajo demanda (CON-006) | El equipo trabaja contra un directorio de prueba con los atributos declarados, incluidas entradas con puesto o extensión vacíos |
| Diseño a medida `docs/inputs/employee-portal-design.html`, presente en el repositorio | Entrada declarada | Capa visual y estructura de la UI, con autoridad (CON-019) | No es un hueco pendiente ni un riesgo: el trabajo de UI lo implementa |
| Validación humana contra el Keycloak y el AD reales | STK-003 con STK-001 | Feedback sobre el funcionamiento real antes del cierre de Elaboration (CON-015) | No se planifica ni se espera; un retraso suyo se resuelve con otra iteración |

### Supuestos

- El equipo construye y prueba contra sustitutos que controla, con valores de configuración y nunca en código (CON-014).
- Los dos niveles de permiso derivados de grupos de AD y la lectura de los atributos de AD bastan para satisfacer cada caso de uso; no se necesita ningún otro mecanismo de autorización.
- La verificación de que el informe mensual cubre de las 00:00 del primer día a las 23:59:59 del último día en Europe/Madrid se hace contra el sustituto, sin datos reales de nómina.

## Constraints

| Categoría | Restricciones declaradas | Consecuencia para el producto |
|---|---|---|
| Plataforma y lenguaje | CON-001, CON-002, CON-003 | .NET 10 con API REST, Razor Pages sin framework de cliente ni router de cliente, PostgreSQL 18 instalado por Infraestructura sobre el parque interno |
| Identidad y autorización | CON-004, CON-005, CON-006, CON-012, CON-013 | El portal es cliente OIDC de un Keycloak que corre dentro de la red corporativa; el directorio se lee de AD por LDAP; el dato del empleado nunca se copia a la base del portal, que guarda solo «id de usuario de AD → categoría» |
| Entorno y acceso | CON-007, CON-010, CON-011 | Windows Server interno, sin nube; acceso solo desde la red corporativa; Chrome y Edge actuales |
| Cadena de herramientas | CON-008, CON-009 | CI alojada en el proveedor SCM, sin datos ni credenciales de producción y sin desplegar; ningún tope de gasto en tokens y el alcance nunca se recorta para caber en una estimación |
| Sustitutos y validación | CON-014, CON-015, CON-016 | Marcadores en configuración, nunca en código; un emisor OIDC de prueba y un directorio de prueba con huecos de puesto y extensión; la validación real la hacen personas de fuera del proyecto |
| Operación y datos | CON-017, CON-018, CON-020 | Infraestructura opera el portal una vez entregado; el portal arranca vacío y no importa el Excel histórico; el backup de PostgreSQL está cubierto por la práctica de Infraestructura, fuera del proyecto |
| Reglas de negocio | CON-021, CON-022 | La marca de tiempo del fichaje es la hora en que el empleado pulsó el botón, enviada por el cliente; el reintento tiene un techo de 5 minutos y lo que lo supera lo resuelve RRHH a mano |
| Idioma y UI | CON-019, CON-023 | Todo el texto de interfaz y de artefacto en español; el diseño a medida se implementa con su texto en español y manda sobre la capa visual |

La tabla agrupa las 23 restricciones declaradas (CON-001 a CON-023). La Supplementary Specification las desarrolla como restricciones de diseño, interfaces y estándares, y es donde vive su lectura técnica.

## Other Product Requirements

### Requisitos no funcionales declarados

| ID | Requisito | Cómo se hace verificable |
|---|---|---|
| NFR-001 | La página carga en menos de 3 segundos en la red corporativa; la operación de fichar responde en menos de 1 segundo | Medición contra el sustituto, por página y por operación (SS-P-01, SS-P-02) |
| NFR-002 | Disponibilidad de lunes a viernes de 7:00 a 19:00, con tolerancia a fallos dentro de la red corporativa; no se exige 24/7 | Ventana de servicio declarada (SS-R-01); la disponibilidad de la infraestructura es de Infraestructura (CON-016) |
| NFR-003 | Trazabilidad obligatoria con autor y marca de tiempo de quién publica, edita y despublica una noticia y de quién cambia la categoría de un trabajador; y de cada fichaje corregido o insertado por RRHH, con quién, cuándo, valor anterior y motivo | Campos de auditoría presentes en cada registro (Functionality › Auditoría); solo la corrección de fichaje añade valor anterior y motivo |

### Criterios de aceptación que el producto debe satisfacer

AC-001 (fichar sin ayuda), AC-002 (publicar sin asistencia técnica), AC-003 (teléfono o email en menos de 10 segundos), AC-004 (el 80% completa un fichaje sin formación previa) y AC-005 (un corte de red de hasta 5 minutos no pierde el fichaje, lo registra con la hora del botón y no lo duplica).

### Riesgos que condicionan el producto

R001 y R002 se adoptan con su identificador y magnitud declarados, y su tratamiento se concreta en el Risk List. Dos consecuencias que este documento sí fija: el directorio de prueba se construye con puesto y extensión vacíos desde la primera ejecución, para que R001 se manifieste de nuestro lado antes de que lo haga con datos reales; y AC-004 se verifica con un escenario de primer uso sin instrucción previa, que es como R002 se detecta a tiempo.