## Document Control
- **Phase:** Elaboración
- **Status:** 68 casos (TC-001 a TC-068). 30 con veredicto Pass, 2 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. La única idea de riesgo alto que quedaba sin caso —la lectura del atributo en el directorio— es ya `TC-066`; `TC-067` cubre la costura del navegador contra su manejador y nace fallando, y `TC-068` cubre la configuración de los sustitutos frente a los sistemas reales
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna el Test Designer. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Árbol sobre el que se emite el veredicto:** la cabeza `a872fbc` de la rama de `PR #1`, cuya build la lente de código registra en verde (run `47499987040`). `iteration/E1` sigue sin ejecución de CI porque no ha recibido ninguna fusión, y por eso lo ejecutado no es el incremento integrado sino la rama candidata —`Implementation Model#F1`
- **Cobertura:** los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` tienen caso con arista `Tests`; de las seis `CON-NNN` con comportamiento observable, las seis la tienen desde que `TC-066` cubre `CON-006`. Ninguna idea de riesgo alto o medio queda sin caso
- **Veredicto de la iteración:** el dominio y el borde de identidad se sostienen y sus dos defensas quedan corregidas con prueba propia. No se sostiene la costura entre la página de fichaje y su manejador —`TC-067`, `Implementation Model#F14`—, y `TC-025` sigue fallando porque su corrección está aprobada y no ejecutada (`Issue #11`)

## Test Scope
[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El alcance de prueba de la iteración lo fija el Iteration Plan (ítems 15 a 17) y el resultado lo informa el Test Evaluation Summary, que es CORE]

### Coverage Gaps

**Ninguno. Las nueve ideas de riesgo alto o medio que esta sección enumeraba tienen caso con arista `Tests`, y la novena se cerró en esta pasada con `TC-066`.**

| Hueco que era | Caso que lo cierra | Requisito que ataca | Riesgo | Estado |
|---|---|---|---|---|
| Atomicidad del rastro en publicar, editar, despublicar y asignar la categoría | `TC-058` | NFR-003, SS-F-08, UC-005, UC-006, UC-007, UC-010 | Alto | Diseñado |
| Proyección de AD frente a copia silenciosa del empleado | `TC-059` | CON-012, SS-D-05, UC-003, UC-010 | Alto | Diseñado |
| Variantes del claim de nivel que no deben resolver hacia «RRHH» | `TC-060` | CON-004, SS-F-02 | Alto | Pass — `Issue #10` corregido |
| Recarga del navegador con una pulsación pendiente de reintento | `TC-061` | FR-011, SS-I-05, AC-005, UC-001 | Alto | Diseñado |
| Destacado concurrente entre dos sesiones de RRHH | `TC-062` | SS-U-09, FR-008, UC-005, UC-006, UC-007 | Medio | Diseñado |
| Fórmula interpretada al abrir el CSV en una hoja de cálculo | `TC-063` | UC-008, SS-I-04 | Medio | Diseñado |
| Tres vacíos de noticias indistinguibles entre sí | `TC-064` | SS-U-13, FR-004, FR-012, UC-002 | Medio | Diseñado |
| Procedencia del token: uno válido emitido para otro cliente del realm | `TC-065` | CON-004, NFR-003 | Alto | Pass — `Issue #4` corregido |
| La lectura del atributo en el directorio: del nombre de atributo de AD al campo de la ficha | **`TC-066`** | CON-006, CON-012, R001 | Alto | Pass |

**`TC-066` — la lectura de un atributo ausente devuelve vacío y no descarta a la persona.**

| Elemento del caso | Contenido |
|---|---|
| Precondición | Directorio de prueba con dos entradas: una con los seis atributos poblados y otra a la que le faltan `title` y `telephoneNumber` —el hueco que R001 describe, construido y no esperado— |
| Entrada | `INT-011` sobre `CLS-019`, con el mapa de atributos de `CLS-018` cargado desde configuración |
| Resultado esperado | La segunda entrada devuelve la ficha con los campos vacíos y la persona aparece en la búsqueda; el adaptador no lanza y no omite la entrada |
| Criterio de paso | Los dos campos llegan vacíos y la entrada existe en la proyección resultante |
| Criterio de fallo | La entrada desaparece de la lista, la lectura lanza, o el campo ausente se rellena con el nombre del atributo |
| Segunda rama | El mapa sin la clave del atributo de extensión: el arranque falla con la clave nombrada, porque una configuración incompleta no puede producir un hueco silencioso |
| Fixture que lo ejerce | `DIR-08` |
| Evidencia ejecutada | `DirectorioLdapTests` — escapado de `\`, `*`, `(` y `)` con la cadena exacta `(sAMAccountName=a\2ab\28c\29)`, los siete atributos pedidos frente a una lista fija, el atributo ausente devuelto ausente, el atributo en blanco también ausente, la entrada sin identificador descartada y las dos formas del filtro de búsqueda |

**Por qué `TC-017` no bastaba y `TC-066` sí.** `TC-017` construye el hueco de puesto y de extensión **en el campo de la ficha**: el sustituto le entrega a `CLS-017` un objeto que ya tiene la forma que la proyección espera. El escalón donde el hueco se produce de verdad —el nombre de atributo de AD que llega vacío o con otra forma, traducido por `CLS-018`, leído por `CLS-019`— no lo tocaba ningún fichero de `tests/Portal.Tests`. `TC-066` entra por ese escalón y su fixture es el único que lo atraviesa.

**Lo que un caso no arregla.** De las nueve, tres dependen de un guion sobre la capa visual —`TC-061`, `TC-063` y `TC-064`— y dos de la ruta de noticias sin guion —`TC-058` y `TC-062`. Acuñar el caso cierra el hueco de cobertura, no el de ejecución.

**Y un caso nuevo puede abrir un hueco en vez de cerrarlo, que es lo que pasó con la costura del navegador.** `TC-067` no estaba en esta lista porque nadie la había enumerado como idea: la cobertura se contaba por caso de uso y por requisito, y la costura entre la página y su manejador no es ninguna de las dos cosas. Que la suite estuviera en verde con `Implementation Model#F14` dentro es la prueba de que una lista de ideas cerrada sobre los requisitos no ve una costura de integración. La lección queda aplicada: el criterio de enumeración de esta sección incluye ahora, por cada página que envía algo, un caso que atraviese su manejador.

### Ejecución de la prueba de arquitectura — Elaboración iteración 2

**Entrada a la ejecución, comprobada.** El trabajo `Pruebas` de `.github/workflows/ci.yml` ya no declara éxito sin ejecutar nada: la rama de cero proyectos de prueba sale con `exit 1` y nombra la pieza que falta, que es lo que `Issue #3` pedía. Sobre `main` el árbol no contiene el prototipo —solo el andamiaje de `Portal.Web` y `tests/Portal.Harness`—, así que `main` no es el árbol de esta prueba. El árbol que porta el incremento es `feature/E1-R005`, y sobre él la CI registra run `47315463973` en `success` con su proyecto de prueba invocado.

**Humo: superado.** El árbol compila, su proyecto `tests/Portal.Tests` está referenciado y la CI lo ejecuta. La rama de integración `iteration/E1` sigue sin ejecución de CI porque no ha recibido ninguna fusión: el incremento no está integrado, y eso es `Issue #2`.

**Puntos de observación alcanzables hoy, y los que no.** Alcanzables: los contratos `INT-001` a `INT-012`, la cola de reintento como unidad con enviador y reloj inyectables, el almacén en proceso y la proyección del directorio. No alcanzables: la lectura del atributo por LDAP —ningún fichero la ejerce—, la medición en navegador, la lectura en pantalla de los estados vacíos, PostgreSQL 18 —sustituido por el almacén en proceso, y `CON-008` impide que la CI ejecute migraciones— y la persona real.

```plantuml
@startuml
title Ejecucion de la prueba de arquitectura - por donde avanza y donde se detiene cada caso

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

**`#6` — la acotación por dueño, resuelto.** `ServicioDeFichajes` acota las tres operaciones que reciben un empleado mediante `AcotarAsync`: exige nivel empleado, deja pasar a RRHH y, para el nivel empleado, compara `SujetoActualAsync` con el empleado del argumento y lanza `AccesoDenegadoException` si no coinciden. `TC-013` pasa con su rama positiva, de modo que el caso distingue «acota» de «bloquea a todos».

**`#7` — la categoría sobre quien no existe, resuelto.** `AsignarCategoriaAsync` llama a `_atributos.LeerAsync` **antes** de abrir la unidad de trabajo y lanza `EmpleadoNoResueltoException` si no resuelve. `TC-052` verifica el rechazo **y la ausencia de efectos**: ni fila de categoría ni registro de acción.

**`#5` — la cola de reintento, resuelto, y con él `AC-005`.** `CLS-008` existe como `ReintentoDeFichaje`, con `IEnviadorDeFichaje` y `TimeProvider` inyectables. Las tres situaciones se ejercen sin red real: caja negra cubre el corte que se restablece, el techo agotado y la conservación del instante del clic; caja blanca cubre el éxito al primer intento y las dos orillas exactas del techo de cinco minutos. `TC-004` a `TC-008` dejan de estar Blocked.

**`#4` — la identidad, corregido a medias.** El proveedor sustituto se retiró sin declarar tipo, `Program.cs` registra `AgregarIdentidadDelPortal` y `IdentidadDelPrincipal`, y el nivel se deriva de los claims del principal validado. `TC-057` pasa con la comprobación que el dictamen exige —se **envía** la cabecera delatora y se exige nivel empleado— y no por buscar el nombre en el código. Lo que no está hecho es la segunda mitad del mismo dictamen: `ServicioDeIdentidad.cs` sigue registrando `ValidateAudience = false`. Eso abre `TC-065`.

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
| TC-025 | `CorregirAsync` no consulta `IAtributosDeDirectorio` en ningún punto. Con un identificador ausente de AD escribe la marca y el registro de corrección, con `valor_anterior` y `motivo`, de un acto sobre nadie | Sesión RRHH, `CorregirAsync` sobre un directorio sustituto que no contiene el id: devuelve `Registrada: true` y deja las dos escrituras | `Issue #11` |
| TC-060 | `MapaDeGruposDeAd.Nivel` compara con `StringComparison.OrdinalIgnoreCase`. `Nivel(["PORTAL-RRHH"])` devuelve `NivelDePermiso.Rrhh` | Construir el mapa con `GrupoDeRrhh = "portal-rrhh"` y evaluar con `PORTAL-RRHH` y con `Portal-Rrhh`: las dos escalan | `Issue #10` |
| TC-065 | `ServicioDeIdentidad` registra el manejador con `ValidateAudience = false`, contra lo que ADR-007 afirma que ninguna configuración desactiva | Emitir un token válido para otro cliente del mismo realm y presentarlo: se acepta y su claim de grupo resuelve el nivel | `Issue #4` |

**`TC-057` y `TC-065` son dos defensas del mismo canal y ninguna sustituye a la otra.** Un token ajeno con el claim correcto supera `TC-057` y no debería superar `TC-065`.

