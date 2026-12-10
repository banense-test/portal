# Esquema físico del dato (TBL-001..TBL-005) — Database Designer, Elaboration It-1

Contribución del Database Designer al Design Model (sección Persistent Data Classes). Complementa la tabla de mapeo entidad→forma de la sección: columnas con tipo y nulabilidad, PK/FK con política de borrado, índices únicos parciales que imponen las invariantes al dato, y línea base DDL de aplicación única.

Esquema en 3NF: las cinco tablas sin columnas derivadas — HoursWorked se calcula al leer del par vigente (CON-006), no se almacena.

## Diagrama del esquema

```plantuml
@startuml Portal_DataModel_SchemaFisico
title Esquema físico — TBL-001..TBL-005 en PostgreSQL 18 (CON-019): una base, cuatro familias (ADR-003)
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
top to bottom direction

package "PostgreSQL 18 — nodo Windows Server B (ADR-005)" as PG5 #FFFFFF {

package "Familia 1 — Fichajes y régimen de correcciones (COMP-002)" #DAE8FC {
class "TBL-001 fichajes" as T1 <<table>> {
id_fichaje : bigint (PK, GENERATED ALWAYS AS IDENTITY)
sam_account_name : varchar(64) NOT NULL (CON-004)
extremo : varchar(8) NOT NULL (CHECK: entrada | salida)
marca_utc : timestamptz NOT NULL (CON-015 — UTC absoluto)
fecha_natural : date NOT NULL (CON-007 — CHECK: fecha local de marca_utc)
clave_idempotencia : varchar(100) NULL (UNIQUE, FR-013 — NULL solo en filas de UC-005)
}
class "TBL-002 rastro_correcciones" as T2 <<table>> {
id_correccion : bigint (PK, GENERATED ALWAYS AS IDENTITY)
id_fichaje_original : bigint NULL (FK fichajes: NULL en inserto puro, CON-008)
id_fichaje_corregido : bigint NOT NULL (FK fichajes)
valor_anterior : varchar NULL (CHECK: NULL exactamente con id_fichaje_original)
motivo : text NOT NULL (CON-008 — exigido)
autor : varchar(64) NOT NULL (NFR-003)
marca_utc : timestamptz NOT NULL (NFR-003)
}
T2 "0..*" --> "0..1" T1 : id_fichaje_original (RESTRICT)
T2 "0..*" --> "1" T1 : id_fichaje_corregido (RESTRICT)
}

package "Familia 2 — Noticias (COMP-003)" #D5E8D4 {
class "TBL-003 noticias" as T3 <<table>> {
id_noticia : bigint (PK, GENERATED ALWAYS AS IDENTITY)
titulo : varchar(200) NOT NULL
cuerpo : text NOT NULL
fecha_publicacion : date NOT NULL (FR-007)
categoria : varchar(16) NOT NULL (CHECK: General | RRHH | IT | Eventos — FR-006)
estado : varchar(16) NOT NULL (CHECK: publicada | despublicada — FR-009, sin DELETE)
destacada : boolean NOT NULL DEFAULT false (CON-009 — índice único parcial)
}
}

package "Familia 3 — Categoría del Trabajador (COMP-007)" #E1D5E7 {
class "TBL-004 categoria_trabajador" as T4 <<table>> {
ad_user_id : varchar(64) (PK — sAMAccountName, CON-004/CON-012)
categoria : varchar(16) NULL (CHECK: Full-time | Part-time | Contractor | Intern — CON-010; NULL sin categoría, CON-011)
}
}

package "Familia 4 — Rastro de auditoría (COMP-006)" #FDEBD0 {
class "TBL-005 rastro_auditoria" as T5 <<table>> {
id_rastro : bigint (PK, GENERATED ALWAYS AS IDENTITY)
operacion : varchar(32) NOT NULL (CHECK: lista cerrada de NFR-003 — 5 valores)
entidad : varchar(32) NOT NULL
entidad_id : varchar(64) NOT NULL
autor : varchar(64) NOT NULL
marca_utc : timestamptz NOT NULL
}
}

}

note bottom of T1
  Fila VIGENTE de un extremo: la que nada de rastro_correcciones
  referencia como id_fichaje_original — el original se conserva
  integro, sin sobrescribir ni borrar (CON-008). Una operación de
  RRHH (UC-005) escribe fila nueva de fichaje + rastro EN LA MISMA
  transaccion (ADR-003). HoursWorked no se almacena: se calcula al
  leer del par vigente (CON-006). Las marcas son absolutas: la base
  recibe UTC ya convertido en la frontera REST (ADR-008, CON-015).
end note

note bottom of T2
  Una fila por PUNTO de fichaje tocado (reemplazado o insertado):
  el inserto de un par completo escribe dos filas de rastro con el
  mismo autor, marca y motivo — la operacion sigue siendo una en la
  transaccion. Sin borrado en todo el esquema (CON-008, FR-009):
  todos los FK ON DELETE RESTRICT.
end note

note bottom of T3
  Invariante CON-009 impuesta AL DATO: indice unico parcial que
  admite una sola fila con destacada = true — venga de donde venga
  el cambio. Despublicar oculta y nunca borra (FR-009).
end note

note bottom of T4
  DOS columnas y nada mas (CON-012): sin FK posible — los seis
  campos de persona viven en AD (CON-001); el enlace es el
  sAMAccountName leido por LDAP (CON-004).
end note

note bottom of T5
  Entrada uniforme (quien, cuando, que entidad) de la LISTA CERRADA
  de NFR-003: cinco valores de operacion. Destacar y quitar el
  destacado NO escriben fila (decision del stakeholder). Los
  detalles de correccion (valor anterior y motivo) viven en TBL-002.
end note
@enduml
```

