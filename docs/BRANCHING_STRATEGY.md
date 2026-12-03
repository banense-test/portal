# Estrategia de ramas y líneas base del Portal

Dueño: Configuration Manager. Este fichero es `config-as-code` de Markdown y se commitea **directo a `main`**, sin pull request: es documentación, no código fuente. `docs/CONTRIBUTING.md` lo apunta y no lo repite.

Aquí viven las **convenciones y las políticas**. Aquí no se registra ningún estado: ni el resultado del CI, ni el sha de un blob, ni qué rama está abierta. Eso se lee de las herramientas del SCM, que son las que lo saben.

## 1. Identificación de los ítems de configuración

Un ítem de configuración es algo que una línea base congela y que una revisión puede comparar. En este proyecto son seis familias, y ninguna más.

| Familia | Ítems | Dónde vive | Convención de nombre | Quién lo escribe |
|---|---|---|---|---|
| Artefactos RUP | Los 16 CORE de la línea base del Development Case, en las fases que los producen | Repositorio de artefactos del proyecto | Nombre canónico del artefacto, sin sufijo de fase, de iteración ni de versión | El rol propietario que fija el Development Case |
| Documentos de repositorio | Esta estrategia; `docs/DEPLOYMENT_STRATEGY.md`; `docs/CONTRIBUTING.md` | `docs/` | Nombre de fichero en mayúsculas y guion bajo, extensión `.md` | Su dueño declarado, en `main` |
| Código fuente | Solución, páginas Razor, subsistemas COMP-001 a COMP-006, configuración con marcadores | `src/` | Ruta que fija el Integrator al levantar el entorno de build | Implementer, sobre su rama `feature/*` |
| Pruebas | Casos de prueba, datos de prueba, sustitutos del emisor OIDC y del directorio | `tests/` | Identificador `TC-NNN` y ruta de la prueba | Test Designer, sobre su rama `feature/*` |
| Automatización y esquema | Flujos de CI; esquema y migraciones de PostgreSQL | `.github/workflows/`; el área de persistencia de `src/` | Ruta del fichero de flujo; nombre de migración ordenado | Integrator (CI); Implementer (esquema) |
| Entrada con autoridad | `docs/inputs/employee-portal-design.html` | `docs/inputs/` | Nombre de fichero tal como lo entregó el stakeholder | Nadie del equipo: es entrada declarada (CON-019) |

**Lo que un ítem de configuración nunca contiene.** Valores reales de emisor OIDC, client id, client secret, host LDAP, cuenta de enlace o base DN: van en configuración con marcadores y los pone Infraestructura en el despliegue (CON-014). Y ningún ítem guarda datos ni credenciales de producción: la CI construye y prueba, y nunca despliega (CON-008). Un valor real commiteado es un defecto de configuración, no un descuido de estilo.

**Lo que no es un ítem de configuración.** El ledger de Change Request es del Change Control Manager y su estado vivo vive en la issue del SCM. El gasto de tokens y el tiempo transcurrido se miden en el sistema de proceso, no en el repositorio.

## 2. Topología de ramas

```plantuml
@startuml
title Topologia de ramas del repositorio portal — quien escribe cada rama y hacia donde fluye

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle

component "main\nlo integrado, revisado y construido" as MAIN
component "iteration/En\nintegracion de Elaboration" as ITE
component "feature/En-Rnnn-mecanismo\nmecanismo arquitectonico real en src/" as FEE
component "iteration/Cn\nintegracion de Construction" as ITC
component "feature/Cn-UCnnn-tema\nrealizacion de un caso de uso" as FEC
component "release/Tn\nintegracion de Transition" as REL
component "hotfix/issue-id\ncorreccion urgente desde main" as HOT
component "chore/tema\nmantenimiento no funcional" as CHO

actor "Implementer" as IMP
actor "Code Reviewer" as CR
actor "Integrator" as INT
actor "Configuration Manager" as CM
actor "Deployment Manager" as DM

IMP --> FEE
IMP --> FEC
IMP --> HOT
IMP --> CHO
CR ..> FEE : abre la pull request y revisa
CR ..> FEC : abre la pull request y revisa
CR ..> HOT : revision expresa
INT --> ITE : crea y fusiona lo APPROVED
INT --> ITC : crea y fusiona lo APPROVED
INT --> REL : crea y fusiona lo APPROVED
INT --> MAIN : fusiona el cierre de iteracion\no de fase
INT --> HOT : fusiona tras revision expresa
CM ..> MAIN : commit directo de docs/BRANCHING_STRATEGY.md
DM ..> MAIN : commit directo de docs/DEPLOYMENT_STRATEGY.md
FEE --> ITE : pull request APPROVED
FEC --> ITC : pull request APPROVED
ITE --> MAIN : pull request de cierre de iteracion
ITC --> MAIN : pull request de cierre de iteracion
REL --> MAIN : pull request de cierre de fase

note right of MAIN
  En Inception no se abre rama de iteracion:
  los artefactos y los documentos de repositorio
  se commitean en main por su propietario.
  Desde Elaboration, main solo recibe fusiones
  del Integrator para el codigo, mas los
  artefactos y los documentos de repositorio,
  que su dueno commitea directo.
  El estado de main se lee de las herramientas:
  este diagrama no lo registra.
end note
@enduml
```

