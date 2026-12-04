## Document Control
- **Phase:** Elaboration
- **Status:** Borrador de Elaboración iteración 1 — contribución del User Interface Designer: clases de vista y de control de la UI, y los patrones de interfaz que los demás roles siguen. El resto de secciones del modelo no están escritas todavía
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Alcance de esta contribución:** la sección «Design Packages and Classes» recoge las clases de UI de COMP-001 y su frontera con los cinco subsistemas; la sección «Boundary Classes and Navigation Map» recoge la navegación y los patrones de interfaz. Los patrones se publican una vez y no se re-publican cada iteración mientras no aparezca uno nuevo

## Design Packages and Classes
Las clases de la capa visual y su frontera con los cinco subsistemas. `COMP-001 Portal Web` es el único elemento que conoce HTML, el diseño a medida y el estado de la pantalla; ningún subsistema depende de él (regla de dependencia 1 del Software Architecture Document). Las páginas son Razor Pages — sin router de cliente y sin framework de cliente (CON-002) —, y solo la cola de reintento del fichaje es un script a nivel de página, que `CON-002` admite expresamente porque la página necesita uno para `FR-011`.

**Los nombres de clase de esta sección son de trabajo, no identificadores.** La familia `CLS-NNN` la asigna el Designer al detallar estas clases en su Design Model, y esta sección no la anticipa: un identificador compuesto aquí sería una clave que ningún árbol de traza reconoce. Lo que sí es definitivo es el reparto de responsabilidades entre página, *page model*, vista parcial y script, y la frontera con los subsistemas.

```plantuml
@startuml
title Portal del Empleado - clases de vista y de control de la UI, y su frontera con COMP-001 y los cinco subsistemas (CON-002, CON-019, SS-F-02)
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam noteBackgroundColor #FFFBE6

package "COMP-001 Portal Web - Razor Pages (CON-002)" {

  package "«page» vistas del nivel empleado" {
    class PaginaPrincipal <<page>>
    class PaginaFichajes <<page>>
    class PaginaNoticias <<page>>
    class PaginaDirectorio <<page>>
  }

  package "«page» vistas del nivel RRHH - guarda SS-F-02" {
    class PaginaPublicarNoticia <<page>>
    class PaginaInformeFichajes <<page>>
  }

  package "«view» parciales reutilizables" {
    class TarjetaFichaje <<view>>
    class BannerDestacada <<view>>
    class TablaHistorico <<view>>
    class FichaEmpleado <<view>>
    class AvisoSinConexion <<view>>
    class BandaReintento <<view>>
  }

  package "«page model» controladores de pagina" {
    class FichajePageModel <<page model>>
    class NoticiasPageModel <<page model>>
    class DirectorioPageModel <<page model>>
    class EditorialPageModel <<page model>>
    class InformePageModel <<page model>>
    class CorreccionPageModel <<page model>>
  }

  package "Script de pagina - solo la cola de reintento (CON-002, FR-011)" {
    class ColaDeReintento <<script>>
  }

  package "«view» nucleo comun" {
    class CascadaDeNavegacion <<view>>
    class GuardaDeNivel <<view>>
  }
}

package "Subsistemas consumidos por la capa visual - ninguno conoce COMP-001" {
  interface "«Sesion»\nCOMP-002" as ISES
  interface "«Fichajes»\nCOMP-004" as IFIC
  interface "«Noticias»\nCOMP-005" as INOT
  interface "«Directorio»\nCOMP-003" as IDIR
  interface "«Auditoria»\nno la llama ninguna vista" as IAUD
}

PaginaPrincipal --> TarjetaFichaje
PaginaPrincipal --> BannerDestacada
PaginaPrincipal --> TablaHistorico
PaginaFichajes --> TablaHistorico
PaginaNoticias --> BannerDestacada
PaginaNoticias --> AvisoSinConexion
PaginaDirectorio --> FichaEmpleado
PaginaDirectorio --> AvisoSinConexion
PaginaInformeFichajes --> TablaHistorico

PaginaPrincipal --> FichajePageModel
PaginaFichajes --> FichajePageModel
PaginaNoticias --> NoticiasPageModel
PaginaDirectorio --> DirectorioPageModel
PaginaPublicarNoticia --> EditorialPageModel
PaginaInformeFichajes --> InformePageModel
PaginaFichajes --> CorreccionPageModel

TarjetaFichaje --> ColaDeReintento : el estado Pendiente\nlo pinta la pagina, no el script
FichajePageModel ..> IFIC : fichar, consultar el mes
FichajePageModel ..> CorreccionPageModel : corregir o insertar
NoticiasPageModel ..> INOT : lista, destacada, filtro
DirectorioPageModel ..> IDIR : buscar y proyectar
EditorialPageModel ..> INOT : publicar, editar, despublicar, destacar
CorreccionPageModel ..> IFIC : corregir con motivo
InformePageModel ..> IFIC : exportar el mes natural
GuardaDeNivel ..> ISES : nivel de permiso
CascadaDeNavegacion --> GuardaDeNivel

note right of IAUD
  Ninguna pagina llama al rastro de auditoria
  directamente: lo escribe el subsistema de
  dominio dentro de su transaccion (SS-F-08,
  SS-R-08). Una vista que lo llamara abriria
  una segunda escritura fuera de la transaccion.
end note

note bottom of ColaDeReintento
  Es el unico script a nivel de pagina del portal.
  Guarda la pulsacion con su clave de idempotencia
  en localStorage y reintenta el mismo POST hasta
  5 minutos (FR-011, CON-022). No es un router de
  cliente ni un framework: Razor Pages lo admite
  y CON-002 lo declara expresamente.
end note

note left of TarjetaFichaje
  El boton unico y su texto los decide el estado
  del dia, y el estado lo sirve el page model al
  renderizar. El script no decide que boton se ve
  (SS-U-06): si el render y el script pudieran
  discrepar, el actor veria dos verdades.
end note

note bottom of PaginaDirectorio
  La categoria del trabajador se edita en la misma
  pagina que la busca: UC-003 la lee y UC-010 escribe
  en ella. La guarda de nivel decide si el control de
  edicion se dibuja, y el page model lo vuelve a
  comprobar al guardar (SS-F-02).
end note
@enduml
```

