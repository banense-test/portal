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

**`#5` — la cola de reintento, resuelto, y con él `AC-005`.** `CLS-008` existe como `ReintentoDeFichaje`, con `IEnviadorDeFichaje` y `TimeProvider` inyectables, y `tests/Portal.Tests` referencia `Portal.Web`. Las tres situaciones que el defecto nombra se ejercen sin red real: los tres métodos de caja negra cubren el corte que se restablece, el techo agotado y la conservación del instante del clic; los dos de caja blanca cubren el éxito al primer intento y las dos orillas exactas del techo de cinco minutos. `TC-004` a `TC-008` dejan de estar Blocked.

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

