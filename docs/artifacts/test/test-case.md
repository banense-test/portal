## Document Control
- **Phase:** Elaboración
- **Status:** 65 casos (TC-001 a TC-065). 26 con veredicto Pass, 3 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna este documento. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Ejecución medida:** `.github/workflows/ci.yml` sobre `feature/E1-R005`, run `47315463973`, `success`, commit `26504f3e64ec17b9a8ea4c30f6c2d1379cfec589`. El árbol de esa rama es el único que porta el prototipo y su proyecto de prueba
- **Cobertura:** los cinco criterios de aceptación y los tres requisitos no funcionales tienen caso con arista `Tests`. `AC-005` deja de estar inejecutable: la cola de reintento tiene punto de costura y sus cuatro propiedades se ejercen
- **Veredicto de la iteración:** la arquitectura se sostiene en el dominio y no todavía en el borde de identidad. Tres casos fallan con su issue: `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`)

## Test Scope
#### Veredicto por caso

| Veredicto | Cuenta | Casos |
|---|---|---|
| Pass | 26 | TC-001, TC-002, TC-004, TC-005, TC-006, TC-007, TC-008, TC-009, TC-011, TC-012, TC-013, TC-016, TC-017, TC-020, TC-023, TC-024, TC-026, TC-044, TC-045, TC-047, TC-048, TC-049, TC-050, TC-051, TC-052, TC-057 |
| Fail | 3 | TC-025, TC-060, TC-065 |
| Blocked | 30 | TC-003, TC-010, TC-014, TC-015, TC-018, TC-019, TC-021, TC-022, TC-027, TC-028 a TC-043, TC-046, TC-053, TC-054, TC-055, TC-056 |
| Diseñado sin veredicto | 6 | TC-058, TC-059, TC-061, TC-062, TC-063, TC-064 |

**Los 26 Pass y el método que ejerce cada uno.** Un Pass sin método ejecutado que lo sostenga no se declara.

