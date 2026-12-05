## Document Control
- **Phase:** Elaboración
- **Status:** Borrador de Elaboración iteración 2 — las 47 clases de diseño con firma completa en los ocho módulos de la vista de implementación, las once interfaces con su módulo y sus operaciones, las dos máquinas de estado de las entidades con ciclo de vida, y las cinco realizaciones `SEQ-NNN` de los casos de uso arquitectónicamente significativos. La sección de la capa visual que aporta el User Interface Designer se conserva íntegra
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Familias de identificador:** `ACL-NNN` (clase de análisis), `CLS-NNN` (clase de diseño), `INT-NNN` (interfaz), `SEQ-NNN` (realización). Las cuatro las asigna el Designer en este documento. `COMP-NNN` se cita del Software Architecture Document y no se renumera ni se redefine
- **Contenido de esta iteración:** «Domain Model» lleva las clases de análisis `ACL-001` a `ACL-023`, y de ellas `ACL-011` con las seis reglas de derivación del nivel de permiso que `ADR-007` fija. «Use-Case Realizations» lleva `SEQ-001` a `SEQ-005`, cada una en clases de análisis y en clases de diseño. «Design Packages and Classes» lleva el mapa de los ocho paquetes, las 47 `CLS-NNN` (`CLS-001` a `CLS-047`) con firma completa, las once `INT-NNN` con su módulo y el contrato de cada operación, la derivación de `INT-011` desde sus tres restricciones, los cinco tipos persistidos con sus restricciones de unicidad y las dos máquinas de estado. «Boundary Classes and Navigation Map» y los patrones de interfaz son del User Interface Designer y se conservan íntegros
- **Preservado:** la contribución de la capa visual y de patrones de interfaz del User Interface Designer y los bloques de persistencia física, índices, restricciones, mapeo y migración, sin cambios de contenido: ninguna corrección de esta iteración los alcanza
## Design Overview
Este modelo traduce los diez casos de uso del Use-Case Model a una colaboración de clases, dentro de las fronteras que el Software Architecture Document fijó. Los seis subsistemas y los ocho módulos no son una decisión de este documento: se copian, y cada clase de servicio pertenece al módulo que realiza su caso de uso.

| Sección | Qué contiene | Nivel | Quién la escribe |
|---|---|---|---|
| Domain Model | Las clases de análisis `ACL-001` a `ACL-023`: seis de frontera, cinco de control y doce de entidad | Análisis | Designer |
| Use-Case Realizations | Cinco realizaciones `SEQ-NNN` de los casos de uso arquitectónicamente significativos, cada una en clases de análisis y en clases de diseño | Análisis y diseño | Designer |
| Design Packages and Classes | Los ocho paquetes, las 47 `CLS-NNN`, las once `INT-NNN` con su módulo y su contrato, los cinco tipos persistidos y las dos máquinas de estado | Diseño | Designer |
| Boundary Classes and Navigation Map | La navegación entre pantallas, la guarda de cada transición y los patrones de interfaz | Diseño | User Interface Designer |

**Cuatro casos de uso gobiernan el análisis y los otros seis no añaden clases.** UC-001 decide dónde se sella el instante y cómo se rechaza un duplicado; UC-003 decide cómo se proyecta un dato que no se copia y qué se muestra cuando falta; UC-009 decide la segunda forma de auditoría; UC-005 decide el destacado manual como restricción de unicidad. UC-002, UC-004, UC-006, UC-007, UC-008 y UC-010 son de lectura o CRUD sobre las mismas clases.

**Ningún mecanismo queda abierto en este nivel.** Los ocho mecanismos de la arquitectura se resuelven aquí a una clase concreta con dueño: la idempotencia en `CLS-032` y su índice; el instante sin ambigüedad en `DateTimeOffset` más `CLS-014`; la auditoría de dos formas en `CLS-028` y `CLS-029`; la proyección sin copia en `CLS-017` y `CLS-019`; el banner único en `CLS-037`; la persistencia transaccional en `CLS-031`; los dos niveles de permiso en `CLS-009` y `CLS-007`; y la exportación en `CLS-015`.

**Las dos reglas que ninguna clase puede romper, y cómo se hacen compilables.** Ningún módulo de dominio depende de `Portal.Web` (regla 1): el grafo de proyectos lo impide. Ningún acceso a la base ocurre fuera de `Portal.Persistence` (regla 4): los cinco subsistemas abren sus transacciones con `INT-006` y leen y escriben con `INT-007` a `INT-010`, todas declaradas en ese módulo. Las dos reglas dejan de depender de una revisión de código y pasan a depender de una referencia de proyecto.

**Lo que este modelo no decide, y a quién pertenece.** Los nombres físicos de tabla y columna, las migraciones y el plan de ejecución son del Database Designer y del Implementer. El aspecto final de cada pantalla es del User Interface Designer, cuya contribución a este documento se conserva. Las fronteras de subsistema y de módulo son del Software Architect: aquí se detallan con firmas, no se redefinen. Lo que este documento fija es lo que un cambio posterior rompería sin que ningún requisito lo delatara: las firmas, las precondiciones, el tipo del instante, los índices únicos y la separación de los dos tipos de auditoría.

## Domain Model
Las clases de análisis de los diez casos de uso, en tres estereotipos: `<<boundary>>` para lo que el actor ve y pulsa, `<<control>>` para quien ejecuta el caso de uso dentro de un subsistema, y `<<entity>>` para lo que el portal posee, proyecta o audita. Los identificadores `ACL-NNN` son de análisis y son de este documento; la familia `CLS-NNN` la asigna la sección «Design Packages and Classes» al detallar cada una contra la tecnología declarada.

**El reparto en subsistemas no es una decisión de esta sección: se copia.** Cada clase de control pertenece al subsistema del Software Architecture Document que realiza su caso de uso, y ninguna cruza la frontera. Las dos únicas clases que hablan con un sistema externo —`ACL-011` con Keycloak, `ACL-023` con AD— son las que la arquitectura ya declaró dueñas únicas de esa dependencia (ADR-002, regla de dependencia 3).

### Clases de frontera y de control

```plantuml
@startuml
title Clases de analisis de frontera y control - quien inicia, quien ejecuta y quien guarda el nivel de permiso (Elaboration It-1)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "«boundary» COMP-001 Portal Web - Razor Pages (CON-002)" {
  class "ACL-001\nPantallaPrincipal" as B1 <<boundary>> {
    + botonDelDia() : Entrada / Salida / ninguno
    + confirmar(instante) : void
    + destacada() : Noticia o ninguna
    + historicoDelMes() : DiaDeFichaje[]
  }
  class "ACL-002\nPantallaFichajes" as B2 <<boundary>> {
    + historico(empleado, periodo) : DiaDeFichaje[]
    + formularioDeCorreccion(dia) : void
    + accionExportar(periodo) : flujo CSV
  }
  class "ACL-003\nPantallaNoticias" as B3 <<boundary>> {
    + lista(categoria?) : Noticia[]
    + banner() : Noticia o ninguna
    + estadoVacio(causa) : texto y accion propios
  }
  class "ACL-004\nPantallaDirectorio" as B4 <<boundary>> {
    + buscar(criterio) : FichaDeEmpleado[]
    + controlDeCategoria() : solo nivel RRHH
    + estadoVacio(causa) : red / sin coincidencia
  }
  class "ACL-005\nPantallaEditorial" as B5 <<boundary>> {
    + formulario(noticia?) : void
    + casillaDestacada() : void
    + accionDespublicar(id) : void
  }
  class "ACL-006\nPantallaInforme" as B6 <<boundary>> {
    + selectorDeMes() : PeriodoMensual
    + descargar(periodo) : flujo CSV
  }
}

package "«control» uno por subsistema de dominio" {
  class "ACL-007\nControlDeFichajes" as C7 <<control>> {
    subsistema : COMP-004
    + estadoDelDia(idAD) : DiaDeFichaje
    + fichar(idAD, tipo, instante, clave) : MarcaDeFichaje
    + mesEnCurso(idAD) : DiaDeFichaje[]
    + corregir(idAD, marca, valor, motivo) : void
    + exportarMes(periodo) : flujo CSV
  }
  class "ACL-008\nControlDelDirectorio" as C8 <<control>> {
    subsistema : COMP-003
    + buscar(criterio) : FichaDeEmpleado[]
    + asignarCategoria(idAD, categoria) : void
  }
  class "ACL-009\nControlDeNoticias" as C9 <<control>> {
    subsistema : COMP-005
    + publicadas(categoria?) : Noticia[]
    + destacada() : Noticia o ninguna
    + publicar(datos, destacar) : Noticia
    + editar(id, datos, destacar) : Noticia
    + despublicar(id) : void
  }
  class "ACL-010\nControlDeAuditoria" as C10 <<control>> {
    subsistema : COMP-006
    + registrarAccion(actor, instante, accion, elemento) : void
    + registrarCorreccionDeFichaje(actor, instante, marca, anterior, motivo) : void
  }
}

package "«control» transversal a los diez casos de uso" {
  class "ACL-011\nGuardaDeIdentidad" as C11 <<control>> {
    subsistema : COMP-002
    + sujetoActual() : id de AD
    + nivelDePermiso() : empleado / RRHH
    + exigeNivel(nivel) : void
  }
}

B1 --> C7 : estadoDelDia, fichar
B1 --> C9 : publicadas, destacada
B2 --> C7 : mesEnCurso, corregir, exportarMes
B3 --> C9 : publicadas, destacada
B4 --> C8 : buscar, asignarCategoria
B5 --> C9 : publicar, editar, despublicar
B6 --> C7 : exportarMes

B1 ..> C11
B2 ..> C11
B3 ..> C11
B4 ..> C11
B5 ..> C11
B6 ..> C11
C7 ..> C11 : exigeNivel al ejecutar
C8 ..> C11 : exigeNivel al ejecutar
C9 ..> C11 : exigeNivel al ejecutar

C7 ..> C10 : solo desde corregir (UC-009)
C8 ..> C10 : asignarCategoria
C9 ..> C10 : publicar, editar, despublicar

note bottom of C7
  La ruta de fichar NO invoca ACL-010: SS-F-08 fija que
  el fichaje del empleado no produce registro y NFR-003
  no lo enumera. Solo corregir escribe marca y rastro, y
  lo hace en una transaccion (SS-R-08, ADR-004).
end note

note right of C10
  Dos operaciones y no una con parametros opcionales:
  es la firma lo que impide que valor anterior y motivo
  acaben donde NFR-003 no los pide (ADR-004, R006).
end note

note bottom of C11
  Dos niveles y solo dos (SS-F-02). Se comprueba dos veces:
  la frontera decide que pantalla se dibuja y el control
  decide si la operacion se ejecuta. Ocultar el enlace es
  la mitad de la guarda, nunca la guarda entera.
end note

note left of B4
  La categoria del trabajador se edita en la misma pantalla
  que se busca: UC-003 la lee y UC-010 la escribe. Comparten
  frontera, no actor.
end note
@enduml
```

| Clase de control | Subsistema | Casos de uso que ejecuta | Por qué es una sola clase y no una por caso de uso |
|---|---|---|---|
| ACL-007 ControlDeFichajes | COMP-004 | UC-001, UC-004, UC-008, UC-009 | Las cuatro rutas tocan la misma entidad y comparten la regla de qué es un fichaje abierto; partirla repartiría CON-021 y CON-022 por cuatro sitios |
| ACL-008 ControlDelDirectorio | COMP-003 | UC-003, UC-010 | La unión con la categoría se hace en la proyección, no en la pantalla: si la página uniera por su cuenta, la regla de lectura de AD quedaría duplicada en la capa visual |
| ACL-009 ControlDeNoticias | COMP-005 | UC-002, UC-005, UC-006, UC-007 | El ciclo editorial y la bandera de destacado son una sola área de cambio; el empleado y RRHH entran por la misma clase con distinto nivel de permiso |
| ACL-010 ControlDeAuditoria | COMP-006 | Las cinco rutas auditadas | Recibe lo que se le pasa y no depende de ningún control de dominio: si dependiera, cada uno se auditaría a su manera y reaparecería el molde único que ADR-004 evita |
| ACL-011 GuardaDeIdentidad | COMP-002 | Los diez | Un solo punto valida el token y deriva el nivel; ningún otro lee un claim (regla de dependencia 3, R004) |

**`ACL-001` y no dos pantallas de fichaje.** El botón único y su texto salen del estado del día que sirve `ACL-007` al renderizar (SS-U-06): una segunda frontera dejaría el estado del día en dos sitios y la pantalla podría contradecir al servidor. `ACL-002` existe aparte porque la corrección de un fichaje ajeno es la única escritura sobre el fichaje de otra persona, con motivo obligatorio y nivel «RRHH» (UC-009).

### Clases de entidad

```plantuml
@startuml
title Clases de analisis de entidad - lo que el portal posee, lo que proyecta y lo que lee de AD (CON-012, NFR-003, ADR-004)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "COMP-004 Registro de Fichajes" {
  class "ACL-012\nMarcaDeFichaje" as E12 <<entity>> {
    idEmpleadoAD : id de AD
    tipo : entrada / salida
    instantePulsacion : instante absoluto
    claveIdempotencia : clave por pulsacion
    origen : empleado / correccionRRHH
  }
  class "ACL-013\nDiaDeFichaje" as E13 <<entity>> {
    fecha : dia en Europe/Madrid
    entrada : MarcaDeFichaje o ninguna
    salida : MarcaDeFichaje o ninguna
    estado : completo / enProgreso / corregido
    + horasComputadas() : duracion
  }
  class "ACL-014\nPeriodoMensual" as E14 <<entity>> {
    anio : entero
    mes : entero
    + desde() : 00:00 del primer dia en Europe/Madrid
    + hasta() : 23:59:59 del ultimo dia en Europe/Madrid
  }
  class "ACL-015\nPulsacionPendiente" as E15 <<entity>> {
    tipo : entrada / salida
    instantePulsado : instante sellado en el clic
    claveIdempotencia : clave por pulsacion
    + caducada(ahora) : si han pasado 5 minutos
  }
}

package "COMP-005 Gestion Editorial de Noticias" {
  class "ACL-016\nNoticia" as E16 <<entity>> {
    titulo : texto
    cuerpo : texto
    fecha : instante
    categoria : General / RRHH / IT / Eventos
    destacada : bandera manual
    publicada : estado, nunca borrado
  }
  class "ACL-017\nCategoriaDeNoticia" as E17 <<entity>> {
    valores : General, RRHH, IT, Eventos
    conjunto : cerrado, lo fija CON-019
  }
}

package "COMP-003 Proyeccion del Directorio" {
  class "ACL-018\nCriterioDeBusqueda" as E18 <<entity>> {
    nombre : texto o vacio
    departamento : texto o vacio
    oficina : texto o vacio
    categoriaTrabajador : valor o vacio
  }
  class "ACL-019\nFichaDeEmpleado" as E19 <<entity>> {
    idEmpleadoAD : id de AD
    nombre : proyectado de AD
    puesto : proyectado, puede llegar vacio
    departamento : proyectado, puede llegar vacio
    oficina : proyectado
    email : proyectado
    extension : proyectado, puede llegar vacio
    categoriaTrabajador : lo unico que el portal posee
  }
  class "ACL-020\nCategoriaDelTrabajador" as E20 <<entity>> {
    idEmpleadoAD : id de AD
    categoria : tiempo completo / tiempo parcial\ncontratista / becario / vacia
  }
}

package "COMP-006 Rastro de Auditoria - dos tipos, no uno con campos anulables" {
  class "ACL-021\nRegistroDeAccion" as E21 <<entity>> {
    actorIdAD : id de AD del autor
    instanteActo : instante absoluto
    accion : publicar / editar / despublicar / cambiarCategoria
    elementoAfectado : referencia
  }
  class "ACL-022\nRegistroDeCorreccionDeFichaje" as E22 <<entity>> {
    actorIdAD : id de AD del autor
    instanteActo : instante absoluto
    marcaAfectada : referencia
    valorAnterior : texto
    motivo : texto obligatorio
  }
}

package "Lo que NO es una entidad del portal - se proyecta en tiempo de lectura" {
  class "ACL-023\nEntradaDeDirectorio" as E23 <<external>> {
    sistema de registro : Active Directory (CON-006)
    + leer(idAD o criterio) : atributos
  }
}

E13 *-- E12 : compone el dia con sus marcas
E13 ..> E14 : se acota al periodo
E20 ..> E19 : se une a la proyeccion
E23 ..> E19 : se proyecta, nunca se copia
E22 ..> E12 : corrige una marca
E21 ..> E16 : audita la accion editorial
E21 ..> E20 : audita el cambio de categoria
E17 ..> E16 : acota la categoria

note bottom of E23
  No hay copia local, ni tabla de empleados, ni proceso de
  sincronizacion: el portal guarda solo «id de AD -> categoria»
  (CON-012, ADR-002). Un esquema con tabla de empleados habria
  creado el proceso que el alcance excluye.
end note

note bottom of E12
  El instante es absoluto, nunca hora local: es lo unico que deja
  las dos marcas de la hora repetida de octubre distinguibles
  (R007). La clave por pulsacion lleva indice unico: un reintento
  no crea una segunda marca (ADR-003, AC-005).
end note

note bottom of E16
  Despublicar cambia el estado y no borra la fila (FR-007).
  destacada es una bandera manual, sin caducidad ni contador de
  lecturas; el esquema garantiza como mucho una (ADR-006).
end note

note bottom of E22
  Tipo propio, no RegistroDeAccion con dos columnas vacias:
  son los dos unicos campos que NFR-003 reserva a la correccion
  de un fichaje (R006, ADR-004).
end note

note bottom of E15
  La unica escritura en el cliente (SS-I-05, SS-D-09). No es una
  entidad del portal: vive en localStorage y no se sincroniza con
  nada. Guarda el instante sellado para que el reintento no lo
  recalcule (CON-021).
end note
@enduml
```

| Clase de entidad | Qué es | ¿Se persiste? | Qué la fija |
|---|---|---|---|
| ACL-012 MarcaDeFichaje | La marca de una pulsación | Sí | CON-021, CON-022, FR-011 |
| ACL-013 DiaDeFichaje | La composición de un día con sus marcas y su estado | No: se compone al leer | FR-001, SS-F-08 |
| ACL-014 PeriodoMensual | La ventana de un mes natural en Europe/Madrid | No: es un valor | FR-002 |
| ACL-015 PulsacionPendiente | La pulsación sellada esperando reintento | No: vive en el navegador | FR-011, CON-021, SS-I-05 |
| ACL-016 Noticia | La noticia publicada, con su estado y su bandera | Sí | FR-004 a FR-008 |
| ACL-017 CategoriaDeNoticia | El catálogo cerrado de cuatro valores | No: es un valor que fija CON-019 | FR-004 |
| ACL-018 CriterioDeBusqueda | Los cuatro controles del directorio | No: es un valor | FR-009, CON-019 |
| ACL-019 FichaDeEmpleado | La proyección de una persona más su categoría | No: se proyecta en lectura | FR-009, CON-012 |
| ACL-020 CategoriaDelTrabajador | El único dato de una persona que el portal posee | Sí | FR-010, CON-012 |
| ACL-021 RegistroDeAccion | El rastro de las cuatro acciones comunes | Sí | NFR-003, ADR-004 |
| ACL-022 RegistroDeCorreccionDeFichaje | El rastro con valor anterior y motivo | Sí | NFR-003, FR-003, ADR-004 |
| ACL-023 EntradaDeDirectorio | La entrada de AD, leída bajo demanda | No: es de AD y no se copia | CON-006, CON-012, CON-013 |

**Cinco clases de entidad se persisten y siete no, y la frontera es la que el alcance declara.** Las que no se persisten se componen o se proyectan en tiempo de lectura; convertir cualquiera de ellas en tabla crearía el proceso de sincronización que el alcance excluye (CON-012). `ACL-019` es el caso que más tienta —una tabla de empleados «para no consultar AD en cada búsqueda»— y es exactamente la que CON-012 prohíbe.

**`ACL-013` no es una tabla y su estado no se guarda.** El estado de un día —completo, en progreso, corregido— se deriva de sus marcas al leer. Guardarlo obligaría a mantenerlo consistente con cada corrección de RRHH, y la corrección ya deja su propio rastro: el estado derivado no puede desviarse de las marcas porque no existe aparte de ellas.

### De la clase de análisis al mecanismo de diseño ya fijado

| Mecanismo que la clase necesita | Clase de análisis que lo ejerce | Decisión de diseño que lo resuelve | Riesgo que retira |
|---|---|---|---|
| Instante sin ambigüedad | ACL-012, ACL-015, ACL-021, ACL-022 | Instante absoluto; Europe/Madrid solo al mostrar y al exportar (ADR-003) | R007 |
| Idempotencia por clave | ACL-012, ACL-015 | Clave por pulsación con índice único; el conflicto devuelve la marca guardada (ADR-003) | R005, AC-005 |
| Auditoría de dos formas | ACL-021, ACL-022 | Dos tipos y dos operaciones distintas, escritos en la transacción del control que actúa (ADR-004) | R006 |
| Proyección sin copia | ACL-019, ACL-023 | Un solo subsistema conoce los nombres de atributo de AD; el resto ve fichas (ADR-002) | R001, R004 |
| Un solo banner | ACL-016 | Bandera manual con unicidad parcial; marcar sustituye a la anterior (ADR-006) | R008 |
| Persistencia transaccional | ACL-012, ACL-016, ACL-020, ACL-021, ACL-022 | Un esquema, una transacción explícita por operación auditada, abierta por el control de dominio (ADR-005) | — |
| Dos niveles de permiso | ACL-011 | Un solo punto deriva el nivel desde los claims de un token validado, con el emisor como único sustituto de CON-014; se comprueba en la frontera y en el control (ADR-007, SS-F-02) | R004 |

**Cada mecanismo de la tabla se ejerce en una clase de análisis que ya existe, y ninguno deja la decisión de diseño a la implementación.** `ADR-007` es la séptima fila y la única que ha cambiado de contenido: el mecanismo de los dos niveles no se resuelve con un punto que *pueda* leer un claim, sino con uno cuya única entrada son los claims de un token ya validado. Un sustituto de prueba que devolviera grupos sin validar nada no sería una variante de este mecanismo: sería su ausencia, que es lo que el prototipo entregado tenía.

### La guarda de identidad — la única entrada del nivel de permiso

`ACL-011` conserva identificador, subsistema y las tres operaciones. Lo que la arquitectura fija ahora es **qué puede leer**: la única entrada del nivel de permiso son los claims de grupo de un token ya validado, y el sustituto que el equipo controla es el **emisor** del token y no el validador (`ADR-007`).

```plantuml
@startuml
title Clase de analisis ACL-011 GuardaDeIdentidad - la unica entrada del nivel son los claims de un token validado (CON-004, CON-005, SS-F-02, ADR-007)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "COMP-002 Frontera de Identidad - una sola clase de control" {
  class "ACL-011\nGuardaDeIdentidad" as C11 <<control>> {
    subsistema : COMP-002
    + sujetoActual() : id de AD
    + nivelDePermiso() : empleado / RRHH
    + exigeNivel(nivel) : void
  }
  class "ACL-010\nControlDeAuditoria" as C10 <<control>> {
    subsistema : COMP-006
    + registrarAccion(actor, instante, accion, elemento) : void
    + registrarCorreccionDeFichaje(actor, instante, marca, anterior, motivo) : void
  }
}

package "Lo que ACL-011 puede leer, y lo que no puede leer nunca" {
  class "Claims de un token validado\nunica entrada admitida" as OK <<entrada>>
  class "Cabecera, query, cookie,\ncampo de formulario" as NO <<entrada>>
  class "Configuracion del portal\nOidc:* de Infraestructura" as CFG <<configuracion>>
}

C11 ..> OK : sujeto y grupos
C11 ..> NO : ninguna de las cuatro
C11 ..> CFG : nombre del grupo de RRHH
C11 ..> C10 : el actor de todo registro auditado

note bottom of OK
  Sin claim de grupo el nivel es empleado y no es
  un error: todo sujeto autenticado es al menos
  empleado (ADR-007, regla 2). Un grupo no
  reconocido no aporta nada y nunca escala
  (regla 3).
end note

note bottom of NO
  Ninguna de las cuatro resuelve un nivel. El
  sustituto de CON-014 es el EMISOR del token y no
  el validador: un valor que el cliente escribe no
  puede resolver hacia el nivel privilegiado
  (ADR-007, regla 1).
end note

note bottom of C11
  Se comprueba dos veces: la frontera decide que
  pantalla se dibuja y el control de dominio decide
  si la operacion se ejecuta (SS-F-02). Ocultar el
  enlace es la mitad de la guarda, nunca la guarda
  entera.
end note

note as N1
  Sin token, o con un token que no valida, no hay
  nivel y la peticion se desafia: «sin claim» no es
  «sin autenticacion», y el nivel se deriva DESPUES
  de validar (ADR-007, regla 4).
end note
@enduml
```

| Regla de la derivación | Qué obliga en `ACL-011` | Qué prohíbe |
|---|---|---|
| Única entrada: los claims de grupo de un token validado | `sujetoActual()` y `nivelDePermiso()` leen del principal validado | Cabecera, parámetro de consulta, cookie, campo de formulario o variable de entorno resuelven un nivel |
| Sin claim de grupo, el nivel es empleado | Ausencia de claim no es rechazo: devuelve `empleado` | Tratar la ausencia como error de autenticación |
| Un grupo no reconocido no aporta nada | `nivelDePermiso()` ignora lo que no nombra la configuración | Escalar por prefijo, por subcadena o por lista abierta de grupos |
| Sin token, o con token inválido, no hay nivel y la petición se desafía | El nivel se deriva **después** de validar | Confundir «sin claim» con «sin autenticación» |
| Función total y monótona, dos niveles | Solo el grupo de RRHH nombrado en configuración eleva a `RRHH` | Tercer nivel, matriz de roles, o nivel derivado de la categoría del trabajador |
| Por petición, desde el sujeto validado | Se resuelve en cada petición | Almacenar, cachear o aceptar el nivel como parámetro que un llamador fije |

**`ACL-011` no gana ni pierde operaciones, y su corrección no está aquí.** El dictamen no cambia la forma del puerto ni la responsabilidad de la clase: fija de dónde sale el nivel y qué pasa cuando el token no trae el claim. Lo que la implementación tenía —un proveedor sustituto que leía el nivel de una cabecera— no era una variante de esta clase: era su ausencia, y se retira en vez de corregirse. La comprobación de que la cabecera no resuelve un nivel se hace con un caso que **envía** la cabecera y exige nivel empleado, no buscando el nombre delator en el código.

**Por qué la guarda sigue siendo una sola clase y no dos.** Sujeto y nivel salen del mismo principal validado y se leen en el mismo punto; partirla en «quién eres» y «qué puedes» daría dos lecturas del mismo token y dos sitios donde un claim podría interpretarse distinto. `ACL-010` recibe el actor que esta clase resuelve: por eso es la única ruta por la que el rastro de `NFR-003` sabe de quién es cada registro auditado.

## Use-Case Realizations
Cinco realizaciones. Cuatro son los casos de uso arquitectónicamente significativos —UC-001, UC-003, UC-009 y UC-005— y la quinta agrupa las dos rutas de solo lectura, UC-004 y UC-008, que comparten control y entidades y no difieren más que en el formato de la salida.

**UC-002 es el único caso de uso sin diagrama de secuencia propio, y su ausencia es una decisión registrada.** No es arquitectónicamente significativo: el Software Architecture Document lo sitúa en el grupo 8–10, CRUD sobre el almacén único. Su colaboración la forman `ACL-003`, `ACL-009` y `ACL-011`, cuyas interacciones ya están dibujadas en `SEQ-004` —el mismo `ACL-009` y el mismo `ACL-011`— y su contrato de lectura está fijado en la especificación de UC-002 del Use-Case Model. Un sexto diagrama repetiría esos mensajes sin añadir un objeto, y lo que UC-002 sí tiene de propio —el estado sin banner y el filtro por categoría— es pantalla, y vive en el storyboard SB-04 del Use-Case Model.

| Realización | Casos de uso | Qué decide, y por qué es arquitectónicamente significativo | Riesgos que confronta |
|---|---|---|---|
| SEQ-001 | UC-001 | Dónde se sella el instante, quién arbitra el duplicado y qué pasa en el corte de red | R005, R004 |
| SEQ-002 | UC-003, UC-010 | Cómo se proyecta un dato que no se copia, qué se muestra cuando falta, y la única escritura sobre una persona | R001, R004 |
| SEQ-003 | UC-009 | La segunda forma de auditoría y la atomicidad de acción y rastro | R006 |
| SEQ-004 | UC-005, UC-006, UC-007 | El destacado manual como restricción de unicidad, y las tres rutas editoriales auditadas | R006, R008 |
| SEQ-005 | UC-004, UC-008 | El estado del día como consulta derivada, y el mes natural rendido en hora local | R007 |

### SEQ-001 · UC-001 Fichar Entrada/Salida

```plantuml
@startuml
title SEQ-001 UC-001 Fichar Entrada/Salida - instante del cliente, idempotencia y corte de red (FR-001, FR-011, CON-021, CON-022, AC-005)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado\n(STK-004)" as E
participant "ACL-001\nPantallaPrincipal\n«boundary»" as P
participant "ACL-015\nPulsacionPendiente\n«entity» · localStorage" as LS
participant "ACL-011\nGuardaDeIdentidad\n«control»" as ID
participant "ACL-007\nControlDeFichajes\n«control» COMP-004" as FIC
participant "ACL-013\nDiaDeFichaje\n«entity»" as DIA
participant "ACL-012\nMarcaDeFichaje\n«entity»" as MARCA
database "PostgreSQL 18\nindice unico sobre clave" as DB

E -> P : abre la pagina principal
P -> ID : nivelDePermiso()
ID --> P : «empleado»
P -> FIC : estadoDelDia(idAD)
activate FIC
FIC -> DB : marcas sin salida del dia
DB --> FIC : marcas
FIC -> DIA : compone el dia
DIA --> FIC : entrada abierta o ninguna
FIC --> P : DiaDeFichaje
deactivate FIC
P --> E : «Fichar Entrada» o «Fichar Salida»\nun solo boton (SS-U-06)

E -> P : pulsa el boton
P -> LS : sella el instante y genera una clave\npor pulsacion; guarda el par
note right of LS
  CON-021: el instante es el del clic. La clave es
  la de ESTA pulsacion: dos pulsaciones del mismo
  empleado llevan claves distintas y producen dos
  marcas, porque son dos actos (FR-011).
end note
P -> FIC : fichar(idAD, tipo, instante, clave)
activate FIC
FIC -> ID : exigeNivel(empleado)
ID --> FIC : autorizado
FIC -> DIA : valida el tipo contra\nel ultimo fichaje abierto
DIA --> FIC : tipo valido
FIC -> DB : INSERT ... ON CONFLICT (clave) DO NOTHING
alt clave nueva
  DB --> FIC : 1 fila insertada
  FIC -> MARCA : crea la marca con el instante recibido
  MARCA --> FIC : marca
  FIC --> P : marca creada
  P -> LS : borra la pulsacion
  P --> E : confirmacion con la hora del clic
else clave ya registrada - es un reintento
  DB --> FIC : 0 filas
  FIC -> DB : SELECT la marca por su clave
  DB --> FIC : la marca original
  FIC --> P : la marca ya guardada, con su hora original
  note right of FIC
    Un reintento NO crea una segunda marca y devuelve
    la existente (SS-R-04). Es respuesta correcta, no
    error: el arbitro es el indice unico de la base y
    no el proceso, asi que un reinicio del servidor
    entre el corte y el reintento no cambia el
    desenlace (ADR-003).
  end note
  P -> LS : borra la pulsacion
  P --> E : confirmacion con la hora del clic
end
deactivate FIC

== Corte de red: el reintento vive en el cliente ==
E -> P : pulsa el boton sin red
P -> LS : sella el instante y guarda la clave
loop mientras queden menos de 5 minutos
  P -> FIC : el mismo POST, el mismo instante,\nla misma clave
  FIC --> P : sin respuesta
end
P -> LS : caducada(ahora) = si
P --> E : el reintento ha cesado;\ncomunicar el fichaje a RRHH
note right of P
  Pasados 5 minutos no se registra NINGUNA marca: el
  portal no rellena el hueco por su cuenta (SS-R-10,
  CON-022). Un dia incompleto se resuelve con SEQ-003.
end note

note over FIC, DB
  Esta ruta NO invoca ACL-010: el fichaje del empleado no produce
  registro de auditoria (SS-F-08). La marca es su propio registro,
  con autor y hora del clic, y es la unica escritura del unico
  camino con umbral de 1 s (SS-P-02, ADR-004).
end note
@enduml
```

