## Document Control
- **Phase:** Elaboración
- **Status:** 65 casos (TC-001 a TC-065). 26 con veredicto Pass, 3 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. Una idea de riesgo alto —la lectura del atributo en el directorio— queda sin caso y su especificación está en `### Coverage Gaps`
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna este documento. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Ejecución medida:** `.github/workflows/ci.yml` sobre `feature/E1-R005`, run `47315463973`, `success`, commit `26504f3e64ec17b9a8ea4c30f6c2d1379cfec589`. El árbol de esa rama es el único que porta el prototipo y su proyecto de prueba
- **Cobertura:** los cinco criterios de aceptación y los tres requisitos no funcionales tienen caso con arista `Tests`. `AC-005` deja de estar inejecutable: la cola de reintento tiene punto de costura y sus cuatro propiedades se ejercen
- **Veredicto de la iteración:** la arquitectura se sostiene en el dominio y no todavía en el borde de identidad. Tres casos fallan con su issue: `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`)

## Test Scope
#### El puente de caso de uso a caso de prueba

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

#### Arquitectura de automatización — arnés, sustitutos y dobles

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

**El directorio de prueba tiene su propio borde sin cubrir.** `STUB_LDAP` entrega al adaptador un resultado que el adaptador traduce; el caso que faltaría es el que mete el atributo con el nombre crudo y comprueba que la traducción no lo pierde. `TC-017` consume el sustituto por encima de esa traducción.

#### Ciclo de vida de un caso de prueba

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

#### Por qué AC-001 no tiene un caso propio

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
  con la pagina delante (hueco 1, hoy TC-058).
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

**Lo que invalida la observación de `TC-055`.** Cualquier ayuda del proyecto, incluidas las que no parecen ayuda: decir el nombre de la pantalla, señalar el botón, o responder «está arriba». `SS-U-10` lo declara: si necesita ayuda, el criterio falla en esa ejecución. El bloqueo de `TC-055` es de reclutamiento y no de arnés —necesita un participante y un observador— y el catálogo lo sitúa en Transition. `[RECOMMENDATION — requires CR]` El alcance no declara material de formación y `SS-U-03` fija que no hay ninguno, así que la observación es la única forma de detectar que la pantalla no se explica sola.

#### Escenarios obligatorios y su aterrizaje en el catálogo

El Development Case fija cuatro escenarios obligatorios en toda iteración de Elaboration. Cada uno aterriza en casos concretos; ninguno se cumple «en conjunto».

| Escenario obligatorio | Origen | Casos que lo cumplen | Estado de ejecución |
|---|---|---|---|
| Corte de red con reintento hasta cinco minutos, marca del cliente y rechazo de duplicados | AC-005, CON-021, CON-022, FR-011 | TC-004, TC-005, TC-006, TC-007, TC-008 y TC-061 — las cuatro propiedades de `SS-R-09` en casos separados, más la forma del fallo que la recarga del navegador añade | Los cinco primeros Pass; `TC-061` diseñado |
| Primer uso sin formación previa | AC-001, AC-004, R002, `SS-U-10` | TC-055, TC-036 | Los dos Blocked |
| Medición de los dos umbrales de NFR-001 | NFR-001, `SS-P-05`, `SS-P-06` | TC-003 (carga), TC-010 (fichar), TC-021 (AC-003) | Los tres Blocked: no hay banco de medida |
| Noche del cambio de hora de octubre con dos marcas en la hora repetida | R007, `SS-A-04` | TC-047 | Pass |

**Las cuatro propiedades de AC-005 no comparten caso, y la razón es que tres de ellas fallan en silencio.** Un solo escenario que ejerciese pérdida, hora, duplicado y conflicto devolvería un rojo sin decir cuál se rompió, y las tres que no se ven en pantalla son precisamente las que más tardan en descubrirse.