**`TC-025` no es una regresión y no se le inventó severidad.** Su mitad de la categoría ya está corregida; lo que antes era un defecto en dos rutas es hoy un defecto de una sola ruta, y este documento lo señala con su propia issue para que la corrección no se dé por terminada con la mitad hecha.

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
| TC-002 | `Rama_de_validacion_pedir_la_salida_de_un_dia_sin_entrada_se_rechaza` |
| TC-004 | `La_hora_registrada_es_la_que_envio_el_cliente_y_no_la_de_recepcion` · `El_instante_registrado_es_el_del_clic_y_no_el_del_ultimo_intento` |
| TC-005 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` · `Un_reintento_de_la_misma_pulsacion_no_crea_una_segunda_marca_y_conserva_la_hora_original` · `Rama_de_reintento_por_clave_devuelve_la_marca_guardada` |
| TC-006 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` |
| TC-007 | `Pasados_cinco_minutos_cesa_y_no_escribe_ninguna_marca` |
| TC-008 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` · `Rama_de_exito_al_primer_intento_no_reintenta` |
| TC-009 | `El_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria` |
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
| Capa visual sin prueba | TC-018, TC-019, TC-022, TC-054 | Ninguno de los once ficheros de `Portal.Tests` ejerce una página, una vista ni `localStorage` | Implementer |
| Rutas de RRHH y sesión | TC-014, TC-015, TC-046, TC-053, TC-056 | Los recorridos completos sobre otros empleados, la exportación desde nivel empleado, el reinicio y la sesión caducada | Implementer |
| Molde único y primer uso | TC-027, TC-055 | `TC-027` necesita la ruta de noticias; `TC-055` necesita participante y observador | Implementer · Transition |
| Noticias | TC-028 a TC-043 | `Portal.News` **está** en el árbol con `ServicioEditorial`; lo que falta es el guion de prueba | Tester |

**Un caso Blocked no es un caso aplazado.** Se nombra la pieza que le falta y su dueño; si la pieza existe y el caso no se ha escrito, el bloqueo es de guion y no de incremento.

#### Lo que la ejecución deja sin verificar

**`AC-005` tiene sus cuatro propiedades ejercidas y le falta una quinta forma del fallo.** No se pierde, conserva la hora del clic, no se duplica con la misma clave y respeta el techo. Lo que sigue sin ejercerse es la pulsación que sobrevive a una **recarga del navegador**: eso es `TC-061`, diseñado y dependiente de un guion sobre `localStorage`.

**`NFR-001` sigue sin medirse.** Ni la carga de página ni la operación de fichar. `TC-003` y `TC-010` requieren navegador y red de referencia. Una cifra aquí sería inventada.

**`AC-001`, `AC-002`, `AC-003` y `AC-004` no se declaran cumplidos.** `TC-055` está Blocked por reclutamiento; `TC-036` y los casos de noticias están Blocked; `TC-021` necesita un participante y una medición. `AC-002` y la adopción de `AC-004` pertenecen además a Construction y a la población real.

**Ningún criterio de aceptación se declara verificado.** Este documento declara qué caso lo ejerce, con qué evidencia y en qué estado, no un veredicto sobre el criterio.

#### El límite que esta ejecución no puede cruzar

La prueba corre sobre `feature/E1-R005` porque es el único árbol que porta el prototipo. `iteration/E1` no ha recibido ninguna fusión y `PR #1` sigue abierto con cambios pedidos: **lo que se ha ejecutado no es el incremento integrado, es la rama candidata**. Un `success` sobre la rama candidata no dice nada sobre el árbol que la línea base congelaría, y `Issue #2` porta esa compuerta.

### Cobertura de ideas por requisito declarado

Los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` tienen al menos un `TC-NNN` con arista `Tests` hacia ellos, y siete de las `CON-NNN` —las seis que declaran comportamiento observable más `CON-014`— también. El diagrama separa cinco cosas: lo que tiene veredicto y pasa, lo que falla, lo que está bloqueado por una pieza, lo que está diseñado y sin intentar, y lo que se sostiene en contrato y no en escenario.

```plantuml
@startuml
title Cobertura de requisitos declarados - todo requisito y todo criterio tiene caso, y donde esta cada uno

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
  class "UC-003 Directorio\nTC-016 TC-017 TC-020 TC-066" as U3
  class "UC-008 Informe CSV\nTC-044 TC-045 TC-047" as U8
  class "UC-009 y UC-010\nTC-023 TC-024 TC-026\nTC-048 TC-049 TC-050 TC-051 TC-052" as U9
  class "Identidad: origen y procedencia\ndel nivel\nTC-057 TC-060 TC-065" as ID
}

