## Document Control
- **Phase:** Elaboración
- **Status:** 69 casos (TC-001 a TC-069). 31 con veredicto Pass, 2 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. `TC-067` y `TC-069` son los dos Fail y las dos juntas que la enumeración no veía: la página frente a su manejador y la vista frente a su hoja de estilo. `TC-066` cubre la lectura del atributo en el directorio y `TC-068` la configuración de los sustitutos frente a los sistemas reales
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna el Test Analyst. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Árbol sobre el que se emite el veredicto:** la rama `feature/E1-R005`, cuyo build informa `success` en la ejecución `47500120425` sobre el commit `d67ee1519b`. El árbol de `main` no contiene el incremento —solo `Portal.Web`, sin módulos de dominio ni proyecto de prueba—, de modo que lo ejecutado es la rama candidata de `PR #1` y no la rama integrada: `iteration/E1` no ha recibido ninguna fusión
- **Cobertura:** los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` tienen caso con arista `Tests`; de las 23 `CON-NNN`, siete llevan arista —las seis con comportamiento observable más `CON-014`— y las dieciséis restantes no son materia de escenario. Ninguna idea de riesgo alto o medio queda sin caso
- **Veredicto de la iteración:** el dominio y el borde de identidad se sostienen, y las dos rutas de escritura que se auditan quedan corregidas con prueba propia. No se sostienen las dos juntas que ninguna lista de requisitos enumera: la página de fichaje contra su manejador —`TC-067`, `Implementation Model#F14`, `Issue #15`— y la vista contra su hoja de estilo —`TC-069`, `Implementation Model#F15`—. Con la primera, `UC-001` y `AC-005` quedan fuera de alcance en el navegador
## Test Scope
[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El alcance de prueba de la iteración lo fija el Iteration Plan (ítems 15 a 17) y el resultado lo informa el Test Evaluation Summary, que es CORE]

### Qué verifica este catálogo, y qué no

**Verifica** que cada rama del diagrama de actividad de los diez casos de uso tiene al menos un caso, incluidos los desenlaces que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada—. Cada caso enuncia la falla plausible que intenta demostrar: el catálogo es adversarial por construcción.

**No verifica** el producto terminado. De los cinco criterios de aceptación, ninguno se ha ejercido por completo. El veredicto del criterio es del Test Evaluation Summary.

**No declara cobertura ejecutada.** De los 69 casos, 33 tienen veredicto —31 Pass y 2 Fail— y los otros 36 están Blocked o diseñados. La tasa sobre los 33 ejecutados —31 de 33— dice cuántas de las fallas que el catálogo persigue se observaron ausentes en los casos que se pudieron correr, y nada sobre el producto. Dos de esos treinta y uno Pass se sostienen en contrato y no en escenario, y se declaran.

**No fija umbrales nuevos.** Los cuatro umbrales que usa —3 s de carga, 1 s de fichar, 10 s de localizar el dato y el techo de 5 minutos— son los que declaran NFR-001, AC-003 y CON-022.

**No confunde una suite verde con un canal cerrado.** `TC-067` atraviesa la costura entre la página de fichaje y su manejador, que ningún otro caso toca: la suite está en verde porque prueba un enviador inyectado y no el que existe en producción. Cuatro fixtures siguen sin construir —`DIR-07`, `CSV-01`, `NEWS-01` y `NEWS-50` tienen caso escrito y esperan su dato—; `DIR-08` ya está construido y lo consume `TC-066`.

**No cuenta como cubierta una idea cuyo caso no existe, ni una costura que ninguna idea enumeraba.** La cobertura se enumeraba por rama de caso de uso y por regla de la especificación, de modo que una costura entre dos capas no aparecía en ninguna de las dos listas. Las fuentes de enumeración están abajo.

### Coverage Gaps

**Ninguno. Las once ideas de riesgo alto o medio que esta sección enumera tienen caso con arista `Tests`.**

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
| La lectura del atributo en el directorio: del nombre de atributo de AD al campo de la ficha | `TC-066` | CON-006, CON-012, R001 | Alto | Pass |
| Un POST reconstruido por script contra un formulario protegido por antifalsificación | `TC-067` | UC-001, AC-001, AC-005, CON-022 | Alto | Fail — `Implementation Model#F14`, `Issue #15` |
| Una clase que la vista declara y que la hoja de estilo no define | `TC-069` | CON-019, SS-U-15 | Medio | Fail — `Implementation Model#F15` |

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

