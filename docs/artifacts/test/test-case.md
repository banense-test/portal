## Document Control
- **Phase:** Elaboración
- **Status:** 65 casos (TC-001 a TC-065). 26 con veredicto Pass, 3 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna este documento. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Ejecución medida:** `.github/workflows/ci.yml` sobre `feature/E1-R005`, run `47315463973`, `success`, commit `26504f3e64ec17b9a8ea4c30f6c2d1379cfec589`. El árbol de esa rama es el único que porta el prototipo y su proyecto de prueba
- **Cobertura:** los cinco criterios de aceptación y los tres requisitos no funcionales tienen caso con arista `Tests`. `AC-005` deja de estar inejecutable: la cola de reintento tiene punto de costura y sus cuatro propiedades se ejercen
- **Veredicto de la iteración:** la arquitectura se sostiene en el dominio y no todavía en el borde de identidad. Tres casos fallan con su issue: `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`)

## Test Scope
[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El alcance de prueba de la iteración lo fija el Iteration Plan (ítems 15 a 17) y el resultado lo informa el Test Evaluation Summary, que es CORE]

### Coverage Gaps

**Ninguna idea de riesgo alto o medio queda sin caso.** Las ocho que este documento enumera como hueco tienen su `TC-NNN` con precondición, dato, resultado esperado y punto de observación. La octava —la procedencia del token— se acuña en esta pasada como `TC-065`, y su veredicto es Fail.

| Hueco que era | Caso que lo cierra | Requisito que ataca | Riesgo | Estado |
|---|---|---|---|---|
| Atomicidad del rastro en publicar, editar, despublicar y asignar la categoría | `TC-058` | NFR-003, SS-F-08, UC-005, UC-006, UC-007, UC-010 | Alto | Diseñado |
| Proyección de AD frente a copia silenciosa del empleado | `TC-059` | CON-012, SS-D-05, UC-003, UC-010 | Alto | Diseñado |
| Variantes del claim de nivel que no deben resolver hacia «RRHH» | `TC-060` | CON-004, SS-F-02 | Alto | **Fail — `Issue #10`** |
| Recarga del navegador con una pulsación pendiente de reintento | `TC-061` | FR-011, SS-I-05, AC-005, UC-001 | Alto | Diseñado |
| Destacado concurrente entre dos sesiones de RRHH | `TC-062` | SS-U-09, FR-008, UC-005, UC-006, UC-007 | Medio | Diseñado |
| Fórmula interpretada al abrir el CSV en una hoja de cálculo | `TC-063` | UC-008, SS-I-04 | Medio | Diseñado |
| Tres vacíos de noticias indistinguibles entre sí | `TC-064` | SS-U-13, FR-004, FR-012, UC-002 | Medio | Diseñado |
| Procedencia del token: uno válido emitido para otro cliente del realm | `TC-065` | CON-004, NFR-003 | Alto | **Fail — `Issue #4`** |

**Ninguno de los ocho se convierte en requisito nuevo.** Todos atacan requisitos ya declarados y ninguno pide un comportamiento que el alcance no tenga: un caso que los cubre no añade alcance, comprueba el declarado.

**Lo que un caso no arregla.** De los ocho, tres dependen de un guion sobre la capa visual —`TC-061`, `TC-063` y `TC-064`— y dos de la ruta de noticias sin guion —`TC-058` y `TC-062`. Acuñar el caso cierra el hueco de cobertura, no el de ejecución: mientras falte el guion, el caso está diseñado y bloqueado, con la pieza y su dueño nombrados en su fila.

**Dos huecos han dejado de serlo por ejecución y no por acuñación.** `AC-005` pasó de inejecutable a cuatro propiedades ejercidas y pasando, porque la cola de reintento dejó de vivir dentro del script de la página; y la acotación por dueño pasó de fallar a pasar, porque el control entró en el dominio. Un hueco se cierra de dos maneras distintas y este documento las distingue: el caso nuevo cierra la cobertura, la corrección cierra la falla.

### Ejecución de la prueba de arquitectura — Elaboración iteración 2

**Entrada a la ejecución, comprobada.** El trabajo `Pruebas` de `.github/workflows/ci.yml` ya no declara éxito sin ejecutar nada: la rama de cero proyectos de prueba sale con `exit 1` y nombra la pieza que falta, que es lo que `Issue #3` pedía. Sobre `main` el árbol no contiene el prototipo —solo el andamiaje de `Portal.Web` y `tests/Portal.Harness`—, así que `main` no es el árbol de esta prueba. El árbol que porta el incremento es `feature/E1-R005`, y sobre él la CI registra run `47315463973` en `success` con su proyecto de prueba invocado.

