## Document Control
- **Phase:** Elaboración
- **Status:** Baseline de Elaboración iteración 3 — los diez casos de uso están especificados con su diagrama de actividad, su flujo principal, sus flujos alternativos y sus excepciones
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Alcance de esta iteración:** ningún caso de uso entra ni sale del modelo y ninguna arista de traza se registra ni se retira. Se contrastan las **diecisiete** aristas `Realizes` que este modelo declara —cuatro de COMP-004, cuatro de COMP-005, cinco de COMP-006, una de `INT-001` y tres de `INT-002`— contra el contrato vigente de cada elemento, una fila por arista, en Use-Case Specifications › Confirmación de las aristas `Realizes` de COMP-004, COMP-005, COMP-006, INT-001 e INT-002. Las tres especificaciones que el cambio de contrato alcanza se alinean a él: UC-001 declara que el estado del día, el tipo, el texto y la clase del botón llegan resueltos para presentación desde COMP-004 y que la página no lee ningún claim; UC-004 declara que cada día llega rendido; UC-009 declara que el empleado se resuelve en el directorio antes de abrir la transacción. Se sustituye, además, la razón de volatilidad de UC-002 y UC-005 por la que el alcance sostiene (SS-F-09)
- **Criterio de significación arquitectónica:** cada caso de uso se anota con las restricciones declaradas que lo acotan. La arquitectura se compone desde esas restricciones, no desde una puntuación de volatilidad. La anotación de volatilidad de la sección Use-Case Survey informa de lo que el Designer debe mantener separable; no decide qué es arquitectónicamente significativo
- **Cobertura declarada:** los 12 requisitos declarados (FR-001 a FR-012) se refinan en los 10 casos de uso de este modelo
- **Contraste con la arquitectura:** las diecisiete aristas `Realizes` se contrastan caso por caso contra el contrato vigente de cada elemento. COMP-004 entrega el día y el histórico ya resueltos para presentación —fecha, entrada, salida, estado y el tipo, texto y clase del botón como valores listos (ADR-008)—, `fichar` recibe instante y clave del cliente, `corregir(...)` es la única operación que escribe marca y rastro en una transacción y `exportarMes` rinde a Europe/Madrid. COMP-005: tres rutas auditadas con su `RegistroDeAccion` en la misma transacción, y el banner único por índice parcial (ADR-006). COMP-006: dos operaciones con firma distinta —`registrarAccion` sin valor anterior ni motivo, `registrarCorreccionDeFichaje` con ellos— y solo UC-009 escribe la segunda. `INT-001` deriva el nivel de los claims de un token ya validado (ADR-007). `INT-002` acota por sujeto dentro de la operación y rehúsa con `EmpleadoNoResueltoException` la corrección de un empleado que no resuelve. La regla que lo sostiene es SS-F-08
- **Mecanismos transversales:** autenticación OIDC y los dos niveles de permiso son restricciones de la Supplementary Specification, no casos de uso. El reintento del fichaje (FR-011) y el aviso de sin conexión (FR-012) son comportamiento de UC-001, UC-002 y UC-003, no casos de uso propios. Que el nivel «empleado» solo alcance sus propios datos es SS-F-15, no un caso de uso
- **Integridad de la tabla de categorías:** el portal no guarda copia del empleado (CON-012), así que cada fila de «id de AD → categoría» se verifica contra el directorio antes de escribirse. Sin esa comprobación, una fila huérfana no tendría nada contra lo que reconciliarse

## Use-Case Diagram
```plantuml
@startuml
title Portal del Empleado — frontera del sistema, actores y casos de uso

left to right direction
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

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
EMP --> UC010 : lee la categoría;\nno la escribe (FR-009)
RRHH --> UC004
RRHH --> UC005
RRHH --> UC006
RRHH --> UC007
RRHH --> UC008
RRHH --> UC009
RRHH --> UC010

UC003 --> AD : atributos del empleado,\nbajo demanda (CON-006)
UC010 --> AD : comprueba que la persona\nexiste antes de escribir (CON-012)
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
  (FR-010, CON-013, CON-019). Las dos flechas de actor
  son dos ramas del mismo caso de uso, no dos casos.
end note

note right of AD
  AD es el sistema de registro de los atributos del empleado
  (CON-006). El portal no escribe en AD ni copia el dato a su
  base (CON-012, CON-013). UC-010 es la única escritura sobre
  una persona, escribe en la base del portal, y consulta AD
  antes de escribir para no dejar una fila huérfana.
end note

note bottom of KC
  La autenticación (CON-004, CON-005) y los dos niveles de
  permiso derivados de grupos de AD son restricciones
  transversales de la Supplementary Specification,
  no casos de uso.
end note
@enduml
```