**La frontera que estas clases respetan.** Una página no habla con la base, no lee claims y no conoce el nombre de un atributo de AD. Habla con su *page model*, y el *page model* con la interfaz del subsistema que posee el dato. La razón no es estética: `COMP-006` escribe el rastro dentro de la transacción del subsistema de dominio, así que una vista que escribiera auditoría por su cuenta abriría una segunda escritura fuera de esa transacción y rompería `SS-R-08` sin que ningún diagrama de dominio lo delatara.

**Por qué `CorreccionPageModel` es una clase aparte de `FichajePageModel`.** Las dos llaman a `«Fichajes»`, pero una es de solo lectura y de nivel «empleado», y la otra es la única escritura sobre el fichaje de otra persona, con motivo obligatorio y nivel «RRHH». La guarda y el formulario se separan para que la comprobación de nivel no dependa de qué acción se invocó.

### El directorio: de una lectura de AD a una raya en pantalla

El camino que convierte una ausencia en AD en una ausencia en la pantalla, con su rama de AD caída. Es donde `R001` se manifiesta y donde `SS-R-03` prohíbe disfrazar una caída de lista vacía.

```plantuml
@startuml
title Directorio - de una lectura de AD a una raya en pantalla, sin inventar y sin ocultar (UC-003, FR-009, SS-U-08, SS-R-03, R001)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 170
skinparam noteBackgroundColor #FFFBE6

actor "Empleado" as EMP
participant "PaginaDirectorio\n«page» COMP-001" as PAGE
participant "DirectorioPageModel\n«page model»" as PM
participant "COMP-002\nFrontera de Identidad" as IDENT
participant "COMP-003\nProyeccion del Directorio" as DIR
participant "Active Directory\n«sustituto en desarrollo»" as AD
participant "FichaEmpleado\n«view»" as FICHA

EMP -> PAGE : abre el directorio
PAGE -> PM : OnGetAsync(criterio)
PM -> IDENT : nivel de permiso
IDENT --> PM : «empleado» o «RRHH»
PM -> DIR : buscar(criterio)
activate DIR
DIR -> AD : consulta LDAP de solo lectura (CON-006)
alt AD responde
  AD --> DIR : atributos, algunos vacios
  DIR --> PM : fichas proyectadas
  note right of DIR
    Un atributo que AD devuelve vacio se devuelve
    vacio. Aqui no hay valor por defecto: rellenarlo
    seria inventar un dato corporativo que el portal
    no posee (SS-U-08, CON-012).
  end note
  PM -> PAGE : lista de fichas y el nivel
  PAGE -> FICHA : renderiza una ficha por persona
  FICHA --> EMP : nombre, puesto, departamento, oficina,\nemail, extension y categoria; la ausencia como raya
  note right of FICHA
    Una persona con la extension vacia sigue en la
    lista: el campo se pinta vacio y el companero no
    se oculta por ello (SS-U-08, R001).
  end note
else AD no responde
  AD --> DIR : error o tiempo agotado
  DIR --> PM : el directorio no esta disponible
  PM -> PAGE : estado DirectorioIndisponible
  PAGE --> EMP : «El directorio no esta disponible ahora mismo»\ncon reintentar, nunca una lista vacia
  note right of PAGE
    Una lista vacia por AD caida se leeria como «no hay
    companeros»: la lectura falsa que SS-R-03 prohibe y
    que hace fallar AC-003 por una razon que no esta en
    la pantalla.
  end note
end
deactivate DIR

group Escritura de la categoria - solo con nivel RRHH (UC-010, SS-F-02)
  EMP -> PAGE : elige una categoria y guarda
  PAGE -> PM : OnPostCategoriaAsync(idAD, categoria)
  PM -> IDENT : vuelve a comprobar el nivel
  IDENT --> PM : «RRHH»
  PM -> DIR : asignarCategoria(idAD, categoria)
  DIR --> PM : guardada, con su rastro de autor y hora
  PM --> PAGE : redirige a la lista
  PAGE --> EMP : la ficha muestra la categoria nueva
end
@enduml
```

