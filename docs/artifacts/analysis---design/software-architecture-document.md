## Document Control
- **Phase:** Elaboration
- **Status:** Baseline de arquitectura de Elaboración iteración 2 — las cinco vistas 4+1 están dibujadas, los mecanismos de diseño están resueltos a capacidad, propiedad y paquete anclado, las interfaces llevan sus operaciones, la frontera de identidad tiene decisión escrita (ADR-007) y el reparto de responsabilidad de la capa visual está resuelto por contrato (ADR-008)
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Base:** baseline de Elaboración, no candidata. El despiece en subsistemas y las cinco decisiones de Inception se conservan; lo que cambia es la resolución de los mecanismos de abstracto a concreto, la firma de las cinco interfaces, la vista de implementación, la vista de datos con los tipos de auditoría, ADR-007 sobre la frontera de identidad y ADR-008 sobre el día resuelto para presentación
- **Riesgos:** los doce del Risk List (R001 a R012): diez vigentes —seis Significant y cuatro Moderate— y dos retirados con la cita del artefacto que eliminó su causa
## Architectural Representation
| Vista 4+1 | Qué fija esta iteración | Diagrama | Estado |
|---|---|---|---|
| Lógica | Seis subsistemas, cada uno encapsulando un área de cambio, las cinco interfaces con sus operaciones y las dos dependencias externas | Diagrama de componentes | Dibujada |
| De proceso | El único elemento asíncrono del portal y el único estado de cliente; la concurrencia que el esquema arbitra y la que no existe | Diagrama de actividad | Dibujada |
| De despliegue | Parque interno de Windows Server, los dos sistemas externos dentro de la red, HTTPS con certificado de la CA corporativa, y los valores de configuración `Ldap:*` y `Oidc:*` | Diagrama de despliegue | Dibujada |
| De casos de uso | Cuatro escenarios arquitectónicamente significativos atravesando los subsistemas: UC-001, UC-003, UC-005 y UC-009 | Cuatro diagramas de secuencia | Dibujada |
| De implementación | Ocho módulos de una solución, la dirección de las dependencias y las seis reglas que una revisión de código comprueba | Diagrama de componentes | Dibujada |
| De datos | Las cuatro cosas que el portal persiste, las dos formas de auditoría como tipos distintos y las dos restricciones de unicidad | Diagrama de clases | Dibujada |

Los dos diagramas que cruzan vistas y por eso no se asignan a una sola: el de **frontera de transacción y exclusión mutua** está en «Architectural Goals and Constraints», junto a los mecanismos de diseño, porque describe cómo se comporta el mecanismo de persistencia y no una vista del sistema; y el de **escrituras por ruta** está en «Size and Performance», porque su propósito es dimensionar la ruta con umbral de un segundo.

Vistas que el alcance no pide y por qué: no se dibuja vista de estado del dominio —los estados que un actor ve son de pantalla y viven en el Design Model, que es donde el User Interface Designer ya los publicó—; no se dibuja diagrama de tiempo real, porque no hay plazo duro en el alcance y el único techo temporal de 5 minutos es una política de cliente, no un requisito de tiempo real.
## Architectural Goals and Constraints
Esta sección fija lo que la arquitectura no puede negociar: las consecuencias estructurales de cada objetivo y restricción declarados, las versiones ancladas, las ocho decisiones que gobiernan el resto del diseño, los mecanismos resueltos a capacidad, propiedad y paquete, el dictamen sobre CR #4 y el estado de los doce riesgos del registro (R001 a R012): diez vigentes y dos retirados. Lo que aquí queda fijado, un rol posterior no lo cambia sin reabrir la arquitectura.

### Del objetivo a la consecuencia estructural

| Objetivo o restricción | Consecuencia en la arquitectura |
|---|---|
| NFR-003 — rastro con autor y marca de tiempo, y con valor anterior y motivo solo en la corrección de fichaje | Un subsistema de auditoría propio (COMP-006) con **dos tipos de registro**, no un molde único (ADR-004). La escritura de la acción auditada y la de su rastro van en la misma transacción |
| CON-021, CON-022, FR-011, AC-005 — la hora la sella el cliente y el reintento tiene techo de 5 minutos | El instante se persiste como instante absoluto y la clave de idempotencia es la que hace que un reintento no cree una segunda marca (ADR-003). El reintento vive en el navegador, no en el servidor: el portal no mantiene estado entre peticiones |
| CON-012, CON-006, CON-013 — el dato del empleado se lee de AD bajo demanda y nunca se copia | Un único subsistema (COMP-003) conoce los nombres de atributo de AD; la base del portal guarda solo «id de usuario de AD → categoría» (ADR-002). No hay componente de sincronización, ni cola de reconciliación, ni caché |
| CON-004, CON-005 — Keycloak es proveedor OIDC interno; dos niveles de permiso derivados de claims | Un único punto valida el token y deriva el nivel de permiso (COMP-002), y solo ese punto: la validación no es sustituible y el sustituto de CON-014 es un emisor, no un validador (ADR-007). Ningún otro subsistema lee claims |
| CON-001, CON-002, CON-003, CON-007 — .NET 10, Razor Pages sin SPA, PostgreSQL 18, Windows Server interno | Aplicación web única, renderizada en servidor, con script a nivel de página solo donde el reintento del fichaje lo exige (ADR-001). Sin capa de cliente que mantener, sin router de cliente |
| CON-019, CON-023 — diseño a medida con autoridad sobre la capa visual, texto en español | COMP-001 implementa `docs/inputs/employee-portal-design.html`; la capa visual no se rediseña. Un control del diseño que ningún FR declare se registra donde vive su elemento (R008) |
| CON-008, CON-017 — la CI aloja build y pruebas y nunca despliega | La CI no es un nodo de la arquitectura en ejecución: publica el artefacto y despliega Infraestructura |

### Tecnologías declaradas y versiones ancladas

Las tres que el stakeholder declaró están ancladas contra la política de versiones de la empresa; ninguna se propone aquí. Las cuatro bibliotecas de la tabla de mecanismos se resolvieron contra el registro oficial y contra esa misma política, y su versión mayor la impone el ancla de CON-001.

| Tecnología | Versión anclada | Origen | Efecto arquitectónico |
|---|---|---|---|
| .NET | 10 (mayor fija, parche flota) | CON-001 | Runtime del servidor de aplicaciones y de todos los subsistemas |
| ASP.NET Core Razor Pages | 10 | CON-002 | COMP-001 renderiza en servidor; sin framework de cliente ni router de cliente |
| PostgreSQL | 18 (mayor fija, parche flota) | CON-003 | Único almacén persistente; transacción única para acción + rastro |

**Lo que esta tabla no nombra, y por qué.** El stakeholder no declaró ninguna biblioteca: ni un cliente LDAP concreto, ni un manejador OIDC concreto, ni un motor de acceso a datos. Elaboration las resuelve con la política de versiones delante, y el resultado está en la tabla de mecanismos de diseño, donde cada paquete aparece con la razón por la que su versión mayor es la que es.

### ADR-001 — Aplicación web única renderizada en servidor, sin capa de cliente

- **Contexto:** intranet para 200 empleados, 3 oficinas, una única instancia desplegada. CON-002 excluye framework de cliente y router de cliente; CON-011 limita los navegadores a Chrome y Edge actuales; CON-019 fija la capa visual.
- **Decisión:** un único proceso de servidor con Razor Pages para todas las pantallas, más un script a nivel de página en la pantalla de fichaje para la cola de reintento. Sin segundo despliegue, sin API pública consumida por un cliente separado.
- **Alternativas consideradas y por qué no:** (a) *SPA con API separada* — exige framework de cliente y router de cliente, que CON-002 prohíbe, y duplica la superficie de artefactos sin que ninguna restricción declarada lo pida; (b) *dos despliegues, web y API* — convierte un problema de una sola instancia en un problema de red entre procesos, y el alcance no declara ningún consumidor de la API aparte de las propias páginas.
- **Consecuencias:** el estado vive en el servidor y en la base, no en el cliente. Un cambio de pantalla no rompe un contrato de API que nadie más consume. La contrapartida aceptada es que la interactividad rica es limitada — y el alcance no la declara.

### ADR-002 — Un subsistema conoce AD; el resto proyecta

- **Contexto:** CON-006 hace de AD el sistema de registro; CON-012 prohíbe copiar el dato del empleado; CON-013 prohíbe escribir en AD. R001 anticipa huecos en puesto y extensión. R004 anticipa divergencia entre el directorio sustituto y el real.
- **Decisión:** COMP-003 es el único elemento que conoce el host LDAP, la base DN, los nombres de atributo y su forma. Expone una interfaz de consulta y devuelve fichas proyectadas. Ningún otro subsistema ve un atributo LDAP ni una conexión. El portal persiste exclusivamente el par «id de usuario de AD → categoría del trabajador».
- **Alternativas consideradas y por qué no:** (a) *copia periódica de la plantilla a la base del portal* — contradice CON-012 de forma directa y crea exactamente el proceso de sincronización y la reconciliación que el alcance excluye; (b) *caché en memoria de la plantilla para ahorrar consultas* — no hay umbral de rendimiento declarado que la justifique (NFR-001 habla de carga de página y de la operación de fichar, no del directorio) y una caché envejece el dato sin que nadie haya aceptado esa vejez; (c) *leer AD desde cada página que lo necesite* — reparte los nombres de atributo por toda la aplicación y multiplica el sitio donde R004 tendría que corregirse.
- **Consecuencias:** una diferencia de nombre de atributo es un cambio de configuración en un solo punto. Si AD no responde, el directorio informa indisponibilidad (SS-R-03) en lugar de devolver una lista vacía. El coste aceptado es una consulta LDAP por búsqueda: es lo que el alcance pide.

### ADR-003 — Idempotencia por clave, con el instante sellado por el cliente

- **Contexto:** CON-021 fija que la marca de tiempo es la del clic enviada por el cliente; CON-022 y FR-011 fijan el reintento con techo de 5 minutos; AC-005 exige que no se pierda ni se duplique. R005 registra que un reloj de puesto desviado escribe una hora que no es la del clic.
- **Decisión:** la página sella el instante y genera una clave de idempotencia **por pulsación**, guarda el par en `localStorage` y reintenta el mismo POST con el mismo par. El servidor impone un índice único sobre la clave y resuelve el conflicto devolviendo la marca ya guardada. El instante se persiste como instante absoluto (`timestamptz`), nunca como hora local.
- **Alternativas consideradas y por qué no:** (a) *sellar la recepción en el servidor* — contradice CON-021: el rastro registraría una hora que no es la del clic; (b) *deduplicar por «empleado + minuto»* — dos pulsaciones legítimas del mismo empleado en el mismo minuto entrarían en conflicto, que es justo lo que FR-011 declara que no puede ocurrir; (c) *cola de reintento en el servidor* — el portal pasaría a mantener estado entre peticiones y a necesitar un proceso en segundo plano, sin que el alcance lo declare; el corte de red es del cliente y el cliente es quien lo sufre.
- **Consecuencias:** un reintento y una primera pulsación son indistinguibles para el servidor, y eso es lo correcto. Lo que el portal no puede corregir es el desvío del reloj de puesto: R005 queda aceptado y su contingencia es UC-009, con su rastro completo. El instante absoluto deja además la hora repetida de octubre fuera del dato (R007): la ambigüedad solo existiría si se guardara hora local.

### ADR-004 — Dos formas de registro de auditoría, no un molde único

- **Contexto:** NFR-003 exige autor y marca de tiempo para publicar, editar y despublicar una noticia y para cambiar la categoría de un trabajador, y exige **además** valor anterior y motivo solo para la corrección o inserción de un fichaje. R006 registra que un molde único iguala los dos grupos.
- **Decisión:** COMP-006 expone dos operaciones y la vista de datos declara dos entidades. La común lleva autor, instante, acción y elemento afectado. La de corrección de fichaje añade valor anterior y motivo. Son tipos distintos, no un tipo con dos campos opcionales. Se escriben en la misma transacción que la acción que registran. **El fichaje normal del empleado no produce ninguno de los dos registros:** NFR-003 no lo enumera, y la marca es ya su propio registro con autor y hora del clic.
- **Alternativas consideradas y por qué no:** (a) *una tabla de auditoría con columnas `valor_anterior` y `motivo` anulables* — un molde único que invita a rellenarlas donde no tocan, y NFR-003 dice que solo la corrección las guarda; (b) *registrar solo la versión final de una noticia editada* — destruye el rastro de lo que la gente leyó, que es lo que FR-006 prohíbe; (c) *auditar en el cliente* — el rastro quedaría bajo control de quien lo protagoniza; (d) *una tercera forma que registre cada fichaje normal* — añade una segunda escritura al único camino con umbral de 1 segundo (SS-P-02) para un registro que ningún requisito pide.
- **Consecuencias:** el Test Designer escribe casos separados para los dos grupos, de modo que añadir valor anterior donde no toca sea un fallo visible, y un caso que verifique que un fichaje normal no crea registro de auditoría. La transacción única hace que una acción auditable no pueda quedar sin rastro (SS-R-08). El efecto sobre SS-P-02 es favorable y está medido en la vista de casos de uso: la ruta de fichar hace una escritura.

### ADR-005 — Un solo almacén transaccional, sin Data Model

- **Contexto:** el portal persiste fichajes, noticias, una fila por empleado con su categoría y los registros de auditoría. CON-018 excluye la migración. El Development Case declara el OPTIONAL Data Model como no disparado.
- **Decisión:** un único esquema en PostgreSQL 18 dentro de una única instancia, accedido por los cuatro subsistemas de dominio a través de una frontera de persistencia común. La acción auditada y su rastro se escriben en la misma transacción, y la transacción la abre el subsistema de dominio.
- **Alternativas consideradas y por qué no:** (a) *un almacén por subsistema* — multiplica la imposibilidad de escribir acción y rastro de forma atómica, que es la propiedad que NFR-003 y SS-R-08 exigen; (b) *event sourcing* — no hay requisito declarado de reconstruir el pasado hasta un instante, y el portal no importa historia (CON-018); (c) *un fichero compartido* — es exactamente la práctica que el proyecto sustituye.
- **Consecuencias:** el detalle de tablas y migraciones vive en el Design Model, no aquí. El backup y la restauración son de Infraestructura (CON-020).

### ADR-006 — El destacado manual se cumple con unicidad parcial, no con una regla de aplicación

- **Contexto:** FR-008 permite marcar y desmarcar; SS-U-09 y la Supplementary Specification fijan que como mucho una noticia lleva el banner; SS-F-12 prohíbe cualquier regla que promocione una noticia por su cuenta. R008 anticipa controles del diseño sin FR declarado.
- **Decisión:** `Noticia.destacada` es una columna booleana con un índice único parcial sobre el predicado `destacada = true`. Marcar retira la bandera anterior y pone la nueva en la misma transacción. No hay tabla de «destacados vigentes», ni columna de caducidad, ni contador de lecturas, ni orden de promoción.
- **Alternativas consideradas y por qué no:** (a) *garantizar «como mucho una» en la capa de aplicación* — dos administradores publicando a la vez dejan dos banderas y la pantalla elige una por orden de lectura, que es la regla automática que SS-F-12 prohíbe; (b) *una tabla de destacados con fecha de vigencia* — introduce un segundo lugar donde vive el estado editorial y una caducidad que el alcance excluye expresamente; (c) *no restringirlo y dejar que la pantalla muestre la primera* — convierte una decisión de RRHH en un orden de lectura.
- **Consecuencias:** la propiedad del banner se verifica leyendo el esquema, no probando la pantalla. El segundo administrador cuya marca choca recibe un conflicto y su transacción reintenta retirando la anterior; el resultado final es una sola bandera, que es lo que el requisito pide.

### Mecanismos de diseño — de la capacidad abstracta al paquete anclado

Inception nombró cada mecanismo por la capacidad que debía aportar. Elaboration añade las dos columnas que faltaban: **qué paquete lo implementa** y **quién lo posee**. Un mecanismo sin dueño único es un mecanismo que dos subsistemas implementarán de dos formas distintas, y esa divergencia es exactamente lo que ADR-002 y ADR-004 existen para impedir.

**Sobre las versiones de los paquetes.** La política de versiones de la empresa ancla dos cosas y solo dos: `.NET 10` (CON-001) y `PostgreSQL 18` (CON-003). No hay ningún pin de biblioteca. Cada paquete de la tabla se resolvió contra el registro oficial y contra esa política: el registro ofrece hoy la línea 11.x de los cuatro paquetes de .NET, que exige el runtime .NET 11 y **rompería el ancla de CON-001**. Por eso los cuatro se anclan en `10.0.0`, la línea que acompaña al framework declarado. No es una versión elegida por preferencia: es la única línea compatible con la restricción que el stakeholder fijó.

