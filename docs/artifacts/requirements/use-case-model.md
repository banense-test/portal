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

### UC-001 — Fichar Entrada/Salida

| Campo | Valor |
|---|---|
| Actor primario | Empleado |
| Origen | FR-001 (fichar), FR-011 (reintento durante un corte de red) |
| Disparador | El empleado pulsa el botón único de fichar en la página principal |
| Precondición | Sesión OIDC válida con sus credenciales corporativas; el navegador alcanza el portal |
| Postcondición de éxito | Queda registrada **una** marca de entrada o de salida con la hora en que el empleado pulsó el botón, y el empleado ve esa hora confirmada |
| Postcondición de fallo | La pulsación permanece en `localStorage` mientras dure el reintento; pasado el techo de 5 minutos el portal deja de reintentar y el fichaje se resuelve a mano por RRHH, fuera del portal |
| Reglas de negocio | CON-021 (la marca es la hora del clic, enviada por el cliente), CON-022 (techo de 5 minutos), SS-F-08 (el fichaje **no** produce registro de auditoría), ADR-008 (el tipo de botón se decide en COMP-004) |

**Lo que el diagrama no puede decir.** La clave de idempotencia se genera **por pulsación**, no por sesión ni por día: dos pulsaciones distintas del mismo empleado llevan claves distintas y producen dos marcas, porque son dos actos. Un reintento de la misma pulsación lleva la misma clave y devuelve la marca ya guardada. El instante sellado se conserva a través del reintento sin recalcularse, así que una marca que entra a las 08:59 y se confirma a las 09:03 queda sellada a las 08:59. El portal no escribe ningún registro de auditoría en este camino: NFR-003 no enumera el fichaje entre las acciones auditadas y la marca es ya su propio registro.

**El estado del día, el tipo de botón, su texto y su clase llegan resueltos desde COMP-004 (ADR-008).** La página los pinta y no los calcula: es `COMP-004` el único sitio donde se decide qué botón se ofrece y cómo se rotula, junto al punto donde se convierte a Europe/Madrid. La consecuencia es la que hace verificable SS-U-06 —«el texto y el color del botón dicen el estado del día»— sin que la vista tenga que derivar nada del instante crudo.

**La página no lee ningún claim.** El sujeto y el nivel de permiso llegan resueltos por `INT-001`, que los deriva de un token ya validado (ADR-007). Un token válido sin claim de grupo sigue siendo un empleado que puede fichar: el nivel resultante es `Empleado` y no un error. Que la capa visual no lea el claim no es una preferencia de estilo, es lo que mantiene a `INT-001` como único punto de derivación del nivel.

