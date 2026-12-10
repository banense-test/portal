## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 2 (Ciclo 1) |
| Estado | Borrador — correcciones de la revisión LCO It-1 aplicadas; pendiente de segunda convocatoria |
| Hito objetivo | Lifecycle Objectives (LCO) |
## Architectural Representation
El SAD es una colección de vistas organizadas por el modelo 4+1, donde cada vista es un diagrama UML validado y la prosa cubre solo lo que el diagrama no expresa. Versión Inception IT-2: la Vista Lógica re-hecha sobre el eje de cambio con la columna de Volatilidad corregida del Use-Case Model (corrige Software Architecture Document#F1), la Vista de Despliegue con la topología de dos servidores confirmada por el stakeholder (ADR-005) y la tabla de Traceability re-escrita (corrige #F2). Esta es la arquitectura candidata para la segunda convocatoria del hito LCO:

- **Vista Lógica** — diagrama de componentes: 4 subsistemas por eje de cambio + 2 mecanismos transversales, capas como empaquetado.
- **Vista de Despliegue** — diagrama de topología física: dos servidores separados (portal y base de datos), identidad externa al proyecto.
- **Vista de Casos de Uso** — priorización de los 12 UC por significancia arquitectónica y cobertura de realización.

Las Vistas de Proceso y de Datos quedan en esbozo y se completan en Elaboration con los diagramas de secuencia de los tres UC principales, los paquetes detallados del Design Model y el esquema físico del Diseñador de Base de Datos.
## Architectural Goals and Constraints
Objetivo arquitectónico: una única aplicación web (CON-003) que unifique los tres procesos declarados — fichaje, noticias y directorio — con estas cualidades acopladas a los objetivos declarados: auditoría íntegra (NFR-003), tiempos de respuesta vividos por el empleado (NFR-001), disponibilidad en horario laboral ampliado (NFR-002) y una sola casa para el dato de persona (CON-012).

| Restricción | Consecuencia arquitectónica |
|---|---|
| CON-003 | Aplicación .NET sobre el parque de Windows Server interno ya operado por Infraestructura (STK-003): nada de plataforma de tipo nuevo |
| CON-016, CON-017, CON-018, CON-019 | Pila declarada y fijada por el stakeholder: .NET 10, API REST, Razor Pages sin SPA (script a nivel de página permitido donde la página lo necesita), PostgreSQL 18 con el parche flotante y la mayor fijada |
| CON-020, CON-021, CON-027 | Keycloak: cliente OIDC ya registrado, dentro de la red corporativa, externo al proyecto; valores reales en configuración; el equipo construye y prueba contra sustitutos |
| CON-001, CON-012 | AD: solo lectura, sin modificar; casa única del dato de persona; lo único local es la categoría del trabajador en una tabla de dos columnas |
| CON-024, CON-022 | El portal vive solo en la red corporativa; la CI del proveedor SCM corre build y tests, nunca despliega ni guarda datos o credenciales de producción |
| CON-014, CON-015 | Zona horaria única Europe/Madrid: fichajes guardados en UTC, mostrados en Madrid |
| CON-029 | Sin migración de datos: el portal arranca vacío |
| CON-030 | La capa visual la fija el diseño a medida obligatorio: la arquitectura no decide UI |
| CON-026 | Autorización en dos niveles por pertenencia a grupos de AD: sin matriz de roles, sin pantallas de permisos |
| CON-004, CON-005, CON-006, CON-007, CON-008, CON-009, CON-010, CON-011 | Reglas de negocio fijadas que el núcleo impone en el servidor — nunca convenciones de pantalla |

[ASSUMPTION] Ningún sobre el alcance técnico: la pila y la topología derivan de restricciones declaradas. La línea base de BG-001 que mide el 50% se registra al arrancar el proyecto (assumption del Vision, dueño STK-001 — R004).

### Mecanismos de análisis

| Mecanismo | Capacidad que aporta | Propiedades exigidas | Producto/equipo declarado |
|---|---|---|---|
| Persistencia | almacenamiento transaccional de fichajes, noticias, categorías y auditoría | ACID por operación; marcas en UTC (CON-015); rastro de auditoría no destructivo; backup por la práctica existente de Infraestructura (CON-031) | PostgreSQL 18 (CON-019) |
| Identidad y federación | autenticar al empleado y a RRHH, aportar la identidad autenticada (sAMAccountName) y la pertenencia al grupo HR | token OIDC validado en el servidor; rol leído de claims (CON-020, CON-026); credenciales en configuración (CON-027); sustitutos en desarrollo | Keycloak + Active Directory (externos, ya funcionando — CON-020, CON-001) |
| Seguridad: autorización | dos niveles (Empleado / Personal de RRHH) evaluados en el servidor en cada operación de escritura y en cada UC de gestión | evaluación por pertenencia al grupo HR de AD, heredable al empleado (CON-026) | claims de Keycloak que federan AD |
| Auditoría | registro uniforme de quién, cuándo — y valor anterior y motivo solo en correcciones de fichaje — legible directamente de la base de datos | escritura en la misma transacción de la operación; ALCANCE = lista cerrada de NFR-003: publicar, editar y despublicar noticias, cambio de categoría de trabajador, corrección/inserto de fichaje (valor anterior y motivo solo aquí); destacar y quitar el destacado NO se auditan (decisión del stakeholder en la revisión LCO); sin pantalla de consulta (CON-008, NFR-003) | tablas del propio PostgreSQL |
| Conectividad del cliente web (reintento del fichaje) | proteger la pulsación del fichaje con la red caída y reintentarla hasta 5 min | localStorage + clave de idempotencia + marca de tiempo del cliente; sin framework de cliente ni service worker (FR-013, CON-018, CON-025) | navegadores corporativos Chrome/Edge |
| Integración REST | contrato de API por subsistema que consume la Capa de Presentación Razor | endpoints con identidad y autorización incluidas; detalle en Elaboration (CON-017) | API REST .NET 10 |

### Registro de decisiones arquitectónicas (ADRs)

Las decisiones del esbozo candidata, cada una anclada en restricciones declaradas del stakeholder. La tabla se amplía en Elaboration con las decisiones que emerjan del diseño detallado.

| ADR | Contexto | Decisión | Alternativas consideradas | Consecuencias |
|---|---|---|---|---|
| ADR-001 Estilo arquitectónico | 200 usuarios, 3 oficinas, accesible solo por intranet (CON-024), operación por Infraestructura que aceptó UNA aplicación nueva sobre su parque (CON-003), sin 24/7 (NFR-002), 12 UC Must, sin objetivos de throughput declarados | Una única aplicación .NET 10 monolítica modular en un mismo runtime: cuatro subsistemas por eje de cambio — COMP-002 «Registro de Jornada», COMP-003 «Ciclo de Vida de Noticias», COMP-004 «Lectura de Directorio», COMP-007 «Categoría del Trabajador» (re-partición del SAD#F1, sobre la columna de Volatilidad del Use-Case Model) —, con COMP-005 «Integración de Identidad» y COMP-006 «Registro de Auditoría» como mecanismos transversales y la presentación como capa de empaquetado; límites por interfaz; desplegada como un artefacto | (a) Servicios distribuidos por familia de datos: descartada — añade nodos que operar y modos de fallo sin necesidad declarada; (b) dos aplicaciones (RRHH frente a empleado): descartada — duplica el dato y rompe el canal único que persiguen BG-001 y BG-002; (c) servicios con sincronización programada: descartada — no hay actor de tiempo en el alcance; (d) subsistemas nombrados por capa o por familia de datos (partición It-1): corregida por el Reviewer (SAD#F1) — un límite por capa obliga a tocar todos los subsistemas cuando cambia una sola regla volátil | Despliegue único a cargo de Infraestructura (CON-028); las interfaces internas dejan preparada una extracción futura si la escala cambiara; la topología no exige balanceo ni clúster para NFR-002 |
| ADR-002 Identidad y seguridad | Keycloak YA funciona federando AD (CON-020), cliente OIDC registrado con credenciales en poder del equipo (CON-002), AD no modificable (CON-001), autorización de dos niveles por grupos de AD (CON-026) | Autenticación delegada en Keycloak con validación del token en el servidor; autorización leída de los claims (grupo HR) y evaluada en el servidor en cada escritura; LDAP de AD solo lectura, aislado tras la interfaz de COMP-005 (mecanismo transversal desde la re-partición); credenciales solo en configuración (CON-027) | (a) Usuarios y contraseñas propias en la BD: descartada — crea una segunda casa del dato de persona (viola CON-012); (b) autenticación directa contra AD sin Keycloak: descartada — CON-020 fija Keycloak como cliente OIDC; (c) roles propios gestionados por el portal: descartada — CON-026 fija grupos de AD y prohíbe matriz de roles | El portal no despliega ni opera identidad (CON-020, CON-021); el desarrollo se prueba contra sustitutos (CON-027); la superficie de R001 queda confinada a la lectura LDAP de COMP-004 a través de la interfaz de COMP-005 |
| ADR-003 Persistencia y auditoría | PostgreSQL 18 declarado, instalado y parcheado por Infraestructura (CON-019), backup cubierto por su práctica existente (CON-031), auditoría obligatoria sin pantalla de consulta (NFR-003), sin migración de datos (CON-029) | Una sola base de datos con las cuatro familias (fichajes y correcciones, noticias, categoría del trabajador, rastro de auditoría); el rastro se escribe en la misma transacción de la operación, con el alcance de la lista cerrada de NFR-003 — destacar y quitar el destacado NO se rastrean (decisión del stakeholder en la revisión LCO); ningún borrado de noticias (FR-009) ni sobrescritura del fichaje original (CON-008) | (a) Motor de auditoría separado: descartado — la lectura es directa de la misma base (NFR-003) y dos motores no aportan beneficio declarado; (b) persistencia en ficheros u hojas: descartada — contradice BG-002 y NFR-003; (c) otro RDBMS: excluido por CON-019 | Una transacción única cubre dato y rastro (invariante); el esquema físico lo fija el Diseñador de Base de Datos en Elaboration; el parche de PostgreSQL flota con la mayor fijada (CON-019) |
| ADR-004 Presentación y cliente | Razor Pages declarado sin SPA (CON-018), diseño a medida obligatorio con autoridad sobre la capa visual (CON-030), navegadores Chrome y Edge actuales (CON-025), NFR-001 de 3 s / 1 s medido como lo vive el empleado | Páginas Razor server-side con un único script a nivel de página (el de fichaje: localStorage, clave de idempotencia y reintento del POST — FR-013); cero framework de cliente ni router de cliente; la presentación es capa de empaquetado, no subsistema (SAD#F1) | (a) SPA con framework de cliente: excluida por el stakeholder (Scope Statement, CON-018); (b) PWA o service worker para trabajar sin red: excluida — el alcance solo pide el reintento del fichaje; (c) caché local del directorio o de las noticias: excluida (Scope Statement) | El HTML server-side es la vía natural del umbral de 3 s de NFR-001 (payload mínimo); solo la página de fichaje lleva estado en el navegador; el diseño a medida se implementa tal cual, sin decisiones de UI por parte de la arquitectura |
| ADR-005 Topología de despliegue | La Vista de Despliegue candidata dibuja dos Windows Server del parque interno que Infraestructura ya opera: uno para el portal (.NET 10, CON-003) y otro para PostgreSQL 18 (CON-019); alternativa de un solo servidor con ambos roles en consideración — la decisión es del stakeholder porque los dos servidores son máquinas que Infraestructura opera | Topología de dos servidores separados (portal y base de datos), adoptada por el stakeholder: «Dos servidores separados (portal y base de datos). Así lo ha configurado Infra» | Un único servidor con ambos roles: menos nodos que operar, pero sin separación de la base de datos — descartada | Los dos nodos ya existen en el parque de STK-003 (CON-003, CON-019); separar la base de datos del portal permite mantener cada rol sin afectar al otro; el despliegue, la monitorización y el parcheo siguen de Infraestructura (CON-028); el backup de la instancia la cubre su práctica existente (CON-031) |
| ADR-006 Re-partición por eje de cambio (It-2) | La revisión LCO It-1 rechazó la partición It-1 por capa (Presentación / Aplicación / Integración) y por familia de datos (SAD#F1, Major); insumo corregido: la columna de Volatilidad del Use-Case Model (High en UC-001, UC-004, UC-005, UC-011) | La Vista Lógica se re-parte sobre el eje de cambio: un subsistema por cúmulo de reglas volátiles declaradas, nombrado por lo que encapsula — «Registro de Jornada» (FR-013, CON-004..CON-008), «Ciclo de Vida de Noticias» (CON-009, FR-008, FR-009), «Lectura de Directorio» (CON-001, CON-012, R001), «Categoría del Trabajador» (CON-010, CON-012) —; identidad y auditoría pasan a mecanismos transversales. COMP-001 se retira (sus pantallas van a la capa; su script a la mitad cliente de UC-001) y COMP-007 entra | (a) Mantener la partición por capa: descartada — era el defecto SAD#F1; (b) fusionar «Lectura de Directorio» y «Categoría del Trabajador» en un directorio de lectura-escritura: descartada — COMP-004 queda superficie de solo lectura (CON-001) y la única escritura sobre una persona (UC-012) encapsula su propia regla de cambio (lista cerrada CON-010) | La superficie AD es de solo lectura y R001 queda confinada a la interfaz de COMP-005; la lista cerrada de categorías vive en UN subsistema; el Designer de Elaboration hereda cuatro límites justificados por un UC volátil cada uno |

## Use-Case View
Priorización de los 12 UC por significancia arquitectónica (riesgo + cobertura + criticidad) — insumo de planificación para el Project Manager; la columna Volatilidad citada es la publicada en la encuesta del Use-Case Model, fuente única (corrige Use-Case Model#F1). Los cuatro primeros conducen la arquitectura de Elaboration y son los candidatos a diagramas de secuencia.

| Cu | Por qué es arquitectónicamente significativo | Riesgo / restricción asociada | Dónde se realiza |
|---|---|---|---|
| UC-001 Fichar entrada o salida | El flujo A1 (red caída) es el único comportamiento distribuido del sistema: localStorage + reintento + idempotencia + marca del cliente; umbral NFR-001 de 1 s | FR-013 (Volatility High), R003, AC-005 | COMP-002 en el servidor; el script de la página vive en la capa de Presentación (FR-013) |
| UC-004 Exportar informe mensual CSV | Contrato de formato exacto (columnas y formatos fijos, CON-006) y EmployeeId = sAMAccountName leído de la sesión (CON-004) — toca la casa única del dato | CON-006, CON-004, R001 | COMP-002 |
| UC-005 Corregir o insertar un fichaje | Régimen de correcciones: original conservado, valor anterior y motivo, auditado — define el rastro del dato | CON-008, NFR-003 | COMP-002; rastro por COMP-006 |
| UC-011 Buscar empleados en el directorio | Lectura LDAP de seis atributos, huecos en blanco — superficie de R001 y del dato de casa única | CON-012, CON-001, R001 (Volatility High) | COMP-004, con COMP-005 (LDAP) y COMP-007 (columna de categoría) |
| UC-010 Destacar noticia | Invariante global de una sola destacada impuesta en la transacción, venga de donde venga el cambio | CON-009 | COMP-003 |
| UC-012 Asignar categoría del trabajador | La única escritura del portal sobre una persona: lista cerrada de cuatro valores, auditada | CON-010, CON-012, NFR-003 | COMP-007 (escritura y rastro); la pantalla vive en COMP-004 |
| UC-007, UC-008, UC-009 | Ciclo de vida de noticias con auditoría y no-borrado | FR-008, FR-009, NFR-003 | COMP-003; rastro por COMP-006 |
| UC-002, UC-003, UC-006 | Lecturas estables (histórico del mes, fichajes de todos, listado con filtro) | — | COMP-002 / COMP-003 |

Cobertura: los 12 UC del Use-Case Model quedan realizados por los cuatro subsistemas COMP-002 a COMP-007 (tabla Traceability); COMP-005 y COMP-006 son mecanismos transversales que no realizan UC — identidad y rastro sirven a los que sí los realizan. El alcance del rastro es la lista cerrada de NFR-003: destacar y quitar el destacado no se auditan (decisión del stakeholder en la revisión LCO). Los tres diagramas de secuencia de los UC principales se producen en Elaboration como validación de las vistas.
## Logical View
La descomposición sigue el eje de cambio declarado, no la lista de funciones ni las capas (corrige Software Architecture Document#F1; insumo: columna de Volatilidad corregida del Use-Case Model — High en UC-001, UC-004, UC-005, UC-011 — publicada por el System Analyst). Cuatro subsistemas nombrados por lo que encapsulan, más dos mecanismos transversales: el límite entre subsistemas es siempre por interfaz (REST del portal, contexto de identidad autenticada, entrada uniforme del rastro, lectura LDAP); ninguna dependencia de clase a clase cruza subsistema. La casa única del dato de persona (CON-012) sostiene la forma: COMP-005 vive aislado porque AD es de solo lectura y todo consumo pasa por su interfaz.

- **COMP-002 «Registro de Jornada»** — encapsula el cúmulo de reglas volátiles del fichaje: el flujo offline (FR-013, Volatility High en UC-001), el bloque de la exportación y del régimen de correcciones (UC-004, UC-005, Volatility High) y las lecturas del mismo dato (UC-002, UC-003, Low). Un cambio en los formatos de exportación (CON-006) o en el régimen de correcciones (CON-008) toca este cúmulo y ninguno otro.
- **COMP-003 «Ciclo de Vida de Noticias»** — encapsula el ciclo de vida de noticias y su invariante global CON-009 (una sola destacada, impuesta en la transacción, venga de donde venga el cambio): UC-007 a UC-010 (Medium) y su lectura UC-006 (Low).
- **COMP-004 «Lectura de Directorio»** — encapsula el acoplamiento a AD (CON-001, CON-012), el eje de cambio High de UC-011 y superficie de R001: superficie de SOLO LECTURA que compone los seis atributos de COMP-005 y la columna de categoría de COMP-007.
- **COMP-007 «Categoría del Trabajador»** — encapsula la única escritura del portal sobre una persona (UC-012): lista cerrada de cuatro valores (CON-010, cambiarlos exige CR), tabla local de dos Columnas (CON-012), sin categoría = blanco (CON-011).
- **COMP-005 «Integración de Identidad» y COMP-006 «Registro de Auditoría»** — mecanismos transversales, no subsistemas: identidad OIDC delegada (CON-020) y entrada uniforme del rastro (NFR-003) consumidos por todos; las capas (Presentación Razor, runtime único de aplicación) quedan como decisión de empaquetado y de despliegue, no como límite de subsistema.

```plantuml
@startuml Portal_SAD_Logic_Inception_IT2
title Vista Lógica — descomposición por eje de cambio: 4 subsistemas + 2 mecanismos transversales (Inception IT-2)

skinparam componentStyle rectangle
skinparam shadowing false
top to bottom direction

actor "Empleado (STK-004) / Personal de RRHH (STK-001)\nnavegador corporativo Chrome y Edge (CON-025)" as STK

package "Capa de Presentación — Razor Pages\nempaquetado, no subsistema (CON-018, CON-030)" {
  component "Pantallas de los 12 UC\n+ script de fichaje (FR-013):\nlocalStorage, idempotencia, reintento" as PRES <<capa>>
}

package "Aplicación — un único runtime .NET 10 (CON-003, CON-016, CON-017)" {
  component "COMP-002\nRegistro de Jornada" as COMP002 <<subsystem>>
  component "COMP-003\nCiclo de Vida de Noticias" as COMP003 <<subsystem>>
  component "COMP-004\nLectura de Directorio" as COMP004 <<subsystem>>
  component "COMP-007\nCategoría del\nTrabajador" as COMP007 <<subsystem>>
  component "COMP-005\nIntegración de\nIdentidad (OIDC/LDAP)" as COMP005 <<mecanismo>>
  component "COMP-006\nRegistro de\nAuditoría" as COMP006 <<mecanismo>>
}

component "Keycloak\n<<externo al proyecto>> — YA FUNCIONANDO (CON-020)" as KC #FDEBD0
component "Active Directory (LDAP)\n<<externo al proyecto>>\nsin modificar (CON-001)" as AD #FDEBD0

database "PostgreSQL 18 (CON-019)" as PGDB

interface "REST del portal (CON-017)" as IREST
interface "Contexto de identidad autenticada\n(CON-020, CON-026)" as IAUT
interface "Entrada uniforme del rastro (NFR-003)" as IAUD
interface "Lectura LDAP del directorio (CON-001, CON-012)" as ILDAP

STK ..> PRES : usa (CON-025)

COMP002 - IREST : provee
COMP003 - IREST : provee
COMP004 - IREST : provee
COMP007 - IREST : provee
PRES ..> IREST : consume

COMP005 - IAUT : provee
PRES ..> IAUT : consume
COMP002 ..> IAUT : consume
COMP003 ..> IAUT : consume
COMP007 ..> IAUT : consume

COMP006 - IAUD : provee
COMP002 ..> IAUD : escribe rastro (lista cerrada NFR-003)
COMP003 ..> IAUD : escribe rastro (lista cerrada NFR-003)
COMP007 ..> IAUD : escribe rastro (NFR-003)

COMP005 - ILDAP : provee
COMP004 ..> ILDAP : consume

COMP002 ..> COMP007 : columna WorkerCategory\n(CON-006, CON-011)
COMP004 ..> COMP007 : columna de categoría\ny filtro (CON-011)

COMP002 --> PGDB : fichajes y correcciones\n(CON-007, CON-008)
COMP003 --> PGDB : noticias — nunca se borran (FR-009)
COMP007 --> PGDB : categoría (tabla de 2 columnas, CON-012)
COMP006 --> PGDB : rastro de auditoría (NFR-003)

COMP005 ..> KC : redirect OIDC —\nllamada dentro de la red (CON-021)
COMP005 ..> AD : LDAP, solo lectura (CON-001)

note bottom of COMP002
  Eje de cambio High (columna del Use-Case Model,
  fuente única): el flujo offline de UC-001 (FR-013)
  y el bloque de la exportación y las correcciones
  (CON-004, CON-005, CON-006, CON-008), con las
  lecturas del mismo dato (UC-002, UC-003, Low).
  Impone en servidor: marca del cliente + idempotencia
  (FR-013), un par por empleado y día (CON-007),
  original conservado en corrección (CON-008).
end note

note bottom of COMP003
  Invariante global CON-009 impuesta en la transacción,
  venga de donde venga el cambio (UC-007..UC-010, Medium).
  No-borrado al despublicar (FR-009).
  La auditoría del destacado NO se exige
  (lista cerrada de NFR-003).
end note

note bottom of COMP004
  Eje de cambio High: acoplamiento a AD (CON-001,
  CON-012) — superficie de R001. Superficie de
  SOLO LECTURA: seis atributos por ILDAP y la columna
  de categoría leída de COMP-007; huecos en blanco,
  sin valor inventado (CON-011, CON-013).
end note

note bottom of COMP007
  La única escritura del portal sobre una persona
  (UC-012): lista cerrada de cuatro valores (CON-010,
  añadir un quinto exige CR), tabla local de dos columnas
  (CON-012), sin categoría = blanco (CON-011).
end note

note bottom of COMP005
  Mecanismo transversal, no subsistema (SAD F1):
  autenticación OIDC delegada (CON-020), rol leído de
  claims (CON-026), credenciales solo en configuración
  y sustitutos en pruebas (CON-027).
end note

note bottom of COMP006
  Mecanismo transversal, no subsistema (SAD F1).
  Lista cerrada de NFR-003: publicar, editar,
  despublicar, cambio de categoría, corrección/inserto
  de fichaje (valor anterior y motivo solo aquí).
  Sin pantalla de consulta: lectura directa de la base.
end note

note bottom of PRES
  Capa, no subsistema (SAD F1): empaqueta las pantallas
  de los 12 UC y el script de la página de fichaje;
  la capa visual la fija el diseño obligatorio (CON-030),
  la arquitectura no decide UI.
end note
@enduml
```

Reglas que el núcleo impone en el servidor (nunca convenciones de pantalla): la marca del cliente con idempotencia y el par único por empleado y día (FR-013, CON-007) y el original conservado (CON-008) en COMP-002; la invariante CON-009 y el no-borrado de FR-009 en COMP-003; la lista cerrada de categorías y la tabla de dos columnas (CON-010, CON-012) en COMP-007; la pureza de solo lectura (CON-001) con los huecos en blanco (CON-011) en COMP-004. El alcance de la auditoría es la lista cerrada del stakeholder en NFR-003: destacar y quitar el destacado NO se auditan — decisión registrada en la revisión LCO (corrige el arrastre de Supplementary Specification#F1 sobre este artefacto).
## Process View
Esbozo de Inception — se completa en Elaboration con los diagramas de secuencia y de actividad de concurrencia. Declaraciones candidatas, re-emitidas sobre la partición por eje de cambio (SAD#F1) y con las invariantes concurrentes re-afirmadas tras el refuerzo:

- Un único proceso de ejecución .NET sirve todo el portal: no hay procesos concurrentes entre subsistemas, solo solicitudes concurrentes del mismo pool de navegadores (pico de cambios de jornada, 200 usuarios). Los cuatro subsistemas y los dos mecanismos transversales (COMP-002..COMP-007) comparten el runtime único de ADR-001.
- No hay trabajos programados ni actores de tiempo en el alcance: el modelo de casos de uso los excluye de forma explícita; la exportación CSV es bajo demanda de RRHH.
- La única ejecución de fondo declarada es puramente de cliente: el script del reintento del fichaje (FR-013) — un POST con estado en localStorage, sin framework de cliente ni service worker (CON-018); nada que reconciliar del lado servidor.
- Los invariantes concurrentes se imponen en el núcleo con transacciones y unicidad: la clave de idempotencia es única (rechazo de duplicados, FR-013), la invariante de destacada se impone en la transacción (CON-009), la auditoría se escribe en la misma transacción de la operación con el alcance de la lista cerrada de NFR-003 (destacar y quitar el destacado no generan rastro — decisión del stakeholder en la revisión LCO).
## Deployment View
```plantuml
@startuml Portal_SAD_Deploy_Inception_IT2
title Vista de Despliegue — dos servidores separados (portal y base de datos), confirmado por el stakeholder (Inception IT-2)

skinparam nodeStyle rectangle
skinparam shadowing false
top to bottom direction

node "Oficinas — 3 sedes (CON-014)" as OFF {
  node "Puesto del empleado (200)\nChrome y Edge actuales (CON-025)" as WS {
    artifact "Páginas Razor + script de fichaje\nlocalStorage, idempotencia,\nreintento hasta 5 min (FR-013)" as RAZOR
  }
}

node "Red Corporativa Interna — única frontera (CON-024)" as INTRANET {
  node "Windows Server A — nodo del portal\noperado por STK-003 (CON-003)" as APPSRV {
    artifact "Portal del Empleado (.NET 10)\nsubsistemas COMP-002..COMP-007\n+ mecanismos COMP-005, COMP-006 en runtime\n+ capa de Presentación Razor (12 UC)" as PORTAL
  }
  node "Windows Server B — nodo de la base de datos\noperado por STK-003 (CON-019) · ADR-005" as DBSRV {
    database "PostgreSQL 18\nparche flotante, mayor fijada (CON-019)" as PG
  }
  node "Windows Server C (STK-003, ya funcionando)" as IDSRV {
    component "Keycloak <<externo al proyecto>> (CON-020)" as KC #FDEBD0
    component "Active Directory <<externo al proyecto>> (CON-001)" as AD #FDEBD0
  }
}

WS -- INTRANET : red corporativa
RAZOR .. PORTAL : POST del fichaje
APPSRV -- DBSRV : conexión interna
PORTAL -- PG : fichajes, noticias,\ncategorías (tabla de 2 columnas), auditoría
APPSRV -- IDSRV : OIDC (CON-020) y LDAP (CON-001)

note bottom of PG
  Backup por la práctica existente de STK-003
  (CON-031): sin diseño de backup en el proyecto.
end note

note bottom of IDSRV
  Keycloak y AD: NO se despliegan ni se aprovisionan
  en este proyecto; el desarrollo prueba contra
  sustitutos (CON-027).
end note

note as N_CI
  CI del proveedor SCM (CON-022): corre build y tests,
  nunca despliega ni guarda datos o credenciales
  de producción. Despliega Infraestructura (CON-028).
end note
note bottom of INTRANET : N_CI
@enduml
```

Lectura de la Vista: el portal despliega en el nodo Windows A del parque interno como única aplicación .NET 10 — los cuatro subsistemas (COMP-002..COMP-007) y los dos mecanismos (COMP-005, COMP-006) en un mismo runtime, siguiendo ADR-001 —, con PostgreSQL 18 en el nodo B, topología de **dos servidores separados (portal y base de datos)** adoptada y confirmada por el stakeholder (ADR-005; su respuesta literal: «Dos servidores separados (portal y base de datos). Así lo ha configurado Infra»). Keycloak y AD corren en el nodo C y quedan fuera del despliegue del proyecto (CON-020, CON-001, CON-021): el portal solo configura cliente OIDC y cuenta LDAP, con valores reales que Infraestructura pone en el despliegue (CON-027). Despliegue, monitorización y parcheo en producción son de Infraestructura (CON-028); el backup de la instancia lo cubre su práctica existente (CON-031).

[OMITTED: Deployment Model — trigger no disparado: la topología es un nodo de aplicación + un nodo de base de datos + un nodo de identidad ajeno al proyecto, sin escenarios multi-entorno no triviales; la Vista de Despliegue de este SAD la cubre de forma completa (re-evaluado en It-2, sigue sin dispararse)]
## Implementation View
Repositorio único con el portal: una solución .NET 10 cuyo mapeo sigue la re-partición por eje de cambio (SAD#F1) — un proyecto por subsistema COMP-002 a COMP-007, con COMP-005 y COMP-006 como mecanismos transversales del mismo runtime (ADR-001: despliegue como un único artefacto; la estructura fina de paquetes la fija el Diseñador en Elaboration). Las pruebas corren contra los sustitutos declarados — emisor OIDC de prueba y directorio LDAP de prueba con entradas con el puesto o la extensión vacíos (CON-027). La build y los tests corren en la CI alojada del proveedor SCM (CON-022): nunca despliega, nunca guarda datos o credenciales de producción.

```plantuml
@startuml Portal_SAD_Implementation_IT2
title Vista de Implementación — repositorio único, un proyecto por subsistema (Inception IT-2)
skinparam shadowing false
left to right direction

folder "Repositorio SCM — branch main (CON-022)" as REPO {
  folder "src/" as SRC {
    artifact "Portal.Web (Razor Pages)\nCapa de Presentación: pantallas 12 UC\n+ script de fichaje (FR-013)" as WEB
    artifact "Portal.Jornada (COMP-002)\nRegistro de Jornada" as JOR
    artifact "Portal.Noticias (COMP-003)\nCiclo de Vida de Noticias" as NOT
    artifact "Portal.Directorio (COMP-004)\nLectura de Directorio — solo lectura" as DIR
    artifact "Portal.Categorias (COMP-007)\nCategoría del Trabajador" as CAT
    artifact "Portal.Identidad (COMP-005)\nmecanismo transversal" as IDE
    artifact "Portal.Auditoria (COMP-006)\nmecanismo transversal" as AUD
  }
  folder "tests/" as TESTS {
    artifact "Pruebas contra sustitutos OIDC\ny LDAP (CON-027)" as TST
  }
  file "docs/CONTRIBUTING.md\ncontrato de ramas y convenciones (config-as-code)" as CONTRIB
}

cloud "CI del proveedor SCM (CON-022)" as CI
CI --> REPO : build + tests
CI ..> CONTRIB : nunca despliega,\nnunca guarda datos o credenciales de producción
@enduml
```

El mapeo runtime sigue la Vista Lógica: Portal.Web consume los contratos REST de los cuatro subsistemas; Portal.Identidad y Portal.Auditoría los sirven a todos; ninguna referencia de clase cruzada entre proyectos de subsistemas — solo por interfaz. Este esbozo se refina en Elaboration junto con los paquetes del Design Model.
## Data View
Cuatro familias de datos, todas en PostgreSQL 18 (CON-019), sin migración de datos (CON-029):

1. **Fichajes y su régimen de correcciones** (COMP-002) — un par por empleado y fecha natural como máximo (CON-007); el original de una corrección/inserto nunca se sobrescribe ni se borra (CON-008); marcas en UTC (CON-015); clave de idempotencia única para el reintento del POST (FR-013).
2. **Noticias** (COMP-003) — ciclo publicar/editar/despublicar/destacar; jamás se borra una noticia (FR-009); invariante de una sola destacada impuesta en la transacción (CON-009).
3. **Categoría del trabajador** (COMP-007) — la excepción del patrón: la única escritura del portal sobre una persona, en una tabla local de dos columnas (id de usuario de AD → categoría, CON-012); lista cerrada de cuatro valores (CON-010); sin categoría, blanco — sin valor por defecto (CON-011).
4. **Rastro de auditoría** (COMP-006) — el rastro del ciclo de vida de noticias y de las otras escrituras de gestión se escribe por la entrada uniforme de COMP-006; NFR-003 lista lo que se rastrea y la lista es la cerrada del stakeholder: publicación, edición y despublicación de noticias (FR-007, FR-008, FR-009), cambio de categoría de trabajador (FR-012) y corrección/inserto de fichaje — solo este último con valor anterior y motivo (CON-008). **Destacar una noticia y quitarle el destacado NO se auditan** — el stakeholder declinó explícitamente esa auditoría (decisión registrada en la revisión LCO; corrige el arrastre de Supplementary Specification#F1 sobre este artefacto). Se escribe en la misma transacción de la operación para cumplimiento y se lee directamente de la base de datos: sin pantalla de consulta en el portal (NFR-003).

Los seis campos del directorio no viven en la base de datos: se leen de AD por LDAP a través de la interfaz de COMP-005 y son de solo lectura (CON-001, CON-012) — no hay nada que auditar ahí (NFR-003). El esquema físico (tablas, índices, unicidad de idempotencia) lo fija el Diseñador de Base de Datos en el Design Model de Elaboration [el trigger del artefacto Data Model no se dispara: el dato queda inline en el Design Model según DC §5.2].
## Size and Performance

Escala declarada: 200 empleados en 3 oficinas, pico esperado en los cambios de jornada. Objetivos declarados únicamente: carga de página menor de 3 s medida como la vive el empleado, incluido el script de la página de fichaje (NFR-001); respuesta del fichaje menor de 1 s (NFR-001); búsqueda en directorio bajo 10 s (AC-003). Sin objetivos de throughput declarados no se fabrican otros. La página es Razor server-side con script mínimo por página (CON-018): la vía natural para el umbral de 3 s; la verificación empírica corresponde a la cobertura de Test de Elaboration.

## Quality
| Atributo | Táctica arquitectónica en este esbozo | Refinamiento |
|---|---|---|
| Disponibilidad (NFR-002) | L-V 7:00-19:00, tolerancia a fallos dentro de la red: topología de 2 nodos gestionados + identidad operada, operación y parcheo de Infraestructura (CON-003, CON-028), backups confirmados (CON-031); no 24/7 | análisis de fallos y de concurrencia en la Vista de Proceso de Elaboration |
| Auditabilidad (NFR-003) | COMP-006 único punto de escritura del rastro, en la misma transacción de la operación | detalle de tablas en Design Model / Data View |
| Seguridad | autenticación OIDC delegada en Keycloak (CON-020); dos niveles por grupos de AD evaluados en servidor (CON-026); credenciales solo en configuración (CON-027); exposición solo intranet (CON-024) | contratos API detallados en Elaboration |
| Usabilidad | la capa visual la fija el diseño a medida obligatorio (CON-030) — la arquitectura lo preserva sin decisiones de UI | implementación fiel en Construction |
| Soportabilidad | parche flotante de PostgreSQL 18 (CON-019); pruebas contra sustitutos (CON-027); lectura directa de auditoría sin herramientas nuevas (NFR-003) | operación por Infraestructura (CON-028) |

### Anexo del plan de pruebas de concepto (PoC) — Inception

El artefacto Architectural Proof-of-Concept no se produce en Inception: su disparador es de Elaboration y se re-evalúa cada iteración (re-consultado en It-2: `fired=false`; se emite [OMITTED]). Este anexo fija ya el alcance y el criterio de éxito de cada PoC candidato para que Elaboration ejecute o declare OMITTED de forma fundada:

```plantuml
@startuml Portal_SAD_PoC_Plan_IT2
title Plan de PoC — alcance, criterio de éxito y secuencia por riesgo (Inception IT-2)
skinparam shadowing false
left to right direction

rect #E8F6F3 {
  card "PoC-1 · R003 (primera prioridad)" as POC1 {
    card "Flujo A1 de UC-001 en navegadores reales:\nChrome y Edge con la red cortada" as P1A
    card "Script de página: localStorage +\nidempotencia + reintento ≤5 min (FR-013)\nServidor: acepta marca del cliente,\nrechaza duplicado" as P1B
    card "Criterio = AC-005: el fichaje con la red caída\nhasta 5 min no se pierde, registra la hora exacta\nde la pulsación y sin duplicados — demostrado\nen Chrome Y en Edge" as P1C
  }
}

rect #FEF9E7 {
  card "PoC-2 · R001 (comparte sustitutos)" as POC2 {
    card "Lectura del directorio de prueba (CON-027)\nen la interfaz de COMP-005, consumida por COMP-004" as P2A
    card "Entradas con puesto o extensión vacíos,\nde las tres oficinas" as P2B
    card "Criterio: directorio muestra huecos en blanco\nsin valor inventado (CON-011, CON-013), búsqueda\noperativa bajo 10 s (AC-003), fila de exportación\nconforme a CON-006 con EmployeeId = sAMAccountName\n(CON-004)" as P2C
  }
}

card "R002 — adopción: mitigación de personas\n(campaña de STK-001). Sin PoC." as R2 #F4ECF7
card "R004 — línea base BG-001: medición transferida\na STK-001. Sin PoC." as R4 #F4ECF7
card "R005 — cola humana de validación: riesgo de\nproceso aceptado (CON-032); remedio otra iteración.\nSin PoC." as R5 #F4ECF7

POC1 -[hidden]-> POC2
POC2 -[hidden]-> R2

note bottom of POC2
  Secuencia: PoC-1 precede a PoC-2 — el fichaje es el UC ancla
  y protege el único dato que el portal no puede perder.
  Ambos comparten los sustitutos declarados (CON-027) y no
  despliegan Keycloak ni AD reales (los reales los valida
  Infraestructura con RRHH, trabajo fuera del plan del equipo).
end note
@enduml
```

| Riesgo (Risk List) | ¿PoC en Elaboration? | Alcance | Criterio de éxito (medible) | Disparador |
|---|---|---|---|---|
| R003 — mecanismo de reintento del fichaje sin ensayo real | Sí — primera prioridad | Flujo A1 de UC-001 en los navegadores objetivo reales (Chrome y Edge actuales, CON-025) con la red realmente cortada: script de página con localStorage, clave de idempotencia y reintento del POST hasta 5 min; servidor que acepta la marca de tiempo del cliente y rechaza el duplicado (FR-013) | AC-005: el fichaje hecho con la red caída hasta 5 minutos no se pierde, se registra con la hora exacta de la pulsación y sin duplicados — demostrado en Chrome y en Edge | Riesgo del equipo con estrategia Evitar (dueño Test Designer / Test Manager); el Risk List ya nombra la PoC arquitectónica como primer banco de ensayo si su trigger salta |
| R001 — atributos LDAP (puesto, extensión) inconsistentes en las 3 oficinas | Sí | Lectura del directorio de prueba CON-027 a través de la interfaz de COMP-005, consumida por COMP-004, con entradas con puesto o extensión vacíos y entradas de las tres oficinas; pantalla del directorio y fila de exportación construidas sobre lo obtenido | El directorio muestra huecos en blanco, sin valor inventado (CON-011, CON-013), la búsqueda sigue operando bajo 10 s (AC-003) y la columna WorkerCategory se exporta conforme CON-006 con EmployeeId = sAMAccountName (CON-004) | R001 es propio del Software Architect; el Risk List ya fija la PoC como candidato natural en cuanto el disparador §5.2 salte (re-evaluación por iteración) |
| R002 — adopción del fichaje digital | No | Dominio de personas y comunicación: la mitigación es la campaña de STK-001, no un comportamiento técnico | No aplica — sin comportamiento técnico que validar empíricamente | — |
| R004 — línea base de BG-001 sin dueño de medición | No | Medición operativa transferida a STK-001 por la Risk List; sin riesgo técnico subyacente | No aplica | — |
| R005 — cola humana de validación y revisión de hito | No | De calendario del proceso, aceptada por CON-032; el remedio declarado es otra iteración | No aplica | — |

Presupuesto y secuencia: el PoC de R003 precede al de R001 — el fichaje es el UC ancla y su flujo A1 protege el único dato que el portal no puede perder; ambos comparten los sustitutos declarados por CON-027 y no despliegan Keycloak ni AD reales (los reales los valida Infraestructura con RRHH antes del cierre de Elaboration, trabajo fuera del plan del equipo).

## Traceability
| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| COMP-002 | UC-001, UC-002, UC-003, UC-004, UC-005 (Realizes); FR-013, NFR-001 (Derives) | Realizes / Derives | COMP-005, COMP-006, COMP-007 (DependsOn) |
| COMP-003 | UC-006, UC-007, UC-008, UC-009, UC-010 | Realizes | COMP-005, COMP-006 (DependsOn) |
| COMP-004 | UC-011 | Realizes | COMP-005, COMP-006, COMP-007 (DependsOn) |
| COMP-005 | CON-001 (Derives) | Derives | — |
| COMP-006 | NFR-003 | Derives | — |
| COMP-007 | UC-012 | Realizes | COMP-005, COMP-006 (DependsOn) |
