## Document Control
- **Phase:** Elaboration
- **Status:** Basado para Elaboration iteración 1 — los diez casos de uso están especificados con su flujo principal y sus flujos alternativos
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Detalle de esta iteración:** los diez casos de uso están especificados. UC-001, UC-003, UC-004 y UC-009 se especificaron en Inception por ser los arquitectónicamente significativos y el primero con dos escenarios; UC-002, UC-005, UC-006, UC-007, UC-008 y UC-010 quedan especificados aquí, cada uno con su diagrama de actividad. Ningún caso de uso entra ni sale del modelo en esta iteración y ninguna arista de traza se registra ni se retira: las diez filas de la tabla de trazabilidad son las de Inception.
- **Criterio de significación arquitectónica:** cada caso de uso se anota con las restricciones declaradas que lo acotan. La arquitectura se compone desde esas restricciones, no desde una puntuación de volatilidad. La anotación de volatilidad de la sección Use-Case Survey informa de lo que el Designer debe mantener separable; no decide qué es arquitectónicamente significativo.
- **Cobertura declarada:** los 12 requisitos declarados (FR-001 a FR-012) se refinan en los 10 casos de uso de este modelo; la tabla de trazabilidad registra cada arista.
- **Contraste con la arquitectura:** las cuatro aristas `Realizes` de COMP-004 se contrastaron caso por caso contra el contrato vigente del componente —una única inserción por pulsación, sin registro de auditoría, y rastro solo en la corrección o inserción de RRHH, en la misma transacción—. El contraste está en Use-Case Specifications › Confirmación de las cuatro aristas `Realizes` de COMP-004, y la regla que lo sostiene es SS-F-08.
- **Mecanismos transversales:** autenticación OIDC y los dos niveles de permiso son restricciones de la Supplementary Specification, no casos de uso.
## Use-Case Diagram
```plantuml
@startuml
title Portal del Empleado — frontera del sistema, actores y casos de uso

left to right direction
skinparam shadowing false
skinparam packageStyle rectangle

actor "Empleado\n(STK-004)" as EMP
actor "Administrador de RRHH\n(STK-001)" as RRHH
actor "Active Directory\n«sistema externo»" as AD
actor "Keycloak\n«sistema externo»" as KC

rectangle "Portal del Empleado — Cuba Corp\n200 empleados · 3 oficinas · red interna" {
  usecase "UC-001 (UC01)\nFichar Entrada/Salida" as UC001
  usecase "UC-002 (UC02)\nLeer Noticias" as UC002
  usecase "UC-003 (UC03)\nBuscar Compañeros\nen el Directorio" as UC003
  usecase "UC-004\nConsultar Fichajes" as UC004
  usecase "UC-005\nPublicar Noticia" as UC005
  usecase "UC-006\nEditar Noticia\ny su Destacado" as UC006
  usecase "UC-007\nDespublicar Noticia" as UC007
  usecase "UC-008\nExportar Informe Mensual\nde Fichajes en CSV" as UC008
  usecase "UC-009\nCorregir o Insertar\nun Fichaje" as UC009
  usecase "UC-010\nAsignar la Categoría\nde un Trabajador" as UC010
}

EMP --> UC001
EMP --> UC002
EMP --> UC003
EMP --> UC004
RRHH --> UC004
RRHH --> UC005
RRHH --> UC006
RRHH --> UC007
RRHH --> UC008
RRHH --> UC009
RRHH --> UC010

UC003 --> AD : atributos del empleado,\nbajo demanda (CON-006)
UC001 --> KC : OIDC (CON-004)

note bottom of UC001
  UC-001 incluye FR-011: reintento de la pulsación
  desde el navegador hasta 5 minutos, con marca de
  tiempo del cliente (CON-021) y clave de idempotencia.
end note

note bottom of UC010
  UC-010 se ejecuta sobre la misma pantalla del
  directorio de UC-003: los dos casos de uso comparten
  pantalla, y solo el nivel «RRHH» escribe en ella
  (FR-010, CON-013, CON-019).
end note

note bottom of KC
  La autenticación (CON-004, CON-005) y los dos niveles de
  permiso derivados de grupos de AD son restricciones
  transversales de la Supplementary Specification,
  no casos de uso.
end note

note bottom of AD
  AD es el sistema de registro de los atributos del empleado
  (CON-006). El portal no escribe en AD ni copia el dato a su
  base (CON-012, CON-013). UC-010 es la única escritura sobre
  una persona, y escribe en la base del portal, no en AD.
end note
@enduml
```

