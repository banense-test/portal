## Document Control
- **Phase:** Elaboration
- **Status:** Baseline de Elaboración iteración 2 — las nueve categorías FURPS+ están cubiertas y todo umbral que un caso de uso o un criterio de aceptación consume tiene punto de medida o ausencia declarada
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Alcance de esta iteración:** las nueve categorías están cubiertas y ninguna queda en blanco. Functionality fija el desenlace de la asignación de categoría cuando el identificador de AD no resuelve o cuando AD no responde, y declara que los dos rechazos se distinguen (SS-F-14); fija además que la acotación por empleado de las dos operaciones de lectura de marcas se aplica dentro de la operación y no en la vista (SS-F-15). Performance fija el punto de medida de los dos umbrales de NFR-001 (SS-P-05, SS-P-06), separa los dos regímenes de UC-001 y declara que la asignación de categoría no hereda el umbral de un segundo (SS-P-07). Reliability fija la verificación de AC-005 como cuatro propiedades separadas (SS-R-09), el desenlace del techo agotado (SS-R-10) y el comportamiento de una sesión caducada (SS-R-11). Usability fija cómo se observa cada criterio de aceptación de primer uso (SS-U-10 a SS-U-12) y separa «sin red» de «sin resultados» (SS-U-13)
- **Umbrales:** SS-P-01 a SS-P-03 reproducen los valores declarados en NFR-001 y AC-003. SS-P-04, SS-P-06 y SS-P-07 son ausencias declaradas como tales, no huecos por rellenar: el stakeholder no fijó esos umbrales y el documento no los inventa. SS-R-09 no inventa un umbral nuevo — hace medible el que AC-005 ya declara
- **Regla de auditoría:** SS-F-08 declara la lectura de NFR-003 sobre la que se contrastan los casos de uso y contra la que la arquitectura construye COMP-004 y COMP-006. Un rechazo no es un acto: ninguna de las dos rutas que rechazan escribe registro de auditoría
- **Pregunta fuera de ciclo:** qué ve el empleado la mañana siguiente a un fichaje sin salida no se decide aquí y no se convierte en requisito. SS-R-10 fija solo que el portal no inventa la marca que falta; el estado de la pantalla siguiente no se resuelve en este ciclo

## Functionality
```plantuml
@startuml
title Qué guarda el portal y qué proyecta de AD (CON-012, FR-010, SS-F-05)

skinparam shadowing false
skinparam classAttributeIconSize 0

package "Active Directory — sistema de registro\n(solo lectura, el portal no escribe nunca)" {
  class "Entrada de directorio\n«se lee por LDAP bajo demanda»" as AD <<externo>> {
    + id de usuario de AD
    + nombre
    + puesto
    + departamento
    + oficina
    + email
    + extension
  }
}

package "Base de datos del portal — lo único que posee" {
  class "Categoria del trabajador\n«id de usuario de AD -> categoria»" as CAT {
    + id de usuario de AD
    + categoria : tiempo completo | tiempo parcial | contratista | becario | vacia
    + autor del cambio
    + marca de tiempo del cambio
  }
}

class "Ficha mostrada en el directorio\n(UC-003)" as FICHA <<vista>> {
  + nombre
  + puesto
  + departamento
  + oficina
  + email
  + extension
  + categoria del trabajador
}

AD "1" --> "0..1" CAT : une por id de usuario
AD --> FICHA : se proyecta en tiempo de lectura\nsin copiarse
CAT --> FICHA : se une en tiempo de lectura

note bottom of CAT
  El portal NO guarda copia de nombre, puesto,
  departamento, oficina, email ni extension.
  No hay proceso de sincronizacion ni nada
  que reconciliar (CON-012).
end note

note bottom of FICHA
  Es una proyeccion de lectura, no una tabla.
  Un campo que AD devuelve vacio se muestra
  vacio, y el portal no inventa un valor (SS-U-08, R001).
end note
@enduml
```

### Seguridad y control de acceso

| ID | Requisito | Origen | Restricciones declaradas |
|---|---|---|---|
| SS-F-01 | El portal es cliente OIDC de un Keycloak que corre dentro de la red corporativa. El login consiste en registrar un cliente, redirigir al proveedor, validar el token y leer los roles de sus claims. Nada más | CON-004, CON-005 | CON-004, CON-005 |
| SS-F-02 | Existen exactamente dos niveles de permiso, «empleado» y «RRHH», derivados de la pertenencia a grupos de AD según los claims del token. No hay matriz de roles, ni pantalla de administración de permisos, ni un tercer nivel | Alcance — exclusión del modelo de permisos | CON-004 |
| SS-F-03 | Ningún requisito ni caso de uso lee la categoría del trabajador para decidir un permiso. La categoría es un atributo que RRHH escribe y todo el mundo lee (FR-010) | Alcance — exclusión del modelo de permisos | CON-012 |
| SS-F-04 | El acceso al portal solo es posible desde la red corporativa interna. No hay acceso desde fuera | CON-010 | CON-010 |
| SS-F-05 | El portal no escribe en Active Directory ni edita campos del empleado en ningún sitio. La única escritura sobre una persona es la categoría del trabajador, y va a la base del portal (UC-010) | CON-013, CON-012 | CON-012, CON-013 |
| SS-F-06 | Las credenciales y los valores de conexión —issuer, client id, client secret, host LDAP, cuenta de enlace, base DN— viven en configuración y nunca en código | CON-014 | CON-014 |
| SS-F-07 | El portal se sirve por HTTPS dentro de la red corporativa, con un certificado de servidor emitido por la autoridad de certificación de la corporación. Es la única forma en que el navegador alcanza el portal (SS-I-03) | Decisión del stakeholder, consulta del Deployment Manager en Inception I1 | CON-010 |

**SS-F-07 no abre el portal fuera de la red.** El acceso sigue limitado a la red corporativa (SS-F-04, CON-010) y nada del login cruza la frontera de la corporación (SS-D-06): el certificado lo emite la autoridad de certificación de la corporación, así que el portal no depende de una autoridad pública ni de línea a internet para servir una página. Dónde termina el TLS y cómo se instala y renueva el certificado son operación de Infraestructura (CON-017); este documento declara que el portal se sirve por HTTPS con ese certificado y no fija la topología de terminación, que no es una decisión de requisitos.

### Auditoría

NFR-003 fija qué se audita y con qué campos. La distinción entre los dos grupos es una regla, no una preferencia de diseño, y el Tester la verifica por separado.

| ID | Requisito | Origen |
|---|---|---|
| SS-F-08 | El portal escribe **una** marca de fichaje por pulsación y **ningún** registro de auditoría para el fichaje del empleado. NFR-003 enumera las acciones auditadas y no incluye el fichaje; la marca es ya su propio registro, con el identificador de AD del empleado y la hora del clic (CON-021, SS-R-05). Un registro adicional por pulsación no lo pide ningún requisito declarado y añadiría una segunda escritura al único camino con umbral de un segundo (SS-P-02). La única ruta del portal que escribe marca y rastro juntos es UC-009, en una misma transacción (SS-R-08) | NFR-003, CON-021, FR-003, FR-011 |

| Acción auditada | Casos de uso | Campos obligatorios | Origen |
|---|---|---|---|
| Publicar una noticia | UC-005 | Autor y marca de tiempo | NFR-003 |
| Editar una noticia | UC-006 | Autor y marca de tiempo. Cada edición deja su propio registro: el rastro no puede mostrar solo la versión final de algo que decía otra cosa cuando se leyó | NFR-003, FR-006 |
| Despublicar una noticia | UC-007 | Autor y marca de tiempo. El registro de la noticia se conserva: despublicar la oculta, nunca la borra | NFR-003, FR-007 |
| Cambiar la categoría de un trabajador | UC-010 | Autor y marca de tiempo | NFR-003, FR-010 |
| Corregir o insertar un fichaje | UC-009 | Autor, marca de tiempo del acto, **valor anterior** y **motivo** en texto libre | NFR-003, FR-003 |

Solo la corrección de un fichaje guarda valor anterior y motivo. Añadir esos dos campos a las acciones sobre noticias o a la categoría del trabajador contradice NFR-003.

