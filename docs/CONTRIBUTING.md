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

La integración continua corre en la CI alojada del proveedor SCM donde vive este repositorio (CON-008). Esa CI construye y prueba; **nunca** guarda datos ni credenciales de producción y **nunca** despliega — despliega el Equipo de Infraestructura. Un trabajo llamado `Pruebas` que no ejecuta ninguna prueba no informa de éxito: un verde sobre un árbol sin proyecto de prueba es indistinguible de «las pruebas pasan» y enmascara su ausencia.

### 4. Convenciones de código y de prueba

Cada convención de esta sección nombra la sección del Software Architecture Document de la que sale, y el requisito o la restricción que esa sección cita. Lo que ninguna fuente establece no se escribe aquí: sería una preferencia, y una preferencia se abandona en la primera prisa. El formato, el nombrado de símbolos y la organización de ficheros dentro de un módulo los fija el equipo con las herramientas del lenguaje; ninguna restricción declarada los menciona.

**Una regla que la arquitectura numera se reproduce aquí con su número y su contenido**, no con una paráfrasis propia: un conjunto parafraseado se desincroniza de su fuente sin que nadie lo cambie, y dos listas del mismo nombre hacen que una revisión crea haber verificado una cuando verificó otra.

#### 4.1 Stack y límites declarados

Estas no vienen de una decisión de diseño: las fija el alcance declarado, y las recoge la sección «Stack y límites declarados» de la arquitectura.

- **Backend:** .NET 10, API REST (CON-001).
- **Frontend:** Razor Pages (CON-002). Sin framework de cliente y sin router de cliente. Un script a nivel de página sobre una página ya renderizada es Razor Pages legítimo: la página de fichaje lo necesita para el reintento del fichaje.
- **Base de datos:** PostgreSQL 18, mayor fija y parche flotante (CON-003). La instala el Equipo de Infraestructura.
- **Autenticación:** el portal es un cliente OIDC contra el Keycloak que ya funciona y se mantiene aparte. Se registra el cliente, se redirige al login, se valida el token y se leen los roles de sus claims. Nada más: no se diseña ni se aprueba nada de Keycloak (CON-004). El Keycloak está **dentro** de la red corporativa (CON-005).
- **Directorio:** se lee de Active Directory por LDAP bajo demanda. Keycloak no es un directorio que consultar (CON-006). El dato del empleado **nunca** se copia a la base de datos del portal; se persiste únicamente la relación entre el id de usuario de AD y la categoría del trabajador, y todo lo demás se proyecta desde AD en tiempo de lectura (CON-012). El portal no escribe en AD (CON-013).
- **Interfaz:** el diseño a medida de `docs/inputs/employee-portal-design.html` es obligatorio y tiene autoridad sobre la capa visual, no solo sobre la estructura (CON-019). Se implementa con su texto en español (CON-023).
- **Navegadores:** Chrome y Edge actuales de la red corporativa (CON-011).

**Los cuatro paquetes anclados, y los mecanismos que no llevan paquete.** De la sección «Mecanismos de diseño — de la capacidad abstracta al paquete anclado» de la arquitectura, que resuelve cada mecanismo a un paquete, a una versión y a un dueño único.