**Lo que el diagrama obliga a decidir y no admite otra colocación.** El sellado del instante ocurre en `ACL-001` y no en `ACL-011`: la frontera de identidad no tiene nada que ver con el reloj del puesto. La idempotencia se resuelve en la base y no en memoria del proceso. La validación del tipo contra el último fichaje abierto se hace en `ACL-007`, no en la pantalla, porque la pantalla puede estar mostrando un estado de hace cinco minutos.

### SEQ-002 · UC-003 y UC-010 Directorio

```plantuml
@startuml
title SEQ-002 UC-003 y UC-010 Directorio - proyeccion sin copia, huecos de AD y la unica escritura sobre una persona (FR-009, FR-010, CON-012, SS-U-08, SS-R-03, R001)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado\n(STK-004)" as E
participant "ACL-004\nPantallaDirectorio\n«boundary»" as P
participant "ACL-011\nGuardaDeIdentidad\n«control»" as ID
participant "ACL-008\nControlDelDirectorio\n«control» COMP-003" as DIR
participant "ACL-018\nCriterioDeBusqueda\n«entity»" as CRIT
participant "ACL-023\nEntradaDeDirectorio\n«external» AD" as AD
participant "ACL-019\nFichaDeEmpleado\n«entity»" as FICHA
participant "ACL-020\nCategoriaDelTrabajador\n«entity»" as CAT
participant "ACL-010\nControlDeAuditoria\n«control» COMP-006" as AUD
database "PostgreSQL 18\n«solo id de AD -> categoria»" as DB

== UC-003: leer el directorio ==
E -> P : abre el directorio
P -> ID : nivelDePermiso()
ID --> P : «empleado» o «RRHH»
P -> DIR : buscar(criterio)
activate DIR
DIR -> AD : consulta LDAP de solo lectura (SS-I-02)
alt AD responde
  AD --> DIR : atributos, algunos vacios
  DIR -> CRIT : aplica el criterio
  DIR -> CAT : lee el par id -> categoria
  CAT --> DIR : categoria o vacia
  DIR -> FICHA : proyecta una ficha por entrada
  note right of FICHA
    Un atributo que AD devuelve vacio se devuelve
    vacio: ni valor por defecto, ni se oculta al
    companero (SS-U-08). El portal no inventa un
    dato corporativo que no posee (CON-012).
  end note
  DIR --> P : FichaDeEmpleado[]
  P --> E : nombre, puesto, departamento, oficina,\nemail, extension y categoria; la ausencia como raya
else AD no responde
  AD --> DIR : error o tiempo agotado
  DIR --> P : directorio no disponible
  P --> E : «El directorio no esta disponible ahora mismo»\ncon reintentar, nunca una lista vacia
  note right of P
    Una lista vacia por AD caida se leeria como «no hay
    companeros»: la lectura falsa que SS-R-03 prohibe y
    que hace fallar AC-003 por una razon que no esta en
    la pantalla (SS-U-13).
  end note
end
deactivate DIR

== UC-010: la unica escritura sobre una persona ==
E -> P : elige la categoria de una ficha y guarda
note right of P
  El cuarto control del directorio viene del diseno
  obligatorio y filtra sobre un campo que el portal
  posee, no sobre un atributo mas de AD (CON-019).
end note
P -> DIR : asignarCategoria(idAD, categoria)
activate DIR
DIR -> ID : exigeNivel(RRHH)
ID --> DIR : autorizado
DIR -> AD : resuelve el identificador antes de escribir
alt el identificador no resuelve a una persona
  AD --> DIR : sin resultado
  DIR --> P : rechazo
  P --> E : la categoria no se ha guardado
  note right of DIR
    Ni fila de categoria ni registro de auditoria: un rastro
    de un acto sobre nadie es lo que NFR-003 existe para
    impedir. FR-010 asigna la categoria «desde la propia
    pantalla del directorio», es decir sobre una persona que
    el directorio ha resuelto.
  end note
else la persona existe en AD
  AD --> DIR : sus atributos
  DIR -> DB : BEGIN
  DIR -> CAT : guarda o borra el par id -> categoria
  DIR -> AUD : registrarAccion(autor, instante,\ncambiarCategoria, idAD)
  AUD -> DB : INSERT del registro de accion,\nmisma transaccion
  DIR -> DB : COMMIT
  DIR --> P : categoria guardada
  P --> E : la ficha muestra la categoria nueva
end
deactivate DIR

note over DIR, DB
  El portal NO guarda nombre, puesto, departamento, oficina,
  email ni extension: se proyectan en tiempo de lectura y nunca
  se copian (CON-012, ADR-002). No hay proceso de sincronizacion
  ni reconciliacion que escribir.
end note

note over AUD
  RegistroDeAccion, no RegistroDeCorreccionDeFichaje: cambiar la
  categoria lleva autor y hora y NO lleva valor anterior ni
  motivo (NFR-003, ADR-004, R006).
end note

note over AD
  Solo lectura, jamas escritura (CON-013, SS-F-11). El portal no
  edita ningun campo del empleado en ningun sitio; la categoria
  va a su propia base.
end note
@enduml
```

**Por qué la unión con la categoría se hace en `ACL-008` y no en la pantalla.** La categoría del trabajador es lo único que el portal posee de una persona. Si `ACL-004` la uniera por su cuenta, tendría que conocer el identificador de AD de cada entrada y la regla de lectura del directorio quedaría duplicada en la capa visual.

### SEQ-003 · UC-009 Corregir o Insertar un Fichaje

```plantuml
@startuml
title SEQ-003 UC-009 Corregir o Insertar un Fichaje - la unica ruta que escribe marca y rastro en la misma transaccion (FR-003, NFR-003, SS-R-08)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Administrador\nde RRHH\n(STK-001)" as R
participant "ACL-002\nPantallaFichajes\n«boundary»" as P
participant "ACL-011\nGuardaDeIdentidad\n«control»" as ID
participant "ACL-007\nControlDeFichajes\n«control» COMP-004" as FIC
participant "ACL-010\nControlDeAuditoria\n«control» COMP-006" as AUD
participant "ACL-012\nMarcaDeFichaje\n«entity»" as MARCA
participant "ACL-022\nRegistroDeCorreccionDeFichaje\n«entity»" as CORR
database "PostgreSQL 18" as DB

R -> P : abre el historico de un empleado (UC-004)
P -> ID : nivelDePermiso()
ID --> P : «RRHH»
R -> P : corrige una marca o inserta la que falta\ny escribe el motivo
P -> FIC : corregir(idAD, marca, valorNuevo, motivo)
activate FIC
FIC -> ID : exigeNivel(RRHH)
ID --> FIC : autorizado
alt el motivo esta vacio
  FIC --> P : rechazo
  P --> R : se explica por que no se registro
  note right of FIC
    Un rechazo no deja rastro: no ocurrio el acto que
    NFR-003 audita. No se escribe un registro de un
    intento.
  end note
else motivo informado
  FIC -> DB : BEGIN
  FIC -> MARCA : lee la marca vigente
  MARCA --> FIC : valorAnterior, o ausencia
  FIC -> MARCA : corrige o inserta la marca
  FIC -> AUD : registrarCorreccionDeFichaje(autor,\ninstante del acto, marca, valorAnterior, motivo)
  activate AUD
  AUD -> CORR : crea el registro con los seis campos
  CORR --> AUD : registro completo
  AUD -> DB : INSERT, misma transaccion
  deactivate AUD
  FIC -> DB : COMMIT
  FIC --> P : correccion registrada
  P --> R : el dia queda completo, con su rastro
end
deactivate FIC

note over FIC, AUD
  Marca y rastro van juntos o no van: si el registro falla, la
  marca no se confirma (SS-R-08). La transaccion la abre el
  control de dominio y no la frontera: si la abriera la pagina,
  el rastro podria quedar fuera.
end note

note over CORR
  Es la UNICA forma de auditoria que lleva valor anterior y motivo
  (NFR-003, R006). Las otras cuatro rutas auditadas escriben
  RegistroDeAccion, que no los tiene.
end note

note over MARCA
  El empleado no corrige su propio fichaje: se lo pide a RRHH
  (FR-003). Es la unica via por la que el portal escribe sobre el
  fichaje de otra persona, y el desenlace de un dia que quedo sin
  salida mas alla del techo de CON-022.
end note
@enduml
```

**El permiso se comprueba dos veces y no es redundancia.** `ACL-002` decide qué pantalla mostrar; `ACL-007` decide si la operación se ejecuta. Un control solo en la página dejaría la operación al alcance de cualquiera que construya la petición; un control solo en el dominio haría que el empleado viera un formulario que no puede usar.

### SEQ-004 · UC-005, UC-006 y UC-007 Editorial

```plantuml
@startuml
title SEQ-004 UC-005, UC-006 y UC-007 Publicar, Editar y Despublicar - el destacado manual y las tres rutas auditadas editoriales (FR-005 a FR-008, NFR-003, SS-U-09, SS-F-10, SS-F-12)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Administrador\nde RRHH\n(STK-001)" as R
participant "ACL-005\nPantallaEditorial\n«boundary»" as P
participant "ACL-011\nGuardaDeIdentidad\n«control»" as ID
participant "ACL-009\nControlDeNoticias\n«control» COMP-005" as NOT
participant "ACL-017\nCategoriaDeNoticia\n«entity»" as CATV
participant "ACL-016\nNoticia\n«entity»" as NOTICIA
participant "ACL-010\nControlDeAuditoria\n«control» COMP-006" as AUD
database "PostgreSQL 18\nindice unico parcial sobre destacada" as DB

== UC-005 publicar y UC-006 editar: una ruta, dos actos auditados ==
R -> P : abre el formulario de una noticia nueva\no pide editar una publicada
P -> ID : nivelDePermiso()
ID --> P : «RRHH»
R -> P : titulo, cuerpo, fecha, categoria\ny la casilla de destacar
P -> NOT : publicar(datos, destacar) o editar(id, datos, destacar)
activate NOT
NOT -> ID : exigeNivel(RRHH)
ID --> NOT : autorizado
NOT -> CATV : valida la categoria contra el catalogo
alt falta un campo o la categoria no es del catalogo
  CATV --> NOT : invalida
  NOT --> P : rechazo con el campo senalado
  P --> R : el formulario conserva lo escrito
  note right of NOT
    Una publicacion o una edicion rechazada no produce
    registro: no ocurrio el acto que NFR-003 audita
    (SS-F-09). La validacion es la MISMA en las dos
    rutas: si editar validara menos, una noticia
    correcta quedaria con un cuerpo vacio por la
    puerta de atras.
  end note
else validacion superada
  CATV --> NOT : valida
  NOT -> DB : BEGIN
  NOT -> NOTICIA : guarda el contenido como publicada,\no guarda el contenido nuevo
  opt la marco como destacada
    NOT -> DB : retira la bandera de la que la llevaba
    NOT -> DB : pone la bandera en esta noticia
    note right of NOT
      Como mucho un banner: marcar sustituye a la
      anterior en la misma transaccion (SS-U-09,
      ADR-006). El arbitro es el indice unico
      parcial, no la pantalla.
    end note
  end
  opt le quito el destacado
    NOT -> DB : retira la bandera
    note right of NOT
      Sin bandera el banner no aparece y no se
      promociona ninguna otra (FR-008, SS-F-12).
    end note
  end
  NOT -> AUD : registrarAccion(autor, instante,\npublicar o editar, noticia)
  AUD -> DB : INSERT del registro,\nmisma transaccion
  NOT -> DB : COMMIT
  NOT --> P : noticia publicada o editada
  P --> R : la noticia aparece para los empleados
end
deactivate NOT

== UC-007 despublicar: cambia estado, nunca borra ==
R -> P : pide despublicar una noticia publicada
P -> NOT : despublicar(id)
activate NOT
NOT -> NOTICIA : lee el estado
alt ya esta despublicada o no existe
  NOT --> P : no hay nada que despublicar
  note right of NOT
    Despublicar dos veces no produce un segundo registro:
    el acto no ocurrio dos veces.
  end note
else esta publicada
  NOT -> DB : BEGIN
  NOT -> NOTICIA : publicada = falso
  note right of NOTICIA
    El registro NO se borra: despublicar la oculta y el
    rastro se queda para la auditoria (FR-007, SS-F-10).
    El portal no tiene accion de borrado fisico ni
    proceso de purga.
  end note
  opt era la destacada
    NOT -> DB : el banner desaparece con ella;\nno se promociona la siguiente
  end
  NOT -> AUD : registrarAccion(autor, instante,\ndespublicar, noticia)
  AUD -> DB : INSERT del registro,\n misma transaccion
  NOT -> DB : COMMIT
  NOT --> P : ya no aparece para los empleados
end
deactivate NOT

note over AUD
  Las tres rutas escriben RegistroDeAccion: autor, instante, accion
  y elemento. Ninguna lleva valor anterior ni motivo, que son solo
  de la correccion de un fichaje (NFR-003, ADR-004). Cada edicion
  deja su propio registro: el rastro no puede mostrar solo la
  version final de algo que decia otra cosa cuando se leyo (FR-006).
end note
@enduml
```

**La propiedad del banner es de esquema, no de pantalla.** «Como mucho uno» se cumple con un índice único parcial y con la retirada de la bandera anterior en la misma transacción; `ACL-003` solo lee `destacada()`. Si la unicidad viviera en la pantalla, dos administradores publicando a la vez dejarían dos banderas y el banner elegiría una por orden de lectura — que es exactamente la regla automática que `SS-F-12` prohíbe.

### SEQ-005 · UC-004 y UC-008 Lectura y exportación

```plantuml
@startuml
title SEQ-005 UC-004 Consultar Fichajes y UC-008 Exportar el CSV - dos rutas de solo lectura y el mes natural en hora local (FR-001, FR-002, SS-R-07, SS-A-03)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 175
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado o\nAdministrador de RRHH" as A
participant "ACL-002\nPantallaFichajes\n«boundary»" as P
participant "ACL-006\nPantallaInforme\n«boundary»" as PI
participant "ACL-011\nGuardaDeIdentidad\n«control»" as ID
participant "ACL-007\nControlDeFichajes\n«control» COMP-004" as FIC
participant "ACL-013\nDiaDeFichaje\n«entity»" as DIA
participant "ACL-014\nPeriodoMensual\n«entity»" as PER
database "PostgreSQL 18" as DB

== UC-004: dos escenarios, una sola consulta ==
A -> P : abre el historico de fichajes
P -> ID : nivelDePermiso()
alt nivel «empleado»
  ID --> P : empleado
  P -> FIC : mesEnCurso(idAD)
  note right of P
    El alcance del empleado es su mes en curso, no un
    historico abierto a meses anteriores.
  end note
else nivel «RRHH»
  ID --> P : RRHH
  P -> FIC : historico(idAD del empleado, periodo)
  note right of P
    Un caso de uso con dos escenarios, no dos casos de
    uso: un solo proceso declarado que dos actores
    consultan (UC-004).
  end note
end
activate FIC
FIC -> DB : marcas del periodo acotado
DB --> FIC : marcas
FIC -> DIA : compone cada dia con entrada,\nsalida y estado
note right of DIA
  Completo: las dos marcas. En progreso: el dia en curso
  con entrada y sin salida. Corregido: la marca la corrigio
  o inserto RRHH (SS-F-08). El estado se DERIVA de las
  marcas y no se guarda: guardarlo obligaria a mantenerlo
  consistente con cada correccion, y la correccion ya deja
  su propio rastro.
end note
DIA --> FIC : DiaDeFichaje[]
FIC --> P : historico compuesto
deactivate FIC
P --> A : una fila por dia, lo mas reciente primero

== UC-008: exportar el mes natural ==
A -> PI : elige el mes
PI -> ID : exigeNivel(RRHH)
ID --> PI : autorizado
PI -> FIC : exportarMes(anio, mes)
activate FIC
FIC -> PER : desde() y hasta() en Europe/Madrid
note right of PER
  00:00 del primer dia a 23:59:59 del ultimo, en
  Europe/Madrid (SS-R-07). Un borde calculado en UTC
  pierde o duplica marcas en la ultima hora del mes.
end note
PER --> FIC : la ventana
FIC -> DB : marcas dentro de la ventana
DB --> FIC : marcas
alt hay marcas
  FIC -> DIA : rinde cada instante a hora local
  DIA --> FIC : la hora que vera RRHH
  note right of DIA
    La conversion a Europe/Madrid se hace AQUI, al escribir
    el CSV, y en ningun otro sitio mas que al renderizar. Las
    dos marcas de la hora repetida de octubre son
    distinguibles porque el instante se guardo absoluto
    (R007, SS-A-04).
  end note
  FIC --> PI : flujo CSV en RFC 4180
  PI --> A : descarga el fichero
else no hay marcas
  FIC --> PI : CSV con cabecera y sin filas
  note right of FIC
    Un mes sin fichajes es un resultado valido, no un error:
    el portal arranca vacio y no importa el Excel historico
    (CON-018).
  end note
  PI --> A : descarga el CSV vacio de datos
end
deactivate FIC

note over FIC
  Las dos rutas son de SOLO LECTURA: no escriben marca ni registro
  de auditoria (SS-F-08). La exportacion no tiene umbral de tiempo
  declarado (SS-P-04): NFR-001 fija la carga de pagina y la
  operacion de fichar, y no la nombra.
end note
@enduml
```

### Las cinco realizaciones en clases de diseño

Las cinco `SEQ-NNN` de arriba están trazadas a las clases de análisis. Cada una se vuelve a dibujar aquí con las clases de diseño reales, sus operaciones y la frontera de transacción, que es lo que el Implementer necesita: qué objeto recibe qué mensaje, en qué orden y dentro de qué unidad de trabajo.

| Realización | Casos de uso | Clases que colaboran | Decisión que la realización en design fija |
|---|---|---|---|
| SEQ-001 | UC-001, FR-011 | CLS-040, CLS-001, CLS-008, CLS-009, CLS-011, CLS-012, CLS-032 | El instante y la clave se sellan en `CLS-008` y viajan como parámetros; `CLS-032` arbitra el duplicado en la base |
| SEQ-002 | UC-003, UC-010 | CLS-043, CLS-003, CLS-016, CLS-019, CLS-021, CLS-034, CLS-027 | El puerto LDAP entrega atributos y `CLS-021` proyecta; la categoría se une en el servicio y solo se escribe si la persona resuelve en AD |
| SEQ-003 | UC-009 | CLS-041, CLS-005, CLS-007, CLS-011, CLS-031, CLS-027, CLS-032, CLS-035 | `CLS-011` abre la unidad de trabajo y `CLS-027` escribe dentro de ella |
| SEQ-004 | UC-005, UC-006, UC-007 | CLS-044, CLS-004, CLS-022, CLS-023, CLS-025, CLS-033, CLS-037 | La unicidad de la bandera la impone `CLS-037`, no la pantalla |
| SEQ-005 | UC-004, UC-008 | CLS-041, CLS-045, CLS-001, CLS-006, CLS-011, CLS-013, CLS-014, CLS-015 | El estado del día y el botón se rinden en `CLS-013`; el borde del mes se calcula en `CLS-014` |

```plantuml
@startuml
title SEQ-001 en objetos de diseno - UC-001 con las clases reales, la frontera de la transaccion y el reintento del cliente (FR-001, FR-011, CON-021, AC-005, ADR-008)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 165
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado\n(STK-004)" as E
participant "CLS-040\nPaginaPrincipal\n«page»" as PG
participant "CLS-001\nFichajePageModel\n«page model»" as PM
participant "CLS-008\nColaDeReintento\n«script» localStorage" as Q
participant "CLS-009\nServicioDeSesion\n«service» COMP-002" as ID
participant "CLS-011\nServicioDeFichajes\n«service» COMP-004" as FIC
participant "CLS-012\nValidadorDeSecuencia\n«domain»" as VAL
participant "CLS-013\nCompositorDeDias\n«domain»" as COMP
participant "CLS-032\nRepositorioDeMarcas\n«persistence»" as REPO
database "CLS-030 ContextoDelPortal\nPostgreSQL 18" as DB

E -> PG : abre la pagina principal
PG -> PM : OnGetAsync(ct)
PM -> ID : NivelDePermisoAsync(ct) [INT-001]
ID --> PM : Empleado
PM -> FIC : EstadoDelDiaAsync(empleado, ct) [INT-002]
FIC -> REPO : UltimaDelDiaAsync(empleado, ventana, ct) [INT-007]
REPO -> DB : SELECT ultima marca del dia local
DB --> REPO : marca o ninguna
REPO --> FIC : la marca vigente
FIC -> COMP : DelDia(marcas, zonaMadrid)
COMP --> FIC : DiaPresentable con estado, boton, texto y clase
FIC --> PM : DiaPresentable [Portal.Contracts]
PM --> PG : Dias : IReadOnlyList<DiaPresentable>
PG --> E : un solo boton, con el texto y el color\nya decididos

E -> PG : pulsa el boton
PG -> Q : Encolar(PulsacionPendiente)
note right of Q
  El script sella InstantePulsado = ahora y
  Clave = Guid nuevo, y InstanteDeCaducidad =
  ahora + 5 min. CON-021: el instante es el
  del clic, y no se recalcula en el reintento.
end note
PG -> PM : OnPostFicharAsync(tipo, instante, clave, ct)
PM -> FIC : FicharAsync(empleado, tipo, instante, clave, ct)
activate FIC
FIC -> VAL : Admite(dia, tipo)
VAL --> FIC : valido
FIC -> REPO : InsertarSiNoExisteAsync(marca, ct)
REPO -> DB : INSERT ... ON CONFLICT\n(clave_idempotencia) DO NOTHING
alt 1 fila insertada
  DB --> REPO : insertada
  REPO --> FIC : la marca nueva
  FIC --> PM : ResultadoDeFichaje (EsReintento = false)
  PM -> Q : Borrar()
  PM --> E : entrada registrada a las 08:14
else 0 filas - la clave ya existia
  DB --> REPO : conflicto
  REPO -> DB : SELECT por clave
  DB --> REPO : la marca original
  REPO --> FIC : la marca original
  FIC --> PM : ResultadoDeFichaje (EsReintento = true)
  note right of FIC
    Respuesta correcta y no error: el arbitro es el
    indice unico de la base, no el proceso
    (ADR-003). La hora devuelta es la del clic.
  end note
  PM -> Q : Borrar()
  PM --> E : confirmacion con la hora original
end
deactivate FIC

note over FIC, COMP
  Lo que cruza hacia CLS-001 es DiaPresentable, declarado en
  Portal.Contracts, y no DiaDeFichaje: ningun tipo de dominio
  aparece en la firma de INT-002 ni en el page model (ADR-008).
  DiaDeFichaje se queda dentro de COMP-004 como el intermedio que
  CLS-013 compone antes de rendirlo.
end note

note over FIC, DB
  Esta ruta NO toca INT-005: la marca es su propio registro
  (SS-F-08, ADR-004). Es la unica escritura del unico camino
  con umbral de 1 s (SS-P-02), y no abre transaccion
  explicita: un INSERT es su propia unidad atomica.
end note
@enduml
```

```plantuml
@startuml
title SEQ-002 en objetos de diseno - UC-003 y UC-010, proyeccion sin copia y la unica escritura sobre una persona (FR-009, FR-010, CON-012, R001)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 165
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado\no Administrador de RRHH" as E
participant "CLS-043\nPaginaDirectorio\n«page»" as PG
participant "CLS-003\nDirectorioPageModel\n«page model»" as PM
participant "CLS-016\nServicioDeDirectorio\n«service» COMP-003" as DIR
participant "CLS-019\nClienteLdapDeAtributos\n«adapter» INT-011" as LDAP
participant "CLS-021\nProyectorDeFichas\n«domain»" as PROY
participant "CLS-034\nRepositorioDeCategorias" as RCAT
participant "CLS-027\nServicioDeAuditoria" as AUD
participant "CLS-031\nUnidadDeTrabajo" as UT
database "Active Directory\n«sustituto en desarrollo»" as AD
database "CLS-030 ContextoDelPortal" as DB

== UC-003: leer el directorio ==
E -> PG : abre el directorio con un criterio
PG -> PM : OnGetAsync(criterio, ct)
PM -> DIR : BuscarAsync(criterio, ct) [INT-004]
activate DIR
DIR -> LDAP : BuscarAsync(criterio, ct)
LDAP -> AD : consulta LDAP con el filtro\n(solo lectura, CON-013)
alt AD responde
  AD --> LDAP : atributos, algunos vacios (R001)
  LDAP --> DIR : AtributosDeAd[]
  DIR -> RCAT : PorEmpleadosAsync(ids, ct) [INT-009]
  RCAT -> DB : SELECT categorias por id de AD
  DB --> RCAT : las que existan
  RCAT --> DIR : diccionario id -> categoria
  DIR -> PROY : Proyectar(atributos, categorias)
  PROY --> DIR : FichaDeEmpleado[] con huecos vacios
  note right of PROY
    Un atributo vacio se proyecta vacio y la
    ficha NO se omite (SS-U-08): el portal no
    inventa un dato corporativo que no posee.
  end note
  DIR --> PM : ResultadoDeDirectorio (Disponible)
  PM --> E : las fichas; la ausencia como raya
else AD no responde
  AD --> LDAP : error o tiempo agotado
  LDAP --> DIR : excepcion
  DIR --> PM : ResultadoDeDirectorio (Indisponible)
  PM --> E : «El directorio no esta disponible»\ncon reintentar, nunca una lista vacia
  note right of DIR
    Una lista vacia por AD caida se leeria como
    «no hay companeros»: la lectura falsa que
    SS-R-03 prohibe (AC-003).
  end note
end
deactivate DIR

== UC-010: la unica escritura sobre una persona ==
E -> PG : elige la categoria de una ficha y guarda
PG -> PM : OnPostCategoriaAsync(empleado, categoria, ct)
PM -> DIR : AsignarCategoriaAsync(empleado, categoria, ct)
activate DIR
DIR -> DIR : nivel = Rrhh
DIR -> LDAP : LeerAsync({empleado}, ct) [INT-011]
LDAP -> AD : resuelve el identificador
alt el identificador no resuelve a una persona
  AD --> LDAP : sin resultado
  LDAP --> DIR : lista vacia
  DIR --> PM : rechazo (EmpleadoNoResuelto)
  PM --> E : la categoria no se ha guardado
  note right of DIR
    Ni fila de categoria ni registro de auditoria: un
    rastro de un acto sobre nadie es lo que NFR-003
    existe para impedir. FR-010 asigna la categoria
    «desde la propia pantalla del directorio», es decir
    sobre una persona que el directorio ha resuelto.
  end note
else la persona existe en AD
  AD --> LDAP : sus atributos
  LDAP --> DIR : un resultado
  DIR -> UT : EjecutarAsync(trabajo, ct)
  activate UT
  UT -> DB : BEGIN
  UT -> RCAT : GuardarAsync o BorrarAsync(categoria, ct)
  RCAT -> DB : UPSERT o DELETE del par id -> categoria
  DIR -> AUD : RegistrarAccionAsync(cambiarCategoria, ct) [INT-005]
  AUD -> DB : INSERT registros_de_accion\nmisma transaccion
  UT -> DB : COMMIT
  UT --> DIR : confirmado
  deactivate UT
  DIR --> PM : ResultadoDeCategoria
  PM --> E : la ficha muestra la categoria nueva
end
deactivate DIR

note over DIR, DB
  El portal NO guarda nombre, puesto, departamento, oficina, email ni
  extension: se proyectan en tiempo de lectura y nunca se copian
  (CON-012, ADR-002). No hay proceso de sincronizacion ni
  reconciliacion que escribir, y ninguna operacion escribe en AD
  (CON-013). El puerto INT-011 se lee aqui y no se escribe nunca.
end note

note over AUD
  RegistroDeAccion, no RegistroDeCorreccionDeFichaje: cambiar la
  categoria lleva autor y hora y NO lleva valor anterior ni motivo
  (NFR-003, ADR-004, R006). El elemento afectado es el identificador
  de AD y viaja como string, que es el tipo de la columna.
end note
@enduml
```

```plantuml
@startuml
title SEQ-003 en objetos de diseno - UC-009, la unica ruta que escribe marca y rastro en la misma transaccion (FR-003, NFR-003, SS-R-08)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 165
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Administrador\nde RRHH (STK-001)" as R
participant "CLS-041\nPaginaFichajes\n«page»" as PG
participant "CLS-005\nCorreccionPageModel\n«page model»" as PM
participant "CLS-007\nGuardaDeNivel\n«guard»" as G
participant "CLS-011\nServicioDeFichajes\n«service» COMP-004" as FIC
participant "CLS-031\nUnidadDeTrabajo\n«persistence»" as UT
participant "CLS-027\nServicioDeAuditoria\n«service» COMP-006" as AUD
participant "CLS-032\nRepositorioDeMarcas" as REPO
participant "CLS-035\nRepositorioDeAuditoria" as RA
database "CLS-030 ContextoDelPortal\nPostgreSQL 18" as DB

R -> PG : corrige una marca y escribe el motivo
PG -> PM : OnPostCorregirAsync(empleado, correccion, ct)
PM -> G : ExigirAsync(sesion, Rrhh, ct)
G --> PM : permitido
PM -> FIC : CorregirAsync(empleado, correccion, ct) [INT-002]
activate FIC
FIC -> FIC : el motivo no esta vacio\ny el empleado se resuelve
FIC -> UT : EjecutarAsync(trabajo, ct) [INT-006]
activate UT
UT -> DB : BEGIN
UT -> REPO : PorIdAsync(marca, ct) [INT-007]
REPO --> UT : valor_anterior, o ausencia
UT -> REPO : SustituirAsync(marca corregida, ct)
REPO -> DB : UPDATE o INSERT de la marca
UT -> AUD : RegistrarCorreccionDeFichajeAsync(datos, ct) [INT-005]
activate AUD
AUD -> RA : AgregarCorreccionDeFichajeAsync(registro, ct) [INT-010]
RA -> DB : INSERT correcciones_de_fichaje\nmismo contexto, misma transaccion
RA --> AUD : registrado
AUD --> UT : registrado
deactivate AUD
alt todo correcto
  UT -> DB : COMMIT
  UT --> FIC : correccion registrada
  FIC --> PM : ResultadoDeCorreccion
  PM --> R : el dia queda completo con su rastro
else el rastro de auditoria falla
  UT -> DB : ROLLBACK
  UT --> FIC : se propaga el fallo
  PM --> R : se explica por que no se registro
  note right of UT
    Accion sin rastro es el estado que SS-R-08
    prohibe: si el registro falla, la marca no
    se confirma.
  end note
end
deactivate UT
deactivate FIC

note over AUD, DB
  CLS-027 NO abre su propia transaccion: escribe sobre la
  UnidadDeTrabajo que le pasa CLS-011. Esa precondicion es el
  contrato entero de INT-005 y la que hace atomica la accion
  con su rastro (ADR-004).
end note

note over PM
  La guarda se comprueba aqui Y en CLS-011. No es redundancia:
  aqui decide que la pagina se dibuje, alli si la operacion se
  ejecuta. Una peticion construida a mano no pasa por la pagina
  pero si por el servicio (SS-F-02).
end note
@enduml
```

