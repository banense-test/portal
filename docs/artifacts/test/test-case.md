## Document Control
- **Phase:** Elaboración
- **Status:** 65 casos (TC-001 a TC-065). 26 con veredicto Pass, 3 con veredicto Fail, 30 Blocked y 6 diseñados sin veredicto. Una idea de riesgo alto —la lectura del atributo en el directorio— queda sin caso y su especificación está en `### Coverage Gaps`
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna este documento. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Ejecución medida:** `.github/workflows/ci.yml` sobre `feature/E1-R005`, run `47315463973`, `success`, commit `26504f3e64ec17b9a8ea4c30f6c2d1379cfec589`. El árbol de esa rama es el único que porta el prototipo y su proyecto de prueba
- **Cobertura:** los cinco criterios de aceptación y los tres requisitos no funcionales tienen caso con arista `Tests`. `AC-005` deja de estar inejecutable: la cola de reintento tiene punto de costura y sus cuatro propiedades se ejercen
- **Veredicto de la iteración:** la arquitectura se sostiene en el dominio y no todavía en el borde de identidad. Tres casos fallan con su issue: `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`)

## Test Scope
**No confunde una suite verde con un canal cerrado.** `TC-060` y `TC-065` están escritos, citan su requisito y declaran su resultado esperado; los dos fallan, y la suite puede estar verde porque el fixture que provoca la falla no se ha construido. Esa es la razón por la que `## Test Data` nombra, para cada caso, el fixture que lo ejerce: siete fixtures están sin construir —`DIR-07`, `ID-05`, `ID-06`, `CSV-01`, `NEWS-01` y `NEWS-50` tienen caso escrito y esperan su dato, y `DIR-08` espera además el caso que lo consuma—.

**No cuenta como cubierta una idea cuyo caso no existe.** De las diecisiete ideas de riesgo enumeradas, dieciséis aterrizan en un `TC-NNN` y la de rango 3 —la lectura del atributo en el directorio— no. Su especificación completa está en `### Coverage Gaps`; el identificador lo asigna el Test Designer.

### La falla que cada caso busca, y las que no se ven en pantalla

El criterio de este catálogo es que un caso de prueba se diseña contra una falla concreta, no contra la confirmación de que el camino feliz funciona. Ocho de las de abajo son silenciosas: el sistema parece correcto en todas y el defecto solo aparece contando filas, comparando dos instantes, leyendo la configuración del validador o leyendo dos pantallas juntas. Tres de esas ocho son las que fallan o quedan sin caso hoy.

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
  class "Un atributo mal nombrado pierde\nal companero y el directorio\nparece correcto" as S8 <<silencio>>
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

