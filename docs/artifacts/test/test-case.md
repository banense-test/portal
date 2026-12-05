## Document Control
- **Phase:** Elaboración
- **Status:** 68 casos (TC-001 a TC-068). 31 con veredicto Pass, 1 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. `TC-025` pasa a Pass en esta pasada porque `CR #11` se ejecutó y su prueba exige vacías las tres colecciones; `TC-067` es el único Fail y su defecto no tenía issue hasta esta pasada. `TC-066` cubre la lectura del atributo en el directorio y `TC-068` la configuración de los sustitutos frente a los sistemas reales
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna el Test Designer. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Árbol sobre el que se emite el veredicto:** la rama `feature/E1-R005`, cuyo build informa `success` en la ejecución `47500120425` sobre el commit `d67ee1519b`. El árbol de `main` no contiene el incremento —solo `Portal.Web`, sin módulos de dominio ni proyecto de prueba—, de modo que lo ejecutado es la rama candidata de `PR #1` y no la rama integrada: `iteration/E1` no ha recibido ninguna fusión
- **Cobertura:** los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` tienen caso con arista `Tests`; de las 23 `CON-NNN`, siete llevan arista —las seis con comportamiento observable más `CON-014`— y las dieciséis restantes no son materia de escenario. Ninguna idea de riesgo alto o medio queda sin caso
- **Veredicto de la iteración:** el dominio y el borde de identidad se sostienen, y las dos rutas de escritura que se auditan quedan corregidas con prueba propia. No se sostiene la costura entre la página de fichaje y su manejador —`TC-067`, `Implementation Model#F14`, `Issue #15`—, y con ella `UC-001` y `AC-005` quedan fuera de alcance en el navegador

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