**Humo: superado.** El árbol compila, su proyecto `tests/Portal.Tests` está referenciado y la CI lo ejecuta. La prueba detallada procede. La rama de integración `iteration/E1` sigue sin ejecución de CI porque no ha recibido ninguna fusión: el incremento no está integrado, y eso es `Issue #2` — no una condición de esta ejecución, pero sí un límite que se declara abajo.

**Puntos de observación alcanzables hoy, y los que no.** Alcanzables: los contratos `INT-001` a `INT-010`, la cola de reintento como unidad con enviador y reloj inyectables, el almacén en proceso y la proyección del directorio. No alcanzables: la medición en navegador —no hay banco de medida—, la lectura en pantalla de los estados vacíos —la capa visual no tiene prueba—, PostgreSQL 18 —sustituido por el almacén en proceso, y `CON-008` impide que la CI ejecute migraciones— y la persona real.

```plantuml
@startuml
title Ejecucion de la prueba de arquitectura - Elaboracion iteracion 2 - por donde avanza y donde se detiene cada caso

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Consultar el estado de build de la rama del incremento;
note right
  feature/E1-R005, run 47315463973: success.
  El trabajo Pruebas invoca tests/Portal.Tests
  y la rama de cero proyectos ahora falla
  (Issue #3 corregido).
end note
if (el arbol compila y la CI ejecuta su proyecto de prueba?) then (si)
  :Humo superado;
else (no)
  :Parar la prueba detallada y registrar el bloqueo;
  stop
endif
:Contrastar cada caso contra la falla que persigue;
if (la falla perseguida se observo ausente?) then (si)
  :Pass, citando el metodo que la ejerce;
elseif (la falla perseguida se produce?) then (si)
  :Fail, con su reproduccion y su issue;
elseif (falta la pieza que el caso necesita?) then (si)
  :Blocked, nombrando la pieza y su dueno;
else (no se ha guionizado)
  :Disenado sin veredicto;
endif
:Registrar el veredicto en el catalogo;
:Registrar el defecto como issue del SCM;
stop
@enduml
```

#### Los cuatro defectos de la iteración 1, uno por uno

```plantuml
@startuml
title Los cuatro defectos de la iteracion 1 y en que estado queda cada uno tras esta ejecucion

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Corregidos y ejercidos por una prueba del arbol" {
  class "#6 acotacion por dueno\nServicioDeFichajes.AcotarAsync\nTC-013" as F6 {
    prueba : Un_empleado_que_pide_las_marcas_de_otro
    metodo : AcotacionPorDuenoTests
  }
  class "#7 categoria sobre quien no esta en AD\nServicioDeDirectorio.AsignarCategoriaAsync\nTC-052" as F7 {
    prueba : Asignar_categoria_a_quien_no_esta_en_AD
    metodo : CategoriaSobreEmpleadoNoResueltoTests
  }
  class "#5 cola de reintento con enviador inyectable\nReintentoDeFichaje\nTC-005 a TC-008" as F5 {
    prueba : cinco metodos de caja negra y caja blanca
    metodo : ReintentoDeFichajeTests
  }
}

package "Corregido a medias: el defecto cambia de sitio" {
  class "#4 el proveedor sustituto se retiro\nTC-057 supera la cabecera delatora" as F4 {
    prueba : Una_cabecera_delatora_enviada_por_el_cliente
    pendiente : ValidateAudience = false sigue en el manejador
  }
}

package "Sin corregir: la otra ruta que escribe" {
  class "TC-025 corregir un fichaje\nno resuelve al empleado\nIssue #11" as F25 {
    consecuencia : marca y rastro de un acto sobre nadie
  }
}

package "Defectos que esta ejecucion abre" {
  class "TC-060 el nivel escala con\nPORTAL-RRHH - Issue #10" as F60 {
    causa : OrdinalIgnoreCase en MapaDeGruposDeAd.Nivel
    suite : verde, porque ID-05 no esta construido
  }
  class "TC-065 la audiencia del token\nno se comprueba - Issue #4" as F65 {
    causa : ValidateAudience = false
    dictamen : ADR-007, segunda mitad sin ejecutar
  }
}

F4 --> F65 : retirar el sustituto\nno restablecio el validador
F7 --> F25 : la misma clase de defecto\nen la otra ruta que escribe
F60 --> F65 : dos formas de alcanzar\nel nivel sin merecerlo

note right of F60
  Una comparacion laxa acepta el valor que se
  PARECE al grupo, no el que es. Ninguna pantalla
  lo delata y la suite puede estar verde: el
  fixture que lo ejerce no se ha construido.
end note

note bottom of F25
  CR #7 se aprobo para la asignacion de categoria y
  asi se ejecuto. La correccion de un fichaje es la
  otra ruta que nombra a una persona y sigue sin
  resolverla antes de escribir.
end note
@enduml
```