package "Una falla sin caso" {
  class "Lectura del atributo\nCLS-018 y CLS-019\nsin TC-NNN" as NOCASE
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
S8 --> NOCASE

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

note bottom of NOCASE
  La unica falla silenciosa de la lista sin caso que la
  demuestre. TC-017 construye el hueco ya formado, un
  escalon despues de donde se produce. Su especificacion
  esta en Coverage Gaps.
end note
@enduml
```

**Tres de las nueve se confirman por error y son las que más cuesta ver.** `TC-026` y `TC-051` pasan comprobando que el dominio rechaza un nivel de empleado inyectado por la prueba: verifican que el guardián funciona, no que el nivel se haya obtenido legítimamente — eso lo miran `TC-057`, `TC-060` y `TC-065`, y dos de los tres fallan. `TC-025` escribe un rastro sobre una persona inexistente y ninguna pantalla lo delata.

**La octava falla silenciosa no tiene caso y se lee como una más de las cubiertas si no se dice.** Un atributo mal nombrado —o ausente y descartado por el adaptador en vez de devuelto vacío— quita a una persona del directorio sin producir un error: `CLS-018` traduce el nombre, `CLS-019` lee, y ninguno de los dos lo ejerce ningún fichero de `tests/Portal.Tests`. Es la falla que R001 describe y el único punto de esta lista donde no hay `TC-NNN` al que apuntar.

### Criterio de enumeración y orden por riesgo

Una idea de prueba se enuncia contra la falla que intenta demostrar; una idea sin falla nombrada es una confirmación y no se enumera. Las ideas se ordenan por riesgo = probabilidad de fallo × impacto sobre el valor de un stakeholder concreto, y el rango que llevan es el orden en que se ejecutarían si el presupuesto de prueba no alcanzara para todas.

**Quién valora cada dimensión.** STK-004 (200 empleados) valora que el fichaje no le cueste un segundo más de lo que cuesta hoy y que su marca no se pierda; STK-001 (RRHH) valora que el rastro de lo que publicó y corrigió sea íntegro y que una errata no la obligue a republicar; STK-003 (Infraestructura) valora que nada le pida modificar AD. La integridad del rastro de NFR-003 y la hora del clic de CON-021 son las dos que el alcance declaró con consecuencias explícitas, y el orden de abajo las pone primero.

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
    :Escribir la idea bajo Coverage Gaps con\nprecondicion, entrada, resultado esperado,\ncriterio de paso y de fallo, y punto de observacion;
    note right
      Este rol no acuna el identificador: la
      familia TC-NNN es del Test Designer, que
      convierte el hueco en caso. Un hueco
      cubierto con un identificador inventado
      aqui pareceria trazado y no lo estaria.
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
}
:Persistir Document Control, Test Scope,\nTest Case Catalog, Test Data, Traceability;
stop
@enduml
```

**Por qué el hueco no se acuña aquí.** La familia `TC-NNN` es del Test Designer: este rol enumera ideas, las ordena por riesgo y las hace aterrizar en los casos que existen. Cuando la idea no tiene caso, lo que este documento debe es dejar la especificación completa para que se convierta sin volver a analizarla —precondición, entrada, resultado esperado, criterio de paso, criterio de fallo y punto de observación—, no fabricar un identificador que el grafo registraría como un caso sin autor.

### Cobertura de ideas por requisito declarado

Los doce `FR-NNN`, los tres `NFR-NNN` y los cinco `AC-NNN` tienen al menos un `TC-NNN` con arista `Tests` hacia ellos; de las seis `CON-NNN` que declaran comportamiento observable, cinco lo tienen y la sexta —`CON-006`— solo a medias, porque el escalón de la lectura del atributo no lo ejerce ningún caso. El diagrama separa las cinco cosas: lo que tiene veredicto y pasa, lo que falla, lo que está bloqueado por una pieza, lo que está diseñado y sin intentar, y el hueco que queda abierto.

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
  class "UC-003 Directorio\nTC-016 TC-017 TC-020" as U3
  class "UC-008 Informe CSV\nTC-044 TC-045 TC-047" as U8
  class "UC-009 y UC-010\nTC-023 TC-024 TC-026\nTC-048 TC-049 TC-050 TC-051 TC-052" as U9
  class "Identidad: origen del nivel\nTC-057" as ID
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

package "Con arista y sin caso - hueco declarado" {
  class "CON-006 y R001 en la lectura\ndel atributo\nCLS-018 y CLS-019\nrango 3, exposicion 16" as G1
}

class "Requirement NFR-001\nTC-003 TC-010\nninguna medida" as P1
class "Requirement NFR-003\nnueve casos, entre ellos TC-065\nTC-058 disenado" as N3
class "Requirement CON-004\nTC-056 TC-057 TC-060 TC-065\ndos Fall" as C4

U1 --> A5
F2 --> F3 : dos defensas del mismo canal
F1 --> B3 : el defecto se leeria en la\npantalla de correccion
B5 --> D : el guion de noticias\nes lo unico que falta
G1 --> B2 : los dos huecos son de la\nmisma capa sin prueba

note right of A5
  No se pierde con el corte, conserva el
  instante del clic, no duplica con la misma
  clave y cesa al agotar los cinco minutos:
  las cuatro propiedades, ejercidas por
  separado y sin red real.
end note

note bottom of G1
  El unico escalon de la cadena de proyeccion
  sin prueba. Su caso no existe y su
  especificacion esta en Coverage Gaps, para
  que el Test Designer le asigne el TC-NNN.
end note
@enduml
```

**Los cinco criterios de aceptación, con el caso que los ejerce.** `AC-001` → `TC-001` y `TC-055`; `AC-002` → `TC-036`; `AC-003` → `TC-021`; `AC-004` → `TC-055`; `AC-005` → `TC-004` a `TC-008` y `TC-061`. Tener el caso no es haberlo pasado.

**Un `TC-NNN` con arista es cobertura declarada, no cobertura ejecutada.** Los 65 casos tienen su arista; 29 tienen veredicto.

**Una idea de riesgo alto no tiene caso y se declara en vez de contarse como cubierta.** La lectura del atributo en el directorio —`CLS-018` traduciendo el nombre, `CLS-019` leyendo— es el único escalón de esa cadena que ningún fichero de prueba toca, y no existe `TC-NNN` que la ejerza. Su especificación completa está en `### Coverage Gaps`, con precondición, entrada, resultado esperado y punto de observación, para que se convierta en caso sin volver a analizarla. Contarla entre las cubiertas porque `TC-017` construye un hueco de puesto y extensión sería el error que esa fila evita: `TC-017` construye el hueco en el campo de la ficha, y la falla vive un escalón antes.

**Las diecisiete `CON-NNN` restantes no son materia de escenario.** Fijan tecnología, hosting, compatibilidad de navegador, idioma, o una frontera operativa que se verifica por configuración del entorno —`CON-008` la CI, `CON-014` los sustitutos, `CON-020` la copia de seguridad—. Ninguna se cuenta como cubierta por un caso ni se reclama como hueco: no declaran comportamiento que un escenario pueda observar.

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

