## Document Control
- **Phase:** Elaboration
- **Status:** Baseline de Elaboración iteración 1 — los diez casos de uso están especificados con su diagrama de actividad, su flujo principal, sus flujos alternativos y sus excepciones
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Alcance de esta iteración:** los diez casos de uso tienen bloque propio en Use-Case Specifications, cada uno con ficha de campos, diagrama de actividad y las reglas declaradas que lo gobiernan. Ningún caso de uso entra ni sale del modelo y ninguna arista de traza se registra ni se retira: la tabla de trazabilidad tiene una fila por caso de uso, cada una con su `Refines` a los requisitos declarados de los que deriva
- **Criterio de significación arquitectónica:** cada caso de uso se anota con las restricciones declaradas que lo acotan. La arquitectura se compone desde esas restricciones, no desde una puntuación de volatilidad. La anotación de volatilidad de la sección Use-Case Survey informa de lo que el Designer debe mantener separable; no decide qué es arquitectónicamente significativo
- **Cobertura declarada:** los 12 requisitos declarados (FR-001 a FR-012) se refinan en los 10 casos de uso de este modelo
- **Contraste con la arquitectura:** las cuatro aristas `Realizes` de COMP-004 se contrastan caso por caso contra el contrato vigente del componente —una única inserción por pulsación, sin registro de auditoría, y rastro solo en la corrección o inserción de RRHH, en la misma transacción—. El contraste está en Use-Case Specifications › Confirmación de las cuatro aristas `Realizes` de COMP-004, y la regla que lo sostiene es SS-F-08
- **Mecanismos transversales:** autenticación OIDC y los dos niveles de permiso son restricciones de la Supplementary Specification, no casos de uso. El reintento del fichaje (FR-011) y el aviso de sin conexión (FR-012) son comportamiento de UC-001, UC-002 y UC-003, no casos de uso propios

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
Los diez casos de uso están especificados. Cada bloque lleva su ficha de campos —actor, origen, disparador, precondición y postcondiciones—, su diagrama de actividad con el flujo principal, los flujos alternativos y las excepciones, y las reglas de negocio que lo gobiernan. El diagrama es el flujo: el texto de cada bloque enuncia solo lo que un diagrama de actividad no puede decir, que son las precondiciones, las postcondiciones y la regla declarada que fija el desenlace.

**Cómo se lee esta sección.** Los diez bloques van precedidos de su título «UC-NNN — Nombre» y cada uno se lee solo: no hay dependencia de orden entre ellos. Al final cierra el bloque «Confirmación de las cuatro aristas `Realizes` de COMP-004», que contrasta UC-001, UC-004, UC-008 y UC-009 contra el contrato vigente del componente.

**Un flujo alternativo sin diagrama es un flujo que el Tester no ve.** Cada rama que no es el camino feliz aparece en el diagrama de su caso de uso con su condición a la vista; ninguna vive solo en este texto. Eso incluye las excepciones que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada— porque un caso de uso que solo dibuja el camino feliz deja al Tester sin el desenlace que tiene que verificar.

### UC-001 — Fichar Entrada/Salida

| Campo | Valor |
|---|---|
| Actor primario | Empleado |
| Origen | FR-001 (fichar), FR-011 (reintento durante un corte de red) |
| Disparador | El empleado pulsa el botón único de fichar en la página principal |
| Precondición | Sesión OIDC válida con sus credenciales corporativas; el navegador alcanza el portal |
| Postcondición de éxito | Queda registrada **una** marca de entrada o de salida con la hora en que el empleado pulsó el botón, y el empleado ve esa hora confirmada |
| Postcondición de fallo | La pulsación permanece en `localStorage` mientras dure el reintento; pasado el techo de 5 minutos el portal deja de reintentar y el fichaje se resuelve a mano por RRHH, fuera del portal |
| Reglas de negocio | CON-021 (la marca es la hora del clic, enviada por el cliente), CON-022 (techo de 5 minutos), SS-F-08 (el fichaje **no** produce registro de auditoría) |

**Lo que el diagrama no puede decir.** La clave de idempotencia se genera **por pulsación**, no por sesión ni por día: dos pulsaciones distintas del mismo empleado llevan claves distintas y producen dos marcas, porque son dos actos. Un reintento de la misma pulsación lleva la misma clave y devuelve la marca ya guardada. El instante sellado se conserva a través del reintento sin recalcularse, así que una marca que entra a las 08:59 y se confirma a las 09:03 queda sellada a las 08:59. El portal no escribe ningún registro de auditoría en este camino: NFR-003 no enumera el fichaje entre las acciones auditadas y la marca es ya su propio registro.

