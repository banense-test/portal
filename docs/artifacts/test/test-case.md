## Document Control
- **Phase:** Elaboración
- **Status:** Catálogo de Elaboración iteración 1 — 57 casos (TC-001 a TC-057) con el veredicto de la prueba de arquitectura registrado caso por caso: 18 Pass, 4 Fail, 19 Blocked, 16 no ejecutables en esta fase
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna este documento. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Veredicto de la iteración:** la arquitectura no se sostiene. El nivel de permiso se resuelve desde una cabecera que el cliente escribe (`Issue #4`, declarada blocker) y la familia de AC-005 no es ejecutable porque su punto de costura no existe (`Issue #5`). El detalle está en la sección de ejecución

## Test Scope
[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El alcance de prueba de la iteración lo fija el Iteration Plan (ítems 15 a 17) y el resultado lo informa el Test Evaluation Summary, que es CORE]

### Qué verifica este catálogo, y qué no

**Verifica** que cada rama del diagrama de actividad de los diez casos de uso del Use-Case Model tiene al menos un caso de prueba, incluidos los desenlaces que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada—. Cada caso enuncia la falla plausible que intenta demostrar: el catálogo es adversarial por construcción, y un caso sin falla nombrada no entra.

**No verifica** el producto terminado. De los cinco criterios de aceptación, tres se ejercen aquí contra los sustitutos y se verifican por completo con personas reales en el PR; AC-002 se ejecuta por primera vez en Construction It-1, cuando UC-005 tenga pantalla. El catálogo no declara cumplido ningún criterio de aceptación: declara qué caso lo ejerce y con qué evidencia, y el veredicto es del Test Evaluation Summary.

**No fija umbrales nuevos.** Los cuatro umbrales que usa —3 s de carga, 1 s de fichar, 10 s de localizar el dato, y el techo de 5 minutos del reintento— son los que declaran NFR-001, AC-003 y CON-022. Donde el requisito no declara cifra —la exportación (SS-P-04), la capa visual (SS-U-15)— el caso lo dice y no hereda un umbral de otro requisito.

### La falla que cada caso busca, y las cinco que no se ven en pantalla

El criterio de este catálogo es que un caso de prueba se diseña contra una falla concreta, no contra la confirmación de que el camino feliz funciona. Cinco de esas fallas son silenciosas: el sistema parece correcto en las cinco y el defecto solo aparece contando filas, comparando dos instantes o leyendo dos pantallas juntas.

```plantuml
@startuml
title Cobertura adversarial — las fallas silenciosas que este catalogo existe para demostrar, y el caso que las demuestra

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
}

package "Casos que las demuestran" {
  class "TC-005 mismo POST repetido,\nuna sola marca" as C1
  class "TC-004 reloj desviado,\nsello del clic conservado" as C2
  class "TC-007 corte de mas de 5 min,\nninguna marca inventada" as C3
  class "TC-016 AD sin respuesta contra\nTC-018 sin coincidencias" as C4
  class "TC-009 el fichaje no escribe rastro\ncontra TC-027 la categoria si" as C5
}

package "Y las que si se ven, pero se confirman por error" {
  class "TC-023 rastro que falla sin\nrevertir la marca" as C6
  class "TC-047 dos marcas de la hora\nrepetida de octubre" as C7
  class "TC-019 nada cacheado en el cliente" as C8
  class "TC-026 operacion de RRHH desde\nnivel de empleado" as C9
}

S1 --> C1
S2 --> C2
S3 --> C3
S4 --> C4
S5 --> C5
C6 --> S1 : atomicidad
C7 --> S2 : ambiguedad
C8 --> S4 : cache que disfraza
C9 --> S5 : privilegio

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
@enduml
```

### El puente de caso de uso a caso de prueba

```plantuml
@startuml
title Del escenario de caso de uso al caso de prueba ejecutable — el puente UC a TC (Elaboration It-1)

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
  note right
    Silenciosas: marca duplicada, hora de
    reconexion que parece valida, hueco por
    techo agotado que parece dia sin fichar,
    lista vacia que parece directorio vacio.
  end note
else (no)
endif
:Asignar TC-NNN y fijar precondicion, dato\nde entrada, resultado esperado y criterio\nde paso y de fallo;
if (el resultado esperado es observable sin\nleer el codigo?) then (no)
  :Reescribir el criterio sobre el punto\nde interfaz observable;
else (si)
endif
:Declarar el punto de costura que el caso necesita\n(interfaz INT-NNN, pagina, CSV, rastro);
if (existe hoy el punto de costura?) then (si)
  :Marcar el caso ejecutable en esta iteracion;
else (no)
  :Marcar el caso BLOQUEADO y nombrar\nla pieza que falta y su dueno;
endif
:Registrar el TC-NNN en el catalogo;
:Registrar la arista Tests hacia cada UC-NNN\no NFR-NNN que verifica;
stop
|Tester|
start
:Tomar los casos marcados ejecutables;
:Guionizarlos en Portal.Tests;
:Ejecutarlos contra los sustitutos;
stop
@enduml
```

### Arquitectura de automatización — arnés, sustitutos y dobles

