## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — secciones UI y storyboard del User-Interface Designer persistidas y preservadas; el Designer persiste Design Overview y Domain Model (Elaboration It-1 en curso) |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |

## Design Overview

Modelo de diseño único para el portal: un runtime .NET 10 monolítico modular (ADR-001) cuya organización por subsistemas la fija el Software Architecture Document — COMP-002 «Registro de Jornada», COMP-003 «Ciclo de Vida de Noticias», COMP-004 «Lectura de Directorio», COMP-007 «Categoría del Trabajador», con COMP-005 «Integración de Identidad» y COMP-006 «Registro de Auditoría» como mecanismos transversales. Este modelo de diseño NO re-decide nada de eso: refina. Las decisiones que hereda tal cual:

- **Límites por interfaz:** ninguna dependencia de clase a clase cruza subsistema (Vista Lógica del SAD). Los contratos finos (INT-NNN de la sección Interface Contracts) son la numeración que el SAD traspasó a este modelo.
- **Formas de mecanismo (ADR-007):** contexto de identidad autenticada, lectura LDAP de solo lectura, entrada uniforme del rastro y API de fichajes — los sustitutos OIDC y LDAP de CON-027 se sitúan tras esas interfaces.
- **Marca del cliente (ADR-008, CON-015):** la conversión Europe/Madrid → UTC ocurre en la frontera REST de cada biblioteca de subsistema; ni la presentación ni la base de datos convierten.
- **Capa de Presentación** (CON-018, CON-030): empaquetado de las páginas Razor — las secciones UI de este documento son del User-Interface Designer y se preservan íntegras.
- **Auditoría en la misma transacción** (ADR-003, NFR-003) con **rastro de alcance cerrado** — destacar y quitar el destacado NO se auditan (decisión del stakeholder).

Las clases de diseño del núcleo, las realizaciones de los casos de uso arquitectónicamente significativos y los contratos de interfaz se desarrollan en sus secciones propias; la sección Design Packages and Classes del User-Interface Designer ya persistida aloja las once clases UI (ACL-001..ACL-011). Cada sección abre con su diagrama y la prosa cubre solo lo que el diagrama no expresa.

## Domain Model

Entidades del dominio, una por familia de datos de la Vista de Datos del Software Architecture Document (TBL-001..TBL-005 como forma): las invariantes declaradas viven en estas clases y el núcleo las impone en el servidor. Cada entidad lleva el estereotipo `<<entity>>` y su subsistema de alojamiento según ADR-001.

```plantuml
@startuml Portal_DM_DomainModel
title Diagrama de dominio - entidades (ACL-012..ACL-016) por subsistema, con invariantes en el dato
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
top to bottom direction

package "COMP-002 Registro de Jornada" #DAE8FC {
  class "ACL-012 ClockingRecord" as ACL012 <<entity>> {
    idFichaje : long
    sAMAccountName : string
    endpoint : ClockEndpointKind
    stampUtc : DateTimeOffset
    naturalDate : DateOnly
    idempotencyKey : string
  }
  class "ACL-013 CorrectionRecord" as ACL013 <<entity>> {
    idCorreccion : long
    idFichajeOriginal : long
    valorAnterior : string
    motivo : string
    author : string
    stampUtc : DateTimeOffset
  }
}

package "COMP-003 Ciclo de Vida de Noticias" #D5E8D4 {
  class "ACL-014 NewsArticle" as ACL014 <<entity>> {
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
  class "ACL-015 WorkerCategory" as ACL015 <<entity>> {
    adUserId : string
    category : WorkerCategoryKind nullable
  }
}

package "COMP-006 Registro de Auditoria" #FDEBD0 {
  class "ACL-016 AuditTrailEntry" as ACL016 <<entity>> {
    idRastro : long
    auditOperation : AuditOperationKind
    entityName : string
    entityId : string
    author : string
    stampUtc : DateTimeOffset
  }
}

ACL013 ..> ACL012 : conserva el fichaje original (CON-008)

note bottom of ACL012
  Un par nunca cruza la medianoche (CON-007): el par
  pertenece a una unica fecha natural y hay como maximo
  un par por empleado y dia. idempotencyKey UNICA (FR-013):
  el POST repetido recibe LA MISMA confirmacion, sin segundo
  registro. Marcas guardadas en UTC, mostradas en Europe/Madrid
  (CON-015, CON-014).
end note

note bottom of ACL013
  Solo RRHH corrige o inserta (CON-008). valorAnterior y
  motivo solo viven aqui: la lista cerrada de NFR-003 no
  pide mas. El original nunca se sobrescribe en su sitio
  ni se borra (CON-008).
end note

note bottom of ACL014
  Despublicar oculta y nunca borra (FR-009): el rastro
  queda intacto. Invariante global: como maximo UNA destacada
  en cada momento (CON-009), impuesta en la transaccion,
  venga de donde venga el cambio. Destacar nunca es automatico.
end note

note bottom of ACL015
  Dos columnas y nada mas (CON-012): enlace id de usuario
  de AD hacia categoria. Lista cerrada de exactamente cuatro
  valores: Full-time, Part-time, Contractor, Intern (CON-010).
  Sin categoria = NULL, sin valor por defecto inventado (CON-011).
end note

note bottom of ACL016
  Alcance = lista cerrada de NFR-003: publicar, editar y
  despublicar noticias, cambiar la categoria del trabajador,
  corregir/insertar fichaje (valor anterior y motivo solo en
  la correccion, que vive en ACL-013). Destacar y quitar el
  destacado NO se auditan: decision del stakeholder. Se lee
  directamente de la base: sin pantalla en el portal (NFR-003).
end note
@enduml
```