SS-F-08 es la lectura de NFR-003 que la arquitectura implementa en COMP-004 y COMP-006, y contra la que se contrastan los casos de uso que esos dos subsistemas realizan.

```plantuml
@startuml
title Que produce rastro de auditoria y que no (SS-F-08, NFR-003, CON-021)

skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Acciones auditadas — autor y marca de tiempo" {
  class "UC-005 Publicar noticia" as A1 <<auditada>>
  class "UC-006 Editar noticia" as A2 <<auditada>>
  class "UC-007 Despublicar noticia" as A3 <<auditada>>
  class "UC-010 Cambiar la categoria\nde un trabajador" as A4 <<auditada>>
}

package "La unica accion con valor anterior y motivo" {
  class "UC-009 Corregir o insertar\nun fichaje" as A5 <<auditada>>
}

package "Acto no auditado — la marca es su propio registro (SS-F-08)" {
  class "UC-001 Fichar Entrada/Salida" as N1 <<no auditada>>
}

class "Registro de auditoria\n«forma comun»" as REG <<entity>> {
  + autor
  + marca de tiempo
  + accion
  + elemento afectado
}

class "Registro de auditoria\n«forma de correccion»" as COR <<entity>> {
  + valor anterior
  + motivo
}

class "Marca de fichaje\n«autor y hora del clic»" as MARCA <<entity>> {
  + id de usuario de AD
  + tipo : entrada o salida
  + instante de la pulsacion
}

A1 --> REG
A2 --> REG
A3 --> REG
A4 --> REG
A5 --> REG
A5 --> COR
N1 --> MARCA

note right of N1
  NFR-003 no enumera el fichaje del
  empleado entre las acciones auditadas.
  Anadir un segundo registro por pulsacion
  seria trabajo que nadie declaro, sobre el
  unico camino con umbral de 1 s (SS-P-02).
end note

note bottom of COR
  Solo la correccion o insercion de un
  fichaje anade valor anterior y motivo.
  Ninguna accion sobre noticias ni la
  categoria del trabajador los lleva.
end note
@enduml
```

### Licencias

No aplica. El portal es una aplicación interna construida sobre componentes de código abierto y sobre el parque de Windows Server que ya opera Infraestructura (CON-007). Ningún requisito declarado introduce una licencia nueva que gestionar.

### Categoría del trabajador

Es el único campo de una persona que el portal posee: todo lo demás se proyecta de AD en tiempo de lectura (CON-012). Vive en la base del portal como «id de usuario de AD → categoría» y RRHH la asigna o la deja vacía desde la pantalla del directorio (FR-010, UC-010). No es un permiso y ninguna regla del portal la lee para decidir nada (SS-F-03).

Los valores del campo los fija el diseño a medida, que tiene autoridad sobre la capa visual (CON-019): **tiempo completo, tiempo parcial, contratista, becario**. El campo admite quedar vacío y el directorio lo muestra vacío, con el mismo criterio que un atributo ausente de AD (SS-U-08). El conjunto de valores no se amplía por iniciativa del equipo: un valor nuevo es un cambio de alcance, no una decisión de diseño.

**La categoría solo se escribe contra un identificador que resuelve a una persona.** La asignación consulta el directorio antes de escribir; si el identificador no resuelve, no se escribe ni la categoría ni el registro de auditoría. La razón es CON-012: el portal no guarda copia del empleado, de modo que una fila escrita contra un identificador inexistente sobrevive a cualquier corrección posterior y ya no hay contra qué reconciliarla —no existe tabla de empleados que la repare—. Una fila huérfana no es un dato incompleto: es un dato que nadie puede atribuir. La comprobación no es una validación de formulario y no se satisface validando el formato del identificador en el cliente.

```plantuml
@startuml
title Asignar la categoria de un trabajador exige resolver la persona antes de escribir (FR-010, CON-012, NFR-003)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

start
:el nivel RRHH elige una categoria o deja el campo vacio;
:el id de usuario de AD viene de la ficha ya proyectada (CON-012);
if (el identificador resuelve a una persona en AD?) then (si)
  :abre una transaccion unica;
  :INSERT o UPDATE del par id de usuario de AD -> categoria;
  :INSERT del registro de auditoria con autor y marca de tiempo;
  :COMMIT;
  :la ficha del directorio muestra la categoria nueva;
  stop
else (no)
  :no se escribe la categoria;
  :no se escribe el registro de auditoria;
  note right
    Sin persona resuelta no hay acto que auditar.
    Una fila de categoria huerfana sobrevive a
    cualquier reconciliacion posterior y nadie
    sabria a quien pertenece, porque el portal
    no guarda copia del empleado (CON-012).
  end note
  :el portal informa de que el empleado no se ha resuelto;
  stop
endif
@enduml
```

### Estados del fichaje en el histórico

El histórico del mes en curso (UC-004) presenta cada día del empleado con su marca de entrada, su marca de salida, las horas computadas y un estado. Un día con las dos marcas está completo; el día en curso con la entrada sellada y sin salida está en progreso; un día cuya marca corrigió o insertó RRHH es una marca corregida y conserva su rastro (UC-009, NFR-003).

Un día que quedó sin salida y ya pasó no lo resuelve el portal: RRHH lo corrige o lo inserta a mano (FR-003, CON-022). Qué ve el empleado a la mañana siguiente en esa situación es una decisión del stakeholder que no pertenece a este ciclo, y por eso este documento no la fija ni la convierte en requisito.

### Validación del contenido de una noticia

| ID | Requisito | Origen |
|---|---|---|
| SS-F-09 | Al publicar (UC-005) y al editar (UC-006), el portal valida que el título, el cuerpo y la categoría no están vacíos y que la categoría pertenece al catálogo declarado. Una noticia que no pasa la validación no se publica ni se modifica, y una edición rechazada no produce registro de auditoría: no ocurrió el acto que se audita. La fecha de la noticia la introduce RRHH y no puede quedar vacía | FR-005, FR-006, FR-004 |

**El catálogo de categorías es un conjunto cerrado y sus cuatro valores los fija el diseño a medida.** General, RRHH, IT y Eventos. El diseño a medida está declarado obligatorio y tiene autoridad sobre la capa visual (CON-019), y FR-004 enumera los cuatro valores. Un quinto valor no lo puede añadir el equipo ni RRHH desde la pantalla: es un cambio de alcance y lo decide el stakeholder.

**La validación es la misma en la publicación y en la edición, y esa simetría es el requisito.** Si la edición validara menos que la publicación, una noticia correcta podría quedar con un cuerpo vacío por la puerta de atrás, y el rastro registraría una edición que dejó el registro en un estado que la publicación nunca habría admitido.

**Lo que la validación no hace.** No comprueba el contenido editorial del cuerpo, no mide su longitud y no impone un formato. Ningún requisito declarado fija un tamaño máximo ni un formato del cuerpo, y una cifra inventada aquí sería un umbral que nadie declaró. La fecha de la noticia no se restringe al pasado ni al futuro: FR-005 no lo declara y el portal no lo decide.

### Ausencias declaradas

Una ausencia sin identificador es la que un diseño entusiasta rompe primero, porque nada la cita al revisar. Estas cuatro no describen algo que el portal hace, sino algo que el portal no hace, y cada una se ancla en la exclusión declarada que la sostiene.

| ID | Lo que el portal no ofrece | Origen |
|---|---|---|
| SS-F-10 | El portal no ofrece **borrado físico** de una noticia. Despublicar la oculta y el registro se queda, con su rastro, para la auditoría. No hay acción de borrado en ninguna pantalla ni proceso de purga que retire el registro | FR-007, NFR-003, exclusión del alcance |
| SS-F-11 | El portal **no edita ningún campo del empleado** en ningún sitio, y no escribe en AD. La única escritura sobre una persona es la categoría del trabajador, y va a la base del portal (UC-010) | CON-013, CON-012, SS-F-05 |
| SS-F-12 | El portal **no promociona ninguna noticia por su cuenta**. No hay regla que destaque la más reciente, la más leída, ni fecha de caducidad del banner: RRHH la marca y RRHH la desmarca, y sin ninguna marcada el banner no aparece | FR-005, FR-008, exclusión del alcance |
| SS-F-13 | El portal **no guarda copia local** del directorio ni de las noticias, y no ofrece archivo de noticias más allá de la lista ordenada por fecha descendente con su filtro de categoría. No hay PWA, ni service worker, ni app instalable, ni caché de cliente de otro dato que la pulsación pendiente de fichaje | FR-012, CON-012, exclusión del alcance, SS-D-09 |