```plantuml
@startuml
title Arquitectura de automatizacion de la prueba — arnes, sustitutos y dobles (R009, CON-014)

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Prueba — Portal.Tests, un proyecto por subsistema que la CI ejecuta" {
  component "Portal.Tests.Fichajes" as T_FIC
  component "Portal.Tests.Directorio" as T_DIR
  component "Portal.Tests.Noticias" as T_NEWS
  component "Portal.Tests.Auditoria" as T_AUD
  component "Portal.Tests.Identidad" as T_IDENT
  component "Dobles de prueba\nenviador falso de la cola de reintento,\nreloj fijo, lector de instantes" as DOBLES
}

package "Sustitutos que el equipo controla (CON-014)" {
  component "Emisor OIDC de prueba\nissuer, client id y secret de marcador" as STUB_OIDC
  component "Directorio de prueba LDAP\ncon puesto y extension vacios" as STUB_LDAP
  database "PostgreSQL de prueba\nun esquema, transaccion por caso" as DB
}

package "Bajo prueba — los subsistemas del Software Architecture Document" {
  component "COMP-002 Frontera de Identidad" as C2
  component "COMP-003 Proyeccion del Directorio" as C3
  component "COMP-004 Registro de Fichajes" as C4
  component "COMP-005 Gestion Editorial de Noticias" as C5
  component "COMP-006 Rastro de Auditoria" as C6
  component "COMP-001 Portal Web\npagina de fichaje y su script" as C1
}

T_IDENT --> C2
T_DIR --> C3
T_FIC --> C4
T_NEWS --> C5
T_AUD --> C6
T_FIC --> C1 : cola de reintento\ndel script de la pagina
DOBLES --> T_FIC
C2 --> STUB_OIDC
C3 --> STUB_LDAP
C4 --> DB
C5 --> DB
C6 --> DB

note right of STUB_LDAP
  Los huecos de puesto y extension se
  construyen en el sustituto, no se
  esperan del AD real (R001).
end note

note bottom of DOBLES
  La cola de reintento necesita un enviador
  sustituible para probarse sin red. Si ese
  punto de costura no existe en el codigo
  entregado, los casos de AC-005 no son
  ejecutables: es el hallazgo F5 del
  Implementation Model.
end note
@enduml
```

**La pieza que hoy falta no es la prueba: es el punto de costura.** Cuatro casos de este catálogo —TC-005 a TC-008, la familia completa del reintento— dependen de la cola de reintento del fichaje, y el hallazgo `Implementation Model#F5` registra que esa cola vive dentro de `Fichajes.cshtml` y no tiene prueba, y que `CLS-008` —la clase cuya firma el Design Model declara para poder probarla con un enviador falso— no existe en el árbol entregado. Mientras siga así, esos cuatro casos se diseñan, se guionizan y se declaran bloqueados; no se sustituyen por una lectura del código, que es exactamente lo que `SS-R-09` prohíbe. Los otros siete casos de UC-001 no dependen de la cola: ejercen la marca, su sello y la ausencia de rastro con la red disponible.

### Ciclo de vida de un caso de prueba

```plantuml
@startuml
title Ciclo de vida de un caso de prueba — del diseno al veredicto, y quien cierra cada transicion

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
Disenado --> Bloqueado : falta el arnes, el sustituto\no el punto de costura que el caso necesita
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

### Escenarios obligatorios y su aterrizaje en el catálogo

El Development Case fija cuatro escenarios obligatorios en toda iteración de Elaboration. Cada uno aterriza en casos concretos; ninguno se cumple «en conjunto».

| Escenario obligatorio | Origen | Casos que lo cumplen |
|---|---|---|
| Corte de red con reintento hasta cinco minutos, marca del cliente y rechazo de duplicados | AC-005, CON-021, CON-022, FR-011 | TC-004, TC-005, TC-006, TC-007, TC-008 — las cuatro propiedades de `SS-R-09` en casos separados |
| Primer uso sin formación previa | AC-004, R002, `SS-U-10` | TC-055, TC-036 |
| Medición de los dos umbrales de NFR-001 | NFR-001, `SS-P-05`, `SS-P-06` | TC-003 (carga), TC-010 (fichar), TC-021 (AC-003) |
| Noche del cambio de hora de octubre con dos marcas en la hora repetida | R007, `SS-A-04` | TC-047 |

**Las cuatro propiedades de AC-005 no comparten caso, y la razón es que tres de ellas fallan en silencio.** Un solo escenario que ejerciese pérdida, hora, duplicado y conflicto devolvería un rojo sin decir cuál se rompió, y las tres que no se ven en pantalla son precisamente las que más tardan en descubrirse.

### Ejecución de la prueba de arquitectura — Elaboración iteración 1

**Entrada a la ejecución, comprobada en esta pasada.** El flujo `.github/workflows/ci.yml` sobre `main` informa de build correcto, y ese informe **no es evidencia de ejecución**: `tests/` contiene únicamente `.gitkeep`, y el trabajo `Pruebas` del flujo sale con `exit 0` cuando no encuentra proyecto de prueba, de modo que declara éxito sin haber ejecutado nada. La rama de integración `iteration/E1` no registra ninguna ejecución de CI; `Issue #2` porta el hecho que detiene el merge. El único árbol que porta código y prueba a la vez es `feature/E1-R005`, y sobre él el flujo compila el árbol y ejecuta el proyecto `tests/Portal.Tests`: **36 métodos de prueba en cuatro ficheros, y el proyecto sí lo invoca la CI.**

**Humo: superado sobre ese árbol, con una salvedad registrada.** El árbol compila y la CI ejecuta su proyecto de prueba, así que el smoke test pasa y la prueba detallada procede. Que el verde de `main` no signifique lo mismo es un defecto propio y está registrado en `Issue #3`: un semáforo que no distingue «las pruebas pasan» de «no hay pruebas» enmascara la ausencia del arnés entero.