**`#6` — la acotación por dueño, resuelto.** `ServicioDeFichajes` acota las tres operaciones que reciben un empleado mediante `AcotarAsync`: exige nivel empleado, deja pasar a RRHH y, para el nivel empleado, compara `SujetoActualAsync` con el empleado del argumento y lanza `AccesoDenegadoException` si no coinciden. `TC-013` pasa con su rama positiva —RRHH sí lee el histórico ajeno, el propio interesado sí lee el suyo—, de modo que el caso distingue «acota» de «bloquea a todos».

**`#7` — la categoría sobre quien no existe, resuelto.** `AsignarCategoriaAsync` llama a `_atributos.LeerAsync` **antes** de abrir la unidad de trabajo y lanza `EmpleadoNoResueltoException` si no resuelve. `TC-052` verifica el rechazo **y la ausencia de efectos**: ni fila de categoría ni registro de acción. La rama positiva confirma que la comprobación no impide el caso de uso.

**`#5` — la cola de reintento, resuelto, y con él `AC-005`.** `CLS-008` existe como `ReintentoDeFichaje`, con `IEnviadorDeFichaje` y `TimeProvider` inyectables, y `tests/Portal.Tests` referencia `Portal.Web`. Las tres situaciones que el defecto nombra se ejercen sin red real: los métodos de caja negra cubren el corte que se restablece, el techo agotado y la conservación del instante del clic; los de caja blanca cubren el éxito al primer intento y las dos orillas exactas del techo de cinco minutos. `TC-004` a `TC-008` dejan de estar Blocked.

**`#4` — la identidad, corregido a medias.** Lo que el dictamen de ADR-007 ordenaba y el árbol cumple: el proveedor sustituto se retiró sin declarar tipo, `Program.cs` registra `AgregarIdentidadDelPortal` y `IdentidadDelPrincipal`, y el nivel se deriva de los claims del principal validado. `TC-057` pasa con la comprobación que el dictamen exige —se **envía** la cabecera delatora y se exige nivel empleado— y no por buscar el nombre en el código. Lo que no está hecho es la segunda mitad del mismo dictamen: `ServicioDeIdentidad.cs` sigue registrando `ValidateAudience = false`. Eso abre `TC-065`.

#### Los tres casos que fallan, y qué los distingue

```plantuml
@startuml
title Los tres casos que fallan y el punto exacto donde el resultado esperado no se produce

skinparam sequenceMessageAlign left
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam maxMessageSize 150

actor "Portador de la red\ncorporativa" as A
participant "Manejador OIDC" as M
participant "IdentidadDelPrincipal" as ID
participant "MapaDeGruposDeAd" as MAPA
participant "ServicioDeSesion" as SES
participant "Ruta de RRHH" as RH

== TC-057: la cabecera delatora, y pasa ==
A -> M : peticion con X-Sustituto-Grupos: portal-rrhh
M -> ID : principal validado sin claims de grupo
ID -> MAPA : GruposAsync("groups") devuelve vacio
MAPA --> SES : nivel empleado
SES --> A : la ruta de RRHH se rechaza

== TC-060: el grupo que solo se parece, y falla ==
A -> M : token legitimamente emitido
M -> ID : claim groups = PORTAL-RRHH
ID -> MAPA : GruposAsync devuelve ["PORTAL-RRHH"]
note right of MAPA
  [OBS-1] OrdinalIgnoreCase casa el valor con el
  grupo de RRHH: el nivel escala a Rrhh. Issue #10.
end note
MAPA --> SES : nivel RRHH

== TC-065: el token de otro cliente, y falla ==
A -> M : token valido emitido para OTRO cliente del realm
note right of M
  [OBS-2] ValidateAudience = false acepta el token:
  firma, emisor y caducidad se comprueban y la
  procedencia no. Issue #4, segunda mitad.
end note
M -> ID : el principal se acepta
ID -> MAPA : el claim de grupo eleva el nivel
MAPA --> RH : la operacion de RRHH se ejecuta

== TC-025: la correccion sobre quien no existe, y falla ==
A -> RH : CorregirAsync(id ausente de AD) con nivel RRHH
note right of RH
  [OBS-3] El servicio no consulta el directorio en
  ningun punto: escribe marca y registro de
  correccion para una persona inexistente.
  Issue #11.
end note
@enduml
```

