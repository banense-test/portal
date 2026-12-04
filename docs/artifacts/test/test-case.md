## Document Control
- **Phase:** Elaboración
- **Status:** 65 casos (TC-001 a TC-065). 25 con veredicto Pass, 3 con veredicto Fail, 31 Blocked y 6 diseñados sin veredicto
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Familias de identificador:** `TC-NNN` la asigna este documento. `UC-NNN`, `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` se citan del Use-Case Model y del Design Model; `COMP-NNN` del Software Architecture Document; `SS-*` de la Supplementary Specification; `FR-`, `NFR-`, `CON-`, `AC-`, `R` del Work Order y del Risk List. Ninguna se renumera
- **Ejecución medida:** `.github/workflows/ci.yml` sobre `feature/E1-R005`, run `47315463973`, `success`, commit `26504f3e64ec17b9a8ea4c30f6c2d1379cfec589`. El árbol de esa rama es el único que porta el prototipo y su proyecto de prueba
- **Cobertura:** los cinco criterios de aceptación y los tres requisitos no funcionales tienen caso con arista `Tests`. `AC-005` deja de estar inejecutable: la cola de reintento tiene punto de costura y sus cuatro propiedades se ejercen
- **Veredicto de la iteración:** la arquitectura se sostiene en el dominio y no todavía en el borde de identidad. Tres casos fallan con su issue: `TC-025` (`Issue #11`), `TC-060` (`Issue #10`) y `TC-065` (`Issue #4`)

## Test Scope
[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El alcance de prueba de la iteración lo fija el Iteration Plan (ítems 15 a 17) y el resultado lo informa el Test Evaluation Summary, que es CORE]

### Coverage Gaps

**Ninguna idea de riesgo alto o medio queda sin caso.** Las siete que este documento enumeraba como hueco se han acuñado en la pasada de esta iteración y cada una lleva ahora su `TC-NNN`, su precondición, su dato, su resultado esperado y su punto de observación en `### Siete casos que cierran los huecos de cobertura`:

| Hueco que era | Caso que lo cierra | Requisito que ataca | Riesgo |
|---|---|---|---|
| Atomicidad del rastro en publicar, editar, despublicar y asignar la categoría | `TC-058` | NFR-003, SS-F-08, UC-005, UC-006, UC-007, UC-010 | Alto |
| Proyección de AD frente a copia silenciosa del empleado | `TC-059` | CON-012, SS-D-05, UC-003, UC-010 | Alto |
| Variantes del claim de nivel que no deben resolver hacia «RRHH» | `TC-060` | CON-004, SS-F-02 | Alto |
| Recarga del navegador con una pulsación pendiente de reintento | `TC-061` | FR-011, SS-I-05, AC-005, UC-001 | Alto |
| Destacado concurrente entre dos sesiones de RRHH | `TC-062` | SS-U-09, FR-008, UC-005, UC-006, UC-007 | Medio |
| Fórmula interpretada al abrir el CSV en una hoja de cálculo | `TC-063` | UC-008, SS-I-04 | Medio |
| Tres vacíos de noticias indistinguibles entre sí | `TC-064` | SS-U-13, FR-004, FR-012, UC-002 | Medio |

**Ninguno de los siete se convierte en requisito nuevo.** Los siete atacan requisitos ya declarados y ninguno pide un comportamiento que el alcance no tenga: un caso que los cubre no añade alcance, comprueba el declarado.

**Lo que un caso no arregla.** De los siete, tres dependen de `COMP-005` —que no está en el árbol entregado— y dos de la cola de reintento, que no tiene punto de costura (`Issue #5`). Acuñar el caso cierra el hueco de cobertura, no el de ejecución: mientras la pieza falte, el caso está diseñado y bloqueado, con la pieza y su dueño nombrados en su fila.

### Cobertura de ideas por requisito declarado

Todos los requisitos declarados y los cinco criterios de aceptación tienen al menos un `TC-NNN` con arista `Tests` hacia ellos, y ninguna idea de riesgo alto o medio queda sin caso: las siete que este documento enumeraba como hueco se han acuñado como `TC-058` a `TC-064`. Eso no dice que el caso se haya ejecutado. El diagrama separa las tres cosas: lo que tiene veredicto, lo que falla, y lo que está diseñado y espera su pieza.

```plantuml
@startuml
title Cobertura de requisitos declarados - todo requisito y todo criterio tiene caso, y los siete huecos quedan cerrados por TC-058 a TC-064

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Cubierto y con veredicto - TC-001 a TC-057" {
  class "UC-001 Fichar\nTC-001 TC-002 TC-009 TC-011" as U1
  class "AC-001\nTC-001 la secuencia completa\nTC-055 el primer uso sin ayuda" as A1
  class "UC-003 Directorio\nTC-016 a TC-022" as U3
  class "UC-004 Consultar\nTC-012 TC-014 TC-015" as U4
  class "UC-008 Informe CSV\nTC-044 TC-045 TC-047" as U8
  class "UC-010 Categoria\nTC-048 TC-049 TC-050" as U10
  class "AC-002 TC-036 · AC-003 TC-021\nAC-004 TC-055 · AC-005 TC-004 a TC-008" as A2A5
}

package "Cuatro casos que fallan - el defecto tiene issue" {
  class "TC-013 acotacion por dueno\nIssue #6" as F1
  class "TC-025 y TC-052 empleado\ninexistente - Issue #7" as F2
  class "TC-057 privilegio desde\ncabecera - Issue #4" as F3
}

package "Los siete huecos, cada uno con su caso nuevo" {
  class "TC-058 atomicidad en las\ncuatro rutas restantes" as G1
  class "TC-059 proyeccion frente\na copia silenciosa" as G2
  class "TC-060 variantes del claim\nde nivel" as G3
  class "TC-061 recarga con pulsacion\npendiente" as G4
  class "TC-062 destacado concurrente" as G5
  class "TC-063 formula al abrir el CSV" as G6
  class "TC-064 tres vacios de noticias" as G7
}

class "Requirement NFR-001\nTC-003 TC-010" as P1
class "Requirement NFR-003\nTC-009 TC-024 TC-027\nTC-033 TC-037 TC-040 TC-048" as N3
class "Requirement CON-004\nTC-056 TC-057" as C4
class "Sin veredicto: disenados en esta\npasada, su veredicto es del Test\nEvaluation Summary de la iteracion\nen que su pieza exista" as NEW

U1 --> A1 : el criterio se ejerce en dos\ncasos de su flujo, no en uno propio
U4 --> F1
U10 --> F2
F3 --> G3 : el origen se corrige,\nel hueco sigue
N3 --> G1
G5 --> N3
G2 --> U3
G4 --> U1
G6 --> U8
G7 --> U3
G1 --> NEW
G2 --> NEW
G3 --> NEW
G4 --> NEW
G5 --> NEW
G6 --> NEW
G7 --> NEW

note right of G4
  TC-061: la forma que toma el fallo de
  AC-005 que ningun caso de TC-004 a TC-008
  ejerce. La pulsacion desaparece y el techo
  de cinco minutos se consume sin reintentar.
end note

note bottom of A1
  AC-001 no es un proceso: es una propiedad
  del flujo de UC-001. Un TC propio inventaria
  un escenario que el modelo no declara.
end note
@enduml
```

**Los cinco criterios de aceptación, con el caso que los ejerce.** `AC-001` → `TC-001` y `TC-055` (ver «Por qué AC-001 no tiene un caso propio»); `AC-002` → `TC-036`; `AC-003` → `TC-021`; `AC-004` → `TC-055`; `AC-005` → `TC-004` a `TC-008` y `TC-061`. Tener el caso no es haberlo pasado: de los ocho casos que ejercen criterios de aceptación, solo `TC-001` pasó, y lo hizo en el dominio; los demás están Blocked o diseñados, cada uno por la pieza que el catálogo nombra.

**Un `TC-NNN` con arista es cobertura declarada, no cobertura ejecutada.** Los 64 casos tienen su arista; 22 se ejecutaron. Los 19 Blocked y los 7 diseñados conservan su idea y su destino.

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
title AC-001 y SS-U-10 observados de extremo a extremo - por donde pasa cada paso y donde se registra la ayuda (AC-001, AC-004, SS-U-03, SS-U-10, R002)

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado real\n(STK-004, sin formacion)" as EMP
actor "Observador\n(no interviene)" as OBS
participant "Pagina de fichaje\n(COMP-001)" as PAG
participant "Frontera de identidad\n(COMP-002)" as ID
participant "Registro de fichajes\n(COMP-004)" as FIC
database "PostgreSQL 18" as DB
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
PAG -> PAG : sella la hora del clic (CON-021)
PAG -> ID : POST con la clave de idempotencia
ID -> ID : valida el token y deriva el nivel
note right of ID
  [PASO 4] Aqui esta Issue #4: hoy el nivel
  sale de una cabecera del cliente. TC-057
  es el unico caso que mira este punto.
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

### Escenarios obligatorios y su aterrizaje en el catálogo

El Development Case fija cuatro escenarios obligatorios en toda iteración de Elaboration. Cada uno aterriza en casos concretos; ninguno se cumple «en conjunto».

