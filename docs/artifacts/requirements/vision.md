## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 4 (Ciclo 1) |
| Estado | Borrador — pendiente de la cuarta convocatoria del hito LCO |
| Hito objetivo | Lifecycle Objectives (LCO) |
## Problem Statement

Los procesos internos de fichaje, comunicación y consultas de personal de Cuba Corp (200 empleados, 3 oficinas) se ejecutan hoy con herramientas no diseñadas para ello: hojas de Excel compartidas para los fichajes, correos masivos para las noticias de RRHH y un PDF desactualizado de teléfonos como directorio.

Causa raíz: no existe una única aplicación interna que centralice los tres procesos; cada uno está resuelto con su propio artefacto manual, lo que produce (según lo declarado por el stakeholder): pérdida y corrección manual de fichajes sin rastro auditable, noticias que no llegan de forma uniforme a todo el plantel y datos de contacto desactualizados en el PDF.

Afectados: la Dirección de RRHH (STK-001), que dedica tiempo de gestión manual a cada proceso; los empleados (STK-004), que fichan en hojas de Excel sin confirmación, reciben noticias por correo y no encuentran datos de contacto fiables; Infraestructura (STK-003), que hereda el mantenimiento indirecto de dichos artefactos.

Criterio de éxito declarado: reducir 50% el tiempo de gestión de RRHH (BG-001), eliminar el 100% del Excel para fichajes nuevos (BG-002) y alcanzar 80% de adopción de empleados en 3 meses (BG-003).

La medición de la línea base del tiempo de gestión manual de RRHH (insumo de BG-001) se hace fuera de este proyecto, una vez entregado, como verificación retrospectiva — decisión del stakeholder registrada en la revisión de Inception It-2. BG-001 sigue siendo un objetivo declarado del proyecto.

## Product Position Statement

| Para… | RRHH y todos los empleados de Cuba Corp |
|---|---|
| Quién necesita… | Fichar entradas/salidas y su histórico, leer noticias internas y encontrar datos de contacto de compañeros — en un único canal |
| El Portal del Empleado es… | Una aplicación web interna (solo red corporativa, CON-024) que unifica los tres procesos en una sola aplicación accesible desde el navegador corporativo |
| A diferencia de… | Las hojas de Excel compartidas, los correos masivos y el PDF de teléfonos |
| Nuestro producto… | Registra el fichaje con su hora exacta y auditable, publica noticias con banner destacado y ofrece un directorio con datos corporativos de AD siempre actuales, asignando a RRHH su única escritura de persona: la categoría del trabajador |

## Stakeholder Summary

```plantuml
@startuml PortalVisionStakeholders
title Interesados y su relación con el portal
left to right direction
class "STK-001\nLaura Gómez" as STK001
class "STK-002\nMiguel Torres" as STK002
class "STK-003\nInfraestructura" as STK003
class "STK-004\nEmpleados" as STK004
class "Portal del Empleado" as P
STK001 <.. P : RRHH opera noticias, correcciones,\ncategorías y exportaciones (influencia alta)
STK002 ..> P : resuelve dudas de ingeniería a los\nroles técnicos (no construye el sistema)
STK003 <.. P : opera AD y Keycloak; acepta operar el\nportal como app .NET sobre Windows Server;\ninterés bajo en las funcionalidades
STK004 ..> P : ficha, lee noticias y consulta el\ndirectorio (200 personas, 3 oficinas)
@enduml
```

| Interesado | Necesidad declarada | Influencia |
|---|---|---|
| STK-001 Laura Gómez, Directora de RRHH | Patrocina el proyecto; representa a RRHH como usuario de gestión: noticias, correcciones de fichaje, categorías, exportaciones | High |
| STK-002 Miguel Torres, Ingeniero de Software | No construye el sistema; resuelve dudas de ingeniería a los roles técnicos | High |
| STK-003 Equipo de Infraestructura | Opera Active Directory y Keycloak; aceptó operar el portal como app .NET sobre el parque de Windows Server interno, sin modificar AD ni asumir una plataforma de tipo nuevo; interés bajo en las funcionalidades del portal | High |
| STK-004 Empleados de Cuba Corp | 200 personas en 3 oficinas; fichan, leen noticias y consultan el directorio | Medium |

Stakeholders negativos cubiertos por las exclusiones del alcance (los procesos excluidos no cambian): los sistemas de nóminas no reciben integración; ningún empleado obtiene autoservicio de correcciones (el empleado que olvidó fichar la salida se lo pide a RRHH, FR-005).