## Boundary Classes and Navigation Map
La navegación del portal y los patrones de interfaz que todo rol implementa. Esta sección es el artefacto de coordinación de la capa visual: el Designer detalla las clases contra él, el Implementer construye contra él y el Technical Writer documenta contra él. Un patrón se publica una vez y no se re-publica cada iteración mientras no aparezca uno nuevo.

### Mapa de frontera y navegación

```plantuml
@startuml
title Navegacion de la cascara del portal - todas las vistas y la guarda de cada transicion (CON-019, SS-F-02, SS-U-01)
skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

[*] --> Autenticando : el navegador abre el portal
Autenticando --> Principal : token valido con nivel «empleado» o «RRHH» (CON-004)
Autenticando --> Redirigido : token ausente o invalido
Redirigido --> [*] : el proveedor de identidad pide las credenciales

state "Vistas del nivel «empleado»" as EmpleadoVistas {
  state "Principal\nfichaje de hoy + destacada" as Principal
  state "Fichajes\nhistorico del mes en curso" as Fichajes
  state "Noticias\nlista + filtro por categoria" as Noticias
  state "Directorio\nbusqueda por nombre, departamento,\noficina y categoria" as Directorio
}

state "Vistas del nivel «RRHH» - solo con la guarda SS-F-02" as RRHHVistas {
  state "Publicar noticia\nformulario + destacado" as Publicar
  state "Gestion de una noticia publicada\neditar, destacar, despublicar" as Gestion
  state "Informe de fichajes\nmes natural + descarga CSV" as Informe
  state "Categorias de trabajador\nla misma pantalla del directorio" as Categorias
}

Principal --> Fichajes : barra lateral
Principal --> Noticias : barra lateral
Principal --> Directorio : barra lateral
Fichajes --> Principal : barra lateral
Noticias --> Principal : barra lateral
Directorio --> Principal : barra lateral
Noticias --> Directorio : barra lateral
Directorio --> Noticias : barra lateral

Principal --> Informe : barra lateral, seccion «Administrador de RRHH»\n[nivel = RRHH]
Principal --> Publicar : barra lateral, seccion «Administrador de RRHH»\n[nivel = RRHH]
Principal --> Categorias : barra lateral, seccion «Administrador de RRHH»\n[nivel = RRHH]
Informe --> Principal : barra lateral
Publicar --> Noticias : noticia publicada
Categorias --> Directorio : categoria guardada o borrada

Noticias --> Gestion : abre una noticia y pide editarla\n[nivel = RRHH]
Gestion --> Noticias : guarda la edicion, o despublica
Gestion --> Gestion : cambia el destacado

Principal --> [*] : cierra sesion
Noticias --> [*] : cierra sesion
Directorio --> [*] : cierra sesion

note right of RRHHVistas
  La guarda se comprueba en la pagina y en el page model.
  Ocultar el enlace sin negar la vista es la mitad de la
  guarda y el defecto tipico de esta topologia.
end note

note right of Gestion
  Sin esta transicion, UC-006 y UC-007 no tendrian pantalla
  alcanzable: RRHH llega a editar y a despublicar desde la
  misma lista de noticias que lee el empleado. El camino de
  entrada es lo que la topologia existe para verificar.
end note

note bottom of EmpleadoVistas
  El diseno obligatorio dibuja estas cuatro como secciones de una
  sola pagina con barra lateral de anclas; las cuatro de RRHH son
  pantallas propias o modos con formulario. La topologia es la misma
  en los dos casos: Razor Pages no admite router de cliente (CON-002).
end note

note left of Categorias
  Es la unica vista que comparten dos casos de uso: UC-003 la lee
  y UC-010 escribe en ella. Comparte pantalla, no actor.
end note
@enduml
```