| Escenario obligatorio | Origen | Casos que lo cumplen |
|---|---|---|
| Corte de red con reintento hasta cinco minutos, marca del cliente y rechazo de duplicados | AC-005, CON-021, CON-022, FR-011 | TC-004, TC-005, TC-006, TC-007, TC-008 y TC-061 — las cuatro propiedades de `SS-R-09` en casos separados, más la forma del fallo que la recarga del navegador añade |
| Primer uso sin formación previa | AC-001, AC-004, R002, `SS-U-10` | TC-055, TC-036 |
| Medición de los dos umbrales de NFR-001 | NFR-001, `SS-P-05`, `SS-P-06` | TC-003 (carga), TC-010 (fichar), TC-021 (AC-003) |
| Noche del cambio de hora de octubre con dos marcas en la hora repetida | R007, `SS-A-04` | TC-047 |

**Las cuatro propiedades de AC-005 no comparten caso, y la razón es que tres de ellas fallan en silencio.** Un solo escenario que ejerciese pérdida, hora, duplicado y conflicto devolvería un rojo sin decir cuál se rompió, y las tres que no se ven en pantalla son precisamente las que más tardan en descubrirse.

### Lo que la ejecución deja sin verificar, y por qué no se rellena

**AC-005 no se ha verificado en ninguna de sus cuatro propiedades.** La marca del clic se conserva en el dominio y el duplicado por clave se absorbe —eso sí se ha ejecutado, en `Un_reintento_de_la_misma_pulsacion_no_crea_una_segunda_marca_y_conserva_la_hora_original` y en `Rama_de_mismo_tipo_sin_clave_repetida_no_crea_una_segunda_marca`—, pero ninguna de las cuatro propiedades se ejerce **con la red caída**, que es lo que el criterio mide. Un reintento probado sin corte no es AC-005: es la idempotencia del dominio.

**NFR-001 no se ha medido.** Ni la carga de la página ni la operación de fichar. `TC-003` y `TC-010` requieren un navegador y una red de referencia, y no hay medida que reportar. Una cifra aquí sería inventada.

**NFR-002 solo se ha ejercido en su mitad del portal.** La transacción que revierte entera con el rastro caído está probada; el reinicio del proceso y la ventana de servicio del parque no.

**Ningún criterio de aceptación se declara cumplido.** `AC-001` y `AC-003` tienen su escenario bloqueado o incompleto; `AC-002` pertenece a Construction; `AC-004` y `AC-005` no se han podido ejercer. Este documento no declara verificado ninguno de los cinco.

**Ninguna cifra de cobertura ni de éxito.** La tasa de éxito se puede calcular sobre los 22 casos ejecutados —18 Pass y 4 Fail—, pero presentarla como cobertura del catálogo sería contar como verificado lo que solo se ha mirado de cerca. Se declara el recuento por veredicto y nada más.

### Qué verifica este catálogo, y qué no

**Verifica** que cada rama del diagrama de actividad de los diez casos de uso del Use-Case Model tiene al menos un caso de prueba, incluidos los desenlaces que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada—. Cada caso enuncia la falla plausible que intenta demostrar: el catálogo es adversarial por construcción, y un caso sin falla nombrada no entra.

**No verifica** el producto terminado. De los cinco criterios de aceptación, ninguno se ha ejercido por completo; `AC-002` se ejecuta por primera vez en Construction It-1, cuando `UC-005` tenga pantalla. El catálogo no declara cumplido ningún criterio de aceptación: declara qué caso lo ejerce y con qué evidencia, y el veredicto es del Test Evaluation Summary.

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
  class "TC-058 atomicidad en las\ncuatro rutas restantes" as C10
  class "TC-060 claim que se parece\nal de RRHH" as C11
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
C10 --> S1 : la mitad que faltaba
C11 --> S5 : parecido, no identidad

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
  TC-058 cubre la mitad que TC-027 deja: la
  atomicidad de las cuatro rutas restantes.
end note
@enduml
```

### El puente de caso de uso a caso de prueba

```plantuml
@startuml
title Del escenario de caso de uso al caso de prueba ejecutable — el puente UC a TC (Elaboration It-2)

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
  :Marcar el caso con su estado de diseno;
else (no)
  :Marcar el caso BLOQUEADO y nombrar\nla pieza que falta y su dueno;
endif
:Registrar el TC-NNN en el catalogo;
:Registrar la arista Tests hacia cada UC-NNN,\nNFR-NNN, CON-NNN o AC-NNN que verifica;\nmodel_add_trace por cada una;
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

```plantuml
@startuml
title Arquitectura de automatizacion de la prueba — arnes, sustitutos y dobles (CON-014)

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
  sustituible para probarse sin red. Mientras
  ese punto de costura no exista, TC-005 a
  TC-008 y TC-061 se disenan y se declaran
  bloqueados: es el objeto de Issue #5.
end note
@enduml
```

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

### Veredicto por caso — 57 casos ejecutados o bloqueados

`TC-058` a `TC-064` no aparecen en esta tabla: se diseñan en esta pasada y no tienen veredicto.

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

**Los 4 Fail, con su causa y su issue.** Se registran como Fail porque **el resultado esperado no se produce**, y cada uno nombra el punto exacto del contrato donde se demuestra — no porque se haya observado un verde.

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

**Los 16 no ejecutables en esta fase.** `TC-028` a `TC-043` cubren `UC-002` y `UC-005` a `UC-008`, y `Portal.News` no existe en el árbol entregado: no hay módulo que ejercer. No se declaran Blocked porque no falta el arnés — falta el incremento. Su iteración de ejecución es Construction It-1.

```plantuml
@startuml
title Veredicto de ejecucion por caso de prueba (57 casos con veredicto, 7 disenados sin veredicto)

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

package "Disenados en esta pasada - 7, sin veredicto" {
  class "TC-058 atomicidad\nTC-059 proyeccion\nTC-060 variantes del claim" as DA
  class "TC-061 recarga\nTC-062 destacado concurrente" as DB
  class "TC-063 formula en el CSV\nTC-064 tres vacios" as DC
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

note bottom of DA
  Un caso disenado no es un caso ejecutado. Los
  siete esperan la pieza que su fila nombra.
end note
@enduml
```

### Criterio de enumeración y orden por riesgo

Una idea de prueba se enuncia contra la falla que intenta demostrar; una idea sin falla nombrada es una confirmación y no se enumera. Las ideas se ordenan por riesgo = probabilidad de fallo × impacto sobre el valor de un stakeholder concreto, y el rango que llevan es el orden en que se ejecutarían si el presupuesto de prueba no alcanzara para todas.