## Decisiones de diseño físico (lo que el diagrama no expresa)

1. **Modelo de filas por extremo (CON-007):** cada fila de `fichajes` es un momento (entrada o salida); `fecha_natural` es la fecha local Europe/Madrid de `marca_utc`, validada por CHECK — la base NO convierte zonas: recibe UTC ya convertido en la frontera REST (ADR-008, CON-015, CON-014). Máximo un par por empleado y día lo impone el índice único parcial `uq_fichajes_par_empleado_dia`, que admite como máximo una entrada y una salida por fecha: la regla queda al dato con la misma mecánica que la destacada (CON-009).
2. **Original conservado sin segunda tabla de valores (CON-008):** la corrección escribe UNA fila nueva de `fichajes` que reemplaza al original EN SU REFERENCIA — `rastro_correcciones.id_fichaje_original` señala el original y `id_fichaje_corregido` el vigente; la fila original ni se sobrescribe ni se borra (ambos FK `ON DELETE RESTRICT`; el esquema no lleva DELETE en ninguna tabla). Insertar en fichaje perdido es la misma operación con `id_fichaje_original = NULL`; el CHECK obliga a `valor_anterior` NULL exactamente cuando no hay original.
3. **Auditoría de alcance cerrado (NFR-003):** `rastro_auditoria.operacion` es un CHECK de cinco valores (publicar, editar, despublicar, asignar_categoria, corregir_o_insertar_fichaje); destacar y quitar el destacado NO tienen valor porque NO escriben fila — decisión del stakeholder. Valor anterior y motivo NO viven aquí: su casa es `rastro_correcciones` (CON-008) — una regla, una tabla.
4. **Idempotencia como unicidad del dato (FR-013):** `clave_idempotencia` UNIQUE — el POST repetido con LA MISMA clave recibe LA MISMA confirmación sin segundo registro (éxito con resultado conocido); la deduplicación no consulta LDAP ni re-lee sesiones (camino corto de NFR-001). Nullable porque UC-005 escribe filas de fichaje sin POST de empleado detrás.
5. **Índices justificados por acceso real, sin optimización especulativa:** `uq_fichajes_par_empleado_dia` — decide el extremo leyendo el par abierto en la operación crítica de fichar (< 1 s, NFR-001); `idx_correcciones_por_fichaje` — lectura del mes con Corrected=Y (CON-006); `idx_noticias_publicadas_fecha` — listado de más nueva a más antigua solo sobre publicadas (UC-006, FR-006, FR-009); `uq_noticias_destacada` — lookup de una fila para el banner y invariante CON-009 toda ella. Con 200 empleados de escritura y lecturas mensuales de RRHH, un índice por patrón de lectura real: nada más (CON-026 escala de uso).
6. **Categoría: dos columnas y nada más (CON-012):** PK natural `ad_user_id` (el sAMAccountName, CON-004); sin FK posible — los seis campos de persona viven en AD leídos por LDAP (CON-001); sin tabla de categorías: la lista cerrada es el CHECK de la columna (CON-010) — añadir un quinto valor exige Petición de Cambio sobre el esquema, el gobierno que la regla declara.
7. **Sin procedimientos ni triggers:** toda la lógica de negocio la impone el núcleo como transacciones del servidor (CLS-002, CLS-012, CLS-013: ADR-003, CON-007, CON-009); el esquema impone al dato solo lo que el motor garantiza mejor que el código — unicidad, CHECK y RESTRICT. Sin actor de tiempo en el alcance, sin jobs ni vistas materializadas.
8. **Estrategia de migración (S4):** el portal arranca vacío y sin importación histórica (CON-029) — la línea base ES este esquema, aplicado UNA vez con `001_baseline.sql` (idempotente con `IF NOT EXISTS`, sin DROP). Sin framework de migración declarado: el script vive en el repo y su aplicación es del despliegue de Infraestructura (CON-028); el backup de la instancia lo cubre su práctica existente confirmada (CON-031). Solo una Petición de Cambio añade o altera estructuras (CON-010: un quinto valor de categoría; CON-023: sin recorte de alcance contra una estimación). Estabilidad del núcleo: tablas, PK y FK no se reestructuran en Construction — las extensiones de Construction añaden tablas o índices, no cambian columnas.