### 2.1 Convención de nombres de rama

| Patrón | Fase | Qué contiene | Nace de | Escribe |
|---|---|---|---|---|
| `iteration/E{n}` | Elaboration | Espacio de integración de la iteración `n` | `main` | Solo el Integrator |
| `feature/E{n}-{Rnnn}[-{mecanismo}]` | Elaboration | El mecanismo arquitectónico **real** en `src/` que retira el riesgo `Rnnn`; el sufijo `-{mecanismo}` solo si el riesgo se ataca con más de un mecanismo | `iteration/E{n}` | Implementer; se integra como una funcionalidad |
| `iteration/C{n}` | Construction | Espacio de integración de la iteración `n` | `main` | Solo el Integrator |
| `feature/C{n}-{UCnnn}-{tema}` | Construction | La realización de un caso de uso del Use-Case Model | `iteration/C{n}` | Implementer |
| `release/T{n}` | Transition | Espacio de integración de la fase de entrega `n` | `main` | Solo el Integrator |
| `hotfix/{issue-id}` | Transition | La corrección urgente de la issue que la autoriza | `main` | Implementer |
| `chore/{tema}` | Cualquiera | Mantenimiento no funcional: CI, esta estrategia, configuración del repositorio | `main` | Su dueño |

`{n}` es el número de iteración **dentro de su fase**, contado desde `1` al abrir cada fase. Cuántas iteraciones tiene cada fase y cómo se reparten no se escribe aquí: lo fija el Iteration Plan, que es su dueño, y esta estrategia no reproduce esa cifra porque envejecería con cada revisión del plan. `{Rnnn}` y `{UCnnn}` se copian del Risk List y del Use-Case Model; nunca se componen en el nombre. Un nombre en minúsculas, un guion bajo, un espacio o una abreviatura inventada incumple la convención y se trata como el apartado 6 describe.

**Por qué Elaboration nombra riesgos y Construction nombra casos de uso.** Una rama dice qué unidad de planificación está ejecutando. En Elaboration la unidad es el riesgo: el prototipo arquitectónico es evolutivo y se convierte en la base de Construction, así que su rama lleva el riesgo que retira. En Construction la unidad es el caso de uso. Un nombre que no permita ver a cuál de las dos sirve no dice nada.

### 2.2 Modelo por fase

**Inception — solo documentación y configuración, sin código de producto.** No se abre rama `iteration/*`: no hay nada que integrar. Cada artefacto y cada documento de repositorio lo commitea su dueño en `main`. El incremento de la fase es el baseline de requisitos, los riesgos clasificados y la arquitectura candidata, y lo sanciona la revisión de hito.

**Elaboration — prototipo arquitectónico evolutivo.** El mecanismo es real, en `src/`, y se convierte en la base de Construction; no hay código de muestra desechable. El Software Architect retira un riesgo técnico por análisis, sin código, y lo registra como hecho de proceso; o construye el mecanismo real en una rama `feature/E{n}-{Rnnn}[-{mecanismo}]` sobre `iteration/E{n}`. El Code Reviewer abre y revisa cada pull request de mecanismo como código de producción. El Integrator fusiona lo `APPROVED` en `iteration/E{n}`. Si dos mecanismos compiten, el Software Architect elige y el Integrator cierra la pull request del perdedor. Al cierre del hito de arquitectura el Integrator abre `iteration/E{n} → main`.