**Puntos de observación alcanzables hoy, y los que no.** Alcanzables: los cinco contratos de subsistema `INT-002`, `INT-004`, `INT-005`, `INT-006` a `INT-010`, y el almacén en proceso. No alcanzables: la página y su script —el proyecto de prueba no referencia `Portal.Web`—, la cola de reintento del navegador, PostgreSQL 18 —sustituido por el almacén en proceso, y las migraciones no se ejecutan en la CI por `CON-008`— y la persona real.

```plantuml
@startuml
title Ejecucion de la prueba de arquitectura - Elaboracion iteracion 1, y donde se detiene cada caso

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Consultar el estado de build del proyecto;
note right
  main: build correcto, pero tests/ solo contiene
  .gitkeep y el trabajo de pruebas termina con
  exit 0 sin ejecutar ninguna prueba. Ese verde
  no es evidencia de ejecucion (Issue #3).
end note
:Consultar la rama de integracion;
note right
  iteration/E1 no registra ninguna ejecucion de
  CI: no hay arbol integrado sobre el que emitir
  veredicto. Issue #2 porta el motivo.
end note
:Localizar el arbol que porta codigo y prueba a la vez;
note right
  feature/E1-R005: el flujo compila el arbol y
  ejecuta tests/Portal.Tests. 36 metodos de
  prueba en cuatro ficheros.
end note
if (el arbol compila y la CI ejecuta su proyecto de prueba?) then (si)
  :Humo superado sobre ese arbol;
else (no)
  :Parar la prueba detallada y registrar el\nbloqueo con su causa;
  stop
endif
partition "Clasificar los puntos de observacion alcanzables" {
  :Alcanzables hoy: INT-002, INT-004, INT-005,\nINT-006 a INT-010 y el almacen en proceso;
  :No alcanzables hoy: la pagina y su script,\nla cola de reintento del navegador,\nPostgreSQL 18 y la persona real;
}
:Contrastar cada caso contra la falla que persigue;
if (la falla perseguida se observo ausente?) then (si)
  :Pass;
elseif (la falla perseguida se produce?) then (si)
  :Fail, con su reproduccion y su issue;
else (no se pudo observar)
  :Blocked o no ejecutable,\ncon la pieza que falta y su dueno;
endif
:Registrar el veredicto en el catalogo del Test Case;
:Registrar los defectos en el registro de issues del SCM;
stop
@enduml
```

### La falla que decide la iteración

De los cuatro casos que fallan, uno no es comparable con los otros tres: **el nivel de permiso se resuelve desde una cabecera que escribe el cliente** (`Issue #4`, severidad declarada `blocker`). `Program.cs` registra `ProveedorDeIdentidadDeSustituto` como `IProveedorDeIdentidad` sin condición alguna y no registra ningún manejador OIDC; ese proveedor lee `X-Sustituto-Grupos` de la petición. `MapaDeGruposDeAd.Nivel` casa el valor con el grupo de RRHH y devuelve `NivelDePermiso.Rrhh`. Con una cabecera, cualquier portador de la red corporativa (`CON-010`) alcanza las cuatro rutas que el nivel de empleado no alcanza. `SS-F-02` exige que el nivel se derive de un claim de un token validado, y `TC-057` exige expresamente que un claim desconocido **no** resuelva hacia el nivel privilegiado.

```plantuml
@startuml
title La falla que decide la iteracion - de donde sale el nivel de permiso hoy y de donde debe salir

skinparam shadowing false
skinparam sequenceMessageAlign left
skinparam maxMessageSize 150

actor "Portador en la red\ncorporativa" as A
participant "Navegador" as N
participant "ProveedorDeIdentidadDeSustituto\nregistrado en Program.cs" as P
participant "ServicioDeSesion\nunico lector de claim" as S
participant "MapaDeGruposDeAd\ndos niveles" as M
participant "Operacion de RRHH\ncorregir, exportar,\ncategoria, historico ajeno" as RH

A -> N : escribe la cabecera a mano
note right
  Ninguna credencial, ningun token, ninguna
  sesion. Basta con estar en la red (CON-010).
end note
N -> P : X-Sustituto-Grupos: portal-rrhh
P -> P : lee la cabecera del cliente
note right
  [OBS-1] El valor que decide el nivel de permiso
  viene de la peticion. No hay manejador OIDC
  registrado en Program.cs: ningun token se
  valida en ningun punto.
end note
P -> S : GruposAsync("groups")
S -> M : Nivel(grupos)
M --> S : Rrhh porque el grupo casa
S --> RH : ExigirNivelAsync(Rrhh) satisfecho
RH --> A : la operacion se ejecuta

... la ruta que el requisito pide ...

A -> S : token OIDC del proveedor, firmado
note right
  [OBS-2] En el camino correcto el grupo sale de
  un claim validado contra el emisor. Hoy ese
  camino no existe: el que hay no distingue un
  portador de un administrador de RRHH.
end note
@enduml
```

**Lo que este defecto hace con los demás veredictos.** `TC-026` y `TC-051` pasan comprobando que el dominio rechaza a un actor de nivel empleado, y lo hacen con el nivel inyectado por la prueba: prueban que el guardián del servicio funciona, no que el nivel se haya obtenido legítimamente. Ambos veredictos valen por lo que dicen y ninguno sustituye a `TC-057`, que es el único que mira el origen. Mientras `Issue #4` esté presente, no existe evidencia de que ninguna ruta de RRHH del portal sea inalcanzable para un empleado.

### Veredicto por caso — 57 casos