**Por qué estas cuatro y no otras.** Cada una es la forma concreta que toma una exclusión que el stakeholder declaró, y las cuatro son las que un diseño razonable introduce sin querer: borrar para «limpiar», editar el teléfono porque el dato está «mal en AD», destacar automáticamente «la más reciente» porque el banner queda vacío, y cachear el directorio «para que vaya más rápido». Las cuatro rompen una regla declarada y ninguna se detecta releyendo el requisito que sí existe.

### Cobertura de las categorías y dónde vive cada regla

El diagrama cierra la categoría: qué regla existe en cada categoría FURPS+ y qué caso de uso cita cada una. Las tres categorías donde un documento de este tipo suele inventar —Performance, Reliability y Supportability— declaran cada una su ausencia con su motivo: SS-P-04 y SS-P-07 acotan el umbral declarado en lugar de extenderlo, SS-P-06 saca el reintento de un umbral que no lo gobierna, SS-R-08 y SS-R-12 declaran lo que el proyecto no posee, y la sección Supportability remite a Infraestructura por CON-016, CON-017 y CON-020 en lugar de fijar un objetivo de disponibilidad que el proyecto no posee.

**Cada criterio de aceptación tiene una regla que lo hace medible, y ninguna de esas reglas inventa un umbral.** Lo que las reglas de esta iteración añaden no son cifras nuevas sino el punto de medida y el desenlace: SS-P-05 y SS-P-06 dicen dónde se mide lo que NFR-001 ya cuantificó; SS-P-07 declara que la asignación de categoría no hereda ese umbral; SS-R-09 convierte AC-005 en cuatro comprobaciones separadas; SS-U-10 a SS-U-12 fijan quién observa y qué invalida la observación; SS-F-14 separa los dos rechazos de la única escritura sobre una persona y SS-F-15 fija dónde es observable que el nivel «empleado» acota. La cifra del stakeholder es la que gobierna en cada caso.

```plantuml
@startuml
title Categorias de FURPS+ cubiertas y donde vive cada regla que un caso de uso cita

allowmixing
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Functionality" {
  class "SS-F-01 SS-F-02 SS-F-03 SS-F-04" as F1 <<seguridad>>
  class "SS-F-05 SS-F-06 SS-F-07" as F2 <<escritura y conexion>>
  class "SS-F-08" as F3 <<auditoria>>
  class "SS-F-09" as F4 <<validacion del contenido de una noticia>>
  class "SS-F-10 SS-F-11 SS-F-12 SS-F-13" as F5 <<ausencias declaradas>>
  class "SS-F-14" as F6 <<los dos rechazos de la asignacion>>
  class "SS-F-15" as F7 <<donde se aplica la acotacion por empleado>>
}

package "Usability" {
  class "SS-U-01 a SS-U-09" as U1 <<que se ve>>
  class "SS-U-10 SS-U-11 SS-U-12" as U2 <<como se observa cada AC>>
  class "SS-U-13" as U3 <<sin red no es sin resultados>>
}

package "Reliability" {
  class "SS-R-01 a SS-R-08" as R1 <<ventana, AD, idempotencia>>
  class "SS-R-09 SS-R-10" as R2 <<AC-005 y techo agotado>>
  class "SS-R-11 SS-R-12" as R3 <<sesion y retencion>>
}

package "Performance" {
  class "SS-P-01 SS-P-02 SS-P-03" as P1 <<umbral declarado>>
  class "SS-P-05 SS-P-06" as P2 <<punto de medida y regimen>>
  class "SS-P-04 SS-P-07" as P3 <<ausencia declarada>>
}

package "Supportability, Design Constraints, Interfaces, Applicable Standards" {
  class "SS-S-01 a SS-S-06" as S1
  class "SS-D-01 a SS-D-09" as D1
  class "SS-I-01 a SS-I-05" as I1
  class "SS-A-01 a SS-A-07" as A1
}

package "Casos de uso que citan una regla" {
  usecase "UC-001 Fichar" as UC001
  usecase "UC-003 Buscar Companeros" as UC003
  usecase "UC-004 Consultar Fichajes" as UC004
  usecase "UC-005 Publicar Noticia" as UC005
  usecase "UC-006 Editar Noticia" as UC006
  usecase "UC-007 Despublicar Noticia" as UC007
  usecase "UC-008 Exportar en CSV" as UC008
  usecase "UC-009 Corregir un Fichaje" as UC009
  usecase "UC-010 Asignar la Categoria" as UC010
}

UC005 ..> F4 : SS-F-09 valida
UC006 ..> F4 : SS-F-09 valida
UC005 ..> F3 : NFR-003
UC006 ..> F3 : NFR-003
UC007 ..> F3 : NFR-003
UC010 ..> F3 : NFR-003
UC010 ..> F6 : SS-F-14 distingue los dos rechazos
UC010 ..> P3 : SS-P-07 declara la ausencia de umbral
UC004 ..> F7 : SS-F-15 acota dentro de la operacion
UC003 ..> R1 : SS-R-03 no disfraza AD caida de lista vacia
UC009 ..> R2 : SS-R-09 verifica AC-005
UC001 ..> P2 : SS-P-06 separa los dos regimenes
UC008 ..> P3 : SS-P-04 declara la ausencia de umbral

note bottom of F5
  Cuatro ausencias con identificador propio.
  Una ausencia sin numero no la cita nadie
  al revisar, y es la que un diseno
  entusiasta rompe primero.
end note

note bottom of F6
  Dos rechazos con consecuencia distinta sobre
  lo que el actor hace despues, y la misma
  consecuencia sobre lo que el portal escribe:
  nada. Un rechazo no es un acto que auditar.
end note

note bottom of F7
  SS-F-02 declara que niveles existen; SS-F-15
  declara donde es observable que un nivel
  acota. Sin la segunda, la primera se cumple
  en el marcado de una pagina y no en el
  sistema.
end note

note bottom of P3
  Dos ausencias declaradas por motivos distintos:
  SS-P-04 porque NFR-001 no nombra la exportacion,
  SS-P-07 porque la asignacion resuelve la persona
  contra AD y no es comparable con la escritura de
  una marca. Ninguna se rellena con una cifra.
end note

note bottom of U2
  Las tres miden con una persona que no ha
  usado el portal y un observador que no
  interviene.
end note

note bottom of R2
  SS-R-09 no inventa un umbral: hace medible
  el que AC-005 ya declara, porque SS-P-06
  saca el reintento del umbral de un segundo.
end note
@enduml
```

### Cuántas noticias pueden estar destacadas a la vez

Como mucho una. Esta sección existe porque la ficha del banner (SS-U-09) declara qué se ve y no cuántas marcas caben, y sin esa respuesta UC-005 y UC-006 no tienen un desenlace que el Tester pueda verificar.

**Los tres enunciados declarados son singulares y coinciden.** FR-004 dice «la noticia destacada aparece con un banner en la parte superior»; FR-008 dice que RRHH «marca manualmente una noticia como destacada» y que puede «quitar el destacado y dejar ninguna»; y el diseño a medida, obligatorio y con autoridad sobre la capa visual (CON-019), dibuja un solo banner con una sola noticia. «Dejar ninguna» sólo es un cambio de estado si la alternativa es «una».

**Y la exclusión declarada cierra la otra lectura.** Prohíbe «regla alguna que destaque una noticia por su cuenta: ni la más reciente, ni la más leída, ni fecha de caducidad del banner». Si dos noticias pudieran estar marcadas a la vez, alguien tendría que elegir cuál ocupa el banner, y esa elección sería precisamente la regla que el alcance excluye. La única lectura que no la exige es que **marcar una noticia como destacada sustituya a la que lo estaba**: el banner muestra la noticia que RRHH marcó en último lugar, y ninguna más.

Tres consecuencias que el Tester verifica:

| # | Consecuencia | Caso de uso |
|---|---|---|
| 1 | Marcar una noticia como destacada retira el destacado de cualquier otra, en la misma transacción | UC-005, UC-006 |
| 2 | Quitar el destacado de la única noticia que lo llevaba deja el banner fuera, y no aparece ninguna otra | UC-006, UC-007 |
| 3 | Despublicar la noticia destacada retira el banner junto con la noticia; el portal no promociona la siguiente | UC-007, UC-002 |

Esto se deriva de tres requisitos declarados y de una exclusión declarada, no de una decisión del equipo: no se eleva al stakeholder como pregunta y no necesita confirmación. Si RRHH necesitara varias noticias en el banner a la vez, sería un cambio de alcance que decide el stakeholder, no un ajuste del equipo.

### Asignación de categoría: los dos rechazos no son el mismo

La asignación de categoría (UC-010) tiene un único desenlace de éxito y **dos de rechazo que no significan lo mismo**. Es la misma distinción que SS-U-13 fija para la lectura del directorio, aplicada a la única ruta del portal que escribe sobre una persona.

| ID | Requisito | Origen |
|---|---|---|
| SS-F-14 | Un rechazo de la asignación por **identificador que no resuelve** y un rechazo por **AD que no responde** se distinguen entre sí: no comparten texto, ni apariencia, ni consecuencia. El primero significa que esa persona no existe en el directorio y RRHH debe revisar a quién se refiere; el segundo significa que el portal no ha podido comprobarlo y la misma asignación puede funcionar más tarde. Ninguno de los dos escribe la categoría ni el registro de auditoría | FR-010, SS-R-03, CON-012, NFR-003 |

**Por qué un solo mensaje de error sería un defecto.** Con un texto común —«no se pudo asignar la categoría»—, un corte de AD se lee como que el empleado no existe, y RRHH comunica a la organización que una persona ha causado baja. La consecuencia no se queda en la pantalla: la categoría es el único dato de una persona que el portal posee, y una lectura equivocada de su rechazo se propaga a cualquier uso que RRHH haga de ella. SS-U-13 resolvió el mismo problema en la lectura; aquí se resuelve en la escritura y por la misma razón.

**Los tres desenlaces, y por qué los tres dejan la tabla de categorías intacta.** El portal no guarda copia del empleado, así que una fila escrita contra un identificador que no se ha podido verificar no tiene contra qué repararse después: no existe tabla de empleados que la reconcilie. La diferencia entre los dos rechazos está en lo que el actor debe hacer a continuación, no en lo que el portal escribe —en los dos casos, nada—.

```plantuml
@startuml
title UC-010 — los tres desenlaces de la comprobacion contra el directorio, y por que ninguno de los dos rechazos escribe (FR-010, CON-012, SS-R-03, SS-F-14)
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

start
:RRHH elige una categoria, o deja el campo vacio;
:el portal consulta el directorio por ese id de usuario de AD;
if (AD responde?) then (no)
  :rechazo 1 — el directorio no esta disponible ahora mismo;
  :invita a reintentar la misma asignacion mas tarde;
  note right
    No significa que el empleado no exista.
    Confundir los dos rechazos comunica a RRHH
    una baja que no ha ocurrido (SS-F-14).
  end note
else (si)
  if (el identificador resuelve a una persona?) then (no)
    :rechazo 2 — no hay tal empleado en el directorio;
    :invita a revisar a que persona se refiere;
  else (si)
    :abre la transaccion unica;
    :escribe el par id de usuario de AD -> categoria;
    :escribe el registro de auditoria con autor y marca de tiempo;
    :COMMIT;
    :la ficha del directorio muestra la categoria nueva;
    stop
  endif
endif
:no se escribe la categoria;
:no se escribe el registro de auditoria;
note right
  Los dos rechazos convergen aqui y solo aqui.
  Un rechazo no es un acto: NFR-003 audita la
  asignacion, no el intento.
end note
stop
@enduml
```

### Acotación por empleado: dónde se aplica SS-F-02 en las dos operaciones de lectura

| ID | Requisito | Origen |
|---|---|---|
| SS-F-15 | El nivel «empleado» solo alcanza sus propios datos. Las dos operaciones de lectura de marcas comparan el sujeto de la sesión con el empleado que reciben como argumento, **dentro de la operación**, y rechazan la petición cuando no coinciden y el nivel no es «RRHH». La acotación no puede residir únicamente en la capa visual: una vista que dibuja solo lo propio sigue sirviendo la petición de otro si la operación confía en el argumento que recibe | SS-F-02, FR-001, NFR-003 |

**Por qué esto es un requisito y no una decisión de diseño.** SS-F-02 declara **qué** niveles existen; SS-F-15 declara **dónde es observable** que un nivel efectivamente acota. Un portal en el que el nivel «empleado» se respeta solo porque la página no pinta el enlace no cumple SS-F-02: la restricción no está en el sistema, está en el marcado de una página, y cualquier petición construida a mano la atraviesa. La diferencia es verificable con una prueba que no toca la interfaz —una petición de lectura con el identificador de otro empleado y la sesión de un empleado— y por eso se puede escribir como criterio.

**Las dos operaciones de lectura son las de UC-004, y no hay una tercera.** Consultar el histórico (UC-004) y cualquier lectura de marcas que lo sirva pasan por la misma acotación. La exportación (UC-008) es de RRHH y no tiene rama de empleado: no necesita la comprobación porque no existe un nivel que pueda llamarla con un identificador ajeno.

```plantuml
@startuml
title UC-004 — donde se aplica la acotacion por empleado, y el rechazo de una peticion ajena (FR-001, SS-F-02, SS-F-15)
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
    La acotacion no puede vivir solo en la vista:
    una vista que pinta solo lo propio sigue
    sirviendo la peticion de otro si la operacion
    confia en el argumento (SS-F-15).
  end note
  WEB --> EMP : no se le presenta el historico de otro
else nivel = empleado y idSolicitado es el sujeto
  FIC -> DB : SELECT de las marcas propias del mes en curso
  DB --> FIC : marcas
  FIC --> WEB : marcas propias
  WEB --> EMP : su historico del mes en curso
else nivel = RRHH
  FIC -> DB : SELECT de las marcas del empleado y periodo pedidos
  DB --> FIC : marcas
  FIC --> WEB : marcas del empleado
  WEB --> EMP : el historico del periodo pedido
end
deactivate FIC
@enduml
```

