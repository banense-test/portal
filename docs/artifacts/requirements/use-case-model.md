## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — pendiente de la convocatoria de fin de iteración de Elaboration |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Use-Case Diagram
```plantuml
@startuml PortalVisionSystemBoundary
title Portal del Empleado — límite del sistema: actores y casos de uso
left to right direction
skinparam packageStyle rectangle

actor "Empleado\n(STK-004 — 200 personas, 3 oficinas)" as EMP
actor "Personal de RRHH\n(STK-001 — miembros del grupo HR de AD, CON-026)" as RRH
RRH --|> EMP

actor "Keycloak\n<<sistema externo>>" as KC #LightYellow
actor "Active Directory (LDAP)\n<<sistema externo>>" as ADS #LightYellow

rectangle "Portal del Empleado\n(aplicación web interna — solo red corporativa, CON-024)" {
  usecase "UC-001 Fichar entrada o salida\n(FR-001, FR-013)" as UC001
  usecase "UC-002 Consultar histórico\nmensual de fichajes (FR-002)" as UC002
  usecase "UC-003 Consultar fichajes\nde todos los empleados (FR-003)" as UC003
  usecase "UC-004 Exportar informe\nmensual CSV (FR-004)" as UC004
  usecase "UC-005 Corregir o insertar\nun fichaje (FR-005)" as UC005
  usecase "UC-006 Leer noticias\nde RRHH (FR-006)" as UC006
  usecase "UC-007 Publicar noticia (FR-007)" as UC007
  usecase "UC-008 Editar noticia\npublicada (FR-008)" as UC008
  usecase "UC-009 Despublicar noticia (FR-009)" as UC009
  usecase "UC-010 Destacar noticia\n(FR-010; invariante CON-009)" as UC010
  usecase "UC-011 Buscar empleados\nen el directorio (FR-011)" as UC011
  usecase "UC-012 Asignar categoría\ndel trabajador (FR-012)" as UC012
}

EMP --> UC001
EMP --> UC002
EMP --> UC006
EMP --> UC011

RRH --> UC003
RRH --> UC004
RRH --> UC005
RRH --> UC007
RRH --> UC008
RRH --> UC009
RRH --> UC010
RRH --> UC012

KC .. UC001 : valida el token OIDC
ADS .. UC011 : seis atributos de solo lectura
ADS .. UC004 : sAMAccountName (CON-004)

note bottom of KC
  La autenticación (CON-020, CON-021) es un mecanismo transversal,
  NO un CU: se especifica en la Especificación Complementaria
  con <<include>> desde cada CU dependiente.
end note

note as N_out
  Fuera del sistema (exclusiones verbatim del Scope Statement):
  autoservicio de correcciones de fichajes; vacaciones y bajas;
  archivo histórico de noticias; comentarios y reacciones;
  edición o copia local de campos de AD; multizona; app móvil;
  notificaciones push; integración con nóminas; fichaje biométrico;
  offline más allá del reintento del fichaje.
end note
@enduml
```