| TC | Evidencia ejecutada |
|---|---|
| TC-001 | `Un_empleado_ficha_entrada_y_salida_y_el_dia_queda_completo` · `Rama_de_insercion_la_clave_es_nueva_y_EsReintento_es_falso` |
| TC-002 | `Rama_de_validacion_pedir_la_salida_de_un_dia_sin_entrada_se_rechaza` · `Un_empleado_ficha_entrada_y_salida_y_el_dia_queda_completo` |
| TC-004 | `La_hora_registrada_es_la_que_envio_el_cliente_y_no_la_de_recepcion` · `El_instante_registrado_es_el_del_clic_y_no_el_del_ultimo_intento` |
| TC-005 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` · `Un_reintento_de_la_misma_pulsacion_no_crea_una_segunda_marca_y_conserva_la_hora_original` · `Rama_de_reintento_por_clave_devuelve_la_marca_guardada` |
| TC-006 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` |
| TC-007 | `Pasados_cinco_minutos_cesa_y_no_escribe_ninguna_marca` |
| TC-008 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` · `Rama_de_exito_al_primer_intento_no_reintenta` |
| TC-009 | `El_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria` · `Un_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria` |
| TC-011 | `Dos_pulsaciones_del_mismo_empleado_son_dos_actos_y_no_se_pisan` · `Rama_de_acto_ya_registrado_con_otra_clave_devuelve_la_marca_y_no_un_error` |
| TC-012 | `El_historico_del_mes_en_curso_trae_los_dias_del_empleado` |
| TC-013 | `Un_empleado_que_pide_las_marcas_de_otro_por_el_contrato_no_las_obtiene` · `Un_empleado_no_puede_leer_el_estado_del_dia_de_otro` · `Un_empleado_si_lee_su_propio_estado_del_dia` · `RRHH_si_lee_el_historico_de_cualquier_empleado` |
| TC-016 | `Un_AD_que_no_responde_produce_Indisponible_y_no_una_lista_vacia` · `Un_directorio_que_no_responde_no_es_un_directorio_sin_companeros` |
| TC-017 | `Un_campo_vacio_llega_vacio_y_la_persona_no_desaparece` · `Un_puesto_y_una_extension_vacios_llegan_vacios_y_la_ficha_no_se_omite` |
| TC-020 | `El_criterio_por_categoria_filtra_sobre_un_dato_que_el_portal_posee` · `El_criterio_por_nombre_no_distingue_mayusculas` · `El_cuarto_control_filtra_sobre_la_categoria_que_el_portal_posee` |
| TC-023 | `Si_el_rastro_falla_la_accion_no_se_confirma` · `Si_el_rastro_falla_la_marca_no_se_confirma` |
| TC-024 | `Rrhh_inserta_la_salida_que_faltaba_con_su_motivo_y_queda_rastro` · `Corregir_un_fichaje_escribe_la_unica_forma_que_lleva_valor_anterior_y_motivo` |
| TC-026 | `Un_empleado_no_puede_corregir_un_fichaje` |
| TC-044 | `El_informe_mensual_trae_una_fila_por_marca_en_hora_local` · `La_ventana_del_mes_va_de_las_cero_a_las_veintitres_cincuenta_y_nueve_en_Madrid` |
| TC-045 | `Un_mes_sin_marcas_devuelve_el_csv_con_cabecera_y_sin_filas` |
| TC-047 | `Las_dos_marcas_de_la_hora_repetida_de_octubre_son_instantes_distintos` · `El_dia_local_se_calcula_en_Europe_Madrid_y_no_en_UTC` |
| TC-048 | `La_categoria_del_trabajador_se_une_a_la_proyeccion` · `La_asignacion_de_categoria_produce_su_registro_de_accion_y_no_lleva_motivo` · `Cambiar_la_categoria_escribe_RegistroDeAccion_con_autor_y_marca_de_tiempo` |
| TC-049 | `Dejar_la_categoria_vacia_es_un_valor_y_no_un_error` |
| TC-050 | `Una_ficha_sin_categoria_no_casa_con_el_filtro_por_categoria` · contrato `IAtributosDeDirectorio` sin operación de escritura · `001_tablas_base.sql` sin columna del empleado |
| TC-051 | `Un_empleado_no_puede_asignar_categorias` |
| TC-052 | `Asignar_categoria_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_nada` · `Asignar_categoria_a_quien_si_esta_en_AD_escribe_categoria_y_rastro` |
| TC-057 | `Una_cabecera_delatora_enviada_por_el_cliente_no_eleva_el_nivel` · `Un_grupo_no_reconocido_no_escala_el_nivel` · `Sin_token_validado_no_hay_sujeto` |

**`TC-050` no lo sostiene una ejecución y se dice.** Una escritura que no ocurre no es observable por ejecución: el caso se verifica contra el contrato de `IAtributosDeDirectorio` —que no declara ninguna operación de escritura— y contra la DDL —que no tiene tabla de empleados ni columna con nombre, puesto, departamento, oficina, email ni extensión—. Es el criterio literal de `CON-012` y `CON-013`, y por eso se acepta como Pass, pero su evidencia es de contrato y no de ejecución.

**Los 30 Blocked, agrupados por la pieza que falta.**

| Grupo | Casos | Pieza que falta | Dueño |
|---|---|---|---|
| Medición en navegador | TC-003, TC-010, TC-021 | No hay banco de medida de `navigationStart` a `load` ni de la pulsación a la confirmación | Integrator |
| Capa visual sin prueba | TC-018, TC-019, TC-022, TC-054 | `Portal.Tests` referencia ya `Portal.Web`, pero ninguno de sus once ficheros ejerce una página, una vista ni `localStorage` | Implementer |
| Rutas de RRHH y sesión | TC-014, TC-015, TC-046, TC-053, TC-056 | Los recorridos completos sobre otros empleados, la exportación desde nivel empleado, el reinicio y la sesión caducada | Implementer |
| Molde único y primer uso | TC-027, TC-055 | `TC-027` necesita la ruta de noticias; `TC-055` necesita participante y observador | Implementer · Transition |
| Noticias | TC-028 a TC-043 | `Portal.News` **está** en el árbol con `ServicioEditorial`; lo que falta es el guion de prueba de UC-002 y del ciclo editorial. El bloqueo cambió de causa: ya no falta el incremento | Tester |

**Lo que ha cambiado en el catálogo de bloqueos respecto de la iteración anterior.** `TC-004` a `TC-008` pasan a Pass porque la cola de reintento existe y está probada; `TC-013`, `TC-026`, `TC-051`, `TC-052` y `TC-057` pasan de Blocked o de Fail a Pass con su caso; y los dieciséis casos de noticias dejan de ser «no ejecutables en esta fase» para ser Blocked, porque el módulo que les faltaba ya está. Ningún caso ha cambiado de dueño ni de punto de observación.

### Qué verifica este catálogo, y qué no

**Verifica** que cada rama del diagrama de actividad de los diez casos de uso del Use-Case Model tiene al menos un caso de prueba, incluidos los desenlaces que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada—. Cada caso enuncia la falla plausible que intenta demostrar: el catálogo es adversarial por construcción, y un caso sin falla nombrada no entra.

**No verifica** el producto terminado. De los cinco criterios de aceptación, ninguno se ha ejercido por completo: `AC-005` tiene sus cuatro propiedades ejercidas con sustitutos y le falta la recarga del navegador; `AC-001` tiene la mitad de dominio y le falta la observación con persona; `AC-002`, `AC-003` y `AC-004` no se han ejercido. El catálogo declara qué caso ejerce cada criterio y con qué evidencia, y el veredicto del criterio es del Test Evaluation Summary.

**No declara cobertura ejecutada.** De los 65 casos, 29 tienen veredicto emitido —26 Pass y 3 Fail— y los otros 36 están Blocked o diseñados. Presentar el recuento de Pass como cobertura del catálogo sería contar como verificado lo que solo se ha mirado de cerca: la tasa de éxito sobre los 29 ejecutados —26 de 29— se puede calcular, pero no dice nada sobre el producto, dice cuántas de las fallas que el catálogo persigue se observaron ausentes en los casos que se pudieron correr.

**No fija umbrales nuevos.** Los cuatro umbrales que usa —3 s de carga, 1 s de fichar, 10 s de localizar el dato, y el techo de 5 minutos del reintento— son los que declaran NFR-001, AC-003 y CON-022. Donde el requisito no declara cifra —la exportación (SS-P-04), la capa visual (SS-U-15)— el caso lo dice y no hereda un umbral de otro requisito.

**No confunde una suite verde con un canal cerrado.** `TC-060` y `TC-065` están escritos, citan su requisito y declaran su resultado esperado; los dos fallan. Una suite puede estar verde porque el fixture que provoca la falla no se ha construido, y esa es la razón por la que este documento nombra para cada caso el fixture que lo ejerce en `## Test Data`, incluidos los seis que faltan.