| Veredicto | Casos | Cuenta |
|---|---|---|
| Pass | TC-001, TC-002, TC-009, TC-011, TC-012, TC-016, TC-017, TC-020, TC-023, TC-024, TC-026, TC-044, TC-045, TC-047, TC-048, TC-049, TC-050, TC-051 | 18 |
| Fail | TC-013, TC-025, TC-052, TC-057 | 4 |
| Blocked | TC-003, TC-004, TC-005, TC-006, TC-007, TC-008, TC-010, TC-014, TC-015, TC-018, TC-019, TC-021, TC-022, TC-027, TC-046, TC-053, TC-054, TC-055, TC-056 | 19 |
| No ejecutable en esta fase | TC-028 a TC-043 | 16 |

**Los 18 Pass, con la evidencia que los sostiene.** Cada uno nombra el método ejecutado que lo ejerce; ninguno se apoya en una lectura del código salvo donde se dice expresamente.

| TC | Veredicto | Evidencia | Reproducción de la falla buscada |
|---|---|---|---|
| TC-001 | Pass | `Un_empleado_ficha_entrada_y_salida_y_el_dia_queda_completo`, `Rama_de_insercion_la_clave_es_nueva_y_EsReintento_es_falso` | Un solo acto produce una marca; la respuesta de inserción no se marca como reintento |
| TC-002 | Pass | `Un_empleado_ficha_entrada_y_salida_y_el_dia_queda_completo`, `El_tipo_esperado_alterna_entrada_y_salida_y_luego_no_admite_mas` | Tras la salida, `TipoEsperado` devuelve `null`: no se ofrece un tercer fichaje en el día |
| TC-009 | Pass | `El_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria` | Cero filas en ambos moldes tras entrada y salida. Es la propiedad que separa `NFR-003` de una quinta ruta inventada |
| TC-011 | Pass | `Dos_pulsaciones_del_mismo_empleado_son_dos_actos_y_no_se_pisan`, `Rama_de_acto_ya_registrado_con_otra_clave_devuelve_la_marca_y_no_un_error` | Dos claves distintas producen dos marcas con identificadores distintos; la misma clave no produce la tercera |
| TC-012 | Pass | `El_historico_del_mes_en_curso_trae_los_dias_del_empleado` | El mes devuelve los días del propio empleado con su estado. La mitad de acotación se juzga en TC-013 |
| TC-016 | Pass | `Un_directorio_que_no_responde_no_es_un_directorio_sin_companeros` | `EstadoDelDirectorio.Indisponible` y ninguna ficha: AD caído no se rinde como directorio vacío. La lectura en pantalla queda sin ejercer y la cubren TC-018 y TC-022 |
| TC-017 | Pass | `Un_campo_vacio_llega_vacio_y_la_persona_no_desaparece` | Puesto, extensión y email llegan a `null` y las tres personas siguen en el resultado. Es R001 ejercido del lado del equipo |
| TC-020 | Pass | `El_criterio_por_categoria_filtra_sobre_un_dato_que_el_portal_posee`, `El_criterio_por_nombre_no_distingue_mayusculas` | El filtro de categoría usa el dato que el portal posee y no un atributo nuevo de AD |
| TC-023 | Pass | `Si_el_rastro_falla_la_marca_no_se_confirma` | Con `AuditoriaQueFalla`, la operación lanza y el día queda `EnProgreso` con la salida a `null`: no queda marca. La transacción en proceso revierte entera |
| TC-024 | Pass | `Rrhh_inserta_la_salida_que_faltaba_con_su_motivo_y_queda_rastro` | Un registro con actor, motivo y valor anterior no vacío; el día pasa a `Corregido` |
| TC-026 | Pass | `Un_empleado_no_puede_corregir_un_fichaje` | `AccesoDenegadoException` con sesión de nivel empleado. Vale por el guardián del servicio; el origen del nivel se juzga en TC-057 y falla allí |
| TC-044 | Pass | `El_informe_mensual_trae_una_fila_por_marca_en_hora_local`, `La_ventana_del_mes_va_de_medianoche_a_la_ultima_fraccion_en_Madrid`, `Un_borde_calculado_en_UTC_perderia_la_ultima_hora_del_mes_y_este_no`, `La_primera_hora_del_mes_siguiente_no_entra_en_el_mes_anterior`, `El_CSV_entrecomilla_un_campo_con_coma_o_comilla` | La ventana cubre el primer y el último día en Madrid; la marca de las 23:30 locales entra y la de las 00:30 del día 1 siguiente no; el fichero entrecomilla según RFC 4180 |
| TC-045 | Pass | `Un_mes_sin_marcas_devuelve_el_csv_con_cabecera_y_sin_filas` | Una línea: la cabecera. Un mes vacío es un resultado y no un error |
| TC-047 | Pass | `El_CSV_rinde_la_marca_de_la_hora_repetida_en_hora_local`, `Las_dos_marcas_de_la_hora_repetida_de_octubre_son_instantes_distintos` | Las dos marcas de las 02:30 del 25 de octubre son instantes distintos y se rinden por separado en el CSV. R007 ejercido |
| TC-048 | Pass | `La_categoria_del_trabajador_se_une_a_la_proyeccion`, `La_asignacion_de_categoria_produce_su_registro_de_accion_y_no_lleva_motivo` | El par queda guardado y la ficha lo muestra; un registro `CambiarCategoria` con actor y sin motivo |
| TC-049 | Pass | `Dejar_la_categoria_vacia_es_un_valor_y_no_un_error` | Asignar y luego dejar vacía produce una ficha con la categoría a `null`, no un error |
| TC-050 | Pass | `IAtributosDeDirectorio` no declara ninguna operación de escritura; `001_tablas_base.sql` no tiene tabla de empleados ni columna con nombre, puesto, departamento, oficina, email o extensión | Verificado contra el contrato y la DDL, no por una prueba ejecutada: una escritura que no ocurre no es observable por ejecución. Es el criterio de `CON-012` y `CON-013` |
| TC-051 | Pass | `Un_empleado_no_puede_asignar_categorias` | `AccesoDenegadoException` con sesión de nivel empleado. Vale por el guardián del servicio; el origen del nivel se juzga en TC-057 y falla allí |