**Quién valora cada dimensión.** STK-004 (200 empleados) valora que el fichaje no le cueste un segundo más de lo que cuesta hoy y que su marca no se pierda; STK-001 (RRHH) valora que el rastro de lo que publicó y corrigió sea íntegro y que una errata no la obligue a republicar; STK-003 (Infraestructura) valora que nada le pida modificar AD. Ninguna de esas tres valoraciones pondera igual: la integridad del rastro de NFR-003 y la hora del clic de CON-021 son las dos que el alcance declaró con consecuencias explícitas, y el orden de abajo las pone primero.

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
    :Registrar la idea en el bloque de ese TC-NNN;
  else (no)
    :Acunar el TC-NNN que falta, con su\nprecondicion, dato y resultado esperado;
    note right
      Un hueco de cobertura no se queda como
      hueco: se convierte en caso. La familia
      TC-NNN la asigna este rol.
    end note
  endif
}
partition "Enriquecer" {
  :Escribir en cada caso sus ideas por riesgo,\nsus valores limite en las dos orillas\ny su resultado esperado observable;
  :Declarar el punto de observacion\n(INT-NNN, CSV, BD, UI);
  if (el caso cubre un umbral de NFR-001?) then (si)
    :Anadir el modelo de carga: variables y\nla ausencia de cifra declarada;
  else (no)
  endif
}
partition "Revisar" {
  :Comprobar que todo UC-NNN, NFR-NNN,\nCON-NNN y AC-NNN tiene al menos un caso;
  :Registrar la arista Tests de cada caso nuevo;
}
:Persistir Document Control, Test Scope,\nTest Case Catalog, Test Data, Traceability;
stop
@enduml
```

### Rango de riesgo de cada grupo de ideas

Dieciséis grupos, ordenados por exposición descendente y sin saltos de orden. La columna «Aterriza en» nombra el `TC-NNN` que ejerce el requisito de destino. La exposición es el producto de las dos columnas anteriores.

| Rango | Grupo de ideas | P | I | Exp. | Aterriza en | Falla silenciosa que persigue |
|---|---|---|---|---|---|---|
| 1 | El nivel de permiso se obtiene de una fuente que el cliente controla | 5 | 5 | 25 | TC-057, TC-060 | Un valor escrito en la petición resuelve hacia «RRHH»: ninguna pantalla lo delata y todas las rutas de RRHH quedan abiertas |
| 2 | Las cuatro propiedades de AC-005 con la red caída | 4 | 5 | 20 | TC-004 a TC-008, TC-061 | La marca duplicada, la hora de reconexión y el hueco por techo agotado no se ven en pantalla |
| 3 | La marca lleva la hora del clic y no la de recepción | 4 | 4 | 16 | TC-004, TC-006 | Una marca sellada por el servidor parece una marca válida y registra algo que no ocurrió |
| 4 | No hay rastro donde NFR-003 no lo pide, y es íntegro donde sí | 4 | 4 | 16 | TC-009, TC-024, TC-033, TC-037, TC-040, TC-048, TC-058 | Un registro de auditoría de más no rompe ninguna pantalla; uno de menos tampoco |
| 5 | Un empleado no alcanza los datos ni las acciones de otro | 4 | 4 | 16 | TC-013, TC-026, TC-051 | La pantalla acota y el dominio no: el defecto solo aparece llamando al servicio |
| 6 | Primer uso sin ayuda: AC-001 y SS-U-10 | 4 | 4 | 16 | TC-001, TC-055 | El empleado duda y alguien del equipo explica: el criterio falla y la ejecución se anota como completada |
| 7 | La acción auditada y su rastro son atómicos | 3 | 5 | 15 | TC-023, TC-058 | La acción ocurre y el rastro no queda, o el rastro queda de una acción que se revirtió |
| 8 | El dato del empleado se proyecta y nunca se copia | 3 | 4 | 12 | TC-016, TC-017, TC-050, TC-059 | Una copia silenciosa sirve datos viejos y el directorio parece correcto hasta que alguien cambia un teléfono |
| 9 | «Sin red», «sin resultados» y «sin datos» no se confunden | 4 | 3 | 12 | TC-016, TC-018, TC-019, TC-022, TC-064 | Un directorio vacío y un AD caído se ven igual: el actor lee «no hay compañeros» |
| 10 | La ventana del mes y la hora repetida de octubre | 3 | 3 | 9 | TC-044, TC-045, TC-047 | Una ventana calculada en UTC pierde la última hora del mes y el CSV parece completo |
| 11 | Un clic es un acto: ni se pierde ni se duplica | 3 | 3 | 9 | TC-005, TC-011 | Dos clics se leen como uno, o uno como dos |
| 12 | Un solo banner, y su ausencia es un estado legítimo | 3 | 3 | 9 | TC-034, TC-038, TC-041, TC-062 | Dos noticias marcadas a la vez, o el banner promocionando la siguiente sin que RRHH la marcara |
| 13 | La validación rechaza lo vacío y no inventa límites | 3 | 2 | 6 | TC-035, TC-039 | Un límite de longitud que nadie declaró rechaza el comunicado largo de RRHH |
| 14 | La categoría admite vacío y no es un permiso | 2 | 3 | 6 | TC-049, TC-050, TC-051 | Una regla que lea la categoría para decidir algo pasa todos los demás casos |
| 15 | La capa visual implementa el diseño y sus cuatro propiedades | 3 | 2 | 6 | TC-054 | El portal funciona y no se reconoce el diseño obligatorio |
| 16 | Un mes sin marcas es un resultado y no un error | 2 | 2 | 4 | TC-045 | Un CSV sin filas se rinde como fallo de la exportación |

**El grupo 6 se ejerce en dos casos y ninguno de los dos basta solo.** `TC-001` recorre la secuencia completa en el dominio y `TC-055` la observa sin formación previa; el criterio que decide `AC-001` es la segunda mitad, y por eso `TC-055` es el caso que lo decide aunque el dominio ya esté probado. Ninguno de los dos es «el caso de `AC-001`»: ver «Por qué AC-001 no tiene un caso propio». `TC-055` está **Blocked** y su bloqueo es de reclutamiento, no de arnés.

**La fórmula del CSV no tiene grupo propio en esta tabla y sí caso.** Un campo que empieza por `=` se ejecuta al abrir el fichero y no al generarlo, de modo que la prueba del contenido no lo ve: la idea entró por el grupo 9 —los estados que se confunden— y su caso es `TC-063`, con el fixture `CSV-01`. No se le asigna rango propio porque su probabilidad es baja y su impacto no alcanza el valor de un stakeholder declarado: no corrompe ningún dato del portal, expone la máquina de quien abre el informe.

### Modelo de carga de los dos umbrales de NFR-001

NFR-001 declara dos latencias y ninguna otra magnitud. Lo que sigue traduce esas dos latencias a una medición ejecutable y declara, por separado, qué variables **no** están declaradas: una cifra de concurrencia o de tamaño que este documento inventara sería alcance que nadie pidió, y el modelo de carga es el sitio donde esa invención se cuela primero.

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
| Tamaño del catálogo de noticias en la medición | `[ASSUMPTION — requires validation]` 50 noticias publicadas | Nada en el alcance declara cuántas noticias hay. El valor sirve para que la medición sea reproducible y **no** es un requisito: si RRHH publica más, la medición se repite con ese número y el umbral no cambia |
| Percentil | Ninguno: aplica a toda carga medida | SS-P-05 declara expresamente que NFR-001 no fija percentil y el documento no lo añade |
| Usuarios concurrentes | **No declarado** | NFR-001 fija latencia, no caudal. La población de 200 empleados no es una cifra de concurrencia y usarla como tal sería inventar la variable |
| Tamaño de página y de respuesta | **No declarado** | NFR-001 no lo fija; SS-P-04 lo declara ausente para el CSV y la misma ausencia aplica aquí |

**Cómo se mide, y qué invalida la medición.** Tres repeticiones por página, la mediana como valor informado, y el registro de las tres: una sola toma no distingue una página de 2,9 s de una de 3,4 s con la red compartida. Se invalida la medición hecha sin el sustituto en pie, la hecha con el navegador en modo desarrollo, y la que se toma durante el régimen de reintento —medir el reintento contra un segundo declararía fallado un comportamiento que CON-022 ordenó, que es exactamente lo que SS-P-06 prohíbe—.

**[RECOMMENDATION — requires CR]** Si RRHH necesita un tiempo máximo de descarga del informe mensual, o Infraestructura necesita conocer el caudal que el portal debe sostener en la ventana de 7:00 a 19:00, eso son dos requisitos nuevos del stakeholder: NFR-001 no los declara y SS-P-04 declara la primera ausencia como tal. Mientras no se declaren, la prueba mide latencia de una sesión y no caudal, y ninguna cifra de concurrencia se escribe en este documento.

### Lo que esta cobertura hereda del grafo

**Las aristas `Tests` de este documento sostienen el mapeo de cada idea a su caso.** Son las que este rol lee y recorre, ninguna está en sospecha, y por eso el mapeo idea → `TC-NNN` no depende de nada pendiente. Las 64 filas de `## Traceability` son la lista; cada una se registró con `model_add_trace` al persistirla.

**Las aristas `Realizes` de `UC-NNN` a `COMP-NNN` son del System Analyst y varias aparecen marcadas en sospecha.** No son mías y no las toco; lo que sí hago es no construir sobre ellas en silencio, porque explican dos cosas que de otro modo se leerían como defectos de prueba:

- **`COMP-005` no está en el árbol entregado.** Ese hecho, más la marca de sospecha de las cuatro aristas `Realizes` que apuntan a él (`UC-002`, `UC-005`, `UC-006`, `UC-007`), es la razón por la que `TC-028` a `TC-043` se declaran **no ejecutables en esta fase** y no `Blocked`: no falta el arnés, falta el incremento. Un caso Blocked nombra una pieza del arnés que su dueño puede levantar; estos dieciséis nombran un módulo que no se ha construido. Es también la razón por la que `TC-058`, `TC-062` y `TC-064` están diseñados y no ejecutables.
- **Las aristas hacia `COMP-004` y `COMP-006` en sospecha** no cambian ningún veredicto ejecutado —los 18 Pass se sostienen en los contratos `INT-002` a `INT-010` y no en la arista de componente— pero sí cambian la lectura de la cobertura: si `COMP-004` deja de realizar `UC-001`, el caso que lo ejercita no pierde su arista `Tests` y sí pierde su punto de observación.

**Lo que este documento no hace con esa marca.** No la retira, no la confirma y no la traslada a un `TC-NNN`: su dueño es el System Analyst, y el Development Case fija que una arista en sospecha al cierre de la fase es un Major `trace-gap` contra el artefacto que la declara. Lo que aporta este rol es el efecto medido: cuatro de los diez casos de uso tienen sus casos de prueba sin incremento.

**Los grupos de riesgo 1 y 2 no dependen de ninguna arista en sospecha.** Se ejercen sobre `COMP-002` y `COMP-004`, cuyos contratos están entregados. Los grupos 8 y 9 sí dependen de `COMP-005`, y por eso los casos de noticias no aportan veredicto en esta iteración por mucho presupuesto de prueba que se les diera.

### Ejecución de la prueba de arquitectura — Elaboración iteración 2

**Entrada a la ejecución, comprobada.** El trabajo `Pruebas` de `.github/workflows/ci.yml` ya no declara éxito sin ejecutar nada: la rama de cero proyectos de prueba sale con `exit 1` y nombra la pieza que falta, que es lo que `Issue #3` pedía. Sobre `main` el árbol no contiene el prototipo —solo el andamiaje de `Portal.Web` y `tests/Portal.Harness`—, así que `main` no es el árbol de esta prueba. El árbol que porta el incremento es `feature/E1-R005`, y sobre él la CI registra run `47315463973` en `success` con su proyecto de prueba invocado.

**Humo: superado.** El árbol compila, su proyecto `tests/Portal.Tests` está referenciado y la CI lo ejecuta. La prueba detallada procede. La rama de integración `iteration/E1` sigue sin ejecución de CI porque no ha recibido ninguna fusión: el incremento no está integrado, y eso es `Issue #2` — no una condición de esta ejecución, pero sí un límite que se declara abajo.