```plantuml
@startuml
title UC-001 Fichar Entrada/Salida — flujo principal, alternativas y excepciones (FR-001, FR-011, CON-021, CON-022)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado|
start
:abre la pagina principal;
:ve un unico boton, Fichar Entrada o Fichar Salida,\nsegun el estado de su dia (FR-001, SS-U-06);
:pulsa el boton;
|Pagina de fichaje|
:sella la hora del clic (CON-021, SS-R-05);
:genera una clave de idempotencia por pulsacion\ny guarda ambas en localStorage (SS-I-05);
:envia el POST con hora del cliente y clave;
if (el POST responde?) then (si)
  |API del portal|
  :valida la sesion OIDC y el nivel de permiso (SS-F-01);
  :INSERT de una sola marca con su clave;\nningun registro de auditoria (SS-F-08);
  if (la clave ya estaba registrada?) then (no)
    :marca creada;
  else (si)
    :devuelve la marca ya guardada,\nsin crear una segunda (SS-R-04, AC-005);
  endif
  |Pagina de fichaje|
  :borra la pulsacion pendiente de localStorage;
  |Empleado|
  :ve la confirmacion con la hora registrada;
  stop
else (no, corte de red)
  |Pagina de fichaje|
  :conserva la pulsacion pendiente (SS-I-05);
  repeat
    :reintenta el mismo POST con la misma clave;
  repeat while (sigue sin respuesta y quedan menos de 5 minutos?) is (si)
  |Empleado|
  :lee que el reintento ha cesado y que comunique\nel fichaje a RRHH (CON-022, SS-R-06);
  note right
    Pasados los 5 minutos resolverlo es tarea
    manual de RRHH, fuera del portal.
    Un dia sin salida ya no se resuelve aqui.
  end note
  stop
endif
@enduml
```

### UC-002 — Leer Noticias

| Campo | Valor |
|---|---|
| Actor primario | Empleado (el Administrador de RRHH lee igual, sin diferencia de comportamiento) |
| Origen | FR-004 (leer noticias), FR-012 (aviso de sin conexión) |
| Disparador | El empleado abre la página principal o elige una categoría |
| Precondición | Sesión OIDC válida |
| Postcondición de éxito | El empleado ve las noticias publicadas y no despublicadas, lo más nuevo primero, con el banner de la destacada si RRHH marcó alguna, y con el filtro de categoría aplicado si eligió una |
| Postcondición de fallo | Sin red, el portal muestra el aviso de sin conexión y no muestra contenido cacheado: no hay caché local de noticias |
| Reglas de negocio | FR-004 (solo lectura, sin comentarios ni reacciones), SS-U-09 (como mucho un banner), SS-F-12 (ninguna promoción automática), SS-F-13 (sin archivo ni caché) |

**Lo que el diagrama no puede decir.** El catálogo de categorías es cerrado —General, RRHH, IT, Eventos— y lo fija el diseño a medida; el equipo no lo amplía. No hay paginación histórica ni pantalla de archivo: la lista ordenada por fecha descendente más el filtro de categoría es toda la navegación declarada. El empleado no escribe nada aquí, y por eso este caso de uso no produce registro de auditoría.

```plantuml
@startuml
title UC-002 Leer Noticias — flujo principal, alternativas y excepciones (FR-004, FR-012, SS-F-12, SS-U-09)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado|
start
:abre la pagina principal;
|Portal|
:recupera las noticias publicadas y no despublicadas;
:las ordena por fecha, lo mas nuevo primero;
if (RRHH marco alguna como destacada?) then (si)
  :muestra el banner superior con esa noticia y con ninguna otra;
else (no)
  :no muestra banner (SS-U-09, SS-F-12);
endif
|Empleado|
:elige una categoria del catalogo\nGeneral, RRHH, IT o Eventos, o ninguna (FR-004);
|Portal|
:proyecta la lista con el filtro aplicado;
|Empleado|
:lee el cuerpo de una noticia;
stop

|Empleado|
start
:esta sin red;
|Portal|
:muestra el aviso de sin conexion (FR-012, SS-U-07);
note right
  No se copia nada en local: sin PWA,
  sin service worker, sin cache de
  noticias (SS-D-09, SS-F-13).
end note
stop
@enduml
```