```plantuml
@startuml
title SEQ-004 en objetos de diseno - UC-005, UC-006 y UC-007 con el destacado como restriccion de esquema (FR-005 a FR-008, ADR-006)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 165
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Administrador\nde RRHH (STK-001)" as R
participant "CLS-044\nPaginaEditorial\n«page»" as PG
participant "CLS-004\nEditorialPageModel\n«page model»" as PM
participant "CLS-022\nServicioEditorial\n«service» COMP-005" as NOT
participant "CLS-023\nValidadorDeNoticia\n«domain»" as VAL
participant "CLS-025\nAplicadorDeDestacado\n«domain»" as DES
participant "CLS-031\nUnidadDeTrabajo" as UT
participant "CLS-033\nRepositorioDeNoticias" as REPO
participant "CLS-037\nMapaDeNoticia\nindice parcial" as MAP
database "CLS-030 ContextoDelPortal\nPostgreSQL 18" as DB

== Publicar o editar: una ruta, dos actos auditados ==
R -> PG : titulo, cuerpo, fecha, categoria\ny la casilla de destacar
PG -> PM : OnPostPublicarAsync o OnPostEditarAsync
PM -> NOT : PublicarAsync o EditarAsync [INT-003]
activate NOT
NOT -> VAL : Validar(borrador)
alt falta un campo o la categoria no es del catalogo
  VAL --> NOT : campo senalado
  NOT --> PM : rechazo
  PM --> R : el formulario conserva lo escrito
  note right of NOT
    Un rechazo no abre transaccion y no deja
    registro: no ocurrio el acto que NFR-003
    audita (SS-F-09).
  end note
else validacion superada
  VAL --> NOT : valida
  NOT -> UT : EjecutarAsync(trabajo, ct)
  activate UT
  UT -> DB : BEGIN
  UT -> REPO : AgregarAsync o GuardarAsync
  REPO -> DB : INSERT o UPDATE de la noticia
  NOT -> DES : Resolver(borrador, noticia)
  DES --> NOT : bandera
  opt la marco como destacada
    UT -> REPO : RetirarDestacadoAsync(excepto: id, ct)
    REPO -> MAP : indice parcial sobre destacada = true
    REPO -> DB : UPDATE noticias SET destacada = false\nWHERE destacada = true AND id <> @id
    note right of MAP
      Como mucho un banner lo garantiza este indice
      y no la pantalla: dos administradores a la vez
      no dejan dos banderas (ADR-006, SS-U-09).
    end note
  end
  NOT -> DB : INSERT registros_de_accion\nmisma transaccion
  UT -> DB : COMMIT
  UT --> NOT : confirmado
  NOT --> PM : noticia publicada o editada
  PM --> R : la noticia aparece para los empleados
  deactivate UT
end
deactivate NOT

== Despublicar: cambia estado, nunca borra ==
R -> PG : pide despublicar una noticia
PG -> PM : OnPostDespublicarAsync(id, ct)
PM -> NOT : DespublicarAsync(id, ct)
activate NOT
NOT -> REPO : PorIdAsync(id, ct)
REPO --> NOT : la noticia
alt ya esta despublicada
  NOT --> PM : no hay nada que despublicar
  note right of NOT
    Despublicar dos veces no produce un segundo
    registro: el acto no ocurrio dos veces.
  end note
else esta publicada
  NOT -> UT : EjecutarAsync(trabajo, ct)
  UT -> DB : BEGIN
  UT -> REPO : GuardarAsync(noticia.Publicada = false)
  REPO -> DB : UPDATE noticias SET publicada = false
  note right of REPO
    Ninguna operacion ejecuta DELETE sobre
    noticias: despublicar oculta y el registro se
    queda para el rastro (FR-007, SS-F-10).
  end note
  NOT -> DB : INSERT registros_de_accion
  UT -> DB : COMMIT
  UT --> NOT : confirmado
  NOT --> PM : ya no aparece para los empleados
  deactivate UT
end
deactivate NOT
@enduml
```

```plantuml
@startuml
title SEQ-005 en objetos de diseno - UC-004 y UC-008, dos rutas de solo lectura y el mes natural en hora local (FR-001, FR-002, SS-R-07, ADR-008)
skinparam sequenceMessageAlign left
skinparam maxMessageSize 165
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

actor "Empleado\no Administrador de RRHH" as A
participant "CLS-041\nPaginaFichajes\n«page»" as PG
participant "CLS-045\nPaginaInforme\n«page»" as PI
participant "CLS-001\nFichajePageModel" as PM1
participant "CLS-006\nInformePageModel" as PM2
participant "CLS-011\nServicioDeFichajes\n«service» COMP-004" as FIC
participant "CLS-013\nCompositorDeDias\n«domain»" as COMP
participant "CLS-014\nCalculadoraDePeriodo\n«domain»" as PER
participant "CLS-015\nEscritorDeInformeCsv\n«domain»" as CSV
participant "CLS-032\nRepositorioDeMarcas" as REPO
database "CLS-030 ContextoDelPortal" as DB

== UC-004: dos escenarios, una sola consulta ==
A -> PG : abre el historico
PG -> PM1 : OnGetAsync(ct)
alt nivel empleado
  PM1 -> FIC : MesEnCursoAsync(empleado, ct) [INT-002]
  FIC -> PER : MesDeHoy(ahora, zonaMadrid)
  PER --> FIC : PeriodoMensual del mes en curso
else nivel RRHH
  PM1 -> FIC : HistoricoAsync(empleado, periodo, ct)
end
activate FIC
FIC -> PER : VentanaEnMadrid(periodo, zonaMadrid)
PER --> FIC : 00:00 del primer dia a 23:59:59.999999 del ultimo
note right of PER
  Un borde calculado en UTC pierde o duplica marcas
  en la ultima hora del mes (SS-R-07). Es el segundo
  y ultimo punto de conversion a hora local.
end note
FIC -> REPO : DelPeriodoAsync(empleado, desde, hasta, ct) [INT-007]
REPO -> DB : SELECT marcas del periodo
DB --> REPO : marcas
REPO --> FIC : las marcas
FIC -> COMP : Componer(marcas, zonaMadrid)
COMP --> FIC : DiaPresentable[] con estado, boton,\ntexto y clase ya rendidos
note right of COMP
  El estado (Completo, EnProgreso, Corregido) se DERIVA
  de las marcas y no se guarda: no puede desviarse tras
  una correccion porque no existe aparte de ellas. Cada
  dia de la tabla llega con su boton y su clase, o con
  Boton = Ninguno si la jornada esta cerrada.
end note
FIC --> PM1 : IReadOnlyList<DiaPresentable> [Portal.Contracts]
deactivate FIC
PM1 --> A : una fila por dia, lo mas reciente primero

== UC-008: exportar el mes natural ==
A -> PI : elige el mes
PI -> PM2 : OnGetAsync(periodo, ct)
PM2 -> FIC : ExportarMesAsync(periodo, ct)
activate FIC
FIC -> PER : VentanaEnMadrid(periodo, zonaMadrid)
PER --> FIC : la ventana
FIC -> REPO : DelPeriodoAsync(desde, hasta, ct)
REPO --> FIC : las marcas
alt hay marcas
  FIC -> CSV : EscribirAsync(destino, marcas, periodo, ct)
  CSV --> FIC : el flujo en RFC 4180, con cada instante\nen Europe/Madrid
  note right of CSV
    Las dos marcas de la hora repetida de octubre son
    distinguibles porque el instante se guardo absoluto
    (R007). La conversion ocurre aqui y al renderizar,
    y en ningun otro sitio.
  end note
else no hay marcas
  FIC -> CSV : EscribirAsync con la lista vacia
  CSV --> FIC : el flujo con cabecera y sin filas
  note right of CSV
    Un mes sin fichajes es un resultado valido, no un
    error: el portal arranca vacio y no importa el
    Excel historico (CON-018).
  end note
end
FIC --> PM2 : el flujo
deactivate FIC
PM2 --> A : descarga el CSV

note over FIC
  Las dos rutas son de SOLO LECTURA: no escriben marca ni registro de
  auditoria (SS-F-08). La exportacion no tiene umbral de tiempo
  declarado (SS-P-04): NFR-001 no la nombra.
end note
@enduml
```

**La frontera de transacción, que es lo que estas cinco realizaciones añaden a las cinco de análisis.** `CLS-011`, `CLS-016` y `CLS-022` abren la unidad de trabajo con `INT-006`; `CLS-027` escribe dentro de ella con `INT-010` y no abre nada. La consecuencia es que `SEQ-003` y `SEQ-004` muestran `BEGIN` y `COMMIT` explícitos alrededor de dos escrituras, y `SEQ-001` no muestra ninguno: la ruta de fichar hace un solo `INSERT`, que es su propia unidad atómica y no necesita una transacción explícita. Esa asimetría es `ADR-004` y `ADR-005` leídos juntos, y no una inconsistencia.

**El día cruza a `CLS-001` como `DiaPresentable` y ese es el cambio que `ADR-008` imprime en estas dos realizaciones.** `SEQ-001` y `SEQ-005` muestran que `CLS-011` compone el día con `CLS-013` y lo devuelve en el tipo de `Portal.Contracts`, con el estado, el botón, su texto y su clase ya resueltos. `DiaDeFichaje` no aparece en ninguna firma que `Portal.Web` alcance: se queda dentro de `COMP-004` como el intermedio que `CLS-013` compone antes de rendirlo. La consecuencia verificable es que `CLS-001` no tiene campo donde recibir un día a medio componer, y por tanto no puede derivar el botón por su cuenta.

**La segunda escritura que UC-010 gana antes de la transacción.** `AsignarCategoriaAsync` resuelve el identificador contra `INT-011` **antes** de abrir la unidad de trabajo, y el rechazo ocurre fuera de ella. No es una lectura redundante con la que hizo la pantalla al listar: el contrato de subsistema es alcanzable sin pasar por la pantalla, y una categoría escrita para un identificador que AD no resuelve dejaría en `registros_de_accion` un rastro de un acto sobre nadie. La comprobación usa el puerto que la clase ya tiene y no añade ni contrato ni nivel.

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

### Mapeo objeto-relacional por tipo persistido

| Clase de diseño | Tabla | Identidad | Conversión de tipo | Política de carga |
|---|---|---|---|---|
| `CLS-046 MarcaDeFichaje` | `marcas_de_fichaje` | `uuid` generado en el código al sellar la pulsación | `Guid`→`uuid`; `DateTimeOffset`→`timestamptz` (Npgsql lo mapea sin conversión); `DateOnly`→`date` para `fecha_local`, proyectada al insertar; los dos enumerados→`smallint` | Sin carga diferida: las marcas se piden por ventana con `INT-007` y se componen en días en memoria |
| `CLS-026 Noticia` | `noticias` | `uuid` generado en el código al publicar | `Guid`→`uuid`; `DateTimeOffset`→`timestamptz`; `CategoriaDeNoticia`→`smallint`; dos `bool`→`boolean`; `string`→`text` | Sin carga diferida: la lista y el banner son dos consultas y ninguna navega a otra tabla |
| `CLS-047 CategoriaDelTrabajador` | `categorias_del_trabajador` | **El identificador de AD es la clave**, no un `id` sustituto | `string`→`varchar(128)`; `CategoriaDeTrabajador?`→`smallint NULL` (nulo, nunca cadena vacía) | Sin carga diferida: el directorio lee las categorías de la página en una sola llamada |
| `CLS-028 RegistroDeAccion` | `registros_de_accion` | `uuid` generado en el código | `Guid`→`uuid`; `DateTimeOffset`→`timestamptz`; `TipoDeAccionAuditada`→`smallint`; `string`→`varchar(128)` para `elemento_afectado` | Solo escritura desde el portal; se lee en la consulta de rastro |
| `CLS-029 RegistroDeCorreccionDeFichaje` | `correcciones_de_fichaje` | `uuid` generado en el código | `Guid`→`uuid`; `DateTimeOffset`→`timestamptz`; `Guid`→`uuid` para `marca_afectada`; dos `string` no anulables→`text NOT NULL` | Solo escritura desde el portal; se lee en la consulta de rastro |

**`CLS-028.ElementoAfectado` es `string` en la clase y `varchar(128)` en la tabla, y las dos lo dicen igual.** La columna no puede ser `uuid` por una razón que el esquema no puede eludir: la cuarta acción auditada, «cambiar la categoría de un trabajador», nombra a una persona de Active Directory y las otras tres nombran una noticia. El valor se escribe en dos formas canónicas: el UUID de la noticia en sus 36 caracteres, o el identificador de AD tal cual. El atributo de la clase es `string`, el mapeo es directo y no hay conversión que sostener.

**`CLS-029` sí mantiene `Guid`, y la diferencia no es un descuido.** `MarcaAfectada : Guid` mapea a `marca_afectada : uuid FK`, que apunta a una sola tabla con una sola forma de identidad. Las dos clases no comparten el tipo de su referencia porque sus referencias no apuntan a lo mismo: una nombra un elemento de dos dominios de identidad distintos y la otra una fila de una tabla concreta.

**Ningún `DateTimeOffset` baja a `timestamp without time zone`, y es la decisión que `R007` vuelve obligatoria.** Un `timestamp` desnudo pierde el desplazamiento y, en la noche del cambio de hora de octubre, dos marcas de la misma hora local se vuelven indistinguibles: es exactamente el defecto que el informe mensual arrastraría (`FR-002`, `SS-R-07`). Con `timestamptz` PostgreSQL guarda el instante absoluto y aplica `Europe/Madrid` solo al leer, que es donde `CLS-014` y `CLS-015` la aplican.

**La identidad de `CLS-047` es el caso que se aparta del resto y tiene motivo.** Las otras cuatro tablas llevan `uuid` porque su identidad la crea el portal. La categoría del trabajador no crea identidad: la persona ya existe en AD y `CON-012` prohíbe cualquier otra cosa sobre ella. Un `id` sustituto añadiría una columna que unir en cada búsqueda del directorio y obligaría a un índice único sobre `empleado_id_ad` para impedir duplicados — la misma clave con un índice de más.

**Sin carga diferida, sin `Include`, sin colecciones de navegación.** Las cinco entidades no declaran propiedades de navegación entre sí: `CLS-030` configura las relaciones y los repositorios devuelven lo que la operación necesita. La razón está en `NFR-002`: el portal no mantiene estado entre peticiones y usa un contexto por petición que se descarta al terminar. Una carga diferida activada dispararía consultas fuera de la transacción y, en la ruta de `CorregirAsync`, podría escribir el rastro por una segunda conexión y romper `SS-R-08` sin que ninguna prueba de camino feliz lo delatara.

### Política de conexión, concurrencia y aislamiento

```plantuml
@startuml
title Politica de conexion, concurrencia y aislamiento - que garantiza cada decision y que requisito la obliga (NFR-002, SS-R-08, ADR-003)
skinparam shadowing false
skinparam packageStyle rectangle
skinparam componentStyle rectangle
skinparam componentBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Peticion HTTP - una por operacion" {
  component "CLS-030 ContextoDelPortal\nuna instancia por peticion\nse descarta al terminar" as CTX
  component "CLS-031 UnidadDeTrabajo\nuna transaccion por operacion auditada" as UDT
}

package "Agrupacion de conexiones - la unica salida hacia PostgreSQL" {
  component "Grupo de conexiones\nNpgsql, residente en el proceso" as POOL
  component "PostgreSQL 18\ninstalado por Infraestructura" as PG
}

package "Propiedades que el esquema ya garantiza sin bloquear al lector" {
  component "UQ_marcas_clave_idempotencia\ny UQ_marcas_dia_tipo" as UQ
  component "UQX_noticias_una_destacada\nWHERE destacada" as UQX
}

CTX --> UDT
UDT --> POOL
POOL --> PG
UQ ..> PG : arbitra en la base,\nno en el proceso
UQX ..> PG : arbitra el banner\nsin bloquear la lectura

note right of CTX
  Sin instancia compartida entre peticiones.
  El contexto vive lo que la peticion: no hay
  estado de sesion que invalidar, de modo que una
  pestana abierta no ve datos de otra (NFR-002).
end note

note right of UDT
  Nivel de aislamiento Read Committed, el
  predeterminado de PostgreSQL. No se sube: las
  dos carreras que importan —el reintento y el
  segundo banner— las resuelve una restriccion de
  unicidad y no un bloqueo, que es lo que mantiene
  el fichaje por debajo del segundo
  (SS-P-02, ADR-003).
end note

note bottom of POOL
  Grupo acotado y ninguna conexion de larga vida
  abierta por un rol de agente: una conexion que
  se abre fuera de una peticion sobrevive al
  despliegue y mantiene bloqueado el esquema.
end note
@enduml
```

| Decisión | Valor | Requisito que la obliga | Qué se rompe con el otro valor |
|---|---|---|---|
| Alcance del contexto | Una instancia por petición, descartada al terminar | `NFR-002` — sin estado entre peticiones y sin ventana fuera de horario para reiniciar | Un contexto compartido sirve datos de una petición en otra y una pestaña abierta ve marcas ajenas |
| Transacción | Una por operación auditada, abierta por el subsistema de dominio | `SS-R-08` — acción y rastro en la misma transacción | Con una transacción por repositorio, la segunda escritura puede fallar y dejar el acto sin rastro |
| Nivel de aislamiento | `Read Committed` (predeterminado) | `SS-P-02` — el fichaje responde en menos de un segundo | `Serializable` convertiría un doble clic en un fallo por serialización en la operación con umbral de un segundo |
| Arbitraje de la carrera del reintento | Restricción de unicidad, no bloqueo de aplicación | `ADR-003`, `AC-005` | Un bloqueo en proceso no sobrevive al reinicio que el corte de red puede provocar |
| Arbitraje de la carrera del banner | Índice único parcial, no bloqueo de aplicación | `ADR-006`, `SS-U-09` | Con un bloqueo, dos administradores en dos servidores dejarían dos banderas |
| Conexiones | Grupo acotado del proceso; ninguna conexión de agente de larga vida | `NFR-002`, `CON-017` | Una conexión abierta por un rol de agente sobrevive al despliegue y bloquea el esquema |

**Por qué no se sube el nivel de aislamiento.** Las dos únicas carreras del sistema están identificadas y las resuelve el esquema: la clave de idempotencia para el reintento y el índice parcial para el banner. Subir a `Serializable` haría que el doble clic —que es justo el caso frecuente— pudiera abortar por conflicto de serialización, obligando a un reintento en la operación que tiene un umbral de un segundo. La restricción de unicidad es el mecanismo correcto porque arbitra en la base, sobrevive al reinicio y no cuesta una espera.

**Por qué no hay bloqueo optimista con columna de versión.** No hay dos actores que editen la misma fila. Una noticia la edita RRHH, y el caso de dos administradores simultáneos ya lo arbitra el índice parcial sobre la bandera; una columna de versión añadiría un campo y una comprobación en cada escritura para un conflicto que el alcance no declara. La consecuencia se asume: si dos administradores editan la misma noticia a la vez, gana la última escritura y el rastro conserva las dos ediciones, que es lo que `FR-006` pide del rastro.

### Persistencia física — mecanismo, convención de nombres y alcance

**La cadena de mecanismos queda cerrada hasta el motor declarado.** El mecanismo de análisis es «el portal necesita conservar marcas, noticias, categorías y rastro entre reinicios». El mecanismo de diseño es un repositorio sobre un modelo relacional normalizado, con transacción explícita por operación auditada y dos restricciones de unicidad que arbitran en la base y no en el proceso. El mecanismo de implementación es **PostgreSQL 18** (`CON-003`), última versión mayor fijada con el parche flotante, instalada por Infraestructura sobre el parque de Windows Server interno (`CON-007`, `CON-017`). El motor lo declaró el stakeholder, así que el nivel de implementación se nombra; ningún elemento de estos bloques depende de una versión menor.

**Convención de nombres, que es lo único que el Implementer necesita para no elegir.** Tablas y columnas en `snake_case`, en español. `noticias` conserva el plural del dominio; el resto de tablas nombra el tipo persistido. Toda referencia a una persona lleva el sufijo `_id_ad`, porque ese valor es de AD y nunca una clave ajena local. Claves primarias `id`; restricciones con prefijo `UQ_`, `UQX_`, `IX_`, `CK_` y `FK_` y un nombre que dice qué garantizan. Un solo esquema, `portal`, y ningún prefijo de esquema en el nombre de la tabla.

**Estos bloques no declaran la familia `TBL-NNN`.** Esa familia pertenece al Data Model, que el Development Case no tiene disparado en este proyecto; una etiqueta acuñada aquí no la reconocería ningún árbol de traza. Los cinco tipos persistidos se nombran por su clase de diseño `CLS-NNN` —que las filas de trazabilidad de este documento ya declaran— y por su nombre físico de tabla.

### Clases de datos persistidas — tipos y las tres restricciones de unicidad

Cinco tipos se persisten y ninguno más. Este bloque fija lo que un cambio posterior rompería sin que ningún requisito lo delatara: el tipo del instante, las dos restricciones de unicidad de la marca, el índice parcial del banner y la separación de los dos tipos de auditoría. Las mismas cinco tablas, con las mismas columnas y la misma nulabilidad, están en «Esquema físico de las cinco tablas»: este bloque es su vista de clases y no una segunda declaración.

```plantuml
@startuml
title Vista de datos del Design Model - los cinco tipos persistidos, sus columnas y las tres restricciones de unicidad (CON-012, NFR-003, R005, R006, R007)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "COMP-004 Registro de Fichajes" {
  class "CLS-046 MarcaDeFichaje\ntabla marcas_de_fichaje" as MARCA {
    id : uuid PK
    empleado_id_ad : varchar(128) NOT NULL
    tipo : smallint NOT NULL
    fecha_local : date NOT NULL
    instante_pulsacion : timestamptz NOT NULL
    clave_idempotencia : uuid NOT NULL
    origen : smallint NOT NULL
    --
    UQ_marcas_clave_idempotencia (clave_idempotencia)
    UQ_marcas_dia_tipo (empleado_id_ad, fecha_local, tipo)
  }
}

package "COMP-005 Gestion Editorial" {
  class "CLS-026 Noticia\ntabla noticias" as NOTICIA {
    id : uuid PK
    titulo : text NOT NULL
    cuerpo : text NOT NULL
    fecha : timestamptz NOT NULL
    categoria : smallint NOT NULL
    destacada : boolean NOT NULL
    publicada : boolean NOT NULL
    --
    UQX_noticias_una_destacada (destacada) WHERE destacada
  }
}

package "COMP-003 lo unico que el portal posee de una persona" {
  class "CLS-047 CategoriaDelTrabajador\ntabla categorias_del_trabajador" as CATEGORIA {
    empleado_id_ad : varchar(128) PK
    categoria : smallint NULL
  }
}

package "COMP-006 Rastro de Auditoria - dos tablas, no una con columnas nulas" {
  class "CLS-028 RegistroDeAccion\ntabla registros_de_accion" as ACCION {
    id : uuid PK
    actor_id_ad : varchar(128) NOT NULL
    instante_acto : timestamptz NOT NULL
    accion : smallint NOT NULL
    elemento_afectado : varchar(128) NOT NULL
    --
    IX_registros_accion_elemento (elemento_afectado, instante_acto)
    sin clave ajena al elemento auditado
  }
  class "CLS-029 RegistroDeCorreccionDeFichaje\ntabla correcciones_de_fichaje" as CORRECCION {
    id : uuid PK
    actor_id_ad : varchar(128) NOT NULL
    instante_acto : timestamptz NOT NULL
    marca_afectada : uuid NOT NULL FK
    valor_anterior : text NOT NULL
    motivo : text NOT NULL
  }
}

MARCA "1" -- "0..*" CORRECCION : marca_afectada
NOTICIA "1" -- "0..*" ACCION : se audita con
CATEGORIA "1" -- "0..*" ACCION : se audita con

note bottom of MARCA
  Dos restricciones de unicidad y las dos son de
  esquema: clave_idempotencia —un reintento no crea
  una segunda marca (ADR-003, AC-005)— y la pareja
  (empleado_id_ad, fecha_local, tipo), que cubre el
  doble clic con dos claves distintas. fecha_local se
  proyecta al escribir porque una conversion de zona
  no es IMMUTABLE y no se puede indexar.
end note

note bottom of NOTICIA
  UQX_noticias_una_destacada es un indice unico
  PARCIAL con predicado: como mucho un banner,
  garantizado en la base y no en la pantalla
  (ADR-006, SS-U-09). publicada = false es el estado
  de una despublicada; ninguna operacion borra la
  fila (FR-007). titulo y cuerpo son text: SS-F-09
  declara que la validacion no mide longitud y una
  cota inventada seria un umbral que nadie declaro.
end note

note bottom of CATEGORIA
  PK sobre empleado_id_ad y dos columnas. No hay
  tabla de empleados: nombre, puesto, departamento,
  oficina, email y extension se proyectan de AD en
  tiempo de lectura (CON-012). Un esquema con tabla
  de empleados habria creado el proceso de
  sincronizacion que el alcance excluye.
end note

note bottom of ACCION
  Cuatro acciones en la columna accion. No lleva
  valor_anterior ni motivo: NFR-003 los reserva a la
  otra tabla. elemento_afectado es varchar(128) y no
  uuid porque la cuarta accion nombra un empleado de
  AD y las otras tres una noticia: un tipo unico con
  clave ajena no puede apuntar a dos dominios de
  identidad.
end note

note bottom of CORRECCION
  valor_anterior y motivo son NOT NULL: una
  correccion sin motivo no es representable ni en la
  firma ni en la tabla. Es la unica ruta que escribe
  marca y rastro en la misma transaccion (SS-R-08).
  La relacion con la marca vive aqui y no en una
  columna de marcas_de_fichaje: una correccion es un
  hecho posterior a la marca y la marca no debe
  cambiar cuando se corrige.
end note
@enduml
```

| Tipo persistido | Clave | Restricciones de unicidad | Qué se rompe sin ellas |
|---|---|---|---|
| `CLS-046 MarcaDeFichaje` | `id` | `clave_idempotencia` única | Un corte de tres minutos con cinco reintentos dejaría cinco entradas; el informe contaría cinco veces la misma jornada |
| `CLS-046 MarcaDeFichaje` | `id` | `(empleado_id_ad, fecha_local, tipo)` única | Un doble clic genera dos claves distintas y solo esta restricción impide dos entradas para el mismo día |
| `CLS-026 Noticia` | `id` | Índice parcial sobre `destacada` con predicado `= true` | Dos administradores a la vez dejarían dos banderas y el banner elegiría una por orden de lectura: la regla automática que el alcance excluye |
| `CLS-047 CategoriaDelTrabajador` | `empleado_id_ad` | Clave primaria | Dos asignaciones simultáneas dejarían dos filas y el directorio uniría con una por orden arbitrario |
| `CLS-028 RegistroDeAccion` | `id` | — | — |
| `CLS-029 RegistroDeCorreccionDeFichaje` | `id` | — | — |

**No hay tabla de empleados, y su ausencia es el diseño.** El portal guarda únicamente «id de usuario de AD → categoría» (`CON-012`). Las otras cinco columnas que el directorio muestra se proyectan en tiempo de lectura. Un esquema que tuviera una tabla de empleados habría creado el proceso de sincronización que el alcance excluye, y ninguna de las cinco propiedades que el portal promete lo necesitaría.

**Dos tablas de auditoría y no una con columnas anulables.** `valor_anterior` y `motivo` son `NOT NULL` en su tabla y no existen en la otra. Un molde único iguala los dos grupos y pierde la distinción que `NFR-003` fija y que `R006` registra como riesgo; con dos tablas, escribir un motivo al publicar una noticia no compila.

**La corrección se relaciona con la marca desde su propia tabla.** `correcciones_de_fichaje.marca_afectada` apunta a `marcas_de_fichaje.id` con `ON DELETE RESTRICT`, y `marcas_de_fichaje` no lleva ninguna columna que apunte de vuelta. Una corrección es un hecho posterior a la marca y la marca no cambia porque se la corrija: el vínculo lo declara el rastro, que es donde `NFR-003` lo quiere. Una columna en la marca obligaría a actualizarla en cada corrección posterior y haría mutar la fila auditada, que es lo contrario de un rastro.

### Esquema físico de las cinco tablas

```plantuml
@startuml
title Esquema fisico del portal - cinco tablas, tipos, nulabilidad y restricciones (PostgreSQL 18, CON-003)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Esquema portal de PostgreSQL 18 - un solo esquema, instalado por Infraestructura (CON-003, CON-007)" {

  class "marcas_de_fichaje\n«CLS-046 MarcaDeFichaje»" as T1 {
    id : uuid PK
    empleado_id_ad : varchar(128) NOT NULL
    tipo : smallint NOT NULL
    fecha_local : date NOT NULL
    instante_pulsacion : timestamptz NOT NULL
    clave_idempotencia : uuid NOT NULL
    origen : smallint NOT NULL
    --
    UQ_marcas_clave_idempotencia (clave_idempotencia)
    UQ_marcas_dia_tipo (empleado_id_ad, fecha_local, tipo)
    IX_marcas_empleado_instante (empleado_id_ad, instante_pulsacion)
    CK_marcas_tipo 1..2
    CK_marcas_origen 1..2
    CK_marcas_empleado_minusculas
  }

  class "noticias\n«CLS-026 Noticia»" as T2 {
    id : uuid PK
    titulo : text NOT NULL
    cuerpo : text NOT NULL
    fecha : timestamptz NOT NULL
    categoria : smallint NOT NULL
    destacada : boolean NOT NULL
    publicada : boolean NOT NULL
    --
    UQX_noticias_una_destacada (destacada) WHERE destacada
    IX_noticias_publicadas_fecha (fecha DESC) WHERE publicada
    CK_noticias_categoria 1..4
  }

  class "categorias_del_trabajador\n«CLS-047 CategoriaDelTrabajador»" as T3 {
    empleado_id_ad : varchar(128) PK
    categoria : smallint NULL
    --
    CK_categorias_valor NULL o 1..4
    CK_categorias_empleado_minusculas
  }

  class "registros_de_accion\n«CLS-028 RegistroDeAccion»" as T4 {
    id : uuid PK
    actor_id_ad : varchar(128) NOT NULL
    instante_acto : timestamptz NOT NULL
    accion : smallint NOT NULL
    elemento_afectado : varchar(128) NOT NULL
    --
    IX_registros_accion_elemento (elemento_afectado, instante_acto)
    CK_registros_accion_accion 1..4
    sin clave ajena al elemento auditado
  }

  class "correcciones_de_fichaje\n«CLS-029 RegistroDeCorreccionDeFichaje»" as T5 {
    id : uuid PK
    actor_id_ad : varchar(128) NOT NULL
    instante_acto : timestamptz NOT NULL
    marca_afectada : uuid NOT NULL FK
    valor_anterior : text NOT NULL
    motivo : text NOT NULL
    --
    FK_correcciones_marca -> marcas_de_fichaje.id
    IX_correcciones_marca (marca_afectada)
    CK_correcciones_motivo_no_vacio
  }
}

T1 "1" -- "0..*" T5 : marca_afectada

note bottom of T1
  Las dos propiedades que retiran R005 y R007 viven
  aqui y no en la prosa: UQ sobre clave_idempotencia
  y timestamptz. El reintento no crea una segunda
  marca porque el arbitro es el indice, no el
  proceso (ADR-003, AC-005).
end note

note bottom of T2
  UQX_noticias_una_destacada es un indice unico
  PARCIAL con predicado: como mucho un banner,
  garantizado en la base (ADR-006, SS-U-09).
  publicada = false es el estado de una
  despublicada; ninguna operacion borra la fila
  (FR-007, SS-F-10).
end note

note bottom of T3
  Dos columnas y ninguna mas. No existe tabla de
  empleados: nombre, puesto, departamento, oficina,
  email y extension se proyectan de AD en lectura
  (CON-012, SS-D-05).
end note

note bottom of T4
  elemento_afectado es varchar(128) y no uuid: la
  cuarta accion auditada nombra un empleado de AD y
  las otras tres una noticia. Un tipo unico con
  clave ajena no puede apuntar a dos dominios de
  identidad.
end note

note bottom of T5
  valor_anterior y motivo son NOT NULL y motivo no
  admite cadena en blanco: una correccion sin motivo
  no es representable ni en la firma ni en la tabla
  (NFR-003, FR-003, R006). ON DELETE RESTRICT sobre
  la marca: no hay camino de borrado en el esquema.
end note
@enduml
```