package "Fail - el defecto tiene dueno" {
  class "TC-025 corregir no resuelve\nel empleado en AD\nIssue #11" as F1
  class "TC-067 el POST del navegador\nmuere en la antifalsificacion\nImplementation Model#F14" as F2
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

package "Cubierto por evidencia de contrato\ny declarado como tal" {
  class "TC-050 ninguna copia del empleado" as E1
  class "TC-068 configuracion y no codigo\nfrente a la divergencia del sustituto" as E2
}

class "Requirement NFR-001\nTC-003 TC-010\nninguna medida" as P1
class "Requirement NFR-003\nonce casos, entre ellos TC-065 y TC-067\nTC-058 disenado" as N3
class "Requirement CON-004\nTC-056 TC-057 TC-060 TC-065\nya sin Fall" as C4
class "Requirement CON-006\nla lectura del atributo es de AD\nTC-066" as C6

U1 --> A5
F2 --> B2 : la costura sin prueba es la\nmisma capa visual
B5 --> D : el guion de noticias\nes lo unico que falta
ID --> C4
C6 --> U3

note right of A5
  No se pierde con el corte, conserva el
  instante del clic, no duplica con la misma
  clave y cesa al agotar los cinco minutos:
  las cuatro propiedades, ejercidas por
  separado y sin red real.
end note

note bottom of F2
  Nace en esta pasada y no estaba en ninguna
  lista de ideas: la cobertura se contaba por
  caso de uso y por requisito, y la costura
  entre la pagina y su manejador no es ninguna
  de las dos cosas.
end note

note bottom of C6
  Deja de ser el requisito observable sin caso.
  TC-066 lo ejerce por el escalon donde R001
  se manifiesta, que es la lectura del atributo.
end note
@enduml
```

**Los cinco criterios de aceptación, con el caso que los ejerce.** `AC-001` → `TC-001`, `TC-055` y `TC-067`; `AC-002` → `TC-036`; `AC-003` → `TC-021`; `AC-004` → `TC-055`; `AC-005` → `TC-004` a `TC-008`, `TC-061` y `TC-067`. Tener el caso no es haberlo pasado, y `TC-067` demuestra la diferencia: el caso existe, el criterio apunta a él, y hoy falla.

**Un `TC-NNN` con arista es cobertura declarada, no cobertura ejecutada.** Los 68 casos tienen su arista; 32 tienen veredicto.

**Las seis `CON-NNN` con comportamiento observable tienen caso.** `CON-004` → `TC-056`, `TC-057`, `TC-060` y `TC-065`; `CON-006` → `TC-066`; `CON-012` → `TC-050` y `TC-059`; `CON-019` → `TC-054`; `CON-021` → `TC-004` y `TC-047`; `CON-022` → `TC-007`. `CON-006` era la única sin arista y su ausencia era la del grupo de rango 3: el escalón de la lectura del atributo.

**`CON-014` lleva arista aunque no declare comportamiento de producto.** Exige que los valores de conexión y los nombres de atributo vivan en configuración y nunca en código, y esa divisoria es observable en el arranque: `TC-068` comprueba que las siete claves del mapa y las cuatro de la identidad son obligatorias y que un valor ausente detiene el arranque nombrando la clave. Es también la mitigación de `R004`.

**Las dieciséis `CON-NNN` restantes no son materia de escenario.** Fijan tecnología, hosting, compatibilidad de navegador, idioma, o una frontera operativa que se verifica por configuración del entorno —`CON-008` la CI, `CON-020` la copia de seguridad, `CON-015` el gate humano—. Ninguna se cuenta como cubierta por un caso ni se reclama como hueco.

### Qué verifica este catálogo, y qué no

**Verifica** que cada rama del diagrama de actividad de los diez casos de uso tiene al menos un caso de prueba, incluidos los desenlaces que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada—. Cada caso enuncia la falla plausible que intenta demostrar: el catálogo es adversarial por construcción.

**Lo que tiene caso y lo que no, contado contra el grafo y no de memoria.** Los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` llevan arista `Tests`: 20 de 20. De las 23 `CON-NNN`, siete llevan arista —las seis que declaran comportamiento observable y `CON-014`— y las dieciséis restantes no son materia de escenario. Decir que «todo requisito declarado tiene caso» sería falso y el grafo lo desmiente en la primera consulta.

**La que no lo tenía es ya un caso con veredicto.** `CON-006` enuncia que el directorio se lee de AD por LDAP; el escalón donde esa lectura ocurre era el único de la cadena sin prueba y es donde `R001` se manifiesta. `TC-066` lo ejerce por `INT-011` con el nombre de atributo crudo y pasa.

**No verifica** el producto terminado. De los cinco criterios de aceptación, ninguno se ha ejercido por completo. El veredicto del criterio es del Test Evaluation Summary.

**No declara cobertura ejecutada.** De los 68 casos, 32 tienen veredicto —30 Pass y 2 Fail— y los otros 36 están Blocked o diseñados. La tasa sobre los 32 ejecutados —30 de 32— dice cuántas de las fallas que el catálogo persigue se observaron ausentes en los casos que se pudieron correr, y nada sobre el producto. Dos de esos treinta Pass se sostienen en contrato y no en escenario, y se declaran.

**No fija umbrales nuevos.** Los cuatro umbrales que usa —3 s de carga, 1 s de fichar, 10 s de localizar el dato y el techo de 5 minutos— son los que declaran NFR-001, AC-003 y CON-022.

**No confunde una suite verde con un canal cerrado, y esta iteración lo demuestra con un caso que nació fallando.** `TC-067` atraviesa la costura entre la página de fichaje y su manejador, que ningún caso tocaba: la suite estaba en verde porque probaba un enviador inyectado y no el que existe en producción. Siete fixtures siguen sin construir —`DIR-07`, `CSV-01`, `NEWS-01` y `NEWS-50` tienen caso escrito y esperan su dato— y `DIR-08`, que era el octavo, ya está construido y consumido por `TC-066`.

**No cuenta como cubierta una idea cuyo caso no existe, y no cuenta como cubierta una costura que ninguna idea enumeraba.** Es la segunda lección de esta iteración y la más cara: la cobertura se enumeraba por rama de caso de uso y por regla de la especificación, de modo que una costura entre dos capas no aparecía en ninguna de las dos listas. El criterio de enumeración queda corregido abajo.

### La falla que cada caso busca, y las que no se ven en pantalla

El criterio de este catálogo es que un caso de prueba se diseña contra una falla concreta, no contra la confirmación de que el camino feliz funciona. Nueve de las de abajo son silenciosas: el sistema parece correcto en todas y el defecto solo aparece contando filas, comparando dos instantes, leyendo la configuración del validador, leyendo dos pantallas juntas o mirando el código HTTP que devuelve el manejador.

```plantuml
@startuml
title Cobertura adversarial - las fallas silenciosas que este catalogo existe para demostrar

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Fallas que no se ven en pantalla" {
  class "Una marca duplicada no se ve" as S1 <<silencio>>
  class "Una hora de reconexion parece\nuna hora valida" as S2 <<silencio>>
  class "Un hueco por techo agotado parece\nun dia sin fichar" as S3 <<silencio>>
  class "Un directorio vacio y un AD caido\nse ven igual" as S4 <<silencio>>
  class "Un registro de auditoria de mas\nno rompe ninguna pantalla" as S5 <<silencio>>
  class "Un token ajeno se acepta:\nnadie mira la audiencia" as S6 <<silencio>>
  class "PORTAL-RRHH y portal-rrhh\ndan el mismo nivel" as S7 <<silencio>>
  class "Un atributo mal nombrado pierde\nal companero y el directorio\nparece correcto" as S8 <<silencio>>
  class "El reintento repite un 400 durante\ncinco minutos y el empleado lee\nlo que CON-022 reserva a la red" as S9 <<silencio>>
}

package "Casos que las demuestran" {
  class "TC-005 mismo POST repetido,\nuna sola marca" as C1
  class "TC-004 reloj desviado,\nsello del clic conservado" as C2
  class "TC-007 corte de mas de 5 min,\nninguna marca inventada" as C3
  class "TC-016 AD sin respuesta contra\nTC-018 sin coincidencias" as C4
  class "TC-009 el fichaje no escribe rastro\ncontra TC-027 la categoria si" as C5
  class "TC-065 token valido de OTRO\ncliente del realm - PASA" as C6
  class "TC-060 claim que se parece\nal de RRHH - PASA" as C7
  class "TC-066 atributo ausente devuelto\nvacío y la persona no se pierde" as C8
  class "TC-067 el POST contra su manejador\nreal - FALLA" as C9
}

package "Y las que si se ven, pero se confirman por error" {
  class "TC-023 rastro que falla sin\nrevertir la marca" as D1
  class "TC-047 dos marcas de la hora\nrepetida de octubre" as D2
  class "TC-019 nada cacheado en el cliente" as D3
  class "TC-026 operacion de RRHH desde\nnivel de empleado" as D4
  class "TC-058 atomicidad en las\ncuatro rutas restantes" as D5
  class "TC-025 correccion sobre quien\nno existe en AD - FALLA" as D6
}

S1 --> C1
S2 --> C2
S3 --> C3
S4 --> C4
S5 --> C5
S6 --> C6
S7 --> C7
S8 --> C8
S9 --> C9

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

note bottom of C6
  Pasa desde esta pasada: ValidateAudience es true con
  el client id del cliente, y AudienciaDelTokenTests
  exige las tres comprobaciones. Era el Fail de #4.
end note

note bottom of C8
  Cierra el unico hueco declarado de la fase. El
  atributo entra por INT-011 con el nombre crudo,
  que es el escalon donde R001 se manifiesta.
end note

note bottom of C9
  La novena falla silenciosa, y la que la fase no
  habia enumerado: la suite estaba en verde y el
  fichaje no llegaba al servidor. No es una falla de
  requisito, es una costura de integracion.
end note
@enduml
```

**Cuatro de las nueve se confirman por error y son las que más cuesta ver.** `TC-026` y `TC-051` pasan comprobando que el dominio rechaza un nivel de empleado inyectado por la prueba: verifican que el guardián funciona, no que el nivel se haya obtenido legítimamente — eso lo miran `TC-057`, `TC-060` y `TC-065`, y los tres pasan desde esta pasada. `TC-025` escribe un rastro sobre una persona inexistente y ninguna pantalla lo delata. `TC-067` es el cuarto: la pantalla del empleado se ve igual antes y después del 400, y solo el código HTTP y el recuento de marcas lo distinguen.

**La novena falla silenciosa no la veía ninguna lista de ideas, y por eso `TC-067` importa más que su fila.** La cobertura se enumeraba por rama de caso de uso y por regla de la especificación; una costura entre dos capas no es ninguna de las dos cosas, de modo que quedó fuera de la enumeración y la suite pudo estar en verde con el defecto dentro. `TC-066` cerró el último hueco de la lista; `TC-067` demuestra que la lista tenía un criterio incompleto, y el criterio queda corregido abajo.

### Rango de riesgo de cada grupo de ideas

Dieciocho grupos, ordenados por exposición descendente y sin saltos de orden. La columna «Aterriza en» nombra el `TC-NNN` que ejerce el requisito de destino.

| Rango | Grupo de ideas | P | I | Exp. | Aterriza en | Falla silenciosa que persigue |
|---|---|---|---|---|---|---|
| 1 | El nivel de permiso se obtiene de una fuente que el cliente controla, o de un token que no es de este cliente | 5 | 5 | 25 | TC-057, TC-060, TC-065 | Un valor escrito en la petición, un grupo que se le parece o un token ajeno resuelven hacia «RRHH»: ninguna pantalla lo delata |
| 2 | Las cuatro propiedades de AC-005 con la red caída | 4 | 5 | 20 | TC-004 a TC-008, TC-061 | La marca duplicada, la hora de reconexión y el hueco por techo agotado no se ven en pantalla |
| 3 | El atributo del directorio se lee y se traduce antes de proyectarse: un atributo ausente o mal nombrado | 4 | 4 | 16 | **TC-066** | El directorio muestra huecos o pierde personas y ninguna pantalla se distingue de un directorio correcto: R001 se manifiesta aquí y en ningún otro sitio |
| 4 | La marca lleva la hora del clic y no la de recepción | 4 | 4 | 16 | TC-004, TC-006 | Una marca sellada por el servidor parece una marca válida y registra algo que no ocurrió |
| 5 | No hay rastro donde NFR-003 no lo pide, y es íntegro donde sí | 4 | 4 | 16 | TC-009, TC-024, TC-033, TC-037, TC-040, TC-048, TC-058 | Un registro de auditoría de más no rompe ninguna pantalla; uno de menos tampoco |
| 6 | Un empleado no alcanza los datos ni las acciones de otro | 4 | 4 | 16 | TC-013, TC-026, TC-051 | La pantalla acota y el dominio no: el defecto solo aparece llamando al servicio |
| 7 | Primer uso sin ayuda: AC-001 y SS-U-10 | 4 | 4 | 16 | TC-001, TC-055, TC-067 | El empleado duda y alguien del equipo explica, o el fichaje no llega al servidor y la pantalla se ve igual: el criterio falla por dos vías distintas |
| 8 | La acción auditada y su rastro son atómicos | 3 | 5 | 15 | TC-023, TC-058 | La acción ocurre y el rastro no queda, o el rastro queda de una acción que se revirtió |
| 9 | El dato del empleado se proyecta y nunca se copia | 3 | 4 | 12 | TC-016, TC-017, TC-050, TC-059, TC-068 | Una copia silenciosa sirve datos viejos y el directorio parece correcto hasta que alguien cambia un teléfono; un valor de conexión escrito en código hace que el despliegue real no funcione |
| 10 | «Sin red», «sin resultados» y «sin datos» no se confunden | 4 | 3 | 12 | TC-016, TC-018, TC-019, TC-022, TC-064 | Un directorio vacío y un AD caído se ven igual: el actor lee «no hay compañeros» |
| 11 | La ventana del mes y la hora repetida de octubre | 3 | 3 | 9 | TC-044, TC-045, TC-047 | Una ventana calculada en UTC pierde la última hora del mes |
| 12 | Un clic es un acto: ni se pierde ni se duplica | 3 | 3 | 9 | TC-005, TC-011 | Dos clics se leen como uno, o uno como dos |
| 13 | Un solo banner, y su ausencia es un estado legítimo | 3 | 3 | 9 | TC-032, TC-034, TC-038, TC-041, TC-062 | Dos noticias marcadas a la vez, o el banner promocionando la siguiente sin que RRHH la marcara |
| 14 | La validación rechaza lo vacío y no inventa límites | 3 | 2 | 6 | TC-035, TC-039 | Un límite de longitud que nadie declaró rechaza el comunicado largo de RRHH |
| 15 | La categoría admite vacío y no es un permiso | 2 | 3 | 6 | TC-049, TC-050, TC-051 | Una regla que lea la categoría para decidir algo pasa todos los demás casos |
| 16 | La capa visual implementa el diseño y sus cuatro propiedades | 3 | 2 | 6 | TC-054 | El portal funciona y no se reconoce el diseño obligatorio |
| 17 | Un mes sin marcas es un resultado y no un error | 2 | 2 | 4 | TC-045 | Un CSV sin filas se rinde como fallo de la exportación |
| 18 | Un formulario protegido por antifalsificación rechaza el POST que el cliente reconstruye | 4 | 5 | 20 | **TC-067** | El servidor responde 400 y el cliente lo interpreta como corte de red: el empleado lee el mensaje de CON-022 para un fichaje que nunca llegó a mirarse |

**El grupo 3 deja de ser el único de exposición 16 sin caso, y con eso desaparece la anomalía que esta tabla señalaba.** Su probabilidad no era una hipótesis: R001 declara que los atributos pueden no estar rellenos de forma consistente en las 3 oficinas. `TC-066` lo ejerce y pasa, y el fixture `DIR-08` es el único que atraviesa `CLS-018` y `CLS-019`.

**El grupo 18 es nuevo y entra en el rango 2, empatado con el grupo de AC-005.** No lo produjo una lectura de requisitos: lo produjo el hecho de que la suite estuviera en verde y el fichaje no llegara al servidor. Su probabilidad es 4 porque cualquier POST reconstruido por script queda expuesto a la misma protección, y su impacto es 5 porque deja fuera de alcance `UC-001` y `AC-005` enteros en el navegador. Un grupo que se descubre por un defecto observado entra con la probabilidad del hecho, no con la de la hipótesis.

**El grupo 1 no baja de rango por tener las tres defensas corregidas.** Su exposición no cambia: lo que cambia es cuántas defensas lo cubren, y hoy son tres de tres, cada una con prueba propia. Bajar el rango porque hoy pasa sería confundir la exposición con el veredicto.

**El grupo 2 ha pasado de inejecutable a Pass sin moverse de rango.** La exposición mide la falla que el grupo persigue, no el estado de la prueba: que se haya verificado que el corte no pierde la marca no reduce la probabilidad de que una modificación futura la pierda, y por eso el grupo conserva su sitio y sus casos se quedan como regresión.

**El grupo 7 se ejerce en tres casos y ninguno basta solo.** `TC-001` recorre la secuencia completa en el dominio, `TC-055` la observa sin formación previa y `TC-067` comprueba que el camino desde el navegador existe: el criterio que decide `AC-001` exige las tres, y la tercera falla hoy.

**La fórmula del CSV no tiene grupo propio y sí caso.** Un campo que empieza por `=` se ejecuta al abrir el fichero y no al generarlo: la idea entró por el grupo 10 y su caso es `TC-063`, con el fixture `CSV-01`.

### Modelo de carga de los dos umbrales de NFR-001

NFR-001 declara dos latencias y ninguna otra magnitud. Lo que sigue traduce esas dos latencias a una medición ejecutable y declara, por separado, qué variables **no** están declaradas.

| Variable | Valor que gobierna la medición | De dónde sale |
|---|---|---|
| Página medida | La página principal, la de fichaje, la de noticias y el directorio | NFR-001 nombra la carga de página; los cuatro son las pantallas que STK-004 usa a diario (FR-001, FR-004, FR-009) |
| Umbral de carga | Menos de 3 s | NFR-001, SS-P-01 |
| Punto de medida de carga | En el cliente, de `navigationStart` a `load` | SS-P-05 |
| Umbral de la operación de fichar | Menos de 1 s | NFR-001, SS-P-02 |
| Punto de medida de fichar | De la pulsación del botón a la confirmación renderizada | SS-P-06 |
| Red de la medición | Red corporativa, contra los sustitutos | NFR-001, CON-014, SS-S-06 |
| Régimen excluido | El reintento de hasta cinco minutos **no** se mide contra 1 s | SS-P-06, CON-022 |
| Tamaño del directorio en la medición | **200 entradas** | La población declarada: 200 empleados en 3 oficinas (STK-004, BG-003) |
| Tamaño del catálogo de noticias en la medición | `[ASSUMPTION — requires validation]` 50 noticias publicadas | Nada en el alcance declara cuántas noticias hay. El valor sirve para que la medición sea reproducible y **no** es un requisito |
| Percentil | Ninguno: aplica a toda carga medida | SS-P-05 declara que NFR-001 no fija percentil y el documento no lo añade |
| Usuarios concurrentes | **No declarado** | NFR-001 fija latencia, no caudal. La población de 200 empleados no es una cifra de concurrencia |
| Tamaño de página y de respuesta | **No declarado** | NFR-001 no lo fija; SS-P-04 lo declara ausente para el CSV y la misma ausencia aplica aquí |

**Cómo se mide, y qué invalida la medición.** Tres repeticiones por página, la mediana como valor informado, y el registro de las tres: una sola toma no distingue una página de 2,9 s de una de 3,4 s con la red compartida. Se invalida la medición hecha sin el sustituto en pie, la hecha con el navegador en modo desarrollo, y la que se toma durante el régimen de reintento —medir el reintento contra un segundo declararía fallado un comportamiento que CON-022 ordenó—.

**[RECOMMENDATION — requires CR]** Si RRHH necesita un tiempo máximo de descarga del informe mensual, o Infraestructura necesita conocer el caudal que el portal debe sostener en la ventana de 7:00 a 19:00, eso son dos requisitos nuevos del stakeholder: NFR-001 no los declara y SS-P-04 declara la primera ausencia como tal.

### Lo que esta cobertura hereda del grafo

**Las aristas `Tests` de este documento sostienen el mapeo de cada idea a su caso.** Las 68 filas de `## Traceability` son la lista.

**La cadena de la proyección del directorio tiene tres escalones y los tres están alcanzados desde esta pasada.** `TC-066` entró por el escalón que faltaba.

```plantuml
@startuml
title Cadena de la proyeccion del directorio - los tres escalones, y cual ejerce cada caso

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Alcanzado desde un fichero de prueba" {
  class "CLS-016 ServicioDeDirectorio\nTC-016 TC-020 TC-052" as S
  class "CLS-017 ProyectorDeFichas\nTC-017 construye el hueco de puesto\ny de extension en el campo" as P
  class "CLS-018 MapaDeAtributosDeAd\nTC-066 TC-068" as M
  class "CLS-019 ClienteLdapDeAtributos\nTC-066" as C
  class "CLS-020 ConfiguracionDeLdap\nTC-068" as G
}

class "CON-006 la lectura es de AD por LDAP\nR001 atributos no rellenos en las 3 oficinas" as R
class "TC-066 entra con el nombre de atributo\ncrudo, que es donde el hueco se produce" as T

S --> P
C --> M : el atributo crudo entra aqui
M --> P : el campo de la ficha sale de aqui
G --> C
R --> C
T --> C

note right of M
  Una tabla de nombres equivocada, o un
  atributo ausente que el adaptador descarta
  en vez de devolver vacio, produce un
  directorio con huecos. TC-017 no lo ve
  porque el sustituto ya le entrega el campo
  con el nombre que espera; TC-066 si.
end note

note bottom of C
  DirectorioLdapTests ejerce el escalado del
  filtro, los siete atributos pedidos y el
  atributo ausente devuelto ausente. La
  separacion de FiltroLdap y MapeoDeEntradas
  del protocolo es lo que lo hace observable
  sin red real.
end note
@enduml
```

**`TC-017` construye el hueco, pero un escalón después de donde se produce, y por eso no bastaba.** El sustituto le entrega a `CLS-017` un objeto que ya tiene la forma que la proyección espera; el atributo ausente o mal nombrado se pierde antes, en `CLS-018` y `CLS-019`. `TC-066` entra por `INT-011` con el atributo tal como llega del directorio, y es el único caso que atraviesa los dos.

**`TC-068` alcanza los dos extremos de la cadena sin ejercer una lectura.** Comprueba que el mapa de atributos y la configuración de LDAP son obligatorios y que un valor ausente detiene el arranque nombrando la clave: es la divisoria entre configuración y código que `CON-014` exige y la mitigación de `R004`, y su evidencia es de arranque, no de escenario.

**Las aristas `Realizes` de `UC-NNN` a `COMP-NNN` son del System Analyst y no son mías.** No las toco. Lo que sí hago es decir qué efecto tienen sobre esta prueba: si `COMP-004` deja de realizar `UC-001`, el caso que lo ejercita conserva su arista `Tests` y pierde su punto de observación. Mientras la marca siga en pie, cada veredicto de esta sección se lee contra el contrato y el almacén y no contra la arista del componente.

**`TC-067` no depende de ninguna arista del grafo de componentes y depende de una que el grafo no modela: la página y su manejador.** Esa junta no es un `COMP-NNN` ni un `INT-NNN` de los que el Design Model declara entre módulos; es la frontera que Razor Pages traza dentro de `COMP-001`. Por eso ningún requisito la enumeraba y por eso el caso tuvo que nacer de una fuente de ideas distinta.

### Criterio de enumeración y orden por riesgo

Una idea de prueba se enuncia contra la falla que intenta demostrar; una idea sin falla nombrada es una confirmación y no se enumera. Las ideas se ordenan por riesgo = probabilidad de fallo × impacto sobre el valor de un stakeholder concreto, y el rango que llevan es el orden en que se ejecutarían si el presupuesto de prueba no alcanzara para todas.

**Tres fuentes de ideas, y la tercera faltaba.** Las dos primeras son por rama de caso de uso y por regla de la especificación. La tercera, que esta iteración añade: **por cada página que envía algo al servidor, un caso que atraviese su manejador real**. `TC-067` es su primer caso y nació fallando, lo que dice que la fuente faltaba. Una cobertura enumerada solo sobre requisitos no ve una costura de integración, porque una costura no es un requisito: es la junta entre dos piezas que cada una cumple el suyo.

**Quién valora cada dimensión.** STK-004 (200 empleados) valora que el fichaje no le cueste un segundo más de lo que cuesta hoy y que su marca no se pierda; STK-001 (RRHH) valora que el rastro de lo que publicó y corrigió sea íntegro y que una errata no la obligue a republicar; STK-003 (Infraestructura) valora que nada le pida modificar AD.

```plantuml
@startuml
title Enumeracion de ideas de prueba y analisis de cobertura

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Leer los diez casos de uso rama a rama;
partition "Enumerar" {
  :Por cada caso de uso: una idea por rama\ndel diagrama de actividad, incluidos los\ndesenlaces que no son errores;
  :Por cada regla SS-*: una idea en la\ndimension de calidad que la regla habita;
  :Por cada pagina que envia algo: una idea que\natraviese su manejador real y no un doble;
  note right
    Fuente anadida en esta iteracion. TC-067
    nace de aqui y nace fallando: la suite
    estaba en verde con la costura sin probar.
  end note
  :Enunciar la falla concreta que la idea\nintenta demostrar;
  if (la idea no nombra una falla plausible?) then (si)
    :Descartarla: una idea sin falla\nenunciada es una confirmacion;
    stop
  else (no)
  endif
  :Clasificar cada idea por riesgo =\nprobabilidad de fallo x impacto\nsobre el valor del stakeholder;
}
partition "Mapear" {
  :Por cada idea, buscar el TC-NNN con arista\nTests hacia su UC-NNN, NFR-NNN o CON-NNN;
  if (existe un TC-NNN que la cubre?) then (si)
    :Enriquecer ese TC-NNN con su idea,\nsus valores limite y su resultado esperado;
  else (no)
    :Acunar el TC-NNN con precondicion, entrada,\nresultado esperado, criterio de paso y de fallo,\ny punto de observacion;
    note right
      La familia TC-NNN es de este rol. Un hueco
      que el Test Analyst declara en Coverage Gaps
      se convierte aqui en caso con identificador.
    end note
  endif
}
partition "Enriquecer" {
  :Declarar en cada caso enriquecido el punto\nde observacion y el fixture que lo ejerce;
  if (el caso cubre un umbral de NFR-001?) then (si)
    :Anadir el modelo de carga: variables y\nla ausencia de cifra declarada;
  else (no)
  endif
}
partition "Revisar" {
  :Comprobar contra el grafo que todo UC-NNN,\nNFR-NNN, CON-NNN y AC-NNN con comportamiento\nobservable tiene al menos un caso;
  :Comprobar que ninguna idea de riesgo alto\no medio queda sin caso ni sin fila en\nCoverage Gaps;
  :Comprobar que cada pagina que envia atraviesa\nsu manejador en algun caso;
}
:Persistir Document Control, Test Scope,\nTest Case Catalog, Test Data, Traceability;
stop
@enduml
```

**Por qué el hueco que el Test Analyst declara se acuña aquí y no allí.** La familia `TC-NNN` es del Test Designer. `### Coverage Gaps` es la especificación que el Test Analyst deja para que el caso se convierta sin volver a analizarla; el identificador lo asigna este rol, y por eso la novena idea era una fila con especificación completa y sin `TC-NNN` hasta esta pasada.

### El puente de caso de uso a caso de prueba

```plantuml
@startuml
title Del escenario de caso de uso al caso de prueba ejecutable - el puente UC a TC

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
if (el punto de costura es el de produccion?) then (si)
  :El caso atraviesa la costura real\ny su veredicto significa algo;
else (no)
  :Reescribir el caso para que atraviese\nla costura real, o declararlo Blocked\nnombrando la pieza que falta;
  note right
    TC-067 es la leccion: probar un enviador
    inyectado dejo la suite verde con el
    fichaje roto en el navegador.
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

`tests/Portal.Tests` es un solo proyecto que referencia los seis módulos de dominio y `Portal.Web`. Esa referencia es lo que hace observable la cola de reintento y, desde esta pasada, el adaptador LDAP.

```plantuml
@startuml
title Arquitectura de automatizacion de la prueba - arnes, sustitutos y dobles (CON-014)

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Prueba - tests/Portal.Tests" {
  component "Uc001FicharTests\nUc009CorreccionTests" as T_FIC
  component "Uc003DirectorioTests\nDirectorioYProyeccionTests" as T_DIR
  component "DirectorioLdapTests\nFiltroLdap y MapeoDeEntradas\nseparados del protocolo" as T_LDAP
  component "AcOtacionYCategoriasTests" as T_ACOT
  component "AuditoriaYSesionTests" as T_AUD
  component "IdentidadYConfiguracionTests\nAudienciaDelTokenTests" as T_IDENT
  component "InstantesYPeriodoTests" as T_PER
  component "ReintentoDeFichajeTests\nenviador que corta, reloj que avanza" as T_RET
}