```plantuml
@startuml
title UC-001 Fichar Entrada/Salida — flujo principal, alternativas y excepciones (FR-001, FR-011, CON-021, CON-022, ADR-008)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado|
start
:abre la pagina principal;
|API del portal|
:INT-001 resuelve sujeto y nivel desde un token ya validado;
note right
  La pagina NO lee ningun claim: consume el sujeto
  y el nivel ya resueltos (ADR-007, regla 2 del SAD).
end note
|Empleado|
:ve un unico boton, Fichar Entrada o Fichar Salida,\ncon su tipo, texto y clase ya decididos por COMP-004\nsegun el estado de su dia (FR-001, SS-U-06, ADR-008);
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
| Reglas de negocio | FR-004 (solo lectura, sin comentarios ni reacciones), SS-U-09 (como mucho un banner), SS-F-12 (ninguna promoción automática), SS-F-13 (sin archivo ni caché), SS-F-09 (catálogo cerrado de cuatro valores) |

**Lo que el diagrama no puede decir.** El catálogo de categorías es cerrado —General, RRHH, IT, Eventos— y lo fija el diseño a medida; el equipo no lo amplía y un quinto valor es un cambio de alcance que decide el stakeholder (SS-F-09). No hay paginación histórica ni pantalla de archivo: la lista ordenada por fecha descendente más el filtro de categoría es toda la navegación declarada. El empleado no escribe nada aquí, y por eso este caso de uso no produce registro de auditoría.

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
| Postcondición de éxito | El empleado ve sus fichajes del mes en curso; RRHH ve los del empleado y del periodo que pide. **Cada día llega rendido** —fecha, entrada, salida, horas computadas y estado— y la vista no compone nada |
| Postcondición de fallo | El escenario 1 **rechaza** una petición cuyo empleado no es el sujeto de la sesión; el escenario 2 informa de que el empleado pedido no se resuelve en AD y no presenta un histórico vacío como si el empleado no hubiera fichado |
| Reglas de negocio | SS-F-02 (dos niveles de permiso), SS-F-15 (la acotación por empleado se aplica en la operación), SS-F-08 (la consulta es de solo lectura: no escribe marca ni registro), ADR-008 (el día se rinde desde COMP-004) |

**Lo que el diagrama no puede decir.** Los tres estados de un día los fija la sección «Estados del fichaje en el histórico» de la Supplementary Specification y no este caso de uso. El alcance del empleado es su **mes en curso**, no un histórico abierto a meses anteriores. Qué ve el empleado la mañana siguiente a un día que quedó sin salida es una decisión del stakeholder fuera de este ciclo y este caso de uso no la resuelve: el día simplemente aparece en progreso hasta que RRHH lo corrija con UC-009.

**Cada día llega rendido, y por eso la vista no calcula (ADR-008).** El contrato de `COMP-004` entrega la fecha, la entrada, la salida, las horas computadas, el estado y el tipo, texto y clase de lo que haya que mostrar, ya resueltos para presentación. La especificación pide exactamente eso: «cada día se presenta con su entrada, su salida, las horas computadas y su estado». Lo que el caso de uso no pide —y no debe pedir— es que la vista componga un día a partir de instantes crudos.

**El escenario 1 tiene un desenlace que no es una pantalla vacía (SS-F-15).** Si el empleado pide el histórico de otra persona, la operación rechaza la petición; no devuelve las marcas ajenas ni devuelve una lista vacía que se lea como «no ha fichado». La comprobación se hace comparando el sujeto de la sesión con el empleado que la operación recibe, **dentro de la operación**: una vista que dibuja solo lo propio no acota nada, porque la petición sigue existiendo y cualquier llamada construida a mano la atraviesa. Es el mismo patrón que SS-R-03 fija para AD —una ausencia se informa, no se disfraza— aplicado al caso en que la ausencia es un permiso.

```plantuml
@startuml
title UC-004 Consultar Fichajes — un proceso declarado, dos escenarios (FR-001, SS-F-02, SS-F-15, ADR-008)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado|
start
:abre el historico de fichajes;
|Portal|
:valida la sesion y resuelve el nivel de permiso (SS-F-01, SS-F-02);
if (que nivel?) then (empleado)
  :acota la consulta a su propio id de AD\ny al mes en curso;
  if (el empleado pedido es el sujeto de la sesion?) then (si)
    :lee las marcas del periodo;
  else (no)
    :rechaza la peticion;
    note right
      La acotacion vive en la operacion, no en la
      vista: una pagina que dibuja solo lo propio
      sigue sirviendo la peticion de otro si la
      operacion confia en el argumento (SS-F-15).
    end note
    stop
  endif
else (RRHH)
  :acota la consulta al empleado que pide\ny al periodo que pide;
  :lee las marcas del periodo;
endif
:COMP-004 rinde cada dia ya resuelto para presentacion:\nfecha, entrada, salida, horas computadas y estado (ADR-008);
note right
  La vista pinta lo que recibe y no compone un dia
  a partir de instantes crudos. Completo: las dos
  marcas. En progreso: el dia en curso con entrada
  y sin salida. Corregido: RRHH corrigio o inserto
  la marca y conserva su rastro (UC-009).
end note
:presenta el historico en orden de fecha descendente;
|Empleado|
:lee los fichajes del periodo que le corresponde;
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

**La acotación, en secuencia.** El diagrama de actividad muestra el desenlace; este muestra que la comparación ocurre antes de cualquier acceso a datos y que el rechazo no toca la base.