## Test Case Catalog
Cada caso lleva su precondición, su dato, el resultado esperado con su criterio de paso y de fallo, y el punto de interfaz sobre el que se observa.

**El catálogo tiene 65 casos.** 25 con veredicto Pass, 3 con veredicto Fail, 31 Blocked y 6 diseñados sin veredicto. `TC-065` es el único caso acuñado en esta pasada, y su veredicto es **Fail** porque se ejecutó contra el contrato de identidad y la falla que persigue se produjo.

**Qué es un veredicto y qué no.** `Pass` significa que la falla que el caso persigue se observó ausente en una ejecución cuyo método se cita. `Fail` significa que se produjo, y cada uno lleva su issue. `Blocked` significa que falta la pieza sobre la que observar —y se nombra la pieza y su dueño—; no es un caso aplazado. `Diseñado sin veredicto` significa que el caso existe y nadie lo ha intentado todavía. Un caso no cambia de estado de diseño al fallar: cambia de veredicto.

**Los tres casos que fallan, y su defecto.** `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`). Dos de los tres son de esta iteración: `TC-060` y `TC-065` no estaban en el catálogo anterior y se acuñan porque sus fallas se observaron al revisar el árbol. `TC-025` es el mismo defecto que la iteración anterior registró, con su mitad de la categoría ya corregida.

**Columnas del catálogo.** `Falla que busca` es la razón de existir del caso. `Observa en` es el punto de interfaz o artefacto donde el resultado es visible sin leer el código: `INT-NNN` para una frontera del Design Model, `CSV` para el fichero descargado, `BD` para una fila contada en la base de prueba, `UI` para lo que la página muestra.

## Test Data
Los juegos de datos se construyen en los sustitutos y nunca contra los sistemas reales (`CON-014`). El directorio de prueba lleva los huecos desde la primera ejecución: es la única forma de que R001 se manifieste del lado del equipo antes de que aparezca con datos reales.

