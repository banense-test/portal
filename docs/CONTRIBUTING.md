# Cómo se contribuye al repositorio del Portal

## Working with IARI

For how a change is requested, labelled and reviewed in this repository, this file holds over any other guide in it.

Todo el proyecto se redacta en español (CON-023): código, pruebas, documentación y texto de interfaz. Esta sección es el contrato del repositorio y va por delante de cualquier otra guía que haya en él.

### 1. Cómo se pide un cambio

Nada entra en el proceso sin un cambio aprobado. Un cambio se pide abriendo una issue con la etiqueta `change-request`; el Change Control Manager la clasifica, le asigna la severidad que declara quien la abre y la prioridad que fija él, y decide. La severidad y la prioridad son ejes independientes: la severidad se declara por consecuencia, la prioridad se asigna por urgencia.

Quien ejecuta un cambio aprobado es el rol que nombra su etiqueta `assigned:<rol-en-kebab>`. No se ejecuta un cambio por acuerdo verbal, ni por un comentario en una revisión.

### 2. Las etiquetas

| Etiqueta | Significa | La pone | La lee |
|---|---|---|---|
| `change-request` | La issue es una petición de cambio. Toda petición de cambio la lleva. | Change Control Manager, Tester | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer, Reviewer, Test Manager, Tester, Change Control Manager, Software Architect |
| `cr:new` | Estado de una petición de cambio: nueva. | Change Control Manager | nadie |
| `cr:logged` | Estado de una petición de cambio: registrada, a la espera de triaje y de la decisión. | Change Control Manager, Tester | Change Control Manager |
| `cr:approved` | Estado de una petición de cambio: aprobada. El rol que nombra su etiqueta `assigned:` la ejecuta. | Change Control Manager | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer, Change Control Manager |
| `cr:assigned` | Estado de una petición de cambio: asignada. | Change Control Manager | nadie |
| `cr:complete` | Estado de una petición de cambio: completa. La corrección está verificada y la issue cerrada. | Change Control Manager | nadie |
| `cr:rejected` | Estado de una petición de cambio: rechazada. La issue queda cerrada. | Change Control Manager | nadie |
| `cr:hold` | Estado de una petición de cambio: en espera. | Change Control Manager | nadie |
| `cr:deferred-next-iteration` | Estado de una petición de cambio: aplazada a la iteración siguiente. | Change Control Manager | nadie |
| `cr:deferred-next-release` | Estado de una petición de cambio: aplazada a la entrega siguiente. La issue queda cerrada. | Change Control Manager | nadie |
| `assigned:<role-kebab>` | El rol que ejecuta una petición de cambio aprobada, con su nombre en kebab-case. | Change Control Manager | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer |
| `severity:blocker` | Fatal: el producto, su build o su integración no se pueden usar. | Tester, Configuration Manager, Integrator, Change Control Manager | Configuration Manager, Integrator |
| `severity:major` | Una función mayor no se realiza. | Tester, Change Control Manager | nadie |
| `severity:minor` | La función trabaja; una molestia menor. | Tester, Configuration Manager, Change Control Manager | nadie |
| `severity:trivial` | Cosmético: no afecta a ninguna función. | Tester, Change Control Manager | nadie |
| `priority:critical` | Urgente (resolver de inmediato). Retiene la entrega. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:high` | Alta. Retiene la entrega. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:medium` | Normal. No retiene la entrega. | Change Control Manager | Change Control Manager |
| `priority:low` | Baja. No retiene la entrega. | Change Control Manager | Change Control Manager |
| `nature:defect` | Naturaleza del cambio: un defecto. | Tester, Configuration Manager, Integrator, Change Control Manager, IARI | Reviewer, Test Manager, Tester, Implementer |
| `nature:enhancement` | Naturaleza del cambio: una mejora. | Integrator, Change Control Manager | nadie |
| `nature:new-feature` | Naturaleza del cambio: una funcionalidad nueva. | Change Control Manager | nadie |
| `nature:refactoring` | Naturaleza del cambio: una refactorización. | Change Control Manager | nadie |
| `impact:architectural` | Impacto del cambio: arquitectónico. El Software Architect decide sobre él antes de que se apruebe. | Change Control Manager | Change Control Manager |
| `impact:local` | Impacto del cambio: local. | Change Control Manager | nadie |
| `impact:cross-cutting` | Impacto del cambio: transversal. | Change Control Manager | nadie |
| `needs-architect-review` | La petición de cambio queda aparcada hasta que el Software Architect decida sobre ella. | Change Control Manager | Software Architect, Change Control Manager |
| `architect:concurs` | El Software Architect está de acuerdo con la petición de cambio aparcada para su decisión. | Software Architect | Change Control Manager |
| `architect:rejects` | El Software Architect rechaza la petición de cambio aparcada para su decisión. | Software Architect | Change Control Manager |
| `ready-for-review` | En una rama: su trabajo se entrega a la revisión de código. | Implementer | Code Reviewer, Integrator, Reviewer |
| `handoff:release-notes` | La issue es el resumen de entrega de una iteración, entregado para las Release Notes y la etiqueta de entrega. | Integrator | Configuration Manager |
| `iteration-close` | La issue es el resumen de cierre de una iteración. | Integrator | nadie |
| `missing-approval` | Fallo de compuerta: la revisión no ha aprobado. | Configuration Manager | nadie |
| `ci-broken-on-main` | Fallo de compuerta: la pipeline está en rojo en la rama por defecto. | Configuration Manager | nadie |
| `release-blocker` | Fallo de compuerta: bloquea la línea base de entrega. | Configuration Manager | nadie |
| `naming-violation` | Un nombre de rama incumple la convención de nombres. | Configuration Manager | nadie |
| `integration-regression` | Una fusión dejó en rojo la línea de integración o la rama por defecto. | Integrator | nadie |
| `integration-blocked` | Una pull request que el Integrator no pudo fusionar. | Integrator | nadie |
| `missing-dependency` | Falta un artefacto del que depende la integración. | Integrator | nadie |
| `production-break` | Una corrección urgente fusionada rompió la rama por defecto después de la fusión. | Integrator | nadie |
| `self-audit` | La autoauditoría de IARI encontró que un rol rompió un invariante del proceso. | IARI | IARI |
| `process-defect` | Un defecto del proceso: un rol rompió uno de sus invariantes. | IARI | nadie |