| Mecanismo | Capacidad que aporta | Propiedades que debe cumplir | Paquete y versión anclada | Dueño único |
|---|---|---|---|---|
| Autenticación federada | Redirigir al proveedor, validar el token y leer los roles de sus claims | Un solo punto valida y deriva el nivel; ningún otro subsistema lee un claim; los valores de conexión vienen de configuración (SS-F-06); **el emisor es sustituible y la validación no (ADR-007)**; sin claim de grupo el nivel es empleado y sin token se desafía | `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0 | COMP-002 |
| Lectura de directorio | Consultar AD por LDAP bajo demanda y proyectar sus atributos | Solo lectura, jamás escritura (CON-013); un campo vacío se devuelve vacío (SS-U-08); un AD que no responde se informa, no se disfraza de lista vacía (SS-R-03); host, base DN y nombres de atributo en configuración (R004) | `System.DirectoryServices.Protocols` 10.0.0 | COMP-003 |
| Persistencia transaccional | Guardar y consultar bajo una transacción | Un solo esquema; una transacción explícita por operación auditada; la acción y su rastro comparten la transacción (ADR-004); sin estado entre peticiones; la transacción la abre el subsistema de dominio (ADR-005) | `Microsoft.EntityFrameworkCore` 10.0.0 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 | COMP-006 y los cuatro de dominio, a través de la frontera de persistencia |
| Idempotencia | Que un reintento no cree una segunda marca | La clave es por pulsación; el índice único arbitra en la base y no en memoria; el conflicto devuelve la marca existente con su hora original; un reinicio del proceso no cambia el desenlace | Ninguno: `INSERT ... ON CONFLICT` de PostgreSQL 18 sobre un índice único | COMP-004 |
| Instante sin ambigüedad | Registrar la hora del clic y poder rendirla en hora local | Se persiste como `timestamptz`, nunca como hora local; se rinde en Europe/Madrid solo al mostrar y al escribir el CSV; las dos marcas de la hora repetida de octubre son distinguibles | Ninguno: tipo `timestamptz` de PostgreSQL 18 y `TimeZoneInfo` del runtime | COMP-004 |
| Auditoría de dos formas | Registrar la acción auditable con los campos que NFR-003 exige a cada grupo | Dos tipos distintos, no uno con campos anulables (ADR-004); el tipo de corrección y solo él lleva valor anterior y motivo; dos operaciones en la interfaz, no una con parámetros opcionales; nunca se sobrescribe ni se borra un registro | Ninguno: dos entidades del modelo de datos | COMP-006 |
| Exportación tabular | Producir el CSV de un mes natural | RFC 4180 (SS-A-03); ventana de 00:00 del primer día a 23:59:59 del último en Europe/Madrid (SS-R-07); sin umbral de tiempo declarado (SS-P-04); escritura en flujo, sin materializar el mes en memoria | Ninguno: serialización en flujo del propio runtime | COMP-004 |
| Aviso de sin conexión | Decirle al actor que no hay red, distinguiéndolo de que no hay resultados | No copia nada en local; sin PWA, sin service worker, sin caché (SS-D-09); el mensaje se dispara por el fallo de la petición; texto y acción distintos del estado «sin resultados» (SS-U-13) | Ninguno: script a nivel de página (CON-002) | COMP-001 |

**Tres mecanismos que no llevan paquete, y por qué eso es una decisión y no una omisión.** La idempotencia, el instante sin ambigüedad y la auditoría de dos formas se resuelven con lo que la plataforma y el motor ya dan: un índice único, un tipo de dato y dos entidades. Añadir una biblioteca para cada uno habría metido una dependencia que nadie declaró y una versión que nadie ancló. La prueba de que la decisión es la correcta es que las tres son propiedades del esquema y de la firma, y las tres se verifican sin ejecutar el portal.

```plantuml
@startuml
title Mecanismos de diseno de Elaboration — de la capacidad abstracta al paquete anclado, y quien posee cada uno

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Mecanismos que se resuelven con un paquete (anclados a .NET 10, CON-001)" {
  component "Autenticacion federada OIDC\nMicrosoft.AspNetCore.Authentication.OpenIdConnect 10.0.0" as M1
  component "Lectura de directorio LDAP\nSystem.DirectoryServices.Protocols 10.0.0" as M2
  component "Persistencia transaccional\nMicrosoft.EntityFrameworkCore 10.0.0\nNpgsql.EntityFrameworkCore.PostgreSQL 10.0.0" as M3
}

package "Mecanismos que no necesitan paquete: los da la plataforma o el motor" {
  component "Idempotencia por clave\nindice unico + INSERT ON CONFLICT (PostgreSQL 18)" as M4
  component "Instante sin ambiguedad\ntimestamptz + TimeZoneInfo Europe/Madrid" as M5
  component "Auditoria de dos formas\ndos tipos distintos + transaccion unica" as M6
  component "Exportacion tabular\nserializacion en flujo, RFC 4180, sin biblioteca" as M7
  component "Aviso de sin conexion\nscript de pagina, fallo de la peticion" as M8
}

package "Quien posee cada mecanismo — un solo dueno por mecanismo" {
  component "COMP-002 Frontera\nde Identidad" as C2
  component "COMP-003 Proyeccion\ndel Directorio" as C3
  component "COMP-004 Registro\nde Fichajes" as C4
  component "COMP-005 Gestion\nEditorial" as C5
  component "COMP-006 Rastro\nde Auditoria" as C6
  component "COMP-001 Portal Web" as C1
}

M1 --> C2 : SS-I-01
M2 --> C3 : SS-I-02
M3 --> C4
M3 --> C5
M3 --> C3
M3 --> C6
M4 --> C4 : FR-011, SS-R-04
M5 --> C4 : CON-021, R007
M6 --> C6 : NFR-003, R006
M7 --> C4 : FR-002
M8 --> C1 : FR-012

note right of M1
  Un unico manejador: ningun otro
  subsistema lee un claim (R004).
  El emisor es sustituible y la
  validacion no: ADR-007.
end note

note bottom of M2
  LDAP directo en vez del proveedor ADSI: CON-014
  obliga a construir contra un directorio de prueba
  que el equipo controla, y ese sustituto no es un
  AD sobre Windows. La forma de la consulta y los
  nombres de atributo quedan en configuracion.
end note

note bottom of M3
  La version mayor la impone CON-001: EF Core y
  Npgsql 10 acompanan a .NET 10. La 11 del registro
  exige el runtime .NET 11 y rompe el ancla.
end note

note right of M5
  La conversion se hace al mostrar y al
  escribir el CSV, nunca al guardar: guardar
  hora local es lo unico que crea la
  ambiguedad de octubre (R007).
end note

note bottom of M6
  Dos tipos, no uno con campos anulables:
  es lo que R006 evita y lo que el esquema
  de la vista de datos fija.
end note
@enduml
```

#### La frontera de transacción, que es donde vive la atomicidad de ADR-004

El mecanismo de persistencia tiene una propiedad que ningún paquete aporta por sí solo: **quién abre la transacción**. Si la abre la capa visual, el rastro puede quedar fuera; si la abre COMP-006, la acción puede quedar fuera. La abre el subsistema de dominio que ejecuta la acción auditada, y COMP-006 escribe dentro de ella.

```plantuml
@startuml
title Frontera de transaccion y exclusion mutua — las rutas de escritura y quien arbitra el conflicto (ADR-003, ADR-004, ADR-005)

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

participant "COMP-004\nRegistro de Fichajes" as FIC
participant "COMP-006\nRastro de Auditoria" as AUD
participant "Portal.Persistence\nDbContext por peticion" as PER
database "PostgreSQL 18\nindice unico sobre clave_idempotencia" as DB

== Ruta de fichar: una escritura, sin transaccion explicita ==
FIC -> PER : Add(marca)
PER -> DB : INSERT ... ON CONFLICT (clave_idempotencia) DO NOTHING
alt clave nueva
  DB --> PER : 1 fila
  PER --> FIC : marca creada
else clave ya registrada por un reintento
  DB --> PER : 0 filas
  PER --> FIC : la marca existente se relee y se devuelve
end
note right of DB
  El arbitro es el indice unico, no el proceso.
  Dos peticiones simultaneas con la misma clave
  no se bloquean en memoria: una inserta y la
  otra lee. Un reinicio entre el corte y el
  reintento no cambia el desenlace.
end note

== Ruta auditada: dos escrituras, una sola transaccion explicita ==
FIC -> PER : BeginTransaction()
FIC -> PER : leer la marca vigente
PER --> FIC : valor anterior
FIC -> PER : Update o Add de la marca
FIC -> AUD : registrarCorreccionDeFichaje(...)
AUD -> PER : Add(registro de correccion)\nmismo DbContext, misma transaccion
FIC -> PER : Commit()
alt el registro de auditoria falla
  FIC -> PER : Rollback()
  note right of FIC
    La marca no se confirma. Accion sin rastro
    es el estado que SS-R-08 prohibe, y por eso
    la transaccion la abre el subsistema de
    dominio y no la capa visual.
  end note
end

note over PER, DB
  Un DbContext por peticion HTTP y ninguna
  instancia compartida entre peticiones: no hay
  estado de sesion que invalidar y el portal
  sigue sin estado entre peticiones (NFR-002).
end note

note over AUD
  El rastro se escribe dentro de la transaccion
  de quien lo invoca. Si COMP-006 abriera su
  propia transaccion, la atomicidad de ADR-004
  se perderia sin que ningun diagrama lo delatara.
end note
@enduml
```

#### Lo que Elaboration NO elige, y por qué

- **No se elige un motor de acceso a datos alternativo.** Entity Framework Core sobre Npgsql es la línea que acompaña a .NET 10; Dapper o SQL manual serían otra decisión, y ninguna restricción declarada las pide. Lo que la arquitectura exige —transacción explícita por operación auditada e `INSERT ... ON CONFLICT`— se cumple con cualquiera de las tres, y por eso no se reabre.
- **No se elige una biblioteca de validación, de logging ni de serialización.** Cada una sería una dependencia con una versión que la política no ancla, y ninguna aporta una capacidad que ASP.NET Core no dé.
- **No se elige el cliente LDAP de Windows (ADSI).** CON-014 obliga a construir y probar contra un directorio de prueba que el equipo controla, y ese sustituto no es un AD sobre Windows. LDAP directo funciona contra los dos, y es lo que deja R004 con un único sitio donde corregirse.
- **No se elige un proveedor de identidad de sustitución.** ADR-007: lo sustituible es el emisor, y una clase que «hace de usuario» dentro del portal sería el mecanismo de identidad escrito dos veces, una de ellas sin validar.
- **No se inventa ninguna versión.** Las tres tecnologías declaradas salen de CON-001 a CON-003; las cuatro bibliotecas salen del registro, con su mayor atada al ancla de CON-001.

### Riesgos y qué retira la arquitectura de cada uno

**Dos riesgos quedan retirados** —R006 y R007— porque el diseño eliminó su causa y el retiro cita la sección que lo hace. **Los otros diez siguen vigentes**, y este documento declara cuál es la relación de la arquitectura con cada uno en lugar de prometer una mitigación que no existe: a tres los acota sin retirarlos, y a siete no los alcanza ninguna decisión suya. El cuadro y la tabla que siguen enumeran **los doce del Risk List, R001 a R012**, con el mismo recuento que el registro: seis Significant, cuatro Moderate vigentes y dos retirados.

```plantuml
@startuml
title Que retira la arquitectura, que acota y que no alcanza — los doce riesgos del registro (R001 a R012)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Retirados — la causa deja de existir y el retiro se verifica leyendo el modelo" {
  class "R006 molde unico de auditoria" as R6 <<risk>>
  class "R007 hora ambigua de octubre" as R7 <<risk>>
}

package "Acotados — la exposicion sigue vigente y tiene dueno" {
  class "R004 divergencia sustituto-real" as R4 <<risk>>
  class "R005 hora del cliente" as R5 <<risk>>
  class "R008 controles del diseno sin FR" as R8 <<risk>>
}

package "Fuera de lo que una decision de la arquitectura alcanza" {
  class "R001 huecos de atributos en AD" as R1 <<risk>>
  class "R002 adopcion del fichaje" as R2 <<risk>>
  class "R003 cola del gate humano" as R3 <<risk>>
  class "R009 arnes de prueba no en pie" as R9 <<risk>>
  class "R010 lectura cruzada del Design Model" as R10 <<risk>>
  class "R011 clave del ledger sin item de plan" as R11 <<risk>>
  class "R012 arista declarada en la tabla y no en el grafo" as R12 <<risk>>
}

package "Decisiones y trabajo que los retiran o acotan" {
  class "ADR-001 sin capa de cliente" as D1 <<decision>>
  class "ADR-002 un solo dueno de AD" as D2 <<decision>>
  class "ADR-003 clave por pulsacion e instante absoluto" as D3 <<decision>>
  class "ADR-004 dos formas de auditoria" as D4 <<decision>>
  class "ADR-006 unicidad parcial de la bandera" as D6 <<decision>>
  class "ADR-007 el emisor se sustituye y la validacion no" as D7 <<decision>>
  class "ADR-008 el dia llega resuelto para presentacion" as D8 <<decision>>
  class "Arnes de prueba: item 2 del plan fino" as ARN <<work>>
  class "Cobertura del ledger y consulta al grafo: E9" as E9 <<work>>
}

D4 --> R6 : dos tipos, no campos anulables
D3 --> R7 : instante absoluto, nunca hora local
D2 --> R4 : un unico punto donde corregir
D7 --> R4 : un unico punto que lee un claim
D1 --> R4 : la capa visual no repite atributos
D3 --> R5 : el reintento conserva el instante
D7 --> R5 : el servidor no reescribe el instante
D8 --> R8 : la pagina no calcula lo que el contrato entrega
D6 --> R8 : un control del diseno no crea estado de dominio
ARN --> R9 : levanta las tres piezas
E9 --> R10 : tabla derivada releida contra su dueno
E9 --> R11 : toda clave con item y criterio
E9 --> R12 : ninguna arista en sospecha al cierre

note right of R6
  Retirados por decision estructural: la causa
  era la ausencia de la decision y la decision
  esta persistida. Se verifica leyendo el modelo.
end note

note bottom of R4
  R004, R005 y R008 conservan su lugar en el
  registro como vigentes: la decision acota el
  dano y no elimina la causa. Acotar no es retirar.
end note

note bottom of R12
  Dos retirados y diez vigentes —seis Significant
  y cuatro Moderate—: el mismo recuento que el
  Risk List. Una tabla derivada que cuente distinto
  que su registro es el defecto que este cuadro
  existe para no cometer.
