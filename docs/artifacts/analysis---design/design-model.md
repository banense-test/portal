## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Línea base de diseño consolidada (Elaboration It-1, Designer): Domain Model (5 entidades CLS-019..023), 5 realizaciones por secuencia (UC-001, UC-004, UC-005, UC-011, UC-010), 4 paquetes del núcleo con firmas completas (CLS-001..CLS-018), 7 contratos INT con pre/postcondiciones, máquina de estados de la entidad CLS-021 NewsArticle, Persistent Data Classes con puntos de prueba; secciones UI del User-Interface Designer preservadas verbatim en la pasada de consolidación; tabla Traceability casada arista a arista con el grafo medido |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |

## Design Overview

Modelo de diseño único para el portal: un runtime .NET 10 monolítico modular (ADR-001) cuya organización por subsistemas la fija el Software Architecture Document — COMP-002 «Registro de Jornada», COMP-003 «Ciclo de Vida de Noticias», COMP-004 «Lectura de Directorio», COMP-007 «Categoría del Trabajador», con COMP-005 «Integración de Identidad» y COMP-006 «Registro de Auditoría» como mecanismos transversales. Este modelo de diseño NO re-decide nada de eso: refina. Las decisiones que hereda tal cual:

- **Límites por interfaz:** ninguna dependencia de clase a clase cruza subsistema (Vista Lógica del SAD). Los contratos finos llevan la numeración INT-001..INT-007 fija en la sección Interface Contracts.
- **Formas de mecanismo (ADR-007):** contexto de identidad autenticada, lectura LDAP de solo lectura, entrada uniforme del rastro y API por subsistema — los sustitutos OIDC y LDAP de CON-027 se sitúan tras esas interfaces.
- **Marca del cliente (ADR-008, CON-015):** la conversión Europe/Madrid → UTC ocurre en la frontera REST de cada biblioteca de subsistema; ni la presentación ni la base de datos convierten.
- **Capa de Presentación** (CON-018, CON-030): empaquetado de las páginas Razor — las secciones UI de este documento son del User-Interface Designer y se preservan íntegras.
- **Auditoría en la misma transacción** (ADR-003, NFR-003) con **rastro de alcance cerrado** — destacar y quitar el destacado NO se auditan (decisión del stakeholder).

Las clases del núcleo con sus firmas, las realizaciones de los casos de uso arquitectónicamente significativos y los contratos de interfaz viven en sus secciones propias; la sección Design Packages and Classes aloja tanto las once clases UI (ACL-001..ACL-011, sección del User-Interface Designer) como los paquetes del núcleo (CLS-001..CLS-018). Diagrama-dominante: cada sección abre con su diagrama y la prosa cubre solo lo que el diagrama no expresa.

## Domain Model
Entidades del dominio, una por familia de datos de la Vista de Datos del Software Architecture Document (TBL-001..TBL-005 como forma): las invariantes declaradas viven en estas clases y el núcleo las impone en el servidor. Numeradas en la familia CLS del Designer (CLS-019..CLS-023) — la banda ACL pertenece al User-Interface Designer.

```plantuml
@startuml Portal_DM_DomainModel
title Diagrama de dominio — entidades (CLS-019..CLS-023) por subsistema, con invariantes en el dato
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
top to bottom direction

package "COMP-002 Registro de Jornada" #DAE8FC {
  class "CLS-019 ClockingRecord" as E19 <<entity>> {
    idFichaje : long
    sAMAccountName : string
    endpoint : ClockEndpointKind
    stampUtc : DateTimeOffset
    naturalDate : DateOnly
    idempotencyKey : string
  }
  class "CLS-020 CorrectionRecord" as E20 <<entity>> {
    idCorreccion : long
    idFichajeOriginal : long
    valorAnterior : string
    motivo : string
    author : string
    stampUtc : DateTimeOffset
  }
}

package "COMP-003 Ciclo de Vida de Noticias" #D5E8D4 {
  class "CLS-021 NewsArticle" as E21 <<entity>> {
    idNoticia : long
    title : string
    body : string
    publishDate : DateOnly
    category : NewsCategoryKind
    state : NewsArticleState
    featured : bool
  }
}

package "COMP-007 Categoria del Trabajador" #E1D5E7 {
  class "CLS-022 WorkerCategory" as E22 <<entity>> {
    adUserId : string
    category : WorkerCategoryKind nullable
  }
}

package "COMP-006 Registro de Auditoria" #FDEBD0 {
  class "CLS-023 AuditTrailEntry" as E23 <<entity>> {
    idRastro : long
    auditOperation : AuditOperationKind
    entityName : string
    entityId : string
    author : string
    stampUtc : DateTimeOffset
  }
}

E20 ..> E19 : conserva el fichaje original (CON-008)

note bottom of E19
  Un par nunca cruza la medianoche (CON-007): el par
  pertenece a una unica fecha natural y hay como maximo
  un par por empleado y dia. idempotencyKey UNICA (FR-013):
  el POST repetido recibe LA MISMA confirmacion, sin segundo
  registro. Marcas guardadas en UTC, mostradas en Europe/Madrid
  (CON-015, CON-014).
end note

note bottom of E20
  Solo RRHH corrige o inserta (CON-008). valorAnterior y
  motivo solo viven aqui: la lista cerrada de NFR-003 no
  pide mas. El original nunca se sobrescribe en su sitio
  ni se borra (CON-008).
end note

note bottom of E21
  Despublicar oculta y nunca borra (FR-009): el rastro
  queda intacto. Invariante global: como maximo UNA destacada
  en cada momento (CON-009), impuesta en la transaccion,
  venga de donde venga el cambio. Destacar nunca es automatico.
end note

note bottom of E22
  Dos columnas y nada mas (CON-012): enlace id de usuario
  de AD hacia categoria. Lista cerrada de exactamente cuatro
  valores: Full-time, Part-time, Contractor, Intern (CON-010).
  Sin categoria = NULL, sin valor por defecto inventado (CON-011).
end note

note bottom of E23
  Alcance = lista cerrada de NFR-003: publicar, editar y
  despublicar noticias, cambiar la categoria del trabajador,
  corregir/insertar fichaje (valor anterior y motivo solo en
  la correccion, que vive en CLS-020). Destacar y quitar el
  destacado NO se auditan: decision del stakeholder. Se lee
  directamente de la base: sin pantalla en el portal (NFR-003).
end note
@enduml
```

| Entidad | Subsistema (SAD) | Invariantes que portan | Forma en la Vista de Datos |
|---|---|---|---|
| CLS-019 ClockingRecord | COMP-002 | CON-007, FR-013, CON-015 | TBL-001 Fichajes |
| CLS-020 CorrectionRecord | COMP-002 | CON-008, NFR-003 | TBL-002 Rastro de correcciones |
| CLS-021 NewsArticle | COMP-003 | FR-009, CON-009 | TBL-003 Noticias |
| CLS-022 WorkerCategory | COMP-007 | CON-010, CON-011, CON-012 | TBL-004 CategoriaTrabajador |
| CLS-023 AuditTrailEntry | COMP-006 | NFR-003 | TBL-005 RastroAuditoria |

Los seis campos del directorio NO son entidades del portal: vienen de AD por LDAP a través de la interfaz de COMP-005 (CON-001, CON-012) — no hay nada que auditar ahí y ninguna copia local (R001 queda confinada a esa superficie). La auditoría del destacado no existe (NFR-003, decisión del stakeholder): no se modela campo ni operación para ella.

## Use-Case Realizations
Realizaciones por secuencia de los casos de uso arquitectónicamente significativos: la traducción del flujo del caso de uso en una colaboración de objetos de diseño — carriles de la capa de presentación (ACL del User-Interface Designer), clases del núcleo por subsistema (CLS-001..CLS-018) e interfaces en los límites (INT-001..INT-007). Responsabilidades según GRASP: Controller en el ApiController, Information Expert en el Service, persistencia tras el Repositorio. Invariantes impuestas en el servidor, nunca como convención de pantalla.

### UC-001 — Fichar entrada o salida (FR-001, FR-013)

Realización por colaboración con tres carriles: el script de página (ACL-003), COMP-002 en el servidor y el contexto de identidad (COMP-005, por INT-001). Flujo principal y flujo A1 en una sola secuencia — el único comportamiento distribuido del sistema (R003):

```plantuml
@startuml UC001_Realization
title Realización de UC-001 — fichar entrada o salida: flujo principal (FR-001) y flujo A1 de reintento (FR-013, AC-005)
skinparam shadowing false
actor "Empleado\n(STK-004)" as EMP
participant "ACL-001/ACL-002\nHomeView / ClockingWidgetController" as W
participant "ACL-003\nClockPageScript" as SCR
participant "INT-005 «API de Jornada»\nCLS-001 FichajesApiController" as API
participant "CLS-002 FichajeService —\nInformation Expert del régimen del par" as SVC
participant "INT-001 «Contexto de identidad»\n(COMP-005, CON-020/CON-026)" as ID
participant "CLS-006\nRepositorioFichajes" as REP
participant "CLS-019 ClockingRecord" as ENT
database "PostgreSQL 18 — TBL-001" as PG

== Flujo principal — red corporativa operativa ==
EMP -> W : pulsa el botón único del widget (FR-001, CON-030)
W -> SCR : onClick de la acción activa
SCR -> SCR : marcaCliente = hora exacta de la pulsación;\nnueva clave de idempotencia (FR-013)
SCR -> API : POST /api/clockings { marcaCliente, claveIdempotencia } (CON-018)
activate API
API -> ID : ObtenerSesion() — identidad de la sesión autenticada (CON-020)
ID --> API : sAMAccountName del empleado
API -> SVC : Registrar(marcaCliente, claveIdempotencia, sAMAccountName)
activate SVC
SVC -> SVC : marcaUtc = Europe/Madrid → UTC en la frontera REST (ADR-008, CON-015)
SVC -> REP : ObtenerPorClaveIdempotencia(clave)
alt clave ya registrada — POST duplicado (FR-013)
  REP --> SVC : confirmación previa
  SVC --> API : LA MISMA confirmación — deduplicación como ÉXITO con resultado conocido
else clave nueva
  SVC -> REP : ObtenerJornadaAbierta(sAMAccountName, hoy)
  REP --> SVC : par abierto o ninguno (CON-007)
  SVC -> SVC : extremo = entrada si no hay par abierto, salida en otro caso;\nun par nunca cruza la medianoche (CON-007); máximo un par por empleado y día (CON-007)
  SVC -> ENT : nuevo CLS-019 ClockingRecord { marca_utc, fecha_natural, extremo, clave única, sAMAccountName }
  SVC -> REP : Insertar(ENT)
  REP -> PG : INSERT
  SVC --> API : Confirmación { extremo, hora mostrada en Europe/Madrid }
end
deactivate SVC
API --> SCR : 200 { confirmación } — NFR-001 < 1 s
deactivate API
SCR --> EMP : confirmación con LA HORA PULSADA — «Clock-in recorded today at 08:02» (CON-030, FR-013)

== Flujo A1 — red corporativa caída (FR-013, AC-005, R003) ==
EMP -> SCR : pulsa el botón con la red caída — la página sigue usable
SCR -> SCR : guarda en localStorage { marcaCliente, claveIdempotencia, extremo }\n— ÚNICO estado de cliente del portal; sin PWA ni service worker (CON-018)
loop reintento del POST hasta agotar la ventana de 5 minutos (FR-013)
  SCR -> API : POST { LA MISMA marcaCliente, LA MISMA claveIdempotencia }
  alt sin red todavía
    API -x SCR : fallo de red — reintento temporizado dentro de la ventana
  else el POST aterriza (registro original)
    API -> SCR : confirmación con la marca del cliente — se registra UNA vez
    SCR -> SCR : borra la entrada del buffer
  else el POST aterriza (duplicado — reintento ya procesado)
    API -> SCR : LA MISMA confirmación — ni error ni segundo registro (FR-013)
    SCR -> SCR : borra la entrada del buffer
  end
end
note over SCR
  Ventana agotada tras 5 minutos: el buffer se retira y el empleado
  COMUNICA el fichaje a RRHH (FR-013 hacia FR-005: UC-005 lo inserta
  con valor anterior y motivo, CON-008).
end note
note over API, ID
  UC-001 NO escribe rastro de auditoría: el fichaje del empleado está fuera
  de la lista cerrada de NFR-003. La deduplicación no consulta LDAP: la
  identidad ya vive en la sesión — camino corto para el umbral de NFR-001.
end note
@enduml
```