**Un escenario obligatorio puede cumplirse sin que su criterio se declare cumplido.** El primero es el caso: sus cuatro propiedades se ejercen y pasan contra sustitutos, y `AC-005` no se declara verificado porque la quinta forma del fallo —la pulsación que se pierde al recargar— sigue sin guion. El escenario pide que las cuatro propiedades tengan caso y se ejecuten; el criterio pide que ninguna forma del fallo quede viva, y queda una.

## Test Case Catalog
Cada caso lleva su precondición, su dato, el resultado esperado con su criterio de paso y de fallo, y el punto de interfaz sobre el que se observa.

**El catálogo tiene 65 casos.** 26 con veredicto Pass, 3 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. Las cuatro cifras cuadran con la tabla de veredictos de `## Test Scope` y con `## Document Control`.

**Qué es un veredicto y qué no.** `Pass` significa que la falla que el caso persigue se observó ausente en una ejecución cuyo método se cita. `Fail` significa que se produjo, y cada uno lleva su issue. `Blocked` significa que falta la pieza sobre la que observar —y se nombra la pieza y su dueño—; no es un caso aplazado. `Diseñado sin veredicto` significa que el caso existe y nadie lo ha intentado todavía. Un caso no cambia de estado de diseño al fallar: cambia de veredicto.

**Los tres casos que fallan, y su defecto.** `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`).

**Una idea de riesgo alto no tiene caso y no se cuenta como cubierta.** La lectura del atributo en el directorio —`CLS-018`, `CLS-019` y `CLS-020`— es el único escalón de esa cadena sin prueba, es donde R001 se manifiesta, y no existe `TC-NNN` que la ejerza. Su especificación completa, con precondición, entrada, resultado esperado y criterio de fallo, está en `### Coverage Gaps`: el `TC-NNN` lo asigna el Test Designer. El catálogo no le inventa un identificador.

**Columnas del catálogo.** `Falla que busca` es la razón de existir del caso. `Observa en` es el punto de interfaz o artefacto donde el resultado es visible sin leer el código: `INT-NNN` para una frontera del Design Model, `CSV` para el fichero descargado, `BD` para una fila contada en la base de prueba, `UI` para lo que la página muestra.

## Test Data
Los juegos de datos se construyen en los sustitutos y nunca contra los sistemas reales (`CON-014`). El directorio de prueba lleva los huecos desde la primera ejecución: es la única forma de que R001 se manifieste del lado del equipo antes de que aparezca con datos reales.

**Todo juego tiene un caso que lo consume, y uno no lo tiene todavía.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. `DIR-08` es el que espera al caso que falta —la lectura del atributo en el directorio— cuya especificación está en `### Coverage Gaps`; los otros seis sin construir —`DIR-07`, `ID-05`, `ID-06`, `CSV-01`, `NEWS-01` y `NEWS-50`— tienen caso escrito y les falta el dato.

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
  class "DIR-08 atributo con el nombre\ncrudo del directorio" as D8 <<sin construir>>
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
class "Caso que falta - lectura\ndel atributo, en Coverage Gaps" as TG

D1 --> T2
D2 --> T2
D3 --> T2
D7 --> T2
D8 --> TG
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

note bottom of D8
  El atributo llega con el nombre que trae el
  directorio y no con el nombre del campo de la
  ficha. Es el unico fixture que atraviesa
  CLS-018 y CLS-019, y ningun caso lo consume
  todavia: su caso esta especificado en
  Coverage Gaps y espera TC-NNN.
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
| `DIR-08` | Una entrada cuyo puesto y cuya extensión llegan con el nombre de atributo que trae el directorio, uno de ellos ausente del resultado y el otro presente | El hueco tal como se produce, no como llega ya formado: es el único fixture que atraviesa `CLS-018` y `CLS-019`, el escalón donde R001 se manifiesta | **Ninguno todavía** — el caso está especificado en `### Coverage Gaps` | Directorio de prueba |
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

