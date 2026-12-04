## Document Control
- **Phase:** Elaboration
- **Status:** Baseline de arquitectura de Elaboración iteración 1 — las cinco vistas 4+1 están dibujadas, los mecanismos de diseño están resueltos a capacidad, propiedad y paquete anclado, y las interfaces llevan sus operaciones
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración
- **Base:** baseline de Elaboración, no candidata. El despiece en subsistemas y las cinco decisiones estructurales se conservan de Inception; lo que cambia es la resolución de los mecanismos de abstracto a concreto, la firma de las cinco interfaces, la vista de implementación y la vista de datos con los tipos de auditoría

## Architectural Representation
Las vistas se cortan del modelo como rebanadas sobre los elementos de impacto amplio. En Elaboration las cinco están dibujadas: la de casos de uso valida las otras cuatro, y ninguna vista queda en prosa.

| Vista 4+1 | Qué fija esta iteración | Diagrama | Estado |
|---|---|---|---|
| Lógica | Seis subsistemas, cada uno encapsulando un área de cambio, las cinco interfaces con sus operaciones y las dos dependencias externas | Diagrama de componentes | Dibujada |
| De proceso | El único elemento asíncrono del portal y el único estado de cliente; la concurrencia que el esquema arbitra y la que no existe | Diagrama de actividad | Dibujada |
| De despliegue | Parque interno de Windows Server, los dos sistemas externos dentro de la red, HTTPS con certificado de la CA corporativa, y los siete valores de configuración | Diagrama de despliegue | Dibujada |
| De casos de uso | Cuatro escenarios arquitectónicamente significativos atravesando los subsistemas: UC-001, UC-003, UC-005 y UC-009 | Cuatro diagramas de secuencia | Dibujada |
| De implementación | Ocho módulos de una solución, la dirección de las dependencias y las cinco reglas que una revisión de código comprueba | Diagrama de componentes | Dibujada |
| De datos | Las cuatro cosas que el portal persiste, las dos formas de auditoría como tipos distintos y las dos restricciones de unicidad | Diagrama de clases | Dibujada |

Los dos diagramas que cruzan vistas y por eso no se asignan a una sola: el de **frontera de transacción y exclusión mutua** está en «Architectural Goals and Constraints», junto a los mecanismos de diseño, porque describe cómo se comporta el mecanismo de persistencia y no una vista del sistema; y el de **escrituras por ruta** está en «Size and Performance», porque su propósito es dimensionar la ruta con umbral de un segundo.

Vistas que el alcance no pide y por qué: no se dibuja vista de estado del dominio —los estados que un actor ve son de pantalla y viven en el Design Model, que es donde el User Interface Designer ya los publicó—; no se dibuja diagrama de tiempo real, porque no hay plazo duro en el alcance y el único techo temporal de 5 minutos es una política de cliente, no un requisito de tiempo real.

### Qué cambió respecto de la arquitectura candidata de Inception, y qué no

| Elemento | Inception | Elaboration | Por qué |
|---|---|---|---|
| Despiece en subsistemas | Seis, por área de cambio | Los mismos seis, con los mismos identificadores | La prueba de la descomposición es que no cambió: ningún requisito llegó desde Inception que pidiera un séptimo |
| Mecanismos | Nombrados por capacidad, sin producto | Resueltos a capacidad, propiedad y paquete anclado | Es la actividad de Elaboration: derivar el mecanismo de diseño del de análisis |
| Interfaces | Nombradas, sin operaciones | Con las operaciones que los casos de uso consumen | El Designer y el Implementer necesitan la firma, no el nombre |
| Vista de casos de uso | Tres escenarios | Cuatro: se añade UC-005 | El destacado manual resulta forzar una restricción de unicidad compuesta que ningún otro escenario ejerce |
| Vista de implementación | Esbozada en prosa | Diagrama de ocho módulos con las dependencias | La consume el Integrator para levantar el build |
| Vista de datos | Cuatro entidades | Las mismas cuatro, con los tipos de auditoría separados y los dos índices únicos | R006 y R007 se retiran en el esquema, no en la prosa |
| Decisiones ADR-001 a ADR-005 | Fijadas | Se conservan sin reabrirse; se añade ADR-006 | Ninguna restricción declarada cambió y ninguna prueba contradijo las cinco; el destacado manual necesitaba una sexta que Inception no había tenido que tomar |
| Aristas de traza | Seis componentes con sus aristas | Las mismas, más NFR-003 hacia COMP-005 | COMP-005 ejecuta tres de las cinco rutas auditadas y esa derivación faltaba |

### Estado de los criterios del hito, desde la arquitectura

Esta iteración **no cierra el hito de Arquitectura del Ciclo de Vida** y este documento no lo declara cerrado. Lo que sigue es qué criterio sostiene ya la arquitectura y cuál depende de trabajo que esta iteración no ha hecho.

| # | Criterio del hito | Lo que la arquitectura aporta hoy | Qué falta, y de quién |
|---|---|---|---|
| 1 | Visión del producto estable | Nada: es de la Vision y del stakeholder | Confirmada en Inception; ninguna decisión de esta iteración la mueve |
| 2 | Arquitectura estable | Las cinco vistas dibujadas, los seis subsistemas sin cambio desde Inception, las cinco interfaces con firma y seis decisiones estructurales documentadas con sus alternativas | La estabilidad se demuestra en las iteraciones siguientes: que ningún requisito nuevo exija un séptimo subsistema ni reabrir un ADR |
| 3 | El prototipo ejecutable muestra los riesgos mayores resueltos | R006 y R007 retirados por decisión estructural verificable en el esquema. Los seis restantes declarados con dueño y tratamiento | R001, R002, R003, R004, R005 y R008 no se retiran desde la arquitectura. R001 y R004 los ejerce el Implementer contra los sustitutos; R003 es una cola humana |
| 4 | Plan de construcción detallado y con estimación creíble | El mapa de ocho módulos da al Integrator y al Implementer la unidad de trabajo | Es del Iteration Plan y del Project Manager |
| 5 | Los stakeholders acuerdan que la visión se alcanza con este plan y esta arquitectura | La arquitectura no recorta ni aplaza una línea de alcance declarado, y las dos restricciones que podían forzarlo —CON-009 y la condición de la aceptación de riesgos de STK-001— se respetan | La sanción es del stakeholder y se solicita en la revisión del hito, no aquí |
| 6 | Gasto real frente al planificado aceptable | Nada: es del Iteration Assessment | — |