```plantuml
@startuml
title UC-004 — donde se aplica la acotacion por empleado (FR-001, SS-F-02, SS-F-15)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 170

actor "Empleado" as EMP
participant "Pagina de historico\n(COMP-001)" as WEB
participant "COMP-004\nRegistro de Fichajes" as FIC
database "PostgreSQL 18" as DB

EMP -> WEB : abre el historico de fichajes
WEB -> FIC : marcasDe(idSolicitado, periodo)
activate FIC
FIC -> FIC : resolver sujeto de la sesion y nivel de permiso
FIC -> FIC : comparar sujeto y argumento en la operacion
alt nivel = empleado y idSolicitado distinto del sujeto
  FIC --> WEB : rechazo de la peticion
  note right of FIC
    Ninguna lectura de la base en esta rama: el
    rechazo ocurre antes de tocar el almacen.
  end note
  WEB --> EMP : no se le presenta el historico de otro
else nivel = empleado y idSolicitado es el sujeto
  FIC -> DB : SELECT de las marcas propias del mes en curso
  DB --> FIC : marcas
  FIC --> WEB : dias ya resueltos para presentacion (ADR-008)
  WEB --> EMP : su historico del mes en curso
else nivel = RRHH
  FIC -> DB : SELECT de las marcas del empleado y periodo pedidos
  DB --> FIC : marcas
  FIC --> WEB : dias ya resueltos para presentacion
  WEB --> EMP : el historico del periodo pedido
end
deactivate FIC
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
| Reglas de negocio | SS-F-09 (validación de título, cuerpo, fecha y categoría, y catálogo cerrado de cuatro valores), NFR-003 (publicar es acción auditada), SS-F-12 (ninguna promoción automática), SS-U-09 (como mucho un banner) |

**Lo que el diagrama no puede decir.** Marcar una noticia como destacada **sustituye** a la que lo estaba, en la misma transacción; el banner muestra la que RRHH marcó en último lugar y ninguna más. La fecha de la noticia la introduce RRHH y no se restringe al pasado ni al futuro. La validación no comprueba el contenido editorial del cuerpo, no mide su longitud y no impone un formato: ningún requisito declarado fija un tamaño máximo, y una cifra puesta aquí sería un umbral que nadie declaró. El catálogo de categorías está cerrado por SS-F-09: un quinto valor no lo añade el equipo ni RRHH desde la pantalla.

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
if (titulo, cuerpo, fecha y categoria no estan vacios\ny la categoria pertenece al catalogo cerrado?) then (si)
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
| Postcondición de fallo | Sin motivo, o con un empleado que no se resuelve en el directorio, la operación se rechaza y no se escribe ni marca ni registro |
| Reglas de negocio | NFR-003 (la única acción con valor anterior y motivo), SS-R-08 (atomicidad de acción y rastro), SS-F-02 (un empleado no alcanza este caso de uso) |

**Lo que el diagrama no puede decir.** Es la **única** ruta del portal que escribe marca y rastro juntos, y esa exclusividad es la que hace alcanzable la transacción única: el fichaje normal del empleado escribe una sola marca y ningún registro. El empleado no corrige su propio fichaje: se lo pide a RRHH. Este caso de uso es el desenlace de un día que quedó sin salida más allá del techo de reintento de CON-022.

**El empleado se resuelve en el directorio antes de abrir la transacción.** Un identificador que no resuelve a una persona en AD se rechaza sin escribir ni la marca ni el registro de corrección: un rastro de un acto sobre nadie es lo que NFR-003 existe para impedir, y la tabla de categorías no tendría contra qué repararlo (CON-012). El rechazo ocurre fuera de la transacción porque no hay nada que revertir, y por eso la precondición del bloque —«el empleado existe en AD y su id se ha resuelto»— es una condición que la operación comprueba y no una suposición de la pantalla.

**La marca vigente y su valor anterior se leen dentro de la transacción.** El valor anterior que el rastro guarda es el que tenía la marca en el instante de la corrección, no el que la pantalla mostraba al abrirse: si otro administrador corrigió el día entre la apertura y el envío, el rastro conserva lo que de verdad se sustituyó.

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
:resuelve el empleado en el directorio;
if (AD no responde?) then (si)
  :rechaza: el empleado no se ha podido resolver;
  note right
    No se escribe ni la marca ni el registro:
    el rechazo ocurre antes de abrir la
    transaccion porque no hay nada que
    revertir. Una correccion sobre nadie no
    es un acto que auditar (CON-012, NFR-003).
  end note
  stop
else (no)
  if (el identificador resuelve a una persona?) then (no)
    :rechaza: no hay tal empleado en el directorio;
    stop
  else (si)
    if (el motivo no esta vacio?) then (si)
      :captura el valor anterior de la marca\ndentro de la transaccion;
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
      :rechaza e indica que el motivo es obligatorio;
      stop
    endif
  endif
endif
@enduml
```