**Por qué `titulo` y `cuerpo` son `text` y no un `varchar` acotado.** `SS-F-09` declara expresamente que la validación de una noticia no mide la longitud del cuerpo y que una cifra inventada allí sería un umbral que nadie declaró. El título cae en la misma regla: un `varchar(200)` sería un límite de negocio que ningún requisito fija, y la pantalla de RRHH lo descubriría truncando una noticia real. La columna es `text`; lo que sí se garantiza es que no esté vacía, y esa comprobación la hace `CLS-023` antes de llegar a la tabla.

**Por qué `empleado_id_ad` es `varchar(128)` y qué no significa ese número.** Es una cota técnica para una columna que es clave primaria de una tabla y primera columna de tres índices: PostgreSQL indexa un `varchar` con la misma eficiencia que un `text` y la cota deja el índice en un ancho previsible. No es una regla de negocio —ningún requisito limita el identificador de AD— y por eso no hay `CHECK` sobre su longitud. El `CHECK` que sí existe es que esté en minúsculas: el identificador se normaliza una vez, al entrar, y así la clave primaria de `categorias_del_trabajador` no admite dos filas para la misma persona por una diferencia de caja.

**Por qué `fecha_local` es una columna y no una expresión — la única denormalización del esquema.** `ADR-003` fija que un par de marcas es de un solo día local. Convertir `instante_pulsacion` a `date` en `Europe/Madrid` dentro de un índice no es posible en PostgreSQL 18: `date_trunc(..., AT TIME ZONE ...)` es `STABLE` y no `IMMUTABLE`, y un índice exige lo segundo.

| Salida | Consecuencia |
|---|---|
| `CHECK` o índice sobre una expresión con zona horaria | PostgreSQL lo rechaza: la función no es `IMMUTABLE` |
| Columna `fecha_local date NOT NULL`, proyectada al escribir | La unicidad es una restricción real y no una carrera entre dos transacciones |

El coste es acotado y su condición de mantenimiento es explícita: **todo camino que inserte una marca escribe `fecha_local`, calculado en un solo punto con el mismo `TimeZoneInfo` que usa `CLS-014`, y ningún camino lo recalcula después**. Una marca no cambia de día sin cambiar su instante, y eso sería otra corrección con su propio rastro. La columna es `NOT NULL`, así que un camino que la olvidara falla en la inserción y no corrompe la unicidad en silencio.

**La segunda restricción única, y el caso que atrapa.** `UQ_marcas_dia_tipo` no sustituye a `UQ_marcas_clave_idempotencia`: cubre el caso que la clave no cubre. Dos pulsaciones del mismo botón generan dos claves distintas —la clave es por pulsación, no por empleado— y solo la unicidad por día y tipo impide que la segunda cree una segunda entrada. La consecuencia para el repositorio no es opcional: `InsertarSiNoExisteAsync` debe usar `ON CONFLICT DO NOTHING` **sin designar la restricción**, porque designar solo la de la clave convertiría un doble clic en una violación de unicidad no atrapada y por tanto en un error en la operación con umbral de un segundo (`SS-P-02`). Sin designar restricción, PostgreSQL absorbe cualquiera de las dos y la relectura posterior devuelve la marca guardada, que es la postcondición que `INT-007` ya declara.

### Estrategia de índices — cada índice atado a la operación que sirve

```plantuml
@startuml
title Indices y caminos de acceso - que operacion sirve cada indice y que se rompe sin el (NFR-001, NFR-003, AC-005)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "marcas_de_fichaje - tres indices, ninguno decorativo" {
  class "UQ_marcas_clave_idempotencia\n(clave_idempotencia)" as IX1 <<unico>>
  class "UQ_marcas_dia_tipo\n(empleado_id_ad, fecha_local, tipo)" as IX2 <<unico>>
  class "IX_marcas_empleado_instante\n(empleado_id_ad, instante_pulsacion)" as IX3 <<btree>>
}

package "noticias - dos parciales" {
  class "UQX_noticias_una_destacada\n(destacada) WHERE destacada" as IX4 <<unico parcial>>
  class "IX_noticias_publicadas_fecha\n(fecha DESC) WHERE publicada" as IX5 <<btree parcial>>
}

package "categorias_del_trabajador y rastro" {
  class "PK categorias (empleado_id_ad)" as IX6 <<clave primaria>>
  class "IX_registros_accion_elemento\n(elemento_afectado, instante_acto)" as IX7 <<btree>>
  class "IX_correcciones_marca\n(marca_afectada)" as IX8 <<btree y ajena>>
}

package "Operaciones del fichaje - INT-002" {
  class "FicharAsync UC-001" as OP1 <<operacion>>
  class "EstadoDelDiaAsync UC-001" as OP2 <<operacion>>
  class "MesEnCursoAsync UC-004" as OP3 <<operacion>>
  class "ExportarMesAsync UC-008" as OP4 <<operacion>>
  class "CorregirAsync UC-009" as OP5 <<operacion>>
}

package "Operaciones editoriales y de directorio" {
  class "PublicarAsync y EditarAsync\nUC-005, UC-006" as OP6 <<operacion>>
  class "PublicadasAsync UC-002" as OP7 <<operacion>>
  class "DestacadaAsync UC-002" as OP8 <<operacion>>
  class "PorEmpleadosAsync UC-003" as OP9 <<operacion>>
  class "DespublicarAsync UC-007" as OP10 <<operacion>>
}

IX1 --> OP1 : arbitra el reintento\nSS-R-04, AC-005, ADR-003
IX2 --> OP1 : una entrada y una salida por\ndia local, sin carrera entre pestanas
IX3 --> OP2 : ventana del dia
IX3 --> OP3 : ventana del mes en curso
IX3 --> OP4 : ventana del mes natural SS-R-07
IX2 --> OP5 : la marca que se corrige\nes una sola fila del dia
IX4 --> OP6 : como mucho un banner\nADR-006, SS-U-09
IX5 --> OP7 : lista por fecha descendente\nNFR-001, SS-P-01
IX4 --> OP8 : el banner es un lookup de una fila
IX5 --> OP10 : retirar la destacada\nno necesita recalculo
IX6 --> OP9 : una lectura por lote\npara toda la pagina
IX7 --> OP4 : rastro por elemento NFR-003
IX8 --> OP5 : la correccion de una marca\nNFR-003, FR-003

note bottom of IX3
  Es el UNICO indice de rango del fichaje. Dia,
  mes en curso y export usan la misma pareja
  (empleado, instante): un indice por operacion
  seria el mismo indice tres veces.
end note

note bottom of IX2
  fecha_local se proyecta al escribir porque
  date_trunc AT TIME ZONE es STABLE y no
  IMMUTABLE en PostgreSQL 18: no se puede indexar
  una conversion de zona. La columna es la unica
  forma de que esta unicidad sea una restriccion
  y no una carrera.
end note

note bottom of IX5
  Un solo indice de orden y NO uno por categoria:
  SS-F-13 excluye el archivo, asi que la lista es
  toda la navegacion y el filtro se resuelve sobre
  este mismo recorrido.
end note

note right of IX6
  PK y no indice unico aparte: la tabla tiene dos
  columnas y el identificador de AD es la clave
  natural. Un id sustituto anadiria una columna al
  join del directorio sin ganar nada.
end note
@enduml
```

| Índice | Tabla y columnas | Operación que sirve | Requisito que lo justifica | Qué se rompe sin él |
|---|---|---|---|---|
| `UQ_marcas_clave_idempotencia` | `marcas_de_fichaje (clave_idempotencia)` | `InsertarSiNoExisteAsync` en cada reintento | `AC-005`, `SS-R-04`, `ADR-003` | Cinco reintentos de una pulsación dejarían cinco entradas y el informe contaría cinco veces la misma jornada |
| `UQ_marcas_dia_tipo` | `marcas_de_fichaje (empleado_id_ad, fecha_local, tipo)` | `FicharAsync` con dos claves distintas; `CorregirAsync` al insertar la marca que falta | `ADR-003`, `FR-001`, `FR-003` | Un doble clic o dos pestañas dejarían dos entradas para el mismo día y el par de marcas deja de estar acotado |
| `IX_marcas_empleado_instante` | `marcas_de_fichaje (empleado_id_ad, instante_pulsacion)` | `EstadoDelDiaAsync`, `MesEnCursoAsync`, `HistoricoAsync`, `ExportarMesAsync` | `NFR-001` (`SS-P-02`), `FR-002` (`SS-R-07`), `FR-001` en la página principal | Las cuatro operaciones recorrerían la tabla completa; el mes en curso y el informe pasan a recorrido secuencial |
| `UQX_noticias_una_destacada` | `noticias (destacada) WHERE destacada` | `PublicarAsync`, `EditarAsync`, `DestacadaAsync` | `ADR-006`, `SS-U-09`, `SS-F-12` | Dos administradores simultáneos dejarían dos banderas y el banner elegiría una por orden de lectura: la regla automática que el alcance excluye |
| `IX_noticias_publicadas_fecha` | `noticias (fecha DESC) WHERE publicada` | `PublicadasAsync`, con y sin filtro de categoría | `NFR-001` (`SS-P-01`), `FR-004`, `SS-F-13` | La lista tendría que ordenar en memoria en cada carga de la página principal |
| `PK_categorias_del_trabajador` | `categorias_del_trabajador (empleado_id_ad)` | `PorEmpleadosAsync` — una lectura por lote para la página entera | `CON-012`, `FR-009` | El directorio haría una consulta por persona y uniría en memoria |
| `IX_registros_accion_elemento` | `registros_de_accion (elemento_afectado, instante_acto)` | Reconstruir el rastro de una noticia o de una categoría | `NFR-003` | El rastro de una noticia exigiría recorrer todas las acciones del portal |
| `IX_correcciones_marca` | `correcciones_de_fichaje (marca_afectada)` | El rastro de una marca corregida y la comprobación de la clave ajena | `NFR-003`, `FR-003` | El rastro de una corrección recorrería la tabla y la clave ajena se comprueba sin índice |

**Dos índices parciales y no dos índices completos.** `noticias` es la única tabla con una consulta mayoritariamente filtrada. El índice del banner contiene solo la fila que lo lleva —como mucho una— y el de la lista solo las publicadas, que son las únicas que el empleado ve. Un índice completo sobre `destacada` contendría una entrada por noticia para responder por una.

**El orden `fecha DESC` no es cosmético.** `PublicadasAsync` sirve la lista ordenada por fecha descendente, que es toda la navegación del empleado (`SS-F-13` excluye el archivo). Con el orden en el índice, PostgreSQL lo recorre y para cuando ha llenado la página; sin él ordena en memoria cada vez que la página principal se carga, y esa página es la que se mide contra los tres segundos de `SS-P-01`.

**El filtro por categoría no lleva índice propio, y es una decisión.** Un índice sobre `categoria` tendría una selectividad que depende de cómo RRHH reparta las noticias, y la lista se sirve sobre pocas filas. El filtro se resuelve sobre el recorrido del índice de fecha; si la cardinalidad creciera hasta hacerlo notar, el cambio es añadir un índice y no reestructurar la tabla.

**No hay índice sobre `publicada`, `destacada` ni `origen` por separado.** Cada uno o está ya en un índice parcial, o tiene dos valores y una selectividad que no lo justifica, o no lo usa ninguna consulta. Un índice que ninguna consulta usa cuesta en cada escritura y no devuelve nada.

### Restricciones completas: nulabilidad, unicidad, comprobación y cascada

| Tabla | Columna | Nulabilidad | Restricción | Por qué |
|---|---|---|---|---|
| `marcas_de_fichaje` | `empleado_id_ad` | `NOT NULL` | `CK_marcas_empleado_minusculas` | Una marca sin empleado no es una marca; la caja normalizada impide dos identidades para una persona |
| `marcas_de_fichaje` | `tipo` | `NOT NULL` | `CK_marcas_tipo` (1..2) | Entrada y salida son los dos únicos valores (`FR-001`) |
| `marcas_de_fichaje` | `fecha_local` | `NOT NULL` | — | Es la que hace exigible la unicidad por día (`ADR-003`) |
| `marcas_de_fichaje` | `instante_pulsacion` | `NOT NULL` | `timestamptz` | La hora del clic y no la de recepción (`CON-021`); `timestamptz` deja distinguibles las dos marcas de la hora repetida de octubre (`R007`) |
| `marcas_de_fichaje` | `clave_idempotencia` | `NOT NULL` | `UQ_marcas_clave_idempotencia` | Es el árbitro del reintento (`ADR-003`, `AC-005`) |
| `marcas_de_fichaje` | `origen` | `NOT NULL` | `CK_marcas_origen` (1..2) | Distingue la marca del empleado de la que insertó RRHH; de ahí se deriva el estado «corregido» sin guardarlo |
| `noticias` | `titulo`, `cuerpo` | `NOT NULL` | — | `SS-F-09` los exige no vacíos: el vacío lo rechaza `CLS-023` antes de la tabla y la columna impide el nulo |
| `noticias` | `fecha` | `NOT NULL` | `timestamptz` | `SS-F-09`: la fecha la introduce RRHH y no puede quedar vacía |
| `noticias` | `categoria` | `NOT NULL` | `CK_noticias_categoria` (1..4) | Catálogo cerrado de cuatro valores (`FR-004`, `CON-019`); un quinto valor es cambio de alcance y el `CHECK` lo detiene |
| `noticias` | `destacada` | `NOT NULL` | `UQX_noticias_una_destacada` | Como mucho un banner (`ADR-006`, `SS-U-09`) |
| `noticias` | `publicada` | `NOT NULL` | — | Despublicar es un estado y nunca un borrado (`FR-007`, `SS-F-10`) |
| `categorias_del_trabajador` | `empleado_id_ad` | `NOT NULL` | `PK`, `CK_categorias_empleado_minusculas` | Una sola fila por persona: dos asignaciones no pueden dejar dos categorías |
| `categorias_del_trabajador` | `categoria` | **`NULL` admitido** | `CK_categorias_valor` | `FR-010` permite dejarla vacía, y vacía es nulo y no cadena vacía |
| `registros_de_accion` | `actor_id_ad`, `instante_acto`, `accion`, `elemento_afectado` | `NOT NULL` | `CK_registros_accion_accion` (1..4) | `NFR-003` nombra las cuatro acciones y ninguna es opcional |
| `correcciones_de_fichaje` | `valor_anterior`, `motivo` | `NOT NULL` | `CK_correcciones_motivo_no_vacio` | Son los dos únicos campos que `NFR-003` reserva a la corrección; una corrección sin motivo no es representable (`R006`) |
| `correcciones_de_fichaje` | `marca_afectada` | `NOT NULL` | `FK_correcciones_marca` → `marcas_de_fichaje.id`, `ON DELETE RESTRICT` | Una corrección sin la marca que corrige es un rastro huérfano |

**La única columna anulable del esquema, y por qué es una.** `categoria` es la única que admite nulo, y el nulo significa algo distinto de «sin dato»: significa «RRHH la ha dejado vacía», que `FR-010` permite expresamente. La fila existe con la categoría a nulo en lugar de borrarse porque conserva el hecho de que RRHH ha tocado a esa persona, que es lo que el rastro de `NFR-003` registra. Ninguna otra columna del esquema es anulable: un nulo fuera de este sitio sería un dato que falta, no un valor.

**La política de cascada es una sola y es restrictiva.** `ON DELETE RESTRICT` en la clave ajena de la corrección, y ninguna cascada en el resto del esquema. La razón es que **el esquema no tiene ningún camino de borrado**: una noticia no se borra (`FR-007`, `SS-F-10`), una marca no se borra —se corrige— y el rastro no se purga (`SS-R-12`). `RESTRICT` dice la verdad del diseño: si alguna vez apareciera una operación de borrado, fallaría ruidosamente en vez de llevarse el rastro por delante. `ON UPDATE` no se declara porque ninguna clave se actualiza: las claves primarias son `uuid` y el identificador de AD no cambia.

**No hay clave ajena en `registros_de_accion.elemento_afectado`, y es deliberado.** La columna apunta a dos dominios de identidad distintos: las tres acciones editoriales nombran una noticia y la cuarta nombra un empleado de AD, que no tiene fila en ninguna tabla del portal —salvo que tenga categoría, y puede no tenerla—. Se descarta la alternativa de dos columnas anulables con dos claves ajenas: reintroduce el molde único con columnas nulas que `ADR-004` rechaza para la auditoría, y añade una tercera tabla puente que ningún requisito pide. La consecuencia se asume y se documenta: la integridad entre el rastro y su elemento no la sostiene la base, la sostiene la transacción —acción y rastro se escriben juntos o no se escriben (`SS-R-08`)— y, como ni las noticias ni las marcas se borran, el rastro no puede quedar apuntando a algo que ya no existe.

### Migración base y evolución del esquema

```plantuml
@startuml
title Migracion base y evolucion del esquema - una sola migracion inicial, aditiva despues (CON-018, CON-008, NFR-002)
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "MIG-0001 linea base - esquema vacio y las cinco tablas" {
  class "001_tablas_base" as M1 <<migracion>>
  class "002_restricciones_unicidad" as M2 <<migracion>>
  class "003_indices_de_lectura" as M3 <<migracion>>
}

package "Evolucion durante Construction - solo aditiva" {
  class "00NN_nueva_tabla" as M4 <<migracion>>
}

package "Lo que NUNCA esta en una migracion" {
  class "siembra de datos\nCON-018: el portal arranca vacio" as N1 <<ausencia>>
  class "importacion del Excel historico\nCON-018" as N2 <<ausencia>>
  class "purga o borrado del rastro\nSS-F-10, SS-R-12" as N3 <<ausencia>>
  class "tabla de empleados o de sincronizacion\nCON-012, SS-D-05" as N4 <<ausencia>>
}

class "esquema aplicado\ny reversible por paso" as S <<estado>>

M1 --> M2
M2 --> M3
M3 --> M4
M1 --> S
M2 --> S
M3 --> S
M4 --> S

note right of M1
  Las cinco tablas se crean en una sola migracion
  porque el esquema inicial es uno: cinco
  migraciones separadas dejarian estados
  intermedios que ningun codigo usa y que la CI
  tendria que probar.
end note

note right of M2
  Los indices unicos van en su propio paso por una
  razon concreta: si una migracion futura trae
  filas que violan la unicidad, el fallo debe
  ocurrir en 002 y no a mitad de 001, con las
  tablas ya creadas.
end note

note bottom of M4
  Construction anade tablas, no reestructura las
  cinco. Una migracion que renombre una columna de
  marcas_de_fichaje o de noticias obliga a
  revalidar ADR-003 y ADR-006, que es el thrashing
  que se evita.
end note

note bottom of N4
  Las cuatro ausencias son restricciones declaradas,
  no huecos. Una migracion que creara la tabla de
  empleados implementaria el proceso de
  sincronizacion que CON-012 excluye.
end note
@enduml
```

**Tres pasos en la línea base, y la razón de que sean tres y no uno.** `001_tablas_base` crea las cinco tablas con sus claves primarias y sus `CHECK`; `002_restricciones_unicidad` añade las dos únicas de la marca y el índice parcial del banner; `003_indices_de_lectura` añade los tres índices de lectura no únicos. Separarlas no es ceremonia: las restricciones únicas son las que pueden fallar sobre datos existentes, y en un paso propio el fallo se identifica por el paso y no a mitad de la creación de tablas.

**El rollback de la línea base es `DROP` y se documenta como tal.** El esquema arranca vacío (`CON-018`) y no hay dato previo que conservar, así que revertir `MIG-0001` es eliminar las cinco tablas en orden inverso de dependencia. A partir de la primera iteración de Construction con datos reales, cada migración nueva lleva su script inverso, y una migración que no pueda revertirse sin pérdida se declara aditiva y sin rollback en vez de inventar un inverso que pierda datos.

**La migración no se ejecuta en el arranque de la aplicación ni en la CI.** `SS-S-04` fija que la CI nunca despliega y que despliega Infraestructura (`CON-017`), así que las migraciones las aplica Infraestructura en el despliegue como un paso más. La consecuencia para el equipo es que el esquema de cada entorno no cambia solo: un arranque de la aplicación no modifica la base, y una migración que falte se detecta como un fallo de la operación y no como una sorpresa en el primer fichaje del día.

**Una migración por cambio, con el historial como control de versión.** El historial de migraciones aplicadas lo lleva la herramienta y cada script corre una sola vez. Los scripts no usan `IF NOT EXISTS` como red de seguridad: un `CREATE TABLE IF NOT EXISTS` que se salta la creación por error deja un esquema silenciosamente incompleto. Donde sí hacen falta guardas es en los cambios aditivos de Construction: una columna nueva entra anulable, se rellena y solo después se declara `NOT NULL` — tres migraciones si hace falta, y nunca una que bloquee la tabla durante el horario de servicio de `NFR-002`.

### Presupuesto de rendimiento por camino crítico

Las cifras de filas son una estimación aritmética derivada de los 200 empleados declarados y dos marcas por día laborable; no son un dato del stakeholder. El plan esperado es la forma que el índice debe producir; los umbrales son los declarados.

| Camino | Operación | Filas estimadas tras un año | Plan esperado | Umbral declarado |
|---|---|---|---|---|
| Fichar | `FicharAsync` | 1 fila insertada y 1 relectura por clave | `Insert` con arbitraje por `UQ_marcas_clave_idempotencia` o `UQ_marcas_dia_tipo`; la relectura es un recorrido por índice único | `SS-P-02`: menos de 1 s de la pulsación a la confirmación |
| Estado del día | `EstadoDelDiaAsync` | unas 2 filas | Recorrido por índice con `IX_marcas_empleado_instante`, rango de medianoche a medianoche local | Incluido en `SS-P-01`: menos de 3 s de carga de página |
| Mes en curso | `MesEnCursoAsync` | unas 40 filas | Recorrido por índice con `IX_marcas_empleado_instante`, del primer día del mes local a hoy | `SS-P-01` |
| Informe mensual | `ExportarMesAsync` | unas 4.400 filas para 200 empleados y un mes | Recorrido por índice por empleado, o recorrido secuencial con filtro de rango si el mes cubre a toda la plantilla; escritura en flujo, sin materializar | `SS-P-04`: sin umbral declarado, se registra como observación |
| Lista de noticias | `PublicadasAsync` | decenas | Recorrido por índice con `IX_noticias_publicadas_fecha`, sin ordenación en memoria | `SS-P-01` |
| Banner | `DestacadaAsync` | 1 fila | Recorrido con `UQX_noticias_una_destacada`; como mucho una fila devuelta | `SS-P-01` |
| Directorio | `BuscarAsync` | 200 fichas proyectadas y 1 lectura de categorías | Una lectura LDAP de la página y un recorrido por índice por lote con `PK_categorias_del_trabajador`; la unión en memoria | `SS-P-03`: menos de 10 s hasta el dato |
| Corregir | `CorregirAsync` | 1 actualización o 1 inserción y 1 fila de rastro | `Update` por clave primaria e `Insert` en `correcciones_de_fichaje`, en una transacción | Sin umbral declarado; `SS-R-08` exige atomicidad, no latencia |

**El plan que no debe aparecer.** Un recorrido secuencial sobre `marcas_de_fichaje` en las rutas de día, mes o informe, y una ordenación en memoria de `noticias` en la carga de la página principal. Ninguno de los dos se detecta con una prueba funcional: dan el resultado correcto y son la razón por la que la página tarda cuatro segundos con el parque cargado. La comprobación es `EXPLAIN` sobre las cuatro consultas de la tabla antes de cerrar la iteración que las implemente.

**El único umbral que este esquema no puede prometer es el de la carga de página completa.** `SS-P-01` mide de `navigationStart` a `load` en el cliente, y en ese intervalo caben el token de Keycloak, la lectura de AD del directorio y el renderizado de Razor. El esquema aporta su parte —ninguna consulta de la tabla anterior sin índice, ninguna ordenación en memoria— y el resto no es de la base. Atribuir el umbral entero a la base sería declarar cumplido algo que se mide en otro sitio.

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

### El mapa de paquetes de diseño, y la regla que cada uno encapsula

Ocho paquetes y una frontera de compilación entre ellos. Los seis primeros son los subsistemas del Software Architecture Document con sus identificadores copiados; los dos últimos son la capa visual y la frontera de persistencia que la vista de implementación de la arquitectura ya fijó. Ningún paquete es nuevo: este modelo detalla la descomposición del Architect y no la reabre.

```plantuml
@startuml
title Organizacion del modelo de diseno - ocho paquetes, las clases que aloja cada uno y la direccion de las dependencias (ADR-001, reglas 1 a 5 del SAD)
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Portal.Web  «COMP-001»\nCLS-001 a CLS-008 y CLS-040 a CLS-045" as WEB
package "Portal.Contracts  «las cinco interfaces de subsistema»\nINT-001 a INT-005 y los tipos que cruzan frontera" as CONT
package "Portal.Identity  «COMP-002»\nCLS-009, CLS-010" as IDENT
package "Portal.Clockings  «COMP-004»\nCLS-011 a CLS-015 y CLS-046" as FIC
package "Portal.Directory  «COMP-003»\nCLS-016 a CLS-021, CLS-047 e INT-011" as DIR
package "Portal.News  «COMP-005»\nCLS-022 a CLS-026" as NOT
package "Portal.Audit  «COMP-006»\nCLS-027 a CLS-029" as AUD
package "Portal.Persistence  «frontera de persistencia»\nCLS-030 a CLS-039 e INT-006 a INT-010" as PER

WEB ..> CONT
IDENT ..> CONT
DIR ..> CONT
FIC ..> CONT
NOT ..> CONT
AUD ..> CONT
PER ..> CONT

IDENT ..> PER
DIR ..> PER
FIC ..> PER
NOT ..> PER
AUD ..> PER

note right of CONT
  Portal.Contracts no depende de nada y lleva las
  CINCO interfaces de subsistema, las que el SAD
  declara en su vista de implementacion. Un
  subsistema que quiera llamar a otro importa el
  contrato; el compilador impide la clase concreta
  (regla 5).
end note

note bottom of PER
  La frontera de persistencia conservada como el SAD
  la fija: los cuatro modulos de dominio dependen de
  Portal.Persistence y todo acceso a la base pasa por
  aqui (regla 4). Sus cinco interfaces —INT-006 a
  INT-010— se declaran en este paquete y no en
  Portal.Contracts, porque una interfaz de repositorio
  nombra los tipos de entidad que persiste.
end note

note bottom of WEB
  La unica capa que conoce Razor, el diseno a
  medida y el script de la cola de reintento.
  Ningun modulo de dominio la importa (regla 1).
end note

note bottom of FIC
  Encapsula CON-021 y CON-022. FicharAsync no
  audita; CorregirAsync si, y solo ella.
end note

note bottom of DIR
  Unico modulo que nombra un atributo de AD, que
  referencia el paquete LDAP y que declara el puerto
  INT-011. Es el unico sitio donde R004 se corrige
  (regla 3).
end note

note bottom of IDENT
  Unico modulo que lee un claim del token
  (regla 2).
end note
@enduml
```

| Paquete | Subsistema | Clases e interfaces | Área de cambio que encapsula | Depende de |
|---|---|---|---|---|
| `Portal.Web` | COMP-001 | CLS-001 a CLS-008, CLS-040 a CLS-045 | La capa visual, la navegación y la cola de reintento | `Portal.Contracts` |
| `Portal.Contracts` | — | INT-001 a INT-005 y los tipos que cruzan frontera | La forma de la frontera entre subsistemas | Nada |
| `Portal.Identity` | COMP-002 | CLS-009, CLS-010 | Quién es el proveedor de identidad y qué forma tienen sus claims | Contracts, Persistence |
| `Portal.Clockings` | COMP-004 | CLS-011 a CLS-015, CLS-046 | Cómo se sella, se valida y se deduplica una marca; cómo se corrige y se exporta | Contracts, Persistence |
| `Portal.Directory` | COMP-003 | CLS-016 a CLS-021, CLS-047, INT-011 | Cómo se lee AD y qué se hace con un campo vacío | Contracts, Persistence |
| `Portal.News` | COMP-005 | CLS-022 a CLS-026 | El ciclo de vida editorial y la bandera de destacado | Contracts, Persistence |
| `Portal.Audit` | COMP-006 | CLS-027 a CLS-029 | Qué se registra y con qué campos, en dos formas | Contracts, Persistence |
| `Portal.Persistence` | La frontera de persistencia | CLS-030 a CLS-039, INT-006 a INT-010 | El esquema, los repositorios y las dos restricciones de unicidad | Contracts |

**El reparto de interfaces es el del SAD, y este modelo no lo mueve.** Las cinco interfaces de subsistema viven en `Portal.Contracts`, que es la hoja del grafo y lo que hace compilable la regla 5. Las cinco de la frontera de persistencia viven en `Portal.Persistence`, que es el único módulo que abre una conexión (regla 4). El puerto LDAP vive en `Portal.Directory`, que es el único módulo que nombra un atributo de AD (regla 3). Mover cualquiera de los tres grupos a otro paquete rompería la regla que lo sostiene.

**Por qué las interfaces de repositorio no viven en `Portal.Contracts`.** Una interfaz de repositorio nombra en su firma los tipos de entidad que persiste —`MarcaDeFichaje`, `Noticia`, `CategoriaDelTrabajador`— y esos tipos viven en sus subsistemas de dominio. Llevarla a `Portal.Contracts` obligaría al paquete de contratos a depender de los cinco módulos de dominio, y la regla de que no depende de nada dejaría de ser cierta. La frontera de persistencia es donde el SAD la puso y donde la propiedad se sostiene.

### De la clase de análisis a la clase de diseño — ninguna desaparece

Cada `ACL-NNN` tiene al menos una `CLS-NNN` que la detalla. Una clase de análisis que se quedara sin correspondencia obligaría al Implementer a inventar la estructura desde cero, que es exactamente lo que este modelo existe para impedir.

