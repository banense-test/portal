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

**La transacción única de UC-009, en secuencia.** El diagrama de actividad muestra qué escribe; este muestra en qué orden y dónde cae la frontera de la transacción, que es lo que el Designer refina y el Tester verifica.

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