Lo que el diagrama no expresa — **responsabilidades (GRASP):** ACL-003 posee el único estado de cliente del portal (buffer localStorage, FR-013, CON-018); CLS-001 es el Controller del sistema para UC-001..UC-005; CLS-002 es el Information Expert del régimen del par (CON-007) y hace la conversión Europe/Madrid → UTC en la frontera (ADR-008, CON-015). **Invariantes en el servidor:** clave de idempotencia única con deduplicación como éxito (FR-013); par de un solo día natural, máximo un par por empleado y día (CON-007). **Fuera de alcance por diseño:** sin rastro para UC-001 (NFR-003); la deduplicación no consulta LDAP (CON-020) — camino corto para NFR-001.

### UC-004 — Exportar informe mensual CSV (FR-004)

Realización por colaboración: ACL-009, COMP-002 como servidor (CLS-001 + CLS-003), COMP-005 por INT-002 (FullName, CON-004) y COMP-007 por INT-004 (columna WorkerCategory, CON-011):

```plantuml
@startuml UC004_Realization
title Realización de UC-004 — exportar informe mensual CSV: contrato exacto (CON-004, CON-005, CON-006, CON-007)
skinparam shadowing false
actor "Personal de RRHH\n(STK-001, grupo HR de AD)" as RRH
participant "ACL-009\nClockingReportController" as REP
participant "INT-005 «API de Jornada»\nCLS-001 FichajesApiController" as API
participant "CLS-003 ExpCsvService —\nInformation Expert del formato" as CSV
participant "INT-002 «Lectura LDAP»\n(COMP-005, solo lectura)" as LDAP
participant "INT-004 «Categoría del Trabajador»\nCLS-009 ServicioCategorias (COMP-007)" as CAT
participant "CLS-006\nRepositorioFichajes" as FIC
database "PostgreSQL 18 — TBL-001/TBL-002" as PG

RRH -> REP : acción «Export CSV» — mes natural YYYY-MM (CON-006)
REP -> API : GET /api/clockings/export?month=YYYY-MM
activate API
API -> ID : IsGrupoHR() — guarda de gestión en servidor (CON-026)
alt no es miembro del grupo HR
  API --> REP : 403 (CON-026)
else miembro del grupo HR
  API -> CSV : Exportar(mes, autorSesion)
  activate CSV
  CSV -> FIC : LeerMesConCorrecciones(mes)
  FIC -> PG : SELECT agrupado por empleado y fecha_natural (CON-007)
  CSV -> LDAP : GetFullName(sAMAccountName) por empleado (CON-004)
  LDAP --> CSV : FullName (CON-012: solo lectura, hueco posible — R001)
  CSV -> CAT : GetCategorias(sAMAccountNames)
  CAT --> CSV : valor de la lista cerrada o SIN CATEGORÍA (CON-010, CON-011)
  CSV -> CSV : compone filas — UNA por empleado y día natural con al menos un fichaje (CON-007):\n EmployeeId = sAMAccountName tal cual (CON-004, sin tabla de correspondencia)\n FullName de AD; WorkerCategory o vacío sin valor inventado (CON-011)\n Date en ISO 8601; ClockIn/ClockOut en HH:mm de 24 h, Europe/Madrid (CON-006)\n HoursWorked con dos decimales DESDE las marcas registradas (CON-006)\n Corrected = Y si hubo corrección o inserto ese día, N en otro caso (CON-006)
  alt día sin fichaje de salida
    CSV -> CSV : ClockOut y HoursWorked VACÍOS — un 0 afirmaría que no trabajó (CON-005);\nla fila se exporta igualmente (CON-005)
  end
  CSV --> API : CsvStream UTF-8 — columnas y orden fijos (CON-006)
  deactivate CSV
  API --> REP : 200 file/csv
end
deactivate API
REP --> RRH : descarga — la resolución manual de días incompletos es de RRHH, fuera del portal (CON-005)

note over CSV
  El EmployeeId es el sAMAccountName del empleado en su fichaje, no el de
  la sesión de RRHH (CON-004). La exportación es una LECTURA: no escribe
  rastro — la lista cerrada de NFR-003 no la incluye. Bajo demanda de RRHH.
end note
@enduml
```

Lo que el diagrama no expresa: UC-004 acumula las reglas volátiles CON-004..CON-007 — todas impuestas en CLS-003 (Information Expert del formato), nunca como convención de pantalla. La exportación es una lectura pura (sin rastro) y su corrección es comprobable con datos de regla fija contra el sustituto LDAP de CON-027, incluidas sus entradas con puesto o extensión vacíos — la superficie de R001.

### UC-005 — Corregir o insertar un fichaje (FR-005, CON-008, NFR-003)

Realización por colaboración: ACL-010 (foco de corrección sancionado), COMP-002 como servidor, COMP-005 por INT-001 (autorización) y COMP-006 por INT-003 (rastro en la misma transacción, ADR-003):

```plantuml
@startuml UC005_Realization
title Realización de UC-005 — corregir o insertar un fichaje: original conservado y rastro en la MISMA transacción (CON-008, NFR-003, ADR-003)
skinparam shadowing false
actor "Personal de RRHH\n(STK-001, grupo HR de AD)" as RRH
participant "ACL-010\nCorrectionFormView\n(pantalla derivada 4 sancionada)" as UI
participant "INT-005 «API de Jornada»\nCLS-001 FichajesApiController" as API
participant "CLS-002 FichajeService —\nInformation Expert del régimen de correcciones" as SVC
participant "INT-001 «Contexto de identidad»\n(COMP-005)" as ID
participant "INT-003 «Entrada uniforme del rastro»\nCLS-013 AuditoriaService (COMP-006)" as AUD
participant "CLS-020 CorrectionRecord" as COR
participant "CLS-019 ClockingRecord" as ENT
database "PostgreSQL 18 — TBL-001 + TBL-002 + TBL-005" as PG

RRH -> UI : abre el foco desde Clocking report (CREP→CFORM)
UI -> API : GET /api/clockings/{empleado}/{fecha} — estado para el valor anterior
UI --> RRH : valor anterior de solo lectura + motivo en texto libre exigido (CON-008)

alt inserto por fichaje perdido del empleado
  RRH -> UI : inserta ambos extremos del par en UNA operación
else corrección de hora errónea
  RRH -> UI : corrige la hora — el original visible de solo lectura
end

UI -> API : POST /api/clockings/corrections { empleado, fechaNatural,\nextremos, valorAnterior?, motivo exigido }
activate API
API -> ID : IsGrupoHR() — SOLO RRHH corrige o inserta (CON-008, CON-026)
alt no es miembro del grupo HR
  API --> UI : 403 — sin autoservicio de correcciones (CON-008)
else miembro del grupo HR
  API -> SVC : CorregirOInsertar(comando, autorSesion)
  activate SVC
  SVC -> REP : CargarPar(empleado, fechaNatural) — el ORIGINAL se lee, nunca se sobrescribe (CON-008)
  SVC -> SVC : validación: el par pertenece a UN solo día natural, ningún\nextremo cruza la medianoche (CON-007); el inserto en el borde del día\nproduce un par nuevo de una única fecha natural (CON-006)
  SVC -> COR : nuevo CLS-020 CorrectionRecord { idFichajeOriginal, valorAnterior, motivo, autor, marcaUtc }
  SVC -> ENT : nuevo CLS-019 ClockingRecord corregido/insertado
  SVC -> PG : BEGIN
  SVC -> REP : Insertar(ENT) + InsertarCorreccion(COR) — original NO sobrescrito ni borrado (CON-008)
  SVC -> AUD : Record(entradaRastro) — rastro EN LA MISMA TRANSACCIÓN (ADR-003)
  activate AUD
  AUD -> PG : INSERT TBL-005 { corregir_o_insertar_fichaje, autor, marca_utc } —\nvalor anterior y motivo SOLO aquí (NFR-003, CON-008)
  AUD --> SVC : rastro asentado
  deactivate AUD
  SVC -> PG : COMMIT — si la operación cae, el rastro no queda huérfano;\nsi el rastro cae, la operación no queda sin él (invariante ADR-003)
  SVC --> API : Confirmación
  deactivate SVC
  API --> UI : 200
end
deactivate API
UI --> RRH : confirmación visible; el original solo vive en el rastro (CON-008)

note over COR
  valorAnterior y motivo nacen aquí: la lista cerrada de NFR-003 los exige
  SOLO en la corrección/inserto de fichaje. CLS-023 AuditTrailEntry lleva
  la entrada uniforme (quién, cuándo, operación); CLS-020 (CON-008).
end note
note over SVC, AUD
  Aquí termina la ventana agotada del flujo A1 de UC-001: el empleado
  comunica el fichaje y RRHH lo inserta con valor anterior y motivo.
end note
@enduml
```

Lo que el diagrama no expresa: los tres flujos — corrección, inserto de la salida perdida, inserto completo del par — comparten la única transacción de dato y rastro; el foco de captura es la pantalla derivada 4 sancionada por el stakeholder. Solo RRHH pasa la guarda (CON-008). CLS-002 valida CON-007 antes de escribir.

### UC-011 — Buscar empleados en el directorio (FR-011, AC-003, R001)

Realización por colaboración: ACL-007, COMP-004 como servidor (CLS-008 + CLS-007), COMP-005 por sus dos interfaces (INT-001 identidad, INT-002 lectura LDAP) y COMP-007 por INT-004 (columna de categoría):