end note
@enduml
```

| Riesgo | Qué hace la arquitectura | Qué NO queda cubierto, y quién lo cubre |
|---|---|---|
| R001 — atributos LDAP incompletos en las 3 oficinas | COMP-003 devuelve el campo vacío y la entrada no se oculta (SS-U-08): el portal no puede inventar un dato que AD no tiene | La cobertura real de AD en las 3 oficinas. Se comprueba contra un directorio de prueba con entradas incompletas (CON-014), no contra el AD real |
| R002 — adopción del fichaje digital | Nada: la arquitectura no gobierna la conducta de 200 personas | Se mide con BG-003. Es riesgo aceptado por STK-001 y su tratamiento no recorta alcance |
| R003 — cola del gate humano (CON-015) | Nada: es el reloj de una validación humana antes de que cierre Elaboration | Techo de cola y contingencia «otra iteración», en el Risk List. La arquitectura no lo acorta y no lo promete |
| R004 — divergencia entre el sustituto y el AD real | Un único módulo conoce host, base DN y nombres de atributo (ADR-002) y un único punto lee un claim con valores de configuración (ADR-007); la capa visual no repite ninguno (ADR-001). Corregir la divergencia es un cambio de configuración | Que los valores reales sean los que Infraestructura ponga en el despliegue (CON-014). El riesgo sigue vigente: la decisión acota su coste y no elimina su causa |
| R005 — reloj de puesto desviado | El instante se sella en el clic y el reintento lo conserva (ADR-003); el servidor no lo reescribe | El desvío mismo, que es del puesto. Aceptado; su contingencia es UC-009 con su rastro completo |
| R006 — molde único de auditoría | **Retirado.** Dos tipos distintos y dos operaciones distintas, en lugar de uno con campos anulables (ADR-004) | Nada: la causa era la ausencia de la decisión y la decisión está persistida. El Test Designer la sigue vigilando con casos separados |
| R007 — hora repetida de octubre | **Retirado.** `timestamptz` en el almacén y render a Europe/Madrid solo al mostrar y al exportar (ADR-003) | Nada: guardar hora local sería el único modo de crear la ambigüedad, y no se guarda |
| R008 — controles del diseño sin FR | Ningún subsistema de dominio depende de COMP-001 (ADR-001) y la bandera del banner es la única propiedad de la capa editorial que el diseño puede tocar (ADR-006): un control que el diseño traiga se queda en la capa visual | Qué control trae el diseño. Lo dice `docs/inputs/employee-portal-design.html` y lo registra el rol que lo implemente. El riesgo sigue vigente y lo evita el System Analyst |
| R009 — el arnés de prueba no está en pie | Nada, y es deliberado: la arquitectura no levanta un arnés. Lo que sí fija es que las tres piezas que faltan son infraestructura de prueba contra los sustitutos que CON-014 declara, no un mecanismo cuya forma haya que decidir | El arnés en sí: proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos. Su dueño es el Integrator y su señal de disparo ya se cumplió en esta fase |
| R010 — la superficie del Design Model y la lectura cruzada | Nada directamente: es un riesgo de práctica de lectura sobre un documento de otro rol. La arquitectura contribuye con una propiedad verificable —ninguna arista de traza del SAD queda en sospecha al cerrar la fase— y con que cada elemento tiene un dueño único | La disciplina de recomposición de las tablas derivadas del Design Model. Su dueño es el Designer |
| R011 — una clave del ledger sin ítem de plan | Nada: el riesgo es de cobertura del plan y su dueño es el Project Manager. La arquitectura aporta la condición que hace la cobertura verificable —cada decisión de este documento tiene una clave de traza y un solo dueño— | Que el plan fino declare un ítem por clave abierta. Su dueño es el Project Manager y su señal de disparo ya se cumplió al abrir esta iteración |
| R012 — arista declarada en la tabla y no en el grafo | Nada directamente: mide una diferencia entre un documento y el grafo. La arquitectura contribuye con las seis etiquetas de componente y su relación declarada, de modo que lo que el grafo debe devolver está escrito aquí antes de que nadie lo consulte | Que el dueño de cada fila registre la arista en lugar de satisfacerse con la fila. Su dueño es el System Analyst y se comprueba consultando el grafo, no releyendo la tabla |

**Un riesgo no sale de la exposición porque la arquitectura lo nombre: sale cuando un artefacto elimina su causa y se cita.** Por eso R006 y R007 figuran como retirados y los otros diez no. Acotar la exposición de un riesgo —que es lo que ADR-002, ADR-003 y ADR-007 hacen con R004 y R005— no lo retira, y este cuadro no lo presenta como si lo hiciera.

### Disposición de retiro de los riesgos — la modalidad decidida, riesgo por riesgo

Los doce riesgos del registro tienen modalidad de retiro decidida y registrada, para que el Implementer no reciba la arquitectura sin saber qué se espera de él. **Los doce son `analysis-only`: ninguno exige código desechable, ninguno abre rama de feature y ninguno compite contra otro.** La razón no es que los riesgos sean leves —R001, R003, R004, R005, R009 y R011 son Significant— sino que ninguno se retira ejecutando un mecanismo nuevo: **dos** se retiran porque una decisión estructural ya persistida eliminó su causa —R006 y R007—, **tres** los acota una decisión estructural sin retirarlos —R004, R005 y R008—, y **siete** no los alcanza ninguna decisión de la arquitectura porque su causa está en la cobertura de AD, en la conducta de la plantilla, en la cola de un gate humano, en la disciplina de lectura y de traza de otros roles o en la cobertura del plan.

| Riesgo | Modalidad registrada | Qué exige del Implementer, y qué no |
|---|---|---|
| R001 huecos de atributos en AD | analysis-only | Construir el directorio sustituto con puesto y extensión vacíos desde la primera ejecución (CON-014, SS-S-06) y comprobar que el hueco llega vacío hasta la pantalla (SS-U-08). No construye nada para rellenar AD: no escribe en AD (CON-013) |
| R002 adopción del fichaje | analysis-only | Nada del mecanismo. El escenario de primer uso sin instrucción (SS-U-10) lo ejerce el Test Manager; la comunicación a la plantilla es de STK-001 |
| R003 cola del gate humano | analysis-only | Nada. Construye y prueba contra sustitutos y no espera parado: el gate no aparece en el Iteration Plan ni como etapa ni como recurso |
| R004 divergencia entre sustituto y real | analysis-only | Leer los valores de la vista de despliegue de configuración y no versionar ninguno con valor real. Una diferencia reportada por CON-015 se corrige en `Ldap:AttributeMap` u `Oidc:*`; si obliga a tocar código, entra como Change Request |
| R005 reloj del puesto desviado | analysis-only | Nada sobre el puesto. Sella el instante una sola vez en el clic y no lo recalcula al recibirlo (ADR-003); el escenario de reloj desviado lo ejerce el Test Manager |
| R006 molde único de auditoría | analysis-only | Escribir las dos entidades y las dos operaciones tal como la vista de datos y la interfaz «Auditoria» las fijan. Una sola tabla o una operación con parámetros opcionales reabre el riesgo aunque el esquema se llame igual |
| R007 hora ambigua de octubre | analysis-only | Persistir el instante como instante y convertir a Europe/Madrid solo al renderizar y al escribir el CSV. Un `string` con formato de fecha reabre el riesgo aunque la columna se llame igual |
| R008 controles del diseño sin FR declarado | analysis-only | No dar a ningún subsistema de dominio una dependencia de COMP-001. Un control del diseño que ningún FR declare se registra con su origen a la vista donde vive su elemento (CON-019) |
| R009 el arnés de prueba no está en pie | analysis-only | Levantar las tres piezas del arnés antes de que el Tester intente nada: proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos. No construye un mecanismo nuevo ni abre rama: el arnés es infraestructura de prueba de la fase |
| R010 la lectura cruzada del Design Model | analysis-only | Aplicar la comprobación previa a persistir que el Development Case fija y las tres que añadió la revisión del LCO: toda tabla derivada se relee contra la decisión que la fija, el documento se corrige reescribiendo en el sitio y no añadiendo, y ninguna justificación se apoya en la memoria de la iteración anterior |
| R011 una clave del ledger sin ítem de plan | analysis-only | Nada: es cobertura del plan. Lo que sí hace el Implementer es no cerrar una clave por lectura del documento corregido: la condición de cierre de las claves de traza es una consulta al grafo |
| R012 una arista en la tabla y no en el grafo | analysis-only | Nada nuevo: declarar los componentes con las seis etiquetas que el grafo espera, que ya están en la vista lógica de este documento |

**Por qué ninguno exige una prueba empírica, y por qué el artefacto opcional no se produce.** La condición del Architectural Proof-of-Concept es fase Elaboration **más** un riesgo que exija validación empírica, y `get_optional_artifact_triggers` confirma que ningún riesgo del registro la exige. La prueba es la naturaleza de cada retiro: el número de tipos de auditoría, el tipo del instante, el número de sitios donde vive un valor de configuración y el número de emisores sustituibles frente a validadores son propiedades que se leen en el modelo y se comprueban en revisión. Un prototipo no las confirmaría —repetiría código de producción sobre un mecanismo ya fijado— y añadiría a la fase un artefacto que nadie consume. Lo que sí se ejecuta contra los sustitutos —el directorio con huecos, el reloj desviado, la noche del cambio de hora, los cinco reintentos de la misma pulsación, una petición con el valor de cabecera de grupos y un token de otra audiencia— es trabajo de prueba de cada iteración, y está planificado como tal.

### ADR-007 — El sustituto de identidad es un emisor; la validación del token no se sustituye

- **Contexto:** CON-004 fija que el portal es un cliente OIDC —registrar un cliente, redirigir, validar el token y leer los roles de sus claims— y CON-005 sitúa Keycloak dentro de la red corporativa. CON-014 exige construir y probar contra sustitutos que el equipo controla y nombra uno: **un emisor OIDC de prueba**. El árbol del prototipo resolvía el nivel de permiso desde una cabecera que escribe el cliente, sin manejador OIDC registrado y sin token validado en ningún punto (Issue #4). La causa no es que el sustituto estuviera mal configurado: es que ocupaba el lugar del mecanismo en vez de estar detrás de él.
- **Decisión:** se separan las dos piezas que el defecto confundía.
  - **La validación del token no es sustituible.** Firma contra el JWKS del emisor, emisor, audiencia y caducidad: ninguna ruta de código la omite y ninguna configuración la desactiva. Un validador sustituido no es un validador: es la ausencia del mecanismo que CON-004 exige.
  - **El emisor sí es sustituible, y es el sustituto que CON-014 declara.** El portal apunta a `Oidc:Authority`: en el entorno del equipo ese valor es el emisor de prueba, en el despliegue es el Keycloak corporativo de CON-005. Los dos son emisores OIDC y el código no los distingue. Ninguna clase del portal «hace de usuario»: el proveedor de identidad de sustitución no se corrige, **se retira**.
  - **El nivel de permiso es una función total sobre los claims de un token ya validado**, resuelta en COMP-002 y en ningún otro sitio. Su contrato: la única entrada es el conjunto de claims de grupo validados —ni cabecera, ni parámetro de query, ni cookie, ni campo de formulario, ni variable de entorno—; sin claim de grupo el nivel es empleado, porque FR-001 exige que todo sujeto autenticado pueda fichar; un grupo no reconocido no aporta nada y nunca escala (TC-057); sin token, o con un token que no valida, no hay nivel y la petición se desafía. «Sin claim» y «sin autenticación» son dos estados distintos y el defecto los confundía.
  - **El arranque falla de forma explícita** si falta cualquiera de los valores `Oidc:*`. No hay autoridad por defecto ni cadena vacía que se sustituya en silencio: un portal que arranca sin emisor arranca sin mecanismo de identidad.
- **Alternativas consideradas y por qué no:** (a) *un proveedor de identidad de sustitución detrás de una bandera de entorno* — una bandera es exactamente el tipo de valor que queda en la posición equivocada, y deja en el árbol la posibilidad de resolver el nivel desde algo que el cliente escribe; (b) *confiar en una cabecera solo en desarrollo, con la comprobación en un filtro aparte* — reparte la frontera de identidad en dos sitios y deja el nivel privilegiado alcanzable siempre que el filtro no se registre; (c) *derivar el nivel en cada subsistema que lo necesita* — multiplica el punto donde una divergencia de claims produce un nivel equivocado, que es lo que R004 mide; (d) *un tercer nivel de permiso o una matriz de roles* — está fuera del alcance declarado.
- **Consecuencias:** la frontera de identidad queda en un único punto sustituible por configuración, y R004 mantiene un solo sitio donde corregirse: una diferencia de nombre o de forma del claim frente al Keycloak real es cambio de `Oidc:*` y no de código. La prueba del mecanismo es un caso que **envía** el valor de cabecera y exige nivel empleado: el defecto se cierra con un caso que lo intenta, no con la ausencia del nombre en el código. `INT-001` no cambia de forma —el puerto sigue devolviendo sujeto y grupos— y `CLS-009`, `CLS-010` y `CLS-011` conservan identificador y responsabilidad.

```plantuml
@startuml
title ADR-007 — que sustituye CON-014 y que no: el emisor si, el validador nunca

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Sustituible — es el sustituto que CON-014 declara" {
  component "Emisor OIDC de prueba\nOidc:Authority del entorno del equipo" as EMISORPRUEBA
  component "Keycloak corporativo\nOidc:Authority en el despliegue (CON-005)" as EMISORREAL
}

package "No sustituible — es el mecanismo que CON-004 exige" {
  component "Validacion del token\nfirma contra JWKS, emisor, audiencia, caducidad" as VALIDA
  component "Derivacion del nivel\nCOMP-002, funcion total sobre claims validados" as NIVEL
}

package "Quien consume el nivel" {
  component "COMP-001 capa visual\nno lee ningun claim" as WEB
  component "COMP-003, COMP-004, COMP-005\nreciben el nivel ya derivado" as DOMINIO
}

EMISORPRUEBA --> VALIDA : token de prueba
EMISORREAL --> VALIDA : token real
VALIDA --> NIVEL : claims de grupo validados
NIVEL --> WEB
NIVEL --> DOMINIO

note right of VALIDA
  Ninguna ruta de codigo lo omite y ninguna
  configuracion lo desactiva. Un validador
  sustituido no es un validador: es la
  ausencia del mecanismo que CON-004 exige.
end note

note bottom of NIVEL
  Sin claim de grupo, empleado: FR-001 exige que
  todo sujeto autenticado pueda fichar. Un grupo no
  reconocido no escala (TC-057). Sin token no hay
  nivel: se desafia. Son dos estados distintos.
end note

note left of EMISORPRUEBA
  El sustituto no es un proveedor de identidad:
  es un emisor. Ninguna clase del portal hace
  de usuario.
end note
@enduml
```

### ADR-008 — El día de fichaje llega resuelto para presentación

- **Contexto:** la regla 1 de la vista de implementación prohíbe que, fuera de `Program.cs`, un fichero de `Portal.Web` nombre un tipo de un módulo de dominio. La pantalla de fichaje necesita dos cosas que hoy obtiene violando esa regla: saber **qué** botón ofrecer —un único botón, «Fichar Entrada» o «Fichar Salida», según el estado actual del empleado (SS-U-06), renderizado en el servidor (CON-002, ADR-001)— y **qué hora** enseñar de cada marca. Con un día que transporta instantes crudos el page model solo tiene dos salidas: nombrar `ValidadorDeSecuencia` para decidir el tipo esperado —lo que hace hoy, y es la violación— o convertir el instante para saber qué hora enseñar, lo que crearía el tercer punto de conversión a Europe/Madrid que el retiro de R007 declara inexistente, porque la guía de zonas horarias prohíbe que una página convierta.
- **Decisión:** el contrato de INT-002 entrega el día y el histórico **ya resueltos para presentación**. `COMP-004` decide el tipo de botón y rinde las dos horas en Europe/Madrid; el día llega a la capa visual con fecha, entrada, salida y estado como texto ya formateado, más el tipo de botón, su texto y su clase. La página **selecciona** el control que dibuja a partir de esos campos; no calcula ninguno y no nombra ningún tipo de `Portal.Clockings`. La conversión a Europe/Madrid conserva exactamente dos sitios: COMP-004 y el escritor del CSV.
- **Alternativas consideradas y por qué no:** (a) *eximir a la capa visual de la regla 1* — convierte la única frontera que el compilador impone en una convención, y el mismo defecto reaparece con la página siguiente; (b) *dejar que la página convierta a Europe/Madrid* — mete el tercer punto de conversión en el árbol y reabre R007, que se retiró precisamente por tener dos; (c) *devolver solo un texto y quitar a la página toda decisión* — deja la capa visual sin nada que seleccionar y ata el rótulo del control al dominio, que es donde el diseño a medida deja de poder cambiarlo (CON-019).
- **Consecuencias:** `INT-002` cambia de forma en las dos operaciones de lectura —el día y el histórico—, y el Designer actualiza el puerto y las clases que lo consumen. `FichajesModel` deja de nombrar `ValidadorDeSecuencia` y `CalculadoraDePeriodo`. **SS-U-06 se sigue cumpliendo sin reinterpretarlo:** la página muestra un único botón, «Fichar Entrada» o «Fichar Salida», según el estado del empleado, y la decisión se toma en el servidor; lo que cambia es dónde se calcula, no qué se ve ni quién lo decide. La regla 1 vuelve a ser verificable: el único fichero de `Portal.Web` que nombra otro módulo es `Program.cs`.

```plantuml
@startuml
title Regla 1 resuelta por contrato — lo que la pagina puede nombrar y lo que INT-002 entrega ya resuelto para presentacion

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Portal.Contracts — lo unico que Portal.Web puede nombrar (reglas 1 y 5)" {
  interface "IRegistroDeFichajes «INT-002»" as INT2
  class "DiaPresentable" as DIA {
    + fecha : string
    + entrada : string
    + salida : string
    + estado : string
    + tipoDeBoton : TipoDeMarca?
    + textoDelBoton : string
    + claseDelBoton : string
  }
}

package "Portal.Web — page model de fichaje" {
  class "FichajesModel «CLS-001»" as PM
}

package "Portal.Clockings — modulo de dominio, fuera del alcance de Portal.Web" {
  class "ValidadorDeSecuencia" as VAL
  class "CalculadoraDePeriodo" as CAL
}

INT2 --> DIA : devuelve
PM ..> INT2 : usa
VAL ..> DIA : decide el tipo de boton\ndentro de COMP-004
CAL ..> DIA : rinde la hora en Europe/Madrid\ndentro de COMP-004

note right of PM
  Lo que hoy nombra y deja de nombrar:
  ValidadorDeSecuencia y CalculadoraDePeriodo.
  La pagina selecciona el boton —SS-U-06—
  leyendo un campo del dia, no calculandolo.
end note

note bottom of DIA
  El dia viaja resuelto: la conversion a
  Europe/Madrid sigue dentro de COMP-004 y
  la pagina no toca un instante.
end note
@enduml
```

### Dictamen de arquitectura sobre CR #4 — dónde vive el sustituto y qué contrato sobrevive a un token sin claim

CR #4 pide dos dictámenes y este bloque los emite, más el dictamen sobre el hueco de conformidad que la lectura del árbol descubre. El dictamen no reabre ninguna decisión anterior: aplica ADR-007 al árbol que hoy existe y fija lo que el ejecutor debe hacer.

**Primera pregunta: dónde vive el sustituto de CON-014 respecto del mecanismo real.** El sustituto es un **emisor**, nunca un validador. `Oidc:Authority` nombra el emisor: en el entorno del equipo apunta al emisor OIDC de prueba; en el despliegue apunta al Keycloak corporativo que corre dentro de la red (CON-005). Todo lo demás —firma contra el JWKS del emisor, emisor, **audiencia** y caducidad— es el mecanismo que CON-004 exige y no es sustituible ni desactivable por configuración. Ninguna clase del portal «hace de usuario»: el proveedor de identidad de sustitución se retiró y el fichero que lo albergaba no declara ningún tipo. Esta mitad del dictamen ya está decidida en ADR-007 y el árbol la cumple: `Portal.Identity` es el único módulo que referencia el paquete OIDC y registra el manejador.

**Segunda pregunta: qué contrato de nivel de permiso sobrevive a un token sin claim.** El contrato de INT-001, que es el que el árbol implementa:

| Operación | Con token validado y claim de grupo reconocido | Con token validado y **sin** claim de grupo | Con token validado y grupo **no reconocido** | **Sin** token, o con token que no valida |
|---|---|---|---|---|
| `SujetoActualAsync()` | Devuelve el identificador de AD del portador | Devuelve el identificador de AD del portador | Devuelve el identificador de AD del portador | No hay sujeto: la petición se desafía |
| `NivelDePermisoAsync()` | «RRHH» si el grupo mapea a RRHH | **«Empleado»** | **«Empleado»**: nunca escala | No hay nivel: la petición se desafía |
| `ExigirNivelAsync(nivel)` | Satisface «RRHH» y «Empleado» | Satisface solo «Empleado» | Satisface solo «Empleado» | La petición se desafía antes de llegar |

**«Sin claim» y «sin autenticación» son dos estados distintos y este contrato los separa.** Un sujeto autenticado sin claim de grupo es un empleado que ficha sin error, porque FR-001 exige que todo sujeto autenticado pueda fichar; un portador sin token validado no es nadie y se le desafía. Un grupo no reconocido no aporta nada y nunca escala (TC-057). La única entrada del nivel es el conjunto de claims de un token ya validado: ni cabecera, ni parámetro, ni cookie, ni campo de formulario, ni variable de entorno.

**Tercera pregunta, que la lectura del árbol obliga a dictaminar: la audiencia del token.** ADR-007 enumera la audiencia entre lo que la validación cubre y afirma que ninguna configuración la desactiva. `Portal.Identity/ServicioDeIdentidad.cs` registra el manejador con `ValidateAudience = false`. Eso no es un sustituto de nada: acepta un token emitido para **otro** cliente del mismo realm, y lo acepta en el canal del que sale el nivel privilegiado, de modo que la primera fila y la cuarta de la tabla de arriba dejan de significar lo que dicen. El dictamen es que la comprobación de audiencia forma parte de la validación no sustituible y se restablece: `ValidateAudience = true` con `ValidAudience` tomado de `Oidc:ClientId`, y el emisor de prueba emite su token con ese valor de audiencia. Si el emisor de prueba no puede emitirlo, el remedio es cambiar el emisor de prueba —nunca el validador—, porque ésa es exactamente la frontera que CON-014 y ADR-007 trazan. **Ejecutor: el Implementer**, en `Portal.Identity` y en el emisor de prueba, sin tocar ningún otro módulo; el vehículo es CR #4, que conserva su dueño hasta que el CCM lo mueva al ejecutor en la misma transición que la aprueba.

**Lo que este dictamen no hace.** No reabre la decisión de identidad, no cambia la forma de INT-001 —sus tres operaciones y sus firmas se quedan— y no toca alcance declarado: audiencia, emisor, validación y dos niveles son CON-004 y SS-F-02 leídos al pie de la letra. No nombra una versión ni un producto nuevo: `Oidc:ClientId` ya es una clave de configuración obligatoria y el arranque ya falla sin ella.

## Use-Case View
### Casos de uso priorizados por significación arquitectónica

Este es el orden en que los casos de uso deciden la estructura, no el orden de importancia para el negocio —ahí los diez son Must— ni el calendario, que es del Iteration Plan. La arquitectura aporta el orden por significación y los riesgos que cada escenario confronta.

| Orden | Caso de uso | Qué decide de la arquitectura | Riesgos que confronta |
|---|---|---|---|
| 1 | UC-001 Fichar Entrada/Salida | Dónde se sella la marca, cómo se rechaza el duplicado y qué ocurre en el corte de red | R005, R004 |
| 2 | UC-009 Corregir o Insertar un Fichaje | La segunda forma de auditoría y la atomicidad de acción + rastro | R006 |
| 3 | UC-003 Buscar Compañeros en el Directorio | La proyección sin copia y el comportamiento con campos vacíos | R001, R004 |
| 4 | UC-005 Publicar Noticia | El destacado manual como restricción de unicidad, y la primera de las cuatro rutas auditadas | R006, R008 |
| 5 | UC-010 Asignar la Categoría de un Trabajador | La única escritura sobre una persona y su forma de auditoría | R006 |
| 6 | UC-004 Consultar Fichajes | El estado del día como consulta sobre fichajes abiertos | R005 |
| 7 | UC-008 Exportar Informe Mensual en CSV | El rendimiento del instante a hora local y el borde del mes natural | R007 |
| 8–10 | UC-002, UC-006, UC-007 | CRUD sobre un almacén único; despublicar como cambio de estado | R008 |

**UC-005 sube al cuarto puesto en Elaboration, y la razón está en el esquema.** En Inception se lo contaba entre los CRUD de la cola. Al detallar la vista de datos aparece la propiedad que lo hace arquitectónico: «como mucho un banner a la vez» no es una convención de pantalla, es una **restricción de unicidad sobre una bandera manual**, y marcarla obliga a retirar la bandera anterior en la misma transacción. Es el único caso de uso del portal cuyo orden de escrituras importa para una propiedad visible.

Los diez casos de uso se realizan a través de COMP-001 para su presentación, y cada uno tiene además el subsistema de dominio que lo realiza. La vista de casos de uso se valida con los cuatro primeros, que son los que atraviesan más de un subsistema o ejercen una restricción del esquema.

### UC-001 — el instante, la idempotencia y el corte de red

```plantuml
@startuml
title UC-001 Fichar Entrada/Salida — instante del cliente, idempotencia y corte de red (CON-021, CON-022, AC-005)

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false