**La transacción única de UC-009, en secuencia.** El diagrama de actividad muestra qué escribe; este muestra en qué orden y dónde cae la frontera de la transacción, que es lo que el Designer refina y el Tester verifica.

```plantuml
@startuml
title UC-009 — la unica ruta del portal que escribe marca y rastro en la misma transaccion (SS-R-08, SS-F-08, NFR-003)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 170

actor "Administrador\nde RRHH" as RRHH
participant "Pagina de historico\n(COMP-001)" as WEB
participant "COMP-004\nRegistro de Fichajes" as FIC
participant "COMP-003\nDirectorio" as DIR
participant "COMP-006\nRastro de Auditoria" as AUD
database "PostgreSQL 18" as DB

RRHH -> WEB : corregir o insertar una marca, con motivo
WEB -> FIC : corregir(idAD, dia, tipo, motivo)
activate FIC
FIC -> FIC : verificar nivel de permiso RRHH
FIC -> DIR : resolver el empleado por su id de AD
alt el identificador no resuelve, o AD no responde
  DIR --> FIC : sin persona resuelta
  FIC --> WEB : rechazo, sin abrir transaccion
  note right of FIC
    Ni marca ni registro: el rechazo ocurre antes
    de la transaccion porque no hay nada que
    revertir (CON-012, NFR-003).
  end note
else el empleado resuelve
  DIR --> FIC : la persona existe en el directorio
  FIC -> DB : BEGIN
  FIC -> DB : leer la marca vigente
  DB --> FIC : valor anterior (o ausencia)
  FIC -> DB : UPDATE o INSERT de la marca
  FIC -> AUD : registrarCorreccionDeFichaje(autor, instante, marca, valorAnterior, motivo)
  activate AUD
  AUD -> DB : INSERT del registro
  deactivate AUD
  FIC -> DB : COMMIT
  FIC --> WEB : marca corregida
end
deactivate FIC
WEB --> RRHH : el dia queda completo, con su rastro

note over FIC, AUD
  Marca y rastro van juntos o no van. La transaccion
  la abre COMP-004, no la capa visual ni COMP-006: si
  el registro de auditoria falla, la marca no se
  confirma. Un rastro a medias no es un rastro.
end note

note over AUD
  Dos operaciones con firma distinta. Esta es la de
  correccion y solo UC-009 la llama. Las otras cuatro
  rutas auditadas llaman registrarAccion(actor,
  instante, accion, elemento), que no tiene ni valor
  anterior ni motivo.
end note

note over FIC
  Un fichaje normal del empleado NO pasa por aqui:
  escribe una sola marca y ningun registro de auditoria
  (SS-F-08). Es el unico camino con umbral de 1 segundo
  y no admite una segunda escritura.
end note
@enduml
```

### UC-010 — Asignar la Categoría de un Trabajador

| Campo | Valor |
|---|---|
| Actor primario | Administrador de RRHH. El Empleado alcanza la pantalla y no la operación: la ficha le presenta la categoría como dato de solo lectura |
| Origen | FR-010 (solo RRHH; desde la propia pantalla del directorio; se audita) |
| Disparador | RRHH elige una categoría, o deja el campo vacío, en la pantalla del directorio |
| Precondición | Nivel de permiso «RRHH»; el empleado existe en AD y su id de usuario se ha resuelto |
| Postcondición de éxito | La categoría queda guardada contra el identificador de AD de esa persona, en la base del portal, con su rastro de autoría y marca de tiempo |
| Postcondición de fallo | **Dos rechazos distintos, ninguno de los cuales escribe nada**: el identificador no resuelve a una persona, o AD no responde y el portal no ha podido comprobarlo. En los dos casos no se escribe ni la categoría ni el registro de auditoría, porque un rechazo no es un acto que auditar |
| Reglas de negocio | CON-012 (el portal guarda únicamente «id de AD → categoría»), SS-F-05 y SS-F-11 (no se escribe en AD ni se edita ningún otro campo), SS-F-03 (la categoría no es un permiso), NFR-003 (acción auditada), SS-F-14 (los dos rechazos se distinguen) |