```plantuml
@startuml UC011_Realization
title Realización de UC-011 — buscar empleados en el directorio: composición LDAP + categoría, huecos sin valor inventado (FR-011, AC-003, R001)
skinparam shadowing false
actor "Empleado\n(STK-004)" as EMP
participant "ACL-007\nDirectoryView" as UI
participant "INT-006 «API de Directorio»\nCLS-008 DirectorioController" as API
participant "CLS-007 DirectorioService —\nInformation Expert de la composición" as SVC
participant "INT-001 «Contexto de identidad»\n(COMP-005)" as ID
participant "INT-002 «Lectura LDAP»\n(COMP-005, solo lectura, CON-001/CON-012)" as LDAP
participant "Active Directory\n<<externo al proyecto>>\nsin modificar (CON-001)" as AD
participant "INT-004 «Categoría del Trabajador»\nCLS-009 ServicioCategorias (COMP-007)" as CAT
participant "ACL-011\nOfflineNoticeView (FR-013)" as OFF

EMP -> UI : busca por nombre, departamento u oficina (FR-011)
alt red corporativa operativa
  UI -> API : GET /api/directory?filter=...
  activate API
  API -> ID : ObtenerSesion() (CON-020)
  API -> SVC : Buscar(filtros)
  activate SVC
  SVC -> LDAP : BuscarEmpleados(filtros) — bind con cuenta de enlace y base DN en configuración (CON-027)
  activate LDAP
  LDAP -> AD : lectura de solo lectura — 6 atributos + sAMAccountName (CON-012, CON-004)
  AD --> LDAP : entradas con huecos declarados (puesto o extensión vacíos: R001, CON-027)
  LDAP --> SVC : resultados
  deactivate LDAP
  SVC -> CAT : GetCategorias(sAMAccountNames) — UNA lectura local (CON-012)
  CAT --> SVC : categorías o SIN CATEGORÍA (CON-010, CON-011)
  SVC -> SVC : composición por tarjeta: 6 campos de AD + WorkerCategory;\nhuecos → «—», sin valor por defecto inventado (CON-011, CON-013)
  SVC --> API : TarjetaDirectorio[]
  deactivate SVC
  API --> UI : 200 { tarjetas }
  deactivate API
  UI --> EMP : tarjetas; búsqueda < 10 s (AC-003); campos de AD solo lectura (CON-001, CON-012)
else red corporativa caída (FR-013)
  UI -> OFF : instancia el aviso — mensaje, SIN copia local (FR-013)
  OFF --> EMP : mensaje de «sin conexión»; nada se guarda en el navegador
end

note over SVC
  La superficie de R001 queda confinada a la lectura tras INT-002:
  la conducta con el hueco (guión, CON-011) la verifica el Test Designer
  contra el sustituto LDAP de CON-027 con las entradas vacías.
  Superficie SOLO LECTURA: el portal nunca escribe en AD (CON-001);
  la única escritura sobre una persona es la categoría (UC-012, COMP-007).
end note
@enduml
```

Lo que el diagrama no expresa: la composición es una lectura LDAP más una lectura local (tabla de dos columnas, CON-012) — el par de lecturas que sostiene el objetivo de AC-003 (< 10 s). CLS-007 nunca inventa un valor (CON-011, CON-013) y nunca escribe en AD (CON-001). El ramal sin conexión (FR-013) instancia ACL-011, que muestra el mensaje sin copiar nada a local.

### UC-010 — Destacar noticia (FR-010, CON-009) — patrón común de UC-007 a UC-010

Realización por colaboración: ACL-006, COMP-003 como servidor (CLS-011 + CLS-012), COMP-005 por INT-001 y COMP-006 por INT-003 (donde la lista cerrada de NFR-003 lo exige):

```plantuml
@startuml UC010_Realization
title Realización de UC-010 — destacar noticia: invariante global CON-009 impuesta en la transacción (patrón común de UC-007 a UC-010)
skinparam shadowing false
actor "Personal de RRHH\n(STK-001, grupo HR de AD)" as RRH
participant "ACL-006\nNewsAdminController" as UI
participant "INT-007 «API de Noticias»\nCLS-011 NoticiasController" as API
participant "CLS-012 NewsService —\nInformation Expert del ciclo de noticias" as SVC
participant "INT-001 «Contexto de identidad»\n(COMP-005)" as ID
participant "INT-003 «Entrada uniforme del rastro»\nCLS-013 AuditoriaService (COMP-006)" as AUD
participant "CLS-021 NewsArticle (entidad)" as ENT
database "PostgreSQL 18 — TBL-003 + TBL-005" as PG

RRH -> UI : acción «Featured» — destacar o quitar (FR-010, desde Publish news)
UI -> API : PUT /api/news/{id}/featured { destacada: true | false }
activate API
API -> ID : IsGrupoHR() — guarda en servidor (CON-026)
alt no es miembro del grupo HR
  API --> UI : 403 (CON-026)
else miembro del grupo HR
  API -> SVC : MarcarDestacada(id, destacada, autorSesion)
  activate SVC
  SVC -> ENT : carga la noticia (estado publicada: FR-009 nunca borra)
  alt destacar = true
    SVC -> PG : BEGIN — desmarca la anterior y marca esta (como máximo UNA, CON-009)
  else destacar = false — deja ninguna: el banner desaparece (FR-010)
    SVC -> PG : BEGIN — desmarcar esta
  end
  SVC -> PG : COMMIT — la invariante vive EN la transacción:\ncomo máximo UNA destacada, venga de donde venga el cambio (CON-009)
  SVC -> AUD : ¿Record(entradaRastro)?
  activate AUD
  AUD --> SVC : NO se registra rastro — lista cerrada de NFR-003, decisión del stakeholder
  deactivate AUD
  SVC --> API : Confirmación { destacada vigente }
  deactivate SVC
  API --> UI : 200
end
deactivate API
UI --> RRH : el listado muestra el cambio; el banner de Home (UC-006) lo refleja

note over ENT, PG
  El mismo esquema sirve a UC-007 (publicar), UC-008 (editar reabriendo el
  formulario — FR-008) y UC-009 (despublicar: oculta y nunca borra — FR-009),
  con dos diferencias: esas TRES operaciones SÍ escriben rastro (autor + marca
  de tiempo, NFR-003) y despublicar la destacada le quita el destacado (CON-009).
end note
@enduml
```

Lo que el diagrama no expresa: CLS-012 es el Information Expert del ciclo (CON-009 en servidor, FR-009 no-borrado); la auditoría de publicar/editar/despublicar usa la MISMA INT-003 en la misma transacción; despublicar la destacada le quita el destacado y ninguna otra asciende (CON-009).

## Design Packages and Classes

### Clases de UI (realización de la capa de presentación)

Once clases de análisis UI (ACL-001..ACL-011), cada una trazada al UC que realiza y al subsistema del Software Architecture Document que la aloja: la capa de Presentación es empaquetado (CON-018) y ningún límite de subsistema se cruza por referencia de clase a clase — solo por la interfaz REST del portal (CON-017), igual que en la Vista Lógica del SAD. El estado de cliente existe en un solo lugar: el script de página del fichaje ACL-003 ({localStorage, marca de la pulsación, clave de idempotencia, reintento de 5 minutos} — FR-013, CON-018); el resto de las vistas no guardan nada a local (FR-013: ni el directorio ni las noticias se copian). ACL-010 y ACL-011 realizan las pantallas derivadas sancionadas por el stakeholder tal como están modeladas. La capa visual la fija el diseño obligatorio (CON-030): estas clases definen estructura y conducta, no apariencia.

```plantuml
@startuml Portal_UI_Classes
title Clases UI (ACL) — vistas y controladores por UC, empaquetados por subsistema del SAD (COMP-002..COMP-007)
skinparam classAttributeIconSize 0
skinparam shadowing false

package "Capa de Presentación — Razor Pages, empaquetado (CON-018, CON-030)" {
  package "COMP-002 Registro de Jornada" #DAE8FC {
    class "HomeView" as ACL001 <<view>> {
      Widget de fichaje (CON-030)
      Banner de destacada (CON-030)
    }
    class "ClockingWidgetController" as ACL002 <<controller>> {
      Lee el estado de la jornada abierta o cerrada
      Muestra Clock In en acento y Clock Out en peligro
      Confirmación visible en menos de 1 s (NFR-001)
    }
    class "ClockPageScript" as ACL003 <<controller>> {
      Timestamp de la pulsación del cliente (FR-013)
      Idempotency key (FR-013)
      Retry hasta 5 min (AC-005)
      Sin service worker y sin SPA (CON-018)
    }
    class "ClockingHistoryView" as ACL004 <<view>> {
      Tabla del mes en curso (UC-002)
      Etiqueta In progress o Complete
    }
    class "ClockingReportController" as ACL009 <<controller>> {
      Fichajes de todos (UC-003)
      Export CSV con columnas exactas (CON-006)
      EmployeeId = sAMAccountName (CON-004)
      Fila del día sin salida exporta vacía (CON-005)
    }
    class "CorrectionFormView" as ACL010 <<view>> {
      Pantalla derivada 4 sancionada por el stakeholder
      Valor anterior de solo lectura (CON-008)
      Motivo en texto libre (NFR-003)
    }
  }
  package "COMP-003 Ciclo de Vida de Noticias" #D5E8D4 {
    class "NewsListView" as ACL005 <<view>> {
      Listado de más nueva a más antigua (FR-006)
      Chips de categoría del diseño (CON-030)
    }
    class "NewsAdminController" as ACL006 <<controller>> {
      Publicar editar despublicar destacar (UC-007 a UC-010)
      Como máximo una destacada (CON-009)
      Audita publicar editar despublicar (NFR-003)
    }
  }
  package "COMP-004 Lectura de Directorio — solo lectura" #FFF2CC {
    class "DirectoryView" as ACL007 <<view>> {
      Búsqueda por nombre departamento u oficina (FR-011)
      Seis campos LDAP de solo lectura (CON-012)
      Huecos mostrados como guion (CON-011, CON-13)
    }
    class "OfflineNoticeView" as ACL011 <<view>> {
      Pantallas derivadas 1 y 2 sancionadas
      Mensaje sin conexión (FR-013)
      Nada se copia a local (FR-013)
    }
  }
  package "COMP-007 Categoría del Trabajador" #E1D5E7 {
    class "CategoryAssignController" as ACL008 <<controller>> {
      Lista cerrada de cuatro valores (CON-010)
      Asignación audita quién y cuándo (NFR-003)
      Única escritura del portal (CON-012)
    }
  }
}

interface "REST del portal (CON-017)" as IREST

ACL002 ..> IREST : POST /api/clockings
ACL003 ..> ACL002 : encola la pulsación
ACL004 ..> IREST
ACL009 ..> IREST : consulta + exportación CSV
ACL005 ..> IREST
ACL006 ..> IREST : CRUD de noticias
ACL007 ..> IREST : directorio + categorías
ACL008 ..> IREST : worker-categories
ACL010 ..> IREST : corrección con valor y motivo

ACL001 ..> ACL005 : banner de la destacada
ACL009 ..> ACL010 : abre el foco (transición CREP a CFORM)
ACL005 ..> ACL011 : instancia si la red falla
ACL007 ..> ACL011 : instancia si la red falla

note bottom of ACL003
  El único estado de cliente del portal: el script de página del fichaje (FR-013)
  por CON-018 — el servidor acepta la marca del cliente y rechaza el POST
  repetido por idempotencia; una acción una cola una entidad.
end note
note bottom of ACL011
  Pantallas derivadas 1 y 2 (News sin conexión y Directory sin conexión):
  la conducta exigible de FR-013 según la sanción del stakeholder.
end note
note bottom of ACL010
  Pantalla derivada 4 (foco de corrección dentro de Clocking report),
  sancionada por el stakeholder: sin ella RRHH no puede ejecutar UC-005.
end note
@enduml
```