**Los 4 Fail, con su causa y su issue.** Dos se sostienen en el contrato entregado y no en una prueba ejecutada: el árbol no los cubre. Se registran como Fail porque **el resultado esperado no se produce**, y cada uno nombra el punto exacto del contrato donde se demuestra — no porque se haya observado un verde.

| TC | Veredicto | Falla observada | Issue |
|---|---|---|---|
| TC-013 | Fail | `MesEnCursoAsync` y `HistoricoAsync` reciben el empleado como parámetro y solo comprueban el **nivel**, nunca que el sujeto de la sesión sea su dueño. Con sesión de nivel empleado, `MesEnCursoAsync(emp-002)` devuelve las marcas de `emp-002`. La acotación vive solo en la página, que es exactamente lo que `SS-F-02` prohíbe | `Issue #6` |
| TC-025 | Fail | La mitad del motivo se cumple: `MotivoRequeridoException` en el constructor. La mitad «con un empleado que no se resuelve en AD, el mismo resultado» **no**: `CorregirAsync` no consulta AD en ningún punto y escribe marca y rastro para un identificador inexistente | `Issue #7` |
| TC-052 | Fail | `AsignarCategoriaAsync` no usa `IAtributosDeDirectorio`, que tiene inyectado y no invoca. Asignar a `no-existe` devuelve `Guardada: true`, deja la fila de categoría y escribe el registro `CambiarCategoria` de un acto sobre nadie | `Issue #7` |
| TC-057 | Fail | El nivel sale de `X-Sustituto-Grupos`, cabecera de la petición; `Program.cs` no registra manejador OIDC. Un valor escrito por el cliente resuelve hacia `NivelDePermiso.Rrhh` y con él las cuatro rutas de RRHH. Es la negación literal del criterio del caso | `Issue #4` |

**Los 19 Blocked, agrupados por la pieza que falta.** Un caso bloqueado no es un caso aplazado: está diseñado, su dato está construido y su criterio está escrito; lo que falta es el punto de costura sobre el que observarlo.

| Grupo | Casos | Pieza que falta | Dueño |
|---|---|---|---|
| Cola de reintento del fichaje | TC-005, TC-006, TC-007, TC-008 | La cola vive en el bloque `<script>` de `Fichajes.cshtml`; `Portal.Tests` no referencia `Portal.Web` y `CLS-008` no existe como clase. `Issue #5` | Implementer |
| Sello del clic en el navegador | TC-004 | El sello lo produce el script de la página; el dominio solo conserva el instante que recibe, que es lo que sí se ha comprobado | Implementer |
| Medición en el navegador | TC-003, TC-010 | No hay medición de `navigationStart` a `load` ni de la pulsación a la confirmación renderizada | Integrator |
| Lectura en pantalla de los estados vacíos | TC-018, TC-019, TC-022 | La capa visual no tiene ninguna prueba: `Portal.Tests` no referencia `Portal.Web` y no hay `wwwroot` ni hoja de estilo | Implementer |
| Medición con persona real | TC-021, TC-055 | Requieren un participante y un observador; `AC-003` y `AC-004` se verifican con personas | Transition |
| Recorrido completo del portal | TC-014, TC-015, TC-046, TC-053, TC-056 | Ejercen rutas de RRHH sobre otros empleados, la exportación desde nivel empleado, el reinicio y la sesión caducada; sin prueba guionizada y sin página | Implementer |
| Molde único de auditoría | TC-027 | Requiere las cinco rutas auditadas ejecutadas; las tres de noticias no existen porque `Portal.News` no está en el árbol | Implementer |
| Capa visual | TC-054 | Las cuatro propiedades de `SS-U-15` se revisan sobre nueve pantallas que hoy son fragmentos `<section>` | Implementer |

**Los 16 no ejecutables en esta fase.** `TC-028` a `TC-043` cubren `UC-002` y `UC-005` a `UC-008`, y `Portal.News` no existe en el árbol entregado: no hay módulo que ejercer. No se declaran Blocked porque no falta el arnés — falta el incremento. Su iteración de ejecución es Construction It-1, como el catálogo ya fija.