## Usability
| ID | Requisito | Origen |
|---|---|---|
| SS-U-01 | La capa visual y la estructura de la UI implementan el diseño a medida `docs/inputs/employee-portal-design.html`. Ese diseño tiene autoridad sobre la capa visual, no solo sobre la estructura: el portal lo implementa, no lo rediseña | CON-019 |
| SS-U-02 | Todo el texto de interfaz se redacta en español, y el diseño a medida se implementa con su texto en español | CON-023 |
| SS-U-03 | Un empleado completa un fichaje sin ayuda de RRHH ni del equipo de desarrollo (AC-001) y sin formación previa (AC-004). No hay material de formación en el alcance | AC-001, AC-004 |
| SS-U-04 | Cualquier empleado encuentra el teléfono o el email de un compañero en menos de 10 segundos | AC-003 |
| SS-U-05 | Un Administrador de RRHH publica una noticia sin asistencia técnica | AC-002 |
| SS-U-06 | La página de fichaje muestra un único botón, «Fichar Entrada» o «Fichar Salida», según el estado actual del empleado | FR-001 |
| SS-U-07 | El directorio y las noticias muestran un aviso de «sin conexión» cuando no hay red. No se copia nada en local: sin PWA, sin service worker, sin app instalable, sin caché de cliente | FR-012 |
| SS-U-08 | Un campo del empleado que AD devuelve vacío se muestra vacío. El portal no inventa un valor ni oculta al compañero por ello | FR-009, R001 |
| SS-U-09 | La noticia destacada aparece en un banner en la parte superior. Si RRHH no destaca ninguna, el banner no aparece | FR-004, FR-008 |
| SS-U-10 | AC-001 se observa como una ejecución completa de UC-001 —entrada y salida— por un empleado que no ha usado el portal antes, sin que nadie del proyecto toque la pantalla ni responda una pregunta de uso. Si necesita ayuda, el criterio falla en esa ejecución | AC-001 |
| SS-U-11 | AC-002 se observa como una publicación completa de UC-005 ejecutada por el actor «RRHH» sin que ningún rol del proyecto toque la pantalla ni responda una pregunta de uso. Si necesita asistencia, el criterio falla en esa ejecución | AC-002 |
| SS-U-12 | AC-004 se mide como la proporción de empleados que completa al menos un fichaje sin formación previa sobre los 200 empleados de las 3 oficinas, con verificación final en PR. Lo que el portal debe por su parte es que la ejecución de SS-U-10 no necesite a nadie del proyecto; el porcentaje lo mide el stakeholder sobre la población real | AC-004 |
| SS-U-13 | El aviso de sin conexión aparece **antes** de que el actor concluya que no hay datos: un directorio o una lista de noticias vacía sin aviso se lee como «no hay compañeros» o «no hay noticias», que es una lectura falsa. El criterio de verificación es que el actor distinga «no hay red» de «no hay resultados» sin preguntar | FR-012, SS-R-03 |
| SS-U-14 | Cuando el texto del diseño a medida afirma un comportamiento del sistema, prevalece la regla declarada que lo gobierna y el texto se reescribe para decir lo que ocurre. El diseño conserva su autoridad sobre forma, color, orden y rótulo. Caso que fija la regla: la tarjeta de fichaje del diseño afirma que el registro «is audited with your username and the exact time», mientras NFR-003 no enumera el fichaje entre las acciones auditadas y SS-F-08 fija que el fichaje no produce registro; el texto en español de la página de fichaje no afirma auditoría | CON-019, NFR-003, SS-F-08, SS-U-01 |
| SS-U-15 | El portal implementa las cuatro propiedades de accesibilidad que declara el diseño a medida —contraste AA, foco visible, objetivos de al menos 40 px y operación solo con teclado— y **no conforma con ningún estándar de accesibilidad formal**: no hay nivel WCAG, ni EN 301 549, ni Section 508, y la verificación de la capa visual se limita a esas cuatro propiedades. Decisión del stakeholder, fundada en que el portal es una intranet interna para 200 empleados sobre Chrome y Edge corporativos y en que un nivel de conformidad añadiría prueba y remediación que nadie pidió | CON-019, CON-011 |

**Las tres medidas de usabilidad se observan, no se estiman.** AC-001, AC-002 y AC-004 no se satisfacen con una pantalla que «parece clara»: cada una se verifica con un participante que no ha usado el portal y un observador que no interviene. La diferencia importa porque la ayuda del equipo es invisible en el registro y convierte en cumplido un criterio que no lo está. El diagrama fija qué cuenta como ejecución válida y qué la invalida.

```plantuml
@startuml
title Prueba de primer uso — como se observa AC-001, AC-002 y AC-004 (SS-U-10, SS-U-11, SS-U-12)
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

|Observador|
start
:recluta al participante entre los empleados\nde las 3 oficinas;
:no le da instruccion previa\ny no le entrega material de formacion;
note right
  El alcance no declara material de formacion:
  si hiciera falta, el criterio habria fallado
  (SS-U-03, AC-004).
end note
:no toca la pantalla ni responde preguntas de uso;
|Participante|
:abre el portal por primera vez;
if (necesita ayuda para fichar?) then (si)
  |Observador|
  :AC-001 y AC-004 fallan en esa ejecucion;
  note right
    La ayuda la presta alguien del proyecto:
    eso es exactamente lo que el criterio niega.
  end note
  stop
else (no)
  |Participante|
  :pulsa el boton de fichar y ve la confirmacion;
  |Observador|
  :AC-001 se cumple: ficha entrada y salida\nsin ayuda de RRHH ni del equipo (SS-U-10);
  :registra el participante como completado;
  stop
endif

|Administrador de RRHH|
start
:recibe la pantalla de publicar sin sesion de formacion;
if (publica una noticia sin preguntar nada\nal equipo?) then (si)
  |Observador|
  :AC-002 se cumple (SS-U-11);
  note right
    AC-004 mide el 80 % sobre los 200 empleados
    de las 3 oficinas, y su verificacion final es
    en PR con empleados reales. Lo que el portal
    debe por su parte es que ninguna de estas
    ejecuciones necesite a nadie del proyecto
    (SS-U-12).
  end note
  stop
else (no)
  |Observador|
  :AC-002 falla en esa ejecucion;
  stop
endif
@enduml
```

**SS-U-14 no rebaja la autoridad del diseño: la reparte por materia.** CON-019 hace obligatorio el diseño a medida y le da autoridad sobre la capa visual. Un texto de ese mismo fichero que afirma un comportamiento del sistema no es capa visual: es una afirmación sobre lo que el portal hace, y la fija el alcance declarado. Sin la regla, el Implementer traduce al español una frase que promete una auditoría que NFR-003 no pide y SS-F-08 prohíbe, y el defecto no se detecta hasta que alguien audita.

**SS-U-15 es un techo de verificación, no un mínimo de accesibilidad.** El Tester comprueba las cuatro propiedades y nada más; la revisión de la capa visual no abre hallazgos por criterios de un estándar que nadie declaró, y el Implementer no dedica trabajo a remediar conformidad formal. Las cuatro propiedades se apoyan en el diseño obligatorio, que las escribe en su propia cabecera, y en los dos navegadores corporativos sobre los que opera el portal (CON-011, CON-019).

### Un mensaje vacío que no distingue «sin red» de «sin resultados»

Es el defecto que rompe FR-012 sin romper nada visible, y es la razón por la que SS-U-13 lleva identificador. Una lista vacía es un estado legítimo en este portal —un directorio puede no tener coincidencias para un criterio, y las noticias pueden no existir el primer día (CON-018)—, así que el mismo componente produce dos significados distintos con la misma apariencia. El actor que lee «no hay compañeros» cuando lo que ocurre es que AD no responde busca el teléfono por otra vía y el criterio AC-003 falla por una razón que no está en la pantalla del directorio.

### El diseño manda sobre la forma; la regla manda sobre el comportamiento

El reparto que fija SS-U-14, en el orden en que cuesta menos aplicarlo.

```plantuml
@startuml
title Como se resuelve un texto del diseno a medida que contradice una regla declarada (CON-019, SS-U-14)
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

|Implementer|
start
:abre el bloque de docs/inputs/employee-portal-design.html\nque va a implementar;
:lee su texto y lo traduce al espanol (CON-023, SS-U-02);
if (el texto afirma un comportamiento\ndel sistema?) then (si)
  |User Interface Designer|
  :compara la afirmacion con la regla declarada\nque gobierna ese comportamiento;
  if (coinciden?) then (si)
    :se implementa el texto del diseno;
    |Implementer|
    :implementa la pagina;
    stop
  else (no)
    :prevalece la regla declarada;\nel texto se reescribe para decir lo que ocurre (SS-U-14);
    note right
      CON-019 da autoridad al diseno sobre la capa
      visual, no sobre una afirmacion de comportamiento:
      la regla la fija el alcance declarado.
    end note
    |Implementer|
    :implementa la pagina con el texto corregido;
    stop
  endif
else (describe forma, color, orden o rotulo) then (no)
  :se implementa tal cual: ahi el diseno manda;
  |Implementer|
  :implementa la pagina;
  stop
endif

note right
  Caso que origino esta regla: la tarjeta de fichaje del diseno dice que
  el registro «is audited with your username and the exact time». NFR-003
  no enumera el fichaje entre las acciones auditadas y SS-F-08 fija que
  no produce registro. El texto en espanol de la pagina de fichaje no
  afirma auditoria (SS-U-14).
end note
@enduml
```

