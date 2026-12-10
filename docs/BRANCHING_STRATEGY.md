# BRANCHING STRATEGY — Portal del Empleado (Cuba Corp)

Contrato de ramas del proyecto. Este archivo es la autoridad sobre cómo se nombran las ramas, cómo se identifican los items de configuración y cómo se congelan los baselines; ningún otro documento lo duplica (docs/CONTRIBUTING.md lo declara así). Publicado por el Configuration Manager; su evolución se hace con commit directo a main — es documentación, no código fuente, y no abre PR.

Regla de contenido: este archivo lleva convenciones y políticas, nunca estado de configuración (estado de CI, resultado de build, sha): el estado se lee de las herramientas (`scm_get_build_status`, `scm_get_pull_request_review_state`, `scm_list_issues`) en el momento de decidir.

Prosa en español; los identificadores, nombres de rama/tag, herramientas y productos declarados NO se traducen [CON-033].

## Convención de nombres de rama

| Patrón | Fase | Uso | Quién la escribe |
|---|---|---|---|
| `feature/E{n}-{risk-id}[-{mechanism}]` | Elaboration | Mecanismo arquitectónico evolutivo, basado en `iteration/E{n}`; se integra como una feature (el prototipo SE CONVIERTE en el baseline de Construction, no es código desechable) | Implementer |
| `iteration/E{n}` | Elaboration | Espacio de integración de la iteración | Integrator (exclusivo) |
| `feature/C{n}-{uc-id}-{subject}` | Construction | Realización de un caso de uso, basada en `iteration/C{n}` | Implementer |
| `iteration/C{n}` | Construction | Espacio de integración de la iteración | Integrator (exclusivo) |
| `hotfix/{issue-id}` | Transition | Parche de release, desde `main` | Implementer |
| `chore/{subject}` | Cualquiera | Mantenimiento no funcional del repo (este archivo, CI config) | Configuration Manager u otro rol en su disciplina |

Prefijos válidos: `feature/`, `iteration/`, `hotfix/`, `chore/` y, solo si un stakeholder lo ordena, `poc/`. Una rama con otro prefijo (p. ej. `fix-stuff-john`) es una violación de nomenclatura: se registra como Issue con etiquetas `severity:minor` + `nature:defect` + `naming-violation`; no se renombra en silencio y no se retaghea la historia.

## Convención de tags de baseline

- `baseline-{phase}{n}-v{x}` con `phase` ∈ {elaboration, construction, transition}: `baseline-elaboration-E1-v1`, `baseline-construction-C2-v1`, `baseline-transition-T1-v1`.
- `x` (parche) empieza en 1. Un re-tag `v2, v3…` exige justificación explícita: rollback del baseline o corrección crítica pos-baseline en la rama de iteración. El trabajo normal de una iteración apunta al tag de la SIGUIENTE iteración, nunca a re-tagear la anterior.
- No hay baseline en Inception: la arquitectura todavía no es estable y no existe producto que congelar; este contrato es config-as-code, no un baseline de producto.
- Un baseline se crea SOLO al cerrar una iteración, nunca a mitad de iteración.

## Identificación de items de configuración

El perímetro del CM de este proyecto es este repositorio y sus tags: toda clase de item vive en una de las rutas de abajo y nada fuera de ellas entra en el control de cambios del proyecto. La autoridad operativa sobre Keycloak, Active Directory y la instancia de PostgreSQL 18 es de Infraestructura [STK-003]: sus parámetros reales (issuer, client id, client secret, host LDAP, cuenta de enlace, base DN) salen del despliegue y no de este repo — el código y la configuración llevan solo valores de marcador [CON-020, CON-027]; ninguna credencial real entra al repositorio.

| Clase de CI | Ubicación | Puerta de entrada | Identidad de versión |
|---|---|---|---|
| Documentos de gobernanza del repo | `docs/*.md` (este archivo, `docs/CONTRIBUTING.md`, guías) | Commit directo a `main` por su dueño; la documentación no abre PR (invariante 4) | Hash de Git del commit |
| Artefactos RUP | Registro de artefactos del proyecto | Upsert del rol dueño; la revisión la documenta el Review Record | Hash de Git del commit del upsert |
| Código de producto | `src/**` (nace en Elaboration; en Inception no existe) | Ramas del Modelo por fase; PR con estado APPROVED, fusionado por el Integrator | Hash de Git del merge |
| Configuración de CI | `.github/workflows/*` | Como código de producto: rama `chore/*` y PR revisado [CON-022] | Hash de Git del merge |
| Baselines | Tag Git `baseline-{phase}{n}-v{x}` | El doble cerrojo (Pedigrí), y únicamente él | Identidad propia: el tag es la versión |

La identidad de versión de un CI de archivo es el hash de Git que fija su ruta; ninguna clase se auto-versiona. El tag `baseline-*` congela el conjunto de las clases existentes en ese HEAD — documents, artefactos, code y workflow CI — y un re-tag solo con rollback o corrección crítica pos-baseline justificados.