**`TC-067` — la costura del navegador, y por qué ninguna lista de ideas la contenía.**

| Elemento del caso | Contenido |
|---|---|
| Precondición | Página de fichaje servida por su manejador real; sesión de empleado |
| Rama A | El cuerpo del POST lleva el testigo antifalsificación: 200 y una sola marca creada |
| Rama B | El cuerpo sin el testigo: 400 y ninguna marca; la cola reintenta el mismo 400 hasta agotar los cinco minutos |
| Criterio de fallo | El manejador responde 400, o la pantalla muestra el mensaje de `CON-022` para un fichaje que el servidor nunca miró |
| Punto de observación | `UI` y `BD`, contando marcas |
| Dueño del defecto | `Implementation Model#F14` · `Issue #15` |

**`TC-069` — la clase que la vista declara y que ningún selector de la hoja resuelve.**

| Elemento del caso | Contenido |
|---|---|
| Precondición | Las vistas `.cshtml` del portal y `wwwroot/css/portal.css`, tal como están en el árbol |
| Entrada | Cada valor del atributo `class` de cada vista, resuelto contra los selectores que la hoja define |
| Resultado esperado | Todo valor de clase que una vista declara resuelve a un selector, o consta declarado inerte con su razón |
| Criterio de paso | Ninguna vista declara una clase sin selector y sin declaración de inercia |
| Criterio de fallo | Una vista declara una clase que la hoja no define: el control cae en el estilo nativo del navegador y pierde la propiedad que `SS-U-15` fija para esa regla |
| Punto de observación | La hoja de estilo y las vistas, comparadas estáticamente — sin navegador, de modo que corre en la CI como propiedad |
| Dueño del defecto | `Implementation Model#F15` |

```plantuml
@startuml
title TC-069 - la clase que una vista referencia y el selector que la hoja define

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Recorrer cada vista .cshtml del portal;
:Extraer cada valor del atributo class;
split
  :Resolver el valor contra los selectores\nde wwwroot/css/portal.css;
  if (el selector existe?) then (si)
    :La vista hereda la regla\nde la hoja;
  else (no)
    :El control cae en el estilo nativo\ndel navegador;
    note right
      [OBSERVADO] Correccion.cshtml declara
      class="boton-primario" y la hoja define
      .btn, .btn-primary, .btn-ghost, .btn-in
      y .btn-out. Ningun selector resuelve.
      Implementation Model#F15.
    end note
    :La propiedad SS-U-15 que la regla\nlleva se pierde en esa vista;
    :Fail del caso, con la vista nombrada;
  endif
split again
  :Declarar inerte la clase que no tiene\nselector, con su razon;
  note left
    Una clase inerte declarada con su razon
    no es defecto. Una que nadie declaro es
    la que se pierde en silencio.
  end note
end split
:Registrar el resultado por vista, no por portal;
stop
@enduml
```

**`TC-067` y `TC-069` son la misma falla de enumeración sobre dos juntas distintas.** Las dos ideas faltaban porque la lista se cerraba sobre requisitos y ninguna de las dos es un requisito: una es la junta entre una página y su manejador dentro de `COMP-001`, la otra la junta entre una vista y su hoja de estilo. Las dos se pierden en silencio —el portal se ve funcionar— y las dos se comprueban sin navegador.

**Lo que un caso no arregla.** De las once, tres dependen de un guion sobre la capa visual —`TC-061`, `TC-063` y `TC-064`— y dos de la ruta de noticias sin guion —`TC-058` y `TC-062`. Acuñar el caso cierra el hueco de cobertura, no el de ejecución.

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

El criterio de este catálogo es que un caso de prueba se diseña contra una falla concreta, no contra la confirmación de que el camino feliz funciona. Diez de las de abajo son silenciosas: el sistema parece correcto en todas y el defecto solo aparece contando filas, comparando dos instantes, leyendo la configuración del validador, leyendo dos pantallas juntas, mirando el código HTTP que devuelve el manejador o resolviendo el atributo `class` de una vista contra su hoja.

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
  class "El boton se dibuja con el estilo\nnativo: ninguna pantalla falla,\nla regla de la hoja no llega" as S10 <<silencio>>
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
  class "TC-069 la clase de la vista resuelta\ncontra la hoja - Fail, F15" as C10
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
S10 --> C10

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

note bottom of C10
  La falla no produce ningun error: el control se dibuja.
  Se ve comparando el atributo class de cada vista con
  los selectores de la hoja, y no mirando la pantalla.