| TC | Falla observada | Reproducción | Issue |
|---|---|---|---|
| TC-025 | `CorregirAsync` no consulta `IAtributosDeDirectorio` en ningún punto. Con un identificador ausente de AD escribe la marca y el registro de corrección, con `valor_anterior` y `motivo`, de un acto sobre nadie | Sesión RRHH, `CorregirAsync(IdDeAd.Desde("no-existe"), ...)` sobre un directorio sustituto que no lo contiene: devuelve `Registrada: true` y deja las dos escrituras | `Issue #11` |
| TC-060 | `MapaDeGruposDeAd.Nivel` compara con `StringComparison.OrdinalIgnoreCase`. `Nivel(["PORTAL-RRHH"])` devuelve `NivelDePermiso.Rrhh` | Construir el mapa con `GrupoDeRrhh = "portal-rrhh"` y evaluar con `PORTAL-RRHH` y con `Portal-Rrhh`: las dos escalan | `Issue #10` |
| TC-065 | `ServicioDeIdentidad` registra el manejador con `ValidateAudience = false`, contra lo que ADR-007 afirma que ninguna configuración desactiva | Emitir un token válido para otro cliente del mismo realm y presentarlo: se acepta y su claim de grupo resuelve el nivel | `Issue #4` |

**`TC-065` es un caso nuevo y se acuña en esta pasada.** `TC-057` comprueba de dónde sale el nivel y pasa; `TC-065` comprueba si el token que lo porta es de este cliente y falla. Son dos defensas distintas del mismo canal y ninguna sustituye a la otra: un token ajeno con el claim correcto supera `TC-057` y no debería superar `TC-065`.

**`TC-025` no es una regresión y no se le inventó severidad.** Es el mismo defecto que la iteración 1 registró, con la diferencia de que su mitad de la categoría ya está corregida: lo que la iteración 1 veía como un defecto único en dos rutas es hoy un defecto de una sola ruta, y esta ejecución lo señala con su propia issue para que la corrección no se dé por terminada con la mitad hecha.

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

**Lo que ha cambiado en el catálogo de bloqueos.** `TC-004` a `TC-008` pasan a Pass porque la cola de reintento existe y está probada; `TC-013`, `TC-026`, `TC-051`, `TC-052` y `TC-057` pasan a Pass con su caso; y los dieciséis casos de noticias dejan de ser «no ejecutables en esta fase» para ser Blocked, porque el módulo que les faltaba ya está. Ningún caso ha cambiado de dueño ni de punto de observación.

#### Lo que la ejecución deja sin verificar

**`AC-005` deja de estar inejecutable, y eso se mide con precisión.** Las cuatro propiedades que el criterio enuncia se ejercen ahora sin red real: no se pierde (`Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse`), conserva la hora del clic (`El_instante_registrado_es_el_del_clic_y_no_el_del_ultimo_intento`), no se duplica (una sola marca tras cinco intentos con la misma clave) y respeta el techo (`Pasados_cinco_minutos_cesa_y_no_escribe_ninguna_marca`). Lo que sigue sin ejercerse es la pulsación que sobrevive a una **recarga del navegador**: eso es `TC-061`, está diseñado y depende de un guion sobre `localStorage` que la capa visual no tiene.

**`NFR-001` sigue sin medirse.** Ni la carga de página ni la operación de fichar. `TC-003` y `TC-010` requieren navegador y red de referencia, y no hay medida que reportar. Una cifra aquí sería inventada.

**`AC-001`, `AC-002`, `AC-003` y `AC-004` no se declaran cumplidos.** `TC-055` está Blocked por reclutamiento; `TC-036` y los casos de noticias están Blocked; `TC-021` necesita un participante y una medición. `AC-002` y la adopción de `AC-004` pertenecen además a Construction y a la población real.

**Ningún criterio de aceptación se declara verificado.** Este documento declara qué caso lo ejerce, con qué evidencia y en qué estado, no un veredicto sobre el criterio.

