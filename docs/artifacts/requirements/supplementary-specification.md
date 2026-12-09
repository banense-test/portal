## Document Control

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — pendiente de revisión de hito (LCO) |
| Hito objetivo | Lifecycle Objectives (LCO) |

## Functionality

Mecanismos transversales especificados aquí y realizados dentro de cada CU mediante `<<include>>` (nunca como CU — regla del Development Case). Ningún requisito de licenciamiento declarado.

```plantuml
@startuml PortalSuppSpecCrossCutting
title Mecanismos transversales de la Especificacion Complementaria y su inclusion desde cada CU dependiente
left to right direction
skinparam packageStyle rectangle

rectangle "Portal del Empleado" {
  usecase "UC-001 Fichar entrada o salida (FR-001)" as UC001
  usecase "UC-002 Historico mensual (FR-002)" as UC002
  usecase "UC-003 Consulta de fichajes (FR-003)" as UC003
  usecase "UC-004 Exportar CSV (FR-004)" as UC004
  usecase "UC-005 Corregir o insertar fichaje (FR-005)" as UC005
  usecase "UC-006 Leer noticias (FR-006)" as UC006
  usecase "UC-007 Publicar noticia (FR-007)" as UC007
  usecase "UC-008 Editar noticia (FR-008)" as UC008
  usecase "UC-009 Despublicar noticia (FR-009)" as UC009
  usecase "UC-010 Destacar noticia (FR-010)" as UC010
  usecase "UC-011 Directorio (FR-011)" as UC011
  usecase "UC-012 Asignar categoria (FR-012)" as UC012
}

usecase "Autenticacion OIDC\n(CON-020, CON-021)" as AUTH #LightYellow
usecase "Autorizacion por grupos de AD\n(CON-026)" as AUTHZ #LightYellow
usecase "Auditoria\n(NFR-003)" as AUD #LightYellow

UC001 ..> AUTH : <<include>>
UC002 ..> AUTH : <<include>>
UC003 ..> AUTH : <<include>>
UC004 ..> AUTH : <<include>>
UC005 ..> AUTH : <<include>>
UC006 ..> AUTH : <<include>>
UC007 ..> AUTH : <<include>>
UC008 ..> AUTH : <<include>>
UC009 ..> AUTH : <<include>>
UC010 ..> AUTH : <<include>>
UC011 ..> AUTH : <<include>>
UC012 ..> AUTH : <<include>>

UC003 ..> AUTHZ : <<include>>
UC004 ..> AUTHZ : <<include>>
UC005 ..> AUTHZ : <<include>>
UC007 ..> AUTHZ : <<include>>
UC008 ..> AUTHZ : <<include>>
UC009 ..> AUTHZ : <<include>>
UC010 ..> AUTHZ : <<include>>
UC012 ..> AUTHZ : <<include>>

UC005 ..> AUD : <<include>>
UC007 ..> AUD : <<include>>
UC008 ..> AUD : <<include>>
UC009 ..> AUD : <<include>>
UC010 ..> AUD : <<include>>
UC012 ..> AUD : <<include>>

note bottom of AUTH
  Incluido desde los 12 CU: todo CU exige sesion
  OIDC contra el Keycloak existente. Keycloak no forma
  parte del proyecto: registrar cliente, validar token,
  leer roles de los claims (CON-020).
end note

note as N_AUD
  La auditoria se escribe para cumplimiento y se lee
  directamente de la base de datos: sin pantalla de
  consulta en el portal y sin regimen externo de
  cumplimiento (NFR-003). El mecanismo de reintento
  del fichaje no es transversal: vive dentro de UC-001
  (FR-013, flujo alternativo A1).
end note
@enduml
```