package "Sustitutos que el equipo controla (CON-014)" {
  component "Emisor OIDC de prueba\nissuer, client id y secret de marcador" as STUB_OIDC
  component "Directorio de prueba LDAP\ncon puesto y extension vacios" as STUB_LDAP
  database "AlmacenDelPortal en proceso\nsustituye a PostgreSQL 18" as DB
}

package "Bajo prueba - los subsistemas del Architecture Document" {
  component "COMP-002 Frontera de Identidad" as C2
  component "COMP-003 Proyeccion del Directorio" as C3
  component "COMP-004 Registro de Fichajes" as C4
  component "COMP-005 Gestion Editorial de Noticias" as C5
  component "COMP-006 Rastro de Auditoria" as C6
  component "COMP-001 Portal Web\nReintentoDeFichaje (CLS-008)\ny el manejador de Fichajes" as C1
}

T_IDENT --> C2
T_DIR --> C3
T_LDAP --> C3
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
  La cola ya esta separada de la pagina y las
  cuatro propiedades de AC-005 se ejercen sin
  red real. Lo que este fichero NO ejerce es el
  conductor en el navegador: prueba un enviador
  inyectado y no el manejador, y por eso la
  suite puede estar en verde con TC-067 fallando.
end note

note bottom of C5
  Portal.News esta en el arbol con su servicio
  editorial y ningun fichero de Portal.Tests lo
  ejercita: los dieciseis casos de noticias estan
  Blocked por falta de guion y su dueno es el Tester.
