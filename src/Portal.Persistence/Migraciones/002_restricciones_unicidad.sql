-- ===========================================================================
-- MIG-0001 linea base, paso 2 de 3 — las TRES unicidades del esquema.
--
-- Van en su propio paso por una razon concreta: si una migracion futura trae
-- filas que violan una unicidad, el fallo debe ocurrir en 002 y no a mitad de
-- 001, con las tablas ya creadas.
--
-- Cada una retira un riesgo o hace cumplir una decision, y todas se verifican
-- LEYENDO el esquema: un comentario en prosa no impide duplicar una marca.
-- ===========================================================================

-- ---------------------------------------------------------------------------
-- R005, AC-005, ADR-003 — el arbitro del reintento.
--
-- Cinco reintentos de la misma pulsacion dejan UNA fila, y su hora es la del
-- clic. El arbitro es este indice y no una comprobacion en memoria: un reinicio
-- del proceso entre el corte y el reintento no convierte un reintento en una
-- segunda marca.
-- ---------------------------------------------------------------------------
ALTER TABLE portal.marcas_de_fichaje
    ADD CONSTRAINT uq_marcas_clave_idempotencia UNIQUE (clave_idempotencia);

-- ---------------------------------------------------------------------------
-- FR-001, ADR-003 — la unicidad que la clave NO cubre.
--
-- Dos pulsaciones del mismo boton generan dos claves distintas, porque la clave
-- es por pulsacion y no por empleado, y son dos actos legitimos. Lo que impide
-- que la segunda cree una SEGUNDA ENTRADA del mismo dia es esta restriccion.
--
-- Consecuencia para el repositorio, y no es opcional: el INSERT usa
-- ON CONFLICT DO NOTHING SIN designar la restriccion, porque designar solo la de
-- la clave convertiria un doble clic en una violacion de unicidad no atrapada y
-- por tanto en un error en la operacion con umbral de un segundo (SS-P-02).
-- ---------------------------------------------------------------------------
ALTER TABLE portal.marcas_de_fichaje
    ADD CONSTRAINT uq_marcas_dia_tipo UNIQUE (empleado_id_ad, fecha_local, tipo);

-- ---------------------------------------------------------------------------
-- ADR-006, SS-U-09, SS-F-12 — como mucho UN banner.
--
-- Indice unico PARCIAL sobre el predicado: la propiedad vive en la base y no en
-- la pantalla. Si viviera en la pantalla, dos administradores publicando a la vez
-- dejarian dos banderas y el banner elegiria una por orden de lectura, que es
-- exactamente la regla automatica que el alcance excluye.
--
-- Sin tabla de «destacados vigentes», sin columna de caducidad, sin contador de
-- lecturas y sin orden de promocion.
-- ---------------------------------------------------------------------------
CREATE UNIQUE INDEX uqx_noticias_una_destacada
    ON portal.noticias (destacada)
    WHERE destacada;

-- ---------------------------------------------------------------------------
-- CON-012 — una sola categoria por persona.
--
-- La clave primaria de categorias_del_trabajador ya lo garantiza; esta linea
-- deja constancia de que no se anade un indice unico aparte: con dos columnas y
-- el identificador de AD como clave natural, un id sustituto anadiria una columna
-- al join del directorio sin ganar nada.
-- ---------------------------------------------------------------------------
-- (sin sentencia: la unicidad es la PRIMARY KEY declarada en 001)