| Mecanismo | Paquete y versión anclada | Módulo dueño |
|---|---|---|
| Autenticación federada | `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0 | `Portal.Identity` |
| Lectura de directorio | `System.DirectoryServices.Protocols` 10.0.0 | `Portal.Directory` |
| Persistencia transaccional | `Microsoft.EntityFrameworkCore` 10.0.0 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 | `Portal.Persistence` |

- **La línea 11.x del registro exige el runtime .NET 11 y rompería el ancla de CON-001.** Una versión mayor de cualquiera de estos cuatro paquetes no se sube sin una petición de cambio aprobada que mueva CON-001; no se sube porque el registro la ofrezca.
- **La idempotencia, el instante sin ambigüedad, la auditoría de dos formas, la exportación del CSV y el aviso de sin conexión no llevan paquete.** Los resuelven un índice único, el tipo `timestamptz`, dos entidades, la serialización del propio runtime y un script de página. Añadir una biblioteca para cualquiera de los cinco mete una dependencia que nadie declaró y una versión que nadie ancló.

#### 4.2 Módulos y dirección de las dependencias

De la sección «Implementation View» de la arquitectura, que fija el número de módulos, su correspondencia uno a uno con los subsistemas y la dirección de las dependencias. Una solución, `Portal.sln`, un despliegue, un proceso.

| Módulo | Subsistema | Depende de | No puede depender de |
|---|---|---|---|
| `Portal.Contracts` | Las cinco interfaces y los tipos que cruzan | Nada | Todo lo demás |
| `Portal.Web` | COMP-001 | `Portal.Contracts` (las usa); los seis módulos restantes, **solo en `Program.cs`** | Keycloak, AD, y cualquier tipo de otro módulo fuera de `Program.cs` |
| `Portal.Identity` | COMP-002 | `Portal.Contracts`, `Portal.Persistence` | Cualquier otro subsistema de dominio, `Portal.Web` |
| `Portal.Directory` | COMP-003 | `Portal.Contracts`, `Portal.Persistence` | COMP-001 |
| `Portal.Clockings` | COMP-004 | `Portal.Contracts`, `Portal.Persistence` | COMP-001, COMP-003, COMP-005 |
| `Portal.News` | COMP-005 | `Portal.Contracts`, `Portal.Persistence` | COMP-001, COMP-003, COMP-004 |
| `Portal.Audit` | COMP-006 | `Portal.Contracts`, `Portal.Persistence` | Todo módulo de dominio |
| `Portal.Persistence` | La frontera de persistencia | `Portal.Contracts` | `Portal.Web`, cualquier módulo de dominio |
| `Portal.Tests` | Pruebas | Todos los módulos | Nada productivo depende de él |

Un módulo por subsistema y no una carpeta por subsistema: la diferencia es que el compilador impone la frontera. Una carpeta se puede cruzar con un `using`; un módulo sin referencia de proyecto, no.

**`Portal.Web` lleva dos clases de flecha, y por eso su fila tiene dos columnas distintas.** Hacia `Portal.Contracts` las usa. Hacia los seis módulos restantes **solo registra** en `Program.cs`, que es la raíz de composición de una solución con un único proceso (ADR-001): en .NET registrar una implementación en el contenedor exige la referencia de proyecto, y una regla que la prohibiera sin nombrar esa excepción no se incumpliría por descuido sino siempre.

#### 4.3 Las seis reglas de dependencia R1 a R6

De la sección «Implementation View» de la arquitectura, que numera estas seis reglas y fija para cada una la comprobación que un revisor ejecuta —con el resultado esperado completo, excepciones y desviaciones declaradas incluidas, de modo que la comprobación puede pasar o fallar—. El grafo de proyecto las hace compilables; la revisión las comprueba.

| # | Regla | Qué prohíbe | Cómo se comprueba |
|---|---|---|---|
| **R1** | Fuera de `Program.cs`, ningún fichero de `Portal.Web` nombra un tipo de un módulo que no sea `Portal.Contracts` | Que la capa visual nombre `Portal.Clockings`, `Portal.News`, `Portal.Directory`, `Portal.Identity`, `Portal.Audit` o `Portal.Persistence` | Buscar en `Portal.Web` los `using` y los nombres de tipo de cada módulo. El resultado esperado son **dos** ficheros y ningún otro: `Program.cs`, que es la excepción declarada de ADR-001, y `Pages/Fichajes.cshtml.cs`, que hoy incumple y deja de incumplir cuando `INT-002` entregue `DiaPresentable`. Un tercer fichero, o el segundo después de que `INT-002` cambie, es el defecto que esta regla detecta |
| **R2** | `Portal.Contracts` no depende de ningún módulo y no nombra ningún tipo de dominio | Que un tipo de dominio se filtre al contrato y obligue a la capa visual a nombrarlo | El `.csproj` de `Portal.Contracts` no declara ninguna referencia de proyecto; ningún fichero del módulo menciona un espacio de nombres de dominio. `DiaPresentable` es la comprobación que importa: se declara aquí y no nombra ningún tipo de `Portal.Clockings` |
| **R3** | Solo `Portal.Identity` referencia el paquete OIDC y solo `Portal.Directory` el paquete LDAP | Que un segundo módulo hable con Keycloak o con AD y R004 tenga dos sitios donde corregirse | Los `.csproj`: el paquete OIDC aparece en uno y el LDAP en otro, y en ningún módulo más |
| **R4** | Solo `Portal.Persistence` abre una conexión y solo él conoce la cadena de conexión | Que un módulo abra su propia conexión y la transacción única de ADR-004 deje de ser alcanzable | Buscar la cadena de conexión y el tipo de conexión en el árbol: aparecen en `Portal.Persistence` y en `Program.cs`, en ningún otro sitio |
| **R5** | Ningún módulo depende de `Portal.Web` | Una dependencia de vuelta que convierta la frontera de compilación en un ciclo | Las referencias de proyecto de los siete módulos restantes: ninguno nombra `Portal.Web` |
| **R6** | Solo `Portal.Audit` declara los dos tipos de registro de auditoría | Un molde único por módulo, que es el defecto que R006 describe | Buscar los dos nombres de tipo en el árbol: se declaran en `Portal.Audit` y se consumen por la interfaz de `Portal.Contracts` |

**R1 tiene hoy un incumplimiento declarado, y su dueño y su salida constan.** `Pages/Fichajes.cshtml.cs` nombra dos tipos de `Portal.Clockings` —`ValidadorDeSecuencia` y `CalculadoraDePeriodo`— y declara la propiedad `Dia : DiaDeFichaje`. Deja de incumplir cuando `INT-002` entregue `DiaPresentable` según ADR-008. La regla no se exime: se declara el fichero que incumple y la condición que lo corrige.

#### 4.4 Dónde vive cada cosa: la página selecciona, el subsistema calcula

De la sección «Implementation View», subsección «Dónde vive cada cosa» de la arquitectura, que decide qué lado de la frontera hace cada cosa. Su criterio es único y es el que hace R1 cumplible: **la página selecciona, el subsistema calcula.** Ninguna fila asigna a `Portal.Web` un cálculo de dominio, porque R1 lo prohíbe y ADR-008 le da la salida: el contrato entrega el día ya resuelto.

| Si el código trata de… | Vive en | No vive en |
|---|---|---|
| Decidir qué botón de fichaje mostrar y con qué texto y clase | COMP-004, que lo entrega en `DiaPresentable.tipoDeBoton`, `textoDelBoton` y `claseDelBoton` | La página, que lo nombraría como tipo de dominio y violaría R1 |
| Seleccionar qué control dibujar con esos campos y renderizarlo | COMP-001 | El subsistema, que no conoce HTML ni el diseño a medida |
| Una hora y su conversión a Europe/Madrid | COMP-004, en un solo punto de conversión, y el escritor del CSV al exportar | Ninguna página; ninguna otra parte del dominio |
| Sellar el instante del clic y generar la clave de idempotencia | El script de la página, en el navegador | El servidor, que los recibe y no los recalcula |
| Validar la secuencia de la marca y rechazar un tipo que no corresponde | COMP-004 | La página, que puede estar mostrando un estado de hace cinco minutos |
| Un nombre de atributo de AD | COMP-003, leído de configuración | Ningún otro módulo, y nunca un literal en código |
| Un claim del token y la derivación del nivel de permiso | COMP-002 | Ningún otro módulo (ADR-007) |
| Decidir si una operación de RRHH se ejecuta | El subsistema de dominio que la ejecuta, además de la página | Solo la página, que deja la operación al alcance de quien construya la petición |
| Abrir y cerrar la transacción de una acción auditada | El subsistema de dominio, con COMP-006 escribiendo dentro | La página, que dejaría el rastro fuera |
| Proyectar los atributos de AD y unir la categoría del trabajador | COMP-003 | La página, que duplicaría el identificador de AD |

#### 4.5 Instantes y zonas horarias

De la sección «Implementation View — Guías de diseño», subsección «Instantes y zonas horarias» de la arquitectura.

- Todo instante se persiste como `timestamptz` y se transporta como tipo de instante. Un `string` con formato de fecha reintroduce la ambigüedad de octubre después de haberla resuelto en el esquema.
- La conversión a Europe/Madrid ocurre en **exactamente dos sitios**: al renderizar para el actor y al escribir el CSV. Un tercer sitio es un defecto.
- El instante de un fichaje es el que envía el cliente y **no se corrige al recibirlo**. Si el servidor lo reescribe para arreglarlo, rompe CON-021 y el rastro registra algo que no ocurrió.
- La ventana de un mes natural se calcula en Europe/Madrid y sus bordes son `00:00:00.000000` y `23:59:59.999999` del día. Un borde calculado en UTC pierde o duplica marcas en la última hora del mes.

#### 4.6 Escritura, transacción y auditoría

De la sección «Implementation View — Guías de diseño», subsección «Escritura, transacción y auditoría» de la arquitectura, de sus ADR-004 y ADR-006, y de la vista de datos.

- La transacción la abre el subsistema de dominio. El rastro se escribe dentro de ella; nunca abre la suya y nunca la abre la página.
- **El tipo de auditoría lo elige la acción, no el programador.** Corrección de fichaje usa `RegistroDeCorreccionDeFichaje`; las otras cuatro usan `RegistroDeAccion`. Una llamada con un campo opcional relleno a mano es el molde único que ADR-004 evita.
- **`elementoAfectado` se declara como texto, y no admite interpretación.** `varchar(128)` en la entidad y `varchar(128) NOT NULL` en su tabla, sin conversión: las cuatro acciones auditadas no apuntan a una sola tabla —tres nombran una noticia y la cuarta un empleado de AD, cuyo identificador es texto opaco—, de modo que declararlo `Guid` o `uuid` deja la cuarta ruta sin poder registrar a quién afectó y el rastro de NFR-003 dejaría de nombrar a la persona sobre la que se actuó. `marcaAfectadaId` de `RegistroDeCorreccionDeFichaje` sí es `uuid`, porque apunta a una sola tabla, y esa diferencia es deliberada. De la vista de datos de la arquitectura.
- **Un rechazo no deja rastro:** si la validación falla, no ocurrió el acto que NFR-003 audita.
- **El fichaje del empleado no escribe ningún registro de auditoría.** NFR-003 audita la corrección o inserción de RRHH, no la pulsación del empleado: la marca es ya su propio registro, con autor y hora del clic. Un registro añadido ahí es una quinta ruta que ningún requisito nombra y carga el único camino con umbral de 1 s (SS-P-02).
- Despublicar cambia `publicada` a `false`; **nunca ejecuta un `DELETE`**. El portal no tiene ninguna operación de borrado de una noticia ni de un registro de auditoría.
- **El conflicto de la clave de idempotencia es una respuesta correcta, no un error.** Se devuelve la marca existente con su hora original y con el mismo código de resultado que un reintento exitoso. La inserción es `INSERT ... ON CONFLICT (clave) DO NOTHING`: cuando no hay fila, se relee la marca por su clave. El árbitro del duplicado es el índice único de la base, nunca una comprobación en memoria, de modo que un reinicio del proceso entre el corte y el reintento no convierte un reintento en una segunda marca.
- **Un `DbContext` por petición y ninguna instancia compartida entre peticiones.** El portal no guarda estado entre peticiones (NFR-002); un contexto compartido reintroduce el estado de sesión que nadie declaró y sirve a dos actores el mismo dato rancio.
- **El destacado es una bandera manual con unicidad parcial, no una regla.** `Noticia.destacada` es una columna booleana con índice único parcial sobre el predicado `destacada = true`, y marcar retira la bandera anterior en la misma transacción (ADR-006). No hay tabla de «destacados vigentes», ni columna de caducidad, ni contador de lecturas, ni orden de promoción (SS-F-12). El segundo administrador cuya marca choca recibe un conflicto y su transacción reintenta retirando la anterior; el resultado es una sola bandera.

**Las tres unicidades del esquema, y ninguna es opcional.** De la vista de datos de la arquitectura. Una propiedad de índice se verifica leyendo el esquema, y un comentario en prosa no impide duplicar una marca.

| Unicidad | Sobre qué | Qué garantiza |
|---|---|---|
| Índice único | `MarcaDeFichaje.claveIdempotencia` | Un reintento devuelve la marca guardada en vez de crear una segunda (SS-R-04, AC-005) |
| Índice único parcial `WHERE destacada = true` | `Noticia.destacada` | Como mucho un banner a la vez (SS-U-09, ADR-006) |
| Índice único | `CategoriaDelTrabajador.idEmpleadoAD` | La segunda asignación de categoría a la misma persona es un `UPDATE`, y el rastro conserva las dos acciones |

#### 4.7 Consulta del directorio

De la sección «Implementation View — Guías de diseño», subsección «Consulta del directorio» de la arquitectura.

- La consulta LDAP lleva el filtro; no se trae el directorio y se filtra en memoria.
- Un atributo ausente se devuelve ausente: ni un valor por defecto, ni una cadena vacía con un guion, ni la omisión de la entrada. La ausencia llega hasta la capa visual, que es donde el diseño a medida la pinta.
- Una AD que no responde produce un error explícito, **nunca una lista vacía**. Una lista vacía es una afirmación sobre la plantilla.
- La categoría del trabajador se une a la proyección en COMP-003, no en la página.
- Una operación que escribe sobre una persona comprueba antes que esa persona existe en el directorio: un identificador que no resuelve se rechaza sin escribir ni el dato ni su registro de auditoría. Un rastro de una acción sobre nadie es lo que NFR-003 existe para impedir.

#### 4.8 Capa visual

De la sección «Implementation View — Guías de diseño», subsección «Capa visual» de la arquitectura.

- Una página no habla con la base, no lee claims y no nombra un atributo de AD. Habla con su *page model*, y el *page model* con la interfaz del subsistema.
- El estado que decide un botón o un banner lo sirve el servidor al renderizar. El script de la página gestiona la cola de reintento y nada más.
- Los cuatro estados vacíos tienen texto y acción propios. Red caída ofrece reintentar; ausencia real ofrece cambiar el criterio. Fusionarlos hace fallar AC-003 por una razón que no está en la pantalla (SS-U-13).
- El texto del diseño a medida se implementa salvo cuando afirma un comportamiento que la regla no tiene, y entonces prevalece la regla (SS-U-14). El diseño manda sobre forma, color, orden y rótulo.
- La capa visual entrega un documento HTML completo con su hoja de estilo: la maqueta del diseño a medida es la fuente de los tokens, y una página que sea un fragmento no la implementa (CON-019).

#### 4.9 Configuración y secretos

De la sección «Deployment View» de la arquitectura, que enumera las claves de configuración, el módulo que las lee y quién pone el valor real.

- Ninguno de estos valores se versiona con valor real (CON-014). Un literal en código es el defecto que hace fallar CON-014 en el despliegue, cuando ya nadie lo busca.
- **El arranque falla de forma explícita si falta un valor de configuración obligatorio.** Un valor ausente sustituido por un valor por defecto produce un portal que arranca contra el sistema equivocado. Sin emisor no hay mecanismo de identidad, y un portal que arranca sin él arranca sin identidad (ADR-007).
- **El mapeo de atributos es el único sitio donde se corrige una divergencia entre el directorio sustituto y el AD real** (R004). No se corrige en código, ni en un módulo de dominio, ni en la vista.

**Las claves de configuración, con el nombre que la arquitectura les fija.** Una clave escrita de otra forma no la lee nadie.

| Clave de configuración | Qué configura | Módulo que la lee |
|---|---|---|
| `Oidc:Authority` | El issuer del proveedor | `Portal.Identity` |
| `Oidc:ClientId` / `Oidc:ClientSecret` | El cliente OIDC ya registrado | `Portal.Identity` |
| `Oidc:RedirectUri` | La URL de retorno, registrada contra el nombre de host que fije Infraestructura | `Portal.Identity` |
| `Ldap:Host` / `Ldap:Port` | El controlador de dominio | `Portal.Directory` |
| `Ldap:BaseDn` | La raíz de búsqueda | `Portal.Directory` |
| `Ldap:BindUser` / `Ldap:BindPassword` | La cuenta de enlace de solo lectura | `Portal.Directory` |
| `Ldap:AttributeMap` | Los nombres de los siete atributos de AD, uno por entrada | `Portal.Directory` |

**`Ldap:AttributeMap` declara siete nombres, y los siete son obligatorios.** `MapaDeAtributosDeAd` los exige uno a uno y `Validar()` lanza si alguno llega en blanco: un mapa con un nombre ausente deja el portal sin arrancar. Los siete son el identificador de la cuenta, el nombre, y los cinco atributos que la ficha del directorio muestra —puesto, departamento, oficina, email y extensión—.

| Atributo del mapa | Qué es | De dónde sale su valor |
|---|---|---|
| `Identificador` | El id de usuario de AD | Configuración, como los otros seis |
| `Nombre` | El nombre de la persona | Configuración |
| `Puesto` | El puesto, que puede llegar vacío (R001) | Configuración |
| `Departamento` | El departamento | Configuración |
| `Oficina` | La oficina | Configuración |
| `Email` | El correo corporativo | Configuración |
| `Extension` | La extensión telefónica, que puede llegar vacía (R001) | Configuración |

Ninguno de los siete lleva valor por defecto en la propiedad: un nombre inventado en código es el defecto que hace fallar CON-014 en el despliegue, cuando ya nadie lo busca. `Puesto` y `Extension` pueden llegar **vacíos en el dato** y no en la configuración: la entrada existe y su valor está ausente, y así se devuelve hasta la capa visual.

#### 4.10 Prueba

De la sección «Implementation View — Guías de diseño», subsección «Prueba» de la arquitectura, del mapa de módulos y del Development Case.

- **Un proyecto de prueba por subsistema** (`Portal.Tests`, con xUnit), y la prueba de un subsistema no necesita arrancar la capa visual.
- **El directorio de prueba trae entradas con puesto y extensión vacíos desde la primera ejecución** (CON-014): es cómo R001 aparece del lado del equipo antes de aparecer con datos reales.
- Cada iteración incluye, como mínimo: el escenario de corte de red con reintento hasta 5 minutos, marca del cliente y sin duplicado (AC-005, CON-021, CON-022); el de primer uso sin formación previa (AC-004); y la medición de los umbrales de carga de página y de la operación de fichar (NFR-001). Todo contra sustitutos.
- **Las cuatro propiedades de AC-005 se prueban por separado**, y una marca duplicada o una hora de reconexión no se detectan leyendo el código.
- **La noche del cambio de hora de octubre tiene su propio caso**, con dos marcas en la hora repetida y el CSV resultante comprobado (R007).
- **Las dos formas de auditoría se prueban con casos separados**, más un caso que verifique que un fichaje normal no crea registro de auditoría (ADR-004).
- Sin caché de cliente en ninguna parte: ni PWA, ni service worker, ni app instalable, ni copia local del directorio o de las noticias. Lo único que toca el almacenamiento del navegador es la cola del fichaje (FR-012).
- **Una propiedad que prohíbe algo se prueba con el caso que intenta lo prohibido.** Buscar el nombre delator en el árbol no distingue el mecanismo del residuo; provocar la situación y exigir la negativa, sí. De la sección «Guidelines and Procedures» del Development Case, y de ADR-007.

#### 4.11 La frontera de identidad

De la sección «Architectural Goals and Constraints», `ADR-007`, y de su dictamen sobre CR #4, que separan las dos piezas que la ausencia de mecanismo confundía. Es la convención más reciente del proyecto y la que más fácilmente se incumple al escribir código nuevo.

| Pieza | ¿Se sustituye? | Regla |
|---|---|---|
| Validación del token — firma contra el JWKS del emisor, emisor, audiencia, caducidad | **No, nunca** | Ninguna ruta de código la omite y ninguna configuración la desactiva. Un validador sustituido no es un validador: es la ausencia del mecanismo que CON-004 exige |
| **Emisor** del token | **SÍ — es el sustituto de CON-014** | `Oidc:Authority` vale el emisor de prueba en el entorno del equipo y el Keycloak corporativo en el despliegue. Los dos son emisores OIDC y el código no los distingue |
| Resolución del nivel de permiso | **No** | Una sola función total sobre los claims de un token **ya validado**, en `Portal.Identity`. Ningún otro módulo lo deriva |

- **La audiencia se comprueba contra `Oidc:ClientId`.** `ValidateAudience = true` con `ValidAudience` tomado de esa clave: aceptar un token emitido para otro cliente del mismo realm deja el nivel privilegiado al alcance de quien tenga ese otro cliente, y la primera fila de esta tabla deja de significar lo que dice. Si el emisor de prueba no puede emitir con esa audiencia, el remedio es cambiar el emisor de prueba y nunca el validador — es la frontera que CON-014 y ADR-007 trazan.
- **Ninguna clase del portal «hace de usuario».** El sustituto de identidad no es un proveedor de identidad: es un emisor. Un proveedor de sustitución dentro del árbol es el mecanismo escrito dos veces, una de ellas sin validar.
- **La única entrada del nivel de permiso son los claims de grupo de un token validado.** Ni cabecera, ni parámetro de query, ni cookie, ni campo de formulario, ni variable de entorno lo resuelven.
- **Sin claim de grupo el nivel es empleado**, no un error: FR-001 exige que todo sujeto autenticado pueda fichar. Un valor de grupo no reconocido no aporta nada y nunca escala. **Sin token, o con uno que no valida, no hay nivel y la petición se desafía** — «sin claim» y «sin autenticación» son dos estados distintos.
- **La función que deriva el nivel es total y monótona:** devuelve siempre uno de los dos niveles declarados y sólo el grupo de RRHH nombrado en configuración eleva a RRHH. No hay tercer nivel ni matriz de roles.
- **Se resuelve por petición desde el sujeto validado:** no se almacena, no se cachea y no viaja como parámetro que un llamador pueda fijar.

### 5. Qué comprueba una revisión

Una revisión de código comprueba, en este orden:

1. Que el cambio ejecuta lo que su petición aprobada pide, y nada más. Un alcance mayor que el declarado se rechaza aunque el código esté bien.
2. Que respeta las seis reglas de dependencia `R1` a `R6` de 4.3. Cada una se comprueba por el procedimiento que su fila fija: `R1` buscando los tipos de cada módulo en `Portal.Web`, `R2` leyendo el `.csproj` y los espacios de nombres de `Portal.Contracts`, `R3` y `R5` por los `.csproj`, `R4` buscando la conexión y la cadena en el árbol, y `R6` buscando los dos tipos de registro de auditoría. Una referencia o un tipo que las cruce no se discute, se rechaza.
3. Que los cuatro paquetes de 4.1 siguen en su línea 10.0.0 y que no se ha añadido ninguna biblioteca para los cinco mecanismos que se resuelven sin una (4.1).
4. Que no hay ningún valor de sistema real en el código: ni issuer, ni client secret, ni host LDAP, ni credenciales. Todo eso va en configuración con marcadores, bajo las claves de 4.9 (CON-014) — y que el arranque falla de forma explícita cuando falta uno obligatorio, incluidos los siete nombres de `Ldap:AttributeMap`.
5. Que la marca de tiempo del fichaje sigue viniendo del cliente, que el reintento sigue siendo idempotente y que el conflicto de clave devuelve la marca existente con su hora original (CON-021, FR-011).
6. Que no se copia dato del empleado a la base de datos del portal y que no se escribe en AD (CON-012, CON-013).
7. Que las dos formas de auditoría siguen separadas: valor anterior y motivo solo donde NFR-003 los pide, ninguna acción auditada sin autor y marca de tiempo, ningún registro de auditoría en la ruta del fichaje normal (NFR-003, ADR-004), y que cada clase persistida declara por columna el mismo tipo que su tabla —`elementoAfectado` como texto, `marcaAfectadaId` como `uuid`— (4.6).
8. Que el esquema conserva las tres unicidades de 4.6 y que el destacado sigue siendo una bandera manual sin caducidad ni orden de promoción (SS-U-09, SS-F-12, ADR-006).
9. Que la interfaz implementa el diseño de `docs/inputs/employee-portal-design.html`, que el texto va en español y que ningún texto del diseño afirma un comportamiento que la regla no tiene (CON-019, CON-023, SS-U-14).
10. Que el nivel de permiso se deriva sólo de los claims de un token validado, que ningún valor escrito por el cliente lo resuelve, que la audiencia se comprueba contra `Oidc:ClientId`, que el validador no es sustituible y que el emisor es lo único sustituible (ADR-007, 4.11).
11. Que la construcción y las pruebas pasan en la CI y que el cambio no introduce credenciales ni datos de producción (CON-008). Un trabajo de pruebas que no ejecuta ninguna prueba no cuenta como verde.
12. Que lo que se afirma en la entrega está respaldado: un resultado de CI, una prueba que corrió, una medición tomada. Una cifra sin fuente se trata como un defecto.
13. Que toda tabla del cambio que enumere o cuente elementos de un registro ajeno coincide con ese registro, y que toda propiedad expresada como prohibición tiene el caso que la intenta (Development Case, «Guidelines and Procedures»).
14. Que un contrato que el cambio modifica —una firma, un tipo, una columna— ha bajado a todos sus consumidores en el mismo cambio: al Design Model, a la tabla de traza, al árbol y a la prueba. Un consumidor que declara todavía la forma anterior es un defecto, y el contrato que se compila es el del Design Model.

El veredicto de la revisión es una palabra — aprobado o rechazado — con el hallazgo que lo motiva, y su cierre lo hace la misma revisión que lo emitió. Un defecto cuya condición de cierre sea una propiedad negativa no se cierra leyendo el código: se cierra con el caso que la intenta, ejecutado, y con su resultado.