## Reliability
| ID | Requisito | Origen | Restricciones declaradas |
|---|---|---|---|
| SS-R-01 | Ventana de servicio: de lunes a viernes, de 7:00 a 19:00. No se exige disponibilidad 24/7 | NFR-002 | NFR-002 |
| SS-R-02 | La disponibilidad, la configuración y la propiedad de Keycloak y de Active Directory son de Infraestructura y no son riesgos de este proyecto. Lo que el portal debe es funcionar correctamente contra los sustitutos | CON-016, CON-014 | CON-014, CON-016 |
| SS-R-03 | Si AD no responde, el directorio lo informa como indisponible y no devuelve una lista vacía como si no hubiera compañeros | FR-009 | CON-006 |
| SS-R-04 | Un reintento del fichaje con la misma clave de idempotencia devuelve la marca ya guardada y nunca crea una segunda. Es una respuesta correcta, no un error | FR-011, AC-005 | CON-021, CON-022 |
| SS-R-05 | La marca de tiempo de un fichaje es la hora en que el empleado pulsó el botón, enviada por el cliente, y se conserva a través del reintento. Si el servidor sellara la recepción, el rastro registraría algo que no ocurrió | CON-021 | CON-021 |
| SS-R-06 | El reintento del fichaje tiene un techo de 5 minutos. Pasado ese plazo el portal deja de reintentar y pide al empleado que comunique el fichaje a RRHH; resolverlo es tarea manual, fuera del portal | CON-022 | CON-022 |
| SS-R-07 | «Mes natural» en el informe mensual significa de las 00:00 del primer día a las 23:59:59 del último, en Europe/Madrid, con las marcas escritas en hora local de Europe/Madrid | FR-002 | CON-021 |
| SS-R-08 | NFR-002 declara tolerancia a fallos dentro de la red corporativa y no declara objetivo de tiempo de recuperación, nivel de redundancia ni presupuesto de indisponibilidad: ninguno se fija aquí. Lo que el portal sí debe por su parte es que un fallo no pierda una marca ya confirmada al empleado (SS-R-04) ni deje una acción auditable sin su registro (NFR-003) | NFR-002 | NFR-002, NFR-003, CON-016 |
| SS-R-09 | AC-005 se verifica como cuatro propiedades separadas y ninguna se satisface por inspección del código: (1) la marca **no se pierde** — queda registrada una vez restablecida la red dentro de los 5 minutos; (2) lleva la **hora de la pulsación**, no la de la reconexión; (3) **no se duplica** — existe exactamente una marca por pulsación, también tras repetir el POST con la misma clave; (4) **el reintento no produce conflicto** — el segundo envío devuelve la marca existente como respuesta correcta | AC-005, FR-011 | CON-021, CON-022 |
| SS-R-10 | Si la red no se restablece dentro de los 5 minutos, la pulsación deja de reintentarse y **no se registra ninguna marca**. Un fichaje que no llegó a registrarse no aparece en el histórico ni en el informe como si hubiera ocurrido: el portal no rellena el hueco por su cuenta, y el día queda incompleto hasta que RRHH lo resuelva con UC-009 | CON-022, FR-003 | CON-022 |
| SS-R-11 | La vigencia del token y el tiempo de espera de la sesión son configuración de Keycloak, que opera Infraestructura (CON-016, CON-004). El portal valida el token que recibe y no fija una vida útil propia. Una sesión que caduca se comporta como una sesión que no existe: la página redirige al login y no ejecuta la acción | CON-004, CON-016 | CON-004, CON-016 |
| SS-R-12 | No hay plazo de retención del registro de auditoría declarado, y el portal **no purga** ninguno: ni un registro de noticia, ni de categoría, ni de corrección de fichaje. Si la organización necesita un plazo, es un requisito nuevo del stakeholder y no una decisión del equipo | NFR-003, SS-F-10 | CON-018 |

**La tolerancia a fallos tiene dos mitades y solo una es del portal.** La disponibilidad del parque —servidor, sistema operativo, PostgreSQL, red— es de Infraestructura y no se registra como riesgo de este proyecto (CON-016, CON-020). Lo que queda de este lado es que lo ya confirmado no se pierda y que el rastro no quede a medias, que es exactamente lo que SS-R-08 exige. Un objetivo de recuperación expresado en minutos u horas sería una cifra inventada: el stakeholder no la declara y CON-016 la sitúa fuera del proyecto.

### Verificación del régimen de reintento: las cuatro propiedades de AC-005

SS-P-06 excluye el reintento del umbral de un segundo. Eso deja AC-005 sin criterio medible si no se escribe el suyo, y por eso SS-R-09 lo fija: cuatro comprobaciones, cada una sobre una propiedad distinta del enunciado declarado. Tres de las cuatro se incumplen de forma silenciosa —una marca duplicada no se ve en pantalla, una hora de reconexión parece una hora válida, y un hueco por techo agotado parece un día sin fichar— y por eso ninguna se verifica leyendo el código.

```plantuml
@startuml
title AC-005 verificado como propiedad de UC-001 (SS-R-09, FR-011, CON-021, CON-022)
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

start
:se provoca el corte de red en el sustituto;
:el empleado pulsa fichar\ny la pulsacion queda sellada;
note right
  La hora que se sella es la del clic,
  no la de la recepcion (CON-021).
end note
:se restablece la red dentro de los 5 minutos;
:el reintento entrega la misma clave de idempotencia;
if (la marca ya se habia registrado\nantes del corte?) then (si)
  :la respuesta devuelve la marca existente;
else (no)
  :se registra una unica marca;
endif
:se comprueba que existe exactamente una marca\npara esa pulsacion (SS-R-04);
:se comprueba que su instante es el de la pulsacion,\nno el de la reconexion (SS-R-05);
:se repite el POST con la misma clave;
:se comprueba que sigue habiendo exactamente una marca;
note right
  Cuatro comprobaciones, una por propiedad declarada:
  no se pierde, queda con la hora del clic, no se duplica,
  y el reintento no crea conflicto. Ninguna se satisface
  por inspeccion del codigo: las cuatro se ejercen.
end note
stop
@enduml
```

**El quinto escenario, que es el que se olvida: el techo agotado.** Pasados los 5 minutos no hay marca, y SS-R-10 exige que el portal no invente una. El escenario de prueba es un corte que dura más de 5 minutos: el reintento cesa, el empleado lee el aviso, y el histórico de ese día **no** contiene una marca de salida inventada. Un portal que sellara la recepción tardía, o que escribiera la marca «por cortesía», produciría un registro de algo que no ocurrió y rompería CON-021 y CON-022 a la vez.

## Performance
| ID | Requisito | Umbral declarado | Cómo se verifica | Origen |
|---|---|---|---|---|
| SS-P-01 | Carga de página en la red corporativa | Menos de 3 segundos | Medición por página contra el sustituto, con el punto de medida de SS-P-05 | NFR-001 |
| SS-P-02 | Operación de fichar | Menos de 1 segundo | Medición de la operación de fichar de extremo a extremo contra el sustituto, con el punto de medida de SS-P-06 | NFR-001 |
| SS-P-03 | Directorio: localizar teléfono o email de un compañero | Menos de 10 segundos, de la apertura del directorio al dato encontrado | Prueba de uso con un empleado, en la prueba de la iteración | AC-003 |
| SS-P-04 | Exportación del informe mensual (UC-008) | Sin umbral declarado. NFR-001 fija la carga de página y la operación de fichar, y no nombra la exportación; el portal no puede heredar 3 s para la descarga de un mes completo sin que nadie lo haya declarado | Prueba funcional: que el CSV cubra el mes natural completo y escriba las marcas en hora local de Europe/Madrid (SS-R-07). El tiempo de la descarga se registra como observación, no como criterio de aceptación | FR-002, NFR-001 |
| SS-P-05 | Punto de medida de SS-P-01 | La carga se mide **en el cliente**, de `navigationStart` al evento `load` de la página, sobre la red corporativa y contra el sustituto. Aplica a **toda** carga medida, no a un percentil: NFR-001 no declara percentil y este documento no fija uno | Registro de la medición por página en la prueba de la iteración | NFR-001 |
| SS-P-06 | Punto de medida de SS-P-02, y el régimen que **no** gobierna | La operación de fichar se mide de la pulsación del botón a la confirmación renderizada, con la red disponible. **El régimen de reintento de CON-022 queda fuera de este umbral**: dura como máximo 5 minutos por decisión declarada, y medirlo contra 1 segundo declararía fallado un comportamiento que el stakeholder ordenó. El régimen de reintento se verifica con SS-R-09 | Registro de la medición en la prueba de la iteración; el reintento, con las cuatro comprobaciones de SS-R-09 | NFR-001, CON-022 |