actor "Empleado\n(STK-004)" as E
participant "COMP-001 Portal Web\npagina de fichaje\n+ script de pagina" as WEB
participant "COMP-002 Frontera\nde Identidad" as IDENT
participant "COMP-004 Registro\nde Fichajes" as FIC
database "PostgreSQL 18" as DB

E -> WEB : abre la pagina principal
WEB -> IDENT : «Sesion» sujeto y nivel de permiso
IDENT --> WEB : sujeto de AD + nivel «empleado»
WEB -> FIC : «Fichajes» estadoDelDia(idAD)
FIC -> DB : SELECT ultimo fichaje sin salida
DB --> FIC : marca o ninguna
FIC --> WEB : estado del dia
WEB --> E : «Fichar Entrada» o «Fichar Salida»

E -> WEB : pulsa el boton
WEB -> WEB : sella hora del cliente + clave\nde idempotencia, y la guarda en localStorage
note right of WEB
  CON-021: la hora es la del clic.
  Si el POST falla, el mismo par
  (hora, clave) se reintenta hasta
  5 minutos (CON-022, SS-R-06).
end note

WEB -> FIC : «Fichajes» fichar(idAD, tipo,\ninstante, clave)
FIC -> IDENT : «Sesion» exigeNivel(empleado)
IDENT --> FIC : valido
FIC -> FIC : valida el tipo contra el\nultimo fichaje abierto
FIC -> DB : INSERT ... ON CONFLICT (clave_idempotencia)\nDO NOTHING
alt clave nueva
  DB --> FIC : marca creada
  FIC --> WEB : 201 + hora registrada
else clave ya registrada por un reintento
  DB --> FIC : sin insercion
  FIC -> DB : SELECT la marca por su clave
  FIC --> WEB : 200 + la marca ya guardada
  note right of FIC
    Un reintento no crea una segunda marca
    (SS-R-04). Es respuesta correcta, no error.
  end note
end
WEB --> E : confirmacion con la hora registrada

note over FIC, DB
  Un fichaje normal no escribe en COMP-006: NFR-003
  solo exige rastro de la correccion o insercion de
  RRHH, y la marca es ya el registro del acto. Un
  INSERT adicional seria trabajo que nadie declaro,
  sobre el unico camino con umbral de 1 s (SS-P-02).
end note
@enduml
```

**Lo que el diagrama obliga a decidir y no admite otra colocación.** El sellado del instante ocurre en COMP-001 y no en COMP-002: la frontera de identidad no tiene nada que ver con el reloj del puesto. La idempotencia se resuelve en la base y no en memoria del proceso, de modo que un reinicio del servidor entre el corte y el reintento no convierta un reintento en una segunda marca. La validación del tipo contra el último fichaje abierto se hace en COMP-004, no en la página: la página puede estar mostrando un estado de hace cinco minutos.

### UC-003 — la proyección sin copia y los huecos de AD

```plantuml
@startuml
title UC-003 Buscar Companeros — proyeccion sin copia y los huecos de R001 (CON-006, CON-012, SS-U-08)

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false

actor "Empleado\n(STK-004)" as E
participant "COMP-001 Portal Web\npagina del directorio" as WEB
participant "COMP-002 Frontera\nde Identidad" as IDENT
participant "COMP-003 Proyeccion\ndel Directorio" as DIR
participant "Active Directory\nLDAP, solo lectura" as AD
database "PostgreSQL 18\n«solo id de AD -> categoria»" as DB

E -> WEB : abre el directorio
WEB -> IDENT : «Sesion» sujeto y nivel de permiso
IDENT --> WEB : valido, nivel «empleado»
alt no hay red con el portal
  WEB --> E : aviso de «sin conexion»\nsin copiar nada en local (FR-012, SS-U-07)
else hay red
  E -> WEB : nombre, departamento, oficina\no categoria
  WEB -> DIR : «Directorio» buscar(criterio)
  DIR -> AD : SS-I-02 consulta LDAP con el filtro\n(no trae el directorio entero)
  alt AD responde
    AD --> DIR : entradas con puesto y extension\nposiblemente vacios (R001)
    DIR -> DB : categorias de los id de AD devueltos
    DB --> DIR : categoria o ninguna
    DIR --> WEB : fichas proyectadas;\nun campo vacio se muestra vacio
    WEB --> E : nombre, puesto, departamento,\noficina, email, extension y categoria (AC-003)
  else AD no responde
    DIR --> WEB : directorio no disponible
    WEB --> E : mensaje de indisponibilidad,\nno una lista vacia (SS-R-03)
  end
end

note over DIR, DB
  El portal NO guarda nombre, puesto, departamento,
  oficina, email ni extension: se proyectan en tiempo
  de lectura y nunca se copian (CON-012).
  No hay proceso de sincronizacion ni reconciliacion.
end note
@enduml
```

**Por qué la unión con la categoría se hace en COMP-003 y no en la página.** La categoría del trabajador es lo único que el portal posee de una persona. Si la página la uniera por su cuenta, tendría que conocer el identificador de AD de cada entrada y la regla de lectura del directorio quedaría duplicada en la capa visual. La unión es parte de la proyección.

### UC-009 — la segunda forma de auditoría

```plantuml
@startuml
title UC-009 Corregir o Insertar un Fichaje — la segunda forma de auditoria (FR-003, NFR-003, R006)

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false

actor "Administrador de RRHH\n(STK-001)" as R
participant "COMP-001 Portal Web\nhistorico de fichajes" as WEB
participant "COMP-002 Frontera\nde Identidad" as IDENT
participant "COMP-004 Registro\nde Fichajes" as FIC
participant "COMP-006 Rastro\nde Auditoria" as AUD
database "PostgreSQL 18" as DB

R -> WEB : abre el historico de un empleado (UC-004)
WEB -> IDENT : «Sesion» sujeto y nivel de permiso
IDENT --> WEB : nivel «RRHH»
R -> WEB : corrige una marca o inserta la que falta\ny escribe el motivo
WEB -> FIC : «Fichajes» corregir(idAD, marca,\nvalor nuevo, motivo)
FIC -> IDENT : «Sesion» exigeNivel(RRHH)
IDENT --> FIC : autorizado
alt motivo vacio o marca duplicada
  FIC --> WEB : rechazo
  WEB --> R : se explica por que no se registro
else valido
  FIC -> DB : BEGIN
  FIC -> DB : lectura del valor anterior
  FIC -> DB : UPDATE o INSERT de la marca
  FIC -> AUD : registrarCorreccionDeFichaje(autor,\ninstante del acto, marca, valorAnterior, motivo)
  AUD -> DB : INSERT del registro de correccion\nmisma transaccion
  FIC -> DB : COMMIT
  FIC --> WEB : correccion registrada
  WEB --> R : la marca aparece en el historico\ny en el informe mensual (UC-008)
end

note over AUD, DB
  La marca y su registro se escriben en la misma
  transaccion: una accion auditable nunca queda sin
  su rastro (SS-R-08, NFR-003). Esta es la UNICA
  forma de auditoria que lleva valor anterior y
  motivo (R006), y la unica ruta del portal que
  escribe marca y rastro juntos.
end note
@enduml
```

**El permiso se comprueba dos veces, y no es redundancia.** COMP-001 decide qué pantalla mostrar; COMP-004 decide si la operación se ejecuta. Un control solo en la página dejaría la operación al alcance de cualquiera que construya la petición. Un control solo en el dominio haría que el empleado viera un formulario que no puede usar.

### UC-005 — el destacado manual como restricción de unicidad

```plantuml
@startuml
title UC-005 Publicar Noticia — el destacado manual como restriccion de unicidad compuesta (FR-005, FR-008, SS-U-09, SS-F-12)

skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Administrador\nde RRHH" as R
participant "COMP-001 Portal Web\nformulario de publicar" as WEB
participant "COMP-002 Frontera\nde Identidad" as IDENT
participant "COMP-005 Gestion\nEditorial de Noticias" as NOT
participant "COMP-006 Rastro\nde Auditoria" as AUD
database "PostgreSQL 18" as DB

R -> WEB : titulo, cuerpo, fecha, categoria\ny la casilla de destacar
WEB -> NOT : «Noticias» publicar(...)
NOT -> IDENT : «Sesion» sujeto y nivel de permiso
IDENT --> NOT : nivel «RRHH»
NOT -> NOT : valida titulo, cuerpo, fecha\ny categoria del catalogo (SS-F-09)
alt falta un campo o la categoria no es del catalogo
  NOT --> WEB : rechazo con el campo senalado
  WEB --> R : el formulario conserva lo escrito
  note right of NOT
    Una publicacion rechazada no produce registro:
    no ocurrio el acto que NFR-003 audita (SS-F-09).
  end note
else valido
  NOT -> DB : BEGIN
  NOT -> DB : INSERT de la noticia como publicada
  opt la marco como destacada
    NOT -> DB : UPDATE ... SET destacada = false\nWHERE destacada = true
    note right of NOT
      Como mucho un banner a la vez: marcar
      sustituye a la que lo estaba (SS-U-09).
      Ninguna regla promociona una noticia por su
      cuenta; sin bandera el banner no aparece
      (FR-008, SS-F-12).
    end note
    NOT -> DB : UPDATE de esta noticia SET destacada = true
  end
  NOT -> AUD : registrarAccion(autor, instante,\npublicar, noticia)
  AUD -> DB : INSERT del registro de accion\nmisma transaccion
  NOT -> DB : COMMIT
  NOT --> WEB : noticia publicada
  WEB --> R : la noticia aparece para los empleados
end

note over NOT, DB
  El destacado no es un permiso ni una regla: es una
  bandera manual que RRHH pone y quita. Por eso no hay
  columna de caducidad, ni contador de lecturas, ni
  orden de promocion automatica en el esquema.
end note

note over AUD
  Esta accion lleva autor y marca de tiempo y NO lleva
  valor anterior ni motivo: esos dos campos son solo de
  la correccion de un fichaje (NFR-003, ADR-004).
end note
@enduml
```

**La propiedad del banner es de esquema, no de pantalla.** «Como mucho uno» se cumple con un índice único parcial sobre `destacada` y con la retirada de la bandera anterior en la misma transacción; la página solo lee `destacada()`. Si la unicidad viviera en la pantalla, dos administradores publicando a la vez dejarían dos banderas y el banner elegiría una por orden de lectura — que es exactamente la regla automática que el alcance excluye (SS-F-12). El diagrama deja además la otra mitad de la exclusión a la vista: no hay ninguna rama que promueva una noticia cuando la marcada desaparece.

## Logical View
Seis subsistemas. Cada uno encapsula **un área de cambio**, no una función: si un requisito del negocio cambia, cambia uno. Ninguno se llama «Presentación», «Aplicación» ni «Infraestructura», porque una capa no es un área de cambio y un despiece por capas reparte cada cambio por todos los subsistemas a la vez.

En Elaboration el despiece no cambia y las interfaces sí: pasan de nombre a firma. Una interfaz sin operaciones no es un contrato, es una etiqueta.

```plantuml
@startuml
title Vista logica de Elaboration — seis subsistemas, las cinco interfaces con sus operaciones, y las dos dependencias externas

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

actor "Empleado\n(STK-004)" as EMP
actor "Administrador de RRHH\n(STK-001)" as RRHH

package "Portal del Empleado — .NET 10, un proceso, un despliegue (CON-001, CON-007, ADR-001)" {

  component "COMP-001 Portal Web\nRazor Pages · CON-002 · CON-019" as WEB

  component "COMP-002 Frontera de Identidad\nCorporativa" as IDENT
  component "COMP-003 Proyeccion\ndel Directorio" as DIR
  component "COMP-004 Registro\nde Fichajes" as FIC
  component "COMP-005 Gestion Editorial\nde Noticias" as NOT
  component "COMP-006 Rastro\nde Auditoria" as AUD

  database "PostgreSQL 18\n(CON-003)" as DB

  interface "«Sesion»\nsujetoActual()\nnivelDePermiso()\nexigeNivel(nivel)" as ISES
  interface "«Fichajes»\nestadoDelDia(idAD)\nfichar(idAD, tipo, instante, clave)\nmesEnCurso(idAD)\ncorregir(idAD, marca, valor, motivo)\nexportarMes(anio, mes)" as IFIC
  interface "«Directorio»\nbuscar(criterio)\nasignarCategoria(idAD, categoria)" as IDIR
  interface "«Noticias»\npublicadas(categoria?)\ndestacada()\npublicar(...)\neditar(id, ...)\ndespublicar(id)" as INOT
  interface "«Auditoria»\nregistrarAccion(actor, instante, accion, elemento)\nregistrarCorreccionDeFichaje(actor, instante, marca, valorAnterior, motivo)" as IAUD
  interface "«Persistencia»\nunidadDeTrabajo()" as IPER
}

component "Keycloak\n«externo al proyecto, DENTRO de la red»\n(CON-004, CON-005)" as KC
component "Active Directory\n«sistema de registro, DENTRO de la red»\n(CON-006, CON-013)" as AD

EMP --> WEB
RRHH --> WEB

WEB ..> ISES
WEB ..> IFIC
WEB ..> IDIR
WEB ..> INOT

IDENT -- ISES
FIC -- IFIC
DIR -- IDIR
NOT -- INOT
AUD -- IAUD

IDENT --> KC : SS-I-01 · OIDC
DIR --> AD : SS-I-02 · LDAP solo lectura
DIR ..> IAUD : categoria del trabajador
FIC ..> IAUD : correccion o insercion
NOT ..> IAUD : publicar, editar, despublicar

IDENT ..> IPER
FIC ..> IPER
DIR ..> IPER
NOT ..> IPER
AUD ..> IPER
IPER -- DB

note right of IAUD
  Dos operaciones y no una con parametros
  opcionales: es la firma lo que impide que
  valor anterior y motivo acaben donde no
  tocan (NFR-003, ADR-004, R006).
end note

note right of DIR
  Unico subsistema con el paquete LDAP y con
  nombres de atributo de AD. No copia el dato
  (CON-006, CON-012). R001 y R004 viven aqui.
end note

note bottom of IFIC
  fichar recibe el instante y la clave del
  cliente: el servidor no los calcula (CON-021).
  corregir es la unica operacion del portal que
  escribe marca y rastro en una transaccion.
end note

note bottom of WEB
  Ninguna dependencia apunta a COMP-001: la capa
  visual es la unica que conoce a los demas
  subsistemas (regla 1).