### UC-003 — Buscar Compañeros en el Directorio

| Campo | Valor |
|---|---|
| Actor primario | Empleado |
| Origen | FR-009 (buscar por nombre, departamento u oficina), FR-012 (aviso de sin conexión) |
| Disparador | El empleado abre el directorio e introduce un criterio o elige un filtro |
| Precondición | Sesión OIDC válida; el portal alcanza AD |
| Postcondición de éxito | El empleado ve las fichas de sus compañeros con nombre, puesto, departamento, oficina, email, extensión y categoría del trabajador, y localiza el dato que buscaba |
| Postcondición de fallo | Si AD no responde, el directorio se informa como indisponible; no devuelve una lista vacía como si no hubiera compañeros |
| Reglas de negocio | CON-006 (AD es el sistema de registro), CON-012 (el dato se lee bajo demanda y nunca se copia), SS-U-08 (un campo vacío se muestra vacío), R001 (los huecos de AD) |

**Lo que el diagrama no puede decir.** El cuarto control de la pantalla —el filtro por categoría del trabajador— no es una capacidad nueva: filtra sobre un campo que el propio portal posee por FR-010, no proyecta un atributo más de AD, y no añade actor ni resultado observable. Se implementa porque el diseño a medida es obligatorio (CON-019). Ningún campo del empleado es editable desde aquí: la pantalla es de lectura para todo el mundo salvo el único control de categoría, que es UC-010.

```plantuml
@startuml
title UC-003 Buscar Companeros en el Directorio — flujo principal, alternativas y excepciones (FR-009, FR-010, CON-012, CON-019)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado|
start
:abre el directorio;
|Portal|
:consulta AD por LDAP bajo demanda,\nsin copiar el dato a la base del portal (CON-006, CON-012);
if (AD responde?) then (si)
  :proyecta la ficha de cada companero:\nnombre, puesto, departamento, oficina,\nemail, extension y categoria del trabajador (FR-009);
else (no)
  :informa el directorio como indisponible (SS-R-03);
  stop
endif
|Empleado|
:introduce nombre, departamento u oficina (FR-009)\no elige el filtro por categoria del trabajador (CON-019);
|Portal|
:aplica el criterio sobre la proyeccion y muestra las fichas que casan;
note right
  Un atributo que AD devuelve vacio se
  muestra vacio: ni se inventa un valor
  ni se oculta al companero (SS-U-08, R001).
end note
|Empleado|
:localiza el telefono o el email del companero (AC-003);
stop

|Empleado|
start
:esta sin red;
|Portal|
:muestra el aviso de sin conexion (FR-012, SS-U-07);
note right
  No hay cache de cliente del directorio (SS-D-09).
end note
stop
@enduml
```

### UC-004 — Consultar Fichajes

| Campo | Valor |
|---|---|
| Actores | Empleado (escenario 1) y Administrador de RRHH (escenario 2) — **un caso de uso con dos escenarios, no dos casos de uso** |
| Origen | FR-001 (el empleado consulta su mes en curso; RRHH ve los fichajes de todos) |
| Disparador | El actor abre el histórico de fichajes |
| Precondición | Sesión OIDC válida |
| Postcondición de éxito | El empleado ve sus fichajes del mes en curso; RRHH ve los del empleado y del periodo que pide. Cada día se presenta con su entrada, su salida, las horas computadas y su estado |
| Postcondición de fallo | Si RRHH pide un empleado que no se resuelve en AD, el portal lo informa y no presenta un histórico vacío como si el empleado no hubiera fichado |
| Reglas de negocio | SS-F-02 (dos niveles de permiso), SS-F-08 (la consulta es de solo lectura: no escribe marca ni registro) |

**Lo que el diagrama no puede decir.** Los tres estados de un día los fija la sección «Estados del fichaje en el histórico» de la Supplementary Specification y no este caso de uso. El alcance del empleado es su **mes en curso**, no un histórico abierto a meses anteriores. Qué ve el empleado la mañana siguiente a un día que quedó sin salida es una decisión del stakeholder fuera de este ciclo y este caso de uso no la resuelve: el día simplemente aparece en progreso hasta que RRHH lo corrija con UC-009.