- **Autenticación (seguridad):** portal como cliente OIDC del Keycloak existente, que federa Active Directory. El portal solo: registrar cliente, redirigir al login, validar el token y leer los roles de sus claims (CON-020). Keycloak corre dentro de la red corporativa y queda fuera del proyecto (CON-021). Cliente ya registrado con credenciales en poder del equipo (CON-002): la autenticación puede probarse desde el primer día.
- **Autorización (seguridad):** dos niveles por pertenencia a grupos de AD (CON-026): grupo HR gestiona noticias, categorías y fichajes de RRHH; el resto es Empleado (lectura de directorio y noticias, sus propios fichajes). No hay matriz de roles, ni pantalla de permisos, ni regla por categoría.
- **Auditoría (NFR-003):** trazabilidad obligatoria de quién publica, edita, despublica noticias y cambia la categoría de un trabajador (autor + marca de tiempo), y de cada corrección/inserto de fichaje de RRHH (quién, cuándo, valor anterior, motivo en texto libre — solo ahí valor anterior y motivo). Se escribe para cumplimiento y se lee directamente de la base de datos: sin pantalla de consulta en el portal (fuera de alcance). Sin régimen de cumplimiento externo ni periodo de retención exigido.
- **Integridad del fichaje (FR-013):** el servidor acepta la marca de tiempo que envía el cliente — la hora de la pulsación, no la de recepción — y rechaza duplicados por clave de idempotencia; una acción, una cola, una entidad, sin reconciliación ni resolución de conflictos. El reintento (localStorage + POST hasta 5 minutos) vive en UC-001; el directorio y las noticias necesitan red y muestran un mensaje de «sin conexión», sin copia local.
- **Integridad del rastro de noticias:** despublicar oculta y nunca borra (FR-009); la edición de una noticia se audita exactamente igual que la publicación original (FR-008, NFR-003).
- **Reglas de negocio fijadas:** las categorías de trabajador son una lista cerrada de cuatro valores, no configurables (CON-010); la categoría no manda en el acceso (CON-011); el EmployeeId de la exportación es el sAMAccountName (CON-004); sin filas por días sin fichaje (CON-007); ningún fichaje cruza la medianoche (CON-007); el original de un fichaje corregido no se sobrescribe ni se borra (CON-008).

## Usability

- **Diseño visual obligatorio:** el diseño a medida de `docs/inputs/employee-portal-design.html` tiene autoridad sobre la capa visual y estructural de la UI — el portal DEBE implementarlo tal cual (CON-030). No hay decisiones de UI que validar: el diseño llegó.
- **Navegadores:** Chrome y Edge actuales (CON-025); solo web responsive, sin app móvil nativa (Scope Statement).
- **Objetivos de uso sin asistencia** (de los criterios de aceptación, insumo del RS para detalle e informes de usabilidad): fichar sin ayuda (AC-001), publicar una noticia sin asistencia técnica (AC-002), encontrar teléfono o email en menos de 10 segundos (AC-003), 80% de empleados completando un fichaje sin formación previa (AC-004).
- Documentación de usuario: no declarada; el diseño a medida y la simplicidad del modelo (botón único de fichaje) son la guía de uso. Sin requisitos de i18n ni de accesibilidad declarados.

## Reliability

- **Disponibilidad (NFR-002):** horario laboral ampliado, lunes a viernes de 7:00 a 19:00, con tolerancia a fallos dentro de la red corporativa. No se requiere 24/7.
- **Reintento del fichaje (FR-013, AC-005):** un fichaje hecho con la red caída no se pierde — guardado en el navegador y reintentado hasta 5 minutos; pasados 5 minutos, el empleado lo comunica a RRHH (UC-005). Solo el fichaje opera sin red; directorio y noticias requieren conexión.
- **Continuidad de datos (CON-031):** la práctica de backup existente de Infraestructura cubre la instancia PostgreSQL de forma restaurable (confirmado con prueba de restauración); el diseño de backup, sus herramientas y la restauración NO forman parte del proyecto.
- Despliegue, monitorización y parcheo en producción quedan a cargo de Infraestructura (CON-028); el equipo de desarrollo entrega al final de Transition.

## Performance
- **Carga de página (NFR-001):** la página carga en menos de 3 segundos en la red corporativa, medido como lo vive el empleado: desde la petición del navegador hasta la página mostrada y usable, incluido el script de la página de fichaje.
- **Operación de fichar (NFR-001):** respuesta en menos de 1 segundo. El tiempo de respuesta del servidor es el objetivo de ingeniería que hace posible el umbral, no un sustituto del criterio.
- **Búsqueda en directorio:** encontrar el teléfono o email de un compañero en menos de 10 segundos (AC-003) — objetivo de usabilidad + rendimiento a verificar en la cobertura de Test. El objetivo de uso ya vive en su sección (Usability); aquí no se recalcula.
- **Escala declarada:** 200 empleados (STK-004) en 3 oficinas; pico esperado en los cambios de jornada. Sin objetivos de throughput declarados más allá de NFR-001 — no se fabrican.
## Supportability

- **Versiones:** .NET 10 (CON-016); PostgreSQL 18 con el parche flotante y la mayor fijada (CON-019). El parcheo en producción es de Infraestructura (CON-028).
- **Configuración:** los valores de despliegue (issuer, client id, client secret, host LDAP, cuenta de enlace, base DN) viven en configuración, nunca en código (CON-027) — el portal se despliega sin cambios de código en cada entorno.
- **Dato con una casa (CON-012):** la categoría del trabajador es el único dato de persona que posee el portal; los seis campos de directorio se leen de AD por LDAP (CON-001) — sin sincronización ni reconciliación que mantener, lo que reduce la carga de soporte.
- **Auditoría legible sin herramientas nuevas:** lectura directa de la base de datos por quien la necesite (NFR-003).
- Gasto de tokens de IA registrado por iteración para pronóstico (CON-023) — práctica de proceso, sin tope.