**Los dos actores externos son sistemas y no usuarios, y ninguno es un caso de uso.** Keycloak autentica (CON-004, CON-005) y AD es el sistema de registro de los atributos del empleado (CON-006); las dos relaciones se dibujan porque un caso de uso depende de ellas, no porque el portal las gobierne. La autenticación OIDC y los dos niveles de permiso son restricciones de la Supplementary Specification (SS-F-01, SS-F-02, SS-F-15), no casos de uso: ningún actor obtiene valor observable de iniciar sesión, y modelarlo como caso de uso lo convertiría en un proceso con flujo propio que nadie declaró.

**UC-010 tiene dos flechas de actor y sigue siendo un caso de uso.** El Empleado llega a la ficha del directorio y lee la categoría porque FR-009 la enumera entre los campos; solo RRHH la escribe porque FR-010 reserva la escritura a ese nivel. Son dos ramas del mismo proceso sobre la misma pantalla, y separarlas produciría dos especificaciones que divergirían en cuanto una cambiara. UC-004 tiene la misma forma con sus dos escenarios.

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

| ID | Caso de uso | Actor primario | Origen | Disparador | Resultado observable | Precondición | Prioridad | Volatilidad | Restricciones declaradas |
|---|---|---|---|---|---|---|---|---|---|
| UC-001 (UC01) | Fichar Entrada/Salida | Empleado | FR-001, FR-011 | El empleado pulsa el botón de fichar en su página principal | Queda registrada una marca de entrada o salida con la hora en que el empleado pulsó el botón, y el empleado la ve confirmada | Sesión OIDC válida; el navegador alcanza el portal | Must | Low — la regla que fija el sello y el techo del reintento es declarada | CON-021, CON-022, CON-002, CON-004 |
| UC-002 (UC02) | Leer Noticias | Empleado | FR-004, FR-012 | El empleado abre la página principal o filtra por categoría | El empleado ve las noticias ordenadas por fecha, la destacada en el banner y las de la categoría que eligió | Sesión OIDC válida | Must | Medium — el catálogo es un conjunto cerrado de cuatro valores que fija el diseño a medida (CON-019) y cierra SS-F-09; un quinto valor es un cambio de alcance decidido por el stakeholder. Lo que varía entre clientes es cuáles son sus valores, no quién puede ampliarlo | CON-004, CON-019 |
| UC-003 (UC03) | Buscar Compañeros en el Directorio | Empleado | FR-009, FR-012 | El empleado introduce un nombre, un departamento, una oficina o una categoría | El empleado ve las entradas de sus compañeros con teléfono y email, y localiza el dato que buscaba | Sesión OIDC válida; el portal alcanza AD | Must | High — los criterios de búsqueda y los atributos proyectados dependen de lo que AD tenga relleno en cada oficina, y difieren hoy entre ellas | CON-006, CON-012, CON-013, CON-019 |
| UC-004 | Consultar Fichajes | Empleado, Administrador de RRHH | FR-001 | El actor abre el histórico de fichajes | El empleado ve sus fichajes del mes en curso; RRHH ve los que pide de cualquier empleado. Una petición del nivel «empleado» sobre otra persona se rechaza | Sesión OIDC válida | Must | Low | CON-021, CON-004 |
| UC-005 | Publicar Noticia | Administrador de RRHH | FR-005, FR-008 | RRHH envía el formulario de una noticia nueva | La noticia queda publicada, visible para los empleados y con su rastro de autoría y marca de tiempo | Nivel de permiso «RRHH» | Must | Medium — el catálogo de categorías y el conjunto de campos del formulario los fija el diseño a medida (CON-019) y no la regla de publicación; el catálogo está cerrado por SS-F-09 y un quinto valor es un cambio de alcance | NFR-003, CON-019 |
| UC-006 | Editar Noticia y su Destacado | Administrador de RRHH | FR-006, FR-008 | RRHH abre una noticia publicada y cambia algo | La noticia queda con el contenido nuevo y la edición queda auditada con autor y marca de tiempo | Nivel de permiso «RRHH»; la noticia existe y está publicada | Must | Low — la regla de que cada edición conserva su propio rastro es declarada | NFR-003, CON-019 |
| UC-007 | Despublicar Noticia | Administrador de RRHH | FR-007 | RRHH indica que una noticia deja de mostrarse | La noticia desaparece de la vista del empleado y el registro se conserva con su rastro | Nivel de permiso «RRHH»; la noticia está publicada | Must | Low — despublicar oculta y nunca borra, y el registro se conserva | NFR-003, CON-018 |
| UC-008 | Exportar Informe Mensual de Fichajes en CSV | Administrador de RRHH | FR-002 | RRHH pide el informe de un mes natural | RRHH descarga un CSV que cubre de las 00:00 del primer día a las 23:59:59 del último, en hora local de Europe/Madrid | Nivel de permiso «RRHH» | Must | Medium — las columnas del fichero no las fija ningún requisito declarado, y quien lo consuma puede pedirlas distintas | CON-021, CON-018 |
| UC-009 | Corregir o Insertar un Fichaje | Administrador de RRHH | FR-003 | RRHH decide corregir una marca o insertar la que falta | El fichaje queda corregido o insertado, con autor, marca de tiempo del acto, valor anterior y motivo | Nivel de permiso «RRHH»; un empleado no puede alcanzarlo | Must | Low — la forma del rastro la fija NFR-003 | NFR-003, CON-022 |
| UC-010 | Asignar la Categoría de un Trabajador | Administrador de RRHH (el Empleado lee la categoría y no la escribe) | FR-010 | RRHH elige una categoría, o deja el campo vacío, en la pantalla del directorio | La categoría queda guardada contra el identificador de AD de esa persona, con su rastro de autoría y marca de tiempo. Sus dos rechazos —identificador que no resuelve y AD que no responde— no escriben nada y se distinguen entre sí | Nivel de permiso «RRHH»; el empleado existe en AD y su id de AD se ha resuelto | Must | High — los cuatro valores del catálogo y la posibilidad de dejarlo vacío los fija el diseño a medida, y es el único dato de una persona que el portal posee | CON-012, CON-013, CON-019, NFR-003 |