```plantuml
@startuml
title UC-004 Consultar Fichajes — un proceso declarado, dos escenarios (FR-001, SS-F-08)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado|
start
:abre el historico de fichajes;
|Portal|
:valida la sesion y resuelve el nivel de permiso (SS-F-01, SS-F-02);
if (que nivel?) then (empleado)
  :acota la consulta a su propio id de AD\ny al mes en curso;
else (RRHH)
  :acota la consulta al empleado que pide\ny al periodo que pide;
endif
:lee las marcas del periodo;
:compone cada dia con su entrada, su salida,\nlas horas computadas y su estado;
note right
  Completo: las dos marcas.
  En progreso: el dia en curso con entrada
  y sin salida.
  Corregido: la marca la corrigio o inserto
  RRHH y conserva su rastro (UC-009).
end note
:presenta el historico en orden de fecha descendente;
|Empleado|
:lee sus fichajes del mes en curso;
stop

|Administrador de RRHH|
start
:abre el historico de un empleado;
|Portal|
:verifica el nivel RRHH y que el empleado existe en AD;
if (el empleado se ha resuelto?) then (si)
  :presenta el historico del periodo pedido;
  note right
    La consulta es de solo lectura: ninguna de
    sus dos ramas escribe marca ni registro
    de auditoria (SS-F-08).
  end note
else (no)
  :informa de que no hay tal empleado;
endif
|Administrador de RRHH|
:lee los fichajes del empleado;
stop
@enduml
```

### UC-005 — Publicar Noticia

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-005 (publicar con título, cuerpo, fecha y categoría), FR-008 (destacar al publicar) |
| Disparador | RRHH envía el formulario de una noticia nueva |
| Precondición | Nivel de permiso «RRHH» |
| Postcondición de éxito | La noticia queda publicada y visible para los empleados, con su rastro de autoría y marca de tiempo, y con el destacado si RRHH la marcó |
| Postcondición de fallo | Una noticia que no pasa la validación no se publica y no produce registro de auditoría: no ocurrió el acto que se audita |
| Reglas de negocio | SS-F-09 (validación de título, cuerpo, fecha y categoría), NFR-003 (publicar es acción auditada), SS-F-12 (ninguna promoción automática), SS-U-09 (como mucho un banner) |

**Lo que el diagrama no puede decir.** Marcar una noticia como destacada **sustituye** a la que lo estaba, en la misma transacción; el banner muestra la que RRHH marcó en último lugar y ninguna más. La fecha de la noticia la introduce RRHH y no se restringe al pasado ni al futuro. La validación no comprueba el contenido editorial del cuerpo, no mide su longitud y no impone un formato: ningún requisito declarado fija un tamaño máximo, y una cifra puesta aquí sería un umbral que nadie declaró.

```plantuml
@startuml
title UC-005 Publicar Noticia — flujo principal, alternativas y excepciones (FR-005, FR-008, SS-F-09, SS-F-12)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Administrador de RRHH|
start
:abre el formulario de una noticia nueva;
:escribe titulo, cuerpo y fecha\ny elige una categoria del catalogo (FR-004, FR-005);
:decide si la marca como destacada;
note right
  El destacado es siempre una bandera manual de RRHH.
  Ninguna regla del portal promociona una noticia por su
  cuenta: ni la mas reciente, ni la mas leida, ni caducidad
  del banner (FR-008, SS-F-12).
end note
|Portal|
:verifica el nivel de permiso RRHH (SS-F-02);
if (titulo, cuerpo, fecha y categoria no estan vacios\ny la categoria pertenece al catalogo?) then (si)
  :abre una transaccion;
  :inserta la noticia como publicada;
  if (la marco como destacada?) then (si)
    :retira el destacado de cualquier otra noticia;
    note right
      Como mucho una noticia destacada a la vez.
      Marcar sustituye a la que lo estaba.
    end note
  endif
  :escribe el registro de auditoria con autor\ny marca de tiempo (NFR-003, SS-F-08);
  :confirma la transaccion;
  |Administrador de RRHH|
  :ve la noticia publicada y visible para los empleados;
  stop
else (no)
  |Portal|
  :rechaza el envio e indica el campo que falta (SS-F-09);
  note right
    Una publicacion rechazada no produce
    registro de auditoria: no ocurrio el
    acto que se audita (SS-F-09).
  end note
  |Administrador de RRHH|
  :corrige el formulario;
  stop
endif
@enduml
```