**Lo que esta iteración sí puede afirmar sin reserva.** Ningún requisito declarado quedó sin elemento que lo realice o del que derive: las doce FR tienen caso de uso y las tres NFR tienen componente, con NFR-002 repartida entre la mitad que responde el portal y la mitad que responde Infraestructura. Ninguna arista de traza lleva marca de sospecha. Las cinco interfaces están especificadas operación por operación, que es lo que el Designer necesita para detallar las clases y el Implementer para escribir el primer fichero.

**Lo que esta iteración deliberadamente no hace.** No reabre ninguna de las cinco decisiones de Inception —ninguna restricción declarada cambió y ninguna prueba las contradijo—, no añade alcance, y no declara retirado ningún riesgo cuyo tratamiento no esté ya en pie por construcción.

## Architectural Goals and Constraints
### Del objetivo a la consecuencia estructural

| Objetivo o restricción | Consecuencia en la arquitectura |
|---|---|
| NFR-003 — rastro con autor y marca de tiempo, y con valor anterior y motivo solo en la corrección de fichaje | Un subsistema de auditoría propio (COMP-006) con **dos tipos de registro**, no un molde único (ADR-004). La escritura de la acción auditada y la de su rastro van en la misma transacción |
| CON-021, CON-022, FR-011, AC-005 — la hora la sella el cliente y el reintento tiene techo de 5 minutos | El instante se persiste como instante absoluto y la clave de idempotencia es la que hace que un reintento no cree una segunda marca (ADR-003). El reintento vive en el navegador, no en el servidor: el portal no mantiene estado entre peticiones |
| CON-012, CON-006, CON-013 — el dato del empleado se lee de AD bajo demanda y nunca se copia | Un único subsistema (COMP-003) conoce los nombres de atributo de AD; la base del portal guarda solo «id de usuario de AD → categoría» (ADR-002). No hay componente de sincronización, ni cola de reconciliación, ni caché |
| CON-004, CON-005 — Keycloak es proveedor OIDC interno; dos niveles de permiso derivados de claims | Un único punto valida el token y deriva el nivel de permiso (COMP-002). Ningún otro subsistema lee claims. Una divergencia entre el emisor de prueba y el real se corrige en un solo sitio (R004) |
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
| Autenticación federada | Redirigir al proveedor, validar el token y leer los roles de sus claims | Un solo punto valida y deriva el nivel; ningún otro subsistema lee un claim; los valores de conexión vienen de configuración (SS-F-06); el proveedor es sustituible por un emisor de prueba (CON-014) | `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0 | COMP-002 |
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
  Los valores de conexion vienen de
  configuracion (SS-F-06, CON-014).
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
- **No se inventa ninguna versión.** Las tres tecnologías declaradas salen de CON-001 a CON-003; las cuatro bibliotecas salen del registro, con su mayor atada al ancla de CON-001.

### Riesgos y qué retira la arquitectura de cada uno

Cinco riesgos declarados quedan retirados por una decisión estructural ya tomada, y ninguno de ellos necesita comprobación empírica para saber si la decisión está en pie: la decisión lo está por construcción. Los tres restantes no son retirables desde la arquitectura, y este documento lo declara en lugar de prometer una mitigación que no existe.

```plantuml
@startuml
title Que retira la arquitectura por construccion y que queda para validacion empirica (R001 a R008)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Retirado por una decision de la arquitectura" {
  class "ADR-001\nsin capa de cliente" as D1 <<decision>>
  class "ADR-002\nun solo dueno de AD" as D2 <<decision>>
  class "ADR-003\nclave por pulsacion + instante absoluto" as D3 <<decision>>
  class "ADR-004\ndos formas de auditoria" as D4 <<decision>>
  class "ADR-006\nunicidad parcial de la bandera" as D6 <<decision>>
}

package "Riesgos declarados" {
  class "R004 divergencia sustituto-real" as R4 <<risk>>
  class "R005 hora del cliente" as R5 <<risk>>
  class "R006 molde unico de auditoria" as R6 <<risk>>
  class "R007 hora ambigua de octubre" as R7 <<risk>>
  class "R008 controles del diseno sin FR" as R8 <<risk>>
}

package "No retirado: requiere validacion" {
  class "R001 huecos de atributos en AD" as R1 <<risk>>
  class "R002 adopcion del fichaje" as R2 <<risk>>
  class "R003 cola del gate humano" as R3 <<risk>>
}

D2 --> R4 : un unico punto que corregir
D1 --> R4 : la capa visual no repite atributos
D3 --> R5 : el reintento conserva el instante
D3 --> R7 : instante absoluto, nunca hora local
D4 --> R6 : tipos distintos, no campos anulables
D1 --> R8 : ningun subsistema de dominio depende de COMP-001
D6 --> R8 : un control del diseno no crea estado de dominio

R1 ..> R1 : la arquitectura solo garantiza\nque el hueco se muestre vacio (SS-U-08)
R2 ..> R2 : fuera de la arquitectura:\nlo mide la adopcion (BG-003)
R3 ..> R3 : fuera del equipo:\ngate humano (CON-015)

note bottom of R1
  R001 necesita un directorio de prueba con entradas
  incompletas (CON-014): se comprueba contra un
  sustituto, no contra el AD real.
end note

note bottom of R2
  Ninguno de los tres pide un prototipo: la validacion
  empirica es de esta fase y la planifica el Iteration
  Plan, no este documento.