| Clase de análisis | Estereotipo | Clase(s) de diseño que la detallan | Qué se resuelve al bajar de nivel |
|---|---|---|---|
| ACL-001 PantallaPrincipal | boundary | CLS-040 PaginaPrincipal, CLS-001 FichajePageModel, CLS-008 ColaDeReintento | El sellado del instante y la clave pasan de «el cliente» a una operación con firma |
| ACL-002 PantallaFichajes | boundary | CLS-041 PaginaFichajes, CLS-001, CLS-005 CorreccionPageModel | La corrección se separa en su propio page model por la guarda de nivel |
| ACL-003 PantallaNoticias | boundary | CLS-042 PaginaNoticias, CLS-002 NoticiasPageModel | El filtro por categoría pasa a ser un parámetro del contrato |
| ACL-004 PantallaDirectorio | boundary | CLS-043 PaginaDirectorio, CLS-003 DirectorioPageModel | La lectura y la escritura de categoría comparten page model con dos guardas |
| ACL-005 PantallaEditorial | boundary | CLS-044 PaginaEditorial, CLS-004 EditorialPageModel | Publicar, editar y despublicar pasan a tres operaciones distintas y auditadas |
| ACL-006 PantallaInforme | boundary | CLS-045 PaginaInforme, CLS-006 InformePageModel | La descarga pasa a ser un `Stream`, no una lista materializada en memoria |
| ACL-007 ControlDeFichajes | control | CLS-011 ServicioDeFichajes, CLS-012, CLS-013, CLS-014, CLS-015 | Las cuatro reglas del fichaje se reparten en cuatro clases sin estado, y la acotación por dueño pasa a una comprobación de dominio |
| ACL-008 ControlDelDirectorio | control | CLS-016 ServicioDeDirectorio, CLS-017, CLS-018 | La proyección se separa del acceso a AD, y la asignación comprueba que la persona existe |
| ACL-009 ControlDeNoticias | control | CLS-022 ServicioEditorial, CLS-023, CLS-024, CLS-025 | La validación, el catálogo y la bandera dejan de estar dentro del servicio |
| ACL-010 ControlDeAuditoria | control | CLS-027 ServicioDeAuditoria | Las dos operaciones se conservan y el servicio solo escribe |
| ACL-011 GuardaDeIdentidad | control | CLS-009 ServicioDeSesion, CLS-010 MapaDeGruposDeAd, CLS-007 GuardaDeNivel | El nivel derivado deja de ser un cálculo y pasa a ser una política cuya única entrada es un token validado |
| ACL-012 MarcaDeFichaje | entity | CLS-046 MarcaDeFichaje | La clave y el instante pasan a tipos del contrato |
| ACL-013 DiaDeFichaje | entity | CLS-013 CompositorDeDias, que lo compone como intermedio privado y lo rinde a `DiaPresentable` de `Portal.Contracts` | El estado derivado y el botón se calculan en un solo sitio, y el tipo de dominio no cruza la frontera (ADR-008) |
| ACL-014 PeriodoMensual | entity | CLS-014 CalculadoraDePeriodo más el tipo de valor `PeriodoMensual` | El borde del mes pasa a ser un método con zona horaria explícita |
| ACL-015 PulsacionPendiente | entity | CLS-008 ColaDeReintento más el tipo de valor `PulsacionPendiente` | El techo de 5 minutos pasa a ser un campo sellado al pulsar |
| ACL-016 Noticia | entity | CLS-026 Noticia | Las dos banderas se declaran separadas, con su índice parcial |
| ACL-017 CategoriaDeNoticia | entity | CLS-024 CatalogoDeCategorias | El catálogo cerrado pasa a cuatro constantes y una operación |
| ACL-018 CriterioDeBusqueda | entity | CLS-017 ProyectorDeFichas (`AplicarCriterio`) | El criterio pasa a un tipo del contrato, no a cuatro cadenas sueltas |
| ACL-019 FichaDeEmpleado | entity | CLS-021 FichaDeEmpleado, CLS-017 ProyectorDeFichas | Los seis campos se declaran anulables donde AD puede no tenerlos |
| ACL-020 CategoriaDelTrabajador | entity | CLS-047 CategoriaDelTrabajador | La categoría vacía se representa como valor nulo, no como cadena vacía |
| ACL-021 RegistroDeAccion | entity | CLS-028 RegistroDeAccion | La acción pasa a un enumerado de cuatro valores y `ElementoAfectado` a `string`, porque nombra una noticia o un empleado |
| ACL-022 RegistroDeCorreccionDeFichaje | entity | CLS-029 RegistroDeCorreccionDeFichaje | Valor anterior y motivo se declaran no anulables |
| ACL-023 EntradaDeDirectorio | external | CLS-019 ClienteLdapDeAtributos, CLS-018 MapaDeAtributosDeAd, CLS-020 ConfiguracionDeLdap | La dependencia externa queda tras una interfaz y sus nombres en configuración |

**`ACL-013` es la fila que `ADR-008` cambia, y su cambio no es cosmético.** En análisis, `DiaDeFichaje` es el concepto «un día con sus marcas y su estado», y la clase de frontera lo nombra al pedir el histórico. En diseño hay dos tipos y cada uno tiene su sitio: `DiaPresentable`, en `Portal.Contracts`, es el estado visible con fecha, entrada, salida, horas, estado y el botón con su texto y su clase ya resueltos; `DiaDeFichaje`, dentro de `Portal.Clockings`, es el intermedio privado que `CLS-013` compone de las marcas antes de rendirlo. La consecuencia es que la frontera del día no nombra un tipo de dominio, y una `CLS-001` que recibiera `DiaDeFichaje` no tendría con qué pintar el botón sin volver a decidirlo.

**Ninguna clase de análisis gana ni pierde correspondencia por este cambio.** Lo que cambia es el tipo que cruza, no la estructura: `ACL-013` sigue detallada por `CLS-013`, y lo que se añade es el tipo del contrato que la salida de esa clase tiene que producir.

### Portal.Web — page models, la guarda de nivel y la cola de reintento

La capa visual de la arquitectura, detallada en clases. Ninguna vista toca la base, ninguna lee un claim y ninguna nombra un atributo de AD. El día llega a estas clases en el tipo de `Portal.Contracts` (`ADR-008`), así que ningún page model nombra un tipo de `Portal.Clockings`.

```plantuml
@startuml
title Portal.Web «COMP-001» - page models, la guarda de nivel, la cola de reintento y las seis paginas Razor (ADR-008)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Page models - cada pagina delega en uno y ninguna vista toca la base" {
  class "CLS-001 FichajePageModel" as FPM <<page model>> {
    - fichajes : IRegistroDeFichajes
    - sesion : ISesionDeUsuario
    + Dias : IReadOnlyList<DiaPresentable> { get }
    + Destacada : Noticia? { get }
    + OnGetAsync(ct) : Task<IActionResult>
    + OnPostFicharAsync(tipo : TipoDeMarca, instante : DateTimeOffset, clave : Guid, ct) : Task<IActionResult>
  }

  class "CLS-002 NoticiasPageModel" as NPM <<page model>> {
    - editorial : IGestionEditorial
    + Noticias : IReadOnlyList<Noticia> { get }
    + Destacada : Noticia? { get }
    + Categoria : CategoriaDeNoticia? { get }
    + OnGetAsync(categoria : CategoriaDeNoticia?, ct) : Task<IActionResult>
  }

  class "CLS-003 DirectorioPageModel" as DPM <<page model>> {
    - directorio : IDirectorioDeEmpleados
    + Resultado : ResultadoDeDirectorio { get }
    + Criterio : CriterioDeBusqueda { get }
    + PuedeEditarCategoria : bool { get }
    + OnGetAsync(criterio : CriterioDeBusqueda, ct) : Task<IActionResult>
    + OnPostCategoriaAsync(empleado : IdDeAd, categoria : CategoriaDeTrabajador?, ct) : Task<IActionResult>
  }

  class "CLS-004 EditorialPageModel" as EPM <<page model>> {
    - editorial : IGestionEditorial
    + Entrada : BorradorDeNoticia { get }
    + OnGetNuevaAsync(ct) : Task<IActionResult>
    + OnPostPublicarAsync(entrada : BorradorDeNoticia, ct) : Task<IActionResult>
    + OnPostEditarAsync(id : Guid, entrada : BorradorDeNoticia, ct) : Task<IActionResult>
    + OnPostDespublicarAsync(id : Guid, ct) : Task<IActionResult>
  }

  class "CLS-005 CorreccionPageModel" as CPM <<page model>> {
    - fichajes : IRegistroDeFichajes
    + OnGetAsync(empleado : IdDeAd, periodo : PeriodoMensual, ct) : Task<IActionResult>
    + OnPostCorregirAsync(empleado : IdDeAd, correccion : CorreccionDeFichaje, ct) : Task<IActionResult>
  }

  class "CLS-006 InformePageModel" as IPM <<page model>> {
    - fichajes : IRegistroDeFichajes
    + OnGetAsync(periodo : PeriodoMensual, ct) : Task<IActionResult>
  }
}

package "Guarda de nivel - la mitad visual de SS-F-02" {
  class "CLS-007 GuardaDeNivel" as G <<guard>> {
    + {static} ExigirAsync(sesion : ISesionDeUsuario, nivel : NivelDePermiso, ct) : Task<IActionResult?>
  }
}

package "Cola de reintento - el unico script de pagina (CON-002, FR-011)" {
  class "CLS-008 ColaDeReintento" as Q <<script>> {
    - almacen : Storage
    - techoMinutos : int = 5
    + {static} Encolar(pulsacion : PulsacionPendiente) : void
    + {static} Leer() : PulsacionPendiente?
    + {static} Borrar() : void
    + {static} ReintentarAsync(enviar : Func<PulsacionPendiente, Task<bool>>) : Task<EstadoDeReintento>
  }
  class "PulsacionPendiente" as PP <<value>> {
    + Tipo : TipoDeMarca
    + InstantePulsado : DateTimeOffset
    + Clave : Guid
    + InstanteDeCaducidad : DateTimeOffset
  }
}

package "Las seis paginas Razor - vistas sin logica de datos" {
  class "CLS-040 PaginaPrincipal" as P1 <<page>>
  class "CLS-041 PaginaFichajes" as P2 <<page>>
  class "CLS-042 PaginaNoticias" as P3 <<page>>
  class "CLS-043 PaginaDirectorio" as P4 <<page>>
  class "CLS-044 PaginaEditorial" as P5 <<page>>
  class "CLS-045 PaginaInforme" as P6 <<page>>
}

class "DiaPresentable\n«Portal.Contracts»" as DP

P1 --> FPM
P2 --> FPM
P3 --> NPM
P4 --> DPM
P5 --> EPM
P2 --> CPM
P6 --> IPM
P1 --> Q : arranca la cola al cargar
Q ..> PP : encola y lee
FPM ..> DP : lee el dia rendido

FPM ..> G : nivel empleado
DPM ..> G : nivel RRHH al guardar
EPM ..> G : nivel RRHH
CPM ..> G : nivel RRHH
IPM ..> G : nivel RRHH

note right of Q
  ReintentarAsync reenvia el MISMO par
  (instantePulsado, clave) sin recalcularlo y
  devuelve Cesado al agotar techoMinutos
  (CON-022). No es un router de cliente: es el
  script a nivel de pagina que CON-002 admite
  expresamente.
end note

note bottom of PP
  InstanteDeCaducidad se sella al pulsar como
  instantePulsado + 5 min, de modo que recargar
  la pagina no alarga el reintento.
end note

note bottom of G
  Oculta el enlace Y niega la vista. Ocultar sin
  negar es el defecto tipico de esta topologia
  (SS-F-02); negar aqui y en el servicio son las
  dos comprobaciones que el diseno exige.
end note

note bottom of CPM
  Es una clase aparte de CLS-001 aunque las dos
  llamen a IRegistroDeFichajes: una es de lectura
  y nivel empleado, y esta es la unica escritura
  sobre el fichaje de otra persona, con motivo
  obligatorio.
end note

note bottom of FPM
  Dias es del tipo del contrato y no de un tipo de
  Portal.Clockings: el boton, su texto y su clase
  llegan resueltos en DiaPresentable, y la vista los
  pinta sin calcular nada (ADR-008, SS-U-06).
end note

note as N2
  CLS-040 a CLS-045 no declaran operacion: su
  contrato es el page model que invocan y la vista
  que renderizan. Listar sus metodos seria
  describir el trabajo del Implementer.
end note
@enduml
```

**El punto de inyección que la prueba necesita.** Cada page model recibe sus dependencias por constructor y todas son interfaces de `Portal.Contracts`. Sustituir `IRegistroDeFichajes` por un doble es cambiar una línea del registro de servicios; no hay un `new` de un servicio concreto dentro de una página que impida probarla. `CLS-008` es la única clase del modelo cuyo colaborador es una función (`Func<…, Task<bool>>`) y no una interfaz: la prueba de la cola de reintento le pasa un enviador falso y no necesita un navegador.

**`CLS-001` no tiene campo donde recibir un día a medio componer.** `Dias` es `IReadOnlyList<DiaPresentable>` y `DiaPresentable` es de `Portal.Contracts`: fecha, entrada, salida, horas, estado y el botón con su texto y su clase ya rendidos por `COMP-004`. La vista pinta esos tres miembros y no decide ninguno. Es la propiedad que `ADR-008` fija y la que hace que `SS-U-06` sea verificable sobre el render y no sobre la intención: si el page model tuviera el tipo de dominio, tendría los instantes crudos y volvería a derivar el botón, que es justo lo que la decisión de arquitectura saca de esta capa.

### Portal.Identity «COMP-002» — el único punto que valida un token y deriva el nivel

```plantuml
@startuml
title Portal.Identity COMP-002 - un solo punto valida el token y deriva el nivel (CON-004, CON-005, SS-F-02, ADR-007)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "COMP-002 Frontera de Identidad" {
  class "CLS-009 ServicioDeSesion\nimplementa INT-001" as S <<service>> {
    - contexto : IHttpContextAccessor
    - mapa : MapaDeGruposDeAd
    + SujetoActualAsync(ct : CancellationToken) : Task<IdDeAd>
    + NivelDePermisoAsync(ct : CancellationToken) : Task<NivelDePermiso>
    + ExigirNivelAsync(nivel : NivelDePermiso, ct : CancellationToken) : Task
    - LeerGrupos() : IReadOnlyList<string>
  }

  class "CLS-010 MapaDeGruposDeAd" as M <<domain>> {
    - grupoDeRrhh : string
    - reclamacion : string
    + Nivel(grupos : IReadOnlyList<string>) : NivelDePermiso
  }

  enum "NivelDePermiso" as N {
    Empleado
    Rrhh
  }
}

package "Fuera del portal - el emisor, que si es sustituible" {
  class "Emisor OIDC\nOidc:Authority" as E <<external>> {
    produce : el token y su claim de grupos
    valida : nada, valida el portal
  }
}

S ..> E : valida el token y lee el claim de grupos
S --> M : deriva el nivel
M --> N : devuelve

note bottom of E
  El sustituto que el equipo controla es el EMISOR
  (emisor OIDC de prueba, CON-014) y no el
  validador. En el despliegue Oidc:Authority es el
  Keycloak corporativo de CON-005; el codigo no
  distingue los dos (ADR-007).
end note

note bottom of S
  Es el UNICO modulo que lee un claim del token
  (regla 2 del SAD) y la unica entrada que admite
  son los claims de un token ya validado: ni
  cabecera, ni query, ni cookie, ni campo de
  formulario resuelven un nivel (ADR-007, regla 1).
end note

note bottom of M
  Funcion total y monotona: sin claim de grupo el
  nivel es Empleado y no es error; un grupo no
  reconocido no aporta nada y nunca escala; solo el
  grupo de RRHH nombrado en configuracion eleva a
  Rrhh (ADR-007, reglas 2, 3 y 5).
end note

note as N1
  Sin token, o con un token que no valida, no hay
  nivel y la peticion se desafia: sin claim no es
  sin autenticacion, y el nivel se deriva DESPUES
  de validar, nunca antes (ADR-007, regla 4).
end note

note as N2
  No hay clase que haga de usuario: el sustituto
  de CON-014 es un emisor y no un proveedor. Este
  diseno no declara ninguna, y la que el arbol
  entregado tenia se retira (Implementation Model#F3).
end note
@enduml
```

| Lo que `CLS-009` garantiza | Cómo se cumple | Qué lo verifica |
|---|---|---|
| El nivel sale solo de un token validado | `LeerGrupos()` lee el principal que dejó el manejador OIDC; no hay otra fuente | Un caso que envía `X-Sustituto-Grupos: portal-rrhh` y obtiene nivel empleado |
| La validación no es sustituible | El manejador OIDC se registra contra `Oidc:Authority`; ninguna configuración ni ruta de código lo omite | Arranque que falla si falta cualquiera de los cuatro valores `Oidc:*` |
| El emisor sí es sustituible | `Oidc:Authority` es configuración: emisor de prueba en el entorno del equipo, Keycloak corporativo en el despliegue | El mismo código con dos valores distintos y ninguna rama que los distinga |
| Sin claim de grupo el nivel es empleado | `MapaDeGruposDeAd.Nivel` devuelve `Empleado` ante colección vacía | Caso de token válido sin claim de grupo: ficha y lee su histórico |
| Un grupo no reconocido no escala | `Nivel` compara contra el único nombre configurado; no hay prefijo ni lista abierta | Caso de claim con un grupo conocido por AD pero no por la configuración |
| Dos niveles y ninguno más | `NivelDePermiso` tiene dos valores y `MapaDeGruposDeAd` no lee ningún otro claim | El enumerado; no hay tercer valor que devolver |

**Lo que esta sección declara y la implementación del prototipo no cumplía.** `CLS-009` y `CLS-010` conservan identificador, responsabilidad y firma. Lo que cambia es de dónde leen: los claims de un principal **ya validado**. La clase que el árbol entregado tenía no era una variante de `CLS-009` con otra fuente: era la ausencia del mecanismo, y su retirada —junto con su registro en `Program.cs`— es parte de lo que `ADR-007` decide. Este modelo no declara ninguna clase que «haga de usuario»; el sustituto es un emisor.

**Las claves de configuración y quién las pone.** Las cuatro `Oidc:*` de la tabla de configuración de la vista de despliegue del SAD, más `Oidc:ReclamacionDeGrupos` y `Oidc:GrupoDeRrhh` como parte de la misma sección. Este modelo no las repite: su valor lo pone Infraestructura y el arranque falla de forma explícita si falta una (`SS-F-06`, `CON-014`). El nombre del grupo de RRHH vive en la configuración, así que una diferencia frente al Keycloak real es cambio de configuración y no de código — lo que mantiene `R004` con un solo sitio donde corregirse.

**Por qué no hay bandera de entorno para «inerte fuera de desarrollo».** Una bandera es exactamente el valor que queda en la posición equivocada. El sustituto es inerte porque no hay código que sustituir: solo un valor de configuración que fija Infraestructura y ningún valor por defecto.

**`Portal.Identity` no realiza ningún caso de uso por sí mismo.** Presenta y autoriza los de los demás subsistemas; su razón de existir es `CON-004` y `CON-005`. Por eso ninguna de sus operaciones aparece como paso propio en una realización: aparece como la comprobación que cada realización hace antes de ejecutar.

### Portal.Directory «COMP-003» — proyección sin copia y los huecos de AD

```plantuml
@startuml
title Portal.Directory «COMP-003» - proyeccion sin copia, los huecos de AD y la unica escritura sobre una persona (CON-006, CON-012, CON-019, R001)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Servicio de aplicacion" {
  class "CLS-016 ServicioDeDirectorio\nimplementa INT-004" as S <<service>> {
    - unidad : IUnidadDeTrabajo
    - categorias : ICategoriasDelTrabajador
    - atributos : IAtributosDeDirectorio
    - auditoria : IRegistroDeAuditoria
    - sesion : ISesionDeUsuario
    + BuscarAsync(criterio : CriterioDeBusqueda, ct) : Task<ResultadoDeDirectorio>
    + AsignarCategoriaAsync(empleado : IdDeAd, categoria : CategoriaDeTrabajador?, ct) : Task<ResultadoDeCategoria>
  }
}

package "Proyeccion - el unico punto que conoce la forma de AD" {
  class "CLS-017 ProyectorDeFichas" as P <<domain>> {
    + {static} Proyectar(atributos : IReadOnlyList<AtributosDeAd>, categorias : IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador>) : IReadOnlyList<FichaDeEmpleado>
    + {static} ProyectarUna(atributos : AtributosDeAd, categoria : CategoriaDeTrabajador?) : FichaDeEmpleado
    + {static} AplicarCriterio(fichas : IReadOnlyList<FichaDeEmpleado>, criterio : CriterioDeBusqueda) : IReadOnlyList<FichaDeEmpleado>
  }

  class "CLS-018 MapaDeAtributosDeAd" as M <<domain>> {
    + Nombre : string
    + Puesto : string
    + Departamento : string
    + Oficina : string
    + Email : string
    + Extension : string
    + Validar() : void
  }
}

package "Puerto LDAP - la unica referencia al paquete de directorio" {
  class "CLS-019 ClienteLdapDeAtributos\nimplementa INT-011" as L <<adapter>> {
    - configuracion : ConfiguracionDeLdap
    - mapa : MapaDeAtributosDeAd
    + LeerAsync(empleados : IReadOnlyCollection<IdDeAd>, ct) : Task<IReadOnlyList<AtributosDeAd>>
    + BuscarAsync(criterio : CriterioDeBusqueda, ct) : Task<IReadOnlyList<AtributosDeAd>>
    - ConstruirFiltro(criterio : CriterioDeBusqueda) : string
  }

  class "CLS-020 ConfiguracionDeLdap" as C <<config>> {
    + Host : string
    + Port : int
    + BaseDn : string
    + BindUser : string
    + BindPassword : string
    + MapaDeAtributos : MapaDeAtributosDeAd
    + Validar() : void
  }
}

package "Tipo de valor de la proyeccion" {
  class "CLS-021 FichaDeEmpleado" as F <<value>> {
    + Identificador : IdDeAd
    + Nombre : string
    + Puesto : string?
    + Departamento : string?
    + Oficina : string?
    + Email : string?
    + Extension : string?
    + Categoria : CategoriaDeTrabajador?
  }
}

S ..> P : proyecta
S ..> L : consulta
S ..> F : devuelve
L ..> M : usa los nombres
L ..> C : lee la conexion
P ..> F : produce

note bottom of P
  Un atributo que AD devuelve vacio se proyecta
  vacio y la ficha NO se omite (SS-U-08, R001).
  Ni valor por defecto ni entrada oculta: el
  portal no inventa un dato corporativo que no
  posee.
end note

note bottom of S
  AsignarCategoriaAsync es la unica escritura del
  portal sobre una persona y va a la base del
  portal, nunca a AD (CON-012, CON-013, SS-F-11).
  Consulta INT-011 antes de escribir: un
  identificador que no resuelve a una persona se
  rechaza sin escribir ni fila ni rastro. La
  categoria y su RegistroDeAccion van en la misma
  unidad de trabajo.
end note

note bottom of L
  Es el UNICO modulo que referencia el paquete
  LDAP y el unico que declara el puerto INT-011.
  Una divergencia de R004 se corrige aqui y en la
  configuracion, en ningun otro sitio (regla 3).
end note

note bottom of M
  Los seis nombres de atributo vienen de
  Ldap:AttributeMap (vista de despliegue del SAD).
  Un literal en codigo es el defecto que hace
  fallar CON-014 en el despliegue.
end note

note as N1
  ResultadoDeDirectorio, ResultadoDeCategoria,
  CriterioDeBusqueda, AtributosDeAd y
  CategoriaDeTrabajador se declaran en
  Portal.Contracts: cruzan la frontera como
  respuesta o como entrada del contrato INT-004.
  EstadoDelDirectorio distingue Disponible de
  Indisponible, de modo que una AD caida no se lea
  como «no hay companeros» (SS-R-03, AC-003).
end note
@enduml
```

| Operación | Precondición | Postcondición | Qué NO hace |
|---|---|---|---|
| `BuscarAsync` | Token validado | `Disponible` con las fichas proyectadas, o `Indisponible` si AD no responde | Nunca devuelve `Disponible` con una lista vacía por una caída de AD |
| `AsignarCategoriaAsync` | Nivel `Rrhh`; **el empleado se resuelve en AD** | El par guardado y su `RegistroDeAccion`, en una transacción; si no resuelve, ni fila ni registro | No escribe en AD y no toca ningún otro campo |

**`AsignarCategoriaAsync` consulta `INT-011` antes de abrir la unidad de trabajo.** El puerto está inyectado en la clase y la operación lo usa: un identificador que no resuelve a una persona se rechaza sin escribir ni la fila de categoría ni el registro de auditoría. Un rastro de un acto sobre nadie es lo que `NFR-003` existe para impedir, y `FR-010` asigna la categoría «desde la propia pantalla del directorio», es decir sobre una persona que el directorio ha resuelto. El rechazo ocurre fuera de la transacción porque no hay nada que revertir.

**Por qué `CLS-017` es quien aplica el criterio y no `CLS-019`.** El filtro por nombre, departamento, oficina y categoría del trabajador se resuelve sobre la proyección, no sobre el directorio. El cuarto control del diseño filtra sobre un campo que el portal posee —la categoría— y no sobre un atributo de AD; si el criterio se aplicara dentro del filtro LDAP, `CLS-019` tendría que conocer la tabla de categorías y la frontera de AD dejaría de ser solo lectura de AD.

**Por qué el puerto devuelve `AtributosDeAd` y no `FichaDeEmpleado`.** El puerto entrega lo que AD tiene, con sus huecos. La ficha es la proyección de eso más la categoría que solo el portal posee. Si el puerto devolviera fichas, tendría que leer la base del portal y `CLS-019` dejaría de ser un adaptador para convertirse en un segundo servicio de directorio.

### Portal.News «COMP-005» — el ciclo editorial y la bandera manual

```plantuml
@startuml
title Portal.News «COMP-005» - ciclo editorial y destacado manual con firma completa (FR-004 a FR-008, ADR-006)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Servicio de aplicacion" {
  class "CLS-022 ServicioEditorial\nimplementa INT-003" as S <<service>> {
    - unidad : IUnidadDeTrabajo
    - noticias : INoticiasAlmacen
    - auditoria : IRegistroDeAuditoria
    - sesion : ISesionDeUsuario
    + PublicadasAsync(categoria : CategoriaDeNoticia?, ct) : Task<IReadOnlyList<Noticia>>
    + DestacadaAsync(ct) : Task<Noticia?>
    + PublicarAsync(borrador : BorradorDeNoticia, ct) : Task<ResultadoEditorial>
    + EditarAsync(id : Guid, borrador : BorradorDeNoticia, ct) : Task<ResultadoEditorial>
    + DespublicarAsync(id : Guid, ct) : Task<ResultadoEditorial>
  }
}

package "Reglas editoriales - lo que la firma tiene que impedir" {
  class "CLS-023 ValidadorDeNoticia" as V <<domain>> {
    + {static} Validar(borrador : BorradorDeNoticia) : IReadOnlyList<CampoInvalido>
    + {static} EsCategoriaDelCatalogo(valor : string) : bool
  }

  class "CLS-024 CatalogoDeCategorias" as K <<domain>> {
    + {static} General : CategoriaDeNoticia
    + {static} Rrhh : CategoriaDeNoticia
    + {static} Informatica : CategoriaDeNoticia
    + {static} Eventos : CategoriaDeNoticia
    + {static} Todos() : IReadOnlyList<CategoriaDeNoticia>
  }

  class "CLS-025 AplicadorDeDestacado" as D <<domain>> {
    + {static} Resolver(borrador : BorradorDeNoticia, noticia : Noticia) : bool
  }
}

package "Entidad del subsistema" {
  class "CLS-026 Noticia" as N <<entity>> {
    + Id : Guid
    + Titulo : string
    + Cuerpo : string
    + Fecha : DateTimeOffset
    + Categoria : CategoriaDeNoticia
    + Destacada : bool
    + Publicada : bool
  }
}

S ..> V : valida el borrador
S ..> K : comprueba el catalogo
S ..> D : resuelve la bandera
S ..> N : escribe
V ..> K : contrasta
D ..> N : lee y escribe la bandera

note bottom of S
  Las tres rutas de escritura abren la unidad de
  trabajo, escriben el cambio y escriben su
  RegistroDeAccion dentro de ella (SS-R-08,
  ADR-004). PublicadasAsync y DestacadaAsync son
  de solo lectura y no auditan.
end note

note bottom of K
  El catalogo es CERRADO y lo fija el diseno
  obligatorio (CON-019): General, RRHH, IT y
  Eventos. Un quinto valor es un cambio de
  alcance, no una decision de este subsistema.
end note

note bottom of D
  El destacado es una bandera MANUAL: Resolver
  devuelve lo que RRHH marco y nunca un valor
  calculado. No hay «la mas reciente», ni «la mas
  leida», ni caducidad (FR-008, SS-F-12). La
  unicidad la impone el indice parcial, no esta
  clase.
end note

note bottom of N
  Despublicar pone Publicada = false y NUNCA borra
  la fila (FR-007, SS-F-10): el registro es la
  prueba de lo que se publico y cuando. El portal
  no tiene accion de borrado ni proceso de purga.
end note

note bottom of V
  La validacion es la MISMA al publicar y al
  editar: si editar validara menos, una noticia
  correcta quedaria con un cuerpo vacio por la
  puerta de atras (SS-F-09).
end note
@enduml
```

| Operación | Precondición | Postcondición | Qué NO hace |
|---|---|---|---|
| `PublicadasAsync` | Token validado | Las publicadas ordenadas por fecha descendente, filtradas por categoría si se pidió | No pagina ni archiva: el alcance no declara archivo |
| `DestacadaAsync` | — | La que lleva la bandera, o `null` | No elige por ningún criterio ni caducidad |
| `PublicarAsync` | Nivel `Rrhh`; validación superada | La noticia publicada, la bandera resuelta y un `RegistroDeAccion` | No promociona ninguna otra al marcar |
| `EditarAsync` | Nivel `Rrhh`; la noticia existe y está publicada | El contenido nuevo y **un registro propio de esta edición** | No admite editar una despublicada y no sobrescribe el registro anterior |
| `DespublicarAsync` | Nivel `Rrhh`; la noticia está publicada | `Publicada = false` y un `RegistroDeAccion` | No borra la fila y no promociona la siguiente |

**Por qué `CLS-025` existe cuando la unicidad la impone el esquema.** `Resolver` decide solo una cosa: qué valor toma la bandera de **esta** noticia al publicarla o editarla. La propiedad «como mucho un banner» no la decide esta clase —la impone el índice parcial de `CLS-037`— y esa separación es la que se sostiene: si la unicidad viviera aquí, dos administradores publicando a la vez dejarían dos banderas y el banner elegiría una por orden de lectura, que es la regla automática que `SS-F-12` prohíbe.

### Portal.Audit «COMP-006» — dos formas de registro y dos operaciones

```plantuml
@startuml
title Portal.Audit «COMP-006» - dos formas de registro y dos operaciones, nunca una con campos anulables (NFR-003, ADR-004, R006)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Servicio de aplicacion - recibe lo que se le pasa, no consulta a nadie" {
  class "CLS-027 ServicioDeAuditoria\nimplementa INT-005" as S <<service>> {
    - registros : IRegistrosDeAuditoria
    - reloj : TimeProvider
    + RegistrarAccionAsync(accion : AccionAuditada, ct) : Task
    + RegistrarCorreccionDeFichajeAsync(correccion : DatosDeCorreccionAuditada, ct) : Task
  }
}

package "Los dos tipos de registro - son dos y no uno" {
  class "CLS-028 RegistroDeAccion" as A <<entity>> {
    + Id : Guid
    + Actor : IdDeAd
    + InstanteActo : DateTimeOffset
    + Accion : TipoDeAccionAuditada
    + ElementoAfectado : string
  }

  class "CLS-029 RegistroDeCorreccionDeFichaje" as C <<entity>> {
    + Id : Guid
    + Actor : IdDeAd
    + InstanteActo : DateTimeOffset
    + MarcaAfectada : Guid
    + ValorAnterior : string
    + Motivo : string
  }
}

enum "TipoDeAccionAuditada" as T {
  Publicar
  Editar
  Despublicar
  CambiarCategoria
}

S ..> A : escribe en las cuatro comunes
S ..> C : escribe solo en la correccion
A ..> T : usa

note bottom of S
  Dos operaciones y no una con parametros
  opcionales: con una sola firma, pasar un motivo
  al publicar una noticia compilaria y el rastro
  llevaria un campo que NFR-003 reserva a otra
  accion. Con dos, el error no se puede escribir.
end note

note bottom of A
  Cuatro acciones, ni cinco ni seis: publicar,
  editar, despublicar y cambiar la categoria de un
  trabajador. NO lleva valor anterior ni motivo.
  Un fichaje normal no produce ninguno de los dos
  tipos (SS-F-08, ADR-004).
end note

note right of A
  ElementoAfectado es string porque la cuarta accion
  nombra un empleado de AD y las otras tres una
  noticia: el UUID de la noticia en sus 36 caracteres,
  o el identificador de AD tal cual. Un tipo unico con
  clave ajena no puede apuntar a dos dominios de
  identidad, y no existe conversion de Guid a
  varchar(128).
end note

note bottom of C
  Tipo propio y no RegistroDeAccion con dos
  columnas vacias: son los dos unicos campos que
  NFR-003 reserva a la correccion de un fichaje
  (R006, ADR-004). ValorAnterior y Motivo son
  string no anulable.
end note

note as N1
  Este subsistema no depende de ningun modulo de
  dominio: recibe el registro ya construido
  (regla 4). Si dependiera de ellos, cada uno se
  auditaria a su manera y reapareceria el molde
  unico que ADR-004 evita.
end note
@enduml
```