**Construction — realización de casos de uso.** Cada caso de uso, o cada grupo que comparte pantalla y almacén, en `feature/C{n}-{UCnnn}-{tema}` sobre `iteration/C{n}`. El Code Reviewer revisa, el Integrator fusiona lo `APPROVED` e `iteration/C{n} → main` se abre al cierre de la iteración.

**Transition — correcciones urgentes.** `hotfix/{issue-id}` nace de `main`, lleva revisión expresa y se fusiona en `main` con su etiqueta de parche.

### 2.3 Invariantes entre fases

1. **Solo el Integrator escribe `iteration/*` y `release/*`, y desde Elaboration es la única vía por la que un cambio de código llega a `main`.** Ningún otro rol publica en esas ramas. Es lo que hace que el estado de una rama de integración signifique algo. Hay dos excepciones, y ninguna de ellas es código fuente: **el dueño de un artefacto RUP lo commitea directo a `main` en toda fase** —en Inception porque no hay rama de iteración que integrar (§2.2), y desde Elaboration porque un artefacto no es código y ninguna pull request de código lo revisa—; y **el dueño de un documento de repositorio lo commitea directo a `main`** en cualquier fase (invariante 7). Las dos excepciones son auditables por la familia del ítem, no por la fase en que se commiteó, y es lo que la comprobación de autoría del apartado 6 verifica.
2. **Una rama de trabajo no se fusiona sin pull request `APPROVED`.** El Code Reviewer abre la pull request; el Integrator lee el estado consolidado antes de fusionar.
3. **`ready-for-review` es el relevo Implementer → Code Reviewer.** Se pone sobre la rama, no sobre la issue, y no abre ninguna pull request: abrirla es acción del Code Reviewer.
4. **La fusión es un commit de fusión, nunca un fast-forward ni un squash.** El commit de fusión conserva el padre que la pull request revisó, y por eso la etiqueta puede señalar un commit cuya revisión es demostrable.
5. **No se reescribe la historia de una rama ya integrada.** Ni `force-push` sobre `main`, ni sobre `iteration/*`, ni sobre `release/*`.
6. **Una rama integrada no se borra antes de la etiqueta que la congela.**
7. **Los documentos de repositorio van directos a `main`; el código fuente va por pull request.** Un cambio de Markdown no tiene nada que un Code Reviewer pueda inspeccionar, y una pull request lo retendría fuera del alcance de sus lectores.

## 3. Convención de etiquetas de línea base

| Etiqueta | Fase | Qué congela |
|---|---|---|
| `baseline-elaboration-E{n}-v{patch}` | Elaboration | El commit de `main` tras el cierre de la iteración `n` |
| `baseline-construction-C{n}-v{patch}` | Construction | El commit de `main` tras el cierre de la iteración `n` |
| `baseline-transition-T{n}-v{patch}` | Transition | El commit de `main` tras el cierre de la fase de entrega `n` |

`{patch}` empieza en `1`. **El patch `2`, `3`… solo se justifica tras una vuelta atrás o una corrección crítica aplicada a la rama de la iteración después de la etiqueta inicial.** El trabajo normal de una iteración apunta a la etiqueta de la **siguiente**, no a una reetiqueta de la anterior.

Esta tabla es la única grafía de la convención: minúsculas en la fase, mayúscula en la inicial de fase y de iteración según el patrón, y `v` minúscula antes del patch. Cualquier otra grafía en este fichero o en un mensaje de etiqueta es un incumplimiento.

**Inception no produce etiqueta de línea base.** Una línea base congela un producto construido y verificado; Inception no construye producto. Su incremento lo sanciona la revisión de hito. Escribir aquí una etiqueta sería congelar un commit que ningún caso de uso demuestra.

## 4. Compuertas antes de etiquetar