| Clase | Estereotipo | Subsistema (SAD) | UC que realiza | Fuente declarada |
|---|---|---|---|---|
| ACL-001 HomeView | `<<view>>` | capa (empaqueta) | Home de la topología | CON-030, UC-001, UC-006 |
| ACL-002 ClockingWidgetController | `<<controller>>` | COMP-002 | UC-001 (flujo principal) | FR-001, NFR-001 |
| ACL-003 ClockPageScript | `<<controller>>` | capa (script de página) | UC-001 flujo A1 | FR-013, CON-018, AC-005 |
| ACL-004 ClockingHistoryView | `<<view>>` | COMP-002 | UC-002 | FR-002 |
| ACL-005 NewsListView | `<<view>>` | COMP-003 | UC-006 | FR-006, CON-030 |
| ACL-006 NewsAdminController | `<<controller>>` | COMP-003 | UC-007 a UC-010 | FR-007..FR-010, CON-009, NFR-003 |
| ACL-007 DirectoryView | `<<view>>` | COMP-004 | UC-011 | FR-011, CON-011, CON-012, CON-013 |
| ACL-008 CategoryAssignController | `<<controller>>` | COMP-007 | UC-012 | FR-012, CON-010, NFR-003 |
| ACL-009 ClockingReportController | `<<controller>>` | COMP-002 | UC-003, UC-004 | FR-003, FR-004, CON-004..CON-007 |
| ACL-010 CorrectionFormView | `<<view>>` | COMP-002 | UC-005 (pantalla derivada 4) | FR-005, CON-008 |
| ACL-011 OfflineNoticeView | `<<view>>` | COMP-004 (instancia por NewsListView, COMP-003) | pantallas derivadas 1 y 2 | FR-013 |

Las pantallas derivadas quedan sancionadas por el stakeholder tal como están modeladas: (1) y (2) son el comportamiento exigible de FR-013, (3) es la ventana temporal que AC-005 verifica y ACL-003 la realiza, y (4) es el único punto en que CON-008 exige capturar valor anterior y motivo — sin una vista de captura, RRHH no puede ejecutar UC-005.

### Patrones de UI (User-Interface Designer)

Ocho patrones, cada uno extraído del documento CON-030 o de una decisión del stakeholder ya registrada:

1. **Un estado — un botón.** Widget de fichaje con un único botón conmutante: «Clock In» en acento con la jornada cerrada, «Clock Out» en peligro con la jornada abierta (CON-030). El usuario no elige entrada o salida: FR-001.
2. **Confirmación con la hora pulsada.** Toda confirmación muestra la hora exacta de la pulsación, nunca la de recepción (FR-013, AC-005; el literal del widget: «Clock-in recorded today at 08:02», CON-030). El POST aterrizado dentro de la ventana del reintento devuelve la misma confirmación con esa hora.
3. **Estados de red explícitos, sin copia local.** News sin conexión y Directory sin conexión muestran el mensaje y nada se copia a local (FR-013); el reintento vive solo en la página de fichaje (ACL-003, CON-018).
4. **Guard de rol por entrada de menú.** Cada transición de gestión lleva la guarda «grupo HR de AD» (CON-026); sin matriz de roles, sin pantalla de permisos.
5. **Invariante visible.** La destacada aparece solo en el banner (CON-030); si RRHH la quita, desaparece y nada asciende (CON-009, FR-010) — la invariante se lee en la pantalla y la impone el servidor.
6. **Solo lectura con guion.** Huecos de AD y ausencia de categoría se muestran como «—», sin valor por defecto (CON-011, CON-013, R001); los seis campos de AD no llevan formulario de edición (CON-001, CON-012).
7. **Una pantalla — un ciclo.** Publish news sostiene el ciclo UC-007..UC-010; la corrección abre su foco desde Clocking report; el rastro de auditoría nunca aparece en pantalla (NFR-003).
8. **Terminología declarada.** Clock In, Clock Out, Featured, Worker category, Export CSV (HR), chips All/General/HR/IT/Events, los cuatro valores de categoría (Full-time, Part-time, Contractor, Intern) y las columnas de la exportación (EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected). La prosa es en español (CON-033); los componentes de UI se nombran así en código y documentación técnica.

```salt
@startsalt CorrectionFormView_Elements
title Correction form (pantalla derivada 4) — campos y acciones sancionados, visual de CON-030
{#
"Correction — [Nombre] · [YYYY-MM-DD]" | [Close]
--
"Registered entry (read-only)" | "08:02"
"Clock Out submitted (read-only)" | "17:30"
"Previous value (read-only)" | "Clock In: 08:02 — Clock Out: (missing)"
--
"Reason (required — free text)" | [                     ]
"                           " | [                     ]
--
[  Save correction  ] | [ Cancel ]
}
@endsalt
```

### Clases del núcleo — paquetes por subsistema

Bibliotecas de la Vista de Implementación del SAD: Portal.Jornada (COMP-002), Portal.Noticias (COMP-003), Portal.Directorio (COMP-004), Portal.Categorias (COMP-007), Portal.Identidad (COMP-005), Portal.Auditoria (COMP-006). Pila declarada: .NET 10 (CON-016), API REST (CON-017), PostgreSQL 18 (CON-019). Ninguna dependencia de clase cruza subsistema — todo por INT-001..INT-007.

```plantuml
@startuml Portal_DMPackages
title Organización del Design Model — paquetes por subsistema del SAD, dependencias solo por interfaz
skinparam packageStyle rectangle
skinparam shadowing false
top to bottom direction

package "Host desplegable: src/Portal (Razor Pages, CON-003/CON-018)" as HOST {
  [Pages + wwwroot/script de fichaje ACL-003 (FR-013)]
}

package "Portal.Jornada" as PJ #DAE8FC
package "Portal.Noticias" as PN #D5E8D4
package "Portal.Directorio" as PD #FFF2CC
package "Portal.Categorias" as PC #E1D5E7
package "Portal.Identidad" as PI #FDEBD0
package "Portal.Auditoria" as PA #D5E8D4

note bottom of PJ : COMP-002 — CLS-001..CLS-006, CLS-010
note bottom of PN : COMP-003 — CLS-011, CLS-012, CLS-014
note bottom of PD : COMP-004 — CLS-007, CLS-008
note bottom of PC : COMP-007 — CLS-009, CLS-015
note bottom of PI : COMP-005 — CLS-016, CLS-017 (CLS-018 son los sustitutos de prueba, CON-027)
note bottom of PA : COMP-006 — CLS-013

HOST ..> PJ : REST del portal (CON-017)
HOST ..> PN : REST del portal
HOST ..> PD : REST del portal
HOST ..> PC : REST del portal

PJ ..> PI : INT-001 (identidad, CON-020/026) e INT-002 (LDAP, CON-001/012)
PJ ..> PA : INT-003 (rastro, NFR-003/ADR-003)
PJ ..> PC : INT-004 (WorkerCategory, CON-006/CON-011)
PN ..> PI : INT-001
PN ..> PA : INT-003
PD ..> PI : INT-001 + INT-002
PD ..> PC : INT-004
PC ..> PI : INT-001
PC ..> PA : INT-003

note as N1
  Ninguna flecha de clase a clase entre bibliotecas de subsistemas:
  todas las dependencias cruzan por interfaz — la forma de ADR-007
  (contexto de identidad, lectura LDAP, entrada uniforme del rastro,
  API por subsistema) es la que este modelo numera INT-001..INT-007.
end note
@enduml
```

#### COMP-002 «Registro de Jornada» — paquete `Portal.Jornada`

```plantuml
@startuml COMP002_Classes
title COMP-002 «Registro de Jornada» — clases de diseño con firmas completas (.NET 10, API REST, PostgreSQL 18)
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Jornada — COMP-002 (ADR-001)" #DAE8FC {
  class "CLS-001 FichajesApiController\n<<controller>>" as CLS001 {
    - _identidad : IContextoIdentidad (INT-001)
    - _auditoria : IEntradaRastro (INT-003)
    + RegistrarFichaje(ClockInCommand cmd) : ActionResult<ConfirmacionFichaje>
    + ObtenerHistoricoMes(string sAMAccountName, int anio, byte mes) : ActionResult<FilaHistorico[]>
    + ObtenerFichajesDeTodos(int anio, byte mes) : ActionResult<FilaHistorico[]>
    + ExportarCsv(int anio, byte mes) : FileResult
    + CorregirOInsertar(CorreccionCommand cmd) : ActionResult<ResultadoCorreccion>
  }
  class "CLS-002 FichajeService\n<<service>>" as CLS002 {
    - _fichajes : IRepositorioFichajes (CLS-006)
    - _ldap : ILecturaLdapDirectorio (INT-002)
    + Registrar(marcaCliente : DateTimeOffset, clave : string, sAMAccountName : string) : ConfirmacionFichaje
    + CorregirOInsertar(comando : CorreccionCommand, autor : string) : ResultadoCorreccion
    - ComponePar(sAMAccountName : string, par : ParJornada) : FilaHistorico
    - EuropeMadridAUtc(m : DateTimeOffset) : DateTimeOffset
  }
  class "CLS-003 ExpCsvService\n<<service>>" as CLS003 {
    - _fichajes : IRepositorioFichajes (CLS-006)
    - _ldap : ILecturaLdapDirectorio (INT-002)
    - _categorias : IServicioCategorias (INT-004)
    + Exportar(anio : int, mes : byte) : CsvStream
    - FilaDelDia(registro : RegistroDiario) : FilaCsv
    - HorasTrabajadas(par : ParJornada) : decimal?
  }
  class "CLS-004 ClockRetryBufferSpec\n<<client-buffer-spec>>" as CLS004 {
    + WindowMinutes = 5 (FR-013)
    + KeyFormat : "clock-{sAMAccountName}-{epochMillis}"
    + PayloadShape : { marcaCliente, claveIdempotencia, extremo }
  }
  class "CLS-005 ParJornada\n<<value object>>" as CLS005 {
    + SAMAccountName : string
    + FechaNatural : DateOnly
    + Entrada : DateTimeOffset?
    + Salida : DateTimeOffset?
    <<invariant>> el par nunca cruza la medianoche (CON-007)
  }
  class "CLS-010 EntradaRastro\n<<value object>>" as CLS010 {
    + Autor : string
    + MarcaUtc : DateTimeOffset
    + Operacion : AuditOperationKind
    + EntidadNombre : string
    + EntidadId : string
    + ValorAnterior? : string — SOLO en corrección de fichaje (CON-008)
    + Motivo? : string — SOLO en corrección de fichaje (CON-008)
  }
  class "CLS-006 RepositorioFichajes\n<<repository>>" as CLS006 {
    - NpgsqlDataSource _dataSource
    + Insertar(r : ClockingRecord) : Task<long>
    + ObtenerPorClaveIdempotencia(clave : string) : Task<ClockingRecord?>
    + ObtenerJornadaAbierta(sAMAccountName : string, fechaNatural : DateOnly) : Task<ParJornada?>
    + CargarPar(sAMAccountName : string, fechaNatural : DateOnly) : Task<ParJornada?>
    + InsertarCorreccion(c : CorrectionRecord) : Task
    + LeerMes(anio : int, mes : byte) : Task<RegistroDiario[]>
    + LeerMesConCorrecciones(anio : int, mes : byte) : Task<RegistroDiario[]>
    + InsertarPar(par : ParJornada) : Task
  }
  interface "INT-001 IContextoIdentidad\n(COMP-005)" as INT001 {
    + ObtenerSesion() : SesionAutenticada
    + IsGrupoHR() : bool
    + GetSAMAccountName() : string
  }
  interface "INT-002 ILecturaLdapDirectorio\n(COMP-005)" as INT002 {
    + BuscarEmpleados(filtros : FiltrosDirectorio) : TarjetaDirectorio[]
    + GetFullName(sAMAccountName : string) : string
  }
  interface "INT-003 IEntradaRastro\n(COMP-006)" as INT003 {
    + Record(entrada : CLS-010 EntradaRastro) : void
  }
  interface "INT-004 IServicioCategorias\n(COMP-007)" as INT004 {
    + GetCategoria(sAMAccountName : string) : WorkerCategoryKind?
    + GetCategorias(sAMAccountNames : string[]) : IReadOnlyDictionary<string, WorkerCategoryKind?>
    + Asignar(sAMAccountName : string, categoria : WorkerCategoryKind?) : void
  }
}

CLS001 ..> INT001 : identidad por operación (CON-020, CON-026)
CLS001 ..> INT003 : rastro (NFR-003)
CLS002 ..> INT002 : FullName del histórico de RRHH (CON-012)
CLS003 ..> INT002 : FullName de la exportación (CON-004)
CLS003 ..> INT004 : columna WorkerCategory (CON-006, CON-011)

CLS001 --> CLS002 : Registrar / CorregirOInsertar
CLS001 --> CLS003 : ExportarCsv
CLS002 --> CLS006 : persistencia
CLS003 --> CLS006 : lectura del mes
CLS002 --> CLS005 : compone y valida el par (CON-007)
CLS003 --> CLS005 : filas del CSV por día natural (CON-007)
CLS001 ..> CLS004 : sirve el contrato del buffer (FR-013) al script de página

note bottom of CLS004
  Único contrato cliente-servidor del portal (FR-013): localStorage +
  ventana de 5 minutos + clave de idempotencia. El servidor lo impone:
  la clave es única y el POST repetido recibe LA MISMA confirmación.
end note

note bottom of CLS002
  Information Expert del régimen del par: decide extremo según el par abierto
  (CON-007), valida no-medianoche y máximo un par por empleado y día,
  convierte Europe/Madrid → UTC en la frontera (ADR-008, CON-015).
  Solo RRHH corrige (CON-008) — la guarda la evalúa el ApiController con INT-001.IsGrupoHR().
end note

note bottom of CLS003
  Information Expert de la exportación: columnas y formatos exactos (CON-006);
  una fila por empleado y día natural con al menos un fichaje (CON-007);
  el día incompleto se exporta con ClockOut y HoursWorked VACÍOS (CON-005).
end note

note bottom of CLS010
  La entrada uniforme del rastro: Autor y MarcaUtc en TODAS las operaciones
  de la lista cerrada de NFR-003; ValorAnterior y Motivo SOLO en la
  corrección/inserto de fichaje (CON-008) — NULL en las demás fuentes.
end note

note bottom of CLS006
  Persistencia en PostgreSQL 18 (CON-019) sobre TBL-001/TBL-002;
  clave de idempotencia UNIQUE (FR-013); marcas en UTC (CON-015).
end note
@enduml
```