### UC-006 — Editar Noticia y su Destacado

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-006 (editar después de publicar), FR-008 (destacar o quitar el destacado) |
| Disparador | RRHH abre una noticia publicada y cambia algo |
| Precondición | Nivel de permiso «RRHH»; la noticia existe y está publicada |
| Postcondición de éxito | La noticia queda con el contenido nuevo y **cada edición deja su propio registro** con autor y marca de tiempo |
| Postcondición de fallo | Una edición que no pasa la validación no modifica la noticia y no produce registro |
| Reglas de negocio | SS-F-09 (la validación de la edición es la misma que la de la publicación), NFR-003 (editar es acción auditada), SS-U-09 (quitar el destacado deja el banner fuera) |

**Lo que el diagrama no puede decir.** El rastro no se sobrescribe: una noticia editada tres veces tiene tres registros, porque un rastro que solo guardara la versión final registraría algo que no ocurrió. Quitar el destacado de la única noticia que lo llevaba deja el banner fuera y no promociona ninguna otra. Una noticia despublicada no admite edición: volver a publicarla es una publicación, y el alcance no declara una acción de republicar.

```plantuml
@startuml
title UC-006 Editar Noticia y su Destacado — flujo principal, alternativas y excepciones (FR-006, FR-008, NFR-003)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Administrador de RRHH|
start
:abre una noticia publicada y pide editarla;
|Portal|
:verifica el nivel de permiso RRHH (SS-F-02);
if (la noticia existe y esta publicada?) then (si)
  |Administrador de RRHH|
  :cambia el titulo, el cuerpo, la fecha o la categoria;
  :marca la noticia como destacada, o le quita el destacado;
  |Portal|
  if (el contenido sigue pasando la validacion de SS-F-09?) then (si)
    :abre una transaccion;
    :guarda el contenido nuevo;
    if (la marco como destacada?) then (si)
      :retira el destacado de cualquier otra noticia;
    else (le quito el destacado)
      :el banner deja de mostrarla;\nno aparece ninguna otra (SS-U-09);
    endif
    :escribe un registro de auditoria propio de esta edicion,\ncon autor y marca de tiempo (NFR-003, FR-006);
    note right
      Cada edicion deja su propio registro: el rastro
      no puede mostrar solo la version final de algo
      que decia otra cosa cuando se leyo.
    end note
    :confirma la transaccion;
    |Administrador de RRHH|
    :ve la noticia con el contenido nuevo;
    stop
  else (no)
    |Portal|
    :rechaza la edicion e indica el campo (SS-F-09);
    note right
      Una edicion rechazada no produce registro:
      no ocurrio el acto que se audita.
    end note
    stop
  endif
else (no existe o esta despublicada)
  |Portal|
  :informa de que la noticia no admite edicion;
  stop
endif
@enduml
```

### UC-007 — Despublicar Noticia

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-007 (despublicar oculta y nunca borra) |
| Disparador | RRHH indica que una noticia deja de mostrarse |
| Precondición | Nivel de permiso «RRHH»; la noticia está publicada |
| Postcondición de éxito | La noticia desaparece de la vista del empleado y su registro se conserva con el rastro de la despublicación |
| Postcondición de fallo | Despublicar una noticia que ya está despublicada no produce un segundo registro: el acto no ocurrió dos veces |
| Reglas de negocio | FR-007 y SS-F-10 (no hay borrado físico ni purga), NFR-003 (despublicar es acción auditada), SS-F-12 (despublicar la destacada no promociona la siguiente) |

**Lo que el diagrama no puede decir.** Este caso de uso es la razón por la que el portal no tiene una acción de borrado: el registro despublicado es la única prueba de lo que se publicó y cuándo. El estado del registro es «despublicada», no «eliminada», y ninguna pantalla ni proceso del portal lo retira.