#### El límite que esta ejecución no puede cruzar

La prueba corre sobre `feature/E1-R005` porque es el único árbol que porta el prototipo. `iteration/E1` no ha recibido ninguna fusión y `PR #1` sigue abierto con cambios pedidos: **lo que se ha ejecutado no es el incremento integrado, es la rama candidata**. La diferencia importa para quien lea este veredicto: un `success` sobre la rama candidata no dice nada sobre el árbol que la línea base congelaría, y `Issue #2` porta esa compuerta. Si la fusión cambia el árbol, la prueba se repite sobre `iteration/E1` y sus veredictos se re-emiten.

### Cobertura de ideas por requisito declarado

Todos los requisitos declarados y los cinco criterios de aceptación tienen al menos un `TC-NNN` con arista `Tests` hacia ellos, y ninguna idea de riesgo alto o medio queda sin caso. Eso no dice que el caso se haya ejecutado. El diagrama separa las cuatro cosas: lo que tiene veredicto y pasa, lo que falla, lo que está bloqueado por una pieza, y lo que está diseñado y sin intentar.

```plantuml
@startuml
title Cobertura de requisitos declarados - todo requisito y todo criterio tiene caso, y donde esta cada uno hoy

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Pass - la falla perseguida se observo ausente" {
  class "UC-001 Fichar\nTC-001 TC-002 TC-009 TC-011" as U1
  class "AC-005 cola de reintento\nTC-004 TC-005 TC-006 TC-007 TC-008" as A5
  class "UC-004 Consultar\nTC-012 TC-013" as U4
  class "UC-003 Directorio\nTC-016 TC-017 TC-020" as U3
  class "UC-008 Informe CSV\nTC-044 TC-045 TC-047" as U8
  class "UC-009 y UC-010\nTC-023 TC-024 TC-026\nTC-048 TC-049 TC-050 TC-051 TC-052" as U9
  class "Identidad\nTC-057" as ID
}

package "Fail - el defecto tiene issue" {
  class "TC-025 corregir no resuelve\nel empleado en AD\nIssue #11" as F1
  class "TC-060 el nivel escala con\nPORTAL-RRHH\nIssue #10" as F2
  class "TC-065 la audiencia del token\nno se comprueba\nIssue #4" as F3
}

package "Blocked - falta la pieza que el caso nombra" {
  class "Medicion en navegador\nTC-003 TC-010 TC-021" as B1
  class "Capa visual sin prueba\nTC-018 TC-019 TC-022 TC-054" as B2
  class "Rutas de RRHH y sesion\nTC-014 TC-015 TC-046 TC-053 TC-056" as B3
  class "Molde unico y primer uso\nTC-027 TC-055" as B4
  class "Noticias: el modulo existe,\nfalta el guion\nTC-028 a TC-043" as B5
}

package "Disenado sin veredicto" {
  class "TC-058 TC-059 TC-061\nTC-062 TC-063 TC-064" as D
}

class "Requirement NFR-001\nTC-003 TC-010\nninguna medida" as P1
class "Requirement NFR-003\nsiete casos, cinco Pass\nTC-058 disenado" as N3
class "Requirement CON-004\nTC-056 TC-057 TC-060 TC-065\ndos Fall" as C4

U1 --> A5 : AC-005 salio del bloqueo\ncon la cola separada de la pagina
F2 --> F3 : dos defensas del mismo canal,\ncorregir una no corrige la otra
F1 --> B3 : el defecto se leeria\nen la pantalla de correccion
B5 --> D : el guion de noticias\nes lo unico que falta

note right of A5
  No se pierde con el corte, conserva el
  instante del clic, no duplica con la misma
  clave y cesa al agotar los cinco minutos:
  las cuatro propiedades, ejercidas por
  separado y sin red real.
end note

note bottom of B5
  Portal.News esta en el arbol. El bloqueo
  cambio de causa: ya no falta el incremento,
  falta el guion de UC-002 y del ciclo
  editorial, y su dueno es el Tester.
end note
@enduml
```

**Los cinco criterios de aceptación, con el caso que los ejerce.** `AC-001` → `TC-001` y `TC-055`; `AC-002` → `TC-036`; `AC-003` → `TC-021`; `AC-004` → `TC-055`; `AC-005` → `TC-004` a `TC-008` y `TC-061`. Tener el caso no es haberlo pasado.

**Un `TC-NNN` con arista es cobertura declarada, no cobertura ejecutada.** Los 65 casos tienen su arista; 29 tienen veredicto.