```plantuml
@startuml
title Pedigree de una linea base — las dos compuertas se verifican antes de la etiqueta, nunca despues

skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5

[*] --> Integracion
state "Integracion en la rama de iteracion\niteration/En o iteration/Cn" as Integracion
state "Solo trabajo APPROVED\nentra en la rama de integracion" as Work {
}

Integracion --> CierreDeIteracion : el Integrator abre\nel PR de cierre
state "PR de cierre de iteracion\niteration/Cn -> main" as CierreDeIteracion
state "PR de cierre de fase\nrelease/Tn -> main" as CierreDeFase

CierreDeIteracion --> CompuertaRevision
CierreDeFase --> CompuertaRevision

state CompuertaRevision <<choice>>
state "Compuerta 1 — estado de revision del PR" as G1
state "Compuerta 2 — CI de main despues de la fusion" as G2

CompuertaRevision --> G1
G1 --> CompuertaRevision : CHANGES_REQUESTED o NONE
G1 --> G2 : APPROVED
G2 --> CompuertaRevision : rojo o en curso
G2 --> Etiqueta : verde

state "Etiqueta de linea base\nsegun la convencion del apartado 3" as Etiqueta
state "Issue de fallo de compuerta\nseverity:blocker + nature:defect\nsin etiqueta" as Fallo

CompuertaRevision --> Fallo : una compuerta no se cumple
Fallo --> CompuertaRevision : la condicion se corrige\ny se vuelve a verificar

Etiqueta --> [*]

note right of G1
  scm_get_pull_request_review_state
  no admite interpretation: APPROVED,
  CHANGES_REQUESTED o NONE.
end note

note right of G2
  scm_get_build_status sobre main,
  leido DESPUES de la fusion:
  el commit etiquetado es el fusionado,
  no el de la rama de iteracion.
end note

note bottom of Etiqueta
  El mensaje de la etiqueta es el acta:
  numero de PR y sha de cabeza, id de la
  revision aprobadora, url del run de CI
  y hallazgos. Nada de eso se copia a un
  documento: vive en la etiqueta.
end note
@enduml
```

Las dos compuertas se verifican contra las herramientas, en este orden y antes de escribir la etiqueta:

1. **Compuerta 1 — revisión.** El estado consolidado de la pull request de cierre es `APPROVED`. `NONE` significa que el Software Architect no ha revisado: la etiqueta reclamaría una aprobación que no existe. `CHANGES_REQUESTED` significa que la ha bloqueado.
2. **Compuerta 2 — construcción.** El CI de `main` está verde **después** de la fusión. Una etiqueta sobre un commit cuya construcción en `main` está roja envenena a quien la herede; se espera al verde.

Si una compuerta no se cumple: **issue con `severity:blocker` + `nature:defect`** y una etiqueta de clase — `missing-approval` o `ci-broken-on-main`, o `release-blocker` si lo que bloquea es una entrega. **No se escribe la etiqueta.** La etiqueta se escribe cuando la condición se corrige y ambas compuertas se vuelven a verificar.

**El mensaje de la etiqueta es el acta de auditoría** y lleva, en ese orden: número de la pull request de cierre y sha del commit de cabeza; identificador de la revisión del Software Architect que aprobó; URL del run de CI de `main` en el momento de etiquetar; y los hallazgos que importen —violaciones de nombre, partidas diferidas, justificación de una reetiqueta—. Corto y comprobable: cada línea se puede llevar a la herramienta que la demuestra. La etiqueta se escribe con la grafía del apartado 3 y ninguna otra.

## 5. Políticas de gestión de configuración

### 5.1 Qué fase hace qué

