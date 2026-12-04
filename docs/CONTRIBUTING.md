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

Cada convención de esta sección nombra la sección del Software Architecture Document de la que sale, y el requisito o la restricción que esa sección cita. Lo que ninguna fuente establece no se escribe aquí: sería una preferencia, y una preferencia se abandona en la primera prisa. El formato, el nombrado de símbolos y la organización de ficheros dentro de un módulo los fija el equipo con las herramientas del lenguaje; ninguna restricción declarada los menciona.

#### 4.1 Stack y límites declarados

Estas no vienen de una decisión de diseño: las fija el alcance declarado, y las recoge la sección «Stack y límites declarados» de la arquitectura.

- **Backend:** .NET 10, API REST (CON-001).
- **Frontend:** Razor Pages (CON-002). Sin framework de cliente y sin router de cliente. Un script a nivel de página sobre una página ya renderizada es Razor Pages legítimo: la página de fichaje lo necesita para el reintento del fichaje.
- **Base de datos:** PostgreSQL 18, mayor fija y parche flotante (CON-003). La instala el Equipo de Infraestructura.
- **Autenticación:** el portal es un cliente OIDC contra el Keycloak que ya funciona y se mantiene aparte. Se registra el cliente, se redirige al login, se valida el token y se leen los roles de sus claims. Nada más: no se diseña ni se aprueba nada de Keycloak (CON-004). El Keycloak está **dentro** de la red corporativa (CON-005).
- **Directorio:** se lee de Active Directory por LDAP bajo demanda. Keycloak no es un directorio que consultar (CON-006). El dato del empleado **nunca** se copia a la base de datos del portal; se persiste únicamente la relación entre el id de usuario de AD y la categoría del trabajador, y todo lo demás se proyecta desde AD en tiempo de lectura (CON-012). El portal no escribe en AD (CON-013).
- **Interfaz:** el diseño a medida de `docs/inputs/employee-portal-design.html` es obligatorio y tiene autoridad sobre la capa visual, no solo sobre la estructura (CON-019). Se implementa con su texto en español (CON-023).
- **Navegadores:** Chrome y Edge actuales de la red corporativa (CON-011).

#### 4.2 Módulos y dirección de las dependencias

De la sección «Implementation View» de la arquitectura, que fija el número de módulos, su correspondencia uno a uno con los subsistemas y la dirección de las dependencias. Una solución, `Portal.sln`, un despliegue, un proceso.

| Módulo | Subsistema | Depende de | No puede depender de |
|---|---|---|---|
| `Portal.Contracts` | Las cinco interfaces | Nada | Todo lo demás |
| `Portal.Web` | COMP-001 | `Portal.Contracts` | La base, Keycloak, AD, cualquier módulo de dominio |
| `Portal.Identity` | COMP-002 | `Portal.Contracts`, `Portal.Persistence` | Cualquier otro subsistema de dominio, `Portal.Web` |
| `Portal.Directory` | COMP-003 | `Portal.Contracts`, `Portal.Persistence` | COMP-001 |
| `Portal.Clockings` | COMP-004 | `Portal.Contracts`, `Portal.Persistence` | COMP-001, COMP-003, COMP-005 |
| `Portal.News` | COMP-005 | `Portal.Contracts`, `Portal.Persistence` | COMP-001, COMP-003, COMP-004 |
| `Portal.Audit` | COMP-006 | `Portal.Contracts`, `Portal.Persistence` | Todo módulo de dominio |
| `Portal.Persistence` | La frontera de persistencia | `Portal.Contracts` | `Portal.Web`, cualquier módulo de dominio |
| `Portal.Tests` | Pruebas | Todos los módulos | Nada productivo depende de él |

Un módulo por subsistema y no una carpeta por subsistema: la diferencia es que el compilador impone la frontera. Una carpeta se puede cruzar con un `using`; un módulo sin referencia de proyecto, no.

#### 4.3 Las cinco reglas de dependencia, comprobables sin leer el diseño

De la sección «Implementation View» de la arquitectura. Una revisión las comprueba; el grafo de proyecto las hace compilables.