```plantuml
@startuml
title Veredicto de ejecucion por caso de prueba - Elaboracion iteracion 1 (57 casos)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Pass - 18 casos" {
  class "UC-001 y UC-004: TC-001, TC-002,\nTC-009, TC-011, TC-012" as PA
  class "UC-003 y UC-010: TC-016, TC-017,\nTC-020, TC-050, TC-051" as PC
  class "UC-009: TC-023, TC-024, TC-026" as PD
  class "UC-008: TC-044, TC-045, TC-047" as PE
  class "UC-010: TC-048, TC-049" as PF
}

package "Fail - 4 casos, cada uno con su issue" {
  class "TC-013 la acotacion por dueno\nno esta en el dominio (Issue #6)" as FA
  class "TC-025 y TC-052 no se resuelve\nel empleado antes de escribir (Issue #7)" as FB
  class "TC-057 el nivel sale de una\ncabecera del cliente (Issue #4)" as FC
}

package "Blocked - 19 casos" {
  class "Cola de reintento:\nTC-005 a TC-008 (Issue #5)" as BA
  class "Sello del clic en el navegador: TC-004" as BB
  class "Medicion en navegador:\nTC-003, TC-010, TC-021" as BC
  class "Capa visual y estados vacios:\nTC-018, TC-019, TC-022, TC-054" as BD
  class "Rutas de RRHH y sesion:\nTC-014, TC-015, TC-046, TC-053, TC-056" as BE
  class "Molde unico y primer uso:\nTC-027, TC-055" as BF
}

package "No ejecutable en esta fase - 16 casos" {
  class "TC-028 a TC-043: Portal.News\nno existe en el arbol entregado" as NA
}

FA --> BD : el sintoma se leeria en la pagina
FC --> BE : ninguna medicion humana lo compensa
BB --> BA : el sello del clic y la cola son la misma pieza del cliente
BF --> NA : TC-027 necesita las rutas de noticias

note bottom of FC
  Es la falla que mas pesa: mientras este presente,
  el Pass de TC-026 y TC-051 no significa que las
  rutas de RRHH sean inalcanzables, solo que el
  guardian del servicio rechaza un nivel inyectado.
end note

note bottom of BA
  La cola vive en el script de la pagina y el
  proyecto de prueba no referencia Portal.Web:
  es el hueco que decide AC-005.
end note
@enduml
```

### Lo que la ejecución deja sin verificar, y por qué no se rellena

**AC-005 no se ha verificado en ninguna de sus cuatro propiedades.** La marca del clic se conserva en el dominio y el duplicado por clave se absorbe —eso sí se ha ejecutado, en `Un_reintento_de_la_misma_pulsacion_no_crea_una_segunda_marca_y_conserva_la_hora_original` y en `Rama_de_mismo_tipo_sin_clave_repetida_no_crea_una_segunda_marca`—, pero ninguna de las cuatro propiedades se ejerce **con la red caída**, que es lo que el criterio mide. Un reintento probado sin corte no es AC-005: es la idempotencia del dominio.

**NFR-001 no se ha medido.** Ni la carga de la página ni la operación de fichar. `TC-003` y `TC-010` requieren un navegador y una red de referencia, y no hay medida que reportar. Una cifra aquí sería inventada.

**NFR-002 solo se ha ejercido en su mitad del portal.** La transacción que revierte entera con el rastro caído está probada; el reinicio del proceso y la ventana de servicio del parque no.

**Ningún criterio de aceptación se declara cumplido.** `AC-001` y `AC-003` tienen su escenario bloqueado o incompleto; `AC-002` pertenece a Construction; `AC-004` y `AC-005` no se han podido ejercer. Este documento no declara verificado ninguno de los cinco.

**Ninguna cifra de cobertura ni de éxito.** La tasa de éxito se puede calcular sobre los 22 casos ejecutados —18 Pass y 4 Fail—, pero presentarla como cobertura del catálogo sería contar como verificado lo que solo se ha mirado de cerca. Se declara el recuento por veredicto y nada más.

## Test Case Catalog
Cada caso lleva su precondición, su dato, el resultado esperado con su criterio de paso y de fallo, y el punto de interfaz sobre el que se observa.

**Qué dice la columna «Estado» y qué no.** La columna declara la **ejecutabilidad** del caso tal como se diseñó: si tiene punto de costura hoy o la pieza que lo bloquea y de quién es. **No es el veredicto de la iteración.** El resultado de ejecutar cada caso —Pass, Fail, Blocked o no ejecutable— está en la sección de ejecución del Test Scope, con la evidencia que lo sostiene y, donde falla, su issue.

**Los cuatro casos que fallan en esta iteración, y su defecto.** `TC-013` (`Issue #6`), `TC-025` y `TC-052` (`Issue #7`) y `TC-057` (`Issue #4`). Los cuatro están marcados «Ejecutable» en su tabla porque lo eran: la falla no es que el caso no se pudiera correr, sino que el resultado esperado no se produce. Un caso que falla no cambia de estado de diseño; cambia de veredicto.

**Columnas del catálogo.** `Falla que busca` es la razón de existir del caso. `Observa en` es el punto de interfaz o artefacto donde el resultado es visible sin leer el código: `INT-NNN` para una frontera del Design Model, `CSV` para el fichero descargado, `BD` para una fila contada en la base de prueba, `UI` para lo que la página muestra.

### Casos que eran ejecutables al diseñarse y no lo fueron al ejecutar

La columna «Estado» de las tablas de arriba se escribió al diseñar el catálogo, contra el punto de costura que cada caso necesitaba. La ejecución encontró quince de esos casos sin prueba guionizada que los ejerciera: tenían el punto de costura pero nadie había escrito el guion, o el guion existe y no es alcanzable desde el proyecto de prueba. Su veredicto es **Blocked**, y no se computan como Pass por el hecho de que el punto de costura exista.