```plantuml
@startuml
title Que hace la gestion de configuracion en cada fase — etiquetar es el final de una fase, nunca el medio

skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5

[*] --> Inception
state "Inception\nsin linea base de producto" as Inception {
  Inception : publicar docs/BRANCHING_STRATEGY.md en main
  Inception : verificar que el CI del proyecto esta en pie
  Inception : barrer nombres de rama y abrir issue de naming-violation
  Inception : no existe etiqueta de linea base de Inception
}

state "Elaboration\nuna etiqueta por iteracion" as Elaboration {
  Elaboration : vigilar que solo el Integrator escribe iteration/En y el codigo de main
  Elaboration : verificar compuertas al cierre de cada iteracion
  Elaboration : escribir la etiqueta del apartado 3 con el patch en 1
}

state "Construction\nuna etiqueta por iteracion" as Construction {
  Construction : vigilar feature/Cn-UCnnn-* sobre iteration/Cn
  Construction : verificar compuertas al cierre de cada iteracion
  Construction : escribir la etiqueta del apartado 3 con el patch en 1
}

state "Transition\nuna etiqueta por fase" as Transition {
  Transition : vigilar hotfix/issue-id desde main con revision expresa
  Transition : verificar compuertas al cierre de la fase
  Transition : escribir la etiqueta del apartado 3 con el patch en 1
}

Inception --> Elaboration : cierre de Inception sin etiqueta de linea base
Elaboration --> Construction : LCA
Construction --> Transition : IOC
Transition --> [*] : PR

note right of Inception
  Inception no produce linea base de producto
  porque no hay producto: su incremento es el
  baseline de requisitos y la arquitectura
  candidata, y lo sanciona la revision de hito,
  no una etiqueta.
end note

note bottom of Elaboration
  Una etiqueta por iteracion, escrita solo
  cuando su PR de cierre esta APPROVED y el CI
  de main esta verde. Patch 2 o superior solo
  tras una vuelta atras justificada o una
  correccion critica posterior a la etiqueta.
end note
@enduml
```

### 5.2 El ciclo de una rama, de principio a fin

```plantuml
@startuml
title De la rama de trabajo a la linea base — el ciclo que la gestion de configuracion vigila

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

|Implementer|
start
:Crea la rama desde su base:\nfeature/Cn-UCnnn-tema desde iteration/Cn,\nfeature/En-Rnnn-mecanismo desde iteration/En,\nhotfix/issue-id desde main;
:Trabaja y publica el cambio;
:Etiqueta la rama ready-for-review;
|Code Reviewer|
:Abre la pull request hacia la rama base\ny la revisa;
if (¿aprueba?) then (no)
  :Registra CHANGES_REQUESTED;
  |Implementer|
  :Corrige sobre la misma rama\ny vuelve a entregarla;
  |Code Reviewer|
  :Reabre la revision;
  stop
else (si)
  :Registra APPROVED;
endif
|Integrator|
:Comprueba el estado de revision\nconsolidado del PR;
if (¿el estado es APPROVED?) then (no)
  :No fusiona y deja constancia\ndel bloqueo;
  stop
else (si)
  :Fusiona en la rama de integracion;\ncommit de fusion, nunca fast-forward;
endif
|Configuration Manager|
:Barrera de nombres sobre las ramas\nnuevas de la iteracion;
if (¿alguna rama incumple la convencion?) then (si)
  :Abre issue severity:minor\n+ nature:defect + naming-violation;
  note right
    No se renombra la rama:
    renombrar reescribe historia ajena
    y no arregla el habito que la produjo.
  end note
else (no)
endif
:Al cerrar la iteracion, verifica las dos\ncompuertas sobre el PR de cierre;
note right
  Compuerta 1: estado de revision del PR.
  Compuerta 2: CI de main despues de la fusion.
  Una issue severity:blocker sustituye a la etiqueta
  mientras una compuerta no se cumpla.
end note
stop
@enduml
```

### 5.3 La pull request como control de cambio ligero

Una pull request es el control de cambio de un ítem de código. No sustituye a la petición de cambio: **qué** se construye lo decide una issue aprobada por el Change Control Manager, y una pull request que ejecute algo que su petición no pide se rechaza aunque el código esté bien. La revisión comprueba qué pide la petición aprobada y nada más.

**Esta disciplina no tria peticiones de cambio.** El estado de una petición —`cr:new`, `cr:approved`, `cr:complete`— es del Change Control Manager, y las decisiones del comité son suyas. Esta disciplina consume sus resultados por donde ya se ven: la rama y la pull request que autorizan.

### 5.4 Barrera de nombres

En cada iteración se revisan los nombres de las ramas y pull requests nuevas contra el apartado 2.1. Una que incumple se registra como issue con `severity:minor` + `nature:defect` + `naming-violation`. **No se renombra la rama:** renombrar reescribe historia que ya integrada está en la etiqueta de otro, y no corrige la costumbre que produjo el nombre. El registro es el remedio; la corrección es del hábito.