**Todo juego tiene un caso que lo consume.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. `ID-07` se añade en esta pasada porque `TC-065` lo necesita; `DIR-07`, `ID-05`, `ID-06`, `CSV-01`, `NEWS-01` y `NEWS-50` siguen sin construir.

```plantuml
@startuml
title Juegos de datos de prueba - que produce cada uno y que caso lo consume (CON-014, R001, R004, R007)

skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Directorio de prueba" {
  class "DIR-01 entrada completa" as D1 <<fixture>>
  class "DIR-02 03 04 sin puesto,\nsin extension, sin ambos" as D2 <<fixture>>
  class "DIR-05 06 sin departamento,\nid no ASCII" as D3 <<fixture>>
  class "DIR-07 telefono que cambia\nentre dos lecturas" as D7 <<sin construir>>
}

package "Identidad de prueba" {
  class "ID-01 02 tokens de nivel\nempleado y RRHH" as I1 <<fixture>>
  class "ID-03 token caducado" as I3 <<fixture>>
  class "ID-04 claim desconocido" as I4 <<fixture>>
  class "ID-05 06 claim que se parece\nal de RRHH" as I5 <<sin construir>>
  class "ID-07 token valido emitido para\nOTRO cliente del realm" as I7 <<sin construir>>
}

package "Reloj, red y mes" {
  class "CLK-01 reloj desviado +12 min" as K1 <<fixture>>
  class "NET-01 02 03 cortes de 4 min,\n6 min y tres de 40 s" as N1 <<escenario>>
  class "CAL-01 02 03 04 mes completo,\nmes vacio, hora repetida, ultimo segundo" as C1 <<fixture>>
}

package "Noticias y CSV" {
  class "NEWS-01 estado previo de una\nnoticia y una categoria" as N01 <<sin construir>>
  class "NEWS-50 50 noticias en\ncuatro categorias" as N50 <<sin construir>>
  class "CSV-01 campos que empiezan\npor = + - @" as CS <<sin construir>>
}

class "TC-001 a TC-011 fichaje\nTC-058 atomicidad" as T1
class "TC-016 a TC-022 directorio\nTC-059 proyeccion" as T2
class "TC-056 TC-057 identidad\nTC-060 variantes\nTC-065 audiencia" as T3
class "TC-044 a TC-047 CSV\nTC-063 formula" as T4
class "TC-028 a TC-032 noticias\nTC-064 tres vacios" as T5

D1 --> T2
D2 --> T2
D3 --> T2
D7 --> T2
I1 --> T3
I3 --> T3
I4 --> T3
I5 --> T3
I7 --> T3
K1 --> T1
N1 --> T1
C1 --> T1
C1 --> T4
N01 --> T1
N50 --> T5
CS --> T4

note bottom of D7
  TC-059: si la segunda lectura trae el valor
  viejo, la ficha es una cache y no una
  proyeccion. TC-050 no puede verlo porque
  mira el contrato y el esquema.
end note

note bottom of I5
  TC-060: el claim desconocido de ID-04 ya lo
  ejerce TC-057. Estas dos variantes prueban
  el valor que SI se parece al de RRHH, que
  una comparacion laxa deja pasar.
end note

note bottom of I7
  TC-065: el token es valido, esta firmado por
  el emisor correcto y no ha caducado; lo unico
  que falla es la audiencia. Sin este fixture la
  suite no puede distinguir «el token es de este
  cliente» de «el nivel sale de un claim».
end note
@enduml
```