end note
@enduml
```

### Los seis subsistemas y el área de cambio que cada uno encapsula

| Componente | Área de cambio que encapsula | Por qué no es una capa ni una función | Interfaz que ofrece |
|---|---|---|---|
| COMP-001 Portal Web | La capa visual y la navegación: CON-019 tiene autoridad sobre ella y puede cambiar sin tocar ninguna regla | Es el único elemento que conoce HTML, el diseño a medida y el estado de la pantalla | Ninguna: es la entrada del actor |
| COMP-002 Frontera de Identidad Corporativa | Quién es el proveedor de identidad y qué forma tienen sus claims | Concentra las dos únicas cosas que el portal sabe de Keycloak. CON-004 prohíbe cualquier trabajo sobre el proveedor, y eso se cumple porque nada más lo toca | «Sesion» |
| COMP-003 Proyeccion del Directorio | Cómo se lee AD y qué se hace con un campo vacío | No es «la capa de integración»: es el área donde R001 y R004 viven. Su cambio típico es un nombre de atributo o un criterio de búsqueda | «Directorio» |
| COMP-004 Registro de Fichajes | Cómo se sella, se valida y se deduplica una marca, cómo se corrige y cómo se exporta | Encapsula CON-021, CON-022 y FR-003, que son las dos reglas más estrictas del proyecto. Ningún otro subsistema sabe qué es un fichaje abierto | «Fichajes» |
| COMP-005 Gestion Editorial de Noticias | El ciclo de vida editorial y el destacado manual | Separa el contenido de la pantalla que lo muestra. Su cambio típico es una categoría nueva | «Noticias» |
| COMP-006 Rastro de Auditoria | Qué se registra y con qué campos, en dos formas | Es el área donde NFR-003 y R006 viven. Su cambio típico lo dicta una auditoría nueva, no una pantalla nueva | «Auditoria» |

### Reglas de dependencia

1. **Ningún subsistema depende de COMP-001.** La capa visual es la única que conoce a los demás; ninguno la conoce a ella. Es lo que permite cambiar el diseño a medida sin tocar una regla.
2. **Todo acceso a la base pasa por la frontera de persistencia.** Cuatro subsistemas leen y escriben; ninguno abre una conexión por su cuenta. Sin esto, la transacción única de acción + rastro de ADR-004 no sería alcanzable.
3. **Solo COMP-002 habla con Keycloak y solo COMP-003 habla con AD.** Son las dos únicas dependencias externas del portal, y cada una tiene un solo dueño. Es la propiedad que hace que R004 tenga un único sitio donde corregirse.
4. **COMP-006 no depende de ningún subsistema de dominio:** recibe lo que se le pasa. Si dependiera de ellos, cada uno podría auditarse a sí mismo de una forma distinta y el molde único que ADR-004 evita reaparecería por la puerta de atrás.
5. **Ningún subsistema depende de otro por una clase concreta.** Los límites del diagrama son interfaces. Una dependencia directa entre clases de dos subsistemas distintos es un defecto de la vista, no un atajo.

**La quinta regla dejó de ser una convención y pasó a ser compilable.** Las cinco interfaces viven en un módulo de contratos propio —`Portal.Contracts`, en la vista de implementación— que no depende de nada. Un subsistema que quiera llamar a otro importa el contrato; el compilador impide la clase concreta. Lo que en Inception era una regla que alguien tenía que recordar en revisión, en Elaboration es una frontera de compilación.

### Mecanismos de arquitectura

Un mecanismo es la solución común a un problema común. Aquí se nombran por la **capacidad** que deben aportar y las **propiedades** que deben cumplir; el producto concreto se elige en Elaboration contra la política de versiones.

| Mecanismo | Capacidad requerida | Propiedades que debe cumplir | Subsistema que lo posee | Origen |
|---|---|---|---|---|
| Autenticación federada | Redirigir al proveedor, validar el token y leer los roles de sus claims | Ningún otro subsistema lee claims; los valores de conexión viven en configuración y nunca en código (SS-F-06); **el emisor es sustituible y la validación no** (ADR-007); el arranque falla si falta un valor `Oidc:*` | COMP-002 | CON-004, CON-005, SS-I-01 |
| Autorización de dos niveles | Derivar «empleado» o «RRHH» del claim de grupo | Exactamente dos niveles, derivados solo de claims de un token validado: ni cabecera, ni parámetro, ni cookie, ni campo de formulario resuelven un nivel; sin claim de grupo el nivel es empleado y sin token se desafía; un grupo no reconocido no escala (TC-057); ninguna regla lee la categoría del trabajador (SS-F-03); se comprueba en la página y en el dominio | COMP-002 | SS-F-02 |
| Lectura de directorio | Consultar AD por LDAP bajo demanda y proyectar atributos | Solo lectura, jamás escritura (CON-013); un campo vacío se devuelve vacío (SS-U-08); una AD que no responde se informa, no se disfraza de lista vacía (SS-R-03); nombres de atributo en configuración (R004) | COMP-003 | CON-006, SS-I-02, R001 |
| Idempotencia | Que un reintento no cree una segunda marca | La clave es por pulsación; el conflicto devuelve la marca existente con la misma hora; el instante sellado sobrevive al reintento | COMP-004 | FR-011, SS-R-04, AC-005 |
| Sellado del instante | Registrar la hora en que el empleado pulsó el botón | Se persiste como instante absoluto; se rinde en Europe/Madrid solo al mostrar y al exportar; dos marcas de la hora repetida de octubre son distinguibles | COMP-004 | CON-021, SS-R-05, R007 |
| Auditoría de dos formas | Registrar la acción auditable con autor y marca de tiempo | Audita exactamente lo que NFR-003 enumera —publicar, editar, despublicar y cambiar la categoría— más la corrección o inserción de un fichaje; **un fichaje normal no produce registro**, porque no está en esa lista y la marca ya es su propio registro; una forma común y una forma de corrección que añade valor anterior y motivo; escritura en la misma transacción que la acción; nunca se borra ni se sobrescribe un registro | COMP-006 | NFR-003, R006, SS-R-08 |
| Persistencia transaccional | Guardar y consultar bajo una transacción | Un solo esquema; acción y rastro atómicos; sin capa de cliente que guarde dato alguno más allá de la pulsación pendiente | COMP-006 y los cuatro de dominio | CON-003, ADR-005 |
| Exportación tabular | Producir el CSV de un mes natural | Formato RFC 4180 (SS-A-03), ventana de 00:00 del primer día a 23:59:59 del último en Europe/Madrid (SS-R-07), sin umbral de tiempo declarado (SS-P-04) | COMP-004 | FR-002 |
| Aviso de sin conexión | Decirle al actor que no hay red | No copia nada en local; sin caché, sin PWA, sin service worker (SS-D-09); es solo un mensaje | COMP-001 | FR-012, SS-U-07 |

**Un mecanismo deliberadamente ausente: la sincronización.** No hay mecanismo de sincronización, de reconciliación ni de resolución de conflictos, y su ausencia es una decisión, no un hueco: CON-012 hace de AD el sistema de registro y el portal no guarda copia. Un mecanismo de sincronización sería el que un diseño entusiasta añadiría primero —«para que el directorio vaya más rápido»— y es exactamente el que el alcance excluye.

### El contrato de las cinco interfaces, operación por operación

| Interfaz | Operación | Qué garantiza | Quién la consume | Qué NO hace |
|---|---|---|---|---|
| «Sesion» | `sujetoActual()` | Devuelve el identificador de AD del portador del token, validado | COMP-001 y los cuatro subsistemas de dominio | No devuelve nombre, puesto ni departamento: eso es «Directorio» |
| «Sesion» | `nivelDePermiso()` | Devuelve «empleado» o «RRHH» y nada más; con token validado y sin claim de grupo devuelve «empleado», y un grupo no reconocido nunca escala (ADR-007) | COMP-001 para decidir qué pantalla dibujar | No lee la categoría del trabajador: no es un permiso (SS-F-03) |
| «Sesion» | `exigeNivel(nivel)` | Lanza si el portador no alcanza el nivel | Todo subprograma que ejecute una operación de RRHH | No sustituye la comprobación de COMP-001: son dos, y las dos hacen falta |
| «Fichajes» | `estadoDelDia(idAD)` | El día **ya resuelto para presentación** (ADR-008): fecha, entrada, salida y estado como texto, más el tipo de botón, su texto y su clase. Exige que el sujeto de la sesión sea el empleado del argumento o que el nivel sea «RRHH» (SS-F-02) | COMP-001 | No deja a la página calcular el botón ni convertir un instante: el tipo y la hora local los decide COMP-004 |
| «Fichajes» | `mesEnCurso(idAD)` | Las marcas del mes en curso **ya resueltas para presentación** (ADR-008), con la ausencia de marca rendida como raya y no como cadena vacía (SS-U-08). Misma exigencia de sujeto que `estadoDelDia` | COMP-001 (UC-004, escenario 1) | No abre meses anteriores: el alcance del empleado es el mes en curso; no deja a la página convertir un instante |
| «Fichajes» | `fichar(idAD, tipo, instante, clave)` | Una marca por clave; si la clave existe, devuelve la guardada con su hora original | COMP-001 | No sella el instante ni genera la clave: los recibe (CON-021) |
| «Fichajes» | `corregir(idAD, marca, valor, motivo)` | Marca corregida **y** su registro de corrección, o ninguna de las dos; exige nivel «RRHH» y lanza si el empleado no resuelve en AD (CR #7) | COMP-001 (solo nivel «RRHH») | No admite motivo vacío y no escribe rastro fuera de la transacción |
| «Fichajes» | `exportarMes(anio, mes)` | Flujo CSV de un mes natural en hora local | COMP-001 (solo nivel «RRHH») | No filtra por empleado: el informe es de todos |
| «Directorio» | `buscar(criterio)` | Fichas proyectadas de AD más la categoría, con los huecos vacíos | COMP-001 | No devuelve lista vacía cuando AD no responde |
| «Directorio» | `asignarCategoria(idAD, categoria)` | El par guardado y su registro de acción, en una transacción; rechaza un identificador que no resuelve a una persona sin escribir ni la categoría ni el rastro (CR #7) | COMP-001 (solo nivel «RRHH») | No escribe en AD y no toca ningún otro campo (CON-013) |
| «Noticias» | `publicadas(categoria?)` | Las publicadas y no despublicadas, lo más nuevo primero | COMP-001 | No pagina ni archiva: el alcance no declara archivo |
| «Noticias» | `destacada()` | La que lleva la bandera, o nulo | COMP-001 | No elige por ningún criterio: si nadie la marcó, no hay (SS-F-12) |
| «Noticias» | `publicar(...)` / `editar(...)` / `despublicar(id)` | El cambio **y** su registro de acción en la misma transacción | COMP-001 (solo nivel «RRHH») | No borra: despublicar cambia estado (FR-007); no promociona la siguiente |
| «Auditoria» | `registrarAccion(actor, instante, accion, elemento)` | Un registro con autor, instante, acción y elemento | COMP-003, COMP-005 | No lleva valor anterior ni motivo |
| «Auditoria» | `registrarCorreccionDeFichaje(actor, instante, marca, valorAnterior, motivo)` | Un registro con los seis campos que NFR-003 exige a este grupo | COMP-004 | No lleva acciones de noticias: es el otro tipo |
| «Persistencia» | `unidadDeTrabajo()` | Una transacción explícita sobre un solo esquema | Los cinco subsistemas anteriores | No expone un contexto compartido entre peticiones |

**Por qué la capa visual recibe el día resuelto y no lo calcula.** La pantalla de fichaje necesita dos cosas que hoy obtiene violando la regla 1: qué botón ofrecer —uno solo, «Fichar Entrada» o «Fichar Salida», según el estado del empleado (SS-U-06), renderizado en el servidor (CON-002)— y qué hora enseñar de cada marca. Con un día que transporta instantes crudos la página solo tiene dos salidas: nombrar un tipo de `Portal.Clockings` para decidir el tipo esperado, o convertir el instante y crear el tercer punto de conversión a Europe/Madrid que el retiro de R007 declara inexistente. ADR-008 resuelve la oposición entregando el día ya resuelto: la página selecciona el control leyendo un campo, y el cálculo sigue donde la regla de zona lo fija.

**Por qué «Auditoria» tiene dos operaciones y no una con parámetros opcionales.** Una sola operación con `valorAnterior?` y `motivo?` compila, funciona y es exactamente el molde único que R006 describe: el día que alguien pase un motivo al publicar una noticia, el compilador no dirá nada y el rastro llevará un campo que NFR-003 reserva a otra acción. Con dos operaciones, el error no se puede escribir.

## Process View
El portal es una aplicación web sin estado entre peticiones. No hay planificador, ni proceso en segundo plano, ni servicio que se despierte solo. Lo único que se ejecuta en paralelo a una petición es la cola de reintento del fichaje, y vive en el navegador.

```plantuml
@startuml
title Vista de proceso — el unico elemento asincrono del portal vive en el navegador: la cola de reintento del fichaje (FR-011, CON-022)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Navegador — COMP-001|
start
:El empleado pulsa «Fichar»;
:Sella hora del cliente y crea la clave\nde idempotencia (CON-021);
:Guarda el par (hora, clave, tipo)\nen localStorage;
note right
  Unica escritura en el cliente (SS-I-05).
  Ningun otro dato del portal se guarda
  ahi: hay un solo dato de cliente y es
  la pulsacion pendiente (SS-D-09).
end note
repeat
  :Envia el POST a COMP-004\ncon la hora y la clave sin cambios;
  if (¿responde el servidor?) then (si)
    :Borra la entrada de localStorage;
    :Muestra la confirmacion con la hora registrada;
    stop
  else (no)
    :Espera el intervalo de reintento;
  endif
repeat while (¿han pasado menos de 5 minutos?) is (si)
:Deja de reintentar y conserva la entrada;
:Pide al empleado que comunique el fichaje a RRHH;
note right
  Pasados 5 minutos no hay reintento automatico.
  El empleado avisa a RRHH y la correccion es
  manual, por UC-009 (CON-022). El portal NO
  escribe la marca que falta: SS-R-10 prohibe
  inventar una marca de algo que no ocurrio.
end note
stop

|Servidor — COMP-004|
start
:Recibe el POST;
:Valida la sesion contra COMP-002;
if (¿la clave de idempotencia ya existe?) then (si)
  :Devuelve la marca ya guardada, 200;
  note right
    El servidor no necesita saber que hubo
    un corte: la clave es la misma y la
    respuesta es la misma (SS-R-04).
    No hay proceso en segundo plano ni
    servicio de sincronizacion (CON-012).
  end note
else (no)
  :Inserta la marca con la hora del cliente;
  :Devuelve 201 con la hora registrada;
  note right
    La marca es el registro del acto.
    NFR-003 no pide rastro de un fichaje
    normal: solo de la correccion o
    insercion de RRHH, que ocurre en su
    propia transaccion (UC-009).
  end note
endif
stop
@enduml
```

### Concurrencia, y por qué esta vista es tan corta

| Aspecto | Lo que hay | Lo que no hay, y por qué |
|---|---|---|
| Hilos en el servidor | Los que el runtime de .NET 10 da a las peticiones HTTP | Ningún hilo propio del portal: no hay temporizador, ni cola interna, ni trabajo diferido |
| Estado entre peticiones | Ninguno. La sesión la representa el token, y el nivel de permiso se deriva en cada petición | Nada que invalidar, nada que se quede viejo. Es también la razón por la que un reinicio del servidor no pierde lo ya confirmado ni toca la hora de una pulsación pendiente (NFR-002) |
| Exclusión mutua | La de la base de datos sobre los dos índices únicos: el de la clave de idempotencia y el parcial de la bandera de destacado | Ningún bloqueo en el proceso. Dos reintentos simultáneos, y dos RRHH marcando la destacada a la vez, se resuelven en la base |
| Condición de carrera real | Dos pulsaciones del mismo empleado en la misma ventana: son dos actos distintos, con dos claves, y no colisionan (FR-011) | La carrera que no existe es la del reintento contra la primera pulsación: la clave es la misma y gana la primera inserción |
| Proceso en segundo plano | Ninguno | El reintento tiene techo de 5 minutos y dueño en el cliente (CON-022). Un proceso que barriera marcas huérfanas sería alcance que nadie declaró |
| Unidades de trabajo en una petición | Una escritura de la marca en la ruta de fichar; dos —marca y rastro— en las rutas auditadas, en la misma transacción | Ninguna escritura de rastro en la ruta de fichar: NFR-003 no la pide y añadirla cargaría el único camino con umbral de 1 s (SS-P-02) |
| Frontera de transacción | La abre el subsistema de dominio que ejecuta la acción auditada; COMP-006 escribe dentro de ella | Abrirla COMP-006 dejaría la acción fuera; abrirla la capa visual dejaría el rastro fuera. El diagrama de la frontera de transacción está en «Architectural Goals and Constraints» |
| Disponibilidad | Ventana L-V 07:00–19:00 (SS-R-01). El parque, PostgreSQL y la red son de Infraestructura (CON-016) | No hay objetivo de recuperación ni redundancia declarada: una cifra aquí sería inventada (SS-R-08) |

### La única concurrencia que el esquema arbitra, y no el proceso

Dos operaciones del portal pueden solaparse en el tiempo y producir un resultado incorrecto si la exclusión se dejara al proceso. Las dos se resuelven con una restricción de base, y esa elección es lo que hace que el portal pueda reiniciarse en mitad de un reintento sin cambiar el desenlace.

| Solapamiento | Qué pasa si se arbitra en memoria | Qué pasa con la restricción de base |
|---|---|---|
| Dos reintentos de la misma pulsación llegan a la vez | Un `SELECT` seguido de un `INSERT` deja pasar los dos: la marca se duplica y el informe de RRHH cuenta dos jornadas | El índice único sobre `claveIdempotencia` deja pasar uno; el otro recibe el conflicto y relee la marca existente |
| Dos administradores marcan dos noticias como destacadas a la vez | Las dos quedan con la bandera y el banner elige una por orden de lectura: aparece la regla automática que SS-F-12 prohíbe | El índice único parcial sobre `destacada = true` hace fallar la segunda; su transacción reintenta retirando la bandera anterior |

**Lo que el portal no tiene que resolver, y por qué no aparece en esta vista.** No hay sección crítica para la corrección de un fichaje: la operación es de un solo administrador, la transacción cubre la lectura del valor anterior y la escritura del nuevo, y dos correcciones simultáneas de la misma marca producen dos registros de corrección en serie — que es correcto, porque son dos actos de RRHH y NFR-003 exige rastro de cada uno. Un bloqueo explícito aquí protegería un valor anterior que el rastro está precisamente para conservar.

## Deployment View
Todo el camino del login queda dentro de la red corporativa. Keycloak es interno, igual que AD: el redirect OIDC no cruza ninguna frontera y el login funciona sin línea a internet (CON-005).

```plantuml
@startuml
title Vista de despliegue — todo el camino del login queda dentro de la red corporativa (CON-005, CON-007, CON-010)