## 6. Auditoría de configuración

La auditoría comprueba que lo etiquetado es lo aprobado, no que el producto funcione — eso es la prueba del Test Manager.

| Comprobación | Pregunta | Herramienta | Resultado si falla |
|---|---|---|---|
| Pedigree de la etiqueta | ¿La pull request del commit etiquetado está `APPROVED`? | Estado consolidado de revisión de la pull request | Issue `severity:blocker` + `nature:defect` + `missing-approval` |
| Construcción de la etiqueta | ¿El CI de `main` está verde en el commit etiquetado? | Estado de construcción de `main` | Issue `severity:blocker` + `nature:defect` + `ci-broken-on-main` |
| Nombres | ¿Toda rama nueva sigue el apartado 2.1? | Listado de ramas y pull requests | Issue `severity:minor` + `nature:defect` + `naming-violation` |
| Autoría de la rama | ¿Solo el Integrator ha escrito `iteration/*` o `release/*`? ¿Y todo lo que ha llegado a `main` pertenece a una de las tres familias que lo alcanzan: una fusión suya, un artefacto de su dueño o un documento de repositorio de su dueño? (§2.3) | Historia de la rama | Issue `severity:blocker` + `nature:defect` |
| Contenido prohibido | ¿Hay un valor real de emisor, secreto o host LDAP, o datos de producción, en un ítem del repositorio? | El ítem, y el registro de la revisión que lo aprobó | Issue `severity:major` + `nature:defect` |
| Integridad del ítem | ¿El ítem que la línea base congela es el que la revisión aprobó? | Comparación del commit etiquetado con la pull request | Issue `severity:blocker` + `nature:defect` + `release-blocker` si es una entrega |
| Grafía de la etiqueta | ¿La etiqueta escrita sigue la convención del apartado 3, sin otra grafía? | Nombre y mensaje de la etiqueta | Issue `severity:minor` + `nature:defect` + `naming-violation` |

**Cómo se lee una auditoría limpia.** Ausencia de issues no es un informe: es la ausencia de defectos que el barrido encontró. El estado agregado —cuántas ramas, qué etiquetas, qué issues abiertas— se lee de las herramientas del SCM y de los paneles que las consultan. **Esta estrategia no lleva un informe de estado de configuración**: un documento así envejece entre dos turnos y se lee como si fuera cierto.

**Auditoría funcional y física, en términos de este proyecto.** La funcional la verifica el Test Manager contra los criterios de aceptación declarados: aquí no se duplica. La física es esta tabla: que cada ítem del repositorio y cada etiqueta correspondan a lo que una revisión aprobada congeló.

## 7. Qué no vive en este fichero

| Asunto | Dónde vive |
|---|---|
| Estado del CI, resultado de una construcción, sha de un blob | En las herramientas del SCM. Aquí no se copia: se lee |
| Estado de una petición de cambio y decisiones del comité | Change Control Manager |
| Topología de despliegue, nodos y prerrequisitos de entrega | `docs/DEPLOYMENT_STRATEGY.md`, del Deployment Manager |
| Convenciones de código, de prueba y de interfaz | `docs/CONTRIBUTING.md`, del Process Engineer |
| Cuántas iteraciones tiene cada fase y cómo se reparten | Iteration Plan, del Project Manager |
| Backup y restauración | Práctica de servidores del Equipo de Infraestructura (CON-020) |
| Alcance, requisitos y criterios de aceptación | Vision, Use-Case Model y Supplementary Specification |

## 8. Cómo evoluciona esta estrategia

Se commitea directo a `main`, sin pull request, tanto la primera publicación como cualquier evolución posterior. Cambia cuando una convención cambia: una fase que necesita una rama que los patrones del apartado 2.1 no cubren, un tipo de ítem de configuración que aparece, o una aclaración que el barrido de auditoría de esta página revela. Un rol que necesite una convención que aquí no está la pide como petición de cambio con `assigned:configuration-manager`; no se la inventa en su rama.

**Una evolución de esta estrategia no reescribe la historia que ya congeló una etiqueta.** Un commit etiquetado se juzga por las reglas vigentes cuando se etiquetó; una etiqueta posterior no lo reinterpreta.
