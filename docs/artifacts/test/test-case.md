## Document Control
- **Phase:** Elaboración
- **Status:** 69 casos (TC-001 a TC-069). 31 con veredicto Pass, 2 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. `TC-067` y `TC-069` son los dos Fail y las dos juntas que la enumeración no veía: la página frente a su manejador y la vista frente a su hoja de estilo. `TC-066` cubre la lectura del atributo en el directorio y `TC-068` la configuración de los sustitutos frente a los sistemas reales
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna el Test Analyst. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Árbol sobre el que se emite el veredicto:** la rama `feature/E1-R005`, cuyo build informa `success` en la ejecución `47500120425` sobre el commit `d67ee1519b`. El árbol de `main` no contiene el incremento —solo `Portal.Web`, sin módulos de dominio ni proyecto de prueba—, de modo que lo ejecutado es la rama candidata de `PR #1` y no la rama integrada: `iteration/E1` no ha recibido ninguna fusión
- **Cobertura:** los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` tienen caso con arista `Tests`; de las 23 `CON-NNN`, siete llevan arista —las seis con comportamiento observable más `CON-014`— y las dieciséis restantes no son materia de escenario. Ninguna idea de riesgo alto o medio queda sin caso
- **Veredicto de la iteración:** el dominio y el borde de identidad se sostienen, y las dos rutas de escritura que se auditan quedan corregidas con prueba propia. No se sostienen las dos juntas que ninguna lista de requisitos enumera: la página de fichaje contra su manejador —`TC-067`, `Implementation Model#F14`, `Issue #15`— y la vista contra su hoja de estilo —`TC-069`, `Implementation Model#F15`—. Con la primera, `UC-001` y `AC-005` quedan fuera de alcance en el navegador
## Test Scope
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
  class "UC-009 y UC-010\nTC-023 TC-024 TC-025 TC-026\nTC-048 TC-049 TC-050 TC-051 TC-052" as U9
  class "Identidad: origen y procedencia\ndel nivel\nTC-057 TC-060 TC-065" as ID
}