| Entidad | Estereotipo | Subsistema (SAD) | Invariantes que portan | Forma en la Vista de Datos |
|---|---|---|---|---|
| ACL-012 ClockingRecord | `<<entity>>` | COMP-002 | CON-007 (par por día natural, nunca cruza medianoche), FR-013 (idempotencia única, marca del cliente), CON-015 (UTC) | TBL-001 Fichajes |
| ACL-013 CorrectionRecord | `<<entity>>` | COMP-002 | CON-008 (original conservado, valor anterior + motivo), auditable (NFR-003) | TBL-002 Rastro de correcciones |
| ACL-014 NewsArticle | `<<entity>>` | COMP-003 | FR-009 (nunca se borra, solo se oculta), CON-009 (máximo una destacada, en transacción) | TBL-003 Noticias |
| ACL-015 WorkerCategory | `<<entity>>` | COMP-007 | CON-012 (dos columnas y nada más), CON-010 (lista cerrada de 4), CON-011 (NULL sin valor inventado) | TBL-004 CategoriaTrabajador |
| ACL-016 AuditTrailEntry | `<<entity>>` | COMP-006 | NFR-003 (lista cerrada; lectura directa de base, sin pantalla) | TBL-005 RastroAuditoria |

Los seis campos del directorio NO son entidades del portal: vienen de AD por LDAP a través de la interfaz de COMP-005 (CON-001, CON-012) — no hay nada que auditar ahí y ninguna copia local (R001 queda confinada a esa superficie). La auditoría del destacado no existe (NFR-003, decisión del stakeholder): no se modela campo ni operación para ella.

## Use-Case Realizations
**Lo que el diagrama no expresa (UC-011):** la composición es una lectura LDAP más una lectura local (la tabla de dos columnas de CON-012) — ese par de lecturas es el camino que sostiene el objetivo de AC-003 (< 10 s). CLS-007 DirectorioService es el Information Expert de la composición de tarjetas: nunca inventa un valor (CON-011, CON-013) y nunca escribe en AD (CON-001). El ramal sin conexión (FR-013) instancia ACL-011, que muestra el mensaje sin copiar nada a local.

### UC-010 — Destacar noticia (FR-010, CON-009) — patrón común de UC-007 a UC-010

**Realización por colaboración:** ACL-006 (NewsAdminController), COMP-003 como servidor (API + servicio), COMP-005 por interfaz (autorización) y COMP-006 por interfaz (rastro, donde la lista cerrada de NFR-003 lo exige). La invariante CON-009 vive EN la transacción, no en la pantalla:

```plantuml
@startuml UC010_Realization
title Realización de UC-010 — destacar noticia: invariante global CON-009 impuesta en la transacción (patrón común de UC-007 a UC-010)
skinparam shadowing false
actor "Personal de RRHH\n(STK-001, grupo HR de AD)" as RRH
participant "ACL-006\nNewsAdminController" as UI
participant "INT-007 «API de Noticias»\nCLS-011 NoticiasController" as API
participant "CLS-012\nNewsService" as SVC
participant "INT-001 «Contexto de identidad»\n(COMP-005)" as ID
participant "INT-003 «Entrada uniforme del rastro»\nCLS-013 AuditoriaService (COMP-006)" as AUD
participant "ACL-014\nNewsArticle (entidad)" as ENT
database "PostgreSQL 18 — TBL-003 + TBL-005" as PG

RRH -> UI : acción «Featured» — destacar o quitar (FR-010, desde Publish news)
UI -> API : PUT /api/news/{id}/featured { destacada: true | false }
activate API
API -> ID : IsGrupoHR() — guarda de gestión en servidor (CON-026)
alt no es miembro del grupo HR
  API --> UI : 403 (CON-026)
else miembro del grupo HR
  API -> SVC : MarcarDestacada(id, destacada, autorSesion)
  activate SVC
  SVC -> ENT : carga la noticia (estado publicada: FR-009 nunca borra)
  alt destacar = true
    SVC -> PG : BEGIN — desmarca la anterior y marca esta\n(como máximo UNA, CON-009)
  else destacar = false — deja ninguna: el banner desaparece (FR-010)
    SVC -> PG : BEGIN — desmarca esta
  end
  SVC -> PG : COMMIT — la invariante vive EN la transacción:\ncomo máximo UNA destacada en cada momento, venga de donde venga el cambio (CON-009)
  SVC -> AUD : ¿Record(entradaRastro)?
  activate AUD
  AUD --> SVC : NO se registra rastro — lista cerrada de NFR-003,\ndecisión del stakeholder
  deactivate AUD
  SVC --> API : Confirmación { destacada vigente }
  deactivate SVC
  API --> UI : 200
end
deactivate API
UI --> RRH : el listado muestra el cambio; el banner de Home (UC-006) lo refleja

note over ENT, PG
  El mismo esquema de colaboración sirve a UC-007 (publicar), UC-008
  (editar reabriendo el formulario — FR-008) y UC-009 (despublicar:
  oculta y nunca borra — FR-009), con dos diferencias: esas TRES
  operaciones SÍ escriben rastro (autor + marca de tiempo, NFR-003)
  y despublicar la destacada le quita el destacado (CON-009).
end note
@enduml
```

**Lo que el diagrama no expresa (UC-010..UC-007):** CLS-012 NewsService es el Information Expert del ciclo (CON-009 en servidor, FR-009 no-borrado); la auditoría de publicar/editar/despublicar (NFR-003) usa la MISMA interfaz INT-003 en la misma transacción; despublicar la destacada le quita el destacado y ninguna otra noticia asciende (CON-009); las noticias despublicadas permanecen con rastro íntegro (FR-009).

## Design Packages and Classes
### COMP-002 «Registro de Jornada» — paquete `Portal.Jornada`

Firmas .NET (CON-016), API REST (CON-017), persistencia PostgreSQL 18 por NpgsqlDataSource (CON-019). Ninguna dependencia de clase cruza subsistema: todo por INT-001..INT-004 (Vista Lógica del SAD):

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
  la clave es única y el POST repetido recibe LA MISMA confirmación (FR-013).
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

### COMP-003 «Ciclo de Vida de Noticias» — paquete `Portal.Noticias`

Ciclo completo (publicar, editar, despublicar, destacar) con la invariante CON-009 impuesta en la transacción de NewsService y auditoría POR INT-003:

```plantuml
@startuml COMP003_Classes
title COMP-003 «Ciclo de Vida de Noticias» — clases de diseño con firmas completas
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Noticias — COMP-003 (ADR-001)" #D5E8D4 {
  class "CLS-011 NoticiasController\n<<controller>>" as CLS011 {
    - INT-001 _identidad : IContextoIdentidad
    - INT-003 _auditoria : IEntradaRastro
    + Publicar(PublicacionCommand cmd) : ActionResult<NoticiaDto>
    + Editar(EdicionCommand cmd) : ActionResult<NoticiaDto>
    + Despublicar(long idNoticia) : ActionResult
    + Destacar(long idNoticia, bool destacada) : ActionResult
    + Listar(byte? categoriaFiltro) : ActionResult<NoticiaDto[]>
    + GetDestacada() : ActionResult<NoticiaDto?>
  }
  class "CLS-012 NewsService\n<<service>>" as CLS012 {
    - CLS-014 RepositorioNoticias _repo
    - INT-003 _auditoria : IEntradaRastro
    + Publicar(cmd, autor) : NoticiaDto
    + Editar(id, cmd, autor) : NoticiaDto
    + Despublicar(id, autor) : void
    + MarcarDestacada(id, destacada, autor) : void
    - ImponeInvariantesEnTransaccion()
  }
  class "CLS-014 RepositorioNoticias\n<<repository>>" as CLS014 {
    - NpgsqlDataSource _dataSource
    + Insertar(NewsArticle n) : Task<long>
    + ActualizarContenido(NewsArticle n) : Task
    + Despublicar(long id) : Task
    + MarcarDestacadaYDesmarcarOtras(long id) : Task<long>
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

CLS011 ..> INT001 : guarda de gestión CON-026 en cada operación de escritura
CLS011 ..> INT003 : NFR-003
CLS011 --> CLS012
CLS012 --> CLS014 : persistencia
CLS012 ..> INT003 : rastro EN LA MISMA TRANSACCIÓN (ADR-003)\n— publicar, editar y despublicar SÍ;
destacar NO (NFR-03, decisión del stakeholder)

note bottom of CLS012
  Information Expert del ciclo: la invariante CON-009 vive en la transacción
  (MarcarDestacadaYDesmarcarOtras), no en la pantalla; despublicar la destacada
  le quita el destacado y ninguna otra asciende (CON-009); ninguna noticia se
  borra — FR-009. La auditoría alcanza publicar, editar y despublicar;
  destacar/quitar el destacado NO se rastrean (lista cerrada de NFR-003,
  decisión del stakeholder); edición auditada igual que la publicación (FR-008).
end note

note bottom of CLS014
  TBL-003: ningún DELETE (FR-009); el estado {publicada|despublicada}
  gobierna la visibilidad; única destacada por transacción
  (CON-009, invariante en el dato).
end note
@enduml
```

### COMP-004 «Lectura de Directorio» — paquete `Portal.Directorio`

Subsistema de solo lectura (CON-001): compone tarjetas de AD por INT-002 y la columna de categoría por INT-004; nunca escribe en AD; huecos → guión sin valor inventado:

