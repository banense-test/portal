# Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Línea base de arquitectura persistida — seis vistas con diagramas incrustados, ocho ADR vigentes (ADR-001 a ADR-008), mecanismos de diseño derivados y tabla de trazabilidad coincidente con el grafo; pendiente de la convocatoria de fin de iteración de Elaboration |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |

## Architectural Representation
El SAD es una colección de vistas organizadas por el modelo 4+1, donde cada vista es un diagrama UML validado y la prosa cubre solo lo que el diagrama no expresa. El campo de iteración y el estado del documento los publica el Document Control; ninguna otra sección fecha la versión. Inventario de la línea base de Elaboration It-1 (seis diagramas, todos con fuente validada e incrustada):

- **Vista de Casos de Uso** — priorización de los 12 UC por significancia arquitectónica con las fases de validación de Elaboration It-1 (insumo de planificación del Project Manager); la Volatilidad citada es la columna única del Use-Case Model.
- **Vista Lógica** — diagrama de componentes por interfaz: cuatro subsistemas por eje de cambio (COMP-002, COMP-003, COMP-004, COMP-007) + dos mecanismos transversales (COMP-005, COMP-006), con los contratos impuestos por la especificación V3 de los UC volátiles.
- **Vista de Proceso** — tres diagramas de secuencia de los escenarios arquitectónicamente significativos: UC-001 con su flujo A1 de reintento (FR-013, AC-005, R003), UC-005 con la transacción única de dato y rastro (CON-008, NFR-003) y UC-011 con la lectura LDAP y los huecos en blanco (R001), más las declaraciones de concurrencia del runtime único.
- **Vista de Implementación** — mapa de la solución contra el árbol medido del repositorio: host desplegable único (`src/Portal`) + biblioteca por subsistema, pruebas con los sustitutos de CON-027, CI sin despliegue.
- **Vista de Despliegue** — topología de dos servidores separados (portal y base de datos) confirmada por el stakeholder (ADR-005), nodo de identidad ajeno al proyecto, sustitutos en desarrollo.
- **Vista de Datos** — cuatro familias en PostgreSQL 18 con sus invariantes en el dato (idempotencia única, par por día natural, no-borrado de noticias, tabla de categoría de dos columnas) y las casas del dato (CON-004, CON-012).
- **Vistas de tamaño, calidad y trazabilidad** — objetivos medibles (NFR-001, NFR-002, AC-003), tácticas por atributo y el grafo de aristas por componente.

Los mecanismos de diseño derivados de los mecanismos de análisis viven en Architectural Goals and Constraints; las decisiones registradas (ADR-001 a ADR-008) también.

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
| CON-004 a CON-011 | Reglas de negocio fijadas (CON-004, CON-005, CON-006, CON-007, CON-008, CON-009, CON-010, CON-011) que el núcleo impone en el servidor — nunca convenciones de pantalla |

### Mecanismos de análisis

| Mecanismo | Capacidad que aporta | Propiedades exigidas | Producto/equipo declarado |
|---|---|---|---|
| Persistencia | almacenamiento transaccional de fichajes, noticias, categorías y auditoría | ACID por operación; marcas en UTC (CON-015); rastro de auditoría no destructivo; backup por la práctica existente de Infraestructura (CON-031) | PostgreSQL 18 (CON-019) |
| Identidad y federación | autenticar al empleado y a RRHH, aportar la identidad autenticada (sAMAccountName) y la pertenencia al grupo HR | token OIDC validado en el servidor; rol leído de claims (CON-020, CON-026); credenciales en configuración (CON-027); sustitutos en desarrollo | Keycloak + Active Directory (externos, ya funcionando — CON-020, CON-001) |
| Seguridad: autorización | dos niveles (Empleado / Personal de RRHH) evaluados en el servidor en cada operación de escritura y en cada UC de gestión | evaluación por pertenencia al grupo HR de AD, heredable al empleado (CON-026) | claims de Keycloak que federan AD |
| Auditoría | registro uniforme de quién, cuándo — y valor anterior y motivo solo en correcciones de fichaje — legible directamente de la base de datos | escritura en la misma transacción de la operación; alcance = lista cerrada de NFR-003: publicar, editar y despublicar noticias, cambio de categoría de trabajador, corrección/inserto de fichaje (valor anterior y motivo solo aquí); destacar y quitar el destacado NO se auditan (decisión del stakeholder en la revisión LCO); sin pantalla de consulta (CON-008, NFR-003) | tablas del propio PostgreSQL |
| Conectividad del cliente web (reintento del fichaje) | proteger la pulsación del fichaje con la red caída y reintentarla hasta 5 min | localStorage + clave de idempotencia + marca de tiempo del cliente; sin framework de cliente ni service worker (FR-013, CON-018, CON-025) | navegadores corporativos Chrome/Edge |
| Integración REST | contrato de API por subsistema que consume la Capa de Presentación Razor | endpoints con identidad y autorización incluidas; detalle en Elaboration (CON-017) | API REST .NET 10 |

### Mecanismos de Diseño (Elaboration It-1)

Mecanismos de análisis vigentes (Inception) → mecanismos de diseño (Elaboration It-1). Cada análisis se vuelve concreto: la capacidad y las propiedades exigidas se conservan; la forma de la solución se especifica hasta el límite donde empieza el detalle del Designer (los contratos REST, los nombres de clase y los INT-NNN del Design Model). A ningún mecanismo se le añade un producto no declarado.

```plantuml
@startuml Portal_SAD_Mechanisms
title Mecanismos de diseño — interfaces de mecanismo, anfitrión y forma del reintento (Elaboration It-1)
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
top to bottom direction

package "COMP-005 «Integración de Identidad» — mecanismo transversal" #DAE8FC {
  interface "Contexto de identidad autenticada\n(CON-020, CON-026)" as IM1 {
    + GetCurrentEmployee(): SesionAutenticada
    + IsGrupoHR(): boolean
    + GetSAMAccountName(): string
  }
  interface "Lectura LDAP del directorio (CON-001, CON-012)\nsolo lectura" as IM2 {
    + SearchDirectory(filters): TarjetaDirectorio[]
    + GetFullName(sAMAccountName): string
  }
  class "Keycloak <<externo al proyecto>>\n(CON-020: cliente OIDC ya registrado)" as KC #FDEBD0
  class "Active Directory <<externo al proyecto>>\n(CON-001: sin modificar)" as AD #FDEBD0
}

package "COMP-006 «Registro de Auditoría» — mecanismo transversal" #E1D5E7 {
  interface "Entrada uniforme del rastro (NFR-003 — lista cerrada)" as IM3 {
    + Record(entryTrail): void
  }
  note right of IM3
    Misma transacción de la operación; sin
    pantalla de consulta: lectura directa de
    la base (NFR-003). Destacar y quitar el
    destacado NO escriben rastro (decisión
    del stakeholder).
  end note
}

package "Contratos REST de los subsistemas (CON-017) — los detalla el Designer" #D5E8D4 {
  interface "API de fichajes — COMP-002" as IM4 {
    + RegistrarFichaje(cmd): Confirmacion
    + CorregirOInsertar(cmd): Resultado
    + ExportarCsv(mes): CsvStream
    + Historico(sAMAccountName, mes): Fila[]
    + FichajesDeTodos(mes): Fila[]
  }
}

package "Capa de Presentación — Razor Pages (CON-018, CON-030)" {
  class "ClockRetryBuffer — script de página del fichaje" as M6 <<página>> {
    - pending: {marcaCliente, claveIdempotencia, payload}
    - windowMinutes = 5
    + RetryPost()
    - OnDuplicateKeyAccepted(): misma confirmación
  }
  note bottom of M6
    Único estado de cliente del portal (FR-013):
    localStorage sin service worker ni framework
    (CON-018, CON-025). El servidor arbitra la
    deduplicación por clave (CON-007, FR-013).
  end note
}

IM4 ..> IM1 : identidad por operación
IM4 ..> IM2 : FullName de la exportación (CON-012)
IM4 ..> IM3 : rastro de correcciones e insertos (CON-008)
IM1 --> KC : validación OIDC — llamada interna a la red (CON-021)
IM2 --> AD : LDAP de solo lectura
M6 ..> IM4 : POST con marca del cliente + clave (FR-013)

note bottom of IM4
  La conversión Europe/Madrid → UTC ocurre en este
  límite (CON-015, ADR-008): la marca del cliente se
  acepta y se guarda en UTC; el portal muestra
  Europe/Madrid. Sin actor de tiempo ni tarea programada
  en el alcance.
end note

note bottom of KC
  La numeración INT-NNN de los contratos la asigna
  el Designer en el Design Model; aquí las
  interfaces nombran el límite, no el identificador.
end note
@enduml
```