**Lo que este mapa verifica, y un listado de pantallas no verificaría.** Cada vista tiene camino de entrada desde al menos un estado, las cuatro de RRHH solo desde la guarda, y los tres estados terminales son explícitos —sesión cerrada, redirección al proveedor—. Una vista sin entrada, o una transición a `Publicar` sin guarda, son defectos que se leen aquí antes de existir en el código.

### Patrones de interfaz

El contrato que todo rol implementa y ninguno redefine. El diseño a medida manda sobre estos valores (CON-019); lo que estos patrones añaden es la lista de **estados obligatorios**, que el diseño dibuja solo en su camino feliz.

```plantuml
@startuml
title Contrato de la capa visual: las tres piezas que todo rol implementa y ningun rol redefine (CON-019, SS-U-01, SS-U-14, SS-U-15)
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam noteBackgroundColor #FFFBE6

package "1 · Tokens - valores, no decisiones" {
  class "Paleta" as PAL {
    brand900 #0B3D5C cabecera
    brand500 #1E7FB5 accion primaria
    accent #17A398 entrada y confirmacion
    danger #C0392B salida y error
    warn #E6A817 destacada
    ink #1B2733 texto
    muted #5B6B7A texto secundario
    line #E2E8EE bordes
  }
  class "Tipografia" as TIP {
    familia Segoe UI, system-ui
    escala 12 14 16 20 28 px
    interlineado 1.5
    pesos 400 y 600
  }
  class "Forma y rejilla" as FOR {
    radio tarjeta 8 px, control 6 px, chip 999 px
    rejilla 1120 px, canal 24 px
    objetivo tactil >= 40 px
  }
}

package "2 · Componentes - se usan, no se reinventan" {
  class "CascadaDeNavegacion" as CAS {
    barra superior con usuario y salir
    barra lateral con seccion RRHH condicionada
  }
  class "TarjetaFichaje" as TAR {
    un solo boton, texto y color por estado
  }
  class "BannerDestacada" as BAN {
    como mucho uno; ausente cuando no hay bandera
  }
  class "FichaEmpleado" as FIC {
    seis campos de solo lectura + categoria
  }
  class "BandaReintento" as REI {
    estado Pendiente, no un aviso flotante
  }
  class "AvisoDeEstadoVacio" as VAC {
    texto y accion distintos por causa
  }
}

package "3 · Estados obligatorios - la lista que se verifica" {
  class "Enviando" as S1
  class "Guardado" as S2
  class "Rechazado con el campo senalado" as S3
  class "Sin datos por causa de red" as S4
  class "Sin datos por ausencia real" as S5
  class "Sin permiso" as S6
}

PAL --> CAS
TIP --> CAS
FOR --> CAS
CAS --> TAR
CAS --> BAN
CAS --> FIC
CAS --> REI
CAS --> VAC

TAR --> S1
TAR --> S4
BAN --> S5
FIC --> S4
FIC --> S5
VAC --> S4
VAC --> S5
S3 --> S6

note right of S4
  Los dos estados vacios no comparten texto ni
  accion: uno ofrece reintentar, el otro ofrece
  cambiar el criterio. Es lo que SS-U-13 exige
  y lo que AC-003 mide.
end note

note bottom of PAL
  Los tokens son del diseno a medida y se copian
  literalmente. Un color nuevo en una pagina es un
  defecto de SS-U-01, no una decision de estilo.
end note

note bottom of S6
  Sin permiso no es un mensaje de error: la vista de
  RRHH no se dibuja y la peticion se niega en el
  page model. Ocultar el enlace es la mitad de la
  guarda, nunca la guarda entera (SS-F-02).
end note
@enduml
```