## Actors
| Actor | Tipo | Quién es | Casos de uso que inicia | De dónde sale su identidad y su permiso |
|---|---|---|---|---|
| Empleado | Humano, primario | Los 200 empleados de Cuba Corp en sus 3 oficinas (STK-004) | UC-001, UC-002, UC-003, UC-004 | Keycloak: sesión OIDC con las credenciales corporativas de AD. Nivel de permiso «empleado», derivado del grupo de AD |
| Administrador de RRHH | Humano, primario | Dirección de RRHH (STK-001). Es el actor que AC-002 nombra | UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010 | Keycloak: sesión OIDC. Nivel de permiso «RRHH», derivado del grupo de AD. Es el segundo y último nivel de permiso del portal |
| Keycloak | Sistema externo | Proveedor de identidad interno de la empresa, dentro de la red corporativa (CON-005), operado por Infraestructura | Ninguno — es actor de soporte de los diez casos de uso vía `<<include>>` de la restricción de autenticación | No aplica |
| Active Directory | Sistema externo | Sistema de registro de los atributos del empleado (CON-006), operado por Infraestructura | Ninguno — es actor de soporte de UC-003 vía lectura LDAP | No aplica |

**Actores buscados y descartados, con su motivo.** No existe actor de disparo temporal: la exportación del informe mensual (UC-008) la pide RRHH bajo demanda y nada en el alcance declara un envío programado. No existe actor de dispositivo: el fichaje biométrico está excluido y el único dispositivo es el navegador corporativo (CON-011). No existe actor administrador de sistema con casos de uso propios: la operación del portal es de Infraestructura y no del portal (CON-017). No existe actor «sistema de nóminas»: la integración está excluida del alcance.

**Dos niveles de permiso, y solo dos.** El nivel «RRHH» es lo único que distingue a los dos actores humanos. La categoría del trabajador no es un permiso: es un atributo que RRHH escribe y todo el mundo lee (FR-010), y ninguna regla del portal la lee para decidir algo.

**Una pantalla compartida por dos casos de uso, y ningún caso de uso por actor.** El diseño a medida sitúa la asignación de la categoría del trabajador (UC-010) sobre la misma pantalla del directorio (UC-003) y, en esa pantalla, `docs/inputs/employee-portal-design.html` declara que la categoría es el único campo que el portal posee y que RRHH lo asigna o lo borra desde ahí (CON-019). Eso no convierte la pantalla en un caso de uso propio por actor: un empleado busca en UC-003 y solo el nivel «RRHH» alcanza UC-010. De la misma forma, UC-004 tiene un solo caso de uso con dos escenarios —el empleado ve su mes en curso, RRHH ve el de cualquiera— y no dos casos de uso separados.

## Use-Case Survey
Los diez casos de uso realizan los doce requisitos declarados. La columna «Origen» copia el identificador del requisito del que cada uno deriva. La prioridad es MoSCoW. Lo que acota cada caso de uso son las restricciones declaradas que se citan en la última columna: el arquitecto compone desde ellas, no desde una puntuación de volatilidad.

**La columna «Volatilidad» no decide la arquitectura; informa al Designer.** Responde a dos preguntas: ¿cambiaría este caso de uso para el mismo cliente con el tiempo?, ¿difiere hoy entre clientes? Un caso de uso `High` obliga a que su comportamiento quede encapsulado en un componente propio, de modo que el cambio no se propague. Ninguno de los diez es `High`, y la razón es que el alcance declarado fija la regla de negocio de cada uno con su identificador; lo que sí es volátil es el conjunto de valores y criterios de presentación, y por eso se marca en la columna.