**Qué distingue `DIR-08` de `DIR-02`, `DIR-03` y `DIR-04`.** Los tres últimos construyen el hueco en el **campo de la ficha**: el sustituto entrega a `CLS-017` un objeto que ya tiene la forma que la proyección espera, y el caso comprueba que se presenta vacío sin ocultar a la persona. `DIR-08` construye el hueco un escalón antes, con el nombre de atributo tal como llega del directorio, de modo que la lectura de `CLS-019` y la traducción de `CLS-018` se ejercen. Un directorio puede pasar `TC-017` con los tres fixtures anteriores y seguir perdiendo personas en producción si el mapa de atributos está mal: por eso el caso que falta y este fixture son la única prueba de esa falla.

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

**Las aristas de `TC-065` son las dos que el grafo no registra.** La fila declara `CON-004` y `NFR-003` y el registro devuelve el caso sin destino. La arista se registra desde esta fila y no se reescribe el destino: el caso ataca los dos requisitos, y son dos porque un token emitido para otro cliente del mismo realm alcanza las cinco rutas auditadas —la procedencia del token es lo que separa un rastro con actor legítimo de uno con actor ajeno—.

**Los casos acuñados en las dos últimas pasadas trazan al requisito que atacan, y cuatro de ellos trazan además a más de un caso de uso porque la falla que persiguen vive en el molde común.** `TC-058` recorre las cuatro rutas auditadas restantes y por eso nombra los cuatro casos de uso que las declaran; `TC-062` nombra los tres del ciclo editorial porque el destacado concurrente cruza publicar, editar y despublicar. Trazar solo al primero dejaría tres rutas sin caso declarado.

**Los casos transversales trazan al requisito que verifican y no a un caso de uso, y eso es deliberado.** TC-053 verifica la mitad del portal de NFR-002; TC-054 las cuatro propiedades que el diseño obliga a implementar (SS-U-15, cuyo origen es CON-019); TC-055 los dos criterios de primer uso y de ejecución sin ayuda. TC-056, TC-057, TC-060 y TC-065 trazan a CON-004, que es la restricción de autenticación de la que derivan la vigencia del token, su procedencia y los dos niveles de permiso. Ninguno es un escenario de un caso de uso, y forzarles un `UC-NNN` de origen inventaría una trazabilidad que no existe.

**Los tres riesgos alcanzados por un caso llevan su arista.** R001 lo ejerce TC-017 con puesto y extensión vacíos construidos en el sustituto; R002 lo ejerce TC-055 con el primer uso sin instrucción previa; R007 lo ejerce TC-047 con las dos marcas de la hora repetida. Ejercer no es retirar: R007 consta retirado por la decisión del Design Model, y el caso queda como su regresión. R003, R004, R005 y R009 no llevan arista `Tests` porque su tratamiento no se ejerce con un caso de este catálogo: R003 es la cola de un gate humano, R004 y R005 se confrontan por configuración del entorno de prueba y no por escenario, y R009 es la falta de validación humana contra los sistemas reales, que `CON-015` sitúa fuera del equipo.

**La arista de R001 no cubre el escalón donde el riesgo se manifiesta.** R001 traza a `TC-017`, que construye el hueco en el campo de la ficha; el atributo ausente o mal nombrado se pierde antes, en la lectura de `CLS-019` y la traducción de `CLS-018`, que ningún caso ejerce. Mientras ese caso no exista, la arista de R001 afirma que el hueco se presenta bien cuando llega formado y no que se detecta cuando no llega. La especificación del caso que falta está en `### Coverage Gaps` y su `TC-NNN` lo asigna el Test Designer.

**Las once rutas de la restricción de sesión no llevan arista propia.** `CON-004` se incluye desde los diez casos de uso, así que su verificación se reparte entre los casos de cada uno; TC-056, TC-057, TC-060 y TC-065 son los cuatro que la verifican **como sujeto** y no de paso, y por eso son los cuatro que trazan.