**Casos de uso arquitectónicamente significativos.** UC-001 obliga a decidir dónde se sella la marca y cómo se rechaza un duplicado (CON-021, FR-011, AC-005). UC-003 obliga a decidir cómo se proyecta un dato que no se copia y qué se muestra cuando falta (CON-012, R001). UC-009 obliga a decidir la forma del rastro de auditoría que NFR-003 exige. Los tres están especificados en Use-Case Specifications, junto con los otros siete.

**La columna «Volatilidad» no decide la arquitectura; informa al Designer.** Responde a dos preguntas: ¿cambiaría este caso de uso para el mismo cliente con el tiempo?, ¿difiere hoy entre clientes? Un caso de uso `High` obliga a que su comportamiento quede encapsulado en un componente propio, de modo que el cambio no se propague. Ninguno de los diez es `High` por su regla de negocio: las cinco reglas que gobiernan el comportamiento están declaradas como restricción con identificador, así que un cambio de regla es un cambio de alcance.

**La razón escrita en las tres filas `Medium` es la que el alcance sostiene.** UC-002 y UC-005 no justifican su nivel con una ampliación del catálogo: SS-F-09 cierra los cuatro valores —General, RRHH, IT, Eventos— y declara expresamente que un quinto valor es un cambio de alcance que decide el stakeholder, no una decisión del equipo ni de RRHH desde la pantalla. Lo que varía es cuáles son esos valores entre clientes, y por eso el catálogo se mantiene en un único punto de definición. UC-008 varía por la forma del fichero, que ningún requisito declarado fija.

```plantuml
@startuml
title Reparto de volatilidad de los diez casos de uso y que debe el Designer mantener separable
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Low — 5: el comportamiento lo fija la regla declarada" {
  usecase "UC-001 Fichar Entrada/Salida" as U1
  usecase "UC-004 Consultar Fichajes" as U4
  usecase "UC-006 Editar Noticia y su Destacado" as U6
  usecase "UC-007 Despublicar Noticia" as U7
  usecase "UC-009 Corregir o Insertar un Fichaje" as U9
}

package "Medium — 3: depende del catalogo de categorias o de la forma de presentacion" {
  usecase "UC-002 Leer Noticias" as U2
  usecase "UC-005 Publicar Noticia" as U5
  usecase "UC-008 Exportar Informe Mensual en CSV" as U8
}

package "High — 2: depende del conjunto de valores, no de la regla" {
  usecase "UC-003 Buscar Companeros en el Directorio" as U3
  usecase "UC-010 Asignar la Categoria de un Trabajador" as U10
}

package "Donde se encapsula lo volatil" {
  component "COMP-003\nDirectorio y categoria" as C3
  component "Catalogo de categorias\nun unico punto de definicion" as CAT
}

U3 --> C3
U10 --> C3
U2 ..> CAT
U5 ..> CAT
U8 ..> CAT

note bottom of C3
  Lo que varia entre oficinas es que atributos de AD
  estan rellenos, y lo que varia en el catalogo son
  sus valores: ninguno de los dos es la regla.
end note

note bottom of U1
  Ningun caso de uso es High por su regla: las cinco
  reglas que gobiernan el comportamiento tienen
  identificador declarado, asi que un cambio de regla
  es un cambio de alcance.
end note
@enduml
```