| ID | Caso de uso | Actor primario | Origen | Disparador | Resultado observable | Precondición | Prioridad | Volatilidad | Restricciones declaradas |
|---|---|---|---|---|---|---|---|---|---|
| UC-001 (UC01) | Fichar Entrada/Salida | Empleado | FR-001, FR-011 | El empleado pulsa el botón de fichar en su página principal | Queda registrada una marca de entrada o salida con la hora en que el empleado pulsó el botón, y el empleado la ve confirmada | Sesión OIDC válida; el navegador alcanza el portal | Must | Low — la regla que fija el sello y el techo del reintento es declarada | CON-021, CON-022, CON-002, CON-004 |
| UC-002 (UC02) | Leer Noticias | Empleado | FR-004, FR-012 | El empleado abre la página principal o filtra por categoría | El empleado ve las noticias ordenadas por fecha, la destacada en el banner y las de la categoría que eligió | Sesión OIDC válida | Must | Medium — el catálogo de categorías es un dato de presentación que RRHH podría ampliar | CON-004, CON-019 |
| UC-003 (UC03) | Buscar Compañeros en el Directorio | Empleado | FR-009, FR-012 | El empleado introduce un nombre, un departamento, una oficina o una categoría | El empleado ve las entradas de sus compañeros con teléfono y email, y localiza el dato que buscaba | Sesión OIDC válida; el portal alcanza AD | Must | High — los criterios de búsqueda y los atributos proyectados dependen de lo que AD tenga relleno en cada oficina, y difieren hoy entre ellas | CON-006, CON-012, CON-013, CON-019 |
| UC-004 | Consultar Fichajes | Empleado, Administrador de RRHH | FR-001 | El actor abre el histórico de fichajes | El empleado ve sus fichajes del mes en curso; RRHH ve los que pide de cualquier empleado | Sesión OIDC válida | Must | Low | CON-021, CON-004 |
| UC-005 | Publicar Noticia | Administrador de RRHH | FR-005, FR-008 | RRHH envía el formulario de una noticia nueva | La noticia queda publicada, visible para los empleados y con su rastro de autoría y marca de tiempo | Nivel de permiso «RRHH» | Must | Medium — el catálogo de categorías y el conjunto de campos del formulario los fija el diseño a medida, no la regla de publicación | NFR-003, CON-019 |
| UC-006 | Editar Noticia y su Destacado | Administrador de RRHH | FR-006, FR-008 | RRHH abre una noticia publicada y cambia algo | La noticia queda con el contenido nuevo y la edición queda auditada con autor y marca de tiempo | Nivel de permiso «RRHH»; la noticia existe y está publicada | Must | Low — la regla de que cada edición conserva su propio rastro es declarada | NFR-003, CON-019 |
| UC-007 | Despublicar Noticia | Administrador de RRHH | FR-007 | RRHH indica que una noticia deja de mostrarse | La noticia desaparece de la vista del empleado y el registro se conserva con su rastro | Nivel de permiso «RRHH»; la noticia está publicada | Must | Low — despublicar oculta y nunca borra, y el registro se conserva | NFR-003, CON-018 |
| UC-008 | Exportar Informe Mensual de Fichajes en CSV | Administrador de RRHH | FR-002 | RRHH pide el informe de un mes natural | RRHH descarga un CSV que cubre de las 00:00 del primer día a las 23:59:59 del último, en hora local de Europe/Madrid | Nivel de permiso «RRHH» | Must | Medium — las columnas del fichero no las fija ningún requisito declarado, y quien lo consuma puede pedirlas distintas | CON-021, CON-018 |
| UC-009 | Corregir o Insertar un Fichaje | Administrador de RRHH | FR-003 | RRHH decide corregir una marca o insertar la que falta | El fichaje queda corregido o insertado, con autor, marca de tiempo del acto, valor anterior y motivo | Nivel de permiso «RRHH»; un empleado no puede alcanzarlo | Must | Low — la forma del rastro la fija NFR-003 | NFR-003, CON-022 |
| UC-010 | Asignar la Categoría de un Trabajador | Administrador de RRHH | FR-010 | RRHH elige una categoría, o la deja vacía, en la pantalla del directorio | La categoría queda guardada contra el identificador de AD de esa persona, con su rastro de autoría y marca de tiempo | Nivel de permiso «RRHH»; el empleado existe en AD y su id de AD se ha resuelto | Must | High — los cuatro valores del catálogo y la posibilidad de dejarlo vacío los fija el diseño a medida, y es el único dato de una persona que el portal posee | CON-012, CON-013, CON-019, NFR-003 |