Doce casos de uso dentro del límite, cuatro actores (dos humanos con especialización CON-026, dos sistemas externos participantes). Ningún UC ni actor añadido en esta iteración: los doce cubren FR-001..FR-013 y el grafo lo imprime (37 aristas Business, los doce `Refines` limpios). Los flujos detallados viven en Use-Case Specifications: UC-004, UC-005 y UC-011 llevan su diagrama de actividad; UC-001 y UC-008/UC-010 sus diagramas de secuencia.
## Actors
| Actor | Tipo | Descripción y autorización | Casos de uso |
|---|---|---|---|
| Empleado (STK-004) | Humano, primario | Cualquiera de las 200 personas de las 3 oficinas. Acceso de lectura al directorio y a las noticias más sus propios fichajes (CON-026) | UC-001, UC-002, UC-006, UC-011 |
| Personal de RRHH (STK-001) | Humano, primario; especializa Empleado | Miembros del grupo HR de Active Directory (CON-026): añade operaciones de gestión — todos los CU de gestión exigen la pertenencia al grupo. Las escrituras que se auditan son exactamente las que enumera NFR-003: publicar, editar y despublicar noticias, cambiar la categoría del trabajador (autor + marca de tiempo) y corregir/insertar fichaje (quién, cuándo, valor anterior y motivo); destacar o quitar el destacado NO se audita (decisión del stakeholder, revisión LCO). Hereda los CU del Empleado (también fichan) | UC-003, UC-004, UC-005, UC-007, UC-008, UC-009, UC-010, UC-012 |
| Keycloak | Sistema externo, participante | Proveedor de identidad OIDC que federa Active Directory; YA FUNCIONA y queda fuera del proyecto: el portal solo valida el token y lee roles de sus claims (CON-020, CON-021). Participa en la autenticación incluida desde cada CU — no tiene CU propio | (participa en la autenticación de todos los CU) |
| Active Directory vía LDAP | Sistema externo, participante | Origen de lectura de los seis campos del directorio (CON-012) y del sAMAccountName que el portal escribe como EmployeeId en la exportación (CON-004); solo lectura, sin escritura del portal (CON-001) | (participa en UC-011, UC-004 y en toda sesión) |

Sin actores de tiempo (no hay procesos planificados ni informes programados en el alcance declarado), sin dispositivos y sin actor administrativo de auditoría (la auditoría se lee directamente de la base de datos, sin pantalla — NFR-003). El modelo de autorización completo es el de CON-026: grupo HR de AD frente al resto; no hay matriz de roles.
## Use-Case Survey
Doce CU de sistema, derivados uno a uno de los requisitos declarados del Work Order (sin derivación BUC: Business Modeling inactivo, veredicto §4 del Development Case). Todos pasan la prueba ATM (actor primario, disparador y resultado observable). Identificador en el diagrama y trazabilidad al FR declarado en la sección Traceability. Prioridad MoSCoW: los 12 CU realizan requisitos declarados obligatorios del proyecto; ninguno se demota.