Lo que el diagrama no expresa: CLS-004 es el contrato del buffer de reintento que COMP-002 sirve al script de página (ACL-003) — la única variante «interrupción» de ADR-007. Los servicios y el repositorio se registran por inyección de dependencias — los puntos de prueba del Implementer (sustitutos de CON-027 tras INT-001/INT-002).

#### COMP-003 «Ciclo de Vida de Noticias» — paquete `Portal.Noticias`

```plantuml
@startuml COMP003_Classes
title COMP-003 «Ciclo de Vida de Noticias» — clases de diseño con firmas completas
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Noticias — COMP-003 (ADR-001)" #D5E8D4 {
  class "CLS-011 NoticiasController\n<<controller>>" as CLS011 {
    - _identidad : IContextoIdentidad (INT-001)
    - _auditoria : IEntradaRastro (INT-003)
    + Publicar(PublicacionCommand cmd) : ActionResult<NoticiaDto>
    + Editar(EdicionCommand cmd) : ActionResult<NoticiaDto>
    + Despublicar(long idNoticia) : ActionResult
    + Destacar(long idNoticia, bool destacada) : ActionResult
    + Listar(byte? categoriaFiltro) : ActionResult<NoticiaDto[]>
    + GetDestacada() : ActionResult<NoticiaDto?>
  }
  class "CLS-012 NewsService\n<<service>>" as CLS012 {
    - _repo : IRepositorioNoticias (CLS-014)
    - _auditoria : IEntradaRastro (INT-003)
    + Publicar(cmd, autor) : NoticiaDto
    + Editar(id, cmd, autor) : NoticiaDto
    + Despublicar(id, autor) : void
    + MarcarDestacada(id, destacada, autor) : void
  }
  class "CLS-014 RepositorioNoticias\n<<repository>>" as CLS014 {
    - NpgsqlDataSource _dataSource
    + Insertar(NewsArticle n) : Task<long>
    + ActualizarContenido(NewsArticle n) : Task
    + Despublicar(long id) : Task
    + MarcarDestacadaYDesmarcarOtras(long id) : Task
    + QuitarDestacado(long id) : Task
    + ListarPublicadas(byte? categoriaFiltro) : Task<NewsArticle[]>
    + GetDestacada() : Task<NewsArticle?>
  }
  interface "INT-001 IContextoIdentidad\n(COMP-005)" as INT001 {
    + ObtenerSesion() : SesionAutenticada
    + IsGrupoHR() : bool
    + GetSAMAccountName() : string
  }
  interface "INT-003 IEntradaRastro\n(COMP-006)" as INT003 {
    + Record(EntradaRastro) : void
  }
}

CLS011 ..> INT001 : guarda CON-026 en cada escritura
CLS011 ..> INT003 : NFR-003
CLS011 --> CLS012
CLS012 --> CLS014 : persistencia
CLS012 ..> INT003 : rastro EN LA MISMA TRANSACCIÓN (ADR-003):\npublicar, editar y despublicar SÍ; destacar NO (NFR-003)

note bottom of CLS012
  Information Expert del ciclo: la invariante CON-009 vive en la transacción
  (MarcarDestacadaYDesmarcarOtras), no en la pantalla; despublicar la destacada
  le quita el destacado y ninguna otra asciende (CON-009); ninguna noticia se
  borra (FR-009). La auditoría alcanza publicar, editar y despublicar;
  destacar/quitar el destacado NO se rastrean (NFR-003, decisión del stakeholder);
  edición auditada igual que la publicación (FR-008).
end note

note bottom of CLS014
  TBL-003: ningún DELETE (FR-009); el estado {publicada|despublicada}
  gobierna la visibilidad; única destacada por transacción (CON-009).
end note
@enduml
```

#### COMP-004 «Lectura de Directorio» + COMP-007 «Categoría del Trabajador» — paquetes `Portal.Directorio` y `Portal.Categorias`

```plantuml
@startuml COMP004_007_Classes
title COMP-004 «Lectura de Directorio» + COMP-007 «Categoría del Trabajador» — clases de diseño con firmas completas
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Directorio — COMP-004 (ADR-001, solo lectura CON-001)" #FFF2CC {
  class "CLS-008 DirectorioController\n<<controller>>" as CLS008 {
    - _identidad : IContextoIdentidad (INT-001)
    - _servicio : IDirectorioService
    + Buscar(FiltrosDirectorio filtros) : ActionResult<TarjetaDirectorio[]>
    + AsignarCategoria(string sAMAccountName, WorkerCategoryKind? categoria) : ActionResult
    + GetCategorias(string[] sAMAccountNames) : ActionResult<IReadOnlyDictionary<string, WorkerCategoryKind?>>
  }
  class "CLS-007 DirectorioService\n<<service>>" as CLS007 {
    - _ldap : ILecturaLdapDirectorio (INT-002)
    - _categorias : IServicioCategorias (INT-004)
    + Buscar(filtros) : TarjetaDirectorio[]
    - ComponeTarjeta(entradaLdap, categoria) : TarjetaDirectorio
    - HuecoComoGuion(valor) : string — sin valor inventado (CON-011, CON-013)
  }
}

package "Portal.Categorias — COMP-007" #E1D5E7 {
  class "CLS-009 ServicioCategorias\n<<service>>" as CLS009 {
    - _repo : IRepositorioCategorias (CLS-015)
    - _auditoria : IEntradaRastro (INT-003)
    + Asignar(sAMAccountName, WorkerCategoryKind?, autor) : void
    + GetCategoria(sAMAccountName) : WorkerCategoryKind?
    + GetCategorias(sAMAccountNames) : IReadOnlyDictionary<string, WorkerCategoryKind?>
  }
  class "CLS-015 RepositorioCategorias\n<<repository>>" as CLS015 {
    - NpgsqlDataSource _dataSource
    + Upsert(adUserId, WorkerCategoryKind?, autor, marcaUtc) : Task
    + Obtener(adUserId) : Task<WorkerCategoryKind?>
    + ObtenerPorLote(string[]) : Task<IReadOnlyDictionary<string, WorkerCategoryKind?>>
  }
}

CLS008 --> CLS007 : composición de la búsqueda (GET /api/directory)
CLS008 ..> INT004 : AsignarCategoria y GetCategorias —\nendpoints PUT /api/worker-categories/{sam}\ny lectura de lote por la interfaz de COMP-007
interface "INT-004 IServicioCategorias\n(COMP-007)" as INT004
CLS007 ..> INT002 : lectura de AD (CON-001, CON-012)
interface "INT-002 ILecturaLdapDirectorio\n(COMP-005)" as INT002
CLS009 ..> INT003 : rastro de la asignación (NFR-003) — la ÚNICA escritura sobre una persona (CON-012)
interface "INT-003 IEntradaRastro\n(COMP-006)" as INT003

note bottom of CLS008
  Directorio de lectura (Buscar) + el endpoint de ASIGNACIÓN
  (INT-006, PUT /api/worker-categories/{sam}) cuya pantalla vive
  aquí (CON-030) y cuya escritura recae DELEGADA en INT-004:
  CLS-008 no persiste ni audita — CLS-009 es el Information Expert
  de la única escritura del portal sobre una persona.
end note

note bottom of CLS009
  Information Expert de la única escritura del portal sobre una persona:
  lista cerrada de cuatro valores (CON-010), sin categoría = NULL (CON-011),
  audita quién y cuándo (NFR-003); tabla local de DOS columnas y nada más (CON-012).
end note

note bottom of CLS015
  TBL-004: dos columnas (adUserId, categoria NULL) — sin sincronización
  con AD, sin reconciliación, sin conflicto (CON-012).
end note
@enduml
```

#### COMP-005 «Integración de Identidad» + COMP-006 «Registro de Auditoría» — paquetes de mecanismo

```plantuml
@startuml COMP005_006_Classes
title COMP-005 «Integración de Identidad» + COMP-006 «Registro de Auditoría» — mecanismos transversales con firmas
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Identidad — COMP-005 (mecanismo)" #FDEBD0 {
  class "CLS-016 ContextoIdentidad : IContextoIdentidad\n<<mechanism>>" as CLS016 {
    - _config : IConfiguration — issuer, client id, secret,\nhost LDAP, cuenta de enlace, base DN (CON-027)
    + ObtenerSesion() : SesionAutenticada
    + IsGrupoHR() : bool
    + GetSAMAccountName() : string
  }
  class "CLS-017 LdapLector : ILecturaLdapDirectorio\n<<mechanism>>" as CLS017 {
    - _config : IConfiguration
    + BuscarEmpleados(FiltrosDirectorio) : TarjetaDirectorio[]
    + GetFullName(sAMAccountName) : string
  }
  class "CLS-018 SustitutosOidcLdap\n<<test-double>>" as CLS018 {
    + emisor OIDC de prueba (CON-027)
    + directorio LDAP de prueba con entradas declaradas,\nincluidas las con puesto o extensión vacíos (R001)
  }
}

package "Portal.Auditoria — COMP-006 (mecanismo)" #E1D5E7 {
  class "CLS-013 AuditoriaService : IEntradaRastro\n<<mechanism>>" as CLS013 {
    - NpgsqlDataSource _dataSource
    + Record(EntradaRastro) : void
  }
}

note bottom of CLS013
  Una sola operación (forma de ADR-007): la entrada uniforme del rastro
  se compone en la MISMA transacción de la operación negocial (ADR-003);
  alcance = lista cerrada de NFR-003; lectura directa de la base (NFR-003).
end note

note bottom of CLS016
  CON-020: el portal solo valida el token y lee roles de claims;
  CON-021: Keycloak interno a la red; CON-027: valores reales solo en
  configuración — el equipo prueba contra sustitutos (CLS-018).
end note
@enduml
```

