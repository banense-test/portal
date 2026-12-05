-- ===========================================================================
-- MIG-0001 linea base, paso 1 de 3 — las cinco tablas con sus claves y CHECK.
--
-- PostgreSQL 18 (CON-003), esquema unico `portal`, instalado por Infraestructura
-- (CON-007, CON-017). Las migraciones NO se ejecutan en el arranque de la
-- aplicacion ni en la CI: la CI nunca despliega (CON-008, SS-S-04).
--
-- Cinco tablas y ninguna mas. NO hay tabla de empleados: nombre, puesto,
-- departamento, oficina, email y extension se proyectan de AD en tiempo de
-- lectura (CON-012, ADR-002). Una tabla de empleados habria creado el proceso de
-- sincronizacion que el alcance excluye.
--
-- Ningun paso siembra datos ni importa el Excel historico: el portal arranca
-- vacio (CON-018).
-- ===========================================================================

CREATE SCHEMA IF NOT EXISTS portal;

-- ---------------------------------------------------------------------------
-- COMP-004 — la marca de una pulsacion (CLS-046)
-- ---------------------------------------------------------------------------
CREATE TABLE portal.marcas_de_fichaje (
    id                 uuid          NOT NULL,
    empleado_id_ad     varchar(128)  NOT NULL,
    tipo               smallint      NOT NULL,
    -- fecha_local se PROYECTA al escribir y no se recalcula despues.
    -- date_trunc(... AT TIME ZONE ...) es STABLE y no IMMUTABLE en PostgreSQL 18,
    -- asi que no se puede indexar una conversion de zona: la columna es la unica
    -- forma de que la unicidad por dia sea una restriccion y no una carrera.
    fecha_local        date          NOT NULL,
    instante_pulsacion timestamptz   NOT NULL,
    clave_idempotencia uuid          NOT NULL,
    origen             smallint      NOT NULL,

    CONSTRAINT pk_marcas_de_fichaje PRIMARY KEY (id),

    -- Entrada y salida son los dos unicos valores (FR-001).
    CONSTRAINT ck_marcas_tipo CHECK (tipo BETWEEN 1 AND 2),
    -- Empleado o correccion de RRHH: de aqui se deriva «Corregido» sin guardarlo.
    CONSTRAINT ck_marcas_origen CHECK (origen BETWEEN 1 AND 2),
    -- El identificador se normaliza una vez, al entrar, para que no haya dos
    -- filas para la misma persona por una diferencia de caja.
    CONSTRAINT ck_marcas_empleado_minusculas CHECK (empleado_id_ad = lower(empleado_id_ad))
);

COMMENT ON COLUMN portal.marcas_de_fichaje.instante_pulsacion IS
    'La hora del CLIC enviada por el cliente, no la de recepcion (CON-021). timestamptz deja distinguibles las dos marcas de la hora repetida de octubre (R007).';

-- ---------------------------------------------------------------------------
-- COMP-005 — la noticia, con sus dos banderas separadas (CLS-026)
-- ---------------------------------------------------------------------------
CREATE TABLE portal.noticias (
    id         uuid        NOT NULL,
    titulo     text        NOT NULL,
    cuerpo     text        NOT NULL,
    fecha      timestamptz NOT NULL,
    categoria  smallint    NOT NULL,
    destacada  boolean     NOT NULL DEFAULT false,
    publicada  boolean     NOT NULL DEFAULT true,

    CONSTRAINT pk_noticias PRIMARY KEY (id),

    -- Catalogo cerrado de cuatro valores (FR-004, CON-019). Un quinto valor es un
    -- cambio de alcance y el CHECK lo detiene antes de llegar a la pantalla.
    CONSTRAINT ck_noticias_categoria CHECK (categoria BETWEEN 1 AND 4),

    -- SS-F-09: los cuatro campos del formulario estan presentes. El limite de
    -- longitud NO se declara aqui: ninguna restriccion lo fija y una cifra
    -- inventada seria un umbral que nadie pidio.
    CONSTRAINT ck_noticias_titulo CHECK (btrim(titulo) <> ''),
    CONSTRAINT ck_noticias_cuerpo CHECK (btrim(cuerpo) <> '')
);

COMMENT ON COLUMN portal.noticias.publicada IS
    'Despublicar pone false y NUNCA borra la fila: el registro es la prueba de lo que se publico y cuando (FR-007, SS-F-10). El portal no tiene accion de borrado.';

