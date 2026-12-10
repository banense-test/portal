-- 001_baseline.sql — línea base TBL-001..TBL-005 (idempotente: sin DROP; el portal arranca vacío, CON-029)
-- PostgreSQL 18 (CON-019). Motor declarado: sin él, sin DDL.
-- Evolución: solo una Petición de Cambio altera estructuras (p. ej. un quinto valor de categoría, CON-010).
-- REWORK FEEDBACK (Implementer, Elaboration E1 — la prueba PG lo demostró): la restricción parcial
-- de CON-009 se declaraba inline como CONSTRAINT ... WHERE, sintaxis que PostgreSQL rechaza
-- (42601): la forma declarada de la Vista de Datos del SAD — uq_noticias_destacada
-- UNIQUE (destacada) WHERE (destacada = true) — se materializa como índice único parcial
-- tras la tabla. Semántica idéntica: como máximo UNA destacada, impuesta al dato (CON-009).
BEGIN;

-- TBL-001 fichajes — persiste CLS-019 ClockingRecord (COMP-002)
CREATE TABLE IF NOT EXISTS fichajes (
  id_fichaje          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  sam_account_name    varchar(64)  NOT NULL,                          -- CON-004
  extremo             varchar(8)   NOT NULL CHECK (extremo IN ('entrada', 'salida')),
  marca_utc           timestamptz  NOT NULL,                          -- CON-015: la base recibe UTC ya convertido (ADR-008)
  fecha_natural       date         NOT NULL,                          -- CON-007: fecha local Europe/Madrid de la marca
  clave_idempotencia  varchar(100) NULL,          -- FR-013: NULL solo en filas escritas por UC-005
  CONSTRAINT fk_fichajes_fecha CHECK (fecha_natural = (marca_utc AT TIME ZONE 'Europe/Madrid')::date),
  CONSTRAINT uq_fichajes_idempotencia UNIQUE (clave_idempotencia)
);

-- Máximo un par por empleado y día natural (CON-007): una entrada y una salida por fecha.
CREATE UNIQUE INDEX IF NOT EXISTS uq_fichajes_par_empleado_dia
  ON fichajes (fecha_natural, sam_account_name, (CASE extremo WHEN 'entrada' THEN 1 ELSE 2 END));

-- TBL-002 rastro_correcciones — persiste CLS-020 CorrectionRecord (CON-008, NFR-003, ADR-003)
CREATE TABLE IF NOT EXISTS rastro_correcciones (
  id_correccion         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  id_fichaje_original   bigint NULL REFERENCES fichajes (id_fichaje) ON DELETE RESTRICT, -- NULL en inserto puro
  id_fichaje_corregido  bigint NOT NULL REFERENCES fichajes (id_fichaje) ON DELETE RESTRICT,
  valor_anterior        varchar NULL,   -- CON-008: SOLO aquí valor anterior y motivo
  motivo                text   NOT NULL,
  autor                 varchar(64) NOT NULL,
  marca_utc             timestamptz NOT NULL,
  CONSTRAINT chk_correccion_valor CHECK ((id_fichaje_original IS NULL) = (valor_anterior IS NULL))
);

CREATE INDEX IF NOT EXISTS idx_correcciones_por_fichaje
  ON rastro_correcciones (id_fichaje_original, id_fichaje_corregido);   -- Corrected del CSV (CON-006)

-- TBL-003 noticias — persiste CLS-021 NewsArticle (COMP-003); sin DELETE (FR-009)
CREATE TABLE IF NOT EXISTS noticias (
  id_noticia          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  titulo              varchar(200) NOT NULL,
  cuerpo              text   NOT NULL,
  fecha_publicacion   date   NOT NULL,
  categoria           varchar(16) NOT NULL CHECK (categoria IN ('General', 'RRHH', 'IT', 'Eventos')),
  estado              varchar(16) NOT NULL CHECK (estado IN ('publicada', 'despublicada')),
  destacada           boolean NOT NULL DEFAULT false
);

-- CON-009 impuesta al dato: como máximo UNA destacada en cada momento.
CREATE UNIQUE INDEX IF NOT EXISTS uq_noticias_destacada
  ON noticias (destacada) WHERE (destacada = true);

CREATE INDEX IF NOT EXISTS idx_noticias_publicadas_fecha
  ON noticias (fecha_publicacion DESC) WHERE (estado = 'publicada');    -- listado UC-006 (FR-006, NFR-001)

-- TBL-004 categoria_trabajador — persiste CLS-022 WorkerCategory (COMP-007)
CREATE TABLE IF NOT EXISTS categoria_trabajador (
  ad_user_id  varchar(64) PRIMARY KEY,  -- CON-012: dos columnas y nada más; sin FK: la casa de la persona es AD (CON-001)
  categoria   varchar(16) NULL CHECK (categoria IN ('Full-time', 'Part-time', 'Contractor', 'Intern'))  -- CON-010, CON-011
);

-- TBL-005 rastro_auditoria — persiste CLS-023 AuditTrailEntry (COMP-006, NFR-003, ADR-003)
CREATE TABLE IF NOT EXISTS rastro_auditoria (
  id_rastro   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  operacion   varchar(32) NOT NULL CHECK (operacion IN (
    'publicar_noticia', 'editar_noticia', 'despublicar_noticia',
    'asignar_categoria_trabajador', 'corregir_o_insertar_fichaje')),   -- lista cerrada de NFR-003
  entidad     varchar(32) NOT NULL,
  entidad_id  varchar(64) NOT NULL,
  autor       varchar(64) NOT NULL,
  marca_utc   timestamptz NOT NULL
);
-- Destacar y quitar el destacado NO escriben fila aquí (decisión del stakeholder sobre NFR-003).
-- Lectura directa de la base: sin pantalla de auditoría (NFR-003).

COMMIT;