| Mecanismo de análisis | Capacidad | Propiedades exigidas (vigentes) | Forma de diseño en Elaboration | Anfitrión |
|---|---|---|---|---|
| Identidad y federación | autenticar al empleado y a RRHH, aportar la identidad autenticada | token OIDC validado en servidor; rol de claims (CON-020, CON-026); credenciales en configuración (CON-027); sustitutos en desarrollo | Interface «Contexto de identidad autenticada» con tres operaciones (identidad del empleado, pertenencia al grupo HR, sAMAccountName para CON-004) + interface «Lectura LDAP del directorio» de solo lectura (seis atributos, huecos permitidos por R001/CON-011). Los sustitutos OIDC y LDAP de CON-027 se sitúan tras ESTAS interfaces: el equipo prueba contra sustitutos sin tocar el resto del sistema | COMP-005 |
| Seguridad: autorización | dos niveles evaluados en servidor en cada operación de escritura | pertenencia al grupo HR de AD, heredable al empleado (CON-026), sin matriz de roles | No abre interface propia: la evaluación vive dentro del «Contexto de identidad autenticada» (IsGrupoHR) y la aplica cada componente anfitrión en su operación de escritura; la presentación oculta las entradas por guard (CON-026) pero la decisión es de servidor | COMP-005 (contexto) + cada componente anfitrión |
| Auditoría | registro uniforme de quién, cuándo — y valor anterior y motivo solo en correcciones de fichaje — legible directamente de la base | escritura en la misma transacción de la operación; alcance = lista cerrada de NFR-003; destacar/quitar destacado NO se rastrean; sin pantalla de consulta | Interface única «Entrada uniforme del rastro» con una operación; el rastro se compone en la misma transacción que la operación negocial — invariante de ADR-003. Los cuatro componentes anfitrión la consumen (ver diagrama). Las variantes de formato (valor anterior + motivo solo en la corrección) son campos NULOS para las fuentes que no los llevan | COMP-006 |
| Integración REST | contrato de API por subsistema que consume la Presentación | endpoints con identidad y autorización incluidas; detalle en Elaboration (CON-017) | Interface «API de fichajes» de COMP-002 dibujada como forma: cinco operaciones que cubren UC-001 a UC-005 (registrar con marca del cliente, corregir/insertar con valor anterior y motivo, exportar CSV con la fila por día natural de CON-007, histórico mensual propio, fichajes de todos). El detalle de endpoints el Designer lo fija en el Design Model | COMP-002 (forma análoga en COMP-003, COMP-004, COMP-007) |
| Conectividad del cliente web (reintento del fichaje) | proteger la pulsación con la red caída y reintentarla hasta 5 minutos | localStorage + clave de idempotencia + marca de tiempo del cliente; sin framework de cliente ni service worker (FR-013, CON-018, CON-025) | Forma «interrupción» en el buffer de reintento del script de página (estado: marca del cliente + clave + payload; ventana 5 min; el POST repetido recibe LA MISMA confirmación — no un error — porque la deduplicación es un éxito con resultado conocido: FR-013, una acción una cola una entidad) — la única variante de todo el catálogo | Capa de Presentación (ACL-003 del Design Model) |
| Persistencia | almacenamiento transaccional de las cuatro familias | ACID por operación; marcas en UTC (CON-015); rastro no destructivo; backup de STK-003 (CON-031) | Se concreta como ADR-003 vigente y en el esquema físico que el Database Designer fija en el Design Model [el trigger del artefacto Data Model no se dispara: el dato queda inline en el Design Model según DC §5.2]. Sin decisión de producto nueva: PostgreSQL 18 declarado (CON-019) | PostgreSQL 18, nodo Windows Server B (ADR-005) |

### Registro de decisiones arquitectónicas (ADRs)

Las decisiones del esbozo candidata, cada una anclada en restricciones declaradas del stakeholder. La tabla se amplía en Elaboration con las decisiones que emerjan del diseño detallado.

