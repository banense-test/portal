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