```plantuml
@startuml PortalVisionSystemBoundary
title Portal del Empleado — límite del sistema: actores y casos de uso candidatos (Inception)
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

## Product Overview

Aplicación web interna para Cuba Corp (200 empleados, 3 oficinas): fichaje de entradas/salidas e histórico mensual por empleado; consulta y exportación mensual CSV de fichajes por RRHH, con correcciones/insertos exclusivos de RRHH y auditados; publicación, edición, despublicación y destacado de noticias internas con banner; directorio de empleados buscable con asignación de categoría por RRHH.

El portal posee exactamente una escritura sobre cada familia de datos: fichajes (con correcciones auditadas de RRHH), noticias, y la categoría del trabajador (CON-012). Los seis campos del directorio viven en AD y son de solo lectura (CON-012, CON-013). El arranque es sin migración de datos (CON-029).

### Not in scope

Exclusiones declaradas por el stakeholder, verbatim del Scope Statement:

- Pantalla de autoservicio de correcciones de fichajes para empleados (se pide a RRHH)
- Gestión de vacaciones y bajas (el portal registra fichajes, no ausencias)
- Archivo histórico de noticias (listado de más nueva a más antigua + filtro de categoría)
- Comentarios y reacciones en noticias
- Edición o copia local de los campos del empleado que viven en AD
- Soporte multizona (todas las oficinas en Europe/Madrid)
- App móvil nativa (solo web responsive)
- Notificaciones push
- Integración con el sistema de nóminas
- Fichaje biométrico (la autenticación es usuario/contraseña de AD)
- Modo offline más allá del reintento del fichaje (ni PWA, ni service worker, ni app instalable, ni caché de cliente del directorio o de las noticias)

## Features

| # | Función | Trazabilidad | Casos de uso que la realizan | Criterio de éxito observable |
|---|---|---|---|---|
| F-01 | Fichar entrada y salida: la pantalla muestra el botón correspondiente al estado actual y registra la hora exacta | FR-001; STK-004 | UC-001 | AC-001 (fichar sin ayuda de RRHH ni del equipo) y AC-004 (80% completa un fichaje sin formación); sirve a BG-002 |
| F-02 | Reintento del fichaje con la red caída: la pulsación se guarda en localStorage y reintenta su POST hasta 5 min; servidor acepta la marca de tiempo del cliente y rechaza duplicados por idempotencia | FR-013; STK-004 | UC-001 (flujo A1) | AC-005 (el fichaje con red caída hasta 5 min no se pierde, hora exacta de la pulsación, sin duplicados) |
| F-03 | Histórico mensual de fichajes del empleado | FR-002; STK-004 | UC-002 | El empleado consulta su mes en curso sin ayuda (evaluado con la adopción, BG-003) |
| F-04 | Gestión de fichajes de RRHH: consulta de todos los empleados, exportación CSV mensual en columnas fijas, corrección/inserto auditado exclusivo de RRHH (valor anterior + motivo, original conservado) | FR-003, FR-004, FR-005; STK-001 | UC-003, UC-004, UC-005 | Formato de exportación conforme a CON-006; régimen de correcciones conforme a CON-008; sirve a BG-001 y BG-002 |
| F-05 | Lectura de noticias: listado por fecha, filtro de categoría (General, RRHH, IT, Eventos), banner de la destacada | FR-006; STK-004 | UC-006 | Las noticias reemplazan al correo masivo (BG-001); solo lectura |
| F-06 | Ciclo de vida de noticias por RRHH: publicar, editar (auditado como la publicación), despublicar (nunca borrar), destacar manualmente con invariante de una sola destacada | FR-007, FR-008, FR-009, FR-010; STK-001 | UC-007, UC-008, UC-009, UC-010 | AC-002 (publicar sin asistencia técnica); auditoría completa conforme a NFR-003; invariante CON-009 verificable en todos los caminos |
| F-07 | Directorio corporativo: búsqueda por nombre, departamento u oficina; siete campos por entrada, de los cuales seis son de solo lectura vía LDAP | FR-011; STK-004 | UC-011 | AC-003 (encontrar teléfono o email en menos de 10 segundos) |
| F-08 | Asignación de categoría del trabajador por RRHH desde el directorio; lista cerrada de cuatro valores (Full-time, Part-time, Contractor, Intern) o vacía | FR-012; STK-001 | UC-012 | Asignación auditable (NFR-003); única escritura del portal sobre una persona (CON-012) |

La volatilidad se declara por caso de uso en la columna única del Use-Case Model — la fuente única del proyecto y el insumo de la descomposición del arquitecto; esta tabla no publica valores propios y remite a cada UC.

Funciones fuera de alcance (todas con CR si se pidieran): las once exclusiones de «Not in scope»; las pantallas de consulta de auditoría (fuera de alcance según NFR-003) y la pantalla de creación o renombrado de categorías (CON-010).

## Assumptions and Dependencies

Medición de la línea base de BG-001 (decisión del stakeholder, Inception It-2): las mediciones se hacen fuera de este proyecto, una vez entregado, como verificación retrospectiva. BG-001 sigue siendo un objetivo declarado del proyecto.

Supuestos provisionales:

- El inventario de necesidades de los actores se considera completo con los cuatro stakeholders declarados; no hay disparadores por tiempo ni dispositivos declarados en el alcance.

Dependencias externas (todas declaradas; ninguna es riesgo de este proyecto, CON-032):

- Keycloak ya está funcionando y mantiene aparte; cliente OIDC registrado y credenciales en poder del equipo (CON-020, CON-002, CON-021).
- Active Directory operado por Infraestructura sin cambios, con sus atributos tal como están (CON-001; el contenido es R001).
- Sustitutos de prueba del emisor OIDC y del directorio LDAP a cargo del equipo; validación contra los reales por Infraestructura con RRHH antes del cierre de Elaboration (CON-027).
- El diseño a medida `docs/inputs/employee-portal-design.html` ya llegó y manda sobre la capa visual (CON-030).
- Backup del PostgreSQL a cargo de la práctica existente de Infraestructura, ya confirmado con prueba de restauración (CON-031).

## Constraints

Restricciones declaradas, referenciadas por identificador (texto completo en el Work Order):

- **Operational:** CON-001 (AD sin modificaciones), CON-023 (gasto de IA medido, sin tope), CON-028 (operación posterior por Infraestructura), CON-031 (backup existente), CON-032 (aceptación de riesgos por la patrocinadora), CON-033 (prosa en español; identificadores no se traducen).
- **Technical:** CON-002 (cliente OIDC listo), CON-003 (.NET sobre Windows Server interno), CON-015 (fichajes en UTC, mostrados en Europe/Madrid), CON-016 (.NET 10), CON-017 (API REST), CON-018 (Razor Pages, sin SPA), CON-019 (PostgreSQL 18, parche flota), CON-020 (Keycloak existente, solo cliente), CON-022 (CI del proveedor SCM; nunca despliega), CON-024 (solo red corporativa), CON-025 (Chrome/Edge actuales), CON-027 (sustitutos), CON-029 (sin migración de datos), CON-030 (diseño a medida obligatorio).
- **Architectural:** CON-012 (casa única del dato del empleado), CON-021 (Keycloak dentro de la red).
- **Environmental:** CON-014 (zona única Europe/Madrid).
- **BusinessRule:** CON-004 (R001: sAMAccountName como EmployeeId), CON-005 (falta de salida: vacío y fila igualmente), CON-006 (columnas y formatos de la exportación), CON-007 (granularidad de fichajes, sin filas por días sin fichaje), CON-008 (régimen de correcciones), CON-009 (invariante de destacada), CON-010 (cuatro categorías cerradas), CON-011 (categoría en dos sitios, sin valor por defecto), CON-013 (solo datos corporativos), CON-026 (dos niveles de autorización por grupos de AD).

## Other Product Requirements

No funcionales (entradas de la Especificación Complementaria, ya cuantificados por el stakeholder):

- NFR-001 — Cargar página < 3 s en la red corporativa (medido como lo vive el empleado, incluido el script de la página de fichaje); responder el fichaje < 1 s. El tiempo de servidor es el objetivo de ingeniería, no el criterio.
- NFR-002 — Disponibilidad L–V de 7:00 a 19:00 (horario laboral ampliado), tolerancia a fallos dentro de la red corporativa; no se requiere 24/7.
- NFR-003 — Auditoría de publicaciones, ediciones, despublicaciones, cambios de categoría y correcciones/insertos de fichaje (quién, cuándo; en fichajes: valor anterior + motivo; autor + marca de tiempo en el resto); lectura directa de base de datos sin pantalla; sin régimen de cumplimiento externo ni retención exigida.

Cualidades de producto adicionales (accesibilidad, i18n, empaquetado): no declaradas — sin requisitos de este tipo en la entrada. La interfaz sigue el diseño a medida obligatorio (CON-030), que ya fija la capa visual completa.