**Casos de uso arquitectónicamente significativos.** UC-001 obliga a decidir dónde se sella la marca y cómo se rechaza un duplicado (CON-021, FR-011, AC-005). UC-003 obliga a decidir cómo se proyecta un dato que no se copia y qué se muestra cuando falta (CON-012, R001). UC-009 obliga a decidir la forma del rastro de auditoría que NFR-003 exige. Los tres están especificados en Use-Case Specifications, junto con los otros siete.

**Volatilidad `High` en dos casos de uso, y los dos por la misma razón.** UC-003 y UC-010 son `High` porque lo que varía no es la regla sino el conjunto de valores: los atributos que AD tiene rellenos en cada oficina, y los cuatro valores del catálogo de categorías que fija el diseño a medida. El Architect encapsula ambos en componentes propios —COMP-003 para el directorio y la categoría— y el Designer mantiene el catálogo de categorías en un único punto de definición. Ningún caso de uso es `High` por su regla de negocio: las cinco reglas que gobiernan el comportamiento están declaradas como restricción con identificador. Los tres `Medium` —UC-002, UC-005 y UC-008— dependen del mismo catálogo de categorías o de la forma de presentación, y se encapsulan donde ya están.

**Mecanismos transversales, no casos de uso.** La autenticación OIDC (CON-004, CON-005) y los dos niveles de permiso derivados de grupos de AD se declaran como restricciones en la Supplementary Specification y se incluyen desde cada caso de uso. FR-011 (reintento del fichaje) y FR-012 (aviso de sin conexión) no son casos de uso propios: el primero es comportamiento de UC-001 y el segundo de UC-002 y UC-003.

**Sin caso de uso de arranque, consulta de estado ni carga inicial.** Nada del alcance declara una operación administrativa de siembra, un panel de estado del sistema ni una pantalla de bienvenida con casos de uso propios. El portal arranca vacío y registra desde el arranque en adelante (CON-018); no hay nada que cargar ni que diagnosticar desde la interfaz.

**El directorio y las noticias se leen igual para los dos actores.** Solo el nivel «RRHH» alcanza UC-005, UC-006, UC-007, UC-008, UC-009 y UC-010. Sobre UC-002 y UC-003 no hay ninguna diferencia de comportamiento entre empleado y RRHH: ambos leen, ninguno escribe en esas dos desde su rol de lectura.

**El cuarto criterio del directorio.** FR-009 nombra tres criterios de búsqueda —nombre, departamento y oficina— y el diseño a medida añade un cuarto control, el filtro por categoría del trabajador (CON-019). No es una capacidad nueva: filtra sobre un campo que el propio portal posee (FR-010) en lugar de proyectar de AD, y no añade actor ni resultado observable. Se implementa porque el diseño es obligatorio, y el Tester lo cubre además de los tres criterios que FR-009 enumera. Queda escrito aquí para que el cuarto control llegue al código con su origen a la vista y no como una decisión tomada en la pantalla.
## Use-Case Specifications
### UC-001 (UC01) — Fichar Entrada/Salida

| Campo | Valor |
|---|---|
| Actor primario | Empleado |
| Actores de soporte | Keycloak (autenticación), reloj del cliente (sello de la marca) |
| Origen | FR-001, FR-011 |
| Disparador | El empleado pulsa el botón de fichar en su página principal |
| Precondición | El empleado tiene sesión OIDC válida contra Keycloak y el navegador alcanza el portal |
| Postcondición | Existe exactamente una marca de fichaje del empleado para ese acto, con el tipo (entrada o salida) y la hora en que pulsó el botón. La marca no se duplica aunque la pulsación se reenvíe |
| Restricciones declaradas | CON-021, CON-022, CON-002, CON-004 |

**Flujo principal**

1. El portal determina el estado del día a partir del último fichaje sin salida del empleado (UC-004) y muestra «Fichar Entrada» o «Fichar Salida» en consecuencia.
2. El empleado pulsa el botón.
3. La página sella la hora del cliente y guarda la pulsación en `localStorage` con su clave de idempotencia.
4. El portal registra la marca con la hora sellada en el cliente, no con la hora de recepción (CON-021).
5. El portal muestra la confirmación con la hora registrada y el empleado puede abrir su histórico del mes en curso (UC-004).

**Flujos alternativos**