1. **Ningún fichero de `Portal.Web` es importado por un módulo de dominio.**
2. **Solo `Portal.Identity` referencia un claim del token.**
3. **Solo `Portal.Directory` nombra un atributo de AD** y referencia el paquete LDAP.
4. **Solo `Portal.Persistence` abre una conexión** y declara el contexto de datos. Ningún módulo de dominio lleva su propia cadena de conexión.
5. **Ningún módulo referencia una clase concreta de otro:** solo `Portal.Contracts`.

#### 4.4 Dónde vive cada cosa

De la sección «Implementation View — Guías de diseño», subsección «Dónde vive cada cosa» de la arquitectura.

| Si el código trata de… | Vive en | No vive en |
|---|---|---|
| Una hora y su conversión a Europe/Madrid | COMP-004, en un solo punto de conversión | Ninguna página; ninguna otra parte del dominio |
| Un nombre de atributo de AD | COMP-003, leído de configuración | Ningún otro módulo, y nunca un literal en código |
| Un claim del token | COMP-002 | Ningún otro módulo |
| Una regla de permiso | COMP-002, más una comprobación en el subsistema que ejecuta la operación | Solo en la página |
| Una escritura de auditoría | El subsistema de dominio, dentro de su transacción | La capa visual, y nunca en su propia transacción |
| Un cálculo de qué botón de fichaje mostrar | La página, al renderizar | El script de cliente |
| La clave de idempotencia y el instante sellado | La página, al pulsar | El servidor, que los recibe y no los recalcula |

#### 4.5 Instantes y zonas horarias

De la sección «Implementation View — Guías de diseño», subsección «Instantes y zonas horarias» de la arquitectura.

- Todo instante se persiste como `timestamptz` y se transporta como tipo de instante. Un `string` con formato de fecha reintroduce la ambigüedad de octubre después de haberla resuelto en el esquema.
- La conversión a Europe/Madrid ocurre en **exactamente dos sitios**: al renderizar para el actor y al escribir el CSV. Un tercer sitio es un defecto.
- El instante de un fichaje es el que envía el cliente y **no se corrige al recibirlo**. Si el servidor lo reescribe para arreglarlo, rompe CON-021 y el rastro registra algo que no ocurrió.
- La ventana de un mes natural se calcula en Europe/Madrid y sus bordes son `00:00:00.000000` y `23:59:59.999999` del día. Un borde calculado en UTC pierde o duplica marcas en la última hora del mes.

#### 4.6 Escritura, transacción y auditoría

De la sección «Implementation View — Guías de diseño», subsección «Escritura, transacción y auditoría» de la arquitectura.

- La transacción la abre el subsistema de dominio. El rastro se escribe dentro de ella; nunca abre la suya y nunca la abre la página.
- **El tipo de auditoría lo elige la acción, no el programador.** Corrección de fichaje usa `RegistroDeCorreccionDeFichaje`; las otras cuatro usan `RegistroDeAccion`. Una llamada con un campo opcional relleno a mano es el molde único que ADR-004 evita.
- Un rechazo no deja rastro: si la validación falla, no ocurrió el acto que NFR-003 audita.
- Despublicar cambia `publicada` a `false`; **nunca ejecuta un `DELETE`**. El portal no tiene ninguna operación de borrado de una noticia ni de un registro de auditoría.
- **El conflicto de la clave de idempotencia es una respuesta correcta, no un error.** Se devuelve la marca existente con su hora original y con el mismo código de resultado que un reintento exitoso.

#### 4.7 Consulta del directorio

De la sección «Implementation View — Guías de diseño», subsección «Consulta del directorio» de la arquitectura.

- La consulta LDAP lleva el filtro; no se trae el directorio y se filtra en memoria.
- Un atributo ausente se devuelve ausente: ni un valor por defecto, ni una cadena vacía con un guion, ni la omisión de la entrada. La ausencia llega hasta la capa visual, que es donde el diseño a medida la pinta.
- Una AD que no responde produce un error explícito, **nunca una lista vacía**. Una lista vacía es una afirmación sobre la plantilla.
- La categoría del trabajador se une a la proyección en COMP-003, no en la página.

#### 4.8 Capa visual

De la sección «Implementation View — Guías de diseño», subsección «Capa visual» de la arquitectura.