skinparam shadowing false
skinparam componentStyle rectangle
skinparam noteBackgroundColor #FFFBE6

node "Red corporativa de Cuba Corp — unica via de acceso (CON-010)" {

  node "Puestos de trabajo — 3 oficinas\nChrome y Edge actuales (CON-011)" as WS {
    component "Navegador corporativo\nrenderiza COMP-001\nSS-I-03 · SS-I-05" as BROWSER
  }

  node "Parque de Windows Server interno\noperado por el Equipo de Infraestructura (CON-017)" as PARK {

    node "Servidor de aplicaciones\nWindows Server · .NET 10" as APPL {
      component "Portal del Empleado\nCOMP-001 a COMP-006, un proceso\nPortal.Web + 6 modulos + Portal.Persistence" as PORTAL
    }

    node "Servidor de base de datos" as DBSRV {
      database "PostgreSQL 18\n(CON-003, CON-020)" as PG
    }

    node "Servidor de identidad\n«no se despliega ni se aprovisiona aqui»" as KCSRV {
      component "Keycloak\nCON-004 · CON-005" as KC
    }

    node "Controladores de dominio\n«no se administran aqui»" as ADSRV {
      component "Active Directory\nCON-006 · CON-013" as AD
    }
  }

  BROWSER --> PORTAL : HTTPS · certificado de servidor\nde la CA corporativa, puerto 443\nsolo desde la red interna
  PORTAL --> PG : «Persistencia» · TCP 5432
  PORTAL --> KC : SS-I-01 · OIDC sobre HTTPS\nel redirect no cruza la frontera (CON-005)
  PORTAL --> AD : SS-I-02 · LDAPS 636\nsolo lectura
}

cloud "Proveedor SCM alojado — cadena de herramientas de desarrollo (CON-008)" as SCM {
  component "CI: build y pruebas\nnunca guarda datos ni credenciales de produccion\nnunca despliega" as CI
}

CI ..> PORTAL : publica el artefacto;\nInfraestructura despliega (CON-008, CON-017)

note right of KCSRV
  Keycloak esta DENTRO de la red corporativa.
  Es el proveedor de identidad interno, junto a AD.
  El portal lo consume como cliente OIDC y no lo
  despliega, no lo aprovisiona y no lo opera (CON-004).
end note

note bottom of BROWSER
  HTTPS con certificado emitido por la autoridad
  de certificacion de la corporacion: decision del
  stakeholder, registrada en SS-F-07. Emitirlo,
  renovarlo y fijar el nombre de host del portal es
  de Infraestructura (CON-017), no de este proyecto.
end note

note bottom of SCM
  «Sin nube» y «solo red interna» gobiernan el portal
  en ejecucion, no la cadena de herramientas de
  desarrollo (CON-008). La CI no es un nodo del portal.
end note

note bottom of PG
  El backup lo cubre la practica de servidores de
  Infraestructura, fuera de este proyecto (CON-020).
end note
@enduml
```

### Los valores de configuración del despliegue, y por qué ninguno está en el código

El portal necesita siete valores para arrancar contra el entorno real, y los siete viven en configuración (SS-F-06, CON-014). Lo que esta vista declara es **qué claves existen y quién pone el valor**; el valor mismo lo pone Infraestructura en el despliegue.

| Clave de configuración | Qué configura | De dónde sale el valor real | Qué pasa mientras no exista |
|---|---|---|---|
| `Oidc:Authority` | El issuer del proveedor | Lo pone Infraestructura; apunta al Keycloak interno | El equipo usa su emisor OIDC de prueba |
| `Oidc:ClientId` / `Oidc:ClientSecret` | El cliente OIDC ya registrado | Ya obran en el equipo (STK-003) | — |
| `Oidc:RedirectUri` | La URL de retorno | Se registra contra el nombre de host que fije Infraestructura | El equipo usa la URL de su sustituto |
| `Ldap:Host` / `Ldap:Port` | El controlador de dominio | Lo pone Infraestructura | El equipo usa su directorio de prueba |
| `Ldap:BaseDn` | La raíz de búsqueda | Lo pone Infraestructura | El equipo usa la de su sustituto |
| `Ldap:BindUser` / `Ldap:BindPassword` | La cuenta de enlace de solo lectura | Lo pone Infraestructura | El equipo usa la de su sustituto |
| `Ldap:AttributeMap` | Los nombres de atributo de AD (puesto, departamento, oficina, email, extensión) | Lo pone Infraestructura | El equipo usa los de su sustituto; es el único sitio donde R004 se corrige |

**Ninguno de los siete aparece en un fichero versionado con valor real, y ninguno se registra aquí con su valor.** Lo que la arquitectura fija es que los siete se lean de configuración y que consumirlos sea responsabilidad de un solo módulo cada uno: cuatro de COMP-002 y tres de COMP-003.

### Por qué la topología no necesita un modelo de despliegue aparte

Esta vista cubre tres nodos del parque más los puestos de trabajo, dos sistemas externos que ya opera Infraestructura y un único entorno en ejecución. Las dos tablas de arriba —qué se despliega en cada nodo y qué valores de configuración existen— agotan lo que un modelo de despliegue separado añadiría: no hay balanceador, ni clúster, ni réplica, ni entorno de preproducción con topología distinta que describir. Un segundo documento repetiría este diagrama y lo dejaría divergir en cuanto uno de los dos cambiara.

### Arranque con configuración obligatoria ausente: el portal no arranca

Los valores de la tabla anterior no tienen valor por defecto, y el arranque falla de forma explícita si falta cualquiera de los obligatorios (ADR-007). No hay autoridad OIDC por defecto ni cadena vacía que se sustituya en silencio, y `Ldap:AttributeMap` no trae los seis nombres escritos en las propiedades.

**Por qué esto es una propiedad del despliegue y no un detalle de estilo.** Un portal que arranca sin emisor OIDC arranca sin mecanismo de identidad: es exactamente el estado del que salió el defecto de la frontera de identidad, donde el nivel privilegiado se resolvía desde una cabecera. Y un portal que arranca con un mapa de atributos por defecto funciona contra el directorio de prueba y devuelve fichas vacías contra el AD real, que es la forma que toma R004 cuando nadie la detecta. El fallo al arrancar pone las dos cosas delante de quien despliega, en el momento en que puede corregirlas, y no delante del empleado en la primera búsqueda.

**Consecuencia para Infraestructura, que es quien pone los valores reales (CON-014).** El despliegue tiene que entregar las claves `Oidc:*` y `Ldap:*` completas antes de arrancar. La única excepción es el entorno del equipo, donde los valores apuntan a los sustitutos que el propio equipo controla: un emisor OIDC de prueba y un directorio de prueba con los atributos declarados, incluidas las entradas con puesto o extensión vacíos (SS-S-06, R001).

### Nodos y qué despliega cada uno

**Una vista de despliegue que pusiera Keycloak en un nodo en la nube contradiría CON-005.** Este diagrama lo sitúa expresamente dentro del parque interno, junto a AD, porque es el proveedor de identidad interno de la empresa y el login no puede depender de una línea a internet que el alcance no menciona.

| Nodo | Quién lo opera | Qué despliega este proyecto | Qué NO despliega este proyecto |
|---|---|---|---|
| Puestos de trabajo (3 oficinas) | El empleado y RRHH, en Chrome y Edge actuales | Nada instalado: la aplicación es web | Ninguna app instalable, ningún service worker (SS-D-09) |
| Servidor de aplicaciones, Windows Server | Equipo de Infraestructura (CON-017) | Un proceso con el artefacto publicado: `Portal.Web` y los seis módulos con sus dependencias, sobre el runtime .NET 10 | Nada de Keycloak ni de AD |
| Servidor de base de datos | Equipo de Infraestructura | El esquema de PostgreSQL 18 y sus migraciones | Ninguna herramienta de backup: es de Infraestructura (CON-020) |
| Servidor de identidad | Equipo de Infraestructura | **Nada.** El cliente OIDC ya está registrado y sus credenciales obran en el equipo (STK-003) | Ningún realm, ningún cliente, ningún hosting (CON-004) |
| Controladores de dominio | Equipo de Infraestructura | **Nada** | Ninguna escritura ni extensión de esquema (CON-013) |
| Proveedor SCM alojado | El equipo de desarrollo | Build y pruebas en la CI | Datos ni credenciales de producción; ningún despliegue (CON-008) |

### Prerrequisitos del despliegue, quién los cumple y con qué decisión

| Prerrequisito | Decisión que lo fija | Quién lo cumple | Qué obliga al portal |
|---|---|---|---|
| Tráfico del portal protegido en tránsito | HTTPS con certificado de servidor de la CA corporativa — decidido por el stakeholder y registrado en SS-F-07 | Infraestructura: emisión, renovación y despliegue del certificado (CON-017) | Ninguna: el portal no gestiona el certificado, igual que no opera el parque |
| Nombre de host del portal resoluble en la red interna | Se deriva de la misma decisión y del acceso solo interno (CON-010) | Infraestructura, al desplegar | El `redirect_uri` del cliente OIDC se registra contra ese nombre: es un valor de configuración, nunca de código (CON-014) |
| Cliente OIDC y conexión LDAP del entorno real | CON-004 y CON-006 lo dejan fuera del proyecto; CON-014 obliga a construir contra sustitutos | Infraestructura pone los valores reales en el despliegue; el equipo recibe el feedback de la validación humana antes de que cierre Elaboration (CON-015) | Nada contractual hoy: mientras tanto el equipo construye y prueba contra su emisor OIDC de prueba y su directorio de prueba |

**Lo que esta vista no decide.** No fija el algoritmo de TLS, ni la longitud de clave, ni la política de renovación del certificado: son del parque que opera Infraestructura y ninguna restricción declarada los menciona. Tampoco convierte el certificado en un riesgo del proyecto (CON-016).

## Implementation View
Esta vista fija los ocho módulos, su correspondencia uno a uno con los subsistemas, la dirección única de las dependencias y las **seis reglas** que una revisión de código comprueba. `Portal.Web` lleva dos clases de flecha y no una: hacia `Portal.Contracts`, donde usa las interfaces; hacia los seis módulos restantes, que **solo registra** en `Program.cs`, la raíz de composición de una solución con un único proceso (ADR-001).

```plantuml
@startuml
title Vista de implementacion — ocho modulos, una solucion, y la direccion unica de las dependencias (ADR-001)

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Portal.sln — una solucion, un proceso, un despliegue (ADR-001)" {

  component "Portal.Web\nCOMP-001\nRazor Pages + script de pagina" as WEB
  component "Portal.Contracts\nlas cinco interfaces y los tipos que cruzan" as CON
  component "Portal.Identity\nCOMP-002" as IDENT
  component "Portal.Directory\nCOMP-003" as DIR
  component "Portal.Clockings\nCOMP-004" as FIC
  component "Portal.News\nCOMP-005" as NOT
  component "Portal.Audit\nCOMP-006" as AUD
  component "Portal.Persistence\nfrontera de persistencia" as PER
}

package "Pruebas" {
  component "tests/Portal.Tests\npruebas propias por modulo" as TESTS
}

WEB ..> CON : R1 — el unico contrato que nombra
WEB ..> IDENT : solo en Program.cs
WEB ..> DIR : solo en Program.cs
WEB ..> FIC : solo en Program.cs
WEB ..> NOT : solo en Program.cs
WEB ..> AUD : solo en Program.cs

IDENT ..> CON
DIR ..> CON
FIC ..> CON
NOT ..> CON
AUD ..> CON
PER ..> CON

IDENT ..> PER : R4
DIR ..> PER
FIC ..> PER
NOT ..> PER
AUD ..> PER

TESTS ..> CON

note right of WEB
  R1: fuera de Program.cs —raiz de composicion—
  ningun fichero de Portal.Web nombra un tipo de
  otro modulo que no sea Portal.Contracts.
  El dia de fichaje llega resuelto por INT-002 y
  la pagina selecciona el control, no lo calcula
  (ADR-008).
end note

note bottom of CON
  R2: Portal.Contracts no depende de nada y no
  nombra ningun tipo de dominio. Todo lo que
  cruza una frontera se declara aqui.
end note

note bottom of PER
  R4: ningun otro modulo abre conexion. La
  transaccion la abre el subsistema de dominio
  que ejecuta la accion auditada (ADR-005).