end note
@enduml
```

| Riesgo | Qué hace la arquitectura | Qué NO queda cubierto, y quién lo cubre |
|---|---|---|
| R001 — atributos LDAP incompletos en las 3 oficinas | COMP-003 devuelve el campo vacío y la entrada no se oculta (SS-U-08): el portal no puede inventar un dato que AD no tiene | La cobertura real de AD en las 3 oficinas. Se comprueba contra un directorio de prueba con entradas incompletas (CON-014), no contra el AD real |
| R002 — adopción del fichaje digital | Nada: la arquitectura no gobierna la conducta de 200 personas | Se mide con BG-003. Es riesgo aceptado por STK-001 y su tratamiento no recorta alcance |
| R003 — cola del gate humano (CON-015) | Nada: es el reloj de una validación humana antes de que cierre Elaboration | Techo de cola y contingencia «otra iteración», en el Risk List. La arquitectura no lo acorta y no lo promete |
| R004 — divergencia entre el sustituto y el AD real | Un único módulo conoce host, base DN y nombres de atributo (ADR-002); la capa visual no repite ninguno (ADR-001). Corregir la divergencia es un cambio de configuración en `Portal.Directory` | Que los valores reales sean los que Infraestructura ponga en el despliegue (CON-014) |
| R005 — reloj de puesto desviado | El instante se sella en el clic y el reintento lo conserva (ADR-003); el servidor no lo reescribe | El desvío mismo, que es del puesto. Aceptado; su contingencia es UC-009 con su rastro completo |
| R006 — molde único de auditoría | Dos tipos distintos y dos operaciones distintas, en lugar de uno con campos anulables (ADR-004) | Nada observable: la decisión es estructural y el Test Designer la vigila con casos separados |
| R007 — hora repetida de octubre | `timestamptz` en el almacén y render a Europe/Madrid solo al mostrar y al exportar (ADR-003) | Nada: guardar hora local sería el único modo de crear la ambigüedad, y no se guarda |
| R008 — controles del diseño sin FR | Ningún subsistema de dominio depende de COMP-001 (ADR-001) y la bandera del banner es la única propiedad de la capa editorial que el diseño puede tocar (ADR-006): un control que el diseño traiga se queda en la capa visual | Qué control trae el diseño. Lo dice `docs/inputs/employee-portal-design.html` y lo registra el rol que lo implemente |

**Qué no se planifica aquí, y por qué.** El OPTIONAL Architectural Proof-of-Concept no está disparado: su condición es fase Elaboration más un riesgo que exija validación empírica, y el registro del Development Case confirma que ningún riesgo del Risk List la exige. R006 y R007 se retiran en esta iteración por decisión estructural —dos entidades y un tipo de dato—, y una propiedad del esquema no se prueba con un prototipo desechable. R001 se ejerce contra el directorio sustituto con huecos, que es trabajo de prueba y no un prototipo de arquitectura.

### Disposición de retiro de los riesgos — la modalidad decidida, riesgo por riesgo

Los ocho riesgos del registro tienen una modalidad de retiro decidida y registrada, para que el Implementer no reciba la arquitectura sin saber qué se espera de él. **Los ocho son `analysis-only`: ninguno exige código desechable, ninguno abre rama de feature y ninguno compite contra otro.** La razón no es que los riesgos sean leves —R001, R003, R004 y R005 son Significant— sino que ninguno se retira ejecutando algo: cuatro se retiran por una decisión estructural que se verifica leyendo el modelo, y cuatro no los retira el equipo en absoluto porque su causa está en AD, en la conducta de la plantilla, en la cola de un gate humano o en el reloj de un puesto.

| Riesgo | Modalidad | Qué lo retira | Evidencia verificable sin ejecutar | Quién lo ejecuta |
|---|---|---|---|---|
| R001 huecos de atributos en AD | analysis-only | Nada del lado del equipo (CON-013). Lo que la arquitectura sí fija es que el hueco llegue vacío hasta la pantalla y que la entrada no se oculte (ADR-002, SS-U-08) | COMP-003 es el único subsistema que nombra un atributo de AD; el directorio sustituto trae puesto y extensión vacíos desde la primera ejecución (CON-014, SS-S-06) | Implementer, contra el sustituto. La cobertura real se lee del informe de CON-015 |
| R002 adopción del fichaje | analysis-only | Nada. Aceptado por STK-001; se mide, no se retira | BG-003 y AC-004; el escenario de primer uso sin instrucción (SS-U-10) | Test Manager |
| R003 cola del gate humano | analysis-only | Nada. Su disposición es el techo de 14 días del Risk List y la contingencia «otra iteración» | El gate no aparece en el Iteration Plan ni como etapa ni como recurso | Project Manager |
| R004 divergencia entre sustituto y real | analysis-only | ADR-002: un solo dueño de los atributos y los siete valores en configuración (SS-F-06) | Solo `Portal.Directory` nombra un atributo de AD y solo `Portal.Identity` lee un claim — reglas 2 y 3 de la vista de implementación, impuestas por el grafo de módulos | Implementer, en el despliegue |
| R005 reloj del puesto desviado | analysis-only | Nada sobre el puesto (CON-021). El portal no añade desvío propio: ADR-003 sella el instante una vez en el clic y el servidor no lo recalcula | Las cuatro propiedades de AC-005 ejercidas por separado (SS-R-09) | Test Manager |
| R006 molde único de auditoría | analysis-only | ADR-004: dos entidades distintas y dos operaciones distintas, ninguna con parámetros opcionales | La vista de datos y la interfaz «Auditoria»; un motivo en la ruta de noticias no compila | Designer, en el Design Model |
| R007 hora ambigua de octubre | analysis-only | ADR-003: `timestamptz` en el almacén y conversión en exactamente dos puntos, nunca al guardar | La vista de datos y la guía de instantes; la ambigüedad solo existiría guardando hora local | Designer, en el Design Model |
| R008 controles del diseño sin FR declarado | analysis-only | ADR-001 y ADR-006: ningún subsistema de dominio depende de COMP-001, y el origen de cada control consta donde vive su elemento | Regla 1 de dependencias de la vista lógica, y el cuarto criterio del directorio ya escrito con su origen a la vista (CON-019) | User Interface Designer |

```plantuml
@startuml
title Disposicion de retiro de los ocho riesgos — los ocho en modalidad analysis-only, y por que ninguno exige prototipo

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classFontStyle bold
skinparam noteBackgroundColor #FFFBE6