```plantuml
@startuml iari-configuration-items
title Identificación de items de configuración — clase de CI, ubicación y puerta de entrada al main
skinparam shadowing false
left to right direction
skinparam componentStyle rectangle

component "docs/*.md\nGobernanza del repo:\neste archivo, CONTRIBUTING.md, guías" as CI001 <<documento>>
component "Artefacto RUP\nidentificado por su nombre canónico\nversionado por el tooling\nde artefactos del proyecto" as CI002 <<artefacto>>
component "src/**\nCódigo de producto\n(nace en Elaboration)\n[CON-016]" as CI003 <<codigo>>
component ".github/workflows/*\nBuild y tests de CI\nalimenta el cerrojo de CI\n[CON-022]" as CI004 <<ci-config>>
component "Git tag baseline-{phase}{n}-v{x}\n(anotado; el mensaje\nes el registro de auditoría)" as CI005 <<baseline>>
cloud "Parque de Infraestructura\nKeycloak · AD · PostgreSQL 18\n(STK-003)" as CI006 <<externo>>

component "main\nbaseline de documentación en Inception\nlínea de baselines desde Elaboration" as MAIN01 <<main>>

CI001 ..> MAIN01 : commit directo — sin PR\n(invariante 4)
CI002 ..> MAIN01 : upsert del rol dueño\nrevisión en el Review Record
CI003 ..> MAIN01 : feature/* → PR APPROVED\nfusión del Integrator
CI004 ..> MAIN01 : chore/* → PR revisado
CI005 ..> MAIN01 : SOLO tras el doble cerrojo\n(APPROVED + CI verde)

note top of CI003
  Versión de un CI de archivo:
  el SHA de Git que fija su ruta.
  Una clase de CI nunca fija su
  propia versión: la fija Git.
end note

note bottom of CI006
  Fuera del perímetro de CM de este repo:
  issuer, client id, secret, host LDAP,
  cuenta de enlace y base DN los
  despacha Infraestructura en el
  despliegue [CON-020, CON-027].
  Ninguna credencial entra a este
  repositorio.
end note

note bottom of CI005
  El tag congela todas las clases
  existentes en ese HEAD; re-tag
  solo con rollback justificado.
end note
@enduml
```

## Topología de ramas

```plantuml
@startuml iari-branching-topology
title Topología de ramas IARI — flujo de integración por fase
skinparam componentStyle rectangle

component "main\n(línea de baseline)" as COMP001 <<main>>
component "iteration/E{n}\n(espacio de integración\nElaboration)" as COMP002 <<iteration-ref>>
component "iteration/C{n}\n(espacio de integración\nConstruction)" as COMP003 <<iteration-ref>>
component "feature/E{n}-{risk-id}\n[-{mechanism}]\n(mecanismo evolutivo)" as COMP004 <<feature-ref>>
component "feature/C{n}-{uc-id}-{subject}\n(realización de caso de uso)" as COMP005 <<feature-ref>>
component "hotfix/{issue-id}" as COMP006 <<hotfix-ref>>
component "chore/{subject}\n(mantenimiento no funcional)" as COMP007 <<chore-ref>>

COMP004 ..> COMP002 : basada en + PR al terminar
COMP005 ..> COMP003 : basada en + PR al terminar
COMP002 ..> COMP001 : PR iteration/E{n} — main al cerrar LAM
COMP003 ..> COMP001 : PR iteration/C{n} — main al cerrar IOC
COMP006 ..> COMP001 : hotfix — main vía PR + tag de parche
COMP007 ..> COMP001 : commit directo

note bottom of COMP001
  Solo el Integrator escribe main e iteration/*.
  El tag baseline-{phase}{n}-v{x} solo congela un
  commit con PR APPROVED y CI verde en main [CON-022]:
  el mensaje del tag es el registro de auditoría.
end note
@enduml
```

## Modelo por fase

- **Inception** — documentación y configuración solamente, sin código de producto: el Development Case y este archivo entran a main por commit directo. Sin PR de código, sin tag de baseline.
- **Elaboration** — mecanismo arquitectónico evolutivo: un riesgo técnico se retira por ANÁLISIS (el Software Architect razona factibilidad, sin código) o construyendo el mecanismo REAL en `src/` sobre `feature/E{n}-{risk-id}[-{mechanism}]` basada en `iteration/E{n}`. El Code Reviewer abre y revisa cada PR de mecanismo (base `iteration/E{n}`) como producción; el Integrator fusiona los APPROVED en `iteration/E{n}`, y al cierre abre `iteration/E{n} → main`; el tag `baseline-elaboration-E{n}-v1` congela el baseline de arquitectura al cerrar LAM. No existe `samples/poc/` ni rama `poc/*` efímera.
- **Construction** — ramas de feature: realizaciones de UC sobre `feature/C{n}-{uc-id}-{subject}` basadas en `iteration/C{n}`; el Code Reviewer revisa, el Integrator fusiona los APPROVED en `iteration/C{n}` y al cierre (IOC) abre `iteration/C{n} → main`, donde el tag `baseline-construction-C{n}-v1` congela la iteración.
- **Transition** — hotfixes: `hotfix/{issue-id}` desde `main`, revisión exprés, merge a `main` y tag de parche `baseline-transition-T{n}-v{x}`.