Los umbrales SS-P-01 a SS-P-03 son los declarados. Ni el stakeholder ni este documento fijan caudal, número de usuarios concurrentes ni tamaño de página ni tamaño del CSV: la escala conocida es de 200 empleados en 3 oficinas, y una cifra de concurrencia no declarada sería inventada. **SS-P-04, SS-P-06 y SS-P-07 son ausencias declaradas como tales, no huecos por rellenar**, y cada una lo es por un motivo distinto: la exportación no está nombrada en NFR-001, el reintento tiene techo propio por CON-022, y la asignación de categoría resuelve la persona contra AD antes de escribir. Si RRHH necesita un tiempo máximo para descargar el informe o para asignar una categoría, o si el reintento debe caber en un segundo, es un requisito nuevo del stakeholder y no una decisión del equipo.

**Los dos regímenes de UC-001, y por qué el umbral de uno no puede aplicarse al otro.** El mismo botón produce dos comportamientos con techo distinto: con red disponible, menos de un segundo (SS-P-02); con la red caída, hasta cinco minutos de reintento (CON-022). Una sola cifra para los dos obliga a declarar fallado uno de los dos, y el que se declararía fallado es el que el stakeholder pidió expresamente. El diagrama deja los dos regímenes separados con el umbral que gobierna cada uno.

```plantuml
@startuml
title UC-001 — que umbral gobierna cada regimen, y donde se mide (SS-P-01, SS-P-02, SS-P-05, SS-P-06, CON-022)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 170

actor "Empleado" as E
participant "Pagina de fichaje\n(COMP-001)" as P
participant "API del portal" as A
database "PostgreSQL 18" as DB

== Regimen 1 — red disponible: gobierna SS-P-02 ==
E -> P : abre la pagina principal
activate P
note right of P
  SS-P-01 — menos de 3 s.
  Se mide en el cliente, de navigationStart
  al evento load, contra el sustituto.
end note
deactivate P
E -> P : pulsa el boton
activate P
P -> A : POST fichaje
activate A
note right of A
  SS-P-02 — menos de 1 s, de la pulsacion
  a la confirmacion renderizada.
  El umbral NO gobierna el reintento (SS-P-06).
end note
A -> DB : INSERT de una sola marca
DB --> A
A --> P : confirmacion
deactivate A
deactivate P

== Regimen 2 — corte de red: gobierna CON-022, no SS-P-02 ==
E -> P : pulsa el boton con la red caida
activate P
note right of P
  La pulsacion se sella y se guarda.
  El reintento puede durar hasta 5 minutos:
  medirlo contra 1 s seria declarar fallado un
  comportamiento que el stakeholder ordeno.
end note
P -> P : reintenta con la misma clave
P -> A : POST (hasta que vuelve la red o se agota el techo)
A -> DB : INSERT ... ON CONFLICT DO NOTHING
A --> P : la marca, con la hora del clic
P --> E : confirmacion con la hora en que pulso
deactivate P
@enduml
```

### Punto de medida de la asignación de categoría, y el umbral que no hereda

| ID | Requisito | Umbral declarado | Cómo se verifica | Origen |
|---|---|---|---|---|
| SS-P-07 | Asignación de la categoría de un trabajador (UC-010) | **Sin umbral declarado.** NFR-001 fija la carga de página y la operación de fichar, y no nombra la asignación de categoría. El umbral de un segundo de SS-P-02 no se hereda: esa operación resuelve la persona contra AD antes de escribir, y equiparar una llamada LDAP con la escritura de una marca declararía fallado un comportamiento que nadie acotó | Se registra el tiempo de la operación como **observación** en la prueba de la iteración, junto a los dos rechazos de SS-F-14. No es criterio de aceptación | FR-010, NFR-001 |

**Por qué esta ausencia se declara y la de SS-P-04 no basta.** SS-P-06 separó el reintento del umbral de un segundo porque los dos regímenes de UC-001 tienen techo declarado distinto. UC-010 es el caso simétrico por otra razón: su camino incluye una consulta al directorio, así que **no es comparable con la escritura de una marca** y el único umbral que existe en el documento no le corresponde. Sin SS-P-07, el umbral de SS-P-02 se aplicaría por vecindad de pantalla —los dos se alcanzan desde el directorio— y el Tester declararía fallada una operación que el stakeholder nunca acotó.

## Supportability

| ID | Requisito | Origen |
|---|---|---|
| SS-S-01 | El portal se despliega sobre el parque de Windows Server interno, sin nube. No se asume una plataforma de tipo nuevo | CON-007 |
| SS-S-02 | Infraestructura opera el portal en producción una vez entregado —despliegue, monitorización y parcheo—, igual que ya opera AD y Keycloak. El equipo de desarrollo entrega al final de Transition y no lo lleva después | CON-017 |
| SS-S-03 | La práctica de backup de servidores de Infraestructura cubre la instancia de PostgreSQL de forma restaurable, con prueba de restauración verificada. Ni el diseño, ni las herramientas, ni el procedimiento de restauración son parte del proyecto | CON-020 |
| SS-S-04 | La build y las pruebas corren en la CI alojada del proveedor SCM. La CI nunca guarda datos ni credenciales de producción y nunca despliega: despliega Infraestructura | CON-008 |
| SS-S-05 | PostgreSQL 18: la mayor queda fijada y el parche flota. El soporte no depende de una versión menor concreta | CON-003 |
| SS-S-06 | Todo el trabajo de construcción y de prueba se hace contra un emisor OIDC de prueba y un directorio de prueba que el equipo controla. El directorio de prueba incluye entradas con puesto y extensión vacíos desde la primera ejecución | CON-014, R001 |

## Design Constraints
| ID | Restricción | Categoría | Origen |
|---|---|---|---|
| SS-D-01 | Backend: .NET 10, API REST | Plataforma | CON-001 |
| SS-D-02 | Frontend: Razor Pages, sin framework de cliente y sin router de cliente. Un script a nivel de página sobre una página ya renderizada es Razor Pages ordinario, y la página de fichaje necesita uno para el reintento | Plataforma | CON-002 |
| SS-D-03 | Base de datos: PostgreSQL 18, instalado por Infraestructura sobre el mismo parque de Windows Server que ya opera | Plataforma | CON-003 |
| SS-D-04 | Hosting: Windows Server interno, sin nube | Entorno | CON-007 |
| SS-D-05 | El dato del empleado se lee de AD bajo demanda y nunca se copia a la base del portal. El portal guarda únicamente «id de usuario de AD → categoría del trabajador»; todo lo demás se proyecta desde AD en tiempo de lectura. No hay proceso de sincronización ni nada que reconciliar | Arquitectura | CON-012 |
| SS-D-06 | El despliegue sitúa Keycloak y AD **dentro** de la red corporativa. El redirect OIDC es una llamada dentro de la red; nada del login cruza la frontera corporativa y el login funciona sin línea a internet. Una vista de despliegue que ponga Keycloak en un nodo en la nube contradice CON-005 | Arquitectura | CON-005 |
| SS-D-07 | No hay migración de datos: el portal arranca vacío y registra fichajes desde el arranque en adelante. El Excel histórico no se importa | Regla de negocio | CON-018 |
| SS-D-08 | No hay tope de gasto en tokens para el proyecto y el equipo no debe fijar ninguno. El alcance declarado nunca se recorta ni se aplaza para caber en una estimación | Operación | CON-009 |
| SS-D-09 | El portal no implementa PWA, service worker, app instalable ni caché de cliente del directorio o de las noticias. La única tolerancia a la falta de red es el reintento del fichaje de UC-001 (SS-R-06) y la única escritura en el cliente es la pulsación pendiente (SS-I-05). Cualquier diseño que introduzca una caché local de otro dato contradice el alcance | Arquitectura | Alcance — exclusión del modo offline |

**Una restricción por ausencia, y por eso lleva identificador.** SS-D-09 no describe algo que el portal hace, sino algo que el portal no hace; es la que un diseño entusiasta rompe primero, añadiendo una caché de directorio «para que vaya más rápido». Sin número, nadie la cita al revisar.

### Restricciones transversales incluidas desde cada caso de uso

Ninguno de los elementos del diagrama siguiente es un caso de uso: son restricciones que cada caso de uso incluye. Un caso de uso llamado «Autenticar» o «Auditar» sería un mecanismo transversal disfrazado de proceso de usuario, y este modelo no lo tiene.