package "Retirado por una decision estructural ya tomada — se verifica leyendo el modelo, sin ejecutar" {
  class "R006\nmolde unico de auditoria" as R6 {
    retira : ADR-004
    evidencia : dos entidades y dos operaciones
    quien : Designer, en el Design Model
  }
  class "R007\nhora ambigua de octubre" as R7 {
    retira : ADR-003
    evidencia : timestamptz y dos puntos de conversion
    quien : Designer, en el Design Model
  }
  class "R004\ndivergencia sustituto-real" as R4 {
    retira : ADR-002
    evidencia : los siete valores de configuracion
    quien : Implementer, en el despliegue
  }
  class "R008\ncontroles del diseno sin FR" as R8 {
    retira : ADR-001 y ADR-006
    evidencia : regla 1 de dependencias y origen a la vista
    quien : User Interface Designer
  }
}

package "Fuera del control del equipo — aceptado por STK-001, no retirable por codigo" {
  class "R001\nhuecos en AD" as R1 {
    retira : nada del lado del equipo
    aporta : el hueco se muestra vacio (SS-U-08)
    quien : Implementer, contra el sustituto
  }
  class "R002\nadopcion del fichaje" as R2 {
    retira : nada
    se_mide : BG-003 y AC-004
    quien : Test Manager
  }
  class "R003\ncola del gate humano" as R3 {
    retira : nada
    se_acota : techo de 14 dias, en el Risk List
    quien : Project Manager
  }
  class "R005\nreloj del puesto" as R5 {
    retira : nada
    aporta : el portal no anade desvio propio
    quien : Test Manager, escenario de reloj desviado
  }
}

class "MODALIDAD DECIDIDA PARA LOS OCHO" as MODE {
  modo : analysis-only
  single-mechanism : ninguno
  candidates : ninguno
  ramas_de_feature : ninguna
  prototipo_en_src : ninguno
}

class "ARTEFACTO OPCIONAL NO DISPARADO" as OPT {
  Architectural_Proof-of-Concept : omitido
  condicion : Elaboration + riesgo que exija validacion empirica
  hecho : ningun riesgo del Risk List la exige
  fuente : registro del Development Case
}

R6 --> MODE
R7 --> MODE
R4 --> MODE
R8 --> MODE
R1 --> MODE
R2 --> MODE
R3 --> MODE
R5 --> MODE

MODE --> OPT : no lo dispara

note right of MODE
  Un riesgo cuyo retiro es una propiedad del esquema,
  de la firma o de la configuracion no se prueba con
  codigo desechable: se comprueba leyendo el modelo
  y en revision. R001 y R005 se ejercen con pruebas
  contra los sustitutos, que es trabajo de prueba ya
  planificado y no un prototipo de arquitectura.
end note

note bottom of OPT
  La ausencia del artefacto es una decision registrada
  y no un hueco: este bloque del SAD es la disposicion
  que el Implementer lee.