package "Fail - el defecto tiene dueno y tiene issue" {
  class "TC-067 el POST del navegador\nmuere en la antifalsificacion\nImplementation Model#F14, Issue #15" as F2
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

note bottom of U9
  TC-025 entra en Pass: la existencia del
  empleado se resuelve antes de abrir la
  transaccion y las tres colecciones quedan
  vacias. CR #11 ejecutada.
end note

note bottom of F2
  Es el unico Fail del catalogo y el unico
  defecto que no tenia issue: se registro en
  esta pasada con la etiqueta canonica.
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

**Las seis `CON-NNN` con comportamiento observable tienen caso.** `CON-004` → `TC-056`, `TC-057`, `TC-060` y `TC-065`; `CON-006` → `TC-066`; `CON-012` → `TC-050` y `TC-059`; `CON-019` → `TC-054`; `CON-021` → `TC-004` y `TC-047`; `CON-022` → `TC-007`.

**`CON-014` lleva arista aunque no declare comportamiento de producto.** Exige que los valores de conexión y los nombres de atributo vivan en configuración y nunca en código, y esa divisoria es observable en el arranque: `TC-068` comprueba que las siete claves del mapa y las cuatro de la identidad son obligatorias y que un valor ausente detiene el arranque nombrando la clave. Es también la mitigación de `R004`.

**Las dieciséis `CON-NNN` restantes no son materia de escenario.** Fijan tecnología, hosting, compatibilidad de navegador, idioma, o una frontera operativa que se verifica por configuración del entorno —`CON-008` la CI, `CON-020` la copia de seguridad, `CON-015` el gate humano—. Ninguna se cuenta como cubierta por un caso ni se reclama como hueco.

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

package "Casos que las demuestran, y su veredicto hoy" {
  class "TC-005 mismo POST repetido,\nuna sola marca - Pass" as C1
  class "TC-004 reloj desviado,\nsello del clic conservado - Pass" as C2
  class "TC-007 corte de mas de 5 min,\nninguna marca inventada - Pass" as C3
  class "TC-016 AD sin respuesta contra\nTC-018 sin coincidencias" as C4
  class "TC-009 el fichaje no escribe rastro\ncontra TC-027 la categoria si" as C5
  class "TC-065 token valido de OTRO\ncliente del realm - Pass" as C6
  class "TC-060 claim que se parece\nal de RRHH - Pass" as C7
  class "TC-066 atributo ausente devuelto\nvacio y la persona no se pierde - Pass" as C8
  class "TC-067 el POST contra su manejador\nreal - Fail, Issue #15" as C9
}

package "Y las que si se ven, pero se confirman por error" {
  class "TC-023 rastro que falla sin\nrevertir la marca - Pass" as D1
  class "TC-047 dos marcas de la hora\nrepetida de octubre - Pass" as D2
  class "TC-019 nada cacheado en el cliente\nBlocked" as D3
  class "TC-026 operacion de RRHH desde\nnivel de empleado - Pass" as D4
  class "TC-058 atomicidad en las\ncuatro rutas restantes - Disenado" as D5
  class "TC-025 correccion sobre quien\nno existe en AD - Pass desde\nque CR #11 se ejecuto" as D6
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
  ValidateAudience es true con el client id del cliente
  y AudienciaDelTokenTests exige las tres comprobaciones.
end note

note bottom of C8
  El atributo entra por INT-011 con el nombre crudo,
  que es el escalon donde R001 se manifiesta.
end note

note bottom of D6
  La comprobacion de existencia ocurre antes de abrir
  la unidad de trabajo y la prueba exige vacias las tres
  colecciones. Sigue siendo una falla que no se ve en
  pantalla, y por eso el caso conserva su sitio como
  regresion aunque hoy pase.
end note
@enduml
```

**Cuatro de las nueve se confirman por error y son las que más cuesta ver.** `TC-026` y `TC-051` pasan comprobando que el dominio rechaza un nivel de empleado inyectado por la prueba: verifican que el guardián funciona, no que el nivel se haya obtenido legítimamente — eso lo miran `TC-057`, `TC-060` y `TC-065`. `TC-025` pasaba por error mientras escribía un rastro sobre una persona inexistente; desde que `CR #11` se ejecutó, el rechazo ocurre antes de la transacción y el caso comprueba las tres colecciones vacías. `TC-067` es el cuarto y el único que sigue fallando: la pantalla del empleado se ve igual antes y después del 400, y solo el código HTTP y el recuento de marcas lo distinguen.

**La novena falla silenciosa la descubrió un defecto observado, no una lista de ideas.** La cobertura se enumeraba por rama de caso de uso y por regla de la especificación; una costura entre dos capas no es ninguna de las dos cosas, de modo que quedó fuera de la enumeración y la suite pudo estar en verde con el defecto dentro. El criterio de enumeración está abajo, corregido.

## Test Case Catalog
Cada caso lleva su precondición, su dato, el resultado esperado con su criterio de paso y de fallo, y el punto de interfaz sobre el que se observa.

**El catálogo tiene 68 casos.** 31 con veredicto Pass, 1 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. Las cuatro cifras cuadran con la tabla de veredictos de `## Test Scope` y con `## Document Control`.

**Qué es un veredicto y qué no.** `Pass` significa que la falla que el caso persigue se observó ausente en una ejecución cuyo método se cita. `Fail` significa que se produjo, y cada uno lleva su issue. `Blocked` significa que falta la pieza sobre la que observar —y se nombra la pieza y su dueño—; no es un caso aplazado. `Diseñado sin veredicto` significa que el caso existe y nadie lo ha intentado todavía. Un caso no cambia de estado de diseño al fallar: cambia de veredicto.

**El caso que falla, y su defecto.** `TC-067` — `Implementation Model#F14`, `Issue #15`.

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

### Los casos que cambian de veredicto en esta pasada

| Caso | Antes | Ahora | Qué lo decide |
|---|---|---|---|
| `TC-025` | Fail — `Issue #11` | Pass | `CorregirAsync` resuelve la existencia del empleado contra el directorio antes de abrir la unidad de trabajo, y su prueba exige vacías las tres colecciones |
| `TC-060` | Fail — `Issue #10` | Pass | La comparación del nombre de grupo es `Ordinal`, y las variantes de capitalización, espacios y un carácter de más no elevan el nivel |
| `TC-065` | Fail — `Issue #4` | Pass | `ValidateAudience = true` con `ValidAudience` del cliente; `AudienciaDelTokenTests` exige las tres comprobaciones |
| `TC-066` | Sin caso | Pass | `DirectorioLdapTests` ejerce el escapado del filtro, los siete atributos pedidos y el atributo ausente devuelto ausente |
| `TC-067` | Sin caso | Fail | El POST por `fetch` no lleva el testigo antifalsificación y el manejador responde 400 |

**`TC-025` es el cambio de esta pasada y su evidencia es una ejecución, no una lectura.** `Corregir_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_ni_marca_ni_rastro` exige `EmpleadoNoResueltoException` y comprueba que las tres colecciones quedan vacías: correcciones, acciones auditadas y marcas del período. Un rechazo que dejara escrito el rastro lo pondría en rojo. La comprobación previa vive fuera de la transacción, de modo que el rechazo no deja ni la marca ni el registro.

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