### Máquinas de estado

Solo una entidad del Domain Model tiene ciclo con 3+ estados: CLS-021 NewsArticle (familia CLS del Designer). ClockingRecord (CLS-019) no tiene ciclo: queda con su par completo o incompleto por CON-007 y nunca cambia una vez escrito (el original vive en el rastro, CON-008); CorrectionRecord (CLS-020) y AuditTrailEntry (CLS-023) nacen y permanecen; WorkerCategory (CLS-022) es un valor NULL o de la lista cerrada de cuatro (CON-010), sin estados.

```plantuml
@startuml CLS021_NewsArticle_StateMachine
title NewsArticle (CLS-021, entidad del Domain Model) — máquina de estados del ciclo de noticias (FR-007 a FR-010, CON-009)
skinparam shadowing false

state "Publicación creada (NoPublicada)" as DRAFT
note right of DRAFT
  Estado interno de la transacción de publicación:
  la noticia nace publicada al terminar UC-007 (FR-007)
  — sin flujo de borradores visible. Existe solo dentro de la operación.
end note

state "Publicada" as PUBLISHED {
  state "No destacada" as NOT_FEATURED
  state "Destacada (banner en UC-006)" as FEATURED
  NOT_FEATURED --> FEATURED : UC-010 destacar (FR-010)\n[desmarca la anterior: CON-009, en la transacción]
  FEATURED --> NOT_FEATURED : UC-010 quitar el destacado\n[deja ninguna: el banner desaparece, FR-010/CON-009]
}

state "Despublicada (visible solo en gestión de RRHH)\n— nunca se borra (FR-009)" as UNPUBLISHED

[*] --> DRAFT : UC-007 Publicar (FR-007) — con opción de destacada en el mismo formulario
DRAFT --> PUBLISHED : COMMIT de UC-007 — [si nace destacada: desmarca la anterior, CON-009]

PUBLISHED --> PUBLISHED : UC-008 Editar (FR-008)\n[audita quién y cuándo — NFR-003; sin republicar: la errata no obliga]
PUBLISHED --> UNPUBLISHED : UC-009 Despublicar (FR-009)\n[oculta, nunca borra, rastro intacto; SI era la destacada:\nle quita el destacado (CON-009), el banner desaparece y ninguna otra asciende]
UNPUBLISHED --> [*] : NUNCA — ninguna transición elimina la noticia ni su rastro (FR-009, NFR-003)

note bottom of FEATURED
  La transición a destacada vive EN la transacción con su invariante:
  como máximo UNA noticia destacada en cada momento (CON-009),
  venga de donde venga el cambio. Marcado manual, nunca automático.
  Destacar y quitar el destacado NO se auditan (NFR-003, decisión del stakeholder).
end note

note bottom of UNPUBLISHED
  El rastro de auditoría queda intacto al despublicar (FR-009):
  el estado cambia, la fila no se elimina. La edición de una noticia
  despublicada no existe en el alcance (precondición de UC-008).
end note
@enduml
```

## Interface Contracts

Contratos en cada límite de subsistema — numeración INT-001..INT-007 fijada por este modelo (ADR-007: las formas las fija la arquitectura; los INT-NNN y endpoints finos, este modelo). Firma, precondiciones y postcondiciones. Ningún stub sin resolver:

### INT-001 IContextoIdentidad — COMP-005 (CON-020, CON-026)

| Operación | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| ObtenerSesion | `SesionAutenticada ObtenerSesion()` | El middleware OIDC validó el token (CON-020) | Devuelve la identidad de la sesión; nunca consulta AD sincrónicamente en el camino del fichaje (camino corto de NFR-001) |
| IsGrupoHR | `bool IsGrupoHR()` | Token validado, rol federado en claims (CON-026) | true solo si la pertenencia al grupo HR de AD viaja en claims; la guarda la evalúa el ApiController en cada escritura |
| GetSAMAccountName | `string GetSAMAccountName()` | Sesión autenticada | Devuelve el sAMAccountName de la sesión — el EmployeeId de la exportación (CON-004) |

### INT-002 ILecturaLdapDirectorio — COMP-005 (CON-001, CON-012, CON-027; superficie de R001)

| Operación | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| BuscarEmpleados | `TarjetaDirectorio[] BuscarEmpleados(FiltrosDirectorio filtros)` | Host LDAP, cuenta de enlace y base DN en configuración (CON-027); filtros solo con los campos declarados de FR-011 | Solo lectura (CON-001): devuelve entradas con huecos tal cual (R001); el bind fallido no inventa valores: propaga el fallo |
| GetFullName | `string GetFullName(string sAMAccountName)` | sAMAccountName existente en AD | FullName o cadena vacía si el atributo no está relleno (CON-011: sin valor inventado) |

### INT-003 IEntradaRastro — COMP-006 (NFR-003, ADR-003)

| Operación | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| Record | `void Record(CLS-010 EntradaRastro entrada)` | Llamada DENTRO de la transacción de la operación negocial (ADR-003); origen en la lista cerrada de NFR-003 — publicar, editar y despublicar noticias, cambio de categoría, corrección/inserto de fichaje. Destacar/quitar el destacado NO la invocan (decisión del stakeholder) | Entrada escrita con autor + marca de tiempo; valor anterior y motivo SOLO en la corrección de fichaje (CON-008); si la transacción cae, el rastro NO queda huérfano |

### INT-004 IServicioCategorias — COMP-007 (CON-010, CON-011, CON-012)

| Operación | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| GetCategoria | `WorkerCategoryKind? GetCategoria(string sAMAccountName)` | sAMAccountName de la sesión o del empleado del registro | Valor de la lista cerrada de cuatro (CON-010) o null — sin valor por defecto inventado (CON-011) |
| GetCategorias | `IReadOnlyDictionary<string, WorkerCategoryKind?> GetCategorias(string[] sAMAccountNames)` | — | Una lectura de la tabla de dos columnas (CON-012); sin categoría → null |
| Asignar | `void Asignar(string sAMAccountName, WorkerCategoryKind? categoria)` | Grupo HR evaluado en servidor (CON-026); valor NULL o de la lista cerrada (CON-010); junto a la composición del rastro (NFR-003) | Upsert en la tabla de DOS columnas y nada más (CON-012); asignación auditada (NFR-003) |

### INT-005 «API de Jornada» — COMP-002 (CON-017, FR-013, CON-007, CON-005..CON-008)

| Endpoint | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| POST /api/clockings | `RegistrarFichaje(ClockInCommand { marcaCliente: DateTimeOffset, claveIdempotencia: string }) : ConfirmacionFichaje` | Token OIDC válido; marca del cliente y clave presentes (FR-013) | Acepta la marca del cliente y la convierte a UTC en la frontera (ADR-008, CON-015); par por día natural sin cruzar medianoche, máximo un par por empleado y día (CON-007); clave de idempotencia única: el POST repetido recibe LA MISMA confirmación (FR-013); no escribe rastro (NFR-003) |
| GET /api/clockings/{sam}/{year}/{month} | `ObtenerHistoricoMes(...) : FilaHistorico[]` | Token válido; solo el propio empleado (CON-026) | Filas del mes en curso; par abierto se muestra como In progress |
| GET /api/clockings/all/{year}/{month} | `ObtenerFichajesDeTodos(...) : FilaHistorico[]` | Grupo HR (CON-026) | Fichajes de todo el plantel del mes (FR-003) |
| GET /api/clockings/export?month=YYYY-MM | `ExportarCsv(...) : FileResult` | Grupo HR (CON-026); mes natural (CON-006) | CSV UTF-8 con columnas y formatos exactos (CON-006); fila por empleado y día natural con al menos un fichaje (CON-007); día incompleto con ClockOut y HoursWorked vacíos (CON-005); EmployeeId = sAMAccountName (CON-004) |
| POST /api/clockings/corrections | `CorregirOInsertar(CorreccionCommand) : ResultadoCorreccion` | Grupo HR (CON-008, CON-026); motivo exigido; par de un solo día natural (CON-007) | Transacción única de dato + rastro (ADR-003); original nunca sobrescrito ni borrado (CON-008); valor anterior y motivo guardados (NFR-003) |

### INT-006 «API de Directorio» — COMP-004 (CON-017, FR-011, AC-003)

| Endpoint | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| GET /api/directory?filter=... | `Buscar(FiltrosDirectorio) : TarjetaDirectorio[]` | Token válido (CON-020); filtros solo con los campos declarados (FR-011) | Composición por tarjeta: 6 campos de AD + WorkerCategory; huecos → «—» (CON-011, CON-013); solo lectura (CON-001); una lectura LDAP + una lectura local sostienen el objetivo de AC-003 (< 10 s) |
| PUT /api/worker-categories/{sam} | `AsignarCategoria(sAMAccountName, categoria?) : ActionResult` | Grupo HR (CON-026); valor NULL o de la lista cerrada (CON-010) | Upsert auditado (NFR-003); la única escritura del portal sobre una persona (CON-012); sin categoría → NULL, sin valor inventado (CON-011) |

### INT-007 «API de Noticias» — COMP-003 (CON-017, FR-006..FR-010, CON-009, NFR-003)

| Endpoint | Firma | Precondiciones | Postcondiciones |
|---|---|---|---|
| POST /api/news | `Publicar(PublicacionCommand) : NoticiaDto` | Grupo HR (CON-026); título, cuerpo, fecha y categoría (FR-006/FR-007); destacada opcional | Noticia publicada y auditada (NFR-003); si nace destacada: desmarca la anterior en la misma transacción (CON-009) |
| PUT /api/news/{id} | `Editar(EdicionCommand) : NoticiaDto` | Grupo HR; la noticia está publicada (precondición UC-008) | Versión corregida publicada en su lugar sin republicar (FR-008); edición auditada igual que la publicación (NFR-003); cambio de destacado no se rastrea (NFR-003) |
| PUT /api/news/{id}/publish=false | `Despublicar(id) : ActionResult` | Grupo HR (CON-026) | Noticia oculta y NO borrada (FR-009); auditada (NFR-003); si era la destacada: el destacado cae con ella y ninguna otra asciende (CON-009) |
| PUT /api/news/{id}/featured | `Destacar(id, destacada: bool) : ActionResult` | Grupo HR (CON-026); destacada: true o false | Invariante CON-009 impuesta EN la transacción, venga de donde venga el cambio; no se rastrea (NFR-003, decisión del stakeholder) |
| GET /api/news | `Listar(categoriaFiltro?) : NoticiaDto[]` | Token válido | Solo publicadas, de más nueva a más antigua (FR-006); filtro por las cuatro categorías declaradas |
| GET /api/news/featured | `GetDestacada() : NoticiaDto?` | Token válido | La destacada vigente o ninguna — el banner no aparece si no existe (CON-009, FR-010) |