| # | Condición | Curso |
|---|---|---|
| A1 | El POST no llega al servidor: la red corporativa está caída | La pulsación permanece en la cola del navegador y el POST se reintenta con la misma clave de idempotencia durante un máximo de 5 minutos. Si la red vuelve, continúa en el paso 4 conservando la hora sellada. Si no vuelve en 5 minutos, el portal deja de reintentar y pide al empleado que comunique el fichaje a RRHH; resolverlo es tarea manual de RRHH (CON-022). |
| A2 | El POST se reenvía y la clave de idempotencia ya está registrada | El portal devuelve la marca ya guardada, sin crear una segunda. Es la respuesta correcta a un reintento, no un error. |
| A3 | El empleado pulsa de nuevo el botón antes de que el primero se resuelva | La segunda pulsación es un acto nuevo y no entra en conflicto con nada: la clave de idempotencia es por pulsación, y el par del mismo empleado no colisiona con el de ningún otro. |
| A4 | La sesión OIDC ha caducado | El portal redirige al login de Keycloak y la pulsación no se envía hasta que la sesión vuelve; el empleado vuelve a pulsar. |

**Reglas de negocio aplicables** — CON-021 (la marca de tiempo es la hora del clic, enviada por el cliente), CON-022 (techo de 5 minutos de reintento).

```plantuml
@startuml
title UC-001 Fichar Entrada/Salida — flujo principal con la rama de corte de red (FR-001, FR-011, CON-021, CON-022)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

|Empleado|
start
:Abre la página principal, ya autenticado\npor Keycloak (CON-004);
|Portal|
:Calcula el estado del día a partir del\núltimo fichaje sin salida (UC-004);
if (¿el último fichaje del día está abierto?) then (sí)
  |Portal|
  :Muestra «Fichar Salida»;
else (no)
  |Portal|
  :Muestra «Fichar Entrada»;
endif
|Empleado|
:Pulsa el botón;
|Portal|
:Sella la hora del cliente y guarda la pulsación\nen localStorage con su clave de idempotencia (CON-021);
:Envía el POST del fichaje;
if (¿el servidor responde?) then (no)
  |Portal|
  :Reintenta el POST con la misma clave\nde idempotencia hasta 5 minutos;
  if (¿la red vuelve dentro de 5 minutos?) then (no)
    |Portal|
    :Deja de reintentar y pide al empleado\nque avise a RRHH (CON-022);
    |Empleado|
    :Comunica el fichaje a RRHH;\nla corrección es manual (UC-009);
    stop
  else (sí)
    |Portal|
    :Reenvía el POST conservando\nla hora sellada en el cliente;
  endif
else (sí)
endif
|Portal|
if (¿la clave de idempotencia ya está registrada?) then (sí)
  |Portal|
  :Devuelve el fichaje ya guardado,\nsin crear una segunda marca;
else (no)
  |Portal|
  :Registra la marca de entrada o salida\ncon la hora del cliente (CON-021);
endif
|Portal|
:Muestra la confirmación con la hora registrada;
|Empleado|
:Consulta su histórico del mes en curso (UC-004);
stop
@enduml
```

### UC-003 (UC03) — Buscar Compañeros en el Directorio

| Campo | Valor |
|---|---|
| Actor primario | Empleado |
| Actores de soporte | Active Directory (lectura LDAP bajo demanda), Keycloak (autenticación) |
| Origen | FR-009, FR-012 |
| Disparador | El empleado introduce un nombre, un departamento, una oficina o una categoría |
| Precondición | El empleado tiene sesión OIDC válida y el portal alcanza AD |
| Postcondición | El empleado ha visto las entradas que coinciden, cada una con nombre, puesto, departamento, oficina, email, extensión y categoría del trabajador. Nada de ese dato se ha copiado a la base del portal |
| Restricciones declaradas | CON-006, CON-012, CON-013, CON-019 |

**Flujo principal**

1. El empleado abre el directorio e introduce un nombre, un departamento o una oficina; o elige una categoría del trabajador en el cuarto control del diseño (CON-019).
2. El portal consulta AD por LDAP bajo demanda (CON-006) y proyecta de allí nombre, puesto, departamento, oficina, email y extensión.
3. El portal une cada entrada con la categoría del trabajador que sí guarda él mismo (UC-010).
4. El portal muestra las entradas con todos sus campos y el empleado localiza el teléfono o el email que buscaba (AC-003).

**Flujos alternativos**