| TC | Estado de diseño | Veredicto | Por qué |
|---|---|---|---|
| TC-003, TC-010, TC-021 | Ejecutable | Blocked | Requieren medición en el navegador; no hay banco de medida |
| TC-004 | Ejecutable | Blocked | El sello del clic lo produce el script; solo se ha comprobado la conservación del instante en el dominio |
| TC-014, TC-015, TC-046, TC-053, TC-056 | Ejecutable | Blocked | Recorridos de RRHH, exportación desde nivel empleado, reinicio y sesión caducada: sin guion y sin página |
| TC-018, TC-019, TC-022 | Ejecutable | Blocked | Sus tres estados vacíos solo se distinguen en pantalla, y la capa visual no tiene prueba |
| TC-027 | Ejecutable | Blocked | Necesita las cinco rutas auditadas ejecutadas; las tres de noticias no existen |
| TC-054, TC-055 | Ejecutable | Blocked | Revisión de la capa visual y primer uso con persona |

**Un punto de costura no es una prueba.** Que un caso fuera ejecutable al diseñarse significa que existía la frontera sobre la que observarlo, no que la observación se hubiera hecho. Confundir las dos cosas es lo que convierte un catálogo en una declaración de intenciones: la ejecución mide lo que se ejecutó.

## Test Data
Los juegos de datos se construyen en los sustitutos y nunca contra los sistemas reales (`CON-014`). El directorio de prueba lleva los huecos desde la primera ejecución: es la única forma de que R001 se manifieste del lado del equipo antes de que aparezca con datos reales.

**Todo juego tiene un caso que lo consume.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. La tabla de abajo lleva, por juego, el caso que lo ejerce.

```plantuml
@startuml
title Juegos de datos de prueba — que produce cada uno y que caso lo consume (CON-014, R001, R005, R007)

skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Datos del directorio de prueba" {
  class "DIR-01 entrada completa\nlos siete atributos poblados" as D1 <<fixture>>
  class "DIR-02 sin puesto" as D2 <<fixture>>
  class "DIR-03 sin extension" as D3 <<fixture>>
  class "DIR-04 sin puesto ni extension" as D4 <<fixture>>
  class "DIR-05 sin departamento\npara el filtro" as D5 <<fixture>>
  class "DIR-06 identificador de AD\ncon caracteres no ASCII" as D6 <<fixture>>
}

package "Datos de identidad de prueba" {
  class "ID-01 token de nivel empleado" as I1 <<fixture>>
  class "ID-02 token de nivel RRHH" as I2 <<fixture>>
  class "ID-03 token caducado" as I3 <<fixture>>
  class "ID-04 claim de grupo sin nivel\nconocido" as I4 <<fixture>>
}

package "Datos de reloj y red" {
  class "CLK-01 reloj desviado +12 min\nen el cliente" as K1 <<fixture>>
  class "NET-01 corte de 4 min" as N1 <<escenario>>
  class "NET-02 corte de 6 min" as N2 <<escenario>>
  class "NET-03 red intermitente\n3 cortes en la ventana" as N3 <<escenario>>
}

package "Datos del mes y del cambio de hora" {
  class "CAL-01 mes completo\ncon 22 dias y 44 marcas" as C1 <<fixture>>
  class "CAL-02 mes sin marcas" as C2 <<fixture>>
  class "CAL-03 noche del 25 de octubre\nde 2026, hora repetida" as C3 <<fixture>>
  class "CAL-04 marca en el ultimo segundo\ndel ultimo dia del mes" as C4 <<fixture>>
}

class "TC-015, TC-017, TC-020,\nTC-021, TC-048" as T1
class "TC-016, TC-018, TC-022,\nTC-026, TC-051, TC-056, TC-057" as T2
class "TC-012, TC-024, TC-027,\nTC-028 a TC-030, TC-035, TC-039,\nTC-042, TC-044 a TC-047" as T3
class "TC-004, TC-005 a TC-008,\nTC-053" as T4

D1 --> T1
D2 --> T1
D3 --> T1
D4 --> T1
D5 --> T1
D6 --> T1
I1 --> T2
I2 --> T2
I3 --> T2
I4 --> T2
K1 --> T4
N1 --> T4
N2 --> T4
N3 --> T4
C1 --> T3
C2 --> T3
C3 --> T3
C4 --> T3

note bottom of D4
  Es el fixture que hace visible R001 del lado del
  equipo: el hueco se construye, no se espera.
end note

note bottom of I4
  Lo consume TC-057, que es el caso que comprueba
  que un claim desconocido NO resuelve hacia el
  nivel privilegiado.
end note

note bottom of C3
  Dos marcas con la MISMA hora local y distinto
  instante absoluto. Si el CSV no las distingue,
  el informe registra algo que no ocurrio
  (SS-A-04, R007).
end note

note bottom of N3
  Un corte unico se recupera; tres cortes dentro de
  la ventana ejercen la cola, no solo el reintento.
end note
@enduml
```