| Operación | Precondición | Postcondición | Qué NO hace |
|---|---|---|---|
| `RegistrarAccionAsync` | Se invoca dentro de la unidad de trabajo del subsistema que actúa | Un `RegistroDeAccion` con autor, instante, acción y elemento | No lleva valor anterior ni motivo |
| `RegistrarCorreccionDeFichajeAsync` | Se invoca desde `CorregirAsync`, dentro de su transacción | Un `RegistroDeCorreccionDeFichaje` con los seis campos de `NFR-003` | No registra acciones editoriales: es el otro tipo |

**La consecuencia que el Implementer no puede saltarse.** `CLS-027` no abre su propia transacción. Escribe sobre la unidad de trabajo que le pasa el subsistema de dominio que lo invoca, y por eso la acción auditada y su rastro son atómicos (`SS-R-08`). Un `ServicioDeAuditoria` que se abriera su transacción compilaría, pasaría la prueba de camino feliz y rompería la propiedad que `ADR-004` fijó en cuanto la segunda escritura fallara.

**Los dos tipos de referencia de las dos clases no son el mismo y la diferencia es la que evita perder el identificador de la persona.** `CLS-028.ElementoAfectado` es `string` y mapea a `registros_de_accion.elemento_afectado : varchar(128) NOT NULL`: la columna aloja el UUID de una noticia **o** el identificador de AD del empleado cuya categoría cambió, que son dos dominios de identidad y no uno. `CLS-029.MarcaAfectada` es `Guid` y mapea a `correcciones_de_fichaje.marca_afectada : uuid FK`, porque apunta a una sola tabla con una sola forma de identidad. Declarar `Guid` en la primera convertiría la ruta de la categoría en una escritura que pierde el identificador de AD, y el rastro de `NFR-003` dejaría de nombrar a la persona sobre la que se actuó.

**Las dos formas canónicas del valor, para que quien consulte el rastro no tenga que adivinarlas.** El UUID de la noticia se escribe en sus 36 caracteres con guiones; el identificador de AD se escribe tal cual, normalizado en minúsculas como en `categorias_del_trabajador`. La columna no admite otra cosa y no hay clave ajena, porque un `uuid` no puede apuntar a dos tablas ni a una persona que no tiene fila en el portal (`CON-012`).

### Las dos entidades del portal que solo el esquema toca

```plantuml
@startuml
title Las dos entidades que se persisten y no tienen regla propia - solo su forma y su clave (CON-012, ADR-005)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Portal.Clockings «COMP-004»" {
  class "CLS-046 MarcaDeFichaje" as M <<entity>> {
    + Id : Guid
    + Empleado : IdDeAd
    + Tipo : TipoDeMarca
    + InstantePulsacion : DateTimeOffset
    + ClaveIdempotencia : Guid
    + Origen : OrigenDeMarca
    + IdRegistroCorreccion : Guid?
  }
}

package "Portal.Directory «COMP-003»" {
  class "CLS-047 CategoriaDelTrabajador" as C <<entity>> {
    + Empleado : IdDeAd
    + Categoria : CategoriaDeTrabajador?
  }
}

enum "TipoDeMarca" as T {
  Entrada
  Salida
}

enum "OrigenDeMarca" as O {
  Empleado
  CorreccionRrhh
}

enum "CategoriaDeTrabajador" as CT {
  TiempoCompleto
  TiempoParcial
  Contratista
  Becario
}

M --> T
M --> O
C --> CT

note bottom of M
  Origen separa la marca del empleado de la que
  inserto RRHH, y es lo que deja derivar el estado
  «Corregido» de un dia sin guardarlo. Clave
  unica: es la unica propiedad que hace que un
  reintento no cree una segunda marca.
end note

note bottom of C
  Dos columnas y nada mas: el identificador de AD
  y la categoria. Categoria admite nulo porque
  FR-010 permite dejarla vacia, y vacia es nulo y
  no cadena vacia.
end note

note as N1
  Estas dos clases no tienen operacion: son las
  entidades que el esquema persiste y su unica
  regla es la de su clave y sus indices, que viven
  en CLS-036 y CLS-038. Toda la logica que las
  toca esta en los servicios y en las clases sin
  estado de su paquete.
end note
@enduml
```

### Portal.Persistence — el contexto, los repositorios y los dos índices

```plantuml
@startuml
title Portal.Persistence - contexto, unidad de trabajo, repositorios y los dos indices unicos (ADR-005, ADR-003, ADR-006)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Contexto de datos - un contexto por peticion, ninguno compartido" {
  class "CLS-030 ContextoDelPortal\n: DbContext" as D <<persistence>> {
    + MarcasDeFichaje : DbSet<MarcaDeFichaje>
    + Noticias : DbSet<Noticia>
    + Categorias : DbSet<CategoriaDelTrabajador>
    + RegistrosDeAccion : DbSet<RegistroDeAccion>
    + Correcciones : DbSet<RegistroDeCorreccionDeFichaje>
    # OnModelCreating(builder : ModelBuilder) : void
  }

  class "CLS-031 UnidadDeTrabajo\nimplementa INT-006" as U <<persistence>> {
    - contexto : ContextoDelPortal
    + EjecutarAsync(trabajo : Func<CancellationToken, Task<T>>, ct) : Task<T>
  }
}

package "Repositorios - cuatro, uno por agregado" {
  class "CLS-032 RepositorioDeMarcas\nimplementa INT-007" as RM <<persistence>> {
    - contexto : ContextoDelPortal
    + InsertarSiNoExisteAsync(marca : MarcaDeFichaje, ct) : Task<MarcaDeFichaje>
    + PorClaveAsync(clave : Guid, ct) : Task<MarcaDeFichaje?>
    + DelPeriodoAsync(empleado : IdDeAd, desde : DateTimeOffset, hasta : DateTimeOffset, ct) : Task<IReadOnlyList<MarcaDeFichaje>>
    + UltimaDelDiaAsync(empleado : IdDeAd, desde : DateTimeOffset, hasta : DateTimeOffset, ct) : Task<MarcaDeFichaje?>
    + PorIdAsync(id : Guid, ct) : Task<MarcaDeFichaje?>
    + SustituirAsync(marca : MarcaDeFichaje, ct) : Task
  }

  class "CLS-033 RepositorioDeNoticias\nimplementa INT-008" as RN <<persistence>> {
    - contexto : ContextoDelPortal
    + PublicadasAsync(categoria : CategoriaDeNoticia?, ct) : Task<IReadOnlyList<Noticia>>
    + DestacadaAsync(ct) : Task<Noticia?>
    + PorIdAsync(id : Guid, ct) : Task<Noticia?>
    + AgregarAsync(noticia : Noticia, ct) : Task
    + GuardarAsync(noticia : Noticia, ct) : Task
    + RetirarDestacadoAsync(excepto : Guid?, ct) : Task
  }

  class "CLS-034 RepositorioDeCategorias\nimplementa INT-009" as RC <<persistence>> {
    - contexto : ContextoDelPortal
    + PorEmpleadosAsync(empleados : IReadOnlyCollection<IdDeAd>, ct) : Task<IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador>>
    + GuardarAsync(categoria : CategoriaDelTrabajador, ct) : Task
    + BorrarAsync(empleado : IdDeAd, ct) : Task
  }

  class "CLS-035 RepositorioDeAuditoria\nimplementa INT-010" as RA <<persistence>> {
    - contexto : ContextoDelPortal
    + AgregarAccionAsync(registro : RegistroDeAccion, ct) : Task
    + AgregarCorreccionDeFichajeAsync(registro : RegistroDeCorreccionDeFichaje, ct) : Task
  }
}

package "Configuracion del esquema - donde viven los dos indices unicos" {
  class "CLS-036 MapaDeMarcaDeFichaje" as MM <<persistence>> {
    + {static} Configurar(builder : EntityTypeBuilder<MarcaDeFichaje>) : void
  }
  class "CLS-037 MapaDeNoticia" as MNO <<persistence>> {
    + {static} Configurar(builder : EntityTypeBuilder<Noticia>) : void
  }
  class "CLS-038 MapaDeCategoriaDelTrabajador" as MCA <<persistence>> {
    + {static} Configurar(builder : EntityTypeBuilder<CategoriaDelTrabajador>) : void
  }
  class "CLS-039 MapaDeAuditoria" as MAU <<persistence>> {
    + {static} ConfigurarAccion(builder : EntityTypeBuilder<RegistroDeAccion>) : void
    + {static} ConfigurarCorreccion(builder : EntityTypeBuilder<RegistroDeCorreccionDeFichaje>) : void
  }
}

U ..> D : envuelve su DbContext
RM ..> D
RN ..> D
RC ..> D
RA ..> D
D ..> MM : aplica
D ..> MNO : aplica
D ..> MCA : aplica
D ..> MAU : aplica

note bottom of RM
  InsertarSiNoExisteAsync ejecuta
  INSERT ... ON CONFLICT (clave_idempotencia)
  DO NOTHING y despues relee: devuelve la marca
  guardada tanto si inserto como si no. El arbitro
  es el indice unico y no el proceso, asi que un
  reinicio entre el corte y el reintento no cambia
  el desenlace (ADR-003, AC-005).
end note

note bottom of MM
  Indice unico sobre ClaveIdempotencia, y la
  columna del instante mapeada a timestamptz. Son
  las dos propiedades que retiran R005 y R007 en el
  esquema y no en la prosa.
end note

note bottom of MNO
  Indice unico PARCIAL sobre Destacada con
  predicado destacada = true: «como mucho un
  banner» se cumple en la base y no en la pantalla
  (ADR-006, SS-U-09). Sin el, dos administradores
  a la vez dejarian dos banderas.
end note

note bottom of MCA
  Clave primaria sobre IdEmpleadoAd. Es la unica
  tabla que toca a una persona y tiene dos
  columnas: su id de AD y su categoria (CON-012).
  No hay tabla de empleados.
end note

note bottom of U
  Abre la transaccion y la confirma; el trabajo que
  recibe es el que escribe la accion auditada y su
  rastro. La abre el subsistema de dominio que la
  pide y nunca la capa visual (ADR-004, SS-R-08).
end note

note right of D
  Un contexto por peticion y ninguna instancia
  compartida: no hay estado de sesion que invalidar
  (NFR-002). Este es el unico modulo que abre una
  conexion y el unico que declara el contexto de
  datos (regla 4): los cinco subsistemas lo alcanzan
  solo a traves de INT-006 a INT-010, y ninguna
  vista lo ve nunca.
end note
@enduml
```

### Máquinas de estado de las dos entidades con ciclo de vida

Dos clases tienen más de tres estados distintos y por eso llevan máquina de estado: `CLS-026 Noticia`, cuya combinación de dos banderas es lo que el actor ve y lo que `ADR-006` restringe, y `DiaDeFichaje`, cuyo estado se deriva y no se guarda.

```plantuml
@startuml
title CLS-026 Noticia - los cuatro estados visibles de la combinacion de sus dos banderas (FR-004 a FR-008, ADR-006, SS-F-10)
skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

[*] --> NoExiste
state "NoExiste" as NoExiste
state "Publicada\npublicada = true\ndestacada = false" as Publicada
state "PublicadaYDestacada\npublicada = true\ndestacada = true" as Destacada
state "Despublicada\npublicada = false\ndestacada = false" as Despublicada

NoExiste --> Publicada : PublicarAsync\nbandera = false
NoExiste --> Destacada : PublicarAsync\nbandera = true\nretira la anterior

Publicada --> Destacada : EditarAsync\nbandera = true
Destacada --> Publicada : EditarAsync\nbandera = false

Publicada --> Publicada : EditarAsync\nmismo valor de bandera
Destacada --> Destacada : EditarAsync\nmismo valor de bandera

Publicada --> Despublicada : DespublicarAsync
Destacada --> Despublicada : DespublicarAsync\nel banner desaparece
Despublicada --> [*]

note right of Destacada
  Como mucho una noticia en este estado: lo impone el
  indice unico parcial sobre destacada = true
  (CLS-037). Marcar retira la bandera de la anterior
  en la misma transaccion.
end note

note bottom of Publicada
  Toda edicion, cambie o no de estado, deja un
  RegistroDeAccion propio: tres ediciones, tres
  registros (FR-006). El estado no lo registra, el
  rastro si.
end note

note bottom of Despublicada
  Estado terminal. No hay transicion de vuelta
  —el alcance no declara republicar—, no hay
  borrado fisico y no hay purga (FR-007, SS-F-10).
  Despublicar una ya despublicada no produce un
  segundo registro.
end note

note as N1
  Son dos banderas y no un enum de cinco valores
  porque «destacada» es independiente de
  «publicada»: despublicar la destacada deja el
  banner fuera y no promociona ninguna otra
  (SS-F-12).
end note
@enduml
```

```plantuml
@startuml
title DiaDeFichaje - estado derivado al componer, nunca guardado (FR-001, SS-F-08, CON-022)
skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

[*] --> SinMarcas
state "SinMarcas\nsin entrada ni salida" as SinMarcas
state "EnProgreso\nentrada sin salida" as EnProgreso
state "Completo\nentrada y salida" as Completo
state "Corregido\nRRHH corrigio o inserto una marca" as Corregido

SinMarcas --> EnProgreso : FicharAsync(Entrada)\no correccion de RRHH
EnProgreso --> Completo : FicharAsync(Salida)\no correccion de RRHH
SinMarcas --> Completo : CorregirAsync inserta\nlas dos marcas
EnProgreso --> Corregido : CorregirAsync\ninserta la salida que faltaba
Completo --> Corregido : CorregirAsync\nsustituye una marca existente
Corregido --> Corregido : CorregirAsync\notra correccion

note bottom of Corregido
  Corregido no es un cuarto valor guardado: se deriva
  de que alguna de las marcas del dia tenga
  Origen = CorreccionRrhh. Ninguna columna guarda el
  estado del dia, y por eso una correccion no puede
  dejarlo desviado.
end note

note right of EnProgreso
  Pasados los 5 minutos de reintento el portal NO
  rellena la salida (SS-R-10, CON-022): el dia se
  queda en progreso hasta que RRHH lo corrija con
  UC-009. Un dia incompleto tiene dueno, y es RRHH.
end note

note as N1
  Un dia nunca cruza la medianoche y un par de marcas
  es de un solo dia: la fecha local se calcula en
  Europe/Madrid al componer (CLS-013), no se guarda.
  La maquina no tiene transicion de vuelta a
  SinMarcas: una marca no se borra, se corrige.
end note
@enduml
```

### Contratos de las once interfaces — precondición y postcondición por operación

El diagrama con las firmas está arriba. Aquí está lo que la firma no puede expresar sola. **Una precondición que el compilador no comprueba se comprueba en el servicio:** cuando depende del estado —«el nivel es RRHH», «el sujeto es el dueño del dato», «la noticia está publicada»— el proveedor la verifica y lanza o devuelve un rechazo, y el page model la duplica para no dibujar un formulario que no va a funcionar. Son dos comprobaciones y no una redundante: una decide qué pantalla se dibuja y la otra si la operación se ejecuta (`SS-F-02`).

| Interfaz | Operación | Precondición | Postcondición | Rechazo |
|---|---|---|---|---|
| INT-001 | `SujetoActualAsync` | Token validado por el manejador OIDC | El identificador de AD del portador | `NoAutenticadoException` |
| INT-001 | `NivelDePermisoAsync` | Token validado | `Empleado` o `Rrhh`, y nada más; sin claim de grupo, `Empleado` | `NoAutenticadoException` |
| INT-001 | `ExigirNivelAsync` | Token validado | Sin efecto si el nivel alcanza el pedido | `AccesoDenegadoException` |
| INT-002 | `EstadoDelDiaAsync` | **El sujeto de la sesión es el `empleado` del argumento**, o el nivel es `Rrhh` | Un `DiaPresentable` del día de hoy con fecha, entrada, salida, horas, estado y el botón con su texto y su clase ya resueltos | `AccesoDenegadoException` |
| INT-002 | `FicharAsync` | El sujeto de la sesión es el `empleado` del argumento; el tipo es el esperado por la última marca abierta; la clave es la de esta pulsación | Una marca con el instante y la clave recibidos, **o la marca ya guardada** con esa clave. `EsReintento` lo indica | `SecuenciaInvalidaException`, `AccesoDenegadoException` |
| INT-002 | `MesEnCursoAsync` | **El sujeto de la sesión es el `empleado` del argumento**, o el nivel es `Rrhh` | Los días del mes en curso como `DiaPresentable`, lo más reciente primero | `AccesoDenegadoException` |
| INT-002 | `HistoricoAsync` | **El sujeto de la sesión es el `empleado` del argumento**, o el nivel es `Rrhh` | Los días del empleado y del periodo pedidos como `DiaPresentable` | `AccesoDenegadoException` |
| INT-002 | `CorregirAsync` | Nivel `Rrhh`; `Motivo` no vacío; el empleado se resuelve en AD | La marca corregida **y** su `RegistroDeCorreccionDeFichaje`, en una transacción, o ninguna de las dos | `MotivoRequeridoException`, `AccesoDenegadoException`, `EmpleadoNoResueltoException` |
| INT-002 | `ExportarMesAsync` | Nivel `Rrhh` | Un `Stream` en RFC 4180 con los instantes rendidos en Europe/Madrid; con cabecera y sin filas si el mes no tiene marcas | `AccesoDenegadoException` |
| INT-003 | `PublicadasAsync` | Token validado | Las publicadas, lo más nuevo primero, filtradas por categoría si se pidió | — |
| INT-003 | `DestacadaAsync` | Token validado | La noticia con la bandera, o `null` | — |
| INT-003 | `PublicarAsync` | Nivel `Rrhh`; los cuatro campos del catálogo presentes | La noticia publicada, la bandera resuelta y un `RegistroDeAccion`, en una transacción | `ValidacionException`, `AccesoDenegadoException` |
| INT-003 | `EditarAsync` | Nivel `Rrhh`; la noticia existe y está publicada; validación superada | El contenido nuevo y **un registro propio de esta edición** | `ValidacionException`, `NoticiaNoEditableException` |
| INT-003 | `DespublicarAsync` | Nivel `Rrhh`; la noticia está publicada | `Publicada = false`, la bandera retirada y un `RegistroDeAccion`, en una transacción | `NoticiaNoDespublicableException` |
| INT-004 | `BuscarAsync` | Token validado | `Disponible` con las fichas proyectadas —huecos vacíos y entrada no omitida—, o `Indisponible` con colección vacía y motivo | — |
| INT-004 | `AsignarCategoriaAsync` | Nivel `Rrhh`; el empleado se resuelve en AD | El par guardado o borrado, y un `RegistroDeAccion`, en una transacción; si no resuelve, **ni fila ni registro** | `AccesoDenegadoException`, `EmpleadoNoResueltoException` |
| INT-005 | `RegistrarAccionAsync` | Se invoca **dentro** de la unidad de trabajo del subsistema que actúa | Un `RegistroDeAccion` con autor, instante, acción y elemento | — |
| INT-005 | `RegistrarCorreccionDeFichajeAsync` | Se invoca desde `CorregirAsync`, dentro de su transacción | Un `RegistroDeCorreccionDeFichaje` con los seis campos de `NFR-003` | — |
| INT-006 | `EjecutarAsync` | Ninguna instancia compartida entre peticiones | El trabajo dentro de una transacción: confirma si retorna, revierte si lanza | — |
| INT-007 | `InsertarSiNoExisteAsync` | La marca lleva `ClaveIdempotencia` | La marca persistida, sea la insertada o la que ya existía con esa clave | — |
| INT-007 | `UltimaDelDiaAsync` | La ventana es de un solo día local | La última marca dentro de la ventana, o `null` | — |
| INT-008 | `RetirarDestacadoAsync` | — | Ninguna noticia salvo `excepto` lleva la bandera | — |
| INT-009 | `PorEmpleadosAsync` | — | Las categorías existentes; los empleados sin categoría no aparecen | — |
| INT-010 | `AgregarAccionAsync` / `AgregarCorreccionDeFichajeAsync` | Se invoca dentro de una unidad de trabajo | El registro queda en el contexto, **no confirmado por sí mismo** | — |
| INT-011 | `LeerAsync` / `BuscarAsync` | — | Los atributos tal como AD los devuelve, con los huecos vacíos; nunca una escritura | — |

**Las tres lecturas de `INT-002` devuelven `DiaPresentable`, y esa es la cláusula que `ADR-008` obliga.** La postcondición dice qué lleva el tipo —fecha, entrada, salida, horas, estado y el botón con su texto y su clase— porque es lo que `UC-001` y `UC-004` piden: el empleado ve el botón ya decidido y cada día del histórico llega rendido. Un `INT-002` que devolviera un tipo de `Portal.Clockings` obligaría a `Portal.Web` a nombrar dominio y a recomponer el día, que es lo que la decisión de arquitectura elimina.

**La acotación por dueño es una precondición de dominio y no una comprobación de la página.** `EstadoDelDiaAsync`, `FicharAsync`, `MesEnCursoAsync` e `HistoricoAsync` reciben el empleado como argumento y **comparan el sujeto de la sesión con ese argumento**; solo el nivel `Rrhh` queda exento, porque la única razón declarada para leer marcas ajenas es la que `FR-001` y `FR-003` dan a RRHH. Que la página pase ya el sujeto de la sesión no satisface la regla: el contrato de subsistema es alcanzable desde cualquier consumidor, y una protección que solo vive en la capa visual es exactamente lo que `SS-F-02` prohíbe. La comprobación no cambia ninguna firma —el argumento se queda— y por eso no es una decisión de arquitectura.

**La postcondición de `FicharAsync` es la que hace verificable `AC-005`.** «Una marca o la ya guardada» significa que cinco reintentos de la misma pulsación dejan exactamente una fila, y que su hora es la del clic y no la del último intento. La firma lo permite porque **recibe** el instante; el índice único lo garantiza porque arbitra en la base.

**La precondición de `RegistrarAccionAsync` es el contrato entero.** Ni la firma ni el tipo pueden imponer «dentro de la unidad de trabajo», y es la que hace que una acción auditable no quede sin rastro (`SS-R-08`). Por eso `CLS-027` recibe `IRegistrosDeAuditoria`, que opera sobre el contexto de la petición, y no abre su propia transacción.

**`AsignarCategoriaAsync` consulta AD antes de escribir, y la postcondición lo dice.** Un identificador que no resuelve a una persona se rechaza sin escribir ni la fila de categoría ni el registro de auditoría: un rastro de un acto sobre nadie es lo que `NFR-003` existe para impedir. La operación ya tiene `INT-011` a mano y no necesita ni un contrato nuevo ni un nivel nuevo.

**`Indisponible` y `Disponible` vacío llevan la misma colección vacía y no son lo mismo.** Es la distinción que `SS-R-03` exige para que el actor no lea «no hay compañeros» cuando AD no respondió. El tipo de retorno es el que impide confundirlas; un `IReadOnlyList` desnudo no tenía dónde llevar esa diferencia.

**Las tres primeras filas de `INT-001` tienen por precondición un token validado, no una «sesión válida».** Es lo que `ADR-007` fija: sin token válido no hay sujeto ni nivel, y con token válido sin claim de grupo el nivel es `Empleado` y no un error.

**Lo que las interfaces no declaran, y es deliberado.** No hay operación de borrado de una noticia (`FR-007`), ni de sincronización o reconciliación (`CON-012`), ni de purga de auditoría (`SS-F-10`), ni de siembra o importación (`CON-018`), ni de escritura en AD (`CON-013`). Cada ausencia es una restricción declarada y no un hueco del contrato.

**Ninguna firma de `Portal.Contracts` nombra un tipo de dominio, y es la propiedad que se comprueba de una vez.** Las seis operaciones de `INT-002`, las cinco de `INT-003` y las dos de `INT-004` nombran tipos declarados en el propio paquete de contratos o tipos del runtime. `DiaPresentable` se declara allí precisamente para que la frontera del día no necesite un tipo de `Portal.Clockings`. Los tipos de dominio —`DiaDeFichaje`, `MarcaDeFichaje`, `Noticia`, `RegistroDeAccion`— aparecen en las firmas de `Portal.Persistence`, que es la frontera donde el SAD los admite.

### Las once interfaces con su firma completa y el módulo que las declara

Cinco cruzan una frontera de subsistema y viven en `Portal.Contracts`; cinco son la frontera de persistencia y viven en `Portal.Persistence`; una es el puerto hacia AD y vive en `Portal.Directory`. El reparto es el de la vista de implementación del Software Architecture Document. `Portal.Contracts` aloja además `DiaPresentable` y sus dos enumerados, que es el tipo por el que el día cruza hacia la capa visual (`ADR-008`).

```plantuml
@startuml
title Las once interfaces y el modulo que las declara, con firma completa en C# 13 sobre .NET 10 (ADR-001, ADR-008, reglas 1 a 5)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam interfaceBackgroundColor #EAF3F8
skinparam noteBackgroundColor #FFFBE6

package "Portal.Contracts - las cinco interfaces de subsistema y el tipo que cruza la frontera del dia" {
  interface "INT-001 ISesionDeUsuario\n«Sesion» COMP-002" as I1 {
    + SujetoActualAsync(ct : CancellationToken) : Task<IdDeAd>
    + NivelDePermisoAsync(ct : CancellationToken) : Task<NivelDePermiso>
    + ExigirNivelAsync(nivel : NivelDePermiso, ct : CancellationToken) : Task
  }
  interface "INT-002 IRegistroDeFichajes\n«Fichajes» COMP-004" as I2 {
    + EstadoDelDiaAsync(empleado : IdDeAd, ct : CancellationToken) : Task<DiaPresentable>
    + FicharAsync(empleado : IdDeAd, tipo : TipoDeMarca, instantePulsado : DateTimeOffset, clave : Guid, ct : CancellationToken) : Task<ResultadoDeFichaje>
    + MesEnCursoAsync(empleado : IdDeAd, ct : CancellationToken) : Task<IReadOnlyList<DiaPresentable>>
    + HistoricoAsync(empleado : IdDeAd, periodo : PeriodoMensual, ct : CancellationToken) : Task<IReadOnlyList<DiaPresentable>>
    + CorregirAsync(empleado : IdDeAd, correccion : CorreccionDeFichaje, ct : CancellationToken) : Task<ResultadoDeCorreccion>
    + ExportarMesAsync(periodo : PeriodoMensual, ct : CancellationToken) : Task<Stream>
  }
  interface "INT-003 IGestionEditorial\n«Noticias» COMP-005" as I3 {
    + PublicadasAsync(categoria : CategoriaDeNoticia?, ct : CancellationToken) : Task<IReadOnlyList<Noticia>>
    + DestacadaAsync(ct : CancellationToken) : Task<Noticia?>
    + PublicarAsync(borrador : BorradorDeNoticia, ct : CancellationToken) : Task<ResultadoEditorial>
    + EditarAsync(id : Guid, borrador : BorradorDeNoticia, ct : CancellationToken) : Task<ResultadoEditorial>
    + DespublicarAsync(id : Guid, ct : CancellationToken) : Task<ResultadoEditorial>
  }
  interface "INT-004 IDirectorioDeEmpleados\n«Directorio» COMP-003" as I4 {
    + BuscarAsync(criterio : CriterioDeBusqueda, ct : CancellationToken) : Task<ResultadoDeDirectorio>
    + AsignarCategoriaAsync(empleado : IdDeAd, categoria : CategoriaDeTrabajador?, ct : CancellationToken) : Task<ResultadoDeCategoria>
  }
  interface "INT-005 IRegistroDeAuditoria\n«Auditoria» COMP-006" as I5 {
    + RegistrarAccionAsync(accion : AccionAuditada, ct : CancellationToken) : Task
    + RegistrarCorreccionDeFichajeAsync(correccion : DatosDeCorreccionAuditada, ct : CancellationToken) : Task
  }
}

package "El dia que cruza la frontera - declarado aqui, nunca en Portal.Clockings (ADR-008)" {
  class "DiaPresentable" as DP {
    + FechaLocal : DateOnly
    + Entrada : string?
    + Salida : string?
    + HorasComputadas : string?
    + Estado : EstadoDelDiaPresentable
    + Boton : BotonDelDia
    + TextoDelBoton : string
    + ClaseDelBoton : string
    + EsElDiaDeHoy : bool
  }
  enum "EstadoDelDiaPresentable" as ED {
    SinMarcas
    EnProgreso
    Completo
    Corregido
  }
  enum "BotonDelDia" as BD {
    FicharEntrada
    FicharSalida
    Ninguno
  }
}

package "Portal.Persistence - las cinco de la frontera de persistencia" {
  interface "INT-006 IUnidadDeTrabajo" as I6 {
    + EjecutarAsync(trabajo : Func<CancellationToken, Task<T>>, ct : CancellationToken) : Task<T>
  }
  interface "INT-007 IMarcasDeFichaje" as I7 {
    + InsertarSiNoExisteAsync(marca : MarcaDeFichaje, ct : CancellationToken) : Task<MarcaDeFichaje>
    + PorClaveAsync(clave : Guid, ct : CancellationToken) : Task<MarcaDeFichaje?>
    + DelPeriodoAsync(empleado : IdDeAd, desde : DateTimeOffset, hasta : DateTimeOffset, ct : CancellationToken) : Task<IReadOnlyList<MarcaDeFichaje>>
    + UltimaDelDiaAsync(empleado : IdDeAd, desde : DateTimeOffset, hasta : DateTimeOffset, ct : CancellationToken) : Task<MarcaDeFichaje?>
    + PorIdAsync(id : Guid, ct : CancellationToken) : Task<MarcaDeFichaje?>
    + SustituirAsync(marca : MarcaDeFichaje, ct : CancellationToken) : Task
  }
  interface "INT-008 INoticiasAlmacen" as I8 {
    + PublicadasAsync(categoria : CategoriaDeNoticia?, ct : CancellationToken) : Task<IReadOnlyList<Noticia>>
    + DestacadaAsync(ct : CancellationToken) : Task<Noticia?>
    + PorIdAsync(id : Guid, ct : CancellationToken) : Task<Noticia?>
    + AgregarAsync(noticia : Noticia, ct : CancellationToken) : Task
    + GuardarAsync(noticia : Noticia, ct : CancellationToken) : Task
    + RetirarDestacadoAsync(excepto : Guid?, ct : CancellationToken) : Task
  }
  interface "INT-009 ICategoriasDelTrabajador" as I9 {
    + PorEmpleadosAsync(empleados : IReadOnlyCollection<IdDeAd>, ct : CancellationToken) : Task<IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador>>
    + GuardarAsync(categoria : CategoriaDelTrabajador, ct : CancellationToken) : Task
    + BorrarAsync(empleado : IdDeAd, ct : CancellationToken) : Task
  }
  interface "INT-010 IRegistrosDeAuditoria" as I10 {
    + AgregarAccionAsync(registro : RegistroDeAccion, ct : CancellationToken) : Task
    + AgregarCorreccionDeFichajeAsync(registro : RegistroDeCorreccionDeFichaje, ct : CancellationToken) : Task
  }
}

package "Portal.Directory - el puerto hacia el sistema de registro externo" {
  interface "INT-011 IAtributosDeDirectorio\n«solo lectura, jamas escritura» CON-013" as I11 {
    + LeerAsync(empleados : IReadOnlyCollection<IdDeAd>, ct : CancellationToken) : Task<IReadOnlyList<AtributosDeAd>>
    + BuscarAsync(criterio : CriterioDeBusqueda, ct : CancellationToken) : Task<IReadOnlyList<AtributosDeAd>>
  }
}

I2 ..> DP : devuelve en sus tres lecturas
DP --> ED
DP --> BD
I2 ..> I6 : abre la transaccion\npor su cuenta
I2 ..> I7
I3 ..> I6
I3 ..> I8
I4 ..> I6
I4 ..> I9
I4 ..> I11
I5 ..> I10
I2 ..> I5 : solo en corregir
I3 ..> I5 : en las tres rutas editoriales
I4 ..> I5 : al asignar la categoria

note right of I5
  Dos operaciones y nunca una con parametros
  opcionales: es la firma lo que impide que valor
  anterior y motivo acaben donde NFR-003 no los
  pide (ADR-004, R006).
end note

note bottom of I7
  InsertarSiNoExisteAsync encapsula el
  INSERT ... ON CONFLICT sobre el indice unico de
  la clave: la idempotencia es una propiedad de la
  firma y no una comprobacion previa del servicio
  (ADR-003, SS-R-04).
end note

note bottom of I11
  Devuelve AtributosDeAd y no una ficha: el puerto
  entrega lo que AD tiene, con sus huecos, y COMP-003
  proyecta. Ningun otro modulo ve un nombre de
  atributo ni una conexion (ADR-002, regla 3).
end note

note right of I6
  EjecutarAsync envuelve el trabajo en una
  transaccion y la abre el subsistema de dominio que
  la pide: la accion auditada y su rastro viajan
  dentro (ADR-004, SS-R-08).
end note

note bottom of DP
  Los tres miembros que la tarjeta necesita pintar sin
  calcular nada: Boton, TextoDelBoton y ClaseDelBoton.
  El tipo no nombra ningun tipo de Portal.Clockings ni
  de otro modulo de dominio: sus miembros son tipos de
  Portal.Contracts y valores ya rendidos, que es lo que
  ADR-008 exige de la frontera del dia.
end note

note bottom of ED
  Cuatro estados rendidos, los mismos que la tarjeta y
  la tabla de historico pintan. El estado se deriva de
  las marcas dentro de COMP-004 y aqui llega resuelto:
  la vista no lo calcula (ADR-008).
end note

note bottom of BD
  Ninguno existe para la jornada ya cerrada: la tarjeta
  no ofrece un segundo boton, lo que impide una segunda
  entrada en el mismo dia.
end note

note as N1
  El reparto en modulos es el de la vista de
  implementacion del SAD y no una decision de este
  documento: Portal.Contracts lleva las cinco
  interfaces de subsistema y el tipo del dia,
  Portal.Persistence las cinco de su frontera, y
  Portal.Directory su puerto LDAP.
end note
@enduml
```