end note

note bottom of T_LDAP
  Es el fichero que cierra TC-066: separar el
  filtro y el mapeo del protocolo es lo que los
  hace observables sin red real.
end note
@enduml
```

**Lo que el arnés alcanza y lo que no.** El almacén en proceso sustituye a PostgreSQL 18 sin violar `CON-003`: los casos verifican el efecto —una fila, no dos— y no el motor. Lo que el arnés **no** alcanza es la capa visual: `Portal.Web` está referenciado para llegar a `ReintentoDeFichaje`, y ningún fichero construye un `PageModel`, abre una vista o toca `localStorage`. Ese es el hueco que bloquea `TC-018`, `TC-019`, `TC-022` y `TC-054`, y es la misma frontera que hace que `TC-067` no pudiera pasar por construcción de datos.

**Los dobles no sustituyen al validador.** El emisor OIDC de prueba emite tokens de verdad y el manejador los valida de verdad; lo único sustituido es la autoridad. Es la frontera que ADR-007 traza, y por eso `TC-057`, `TC-060` y `TC-065` pueden pasar sin ninguna clase que «haga de usuario».

**El directorio de prueba tenía su propio borde sin cubrir y ya lo está.** `STUB_LDAP` entrega un resultado que el adaptador traduce, y `TC-017` consumía el sustituto **por encima** de esa traducción. `DirectorioLdapTests` ejerce ahora la traducción —el filtro escapado, la lista de siete atributos y el atributo ausente devuelto ausente— y `TC-066` la consume.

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

### Por qué AC-001 no tiene un caso propio

`AC-001` enuncia que un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo de desarrollo. Es una propiedad del flujo de `UC-001`, no un proceso que el Use-Case Model declare: el modelo tiene un caso de uso para fichar y el criterio mide cómo se ejecuta. La arista `Tests` va por eso a los dos casos que ya recorren ese flujo:

| Caso | Qué mitad de AC-001 ejerce | Punto de observación |
|---|---|---|
| `TC-001` | «sin ayuda de RRHH»: la secuencia completa —dos pulsaciones, el día completo, una marca por acto— se ejecuta sin intervención de nadie | Dominio, sobre `INT-002` y la base de prueba |
| `TC-055` | «sin ayuda del equipo de desarrollo»: la misma secuencia con un observador que no interviene y sin formación previa | Observación de la persona, `SS-U-10` |

**Un `TC-NNN` propio tendría que inventar el escenario que el modelo no declara.** Repetiría las precondiciones, los pasos y el resultado esperado de `TC-001` añadiendo una sola cosa observable —quién mira—, y esa cosa ya es `TC-055`. Un caso cuya única diferencia con otro sea el observador no añade cobertura: añade una segunda fila que hay que mantener sincronizada con la primera, y las dos fallan a la vez cuando el flujo se rompe.

**Lo que queda fuera de los dos, y no es `AC-001`.** El porcentaje de `AC-004` —el 80 % de 200 empleados completando un fichaje— no lo produce ninguna ejecución de prueba: lo cuenta `STK-001` sobre la población real, y el portal solo debe la ejecución que `TC-055` observa.

**El recorrido que los dos casos ejercen, paso a paso.**

```plantuml
@startuml
title AC-001 y SS-U-10 observados de extremo a extremo - por donde pasa cada paso y donde se registra la ayuda

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado real\n(STK-004, sin formacion)" as EMP
actor "Observador\n(no interviene)" as OBS
participant "Pagina de fichaje\n(COMP-001)" as PAG
participant "Frontera de identidad\n(COMP-002)" as ID
participant "Registro de fichajes\n(COMP-004)" as FIC
database "Almacen de prueba" as DB
participant "Rastro de auditoria\n(COMP-006)" as AUD

OBS -> OBS : recluta y no da instruccion previa
note right of OBS
  [PASO 1] AC-001 se ejerce en dos casos:
  TC-001 ejecuta la secuencia completa de dos
  pulsaciones y TC-055 la observa sin que nadie
  del proyecto intervenga. Ninguno es «el caso
  de AC-001»: el criterio es una propiedad del
  flujo de UC-001 y no un proceso propio.
end note

EMP -> PAG : abre la pagina principal
activate PAG
note right of PAG
  [PASO 2] SS-P-01 - menos de 3 s, de
  navigationStart a load. TC-003 lo cubre
  y esta Blocked: no hay banco de medida.
end note

PAG --> EMP : un solo boton, entrada o salida
note right of EMP
  [PASO 3] SS-U-06. Aqui el observador mira
  si el empleado duda: si pregunta, la
  ejecucion de TC-055 se anota como fallo y
  ninguna otra ejecucion lo compensa.
end note