**UC-003 y UC-010 son `High` porque lo que varía es el conjunto de valores, no el proceso.** En UC-003, qué atributos de AD están rellenos en cada oficina —R001 es exactamente eso—; en UC-010, los cuatro valores del catálogo de categorías que fija el diseño a medida. El Architect encapsula ambos en COMP-003 y el Designer mantiene el catálogo en un único punto de definición. Los tres `Medium` —UC-002, UC-005 y UC-008— dependen del mismo catálogo o de la forma de presentación, y se encapsulan donde ya están.

**Mecanismos transversales, no casos de uso.** La autenticación OIDC (CON-004, CON-005) y los dos niveles de permiso derivados de grupos de AD se declaran como restricciones en la Supplementary Specification y se incluyen desde cada caso de uso; que el nivel «empleado» solo alcance sus propios datos es SS-F-15, no un caso de uso. FR-011 (reintento del fichaje) y FR-012 (aviso de sin conexión) no son casos de uso propios: el primero es comportamiento de UC-001 y el segundo de UC-002 y UC-003.

**Sin caso de uso de arranque, consulta de estado ni carga inicial.** Nada del alcance declara una operación administrativa de siembra, un panel de estado del sistema ni una pantalla de bienvenida con casos de uso propios. El portal arranca vacío y registra desde el arranque en adelante (CON-018); no hay nada que cargar ni que diagnosticar desde la interfaz.

**El directorio y las noticias se leen igual para los dos actores.** Solo el nivel «RRHH» alcanza UC-005, UC-006, UC-007, UC-008 y UC-009, y solo ese nivel escribe en UC-010. Sobre UC-002 y UC-003 no hay ninguna diferencia de comportamiento entre empleado y RRHH: ambos leen, ninguno escribe en esas dos desde su rol de lectura.

**Un caso de uso con dos ramas de actor no son dos casos de uso.** UC-004 declara dos escenarios sobre el mismo proceso —el empleado consulta lo suyo, RRHH consulta lo de cualquiera—, y UC-010 declara dos ramas sobre la misma pantalla: el Empleado lee la categoría porque FR-009 la enumera entre los campos de la ficha, y solo RRHH la escribe porque FR-010 reserva la escritura a ese nivel. Separar cualquiera de los dos produciría dos especificaciones del mismo proceso que divergirían en cuanto una cambiara.

**El cuarto criterio del directorio.** FR-009 nombra tres criterios de búsqueda —nombre, departamento y oficina— y el diseño a medida añade un cuarto control, el filtro por categoría del trabajador (CON-019). No es una capacidad nueva: filtra sobre un campo que el propio portal posee (FR-010) en lugar de proyectar de AD, y no añade actor ni resultado observable. Se implementa porque el diseño es obligatorio, y el Tester lo cubre además de los tres criterios que FR-009 enumera. Queda escrito aquí para que el cuarto control llegue al código con su origen a la vista y no como una decisión tomada en la pantalla.

## Use-Case Specifications
Los diez casos de uso están especificados. Cada bloque lleva su ficha de campos —actor, origen, disparador, precondición y postcondiciones—, su diagrama de actividad con el flujo principal, los flujos alternativos y las excepciones, y las reglas de negocio que lo gobiernan. El diagrama es el flujo: el texto de cada bloque enuncia solo lo que un diagrama de actividad no puede decir, que son las precondiciones, las postcondiciones y la regla declarada que fija el desenlace.

**Cómo se lee esta sección.** Los diez bloques van precedidos de su título «UC-NNN — Nombre» y cada uno se lee solo: no hay dependencia de orden entre ellos. Al final cierran tres bloques: «Storyboards de interfaz — flujos que el stakeholder valida», que dibuja el estado visible de cada pantalla; «Confirmación de las aristas `Realizes` de COMP-004, COMP-005, COMP-006, INT-001 e INT-002», que contrasta las **diecisiete** aristas que este modelo declara contra el contrato vigente de cada elemento, una fila por arista; y «Lo que las tres especificaciones toman del contrato vigente», que fija qué cláusula de UC-001, UC-004 y UC-009 sostiene cada propiedad que `ADR-007` y `ADR-008` cambiaron.

**Un flujo alternativo sin diagrama es un flujo que el Tester no ve.** Cada rama que no es el camino feliz aparece en el diagrama de su caso de uso con su condición a la vista; ninguna vive solo en este texto. Eso incluye las excepciones que no son errores —un mes sin fichajes, un directorio con un atributo vacío, un reintento que devuelve la marca ya guardada— porque un caso de uso que solo dibuja el camino feliz deja al Tester sin el desenlace que tiene que verificar.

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