**Puntos de observación alcanzables hoy, y los que no.** Alcanzables: los contratos `INT-001`, `INT-002`, `INT-003`, `INT-004`, `INT-005` y `INT-006` a `INT-010`, la cola de reintento como unidad con enviador y reloj inyectables, el almacén en proceso, y la proyección del directorio. No alcanzables: la medición en navegador —no hay banco de medida—, la lectura en pantalla de los estados vacíos —la capa visual no tiene prueba—, PostgreSQL 18 —sustituido por el almacén en proceso, y `CON-008` impide que la CI ejecute migraciones— y la persona real.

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

**`#5` — la cola de reintento, resuelto, y con él `AC-005`.** `CLS-008` existe como `ReintentoDeFichaje`, con `IEnviadorDeFichaje` y `TimeProvider` inyectables, y `tests/Portal.Tests` referencia `Portal.Web`. Las tres situaciones que el defecto nombra se ejercen sin red real: los tres primeros métodos de caja negra cubren el corte que se restablece, el techo agotado y la conservación del instante del clic; los dos de caja blanca cubren el éxito al primer intento y las dos orillas exactas del techo de cinco minutos. `TC-004` a `TC-008` dejan de estar Blocked.

**`#4` — la identidad, corregido a medias.** Lo que el dictamen de ADR-007 ordenaba y el árbol cumple: el proveedor sustituto se retiró sin declarar tipo, `Program.cs` registra `AgregarIdentidadDelPortal` y `IdentidadDelPrincipal`, y el nivel se deriva de los claims del principal validado. `TC-057` pasa con la comprobación que el dictamen exige —se **envía** la cabecera delatora y se exige nivel empleado— y no por buscar el nombre en el código. Lo que no está hecho es la segunda mitad del mismo dictamen: `ServicioDeIdentidad.cs` sigue registrando `ValidateAudience = false`. Eso abre `TC-065`, abajo.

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

**`TC-025` no es una regresión y no se le inventó severidad.** Es el mismo defecto que la iteración 1 registró, con la diferencia de que su mitad de la categoría ya está corregida: lo que la iteración 1 veía como un defecto único en dos rutas es hoy un defecto de una sola ruta, y esta ejecución la señala con su propia issue para que la corrección no se dé por terminada con la mitad hecha.

#### Veredicto por caso

| Veredicto | Cuenta | Casos |
|---|---|---|
| Pass | 25 | TC-001, TC-002, TC-004, TC-005, TC-006, TC-007, TC-008, TC-009, TC-011, TC-012, TC-013, TC-016, TC-017, TC-020, TC-023, TC-024, TC-026, TC-044, TC-045, TC-047, TC-048, TC-049, TC-050, TC-051, TC-052, TC-057 |
| Fail | 3 | TC-025, TC-060, TC-065 |
| Blocked | 31 | TC-003, TC-010, TC-014, TC-015, TC-018, TC-019, TC-021, TC-022, TC-027, TC-028 a TC-043, TC-046, TC-053, TC-054, TC-055, TC-056 |
| Diseñado sin veredicto | 6 | TC-058, TC-059, TC-061, TC-062, TC-063, TC-064 |

**Los 25 Pass y el método que ejerce cada uno.** Un Pass sin método ejecutado que lo sostenga no se declara.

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

**Los 31 Blocked, agrupados por la pieza que falta.**

| Grupo | Casos | Pieza que falta | Dueño |
|---|---|---|---|
| Medición en navegador | TC-003, TC-010, TC-021 | No hay banco de medida de `navigationStart` a `load` ni de la pulsación a la confirmación | Integrator |
| Capa visual sin prueba | TC-018, TC-019, TC-022, TC-054 | `Portal.Tests` referencia ya `Portal.Web`, pero ninguno de sus once ficheros ejerce una página, una vista ni `localStorage` | Implementer |
| Rutas de RRHH y sesión | TC-014, TC-015, TC-046, TC-053, TC-056 | Los recorridos completos sobre otros empleados, la exportación desde nivel empleado, el reinicio y la sesión caducada | Implementer |
| Molde único y primer uso | TC-027, TC-055 | `TC-027` necesita la ruta de noticias; `TC-055` necesita participante y observador | Implementer · Transition |
| Noticias | TC-028 a TC-043 | `Portal.News` **está** en el árbol con `ServicioEditorial`; lo que falta es el guion de prueba de UC-002 y del ciclo editorial. El bloqueo cambió de causa: ya no falta el incremento | Tester |

**Lo que cambió en el catálogo de bloqueos respecto de la iteración anterior.** De los 19 Blocked previos, cinco grupos se han movido: `TC-004` a `TC-008` pasan a Pass porque la cola de reintento existe y está probada; `TC-013`, `TC-025`, `TC-052`, `TC-057`, `TC-026` y `TC-051` pasan a veredicto con su caso; y los dieciséis casos de noticias dejan de ser «no ejecutables en esta fase» para ser Blocked, porque el módulo que les faltaba ya está. Ningún caso ha cambiado de dueño ni de punto de observación.

#### Lo que la ejecución deja sin verificar

**`AC-005` deja de estar inejecutable, y eso se mide con precisión.** Las cuatro propiedades que el criterio enuncia se ejercen ahora sin red real: no se pierde (`Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse`), conserva la hora del clic (`El_instante_registrado_es_el_del_clic_y_no_el_del_ultimo_intento`), no se duplica (`TC-005`, una sola marca tras cinco intentos con la misma clave) y respeta el techo (`Pasados_cinco_minutos_cesa_y_no_escribe_ninguna_marca`). Lo que sigue sin ejercerse es la pulsación que sobrevive a una **recarga del navegador**: eso es `TC-061`, está diseñado y depende de un guion sobre `localStorage` que la capa visual no tiene.

**`NFR-001` sigue sin medirse.** Ni la carga de página ni la operación de fichar. `TC-003` y `TC-010` requieren navegador y red de referencia, y no hay medida que reportar. Una cifra aquí sería inventada.

**`AC-001`, `AC-002`, `AC-003` y `AC-004` no se declaran cumplidos.** `TC-055` está Blocked por reclutamiento; `TC-036` y los casos de noticias están Blocked; `TC-021` necesita un participante y una medición. `AC-002` y la adopción de `AC-004` pertenecen además a Construction y a la población real.

**Ningún criterio de aceptación se declara verificado.** Este documento declara qué caso lo ejerce, con qué evidencia y en qué estado, no un veredicto sobre el criterio.

#### El límite que esta ejecución no puede cruzar

La prueba corre sobre `feature/E1-R005` porque es el único árbol que porta el prototipo. `iteration/E1` no ha recibido ninguna fusión y `PR #1` sigue abierto con cambios pedidos: **lo que se ha ejecutado no es el incremento integrado, es la rama candidata**. La diferencia importa para quien lea este veredicto: un `success` sobre la rama candidata no dice nada sobre el árbol que la línea base congelaría, y `Issue #2` porta esa compuerta. Si la fusión cambia el árbol, la prueba se repite sobre `iteration/E1` y sus veredictos se re-emiten.

## Test Case Catalog
Cada caso lleva su precondición, su dato, el resultado esperado con su criterio de paso y de fallo, y el punto de interfaz sobre el que se observa.

**El catálogo tiene 64 casos y 57 veredictos.** `TC-001` a `TC-057` se ejecutaron o se declararon bloqueados en esta iteración; `TC-058` a `TC-064` se acuñan en esta pasada, entran en el ciclo de vida en `Disenado` y **no tienen veredicto**: no se han ejecutado y no se cuentan entre los 22 casos ejecutados ni entre los 19 bloqueados. Su veredicto es del Test Evaluation Summary de la iteración en que su pieza exista.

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

### Ideas, valores límite y resultado esperado por caso

Cada bloque enuncia la falla que el caso persigue, los valores límite en las dos orillas y el resultado esperado con el punto donde se observa.

**Cómo leer los límites.** «En el límite» es el valor que el requisito declara; «pasado el límite» es el primero fuera de él. Un caso que solo prueba el valor del medio no distingue un umbral de un número redondo.