-- ---------------------------------------------------------------------------
-- COMP-003 — lo UNICO que el portal posee de una persona (CLS-047, CON-012)
-- ---------------------------------------------------------------------------
CREATE TABLE portal.categorias_del_trabajador (
    empleado_id_ad varchar(128) NOT NULL,
    categoria      smallint     NULL,

    -- El identificador de AD es la clave natural y no un id sustituto: la
    -- persona ya existe en AD y el portal no crea identidad (CON-012).
    CONSTRAINT pk_categorias_del_trabajador PRIMARY KEY (empleado_id_ad),

    -- FR-010 permite dejarla vacia, y vacia es NULL: la fila existe con la
    -- categoria a nulo porque conserve el hecho de que RRHH toco a esa persona,
    -- que es lo que el rastro de NFR-003 registra.
    CONSTRAINT ck_categorias_rango CHECK (categoria IS NULL OR categoria BETWEEN 1 AND 4),
    CONSTRAINT ck_categorias_empleado_minusculas CHECK (empleado_id_ad = lower(empleado_id_ad))
);

COMMENT ON TABLE portal.categorias_del_trabajador IS
    'Dos columnas y nada mas. NO existe tabla de empleados: el resto del dato del empleado se proyecta de AD en lectura (CON-012, ADR-002).';

-- ---------------------------------------------------------------------------
-- COMP-006 — las CUATRO acciones auditadas comunes (CLS-028)
-- ---------------------------------------------------------------------------
CREATE TABLE portal.registros_de_accion (
    id                uuid         NOT NULL,
    actor_id_ad       varchar(128) NOT NULL,
    instante_acto     timestamptz  NOT NULL,
    accion            smallint     NOT NULL,
    elemento_afectado varchar(128) NOT NULL,

    CONSTRAINT pk_registros_de_accion PRIMARY KEY (id),

    -- Cuatro acciones y ni cinco ni seis (NFR-003): publicar, editar,
    -- despublicar y cambiar la categoria de un trabajador.
    CONSTRAINT ck_acciones_rango CHECK (accion BETWEEN 1 AND 4)
);

COMMENT ON TABLE portal.registros_de_accion IS
    'NO lleva valor_anterior ni motivo: NFR-003 los reserva a la correccion de un fichaje (ADR-004, R006). Un fichaje normal del empleado no escribe aqui.';

COMMENT ON COLUMN portal.registros_de_accion.elemento_afectado IS
    'varchar y no uuid, y sin clave ajena, por diseno: la cuarta accion nombra un empleado de AD —que puede no tener fila en el portal— y las otras tres una noticia. Un tipo unico con clave ajena no puede apuntar a dos dominios de identidad.';

-- ---------------------------------------------------------------------------
-- COMP-006 — la correccion de un fichaje, con valor anterior y motivo (CLS-029)
-- ---------------------------------------------------------------------------
CREATE TABLE portal.correcciones_de_fichaje (
    id             uuid         NOT NULL,
    actor_id_ad    varchar(128) NOT NULL,
    instante_acto  timestamptz  NOT NULL,
    marca_afectada uuid         NOT NULL,
    valor_anterior text         NOT NULL,
    motivo         text         NOT NULL,

    CONSTRAINT pk_correcciones_de_fichaje PRIMARY KEY (id),

    -- RESTRICT y no CASCADE: el esquema no tiene ningun camino de borrado, y si
    -- alguna vez apareciera uno, fallaria ruidosamente en vez de llevarse el
    -- rastro por delante.
    CONSTRAINT fk_correcciones_marca FOREIGN KEY (marca_afectada)
        REFERENCES portal.marcas_de_fichaje (id) ON DELETE RESTRICT,

    -- Los dos unicos campos que NFR-003 reserva a la correccion, ambos NOT NULL.
    -- Una correccion sin motivo no es representable ni en la firma ni en la tabla.
    CONSTRAINT ck_correcciones_motivo CHECK (btrim(motivo) <> '')
);

COMMENT ON TABLE portal.correcciones_de_fichaje IS
    'Tipo propio y NO registros_de_accion con dos columnas anulables: son los dos unicos campos que NFR-003 reserva a esta accion (R006, ADR-004).';