| Juego | Qué contiene | Por qué existe | Casos que lo consumen | Dónde vive |
|---|---|---|---|---|
| `DIR-01` | Entrada con los siete atributos poblados: nombre, puesto, departamento, oficina, email, extensión y un id de AD resoluble | Baseline contra el que se mide cualquier ausencia | TC-015, TC-017, TC-020, TC-021, TC-048, TC-058 | Directorio de prueba (LDAP sustituto) |
| `DIR-02`, `DIR-03`, `DIR-04` | El mismo compañero con el puesto vacío, con la extensión vacía, y sin ninguno de los dos | R001 se ejerce construyendo el hueco, no esperándolo. `SS-U-08` exige mostrarlo vacío sin ocultar al compañero | TC-017 | Directorio de prueba |
| `DIR-05`, `DIR-06` | Entrada sin departamento; identificador de AD con caracteres no ASCII | El filtro por departamento y la proyección de claves no ASCII: un mapa de atributos que asuma ASCII rompe aquí y no en producción | TC-017, TC-020 | Directorio de prueba |
| `DIR-07` | Un compañero cuyo teléfono cambia en el directorio entre dos lecturas de la misma sesión | El mismo dato leído dos veces con valores distintos: demuestra que la ficha es una proyección y no una caché, que es lo que `TC-050` no puede ver porque mira el contrato y el esquema | TC-059 | Directorio de prueba |
| `ID-01`, `ID-02` | Token del emisor de prueba con el claim de grupo de nivel empleado y de nivel RRHH | Los dos únicos niveles que `SS-F-02` declara | Todos los casos con precondición de sesión | Emisor OIDC de prueba |
| `ID-03` | Token vencido | `SS-R-11` exige que una sesión caducada se comporte como una que no existe: la página redirige y no ejecuta la acción | TC-056 | Emisor OIDC de prueba |
| `ID-04` | Token cuyo claim de grupo no es ninguno de los dos declarados | El camino por el que un privilegio se obtiene sin merecerlo: un claim desconocido **no puede** resolver hacia el nivel RRHH | TC-057 | Emisor OIDC de prueba |
| `ID-05` | Token válido cuyo claim de grupo lleva el nombre del grupo de RRHH con otra capitalización | Igual semánticamente, distinto byte a byte: una comparación laxa resuelve hacia «RRHH». Es el fixture que falta y por eso la suite está verde con el defecto dentro | TC-060 | Emisor OIDC de prueba |
| `ID-06` | Token válido con dos claims de grupo, uno el de RRHH y otro cuyo nombre **contiene** el del grupo de RRHH como subcadena | Uno declarado y otro que solo se le parece: la variante que una comparación por subcadena deja pasar | TC-060 | Emisor OIDC de prueba |
| `ID-07` | Token válido, firmado por el emisor de prueba, dentro de su vigencia y emitido con la **audiencia de otro cliente** del mismo realm, con el claim del grupo de RRHH dentro | El token es legítimo en todo salvo en para quién fue emitido. Demuestra si la procedencia se comprueba, que es lo que ningún otro fixture puede ver: `ID-01` e `ID-02` llevan la audiencia correcta por construcción | TC-065 | Emisor OIDC de prueba |
| `CLK-01` | Reloj del cliente adelantado 12 minutos | La magnitud del desvío tiene que ser un hecho conocido, no una hipótesis. La marca debe llevar la hora del cliente desviada, no la del servidor | TC-004, TC-006 | Configuración del navegador de prueba |
| `NET-01`, `NET-02`, `NET-03` | Corte de 4 min dentro de la ventana; corte de 6 min que agota el techo; tres cortes de 40 s | Las dos orillas de CON-022 y la cola del reintento, no solo su primera iteración | TC-005, TC-006, TC-007, TC-008, TC-053, TC-061, TC-064 | Control de red del entorno de prueba |
| `CAL-01` | Un mes natural completo: 22 días y 44 marcas, con marcas a las 00:00 del primer día y a las 23:59:59 del último | Los dos bordes del mes natural de `SS-R-07`. Un caso que solo mire un día del medio no prueba la ventana | TC-012, TC-024, TC-027, TC-044, TC-063 | Base de prueba |
| `CAL-02` | Un mes sin ninguna marca | `SS-R-10` y la postcondición de UC-008: el mes vacío es un resultado válido, no un error | TC-045 | Base de prueba |
| `CAL-03` | Dos marcas con la misma hora local en la noche del 25 de octubre de 2026 y distinto instante absoluto | R007: el informe escribe en hora local y la hora repetida existe dos veces al año | TC-047 | Base de prueba |
| `CAL-04` | Una marca en el último segundo del último día del mes | El borde superior de la ventana: `23:59:59` incluye, `00:00:00` del día siguiente no | TC-044 | Base de prueba |
| `NEWS-01` | Una noticia en borrador con su estado previo registrado, y una categoría ya asignada a `DIR-01` | El estado previo contra el que se contrasta qué quedó intacto: sin él no se distingue «la acción se revirtió» de «la acción nunca ocurrió» | TC-058, TC-062 | Base de prueba |
| `NEWS-50` | 50 noticias publicadas en las cuatro categorías, con fechas no monótonas respecto al orden de inserción | El tamaño con el que se mide la carga de la pantalla de noticias. Es el valor marcado `[ASSUMPTION — requires validation]` porque nada en el alcance declara cuántas noticias hay | TC-003, TC-028, TC-029, TC-030, TC-064 | Base de prueba |
| `CSV-01` | Una noticia cuyo título empieza por `=`, un motivo de corrección que empieza por `+`, y sendos campos que empiezan por `-` y por `@` | El primer carácter que una hoja de cálculo interpreta como fórmula: el consumidor declarado del informe es una hoja de cálculo (SS-I-04) | TC-063 | Base de prueba |