| ADR | Contexto | Decisión | Alternativas consideradas | Consecuencias |
|---|---|---|---|---|
| ADR-001 Estilo arquitectónico | 200 usuarios, 3 oficinas, accesible solo por intranet (CON-024), operación por Infraestructura que aceptó UNA aplicación nueva sobre su parque (CON-003), sin 24/7 (NFR-002), 12 UC Must, sin objetivos de throughput declarados | Una única aplicación .NET 10 monolítica modular en un mismo runtime: cuatro subsistemas por eje de cambio — COMP-002 «Registro de Jornada», COMP-003 «Ciclo de Vida de Noticias», COMP-004 «Lectura de Directorio», COMP-007 «Categoría del Trabajador» (re-partición del SAD#F1, sobre la columna de Volatilidad del Use-Case Model) —, con COMP-005 «Integración de Identidad» y COMP-006 «Registro de Auditoría» como mecanismos transversales y la presentación como capa de empaquetado; límites por interfaz; desplegada como un artefacto | (a) Servicios distribuidos por familia de datos: descartada — añade nodos que operar y modos de fallo sin necesidad declarada; (b) dos aplicaciones (RRHH frente a empleado): descartada — duplica el dato y rompe el canal único que persiguen BG-001 y BG-002; (c) servicios con sincronización programada: descartada — no hay actor de tiempo en el alcance; (d) subsistemas nombrados por capa o por familia de datos (partición It-1): corregida por el Reviewer (SAD#F1) — un límite por capa obliga a tocar todos los subsistemas cuando cambia una sola regla volátil | Despliegue único a cargo de Infraestructura (CON-028); las interfaces internas dejan preparada una extracción futura si la escala cambiara; la topología no exige balanceo ni clúster para NFR-002 |
| ADR-002 Identidad y seguridad | Keycloak YA funciona federando AD (CON-020), cliente OIDC registrado con credenciales en poder del equipo (CON-002), AD no modificable (CON-001), autorización de dos niveles por grupos de AD (CON-026) | Autenticación delegada en Keycloak con validación del token en el servidor; autorización leída de los claims (grupo HR) y evaluada en el servidor en cada escritura; LDAP de AD solo lectura, aislado tras la interfaz de COMP-005 (mecanismo transversal desde la re-partición); credenciales solo en configuración (CON-027) | (a) Usuarios y contraseñas propias en la BD: descartada — crea una segunda casa del dato de persona (viola CON-012); (b) autenticación directa contra AD sin Keycloak: descartada — CON-020 fija Keycloak como cliente OIDC; (c) roles propios gestionados por el portal: descartada — CON-026 fija grupos de AD y prohíbe matriz de roles | El portal no despliega ni opera identidad (CON-020, CON-021); el desarrollo se prueba contra sustitutos (CON-027); la superficie de R001 queda confinada a la lectura LDAP a través de la interfaz de COMP-005 |
| ADR-003 Persistencia y auditoría | PostgreSQL 18 declarado, instalado y parcheado por Infraestructura (CON-019), backup cubierto por su práctica existente (CON-031), auditoría obligatoria sin pantalla de consulta (NFR-003), sin migración de datos (CON-029) | Una sola base de datos con las cuatro familias (fichajes y correcciones, noticias, categoría del trabajador, rastro de auditoría); el rastro se escribe en la misma transacción de la operación, con el alcance de la lista cerrada de NFR-003 — destacar y quitar el destacado NO se rastrean (decisión del stakeholder en la revisión LCO); ningún borrado de noticias (FR-009) ni sobrescritura del fichaje original (CON-008) | (a) Motor de auditoría separado: descartado — la lectura es directa de la misma base (NFR-003) y dos motores no aportan beneficio declarado; (b) persistencia en ficheros u hojas: descartada — contradice BG-002 y NFR-003; (c) otro RDBMS: excluido por CON-019 | Una transacción única cubre dato y rastro (invariante); el esquema físico lo fija el Diseñador de Base de Datos en Elaboration; el parche de PostgreSQL flota con la mayor fijada (CON-019) |
| ADR-004 Presentación y cliente | Razor Pages declarado sin SPA (CON-018), diseño a medida obligatorio con autoridad sobre la capa visual (CON-030), navegadores Chrome y Edge actuales (CON-025), NFR-001 de 3 s / 1 s medido como lo vive el empleado | Páginas Razor server-side con un único script a nivel de página (el de fichaje: localStorage, clave de idempotencia y reintento del POST — FR-013); cero framework de cliente ni router de cliente; la presentación es capa de empaquetado, no subsistema (SAD#F1) | (a) SPA con framework de cliente: excluida por el stakeholder (Scope Statement, CON-018); (b) PWA o service worker para trabajar sin red: excluida — el alcance solo pide el reintento del fichaje; (c) caché local del directorio o de las noticias: excluida (Scope Statement) | El HTML server-side es la vía natural del umbral de 3 s de NFR-001 (payload mínimo); solo la página de fichaje lleva estado en el navegador; el diseño a medida se implementa tal cual, sin decisiones de UI por parte de la arquitectura |
| ADR-005 Topología de despliegue | La Vista de Despliegue candidata dibuja dos Windows Server del parque interno que Infraestructura ya opera: uno para el portal (.NET 10, CON-003) y otro para PostgreSQL 18 (CON-019); alternativa de un solo servidor con ambos roles en consideración — la decisión es del stakeholder porque los dos servidores son máquinas que Infraestructura opera | Topología de dos servidores separados (portal y base de datos), adoptada por el stakeholder: «Dos servidores separados (portal y base de datos). Así lo ha configurado Infra» | Un único servidor con ambos roles: menos nodos que operar, pero sin separación de la base de datos — descartada | Los dos nodos ya existen en el parque de STK-003 (CON-003, CON-019); separar la base de datos del portal permite mantener cada rol sin afectar al otro; el despliegue, la monitorización y el parcheo siguen de Infraestructura (CON-028); el backup de la instancia la cubre su práctica existente (CON-031) |
| ADR-006 Re-partición por eje de cambio (It-2) | La revisión LCO It-1 rechazó la partición It-1 por capa (Presentación / Aplicación / Integración) y por familia de datos (SAD#F1, Major); insumo corregido: la columna de Volatilidad del Use-Case Model (High en UC-001, UC-004, UC-005, UC-011) | La Vista Lógica se re-parte sobre el eje de cambio: un subsistema por cúmulo de reglas volátiles declaradas, nombrado por lo que encapsula — «Registro de Jornada» (FR-013, CON-004..CON-008), «Ciclo de Vida de Noticias» (CON-009, FR-008, FR-009), «Lectura de Directorio» (CON-001, CON-012, R001), «Categoría del Trabajador» (CON-010, CON-012) —; identidad y auditoría pasan a mecanismos transversales. COMP-001 se retira (sus pantallas van a la capa; su script a la mitad cliente de UC-001) y COMP-007 entra | (a) Mantener la partición por capa: descartada — era el defecto SAD#F1; (b) fusionar «Lectura de Directorio» y «Categoría del Trabajador» en un directorio de lectura-escritura: descartada — COMP-004 queda superficie de solo lectura (CON-001) y la única escritura sobre una persona (UC-012) encapsula su propia regla de cambio (lista cerrada CON-010) | La superficie AD es de solo lectura y R001 queda confinada a la interfaz de COMP-005; la lista cerrada de categorías vive en UN subsistema; el Designer de Elaboration hereda cuatro límites justificados por un UC volátil cada uno |
| ADR-007 Formas de mecanismo (Elaboration It-1) | Los mecanismos de análisis de Inception piden la forma concreta: cada análisis se vuelve la capacidad, las propiedades y la forma de la solución — sin producto nuevo no declarado | Cuatro interfaces de mecanismo (contexto de identidad con identidad/IsGrupoHR/sAMAccountName, lectura LDAP de solo lectura, entrada uniforme del rastro con una sola operación, API de fichajes con cinco operaciones que cubren UC-001 a UC-005) — los sustitutos OIDC y LDAP de CON-027 se sitúan tras ESTAS interfaces —, más el buffer de reintento del script de página (estado: marca del cliente + clave + payload; ventana 5 min; el POST repetido con LA MISMA clave recibe LA MISMA confirmación: la deduplicación es un éxito con resultado conocido) — la única forma «interrupción» del catálogo | (a) Formas con productos concretos no declarados: descartada — ningún producto entra donde el stakeholder no declaró uno; (b) una operación de rastro por tipo de operación: descartada — la lista cerrada de NFR-003 fija el alcance y la forma, no la multiplicación de entradas; (c) estado de reintento en el servidor: descartado — FR-013 sitúa la cola en el navegador y CON-012 prohíbe la segunda casa del dato | El Designer hereda formas concretas, no esbozos; los INT-NNN y los endpoints finos los fija él en el Design Model; el buffer de reintento (CON-018) es la única pieza de cliente con estado de todo el portal |
| ADR-008 Zona horaria en el límite REST (Elaboration It-1) | CON-015 (guardar en UTC, mostrar en Europe/Madrid) con la marca de tiempo del cliente de FR-013 que cruza el límite REST ya formada; CON-014 (zona horaria única) elimina la normalización entre oficinas | La conversión Europe/Madrid → UTC ocurre en el límite REST de cada biblioteca de subsistema — la marca del cliente se acepta y se guarda en UTC; ni la presentación ni la base de datos hacen conversión: la presentación no decide y la base recibe marcas ya convertidas | (a) Conversión en la presentación: descartada — la presentación es empaquetado sin lógica negocial; (b) conversión en la base: descartada — la base es forma declarada y recibe; (c) normalización multizona: descartada — CON-014 no hay caso | La marca del cliente es la única pieza que cruza el límite REST ya formada (nota de la Vista de Despliegue); el formato HH:mm de CON-006 es de la exportación de COMP-002 y se aplica al leer, no al guardar |

## Use-Case View
Priorización de los 12 UC por significancia arquitectónica (riesgo + cobertura + criticidad) — insumo de planificación para el Project Manager; la columna Volatilidad citada es la publicada en la encuesta del Use-Case Model, fuente única. Los cuatro UC de Volatilidad High (UC-001, UC-004, UC-005, UC-011) conducen la arquitectura y sus realizaciones e interfaces son lo que los diagramas de la Vista de Proceso validan. La secuenciación en fases es la de Elaboration It-1: el primer fichaje con red real cortada y el primer directorio contra el sustituto LDAP (ambos bancos de ensayo de ADR-006 y ADR-008), después el bloque de reglas volátiles (CON-004..CON-008), después las escrituras auditadas y por último las lecturas estables.

Priorización de los 12 UC por significancia arquitectónica (riesgo + cobertura + criticidad) — insumo de planificación para el Project Manager; la columna Volatilidad citada es la publicada en la encuesta del Use-Case Model, fuente única (corrige Use-Case Model#F1). Los cuatro primeros conducen la arquitectura de Elaboration.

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

Cobertura: los 12 UC del Use-Case Model quedan realizados por los cuatro subsistemas COMP-002 a COMP-007 (tabla Traceability); COMP-005 y COMP-006 son mecanismos transversales que no realizan UC — identidad y rastro sirven a los que sí los realizan. El alcance del rastro es la lista cerrada de NFR-003: destacar y quitar el destacado no se auditan (decisión del stakeholder en la revisión LCO).

```plantuml
@startuml Portal_SAD_UseCaseView
title Vista de Casos de Uso — priorización por significancia arquitectónica y fases de validación de Elaboration It-1
skinparam shadowing false
left to right direction
skinparam packageStyle rectangle

actor "Empleado / RRHH\n(STK-004 / STK-001, CON-026)" as ACT

rectangle "Fase 1 — primer fichaje + primer directorio\n(bancos de ensayo de ADR-006 y ADR-008, R003)" #D5E8D4 {
  usecase "UC-001 Fichar entrada o salida\ncon flujo A1 (FR-001, FR-013, AC-005, R003)" as UC001
  usecase "UC-011 Buscar en el directorio\n(FR-011, AC-003, R001)" as UC011
}

rectangle "Fase 2 — el bloque de reglas volátiles de fichajes\n(volatilidad High declarada: UC-004, UC-005)" #FFF2CC {
  usecase "UC-004 Exportar CSV\n(FR-004, CON-004, CON-005, CON-006, CON-007)" as UC004
  usecase "UC-005 Corregir o insertar\n(FR-005, CON-008, NFR-003)" as UC005
}

rectangle "Fase 3 — escrituras auditadas de noticias y categoría\n(NFR-003: COMP-006, CON-026)" #DAE8FC {
  usecase "UC-007..UC-010 Ciclo de vida de noticias\n(FR-007..FR-010, CON-009)" as UC610
  usecase "UC-012 Asignar categoría\n(FR-012, CON-010, CON-012)" as UC012
}

rectangle "Fase 4 — lecturas estables" #F5F5F5 {
  usecase "UC-002 Histórico mensual (FR-002)" as UC002
  usecase "UC-003 Fichajes de todos (FR-003)" as UC003
  usecase "UC-006 Leer noticias (FR-006)" as UC006
}

ACT --> UC001
ACT --> UC002
ACT --> UC003
ACT --> UC004
ACT --> UC005
ACT --> UC006
ACT --> UC011
ACT --> UC012

note bottom of UC001
  Los cuatro UC de Volatilidad High (columna del Use-Case Model,
  fuente única) conducen la arquitectura: UC-001, UC-004, UC-005,
  UC-011. Sus realizaciones y las interfaces que los componen son
  lo que los diagramas de la Vista de Proceso validan.
end note

note as N_POC
  La Prueba de Concepto Arquitectónica NO se dispara esta iteración
  (oráculo DC §5.2): la estrategia de R003 es de Test Designer (casos
  del flujo A1 con la red real cortada, CON-025) y la de R001 es la
  lectura contra el sustituto LDAP con entradas vacías (CON-027).
end note
@enduml
```

## Logical View
La descomposición sigue el eje de cambio declarado, no la lista de funciones ni las capas: cuatro subsistemas nombrados por lo que encapsulan, más dos mecanismos transversales. El límite entre subsistemas es siempre por interfaz — REST del portal (CON-017), contexto de identidad autenticada (CON-020, CON-026), entrada uniforme del rastro (NFR-003), lectura LDAP del directorio (CON-001, CON-012); ninguna dependencia de clase a clase cruza subsistema. La casa única del dato de persona (CON-012) sostiene la forma: COMP-005 vive aislado porque AD es de solo lectura y todo consumo pasa por su interfaz. El eje de cambio se lee de la columna Volatilidad del Use-Case Model (fuente única): High en UC-001, UC-004, UC-005, UC-011.

```plantuml
@startuml Portal_SAD_LogicalView
title Vista Lógica — descomposición por eje de cambio: 4 subsistemas + 2 mecanismos transversales (interfaces = contratos)
skinparam componentStyle rectangle
skinparam shadowing false
top to bottom direction

actor "Navegador corporativo\n(Chrome / Edge, CON-025)" as BR

package "Capa de Presentación — Razor Pages\nempaquetado, no subsistema (CON-018, CON-030)" {
  component "Pantallas de los 12 UC\n+ script de fichaje (FR-013):\nlocalStorage, idempotencia,\nreintento ≤ 5 min" as PRES <<capa>>
}

package "Aplicación — un único runtime .NET 10 (CON-003, CON-016, CON-017)" {

  component "COMP-002\nRegistro de Jornada" as COMP002 <<subsystem>>
  component "COMP-003\nCiclo de Vida de Noticias" as COMP003 <<subsystem>>
  component "COMP-004\nLectura de Directorio\n(solo lectura)" as COMP004 <<subsystem>>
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

BR ..> PRES : usa (CON-025)
PRES ..> IREST : consume

COMP002 - IREST : provee
COMP003 - IREST : provee
COMP004 - IREST : provee
COMP007 - IREST : provee

PRES ..> IAUT : consume
COMP002 ..> IAUT : consume
COMP003 ..> IAUT : consume
COMP007 ..> IAUT : consume

COMP006 - IAUD : provee
COMP002 ..> IAUD : escribe rastro (lista cerrada NFR-003)
COMP003 ..> IAUD : escribe rastro (lista cerrada NFR-003)
COMP007 ..> IAUD : escribe rastro (asignación, NFR-003)

COMP005 - ILDAP : provee
COMP004 ..> ILDAP : consume

COMP002 ..> COMP007 : columna WorkerCategory (CON-006, CON-011)
COMP004 ..> COMP007 : columna de categoría y filtro (CON-011)

COMP002 --> PGDB : fichajes y correcciones (CON-007, CON-008)
COMP003 --> PGDB : noticias — nunca se borran (FR-009)
COMP007 --> PGDB : categoría (tabla de 2 columnas, CON-012)
COMP006 --> PGDB : rastro de auditoría (NFR-003)

COMP005 ..> KC : redirect OIDC —\nllamada dentro de la red (CON-021)
COMP005 ..> AD : LDAP, solo lectura (CON-001)

note right of COMP002
  Contratos impuestos por la V3 de los UC (E1 2026-12-10):
  UC-004 — una fila por empleado y día natural (CON-007),
  el día incompleto se exporta con ClockOut y HoursWorked
  vacíos (CON-005), EmployeeId = sAMAccountName (CON-004).
  UC-005 — el original nunca se sobrescribe (CON-008), el
  foco captura valor anterior + motivo (CON-008), rastro
  por COMP-006; inserto de ambos extremos en una operación.
  UC-001 — marca del cliente + idempotencia en el POST (FR-013).
end note

note right of COMP004
  Contratos impuestos por la V3 de UC-011 (E1 2026-12-10):
  huecos de AD y sin categoría se muestran como guión,
  sin valor inventado (CON-011, CON-013); búsqueda con
  valor exacto de extensión; superficie SOLO LECTURA (CON-001).
  R001 queda confinada a esta superficie vía ILDAP (CON-001, CON-012).
end note

note right of COMP003
  Invariante global CON-009 impuesta en la transacción.
  No-borrado al despublicar (FR-009). La auditoría del
  destacado NO se exige (lista cerrada de NFR-003).
end note

note right of COMP007
  La única escritura del portal sobre una persona (UC-012):
  lista cerrada de cuatro valores (CON-010), tabla local de
  dos columnas (CON-012), sin categoría = guión (CON-011).
end note

note right of COMP005
  Mecanismo transversal: autenticación OIDC delegada (CON-020),
  rol leído de claims (CON-026), LDAP de lectura tras su interfaz;
  credenciales solo en configuración, sustitutos en pruebas (CON-027).
  Los sustitutos OIDC y LDAP de CON-027 se sitúan tras
  estas interfaces: el equipo prueba contra sustitutos
  sin tocar el resto del sistema.
end note

note right of COMP006
  Mecanismo transversal: entrada uniforme del rastro, escrita
  en la misma transacción de la operación; lista cerrada de
  NFR-003; sin pantalla de consulta — lectura directa de la base.
end note
@enduml
```

Reglas que el núcleo impone en el servidor (nunca convenciones de pantalla): la marca del cliente con idempotencia y el par único por empleado y día (FR-013, CON-007) y el original conservado, con valor anterior y motivo, en COMP-002 (CON-008); la invariante CON-009 y el no-borrado de FR-009 en COMP-003; la lista cerrada de categorías y la tabla de dos columnas (CON-010, CON-012) en COMP-007; los huecos en guión sin valor inventado (CON-011, CON-013) y la pureza de solo lectura (CON-001) en COMP-004. El alcance de la auditoría es la lista cerrada del stakeholder en NFR-003: destacar y quitar el destacado NO se auditan — decisión del stakeholder registrada en la revisión LCO. Los ocho contratos V3 del System Analyst (2026-12-10) quedan asignados por el diagrama y por las notas del diagrama: COMP-002 cubre la fila por día natural (CON-007) y la fila incompleta con ClockOut y HoursWorked vacíos (CON-005) de UC-004, el original conservado con valor anterior y motivo y el inserto de ambos extremos en una operación de UC-005, y el POST con marca del cliente e idempotencia de UC-001; COMP-004 cubre los guiones y la búsqueda con valor exacto de extensión de UC-011. El inserto en el borde del día sin cruzar la medianoche es la regla CON-007 aplicada a la ventana de la operación de UC-005: el par creado pertenece a un único día natural (una sola fila del CSV, CON-006).

## Process View
Uso en la Vista de Proceso: un único proceso de ejecución .NET 10 sirve el portal — no hay procesos concurrentes entre subsistemas, solo solicitudes concurrentes del mismo pool de navegadores (pico en los cambios de jornada, 200 empleados). No hay trabajos programados ni actores de tiempo en el alcance: la exportación CSV es bajo demanda de RRHH (CON-006). La única ejecución de fondo declarada es puramente de cliente: el script del reintento del fichaje (FR-013) — un POST con estado en localStorage, sin framework de cliente ni service worker (CON-018); nada que reconciliar del lado servidor. Los invariantes concurrentes se imponen en el núcleo con transacciones y unicidad: la clave de idempotencia es única (FR-013), la invariante de destacada se impone en la transacción (CON-009), el rastro de auditoría se escribe en la misma transacción de la operación según la lista cerrada de NFR-003.

```plantuml
@startuml Portal_SAD_UC001_Sequence
title UC-001 Fichar entrada o salida (FR-001) con flujo A1 de reintento (FR-013, AC-005)
skinparam shadowing false
actor "Empleado" as EMP
participant "Página Clock — widget\nACL-001 / ACL-002" as UI
participant "ClockPageScript\nACL-003 (script de página)" as SCR
participant "COMP-002\nRegistro de Jornada" as C2
participant "COMP-005\nContexto de identidad" as C5
database "PostgreSQL 18" as PG

EMP -> SCR : pulsa el botón visible (Clock In o Clock Out, FR-001)
SCR -> SCR : marca la hora exacta de la pulsación;\ngenera la clave de idempotencia (FR-013)

alt La red corporativa es operativa — flujo principal
  SCR -> C2 : POST { marcaCliente, claveIdempotencia, extremo }
  activate C2
  C2 -> C5 : identidad autenticada + rol (CON-020, CON-026)
  C5 --> C2 : sAMAccountName / no-RHH
  C2 -> C2 : par único por empleado y día natural (CON-007)
  C2 -> PG : INSERT con marcas en UTC (CON-015)
  C2 --> SCR : confirmación con la hora pulsada (NFR-001 < 1 s)
  deactivate C2
  SCR -> EMP : confirmación visible (CON-030)
else La red corporativa está caída — flujo A1 (FR-013)
  SCR -> SCR : guarda la pulsación en localStorage\n{ marca, clave, payload } — sin service worker (CON-018)
  loop reintento del POST hasta agotar la ventana de 5 minutos
    SCR -> C2 : POST con LA MISMA clave de idempotencia
    activate C2
    alt primera vez que el POST aterriza
      C2 -> PG : INSERT (marcas en UTC)
      C2 --> SCR : confirmación con la hora pulsada
    else POST ya procesado — duplicado
      C2 --> SCR : LA MISMA confirmación — deduplicación por clave,\nni error ni segundo registro (FR-013)
    end
    deactivate C2
  end
  SCR -> EMP : confirmación con la hora de la pulsación (AC-005)
end

note over C2
  El servidor acepta la marca del cliente (FR-013):
  el rastro registra lo que ocurrió, no cuándo el servidor lo recibió.
  UC-001 NO escribe rastro de auditoría: la lista cerrada de
  NFR-003 no incluye el fichaje del empleado.
end note
@enduml
```

El flujo principal aterriza la marca en menos de 1 segundo (NFR-001); el flujo A1 corre en segundo plano — no es una respuesta interactiva — acotado por la ventana de 5 minutos de FR-013 y verificado por AC-005 con la red corporativa real cortada. La deduplicación por clave de idempotencia es un éxito con resultado conocido: el POST repetido recibe la misma confirmación, no un error — una acción, una cola, una entidad, nada que reconciliar.

```plantuml
@startuml Portal_SAD_UC005_Sequence
title UC-005 Corregir o insertar un fichaje (FR-005) — validación, original conservado y rastro en la misma transacción
skinparam shadowing false
actor "Personal de RRHH\n(grupo HR de AD, CON-026)" as RRH
participant "CorrectionFormView\nACL-010 (foco de captura)" as UI
participant "COMP-002\nRegistro de Jornada" as C2
participant "COMP-005\nContexto de identidad" as C5
participant "COMP-007\nCategoría (FullName, CON-006)" as C7
participant "COMP-006\nEntrada uniforme del rastro" as C6
database "PostgreSQL 18" as PG

RRH -> UI : abre el foco desde Clocking report (pantalla derivada 4 — sancionada)

alt inserto por fichaje perdido del empleado
  RRH -> UI : inserta ambos extremos del par en una operación
else corrección de hora errónea con valor anterior
  RRH -> UI : corrige la hora — la vista muestra el valor anterior de solo lectura
end

UI -> C2 : POST { empleado, fecha, extremos, valorAnterior?, motivo }
activate C2
C2 -> C5 : identidad autenticada + rol (CON-020, CON-026)
C5 --> C2 : sAMAccountName de RRHH (grupo HR)
C2 -> C2 : validación de entrada: el par pertenece a UN solo día natural,\nningún extremo cruza la medianoche (CON-007)

alt validación fallida — extremo fuera del borde del día
  C2 --> UI : rechazo con la regla violada — nada se escribe
else validación correcta
  C2 -> C2 : carga el ORIGINAL — nunca se sobrescribe en su sitio (CON-008)
  C2 -> PG : transacción única: INSERT del fichaje corregido/insertado\n+ INSERT del rastro
  C2 -> C6 : entrada uniforme del rastro en LA MISMA transacción
  activate C6
  C6 --> C2 : rastro asentado { quién, cuándo, valor anterior, motivo } (CON-008, NFR-003)
  deactivate C6
  C2 -> C7 : FullName del empleado
  C7 --> C2 : nombre de AD vía LDAP (CON-012, solo lectura)
  C2 --> UI : confirmación — el par corregido queda en el histórico;\nel original solo vive en el rastro (CON-008)
end
deactivate C2

note over C6
  La lista cerrada de NFR-003 exige valor anterior y motivo
  SOLO en la corrección o inserto de fichaje — aquí se capturan.
  El rastro se lee directamente de la base: sin pantalla de consulta.
end note

note over C7
  La columna WorkerCategory y el FullName que la exportación
  UC-004 compone los trae COMP-002 por el DependsOn COMP-002 → COMP-007;
  sin categoría, el campo va vacío (CON-011).
end note
@enduml
```

La validez del par se impone en el servidor antes de escribir: el inserto en el borde del día sin cruzar la medianoche es la regla CON-007 aplicada a la ventana de la operación, y la inserción de ambos extremos del par en una operación produce un único par con un único día natural — una sola fila del CSV. La transacción única cubre dato y rastro: si la operación cae, el rastro no queda huérfano y si el rastro cae, la operación no queda sin él (invariante de ADR-003).

```plantuml
@startuml Portal_SAD_UC011_Sequence
title UC-011 Buscar empleados en el directorio (FR-011) — composición, huecos en blanco (R001), categoría
skinparam shadowing false
actor "Empleado / Personal de RRHH (CON-026)" as USR
participant "DirectoryView\nACL-007" as UI
participant "COMP-004\nLectura de Directorio" as C4
participant "COMP-005\nIntegración de Identidad\n(LDAP y contexto)" as C5
participant "COMP-007\nCategoría del Trabajador" as C7
participant "Active Directory (LDAP)\n<<externo>>\nsin modificar (CON-001)" as AD

USR -> UI : busca por nombre, departamento u oficina\n— o extensión con valor exacto (V3, E1)
UI -> C4 : GET búsqueda { filtros }
activate C4
C4 -> C5 : identidad autenticada (CON-020)
C5 --> C4 : identidad de la sesión

C4 -> C5 : consulta los seis atributos de solo lectura (CON-012)
activate C5
C5 -> AD : LDAP — bind con la cuenta de enlace (CON-027)
AD --> C5 : seis atributos + sAMAccountName (CON-004)
deactivate C5

alt atributo vacío en AD (superficie de R001)
  C5 --> C4 : atributo vacío
  C4 --> UI : hueco mostrado como guión, sin valor inventado (CON-011, CON-013)
else atributo relleno
  C5 --> C4 : atributo relleno
  C4 --> UI : atributo mostrado tal cual
end

C4 -> C7 : categoría del trabajador (el portal la posee — CON-012)
C7 --> C4 : valor o sin categoría
C4 --> UI : composición por tarjeta: seis campos de AD + columna WorkerCategory
deactivate C4

note over C4
  Búsqueda < 10 s (AC-003): la composición es una lectura
  LDAP + una lectura local de la tabla de dos columnas.
  Superficie SOLO LECTURA: el portal nunca escribe en AD
  (CON-001) — la única escritura sobre una persona es
  la categoría (UC-012, COMP-007).
end note

note over AD
  Los sustitutos LDAP de CON-027 se sitúan tras ILDAP
  («Lectura LDAP del directorio»); los valores reales los
  pone Infraestructura en el despliegue.
end note
@enduml
```

La composición del directorio valida la Vista Lógica (COMP-004 consume ILDAP y COMP-007 por interfaz) y la superficie de R001 queda donde la encierra la vista: en la lectura LDAP de COMP-005, cuya interfaz permite probar contra el sustituto de CON-027 con las entradas vacías declaradas — la conducta del sistema con el hueco (guión, CON-011) es la que el diagrama fija y el Test Designer la verifica con la red real y el sustituto.

## Deployment View
Topología de **dos servidores separados (portal y base de datos)**, adoptada y confirmada por el stakeholder (ADR-005; su respuesta literal: «Dos servidores separados (portal y base de datos). Así lo ha configurado Infra»): el portal despliega en el nodo Windows A del parque interno como único artefacto .NET 10 — los cuatro subsistemas (COMP-002..COMP-007) y los dos mecanismos (COMP-005, COMP-006) más la capa Razor en un mismo runtime, siguiendo ADR-001 —, con PostgreSQL 18 en el nodo B. Keycloak y AD corren en el nodo C y quedan fuera del despliegue del proyecto (CON-020, CON-001, CON-021): el portal solo configura cliente OIDC y cuenta LDAP, con valores reales que Infraestructura pone en el despliegue (CON-027). Despliegue, monitorización y parcheo en producción son de Infraestructura (CON-028); el backup de la instancia lo cubre su práctica existente (CON-031).

```plantuml
@startuml Portal_SAD_DeploymentView
title Vista de Despliegue — dos servidores separados (portal y base de datos), confirmado por el stakeholder (ADR-005)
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
    artifact "Portal del Empleado (.NET 10)\nhost desplegable único (ADR-001):\nCOMP-002..COMP-007 + capa Razor (12 UC)" as PORTAL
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
RAZOR .. PORTAL : REST del portal (CON-017)\nla marca del cliente cruza ESTE límite\ny se convierte a UTC en el servidor (ADR-008, CON-015)
APPSRV -- DBSRV : conexión interna
PORTAL -- PG : fichajes (UTC), noticias,\ncategoría (tabla de 2 columnas), rastro
APPSRV -- IDSRV : OIDC (CON-020) y LDAP (CON-001)

note bottom of PG
  Backup por la práctica existente de STK-003 (CON-031):
  sin diseño de backup en el proyecto.
  El rastro de auditoría se lee directamente de esta base
  por quien lo necesite — sin pantalla en el portal (NFR-003).
end note

note bottom of IDSRV
  Keycloak y AD: NO se despliegan ni se aprovisionan
  en este proyecto. En desarrollo y prueba el portal
  apunta a SUSTITUTOS (emisor OIDC de prueba y directorio
  LDAP de prueba, CON-027) montados en el entorno del
  equipo — jamás contra los reales. La validación contra
  los reales la hacen personas (Infraestructura con RRHH)
  antes del cierre de Elaboration (CON-027).
end note

note as N_CI
  CI del proveedor SCM (CON-022): corre build y tests,
  nunca despliega ni guarda datos o credenciales de
  producción. Despliega Infraestructura (CON-028).
end note
note bottom of INTRANET : N_CI
@enduml
```

Lectura de la vista: el navegador vive en el parque de oficinas y toca el portal SOLO por la red corporativa (CON-024); la marca del cliente del fichaje es la única pieza que cruza el límite REST ya formada — el servidor la convierte a UTC (CON-015, ADR-008) y la persiste; ninguna otra pieza de cliente guarda estado: noticias y directorio necesitan red (FR-013). El portal consume identidad y directorio dentro de la red (el redirect OIDC no cruza la frontera corporativa, CON-021). [OMITTED: Deployment Model — trigger no disparado: la topología es un nodo de aplicación + un nodo de base de datos + un nodo de identidad ajeno al proyecto, sin escenarios multi-entorno no triviales; esta Vista la cubre de forma completa (re-evaluado en Elaboration It-1, sigue sin dispararse).]

## Implementation View
Repositorio único, medido en el árbol real del repo (45 entradas, rama default): una solución `Portal.sln` — auto-sincronizada antes de build, la CI la cubre entera — con un **host desplegable** `src/Portal` (Program.cs + Pages/, Razor Pages — CON-003) más una biblioteca por subsistema y por mecanismo, y las pruebas en `tests/Portal.Tests`. La estructura fina de paquetes el Designer la fija en el Design Model; la vista fija el mapeo runtime y sus invariantes: ninguna referencia de clase cruzada entre bibliotecas de subsistemas — solo por interfaz (REST del portal CON-017, contexto de identidad, entrada uniforme del rastro, lectura LDAP) — y el host consume por interfaz. El diseño obligatorio (CON-030) vive en el repo en `docs/inputs/employee-portal-design.html` y es autoridad sobre la capa visual: la arquitectura lo preserva sin decidir UI.

```plantuml
@startuml Portal_SAD_ImplementationView
title Vista de Implementación — solución .NET 10 medida en el repositorio: host desplegable + biblioteca por subsistema
skinparam shadowing false
left to right direction
skinparam componentStyle rectangle

folder "Repositorio SCM — rama main (CON-022)" as REPO {
  file "Portal.sln\n(auto-sincronizada antes de build)" as SLN
  folder "src/" as SRC {
    component "src/Portal — HOST Razor Pages\nProgram.cs + Pages/ (pantallas de los 12 UC)\n+ wwwroot: script de fichaje ACL-003 (FR-013)\n<<desplegable único — ADR-001>>" as HOST
    artifact "Portal.Jornada\nCOMP-002" as JOR
    artifact "Portal.Noticias\nCOMP-003" as NOT
    artifact "Portal.Directorio\nCOMP-004 — solo lectura" as DIR
    artifact "Portal.Categorias\nCOMP-007" as CAT
    artifact "Portal.Identidad\nCOMP-005 — mecanismo" as IDE
    artifact "Portal.Auditoria\nCOMP-006 — mecanismo" as AUD
  }
  folder "tests/" as TESTS {
    artifact "Portal.Tests\n+ sustitutos OIDC y LDAP (CON-027)" as TST
  }
  folder "docs/" as DOCS {
    file "inputs/employee-portal-design.html\nCON-030 — autoridad visual" as DESIGN
    file "CONTRIBUTING.md\ncontrato de ramas y convenciones" as CONTRIB
  }
  file ".github/workflows/ci.yml\nbuild + tests en la CI alojada;\nnunca despliega, nunca guarda\ndatos ni credenciales de producción (CON-022)" as CIYML
}

HOST ..> JOR : REST del portal (CON-017)
HOST ..> NOT : REST del portal
HOST ..> DIR : REST del portal
HOST ..> CAT : REST del portal
JOR ..> IDE : contexto de identidad
JOR ..> AUD : rastro en la misma transacción
JOR ..> CAT : WorkerCategory (CON-006, CON-011)
NOT ..> IDE : contexto de identidad
NOT ..> AUD : rastro (NFR-003)
DIR ..> IDE : contexto + lectura LDAP (CON-012)
DIR ..> AUD : rastro de cambio de categoría
DIR ..> CAT : columna de categoría y filtro (CON-011)
CAT ..> IDE : contexto de identidad
CAT ..> AUD : rastro de asignación (NFR-003)
TST ..> IDE : pruebas contra sustitutos
TST ..> JOR
TST ..> NOT
TST ..> DIR
TST ..> CAT
DESIGN ..> HOST : la capa visual la fija el diseño (CON-030)
CIYML --> SLN : build + tests de toda la solución
CIYML ..> CONTRIB : el contrato gobierna las ramas

note bottom of HOST
  Host único desplegable: compila como EL artefacto que
  Infraestructura despliega en el nodo del portal (ADR-001,
  CON-028). Las pantallas de los 12 UC viven como páginas
  Razor aquí (CON-018); el único estado de cliente del portal
  es el script de la página de fichaje (FR-013).
end note

note bottom of JOR
  Ninguna referencia de clase cruzada entre bibliotecas de
  subsistemas: solo por interfaz — igual que la Vista Lógica.
  La estructura fina de paquetes la fija el Designer en el
  Design Model.
end note

note bottom of TST
  El equipo construye y prueba contra los sustitutos:
  emisor OIDC de prueba y directorio LDAP de prueba con
  entradas con el puesto o la extensión vacíos (CON-027).
end note
@enduml
```

El mapeo runtime sigue la Vista Lógica: el host consume los contratos REST de los cuatro subsistemas; Portal.Identidad y Portal.Auditoría los sirven a todos. Los sustitutos OIDC y LDAP de CON-027 viven como piezas de prueba en `tests/Portal.Tests`. La build y los tests corren en la CI alojada del proveedor SCM (CON-022): nunca despliega, nunca guarda datos o credenciales de producción — despliega Infraestructura (CON-028). ADR-008 añade la separación de la marca del cliente (CON-015) en este mapeo: la conversión Europe/Madrid → UTC ocurre en el límite REST de cada biblioteca de subsistema, no en la presentación.

## Data View
Cuatro familias de datos, todas en PostgreSQL 18 (CON-019), sin migración de datos (CON-029). La forma del esquema físico el Database Designer la fija en el Design Model (la Vista de Datos fija el mapeo por familia, las invariantes de transacción y la única casa de cada dato); este mapeo compone la base de datos que ADR-003 manda — una sola base con las cuatro familias — y las reglas de negocio en el dato:

```plantuml
@startuml Portal_SAD_DataView
title Vista de Datos — cuatro familias en PostgreSQL 18 (CON-019), mapeo por subsistema y casas del dato
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
top to bottom direction

package "PostgreSQL 18 (CON-019) — nodo Windows Server B (ADR-005)" as PGDB {

  package "Familia 1 — Fichajes y su régimen de correcciones (COMP-002)" #DAE8FC {
    class "TBL-001 Fichajes" as T1 {
      id_fichaje : PK
      sAMAccountName : varchar  (CON-004)
      extremo : enum { entrada, salida }
      marca_utc : timestamptz  (CON-015 — UTC)
      fecha_natural : date      (CON-007)
      clave_idempotencia : varchar UNIQUE  (FR-013)
      id_empleado_ad : varchar  (CON-012 — enlace, único campo de persona local en familia 1)
    }
    class "TBL-002 Rastro de correcciones de fichaje" as T2 {
      id_rastro : PK
      id_fichaje_original : FK
      valor_anterior : varchar  (CON-008)
      motivo : texto_libre
      autor, marca_utc : timestamptz
    }
  }

  package "Familia 2 — Noticias (COMP-003)" #D5E8D4 {
    class "TBL-003 Noticias" as T3 {
      id_noticia : PK
      titulo, cuerpo, fecha_publicacion, categoria : enum { General, RRHH, IT, Eventos }
      estado : enum { publicada, despublicada }  (FR-009 — nunca se borra)
      destacada : boolean  — invariante CON-009: max 1 en transacción
    }
  }

  package "Familia 3 — Categoría del Trabajador (COMP-007)" #E1D5E7 {
    class "TBL-004 CategoriaTrabajador" as T4 {
      id_empleado_ad : varchar PK  (CON-012 — enlace id de usuario de AD)
      categoria : enum { Full-time, Part-time, Contractor, Intern } NULL  (CON-010, CON-011)
    }
  }

  package "Familia 4 — Rastro de auditoría (COMP-006)" #FDEBD0 {
    class "TBL-005 RastroAuditoria" as T5 {
      id_rastro : PK
      operacion : enum { publicar, editar, despublicar, asignar_categoria }
      entidad, entidad_id
      autor, marca_utc (NFR-003 — autor + marca de tiempo en todos)
    }
  }
}

note bottom of T4
  La excepción del patrón: la única escritura sobre una
  persona. Dos columnas y NADA más (CON-012) — sin
  sincronización, sin reconciliación, sin conflicto.
  Los SEIS campos del directorio NO viven aquí:
  se leen de AD por LDAP a través de ILDAP (COMP-005).
end note

note bottom of T3
  Las categorías de noticia (General, RRHH, IT, Eventos) son
  las de FR-006 — distintas de las cuatro categorías de
  trabajador de CON-010 (TBL-004). Sin borrado (FR-009).
  Destacar NO escribe rastro (lista cerrada de NFR-003).
end note

note bottom of T1
  Un par nunca cruza la medianoche (CON-007): el par pertenece
  a una fecha_natural única y la fila del CSV se indexa por ella.
  El POST repetido con LA MISMA clave de idempotencia recibe
  LA MISMA confirmación — un solo registro (FR-013).
  La fila del día incompleto se EXPORTA con ClockOut y
  HoursWorked vacíos (CON-005): la semántica vive en la
  exportación, no en el dato.
end note

note bottom of T5
  Lista cerrada de NFR-003: publicación, edición y
  despublicación de noticias, cambio de categoría de trabajador,
  corrección/inserto de fichaje. Destacar y quitar el destacado
  NO se rastrean (decisión del stakeholder). Valor anterior y
  motivo SOLO en la corrección (CON-008) — TBL-002.
  La auditoría se lee directamente de la base: sin pantalla (NFR-003).
end note
@enduml
```

Lectura del mapeo: la fila del fichaje pertenece a un día natural y su clave de idempotencia es única — la deduplicación es un éxito con resultado conocido (el POST repetido recibe LA MISMA confirmación, FR-013); la fila incompleta se exporta con ClockOut y HoursWorked vacíos — la semántica de CON-005 vive en la exportación, no en el dato; ninguna noticia se borra (FR-009) y la invariante de destacada se impone en la transacción (CON-009); la tabla de categoría es la excepción del patrón: dos columnas y nada más (CON-012). Los seis campos del directorio no viven en la base: se leen de AD por LDAP a través de ILDAP (CON-001, CON-012) — no hay nada que auditar ahí. El esquema físico (tablas, índices, unicidad de idempotencia, TBL-001..TBL-005 como forma) lo fija el Database Designer en el Design Model de Elaboration [el trigger del artefacto Data Model no se dispara: el dato queda inline en el Design Model según DC §5.2].

## Size and Performance
Escala declarada: 200 empleados (STK-004) en 3 oficinas, pico esperado en los cambios de jornada, con la búsqueda de directorio exigida bajo 10 s del AC-003 y los picos resueltos con un runtime en un nodo (ADR-001: sin balanceo ni clúster) y la base de datos en otro (ADR-005). Objetivos declarados únicamente, medidos como los vive el empleado:

| Objetivo | Umbral | Táctica que lo hace posible |
|---|---|---|
| Carga de página (NFR-001) | < 3 s, desde la petición del navegador hasta la página mostrada y usable, incluido el script de la página de fichaje | HTML server-side de Razor Pages sin framework de cliente (CON-018): payload mínimo |
| Respuesta del fichaje (NFR-001) | < 1 s | registro con idempotencia en COMP-002 como operación de respuesta crítica; el objetivo de ingeniería del servidor respalda el umbral, no lo sustituye |
| Búsqueda en directorio (AC-003) | < 10 s | lectura LDAP por la interfaz de COMP-005, compuesta por COMP-004 con la columna de COMP-007 |

Sin objetivos de throughput declarados, no se fabrican otros: cualquier objetivo adicional exige un cambio. La verificación empírica corresponde a la cobertura de Test de Elaboration.

## Quality
| Atributo | Táctica arquitectónica en esta línea base | Refinamiento |
|---|---|---|
| Disponibilidad (NFR-002) | L-V 7:00-19:00, tolerancia a fallos dentro de la red: topología de 2 nodos gestionados (ADR-005) + identidad operada por STK-003, operación y parcheo de Infraestructura (CON-003, CON-028), backups confirmados (CON-031); no 24/7 | Vista de Proceso: runtime único, invariantes en transacción; análisis de fallos y de concurrencia completado en Elaboration It-1 |
| Auditabilidad (NFR-003) | COMP-006 único punto de escritura del rastro, en la misma transacción de la operación; alcance = lista cerrada del stakeholder (publicar, editar, despublicar, cambio de categoría, corrección/inserto de fichaje; destacar NO se audita — decisión del stakeholder en la revisión LCO) | detalle de tablas en Data View; transacción única dibujada en la Vista de Proceso (UC-005) |
| Seguridad | autenticación OIDC delegada en Keycloak (CON-020); dos niveles por grupos de AD evaluados en servidor (CON-026, arista a COMP-005); credenciales solo en configuración (CON-027); superficie AD de solo lectura tras la interfaz de COMP-005; exposición solo intranet (CON-024) | contratos API detallados por el Designer (Design Model) |
| Usabilidad | la capa visual la fija el diseño a medida obligatorio (CON-030) — la arquitectura lo preserva sin decisiones de UI | implementación fiel en Construction |
| Soportabilidad | parche flotante de PostgreSQL 18 (CON-019); pruebas contra sustitutos (CON-027); lectura directa de auditoría sin herramientas nuevas (NFR-003) | operación por Infraestructura (CON-028) |

Los objetivos numéricos y su escala viven en Size and Performance: un solo lugar para el hecho.

### Preparación del hito Lifecycle Architecture

Veredicto por criterio medido en la iteración de Elaboration en curso, sobre la evidencia de esta línea base. La sanción del hito es de la convocatoria de revisión de fin de iteración: este artefacto la prepara y no la declara.

| Criterio LCA | Veredicto medido | Evidencia |
|---|---|---|
| La visión del producto es estable | Pass | Vision sancionada por el stakeholder en las cuatro convocatorias LCO de Inception; cero Peticiones de Cambio abiertas en el tracker (medido en Elaboration It-1) |
| La arquitectura es estable | Pass | La partición por eje de cambio (ADR-001, ADR-006) absorbió la especificación completa de los UC volátiles sin re-partición. Los ocho contratos V3 del System Analyst y el consumo del Design Model de Elaboration It-1 — storyboard de navegación y once clases UI (ACL-001..ACL-011 del User-Interface Designer) — caen en las responsabilidades de contrato vigentes: las cuatro pantallas derivadas sancionadas aterrizan en piezas ya previstas (ACL-003 en el buffer de reintento de ADR-007, ACL-010 en la operación de corrección de UC-005, ACL-011 en el mensaje de sin conexión de FR-013). Seis vistas persistidas con diagramas incrustados; tabla Traceability coincidente con el grafo arista a arista |
| Los riesgos mayores crediblemente resueltos | Pass, por diseño y estrategia declarada | R001 confinada en la superficie de solo lectura tras ILDAP, con prueba contra el sustituto de entradas vacías (CON-027) y conducta fijada ante el hueco (CON-011, CON-013); R003 evitada con el mecanismo diseñado en COMP-002 (ADR-007: buffer de reintento, idempotencia como éxito con resultado conocido, marca del cliente) y los casos del Test Designer sobre Chrome y Edge con la red corporativa real cortada (CON-025); R005 es la cola humana declarada (CON-027 — remedio CON-032: otra iteración). La ruta empírica alternativa — prototipo arquitectónico — NO se activa: el disparador §5.2 de la Prueba de Concepto Arquitectónica, re-evaluado con el oráculo del Development Case en Elaboration It-1, no se dispara [OMITTED: Architectural Proof-of-Concept — sin riesgo técnico que exija validación empírica por prototipo: los dos riesgos técnicos del Risk List (R001, R003) ya llevan su retiro asignado a estrategias declaradas que no compiten con ninguna decisión de mecanismo pendiente] |
| Plan de construcción suficientemente detallado | Pass | La priorización de la Vista de Casos de Uso (cuatro fases: fichaje y directorio contra sustitutos, bloque volátil, escrituras auditadas, lecturas) es el insumo de planificación del Project Manager |
| Acuerdo de todos los stakeholders | Open | Pendiente de la convocatoria de revisión de fin de iteración — este artefacto no sanciona el hito |
| Gasto real vs planificado | Pass | Sin caja de tokens declarada (CON-023); la medición la registra el Project Manager al ocurrir |

Mediciones de custodia re-ejecutadas en la validación de esta iteración (Elaboration It-1):

- Grafo de trazas re-medido: 42 raíces Business, 114 nodos, cero etiquetas UNKNOWN; los doce UC con su componente y las tres derivaciones NFR con extremo (NFR-001 y NFR-002 → COMP-002, NFR-003 → COMP-006). Las tres marcas SUSPECT vigentes — R001 → UC-004 y R001 → UC-011 [DependsOn] — pertenecen al extremo cambiado por el System Analyst (la especificación V3 del Use-Case Model) y su custodia es del Project Manager sobre R001: ninguna toca un COMP-NNN ni exige revisión del Software Architect.
- Disparadores opcionales re-evaluados con el oráculo del Development Case en Elaboration It-1: Prueba de Concepto Arquitectónica y Modelo de Despliegue siguen sin dispararse — la Vista de Despliegue continúa cubriendo de forma completa la topología de dos servidores de ADR-005 [OMITTED: Deployment Model — topología de un nodo de aplicación, un nodo de base de datos y un nodo de identidad ajeno al proyecto, sin multi-entorno no trivial].
- Pila declarada reconciliada con la política de versiones vigente: .NET 10 (CON-016) y PostgreSQL 18 con el parche flotante y la mayor fijada (CON-019) coinciden pin a pin con ella — sin cambio en el SAD y sin versión compuesta.

Cuestiones de arquitectura abiertas — traspasos vigentes, ninguno defecto: el detalle de endpoints y la numeración INT-NNN los fija el Designer en el Design Model en curso; el esquema físico de TBL-001..TBL-005 lo fija el Database Designer (formas publicadas en la Vista de Datos); la construcción de los sustitutos OIDC y LDAP (CON-027) es del Implementer en Elaboration.

Resolución de riesgos en la arquitectura: R001 — la lectura LDAP de los seis atributos queda confinada tras ILDAP, con la conducta fijada (guión sin valor inventado, CON-011, CON-013) y verificable contra el sustituto con las entradas vacías declaradas; R003 — el mecanismo está diseñado y especificado en la Vista de Proceso (deduplicación por clave como éxito con resultado conocido, ventana de 5 minutos, marca del cliente aceptada), la verificación empírica es del Test Designer con la red cortada; R002, R004 y R005 no tienen trabajo arquitectónico: la comunicación es de STK-001, la verificación retrospectiva de BG-001 es de STK-001 fuera del proyecto y la cola humana contra los sistemas reales es la declarada en CON-027 y CON-032.

## Traceability
| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| COMP-002 | UC-001, UC-002, UC-003, UC-004, UC-005, CON-004, CON-005, CON-006, CON-007, CON-008, FR-013, NFR-001, NFR-002 | Realizes / Derives | COMP-005, COMP-006, COMP-007 (DependsOn) |
| COMP-003 | UC-006, UC-007, UC-008, UC-009, UC-010 | Realizes | COMP-005, COMP-006 (DependsOn) |
| COMP-004 | UC-011 | Realizes | COMP-005, COMP-006, COMP-007 (DependsOn) |
| COMP-005 | CON-001, CON-026 | Derives | — |
| COMP-006 | NFR-003 | Derives | — |
| COMP-007 | UC-012 | Realizes | COMP-005, COMP-006 (DependsOn) |

Custodia de trazas — completado del bloque volátil (2026-12-10, Elaboration It-1): la fila de COMP-002 citaba CON-004 y el grafo la pedía como arista — registrada ahora (la medición descendente del árbol la imprime). En la revisión del árbol, la arista CON-026 se adjudicó a su extremo correcto: pertenece a COMP-005 (el contexto de identidad es el que lleva la pertenencia al grupo HR por claims y cada subsistema anfitrión la aplica en su operación de escritura) y no a COMP-006 (que registra el rastro y no evalúa la autorización). Con este par, la tabla y el grafo coinciden arista a arista y los seis componentes tienen `Traces From` completo: COMP-002 con el bloque volátil entero (CON-004..CON-008) más las tres exigencias que la vigilan (FR-013, NFR-001, NFR-002), COMP-005 con su doble insumo declarado (CON-001, CON-026), COMP-006 con NFR-003, COMP-003, COMP-004 y COMP-007 con sus UC de realización.

Custodia de trazas — bloque volátil de fichajes (2026-12-10, Elaboration It-1): los cuatro contratos que el System Analyst impuso con la especificación V3 de UC-004 y UC-005 quedan aristas en el grafo como `Derives` con destino COMP-002 (CON-005, CON-006, CON-007, CON-008): la fila por día natural y su índice de exportación, la fila incompleta con ClockOut y HoursWorked vacíos, las columnas y formatos exactos del CSV, y el régimen de correcciones con original conservado y valor anterior + motivo. Ninguna arista previa se retiró. Las aristas Realizes SUSPECT que el System Analyst levantó con la V3 (COMP-002 → UC-004, COMP-002 → UC-005, COMP-004 → UC-011) fueron revisadas una a una contra la Vista Lógica corregida de esta iteración y quedaron limpias sin corrección de extremo: los flujos alternativos nuevos caen donde las responsabilidades de contrato existentes los imprimen.

Custodia de trazas — realización (2026-12-10, Inception It-3, cierra Software Architecture Document#F3): las ocho aristas Realizes que la re-partición por eje de cambio tocó (COMP-002 → UC-002, UC-003, UC-004, UC-005; COMP-003 → UC-006, UC-007, UC-008; COMP-004 → UC-011) se verificaron una a una contra la Vista Lógica vigente y el grafo las imprime sin marca SUSPECT. La arista de UC-012 imprime sobre COMP-007 desde la re-partición It-2.

Custodia de trazas — disponibilidad (2026-12-10, Inception It-4, remedia Software Architecture Document#F4): la arista NFR-002 → COMP-002 con Link Type Derives queda publicada en la fila de COMP-002 y registrada en el grafo. El juicio arquitectónico es que la disponibilidad se mide sobre el runtime del portal, que COMP-002 encapsula. La topología de dos servidores de ADR-005 y la tolerancia a fallos dentro de la red corporativa sostienen esa arista desde la Vista de Despliegue sin requerir un segundo extremo. Con esta fila, las filas de `Traces From` cubren los tres NFR declarados: NFR-001 → COMP-002, NFR-002 → COMP-002 y NFR-003 → COMP-006.