```plantuml
@startuml
title Portal del Empleado — restricciones transversales incluidas desde cada caso de uso (Supplementary Specification)

allowmixing
skinparam shadowing false
skinparam packageStyle rectangle

package "Restricciones transversales\n(Supplementary Specification)" {
  class "NFR-003\nTrazabilidad de auditoría" as AUD <<constraint>>
  class "Autenticación OIDC\nCON-004 · CON-005" as OIDC <<constraint>>
  class "Dos niveles de permiso\nderivados de grupos de AD" as PERM <<constraint>>
  class "NFR-001\nCarga < 3 s · fichar < 1 s" as PERF <<constraint>>
  class "NFR-002\nL-V 7:00-19:00" as AVAIL <<constraint>>
  class "CON-012\nEl dato del empleado no se copia" as NOCACHE <<constraint>>
  class "CON-011\nChrome y Edge actuales" as BROWSER <<constraint>>
}

package "Casos de uso" {
  usecase "UC-001 Fichar" as UC001
  usecase "UC-002 Leer Noticias" as UC002
  usecase "UC-003 Directorio" as UC003
  usecase "UC-004 Consultar Fichajes" as UC004
  usecase "UC-005 Publicar Noticia" as UC005
  usecase "UC-006 Editar Noticia" as UC006
  usecase "UC-007 Despublicar Noticia" as UC007
  usecase "UC-008 Informe CSV" as UC008
  usecase "UC-009 Corregir Fichaje" as UC009
  usecase "UC-010 Categoría del Trabajador" as UC010
}

UC001 ..> OIDC : <<include>>
UC002 ..> OIDC : <<include>>
UC003 ..> OIDC : <<include>>
UC004 ..> OIDC : <<include>>
UC005 ..> OIDC : <<include>>
UC006 ..> OIDC : <<include>>
UC007 ..> OIDC : <<include>>
UC008 ..> OIDC : <<include>>
UC009 ..> OIDC : <<include>>
UC010 ..> OIDC : <<include>>

UC005 ..> PERM : <<include>>
UC006 ..> PERM : <<include>>
UC007 ..> PERM : <<include>>
UC008 ..> PERM : <<include>>
UC009 ..> PERM : <<include>>
UC010 ..> PERM : <<include>>

UC005 ..> AUD : <<include>>
UC006 ..> AUD : <<include>>
UC007 ..> AUD : <<include>>
UC009 ..> AUD : <<include>>
UC010 ..> AUD : <<include>>

UC001 ..> PERF : <<include>>
UC002 ..> PERF : <<include>>
UC003 ..> PERF : <<include>>
UC001 ..> AVAIL : <<include>>
UC003 ..> NOCACHE : <<include>>
UC002 ..> NOCACHE : <<include>>
UC001 ..> BROWSER : <<include>>
UC003 ..> BROWSER : <<include>>

note bottom of PERM
  Los dos niveles son «empleado» y «RRHH».
  La categoría del trabajador no es un permiso:
  ninguna regla del portal la lee para decidir.
end note
@enduml
```

## Interfaces
| ID | Interfaz | Dirección | Contrato declarado | Origen |
|---|---|---|---|---|
| SS-I-01 | Keycloak, protocolo OIDC | Portal → Keycloak | Redirección al login, validación del token, lectura de roles de los claims. Un cliente OIDC ya registrado y sus credenciales en manos del equipo, así que el login se puede probar desde el primer día | CON-004, STK-003 |
| SS-I-02 | Active Directory, protocolo LDAP | Portal → AD, solo lectura | Puesto, departamento, oficina, email y extensión. Lectura bajo demanda, en tiempo de lectura, sin escritura y sin copia a la base del portal | CON-006, CON-012, CON-013 |
| SS-I-03 | Navegador corporativo sobre HTTPS | Empleado y RRHH → Portal | Chrome y Edge actuales. Solo desde la red corporativa. El portal se sirve por HTTPS con un certificado de servidor emitido por la autoridad de certificación de la corporación (SS-F-07) | CON-011, CON-010 |
| SS-I-04 | Descarga del informe mensual | Portal → RRHH | Fichero CSV con las marcas en hora local de Europe/Madrid, cubriendo el mes natural completo | FR-002 |
| SS-I-05 | Almacenamiento del navegador | Página de fichaje → `localStorage` | Solo la pulsación pendiente de fichaje con su clave de idempotencia y la hora sellada. Ningún otro dato del portal se guarda en el cliente | FR-011, FR-012 |

```plantuml
@startuml
title Portal del Empleado — interfaces declaradas, y la que no existe (Supplementary Specification)

skinparam shadowing false
skinparam componentStyle rectangle

actor "Empleado\n(STK-004)" as EMP
actor "Administrador de RRHH\n(STK-001)" as RRHH

component "Navegador corporativo\nChrome y Edge actuales\n(solo red interna)" as NAV

component "Portal del Empleado\n.NET 10 · Razor Pages · Windows Server interno" as PORTAL {
  component "Páginas Razor\n(SS-D-02)" as RP
  component "API REST\n(SS-D-01)" as API
  component "Acceso a datos" as DAL
}

component "Keycloak\n«externo al proyecto, dentro de la red»\n(CON-004, CON-005)" as KC
component "Active Directory\n«sistema de registro, dentro de la red»\n(CON-006, CON-013)" as AD
component "Sistema de nóminas\n«NO HAY INTERFAZ»" as PAY
database "PostgreSQL 18\n(SS-D-03)" as DB
storage "localStorage del navegador\n«solo la pulsación pendiente»" as LS

EMP --> NAV
RRHH --> NAV
NAV --> RP : SS-I-03 · HTTPS\ncertificado de la CA corporativa
RP --> LS : SS-I-05
RP --> API
API --> KC : SS-I-01 · OIDC
API --> AD : SS-I-02 · LDAP, solo lectura
API --> DAL
DAL --> DB
RP --> RRHH : SS-I-04 · descarga del CSV
PORTAL ..> PAY : ninguna — integración excluida del alcance

note right of AD
  Lectura bajo demanda, nunca copia
  a la base del portal (CON-012).
end note

note bottom of LS
  Ningún otro dato del portal se
  guarda en el cliente: sin caché del
  directorio ni de las noticias (SS-D-09).
end note
@enduml
```

**Interfaz deliberadamente ausente.** No hay interfaz con el sistema de nóminas: la integración está excluida del alcance. Tampoco hay interfaz de escritura con AD.

**La interfaz HTTPS no introduce un tercero.** El certificado lo emite la autoridad de certificación de la corporación, que ya existe y no forma parte de este proyecto; la instalación, la renovación y la terminación del TLS son operación de Infraestructura (CON-017). Por eso el diagrama no añade ningún nodo por el certificado: lo que el portal debe es servirse por HTTPS con ese certificado (SS-F-07), no emitirlo.
## Applicable Standards

| ID | Estándar o convención | Qué obliga en el portal |
|---|---|---|
| SS-A-01 | OIDC sobre Keycloak como proveedor de identidad corporativo | Forma del login y origen de los dos niveles de permiso (CON-004, CON-005) |
| SS-A-02 | LDAP como protocolo de lectura del directorio | Forma de la consulta a AD y de la proyección de atributos (CON-006) |
| SS-A-03 | RFC 4180 para el CSV del informe mensual | Formato del fichero de UC-008. Un CSV que Excel o una herramienta de nómina no pueda abrir no cumple FR-002 |
| SS-A-04 | Zona horaria Europe/Madrid, con su cambio de hora | Ventana y marcas del informe mensual (FR-002, SS-R-07) |
| SS-A-05 | Español como idioma de artefactos y de interfaz | Todo el texto del portal (CON-023) |
| SS-A-06 | Diseño a medida `docs/inputs/employee-portal-design.html` | Capa visual y estructura de la UI (CON-019) |
| SS-A-07 | Razor Pages y .NET 10, sin framework de cliente | Estructura del frontend (CON-002) |

**Una precisión sobre el cambio de hora.** La zona Europe/Madrid tiene dos cambios de hora al año y una hora repetida en octubre. El informe escribe en hora local, así que el portal necesita poder distinguir dos marcas de la misma hora local en la noche del cambio; el mecanismo lo decide el Software Architect, el requisito es que ninguna marca del informe quede ambigua ni duplicada por ello (FR-002, SS-R-07).