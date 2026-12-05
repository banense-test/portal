-- ===========================================================================
-- MIG-0001 linea base, paso 3 de 3 — los indices de lectura, ninguno decorativo.
--
-- Cada indice se ata a la operacion que sirve y al requisito que lo justifica.
-- Un indice que ninguna consulta usa cuesta en cada escritura y no devuelve nada.
-- ===========================================================================

-- ---------------------------------------------------------------------------
-- Estado del dia, mes en curso e informe mensual: las TRES usan la misma pareja
-- (empleado, instante). Un indice por operacion seria el mismo indice tres veces.
--   NFR-001 (SS-P-01): la carga de pagina, que sirve el estado del dia.
--   FR-002 (SS-R-07): el informe del mes natural.
--   FR-001: el historico del mes en curso.
-- Sin el, las tres recorren la tabla completa. El informe pasa a recorrido
-- secuencial y la pagina principal no cabe en los tres segundos.
-- ---------------------------------------------------------------------------
CREATE INDEX ix_marcas_empleado_instante
    ON portal.marcas_de_fichaje (empleado_id_ad, instante_pulsacion);

-- ---------------------------------------------------------------------------
-- La lista de noticias: toda la navegacion del empleado (SS-F-13 excluye el
-- archivo, asi que lo mas nuevo primero mas el filtro de categoria es todo).
--
-- Con el orden en el indice, PostgreSQL lo recorre y para cuando ha llenado la
-- pagina; sin el, ordena en memoria en cada carga de la pagina principal, que es
-- la que se mide contra los tres segundos de SS-P-01.
--
-- Un solo indice de orden y NO uno por categoria: el filtro se resuelve sobre
-- este mismo recorrido, y la cardinalidad no justifica otro.
-- ---------------------------------------------------------------------------
CREATE INDEX ix_noticias_publicadas_fecha
    ON portal.noticias (fecha DESC)
    WHERE publicada;

-- ---------------------------------------------------------------------------
-- Reconstruir el rastro de una noticia o de una categoria (NFR-003).
-- Sin el, el rastro de una noticia exigiria recorrer todas las acciones del
-- portal.
-- ---------------------------------------------------------------------------
CREATE INDEX ix_registros_accion_elemento
    ON portal.registros_de_accion (elemento_afectado, instante_acto);

-- ---------------------------------------------------------------------------
-- El rastro de una marca corregida, y la comprobacion de su clave ajena.
-- ---------------------------------------------------------------------------
CREATE INDEX ix_correcciones_marca
    ON portal.correcciones_de_fichaje (marca_afectada);