**`DiaPresentable` es el tipo que `ADR-008` pide y no existía en ninguna de las once interfaces.** Lleva los cuatro datos del día, su estado rendido, y los tres miembros que la tarjeta necesita pintar sin calcular nada: el botón, su texto y su clase. Nombra `DateOnly`, `string` y dos enumerados de `Portal.Contracts`, y **ningún tipo de `Portal.Clockings`**: el día llega a la capa visual ya resuelto, y `Portal.Web` deja de nombrar tipos de dominio. Es la propiedad que el Implementer comprueba al escribir el page model de fichaje y la que el contraste de aristas del Use-Case Model usa como criterio para las tres lecturas de `INT-002`.

**Las tres lecturas de `INT-002` devuelven ese tipo, y por eso `UC-001` y `UC-004` pueden pedir el día rendido.** `EstadoDelDiaAsync`, `MesEnCursoAsync` e `HistoricoAsync` lo devuelven. La consecuencia para la especificación es que «cada día llega rendido y la vista no compone nada» deja de ser una intención y pasa a ser una firma: el page model recibe `IReadOnlyList<DiaPresentable>` y no tiene de dónde componer un día.

**Por qué `FicharAsync` recibe `instantePulsado` y `clave` como parámetros y no los genera.** Es `CON-021` y `ADR-003` convertidos en firma. Una operación que sellara el instante dentro del servidor no podría cumplir el requisito, y el compilador no lo impediría: la firma sí, porque no hay de dónde tomarlo.

**Por qué `CorregirAsync` recibe un `CorreccionDeFichaje` y no cinco parámetros sueltos.** El tipo lleva `Motivo` como `string` no anulable. Una corrección sin motivo no es representable, así que el rechazo de `UC-009` empieza en el tipo y no en una comprobación que alguien puede olvidar.

**Por qué no hay `INT-012` para el reloj ni para la zona horaria.** La arquitectura fijó `timestamptz` y `TimeZoneInfo` del runtime como mecanismo del instante sin ambigüedad. Un contrato propio para el reloj sería una dependencia que nadie declaró y una versión que nadie ancló.

### Portal.Clockings «COMP-004» — donde viven CON-021, CON-022 y la acotación por dueño

```plantuml
@startuml
title Portal.Clockings «COMP-004» - clases de diseno con firma completa, tipos y visibilidad (C# 13, .NET 10)
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Servicio de aplicacion - el unico punto de entrada del subsistema" {
  class "CLS-011 ServicioDeFichajes\nimplementa INT-002" as S <<service>> {
    - unidad : IUnidadDeTrabajo
    - marcas : IMarcasDeFichaje
    - auditoria : IRegistroDeAuditoria
    - sesion : ISesionDeUsuario
    - reloj : TimeProvider
    - zonaMadrid : TimeZoneInfo
    + EstadoDelDiaAsync(empleado : IdDeAd, ct) : Task<DiaPresentable>
    + FicharAsync(empleado : IdDeAd, tipo : TipoDeMarca, instante : DateTimeOffset, clave : Guid, ct) : Task<ResultadoDeFichaje>
    + MesEnCursoAsync(empleado : IdDeAd, ct) : Task<IReadOnlyList<DiaPresentable>>
    + HistoricoAsync(empleado : IdDeAd, periodo : PeriodoMensual, ct) : Task<IReadOnlyList<DiaPresentable>>
    + CorregirAsync(empleado : IdDeAd, correccion : CorreccionDeFichaje, ct) : Task<ResultadoDeCorreccion>
    + ExportarMesAsync(periodo : PeriodoMensual, ct) : Task<Stream>
    - ExigirPropiedadAsync(empleado : IdDeAd, ct) : Task
  }
}

package "Logica de la marca" {
  class "CLS-012 ValidadorDeSecuencia" as V <<domain>> {
    + {static} TipoEsperado(dia : DiaDeFichaje) : TipoDeMarca
    + {static} Admite(dia : DiaDeFichaje, tipo : TipoDeMarca) : bool
  }

  class "CLS-013 CompositorDeDias" as C <<domain>> {
    + {static} Componer(marcas : IReadOnlyList<MarcaDeFichaje>, zona : TimeZoneInfo) : IReadOnlyList<DiaPresentable>
    + {static} DelDia(marcas : IReadOnlyList<MarcaDeFichaje>, zona : TimeZoneInfo) : DiaPresentable
    - {static} EstadoDerivado(dia : DiaDeFichaje) : EstadoDelDiaPresentable
    - {static} Boton(dia : DiaDeFichaje) : BotonDelDia
    - {static} TextoDelBoton(boton : BotonDelDia) : string
    - {static} ClaseDelBoton(boton : BotonDelDia) : string
  }
}

package "Ventana del mes natural - el borde que un calculo en UTC pierde" {
  class "CLS-014 CalculadoraDePeriodo" as P <<domain>> {
    + {static} MesDeHoy(ahora : DateTimeOffset, zona : TimeZoneInfo) : PeriodoMensual
    + {static} VentanaEnMadrid(periodo : PeriodoMensual, zona : TimeZoneInfo) : VentanaDelPeriodo
    + {static} AHoraLocal(instante : DateTimeOffset, zona : TimeZoneInfo) : DateTimeOffset
  }
}

package "Serializacion del informe - RFC 4180 y hora local" {
  class "CLS-015 EscritorDeInformeCsv" as W <<domain>> {
    - zonaMadrid : TimeZoneInfo
    + EscribirAsync(destino : Stream, marcas : IReadOnlyList<MarcaDeFichaje>, periodo : PeriodoMensual, ct) : Task
    - {static} Escapar(campo : string) : string
  }
}

package "Tipos internos del subsistema - ninguno cruza la frontera" {
  class "DiaDeFichaje" as D <<value>> {
    + FechaLocal : DateOnly
    + Entrada : MarcaDeFichaje?
    + Salida : MarcaDeFichaje?
    + Estado : EstadoDelDia
    + HorasComputadas : TimeSpan?
  }
  class "VentanaDelPeriodo" as VP <<value>> {
    + Desde : DateTimeOffset
    + Hasta : DateTimeOffset
  }
}

class "DiaPresentable\n«Portal.Contracts»" as DP

S ..> V : valida el tipo
S ..> C : compone y rinde los dias
S ..> P : acota el periodo
S ..> W : escribe el CSV
S ..> DP : devuelve el tipo del contrato
C ..> D : compone el intermedio
C ..> DP : rinde
P ..> VP : calcula
W ..> VP : usa

note right of S
  Las seis dependencias entran por constructor y
  ninguna es una clase concreta de otro modulo: dos
  son contratos de subsistema y tres son la frontera
  de persistencia. Es el punto de inyeccion que la
  prueba usa para sustituir el reloj y el repositorio.
end note

note bottom of S
  FicharAsync NO invoca la auditoria: la marca es
  su propio registro (SS-F-08) y es la unica
  escritura de la ruta con umbral de 1 s (SS-P-02).
  CorregirAsync si la invoca, y solo ella, dentro de
  la misma unidad de trabajo.
end note

note bottom of V
  Admite devuelve falso si el tipo no es el
  esperado segun la ultima marca abierta. La
  validacion vive aqui y no en la pagina: la
  pagina puede mostrar un estado de hace cinco
  minutos.
end note

note bottom of P
  La ventana se calcula SIEMPRE en Europe/Madrid
  y sus bordes son 00:00:00.000000 y
  23:59:59.999999 del dia (SS-R-07). Es el
  segundo y ultimo punto de conversion a hora
  local del portal.
end note

note bottom of D
  Intermedio privado del subsistema: se compone de
  las marcas y se rinde a DiaPresentable dentro de
  CLS-013. No aparece en ninguna firma de
  Portal.Contracts ni la vista lo nombra (ADR-008).
end note

note bottom of DP
  El unico tipo por el que el dia sale de COMP-004.
  Lleva fecha, entrada, salida, horas, estado y el
  boton con su texto y su clase ya resueltos: la
  vista pinta y no decide (ADR-008, SS-U-06).
end note

note as N1
  Ni reloj propio ni interfaz de reloj: la
  arquitectura fija TimeProvider y TimeZoneInfo
  del runtime de .NET 10 como mecanismo del
  instante sin ambiguedad.
end note
@enduml
```

| Operación | Precondición | Postcondición | Qué NO hace |
|---|---|---|---|
| `EstadoDelDiaAsync` | **El sujeto de la sesión es el `empleado` del argumento**, o el nivel es `Rrhh` | Devuelve el día rendido en `DiaPresentable`, con su botón, su texto y su clase | No decide qué botón se pinta: devuelve el valor ya decidido |
| `FicharAsync` | El sujeto de la sesión es el `empleado` del argumento; el tipo es el esperado por `CLS-012`; la clave es la de esta pulsación | Una marca con el instante recibido, o la ya guardada si la clave existía | No sella el instante, no genera la clave y no escribe auditoría |
| `MesEnCursoAsync` | **El sujeto de la sesión es el `empleado` del argumento**, o el nivel es `Rrhh` | Los días del mes en curso del empleado, rendidos | No abre meses anteriores |
| `HistoricoAsync` | **El sujeto de la sesión es el `empleado` del argumento**, o el nivel es `Rrhh` | Los días del empleado y del periodo pedidos, rendidos | No admite un periodo abierto |
| `CorregirAsync` | Nivel `Rrhh`; `Motivo` no vacío; el empleado se resuelve en AD | La marca corregida **y** su registro de corrección, o ninguna de las dos | No admite corrección sin motivo y no escribe el rastro fuera de la transacción |
| `ExportarMesAsync` | Nivel `Rrhh` | Un `Stream` en RFC 4180 con los instantes rendidos en Europe/Madrid | No materializa el mes en memoria y no filtra por empleado |

**`ExigirPropiedadAsync` es privada y es la que `SS-F-02` exige en el dominio.** Compara el sujeto de la sesión con el empleado del argumento, y solo deja pasar sin comparar cuando el nivel es `Rrhh`. `MesEnCursoAsync`, `HistoricoAsync`, `EstadoDelDiaAsync` y `FicharAsync` la invocan antes de leer o escribir. Que la página pase ya el sujeto de la sesión no satisface la regla: el contrato de subsistema es alcanzable desde cualquier consumidor, y una protección que solo vive en la capa visual es exactamente el defecto. La firma no cambia —el argumento se queda— y por eso no es una decisión de arquitectura.

**`CLS-013` es donde el día se rinde, y es el único sitio que decide el botón.** `DiaDeFichaje` es el intermedio privado del subsistema —fecha, dos marcas, estado y horas— y no cruza ninguna frontera. `Componer` y `DelDia` lo toman y devuelven `DiaPresentable`: además de los cuatro datos, calculan `EstadoDerivado`, `Boton` y `TextoDelBoton` con su clase. Concentrar esos tres en una clase estática es lo que hace verificable `SS-U-06` —el texto y el color del botón dicen el estado del día— sin que la vista derive nada del instante crudo, y lo que permite probar la decisión del botón con una llamada y sin navegador.

**Por qué `CLS-012`, `CLS-013`, `CLS-014` y `CLS-015` son clases estáticas y sin estado.** Cada una encapsula una regla que se puede probar sin base, sin reloj y sin sesión: la secuencia esperada de un día, la composición y el rendido de marcas en días, el borde del mes natural y el formato del CSV. Un servicio con esas cuatro reglas dentro tendría cuatro motivos de cambio y una prueba que necesitaría un doble para todo. Separadas, la prueba de `VentanaEnMadrid` es una llamada con dos fechas.

**La corrección de un fichaje y el instante que recibe.** `CorregirAsync` recibe `HoraLocal` como `TimeOnly` y `FechaLocal` como `DateOnly`, no un instante. Es deliberado: RRHH escribe «las 16:52 del 18 de junio», no un punto absoluto en el tiempo, y el servicio compone esos dos valores contra `TimeZoneInfo` en un solo sitio. Si recibiera un `DateTimeOffset` construido por el navegador, la ambigüedad de la hora repetida de octubre entraría por la puerta de la corrección después de haberla cerrado en la del fichaje.

### El puerto INT-011 y las tres restricciones que lo originan

`INT-011` es la frontera que hace verificable que el portal no tiene copia local del empleado. Tres restricciones declaradas lo originan, y ninguna es redundante: cada una obliga una propiedad distinta de su firma.

```plantuml
@startuml
title Derivacion del puerto INT-011 - que restriccion declarada obliga que propiedad de su firma
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam interfaceBackgroundColor #EAF3F8
skinparam noteBackgroundColor #FFFBE6

package "Restricciones declaradas que lo originan" {
  class "CON-006\nAD es el sistema de registro de\npuesto, departamento, oficina,\nemail y extension; Keycloak no\nes un directorio que consultar" as C6
  class "CON-012\nel dato del empleado se lee de AD\nbajo demanda y nunca se copia:\nel portal guarda solo\nid de AD a categoria" as C12
  class "CON-013\neste proyecto ni administra\nni escribe en Active Directory" as C13
}

interface "INT-011 IAtributosDeDirectorio\n«Portal.Directory, unico modulo que\nnombra un atributo de AD»" as P {
  + LeerAsync(empleados : IReadOnlyCollection<IdDeAd>, ct) : Task<IReadOnlyList<AtributosDeAd>>
  + BuscarAsync(criterio : CriterioDeBusqueda, ct) : Task<IReadOnlyList<AtributosDeAd>>
}

class "AtributosDeAd\ntipos crudos con sus huecos" as A
class "CLS-021 FichaDeEmpleado\nproyeccion de AD mas la categoria" as F
class "CLS-017 ProyectorDeFichas\nquien compone la ficha" as PROY

C6 --> P : se lee de AD por LDAP\ny de ningun otro sitio
C12 --> P : devuelve atributos y no fichas,\nasi que no hay tabla de empleados
C13 --> P : dos operaciones de lectura\ny ninguna de escritura

P --> A : entrega
A --> PROY : entra
PROY --> F : produce
F ..> P : no vuelve: la categoria\nla une CLS-016, no el puerto

note right of P
  Las tres derivaciones sostienen una sola
  propiedad verificable: el portal no tiene
  tabla de empleados y ninguna operacion
  escribe en AD. Si el puerto devolviera
  fichas, tendria que leer la base del portal
  y CON-012 dejaria de ser cierta.
end note

note bottom of C12
  Es la razon por la que este puerto existe y
  no una consulta LDAP directa desde el
  servicio: lo que se puede sustituir en la
  prueba es el puerto, y lo que no se puede
  copiar es su resultado.
end note
@enduml
```

| Restricción que lo origina | Qué obliga en la firma de `INT-011` | Cómo se verifica |
|---|---|---|
| `CON-006` | El puerto se declara en `Portal.Directory`, el único módulo que referencia el paquete LDAP y que nombra un atributo de AD. Keycloak no aparece en ninguna ruta de lectura del directorio | Ningún otro módulo referencia el paquete LDAP; el directorio no consulta el emisor de identidad |
| `CON-012` | Devuelve `AtributosDeAd` y no `FichaDeEmpleado`: entrega lo que AD tiene, con sus huecos, y la ficha la compone `CLS-017` con la categoría que solo el portal posee | El esquema no tiene tabla de empleados: cinco tablas, y ninguna guarda nombre, puesto, departamento, oficina, email ni extensión |
| `CON-013` | Dos operaciones de lectura y ninguna de escritura: no hay `GuardarAsync` ni equivalente, ni en el puerto ni en su adaptador `CLS-019` | La superficie del puerto no tiene operación que escriba; `CON-013` no necesita una comprobación de código porque no existe el método |

**Por qué las tres y no solo la primera.** `CON-006` fija de dónde se lee; por sí sola admitiría una copia local alimentada desde AD. `CON-012` prohíbe la copia, y es la que obliga a que el puerto devuelva atributos y no fichas: con fichas, el puerto tendría que leer la base del portal y dejaría de ser un adaptador para convertirse en un segundo servicio de directorio. `CON-013` acota la superficie a lectura, y es la que hace innecesario auditar el directorio.

**Estas tres derivaciones son las tres aristas que la fila `INT-011` de la tabla de trazabilidad declara**, junto con su implementación en `src/Portal.Directory/IAtributosDeDirectorio.cs`. Quien recorra la traza para responder «¿qué elemento hace verificable que no hay copia local del empleado?» encuentra el puerto por las tres.

## Boundary Classes and Navigation Map
Las clases frontera del portal, la guarda de cada transición y los flujos de interacción de los casos de uso que el Use-Case Model declara arquitectónicamente significativos, más el editorial, que es donde vive el rastro de `NFR-003`. Cada destino y cada transición traza a un paso de un caso de uso; ningún destino existe porque una intranet «lo suele tener». Los patrones de interfaz de esta sección son el contrato que el Designer detalla, el Implementer construye y el Technical Writer documenta.

### Mapa de frontera y navegación

Seis destinos, y son las seis páginas Razor que `Design Packages and Classes` declara como `CLS-040` a `CLS-045`. La guarda de nivel de `SS-F-02` aparece **en las transiciones**, no en la lista de pantallas: es la única forma de que una vista de RRHH sin guarda se lea como defecto antes de existir en el código. La barra lateral es un nodo más del diagrama y no un supuesto: es la única affordance de nivel superior y por eso cada destino tiene que declarar su salida hacia ella.

```plantuml
@startuml
title Topologia de navegacion - seis destinos, la barra lateral como unica affordance de nivel superior, la guarda de cada transicion y los tres finales de sesion (CON-002, CON-004, CON-005, SS-F-02)

skinparam shadowing false
skinparam stateBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

state "Autenticando" as Autenticando
state "Proveedor de identidad\n«externo al proyecto y dentro de la red» CON-004, CON-005" as ProveedorDeIdentidad

state "Portal - las seis paginas Razor (CLS-040 a CLS-045)" as Portal {
  state "CascadaDeNavegacion\nla barra del layout, dibujada una sola vez" as NAV
  state "CLS-040 Principal\nfichaje de hoy + destacada" as Principal
  state "CLS-041 Fichajes\nhistorico del mes en curso\n+ modo correccion" as Fichajes
  state "CLS-042 Noticias\nlista + filtro por categoria" as Noticias
  state "CLS-043 Directorio\nbusqueda por nombre, departamento,\noficina y categoria" as Directorio
  state "CLS-044 Editorial\nnoticia nueva / noticia publicada" as Editorial
  state "CLS-045 Informe\nmes natural + descarga CSV" as Informe

  Principal --> NAV : la barra esta en el layout
  Fichajes --> NAV : la barra esta en el layout
  Noticias --> NAV : la barra esta en el layout
  Directorio --> NAV : la barra esta en el layout
  Editorial --> NAV : la barra esta en el layout
  Informe --> NAV : la barra esta en el layout

  NAV --> Principal : destino «Inicio»
  NAV --> Fichajes : destino «Fichajes»
  NAV --> Noticias : destino «Noticias»
  NAV --> Directorio : destino «Directorio»
  NAV --> Informe : destino «Informe», seccion «Administrador de RRHH» [nivel = RRHH]
  NAV --> Editorial : accion «Publicar noticia» [nivel = RRHH]

  Noticias --> Editorial : abre una publicada y pide editarla [nivel = RRHH]
  Editorial --> Noticias : publica, guarda, despublica o cancela

  Informe --> Negado : abre la URL directamente [nivel distinto de RRHH]
  Editorial --> Negado : abre la URL directamente [nivel distinto de RRHH]
  Fichajes --> Negado : abre el modo correccion [nivel distinto de RRHH]
}

Portal --> ProveedorDeIdentidad : el token caduca o se retira\na mitad de la peticion

state "Cierre de sesion\nse invalida la sesion OIDC" as Cierre
Portal --> Cierre : cierra sesion desde la barra
Cierre --> ProveedorDeIdentidad

state "Acceso negado\nsin vista propia: devuelve la de Principal" as Negado
Negado --> Principal : la peticion se niega en el page model

[*] --> Autenticando : el navegador abre el portal
Autenticando --> Principal : token valido, nivel «empleado» o «RRHH»
Autenticando --> ProveedorDeIdentidad : sin token, caducado o firma invalida

note right of Negado
  No dibuja pantalla propia: el page model niega la
  peticion y devuelve la vista del empleado. Negar sin
  ocultar y ocultar sin negar son las dos mitades de
  SS-F-02, y por eso la negacion se dibuja desde CADA
  destino con guarda y no solo desde Inicio.
end note

note right of NAV
  La barra vive en el layout y es la unica affordance
  de nivel superior: seis entradas y una salida por
  destino. Dibujarla por pagina daria dos avisos
  distintos para el mismo hecho de sesion (SS-F-01).
end note

note bottom of Fichajes
  El modo «Correccion» no es una pagina aparte: la
  misma CLS-041 invoca CLS-005. Es el destino de
  UC-009 y su unica entrada es esta pagina.
end note

note bottom of Editorial
  Una sola pagina en dos modos: UC-005 la abre vacia y
  UC-006 y UC-007 sobre una noticia ya publicada. Su
  salida es la barra y, tras confirmar, la lista de
  Noticias.
end note

note bottom of Portal
  Seis destinos y ninguno mas: el portal no tiene
  pantalla de archivo de noticias, ni de reconciliacion,
  ni de administracion de permisos, ni de estado del
  sistema. Cada ausencia es una exclusion declarada.
end note
@enduml
```

| Destino | Entradas | Salidas | Guarda declarada | Cómo se niega |
|---|---|---|---|---|
| `CLS-040 Principal` | `Autenticando` con token válido; `NAV` «Inicio»; `Negado` | `NAV` | Ninguna: el nivel `Empleado` basta | No aplica: es el destino al que se vuelve |
| `CLS-041 Fichajes` | `NAV` «Fichajes» | `NAV`; `Negado` al abrir el modo corrección sin nivel `Rrhh` | `Empleado` para el histórico propio; `Rrhh` para el selector de empleado y la acción «Corregir» | `Negado` devuelve la vista de empleado y no dibuja la acción |
| `CLS-042 Noticias` | `NAV` «Noticias» | `NAV`; `Editorial` con nivel `Rrhh` | `Empleado` para leer; la acción «editar» solo con `Rrhh` | La acción «editar» no se dibuja sin nivel, y `Editorial` revalida al entrar |
| `CLS-043 Directorio` | `NAV` «Directorio» | `NAV` | `Empleado` para buscar; `Rrhh` para el control de categoría de `UC-010` | La guarda de `UC-010` no es una transición: niega el `POST` y redibuja la misma página con la categoría sin tocar |
| `CLS-044 Editorial` | `NAV` «Publicar noticia» `[Rrhh]`; `Noticias` `[Rrhh]` | `NAV`; `Noticias` al confirmar o cancelar; `Negado` al abrir la URL sin nivel `Rrhh` | `Rrhh` en la entrada y revalidada en el `POST` | `Negado`: la página no se dibuja y el `POST` no procesa |
| `CLS-045 Informe` | `NAV` «Informe» `[Rrhh]` | `NAV`; `Negado` al abrir la URL sin nivel `Rrhh` | `Rrhh` en la entrada y revalidada en el `POST` | `Negado`: rechaza la descarga y devuelve la vista de empleado |

**Lo que esta topología verifica, y un listado de pantallas no verificaría.** Las seis páginas tienen camino de entrada desde al menos un estado; los tres destinos de RRHH solo desde una transición con guarda; los finales son explícitos —cierre de sesión y redirección al proveedor—; `Editorial` tiene una entrada que no es la barra lateral, sin la cual `UC-006` y `UC-007` quedarían sin pantalla alcanzable desde la lista que el empleado lee; y cada destino declara una salida que no es la negación, de modo que ninguna página es un callejón sin salida. Un listado de nombres no detecta ninguna de las cinco cosas.

**La negación se dibuja desde cada destino con guarda, y es la comprobación que el diagrama hace posible.** Una topología que dibujara la negación solo desde `Principal` afirmaría que los otros dos destinos de RRHH no tienen esa salida, y un destino sin salida de negación es exactamente el que se queda sin definir cuando el actor escribe la URL a mano. Son tres las transiciones a `Negado` porque son tres los destinos que exigen nivel `Rrhh` para dibujarse.

**La guarda de escritura dentro de `Directorio` no es una transición y por eso no aparece como arista.** Asignar la categoría de `UC-010` ocurre en la misma página que la búsqueda: no cambia de destino, niega el `POST` y redibuja la lista con la categoría sin tocar. Declararlo así evita el error contrario —añadir una pantalla de negación donde no hay navegación— y deja la comprobación en el sitio donde `SS-F-02` la quiere: el page model.

**Dos modos, no dos pantallas de más.** `Fichajes` aloja el modo corrección de `UC-009` y `Directorio` aloja la asignación de categoría de `UC-010`: las dos son la misma página con una acción condicionada. Es lo que fija la página que ya existe, y añadir una pantalla por acción habría dado ocho destinos donde el modelo de clases declara seis.

**Las ausencias son exclusiones declaradas, no huecos de la topología.** No hay destino para archivo de noticias, para reconciliación de datos, para administración de permisos, para estado del sistema ni para siembra o importación. Cada una está excluida por el alcance declarado y una pantalla que las cubriera sería alcance añadido.

**Este mapa y los storyboards se reparten el trabajo y no se repiten.** Aquí está el conjunto: las seis pantallas, sus transiciones y la guarda de cada una, que es lo que se verifica para detectar un destino inalcanzable. El estado visible **dentro** de cada pantalla —qué ve el actor en la tarjeta de fichaje, en el directorio, en la vista de noticias cuando no hay red frente a cuando no hay resultados— está en los storyboards del Use-Case Model, que son su dueño. Un cambio en la topología se hace aquí; un cambio en los estados de una pantalla, allí.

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
    cuatro estados de sesion en el layout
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
  class "Sesion caducada y reautenticando" as S7
  class "Escritura perdida por la caducidad" as S8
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
CAS --> S7
CAS --> S8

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

note bottom of S7
  Los dos estados de sesion viven en el layout, una
  sola vez. Una pagina que dibuje su propio mensaje
  de sesion caducada es el defecto tipico de esta
  capa: el actor ve dos avisos distintos para el
  mismo hecho.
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
| Caducidad de sesión en el layout, una sola vez | El aviso de reautenticación, el reintento en curso, la escritura perdida y el sin permiso se dibujan en la cascada de navegación y no en cada página. La pérdida de una escritura a medio enviar se dice con su propio texto y no se disfraza de error de red | CON-004, SS-F-01, SS-F-02, FR-011, FR-012 |

**La caducidad de sesión tiene dos desenlaces y la capa visual los distingue.** Cuando la sesión OIDC caduca, el portal redirige al proveedor y devuelve al actor a la misma página. Lo único que sobrevive a esa ida y vuelta es la pulsación del fichaje, porque `FR-011` guarda su clave y su instante en `localStorage`. El texto de una noticia a medio enviar no sobrevive: `FR-012` excluye la caché de cliente y limita lo guardado a la pulsación del fichaje. Son dos estados con textos distintos y la diferencia es alcance declarado, no un descuido — un actor que lea el mismo mensaje en los dos casos creerá que perdió la noticia por un fallo del portal.

**Las dos reglas de consistencia que el Implementer más rompe.** La primera es dibujar el banner vacío cuando no hay destacada: se lee como un fallo de carga, no como «no hay ninguna». La segunda es reutilizar el mismo texto para el directorio sin red y el directorio sin coincidencias: `SS-U-13` existe porque esa fusión hace fallar `AC-003` por una razón que no está en la pantalla.

**El techo de accesibilidad está decidido y no se reabre.** El stakeholder fijó tres cosas a la vez: el portal implementa las cuatro propiedades que el diseño declara, **no** conforma con ningún estándar formal, y la verificación se limita a esas cuatro. La consecuencia para estos patrones es que ningún rol añade un criterio de accesibilidad que no esté en esa lista, ni el Tester ni el Implementer ni una revisión de la capa visual. `SS-U-15` es el requisito completo; un nivel de conformidad nuevo exigiría una decisión del stakeholder y un cambio de alcance, no una interpretación de diseño.

### Clases frontera, sus controles y la guarda

Qué vista existe, qué control de página la sirve y qué caso de uso realiza. Es la lectura que el Implementer necesita para no decidir por su cuenta dónde vive una operación: una frontera nunca alcanza un subsistema, habla con su page model, y nunca decide un permiso sin preguntar a `CLS-007`.