Una etiqueta escrita de otra forma que la de esta tabla no llega a ningún rol.

### 3. Ramas y despliegue

La estrategia de ramificación y las reglas de línea base están en `docs/BRANCHING_STRATEGY.md`, y son del Configuration Manager. La estrategia de despliegue está en `docs/DEPLOYMENT_STRATEGY.md`, y es del Deployment Manager. Este fichero no las repite: las apunta.

La integración continua corre en la CI alojada del proveedor SCM donde vive este repositorio (CON-008). Esa CI construye y prueba; **nunca** guarda datos ni credenciales de producción y **nunca** despliega — despliega el Equipo de Infraestructura.

### 4. Convenciones de código y de prueba

Solo se enuncia aquí lo que una fuente del proyecto ya establece. Lo que aún no está establecido llega con la arquitectura en Elaboration, de su dueño, y se escribe aquí entonces.

- **Backend:** .NET 10, API REST (CON-001).
- **Frontend:** Razor Pages (CON-002). Sin framework de cliente y sin router de cliente. Un script a nivel de página sobre una página ya renderizada es Razor Pages legítimo: la página de fichaje lo necesita para el reintento del fichaje.
- **Base de datos:** PostgreSQL 18, mayor fija y parche flotante (CON-003). La instala el Equipo de Infraestructura.
- **Autenticación:** el portal es un cliente OIDC contra el Keycloak que ya funciona y se mantiene aparte. Se registra el cliente, se redirige al login, se valida el token y se leen los roles de sus claims. Nada más: no se diseña ni se aprovisiona nada de Keycloak (CON-004). El Keycloak está **dentro** de la red corporativa (CON-005).
- **Directorio:** se lee de Active Directory por LDAP bajo demanda. Keycloak no es un directorio que consultar (CON-006). El dato del empleado **nunca** se copia a la base de datos del portal; se persiste únicamente la relación entre el id de usuario de AD y la categoría del trabajador, y todo lo demás se proyecta desde AD en tiempo de lectura (CON-012). El portal no escribe en AD (CON-013).
- **Sustitutos, nunca sistemas reales.** El equipo construye y prueba contra un emisor OIDC de prueba y un directorio de prueba que controla. Issuer, client id, client secret, host LDAP, cuenta de enlace y base DN viven en **configuración, nunca en código**; Infraestructura pone los valores reales en el despliegue (CON-014). El directorio de prueba incluye entradas con puesto y con extensión vacíos desde la primera ejecución.
- **Marca de tiempo del fichaje:** la hora en que el empleado pulsó el botón, **enviada por el cliente**. El servidor no la sustituye por la hora de recepción (CON-021).
- **Reintento del fichaje:** la pulsación se guarda en `localStorage` y su POST se reintenta durante un máximo de 5 minutos; el servidor rechaza duplicados por clave de idempotencia (FR-011, CON-022). Pasados los 5 minutos el caso lo resuelve RRHH a mano, fuera del portal.
- **Sin caché de cliente** en ninguna otra parte: ni PWA, ni service worker, ni app instalable, ni copia local del directorio o de las noticias. Lo único que toca el almacenamiento del navegador es la cola del fichaje (FR-012).
- **Interfaz:** el diseño a medida de `docs/inputs/employee-portal-design.html` es obligatorio y tiene autoridad sobre la capa visual, no solo sobre la estructura (CON-019). Se implementa con su texto en español (CON-023).
- **Navegadores:** Chrome y Edge actuales de la red corporativa (CON-011).
- **Pruebas:** cada iteración incluye, como mínimo, el escenario de corte de red con reintento hasta 5 minutos y sin duplicado (AC-005), el de primer uso sin formación previa (AC-004) y la medición de los umbrales de carga de página y de la operación de fichar (NFR-001), todo contra sustitutos.

### 5. Qué comprueba una revisión

Una revisión de código comprueba, en este orden:

1. Que el cambio ejecuta lo que su petición aprobada pide, y nada más. Un alcance mayor que el declarado se rechaza aunque el código esté bien.
2. Que no hay ningún valor de sistema real en el código: ni issuer, ni client secret, ni host LDAP, ni credenciales. Todo eso va en configuración con marcadores (CON-014).
3. Que la marca de tiempo del fichaje sigue viniendo del cliente y que el reintento sigue siendo idempotente (CON-021, FR-011).
4. Que no se copia dato del empleado a la base de datos del portal y que no se escribe en AD (CON-012, CON-013).
5. Que la interfaz implementa el diseño de `docs/inputs/employee-portal-design.html` y que el texto va en español (CON-019, CON-023).
6. Que la construcción y las pruebas pasan en la CI y que el cambio no introduce credenciales ni datos de producción (CON-008).
7. Que lo que se afirma en la entrega está respaldado: un resultado de CI, una prueba que corrió, una medición tomada. Una cifra sin fuente se trata como un defecto.

El veredicto de la revisión es una palabra — aprobado o rechazado — con el hallazgo que lo motiva, y su cierre lo hace la misma revisión que lo emitió.