end note
@enduml
```

#### Lo que el Implementer hace con esta disposición, y lo que no

1. **No construye ningún mecanismo de prototipo.** No hay rama de feature que crear, ningún candidato que comparar y ningún artefacto que entregar al Integrator como ganador. Lo que la arquitectura pide ya está en `src/` como código de producción: el índice único sobre la clave de idempotencia, las dos entidades de auditoría, el tipo del instante y las dos operaciones de «Auditoria».
2. **Construye lo que retira R001 y R005 aunque el riesgo no se retire:** el directorio sustituto con puesto y extensión vacíos desde la primera ejecución (SS-S-06), y el escenario de reloj de cliente desviado como prueba de cada iteración. Sin esas dos piezas, la mitad que sí es del equipo de R001 y de R005 no está ejercida.
3. **R004 se cierra en configuración, no en código.** Los siete valores de la vista de despliegue se leen de configuración y ninguno se versiona con valor real. Una diferencia de nombre de atributo o de forma de claim que reporte CON-015 se resuelve cambiando `Ldap:AttributeMap` o `Oidc:*`; si obliga a tocar código, entra como Change Request.
4. **R006 y R007 se sostienen o se rompen en el Design Model, y este documento fija lo que el Designer no puede cambiar**: el número de tipos de auditoría y el tipo del instante. Una sola tabla de auditoría, o un `string` con formato de fecha en lugar de un instante, reabre el riesgo aunque el esquema se llame igual.

#### Por qué el Architectural Proof-of-Concept no se produce

Su condición es fase Elaboration **más** un riesgo que exija validación empírica, y el registro del Development Case confirma que ningún riesgo del registro la exige: la disposición de arriba es toda de razonamiento. Un prototipo aquí no retiraría ningún riesgo —repetiría código de producción sobre un mecanismo cuya propiedad ya está fijada en el esquema— y añadiría a la fase un artefacto que nadie consume. La disciplina del riesgo se cumple sin él: cada riesgo tiene modalidad, evidencia verificable y dueño nombrados en esta tabla, que es exactamente lo que el Implementer necesita leer.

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
| Autenticación federada | Redirigir al proveedor, validar el token y leer los roles de sus claims | Ningún otro subsistema lee claims; los valores de conexión viven en configuración y nunca en código (SS-F-06); el proveedor es sustituible por un emisor de prueba (CON-014) | COMP-002 | CON-004, CON-005, SS-I-01 |
| Autorización de dos niveles | Derivar «empleado» o «RRHH» del claim de grupo | Exactamente dos niveles; ninguna regla lee la categoría del trabajador (SS-F-03); se comprueba en la página y en el dominio | COMP-002 | SS-F-02 |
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
| «Sesion» | `nivelDePermiso()` | Devuelve «empleado» o «RRHH» y nada más | COMP-001 para decidir qué pantalla dibujar | No lee la categoría del trabajador: no es un permiso (SS-F-03) |
| «Sesion» | `exigeNivel(nivel)` | Lanza si el portador no alcanza el nivel | Todo subprograma que ejecute una operación de RRHH | No sustituye la comprobación de COMP-001: son dos, y las dos hacen falta |
| «Fichajes» | `estadoDelDia(idAD)` | Entrada abierta del día o ninguna; de ahí sale qué botón se ve | COMP-001 | No decide el botón: devuelve el dato y la página lo pinta (SS-U-06) |
| «Fichajes» | `fichar(idAD, tipo, instante, clave)` | Una marca por clave; si la clave existe, devuelve la guardada con su hora original | COMP-001 | No sella el instante ni genera la clave: los recibe (CON-021) |
| «Fichajes» | `mesEnCurso(idAD)` | Las marcas del mes en curso | COMP-001 (UC-004, escenario 1) | No abre meses anteriores: el alcance del empleado es el mes en curso |
| «Fichajes» | `corregir(idAD, marca, valor, motivo)` | Marca corregida **y** su registro de corrección, o ninguna de las dos | COMP-001 (solo nivel «RRHH») | No admite motivo vacío y no escribe rastro fuera de la transacción |
| «Fichajes» | `exportarMes(anio, mes)` | Flujo CSV de un mes natural en hora local | COMP-001 (solo nivel «RRHH») | No filtra por empleado: el informe es de todos |
| «Directorio» | `buscar(criterio)` | Fichas proyectadas de AD más la categoría, con los huecos vacíos | COMP-001 | No devuelve lista vacía cuando AD no responde |
| «Directorio» | `asignarCategoria(idAD, categoria)` | El par guardado y su registro de acción, en una transacción | COMP-001 (solo nivel «RRHH») | No escribe en AD y no toca ningún otro campo (CON-013) |
| «Noticias» | `publicadas(categoria?)` | Las publicadas y no despublicadas, lo más nuevo primero | COMP-001 | No pagina ni archiva: el alcance no declara archivo |
| «Noticias» | `destacada()` | La que lleva la bandera, o nulo | COMP-001 | No elige por ningún criterio: si nadie la marcó, no hay (SS-F-12) |
| «Noticias» | `publicar(...)` / `editar(...)` / `despublicar(id)` | El cambio **y** su registro de acción en la misma transacción | COMP-001 (solo nivel «RRHH») | No borra: despublicar cambia estado (FR-007); no promociona la siguiente |
| «Auditoria» | `registrarAccion(actor, instante, accion, elemento)` | Un registro con autor, instante, acción y elemento | COMP-003, COMP-005 | No lleva valor anterior ni motivo |
| «Auditoria» | `registrarCorreccionDeFichaje(actor, instante, marca, valorAnterior, motivo)` | Un registro con los seis campos que NFR-003 exige a este grupo | COMP-004 | No lleva acciones de noticias: es el otro tipo |
| «Persistencia» | `unidadDeTrabajo()` | Una transacción explícita sobre un solo esquema | Los cinco subsistemas anteriores | No expone un contexto compartido entre peticiones |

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

### Nodos y qué se despliega en cada uno

| Nodo | Quién lo opera | Qué se despliega en él desde este proyecto | Qué NO se despliega desde este proyecto |
|---|---|---|---|
| Puestos de trabajo (3 oficinas) | El empleado y RRHH, en Chrome y Edge actuales | Nada instalado: la aplicación es web | Ninguna app instalable, ningún service worker (SS-D-09) |
| Servidor de aplicaciones, Windows Server | Equipo de Infraestructura (CON-017) | El artefacto de COMP-001 a COMP-006 sobre .NET 10 | Nada de Keycloak ni de AD |
| Servidor de base de datos | Equipo de Infraestructura | El esquema de PostgreSQL 18 | Ninguna herramienta de backup: es de Infraestructura (CON-020) |
| Servidor de identidad | Equipo de Infraestructura | **Nada.** El cliente OIDC ya está registrado y sus credenciales obran en el equipo (STK-003) | Ningún realm, ningún cliente, ningún hosting (CON-004) |
| Controladores de dominio | Equipo de Infraestructura | **Nada** | Ninguna escritura ni extensión de esquema (CON-013) |
| Proveedor SCM alojado | El equipo de desarrollo | Build y pruebas en la CI | Datos ni credenciales de producción; ningún despliegue (CON-008) |

**Una vista de despliegue que pusiera Keycloak en un nodo en la nube contradiría CON-005.** Este diagrama lo sitúa expresamente dentro del parque interno, junto a AD, porque es el proveedor de identidad interno de la empresa y el login no puede depender de una línea a internet que el alcance no menciona.

### Prerrequisitos del despliegue, quién los cumple y con qué decisión

| Prerrequisito | Decisión que lo fija | Quién lo cumple | Qué obliga al portal |
|---|---|---|---|
| Tráfico del portal protegido en tránsito | HTTPS con certificado de servidor de la CA corporativa — decidido por el stakeholder y registrado en SS-F-07 | Infraestructura: emisión, renovación y despliegue del certificado (CON-017) | Ninguna: el portal no gestiona el certificado, igual que no opera el parque |
| Nombre de host del portal resoluble en la red interna | Se deriva de la misma decisión y del acceso solo interno (CON-010) | Infraestructura, al desplegar | El `redirect_uri` del cliente OIDC se registra contra ese nombre: es un valor de configuración, nunca de código (CON-014) |
| Cliente OIDC y conexión LDAP del entorno real | CON-004 y CON-006 lo dejan fuera del proyecto; CON-014 obliga a construir contra sustitutos | Infraestructura pone los valores reales en el despliegue; el equipo recibe el feedback de la validación humana antes de que cierre Elaboration (CON-015) | Nada contractual hoy: mientras tanto el equipo construye y prueba contra su emisor OIDC de prueba y su directorio de prueba |

**Lo que esta vista no decide.** No fija el algoritmo de TLS, ni la longitud de clave, ni la política de renovación del certificado: son del parque que opera Infraestructura y ninguna restricción declarada los menciona. Tampoco convierte el certificado en un riesgo del proyecto (CON-016).

### Nodos y qué despliega cada uno

| Nodo | Quién lo opera | Qué despliega este proyecto | Qué NO despliega este proyecto |
|---|---|---|---|
| Puestos de trabajo (3 oficinas) | El empleado y RRHH, en Chrome y Edge actuales | Nada instalado: la aplicación es web | Ninguna app instalable, ningún service worker (SS-D-09) |
| Servidor de aplicaciones, Windows Server | Equipo de Infraestructura (CON-017) | Un proceso con el artefacto publicado: `Portal.Web` y los seis módulos con sus dependencias, sobre el runtime .NET 10 | Nada de Keycloak ni de AD |
| Servidor de base de datos | Equipo de Infraestructura | El esquema de PostgreSQL 18 y sus migraciones | Ninguna herramienta de backup: es de Infraestructura (CON-020) |
| Servidor de identidad | Equipo de Infraestructura | **Nada.** El cliente OIDC ya está registrado y sus credenciales obran en el equipo (STK-003) | Ningún realm, ningún cliente, ningún hosting (CON-004) |
| Controladores de dominio | Equipo de Infraestructura | **Nada** | Ninguna escritura ni extensión de esquema (CON-013) |
| Proveedor SCM alojado | El equipo de desarrollo | Build y pruebas en la CI | Datos ni credenciales de producción; ningún despliegue (CON-008) |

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

## Implementation View
En Inception esta vista era una tabla de subsistema a área y una lista de cuatro reglas. En Elaboration es un diagrama de módulos, porque es lo que el Integrator levanta al montar el build y lo que el Implementer tiene delante al crear un fichero.

```plantuml
@startuml
title Vista de implementacion — mapa de modulos, direccion de las dependencias y las cinco reglas que una revision de codigo comprueba

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Portal.sln — una solucion, un despliegue, un proceso (ADR-001)" {

  package "Portal.Web  «COMP-001»" as WEBB {
  }

  package "Portal.Contracts  «las cinco interfaces, ninguna implementacion»" as CONT {
  }

  package "Portal.Identity  «COMP-002»" as IDENT {
  }

  package "Portal.Directory  «COMP-003»" as DIR {
  }

  package "Portal.Clockings  «COMP-004»" as FIC {
  }

  package "Portal.News  «COMP-005»" as NOT {
  }

  package "Portal.Audit  «COMP-006»" as AUD {
  }

  package "Portal.Persistence  «frontera de persistencia comun»" as PER {
  }
}