EMP -> PAG : pulsa "Fichar Entrada"
PAG -> PAG : el script sella la hora del clic (CON-021)
PAG -> ID : POST con la clave de idempotencia
ID -> ID : valida el token y deriva el nivel
note right of ID
  [PASO 4] El nivel sale del claim de un token
  validado desde ADR-007, y TC-057 lo prueba
  enviando la cabecera delatora. Lo que sigue
  abierto aqui es la audiencia (TC-065, Issue
  #4): el token se valida y no se comprueba
  para que cliente fue emitido.
end note
ID -> FIC : empleado emp-00N, instante del clic
FIC -> DB : INSERT de una sola marca
note right of AUD
  [PASO 5] SS-F-08: ninguna escritura de
  rastro en esta ruta. TC-009 lo prueba en el
  dominio; nadie lo mira en la ruta completa
  con la pagina delante (TC-058).
end note
FIC -> AUD : nada: ni una fila
DB --> FIC : marca creada
FIC --> PAG : confirmacion con la hora
PAG --> EMP : Entrada registrada a las HH:MM

EMP -> PAG : pulsa "Fichar Salida"
PAG -> FIC : POST de la segunda pulsacion
FIC -> DB : INSERT de la salida
DB --> FIC
FIC --> PAG : la jornada queda completa
PAG --> EMP : Salida registrada a las HH:MM
deactivate PAG

OBS -> OBS : registra el participante como completado
note right of OBS
  [PASO 6] El criterio que decide AC-001:
  nadie del proyecto toco la pantalla ni
  respondio una pregunta de uso (SS-U-10).
  El porcentaje de AC-004 lo mide STK-001
  sobre la poblacion real; el portal solo
  debe esta ejecucion.
end note
@enduml
```

**Lo que invalida la observación de `TC-055`.** Cualquier ayuda del proyecto, incluidas las que no parecen ayuda: decir el nombre de la pantalla, señalar el botón, o responder «está arriba». `SS-U-10` lo declara: si necesita ayuda, el criterio falla en esa ejecución. El bloqueo de `TC-055` es de reclutamiento y no de arnés, y el catálogo lo sitúa en Transition. `[RECOMMENDATION — requires CR]` El alcance no declara material de formación y `SS-U-03` fija que no hay ninguno, así que la observación es la única forma de detectar que la pantalla no se explica sola.

### Escenarios obligatorios y su aterrizaje en el catálogo

El Development Case fija cuatro escenarios obligatorios en toda iteración de Elaboration. Cada uno aterriza en casos concretos; ninguno se cumple «en conjunto».

| Escenario obligatorio | Origen | Casos que lo cumplen | Estado de ejecución |
|---|---|---|---|
| Corte de red con reintento hasta cinco minutos, marca del cliente y rechazo de duplicados | AC-005, CON-021, CON-022, FR-011 | TC-004, TC-005, TC-006, TC-007, TC-008 y TC-061 — las cuatro propiedades de `SS-R-09` en casos separados, más la forma del fallo que la recarga del navegador añade | Los cinco primeros Pass; `TC-061` diseñado |
| Primer uso sin formación previa | AC-001, AC-004, R002, `SS-U-10` | TC-055, TC-036 y TC-067 | Los dos primeros Blocked; `TC-067` Fail |
| Medición de los dos umbrales de NFR-001 | NFR-001, `SS-P-05`, `SS-P-06` | TC-003 (carga), TC-010 (fichar), TC-021 (AC-003) | Los tres Blocked: no hay banco de medida |
| Noche del cambio de hora de octubre con dos marcas en la hora repetida | R007, `SS-A-04` | TC-047 | Pass |

**Las cuatro propiedades de AC-005 no comparten caso, y la razón es que tres de ellas fallan en silencio.** Un solo escenario que ejerciese pérdida, hora, duplicado y conflicto devolvería un rojo sin decir cuál se rompió.

**Un escenario obligatorio puede cumplirse sin que su criterio se declare cumplido, y esta iteración lo muestra en el segundo.** El primero no es el caso: sus cuatro propiedades se ejercen y pasan contra sustitutos, y `AC-005` no se declara verificado porque la quinta forma del fallo —la pulsación que se pierde al recargar— sigue sin guion. El segundo lo es por una vía que ninguna ejecución anterior había mirado: `TC-067` falla, de modo que `AC-001` no se cumple desde el navegador aunque `TC-001` pase en el dominio.

### Ejecución de la prueba de arquitectura — Elaboración iteración 3

**Entrada a la ejecución, comprobada.** El trabajo `Pruebas` de `.github/workflows/ci.yml` no declara éxito sin ejecutar nada: la rama de cero proyectos de prueba sale con `exit 1` y nombra la pieza que falta, que es lo que `Issue #3` pedía. El árbol que porta el incremento es el de `PR #1`, y la revisión de código de esta iteración informa su cabeza `a872fbc` en verde (run `47499987040`), de modo que la revisión de calidad pudo comenzar sobre un árbol que construye.

**Puntos de observación alcanzables hoy, y los que no.** Alcanzables: los contratos `INT-001` a `INT-012`, la cola de reintento como unidad con enviador y reloj inyectables, el almacén en proceso, la proyección del directorio con el adaptador LDAP separado del protocolo (`FiltroLdap`, `MapeoDeEntradas`) y la derivación del nivel desde los claims del principal validado. No alcanzables: la medición en navegador, la lectura en pantalla de los estados vacíos, PostgreSQL 18 —sustituido por el almacén en proceso, y `CON-008` impide que la CI ejecute migraciones— y la persona real.

```plantuml
@startuml
title Como se emite el veredicto de un caso en esta iteracion

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Tomar el caso con la falla que enuncia;
if (existe un metodo de prueba que ejerza la costura del caso?) then (si)
  if (el resultado observado es el esperado?) then (si)
    :Pass, citando el metodo y la ejecucion que lo corrio;
  else (no)
    :Fail, con su reproduccion y su issue;
  endif
else (no)
  if (falta la pieza que el caso nombra?) then (si)
    :Blocked, nombrando la pieza y su dueno;
  else (no)
    :Disenado sin veredicto;
  endif
endif
:Registrar el veredicto junto al caso;
:Cotejar los recuentos con el catalogo y con el grafo;
stop

note right
  La costura que decide un veredicto es la que
  existe en produccion. Un caso que atraviesa una
  costura distinta de la real pasa sin significar
  nada: es la leccion de TC-067.
end note
@enduml
```

#### Veredicto por caso

| Veredicto | Cuenta | Casos |
|---|---|---|
| Pass | 30 | TC-001, TC-002, TC-004 a TC-009, TC-011, TC-012, TC-013, TC-016, TC-017, TC-020, TC-023, TC-024, TC-026, TC-044, TC-045, TC-047 a TC-052, TC-057, TC-060, TC-065, TC-066, TC-068 |
| Fail | 2 | TC-025, TC-067 |
| Blocked | 30 | TC-003, TC-010, TC-014, TC-015, TC-018, TC-019, TC-021, TC-022, TC-027, TC-028 a TC-043, TC-046, TC-053, TC-054, TC-055, TC-056 |
| Diseñado sin veredicto | 6 | TC-058, TC-059, TC-061, TC-062, TC-063, TC-064 |

**Los Pass y el método que ejerce cada uno.** Un Pass sin método ejecutado que lo sostenga no se declara. De los treinta, veintiocho se sostienen en una ejecución de `tests/Portal.Tests` y dos en evidencia de contrato, que se declara aparte más abajo.

| TC | Evidencia ejecutada |
|---|---|
| TC-001 | `Un_empleado_ficha_entrada_y_salida_y_el_dia_queda_completo` · `Rama_de_insercion_la_clave_es_nueva_y_EsReintento_es_falso` |
| TC-002 | `Rama_de_validacion_pedir_la_salida_de_un_dia_sin_entrada_se_rechaza` |
| TC-004 | `La_hora_registrada_es_la_que_envio_el_cliente_y_no_la_de_recepcion` · `El_instante_registrado_es_el_del_clic_y_no_el_del_ultimo_intento` |
| TC-005 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` · `Un_reintento_de_la_misma_pulsacion_no_crea_una_segunda_marca_y_conserva_la_hora_original` · `Rama_de_reintento_por_clave_devuelve_la_marca_guardada` |
| TC-006 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` |
| TC-007 | `Pasados_cinco_minutos_cesa_y_no_escribe_ninguna_marca` |
| TC-008 | `Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse` · `Rama_de_exito_al_primer_intento_no_reintenta` |
| TC-009 | `El_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria` |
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
| TC-050 | Evidencia de contrato: `IAtributosDeDirectorio` sin operación de escritura y `001_tablas_base.sql` sin columna del empleado. Ver la salvedad de abajo |
| TC-051 | `Un_empleado_no_puede_asignar_categorias` |
| TC-052 | `Asignar_categoria_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_nada` · `Asignar_categoria_a_quien_si_esta_en_AD_escribe_categoria_y_rastro` |
| TC-057 | `Una_cabecera_delatora_enviada_por_el_cliente_no_eleva_el_nivel` · `Un_grupo_no_reconocido_no_escala_el_nivel` · `Sin_token_validado_no_hay_sujeto` |
| TC-060 | `Un_grupo_no_reconocido_no_escala_el_nivel` · la comparación `Ordinal` y el fixture `ID-05` ya construido: `PORTAL-RRHH`, `Portal-Rrhh` y el nombre con un carácter de más dan nivel empleado |
| TC-065 | `AudienciaDelTokenTests` lee las opciones que el manejador recibe y exige `ValidateAudience`, `ValidateIssuer` y `ValidateLifetime`, con `ValidAudience` igual al `ClientId` de configuración |
| TC-066 | `DirectorioLdapTests`: escapado de `\`, `*`, `(` y `)` con la cadena `(sAMAccountName=a\2ab\28c\29)`, los siete atributos pedidos frente a una lista fija, el atributo ausente devuelto ausente, el atributo en blanco también ausente, la entrada sin identificador descartada y las dos formas del filtro |
| TC-068 | Evidencia de arranque y de contrato: `MapaDeAtributosDeAd.Validar()` exige las siete claves y falla nombrando la que falta. Ver la salvedad de abajo |

**Dos Pass no los sostiene una ejecución de escenario y se declara.** `TC-050` verifica una escritura que no ocurre, que no es observable por ejecución: se sostiene en el contrato de `IAtributosDeDirectorio` —sin operación de escritura— y en la DDL —sin tabla de empleados ni columna con nombre, puesto, departamento, oficina, email ni extensión—. `TC-068` verifica que los valores que difieren entre el sustituto y el sistema real viven en configuración: se sostiene en el validador de arranque y en el reparto de módulos del SAD. Los dos son Pass por su criterio literal y su evidencia es de contrato y de arranque, no de escenario. Se cuentan entre los treinta y se leen aparte para que la tasa no se infle.

**El par `TC-060` y `TC-065` cierra el canal de identidad por sus dos defensas.** La primera defiende el valor del claim y la segunda la procedencia del token; un token ajeno con el claim correcto superaba la primera y no la segunda, y hoy las dos pasan con prueba propia. `TC-057` sigue siendo la tercera, sobre el origen del nivel.

#### Los dos casos que fallan, y qué los distingue

```plantuml
@startuml
title Los dos casos que fallan y el punto exacto donde el resultado esperado no se produce

skinparam sequenceMessageAlign left
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam maxMessageSize 150

actor "Portador de la red\ncorporativa" as A
participant "Script de la pagina\nFichajes.cshtml" as S
participant "Manejador de pagina" as M
participant "Registro de fichajes" as F
participant "Ruta de RRHH" as RH

== TC-067: el POST sin el testigo, y falla ==
A -> S : pulsa Fichar Entrada
S -> M : POST por fetch con tipo, instantePulsado y clave
note right of S
  [OBS-1] El testigo antifalsificacion solo viaja
  dentro del formulario que el script neutraliza,
  y Razor Pages lo exige en todo POST.
  Implementation Model#F14.
end note
M --> S : 400
S -> S : la cola reintenta el mismo 400 cinco minutos
S --> A : No se pudo registrar el fichaje

== TC-025: la correccion sobre quien no existe, y falla ==
A -> RH : CorregirAsync(id ausente de AD) con nivel RRHH
note right of RH
  [OBS-2] El servicio no consulta el directorio en
  ningun punto: escribe marca y registro de
  correccion para una persona inexistente.
  Issue #11.
end note
RH -> F : INSERT de la marca y del registro
RH --> A : Registrada: true
@enduml
```

| TC | Falla observada | Reproducción | Dueño del defecto |
|---|---|---|---|
| TC-067 | El POST por `fetch` no lleva `__RequestVerificationToken`; el manejador responde 400 y la cola lo repite hasta agotar el techo, de modo que el empleado recibe el desenlace que `CON-022` reserva a un corte de red para un fichaje que el servidor nunca miró | Página de fichaje servida por el manejador real: se envía el cuerpo tal como lo arma el script y se lee el código de estado y el recuento de marcas | `Implementation Model#F14` |
| TC-025 | `CorregirAsync` no consulta `IAtributosDeDirectorio` en ningún punto. Con un identificador ausente de AD escribe la marca y el registro de corrección, con `valor_anterior` y `motivo`, de un acto sobre nadie | Sesión RRHH, `CorregirAsync` sobre un directorio sustituto que no contiene el id: devuelve `Registrada: true` y deja las dos escrituras | `Issue #11` |

**`TC-067` se declara Fail sobre el hecho observado en el árbol, y no se cuenta como ejecución de escenario.** La revisión de código de esta iteración comprobó el mecanismo: el testigo solo viaja dentro del formulario que el script neutraliza, y el manejador valida la antifalsificación en todo POST. El desenlace es determinista y su reproducción está descrita; lo que falta es la prueba que lo recorra, y esa prueba es la mitad de la acción que cierra el defecto. Un caso con el defecto diagnosticado y sin prueba es Fail con dueño, no Pass por lectura.

**`TC-025` no es una regresión y no se le inventó severidad.** Su mitad de la categoría ya está corregida; lo que antes era un defecto en dos rutas es hoy un defecto de una sola ruta, y la corrección de la que falta está aprobada bajo `Issue #11` y sin ejecutar. El caso la espera.

#### Lo que la ejecución deja sin verificar

**`AC-005` tiene sus cuatro propiedades ejercidas y le falta la quinta forma del fallo, y ahora le falta además el camino que las transporta.** No se pierde, conserva la hora del clic, no se duplica con la misma clave y respeta el techo. Lo que sigue sin ejercerse es la pulsación que sobrevive a una **recarga del navegador** —`TC-061`— y el camino completo desde la página hasta el manejador, que es `TC-067` y hoy falla.

**`NFR-001` sigue sin medirse.** Ni la carga de página ni la operación de fichar. `TC-003` y `TC-010` requieren navegador y red de referencia. Una cifra aquí sería inventada.

**`AC-001`, `AC-002`, `AC-003` y `AC-004` no se declaran cumplidos.** `TC-055` está Blocked por reclutamiento; `TC-036` y los casos de noticias están Blocked; `TC-021` necesita un participante y una medición; y `TC-067` impide hoy que `AC-001` se cumpla desde el navegador aunque `TC-001` pase en el dominio. `AC-002` y la adopción de `AC-004` pertenecen además a Construction y a la población real.

**Ningún criterio de aceptación se declara verificado.** Este documento declara qué caso lo ejerce, con qué evidencia y en qué estado, no un veredicto sobre el criterio.

#### El límite que esta ejecución no puede cruzar

La prueba corre sobre la rama de `PR #1` porque es el único árbol que porta el prototipo. `iteration/E1` no ha recibido ninguna fusión y `PR #1` sigue abierto: **lo que se ha ejecutado no es el incremento integrado, es la rama candidata**. Un `success` sobre la rama candidata no dice nada sobre el árbol que la línea base congelaría, y `Implementation Model#F1` porta esa compuerta.

### Por qué AC-001 se ejerce en tres casos y no en uno propio

`AC-001` enuncia que un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo de desarrollo. Es una propiedad del flujo de `UC-001`, no un proceso que el Use-Case Model declare: el modelo tiene un caso de uso para fichar y el criterio mide cómo se ejecuta. La arista `Tests` va por eso a los casos que ya recorren ese flujo:

| Caso | Qué mitad de AC-001 ejerce | Punto de observación |
|---|---|---|
| `TC-001` | «sin ayuda de RRHH»: la secuencia completa —dos pulsaciones, el día completo, una marca por acto— se ejecuta sin intervención de nadie | Dominio, sobre `INT-002` y la base de prueba |
| `TC-055` | «sin ayuda del equipo de desarrollo»: la misma secuencia con un observador que no interviene y sin formación previa | Observación de la persona, `SS-U-10` |
| `TC-067` | «puede fichar»: el camino que el empleado usa de verdad, la página contra su manejador, responde y crea la marca | `UI` y `BD` contando marcas |

**Un `TC-NNN` propio tendría que inventar el escenario que el modelo no declara.** Repetiría las precondiciones, los pasos y el resultado esperado de `TC-001` añadiendo una sola cosa observable —quién mira—, y esa cosa ya es `TC-055`. Un caso cuya única diferencia con otro sea el observador no añade cobertura: añade una segunda fila que hay que mantener sincronizada con la primera, y las dos fallan a la vez cuando el flujo se rompe.

**`TC-067` sí añade algo, y por eso entra en la misma arista.** No repite el escenario: ejercita una costura que `TC-001` no toca, y su veredicto es distinto del de `TC-001` en la misma iteración —Pass contra Fail—. Eso es exactamente lo que distingue un caso que añade cobertura de un caso que duplica una fila.

**Lo que queda fuera de los tres, y no es `AC-001`.** El porcentaje de `AC-004` —el 80 % de 200 empleados completando un fichaje— no lo produce ninguna ejecución de prueba: lo cuenta `STK-001` sobre la población real, y el portal solo debe la ejecución que `TC-055` observa.

## Test Case Catalog
Cada caso lleva su precondición, su dato, el resultado esperado con su criterio de paso y de fallo, y el punto de interfaz sobre el que se observa.

**El catálogo tiene 68 casos.** 30 con veredicto Pass, 2 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. Las cuatro cifras cuadran con la tabla de veredictos de `## Test Scope` y con `## Document Control`.

**Qué es un veredicto y qué no.** `Pass` significa que la falla que el caso persigue se observó ausente en una ejecución cuyo método se cita. `Fail` significa que se produjo, y cada uno lleva su issue. `Blocked` significa que falta la pieza sobre la que observar —y se nombra la pieza y su dueño—; no es un caso aplazado. `Diseñado sin veredicto` significa que el caso existe y nadie lo ha intentado todavía. Un caso no cambia de estado de diseño al fallar: cambia de veredicto.

**Los dos casos que fallan, y su defecto.** `TC-025` (`Issue #11`) y `TC-067` (`Implementation Model#F14`).

**Cuatro casos cambian de veredicto en esta pasada, y los cuatro por un hecho del árbol.** `TC-060` y `TC-065` pasan de Fail a Pass porque las dos mitades que fallaban están corregidas y con prueba propia; `TC-066` nace Pass y cierra el único hueco de cobertura que quedaba declarado; `TC-067` nace Fail y es el defecto que la lente de código abre en esta iteración.

| Caso | Antes | Ahora | Qué lo decide |
|---|---|---|---|
| TC-060 | Fail — `Issue #10` | Pass | La comparación del nombre de grupo es `Ordinal`, y las variantes de capitalización, espacios y un carácter de más no elevan el nivel |
| TC-065 | Fail — `Issue #4` | Pass | `ValidateAudience = true` con `ValidAudience` del cliente; `AudienciaDelTokenTests` exige las tres comprobaciones |
| TC-066 | Sin caso | Pass | `DirectorioLdapTests` ejerce el escapado del filtro, los siete atributos pedidos y el atributo ausente devuelto ausente |
| TC-067 | Sin caso | Fail | El POST por `fetch` no lleva el testigo antifalsificación y el manejador responde 400 |

**Una idea de riesgo alto dejó de estar sin caso y una costura sin prueba se cubre.** La lectura del atributo en el directorio —`CLS-018`, `CLS-019` y `CLS-020`— es `TC-066`; la costura entre la página de fichaje y su manejador es `TC-067`. La segunda nace fallando y su valor es precisamente ese: la suite estaba en verde con el defecto dentro porque ningún caso atravesaba esa costura.

**Columnas del catálogo.** `Falla que busca` es la razón de existir del caso. `Observa en` es el punto de interfaz o artefacto donde el resultado es visible sin leer el código: `INT-NNN` para una frontera del Design Model, `CSV` para el fichero descargado, `BD` para una fila contada en la base de prueba, `UI` para lo que la página muestra.

### Los tres casos que nacen o cambian de veredicto

| Caso | Falla que busca | Precondición y dato | Resultado esperado | Observa en | Veredicto |
|---|---|---|---|---|---|
| `TC-060` | Un valor que **se parece** al grupo de RRHH resuelve hacia el nivel privilegiado: capitalización distinta, espacios, un carácter de más, o el nombre del grupo contenido como subcadena | Emisor OIDC de prueba; fixtures `ID-05` (otra capitalización) e `ID-06` (subcadena), ya construidos | El nivel es empleado para las tres variantes; solo el claim del grupo exacto eleva el nivel | `INT-001` sobre la derivación del nivel | Pass |
| `TC-065` | Un token válido emitido para **otro cliente** del mismo realm se acepta y su claim de grupo resuelve el nivel privilegiado | Fixture `ID-07`; emisor de prueba firma un token con la audiencia de otro cliente | El token se rechaza y no produce nivel RRHH: firma, emisor, caducidad y audiencia se comprueban | `INT-001` | Pass |
| `TC-066` | Un atributo ausente o mal nombrado quita a una persona del directorio en vez de devolver el campo vacío: el hueco se produce en la traducción y no en la ficha | Directorio de prueba con `DIR-08`: el puesto y la extensión llegan con el nombre de atributo del directorio, uno presente y otro ausente del resultado; mapa de siete atributos cargado desde configuración | Los dos campos llegan vacíos y la persona sigue en la proyección; el adaptador no lanza y no descarta la entrada. Segunda rama: el mapa sin la clave del atributo de extensión detiene el arranque nombrando la clave | `INT-011` sobre `CLS-019`, con `CLS-018` resolviendo el nombre | Pass |
| `TC-067` | El POST del navegador muere en la antifalsificación y el reintento repite el 400 hasta agotar los cinco minutos, de modo que el empleado recibe el desenlace que `CON-022` reserva a un corte de red | Página de fichaje servida por el manejador real; sesión de empleado | Rama A: con el testigo en el cuerpo, 200 y una sola marca creada. Rama B: sin el testigo, 400 y ninguna marca | `UI` y `BD` contando marcas | Fail |

```plantuml
@startuml
title TC-067 - el POST del navegador contra el manejador real de la pagina de fichaje

skinparam sequenceMessageAlign left
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam maxMessageSize 160

actor "Empleado\n(STK-004)" as E
participant "Fichajes.cshtml\nscript de la pagina" as S
participant "Manejador de pagina\nFichajesModel" as M
participant "Registro de fichajes\n(COMP-004)" as F
database "Almacen de prueba" as DB

== Rama A: el testigo antifalsificacion viaja en el cuerpo ==
E -> S : pulsa Fichar Entrada
S -> S : sella el instante del clic (CON-021)
S -> M : POST tipo, instantePulsado, clave, __RequestVerificationToken
M -> M : valida la antifalsificacion
M -> F : registrar el empleado con el instante del clic
F -> DB : INSERT de una sola marca
M --> S : 200 con la marca
S --> E : Entrada registrada a las HH:MM
note right of M
  [ESPERADO] 200 y una sola marca.
  La costura que se ejercita es la del
  navegador contra su manejador: la que
  existe en produccion.
end note

== Rama B: el cuerpo sin el testigo ==
E -> S : pulsa Fichar Salida
S -> M : POST tipo, instantePulsado, clave
M --> S : 400
S -> S : la cola reintenta durante cinco minutos
S --> E : No se pudo registrar el fichaje
note right of S
  [OBSERVADO EN EL ARBOL] El script no envia el
  testigo y el manejador responde 400, de modo
  que el reintento repite el 400 hasta agotar el
  techo y el empleado recibe el desenlace que
  CON-022 reserva a un corte de red.
  Implementation Model#F14.
end note
@enduml
```

**Por qué `TC-067` no lo ejercía ningún caso, y qué lo distingue de los once que sí pasaban.** `ReintentoDeFichajeTests` ejerce `IEnviadorDeFichaje` con un enviador que corta: comprueba la cola con un enviador inyectado y nunca atraviesa el manejador. La costura que se probaba no es la que existe en producción, y por eso la suite estaba en verde mientras el fichaje desde el navegador no llegaba al servidor. `TC-067` es el caso que cierra esa distancia, y su rama A queda como la prueba que debe pasar cuando el testigo viaje.

**`TC-068` verifica la única diferencia declarada entre sustituto y sistema real, y su evidencia no es una ejecución.** `R004` describe que los sustitutos pueden divergir de los sistemas reales en el nombre de los atributos y en la forma de los claims; la mitigación es que esos valores viven en configuración y nunca en código. El caso comprueba que las siete claves del mapa de atributos y las cuatro de la identidad son obligatorias y que un valor ausente detiene el arranque nombrando la clave, de modo que un despliegue con la configuración real sustituye los valores y no el código. Su veredicto es Pass con la misma salvedad que `TC-050`: la evidencia es de contrato y de validador de arranque, no de ejecución, y se declara como tal en vez de contarse entre los Pass ejecutados.

## Test Data
Los juegos de datos se construyen en los sustitutos y nunca contra los sistemas reales (`CON-014`). El directorio de prueba lleva los huecos desde la primera ejecución: es la única forma de que R001 se manifieste del lado del equipo antes de que aparezca con datos reales.

**Todo juego tiene un caso que lo consume.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. `DIR-08` era el que esperaba al caso que faltaba y desde esta pasada lo consume `TC-066`. Quedan cuatro sin construir —`DIR-07`, `CSV-01`, `NEWS-01` y `NEWS-50`— y los cuatro tienen caso escrito.

```plantuml
@startuml
title Juegos de datos de prueba - que produce cada uno y que caso lo consume (CON-014, R001, R007)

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
  class "DIR-08 atributo con el nombre\ncrudo del directorio" as D8 <<fixture>>
}

package "Identidad de prueba" {
  class "ID-01 02 tokens de nivel\nempleado y RRHH" as I1 <<fixture>>
  class "ID-03 token caducado" as I3 <<fixture>>
  class "ID-04 claim desconocido" as I4 <<fixture>>
  class "ID-05 06 claim que se parece\nal de RRHH" as I5 <<fixture>>
  class "ID-07 token valido emitido para\nOTRO cliente del realm" as I7 <<fixture>>
}

package "Reloj, red y mes" {
  class "CLK-01 reloj desviado +12 min" as K1 <<fixture>>
  class "NET-01 02 03 cortes de 4 min,\n6 min y tres de 40 s" as N1 <<escenario>>
  class "CAL-01 02 03 04 mes completo,\nmes vacio, hora repetida, ultimo segundo" as C1 <<fixture>>
}

package "Noticias y CSV" {
  class "NEWS-01 estado previo de una\nnoticia y una categoria" as N01 <<sin construir>>
  class "NEWS-50 50 noticias en\ncuatro categorias" as N50 <<sin construir>>
  class "CSV-01 campos que empiezan\npor igual, mas, menos y arroba" as CS <<sin construir>>
}

package "Configuracion" {
  class "CFG-01 mapa de siete atributos\ny cuatro claves de identidad" as CFG <<fixture>>
}

class "TC-001 a TC-011 fichaje\nTC-058 atomicidad" as T1
class "TC-016 a TC-022 directorio\nTC-059 proyeccion" as T2
class "TC-056 TC-057 identidad\nTC-060 variantes\nTC-065 audiencia" as T3
class "TC-044 a TC-047 CSV\nTC-063 formula" as T4
class "TC-028 a TC-032 noticias\nTC-064 tres vacios" as T5
class "TC-066 lectura del atributo" as T6
class "TC-068 configuracion\nobligatoria" as T7

D1 --> T2
D2 --> T2
D3 --> T2
D7 --> T2
D8 --> T6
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
CFG --> T7

note bottom of D7
  TC-059: si la segunda lectura trae el valor
  viejo, la ficha es una cache y no una
  proyeccion. TC-050 no puede verlo porque
  mira el contrato y el esquema.
end note

note bottom of D8
  El atributo llega con el nombre que trae el
  directorio y no con el nombre del campo de la
  ficha. Es el unico fixture que atraviesa
  CLS-018 y CLS-019, y lo consume TC-066, que
  pasa: el atributo ausente llega vacio y la
  persona no se pierde.
end note

note bottom of I5
  TC-060: el claim desconocido de ID-04 ya lo
  ejerce TC-057. Estas dos variantes prueban
  el valor que SI se parece al de RRHH, y la
  comparacion Ordinal las rechaza: TC-060 pasa.
end note

note bottom of I7
  TC-065: el token es valido, esta firmado por
  el emisor correcto y no ha caducado; lo unico
  que falla es la audiencia. Con ValidateAudience
  en true el caso pasa.
end note

note bottom of CFG
  Segunda rama de TC-068: sin la clave de un
  atributo el arranque falla nombrandola. Una
  configuracion incompleta no puede producir un
  hueco silencioso (CON-014, R004).
end note
@enduml
```

| Juego | Qué contiene | Por qué existe | Casos que lo consumen | Dónde vive |
|---|---|---|---|---|
| `DIR-01` | Entrada con los siete atributos poblados: nombre, puesto, departamento, oficina, email, extensión y un id de AD resoluble | Baseline contra el que se mide cualquier ausencia | TC-015, TC-017, TC-020, TC-021, TC-048, TC-058, TC-066 | Directorio de prueba (LDAP sustituto) |
| `DIR-02`, `DIR-03`, `DIR-04` | El mismo compañero con el puesto vacío, con la extensión vacía, y sin ninguno de los dos | R001 se ejerce construyendo el hueco, no esperándolo. `SS-U-08` exige mostrarlo vacío sin ocultar al compañero | TC-017 | Directorio de prueba |
| `DIR-05`, `DIR-06` | Entrada sin departamento; identificador de AD con caracteres no ASCII | El filtro por departamento y la proyección de claves no ASCII: un mapa de atributos que asuma ASCII rompe aquí y no en producción | TC-017, TC-020 | Directorio de prueba |
| `DIR-07` | Un compañero cuyo teléfono cambia en el directorio entre dos lecturas de la misma sesión | El mismo dato leído dos veces con valores distintos: demuestra que la ficha es una proyección y no una caché, que es lo que `TC-050` no puede ver porque mira el contrato y el esquema | TC-059 | Directorio de prueba |
| `DIR-08` | Una entrada cuyo puesto y cuya extensión llegan con el nombre de atributo que trae el directorio, uno presente y el otro ausente del resultado | El hueco tal como se produce, no como llega ya formado: es el único fixture que atraviesa `CLS-018` y `CLS-019`, el escalón donde R001 se manifiesta | TC-066 | Directorio de prueba |
| `CFG-01` | El mapa de los siete atributos de AD y las cuatro claves de identidad, con una variante a la que le falta una clave | La divisoria entre configuración y código que `CON-014` exige, y la mitigación de `R004`: un despliegue con los valores reales sustituye valores y no código | TC-068 | Configuración de la aplicación de prueba |
| `ID-01`, `ID-02` | Token del emisor de prueba con el claim de grupo de nivel empleado y de nivel RRHH | Los dos únicos niveles que `SS-F-02` declara | Todos los casos con precondición de sesión | Emisor OIDC de prueba |
| `ID-03` | Token vencido | `SS-R-11` exige que una sesión caducada se comporte como una que no existe: la página redirige y no ejecuta la acción | TC-056 | Emisor OIDC de prueba |
| `ID-04` | Token cuyo claim de grupo no es ninguno de los dos declarados | El camino por el que un privilegio se obtiene sin merecerlo: un claim desconocido **no puede** resolver hacia el nivel RRHH | TC-057 | Emisor OIDC de prueba |
| `ID-05` | Token válido cuyo claim de grupo lleva el nombre del grupo de RRHH con otra capitalización, con espacios, o con un carácter de más | Igual semánticamente, distinto byte a byte: una comparación laxa resuelve hacia «RRHH» | TC-060 | Emisor OIDC de prueba |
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

**Qué distingue `DIR-08` de `DIR-02`, `DIR-03` y `DIR-04`.** Los tres últimos construyen el hueco en el **campo de la ficha**: el sustituto entrega a `CLS-017` un objeto que ya tiene la forma que la proyección espera, y el caso comprueba que se presenta vacío sin ocultar a la persona. `DIR-08` construye el hueco un escalón antes, con el nombre de atributo tal como llega del directorio, de modo que la lectura de `CLS-019` y la traducción de `CLS-018` se ejercen. Un directorio puede pasar `TC-017` con los tres fixtures anteriores y seguir perdiendo personas en producción si el mapa de atributos está mal: por eso `DIR-08` y `TC-066` son la única prueba de esa falla.

**Por qué `ID-04`, `ID-05`, `ID-06` e `ID-07` son cuatro y no uno.** Cada uno ejerce una defensa distinta del mismo canal. `ID-04` comprueba que un valor que no es ninguno de los dos declarados no escala; `ID-05` e `ID-06` que un valor que **sí se parece** tampoco —por capitalización, por espacios y por subcadena, que son tres formas de parecerse que una sola corrección no cubre—; `ID-07` que un token legítimo emitido para otro cliente se rechaza, que es una propiedad del validador y no de la comparación de grupos. Un solo fixture no distingue ninguna de las cuatro.

**Falta el fixture que ejerce la costura del navegador, y su ausencia es la razón por la que `TC-067` nace fallando.** Los dieciocho juegos de arriba son datos; `TC-067` no necesita un dato nuevo sino un **arnés**: la página de fichaje servida por su manejador real. Ningún fixture de esta tabla lo sustituye, y por eso el caso no puede pasar por construcción de datos. La pieza que le falta es un guion que arranque el manejador, y su dueño es el Implementer.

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
| TC-066 | CON-006, CON-012, R001 | Tests | — |
| TC-067 | UC-001, AC-001, AC-005 | Tests | — |
| TC-068 | CON-014, R004 | Tests | — |

**Los cinco criterios de aceptación llevan arista a un caso, y dos la llevan doble.** `AC-001` traza a `TC-001`, que ejecuta la secuencia completa de fichar en el dominio, y a `TC-055`, que ejecuta la misma secuencia sin formación previa con un observador que no interviene; `TC-067` se suma desde esta pasada porque el criterio no se cumple si el fichaje no llega al servidor desde el navegador. `AC-005` traza a `TC-004` a `TC-008`, a `TC-061` y ahora a `TC-067`: las cuatro propiedades del corte de red no dicen nada si el camino que las transporta responde 400. `AC-002` → `TC-036`, `AC-003` → `TC-021`, `AC-004` → `TC-055`.

**`CON-006` deja de ser el requisito observable sin caso.** `TC-066` lo traza junto a `CON-012` y a `R001`, y con esa arista la cobertura de las seis `CON-NNN` con comportamiento observable queda completa. La arista de `R001` se reparte ahora en dos escalones: `TC-017` construye el hueco en el campo de la ficha y `TC-066` lo construye en la lectura del atributo, que es donde R001 se manifiesta. La fila de `TC-017` se conserva porque sigue siendo cierta para su escalón.

**Los casos transversales trazan al requisito que verifican y no a un caso de uso, y eso es deliberado.** TC-053 verifica la mitad del portal de NFR-002; TC-054 las cuatro propiedades que el diseño obliga a implementar (SS-U-15, cuyo origen es CON-019); TC-055 los dos criterios de primer uso y de ejecución sin ayuda; TC-068 la separación entre configuración y código que R004 exige. TC-056, TC-057, TC-060 y TC-065 trazan a CON-004, que es la restricción de autenticación de la que derivan la vigencia del token, su procedencia y los dos niveles de permiso. Ninguno es un escenario de un caso de uso, y forzarles un `UC-NNN` de origen inventaría una trazabilidad que no existe.

**Los casos acuñados en pasadas anteriores trazan al requisito que atacan, y cuatro de ellos trazan además a más de un caso de uso porque la falla que persiguen vive en el molde común.** `TC-058` recorre las cuatro rutas auditadas restantes y por eso nombra los cuatro casos de uso que las declaran; `TC-062` nombra los tres del ciclo editorial porque el destacado concurrente cruza publicar, editar y despublicar. Trazar solo al primero dejaría tres rutas sin caso declarado.

**Los riesgos alcanzados por un caso llevan su arista.** R001 → `TC-017` y `TC-066`; R002 → `TC-055`; R004 → `TC-068`; R007 → `TC-047`. Ejercer no es retirar: R007 consta retirado por la decisión del Design Model y el caso queda como su regresión. R003, R005, R009, R010, R011, R012 y R013 no llevan arista `Tests`: R003 es la cola de un gate humano, R005 se confronta con el fixture `CLK-01` bajo `TC-004` y `TC-006` —que ya llevan su arista por `CON-021`—, y las cinco restantes describen el estado de la prueba, del plan o de la lectura cruzada y no un comportamiento del producto.

**Las aristas `Realizes` de `UC-NNN` a `COMP-NNN` son del System Analyst y no son mías.** No las toco. Lo que sí digo es su efecto sobre esta prueba: si `COMP-004` deja de realizar `UC-001`, el caso que lo ejercita conserva su arista `Tests` y pierde su punto de observación. Mientras la marca siga en pie, cada veredicto de esta sección se lee contra el contrato y el almacén y no contra la arista del componente.