```plantuml
@startuml
title UC-007 Despublicar Noticia — flujo principal, alternativas y excepciones (FR-007, NFR-003, SS-F-10)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Administrador de RRHH|
start
:abre una noticia publicada y pide despublicarla;
|Portal|
:verifica el nivel de permiso RRHH (SS-F-02);
if (la noticia existe y esta publicada?) then (si)
  :abre una transaccion;
  :marca la noticia como despublicada;\nel registro no se borra (SS-F-10);
  note right
    Despublicar oculta y nunca borra: el registro
    se queda con su rastro para la auditoria. El
    portal no ofrece borrado fisico de una noticia
    en ninguna pantalla ni proceso de purga
    (FR-007, SS-F-10).
  end note
  if (la noticia era la destacada?) then (si)
    :el banner desaparece con ella;\nno se promociona la siguiente (SS-F-12);
  endif
  :escribe el registro de auditoria con autor\ny marca de tiempo (NFR-003, SS-F-08);
  :confirma la transaccion;
  |Administrador de RRHH|
  :ve que la noticia ya no aparece para los empleados;
  stop
else (no existe o ya esta despublicada)
  |Portal|
  :informa de que no hay nada que despublicar;
  note right
    Despublicar dos veces no produce un segundo
    registro: el acto no ocurrio dos veces.
  end note
  stop
endif
@enduml
```

### UC-008 — Exportar Informe Mensual de Fichajes en CSV

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-002 (informe de un mes natural en CSV) |
| Disparador | RRHH pide el informe de un mes |
| Precondición | Nivel de permiso «RRHH» |
| Postcondición de éxito | RRHH descarga un CSV que cubre de las 00:00 del primer día a las 23:59:59 del último, en Europe/Madrid, con las marcas escritas en hora local |
| Postcondición de fallo | Un mes sin marcas no es un error: el CSV se entrega con su cabecera y sin filas de datos |
| Reglas de negocio | SS-R-07 (definición de mes natural), SS-A-03 (RFC 4180), SS-A-04 (Europe/Madrid y su cambio de hora), SS-P-04 (sin umbral de tiempo declarado) |

**Lo que el diagrama no puede decir.** Las columnas del fichero no las fija ningún requisito declarado: quien lo consuma puede pedirlas distintas, y por eso la forma del CSV no es un criterio de aceptación más allá de RFC 4180 y de la ventana temporal. Las dos marcas de la hora repetida de octubre son distinguibles entre sí; el mecanismo lo decide el Software Architect, el requisito es que ninguna del informe quede ambigua ni duplicada. La exportación es de solo lectura y no produce registro de auditoría.

```plantuml
@startuml
title UC-008 Exportar Informe Mensual de Fichajes en CSV — flujo principal, alternativas y excepciones (FR-002, SS-R-07, SS-A-03, SS-P-04)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Administrador de RRHH|
start
:abre la exportacion y elige el mes;
|Portal|
:verifica el nivel de permiso RRHH (SS-F-02);
note right
  La exportacion es de solo lectura: no escribe
  marca ni registro de auditoria (SS-F-08).
end note
:acota la consulta de las 00:00 del primer dia\na las 23:59:59 del ultimo dia, en Europe/Madrid (FR-002, SS-R-07);
:lee las marcas del periodo;
if (hay marcas en el periodo?) then (si)
  :compone una fila por marca;\nla escribe en hora local de Europe/Madrid;
  note right
    Dos marcas de la hora repetida de octubre
    son distinguibles: el mecanismo lo fija el
    Software Architect, el requisito es que
    ninguna quede ambigua (SS-A-04).
  end note
  :serializa el fichero en RFC 4180 (SS-A-03);
  |Administrador de RRHH|
  :descarga el CSV y lo abre en su herramienta;
  note right
    Sin umbral de tiempo declarado: NFR-001 no
    nombra la exportacion. El tiempo se registra
    como observacion, no como criterio (SS-P-04).
  end note
  stop
else (no hay marcas)
  |Portal|
  :entrega el CSV con su cabecera y sin filas de datos;
  note right
    Un mes sin fichajes es un resultado valido,
    no un error: el portal arranca vacio y no
    importa el Excel historico (CON-018).
  end note
  |Administrador de RRHH|
  :descarga el CSV vacio de datos;
  stop
endif
@enduml
```

### UC-009 — Corregir o Insertar un Fichaje

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-003 (solo RRHH corrige o inserta; se audita con autor, cuándo, valor anterior y motivo) |
| Disparador | RRHH decide corregir una marca o insertar la que falta |
| Precondición | Nivel de permiso «RRHH»; el empleado existe en AD y su id se ha resuelto |
| Postcondición de éxito | La marca queda corregida o insertada, y en la **misma transacción** queda su registro con autor, marca de tiempo del acto, valor anterior y motivo |
| Postcondición de fallo | Sin motivo, o con un empleado que no se resuelve, la operación se rechaza y no se escribe ni marca ni registro |
| Reglas de negocio | NFR-003 (la única acción con valor anterior y motivo), SS-R-08 (atomicidad de acción y rastro), SS-F-02 (un empleado no alcanza este caso de uso) |