| Patrón | Regla que los roles aplican | Origen |
|---|---|---|
| Un solo botón en la tarjeta de fichaje | La tarjeta muestra «Fichar Entrada» o «Fichar Salida», nunca los dos. El texto y el color los decide el estado del día servido al renderizar, no el script | FR-001, SS-U-06, CON-019 |
| Un solo banner de destacada | Como mucho una noticia destacada. Sin bandera, la región del banner no se dibuja — no se dibuja vacía con un borde | FR-008, SS-U-09, SS-F-12 |
| Cuatro estados vacíos distintos | Red caída, ausencia real, filtro sin coincidencias y falta de permiso tienen texto y acción propios. Dos de ellos jamás comparten apariencia | SS-U-13, SS-R-03 |
| Ausencia que se muestra ausente | Un atributo que AD devuelve vacío se pinta vacío con una raya; no hay valor por defecto ni se oculta la persona | SS-U-08, R001 |
| Una sola acción primaria por pantalla | La acción principal de una vista se distingue por color y tamaño; las secundarias son fantasma. Dos botones primarios en la misma pantalla es un defecto de jerarquía | CON-019 |
| Confirmación en el sitio | El resultado de una acción se ve donde se actuó, no en un mensaje flotante que desaparece. El fichaje confirma en su tarjeta con la hora registrada | AC-001, AC-005 |
| Terminología fija | Entrada, salida, fichaje, destacada, despublicada, categoría del trabajador, extensión. Un sinónimo nuevo por pantalla rompe la consistencia y la documentación del Technical Writer | CON-023, SS-U-02 |
| Texto que no promete lo que la regla no da | El texto del diseño se reescribe cuando afirma un comportamiento que la regla declarada no tiene; el diseño conserva su autoridad sobre forma, color, orden y rótulo | SS-U-14, CON-019 |
| Accesibilidad: cuatro propiedades, sin estándar formal | Contraste AA, foco visible, objetivos de al menos 40 px y operación solo con teclado. Esas cuatro y ninguna más: la revisión de la capa visual no abre hallazgos por criterios de un nivel de conformidad que el stakeholder no declaró | SS-U-15, CON-011 |

**Las dos reglas de consistencia que el Implementer más rompe.** La primera es dibujar el banner vacío cuando no hay destacada: se lee como un fallo de carga, no como «no hay ninguna». La segunda es reutilizar el mismo texto para el directorio sin red y el directorio sin coincidencias: `SS-U-13` existe porque esa fusión hace fallar `AC-003` por una razón que no está en la pantalla.

**El techo de accesibilidad está decidido y no se reabre.** El stakeholder fijó tres cosas a la vez: el portal implementa las cuatro propiedades que el diseño declara, **no** conforma con ningún estándar formal, y la verificación se limita a esas cuatro. La consecuencia para estos patrones es que ningún rol añade un criterio de accesibilidad que no esté en esa lista, ni el Tester ni el Implementer ni una revisión de la capa visual. `SS-U-15` es el requisito completo; un nivel de conformidad nuevo exigiría una decisión del stakeholder y un cambio de alcance, no una interpretación de diseño.

## Traceability
Esta contribución declara elementos de la capa visual y **ninguno de la familia `CLS-NNN`**: los identificadores de clase de diseño los asigna el Designer al detallar las clases de «Design Packages and Classes» en su modelo. Por eso esta sección no abre filas propias, y las que falten se escriben cuando exista el identificador al que apuntar.

| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| — | — | — | — |

**Lo que queda por trazar, y quién lo traza.** Cada página y cada *page model* de «Design Packages and Classes» realiza el caso de uso cuya pantalla sirve —UC-001, UC-002, UC-003, UC-004, UC-005, UC-008, UC-009 y UC-010—, y esta correspondencia está fijada aquí por pantalla y por storyboard, no por identificador. El Designer la convierte en aristas `Realizes` cuando asigne las claves `CLS-NNN`; escribirlas hoy exigiría componer un identificador que ningún árbol de traza reconoce.