end note
@enduml
```

**Cuatro de las nueve primeras se confirman por error y son las que más cuesta ver.** `TC-026` y `TC-051` pasan comprobando que el dominio rechaza un nivel de empleado inyectado por la prueba: verifican que el guardián funciona, no que el nivel se haya obtenido legítimamente — eso lo miran `TC-057`, `TC-060` y `TC-065`. `TC-025` pasaba por error mientras escribía un rastro sobre una persona inexistente; desde que `CR #11` se ejecutó, el rechazo ocurre antes de la transacción y el caso comprueba las tres colecciones vacías. `TC-067` es el cuarto y sigue fallando.

**`TC-069` no es «una de las que se ven»: es la que ninguna mirada ve.** El botón de la corrección se dibuja, responde a los clics y ejecuta la acción correcta; lo único que pierde es la regla de la hoja que le daba el mínimo de 40 px y el color de marca. Un revisor que abre la página ve un botón, y solo el par vista-hoja revela que el estilo es el nativo del navegador. Por eso su punto de observación es estático y no `UI`.

### Rango de riesgo de cada grupo de ideas

Diecinueve grupos, ordenados por exposición descendente y sin saltos de orden. La columna «Aterriza en» nombra el `TC-NNN` que ejerce el requisito de destino.

| Rango | Grupo de ideas | P | I | Exp. | Aterriza en | Falla silenciosa que persigue |
|---|---|---|---|---|---|---|
| 1 | El nivel de permiso se obtiene de una fuente que el cliente controla, o de un token que no es de este cliente | 5 | 5 | 25 | TC-057, TC-060, TC-065 | Un valor escrito en la petición, un grupo que se le parece o un token ajeno resuelven hacia «RRHH»: ninguna pantalla lo delata |
| 2 | Las cuatro propiedades de AC-005 con la red caída | 4 | 5 | 20 | TC-004 a TC-008, TC-061 | La marca duplicada, la hora de reconexión y el hueco por techo agotado no se ven en pantalla |
| 2 | Un formulario protegido por antifalsificación rechaza el POST que el cliente reconstruye | 4 | 5 | 20 | **TC-067** | El servidor responde 400 y el cliente lo interpreta como corte de red: el empleado lee el mensaje de CON-022 para un fichaje que nunca llegó a mirarse |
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
| 14 | La vista declara una clase que la hoja no define, y la propiedad que esa regla lleva se pierde | 3 | 2 | 6 | **TC-069** | El control cae en el estilo nativo del navegador: el portal funciona y pierde el mínimo de 40 px o el color de marca que CON-019 y SS-U-15 exigen, y no hay error que lo delate |
| 15 | La validación rechaza lo vacío y no inventa límites | 3 | 2 | 6 | TC-035, TC-039 | Un límite de longitud que nadie declaró rechaza el comunicado largo de RRHH |
| 16 | La categoría admite vacío y no es un permiso | 2 | 3 | 6 | TC-049, TC-050, TC-051 | Una regla que lea la categoría para decidir algo pasa todos los demás casos |
| 17 | La capa visual implementa el diseño y sus cuatro propiedades | 3 | 2 | 6 | TC-054, TC-069 | El portal funciona y no se reconoce el diseño obligatorio |
| 18 | Un mes sin marcas es un resultado y no un error | 2 | 2 | 4 | TC-045 | Un CSV sin filas se rinde como fallo de la exportación |

**El grupo 1 no baja de rango por tener las tres defensas corregidas.** Su exposición no cambia: lo que cambia es cuántas defensas lo cubren, y hoy son tres de tres, cada una con prueba propia. Bajar el rango porque hoy pasa sería confundir la exposición con el veredicto.

**El grupo 2 ha pasado de inejecutable a Pass sin moverse de rango.** La exposición mide la falla que el grupo persigue, no el estado de la prueba: que se haya verificado que el corte no pierde la marca no reduce la probabilidad de que una modificación futura la pierda, y por eso el grupo conserva su sitio y sus casos se quedan como regresión.

**El grupo 7 se ejerce en tres casos y ninguno basta solo.** `TC-001` recorre la secuencia completa en el dominio, `TC-055` la observa sin formación previa y `TC-067` comprueba que el camino desde el navegador existe: el criterio que decide `AC-001` exige las tres, y la tercera falla hoy.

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

### Criterio de enumeración y orden por riesgo