## Mapeo O/R (insumo del Implementer — CLS-006, CLS-014, CLS-015 llevan `NpgsqlDataSource`)

Acceso por ADO.NET/Npgsql crudo, sin ORM ni change-tracking: cada repositorio compone sus INSERT/SELECT explícitos. Identidad: `GENERATED ALWAYS AS IDENTITY bigint` — el cliente PostgreSQL obtiene el valor con `RETURNING id_...`; ninguna tabla usa GUID. Carga: siempre filas completas sin lazy loading (leer el par abierto cargando dos filas; el listado del mes carga el rango con su rastro de correcciones en la misma consulta de CON-006). Concurrencia: sin columnas de versión — CON-008 prohíbe la sobrescritura, no la necesita detectar; la unicidad (idempotencia FR-013, par CON-007, destacada CON-009) arbitra el paralelismo en el motor con los índices únicos parciales, y el conflicto de clave única se traduce en relectura y respuesta conocida.

## Traceability

| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| TBL-001 `fichajes` | CLS-019 ClockingRecord | Specifies | — |
| TBL-002 `rastro_correcciones` | CLS-020 CorrectionRecord; CLS-019 (Generates — forma del ADR-003) | Specifies | — |
| TBL-003 `noticias` | CLS-021 NewsArticle | Specifies | — |
| TBL-004 `categoria_trabajador` | CLS-022 WorkerCategory | Specifies | — |
| TBL-005 `rastro_auditoria` | CLS-023 AuditTrailEntry | Specifies | — |

Aristas registradas en el grafo de trazas del proyecto (6 totales: 5 Specifies + 1 Generates normalizada).