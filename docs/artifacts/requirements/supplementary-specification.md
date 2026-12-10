## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — pendiente de la convocatoria de fin de iteración de Elaboration |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Functionality
- **Autenticación (seguridad):** portal como cliente OIDC del Keycloak existente, que federa Active Directory. El portal solo: registrar cliente, redirigir al login, validar el token y leer los roles de sus claims (CON-020). Keycloak corre dentro de la red corporativa y queda fuera del proyecto (CON-021). Cliente ya registrado con credenciales en poder del equipo (CON-002): la autenticación puede probarse desde el primer día.
- **Autorización (seguridad):** dos niveles por pertenencia a grupos de AD (CON-026): grupo HR gestiona noticias, categorías y fichajes de RRHH; el resto es Empleado (lectura de directorio y noticias, sus propios fichajes). No hay matriz de roles, ni pantalla de permisos, ni regla por categoría.
- **Auditoría (NFR-003):** trazabilidad obligatoria de quién publica, edita y despublica noticias y quién cambia la categoría de un trabajador (en todos los casos: autor + marca de tiempo), y de cada fichaje que RRHH corrige o inserta (quién, cuándo, valor anterior, motivo en texto libre — solo en la corrección/insertado de fichaje se guarda valor anterior y motivo). **La lista es cerrada y es la del stakeholder: destacar una noticia o quitarle el destacado NO se audita** — decisión del stakeholder registrada en la revisión LCO: «No vamos a auditar destacar una noticia o quitarle el destacado». La derivación que la Especificación añadía por su cuenta en la iteración anterior fue declinada; no queda pendiente. Los campos del empleado vienen de AD en solo lectura: no hay nada que auditar ahí (NFR-003). La auditoría se escribe para cumplimiento y se lee directamente de la base de datos: sin pantalla de consulta en el portal (fuera de alcance). Sin régimen de cumplimiento externo ni periodo de retención exigido.

```plantuml
@startuml
title Alcance de auditoría — lista cerrada del stakeholder (NFR-003)
skinparam shadowing false
start
:RRHH ejecuta una operación de escritura sobre noticias, categoría o fichajes;
switch (Operación)
case (Publicar / Editar / Despublicar noticia)
  :Audita autor + marca de tiempo (NFR-003);
case (Destacar o quitar el destacado)
  #F8CECC:NO se audita — decisión del stakeholder;
  note right
    «No vamos a auditar destacar
    una noticia o quitarle el destacado»
  end note
case (Asignar categoría del trabajador)
  :Audita autor + marca de tiempo (NFR-003);
case (Corregir o insertar fichaje)
  :Audita quién, cuándo, valor anterior y motivo (CON-008);
endswitch
:Escribe el rastro en la base de datos;
:Se lee directamente de la base — sin pantalla de auditoría en el portal (NFR-003);
stop
@enduml
```

- **Integridad del fichaje (FR-013):** el servidor acepta la marca de tiempo que envía el cliente — la hora de la pulsación, no la de recepción — y rechaza duplicados por clave de idempotencia; una acción, una cola, una entidad, sin reconciliación ni resolución de conflictos. El reintento (localStorage + POST hasta 5 minutos) vive en UC-001; el directorio y las noticias necesitan red y muestran un mensaje de «sin conexión», sin copia local.
- **Integridad del rastro de noticias:** despublicar oculta y nunca borra (FR-009); la edición de una noticia se audita exactamente igual que la publicación original (FR-008, NFR-003). Destacar sigue en alcance como función (FR-010, CON-009): lo que queda fuera del alcance de auditoría es únicamente su rastro (decisión del stakeholder en NFR-003, arriba).
- **Reglas de negocio fijadas:** las categorías de trabajador son una lista cerrada de cuatro valores, no configurables (CON-010); la categoría no manda en el acceso (CON-011); el EmployeeId de la exportación es el sAMAccountName (CON-004); sin filas por días sin fichaje (CON-007); ningún fichaje cruza la medianoche (CON-007); el original de un fichaje corregido no se sobrescribe ni se borra (CON-008).

### Cobertura de las especificaciones por el Software Architecture Document (COMP-002..COMP-007)

El Software Architect consume este artefacto y el Use-Case Model detallado; esta vista cita los identificadores de la partición vigente del SAD y no los redefine:

```plantuml
@startuml Portal_SAD_Compatibility
title Cobertura de compatibilidad con el SAD (COMP-002..COMP-007)
skinparam shadowing false
skinparam packageStyle rectangle

package "Requisitos de comportamiento detallados" #DAE8FC {
  class "UC-001..UC-005\n(fichajes)" as U1
  class "UC-006..UC-010\n(noticias)" as U2
  class "UC-011..UC-012\n(directorio)" as U3
}

package "Especificación Complementaria" #D5E8D4 {
  class "NFR-001\n<3s / <1s" as N1
  class "NFR-002\nL-V 7:00-19:00\nno 24/7" as N2
  class "NFR-003\nlista cerrada\nauditoría" as N3
  class "FR-013\nreintento 5 min" as F13
}

package "SAD (Software Architect)" as S {
  class "COMP-002\nRegistro de Jornada" as C2
  class "COMP-003\nCiclo de Vida Noticias" as C3
  class "COMP-004\nLectura de Directorio" as C4
  class "COMP-007\nCategoría del Trabajador" as C7
  class "COMP-005, COMP-006\nmecanismos transversales" as C56
}

U1 --> C2
U2 --> C3
U3 --> C4
N3 --> C56
N1 --> C2
N2 --> C2
F13 --> C2

note bottom of S
  La arista NFR-002 -> COMP-002 pertenece al SAD:
  esta vista cita sus identificadores y no los redefine.
end note
@enduml
```

## Usability

- **Diseño visual obligatorio:** el diseño a medida de `docs/inputs/employee-portal-design.html` tiene autoridad sobre la capa visual y estructural de la UI — el portal DEBE implementarlo tal cual (CON-030). No hay decisiones de UI que validar: el diseño llegó.
- **Navegadores:** Chrome y Edge actuales (CON-025); solo web responsive, sin app móvil nativa (Scope Statement).
- **Objetivos de uso sin asistencia** (de los criterios de aceptación, insumo del RS para detalle e informes de usabilidad): fichar sin ayuda (AC-001), publicar una noticia sin asistencia técnica (AC-002), encontrar teléfono o email en menos de 10 segundos (AC-003), 80% de empleados completando un fichaje sin formación previa (AC-004).
- Documentación de usuario: no declarada; el diseño a medida y la simplicidad del modelo (botón único de fichaje) son la guía de uso. Sin requisitos de i18n ni de accesibilidad declarados.

## Reliability
- **Disponibilidad (NFR-002):** horario laboral ampliado, lunes a viernes de 7:00 a 19:00, con tolerancia a fallos dentro de la red corporativa. No se requiere 24/7. El umbral se verifica como vivencia del empleado dentro de esa ventana — un fallo fuera de ella no la mide.
- **Reintento del fichaje (FR-013, AC-005) — método de verificación:** la ventana de 5 minutos corre en el navegador del empleado, no en el servidor: la pulsación con la red caída se guarda en localStorage con su marca de tiempo y clave de idempotencia y se reintenta hasta que prospera o se agota la ventana. Se verifica con red corporativa real cortada durante el fichaje y restablecida antes de agotar los 5 minutos: el fichaje se registra con la hora exacta de la pulsación, exactamente una vez — el POST repetido se rechaza por idempotencia y no crea un segundo registro. Sin conexión, el umbral de 1 segundo de NFR-001 no aplica: lo que se mide es que el reintento aterriza dentro de su ventana.
- **Ramas sin red no acotadas por el reintento:** solo el fichaje opera sin red; el directorio (UC-011) y las noticias (UC-006) requieren conexión y muestran el mensaje de «sin conexión» — nada se copia a local. Ese mensaje es la conducta verificable de ambos UC; ninguna caché de cliente existe.
- **Continuidad de datos (CON-031):** la práctica de backup existente de Infraestructura cubre la instancia PostgreSQL de forma restaurable (confirmado con prueba de restauración); el diseño de backup, sus herramientas y la restauración NO forman parte del proyecto.
- **Despliegue, monitorización y parcheo** en producción quedan a cargo de Infraestructura (CON-028); el equipo de desarrollo entrega al final de Transition.

## Performance
- **Carga de página (NFR-001):** la página carga en menos de 3 segundos en la red corporativa, medido como lo vive el empleado: desde la petición del navegador hasta la página mostrada y usable, incluido el script de la página de fichaje.
- **Operación de fichar (NFR-001):** respuesta en menos de 1 segundo — umbral del camino interactivo: la pulsación con la red operativa hasta la confirmación visible. El tiempo de respuesta del servidor es el objetivo de ingeniería que hace posible el umbral, no un sustituto del criterio.
- **Relación con el ciclo de reintento (FR-013):** el ciclo de reintento con la red caída no es una respuesta interactiva y no está sujeto al umbral de 1 segundo: corre en segundo plano, acotado por la ventana de retención de 5 minutos que declara FR-013. Ambos valores son declarados — NFR-001 acota la experiencia interactiva, FR-013 acota la resiliencia offline; Test verifica cada uno contra su ventana (camino normal < 1 s; rellamada aceptada antes de agotar los 5 minutos, AC-005).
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