Una idea de prueba se enuncia contra la falla que intenta demostrar; una idea sin falla nombrada es una confirmación y no se enumera. Las ideas se ordenan por riesgo = probabilidad de fallo × impacto sobre el valor de un stakeholder concreto, y el rango que llevan es el orden en que se ejecutarían si el presupuesto de prueba no alcanzara para todas.

**Cuatro fuentes de ideas, y las dos últimas aparecieron fallando.** Las dos primeras son por rama de caso de uso y por regla de la especificación. La tercera: **por cada página que envía algo al servidor, un caso que atraviese su manejador real** —`TC-067` es su primer caso y nació en rojo—. La cuarta: **por cada valor de clase que una vista declara, el selector que debe resolverlo** —`TC-069` es su primer caso y también nació en rojo—. Una cobertura enumerada solo sobre requisitos no ve una junta entre dos piezas que cada una cumple lo suyo, porque una junta no es un requisito.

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
    Fuente anadida al verse que la suite estaba
    en verde con la costura sin probar. TC-067
    nace de aqui y nace fallando.
  end note
  :Por cada clase que una vista declara: el\nselector que debe resolverla en la hoja;
  note right
    Segunda vez que una junta falta a la lista.
    TC-069 nace de aqui y nace fallando: la vista
    se ve, el estilo no llega.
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
  :Comprobar que cada pagina que envia atraviesa\nsu manejador y que cada clase de vista resuelve;
}
:Persistir Document Control, Test Scope,\nTest Case Catalog, Test Data, Traceability;
stop
@enduml
```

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

**Los dobles no sustituyen al validador.** El emisor OIDC de prueba emite tokens de verdad y el manejador los valida de verdad; lo único sustituido es la autoridad. Es la frontera que ADR-007 traza, y por eso `TC-057`, `TC-060` y `TC-065` pueden pasar sin ninguna clase que «haga de usuario».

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

**Entrada a la ejecución, comprobada.** El árbol que porta el incremento es el de `feature/E1-R005`, y su build informa `success` en la ejecución `47500120425` sobre el commit `d67ee1519b`. El árbol de `main` no sirve como evidencia de ejecución: contiene únicamente `Portal.Web` —sin los seis módulos de dominio y sin `tests/Portal.Tests`—, de modo que un verde sobre `main` no dice nada sobre el incremento. `iteration/E1` sigue sin recibir ninguna fusión, así que lo ejecutado es la rama candidata de `PR #1`.

**Puntos de observación alcanzables hoy, y los que no.** Alcanzables: los contratos `INT-001` a `INT-012`, la cola de reintento como unidad con enviador y reloj inyectables, el almacén en proceso, la proyección del directorio con el adaptador LDAP separado del protocolo (`FiltroLdap`, `MapeoDeEntradas`), la resolución de existencia de empleado previa a las dos escrituras auditadas, la derivación del nivel desde los claims del principal validado, y el par vista-hoja de estilo por comparación estática. No alcanzables: la medición en navegador, la lectura en pantalla de los estados vacíos, PostgreSQL 18 —sustituido por el almacén en proceso, y `CON-008` impide que la CI ejecute migraciones— y la persona real.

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
  if (la costura se puede comprobar sin ejecucion\ny el defecto consta en el arbol?) then (si)
    :Fail sobre el hecho observado, nombrando la\nclave del hallazgo y sin contarlo como escenario;
    note right
      TC-067 y TC-069: el desenlace es
      determinista y su reproduccion esta
      descrita. Un defecto diagnosticado y sin
      prueba es Fail con dueno, no Pass por
      lectura.
    end note
  else (no)
    if (falta la pieza que el caso nombra?) then (si)
      :Blocked, nombrando la pieza y su dueno;
    else (no)
      :Disenado sin veredicto;
    endif
  endif
endif
:Registrar el veredicto junto al caso;
:Cotejar los recuentos con el catalogo y con el grafo;
stop

note bottom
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
| Pass | 31 | TC-001, TC-002, TC-004 a TC-009, TC-011, TC-012, TC-013, TC-016, TC-017, TC-020, TC-023, TC-024, TC-025, TC-026, TC-044, TC-045, TC-047 a TC-052, TC-057, TC-060, TC-065, TC-066, TC-068 |
| Fail | 2 | TC-067, TC-069 |
| Blocked | 30 | TC-003, TC-010, TC-014, TC-015, TC-018, TC-019, TC-021, TC-022, TC-027, TC-028 a TC-043, TC-046, TC-053, TC-054, TC-055, TC-056 |
| Diseñado sin veredicto | 6 | TC-058, TC-059, TC-061, TC-062, TC-063, TC-064 |