**Por qué `ID-04`, `ID-05`, `ID-06` e `ID-07` son cuatro y no uno.** Cada uno ejerce una defensa distinta del mismo canal. `ID-04` comprueba que un valor que no es ninguno de los dos declarados no escala; `ID-05` e `ID-06` que un valor que **sí se parece** tampoco —por capitalización y por subcadena, que son dos formas de parecerse que una sola corrección no cubre—; `ID-07` que un token legítimo emitido para otro cliente se rechaza, que es una propiedad del validador y no de la comparación de grupos. Un solo fixture no distingue ninguna de las cuatro.

**Ningún dato de prueba es una copia de dato real.** El portal no guarda copia del dato del empleado (`CON-012`) y la prueba tampoco: los fixtures se escriben a mano para los sustitutos y no se extraen del AD real, que además el equipo no opera. Tampoco hay fixture de un AD real ni de un Keycloak real: `CON-014` prohíbe trabajar contra los sistemas reales y `CON-015` sitúa esa validación fuera del equipo.

**Los datos se reinician entre casos.** Cada caso corre sobre una transacción que se revierte o sobre un esquema reconstruido: un contador de filas que arrastra la ejecución anterior convierte TC-005 y TC-009 en casos que pasan por la razón equivocada.

## Traceability
| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| TC-001 | UC-001, AC-001 | Tests | — |
| TC-002 | UC-001 | Tests | — |
| TC-003 | NFR-001 | Tests | — |
| TC-004 | UC-001, CON-021, AC-005 | Tests | — |
| TC-005 | UC-001, AC-005 | Tests | — |
| TC-006 | UC-001, AC-005 | Tests | — |
| TC-007 | UC-001, CON-022, AC-005 | Tests | — |
| TC-008 | UC-001, AC-005 | Tests | — |
| TC-009 | UC-001, NFR-003 | Tests | — |
| TC-010 | UC-001, NFR-001 | Tests | — |
| TC-011 | UC-001 | Tests | — |
| TC-012 | UC-004 | Tests | — |
| TC-013 | UC-004 | Tests | — |
| TC-014 | UC-004 | Tests | — |
| TC-015 | UC-004 | Tests | — |
| TC-016 | UC-003 | Tests | — |
| TC-017 | UC-003, R001 | Tests | — |
| TC-018 | UC-003 | Tests | — |
| TC-019 | UC-003, UC-002 | Tests | — |
| TC-020 | UC-003 | Tests | — |
| TC-021 | UC-003, AC-003 | Tests | — |
| TC-022 | UC-003 | Tests | — |
| TC-023 | UC-009 | Tests | — |
| TC-024 | UC-009, NFR-003 | Tests | — |
| TC-025 | UC-009, NFR-003 | Tests | — |
| TC-026 | UC-009 | Tests | — |
| TC-027 | UC-009, NFR-003 | Tests | — |
| TC-028 | UC-002 | Tests | — |
| TC-029 | UC-002 | Tests | — |
| TC-030 | UC-002 | Tests | — |
| TC-031 | UC-002 | Tests | — |
| TC-032 | UC-002 | Tests | — |
| TC-033 | UC-005, NFR-003 | Tests | — |
| TC-034 | UC-005 | Tests | — |
| TC-035 | UC-005 | Tests | — |
| TC-036 | UC-005, AC-002 | Tests | — |
| TC-037 | UC-006, NFR-003 | Tests | — |
| TC-038 | UC-006 | Tests | — |
| TC-039 | UC-006 | Tests | — |
| TC-040 | UC-007, NFR-003 | Tests | — |
| TC-041 | UC-007 | Tests | — |
| TC-042 | UC-007 | Tests | — |
| TC-043 | UC-007 | Tests | — |
| TC-044 | UC-008 | Tests | — |
| TC-045 | UC-008 | Tests | — |
| TC-046 | UC-008 | Tests | — |
| TC-047 | UC-008, CON-021, R007 | Tests | — |
| TC-048 | UC-010, NFR-003 | Tests | — |
| TC-049 | UC-010 | Tests | — |
| TC-050 | UC-010, CON-012 | Tests | — |
| TC-051 | UC-010 | Tests | — |
| TC-052 | UC-010, NFR-003 | Tests | — |
| TC-053 | NFR-002 | Tests | — |
| TC-054 | CON-019 | Tests | — |
| TC-055 | AC-004, AC-001, R002 | Tests | — |
| TC-056 | CON-004 | Tests | — |
| TC-057 | CON-004 | Tests | — |
| TC-058 | UC-005, UC-006, UC-007, UC-010, NFR-003 | Tests | — |
| TC-059 | UC-003, UC-010, CON-012 | Tests | — |
| TC-060 | CON-004 | Tests | — |
| TC-061 | UC-001, FR-011, AC-005 | Tests | — |
| TC-062 | UC-005, UC-006, UC-007, FR-008 | Tests | — |
| TC-063 | UC-008 | Tests | — |
| TC-064 | UC-002, FR-012 | Tests | — |
| TC-065 | CON-004, NFR-003 | Tests | — |