end note
@enduml
```

### La regla 1 en el árbol, fichero por fichero

R1 no se cumple por declaración: se comprueba leyendo qué nombres usa cada fichero de `Portal.Web`. Este es el resultado de esa lectura.

| Fichero de `Portal.Web` | Nombra un tipo de otro módulo | Qué se hace |
|---|---|---|
| `Program.cs` | Sí, y es la excepción declarada de ADR-001: registra las implementaciones en el contenedor | Se queda: es la raíz de composición |
| `Pages/Fichajes.cshtml.cs` | **No.** Nombra `IRegistroDeFichajes`, `ISesionDeUsuario` y `DiaPresentable`, los tres de `Portal.Contracts`; el tipo del botón y las horas llegan resueltos | Cumple R1. El page model consume la forma que ADR-008 fija para INT-002 |
| `Pages/Correccion.cshtml.cs`, `Pages/Directorio.cshtml.cs`, `Pages/Index.cshtml.cs` | No | Cumplen R1 |
| `Pages/*.cshtml`, `Pages/Shared/_Layout.cshtml` | No | Cumplen R1 |
| `ReintentoDeFichaje.cs` | No: es el script de página que sella el instante y la clave, y no conoce ningún tipo de dominio | Cumple R1 (CON-002) |
| `ProveedorDeIdentidadDeSustituto.cs` | No declara ningún tipo: el proveedor de identidad de sustitución se retiró (ADR-007) | Se queda como está, sin código |

**Una regla que ningún código puede cumplir no es una regla: es un defecto de la arquitectura.** La versión anterior de esta vista prohibía a la capa visual nombrar un tipo de dominio mientras la tabla de reparto le asignaba calcular el botón de fichaje, de modo que el código natural incumplía la regla siempre y la única salida era eximir a la capa visual —lo que convierte la única frontera que el compilador impone en una convención—. ADR-008 elimina la oposición por el lado correcto: cambia lo que el contrato entrega. La página selecciona el control leyendo un campo de `DiaPresentable` y no calcula ninguno, la conversión a Europe/Madrid sigue teniendo exactamente dos sitios —COMP-004 y el escritor del CSV—, que es la condición con la que R007 se retiró, y SS-U-06 se sigue cumpliendo sin reinterpretarlo: se muestra un único botón, «Fichar Entrada» o «Fichar Salida», decidido en el servidor.

### Los ocho módulos y su correspondencia con los subsistemas

| Módulo | Subsistema | Qué contiene | Qué NO contiene |
|---|---|---|---|
| `Portal.Web` | COMP-001 | Las páginas Razor, `Program.cs` y el script de página del reintento | Ninguna regla de dominio: el día y el histórico le llegan resueltos (ADR-008) |
| `Portal.Contracts` | — | Las cinco interfaces y los tipos que cruzan una frontera, `DiaPresentable` entre ellos | Ningún tipo de dominio y ninguna dependencia: es hoja |
| `Portal.Identity` | COMP-002 | La validación del token y la derivación del nivel de permiso | Ningún otro módulo lee un claim (ADR-007) |
| `Portal.Directory` | COMP-003 | El cliente LDAP, el mapa de atributos y la proyección de fichas | Ninguna escritura en AD (CON-013) y ninguna copia del dato (CON-012) |
| `Portal.Clockings` | COMP-004 | El sellado, la idempotencia, la corrección y la exportación | Ninguna noción de pantalla: `DiaPresentable` es la que rinde |
| `Portal.News` | COMP-005 | El ciclo de vida editorial y la bandera del destacado | Ninguna regla que promueva una noticia por su cuenta (SS-F-12) |
| `Portal.Audit` | COMP-006 | Los dos tipos de registro y sus dos operaciones | Valor anterior y motivo fuera de la corrección de fichaje (ADR-004) |
| `Portal.Persistence` | — | El `DbContext` por petición, las cinco interfaces de persistencia y las migraciones | Ninguna decisión de dominio: abre transacción, no la decide (ADR-005) |

### Las seis reglas de dependencia, y cómo se comprueba cada una

Cada regla se verifica leyendo el árbol, no la intención. La columna de comprobación es la que un revisor de código ejecuta.

| # | Regla | Qué prohíbe | Cómo se comprueba |
|---|---|---|---|
| R1 | Fuera de `Program.cs`, ningún fichero de `Portal.Web` nombra un tipo de un módulo que no sea `Portal.Contracts` | Que la capa visual nombre `Portal.Clockings`, `Portal.News`, `Portal.Directory`, `Portal.Identity`, `Portal.Audit` o `Portal.Persistence` | Buscar en `Portal.Web` los `using` y los nombres de tipo de cada módulo: el único fichero con alguno de ellos es `Program.cs` |
| R2 | `Portal.Contracts` no depende de ningún módulo y no nombra ningún tipo de dominio | Que un tipo de dominio se filtre al contrato y obligue a la capa visual a nombrarlo | El `.csproj` de `Portal.Contracts` no declara ninguna referencia de proyecto; ningún fichero del módulo menciona un espacio de nombres de dominio |
| R3 | Solo `Portal.Identity` referencia el paquete OIDC y solo `Portal.Directory` el paquete LDAP | Que un segundo módulo hable con Keycloak o con AD y R004 tenga dos sitios donde corregirse | Los `.csproj`: el paquete OIDC aparece en uno y el LDAP en otro, y en ningún módulo más |
| R4 | Solo `Portal.Persistence` abre una conexión y solo él conoce la cadena de conexión | Que un módulo abra su propia conexión y la transacción única de ADR-004 deje de ser alcanzable | Buscar la cadena de conexión y el tipo de conexión en el árbol: aparecen en `Portal.Persistence` y en `Program.cs`, en ningún otro sitio |
| R5 | Ningún módulo depende de `Portal.Web` | Una dependencia de vuelta que convierta la frontera de compilación en un ciclo | Las referencias de proyecto de los siete módulos restantes: ninguno nombra `Portal.Web` |
| R6 | Solo `Portal.Audit` declara los dos tipos de registro de auditoría | Un molde único por módulo, que es el defecto que R006 describe | Buscar los dos nombres de tipo en el árbol: se declaran en `Portal.Audit` y se consumen por la interfaz de `Portal.Contracts` |

### Dónde vive cada cosa: el reparto entre la página y el subsistema

Esta tabla es la que decide qué lado de la frontera hace cada cosa, y su criterio es único: **la página selecciona, el subsistema calcula.** Ninguna fila asigna a `Portal.Web` un cálculo de dominio, porque R1 lo prohíbe y ADR-008 le da la salida: INT-002 entrega el día ya resuelto.

| Responsabilidad | Dónde vive | Por qué no vive al otro lado |
|---|---|---|
| Decidir qué botón de fichaje mostrar y con qué texto y clase | **COMP-004**, que lo entrega en `DiaPresentable.tipoDeBoton`, `textoDelBoton` y `claseDelBoton` | En la página exigiría nombrar `ValidadorDeSecuencia` y violaría R1; el cálculo es de dominio y la página no puede tenerlo (ADR-008) |
| Seleccionar qué control dibujar con esos campos y renderizarlo | **COMP-001**, `Pages/Fichajes.cshtml.cs` | Es la única parte que conoce HTML y el diseño a medida (CON-019); no calcula nada, lee un campo |
| Convertir un instante a hora local de Europe/Madrid | **COMP-004** al servir, y el escritor del CSV al exportar | Sería el tercer punto de conversión y reabre R007, que se retiró por tener exactamente dos |
| Sellar el instante del clic y generar la clave de idempotencia | **El script de la página**, en el navegador (`ReintentoDeFichaje.cs`) | Es la única escritura en el cliente (SS-I-05) y la hora debe ser la que el empleado vivió (CON-021) |
| Validar la secuencia de la marca y rechazar un tipo que no corresponde | **COMP-004** | La página puede estar mostrando un estado de hace cinco minutos; el servidor no puede fiarse de ella |
| Derivar el nivel de permiso de los claims | **COMP-002** | Ningún otro módulo lee un claim (ADR-007) |
| Decidir si una operación de RRHH se ejecuta | **El subsistema de dominio que la ejecuta**, además de la página | Un control solo en la página deja la operación al alcance de quien construya la petición |
| Abrir y cerrar la transacción de una acción auditada | **El subsistema de dominio**, con COMP-006 escribiendo dentro | Abrirla la página dejaría el rastro fuera (ADR-004, ADR-005) |
| Proyectar los atributos de AD y unir la categoría del trabajador | **COMP-003** | En la página duplicaría el identificador de AD y la regla de lectura del directorio |

**Por qué esta tabla existe y por qué su ausencia produjo un defecto.** Sin ella, la regla R1 y el reparto de responsabilidad podían decir cosas incompatibles sin que nadie lo notara: la página de fichaje nombraba dos tipos de `Portal.Clockings` para decidir el botón y ninguna regla le daba otra salida. Con la tabla, cada responsabilidad tiene un solo dueño y R1 es cumplible: lo que la página necesita lo recibe resuelto.

## Data View
Cuatro cosas se persisten y ninguna más. Todo lo que es un atributo del empleado se proyecta de AD en tiempo de lectura (CON-012). En Elaboration la vista deja de nombrar las entidades y pasa a fijar **los tipos de dato y las dos restricciones de unicidad**, que es donde R006 y R007 se retiran de verdad: un comentario en prosa no impide guardar una hora local, y un índice único sí impide dos marcas para la misma pulsación.

```plantuml
@startuml
title Vista de datos — lo que el portal persiste, y las dos formas de auditoria como tipos distintos (CON-012, NFR-003, R006, R007)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "COMP-004 Registro de Fichajes" {
  class "MarcaDeFichaje" as MARCA <<entity>> {
    - id : uuid
    - idEmpleadoAD : varchar(128)
    - tipo : entrada | salida
    - instantePulsacion : timestamptz
    - claveIdempotencia : uuid <<unique>>
    - origen : empleado | correccionRRHH
    - idRegistroCorreccion : uuid
    + horaLocalMadrid() : string
  }
}

package "COMP-005 Gestion Editorial de Noticias" {
  class "Noticia" as NOTICIA <<entity>> {
    - id : uuid
    - titulo : varchar(200)
    - cuerpo : text
    - fecha : timestamptz
    - categoria : General | RRHH | IT | Eventos
    - destacada : boolean
    - publicada : boolean
  }
}

package "COMP-003 lo unico que el portal posee de una persona" {
  class "CategoriaDelTrabajador" as CATEGORIA <<entity>> {
    - idEmpleadoAD : varchar(128) <<unique>>
    - categoria : tiempo completo | tiempo parcial | contratista | becario | nulo
  }
}

package "COMP-006 Rastro de Auditoria — dos tipos, no un tipo con campos anulables" {
  class "RegistroDeAccion" as ACCION <<entity>> {
    - id : uuid
    - actorIdAD : varchar(128)
    - instanteActo : timestamptz
    - accion : publicar | editar | despublicar | cambiarCategoria
    - elementoAfectadoId : uuid
  }
  class "RegistroDeCorreccionDeFichaje" as CORRECCION <<entity>> {
    - id : uuid
    - actorIdAD : varchar(128)
    - instanteActo : timestamptz
    - marcaAfectadaId : uuid
    - valorAnterior : text
    - motivo : text
  }
}

NOTICIA "1" -- "0..*" ACCION : se audita con
CATEGORIA "1" -- "0..*" ACCION : se audita con
MARCA "1" -- "0..1" CORRECCION : su correccion

note bottom of MARCA
  instantePulsacion es timestamptz, nunca hora local:
  se rinde en Europe/Madrid al mostrar y al escribir
  el CSV. Es lo unico que deja las dos marcas de la
  hora repetida de octubre distinguibles (R007).
  claveIdempotencia lleva indice unico: es lo que
  hace que un reintento no cree una segunda marca.
  Un fichaje normal NO tiene fila en COMP-006.
end note

note bottom of NOTICIA
  Despublicar pone publicada = false y no borra la
  fila (FR-007). destacada es una bandera manual: un
  indice unico parcial WHERE destacada = true
  garantiza como mucho un banner, y marcar sustituye
  a la anterior en la misma transaccion (FR-008, SS-U-09).
end note

note bottom of CATEGORIA
  El unico dato de un empleado que toca la base del
  portal (CON-012). categoria admite nulo: FR-010
  permite dejarla vacia.
end note

note bottom of ACCION
  Cuatro acciones, ni cinco ni seis: publicar,
  editar, despublicar y cambiar la categoria de un
  trabajador. No lleva valor anterior ni motivo:
  NFR-003 los reserva a la correccion de fichaje.
end note

note bottom of CORRECCION
  Tipo propio, no RegistroDeAccion con dos columnas
  vacias. Es la unica ruta que escribe marca y rastro
  en la misma transaccion (SS-R-08), y conserva el
  valor anterior mas el motivo que NFR-003 exige.
end note
@enduml
```

### Decisiones de dato que un despliegue puede arruinar

| Decisión | Por qué es de arquitectura y no de diseño de tablas | Riesgo que retira |
|---|---|---|
| El instante del fichaje se guarda como `timestamptz` | Si se guardara como hora local, la hora repetida de octubre delataría el error al exportar, y el CSV de RRHH diría dos cosas distintas con la misma hora | R007 |
| La clave de idempotencia lleva índice único en la base y no una comprobación en memoria | Un reinicio del servidor entre el corte y el reintento no puede convertir un reintento en una segunda marca | R005 |
| La acción auditada y su registro se escriben en la misma transacción | Una acción auditable no puede quedar sin rastro si el proceso cae entre las dos escrituras | SS-R-08 |
| La corrección de fichaje es un tipo de auditoría distinto, no una fila con dos columnas anulables | Un molde único iguala los dos grupos y pierde el valor anterior o lo añade donde no toca | R006 |
| Despublicar pone un estado y nunca borra la fila | Borrar destruiría el rastro de auditoría que NFR-003 exige conservar | FR-007 |
| La bandera de destacado es una columna booleana con unicidad parcial, no una tabla de «destacados vigentes» | Una tabla aparte introduciría un segundo lugar donde vive el estado editorial y una fecha de vigencia que nadie declaró | R008, SS-F-12 |

**Lo que la vista de datos no fija.** Los nombres físicos de tabla y columna, los tipos exactos de índice, las migraciones y el plan de ejecución son del Designer y del Implementer. Lo que aquí queda fijado es lo que un cambio posterior rompería sin que ningún requisito lo delatara: el tipo del instante, los dos índices únicos y la separación de los dos tipos de auditoría.

**No hay tabla de empleados, y su ausencia es el diseño.** El portal no guarda nombre, puesto, departamento, oficina, email ni extensión (CON-012). La única tabla que toca a una persona tiene dos columnas: su identificador de AD y su categoría. Un esquema que tuviera una tabla de empleados habría creado el proceso de sincronización que el alcance excluye, y ninguna de las cuatro propiedades que el portal promete lo necesitaría.

### Las dos restricciones de unicidad, y qué se rompe sin ellas

| Restricción | Sobre qué | Qué garantiza | Qué ocurriría sin ella |
|---|---|---|---|
| Índice único sobre `MarcaDeFichaje.claveIdempotencia` | El par (instante, clave) de una pulsación | Un reintento devuelve la marca guardada en vez de crear una segunda (SS-R-04, AC-005) | Un corte de red de tres minutos y cinco reintentos dejarían cinco marcas de entrada; el informe de RRHH contaría cinco veces la misma jornada |
| Índice único parcial sobre `Noticia.destacada` con predicado `destacada = true` | La bandera de destacado | Como mucho un banner a la vez (SS-U-09) | Dos administradores publicando a la vez dejarían dos banderas, y la pantalla elegiría una — que es la regla automática que SS-F-12 prohíbe |

**Por qué `CategoriaDelTrabajador.idEmpleadoAD` también es único.** Es la única tabla que el portal posee de una persona, y su clave es el identificador de AD. Sin unicidad, dos asignaciones simultáneas de categoría a la misma persona dejarían dos filas y el directorio uniría con una de ellas por orden arbitrario. Con ella, la segunda asignación es un `UPDATE` y el rastro conserva las dos acciones.

## Size and Performance
| Magnitud | Valor declarado | Lo que la arquitectura hace con ella | Lo que no se fija aquí |
|---|---|---|---|
| Usuarios | 200 empleados, 3 oficinas (STK-004) | Una instancia, un esquema, una consulta a AD por búsqueda | Caudal, usuarios concurrentes ni tamaño de página: no están declarados y una cifra sería inventada (SS-P-01 a SS-P-03) |
| Carga de página | Menos de 3 s en la red corporativa (SS-P-01, punto de medida SS-P-05) | Renderizado en servidor sin capa de cliente que descargar ni hidratar; una sola petición por página; ningún paquete de cliente que empaquetar | Nada que medir todavía: se mide contra los sustitutos en esta fase |
| Operación de fichar | Menos de 1 s (SS-P-02, punto de medida SS-P-06) | Un POST, una única escritura —la marca— con el índice único que resuelve el reintento sin una segunda pasada | El régimen de reintento queda fuera de este umbral: dura hasta 5 minutos por decisión declarada y se verifica con SS-R-09 |
| Directorio | Localizar teléfono o email en menos de 10 s (SS-P-03) | La consulta LDAP lleva el filtro, no trae el directorio entero; una sola ida y vuelta por búsqueda, más una lectura de la tabla de categorías por los identificadores devueltos | El número de entradas por consulta: 200 empleados y 3 oficinas son la escala conocida |
| Informe mensual | Sin umbral declarado (SS-P-04) | Se escribe en un flujo, con el instante rendido a hora local al escribir, sin materializar el mes en memoria | Ningún tiempo máximo: un umbral aquí sería un requisito nuevo, no una decisión de diseño |
| Tamaño del esquema | Cuatro entidades más las dos de auditoría | Un índice único sobre la clave de idempotencia y uno parcial sobre la bandera de destacado; ninguna tabla de empleados (CON-012) | Volumen de filas por año: no está declarado y no se proyecta |

**La ruta de fichar escribe una vez, y esa escritura es la marca.** Es la decisión que ADR-004 fija y la razón por la que el presupuesto de NFR-001 se sostiene: NFR-003 nombra cinco rutas auditadas —publicar, editar, despublicar, asignar la categoría y corregir o insertar un fichaje— y ninguna es la pulsación del empleado. La ruta de fichar no alcanza COMP-006 ni comparte transacción con él.

**La escala no justifica nada más caro.** 200 empleados en 3 oficinas y una ventana de servicio de L-V 07:00–19:00 no piden caché distribuida, ni réplica de lectura, ni cola de mensajes, ni particionado. Cada uno añadiría un componente que nadie opera y un modo de fallo que nadie declaró.

```plantuml
@startuml
title Escrituras por ruta — la marca es la unica escritura de la ruta de fichar (ADR-004)

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Ruta de fichar del empleado — UC-001, FR-001, FR-011" {
  class "COMP-004\nRegistro de Fichajes" as R1 {
    escrituras : 1
    que : marca de tiempo + clave de idempotencia
  }
  class "COMP-006\nRastro de Auditoria" as A1 {
    escrituras : 0 en esta ruta
  }
}

package "Rutas auditadas — las cinco que NFR-003 nombra" {
  class "COMP-003, COMP-004, COMP-005\naccion auditada" as ACT {
    escrituras : 1 en su subsistema
  }
  class "COMP-006\nRastro de Auditoria" as A2 {
    escrituras : 1 por accion
  }
}

R1 -[hidden]- A1
A1 -[hidden]- ACT

ACT --> A2 : misma transaccion

note bottom of A1
  NFR-003 audita la correccion o insercion de
  RRHH, no el fichaje del propio empleado.
  ADR-004: esa ruta no produce ninguno de los
  dos registros de COMP-006.
end note

note bottom of A2
  Cinco rutas: publicar, editar, despublicar,
  asignar la categoria y corregir o insertar un
  fichaje. Las cuatro primeras escriben un
  RegistroDeAccion; solo la quinta escribe un
  RegistroDeCorreccionDeFichaje.
end note
@enduml
```

## Quality
| Atributo | Escenario | Táctica arquitectónica | Dónde vive |
|---|---|---|---|
| Trazabilidad (NFR-003) | RRHH corrige un fichaje y el rastro debe mostrar autor, instante, valor anterior y motivo | Tipo de auditoría propio para la corrección, con los seis campos; escritura en la misma transacción que la marca | COMP-006, ADR-004 |
| Trazabilidad (NFR-003) | RRHH edita una noticia y el rastro debe conservar cada edición, no solo la versión final | Un `RegistroDeAccion` por edición; despublicar cambia estado y nunca borra | COMP-005, COMP-006 |
| Exactitud temporal (CON-021) | Un empleado ficha con un corte de red de 4 minutos | Instante sellado por el cliente, conservado a través del reintento; el servidor no lo reescribe | COMP-001, COMP-004, ADR-003 |
| No duplicación (AC-005) | El navegador reintenta cinco veces la misma pulsación | Clave por pulsación con índice único; el conflicto devuelve la marca existente | COMP-004 |
| Integridad del dato del empleado (CON-012) | Un empleado busca a un compañero cuyo puesto cambió ayer | Proyección en tiempo de lectura; no hay copia que se quede vieja | COMP-003, ADR-002 |
| Robustez ante un atributo ausente (R001, SS-U-08) | AD devuelve una entrada sin extensión | El campo se devuelve y se muestra vacío; la entrada no se oculta | COMP-003 |
| Robustez ante la caída de un sistema externo (SS-R-03) | AD no responde | El directorio informa indisponibilidad, no devuelve una lista vacía | COMP-003 |
| Frontera de identidad (CON-004, CON-014) | Un portador de la red interna envía una cabecera con el nombre del grupo de RRHH | El nivel se deriva solo de claims de un token validado; la validación no es sustituible y el sustituto es un emisor, nunca un validador; el arranque falla sin los valores `Oidc:*` | COMP-002, ADR-007 |
| Seguridad (SS-F-02, SS-F-04) | Un empleado construye la petición de corrección de un fichaje | El nivel de permiso se comprueba en la página y en el dominio; sin claim de grupo el nivel es empleado y sin token se desafía; el acceso solo existe desde la red interna | COMP-001, COMP-002, COMP-004 |
| Un solo banner (FR-008, SS-U-09) | Dos administradores marcan dos noticias como destacadas a la vez | Índice único parcial sobre la bandera; la segunda transacción retira la anterior antes de marcar | COMP-005, ADR-006, vista de datos |
| Sin promoción automática (SS-F-12) | RRHH despublica la única noticia destacada | El banner desaparece con ella y ninguna otra ocupa su lugar: no hay columna de caducidad, ni contador de lecturas, ni regla de orden | COMP-005, ADR-006, vista de datos |
| Mantenibilidad de la integración (R004) | El AD real usa un nombre de atributo distinto del sustituto, o el token una forma de claim distinta | Un único módulo conoce los nombres de atributo y un único punto lee un claim, ambos desde configuración | COMP-003, COMP-002, ADR-002, ADR-007, vista de despliegue |
| Mantenibilidad de la capa visual (CON-019) | El diseño a medida cambia un control | Ningún subsistema de dominio depende de COMP-001: la frontera es de compilación, no de convención | COMP-001, ADR-001, vista de implementación |
| Rendimiento (NFR-001) | Un empleado abre la página principal y ficha | Renderizado en servidor, un POST, una sola escritura: la marca | COMP-001, COMP-004 |
| Continuidad de la operación confirmada (NFR-002) | El proceso del portal se reinicia mientras un empleado tiene una pulsación pendiente de reintento | Sin estado entre peticiones ni proceso en segundo plano: el reinicio no pierde lo confirmado ni reescribe la hora del clic | COMP-001, COMP-004, ADR-003 |
| Atomicidad de acción y rastro (SS-R-08) | El servidor cae entre una acción auditada y su rastro | En las cinco rutas auditadas las dos escrituras van en la misma transacción y la abre el subsistema de dominio, no la capa visual | COMP-006, ADR-004, ADR-005, frontera de transacción |
| Ventana de servicio L-V 07:00–19:00 (NFR-002) | Un lunes a las 10:00 el parque debe estar disponible | Fuera del portal: servidores, red y PostgreSQL son del Equipo de Infraestructura (CON-016, CON-017). La arquitectura no declara objetivo de recuperación ni redundancia | SS-R-01, SS-R-08; vista de despliegue |

### Las cinco rutas auditadas, nombradas una a una

La fila de atomicidad de arriba dice «cinco» y esta tabla dice cuáles son. NFR-003 nombra **cuatro acciones sobre noticias y directorio más la corrección o inserción de un fichaje**; ninguna otra acción del portal produce registro.

| # | Acción auditada | Caso de uso | Subsistema que la ejecuta | Tipo de registro que escribe | Campos adicionales |
|---|---|---|---|---|---|
| 1 | Publicar una noticia | UC-005 | COMP-005 | `RegistroDeAccion` | Ninguno |
| 2 | Editar una noticia | UC-006 | COMP-005 | `RegistroDeAccion` | Ninguno |
| 3 | Despublicar una noticia | UC-007 | COMP-005 | `RegistroDeAccion` | Ninguno |
| 4 | Asignar la categoría de un trabajador | UC-010 | COMP-003 | `RegistroDeAccion` | Ninguno |
| 5 | Corregir o insertar un fichaje | UC-009 | COMP-004 | `RegistroDeCorreccionDeFichaje` | Valor anterior y motivo |

**Las que no están en la lista, y por qué.** El fichaje del empleado (UC-001) no produce registro: la marca es su propio registro con autor y hora del clic, y NFR-003 no lo enumera. Consultar fichajes (UC-004) y exportar el informe (UC-008) son de solo lectura. Leer noticias (UC-002) y buscar en el directorio (UC-003) tampoco escriben. Ninguna de esas cinco ausencias es un hueco: son las acciones que el requisito no nombra.

**Ni un objetivo de recuperación ni un nivel de redundancia aparecen en esta tabla.** NFR-002 declara tolerancia a fallos dentro de la red corporativa y nada más; el parque es de Infraestructura (CON-016) y una cifra expresada en minutos u horas sería inventada.

**Las dos filas que responden por NFR-002 son las dos mitades de un mismo requisito, y la tercera dice la parte que no es del portal.** COMP-001 y COMP-006 responden por lo que la arquitectura sí puede prometer —que un reinicio no pierda lo confirmado y que una acción auditable no quede sin rastro—, y la ventana de servicio del parque se declara de Infraestructura en lugar de atribuírsela a un componente que no la controla.

### La frontera de identidad, y qué escenario la ejerce

La fila «Frontera de identidad» de la tabla de arriba es la única que se prueba con un escenario adverso y no con uno feliz, y conviene que quede escrito cuál es: **un portador de la red interna que envía el nombre del grupo de RRHH y exige nivel empleado.** El mecanismo se cierra con un caso que lo intenta, no con la ausencia del nombre en el código — buscar el nombre delator en el árbol no distingue el mecanismo del residuo, y el paquete OIDC puede estar referenciado por un módulo que no lo usa.

| Propiedad de ADR-007 | Cómo se verifica |
|---|---|
| La validación del token no es sustituible | Con el emisor de prueba apagado, una petición sin token se desafía en lugar de resolverse a empleado |
| **La audiencia del token se comprueba y no se desactiva** | Un token válido del emisor de prueba emitido para **otro** cliente del realm se rechaza: la petición se desafía y el nivel no se resuelve. Es la propiedad que `ValidateAudience = false` desactiva y que el dictamen de CR #4 restablece contra `Oidc:ClientId` |
| El nivel se deriva solo de claims validados | Con un token válido del emisor de prueba cuyo claim de grupo es de RRHH, el nivel es RRHH; con el mismo token y una cabecera que dice lo contrario, el nivel es el del token |
| Un grupo no reconocido no escala | Un token con un claim de grupo que no está en el mapa resuelve a empleado (TC-057) |
| Sin claim de grupo, el nivel es empleado | Un token válido sin claim de grupo ficha sin error: es lo que FR-001 exige de todo sujeto autenticado |
| El arranque no arranca sin configuración obligatoria | Sin `Oidc:Authority` el proceso no arranca; no hay autoridad por defecto |

**La audiencia está en la tabla porque es la única de las seis que el árbol no cumplía.** Las otras cinco se verifican con un escenario que el emisor de prueba puede producir hoy; la audiencia se verifica con un escenario que exige que el emisor de prueba emita dos tokens, el del portal y uno ajeno. Que el sustituto no pueda producirlo todavía no la convierte en opcional: el remedio es ampliar el emisor de prueba, nunca relajar el validador, porque ésa es exactamente la frontera que CON-014 y ADR-007 trazan.

## Traceability
| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| COMP-001 | CON-019, CON-002, FR-012, NFR-002 | Derives | — |
| COMP-001 | — | DependsOn | COMP-002, COMP-003, COMP-004, COMP-005, COMP-006 |
| COMP-002 | CON-004, CON-005 | Derives | — |
| COMP-003 | UC-003, UC-010 | Realizes | — |
| COMP-003 | CON-006, CON-012 | Derives | — |
| COMP-003 | — | DependsOn | COMP-002, COMP-006 |
| COMP-004 | UC-001, UC-004, UC-008, UC-009 | Realizes | — |
| COMP-004 | CON-021, CON-022, NFR-001 | Derives | — |
| COMP-004 | — | DependsOn | COMP-002, COMP-006 |
| COMP-005 | UC-002, UC-005, UC-006, UC-007 | Realizes | — |
| COMP-005 | NFR-003 | Derives | — |
| COMP-005 | — | DependsOn | COMP-002, COMP-006 |
| COMP-006 | UC-005, UC-006, UC-007, UC-009, UC-010 | Realizes | — |
| COMP-006 | NFR-003, NFR-002 | Derives | — |

Cada subsistema realiza el caso de uso cuyo comportamiento de dominio lleva, y deriva de la restricción o del requisito que lo justifica. COMP-001 y COMP-002 no realizan ningún caso de uso por sí mismos: presentan y autentican los de los demás subsistemas, y su razón de existir está en las restricciones que citan.

**Una sola arista se añade en Elaboration, y las demás no cambian.** Ningún subsistema nuevo, ningún subsistema retirado, ninguna realización movida. La arista que se añade es `NFR-003 → COMP-005`: al enumerar en «Quality» las cinco rutas auditadas una a una, quedó a la vista que COMP-005 ejecuta tres de ellas —publicar, editar y despublicar— y que su derivación de NFR-003 faltaba desde Inception. Las otras cuatro rutas ya estaban cubiertas, dos por COMP-006 y dos por COMP-003 y COMP-004.

**Lo que Elaboration añade no son elementos, son contratos.** Las cinco interfaces con sus operaciones, los ocho módulos de la vista de implementación, los dos índices únicos y las dos entidades de auditoría detallan los seis elementos que ya estaban trazados; ninguno de ellos es un elemento que necesite fila propia. Esa es la comprobación que importa: seis iteraciones de requisitos después, el número de subsistemas no se movió.

### NFR-002 — qué mitad de la ventana de servicio responde la arquitectura

NFR-002 es el único requisito declarado que no se realiza desde un solo subsistema, y por eso lleva dos aristas y esta nota en lugar de una fila muda.

| Mitad de NFR-002 | Quién responde | Dónde consta |
|---|---|---|
| La ventana de servicio L-V 07:00–19:00 y la tolerancia a fallos del parque: servidores, red, PostgreSQL | El Equipo de Infraestructura. No es un componente del portal y no se registra como riesgo de este proyecto (CON-016, CON-017) | SS-R-01, SS-R-08; vista de despliegue |
| Que una caída del proceso del portal a mitad de una operación no pierda lo confirmado, no duplique un fichaje ni deje un rastro a medias | La arquitectura, en dos propiedades que sí son suyas | COMP-001 y COMP-006, más la idempotencia de COMP-004 (ADR-003) |

**COMP-001** responde por la mitad que se puede observar: el portal es una aplicación sin estado entre peticiones, sin planificador y sin proceso en segundo plano, de modo que un reinicio del servidor de aplicaciones no tiene estado propio que perder y no altera la marca de tiempo de ninguna pulsación pendiente. **COMP-006** responde por la otra: la acción auditada y su rastro se escriben en la misma transacción, así que una caída entre las dos escrituras no puede producir una acción sin rastro ni un rastro sin acción (SS-R-08). Ni una arista ni la otra prometen un objetivo de recuperación ni un nivel de redundancia, porque NFR-002 no los declara y una cifra aquí sería inventada.

### Los dos riesgos que esta iteración retira, y cómo

De los diez riesgos del Risk List, esta iteración retira dos: R006 y R007. Las tablas de esta sección enumeran los diez, no un subconjunto: un cuadro de riesgo que deje fuera un registro del Risk List esconde justamente el riesgo que el lector necesita ver.

| Riesgo | Qué lo retira | Dónde, verificable |
|---|---|---|
| R006 — un molde único de auditoría iguala los dos grupos de campos | Dos entidades distintas en la vista de datos y dos operaciones distintas en la interfaz «Auditoria»; una sola operación con campos opcionales no compila contra el rastro correcto | Vista de datos, `RegistroDeAccion` y `RegistroDeCorreccionDeFichaje`; interfaz «Auditoria» de la vista lógica |
| R007 — la hora local repetida de octubre deja una marca ambigua | El instante se persiste como `timestamptz` y se rinde en Europe/Madrid solo al mostrar y al escribir el CSV | Vista de datos, `MarcaDeFichaje.instantePulsacion`; mecanismo «Instante sin ambigüedad» |

**Los dos se retiran por decisión estructural, no por prueba empírica, y por eso no disparan el Architectural Proof-of-Concept.** Una entidad de dos columnas y un tipo de dato son propiedades que se leen en el esquema y se comprueban en revisión; ninguna necesita un prototipo ejecutable para saber si está en pie. Los dos siguen siendo del Designer en la etapa de Design Model —es él quien escribe el modelo y las migraciones—, y esta arquitectura es la que le fija lo que no puede cambiar.

### Los riesgos que esta iteración NO retira, y quién los sigue

Los ocho restantes del Risk List siguen vigentes, y ninguno se retira desde la arquitectura. Los dos últimos —R009 y R010— son los que esta fase ha levantado, y su inclusión importa: R009 es el único riesgo Significant cuyo disparo esta iteración ha observado de hecho, y omitirlo dejaría al lector con un cuadro en el que el riesgo que detuvo el incremento de la fase no aparece.

| Riesgo | Por qué la arquitectura no lo retira | Quién lo trata, y con qué |
|---|---|---|
| R001 — atributos LDAP incompletos en las 3 oficinas | La arquitectura solo garantiza que el hueco se muestre vacío y que la entrada no se oculte (SS-U-08); la cobertura real de AD no la controla el equipo | El Implementer, contra el directorio de prueba con puesto y extensión vacíos desde la primera ejecución (CON-014, SS-S-06) |
| R002 — adopción del fichaje digital | La arquitectura no gobierna la conducta de 200 personas | El Test Manager, con el escenario de primer uso sin instrucción (SS-U-10); la comunicación es de STK-001 |
| R003 — cola del gate humano de validación | Es el reloj de una validación humana antes de que cierre Elaboration | El Project Manager, con el techo de 14 días del Risk List; la contingencia es otra iteración |
| R004 — divergencia entre el sustituto y el AD real | La arquitectura reduce el coste de la divergencia a un cambio de configuración en un punto por frontera —`Ldap:AttributeMap` y `Oidc:*`—; no puede impedir que exista | El Implementer, con los valores de configuración de la vista de despliegue; la validación de CON-015 lo detecta |
| R005 — reloj de puesto desviado | El instante se sella en el clic y el reintento lo conserva; el desvío es del puesto | El Test Manager, con el escenario de reloj desviado; la contingencia es UC-009 con su rastro |
| R008 — controles del diseño sin FR declarado | La arquitectura garantiza que un control del diseño no obligue a un subsistema de dominio a depender de la capa visual; qué control trae el diseño lo dice el fichero | El User Interface Designer, que ya registró el cuarto control del directorio en el Use-Case Model |
| R009 — el arnés de prueba no está en pie | La arquitectura no levanta un arnés y no puede: no es un mecanismo cuya forma haya que decidir, es infraestructura de prueba contra los sustitutos que CON-014 declara. Su disparo ya se cumplió en esta fase y el criterio del prototipo ejecutable depende de él | El Integrator y el Tester: proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos, antes de que el Tester intente nada |
| R010 — la superficie del Design Model y la lectura cruzada | Es un riesgo de práctica de lectura sobre un documento de otro rol. La arquitectura aporta una propiedad verificable —ninguna arista de traza del SAD queda en sospecha al cerrar la fase— y un dueño único por elemento | El Designer, aplicando la comprobación previa a persistir que el Development Case fija |

### Los dos riesgos que esta fase retira, y cómo

De los doce riesgos del Risk List, esta fase retira dos: R006 y R007. Las dos tablas que siguen enumeran **los doce del registro, R001 a R012**, y no un subconjunto: un cuadro de riesgo que deje fuera un registro del Risk List esconde justamente el riesgo que el lector necesita ver.

| Riesgo | Qué lo retira | Dónde, verificable |
|---|---|---|
| R006 — un molde único de auditoría iguala los dos grupos de campos | Dos entidades distintas en la vista de datos y dos operaciones distintas en la interfaz «Auditoria»; una sola operación con campos opcionales no compila contra el rastro correcto | Vista de datos, `RegistroDeAccion` y `RegistroDeCorreccionDeFichaje`; interfaz «Auditoria» de la vista lógica |
| R007 — la hora local repetida de octubre deja una marca ambigua | El instante se persiste como `timestamptz` y se rinde en Europe/Madrid solo al mostrar y al escribir el CSV | Vista de datos, `MarcaDeFichaje.instantePulsacion`; mecanismo «Instante sin ambigüedad» |

**Los dos se retiran por decisión estructural, no por prueba empírica, y por eso no disparan el Architectural Proof-of-Concept.** Una entidad de dos columnas y un tipo de dato son propiedades que se leen en el esquema y se comprueban en revisión; ninguna necesita un prototipo ejecutable para saber si está en pie.

### Los diez riesgos que esta fase NO retira, y quién los trata

Ninguno de los diez se retira desde la arquitectura, y cada uno tiene dueño y mecanismo fuera de ella. Los dos últimos de la tabla son los que esta fase ha levantado: R009 y R011 tienen su señal de disparo cumplida, y omitirlos dejaría al lector con un cuadro en el que el riesgo que detuvo el incremento de la fase no aparece.

| Riesgo | Por qué la arquitectura no lo retira | Quién lo trata, y con qué |
|---|---|---|
| R001 — atributos LDAP incompletos en las 3 oficinas | La arquitectura solo garantiza que el hueco se muestre vacío y que la entrada no se oculte (SS-U-08); la cobertura real de AD no la controla el equipo | El Implementer, contra el directorio de prueba con puesto y extensión vacíos desde la primera ejecución (CON-014, SS-S-06) |
| R002 — adopción del fichaje digital | La arquitectura no gobierna la conducta de 200 personas | El Test Manager, con el escenario de primer uso sin instrucción (SS-U-10); la comunicación es de STK-001 |
| R003 — cola del gate humano de validación | Es el reloj de una validación humana antes de que cierre Elaboration | El Project Manager, con el techo de 14 días del Risk List; la contingencia es otra iteración |
| R004 — divergencia entre el sustituto y el AD real | La arquitectura reduce el coste de la divergencia a un cambio de configuración en un punto por frontera —`Ldap:AttributeMap` y `Oidc:*`—; no puede impedir que exista | El Implementer, con los valores de configuración de la vista de despliegue; la validación de CON-015 lo detecta |
| R005 — reloj de puesto desviado | El instante se sella en el clic y el reintento lo conserva; el desvío es del puesto | El Test Manager, con el escenario de reloj desviado; la contingencia es UC-009 con su rastro |
| R008 — controles del diseño sin FR declarado | La arquitectura garantiza que un control del diseño no obligue a un subsistema de dominio a depender de la capa visual; qué control trae el diseño lo dice el fichero | El User Interface Designer, que ya registró el cuarto control del directorio en el Use-Case Model |
| R009 — el arnés de prueba no está en pie | No es un mecanismo cuya forma haya que decidir: es infraestructura de prueba contra los sustitutos que CON-014 declara, y la arquitectura no levanta arneses. Su disparo ya se cumplió y el criterio del prototipo ejecutable depende de él | El Integrator y el Tester: proyecto de prueba que la CI ejecute, emisor OIDC de prueba y directorio de prueba con huecos, antes de que el Tester intente nada |
| R010 — la superficie del Design Model y la lectura cruzada | Es un riesgo de práctica de lectura sobre un documento de otro rol. La arquitectura aporta una propiedad verificable —ninguna arista de traza del SAD en sospecha al cerrar la fase— y un dueño único por elemento | El Designer, aplicando la comprobación previa a persistir que el Development Case fija |
| R011 — una clave del ledger sin ítem de plan | Es cobertura del plan fino y su causa no está en ninguna decisión de arquitectura. La arquitectura aporta lo que la hace verificable: cada decisión de este documento tiene clave de traza y un solo dueño | El Project Manager, con un ítem de plan por clave abierta y una condición de salida que se comprueba consultando el grafo |
| R012 — una arista declarada en la tabla y no en el grafo | Mide una diferencia entre un documento y el grafo. La arquitectura deja escritas las seis etiquetas de componente y sus aristas, de modo que lo que el grafo debe devolver consta aquí antes de que nadie lo consulte | El System Analyst, registrando la arista en lugar de satisfacerse con la fila de la tabla |