### Qué verifica este catálogo, y qué no

**Verifica** que cada rama del diagrama de actividad de los diez casos de uso tiene al menos un caso de prueba, incluidos los desenlaces que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada—. Cada caso enuncia la falla plausible que intenta demostrar: el catálogo es adversarial por construcción.

**No verifica** el producto terminado. De los cinco criterios de aceptación, ninguno se ha ejercido por completo: `AC-005` tiene sus cuatro propiedades con sustitutos y le falta la recarga del navegador; `AC-001` tiene la mitad de dominio y le falta la observación con persona; `AC-002`, `AC-003` y `AC-004` no se han ejercido. El veredicto del criterio es del Test Evaluation Summary.

**No declara cobertura ejecutada.** De los 65 casos, 29 tienen veredicto —26 Pass y 3 Fail— y los otros 36 están Blocked o diseñados. La tasa de éxito sobre los 29 ejecutados —26 de 29— se puede calcular, pero no dice nada sobre el producto: dice cuántas de las fallas que el catálogo persigue se observaron ausentes en los casos que se pudieron correr.

**No fija umbrales nuevos.** Los cuatro umbrales que usa —3 s de carga, 1 s de fichar, 10 s de localizar el dato y el techo de 5 minutos— son los que declaran NFR-001, AC-003 y CON-022. Donde el requisito no declara cifra, el caso lo dice y no hereda un umbral de otro requisito.

**No confunde una suite verde con un canal cerrado.** `TC-060` y `TC-065` están escritos, citan su requisito y declaran su resultado esperado; los dos fallan, y la suite puede estar verde porque el fixture que provoca la falla no se ha construido. Esa es la razón por la que `## Test Data` nombra, para cada caso, el fixture que lo ejerce, incluidos los seis que faltan.

### La falla que cada caso busca, y las que no se ven en pantalla

El criterio de este catálogo es que un caso de prueba se diseña contra una falla concreta, no contra la confirmación de que el camino feliz funciona. Las de abajo son silenciosas: el sistema parece correcto en todas y el defecto solo aparece contando filas, comparando dos instantes, leyendo la configuración del validador o leyendo dos pantallas juntas. Dos de ellas son las que fallan hoy.

```plantuml
@startuml
title Cobertura adversarial - las fallas silenciosas que este catalogo existe para demostrar, y el caso que las demuestra

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Fallas que no se ven en pantalla" {
  class "Una marca duplicada no se ve:\nla pantalla confirma una sola vez" as S1 <<silencio>>
  class "Una hora de reconexion parece\nuna hora valida" as S2 <<silencio>>
  class "Un hueco por techo agotado parece\nun dia sin fichar" as S3 <<silencio>>
  class "Un directorio vacio y un AD caido\nse ven igual" as S4 <<silencio>>
  class "Un registro de auditoria de mas\nno rompe ninguna pantalla" as S5 <<silencio>>
  class "Un token ajeno se acepta:\nnadie mira la audiencia" as S6 <<silencio>>
  class "PORTAL-RRHH y portal-rrhh\ndan el mismo nivel" as S7 <<silencio>>
}

package "Casos que las demuestran" {
  class "TC-005 mismo POST repetido,\nuna sola marca" as C1
  class "TC-004 reloj desviado,\nsello del clic conservado" as C2
  class "TC-007 corte de mas de 5 min,\nninguna marca inventada" as C3
  class "TC-016 AD sin respuesta contra\nTC-018 sin coincidencias" as C4
  class "TC-009 el fichaje no escribe rastro\ncontra TC-027 la categoria si" as C5
  class "TC-065 token valido de OTRO\ncliente del realm -- FALLA" as C6
  class "TC-060 claim que se parece\nal de RRHH -- FALLA" as C7
}

package "Y las que si se ven, pero se confirman por error" {
  class "TC-023 rastro que falla sin\nrevertir la marca" as D1
  class "TC-047 dos marcas de la hora\nrepetida de octubre" as D2
  class "TC-019 nada cacheado en el cliente" as D3
  class "TC-026 operacion de RRHH desde\nnivel de empleado" as D4
  class "TC-058 atomicidad en las\ncuatro rutas restantes" as D5
  class "TC-025 correccion sobre quien\nno existe en AD -- FALLA" as D6
}

S1 --> C1
S2 --> C2
S3 --> C3
S4 --> C4
S5 --> C5
S6 --> C6
S7 --> C7
D1 --> S1 : atomicidad
D2 --> S2 : ambiguedad
D3 --> S4 : cache que disfraza
D4 --> S5 : privilegio
D5 --> S1 : la mitad que faltaba
D6 --> S5 : un rastro sobre nadie

note bottom of C4
  Este par es una sola prueba en dos casos: si los dos
  estados comparten texto o apariencia, el actor lee
  «no hay companeros» cuando lo que ocurre es que AD
  no responde (SS-U-13).
end note

note bottom of C5
  El par va junto a proposito. Un molde unico de
  auditoria hace fallar el primero o el segundo, y
  ninguno de los dos falla en la pantalla (R006).
end note

note bottom of C6
  La suite esta verde y el defecto dentro: no hay
  ningun fixture que emita un token para otro cliente
  del realm. El caso lo nombra; el fixture que lo
  ejerce, ID-07, no esta construido.
end note

note bottom of C7
  Igual que C6: verde por ausencia de fixture, no por
  ausencia de defecto. ID-05 no esta construido, y
  la comparacion laxa resuelve el nivel con solo
  cambiar la capitalizacion.
end note
@enduml
```