#### UC-001 Fichar Entrada/Salida — el grupo de riesgo más alto

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-001 | Una pulsación produce una sola marca y la respuesta no se marca como reintento | Marcas del día: 0 → 1 (entrada) → 2 (salida) → 3 intento | Exactamente dos filas en la base de prueba para el día; la respuesta de la inserción con clave nueva lleva `EsReintento` falso (BD, `INT-002`) |
| TC-002 | Tras la salida no se ofrece un tercer fichaje en el día | Transición entrada → salida → intento de segunda entrada | `TipoEsperado` devuelve nulo tras la salida; la página no ofrece botón (BD, UI) |
| TC-003 | La carga se mide en el cliente, en el punto que SS-P-05 fija, y el régimen de reintento queda fuera | Umbral 3 s: la medición se informa con su valor, no como «pasa» o «falla» | `load` menos `navigationStart` por página, tres tomas con su mediana (navegador de medida) |
| TC-004 | La hora que se guarda es la del clic y no la de recepción; se conserva a través del reintento | Reloj del cliente: en hora, adelantado 12 min (`CLK-01`), retrasado 12 min | La marca guardada difiere de la hora del servidor en exactamente el desvío del cliente; el reintento no la recalcula (BD, `INT-002`) |
| TC-005 | El mismo POST repetido con la misma clave no crea una segunda marca | Repeticiones: 1 → 2 → 5 de la misma clave | Una sola fila con esa clave tras las cinco repeticiones; las cinco respuestas devuelven la misma marca (BD) |
| TC-006 | Con la red caída y restablecida dentro de la ventana, la marca no se pierde | Corte: 4 min (`NET-01`) — dentro del techo | Existe una marca con la hora del clic y no con la de la reconexión (BD, `INT-002`) |
| TC-007 | Pasado el techo de 5 min no se escribe ninguna marca, ni siquiera tardía | Corte: 6 min (`NET-02`) — pasada la orilla | Cero marcas del día para esa pulsación; el día queda en progreso y el histórico no inventa la salida (BD, UI) |
| TC-008 | Tres cortes dentro de la ventana consumen la cola sin perder ni duplicar | Cortes: 3 de 40 s (`NET-03`) | Una sola marca, con la hora del primer clic, y la cola vacía en `localStorage` al confirmar (BD, `localStorage`) |
| TC-009 | El fichaje del empleado no escribe rastro de auditoría, ni uno | Filas de auditoría antes y después: 0 → 0 | Cero filas en ambos moldes tras entrada y salida (BD) |
| TC-010 | La operación de fichar responde en menos de 1 s de la pulsación a la confirmación renderizada, con red disponible | Umbral 1 s; el reintento **no** se mide contra él (SS-P-06) | Tiempo de la pulsación al renderizado de la confirmación, tres tomas con su mediana (navegador de medida) |
| TC-011 | Dos pulsaciones distintas del mismo empleado son dos actos y no se pisan | Claves: distintas en dos pulsaciones separadas → dos marcas; misma clave → una | Dos filas con identificadores distintos y dos instantes distintos (BD) |
| TC-061 | La pulsación pendiente sobrevive a una recarga de la página y el reintento la retoma, sin perderla ni duplicarla | Recarga con la pulsación sin confirmar, y navegación fuera y vuelta, dentro de los cinco minutos | La pulsación sigue en `localStorage` con su clave y su hora sellada; una sola marca con la hora del clic (`localStorage`, BD) |

**La idea que ordena este grupo.** De las cuatro propiedades de AC-005, tres fallan en silencio: una marca duplicada no se ve en la pantalla porque la confirmación aparece una vez, una hora de reconexión parece una hora válida, y un hueco por techo agotado parece un día sin fichar. Por eso ninguna de las tres se verifica leyendo el código ni mirando la pantalla, y por eso el grupo no comparte un solo caso.

#### UC-002 Leer Noticias

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-028 | Las noticias despublicadas no aparecen para el empleado, y las publicadas sí | Publicadas 0 → 1 → 50; despublicadas intercaladas | La lista contiene exactamente las publicadas (UI, `INT-003`) |
| TC-029 | El orden es por fecha descendente, no por orden de inserción | Fechas: la más antigua insertada la última | El primer elemento de la lista es la noticia con fecha mayor, aunque se haya insertado primero (UI) |
| TC-030 | El filtro por categoría devuelve solo esa categoría y «Todas» las devuelve todas | Categorías: cada una de las cuatro; una sin noticias | El conjunto filtrado coincide con la categoría elegida; «Todas» restituye el total (UI) |
| TC-031 | El cuerpo de una noticia se lee completo y no se trunca | Cuerpo de una línea y cuerpo largo `[ASSUMPTION — requires validation]` sin límite declarado | El texto mostrado es igual al guardado; ningún requisito declara límite y ningún límite se impone (UI, BD) |
| TC-032 | Ninguna promoción automática: sin bandera de RRHH no hay banner | Noticias publicadas: 0 destacadas → 1 destacada → ninguna | Con cero marcadas no aparece banner; el estado no se rellena con la más reciente (UI, SS-F-12) |
| TC-064 | Los tres vacíos —sin noticias, sin noticias en la categoría elegida, y sin conexión— no comparten texto ni apariencia | Cero publicadas · ningunas en la categoría · red caída (`NET-01`) | Tres textos y tres acciones distintas entre sí; «sin conexión» nunca se lee como «no hay noticias» (UI, `FR-012`) |

#### UC-003 Buscar Compañeros — el hueco de AD es el riesgo declarado

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-016 | Un AD que no responde no se rinde como un directorio sin compañeros | AD caído · AD con cero coincidencias | `EstadoDelDirectorio.Indisponible` y ninguna ficha; el texto en pantalla no es el del estado vacío (dominio, UI) |
| TC-017 | Un atributo vacío llega vacío y la persona no desaparece | Puesto vacío (`DIR-02`), extensión vacía (`DIR-03`), ambos (`DIR-04`) | Los tres compañeros siguen en el resultado con el campo a nulo; ninguno se filtra (dominio, UI) — es R001 ejercido |
| TC-018 | El estado «sin coincidencias» es distinto del estado «AD caído» | Criterio que no casa con nadie · AD caído | Dos textos y dos acciones distintas; el actor distingue «no hay red» de «no hay resultados» (UI, SS-U-13) |
| TC-019 | Nada del directorio ni de las noticias queda en el cliente | `localStorage` antes y después de recorrer ambas pantallas | Solo la pulsación pendiente de fichaje, y vacío si no hay ninguna (navegador, SS-I-05, SS-D-09) |
| TC-020 | Los tres criterios de FR-009 y el cuarto control filtran sobre la proyección | Nombre con distinta capitalización · departamento · oficina · categoría vacía | Cada criterio reduce el conjunto al esperado; la categoría filtra sobre un dato del portal y no sobre un atributo de AD (dominio, UI) |
| TC-021 | Un empleado localiza teléfono o email en menos de 10 s | Umbral 10 s, medido desde la apertura del directorio | Tiempo del recorrido más corto, con y sin filtro, con un participante (observación, AC-003/SS-P-03) |
| TC-022 | El directorio indisponible ofrece reintentar y vuelve al estado con resultados | AD caído → reintentar con AD en pie | La pantalla pasa de indisponible a fichas sin recargar ni pedir de nuevo el criterio (UI) |
| TC-059 | La ficha es una proyección del directorio y no una caché: un atributo cambiado se ve en la lectura siguiente | El mismo teléfono leído dos veces con valores distintos (`DIR-07`) | La segunda lectura muestra el valor nuevo sin reinicio ni proceso intermedio; la base solo guarda el par id de AD → categoría (UI, BD) |

#### UC-004 Consultar Fichajes — la acotación por dueño es el defecto vivo

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-012 | El histórico del mes en curso trae los días del propio empleado con su estado | Mes con 0 marcas · 1 día · 22 días (`CAL-01`) | Una fila por día con entrada, salida, horas y estado (dominio, UI) |
| TC-013 | Con sesión de nivel empleado, pedir el mes de otro empleado no devuelve nada | Sujeto: el propio · el de otro empleado | Rechazo o lista vacía; nunca las marcas de otro. **Hoy falla: `Issue #6`** (dominio) |
| TC-014 | RRHH ve el mes de cualquier empleado y solo el periodo que pide | Periodo: mes en curso · mes anterior · un día | Las filas corresponden al empleado y al periodo pedidos (UI) |
| TC-015 | RRHH pide un empleado que no se resuelve en AD y el portal lo informa | Empleado existente · identificador inexistente | Aviso explícito; no un histórico vacío que se lea como «no fichó» (UI) |

#### UC-005, UC-006, UC-007 Ciclo editorial — dos formas de auditoría

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-033 | Publicar escribe un registro con autor y hora y **sin** valor anterior ni motivo | Filas de auditoría: 0 → 1 | Un registro de forma común; ninguna columna de valor anterior ni de motivo con contenido (BD, `INT-005`) |
| TC-034 | Marcar como destacada retira el destacado de la anterior en la misma transacción | Destacadas: 0 → 1 → 2 marcas sucesivas | Exactamente una noticia con la bandera después de la segunda marca (BD, UI) |
| TC-035 | La validación rechaza lo vacío y no impone límites que nadie declaró | Título, cuerpo, categoría y fecha: vacío · un carácter · texto largo sin límite declarado | El envío vacío se rechaza señalando el campo; el texto largo se acepta (UI, BD) |
| TC-036 | RRHH publica sin asistencia técnica | Ejecución completa | Noticia publicada sin que nadie del proyecto intervenga (observación, AC-002/SS-U-11) |
| TC-037 | Cada edición deja **su propio** registro: tres ediciones, tres registros | Ediciones: 0 → 1 → 3 | Tres registros con su autor y su hora, no uno con la versión final (BD) |
| TC-038 | Quitar el destacado deja el banner fuera y no promociona ninguna otra | Destacadas: 1 → 0 | Cero banderas; la pantalla no muestra banner y no elige la siguiente (BD, UI) |
| TC-039 | Editar valida igual que publicar y una edición rechazada no produce registro | Edición que deja el cuerpo vacío | Rechazo con el campo señalado y cero registros nuevos de edición (BD, UI) |
| TC-040 | Despublicar escribe su registro y **no** borra el registro de la noticia | Estado: publicada → despublicada | Una fila de noticia con estado despublicada y un registro de auditoría; nada eliminado (BD) |
| TC-041 | Despublicar la destacada retira el banner y no promociona la siguiente | Despublicar con y sin bandera | Sin bandera tras la operación en los dos casos (BD, UI) |
| TC-042 | Despublicar dos veces no produce un segundo registro | Despublicar una noticia ya despublicada | Aviso de que no hay nada que despublicar y cero registros nuevos (BD, UI) |
| TC-043 | No existe acción de borrado en ninguna pantalla ni proceso de purga | Recorrido de todas las pantallas de administración | Ningún control de borrado; ninguna noticia desaparece de la base (UI, BD, SS-F-10) |
| TC-058 | En las cuatro rutas auditadas restantes un fallo del rastro deja la acción confirmada y el rastro no, o al revés | Rastro sano · rastro que falla, en cada una de las cuatro rutas | Las cuatro abortan enteras: estado previo intacto y ninguna fila de rastro huérfana (BD, `INT-005`) |
| TC-062 | Dos sesiones de RRHH dejan dos banners, o el banner promociona una noticia que nadie marcó | Concurrencia de dos sesiones sobre publicar, editar y despublicar | Exactamente una bandera tras dos marcaciones y cero tras despublicar (BD, UI) |