| Juego | Qué contiene | Por qué existe | Casos que lo consumen | Dónde vive |
|---|---|---|---|---|
| `DIR-01` | Entrada con los siete atributos poblados: nombre, puesto, departamento, oficina, email, extensión y un id de AD resoluble | Baseline contra el que se mide cualquier ausencia | TC-015, TC-017, TC-020, TC-021, TC-048 | Directorio de prueba (LDAP sustituto) |
| `DIR-02`, `DIR-03`, `DIR-04` | El mismo compañero con el puesto vacío, con la extensión vacía, y sin ninguno de los dos | R001 se ejerce construyendo el hueco, no esperándolo. `SS-U-08` exige mostrarlo vacío sin ocultar al compañero | TC-017 | Directorio de prueba |
| `DIR-05`, `DIR-06` | Entrada sin departamento; identificador de AD con caracteres no ASCII | El filtro por departamento y la proyección de claves no ASCII: un mapa de atributos que asuma ASCII rompe aquí y no en producción | TC-017, TC-020 | Directorio de prueba |
| `ID-01`, `ID-02` | Token del emisor de prueba con el claim de grupo de nivel empleado y de nivel RRHH | Los dos únicos niveles que `SS-F-02` declara | Todos los casos con precondición de sesión | Emisor OIDC de prueba |
| `ID-03` | Token vencido | `SS-R-11` exige que una sesión caducada se comporte como una que no existe: la página redirige y no ejecuta la acción | TC-056 | Emisor OIDC de prueba |
| `ID-04` | Token cuyo claim de grupo no es ninguno de los dos declarados | El camino por el que un privilegio se obtiene sin merecerlo: un claim desconocido **no puede** resolver hacia el nivel RRHH | TC-057, y con él las cuatro rutas de RRHH de TC-023, TC-026, TC-046 y TC-051 | Emisor OIDC de prueba |
| `CLK-01` | Reloj del cliente adelantado 12 minutos | R005: la magnitud del desvío tiene que ser un hecho conocido, no una hipótesis. La marca debe llevar la hora del cliente desviada, no la del servidor | TC-004, TC-006 | Configuración del navegador de prueba |
| `NET-01`, `NET-02`, `NET-03` | Corte de 4 min dentro de la ventana; corte de 6 min que agota el techo; tres cortes de 40 s | Las dos orillas de CON-022 y la cola del reintento, no solo su primera iteración | TC-005, TC-006, TC-007, TC-008, TC-053 | Control de red del entorno de prueba |
| `CAL-01` | Un mes natural completo: 22 días y 44 marcas, en las cuatro categorías de noticia y con marcas a las 00:00 del primer día y a las 23:59:59 del último | Los dos bordes del mes natural de `SS-R-07`. Un caso que solo mire un día del medio no prueba la ventana | TC-012, TC-024, TC-027, TC-028, TC-029, TC-030, TC-035, TC-039, TC-042, TC-044 | Base de prueba |
| `CAL-02` | Un mes sin ninguna marca | `SS-R-10` y la postcondición de UC-008: el mes vacío es un resultado válido, no un error | TC-045 | Base de prueba |
| `CAL-03` | Dos marcas con la misma hora local en la noche del 25 de octubre de 2026 y distinto instante absoluto | R007: el informe escribe en hora local y la hora repetida existe dos veces al año | TC-047 | Base de prueba |
| `CAL-04` | Una marca en el último segundo del último día del mes | El borde superior de la ventana: `23:59:59` incluye, `00:00:00` del día siguiente no | TC-044 | Base de prueba |

**Ningún dato de prueba es una copia de dato real.** El portal no guarda copia del dato del empleado (`CON-012`) y la prueba tampoco: los fixtures se escriben a mano para los sustitutos y no se extraen del AD real, que además el equipo no opera. Un fixture extraído del sistema real introduciría por la puerta de atrás la sincronización que el alcance excluye.

**Los datos se reinician entre casos.** Cada caso corre sobre una transacción que se revierte o sobre un esquema reconstruido: un contador de filas que arrastra la ejecución anterior convierte TC-005 y TC-009 en casos que pasan por la razón equivocada.

**Los dos juegos que faltan, y por qué no se construyen aún.** No hay fixture de un AD real ni de un Keycloak real: `CON-014` prohíbe trabajar contra los sistemas reales y `CON-015` sitúa esa validación fuera del equipo. Tampoco hay fixture de un empleado con datos personales: el portal no posee dato personal alguno salvo la categoría, y un fixture con nombre y teléfono reales introduciría el dato que `CON-012` mantiene en AD.
## Traceability
| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| TC-001 | UC-001 | Tests | — |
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
| TC-025 | UC-009 | Tests | — |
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
| TC-052 | UC-010 | Tests | — |
| TC-053 | NFR-002 | Tests | — |
| TC-054 | CON-019 | Tests | — |
| TC-055 | AC-004, R002 | Tests | — |
| TC-056 | CON-004 | Tests | — |
| TC-057 | CON-004 | Tests | — |

**Los casos transversales trazan al requisito que verifican y no a un caso de uso, y eso es deliberado.** TC-053 verifica la mitad del portal de NFR-002, TC-054 las cuatro propiedades de accesibilidad que el diseño obliga a implementar (SS-U-15, cuyo origen es CON-019), y TC-055 el criterio de primer uso de AC-004. TC-056 y TC-057 trazan a CON-004, que es la restricción de autenticación de la que derivan la vigencia del token y los dos niveles de permiso. Ninguno de los cinco es un escenario de un caso de uso, y forzarles un `UC-NNN` de origen inventaría una trazabilidad que no existe.

**Los tres riesgos alcanzados por un caso llevan su arista.** R001 lo ejerce TC-017 con puesto y extensión vacíos construidos en el sustituto; R002 lo ejerce TC-055 con el primer uso sin instrucción previa; R007 lo ejerce TC-047 con las dos marcas de la hora repetida. Ejercer no es retirar: R007 consta retirado por la decisión del Design Model, y el caso queda como su regresión. R003, R004 y R005 no llevan arista `Tests` porque su tratamiento no se ejerce con un caso de este catálogo: R003 es la cola de un gate humano, y R004 y R005 se confrontan por configuración del entorno de prueba y no por escenario.

**Las once rutas de la restricción de sesión no llevan arista propia.** `CON-004` se incluye desde los diez casos de uso, así que su verificación se reparte entre los casos de cada uno; TC-056 y TC-057 son los dos únicos que la verifican **como sujeto** y no de paso, y por eso son los dos que trazan.