| # | Condición | Curso |
|---|---|---|
| A1 | No hay conexión con el portal | El portal muestra el aviso de «sin conexión» y no copia nada en local: sin caché, sin PWA, sin service worker (FR-012). |
| A2 | AD devuelve entradas con el puesto o la extensión vacíos | El portal muestra la entrada con el campo vacío, sin inventar un valor ni ocultar al compañero. Es el modo en que R001 se manifiesta, y el directorio de prueba lo ejerce desde la primera ejecución (CON-014). |
| A3 | AD no responde | El portal informa de que el directorio no está disponible en este momento y no devuelve una lista vacía como si no hubiera compañeros. |
| A4 | La búsqueda no devuelve coincidencias | El portal lo dice explícitamente, para que el empleado distinga «no existe» de «no encontrado por este criterio». |

**Regla de negocio aplicable** — CON-012: el dato del empleado se lee de AD bajo demanda y nunca se copia a la base del portal; solo se guarda «id de usuario de AD → categoría del trabajador».

**Criterio de búsqueda que añade el diseño, no FR-009.** El diseño a medida incluye, junto al nombre, el departamento y la oficina, un filtro por categoría del trabajador (CON-019). No es una capacidad nueva: filtra sobre un campo que el propio portal posee (FR-010) en lugar de proyectar de AD, y no añade actor ni resultado observable. Se implementa porque el diseño es obligatorio, y el Tester debe cubrirlo además de los tres criterios que FR-009 enumera. Queda escrito aquí para que el cuarto control llegue al código con su origen a la vista y no como una decisión tomada en la pantalla.

```plantuml
@startuml
title UC-003 Buscar Compañeros en el Directorio — proyección de AD y aviso sin conexión (FR-009, FR-012, CON-012, CON-019)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

|Empleado|
start
:Abre el directorio;
|Portal|
:Comprueba si hay conexión con el portal;
if (¿hay conexión?) then (no)
  |Portal|
  :Muestra el aviso de «sin conexión»\ny no copia nada en local (FR-012);
  |Empleado|
  stop
else (sí)
endif
|Empleado|
:Introduce un nombre, un departamento\no una oficina, o elige una categoría\ndel trabajador (CON-019);
|Portal|
:Consulta AD por LDAP bajo demanda,\nsin copiar el dato a su base (CON-012);
:Proyecta de AD nombre, puesto, departamento,\noficina, email y extensión;
:Une cada entrada con la categoría del trabajador\nque guarda el portal (UC-010);
if (¿AD devuelve entradas con campos vacíos?) then (sí)
  |Portal|
  :Muestra la entrada con el campo vacío\nsin inventar un valor (R001);
else (no)
endif
|Empleado|
:Ve los resultados y localiza el teléfono\no el email de un compañero (AC-003);
stop
@enduml
```

### UC-009 — Corregir o Insertar un Fichaje

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-003 |
| Disparador | RRHH decide corregir una marca o insertar la que falta |
| Precondición | El actor tiene el nivel de permiso «RRHH». Un empleado no puede alcanzar este caso de uso por ninguna vía |
| Postcondición | El fichaje queda corregido o insertado, y el registro de auditoría guarda quién lo hizo, cuándo, el valor anterior y el motivo |
| Restricciones declaradas | NFR-003, CON-022 |

**Flujo principal**

1. RRHH localiza al empleado y el día a corregir en el histórico de fichajes (UC-004).
2. RRHH indica si corrige una marca existente o inserta la que falta.
3. RRHH introduce el nuevo valor, o la marca ausente con su tipo, y escribe el motivo en texto libre.
4. El portal valida que el motivo no está vacío y que la marca no duplica otra del mismo día.
5. El portal registra la corrección con autor, marca de tiempo del acto, valor anterior y motivo (NFR-003).
6. La marca corregida aparece en el histórico del empleado y en el informe mensual (UC-008), y RRHH ve la corrección con su rastro.

**Flujos alternativos**

| # | Condición | Curso |
|---|---|---|
| A1 | El motivo está vacío | El portal rechaza la operación: una corrección sin motivo no cumple NFR-003. |
| A2 | La marca duplica otra del mismo día y tipo | El portal rechaza la operación y explica por qué. |
| A3 | Un actor con nivel «empleado» intenta la operación | El portal la rechaza por permiso. El caso de uso no está disponible para él |