**Las dos formas de auditoría, y por qué necesitan casos separados.** `TC-033`, `TC-037` y `TC-040` miran la **forma** del registro y `TC-027` mira la **atomicidad** solo en `UC-009`. `TC-058` extiende la atomicidad a las cuatro rutas restantes: es donde un molde único de auditoría, o una transacción que no abarca las dos escrituras, deja de ser invisible.

#### UC-008 Exportar el Informe Mensual en CSV

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-044 | La ventana del mes va de 00:00:00 del primero a 23:59:59 del último en Europe/Madrid, y las marcas se escriben en hora local | Bordes: 00:00:00.000000 del día 1 (`CAL-01`) · 23:59:59 del último · 00:00:00 del día 1 siguiente | El primer borde entra, el último entra, el del mes siguiente no; las horas del fichero son las locales (CSV) |
| TC-045 | Un mes sin marcas es un resultado válido y no un error | Filas: 0 (`CAL-02`) | El fichero llega con la línea de cabecera y sin filas de datos; no hay error (CSV) |
| TC-046 | La exportación solo la alcanza RRHH y no escribe rastro | Nivel: empleado · RRHH | Con nivel empleado la ruta se rechaza; con RRHH el fichero llega y las filas de auditoría no cambian (CSV, BD) |
| TC-047 | Las dos marcas de la hora repetida de octubre son instantes distintos y el CSV las distingue | 02:30 del 25 de octubre de 2026, dos veces (`CAL-03`) | Dos filas distinguibles entre sí y cada una con su hora local; ninguna ambigua ni duplicada (CSV) |
| TC-063 | Un campo que empieza por `=`, `+`, `-` o `@` no se evalúa como fórmula al abrir el informe | Los cuatro caracteres en las dos columnas de texto libre (`CSV-01`) | Los cuatro llegan como texto literal y se leen tal cual en la hoja de cálculo (CSV) |

**Por qué `TC-063` no es una variante de `TC-044`.** `TC-044` prueba el entrecomillado de RFC 4180 ante coma y comilla, que es corrección del fichero. `TC-063` prueba lo que ocurre **al abrirlo**: el fichero es correcto y el daño lo produce el consumidor declarado del informe, que es una hoja de cálculo. Ninguna prueba del contenido del fichero lo ve.

#### UC-009 Corregir o Insertar un Fichaje — la única ruta con dos escrituras

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-023 | Si el rastro falla, la marca no se confirma: la transacción revierte entera | Rastro sano · rastro que falla | Con `AuditoriaQueFalla` la operación lanza y el día queda en progreso sin la salida; cero marcas escritas (BD, `INT-005`) |
| TC-024 | La corrección escribe marca y rastro con autor, hora, valor anterior y motivo | Valor anterior: marca ausente (inserción) · marca presente (corrección) | Un registro de forma de corrección con los cuatro campos; el día pasa a corregido (BD, UI) |
| TC-025 | Sin motivo, o con un empleado que no se resuelve, no se escribe nada | Motivo: vacío · un carácter. Empleado: existente · inexistente | Rechazo en los dos casos de fallo y cero marcas y cero registros. **La mitad del empleado inexistente hoy falla: `Issue #7`** (BD) |
| TC-026 | Un empleado no puede corregir un fichaje | Nivel: empleado · RRHH | Con nivel empleado, acceso denegado; con RRHH, la operación procede (dominio, `INT-002`) |
| TC-027 | Las cinco rutas auditadas no comparten molde: solo la corrección lleva valor anterior y motivo | Las cinco rutas ejecutadas en secuencia | Cuatro registros de forma común sin esos campos y uno de forma de corrección con ellos (BD) |

**Lo que `TC-027` no ejerce y `TC-058` sí.** `TC-027` mira la forma del registro, no la atomicidad: un molde único aparecería como columnas opcionales en una sola tabla y se detectaría, pero una escritura que no abarca las dos operaciones no aparece. Esa mitad es `TC-058`.

#### UC-010 Asignar la Categoría de un Trabajador

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-048 | La categoría se une a la proyección de AD y su asignación escribe un registro sin motivo | Categoría: vacía → un valor | La ficha muestra la categoría; un registro de forma común con autor y hora y sin motivo (BD, UI) |
| TC-049 | Dejar la categoría vacía es un valor y no un error | Valor asignado → borrado | La ficha vuelve a vacío y la operación no falla; un registro más (BD, UI) |
| TC-050 | El portal no escribe en AD y no guarda ningún campo del empleado | Contrato de atributos · esquema de la base | Ninguna operación de escritura en el contrato; ninguna columna con nombre, puesto, departamento, oficina, email ni extensión (contrato, DDL) |
| TC-051 | Un empleado no puede asignar categorías | Nivel: empleado · RRHH | Con nivel empleado, acceso denegado (dominio) |
| TC-052 | Un empleado que no se resuelve en AD no admite categoría | Identificador inexistente | Rechazo, cero filas de categoría y cero registros. **Hoy falla: `Issue #7`** (BD) |

**`TC-050` y `TC-059` responden a dos preguntas distintas.** `TC-050` comprueba que la escritura no existe en el contrato ni en el esquema, que es el criterio literal de `CON-012`. `TC-059` comprueba que la lectura es una proyección: una caché en memoria devolvería datos viejos sin violar el esquema, y por eso la primera no implica la segunda.

#### Autenticación, sesión y niveles de permiso

| TC | Ideas, por riesgo | Valores límite | Resultado esperado y dónde se observa |
|---|---|---|---|
| TC-053 | Tras un reinicio del proceso, lo ya confirmado al empleado sigue ahí | Marca confirmada → reinicio → lectura | La marca sigue presente y el portal vuelve a servir sin intervención (BD, UI) |
| TC-054 | La capa visual implementa el diseño obligatorio y sus cuatro propiedades | Contraste AA · foco visible · objetivos ≥ 40 px · teclado | Las cuatro propiedades presentes en las nueve pantallas; ninguna revisión abre hallazgo por un estándar que nadie declaró (UI, SS-U-15) |
| TC-055 | Un empleado completa un fichaje sin formación previa | Primer uso, sin instrucción | La ejecución se completa sin ayuda. Ejerce AC-004, que es la adopción sobre 200 personas (observación) |
| TC-056 | Una sesión caducada se comporta como una que no existe | Token vencido (`ID-03`) | Redirección al login y ninguna acción ejecutada (UI, `INT-001`) |
| TC-057 | Un claim de grupo que no es ninguno de los dos declarados **no** resuelve hacia «RRHH» | Claim desconocido (`ID-04`) · claim de empleado · claim de RRHH | Solo el claim del grupo de RRHH da nivel RRHH. **Hoy falla: `Issue #4`**: el nivel sale de una cabecera del cliente (dominio, `INT-001`) |
| TC-060 | Un claim que solo **se parece** al grupo de RRHH tampoco resuelve hacia el nivel privilegiado | Otra capitalización (`ID-05`) · dos grupos con uno que contiene el nombre (`ID-06`) | Ninguna de las dos variantes da nivel RRHH; solo el claim exacto lo hace (dominio, `INT-001`) |

**`TC-057` prueba el claim que no es ninguno de los dos; `TC-060` prueba el que se le parece.** Una comparación de cadenas laxa acepta un valor que sí se parece, y hay dos formas de parecerse: por capitalización y por subcadena. La corrección de una no corrige la otra, y ninguna de las dos se delata en pantalla.

**El orden de estos seis casos, si el presupuesto no alcanza para todos.** `TC-057` primero, porque mientras `Issue #4` esté presente ningún otro veredicto sobre permisos significa lo que dice. Después `TC-060`, `TC-056`, `TC-053`, `TC-054` y `TC-055`.

### Siete casos que cierran los huecos de cobertura

Los siete casos de esta tabla se acuñan en esta pasada: cada uno toma una idea que ningún `TC-NNN` ejercía y la convierte en un caso con precondición, dato, resultado esperado y punto de observación. **Ninguno se ha ejecutado**, y su estado de diseño no se confunde con un veredicto: entran en el ciclo de vida en `Disenado` y su veredicto es del Test Evaluation Summary.