## Persistent Data Classes
El dato persistido vive inline en este modelo (el trigger del artefacto Data Model no se dispara — cinco entidades, sin migración; DC §5.2). Las cinco entidades del Domain Model (CLS-019..CLS-023, familia CLS del Designer) mapean a las formas TBL-001..TBL-005 de la Vista de Datos del SAD, y las invariantes declaradas quedan impuestas como transacciones e índices del núcleo:

| Entidad (Domain Model) | Forma (Vista de Datos del SAD) | Invariantes impuestas en el dato |
|---|---|---|
| CLS-019 ClockingRecord | TBL-001 Fichajes | clave de idempotencia UNIQUE (FR-013); un par nunca cruza la medianoche y máximo un par por empleado y fecha_natural (CON-007); marcas en UTC (CON-015) |
| CLS-020 CorrectionRecord | TBL-002 Rastro de correcciones | valor anterior + motivo SOLO aquí (CON-008); referencia a CLS-019 (idFichajeOriginal) sin sobrescribir ni borrar el original (CON-008) |
| CLS-021 NewsArticle | TBL-003 Noticias | estado {publicada, despublicada} — ningún DELETE (FR-009); destacada única impuesta EN la transacción (CON-009): desmarcar las demás y marcar esta como una única operación atómica |
| CLS-022 WorkerCategory | TBL-004 CategoriaTrabajador | DOS columnas y nada más (CON-012); lista cerrada de cuatro valores (CON-010); NULL sin categoría, sin valor inventado (CON-011) |
| CLS-023 AuditTrailEntry | TBL-005 RastroAuditoria | alcance = lista cerrada de NFR-003 (publicar, editar, despublicar, cambiar categoría, corregir/insertar fichaje); destacar y quitar el destacado NO escriben fila (decisión del stakeholder); escrita en la MISMA transacción de la operación (ADR-003) |

```plantuml
@startuml DM_Testability
title Design Model — puntos de prueba e instrumentación (insumo para el Test Designer y el Implementer)
skinparam shadowing false
skinparam packageStyle rectangle

package "Sustitutos tras interfaces (CON-027) — en tests/Portal.Tests" #FFF2CC {
  class "SustitutoOIDC : IContextoIdentidad (INT-001)" as T1 {
    emisor OIDC de prueba controlado por el equipo
    sesiones con y sin grupo HR (CON-026)
  }
  class "SustitutoLDAP : ILecturaLdapDirectorio (INT-002)" as T2 {
    directorio de prueba con entradas declaradas,
    incluidas las con puesto o extensión VACÍOS (R001, CON-027)
  }
}

package "Costuras de comportamiento verificables (Test Designer)" #D5E8D4 {
  class "INT-005 POST /api/clockings" as V1 {
    verificación ADR-008: la fila queda con marca_utc de
    LA PULSACIÓN, no de la recepción (FR-013, CON-015)
    deduplicación: 2 POST, LA MISMA clave -> 1 fila,
    LA MISMA respuesta (FR-013, AC-005)
  }
  class "INT-005 POST /api/clockings/corrections" as V2 {
    transacción única: corregir sin rastro causa el fallo de la operación (CON-008, ADR-003)
    el ORIGINAL permanece (CON-008)
  }
  class "INT-007 PUT /api/news/{id}/featured" as V3 {
    destacar una desmarca la anterior (CON-009)
    despublicar la destacada deja NINGUNA (FR-009 + CON-009)
    destacar NO escribe rastro (NFR-003, decisión del stakeholder)
    publicar/editar/despublicar SÍ lo escriben (NFR-003)
  }
  class "INT-005 GET /api/clockings/export" as V4 {
    columnas y formatos exactos (CON-006)
    día incompleto: ClockOut y HoursWorked VACÍOS (CON-005)
    EmployeeId = sAMAccountName (CON-004)
    Corrected = Y/N por día corregido o insertado (CON-006)
  }
  class "INT-006 GET /api/directory" as V5 {
    huecos mostrados como «—» sin valor inventado (CON-011, CON-013)
    búsqueda bajo 10 s (AC-003)
  }
}

package "Instrumentación declarada (Implementer)" #DAE8FC {
  class "ILogger en cada ApiController" as I1 {
    los logs de aplicación NO sustituyen al rastro de auditoría:
    NFR-003 se lee de la BASE, sin pantalla (fuera de alcance)
  }
  class "Relojes e idempotencia" as I2 {
    clave de idempotencia UNIQUE en PostgreSQL (FR-013)
    marcas siempre en UTC en la base (CON-015)
  }
}

T1 --> I1 : las pruebas se montan contra sustitutos
T2 --> V5 : el sustituto con huecos verifica la conducta
V1 --> I2
V2 --> I2
V3 --> I1
@enduml
```

## Boundary Classes and Navigation Map

### Use-Case Storyboard

Storyboard de los caminos de interacción de los doce casos de uso, sobre las pantallas que el diseño obligatorio declara (CON-030): los tres carriles de navegación del usuario — Home con widget de fichaje y banner de destacada, Clock In/Out con histórico, News, Directory — y las tres entradas del menú de gestión de RRHH del mismo diseño — Publish news, Clocking report (con la corrección/inserto desde él) y asignación de categoría desde la propia pantalla del directorio. Las cuatro pantallas derivadas del diseño — «News sin conexión» y «Directory sin conexión» (FR-013), el estado de fichaje en cola con localStorage y reintento de 5 minutos (FR-013, FR-005) y el formulario de corrección de fichaje como foco puntual dentro de Clocking report (FR-005, CON-008) — quedan sancionadas por el stakeholder tal como están modeladas: (1) y (2) son el comportamiento exigible de FR-013 («muestran un mensaje de sin conexión, sin que nada se copie a local»); (3) es la ventana temporal que AC-005 verifica; y (4) es el único punto en que CON-008 exige capturar valor anterior y motivo — sin una vista de captura, RRHH no puede ejecutar UC-005. Ninguna otra pantalla se añade.

Forma del modelo: mapa de navegación como máquina de estados (pantallas como estados, cada transición con su condición — guardas de rol CON-026, estado de red FR-013, terminal de sesión CON-020) y tres storyboards de actividad con carriles de usuario (Empleado y Portal). Las condiciones de las bifurcaciones son interrogaciones simples; el rastro identificativo (FR-NNN, CON-NNN, NFR-NNN) vive en las acciones, y las notificaciones de las condiciones en las notas de diagrama.

```plantuml
@startuml Portal_NavigationMap
title Mapa de navegación — pantallas como estados, transiciones con condiciones (diseño CON-030; roles CON-026)
skinparam shadowing false

state "Login — la sirve Keycloak" as LOGIN
note right of LOGIN
  Pantalla del sistema externo (CON-020, CON-021):
  el redirect OIDC es una llamada dentro de la red;
  su visual no la fija CON-030.
end note

state "Sesión activa — CON-020" as SESSION {
  state "Home — saludo, widget fichaje, banner destacada" as HOME
  state "Clock In/Out — widget + My clocking history (UC-002)" as CLOCK
  state "Fichaje en cola — localStorage, reintento ≤ 5 min (FR-013)" as PENDING
  state "News — listado + chips de categoría (UC-006)" as NEWS
  state "News sin conexión — mensaje, sin copia local" as NEWS_OFF
  state "Directory — búsqueda, filtros, tarjetas (UC-011)" as DIR
  state "Directory sin conexión — mensaje, sin copia local" as DIR_OFF
  state "Publish news — RRHH, gestión y formulario (UC-007 a UC-010)" as PNEWS
  state "Clocking report — RRHH, fichajes de todos + Export CSV (UC-003, UC-004)" as CREP
  state "Correction form — RRHH, valor anterior + motivo (UC-005, CON-008)" as CFORM

  [*] --> HOME : primera pantalla tras validar el token
  HOME --> CLOCK : nav Clock In/Out
  HOME --> NEWS : nav News / View all news
  HOME --> DIR : nav Directory
  HOME --> PNEWS : nav Publish news [guard: grupo HR de AD — CON-026]
  HOME --> CREP : nav Clocking report [guard: grupo HR de AD — CON-026]
  HOME --> DIR : nav Worker categories, asignación visible [guard: grupo HR de AD — CON-026]
  CLOCK --> HOME : nav Home
  CLOCK --> NEWS : nav News
  CLOCK --> DIR : nav Directory
  CLOCK --> PENDING : pulsación con la red corporativa caída
  PENDING --> CLOCK : POST prospera, confirmación con la hora pulsada | ventana de 5 min agotada: comunicar a RRHH (FR-005)
  NEWS --> NEWS_OFF : red corporativa caída
  NEWS_OFF --> NEWS : red restablecida
  DIR --> DIR_OFF : red corporativa caída
  DIR_OFF --> DIR : red restablecida
  NEWS --> DIR : nav Directory
  NEWS --> HOME : nav Home
  DIR --> NEWS : nav News
  DIR --> HOME : nav Home
  PNEWS --> HOME : nav Home
  CREP --> CFORM : acción de corregir o insertar
  CFORM --> CREP : guardar, audita CON-008 | cancelar
  CREP --> HOME : nav Home
}

[*] --> LOGIN : abrir el portal sin sesión
LOGIN --> SESSION : token OIDC validado, rol leído de claims (CON-026)
SESSION --> LOGIN : Sign out o expiración de sesión (CON-020)

note right of PENDING
  Pasados 5 minutos el empleado comunica el fichaje a RRHH
  (FR-013 hacia FR-005). Con red operativa la confirmación
  llega en menos de 1 s (NFR-001).
end note
note right of PNEWS
  Una sola pantalla sostiene el ciclo: publicar (UC-007),
  editar reabriendo el formulario (UC-008), despublicar
  (oculta, nunca borra — UC-009, FR-009) y destacar o
  quitar destacado (UC-010, invariante CON-009).
end note
note right of CREP
  EmployeeId = sAMAccountName (CON-004), formatos exactos (CON-006);
  la fila del día sin salida se exporta con ClockOut vacío (CON-005).
end note
@enduml
```

Cobertura de la máquina: todos los estados alcanzan Home o su pantalla madre (sin pantallas callejones); los tres focos de gestión son las entradas del menú RRHH del diseño; el estado de fichaje en cola existe solo si la red cae (FR-013 — no hay PWA ni service worker: exclusión del Scope Statement); las vistas sin conexión de News y Directory son estados explícitos con retorno — sin copia local (FR-013). La asignación de categoría (UC-012) y la corrección de fichaje (UC-005) viven dentro de las pantallas madre del diseño y del guard de RRHH: el diseño las coloca ahí (nota de implementación del archivo CON-030) y las cuatro pantallas derivadas figuran sancionadas tal como están modeladas (decisión del stakeholder, arriba).