- Una página no habla con la base, no lee claims y no nombra un atributo de AD. Habla con su *page model*, y el *page model* con la interfaz del subsistema.
- El estado que decide un botón o un banner lo sirve el servidor al renderizar. El script de la página gestiona la cola de reintento y nada más.
- Los cuatro estados vacíos tienen texto y acción propios. Red caída ofrece reintentar; ausencia real ofrece cambiar el criterio. Fusionarlos hace fallar AC-003 por una razón que no está en la pantalla (SS-U-13).
- El texto del diseño a medida se implementa salvo cuando afirma un comportamiento que la regla no tiene, y entonces prevalece la regla (SS-U-14). El diseño manda sobre forma, color, orden y rótulo.

#### 4.9 Configuración y secretos

De la sección «Deployment View» de la arquitectura, que enumera las claves de configuración y quién pone el valor real.

- Issuer, client id, client secret, host LDAP, puerto, base DN, cuenta de enlace y mapeo de atributos se leen de configuración y **ninguno se versiona con valor real** (CON-014). Un literal en código es el defecto que hace fallar CON-014 en el despliegue, cuando ya nadie lo busca. El mapeo de atributos es el único sitio donde se corrige una divergencia entre el sustituto y el AD real.
- **El arranque falla de forma explícita si falta un valor de configuración obligatorio.** Un valor ausente sustituido por un valor por defecto produce un portal que arranca contra el sistema equivocado.

#### 4.10 Prueba

De la sección «Implementation View — Guías de diseño», subsección «Prueba» de la arquitectura, y del Development Case.

- **Un proyecto de prueba por subsistema** (`Portal.Tests`), y la prueba de un subsistema no necesita arrancar la capa visual.
- **El directorio de prueba trae entradas con puesto y extensión vacíos desde la primera ejecución** (CON-014): es cómo R001 aparece del lado del equipo antes de aparecer con datos reales.
- Cada iteración incluye, como mínimo: el escenario de corte de red con reintento hasta 5 minutos, marca del cliente y sin duplicado (AC-005, CON-021, CON-022); el de primer uso sin formación previa (AC-004); y la medición de los umbrales de carga de página y de la operación de fichar (NFR-001). Todo contra sustitutos.
- **Las cuatro propiedades de AC-005 se prueban por separado**, y una marca duplicada o una hora de reconexión no se detectan leyendo el código.
- **La noche del cambio de hora de octubre tiene su propio caso**, con dos marcas en la hora repetida y el CSV resultante comprobado (R007).
- Sin caché de cliente en ninguna parte: ni PWA, ni service worker, ni app instalable, ni copia local del directorio o de las noticias. Lo único que toca el almacenamiento del navegador es la cola del fichaje (FR-012).

### 5. Qué comprueba una revisión

Una revisión de código comprueba, en este orden:

1. Que el cambio ejecuta lo que su petición aprobada pide, y nada más. Un alcance mayor que el declarado se rechaza aunque el código esté bien.
2. Que respeta las cinco reglas de dependencia de 4.3. Las cuatro primeras se comprueban por el grafo de proyecto y la quinta por el compilador; una referencia que las cruce no se discute, se rechaza.
3. Que no hay ningún valor de sistema real en el código: ni issuer, ni client secret, ni host LDAP, ni credenciales. Todo eso va en configuración con marcadores (CON-014).
4. Que la marca de tiempo del fichaje sigue viniendo del cliente, que el reintento sigue siendo idempotente y que el conflicto de clave devuelve la marca existente con su hora original (CON-021, FR-011).
5. Que no se copia dato del empleado a la base de datos del portal y que no se escribe en AD (CON-012, CON-013).
6. Que las dos formas de auditoría siguen separadas: valor anterior y motivo solo donde NFR-003 los pide, y ninguna acción auditada sin autor y marca de tiempo (NFR-003, ADR-004).
7. Que la interfaz implementa el diseño de `docs/inputs/employee-portal-design.html`, que el texto va en español y que ningún texto del diseño afirma un comportamiento que la regla no tiene (CON-019, CON-023, SS-U-14).
8. Que la construcción y las pruebas pasan en la CI y que el cambio no introduce credenciales ni datos de producción (CON-008).
9. Que lo que se afirma en la entrega está respaldado: un resultado de CI, una prueba que corrió, una medición tomada. Una cifra sin fuente se trata como un defecto.

El veredicto de la revisión es una palabra — aprobado o rechazado — con el hallazgo que lo motiva, y su cierre lo hace la misma revisión que lo emitió.