**Lo que el diagrama no puede decir.** Es la **única** ruta del portal que escribe marca y rastro juntos, y esa exclusividad es la que hace alcanzable la transacción única: el fichaje normal del empleado escribe una sola marca y ningún registro. El empleado no corrige su propio fichaje: se lo pide a RRHH. Este caso de uso es el desenlace de un día que quedó sin salida más allá del techo de reintento de CON-022.

```plantuml
@startuml
title UC-009 Corregir o Insertar un Fichaje — flujo principal, alternativas y excepciones (FR-003, NFR-003, SS-R-08)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Administrador de RRHH|
start
:abre el historico de un empleado y elige un dia;
note right
  Es la unica via por la que el portal escribe sobre
  el fichaje de otra persona. El empleado no corrige
  el suyo: se lo pide a RRHH (FR-003).
end note
if (que hace falta?) then (corregir una marca existente)
  :selecciona la marca de entrada o de salida que va a corregir;
else (insertar la marca que falta)
  :elige insertar la entrada o la salida ausente;
endif
:escribe el motivo en texto libre;
note right
  El motivo y el valor anterior solo los lleva
  la correccion o insercion de un fichaje.
  Ninguna accion sobre noticias ni la categoria
  del trabajador los lleva (NFR-003).
end note
|Portal|
:verifica el nivel de permiso RRHH;\nun empleado no alcanza este caso de uso (SS-F-02);
if (el motivo no esta vacio\ny el empleado existe en AD?) then (si)
  :captura el valor anterior de la marca;
  :abre una transaccion unica;
  :escribe la marca corregida o insertada;
  :escribe el registro de auditoria en la misma transaccion:\nautor, marca de tiempo del acto, valor anterior y motivo (SS-R-08);
  note right
    Marca y rastro van juntos o no van: es la
    unica ruta del portal que escribe las dos
    cosas (SS-R-08, SS-F-08).
  end note
  :confirma la transaccion;
  |Administrador de RRHH|
  :ve el dia corregido, ya con su estado completo;
  stop
else (no)
  |Portal|
  :rechaza la operacion e indica el motivo o el empleado;
  stop
endif
@enduml
```

**La transacción única de UC-009, en secuencia.** El diagrama de actividad muestra qué escribe; este muestra en qué orden y dónde cae la frontera de la transacción, que es lo que el Designer refína y el Tester verifica.

```plantuml
@startuml
title UC-009 — la unica ruta del portal que escribe marca y rastro en la misma transaccion (SS-R-08, SS-F-08, NFR-003)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 160

actor "Administrador\nde RRHH" as RRHH
participant "Pagina de historico\n(COMP-001)" as WEB
participant "COMP-004\nRegistro de Fichajes" as FIC
participant "COMP-006\nRastro de Auditoria" as AUD
database "PostgreSQL 18" as DB

RRHH -> WEB : corregir o insertar una marca, con motivo
WEB -> FIC : corregirMarcaje(idAD, dia, tipo, motivo)
activate FIC
FIC -> FIC : verificar nivel de permiso RRHH
FIC -> DB : BEGIN
FIC -> DB : leer la marca vigente
DB --> FIC : valor anterior (o ausencia)
FIC -> DB : UPDATE o INSERT de la marca
FIC -> AUD : registrarCorreccion(autor, instante, valorAnterior, motivo)
activate AUD
AUD -> DB : INSERT del registro
deactivate AUD
FIC -> DB : COMMIT
FIC --> WEB : marca corregida
deactivate FIC
WEB --> RRHH : el dia queda completo, con su rastro

note over FIC, AUD
  Marca y rastro van juntos o no van.
  Si el registro de auditoria falla, la marca no se
  confirma: un rastro a medias no es un rastro.
end note

note over AUD
  Dos formas de registro: la comun (autor y hora) para
  noticias y categoria, y esta, que anade valor anterior
  y motivo. Solo la correccion o insercion de un fichaje
  lleva esos dos campos.
end note

note over FIC
  Un fichaje normal del empleado NO pasa por aqui:
  escribe una sola marca y ningun registro de auditoria
  (SS-F-08). Es el unico camino con umbral de 1 segundo,
  y no admite una segunda escritura.
end note
@enduml
```