**Regla de negocio aplicable** — FR-003 y NFR-003. Solo la corrección de un fichaje guarda valor anterior y motivo; ninguna otra acción auditable del portal añade esos dos campos.

```plantuml
@startuml
title UC-009 Corregir o Insertar un Fichaje — flujo auditado (FR-003, NFR-003)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

|Administrador de RRHH|
start
:Localiza al empleado y el día a corregir\ndesde el histórico de fichajes (UC-004);
:Indica si corrige una marca\no inserta la que falta;
if (¿corrige o inserta?) then (corrige)
  :Introduce el nuevo valor de la marca;
else (inserta)
  :Introduce la marca ausente con su tipo,\nentrada o salida;
endif
:Escribe el motivo en texto libre;
|Portal|
:Valida que el motivo no está vacío\ny que la marca no duplica otra del mismo día;
if (¿el motivo falta o la marca duplica?) then (sí)
  |Portal|
  :Rechaza la operación y explica\npor qué;
  |Administrador de RRHH|
  stop
else (no)
  |Portal|
  :Registra la corrección con autor, marca de tiempo\ndel acto, valor anterior y motivo (NFR-003);
  :Deja la marca corregida visible en el histórico del\nempleado y en el informe mensual (UC-008);
  |Administrador de RRHH|
  :Ve la corrección con su rastro en el histórico;
endif
stop
@enduml
```

### UC-004 — Consultar Fichajes: dos escenarios

| Campo | Valor |
|---|---|
| Actor primario | Empleado («escenario propio») y Administrador de RRHH («escenario de RRHH») |
| Actores de soporte | Keycloak (autenticación) |
| Origen | FR-001 |
| Disparador | El actor abre el histórico de fichajes |
| Precondición | El actor tiene sesión OIDC válida; el nivel de permiso decide el escenario |
| Postcondición | El actor ha visto las marcas de fichaje que su nivel de permiso alcanza, en hora local de Europe/Madrid |
| Restricciones declaradas | CON-021, CON-004 |

Es un solo caso de uso con dos escenarios, no dos casos de uso: el proceso que el sistema realiza es el mismo —consulta de marcas por sujeto y ventana temporal— y lo único que cambia es a quién el nivel de permiso deja elegir como sujeto.

**Escenario 1 — el empleado consulta su mes en curso**

1. El empleado abre el histórico de fichajes.
2. El portal fija el sujeto en el propio actor y la ventana en el mes en curso, sin ofrecerle elegir otra cosa.
3. El portal muestra cada día con su marca de entrada, su marca de salida, las horas computadas y su estado.

**Escenario 2 — RRHH consulta los fichajes de cualquier empleado**

1. RRHH abre el histórico de fichajes.
2. RRHH elige al empleado cuyos fichajes quiere ver.
3. El portal muestra las marcas de ese empleado con el mismo formato y la misma ventana.

**Flujos alternativos**

| # | Condición | Curso |
|---|---|---|
| A1 | El actor no alcanza este caso de uso por su nivel de permiso | El portal lo rechaza. Un empleado nunca ve el histórico de otro |
| A2 | El sujeto no tiene marcas en la ventana consultada | El portal lo dice explícitamente; un mes vacío no es un error |

**Reglas de negocio aplicables** — «mes en curso» para el empleado lo fija FR-001; las marcas se muestran en hora local de Europe/Madrid (SS-R-07).

```plantuml
@startuml
title UC-004 Consultar Fichajes — los dos escenarios de un mismo caso de uso (FR-001, SS-F-02)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

|Empleado|
start
:Abre el histórico de fichajes;
|Portal|
:Determina el nivel de permiso del actor\na partir de los claims del token (SS-F-02);
if (¿nivel «RRHH»?) then (sí)
  |Administrador de RRHH|
  :Elige al empleado cuyos fichajes quiere ver;
  |Portal|
  :Consulta los fichajes de ese empleado;
else (no)
  |Portal|
  :Fija el sujeto en el propio actor\ny la ventana en el mes en curso;
  :Consulta sus propios fichajes\ndel mes en curso;
endif
|Portal|
:Muestra las marcas de entrada y de salida\nen hora local de Europe/Madrid (SS-R-07);
stop
@enduml
```