package "Portal.Tests  «xUnit, corre en la CI (CON-008)»" as TEST {
}

WEBB ..> CONT
IDENT ..> CONT
DIR ..> CONT
FIC ..> CONT
NOT ..> CONT
AUD ..> CONT

IDENT ..> PER
DIR ..> PER
FIC ..> PER
NOT ..> PER
AUD ..> PER

TEST ..> WEBB
TEST ..> IDENT
TEST ..> DIR
TEST ..> FIC
TEST ..> NOT
TEST ..> AUD

note right of CONT
  Portal.Contracts no depende de nada.
  Es lo que permite que la regla 5 de la
  vista logica —ninguna dependencia entre
  clases concretas de dos subsistemas— sea
  comprobable por el compilador y no por
  revision manual.
end note

note bottom of WEBB
  La unica capa que conoce Razor, el diseno
  a medida y el script de reintento. Ningun
  modulo de dominio la importa: es la regla 1.
end note

note bottom of PER
  El unico modulo que abre una conexion y
  declara el contexto de datos. Es la regla 4.
  Ningun modulo de dominio lleva su propia
  cadena de conexion.
end note

note right of DIR
  El unico modulo que nombra un atributo de AD
  y el unico que referencia el paquete LDAP.
  Es la regla 3, y el unico sitio donde una
  divergencia de R004 se corrige.
end note

note right of IDENT
  El unico modulo que referencia el paquete OIDC
  y lee un claim del token. Es la regla 2.
end note

note bottom of TEST
  Un proyecto de prueba por subsistema: un cambio
  en COMP-004 no obliga a recompilar la prueba de
  COMP-005 para saber si rompio algo.