**Tres de las nueve se confirman por error y son las que más cuesta ver.** `TC-026` y `TC-051` pasan comprobando que el dominio rechaza un nivel de empleado inyectado por la prueba: verifican que el guardián funciona, no que el nivel se haya obtenido legítimamente — eso lo miran `TC-057`, `TC-060` y `TC-065`, y dos de los tres fallan. `TC-025` escribe un rastro sobre una persona inexistente y ninguna pantalla lo delata.

### El puente de caso de uso a caso de prueba

```plantuml
@startuml
title Del escenario de caso de uso al caso de prueba ejecutable - el puente UC a TC (Elaboration It-2)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Test Designer|
start
:Leer la especificacion del caso de uso\ny quedarse con cada rama del diagrama\nde actividad, no solo con el camino feliz;
:Por cada rama, enunciar la falla plausible\nque el caso intenta demostrar;
note right
  Un caso sin falla plausible en mente es una
  confirmacion, no una prueba. El criterio de
  este catalogo es adversarial.
end note
if (la rama es una excepcion silenciosa?) then (si)
  :Escribir un caso aparte para ella;
else (no)
endif
:Asignar TC-NNN y fijar precondicion, dato\nde entrada, resultado esperado y criterio\nde paso y de fallo;
:Declarar el punto de costura que el caso necesita\ny el fixture que lo ejerce;
if (existe hoy el punto de costura y el fixture?) then (si)
  :Marcar el caso con su estado de diseno;
else (no)
  :Marcar el caso BLOQUEADO y nombrar\nla pieza que falta y su dueno;
  note right
    Un caso con el punto de costura pero sin
    fixture es el que deja la suite verde con
    el defecto dentro: TC-060 y TC-065.
  end note
endif
:Registrar el TC-NNN en el catalogo\ny su arista Tests;
stop
|Tester|
start
:Tomar los casos guionizables;
:Guionizarlos en Portal.Tests;
:Ejecutarlos contra los sustitutos;
stop
|Test Manager|
start
:Emitir el veredicto por caso en el\nTest Evaluation Summary;
stop
@enduml
```

### Arquitectura de automatización — arnés, sustitutos y dobles

`tests/Portal.Tests` es un solo proyecto con once ficheros y referencia los seis módulos de dominio y `Portal.Web`. Esa referencia es lo que hace observable la cola de reintento y lo que separa la cobertura de esta iteración de la anterior.