package "Fail - el defecto tiene dueno y tiene clave" {
  class "TC-067 el POST del navegador\nmuere en la antifalsificacion\nImplementation Model#F14, Issue #15" as F2
  class "TC-069 la vista declara una clase\nque la hoja no define\nImplementation Model#F15" as F3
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
class "Requirement NFR-003\nonce casos, entre ellos TC-025 TC-065 y TC-067\nTC-058 disenado" as N3
class "Requirement CON-004\nTC-056 TC-057 TC-060 TC-065\nya sin Fall" as C4
class "Requirement CON-006\nla lectura del atributo es de AD\nTC-066" as C6
class "Requirement CON-019\nel diseno se implementa y sus cuatro\npropiedades se observan - TC-054 y TC-069" as C19

U1 --> A5
F2 --> B2 : la costura sin prueba es la\nmisma capa visual
F3 --> B2 : la hoja que no resuelve es\nla misma capa visual
B5 --> D : el guion de noticias\nes lo unico que falta
ID --> C4
C6 --> U3
C19 --> F3

note right of A5
  No se pierde con el corte, conserva el
  instante del clic, no duplica con la misma
  clave y cesa al agotar los cinco minutos:
  las cuatro propiedades, ejercidas por
  separado y sin red real.
end note

note bottom of U9
  TC-025 entra en Pass: la existencia del
  empleado se resuelve antes de abrir la
  transaccion y las tres colecciones quedan
  vacias. CR #11 ejecutada.
end note

note bottom of F3
  Segunda junta que la lista de ideas no veia,
  y la misma leccion que F2: se comprueba
  comparando dos ficheros, sin navegador, de
  modo que puede correr en la CI como propiedad.
end note

note bottom of C6
  Deja de ser el requisito observable sin caso.
  TC-066 lo ejerce por el escalon donde R001
  se manifiesta, que es la lectura del atributo.
end note
@enduml
```

**Los cinco criterios de aceptación, con el caso que los ejerce.** `AC-001` → `TC-001`, `TC-055` y `TC-067`; `AC-002` → `TC-036`; `AC-003` → `TC-021`; `AC-004` → `TC-055`; `AC-005` → `TC-004` a `TC-008`, `TC-061` y `TC-067`. Tener el caso no es haberlo pasado, y `TC-067` demuestra la diferencia: el caso existe, el criterio apunta a él, y hoy falla.

**Un `TC-NNN` con arista es cobertura declarada, no cobertura ejecutada.** Los 69 casos tienen su arista; 33 tienen veredicto.

**Las seis `CON-NNN` con comportamiento observable tienen caso.** `CON-004` → `TC-056`, `TC-057`, `TC-060` y `TC-065`; `CON-006` → `TC-066`; `CON-012` → `TC-050` y `TC-059`; `CON-019` → `TC-054` y `TC-069`; `CON-021` → `TC-004` y `TC-047`; `CON-022` → `TC-007`.

**`CON-014` lleva arista aunque no declare comportamiento de producto.** Exige que los valores de conexión y los nombres de atributo vivan en configuración y nunca en código, y esa divisoria es observable en el arranque: `TC-068` comprueba que las siete claves del mapa y las cuatro de la identidad son obligatorias y que un valor ausente detiene el arranque nombrando la clave. Es también la mitigación de `R004`.

**Las dieciséis `CON-NNN` restantes no son materia de escenario.** Fijan tecnología, hosting, compatibilidad de navegador, idioma, o una frontera operativa que se verifica por configuración del entorno —`CON-008` la CI, `CON-020` la copia de seguridad, `CON-015` el gate humano—. Ninguna se cuenta como cubierta por un caso ni se reclama como hueco.

### Arquitectura de automatización — arnés, sustitutos y dobles

`tests/Portal.Tests` es un solo proyecto que referencia los siete módulos de dominio, `Portal.News` y `Portal.Web`. Esa referencia es lo que hace observables la cola de reintento y el adaptador LDAP, y es la que `CR #5` hizo falta añadir.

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
  component "Comprobacion de clases vista-hoja\nrecorre .cshtml y portal.css\nsin navegador - TC-069" as T_CSS <<propiedad>>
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

note bottom of T_CSS
  No necesita navegador ni fixture: compara el
  atributo class de cada vista con los selectores
  que la hoja define. Es la comprobacion que
  cierra TC-069 y la que evita que la clase
  huerfana sobreviva en la siguiente vista.
end note

note bottom of C5
  Portal.News esta en el arbol con su servicio
  editorial y ningun fichero de Portal.Tests lo
  ejercita: los dieciseis casos de noticias estan
  Blocked por falta de guion.
end note

note bottom of T_LDAP
  Es el fichero que sostiene TC-066: separar el
  filtro y el mapeo del protocolo es lo que los
  hace observables sin red real.
end note
@enduml
```

**Lo que el arnés alcanza y lo que no.** El almacén en proceso sustituye a PostgreSQL 18 sin violar `CON-003`: los casos verifican el efecto —una fila, no dos— y no el motor. Lo que el arnés **no** alcanza es la capa visual: `Portal.Web` está referenciado para llegar a `ReintentoDeFichaje`, y ningún fichero construye un `PageModel`, abre una vista o toca `localStorage`. Ese es el hueco que bloquea `TC-018`, `TC-019`, `TC-022` y `TC-054`, y la razón por la que `TC-067` no puede pasar por construcción de datos.

**La comprobación vista-hoja es la excepción, y no cruza esa frontera.** `TC-069` no ejecuta la capa visual: lee los ficheros que la componen y compara dos conjuntos de nombres. Por eso puede vivir en `tests/Portal.Tests` sin que el arnés sepa construir una página, y por eso es una **propiedad** y no un caso manual: se cumple para todas las vistas o falla nombrando la que no cumple.

**Los dobles no sustituyen al validador.** El emisor OIDC de prueba emite tokens de verdad y el manejador los valida de verdad; lo único sustituido es la autoridad. Es la frontera que ADR-007 traza, y por eso `TC-057`, `TC-060` y `TC-065` pueden pasar sin ninguna clase que «haga de usuario».

### Lo que esta cobertura hereda del grafo

**Las aristas `Tests` de este documento sostienen el mapeo de cada idea a su caso.** Las 69 filas de `## Traceability` son la lista, y cada fila se comprueba contra el grafo antes de persistirse: una fila que declare un destino que el grafo no registra es una discrepancia y se corrige, no se anota.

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
  DirectorioLdapTests ejerce el escapado del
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

**Las aristas `Realizes` de `UC-NNN` a `COMP-NNN` son del System Analyst y no son mías.** No las toco. Lo que sí hago es decir qué efecto tienen sobre esta prueba: si `COMP-004` deja de realizar `UC-001`, el caso que lo ejercita conserva su arista `Tests` y pierde su punto de observación.

**`TC-067` no depende de ninguna arista del grafo de componentes y depende de una que el grafo no modela: la página y su manejador.** Esa junta no es un `COMP-NNN` ni un `INT-NNN` de los que el Design Model declara entre módulos; es la frontera que Razor Pages traza dentro de `COMP-001`.

**`TC-069` tampoco depende de una arista de componente, y su junta es la de la vista con su hoja.** No hay `INT-NNN` entre un `.cshtml` y `portal.css`: el enlace es un nombre de clase que solo resuelve si la hoja lo define, y nada en el grafo de diseño lo modela. Es la segunda junta que el grafo no alcanza, y por eso las dos aparecieron fallando en la misma iteración.

## Test Case Catalog
**El catálogo tiene 69 casos.** 31 con veredicto Pass, 2 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. Las cuatro cifras cuadran con la tabla de veredictos de `## Test Scope` y con `## Document Control`.

**Qué es un veredicto y qué no.** `Pass` significa que la falla que el caso persigue se observó ausente en una ejecución cuyo método se cita. `Fail` significa que se produjo, y cada uno lleva su issue o su clave de hallazgo. `Blocked` significa que falta la pieza sobre la que observar —y se nombra la pieza y su dueño—; no es un caso aplazado. `Diseñado sin veredicto` significa que el caso existe y nadie lo ha intentado todavía. Un caso no cambia de estado de diseño al fallar: cambia de veredicto.

**Los dos casos que fallan, y su defecto.** `TC-067` — `Implementation Model#F14`, `Issue #15`. `TC-069` — `Implementation Model#F15`.

**Columnas del catálogo.** `Falla que busca` es la razón de existir del caso. `Observa en` es el punto de interfaz o artefacto donde el resultado es visible sin leer el código: `INT-NNN` para una frontera del Design Model, `CSV` para el fichero descargado, `BD` para una fila contada en la base de prueba, `UI` para lo que la página muestra, `Estático` para una comparación entre dos ficheros del árbol que no necesita ejecución.

### Los casos que cambian de veredicto en esta pasada

| Caso | Antes | Ahora | Qué lo decide |
|---|---|---|---|
| `TC-025` | Fail — `Issue #11` | Pass | `CorregirAsync` resuelve la existencia del empleado contra el directorio antes de abrir la unidad de trabajo, y su prueba exige vacías las tres colecciones |
| `TC-060` | Fail — `Issue #10` | Pass | La comparación del nombre de grupo es `Ordinal`, y las variantes de capitalización, espacios y un carácter de más no elevan el nivel |
| `TC-065` | Fail — `Issue #4` | Pass | `ValidateAudience = true` con `ValidAudience` del cliente; `AudienciaDelTokenTests` exige las tres comprobaciones |
| `TC-066` | Sin caso | Pass | `DirectorioLdapTests` ejerce el escapado del filtro, los siete atributos pedidos y el atributo ausente devuelto ausente |
| `TC-067` | Sin caso | Fail | El POST por `fetch` no lleva el testigo antifalsificación y el manejador responde 400 |
| `TC-069` | Sin caso | Fail | La hoja no define el selector que la vista declara |

**`TC-025` pasa porque su evidencia es una ejecución, no una lectura.** `Corregir_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_ni_marca_ni_rastro` exige `EmpleadoNoResueltoException` y comprueba que las tres colecciones quedan vacías: correcciones, acciones auditadas y marcas del período. Un rechazo que dejara escrito el rastro lo pondría en rojo. La comprobación previa vive fuera de la transacción, de modo que el rechazo no deja ni la marca ni el registro.

**`TC-066` es el caso que cierra el último hueco de cobertura declarado.** La lectura del atributo en el directorio —`CLS-018`, `CLS-019` y `CLS-020`— es el escalón donde `R001` se manifiesta, y `TC-017` no lo tocaba porque construía el hueco en el campo de la ficha y no en la traducción del nombre de atributo.

| Caso | Falla que busca | Precondición y dato | Resultado esperado | Observa en | Veredicto |
|---|---|---|---|---|---|
| `TC-025` | Una corrección de RRHH se acepta para un identificador que no resuelve en el directorio, y deja un rastro de un acto sobre nadie | Sesión de nivel RRHH; directorio sustituto sin el identificador | La operación se rechaza antes de abrir la transacción y no escribe ni la marca ni el registro de corrección | `BD`, contando las tres colecciones | Pass |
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
  Implementation Model#F14, Issue #15.
end note
@enduml
```

**Por qué `TC-067` no lo ejercía ningún caso, y qué lo distingue de los que sí pasan.** `ReintentoDeFichajeTests` ejerce `IEnviadorDeFichaje` con un enviador que corta: comprueba la cola con un enviador inyectado y nunca atraviesa el manejador. La costura que se probaba no es la que existe en producción, y por eso la suite estaba en verde mientras el fichaje desde el navegador no llegaba al servidor. `TC-067` es el caso que cierra esa distancia, y su rama A queda como la prueba que debe pasar cuando el testigo viaje.

**`TC-068` verifica la única diferencia declarada entre sustituto y sistema real, y su evidencia no es una ejecución.** `R004` describe que los sustitutos pueden divergir de los sistemas reales en el nombre de los atributos y en la forma de los claims; la mitigación es que esos valores viven en configuración y nunca en código. El caso comprueba que las siete claves del mapa de atributos y las cuatro de la identidad son obligatorias y que un valor ausente detiene el arranque nombrando la clave, de modo que un despliegue con la configuración real sustituye los valores y no el código. Su veredicto es Pass con la misma salvedad que `TC-050`: la evidencia es de contrato y de validador de arranque, no de ejecución, y se declara como tal en vez de contarse entre los Pass ejecutados.

### Los casos acuñados en esta pasada

| Caso | Falla que persigue | Estado | Qué lo decide |
|---|---|---|---|
| `TC-069` | Una vista declara una clase que la hoja de estilo no define, y el control pierde la propiedad que esa regla lleva | Fail — `Implementation Model#F15` | `Correccion.cshtml` declara `class="boton-primario"` y `portal.css` define `.btn`, `.btn-primary`, `.btn-ghost`, `.btn-in` y `.btn-out`: ningún selector resuelve |

**`TC-069` es la segunda junta que la enumeración no veía, y su forma es la misma que la de `TC-067`.** La lista de ideas se cerraba sobre requisitos; una clase huérfana en una vista no es un requisito sino la junta entre la vista y su hoja. El defecto no produce ningún error: el botón se dibuja, con el estilo nativo del navegador, sin el `min-height: 40px` ni el color de marca que `SS-U-15` y `CON-019` fijan para esa regla. Es exactamente la clase de defecto que sobrevive a una suite verde y a una revisión que mira el código y no el par vista-hoja.

| Caso | Falla que busca | Precondición y dato | Resultado esperado | Observa en | Veredicto |
|---|---|---|---|---|---|
| `TC-069` | Una clase que la vista declara y que ningún selector de la hoja resuelve: el control cae en el estilo nativo y pierde la propiedad que la regla lleva | Las vistas `.cshtml` del portal y `wwwroot/css/portal.css` tal como están en el árbol | Todo valor de clase que una vista declara resuelve a un selector, o consta declarado inerte con su razón | Estático, comparando la hoja con las vistas | Fail |

## Test Data
Los juegos de datos se construyen en los sustitutos y nunca contra los sistemas reales (`CON-014`). El directorio de prueba lleva los huecos desde la primera ejecución: es la única forma de que R001 se manifieste del lado del equipo antes de que aparezca con datos reales.

**Todo juego tiene un caso que lo consume.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. `DIR-08` lo consume `TC-066`. Quedan cuatro sin construir —`DIR-07`, `CSV-01`, `NEWS-01` y `NEWS-50`— y los cuatro tienen caso escrito. **Dos casos no consumen ningún juego y se declara: `TC-069` compara dos ficheros del árbol y `TC-068` lee el validador de arranque.** Un juego de datos para cualquiera de los dos sería un juego inventado.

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
class "TC-069 par vista-hoja\nningun juego" as T8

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
  comparacion Ordinal las rechaza.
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

note bottom of T8
  Su dato son dos ficheros del arbol, que ya
  existen. Construir un fixture aqui seria
  inventar un dato que el caso no usa.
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
| `ID-07` | Token válido, firmado por el emisor de prueba, dentro de su vigencia y emitido con la **audiencia de otro cliente** del mismo realm, con el claim del grupo de RRHH dentro | El token es legítimo en todo salvo en para quién fue emitido. Demuestra si la procedencia se comprueba, que es lo que ningún otro fixture puede ver | TC-065 | Emisor OIDC de prueba |
| `CLK-01` | Reloj del cliente adelantado 12 minutos | La magnitud del desvío tiene que ser un hecho conocido, no una hipótesis. La marca debe llevar la hora del cliente desviada, no la del servidor | TC-004, TC-006 | Configuración del navegador de prueba |
| `NET-01`, `NET-02`, `NET-03` | Corte de 4 min dentro de la ventana; corte de 6 min que agota el techo; tres cortes de 40 s | Las dos orillas de CON-022 y la cola del reintento, no solo su primera iteración | TC-005, TC-006, TC-007, TC-008, TC-053, TC-061, TC-064 | Control de red del entorno de prueba |
| `CAL-01` | Un mes natural completo: 22 días y 44 marcas, con marcas a las 00:00 del primer día y a las 23:59:59 del último | Los dos bordes del mes natural de `SS-R-07`. Un caso que solo mire un día del medio no prueba la ventana | TC-012, TC-024, TC-027, TC-044, TC-063 | Base de prueba |
| `CAL-02` | Un mes sin ninguna marca | `SS-R-10` y la postcondición de UC-008: el mes vacío es un resultado válido, no un error | TC-045 | Base de prueba |
| `CAL-03` | Dos marcas con la misma hora local en la noche del 25 de octubre de 2026 y distinto instante absoluto | R007: el informe escribe en hora local y la hora repetida existe dos veces al año | TC-047 | Base de prueba |
| `CAL-04` | Una marca en el último segundo del último día del mes | El borde superior de la ventana: `23:59:59` incluye, `00:00:00` del día siguiente no | TC-044 | Base de prueba |
| `NEWS-01` | Una noticia en borrador con su estado previo registrado, y una categoría ya asignada a `DIR-01` | El estado previo contra el que se contrasta qué quedó intacto: sin él no se distingue «la acción se revirtió» de «la acción nunca ocurrió» | TC-058, TC-062 | Base de prueba |
| `NEWS-50` | 50 noticias publicadas en las cuatro categorías, con fechas no monótonas respecto al orden de inserción | El tamaño con el que se mide la carga de la pantalla de noticias. Es el valor marcado `[ASSUMPTION — requires validation]` porque nada en el alcance declara cuántas noticias hay | TC-003, TC-028, TC-029, TC-030, TC-064 | Base de prueba |
| `CSV-01` | Una noticia cuyo título empieza por `=`, un motivo de corrección que empieza por `+`, y sendos campos que empiezan por `-` y por `@` | El primer carácter que una hoja de cálculo interpreta como fórmula: el consumidor declarado del informe es una hoja de cálculo (SS-I-04) | TC-063 | Base de prueba |

**Qué distingue `DIR-08` de `DIR-02`, `DIR-03` y `DIR-04`.** Los tres últimos construyen el hueco en el **campo de la ficha**: el sustituto entrega a `CLS-017` un objeto que ya tiene la forma que la proyección espera, y el caso comprueba que se presenta vacío sin ocultar a la persona. `DIR-08` construye el hueco un escalón antes, con el nombre de atributo tal como llega del directorio, de modo que la lectura de `CLS-019` y la traducción de `CLS-018` se ejercen. Un directorio puede pasar `TC-017` con los tres fixtures anteriores y seguir perdiendo personas en producción si el mapa de atributos está mal.

**Por qué `ID-04`, `ID-05`, `ID-06` e `ID-07` son cuatro y no uno.** Cada uno ejerce una defensa distinta del mismo canal. `ID-04` comprueba que un valor que no es ninguno de los dos declarados no escala; `ID-05` e `ID-06` que un valor que **sí se parece** tampoco —por capitalización, por espacios y por subcadena, que son tres formas de parecerse que una sola corrección no cubre—; `ID-07` que un token legítimo emitido para otro cliente se rechaza, que es una propiedad del validador y no de la comparación de grupos.

**Falta el arnés que ejerce la costura del navegador, y su ausencia es la razón por la que `TC-067` falla.** Los juegos de la tabla de arriba son datos; `TC-067` no necesita un dato nuevo sino un **guion**: la página de fichaje servida por su manejador real. Ningún fixture lo sustituye, y por eso el caso no puede pasar por construcción de datos. La pieza que falta es una prueba que arranque el manejador con y sin el testigo antifalsificación, su dueño es el Implementer, y su condición de cierre está en `Issue #15`.

**`TC-069` no necesita fixture y su ausencia de dato es deliberada.** Su entrada son los ficheros que ya están en el árbol —las vistas `.cshtml` y `wwwroot/css/portal.css`— y lo que comprueba es una propiedad entre ellos: que todo valor de clase que una vista declara resuelve a un selector o consta declarado inerte con su razón. Construir un juego de datos para él sería inventar un dato que el caso no consume; lo que necesita es la comprobación en la CI, y esa comprobación es la acción que cierra `Implementation Model#F15`.

**Ningún dato de prueba es una copia de dato real.** El portal no guarda copia del dato del empleado (`CON-012`) y la prueba tampoco: los fixtures se escriben a mano para los sustitutos y no se extraen del AD real, que además el equipo no opera. Tampoco hay fixture de un AD real ni de un Keycloak real: `CON-014` prohíbe trabajar contra los sistemas reales y `CON-015` sitúa esa validación fuera del equipo.

**Los datos se reinician entre casos.** Cada caso corre sobre una transacción que se revierte o sobre un esquema reconstruido: un contador de filas que arrastra la ejecución anterior convierte TC-005 y TC-009 en casos que pasan por la razón equivocada. `TC-025` se sostiene precisamente en eso: su criterio es que las tres colecciones queden vacías después del rechazo, y un esquema sucio lo pondría en rojo.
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
| TC-065 | CON-004 | Tests | — |
| TC-066 | CON-006, CON-012, R001 | Tests | — |
| TC-067 | UC-001, AC-001, AC-005 | Tests | — |
| TC-068 | CON-014, R004 | Tests | — |
| TC-069 | CON-019 | Tests | — |

**Los cinco criterios de aceptación llevan arista a un caso, y dos la llevan doble.** `AC-001` traza a `TC-001`, que ejecuta la secuencia completa de fichar en el dominio, y a `TC-055`, que ejecuta la misma secuencia sin formación previa con un observador que no interviene; `TC-067` se suma porque el criterio no se cumple si el fichaje no llega al servidor desde el navegador. `AC-005` traza a `TC-004` a `TC-008`, a `TC-061` y a `TC-067`: las cuatro propiedades del corte de red no dicen nada si el camino que las transporta responde 400. `AC-002` → `TC-036`, `AC-003` → `TC-021`, `AC-004` → `TC-055`.

**Cada fila de esta tabla es una arista registrada, y se comprueba contra el grafo antes de persistirse.** Las filas de `TC-025` y `TC-065` se reducen a la arista que el grafo sostiene —`UC-009` y `CON-004` respectivamente—: la tabla declaraba además `NFR-003` en las dos y el grafo no las tenía, de modo que la fila y la arista discreparecían. Lo que las dos verifican se declara en su caso y en el bloque de abajo, no en una arista que nadie registró.

**`TC-069` traza a `CON-019` y no a un `UC-NNN`, y la elección es deliberada.** El caso verifica que la capa visual implementa el diseño obligatorio: que un control que el diseño define con un mínimo de 40 px y color de marca no caiga en el estilo nativo del navegador. Ese requisito es `CON-019` y su lectura concreta es `SS-U-15`, igual que `TC-054`. No es un escenario de ningún caso de uso, y forzarle un `UC-NNN` de origen inventaría una trazabilidad que no existe.

**`CON-006` deja de ser el requisito observable sin caso.** `TC-066` lo traza junto a `CON-012` y a `R001`, y con esa arista la cobertura de las seis `CON-NNN` con comportamiento observable queda completa. La arista de `R001` se reparte en dos escalones: `TC-017` construye el hueco en el campo de la ficha y `TC-066` lo construye en la lectura del atributo, que es donde R001 se manifiesta. La fila de `TC-017` se conserva porque sigue siendo cierta para su escalón.

**Los casos transversales trazan al requisito que verifican y no a un caso de uso, y eso es deliberado.** TC-053 verifica la mitad del portal de NFR-002; TC-054 las cuatro propiedades que el diseño obliga a implementar; TC-055 los dos criterios de primer uso y de ejecución sin ayuda; TC-068 la separación entre configuración y código que R004 exige; TC-069 el par vista-hoja que CON-019 obliga a implementar. TC-056, TC-057, TC-060 y TC-065 trazan a CON-004, que es la restricción de autenticación de la que derivan la vigencia del token, su procedencia y los dos niveles de permiso. Ninguno es un escenario de un caso de uso.

**Los casos acuñados en pasadas anteriores trazan al requisito que atacan, y cuatro de ellos trazan además a más de un caso de uso porque la falla que persiguen vive en el molde común.** `TC-058` recorre las cuatro rutas auditadas restantes y por eso nombra los cuatro casos de uso que las declaran; `TC-062` nombra los tres del ciclo editorial porque el destacado concurrente cruza publicar, editar y despublicar. Trazar solo al primero dejaría tres rutas sin caso declarado.

**Los riesgos alcanzados por un caso llevan su arista.** R001 → `TC-017` y `TC-066`; R002 → `TC-055`; R004 → `TC-068`; R007 → `TC-047`. Ejercer no es retirar: R007 consta retirado por la decisión del Design Model y el caso queda como su regresión. R003, R005, R009, R010, R011, R012 y R013 no llevan arista `Tests`: R003 es la cola de un gate humano, R005 se confronta con el fixture `CLK-01` bajo `TC-004` y `TC-006` —que ya llevan su arista por `CON-021`—, y las cinco restantes describen el estado de la prueba, del plan o de la lectura cruzada y no un comportamiento del producto.

**Las aristas `Realizes` de `UC-NNN` a `COMP-NNN` son del System Analyst y no son mías.** No las toco. Lo que sí digo es su efecto sobre esta prueba: si `COMP-004` deja de realizar `UC-001`, el caso que lo ejercita conserva su arista `Tests` y pierde su punto de observación. Mientras la marca de sospecha siga en pie sobre `INT-002`, cada veredicto de esta sección se lee contra el contrato y el almacén y no contra la arista del componente.

### Estado de registro de las aristas

De las 69 filas de la tabla de arriba, 67 devuelven su arista cuando se consulta el `TC-NNN` en el grafo. **Dos no la devuelven y se dejan a la vista en vez de darse por registradas.**

| Fila | Arista declarada | Estado en el grafo | Qué se lee en su lugar |
|---|---|---|---|
| `TC-069` | `CON-019` | No registrada: el caso se acuña en esta pasada y su arista consta declarada aquí y no en el grafo | Su veredicto no depende de la arista: se sostiene en el par `Correccion.cshtml` / `portal.css` leído en `feature/E1-R005`, y su punto de observación es esa comparación |
| `TC-065` | `CON-004` | No registrada, aunque `TC-056`, `TC-057` y `TC-060` sí devuelven la suya al mismo `CON-004` | Lo que verifica se sostiene en `AudienciaDelTokenTests`, que lee las opciones que el manejador recibe y exige las tres comprobaciones |

**Una fila que declare un destino que el grafo no registra es una discrepancia declarada, no una cobertura.** Las dos se nombran para que un verificador no las cuente como arista registrada: la cobertura de `CON-019` la sostiene además `TC-054`, y la de `CON-004` la sostienen tres casos con arista registrada. Ninguna observación de esta sección depende de las dos filas pendientes.