### UC-010 — Asignar la Categoría de un Trabajador

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH |
| Origen | FR-010 (solo RRHH; desde la propia pantalla del directorio; se audita) |
| Disparador | RRHH elige una categoría, o deja el campo vacío, en la pantalla del directorio |
| Precondición | Nivel de permiso «RRHH»; el empleado existe en AD y su id de usuario se ha resuelto |
| Postcondición de éxito | La categoría queda guardada contra el identificador de AD de esa persona, en la base del portal, con su rastro de autoría y marca de tiempo |
| Postcondición de fallo | Si el empleado no se resuelve, el cambio se rechaza y no se escribe ni categoría ni registro |
| Reglas de negocio | CON-012 (el portal guarda únicamente «id de AD → categoría»), SS-F-05 y SS-F-11 (no se escribe en AD ni se edita ningún otro campo), SS-F-03 (la categoría no es un permiso), NFR-003 (acción auditada) |

**Lo que el diagrama no puede decir.** Los cuatro valores del catálogo —tiempo completo, tiempo parcial, contratista, becario— los fija el diseño a medida y el campo admite quedar vacío; un quinto valor es un cambio de alcance, no una decisión de diseño. Es la única escritura que el portal hace sobre una persona, y va a la base del portal. Ninguna regla del portal lee la categoría para decidir un permiso: es un atributo que RRHH escribe y todo el mundo lee.

```plantuml
@startuml
title UC-010 Asignar la Categoria de un Trabajador — flujo principal, alternativas y excepciones (FR-010, NFR-003, CON-012)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Administrador de RRHH|
start
:busca al companero en el directorio (UC-003);
|Portal|
:proyecta su ficha desde AD,\ncon el id de usuario de AD resuelto (CON-012);
:muestra la categoria actual, o vacia;
|Administrador de RRHH|
:elige una categoria del catalogo\n(tiempo completo, tiempo parcial, contratista, becario)\no deja el campo vacio (FR-010);
|Portal|
:verifica el nivel de permiso RRHH (SS-F-02);
note right
  Es la unica escritura que el portal hace sobre
  una persona, y va a la base del portal, no a AD
  (SS-F-05, SS-F-11).
end note
if (el empleado existe en AD y su id se ha resuelto?) then (si)
  :abre una transaccion unica;
  :guarda el par id de usuario de AD -> categoria;
  :escribe el registro de auditoria en la misma transaccion,\ncon autor y marca de tiempo (NFR-003, SS-F-08);
  :confirma la transaccion;
  |Administrador de RRHH|
  :ve la categoria nueva en la propia ficha del directorio;
  note right
    La categoria no es un permiso: ninguna
    regla del portal la lee para decidir algo
    (SS-F-03).
  end note
  stop
else (no)
  |Portal|
  :rechaza el cambio e informa de que el empleado no se ha resuelto;
  stop
endif
@enduml
```

### Confirmación de las cuatro aristas `Realizes` de COMP-004

COMP-004 realiza UC-001, UC-004, UC-008 y UC-009. El contrato vigente del componente es **una única inserción por pulsación, sin registro de auditoría en la ruta de fichar, y rastro solo en la corrección o inserción de RRHH, en la misma transacción** (SS-F-08, SS-R-08). Cada una de las cuatro especificaciones de arriba se contrasta contra ese contrato, uno a uno.

| Arista | Qué escribe el caso de uso | Contrato de COMP-004 | Resultado |
|---|---|---|---|
| COMP-004 → UC-001 | Una sola marca por pulsación; ningún registro de auditoría; el reintento devuelve la marca ya guardada | Una única inserción, sin rastro, con clave de idempotencia | Coincide |
| COMP-004 → UC-004 | Nada: es consulta de solo lectura en sus dos escenarios | Lectura, sin escritura | Coincide |
| COMP-004 → UC-008 | Nada: es exportación de solo lectura | Lectura, sin escritura | Coincide |
| COMP-004 → UC-009 | Marca **y** registro de auditoría, en una misma transacción, con valor anterior y motivo | Una única ruta con dos escrituras atómicas | Coincide |

**Ninguna de las cuatro exige al componente una quinta ruta de escritura.** La única que escribe rastro es UC-009, y es la que el contrato ya declara. Un caso de uso especificado que pidiera auditar el fichaje normal habría puesto la arista en sospecha y habría contradicho SS-F-08 y NFR-003; ninguno de los diez lo hace.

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