**La columna Volatilidad de esta encuesta es la fuente única de volatilidad cuadro por cuadro: es el insumo de la descomposición del arquitecto (corrige Use-Case Model#F1). Se elige por exposición al cambio del proceso — reglas de negocio aún no fijadas o frágiles de cara al stakeholder — no por la estabilidad del mecanismo que las implementa. Los cuatro High son el eje de cambio declarado del sistema: UC-001 (el flujo offline del fichaje, objeto de R003, único comportamiento distribuido del sistema: FR-013, CON-015), UC-004 y UC-005 (el bloque de reglas CON-004, CON-005, CON-006 y CON-008 — formatos, EmployeeId, días incompletos, régimen de correcciones), UC-011 (el acoplamiento a AD — CON-012, R001). Un Medium denota una invariante global o un comportamiento cuyo detalle puede seguir refinándose en Elaboration (CON-009 en UC-007/008/009/010); un Low, comportamiento de lectura sin regla pendiente.**

| CU | Nombre | Actor primario | Prioridad | Volatilidad | Fuente | Resultado observable |
|---|---|---|---|---|---|---|
| UC-001 | Fichar entrada o salida | Empleado | Must | High | FR-001, FR-013 | El fichaje queda registrado con la hora exacta de la pulsación y confirmado al empleado (AC-001) |
| UC-002 | Consultar histórico mensual de fichajes | Empleado | Must | Low | FR-002 | El empleado ve su mes en curso de fichajes |
| UC-003 | Consultar fichajes de todos los empleados | Personal de RRHH | Must | Low | FR-003 | RRHH ve los fichajes de todo el plantel |
| UC-004 | Exportar informe mensual CSV | Personal de RRHH | Must | High | FR-004 | CSV mensual con columnas y formatos exactos de CON-006, EmployeeId = sAMAccountName (CON-004); los días incompletos se exportan con ClockOut y HoursWorked vacíos (CON-005) |
| UC-005 | Corregir o insertar un fichaje | Personal de RRHH | Must | High | FR-005 | El fichaje corregido o insertado conserva el original y guarda quién, cuándo, valor anterior y motivo (CON-008) |
| UC-006 | Leer noticias de RRHH | Empleado | Must | Low | FR-006 | Listado por fecha, filtro por categoría, banner de la destacada; solo lectura |
| UC-007 | Publicar noticia | Personal de RRHH | Must | Medium | FR-007 | Noticia publicada con título, cuerpo, fecha y categoría; autor y marca de tiempo en auditoría (NFR-003) |
| UC-008 | Editar noticia publicada | Personal de RRHH | Must | Medium | FR-008 | La errata se corrige sin republicar; edición auditada igual que la publicación (NFR-003) |
| UC-009 | Despublicar noticia | Personal de RRHH | Must | Medium | FR-009 | La noticia se oculta y nunca se borra; sostiene la invariante global CON-009 al despublicar la destacada; el rastro de auditoría queda intacto |
| UC-010 | Destacar noticia | Personal de RRHH | Must | Medium | FR-010 | Invariante de una sola destacada (CON-009); destacado manual, nunca automático; su auditoría NO se exige (decisión del stakeholder en NFR-003) |
| UC-011 | Buscar empleados en el directorio | Empleado | Must | High | FR-011 | Búsqueda por nombre, departamento u oficina; siete campos, seis de AD en solo lectura; bajo 10 s (AC-003) |
| UC-012 | Asignar categoría del trabajador | Personal de RRHH | Must | Low | FR-012 | Categoría asignada (o vacía) desde el directorio; cuatro valores cerrados (CON-010); asignación auditada |

Delimitación del alcance aplicada:

- **FR-013 no abre CU:** el reintento del fichaje con la red caída es un flujo alternativo del mismo CU declarado que realiza FR-001 — se modela en UC-001 (diagrama de actividad y flujo A1), no como CU de «sincronización» (regla de mecanismos transversales).
- **La autenticación y la auditoría no son CU:** mecanismos transversales especificados en la Especificación Complementaria con `<<include>>` desde cada CU dependiente (Veredicto del desarrollo, alcance declarado).
- **La auditoría del destacado no se exige:** la lista cerrada del stakeholder en NFR-003 (decisión registrada en la revisión LCO). Destacar sigue en alcance como función (FR-010, CON-009).
- Un día con fichaje de entrada sin salida no se bloquea en UC-001: se exporta con ClockOut y HoursWorked vacíos (CON-005) y se resuelve por RRHH en UC-005 (FR-005) — corrección auditada.
- Ninguna area funcional no declarada se modela: las exclusiones verbatim del Scope Statement están publicadas en el Vision («Not in scope»).
## Use-Case Specifications
Estado del detalle (objetivo de Elaboration ~80% alcanzado): quedan especificados aquí los doce CU del modelo. Los cinco con regla de negocio exigente o mecanismo distribuido llegaron detallados en Inception — los cuatro de Volatilidad High de la encuesta (UC-001, UC-004, UC-005, UC-011) y UC-009 por la invariante global CON-009. Los siete restantes llegan detallados en Elaboration: UC-010 y UC-008 (invariante CON-009), UC-012 (la única escritura del portal sobre una persona, CON-012), UC-007 (ciclo de noticias con auditoría), UC-006, UC-002 y UC-003 (lectura). Cada especificación lleva su flujo principal (3-9 pasos), sus flujos alternativos y su anotación de volatilidad tomada de la columna única de la encuesta; UC-004, UC-005, UC-011 y UC-009 remiten a los diagramas de actividad y secuencia ya publicados en las especificaciones de Inception (la sección Use-Case Diagram del modelo los imprime).

### UC-008 Editar noticia publicada

**UC-008 | Source: FR-008** — [Volatilidad: Medium — la de la columna de la encuesta, fuente única de este artefacto: comportamiento de escritura de RRHH cuyo detalle puede seguir refinándose (relación con la destacada vigente, CON-009)]

- **Descripción:** RRHH edita una noticia después de publicarla — una errata no obliga a republicar. La edición se audita exactamente igual que la publicación original, para que el rastro no registre únicamente la versión final.
- **Actor primario:** Personal de RRHH (STK-001).
- **Disparador:** se detecta un error en el contenido publicado (errata, dato equivocado) o cambia el contenido vigente del comunicado.
- **Precondiciones:** sesión del grupo HR de AD (CON-026); la noticia está publicada (FR-008 cubre la edición de la publicada).
- **Postcondiciones:** la versión corregida queda publicada en su lugar — sin nueva entrada ni republicación; la auditoría registra la edición: quién y cuándo (FR-008, NFR-003); la destacada vigente queda coherente con la invariante CON-009.

**Flujo principal:**

1. El personal de RRHH abre la gestión de noticias (inclusión de autorización, CON-026).
2. El sistema lista las noticias con su estado.
3. RRHH localiza y selecciona la noticia publicada a editar (FR-008).
4. RRHH corrige los campos — título, cuerpo, fecha y categoría entre los valores declarados (General, RRHH, IT, Eventos, FR-006).
5. El sistema aplica los cambios sobre la noticia ya publicada: los empleados ven la versión corregida en el listado (UC-006) — sin nueva publicación.
6. El sistema audita la edición exactamente igual que la publicación: quién y cuándo (FR-008, NFR-003).
7. RRHH ve la versión corregida; el diagrama de actividad de esta especificación realiza el flujo.

**Flujos alternativos:**

- **A1 — La edición cambia el destacado (FR-010, CON-009):** desde la propia edición RRHH puede marcar la noticia como destacada o quitarle el destacado. Si la marca, el sistema desmarca la anterior — como máximo una destacada (CON-009); si deja ninguna, el banner desaparece. El marcado no genera rastro de auditoría — lista cerrada de NFR-003, decisión del stakeholder.
- **A2 — La noticia editada es la destacada y lo sigue siendo:** la edición no altera el destacado; el banner (UC-006) muestra el contenido corregido — la invariante CON-009 no se mueve porque la destacada sigue siendo la misma.

```plantuml
@startuml UC008_Actividad
title UC-008 - Editar noticia publicada (FR-008)
|Personal de RRHH|
start
:Abre la gestión de noticias con sesión del grupo HR (CON-026);
:Localiza la noticia publicada a editar (FR-008);
:Corrige título, cuerpo, fecha o categoría;\nla edición no obliga a republicar (FR-008);
if (¿Se marca como destacada en la edición?) then (sí)
  |Portal|
  :Desmarca la destacada anterior\n— invariante: como máximo una (CON-009);
  note right
    El marcado no se audita: decisión
    del stakeholder sobre NPR-003
  end note
else (no)
  :La destacada vigente no cambia;
endif
:Aplica los cambios conservando el rastro:
la edición se audita exactamente igual que la publicación
— quién y cuándo (FR-008, NFR-003);
:Los empleados ven la versión corregida en el listado (UC-006);
stop
@enduml
```

## Traceability

| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| UC-001 | FR-001, FR-013 | Refines | — |
| UC-002 | FR-002 | Refines | — |
| UC-003 | FR-003 | Refines | — |
| UC-004 | FR-004 | Refines | — |
| UC-005 | FR-005 | Refines | — |
| UC-006 | FR-006 | Refines | — |
| UC-007 | FR-007 | Refines | — |
| UC-008 | FR-008 | Refines | — |
| UC-009 | FR-009 | Refines | — |
| UC-010 | FR-010 | Refines | — |
| UC-011 | FR-011 | Refines | — |
| UC-012 | FR-012 | Refines | — |