**Los Pass y el método que ejerce cada uno.** Un Pass sin método ejecutado que lo sostenga no se declara. De los treinta y uno, veintinueve se sostienen en una ejecución de `tests/Portal.Tests` y dos en evidencia de contrato, que se declara aparte más abajo.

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
| TC-025 | `Corregir_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_ni_marca_ni_rastro` — exige `EmpleadoNoResueltoException` y las tres colecciones vacías: correcciones, acciones y marcas del período |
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

**Dos Pass no los sostiene una ejecución de escenario y se declara.** `TC-050` verifica una escritura que no ocurre, que no es observable por ejecución: se sostiene en el contrato de `IAtributosDeDirectorio` —sin operación de escritura— y en la DDL —sin tabla de empleados ni columna con nombre, puesto, departamento, oficina, email ni extensión—. `TC-068` verifica que los valores que difieren entre el sustituto y el sistema real viven en configuración: se sostiene en el validador de arranque y en el reparto de módulos del SAD. Los dos son Pass por su criterio literal y su evidencia es de contrato y de arranque, no de escenario. Se cuentan entre los treinta y uno y se leen aparte para que la tasa no se infle.

**El par `TC-060` y `TC-065` cierra el canal de identidad por sus dos defensas.** La primera defiende el valor del claim y la segunda la procedencia del token; un token ajeno con el claim correcto superaba la primera y no la segunda, y hoy las dos pasan con prueba propia. `TC-057` sigue siendo la tercera, sobre el origen del nivel.

#### Los dos casos que fallan, y por qué la pantalla no los delata

```plantuml
@startuml
title TC-067 - el POST del navegador contra el manejador real de la pagina de fichaje

skinparam sequenceMessageAlign left
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam maxMessageSize 160

actor "Empleado\n(STK-004)" as E
participant "Fichajes.cshtml\nscript de la pagina" as S
participant "FichajesModel\nOnPostFicharAsync" as M
participant "ServicioDeFichajes" as F
database "Almacen de prueba" as DB

== Rama A: el testigo antifalsificacion viaja en el cuerpo ==
E -> S : pulsa Fichar Entrada
S -> S : sella el instante del clic (CON-021)
S -> M : POST tipo, instantePulsado, clave, __RequestVerificationToken
M -> M : valida la antifalsificacion
M -> F : FicharAsync con el instante del clic
F -> DB : INSERT de una sola marca
M --> S : 200 con la confirmacion
S --> E : Entrada registrada a las HH:MM
note right of M
  [ESPERADO] 200 y una sola marca. Es la rama
  que debe pasar cuando el testigo viaje.
end note

== Rama B: el cuerpo sin el testigo, y lo observado ==
E -> S : pulsa Fichar Salida
S -> M : POST tipo, instantePulsado, clave
M --> S : 400
S -> S : la cola repite el mismo 400 durante cinco minutos
S --> E : No se pudo registrar el fichaje. Comunicaselo a RRHH.
note right of S
  [OBSERVADO EN EL ARBOL] enviar() compone el cuerpo
  con tres campos y ninguno es el testigo; el
  FormTagHelper ya lo emite dentro del formulario
  que preventDefault neutraliza.
  Implementation Model#F14, Issue #15.
end note
@enduml
```

| TC | Falla observada | Reproducción | Dueño del defecto |
|---|---|---|---|
| TC-067 | El POST por `fetch` no lleva `__RequestVerificationToken`; el manejador responde 400 y la cola lo repite hasta agotar el techo, de modo que el empleado recibe el desenlace que `CON-022` reserva a un corte de red para un fichaje que el servidor nunca miró | Página de fichaje servida por el manejador real: se envía el cuerpo tal como lo arma el script y se lee el código de estado y el recuento de marcas | `Implementation Model#F14` · `Issue #15` |
| TC-069 | `Correccion.cshtml` declara `class="boton-primario"` y `portal.css` define `.btn`, `.btn-primary`, `.btn-ghost`, `.btn-in` y `.btn-out`: ningún selector resuelve, el botón de la corrección de RRHH cae en el estilo nativo del navegador y pierde el `min-height: 40px` de `SS-U-15` y el color de marca que `CON-019` obliga a implementar | Se recorren los valores del atributo `class` de cada vista y se resuelven contra los selectores de la hoja; el fallo se nombra por vista | `Implementation Model#F15` |