**Los cinco criterios de aceptación llevan arista a un caso, y `AC-001` la lleva doble.** `AC-001` traza a `TC-001`, que ejecuta la secuencia completa de fichar en el dominio, y a `TC-055`, que ejecuta la misma secuencia sin formación previa con un observador que no interviene. El criterio enuncia que el empleado ficha sin ayuda de RRHH ni del equipo de desarrollo: `TC-001` ejerce el «sin RRHH» y `TC-055` el «sin el equipo». `AC-002` → `TC-036`, `AC-003` → `TC-021`, `AC-004` → `TC-055`, `AC-005` → `TC-004` a `TC-008` y `TC-061`.

**Los casos acuñados en las dos últimas pasadas trazan al requisito que atacan, y cuatro de ellos trazan además a más de un caso de uso porque la falla que persiguen vive en el molde común.** `TC-058` recorre las cuatro rutas auditadas restantes y por eso nombra los cuatro casos de uso que las declaran; `TC-062` nombra los tres del ciclo editorial porque el destacado concurrente cruza publicar, editar y despublicar. Trazar solo al primero dejaría tres rutas sin caso declarado.

**Los casos transversales trazan al requisito que verifican y no a un caso de uso, y eso es deliberado.** TC-053 verifica la mitad del portal de NFR-002; TC-054 las cuatro propiedades que el diseño obliga a implementar (SS-U-15, cuyo origen es CON-019); TC-055 los dos criterios de primer uso y de ejecución sin ayuda. TC-056, TC-057, TC-060 y TC-065 trazan a CON-004, que es la restricción de autenticación de la que derivan la vigencia del token, su procedencia y los dos niveles de permiso. Ninguno es un escenario de un caso de uso, y forzarles un `UC-NNN` de origen inventaría una trazabilidad que no existe.

**`TC-065` traza además a `NFR-003` y no solo a `CON-004`.** Un token emitido para otro cliente del mismo realm alcanza las cinco rutas auditadas: la procedencia del token es lo que separa un rastro con actor legítimo de uno con actor ajeno, y por eso el caso nombra las dos.

**Los tres riesgos alcanzados por un caso llevan su arista.** R001 lo ejerce TC-017 con puesto y extensión vacíos construidos en el sustituto; R002 lo ejerce TC-055 con el primer uso sin instrucción previa; R007 lo ejerce TC-047 con las dos marcas de la hora repetida. Ejercer no es retirar: R007 consta retirado por la decisión del Design Model, y el caso queda como su regresión. R003, R004 y R005 no llevan arista `Tests` porque su tratamiento no se ejerce con un caso de este catálogo: R003 es la cola de un gate humano, y R004 y R005 se confrontan por configuración del entorno de prueba y no por escenario.

**Las once rutas de la restricción de sesión no llevan arista propia.** `CON-004` se incluye desde los diez casos de uso, así que su verificación se reparte entre los casos de cada uno; TC-056, TC-057, TC-060 y TC-065 son los cuatro que la verifican **como sujeto** y no de paso, y por eso son los cuatro que trazan.