```plantuml
@startuml
title Arquitectura de automatizacion de la prueba - arnes, sustitutos y dobles (CON-014)

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Prueba - tests/Portal.Tests, un proyecto, once ficheros, referencia los siete modulos" {
  component "Uc001FicharTests\nUc009CorreccionTests" as T_FIC
  component "Uc003DirectorioTests\nDirectorioYProyeccionTests" as T_DIR
  component "AcOtacionYCategoriasTests" as T_ACOT
  component "AuditoriaYSesionTests" as T_AUD
  component "IdentidadYConfiguracionTests" as T_IDENT
  component "InstantesYPeriodoTests" as T_PER
  component "ReintentoDeFichajeTests\nenviador que corta, reloj que avanza" as T_RET
}

package "Sustitutos que el equipo controla (CON-014)" {
  component "Emisor OIDC de prueba\nissuer, client id y secret de marcador" as STUB_OIDC
  component "Directorio de prueba LDAP\ncon puesto y extension vacios" as STUB_LDAP
  database "AlmacenDelPortal en proceso\nsustituye a PostgreSQL 18" as DB
}

package "Bajo prueba - los subsistemas del Software Architecture Document" {
  component "COMP-002 Frontera de Identidad" as C2
  component "COMP-003 Proyeccion del Directorio" as C3
  component "COMP-004 Registro de Fichajes" as C4
  component "COMP-005 Gestion Editorial de Noticias" as C5
  component "COMP-006 Rastro de Auditoria" as C6
  component "COMP-001 Portal Web\nReintentoDeFichaje (CLS-008)" as C1
}

T_IDENT --> C2
T_DIR --> C3
T_FIC --> C4
T_ACOT --> C4
T_ACOT --> C3
T_AUD --> C6
T_PER --> C4
T_RET --> C1 : el enviador y el reloj\nentran por constructor
C2 --> STUB_OIDC
C3 --> STUB_LDAP
C4 --> DB
C6 --> DB

note right of STUB_LDAP
  Los huecos de puesto y extension se
  construyen en el sustituto, no se
  esperan del AD real (R001).
end note

note bottom of T_RET
  La cola ya esta separada de la pagina: CLS-008
  existe como clase con enviador y reloj
  inyectables, y las cuatro propiedades de AC-005
  se ejercen sin red real y sin navegador.
  Lo que sigue sin probarse es su conductor en el
  navegador -localStorage y recarga-, que es TC-061.
end note

note bottom of C5
  Portal.News esta en el arbol y ningun fichero de
  Portal.Tests lo ejercita: los dieciseis casos de
  noticias estan Blocked por falta de guion y su
  dueno es el Tester.
end note
@enduml
```

**Lo que el arnés alcanza y lo que no, y por qué.** El almacén en proceso sustituye a PostgreSQL 18 sin violar `CON-003`: los casos verifican el efecto —una fila, no dos— y no el motor, de modo que siguen valiendo cuando el almacén real entre. Lo que el arnés **no** alcanza es la capa visual: `Portal.Web` está referenciado para llegar a `ReintentoDeFichaje`, y ninguno de los once ficheros construye un `PageModel`, abre una vista ni toca `localStorage`. Ese es el hueco que bloquea `TC-018`, `TC-019`, `TC-022` y `TC-054`.

**Los dobles no sustituyen al validador.** El emisor OIDC de prueba emite tokens de verdad y el manejador los valida de verdad; lo único sustituido es la autoridad. Es la frontera que ADR-007 traza, y por eso `TC-057` puede pasar sin ninguna clase que «haga de usuario».

### Ciclo de vida de un caso de prueba

```plantuml
@startuml
title Ciclo de vida de un caso de prueba - del diseno al veredicto, y quien cierra cada transicion

hide empty description
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

[*] --> Disenado : el Test Designer lo escribe con precondicion,\ndato, salida esperada y criterio de paso
Disenado : vive en el catalogo del Test Case, con su TC-NNN
Disenado --> Guionizado : el Tester lo implementa en Portal.Tests\ny la CI del proyecto lo ejecuta
Disenado --> Bloqueado : falta el arnes, el sustituto\nel fixture o el punto de costura
Guionizado --> Ejecutado : corre contra los sustitutos
Ejecutado --> Pasa : el resultado observado es el esperado
Ejecutado --> Falla : el resultado difiere del esperado
Bloqueado --> Guionizado : la pieza que faltaba existe
Falla --> EnVerificacion : el dueno entrega el cambio\ncon la CI en verde
EnVerificacion --> Pasa : el Tester reproduce el escenario y pasa
EnVerificacion --> Falla : el escenario sigue fallando
Pasa --> Reabierto : la regresion lo vuelve a poner en rojo
Reabierto --> EnVerificacion : se retoma el mismo caso
Pasa --> [*] : el conjunto queda en verde al cerrar la fase

note right of Disenado
  Un caso que se queda aqui al cerrar la fase
  no es un caso: es una intencion. El catalogo
  nombra la pieza que falta y su dueno.
end note

note bottom of Falla
  El defecto se registra en el registro de
  issues del SCM con nature:defect. Este
  catalogo no lleva una segunda cuenta.
end note

note bottom of EnVerificacion
  Cierra el Tester que reproduce el escenario,
  no quien implemento el cambio.
end note
@enduml
```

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