```plantuml
@startuml UC001_Storyboard
title UC-001 Fichar entrada o salida (FR-001, FR-013) — storyboard interactivo
|Empleado|
start
:Abrir el portal — login OIDC con
credenciales de AD (CON-020, CON-026);
|Portal|
:Página cargada en menos de 3 s (NFR-001);
:Leer el estado actual del empleado;
if (¿Jornada abierta hoy?) then (no)
  :Botón «Clock In» verde
  (acción --accent--, widget CON-030);
else (sí)
  :Botón «Clock Out» rojo
  (acción --danger--, widget CON-030);
endif
|Empleado|
:Pulsar el botón visible — la
pantalla muestra el estado actual
(sin elegir entrada o salida: FR-001);
|Portal|
if (¿Red corporativa operativa?) then (sí)
  :Registrar el fichaje con la hora exacta
  de la pulsación — en menos de 1 s (NFR-001):
  stamps en UTC, mostrados en Europe/Madrid (CON-015);
  :Confirmación visible: «Clock-in recorded today at 08:02»
  (el mensaje del widget, CON-030);
  note right
    Par por empleado y fecha natural:
    un par nunca cruza la medianoche (CON-007);
    par único por empleado y día.
  end note
else (no)
  :Guardar la pulsación en localStorage
  con su marca de tiempo y clave de idempotencia (FR-013);
  :Postear en silencio mientras la página sigue usable
  — reintentar durante un máximo de 5 minutos;
  if (¿Aterriza el POST dentro de la ventana?) then (sí)
    :El servidor acepta la marca de tiempo del cliente
    y rechaza duplicados por clave de idempotencia (FR-013);
    :Confirmación con la hora pulsada
    — no la hora de recepción;
    note right
      La fila se muestra en la tabla con
      «In progress» tras un Clock In
      sin salida aún (par incompleto).
    end note
  else (ventana de 5 min agotada)
    #F8CECC:Sin registro — el empleado comunica
    el fichaje a RRHH (FR-013 hacia FR-005);
    note right
      RRHH lo corregirá o insertará en
      Clocking report — audita quién, cuándo,
      valor anterior y motivo (FR-005, CON-008).
    end note
  endif
endif
|Empleado|
:Pulsa «Clock Out» con la jornada abierta
— el par queda completo;
stop
@enduml
```

```plantuml
@startuml UC011012_Storyboard
title UC-011 Buscar en el directorio (FR-011) y UC-012 Asignar categoría (FR-012) — storyboard interactivo
|Empleado|
start
:Nav Directory o nav Worker categories [RRHH: CON-026];
:Página cargada en menos de 3 s (NFR-001);
:Vista: buscador, tres filtros select (departamento, oficina y categoría del trabajador) y tarjetas de persona (pantalla CON-030);
if (¿Empleados encontrados?) then (sí)
  |Portal|
  :Compose cada tarjeta: seis campos de AD leídos por LDAP en solo lectura
  (nombre, puesto, departamento, oficina, email, extensión) + Worker category
  — huecos y sin categoría mostrados como «—», sin valor inventado (CON-011, CON-013, R001);
  note right
    Worker category es el único campo que el portal posee
    (CON-012): tabla local de dos columnas, lista cerrada
    de exactamente cuatro valores (CON-010) — no filtrable
    en el diseño: los otros seis sí lo son (FR-011).
  end note
  |Empleado|
  :Pulsar Search — encontrar teléfono o email en menos de 10 s (AC-003);
  if (¿Red corporativa operativa?) then (sí)
    :Los campos leídos de AD son de solo lectura
    — sin formulario de edición para ellos (CON-001, CON-012);
    if (¿Guard es grupo HR de AD?) then (sí — RRHH)
      :Asignar o limpiar una categoría desde la propia pantalla del directorio
      — la única escritura del portal sobre una persona (FR-012, CON-012);
      |Portal|
      :Validar contra la lista cerrada (Full-time, Part-time, Contractor, Intern)
      — añadir un quinto valor exige una CR (CON-010);
      :Auditar la asignación: quién y cuándo (NFR-003);
      |Empleado|
      :La tarjeta muestra el cambio — sin categoría, «—»;
      stop
    else (no)
      :Vista de solo lectura del miembro del plantel;
      stop
    endif
  else (no)
    #F8CECC:Directorio sin conexión — mensaje, sin copia local a cache (FR-013);
    stop
  endif
else (no)
  :Resultados en blanco —
  ningún empleado coincide con los filtros;
  stop
endif
@enduml
```

```plantuml
@startuml UC006_Storyboard
title UC-006 Leer noticias y ciclo de vida de RRHH (UC-007 a UC-010) — storyboard interactivo
|Empleado|
start
:Nav News o Home — página cargada en menos de 3 s (NFR-001);
:Banner destacada arriba si hay destacada; si RRHH la quita,
el banner no aparece (CON-030);
:Listado por fecha de más nueva a más antigua —
solo lectura, sin comentarios ni reacciones (FR-006);
:Filtra por categoría con los chips del diseño
(All, General, HR, IT, Events);
if (¿Red corporativa operativa?) then (sí)
  :Leer noticias;
else (no)
  #F8CECC:Noticias sin conexión — mensaje sin copia local (FR-013);
endif
|Portal|
:El guard evalúa la pertenencia al grupo HR de AD (CON-026);
if (¿Miembro del grupo HR?) then (sí)
  if (¿Acción publicar?) then (sí)
    :Formulario: título, cuerpo, fecha y categoría;
    :Publica con opción de destacada (FR-007);
    :Audita la publicación: autor y marca de tiempo (NFR-003);
  else (no)
    if (¿Acción editar?) then (sí)
      :Reabre el formulario sobre la noticia publicada —
      una errata no obliga a republicar (FR-008);
      :Aplica los cambios y audita la edición
      igual que la publicación (NFR-003);
    else (no)
      if (¿Acción despublicar?) then (sí)
        :Oculta la noticia — nunca se borra, el rastro de
        auditoría queda intacto (FR-009);
        :Audita la despublicación (NFR-003);
        if (¿Era la destacada?) then (sí)
          :El destacado cae con ella — el banner desaparece
          y ninguna otra noticia asciende (CON-009);
        else (no)
          :El resto del listado no cambia;
        endif
      else (no)
        :Marca o desmarca la destacada — destacar una desmarca
        la anterior, como máximo una (FR-010, CON-009);
        :Quitar el destacado y dejar ninguna: el banner no aparece;
        note right
          Destacar nunca es automático (CON-009).
          Destacar y quitar el destacado NO se auditan:
          decisión del stakeholder en la revisión LCO.
        end note
      endif
    endif
  endif
else (no)
  :Vista de lectura sin acciones de gestión;
endif
|Empleado|
:El empleado ve el resultado en el banner y el listado (UC-006);
stop
@enduml
```

Los dos diagramas validados por el System Analyst en la especificación de UC-008 (actividad con carriles `|Personal de RRHH|`/`|Portal|`) y el de alcance de auditoría de la Especificación Complementaria se conservan como insumos: este storyboard no los duplica, los extiende a los caminos de pantalla. El mapeo de la capa de presentación sobre la estructura de Componentes del Software Architecture Document (COMP-002..COMP-007) vive en Design Packages and Classes.
## Capsules, Protocols and Signals
Cero cápsulas, cero protocolos y cero señales en este modelo — ausencia declarada, no omisión. El Development Case declara el Capsule Designer INACTIVO (veredicto de Inception: sin sistema de tiempo real y sin modelado guiado por proceso de negocio) y la Vista de Proceso del SAD fija un único runtime .NET 10 sin procesos concurrentes entre subsistemas y sin actores de tiempo ni trabajo programado en el alcance. La única concurrencia del sistema se impone en el núcleo con transacciones y unicidad — la clave de idempotencia única (FR-013, CON-007), la invariante de una sola destacada en la transacción (CON-009), el rastro en la misma transacción de la operación (ADR-003, NFR-003) — y el único proceso de fondo declarado es de cliente: el script de reintento del fichaje (ACL-003 con el contrato CLS-004, FR-013), sin service worker (CON-018). Ninguna máquina de estados de UML-RT, ningún protocolo ni señal tiene portador en el alcance declarado.

## Traceability
Tabla de trazas del Design Model — una fila por elemento declarado en este artefacto, arista a arista con el grafo de trazas (medido en esta iteración: cero UNKNOWN; ninguna marca SUSPECT toca un elemento de este artefacto). Las filas ACL son la sección persistida del User-Interface Designer (realizaciones de pantalla); las filas CLS (núcleo y entidades), INT e intermedias del Designer.

| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| ACL-001 HomeView | UC-001, UC-006 | Realizes | — |
| ACL-002 ClockingWidgetController | UC-001 | Realizes | — |
| ACL-003 ClockPageScript | UC-001 (FR-013, AC-005) | Realizes | — |
| ACL-004 ClockingHistoryView | UC-002 | Realizes | — |
| ACL-005 NewsListView | UC-006 | Realizes | — |
| ACL-006 NewsAdminController | UC-007, UC-008, UC-009, UC-010 | Realizes | — |
| ACL-007 DirectoryView | UC-011 | Realizes | — |
| ACL-008 CategoryAssignController | UC-012 | Realizes | — |
| ACL-009 ClockingReportController | UC-003, UC-004 | Realizes | — |
| ACL-010 CorrectionFormView | UC-005 | Realizes | — |
| ACL-011 OfflineNoticeView | UC-006, UC-011 (estado de pérdida de red, FR-013) | Realizes | — |
| CLS-001 FichajesApiController | UC-001, UC-002, UC-003, UC-004, UC-005 | Realizes | — |
| CLS-002 FichajeService | UC-001, UC-005 | Realizes | — |
| CLS-003 ExpCsvService | UC-004 | Realizes | — |
| CLS-007 DirectorioService | UC-011 | Realizes | — |
| CLS-012 NewsService | UC-010 | Realizes | — |
| CLS-019 ClockingRecord (entidad) | CON-007, FR-013 | Refines | — |
| CLS-020 CorrectionRecord (entidad) | CON-008, NFR-003 | Refines | — |
| CLS-021 NewsArticle (entidad) | FR-009, CON-009 | Refines | — |
| CLS-022 WorkerCategory (entidad) | CON-010, CON-012 | Refines | — |
| CLS-023 AuditTrailEntry (entidad) | NFR-003 | Refines | — |
| INT-001 IContextoIdentidad | CON-020, CON-026 | Derives | COMP-005 (DependsOn) |
| INT-002 ILecturaLdapDirectorio | CON-001 | Derives | COMP-005 (DependsOn) |
| INT-003 IEntradaRastro | NFR-003 | Derives | COMP-006 (DependsOn) |
| INT-004 IServicioCategorias | formas de ADR-007 del SAD | DependsOn | COMP-007 |
| INT-005 «API de Jornada» | formas de ADR-007 del SAD | DependsOn | COMP-002 |
| INT-006 «API de Directorio» | formas de ADR-007 del SAD | DependsOn | COMP-004 |
| INT-007 «API de Noticias» | formas de ADR-007 del SAD | DependsOn | COMP-003 |

Custodia de trazas del Designer (Elaboration It-1, consolidación): completadas las diez aristas que la tabla citaba y el grafo no imprimía — cuatro `Refines` hacia las entidades (FR-013 → CLS-019, NFR-003 → CLS-020, FR-009 → CLS-021, CON-012 → CLS-022), dos `Derives` hacia INT-001 (CON-020, CON-026) y cuatro `Realizes` de CLS-001 hacia UC-002, UC-003, UC-004 y UC-005. Sin marca de cambio en ningún elemento: ninguna firma, precondición, postcondición ni responsabilidad del Design Model cambió en esta pasada; la corrección del rótulo `ACL-014` → entidad CLS-021 en la máquina de estados es de denominación, no de significado, y la operación `AsignarCategoria` de CLS-008 ya existía publicada en INT-006 — la clase ahora la muestra donde el contrato ya la declaraba. Las dos marcas SUSPECT vigentes (R001 → UC-004 y R001 → UC-011, DependsOn) pertenecen al extremo cambiado por el System Analyst (especificación V3) y su custodia es del Project Manager sobre R001: ninguna toca un elemento de este artefacto. Las pantallas derivadas sancionadas por el stakeholder quedan registradas en Boundary Classes and Navigation Map y en Patrones de UI.