```plantuml
@startuml
title Clases frontera, sus controles de pagina y los casos de uso que cada una realiza (CON-002, SS-F-02)

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classAttributeIconSize 0
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "«boundary» seis paginas Razor - CLS-040 a CLS-045" {
  class "CLS-040 PaginaPrincipal" as B1 <<boundary>> {
    UC-001 fichar
    UC-002 leer la destacada
    UC-004 resumen del mes
  }
  class "CLS-041 PaginaFichajes" as B2 <<boundary>> {
    UC-004 historico del mes
    UC-009 modo correccion
  }
  class "CLS-042 PaginaNoticias" as B3 <<boundary>> {
    UC-002 lista y filtro
    UC-006 entra a editar
  }
  class "CLS-043 PaginaDirectorio" as B4 <<boundary>> {
    UC-003 buscar
    UC-010 asignar categoria
  }
  class "CLS-044 PaginaEditorial" as B5 <<boundary>> {
    UC-005 publicar
    UC-006 editar y destacar
    UC-007 despublicar
  }
  class "CLS-045 PaginaInforme" as B6 <<boundary>> {
    UC-008 exportar el mes
  }
}

package "«control» page models - uno por pagina, uno extra para la guarda" {
  class "CLS-001 FichajePageModel" as C1 <<control>>
  class "CLS-002 NoticiasPageModel" as C2 <<control>>
  class "CLS-003 DirectorioPageModel" as C3 <<control>>
  class "CLS-004 EditorialPageModel" as C4 <<control>>
  class "CLS-005 CorreccionPageModel" as C5 <<control>>
  class "CLS-006 InformePageModel" as C6 <<control>>
  class "CLS-007 GuardaDeNivel" as G <<control>>
  class "CLS-008 ColaDeReintento" as Q <<control>>
}

package "«view» parciales - estados obligatorios que ninguna pagina reinventa" {
  class "TarjetaFichaje" as V1 <<view>>
  class "BannerDestacada" as V2 <<view>>
  class "TablaHistorico" as V3 <<view>>
  class "FichaEmpleado" as V4 <<view>>
  class "AvisoSinConexion" as V5 <<view>>
  class "BandaReintento" as V6 <<view>>
  class "CascadaDeNavegacion" as V7 <<view>>
}

package "frontera de subsistema - «entity» alcanzada solo por el control" {
  interface "INT-001 ISesionDeUsuario" as E1
  interface "INT-002 IRegistroDeFichajes" as E2
  interface "INT-003 IGestionEditorial" as E3
  interface "INT-004 IDirectorioDeEmpleados" as E4
}

B1 --> C1
B2 --> C1
B2 --> C5
B3 --> C2
B4 --> C3
B5 --> C4
B6 --> C6

B1 --> V1
B1 --> V2
B1 --> V3
B2 --> V3
B3 --> V2
B3 --> V5
B4 --> V4
B4 --> V5
B1 --> V6
B1 --> V7

C1 ..> G
C3 ..> G
C4 ..> G
C5 ..> G
C6 ..> G

C1 ..> E2
C5 ..> E2
C2 ..> E3
C4 ..> E3
C3 ..> E4
C6 ..> E2
G ..> E1

B1 --> Q : solo la pagina de fichaje arranca la cola

note bottom of G
  Tres de las seis paginas no dibujan la seccion de
  RRHH y cuatro page models vuelven a negar la
  operacion. Una clase frontera nunca decide un
  permiso por su cuenta: pregunta a CLS-007.
end note

note bottom of Q
  Es la unica clase de esta capa con estado del
  cliente, y su estado es una pulsacion y su clave.
  Ninguna otra vista guarda nada en local (FR-012).
end note

note right of E4
  B4 es la unica frontera que escribe y lee en el
  mismo sitio: UC-010 escribe la categoria y UC-003
  la lee. Comparte pagina, no actor.
end note
@enduml
```

| Frontera | Control que la sirve | Parciales que compone | Casos de uso que realiza | Guarda |
|---|---|---|---|---|
| `CLS-040 PaginaPrincipal` | `CLS-001 FichajePageModel`, `CLS-008 ColaDeReintento` | `TarjetaFichaje`, `BannerDestacada`, `TablaHistorico`, `BandaReintento`, `CascadaDeNavegacion` | UC-001, UC-002 (solo la destacada), UC-004 | Nivel `Empleado` basta |
| `CLS-041 PaginaFichajes` | `CLS-001`, y `CLS-005` en el modo corrección | `TablaHistorico`, `CascadaDeNavegacion` | UC-004, UC-009 | `Empleado` para lo propio; `Rrhh` para el selector de empleado y «Corregir» |
| `CLS-042 PaginaNoticias` | `CLS-002 NoticiasPageModel` | `BannerDestacada`, `AvisoSinConexion`, `CascadaDeNavegacion` | UC-002, y la entrada a UC-006 | `Empleado` para leer; la acción «editar» solo con `Rrhh` |
| `CLS-043 PaginaDirectorio` | `CLS-003 DirectorioPageModel` | `FichaEmpleado`, `AvisoSinConexion`, `CascadaDeNavegacion` | UC-003, UC-010 | `Empleado` para buscar; `Rrhh` para el control de categoría |
| `CLS-044 PaginaEditorial` | `CLS-004 EditorialPageModel` | `CascadaDeNavegacion` | UC-005, UC-006, UC-007 | `Rrhh` en la entrada y revalidada en el POST |
| `CLS-045 PaginaInforme` | `CLS-006 InformePageModel` | `CascadaDeNavegacion` | UC-008 | `Rrhh` en la entrada y revalidada en el POST |

**Las tres formas de fallar de una guarda, y la que este reparto impide.** Ocultar el enlace sin negar la vista deja el destino alcanzable escribiendo la URL; negar la vista sin ocultar el enlace deja al actor pulsando algo que no funciona; y comprobar solo en la entrada deja el POST sin guarda. `CLS-007` se invoca en las dos: al dibujar la página y al procesar el POST. La tabla de arriba nombra la guarda de cada frontera, que es la única comprobación que el Implementer no puede deducir del HTML.

**Por qué la guarda es una clase de control y no un atributo de la página.** Cuatro page models comprueban lo mismo con dos niveles y un solo grupo de AD (`CLS-010`). Repetir la comprobación en cada uno da cuatro sitios donde el nivel puede cambiar de criterio; una clase con una operación da uno, y la prueba de que un empleado no alcanza una operación de RRHH es una llamada.

### Flujos de interacción del empleado — UC-001 y UC-002

Los dos flujos que el empleado ejecuta en su primer uso y que `AC-001`, `AC-004` y `AC-003` miden. Los otros dos flujos con pantalla del empleado no se repiten aquí: `UC-003` y `UC-010` están modelados paso a paso, con su rama de AD caída y su escritura de categoría, en «El directorio: de una lectura de AD a una raya en pantalla», dentro de `Design Packages and Classes`.

**UC-001 — fichar, con el reintento de hasta cinco minutos.** El carril del empleado, el de la página y el de la cola de reintento. La rama de red es la que `AC-005` mide y la que ninguna prueba de camino feliz toca.

```plantuml
@startuml
title Flujo de interaccion de UC-001 - fichar con el reintento de hasta 5 minutos (FR-001, FR-011, CON-021, CON-022, AC-005, SS-U-06)

skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam swimlaneWidth 220

|Empleado|
start
:abre el portal;
|#EAF3F8|PaginaPrincipal\nCLS-040 / CLS-001|
:OnGetAsync -> EstadoDelDiaAsync;
:renderiza la tarjeta con UN boton:\n«Fichar Entrada» o «Fichar Salida» segun el dia\n(SS-U-06; el texto lo fija el render, no el script);
|Empleado|
:pulsa el boton;
|PaginaPrincipal\nCLS-040 / CLS-001|
:sella el instante de la pulsacion en el cliente\ny genera la clave de idempotencia (CON-021);
:invoca ColaDeReintento.Encolar(pulsacion);
|ColaDeReintento\nCLS-008|
:guarda la pulsacion en localStorage\ncon instanteDeCaducidad = pulsado + 5 min;
:POST FicharAsync(tipo, instantePulsado, clave);
|ServicioDeFichajes\nCLS-011 / INT-002|
if (el tipo es el esperado del dia?) then (no)
  :SecuenciaInvalidaException;
  |PaginaPrincipal\nCLS-040 / CLS-001|
  :muestra el estado en la propia tarjeta\ncon el boton que corresponde hoy;
  stop
else (si)
  if (ya existe la clave o ya hay una marca\nde ese tipo en el dia local?) then (si)
    :devuelve la marca YA guardada,\ncon EsReintento = true;
  else (no)
    :inserta la marca con el instante recibido\n(no sella la recepcion);
  endif
endif

|ColaDeReintento\nCLS-008|
if (la respuesta llego?) then (si)
  :Borra() la pulsacion de localStorage;
  |PaginaPrincipal\nCLS-040 / CLS-001|
  :confirma en la tarjeta con la hora registrada;\nla tarjeta pasa a mostrar el boton contrario;
  |Empleado|
  :ve la confirmacion y sabe que quedo registrado;
  stop
else (no, corte de red)
  :la pulsacion SIGUE en localStorage;
  note right
    No se copia nada mas en local: solo esta
    pulsacion y su clave (FR-011, CON-022).
    El directorio y las noticias no cachean
    nada y muestran su aviso (FR-012, SS-U-07).
  end note
  if (quedan menos de 5 min\ndesde la pulsacion?) then (si)
    :reintenta el MISMO par\n(instantePulsado, clave);
    |ServicioDeFichajes\nCLS-011 / INT-002|
    :el indice unico de la clave arbitra:\nun reintento nunca crea una segunda marca (AC-005);
    |ColaDeReintento\nCLS-008|
    :vuelve a evaluar la respuesta;
  else (no, techo alcanzado)
    :deja de reintentar y borra la pulsacion;
    |PaginaPrincipal\nCLS-040 / CLS-001|
    :muestra la banda de reintento cesado:\n«No se pudo registrar. Comunique el fichaje a RRHH»;
    note right
      El portal NO rellena la salida por su cuenta
      (SS-R-10): pasados 5 minutos resolverlo es
      tarea manual de RRHH (CON-022).
    end note
    |Empleado|
    :acude a RRHH;
    stop
  endif
endif
@enduml
```

**La decisión de interfaz que este flujo fija.** La confirmación se dibuja **en la tarjeta donde se pulsó**, no en un aviso flotante: un mensaje que desaparece deja al empleado sin saber si quedó registrado, y es exactamente lo que `AC-001` prohíbe por la vía de la duda. El estado «reintentando» es la banda persistente de la propia tarjeta y no una notificación transitoria, porque dura hasta cinco minutos.

**Lo que el script no decide.** El texto y el color del botón los fija el render con el estado del día que sirvió el page model (`SS-U-06`). Si el script pudiera cambiar qué botón se ve, el actor tendría dos verdades sobre su propio estado y el flujo dejaría de ser verificable.

**UC-002 — leer noticias, filtrar y distinguir los tres vacíos.** El flujo que `SS-U-13` existe para fijar. Los tres estados vacíos tienen textos y acciones distintos porque significan cosas distintas.

```plantuml
@startuml
title Flujo de interaccion de UC-002 - leer noticias, filtrar por categoria y distinguir «sin red» de «sin noticias» (FR-004, FR-012, SS-U-07, SS-U-09, SS-U-13, SS-F-13)

skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam swimlaneWidth 230

|Empleado|
start
:abre el portal o pulsa «Noticias»;
|#EAF3F8|CLS-042 PaginaNoticias\n+ CLS-002 NoticiasPageModel|
:OnGetAsync(categoria = null);
|ServicioEditorial\nCLS-022 / INT-003|
:DestacadaAsync() y PublicadasAsync(null);
|CLS-042 PaginaNoticias\n+ CLS-002 NoticiasPageModel|
if (la llamada llego?) then (no)
  :renderiza AvisoSinConexion\n«Sin conexion. Vuelve a intentarlo.» con reintentar;
  note right
    Unico estado vacio por red caida (SS-U-07,
    SS-U-13). No cachea nada: no hay PWA ni
    service worker (FR-012).
  end note
  |Empleado|
  :distingue «no hay red» de «no hay noticias»;
  stop
else (si)
  if (hay noticia con la bandera?) then (si)
    :dibuja BannerDestacada arriba con esa noticia;
  else (no)
    :NO dibuja la region del banner:\nni vacia ni con borde (SS-U-09);
  endif
  if (hay noticias publicadas?) then (si)
    :dibuja la lista por fecha descendente\ncon su categoria a la vista (SS-F-13: sin archivo);
  else (no)
    :dibuja el estado vacio por ausencia real:\n«Todavia no hay noticias publicadas»;
    note right
      Tres estados vacios distintos y ninguna otra
      pantalla los comparte: red, ausencia real y
      filtro sin coincidencias. Fundir dos de ellos
      en una sola apariencia es el defecto que
      SS-U-13 existe para impedir.
    end note
  endif
endif
|Empleado|
:elige una categoria del filtro\n(General, RRHH, IT, Eventos);
|CLS-042 PaginaNoticias\n+ CLS-002 NoticiasPageModel|
:OnGetAsync(categoria);
:PublicadasAsync(categoria);
if (hay coincidencias?) then (si)
  :dibuja la lista filtrada;
  |Empleado|
  :lee la noticia que buscaba;
  stop
else (no)
  :dibuja el estado vacio por filtro:\n«No hay noticias en <categoria>» con «ver todas»;
  |Empleado|
  :sabe que el filtro no tiene resultados\ny vuelve a la lista completa;
  stop
endif
@enduml
```

**La regla de interfaz que este flujo fija y que el Implementer más rompe.** La región del banner **no se dibuja** cuando no hay destacada: no se dibuja vacía, ni con borde, ni con un texto de relleno. Un hueco con un contorno se lee como un fallo de carga, no como «RRHH no ha destacado ninguna», y `SS-U-09` lo prohíbe expresamente. La segunda regla es que el estado vacío por filtro ofrece «ver todas» como acción y el de red ofrece «reintentar»: son las dos únicas acciones que resuelven cada caso, y ninguna sirve para el otro.

**El filtro no pagina ni archiva.** `SS-F-13` excluye el archivo: lo más nuevo primero más el filtro de categoría es toda la navegación. La lista es un recorrido del índice de fecha y el filtro se resuelve sobre él; una paginación sería navegación que el alcance no declara.

### Flujo de interacción editorial — UC-005, UC-006 y UC-007

Las tres rutas editoriales comparten página y guarda, y las tres escriben rastro. El flujo es uno porque el actor es uno y la pantalla es una: lo que difiere es el modo con el que se entra y la acción que se confirma.

```plantuml
@startuml
title Flujo de interaccion editorial de RRHH - publicar, editar, destacar y despublicar en la misma pagina (FR-005 a FR-008, NFR-003, SS-F-02, SS-F-09, SS-F-10, SS-F-12)

skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam swimlaneWidth 235

|Administrador de RRHH|
start
if (que quiere hacer?) then (publicar una nueva)
  :pulsa «Publicar noticia» en la barra lateral;
  |#EAF3F8|CLS-044 PaginaEditorial\n+ CLS-004 EditorialPageModel|
  :OnGetNuevaAsync();
  :CLS-007 GuardaDeNivel.ExigirAsync(RRHH);
  if (el nivel es RRHH?) then (no)
    :devuelve la vista de empleado;\nla pagina no se dibuja;
    stop
  else (si)
    :dibuja el formulario vacio:\ntitulo, cuerpo, fecha, categoria\ny la casilla «Destacada» (FR-005);
  endif
else (editar una existente)
  |Administrador de RRHH|
  :en «Noticias», abre una publicada y pide editarla;
  |CLS-042 PaginaNoticias\n+ CLS-002 NoticiasPageModel|
  :la accion solo se dibuja con nivel RRHH;
  |#EAF3F8|CLS-044 PaginaEditorial\n+ CLS-004 EditorialPageModel|
  :OnGetAsync(id) revalida el nivel y comprueba\nque la noticia existe y esta publicada;
  :dibuja el formulario con el contenido actual\ny la casilla de destacado en su valor;
endif

|Administrador de RRHH|
:envia el formulario;
|CLS-044 PaginaEditorial\n+ CLS-004 EditorialPageModel|
:la validacion es la MISMA al publicar y al editar\n(SS-F-09): titulo, cuerpo, fecha y categoria;
if (alguna campo falla?) then (si)
  :dibuja el campo senalado y conserva lo escrito;
  |Administrador de RRHH|
  :corrige;
  note right
    Guardar y cancelar no comparten sitio ni
    estilo: cancelar abandona sin dejar rastro y
    guardar lo deja (patron de la seccion).
  end note
else (no)
  |ServicioEditorial\nCLS-022 / INT-003|
  :abre la unidad de trabajo;
  if (la accion es despublicar?) then (si)
    :Publicada = false y retira la bandera;
  else (publicar o editar)
    :CLS-025 AplicadorDeDestacado.Resolver(\nlo que RRHH marco, la noticia);
    note right
      La bandera es MANUAL: si RRHH la marca se
      marca y si la desmarca no queda ninguna.
      Ninguna regla elige por su cuenta, ni «la mas
      reciente», ni fecha de caducidad (FR-008,
      SS-F-12).
    end note
    :si Destacada = true, RetirarDestacadoAsync(excepto esta);\nel indice unico parcial lo garantiza en la base (SS-U-09);
  endif
  :RegistrarAccionAsync(accion, autor, instante);\ncada edicion deja SU propio registro (FR-006);
  :confirma la transaccion (SS-R-08);
endif

|CLS-044 PaginaEditorial\n+ CLS-004 EditorialPageModel|
:redirige a «Noticias»;
|Empleado|
:ve la lista actualizada y, si la bandera cambio,\nel banner de arriba con la nueva destacada\no sin banner ninguno (SS-U-09);
stop
@enduml
```

**Lo que este flujo fija para las tres rutas a la vez.** La validación es la misma al publicar y al editar: si editar validara menos, una noticia correcta quedaría con el cuerpo vacío por la puerta de atrás. Despublicar pone `Publicada = false` y **no borra** —el registro es la prueba de lo que se publicó y cuándo, y por eso no hay acción de borrado en ninguna pantalla—. Y cada edición deja su propio registro, no sobrescribe el de la publicación anterior: el rastro de una noticia con tres ediciones son cuatro registros.

**La decisión de interfaz que hace verificable `FR-008`.** La casilla «Destacada» se dibuja en el formulario con el valor que la noticia tiene hoy, y desmarcarla es la acción de quitar el destacado. No hay un botón aparte de «destacar» ni «quitar destacado»: un control con estado propio dejaría dos formas de hacer lo mismo y dos sitios donde la bandera podría quedar inconsistente. Sin ninguna marcada, el banner no aparece — no hay texto de sustitución ni otro criterio que elija una.

### Flujos de interacción de RRHH — UC-009, UC-004 y UC-008

**UC-009 — corregir o insertar un fichaje.** La única ruta de escritura sobre el fichaje de otra persona. Su entrada está en `PaginaFichajes`, que es la página que `UC-004` ya tiene: una pantalla propia de corrección sería un séptimo destino y el modelo de clases declara seis.

```plantuml
@startuml
title Flujo de interaccion de UC-009 - corregir o insertar un fichaje, con motivo obligatorio y rastro en la misma transaccion (FR-003, NFR-003, SS-R-08, SS-F-02)

skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam swimlaneWidth 240

|Administrador de RRHH|
start
:abre «Fichajes» y elige el empleado\ny el mes que le han comunicado;
|#EAF3F8|CLS-041 PaginaFichajes\n+ CLS-005 CorreccionPageModel|
:OnGetAsync(empleado, periodo);
:CLS-007 GuardaDeNivel.ExigirAsync(nivel = RRHH);
if (el nivel es RRHH?) then (no)
  :AccesoDenegado: devuelve la vista de empleado\ny no dibuja la accion «Corregir»;
  stop
else (si)
  :HistoricoAsync(empleado, periodo);
  :dibuja el mes con «Corregir» por marca\ny «Insertar» por dia sin salida;
endif
|Administrador de RRHH|
:elige la marca o el dia, escribe la hora local\n—no un instante— y el motivo en texto libre;
|CLS-041 PaginaFichajes\n+ CLS-005 CorreccionPageModel|
if (el motivo esta vacio?) then (si)
  :no envia: el motivo forma parte del tipo\nCorreccionDeFichaje y no es anulable;
  |Administrador de RRHH|
  :el campo se senala y escribe el motivo;
else (no)
  :OnPostCorregirAsync(empleado, correccion);
endif
|ServicioDeFichajes\nCLS-011 / INT-002|
:revalida el nivel y abre la unidad de trabajo;
:lee el valor anterior de la marca\ny compone el instante con fecha + hora\ncontra Europe/Madrid (CLS-014);
if (la marca existe?) then (si)
  :sustituye la marca con Origen = CorreccionRrhh;
else (no)
  :inserta la marca que faltaba;
endif
:RegistrarCorreccionDeFichajeAsync(\nactor, instante, valorAnterior, motivo);
note right
  Dos escrituras, una transaccion: la marca y su
  rastro se confirman juntas o no se confirman
  (SS-R-08, ADR-004). Ninguna otra pantalla ofrece
  «Corregir»: esta es la unica ruta de escritura
  sobre el fichaje de otra persona.
end note
:confirma la transaccion;
|CLS-041 PaginaFichajes\n+ CLS-005 CorreccionPageModel|
:redirige al mes del empleado;
:el dia pasa a «Corregido»,\nderivado de Origen y no de una columna;
|Administrador de RRHH|
:ve el dia corregido con su autor y su hora;
stop
@enduml
```

**La decisión de interfaz que fija la forma del rastro.** RRHH escribe **una hora local**, no un instante, y el motivo en un campo de la fila que corrige. La hora se compone contra `Europe/Madrid` en un solo punto del servicio, y el motivo es parte del tipo `CorreccionDeFichaje` —no una comprobación que alguien pueda olvidar—. El botón de guardar no se habilita sin motivo: la petición no llega a enviarse, en vez de llegar y ser rechazada.

**UC-004 y UC-008 — consultar y exportar.** Los dos flujos que el empleado y RRHH ejecutan sobre las mismas marcas con dos vistas distintas, y la guarda que impide que uno vea lo del otro.

```plantuml
@startuml
title Flujos de interaccion de UC-004 y UC-008 - consultar el historico y exportar el mes natural en CSV (FR-001, FR-002, SS-R-07, SS-P-04, SS-F-02)

skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6
skinparam swimlaneWidth 225

|Empleado|
start
:abre «Fichajes»;
|#EAF3F8|CLS-041 PaginaFichajes\n+ CLS-001 FichajePageModel|
:OnGetAsync();
:CLS-007 GuardaDeNivel.ExigirAsync(Empleado);
:MesEnCursoAsync(empleado);
|CLS-041 PaginaFichajes\n+ CLS-001 FichajePageModel|
:renderiza TablaHistorico con el mes en curso\ny el estado DERIVADO de cada dia\n(Completo, EnProgreso, Corregido);
:no dibuja el control «Corregir»\nni el selector de empleado;
|Empleado|
:consulta sus marcas del mes;
note right
  El historico propio del empleado es del mes en
  curso (FR-001). El empleado no ve meses
  anteriores ni los fichajes de nadie.
end note
stop

|Administrador de RRHH|
start
:abre «Fichajes» con el empleado que necesita\n—o abre «Informe» para el mes completo—;
|#EAF3F8|CLS-041 y CLS-045\n+ CLS-005 y CLS-006|
:CLS-007 GuardaDeNivel.ExigirAsync(RRHH);
if (el nivel es RRHH?) then (no)
  :devuelve la vista del empleado;\nninguna de las dos paginas se dibuja;
  stop
else (si)
  :dibuja el selector de empleado y de periodo;
endif
|Administrador de RRHH|
:pide el informe de un mes natural;
|CLS-045 PaginaInforme\n+ CLS-006 InformePageModel|
:CalculadoraDePeriodo.MesDeHoy / VentanaEnMadrid;\nlos bordes son 00:00:00 y 23:59:59.999999\nen Europe/Madrid (SS-R-07);
|ServicioDeFichajes\nCLS-011 / INT-002|
:ExportarMesAsync(periodo) devuelve un Stream\nen RFC 4180, sin materializar el mes en memoria;
note right
  Las marcas se escriben en hora local de
  Europe/Madrid (FR-002) y el umbral de esta ruta
  no esta declarado: se registra como observacion
  (SS-P-04). No se promete latencia.
end note
|CLS-045 PaginaInforme\n+ CLS-006 InformePageModel|
if (el mes tiene marcas?) then (no)
  :devuelve el CSV SOLO con cabecera,\nno un error ni un fichero ausente;
else (si)
  :devuelve el CSV con las filas del mes;
endif
|Administrador de RRHH|
:descarga el fichero;
stop
@enduml
```

**Los dos estados vacíos del informe y por qué no son un error.** Un mes sin marcas devuelve el CSV con cabecera y sin filas: es un resultado legítimo —el portal arranca vacío (`CON-018`) y el primer mes puede no tener nada— y no un fallo que el actor deba interpretar. Un error de red sí lo es, y se dibuja con su propio texto. Confundir los dos estados hace que RRHH crea que el informe falló cuando el mes estaba vacío.

**La distinción que la tabla de histórico tiene que sostener.** El estado de cada día se **deriva** de las marcas y no se guarda: un día completo, uno en progreso y uno corregido se leen de si hay entrada, si hay salida y si alguna marca tiene `Origen = CorreccionRrhh`. Ninguna columna lo almacena, y por eso una corrección no puede dejar el estado desviado de las marcas que lo producen.

## Traceability
Las familias `ACL-NNN`, `CLS-NNN`, `INT-NNN` y `SEQ-NNN` las declara este documento. La contribución de la capa visual no declara identificadores: nombra sus clases de trabajo y su correspondencia con los casos de uso está fijada por pantalla y por storyboard en el Use-Case Model, no por identificador.

| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| ACL-001 | UC-001, UC-002 | Realiza | — |
| ACL-002 | UC-004, UC-008, UC-009 | Realiza | — |
| ACL-003 | UC-002 | Realiza | — |
| ACL-004 | UC-003, UC-010 | Realiza | — |
| ACL-005 | UC-005, UC-006, UC-007 | Realiza | — |
| ACL-006 | UC-008 | Realiza | — |
| ACL-007 | UC-001, UC-004, UC-008, UC-009 | Realiza | — |
| ACL-008 | UC-003, UC-010 | Realiza | — |
| ACL-009 | UC-002, UC-005, UC-006, UC-007 | Realiza | — |
| ACL-010 | UC-005, UC-006, UC-007, UC-009, UC-010 | Realiza | — |
| ACL-011 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010 | Realiza | — |
| ACL-012 | FR-001, FR-011, CON-021 | Deriva | — |
| ACL-013 | FR-001 | Deriva | — |
| ACL-014 | FR-002 | Deriva | — |
| ACL-015 | FR-011, CON-022 | Deriva | — |
| ACL-016 | FR-004, FR-005, FR-007, FR-008 | Deriva | — |
| ACL-017 | FR-004, CON-019 | Deriva | — |
| ACL-018 | FR-009, CON-019 | Deriva | — |
| ACL-019 | FR-009, CON-012 | Deriva | — |
| ACL-020 | FR-010, CON-012 | Deriva | — |
| ACL-021 | NFR-003 | Deriva | — |
| ACL-022 | NFR-003, FR-003 | Deriva | — |
| ACL-023 | CON-006, CON-012, CON-013 | Deriva | — |
| SEQ-001 | UC-001 | Realiza | — |
| SEQ-002 | UC-003, UC-010 | Realiza | — |
| SEQ-003 | UC-009 | Realiza | — |
| SEQ-004 | UC-005, UC-006, UC-007 | Realiza | — |
| SEQ-005 | UC-004, UC-008 | Realiza | — |
| CLS-001 | ACL-001, ACL-002 | Deriva | — |
| CLS-002 | ACL-003 | Deriva | — |
| CLS-003 | ACL-004 | Deriva | — |
| CLS-004 | ACL-005 | Deriva | — |
| CLS-005 | ACL-002 | Deriva | — |
| CLS-006 | ACL-006 | Deriva | — |
| CLS-007 | ACL-011 | Deriva | — |
| CLS-008 | ACL-001, ACL-015, FR-011 | Deriva | — |
| CLS-009 | ACL-011 | Deriva | — |
| CLS-010 | ACL-011 | Deriva | — |
| CLS-011 | ACL-007 | Deriva | — |
| CLS-012 | ACL-007 | Deriva | — |
| CLS-013 | ACL-013 | Deriva | — |
| CLS-014 | ACL-014 | Deriva | — |
| CLS-015 | ACL-002, ACL-006 | Deriva | — |
| CLS-016 | ACL-008 | Deriva | — |
| CLS-017 | ACL-018, ACL-019 | Deriva | — |
| CLS-018 | ACL-023 | Deriva | — |
| CLS-019 | ACL-023 | Deriva | — |
| CLS-020 | ACL-023 | Deriva | — |
| CLS-021 | ACL-019 | Deriva | — |
| CLS-022 | ACL-009 | Deriva | — |
| CLS-023 | ACL-009 | Deriva | — |
| CLS-024 | ACL-017 | Deriva | — |
| CLS-025 | ACL-016 | Deriva | — |
| CLS-026 | ACL-016 | Deriva | — |
| CLS-027 | ACL-010 | Deriva | — |
| CLS-028 | ACL-021 | Deriva | — |
| CLS-029 | ACL-022 | Deriva | — |
| CLS-030 | ACL-012, ACL-016, ACL-020, ACL-021, ACL-022 | Deriva | — |
| CLS-031 | ACL-021, ACL-022 | Deriva | — |
| CLS-032 | ACL-012 | Deriva | — |
| CLS-033 | ACL-016 | Deriva | — |
| CLS-034 | ACL-020 | Deriva | — |
| CLS-035 | ACL-021, ACL-022 | Deriva | — |
| CLS-036 | ACL-012 | Deriva | — |
| CLS-037 | ACL-016 | Deriva | — |
| CLS-038 | ACL-020 | Deriva | — |
| CLS-039 | ACL-021, ACL-022 | Deriva | — |
| CLS-040 | ACL-001 | Deriva | — |
| CLS-041 | ACL-002 | Deriva | — |
| CLS-042 | ACL-003 | Deriva | — |
| CLS-043 | ACL-004 | Deriva | — |
| CLS-044 | ACL-005 | Deriva | — |
| CLS-045 | ACL-006 | Deriva | — |
| CLS-046 | ACL-012 | Deriva | — |
| CLS-047 | ACL-020 | Deriva | — |
| INT-001 | COMP-002, UC-001 | Realiza | — |
| INT-002 | COMP-004, UC-001, UC-004, UC-009 | Realiza | — |
| INT-003 | COMP-005, UC-002, UC-005 | Realiza | — |
| INT-004 | COMP-003, UC-003, UC-010 | Realiza | — |
| INT-005 | COMP-006, NFR-003 | Deriva | — |
| INT-006 | CON-003, NFR-003 | Deriva | — |
| INT-007 | FR-001, FR-011 | Deriva | — |
| INT-008 | FR-004, FR-005, FR-007 | Deriva | — |
| INT-009 | FR-010, CON-012 | Deriva | — |
| INT-010 | NFR-003 | Deriva | — |
| INT-011 | CON-006, CON-012, CON-013 | Deriva | — |

**Lo que la tabla no declara, y por qué.** Ninguna clase de análisis lleva fila hacia otra clase: las asociaciones, composiciones y dependencias entre ellas están en los diagramas de «Domain Model» y en los de «Design Packages and Classes», que es donde se leen. Las realizaciones no llevan fila hacia las clases que colaboran en ellas: esa colaboración está en cada diagrama de secuencia. Los tipos de valor no llevan identificador propio porque no son elementos del modelo con vida independiente: son la forma del valor que una operación devuelve o que un subsistema compone por dentro.

**`DiaPresentable` es el caso que `ADR-008` añade a esa lista.** No lleva identificador de familia porque no es un elemento con vida propia: es la forma del valor de retorno de tres operaciones de `INT-002`, y su razón de existir es que la firma de esas tres operaciones no nombre ningún tipo de dominio. Se declara en `Portal.Contracts` y sus tres miembros de presentación —el botón, su texto y su clase— son lo que la vista pinta sin calcular. `DiaDeFichaje` sigue sin identificador por la razón contraria: es el intermedio privado de `COMP-004` y no aparece en ninguna firma de contrato.

**Cada `CLS-NNN` deriva de la `ACL-NNN` que detalla, y esa es la comprobación que importa.** Las veintitrés clases de análisis tienen correspondencia y ninguna desaparece entre modelos. Una `CLS-NNN` que se quedara sin `ACL` de origen sería una clase que nadie pidió; una `ACL` sin `CLS` obligaría al Implementer a inventar la estructura, que es el defecto que este documento existe para impedir.

**Ninguna fila de esta tabla declara una frontera nueva.** Las seis `COMP-NNN` que aparecen en las filas de `INT-001` a `INT-004` son del Software Architecture Document y se citan tal cual; los ocho módulos y sus dependencias son los de su vista de implementación. Este documento detalla esos elementos con firmas y no los renumera ni los redefine.