### Casos de uso detallados en Elaboración

UC-002, UC-005, UC-006, UC-007, UC-008 y UC-010 quedan identificados con su actor, su disparador, su resultado y su origen declarado. Su flujo de eventos se especifica en Elaboración, cuando la arquitectura y la prueba puedan consumirlos. Detallarlos ahora gastaría esfuerzo en requisitos que la primera arquitectura aún puede mover.

### Confirmación de las cuatro aristas `Realizes` de COMP-004

COMP-004 Registro de Fichajes tiene un contrato de una única inserción por pulsación y sin registro de auditoría: el rastro solo se produce en la corrección o inserción de RRHH, dentro de la misma transacción que la marca. La regla está declarada como **SS-F-08** en la Supplementary Specification. Las cuatro aristas `Realizes` se contrastan caso por caso contra ese contrato y no contra ningún otro.

| Caso de uso | Qué exige de COMP-004 | Contraste con el contrato vigente | Veredicto |
|---|---|---|---|
| UC-001 Fichar Entrada/Salida | Postcondición: exactamente una marca por acto, con el tipo y la hora en que el empleado pulsó el botón; la marca no se duplica aunque la pulsación se reenvíe. Ni el flujo principal ni los flujos A1 a A4 piden rastro | SS-F-08 excluye el fichaje del empleado de las acciones auditadas, y la marca es ya su propio registro con autor y hora. La inserción única con clave de idempotencia es la postcondición del caso de uso | Se mantiene |
| UC-004 Consultar Fichajes | Los dos escenarios sólo leen marcas: el sujeto y la ventana los fija el nivel de permiso | Leer no produce acto auditable | Se mantiene |
| UC-008 Exportar Informe Mensual en CSV | Lee las marcas de un mes natural y las escribe en hora local de Europe/Madrid | Leer no produce acto auditable | Se mantiene |
| UC-009 Corregir o Insertar un Fichaje | Paso 5 y postcondición: el registro lleva autor, marca de tiempo del acto, valor anterior y motivo (NFR-003) | Es la única ruta de auditoría del contrato y la escribe en la misma transacción que la marca | Se mantiene |

Ninguna de las cuatro especificaciones cambia: el contrato vigente de COMP-004 las realiza a las cuatro.

```plantuml
@startuml
title Confirmacion de las cuatro aristas Realizes de COMP-004 contra el contrato vigente del componente (SS-F-08)

skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "COMP-004 Registro de Fichajes — contrato vigente" {
  class "UC-001 Fichar Entrada/Salida" as UC1
  class "UC-004 Consultar Fichajes" as UC4
  class "UC-008 Exportar Informe Mensual en CSV" as UC8
  class "UC-009 Corregir o Insertar un Fichaje" as UC9
}

class "escribe la marca y termina\nsin registro de auditoria" as C1 <<contrato>>
class "escribe la marca y su rastro\nen la misma transaccion" as C2 <<contrato>>

UC1 --> C1 : Realizes confirmada
UC4 --> C1 : Realizes confirmada
UC8 --> C1 : Realizes confirmada
UC9 --> C2 : Realizes confirmada

note right of C1
  La postcondicion de UC-001 es una unica marca
  por acto, con el tipo y la hora del clic.
  UC-004 y UC-008 solo leen marcas.
  SS-F-08 excluye el fichaje de la auditoria.
end note

note right of C2
  UC-009 paso 5 exige autor, instante del acto,
  valor anterior y motivo. Es exactamente lo que
  COMP-004 escribe hoy, junto con la marca.
end note

note bottom of UC4
  COMP-006 sigue siendo dependencia de COMP-004
  porque UC-009 lo consume, no porque UC-001 lo haga.
end note
@enduml
```

## Traceability

| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| UC-001 | FR-001, FR-011 | Refines | — |
| UC-002 | FR-004, FR-012 | Refines | — |
| UC-003 | FR-009, FR-012 | Refines | — |
| UC-004 | FR-001 | Refines | — |
| UC-005 | FR-005, FR-008 | Refines | — |
| UC-006 | FR-006, FR-008 | Refines | — |
| UC-007 | FR-007 | Refines | — |
| UC-008 | FR-002 | Refines | — |
| UC-009 | FR-003 | Refines | — |
| UC-010 | FR-010 | Refines | — |