## Invariantes transversales

1. Solo el Integrator escribe `iteration/*` y `main`. Ningún otro role hace push ahí.
2. `ready-for-review` es el traspaso Implementer → Code Reviewer sobre la branch de feature; el Code Reviewer y el Integrator la leen.
3. Un tag de baseline congela únicamente un commit con PR APPROVED y CI verde; el mensaje del tag es el registro de auditoría.
4. PRs para código; commits directos a main para documentación (este archivo, guías). Un PR sobre un cambio de documentación no tiene nada inspeccionable y retarda a sus consumidores.
5. La CI del proveedor SCM corre build y tests; nunca guarda datos ni credenciales de producción y nunca despliega: despliega Infraestructura [CON-022].

## Pedigrí de baseline: los dos cerrojos

El Configuration Manager ejecuta SIEMPRE, en orden, antes de `scm_create_tag`:

1. `scm_get_pull_request_review_state` del PR de cierre de iteración (`iteration/X{n} → main` o `hotfix/* → main`): debe ser `APPROVED`.
2. `scm_get_build_status` de `main` tras el merge: debe estar verde.

Cualquiera de los dos cerrojos en falla ⇒ NO se crea el tag y se registra un Issue con `severity:blocker` + `nature:defect` + la etiqueta del cerrojo (`missing-approval` o `ci-broken-on-main`) + `release-blocker`. Un tag sobre build rojo o commit sin revisar envenena el baseline que los consumidores heredan; es un defecto del proceso, no un atajo.

```plantuml
@startuml iari-baseline-pedigree
title Pedigrí de baseline: dos cerrojos antes de criar el tag

state "trabajo_de_iteracion" as T1
T1 : features en feature/X, PRs revisados,
T1 : Integrator fusiona iteration/X en main vía PR

state "cerrojo_aprobacion" as G1
G1 : scm_get_pull_request_review_state(pr)
G1 : requerido: APPROVED

state "cerrojo_ci" as G2
G2 : scm_get_build_status(main)
G2 : requerido: CI verde tras la fusión

T1 --> G1
G1 --> G2 : [APPROVED]

state "fallo_aprobacion" as F1 #FFD9D9
G1 --> F1 : [CHANGES_REQUESTED o NONE]
F1 : Issue: missing-approval + release-blocker
F1 --> T1 : se resuelve y reabre el PR

state "fallo_ci" as F2 #FFD9D9
G2 --> F2 : [rojo]
F2 : Issue: ci-broken-on-main + release-blocker
F2 --> G2 : corrección en main y reintento

G2 --> TAG : [verde]

state "tag_baseline" as TAG
TAG : scm_create_tag(baseline-{phase}{n}-v{x})
TAG : mensaje de auditoría: PR, SHA aprobado,
TAG : revisión, run de CI, hallazgos
TAG --> [*]
@enduml
```

## Mensaje del tag: el registro de auditoría

El cuerpo de cada tag `baseline-*` contiene, en texto plano y sin narrativa:

- número del PR de cierre de iteración y SHA del head commit fusionado;
- identificador de la revisión que lo aprobó (PR Architect / Code Reviewer);
- URL del run de CI de `main` en el momento del tag;
- hallazgos notables: violaciones de nomenclatura detectadas, re-tag y su justificación, items aplazados.

## Políticas de CM (resumen operativo)

- **Pedigrí primero:** el flujo de cerrojos de arriba es incondicional; sin `APPROVED` + CI verde no existe baseline.
- **Status en herramientas, no en documentos:** progreso, envejecimiento y distribución de ramas/PRs/tags/Issues los leen los dashboards del grafo SCM directamente; no se escribe informe de estado.
- **Nomenclatura verificada por barrido:** el Configuration Manager barre las ramas activas (p. ej. vía `scm_list_branches_with_label`) y registra toda violación como Issue; no renombra en silencio.
- **CRs fuera de tu alcance:** el estado de la Petición de Cambio (`cr:new` → `cr:approved` → `cr:complete`) lo gobierna el Change Control Manager; este archivo no lo duplica. El Configuration Manager solo consume las ramas y PRs que el CCM autoriza.
- **Etiquetas de cerrojo:** las cuatro etiquetas de fallo del Configuration Manager (`missing-approval`, `ci-broken-on-main`, `release-blocker`, `naming-violation`) se aplican tal como las define la tabla de etiquetas de `docs/CONTRIBUTING.md`, que manda en el vocabulario de etiquetas.