| TC | Falla que busca | Precondición | Dato | Resultado esperado y dónde se observa | Estado de diseño |
|---|---|---|---|---|---|
| TC-058 | En las cuatro rutas auditadas restantes —publicar, editar, despublicar y asignar la categoría— un fallo del rastro deja la acción confirmada y el rastro no, o al revés. Hoy `TC-023` prueba la atomicidad solo en UC-009 | Noticia existente en el estado previo a la operación, y una categoría ya asignada | `NEWS-01` en borrador, `DIR-01` y actor de nivel RRHH (`ID-02`), con el doble de rastro que falla en cada ruta | Las cuatro rutas abortan: la noticia conserva su estado previo, la categoría anterior queda intacta y no hay fila de rastro huérfana ni huella de una acción revertida (BD sobre los moldes de auditoría y las tablas de noticia y categoría, `INT-005`) | Diseñado. La ruta de categoría es ejecutable contra el almacén; las tres de noticias dependen de `COMP-005`, que no está en el árbol |
| TC-059 | Una caché en memoria del empleado sirve datos viejos y el directorio parece correcto hasta que alguien cambia un teléfono. `TC-050` comprueba que la escritura no existe, que es distinto de que la lectura sea una proyección | Sesión de nivel empleado abierta sobre `DIR-07` con el teléfono A | El teléfono de `DIR-07` cambia a B en el directorio de prueba entre dos lecturas de la misma sesión; después se asigna una categoría a esa persona | La segunda lectura muestra B sin reiniciar el proceso ni ejecutar nada intermedio, y la base contiene únicamente el par id de AD → categoría, ninguna columna del empleado (UI del directorio, BD) | Diseñado. Ejecutable contra el sustituto LDAP y el almacén en proceso |
| TC-060 | Una comparación de cadenas laxa resuelve hacia el nivel privilegiado con un valor que solo se parece al grupo de RRHH, y ninguna pantalla lo delata. `TC-057` ejerce el claim desconocido, que es la variante más obvia y no la única | Emisor OIDC de prueba con los tres tokens construidos | `ID-05` (grupo de RRHH con otra capitalización), `ID-06` (dos grupos, uno cuyo nombre contiene el del grupo de RRHH como subcadena) y un token con dos grupos de los que solo uno es el declarado | Ninguno de los tres resuelve hacia `NivelDePermiso.Rrhh`; solo el claim exacto del grupo de RRHH lo hace, y las cuatro rutas de RRHH quedan fuera de alcance con los tres (dominio, `INT-001`) | Diseñado. Bloqueado mientras el nivel se resuelva desde una cabecera de la petición (`Issue #4`) |
| TC-061 | Un `beforeunload` que limpia el almacenamiento, o una clave regenerada al cargar, pierde el fichaje sin que el empleado vea un error: la pulsación desaparece y el techo de cinco minutos se consume sin reintentar. Ningún caso de `TC-004` a `TC-008` recarga | Pulsación hecha con la red caída (`NET-01`), reintento en curso y sin confirmar | Recargar la página, y navegar fuera y volver, dentro de la ventana de cinco minutos | La pulsación sigue en `localStorage` con su clave y su hora sellada; el reintento la retoma al restablecerse la red y queda una sola marca con la hora del clic, no con la de la reconexión (`localStorage`, BD) | Diseñado. Bloqueado por `Issue #5`: la cola de reintento no tiene punto de costura |
| TC-062 | Dos sesiones de RRHH dejan dos banners, o el banner promociona una noticia que nadie marcó en último lugar. La marca que pierde no deja rastro y «sin banner» es un estado legítimo, así que el defecto se lee como intención de RRHH | Dos sesiones de nivel RRHH (`ID-02`), dos noticias publicadas y ninguna destacada | Marcar A y B como destacadas de forma concurrente desde las dos sesiones; después despublicar la destacada desde una mientras la otra la edita | Exactamente una noticia con la bandera tras las dos marcaciones, y cero banderas tras despublicar, sin que el portal promocione ninguna otra por su cuenta (BD, UI de la portada) | Diseñado. Depende de `COMP-005`, que no está en el árbol |
| TC-063 | Un campo de texto que la hoja de cálculo interpreta como fórmula se ejecuta en la máquina de quien abre el informe. El fichero es correcto y el daño ocurre al abrirlo, así que ninguna prueba del contenido lo ve | `CAL-01` como periodo con marcas, más `CSV-01` | Un título que empieza por `=`, un motivo de corrección que empieza por `+`, y sendos campos que empiezan por `-` y por `@` | Los cuatro campos llegan al fichero como texto literal y se leen tal cual al abrirlo en la hoja de cálculo: ninguno se evalúa como fórmula (CSV abierto en la herramienta) | Diseñado. Ejecutable contra el almacén en proceso |
| TC-064 | El actor lee «no hay noticias» cuando lo que ocurre es que la red no responde, o cree que la categoría está vacía cuando hay noticias en otras. La lista se ve correcta en los tres casos | Tres estados construidos en el sustituto: cero noticias publicadas, noticias solo en categorías distintas de la elegida, y red caída (`NET-01`) | Recorrer la pantalla de noticias en los tres estados | Tres textos y tres acciones distintas entre sí; el estado sin conexión nunca comparte texto ni apariencia con el estado vacío de la lista ni con el de la categoría sin noticias (UI, `FR-012`) | Diseñado. Depende de `COMP-005` y de la capa visual |

**Por qué estos siete y no otros.** Cada uno ataca un requisito ya declarado —`NFR-003`, `CON-012`, `CON-004`, `FR-011`, `FR-008`, `UC-008` y `FR-012`— y ninguno pide comportamiento que el alcance no tenga. Un caso que los cubriera no añade alcance: comprueba el declarado. Los siete estaban enumerados como huecos porque el Test Analyst aportó la idea y no le correspondía acuñar la familia `TC-NNN`; la acuñación es de este rol.

**Cuatro de los siete son de riesgo alto y dos de ellos no tienen ninguna observación posible hoy.** `TC-058` es la mitad de `R006` que `TC-027` no ejerce, y `TC-061` es la forma que toma el fallo de `AC-005` que ningún caso de la familia ejerce. Su veredicto no puede llegar antes de que exista la pieza que cada uno nombra.

**Un caso diseñado no es un caso ejecutado, y estos siete no se suman a los 22 ejecutados.** Se declaran aquí para que el Tester los guionice en `Portal.Tests` en cuanto su pieza exista, y para que el hueco deje de ser una idea y pase a ser una fila con dueño.

### Criterios de aceptación en el catálogo

Los cinco criterios declarados tienen caso, y la columna «Decide» nombra el que lo decide cuando más de uno lo ejerce. Ningún criterio se declara cumplido por tener caso: el veredicto está en el Test Evaluation Summary.

| Criterio | Qué exige | Casos que lo ejercen | Decide | Veredicto hoy |
|---|---|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda de RRHH ni del equipo | TC-001, TC-055 | TC-055 | `TC-001` Pass en el dominio; `TC-055` Blocked, pendiente de participante |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica | TC-036 | TC-036 | Blocked — `COMP-005` no está en el árbol |
| AC-003 | Cualquier empleado encuentra teléfono o email en menos de 10 s | TC-021 | TC-021 | Blocked — medición con participante |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación | TC-055 | TC-055 | Blocked — el porcentaje lo cuenta STK-001 sobre la población real |
| AC-005 | Un fichaje con la red caída hasta 5 min no se pierde, queda con la hora del clic y no se duplica | TC-004, TC-005, TC-006, TC-007, TC-008, TC-061 | los cinco, uno por propiedad | Los cinco Blocked por `Issue #5`; `TC-061` diseñado y sin ejecutar |

**`AC-001` se reparte en dos casos y `AC-005` en seis, y las dos particiones son deliberadas.** `AC-001` enuncia dos cosas —que se ficha, y que se ficha sin ayuda— y cada mitad se observa en un sitio distinto: `TC-001` en el dominio, `TC-055` con un observador que no interviene. `AC-005` enuncia cuatro —no se pierde, lleva la hora del clic, no se duplica, y el techo se respeta— y tres fallan en silencio, así que un solo caso devolvería un rojo sin decir cuál se rompió; `TC-061` añade la quinta forma del fallo, que ninguna de las otras ejerce: la pulsación que se pierde al recargar la página.

**Un caso no se acuña para un criterio de aceptación cuando el criterio es una propiedad del flujo de un caso de uso.** `AC-001`, `AC-003` y `AC-004` son propiedades de `UC-001` y `UC-003`: el Use-Case Model no declara un proceso «fichar sin ayuda» ni «buscar rápido», y un `TC-NNN` que lo tuviera por sujeto inventaría un escenario que el modelo no tiene, repitiendo los pasos del caso que ya lo ejerce. La arista va a los casos existentes.

## Test Data
Los juegos de datos se construyen en los sustitutos y nunca contra los sistemas reales (`CON-014`). El directorio de prueba lleva los huecos desde la primera ejecución: es la única forma de que R001 se manifieste del lado del equipo antes de que aparezca con datos reales.

**Todo juego tiene un caso que lo consume.** Un fixture que ningún caso consume es un dato que nadie comprueba: parece cobertura y no lo es. La tabla de abajo lleva, por juego, el caso que lo ejerce. Seis de ellos —`DIR-07`, `ID-05`, `ID-06`, `CSV-01`, `NEWS-01` y `NEWS-50`— no se han construido todavía: se declaran para que el Tester los levante junto al caso que los consume.