**Lo que el diagrama no puede decir.** Los cuatro valores del catálogo —tiempo completo, tiempo parcial, contratista, becario— los fija el diseño a medida y el campo admite quedar vacío; un quinto valor es un cambio de alcance, no una decisión de diseño. Es la única escritura que el portal hace sobre una persona, y va a la base del portal. Ninguna regla del portal lee la categoría para decidir un permiso: es un atributo que RRHH escribe y todo el mundo lee.

**La comprobación de existencia precede a la escritura, y su razón es CON-012.** El portal no guarda copia del empleado, así que una fila de categoría escrita contra un identificador sin verificar sobrevive a cualquier corrección posterior y nadie puede saber a quién pertenece: no hay tabla de empleados contra la que repararla. Por eso la asignación consulta el directorio antes de abrir la transacción, y el rechazo no deja rastro de auditoría. La comprobación no es una validación de formulario: es la única forma en que la tabla de categorías conserva la propiedad de que cada una de sus filas apunta a una persona que existe.

**Los dos rechazos no significan lo mismo y no comparten mensaje (SS-F-14).** Un rechazo por identificador que no resuelve significa que esa persona no está en el directorio y RRHH debe revisar a quién se refiere. Un rechazo porque AD no responde significa que el portal no ha podido comprobarlo y la misma asignación puede funcionar más tarde. Con un texto común, un corte de AD se lee como una baja y RRHH la comunica. La diferencia está en lo que el actor hace a continuación, no en lo que el portal escribe: en los dos casos, nada.

**La rama de solo lectura no es una degradación de la pantalla, es el alcance.** El Empleado ve la categoría porque FR-009 la enumera entre los campos de la ficha; no la cambia porque FR-010 reserva la escritura a RRHH. El caso de uso dibuja las dos ramas para que el Tester verifique que un Empleado no alcanza la escritura ni por la pantalla ni por la operación (SS-F-02), y no solo que el control no se le pinte.

```plantuml
@startuml
title UC-010 Asignar la Categoria de un Trabajador — flujo principal, alternativas y excepciones (FR-010, NFR-003, CON-012, SS-F-14)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

|Empleado o Administrador de RRHH|
start
:busca al companero en el directorio (UC-003);
|Pagina del directorio|
:proyecta su ficha desde AD,\ncon el id de usuario de AD resuelto (CON-012);
if (pantalla en modo lectura?) then (si, el actor es Empleado)
  :muestra la categoria como dato de solo lectura;
  note right
    Es la unica escritura que el portal hace
    sobre una persona, y la alcanza solo el
    nivel RRHH (SS-F-02, SS-F-05).
    A un Empleado el control ni se le ofrece.
  end note
  stop
else (no, el actor es RRHH)
  :muestra la categoria actual, o vacia,\ny ofrece asignarla o dejarla vacia;
endif
|Administrador de RRHH|
:elige una categoria del catalogo\n(tiempo completo, tiempo parcial, contratista, becario)\no deja el campo vacio (FR-010);
|Pagina del directorio|
:verifica el nivel de permiso RRHH (SS-F-02);
:consulta el directorio por ese id antes de escribir;
if (AD responde?) then (no)
  :rechazo 1 — el directorio no esta disponible ahora mismo;
  :invita a reintentar la misma asignacion mas tarde;
  note right
    No significa que el empleado no exista.
    Confundir los dos rechazos comunica a RRHH
    una baja que no ha ocurrido (SS-F-14).
  end note
else (si)
  if (el identificador resuelve a una persona?) then (si)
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
    :rechazo 2 — no hay tal empleado en el directorio;
    :invita a revisar a que persona se refiere;
  endif
endif
:no se escribe la categoria;
:no se escribe el registro de auditoria;
note right
  Los dos rechazos convergen aqui y solo aqui. Un
  rechazo no es un acto: NFR-003 audita la asignacion,
  no el intento. Una fila escrita contra un
  identificador sin verificar no se puede reparar
  despues, porque el portal no guarda copia del
  empleado (CON-012).
end note
stop
@enduml
```

**La comprobación de existencia, en secuencia.** El diagrama de actividad muestra qué se escribe; este muestra dónde cae la consulta al directorio y por qué ningún rechazo deja rastro.