```plantuml
@startuml COMP004_007_Classes
title COMP-004 «Lectura de Directorio» + COMP-007 «Categoría del Trabajador» — clases de diseño con firmas completas
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Directorio — COMP-004 (ADR-001, solo lectura CON-001)" #FFF2CC {
  class "CLS-008 DirectorioController\n<<controller>>" as CLS008 {
    - INT-001 _identidad : IContextoIdentidad
    + Buscar(FiltrosDirectorio filtros) : ActionResult<TarjetaDirectorio[]>
  }
  class "CLS-007 DirectorioService\n<<service>>" as CLS007 {
    - INT-002 _ldap : ILecturaLdapDirectorio
    - INT-004 _categorias : IServicioCategorias
    + Buscar(filtros) : TarjetaDirectorio[]
    - ComponeTarjeta(entradaLdap, categoria) : TarjetaDirectorio
    - HuecoComoGuion(valor) : string — sin valor inventado (CON-011, CON-013)
  }
}

package "Portal.Categorias — COMP-007" #E1D5E7 {
  class "CLS-009 ServicioCategorias\n<<service>>" as CLS009 {
    - CLS-015 RepositorioCategorias _repo
    - INT-003 _auditoria : IEntrarRastro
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

CLS007 ..> INT002 : lectura de AD (CON-001, CON-012)
CLS007 ..> INT004 : columna WorkerCategory (CON-011)
CLS008 --> CLS007
CLS009 ..> INT003 : rastro de la asignación (NFR-003) — la ÚNICA escritura sobre una persona (CON-012)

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

### COMP-005 «Integración de Identidad» y COMP-006 «Registro de Auditoría» — paquetes de mecanismo

Los mecanismos transversales: OIDC/LDAP tras sus interfaces (los sustitutos de CON-027 se sitúan detrás), rastro con una sola operación:

```plantuml
@startuml COMP005_006_Classes
title COMP-005 «Integración de Identidad» + COMP-006 «Registro de Auditoría» — mecanismos transversales con firmas
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Identidad — COMP-005 (mecanismo)" #FDEBD0 {
  class "CLS-016 ContextoIdentidad : IContextoIdentidad\n<<mechanism>>" as CLS016 {
    - IConfiguration _config — issuer, client id, secret, host LDAP, cuenta de enlace, base DN (CON-027)
    + ObtenerSesion() : SesionAutenticada
    + IsGrupoHR() : bool
    + GetSAMAccountName() : string
  }
  class "CLS-017 LdapLector : ILecturaLdapDirectorio\n<<mechanism>>" as CLS017 {
    - IConfiguration _config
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
  alcance = lista cerrada de NFR-003; se lee directamente de la base (NFR-003).
end note

note bottom of CLS016
  CON-020: el portal solo valida el token y lee roles de claims;
  CON-021: Keycloak interno a la red; CON-027: valores reales solo en
  configuración — el equipo prueba contra sustitutos (CLS-018).
end note
@enduml
```

**Lo que los diagramas no expresan:** los sustitutos OIDC y LDAP (CLS-018) implementan INT-001 e INT-002 en `tests/Portal.Tests` — el equipo construye y prueba contra ellos sin tocar el resto del sistema (CON-027). Los repositorios exponen Task (E/S asíncrona estándar .NET 10) y NpgsqlDataSource por operación — sin transacciones de larga duración, con la transacción de dato+rastro abierta solo dentro del método del Service (ADR-003).

## Design Packages and Classes — clases del núcleo con firmas completas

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
      Huecos mostrados como guion (CON-011, CON-013)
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

Las pantallas derivadas quedan sancionadas por el stakeholder tal como están modeladas: (1) y (2) son el comportamiento exigible de FR-013, (3) es la ventana temporal que AC-005 verifica y ACL-003 la realiza, y (4) es el único punto en que CON-008 exige capturar valor anterior y motivo — sin una vista de captura, RRHH no puede ejecutar UC-005. Las condiciones de las bifurcaciones del storyboard son interrogaciones simples; el rastro identificativo (FR-NNN, CON-NNN, NFR-NNN) vive en las acciones, y las notificaciones de las condiciones en las notas de diagrama.

### Patrones de UI

Ocho patrones observables, cada uno extraído del documento CON-030 o de una decisión del stakeholder ya registrada, todos citados con su requisito declarado para que cada rol actúe sobre lo mismo:

1. **Un estado — un botón.** El widget de fichaje muestra un único botón conmutante: «Clock In» en `--accent--` con la jornada cerrada, «Clock Out» en `--danger--` con la jornada abierta (CON-030). El usuario no elige entrada o salida: FR-001.
2. **Confirmación con la hora pulsada.** Toda confirmación de fichaje muestra la hora exacta de la pulsación, nunca la de recepción (FR-013, AC-005 — el literal del widget: «Clock-in recorded today at 08:02», CON-030). Cuando el POST aterriza dentro de la ventana de reintento, la confirmación es la misma con esa hora.
3. **Estados de red explícitos, sin copia local.** Las dos pantallas derivadas de pérdida de red sancionadas (News sin conexión, Directory sin conexión) muestran el mensaje y nada se copia a local (FR-013); el reintento del POST queda en la página de fichaje sola (ACL-003, CON-018). Las pantallas derivadas 1 y 2 quedan sancionadas por el stakeholder: son el comportamiento exigible de FR-013.
4. **Guard de rol por entrada de menú.** Las acciones de gestión existen como entradas del menú RRHH del diseño (Publish news, Clocking report, asignación de categoría desde la pantalla del directorio CON-030); cada transición lleva la guarda «grupo HR de AD» (CON-026). Sin matriz de roles, sin pantalla de permisos (CON-026).
5. **Invariante visible.** La destacada aparece solo en el banner (CON-030); si RRHH la quita, el banner desaparece y nada asciende a su lugar (CON-009, FR-010) — la invariante se lee en la pantalla y la impone el servidor.
6. **Solo lectura con guion.** En el directorio, los huecos de AD y la ausencia de categoría se muestran como «—», sin valor por defecto inventado (CON-011, CON-013, R001); los seis campos de AD no llevan formulario de edición (CON-001, CON-012).
7. **Una pantalla — un ciclo.** Publish news sostiene publicar, editar reabriendo el formulario, despublicar y destacar/quitar destacado (UC-007..UC-010); la corrección de fichaje abre su foco desde Clocking report (transición CREP→CFORM del mapa). El rastro de auditoría y su lectura por base de datos nunca aparecen en pantalla (NFR-003: la auditoría se lee directamente de la base — construirla está fuera de alcance).
8. **Terminología declarada.** Las etiquetas de los elementos del canvas son las del diseño y las reglas: Clock In, Clock Out, Featured, Worker category, Export CSV (HR), chips de categoría (All, General, HR, IT, Events), los cuatro valores de categoría (Full-time, Part-time, Contractor, Intern) y las columnas de la exportación (EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected). La prosa del proyecto es en español (CON-033) y los componentes de la interfaz de usuario se nombran así en el código y en la documentación técnica.

La asignación de categoría (UC-012) y la corrección de fichaje (UC-005) viven dentro de las pantallas madre del diseño y del guard de RRHH: el diseño las coloca ahí (nota de implementación del archivo CON-030), y las cuatro pantallas derivadas figuran sancionadas tal como están modeladas (decisión del stakeholder — arriba y en el storyboard).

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

### COMP-002 «Registro de Jornada» — paquete `Portal.Jornada`

Firmas .NET (CON-016), API REST (CON-017), persistencia PostgreSQL 18 por NpgsqlDataSource (CON-019). Ninguna dependencia de clase cruza subsistema: todo por INT-001..INT-004 (Vista Lógica del SAD):

```plantuml
@startuml COMP002_Classes
title COMP-002 «Registro de Jornada» — clases de diseño con firmas completas (.NET 10, API REST, PostgreSQL 18)
skinparam classAttributeIconSize 0
skinparam shadowing false
top to bottom direction

package "Portal.Jornada — COMP-002 (ADR-001)" #DAE8FC {
  class "CLS-001 FichajesApiController\n<<controller>>" as CLS001 {
    - INT-001 _identidad : IContextoIdentidad
    - INT-003 _auditoria : IEntradaRastro
    + RegistrarFichaje(ClockInCommand cmd) : ActionResult<ConfirmacionFichaje>
    + ObtenerHistoricoMes(string sAMAccountName, int anio, byte mes) : ActionResult<FilaHistorico[]>
    + ObtenerFichajesDeTodos(int anio, byte mes) : ActionResult<FilaHistorico[]>
    + ExportarCsv(int anio, byte mes) : FileResult
    + CorregirOInsertar(CorreccionCommand cmd) : ActionResult<ResultadoCorreccion>
  }
  class "CLS-002 FichajeService\n<<service>>" as CLS002 {
    - CLS-006 _fichajes : IRepositorioFichajes
    - INT-002 _ldap : ILecturaLdapDirectorio
    + Registrar(marcaCliente : DateTimeOffset, clave : string, sAMAccountName : string) : ConfirmacionFichaje
    + CorregirOInsertar(comando : CorreccionCommand, autor : string) : ResultadoCorreccion
    - ComponePar(sAMAccountName : string, par : ParJornada) : FilaHistorico
    - EuropeMadridAUtc(m : DateTimeOffset) : DateTimeOffset
  }
  class "CLS-003 ExpCsvService\n<<service>>" as CLS003 {
    - CLS-006 _fichajes : IRepositorioFichajes
    - INT-002 _ldap : ILecturaLdapDirectorio
    - INT-004 _categorias : IServicioCategorias
    + Exportar(anio : int, mes : byte) : CsvStream
    - FilaDelDia(RegistroDiario) : FilaCsv
    - HorasTrabajadas(ParJornada) : decimal? — dos decimales desde las marcas registradas (CON-006)
  }
  class "CLS-004 ClockRetryBufferSpec\n<<client-buffer-spec>>" as CLS004 {
    + WindowMinutes = 5 (FR-013)
    + KeyFormat : "clock-{sAMAccountName}-{epochMillis}"
    + PayloadShape : { marcaCliente, claveIdempotencia, extremo }
  }
  class "CLS-005 ParJornada\n<<value-object>>" as CLS005 {
    + SAMAccountName : string
    + FechaNatural : DateOnly
    + Entrada : DateTimeOffset?
    + Salida : DateTimeOffset?
    <<invariant>> el par nunca cruza la medianoche (CON-007)
  }
  class "CLS-006 RepositorioFichajes\n<<repository>>" as CLS006 {
    - NpgsqlDataSource _dataSource
    + Insertar(ClockingRecord) : Task<long>
    + ObtenerPorClaveIdempotencia(string) : Task<ClockingRecord?>
    + ObtenerJornadaAbierta(string, DateOnly) : Task<ParJornada?>
    + CargarPar(string, DateOnly) : Task<ParJornada?>
    + InsertarCorreccion(CorrectionRecord) : Task
    + LeerMes(int, byte) : Task<RegistroDiario[]>
    + LeerMesConCorrecciones(int, byte) : Task<RegistroDiario[]>
    + Insertar(ParJornada) : Task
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
    + Record(EntradaRastro) : void
  }
  interface "INT-004 IServicioCategorias\n(COMP-007)" as INT004 {
    + GetCategoria(string) : WorkerCategoryKind?
    + GetCategorias(string[]) : IReadOnlyDictionary<string, WorkerCategoryKind?>
    + Asignar(string sAMAccountName, WorkerCategoryKind? categoria) : void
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
  la clave es única y el POST repetido recibe LA MISMA confirmación (FR-013).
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

note bottom of CLS006
  Persistencia en PostgreSQL 18 (CON-019) sobre TBL-001/TBL-002;
  clave de idempotencia UNIQUE (FR-013); marcas en UTC (CON-015).
end note
@enduml
```

**Lo que el diagrama no expresa:** CLS-004 no es una clase ejecutable: es el contrato del buffer de reintento que COMP-002 sirve al script de página (ACL-003) — la única variant «interrupción» del catálogo de ADR-007. Los servicios (CLS-002, CLS-003) y el repositorio (CLS-006) quedan registrados ante el host por inyección de dependencias — los puntos de prueba del Implementer (sustitutos de CON-027 tras INT-001/INT-002).

## Interface Contracts

Pendiente de elaborar por el Designer en esta iteración: numeración INT-NNN, contratos REST por subsistema con precondiciones y postcondiciones (traspasados del SAD por ADR-007).

## Persistent Data Classes

Pendiente de elaborar: secciones de datos persistidos correspondientes al Designer y al Database Designer (el trigger del artefacto Data Model no se dispara — el dato vive inline aquí, DC §5.2).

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

## Traceability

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
| ACL-012 ClockingRecord | CON-007, FR-013 (invariantes del dato) | Refines | — |
| ACL-013 CorrectionRecord | CON-008, NFR-003 (invariantes del dato) | Refines | — |
| ACL-014 NewsArticle | FR-009, CON-009 (invariantes del dato) | Refines | — |
| ACL-015 WorkerCategory | CON-010, CON-012 (invariantes del dato) | Refines | — |
| ACL-016 AuditTrailEntry | NFR-003 (invariantes del dato) | Refines | — |

Custodia de las cuatro pantallas derivadas: las tres pantallas derivadas que la tabla cubre (News sin conexión y Directory sin conexión en ACL-011, foco de corrección en ACL-010) y el estado de fichaje en cola (realizado por ACL-003 y ACL-002) quedan sancionadas por el stakeholder tal como están modeladas — decisión registrada en la sección Boundary Classes and Navigation Map y en Patrones de UI de este mismo artefacto. Las aristas de consumo REST y la composición de la capa de presentación sobre los subsistemas COMP-002..COMP-007 del Software Architecture Document viven en el diagrama de la sección Design Packages and Classes; esta tabla registra la realización de casos de uso y las cinco entidades del dominio con sus invariantes declaradas (registro de trazas del Designer, Elaboration It-1: las cinco filas nuevas se registran en el grafo en el turno de los Realizes).