**`TC-067` y `TC-069` se declaran Fail sobre el hecho observado en el árbol, y no se cuentan como ejecución de escenario.** En los dos el mecanismo está comprobado en los ficheros y el desenlace es determinista. Lo que falta en `TC-067` es la prueba que recorra el manejador, y esa prueba es la mitad de la acción que cierra el defecto. `TC-069` no necesita ningún dato nuevo: su comprobación es una comparación entre dos ficheros del árbol, de modo que puede ejecutarse en la CI como propiedad sin navegador y sin fixture.

#### Por qué `TC-025` pasa en esta pasada

`CorregirAsync` resuelve la existencia del empleado contra el directorio **antes** de abrir la unidad de trabajo, y lanza `EmpleadoNoResueltoException` cuando el identificador no resuelve. La comprobación usa `IExistenciaDeEmpleado`, que `Program.cs` resuelve contra el mismo `ServicioDeDirectorio` que la proyección de la ficha: la comprobación previa a la escritura y la lectura del directorio no pueden discrepar.

El caso se sostiene en una ejecución, no en una lectura: `Corregir_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_ni_marca_ni_rastro` exige la excepción y comprueba que quedan **vacías las tres colecciones** —correcciones, acciones auditadas y marcas del período—. Un rechazo que dejara escrito el rastro lo pondría en rojo.

**Lo que este Pass no dice.** No dice que `UC-009` esté verificado de extremo a extremo: dice que la postcondición de fallo de la ruta se cumple en el dominio. La corrección vista desde la pantalla de RRHH sigue sin caso con guion ejecutado.

#### Lo que la ejecución deja sin verificar

**`AC-005` tiene sus cuatro propiedades ejercidas y le falta la quinta forma del fallo, y le falta además el camino que las transporta.** No se pierde, conserva la hora del clic, no se duplica con la misma clave y respeta el techo. Lo que sigue sin ejercerse es la pulsación que sobrevive a una **recarga del navegador** —`TC-061`— y el camino completo desde la página hasta el manejador, que es `TC-067` y hoy falla.

**`NFR-001` sigue sin medirse.** Ni la carga de página ni la operación de fichar. `TC-003` y `TC-010` requieren navegador y red de referencia. Una cifra aquí sería inventada.

**`AC-001`, `AC-002`, `AC-003` y `AC-004` no se declaran cumplidos.** `TC-055` está Blocked por reclutamiento; `TC-036` y los casos de noticias están Blocked; `TC-021` necesita un participante y una medición; y `TC-067` impide hoy que `AC-001` se cumpla desde el navegador aunque `TC-001` pase en el dominio. `AC-002` y la adopción de `AC-004` pertenecen además a Construction y a la población real.

**`SS-U-15` no puede declararse implementada en todo el portal mientras `TC-069` siga en rojo.** Tres de sus cuatro propiedades —contraste, foco visible y operación por teclado— se observan en la pantalla que se esté mirando; la cuarta, los objetivos de al menos 40 px, vive en las reglas de la hoja y se pierde en la vista que no las resuelve. Una vista basta para que la propiedad no se cumpla en el portal.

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

**`TC-067` sí añade algo, y por eso entra en la misma arista.** No repite el escenario: ejercita una costura que `TC-001` no toca, y su veredicto es distinto del de `TC-001` en la misma iteración —Pass contra Fail—. Eso es lo que distingue un caso que añade cobertura de un caso que duplica una fila.

**Lo que queda fuera de los tres, y no es `AC-001`.** El porcentaje de `AC-004` —el 80 % de 200 empleados completando un fichaje— no lo produce ninguna ejecución de prueba: lo cuenta `STK-001` sobre la población real, y el portal solo debe la ejecución que `TC-055` observa.

**Lo que invalida la observación de `TC-055`.** Cualquier ayuda del proyecto, incluidas las que no parecen ayuda: decir el nombre de la pantalla, señalar el botón, o responder «está arriba». `SS-U-10` lo declara: si necesita ayuda, el criterio falla en esa ejecución. El bloqueo de `TC-055` es de reclutamiento y no de arnés, y el catálogo lo sitúa en Transition. `[RECOMMENDATION — requires CR]` El alcance no declara material de formación y `SS-U-03` fija que no hay ninguno, así que la observación es la única forma de detectar que la pantalla no se explica sola.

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

**Todo juego tiene un caso que lo consume.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. `DIR-08` lo consume `TC-066`. Quedan cuatro sin construir —`DIR-07`, `CSV-01`, `NEWS-01` y `NEWS-50`— y los cuatro tienen caso escrito.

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