end note
@enduml
```

### Módulo, subsistema y la regla que lo ata

| Módulo | Subsistema | Depende de | No puede depender de | Regla que lo hace compilable |
|---|---|---|---|---|
| `Portal.Contracts` | Las cinco interfaces | Nada | Todo lo demás | Es la hoja del grafo: un contrato que dependiera de una implementación dejaría de ser un contrato |
| `Portal.Web` | COMP-001 | `Portal.Contracts` | La base, Keycloak, AD, cualquier módulo de dominio | Regla 1: el compilador rechaza la referencia inversa |
| `Portal.Identity` | COMP-002 | `Portal.Contracts`, `Portal.Persistence` | Cualquier otro subsistema de dominio, `Portal.Web` | Regla 2: solo este módulo referencia el paquete OIDC |
| `Portal.Directory` | COMP-003 | `Portal.Contracts`, `Portal.Persistence` | COMP-001 | Regla 3: solo este módulo referencia el paquete LDAP y nombra un atributo de AD |
| `Portal.Clockings` | COMP-004 | `Portal.Contracts`, `Portal.Persistence` | COMP-001, COMP-003, COMP-005 | Encapsula CON-021 y CON-022: nadie más sabe qué es un fichaje abierto |
| `Portal.News` | COMP-005 | `Portal.Contracts`, `Portal.Persistence` | COMP-001, COMP-003, COMP-004 | Encapsula el ciclo editorial y la bandera de destacado |
| `Portal.Audit` | COMP-006 | `Portal.Contracts`, `Portal.Persistence` | Todo módulo de dominio | Regla 4: si dependiera de un dominio, cada uno se auditaría a su manera |
| `Portal.Persistence` | La frontera de persistencia | `Portal.Contracts` | `Portal.Web`, cualquier módulo de dominio | Regla 4: el único que abre una conexión |
| `Portal.Tests` | Pruebas | Todos los módulos | Nada productivo depende de él | Un proyecto de prueba por subsistema |

**Cinco reglas que una revisión de código comprueba sin leer el diseño.** (1) Ningún fichero de `Portal.Web` es importado por un módulo de dominio — y el grafo de proyecto lo impide. (2) Solo `Portal.Identity` referencia un claim del token. (3) Solo `Portal.Directory` nombra un atributo de AD. (4) Solo `Portal.Persistence` abre una conexión. (5) Ningún módulo referencia una clase concreta de otro: solo `Portal.Contracts`.

**Lo que esta vista no fija, y a quién pertenece.** El fichero de solución concreto, los flujos de CI y la disposición de los ficheros dentro de cada módulo los fija el Integrator al levantar el entorno de build. Esta vista fija el número de módulos, su correspondencia uno a uno con los subsistemas y la dirección de las dependencias — que es la parte que condiciona el diseño y que ningún rol posterior puede cambiar sin reabrir la arquitectura.

**Un módulo por subsistema y no una carpeta por subsistema.** La diferencia es que el compilador impone la frontera. Una carpeta se puede cruzar con un `using`; un módulo sin referencia de proyecto, no. Con seis subsistemas y cuatro reglas de dependencia, esa diferencia es la que decide si las reglas se sostienen en el mes seis o solo en la primera revisión.

### Guías de diseño

Las reglas que el Designer y el Implementer aplican sin volver a preguntar, cada una anclada en su decisión. Una guía sin origen es una preferencia, y una preferencia se abandona en la primera prisa.

#### Dónde vive cada cosa

| Si el código trata de… | Vive en | No vive en | Origen |
|---|---|---|---|
| Una hora y su conversión a Europe/Madrid | COMP-004, en un solo punto de conversión | Ninguna página; ninguna otra parte del dominio | CON-021, R007 |
| Un nombre de atributo de AD | COMP-003, leído de configuración | Ningún otro módulo, y nunca un literal en código | CON-012, CON-014, R004 |
| Un claim del token | COMP-002 | Ningún otro módulo | CON-004, R004 |
| Una regla de permiso | COMP-002, más una comprobación en el subsistema que ejecuta la operación | Solo en la página | SS-F-02 |
| Una escritura de auditoría | El subsistema de dominio, dentro de su transacción | La capa visual, y nunca en su propia transacción | ADR-004, SS-R-08 |
| Un cálculo de qué botón de fichaje mostrar | La página, al renderizar | El script de cliente | SS-U-06 |
| La clave de idempotencia y el instante sellado | La página, al pulsar | El servidor, que los recibe y no los recalcula | CON-021, ADR-003 |

#### Instantes y zonas horarias

1. **Todo instante se persiste como `timestamptz` y se transporta como tipo de instante.** Un `string` con formato de fecha es el defecto que reintroduce la ambigüedad de octubre después de haberla resuelto en el esquema.
2. **La conversión a Europe/Madrid ocurre en exactamente dos sitios:** al renderizar para el actor y al escribir el CSV. Un tercer sitio es un defecto, porque la conversión repetida se diverge en cuanto una cambia de formato.
3. **El instante de un fichaje es el que envía el cliente y no se corrige al recibirlo.** Si el servidor lo reescribe «para arreglarlo», rompe CON-021 y el rastro registra algo que no ocurrió.
4. **La ventana de un mes natural se calcula en Europe/Madrid y sus bordes son 00:00:00.000000 y 23:59:59.999999 del día.** Un borde calculado en UTC pierde o duplica marcas en la última hora del mes.

#### Escritura, transacción y auditoría

1. **La transacción la abre el subsistema de dominio.** El rastro se escribe dentro de ella; nunca abre la suya y nunca la abre la página.
2. **El tipo de auditoría lo elige la acción, no el programador.** Corrección de fichaje usa `RegistroDeCorreccionDeFichaje`; las otras cuatro usan `RegistroDeAccion`. Una llamada con un campo opcional relleno a mano es el molde único que ADR-004 evita.
3. **Un rechazo no deja rastro.** Si la validación falla, no ocurrió el acto que NFR-003 audita: no se escribe registro de un intento.
4. **Despublicar cambia `publicada` a `false`; nunca ejecuta un `DELETE`.** El portal no tiene ninguna operación de borrado de una noticia ni de un registro de auditoría.
5. **El conflicto de la clave de idempotencia es una respuesta correcta, no un error.** Se devuelve la marca existente con su hora original y con el mismo código de resultado que un reintento exitoso.

#### Consulta del directorio

1. **La consulta LDAP lleva el filtro; no se trae el directorio y se filtra en memoria.** Con 200 empleados el resultado sería el mismo y el defecto quedaría oculto hasta una oficina más grande.
2. **Un atributo ausente se devuelve ausente.** Ni un valor por defecto, ni una cadena vacía con un guion, ni la omisión de la entrada: la ausencia llega hasta la capa visual, que es donde el diseño a medida la pinta.
3. **Una AD que no responde produce un error explícito, nunca una lista vacía.** Una lista vacía es una afirmación sobre la plantilla y el portal no está en condiciones de hacerla.
4. **La categoría del trabajador se une a la proyección en COMP-003**, no en la página: es el único dato de una persona que el portal posee y su lectura no se reparte.

#### Capa visual

1. **Una página no habla con la base, no lee claims y no nombra un atributo de AD.** Habla con su *page model*, y el *page model* con la interfaz del subsistema.
2. **El estado que decide un botón o un banner lo sirve el servidor al renderizar.** El script de la página gestiona la cola de reintento y nada más: si el script pudiera contradecir al servidor, el actor vería dos verdades.
3. **Los cuatro estados vacíos tienen texto y acción propios.** Red caída ofrece reintentar; ausencia real ofrece cambiar el criterio. Fusionarlos hace fallar AC-003 por una razón que no está en la pantalla (SS-U-13).
4. **El texto del diseño a medida se implementa salvo cuando afirma un comportamiento que la regla no tiene**, y entonces prevalece la regla (SS-U-14). El diseño manda sobre forma, color, orden y rótulo.

#### Configuración y secretos

1. **Los siete valores de la vista de despliegue se leen de configuración y ninguno se versiona con valor real.** Un literal en código es el defecto que hace fallar CON-014 en el despliegue, cuando ya nadie lo busca.
2. **El arranque falla de forma explícita si falta un valor de configuración obligatorio.** Un valor ausente que se sustituye por un valor por defecto produce un portal que arranca contra el sistema equivocado.

#### Prueba

1. **Un proyecto de prueba por subsistema**, y la prueba de un subsistema no necesita arrancar la capa visual.
2. **El directorio de prueba trae entradas con puesto y extensión vacíos desde la primera ejecución** (CON-014, SS-S-06): es cómo R001 aparece del lado del equipo antes de aparecer con datos reales.
3. **Las cuatro propiedades de AC-005 se prueban por separado** (SS-R-09) y una marca duplicada o una hora de reconexión no se detectan leyendo el código.
4. **La noche del cambio de hora de octubre tiene su propio caso**, con dos marcas en la hora repetida y el CSV resultante comprobado (R007).

**Lo que estas guías no son.** No son un manual de estilo de C#: el formato, el nombrado de símbolos y la organización de ficheros los fija el equipo con las herramientas del lenguaje, y ninguna restricción declarada los menciona. Lo que aquí está son las decisiones que, si un fichero las ignora, rompen un requisito declarado — y por eso cada una cita el suyo.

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
| Seguridad (SS-F-02, SS-F-04) | Un empleado construye la petición de corrección de un fichaje | El nivel de permiso se comprueba en la página y en el dominio; el acceso solo existe desde la red interna | COMP-001, COMP-002, COMP-004 |
| Un solo banner (FR-008, SS-U-09) | Dos administradores marcan dos noticias como destacadas a la vez | Índice único parcial sobre la bandera; la segunda transacción retira la anterior antes de marcar | COMP-005, ADR-006, vista de datos |
| Sin promoción automática (SS-F-12) | RRHH despublica la única noticia destacada | El banner desaparece con ella y ninguna otra ocupa su lugar: no hay columna de caducidad, ni contador de lecturas, ni regla de orden | COMP-005, ADR-006, vista de datos |
| Mantenibilidad de la integración (R004) | El AD real usa un nombre de atributo distinto del sustituto | Un único módulo conoce los nombres de atributo y los lee de configuración | COMP-003, COMP-002, vista de despliegue |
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

| Riesgo | Qué lo retira | Dónde, verificable |
|---|---|---|
| R006 — un molde único de auditoría iguala los dos grupos de campos | Dos entidades distintas en la vista de datos y dos operaciones distintas en la interfaz «Auditoria»; una sola operación con campos opcionales no compila contra el rastro correcto | Vista de datos, `RegistroDeAccion` y `RegistroDeCorreccionDeFichaje`; interfaz «Auditoria» de la vista lógica |
| R007 — la hora local repetida de octubre deja una marca ambigua | El instante se persiste como `timestamptz` y se rinde en Europe/Madrid solo al mostrar y al escribir el CSV | Vista de datos, `MarcaDeFichaje.instantePulsacion`; mecanismo «Instante sin ambigüedad» |

**Los dos se retiran por decisión estructural, no por prueba empírica, y por eso no disparan el Architectural Proof-of-Concept.** Una entidad de dos columnas y un tipo de dato son propiedades que se leen en el esquema y se comprueban en revisión; ninguna necesita un prototipo ejecutable para saber si está en pie. Los dos siguen siendo del Designer en la etapa de Design Model —es él quien escribe el modelo y las migraciones—, y esta arquitectura es la que le fija lo que no puede cambiar.

### Los riesgos que esta iteración NO retira, y quién los sigue

| Riesgo | Por qué la arquitectura no lo retira | Quién lo trata, y con qué |
|---|---|---|
| R001 — atributos LDAP incompletos en las 3 oficinas | La arquitectura solo garantiza que el hueco se muestre vacío y que la entrada no se oculte (SS-U-08); la cobertura real de AD no la controla el equipo | El Implementer, contra el directorio de prueba con puesto y extensión vacíos desde la primera ejecución (CON-014, SS-S-06) |
| R002 — adopción del fichaje digital | La arquitectura no gobierna la conducta de 200 personas | El Test Manager, con el escenario de primer uso sin instrucción (SS-U-10); la comunicación es de STK-001 |
| R003 — cola del gate humano de validación | Es el reloj de una validación humana antes de que cierre Elaboration | El Project Manager, con el techo de 14 días del Risk List; la contingencia es otra iteración |
| R004 — divergencia entre el sustituto y el AD real | La arquitectura reduce el coste de la divergencia a un cambio de configuración en un solo módulo; no puede impedir que exista | El Implementer, con los siete valores de configuración de la vista de despliegue; la validación de CON-015 lo detecta |
| R005 — reloj de puesto desviado | El instante se sella en el clic y el reintento lo conserva; el desvío es del puesto | El Test Manager, con el escenario de reloj desviado; la contingencia es UC-009 con su rastro |
| R008 — controles del diseño sin FR declarado | La arquitectura garantiza que un control del diseño no obligue a un subsistema de dominio a depender de la capa visual; qué control trae el diseño lo dice el fichero | El User Interface Designer, que ya registró el cuarto control del directorio en el Use-Case Model |