```plantuml
@startuml
title Juegos de datos de prueba - que produce cada uno y que caso lo consume (CON-014, R001, R005, R007)

skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam classBackgroundColor #F5F5F5

package "Directorio de prueba" {
  class "DIR-01 entrada completa" as D1 <<fixture>>
  class "DIR-02 03 04 sin puesto,\nsin extension, sin ambos" as D2 <<fixture>>
  class "DIR-05 06 sin departamento,\nid no ASCII" as D3 <<fixture>>
  class "DIR-07 telefono que cambia\nentre dos lecturas" as D7 <<nuevo>>
}

package "Identidad de prueba" {
  class "ID-01 02 tokens de nivel\nempleado y RRHH" as I1 <<fixture>>
  class "ID-03 token caducado" as I3 <<fixture>>
  class "ID-04 claim desconocido" as I4 <<fixture>>
  class "ID-05 06 claim que se parece\nal de RRHH" as I5 <<nuevo>>
}

package "Reloj, red y mes" {
  class "CLK-01 reloj desviado +12 min" as K1 <<fixture>>
  class "NET-01 02 03 cortes de 4 min,\n6 min y tres de 40 s" as N1 <<escenario>>
  class "CAL-01 02 03 04 mes completo,\nmes vacio, hora repetida, ultimo segundo" as C1 <<fixture>>
}

package "Noticias y CSV" {
  class "NEWS-01 estado previo de una\nnoticia y una categoria" as N01 <<nuevo>>
  class "NEWS-50 50 noticias en\ncuatro categorias" as N50 <<nuevo>>
  class "CSV-01 campos que empiezan\npor = + - @" as CS <<nuevo>>
}

class "TC-001 a TC-011 fichaje\nTC-058 atomicidad" as T1
class "TC-016 a TC-022 directorio\nTC-059 proyeccion" as T2
class "TC-056 TC-057 identidad\nTC-060 variantes" as T3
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

note bottom of N01
  TC-058: sin el estado previo no se distingue
  «la accion se revirtio» de «la accion nunca
  ocurrio».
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
| `ID-04` | Token cuyo claim de grupo no es ninguno de los dos declarados | El camino por el que un privilegio se obtiene sin merecerlo: un claim desconocido **no puede** resolver hacia el nivel RRHH | TC-057, y con él las cuatro rutas de RRHH de TC-023, TC-026, TC-046 y TC-051 | Emisor OIDC de prueba |
| `ID-05` | Token válido cuyo claim de grupo lleva el nombre del grupo de RRHH con otra capitalización | Igual semánticamente, distinto byte a byte: una comparación laxa resuelve hacia «RRHH» | TC-060 | Emisor OIDC de prueba |
| `ID-06` | Token válido con dos claims de grupo, uno el de RRHH y otro cuyo nombre **contiene** el del grupo de RRHH como subcadena | Uno declarado y otro que solo se le parece: la variante que una comparación por subcadena deja pasar | TC-060 | Emisor OIDC de prueba |
| `CLK-01` | Reloj del cliente adelantado 12 minutos | R005: la magnitud del desvío tiene que ser un hecho conocido, no una hipótesis. La marca debe llevar la hora del cliente desviada, no la del servidor | TC-004, TC-006 | Configuración del navegador de prueba |
| `NET-01`, `NET-02`, `NET-03` | Corte de 4 min dentro de la ventana; corte de 6 min que agota el techo; tres cortes de 40 s | Las dos orillas de CON-022 y la cola del reintento, no solo su primera iteración | TC-005, TC-006, TC-007, TC-008, TC-053, TC-061, TC-064 | Control de red del entorno de prueba |
| `CAL-01` | Un mes natural completo: 22 días y 44 marcas, con marcas a las 00:00 del primer día y a las 23:59:59 del último | Los dos bordes del mes natural de `SS-R-07`. Un caso que solo mire un día del medio no prueba la ventana | TC-012, TC-024, TC-027, TC-044, TC-063 | Base de prueba |
| `CAL-02` | Un mes sin ninguna marca | `SS-R-10` y la postcondición de UC-008: el mes vacío es un resultado válido, no un error | TC-045 | Base de prueba |
| `CAL-03` | Dos marcas con la misma hora local en la noche del 25 de octubre de 2026 y distinto instante absoluto | R007: el informe escribe en hora local y la hora repetida existe dos veces al año | TC-047 | Base de prueba |
| `CAL-04` | Una marca en el último segundo del último día del mes | El borde superior de la ventana: `23:59:59` incluye, `00:00:00` del día siguiente no | TC-044 | Base de prueba |
| `NEWS-01` | Una noticia en borrador con su estado previo registrado, y una categoría ya asignada a `DIR-01` | El estado previo contra el que se contrasta qué quedó intacto: sin él no se distingue «la acción se revirtió» de «la acción nunca ocurrió» | TC-058, TC-062 | Base de prueba |
| `NEWS-50` | 50 noticias publicadas en las cuatro categorías, con fechas no monótonas respecto al orden de inserción | El tamaño con el que se mide la carga de la pantalla de noticias. Es el valor marcado `[ASSUMPTION — requires validation]` porque nada en el alcance declara cuántas noticias hay | TC-003, TC-028, TC-029, TC-030, TC-064 | Base de prueba |
| `CSV-01` | Una noticia cuyo título empieza por `=`, un motivo de corrección que empieza por `+`, y sendos campos que empiezan por `-` y por `@` | El primer carácter que una hoja de cálculo interpreta como fórmula: el consumidor declarado del informe es una hoja de cálculo (SS-I-04) | TC-063 | Base de prueba |

**Por qué `ID-05` e `ID-06` son dos y no uno.** El claim desconocido de `ID-04` comprueba que un valor que no es ninguno de los dos declarados no resuelve hacia el nivel privilegiado. Una comparación de cadenas laxa, en cambio, acepta un valor que **sí** se le parece, y hay dos formas de parecerse: por capitalización y por subcadena. Un solo fixture no distingue una de la otra, y la corrección de una no corrige la otra.

**Ningún dato de prueba es una copia de dato real.** El portal no guarda copia del dato del empleado (`CON-012`) y la prueba tampoco: los fixtures se escriben a mano para los sustitutos y no se extraen del AD real, que además el equipo no opera. Un fixture extraído del sistema real introduciría por la puerta de atrás la sincronización que el alcance excluye. Tampoco hay fixture de un AD real ni de un Keycloak real: `CON-014` prohíbe trabajar contra los sistemas reales y `CON-015` sitúa esa validación fuera del equipo.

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

**Los cinco criterios de aceptación llevan arista a un caso, y `AC-001` la lleva doble.** `AC-001` traza a `TC-001`, que ejecuta la secuencia completa de fichar en el dominio, y a `TC-055`, que ejecuta la misma secuencia sin formación previa con un observador que no interviene. El criterio enuncia que el empleado ficha sin ayuda de RRHH ni del equipo de desarrollo: `TC-001` ejerce el «sin RRHH» y `TC-055` el «sin el equipo». Ninguno de los dos lo tiene por sujeto exclusivo y ninguno necesita serlo — ver «Por qué AC-001 no tiene un caso propio» en `## Test Scope`. `AC-002` → `TC-036`, `AC-003` → `TC-021`, `AC-004` → `TC-055`, `AC-005` → `TC-004` a `TC-008` y `TC-061`.

**Los siete casos acuñados en esta pasada trazan al requisito que atacan, y cuatro de ellos trazan además a más de un caso de uso porque la falla que persiguen vive en el molde común.** `TC-058` recorre las cuatro rutas auditadas restantes y por eso nombra los cuatro casos de uso que las declaran; `TC-062` nombra los tres del ciclo editorial porque el destacado concurrente cruza publicar, editar y despublicar. Trazar solo al primero dejaría tres rutas sin caso declarado.

**Los casos transversales trazan al requisito que verifican y no a un caso de uso, y eso es deliberado.** TC-053 verifica la mitad del portal de NFR-002, TC-054 las cuatro propiedades de accesibilidad que el diseño obliga a implementar (SS-U-15, cuyo origen es CON-019), y TC-055 los dos criterios de primer uso y de ejecución sin ayuda. TC-056, TC-057 y TC-060 trazan a CON-004, que es la restricción de autenticación de la que derivan la vigencia del token y los dos niveles de permiso. Ninguno de los cinco es un escenario de un caso de uso, y forzarles un `UC-NNN` de origen inventaría una trazabilidad que no existe.

**Los tres riesgos alcanzados por un caso llevan su arista.** R001 lo ejerce TC-017 con puesto y extensión vacíos construidos en el sustituto; R002 lo ejerce TC-055 con el primer uso sin instrucción previa; R007 lo ejerce TC-047 con las dos marcas de la hora repetida. Ejercer no es retirar: R007 consta retirado por la decisión del Design Model, y el caso queda como su regresión. R003, R004 y R005 no llevan arista `Tests` porque su tratamiento no se ejerce con un caso de este catálogo: R003 es la cola de un gate humano, y R004 y R005 se confrontan por configuración del entorno de prueba y no por escenario.

**Las once rutas de la restricción de sesión no llevan arista propia.** `CON-004` se incluye desde los diez casos de uso, así que su verificación se reparte entre los casos de cada uno; TC-056, TC-057 y TC-060 son los tres únicos que la verifican **como sujeto** y no de paso, y por eso son los tres que trazan.