## Design Constraints

Todas las restricciones declaradas del proyecto (texto completo en el Work Order); las que condicionan el diseño:

- **Plataforma:** aplicación .NET sobre el parque interno de Windows Server que Infraestructura ya opera (CON-003); backend .NET 10 (CON-016) expuesto como API REST (CON-017); frontend Razor Pages sin SPA — sin framework ni router de cliente, con script a nivel de página donde la página lo necesita (CON-018); PostgreSQL 18 (CON-019).
- **Red:** accesible únicamente desde la red corporativa interna (CON-024); Keycloak y AD internos a la red (CON-021); el login no cruza la frontera corporativa.
- **Tiempo:** fichajes guardados en UTC y mostrados en Europe/Madrid (CON-015); las tres oficinas comparten zona horaria (CON-014).
- **Dato:** casa única del dato de persona en AD con solo la categoría en local (CON-012); sin migración de datos — arranque en vacío, Excel histórico archivado de solo lectura y sin importar (CON-029).
- **UI:** el diseño a medida obligatorio manda sobre la capa visual (CON-030).
- **Operación:** despliegue en producción por Infraestructura (CON-028); CI del proveedor SCM nunca despliega ni guarda datos de producción (CON-022).

## Interfaces

- **Cliente OIDC → Keycloak (CON-020, CON-021, CON-027):** autenticación federada de AD; endpoints de issuer, client id y client secret configurables; el portal valida el token y lee los roles de sus claims. Se construye y prueba contra un emisor OIDC de sustituto controlado por el equipo.
- **Cliente LDAP → Active Directory (CON-001, CON-004, CON-012):** lectura de los seis campos del directorio (nombre, puesto, departamento, oficina, email, extensión) y del sAMAccountName (EmployeeId de la exportación, CON-004); cuenta de enlace y base DN configurables; solo lectura — el portal nunca escribe en AD. Se prueba contra un directorio de sustituto con los atributos declarados, incluidas entradas con puesto o extensión vacíos.
- **Cliente OIDC + LDAP — credenciales:** todas en configuración (CON-027); los valores reales los pone Infraestructura en el despliegue; la validación contra los sistemas reales la hacen personas (Infraestructura con RRHH) antes del cierre de Elaboration.
- **API REST interna (CON-017):** el frontend Razor Pages consume el backend REST por la red corporativa; los endpoints detallados los fija el Diseñador en Elaboration.
- **Exportación CSV (FR-004, CON-005, CON-006):** archivo UTF-8 de un mes natural con columnas exactas y fijas: EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected; Date en ISO 8601 (2026-06-22), ClockIn/ClockOut en HH:mm de 24 h (08:02), HoursWorked en horas decimales con dos decimales calculadas desde los valores registrados (8.25) y vacías si falta la salida; Corrected = Y/N; marcas en Europe/Madrid.
- **Almacenamiento local del navegador (FR-013, CON-018, CON-025):** localStorage para la pulsación pendiente con su marca de tiempo y clave de idempotencia, solo en la página de fichaje, sin service worker ni PWA (excluido).
- **Base de datos PostgreSQL (CON-019, CON-031):** fichajes, correcciones auditadas, noticias y categorías; la auditoría se lee directamente de ella (NFR-003); bajo la práctica de backup existente de Infraestructura.

## Applicable Standards

- **Formatos de fecha y hora (CON-006, CON-015):** ISO 8601 para las fechas (2026-06-22); HH:mm de 24 horas sin segundos (08:02); horas decimales con dos decimales (8.25); marcas de tiempo mostradas en Europe/Madrid y almacenadas en UTC.
- **Protocolos de identidad (CON-020, CON-021):** OpenID Connect para la autenticación contra Keycloak; LDAP contra Active Directory para la lectura del directorio.
- **Codificación (CON-018):** HTML/CSS servido por Razor Pages; script de página estándar del navegador (localStorage) para el reintento del fichaje — sin frameworks de cliente.
- **Idioma de la documentación (CON-033):** toda la prosa del proyecto en español; los identificadores y valores técnicamente declarados (columnas CSV, sAMAccountName, localStorage, productos, las cuatro categorías de trabajador) no se traducen.
- Sin régimen de cumplimiento externo, sin retención exigida (NFR-003) y sin estándares de accesibilidad declarados — si el stakeholder los introduce, llegan por Petición de Cambio.