```plantuml
@startuml
title UC-010 — resolver la persona antes de escribir (FR-010, CON-012, NFR-003, SS-F-14)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 170

actor "Administrador\nde RRHH" as RRHH
participant "Pagina del directorio\n(COMP-001)" as WEB
participant "COMP-003\nDirectorio y categoria" as DIR
participant "COMP-006\nRastro de Auditoria" as AUD
database "PostgreSQL 18" as DB

RRHH -> WEB : elige una categoria, o deja el campo vacio
WEB -> DIR : asignarCategoria(idAD, categoria)
activate DIR
DIR -> DIR : verificar nivel de permiso RRHH
DIR -> DIR : consultar el directorio por ese idAD
alt AD no responde
  DIR --> WEB : rechazo 1 — directorio no disponible
  WEB --> RRHH : «el directorio no esta disponible ahora mismo»
else AD responde y el identificador no resuelve
  DIR --> WEB : rechazo 2 — no hay tal empleado
  WEB --> RRHH : «no hay tal empleado en el directorio»
else AD responde y el identificador resuelve
  DIR -> DB : BEGIN
  DIR -> DB : INSERT o UPDATE del par idAD -> categoria
  DIR -> AUD : registrarAccion(autor, instante, accion, idAD)
  activate AUD
  AUD -> DB : INSERT del registro
  deactivate AUD
  DIR -> DB : COMMIT
  DIR --> WEB : categoria guardada
  WEB --> RRHH : la ficha muestra la categoria nueva
end

note right of DIR
  Los dos rechazos no abren transaccion: ni categoria
  ni registro de auditoria. Una fila huerfana no se
  puede reparar despues, porque el portal no guarda
  copia del empleado contra la que reconciliarla
  (CON-012).
end note

note over AUD
  Se llama registrarAccion, no registrarCorreccionDeFichaje:
  esta ruta no lleva valor anterior ni motivo, porque
  NFR-003 solo los pide a la correccion de un fichaje.
end note
@enduml
```

**El estado que el actor ve, y el que no debe confundir.** La ficha del directorio es la misma pantalla que UC-003 proyecta; lo único que cambia bajo el nivel «RRHH» es que el campo de categoría es editable. Una categoría vacía es una ausencia legítima y se pinta como tal, no como un error ni como un valor por defecto: es también el estado al que RRHH puede volver, porque FR-010 permite dejarla vacía.

```plantuml
@startuml
title UC-010 · El control de categoria en la ficha del directorio - los estados que el actor puede ver (FR-010, SS-F-02, SS-F-14, SS-U-08)
skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

state "Categoria vacia\nausencia declarada, no un error" as Vacia
state "Categoria con valor\ntiempo completo, tiempo parcial,\ncontratista o becario" as ConValor

[*] --> Lectura : nivel = empleado
Lectura --> Lectura : la categoria se muestra\ncon valor o vacia, sin control

[*] --> Editable : nivel = RRHH y abre una ficha
Editable --> Guardando : elige una categoria\no deja el campo vacio
Guardando --> ConValor : el identificador resuelve\ny la transaccion confirma
Guardando --> Vacia : el identificador resuelve\ny el campo queda vacio
Guardando --> NoDisponible : AD no responde
Guardando --> NoResuelto : el identificador no resuelve en AD
ConValor --> Editable : elige otra categoria
Vacia --> Editable : asigna una categoria
NoDisponible --> Editable : reintenta mas tarde;\nnada se ha escrito
NoResuelto --> Editable : revisa la persona;\nnada se ha escrito

note right of Vacia
  Una categoria vacia es una ausencia declarada:
  FR-010 permite dejarla vacia y el directorio la
  muestra vacia, con el mismo criterio que un
  atributo ausente de AD (SS-U-08).
end note

note bottom of NoDisponible
  Rechazo 1 — el portal no ha podido comprobar la
  persona. NO dice que el empleado no exista: los
  dos rechazos no comparten texto ni apariencia
  (SS-F-14).
end note

note bottom of NoResuelto
  Rechazo 2 — no hay tal empleado en el directorio.
  En los dos rechazos no se escribe ni la categoria
  ni el registro de auditoria (CON-012, NFR-003).
end note

note left of ConValor
  El rastro lleva autor y marca de tiempo, y
  ninguna otra cosa: esta ruta no guarda valor
  anterior ni motivo (NFR-003).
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
