# Estrategia de Despliegue — Portal del Empleado

| Campo | Valor |
|---|---|
| Fase | Inception (Ciclo 1) |
| Iteración | 4 |
| Propietario | Deployment Manager |
| Estado | Baseline publicada en Inception — los procedimientos detallados se definen a partir de Elaboration; Release Notes en Transition (DC §5.1) |

## Modo de despliegue

**Custom-built.** El portal es una aplicación web interna a medida para Cuba Corp, desplegada por el equipo de Infraestructura (STK-003) sobre su parque de Windows Server interno (CON-003): no es shrink-wrapped (no existe instalación por el cliente final) ni downloadable (no hay distribución a terceros: el portal solo es accesible desde la red corporativa, CON-024). Este modo gobierna todas las decisiones de empaquetado: el artefacto desplegable es una aplicación .NET 10 (CON-016) cuya instalación, monitorización y parcheo en producción son responsabilidad de Infraestructura (CON-028).

## Comunidad de usuarios objetivo

| Usuario | Rol |
|---|---|
| STK-004 — Empleados de Cuba Corp (200 personas, 3 oficinas) | Fichan (UC-001, UC-002), leen noticias (UC-006) y consultan el directorio (UC-011) desde el navegador corporativo Chrome/Edge (CON-025) |
| STK-001 — RRHH | Opera la gestión: fichajes de todos (UC-003, UC-004, UC-005), ciclo de noticias (UC-007..UC-010) y categorías (UC-012) |
| STK-003 — Infraestructura | Opera el portal en producción igual que ya opera AD y Keycloak (CON-028) |

Todos los usuarios acceden desde la red corporativa interna: ninguna vía de acceso externa está declarada (CON-024).

## Entornos objetivo

| Entorno | Anfitrión | Contenido | Responsable de desplegar |
|---|---|---|---|
| Desarrollo y prueba (equipo) | Parque del equipo | El portal contra sustitutos: emisor OIDC de prueba y directorio LDAP de prueba (CON-027) | Equipo de desarrollo |
| Producción (única) | Windows Server A (portal .NET 10) y Windows Server B (PostgreSQL 18) del parque interno de Infraestructura | El portal en ejecución; Keycloak y AD corren ya en el parque (nodo de identidad) y NO se despliegan en este proyecto (CON-020, CON-021) | Infraestructura (STK-003, CON-028) |

No hay entorno de staging declarado: el salto de prueba a producción lo cubre la validación de Infraestructura con RRHH contra el Keycloak y el AD reales, antes del cierre de Elaboration (CON-027) — su feedback es puerta, no trabajo del equipo. La CI del proveedor SCM corre build y tests y NUNCA despliega ni guarda datos o credenciales de producción (CON-022): el paso a producción es una instalación manual de Infraestructura.

## Topología objetivo (Inception)

Dos servidores separados — portal y base de datos —, adoptada y confirmada por el stakeholder (respuesta literal: «Dos servidores separados (portal y base de datos). Así lo ha configurado Infra»); el Software Architecture Document la declara en su Vista de Despliegue (ADR-001, ADR-005). La disponibilidad del sistema (NFR-002, horario laboral ampliado L–V 7:00–19:00) se sostiene sobre esta topología y sobre la tolerancia a fallos dentro de la red corporativa.

```plantuml
@startuml Portal_DEP_Strategy_Topology
title Estrategia de despliegue — topología inicial (Inception, It-4)

skinparam nodeStyle rectangle
skinparam shadowing false
top to bottom direction

node "Puestos de empleado\n200 usuarios, 3 oficinas (STK-004)\nChrome y Edge actuales (CON-025)" as WS
actor "Infraestructura (STK-003)\ndespliega y opera (CON-028)" as INFRA

node "Red Corporativa Interna — única frontera del portal (CON-024)" {
  node "Windows Server A\nnodo del portal (STK-003)" as SRVA {
    artifact "Portal del Empleado\n.NET 10 (CON-016)\nRazor Pages + API REST (CON-017, CON-018)" as APP
  }
  node "Windows Server B\nnodo de base de datos (STK-003)" as SRVB {
    database "PostgreSQL 18\n(CON-019)" as PG
  }
  node "Windows Server C\nya en operación (STK-003)" as SRVC {
    component "Keycloak" as KC
    component "Active Directory" as AD
  }
}

node "CI del proveedor SCM\nbuild y tests, nunca despliega (CON-022)" as CI

WS --> SRVA : HTTPS solo red interna
SRVA --> SRVB : conexión interna
SRVA --> SRVC : OIDC (CON-020) y LDAP (CON-001)
CI ..> INFRA : artefacto versionado y etiquetado
INFRA ..> SRVA : instalación manual en producción
INFRA ..> SRVB : instalación manual en producción

note bottom of SRVC
  Externo al proyecto: no se despliega ni se
  aprovisiona (CON-020); dentro de la red (CON-021).
end note

note bottom of PG
  Backup: práctica existente de STK-003 (CON-031).
  Sin migración de datos: arranca vacío (CON-029).
end note
@enduml
```

## Restricciones que gobiernan el despliegue

| Restricción | Consecuencia de despliegue |
|---|---|
| CON-024 | Solo red corporativa: sin balanceo por internet, sin CDN, sin acceso remoto |
| CON-021, CON-020, CON-001 | El login OIDC es una llamada interna; Keycloak y AD quedan fuera del alcance del despliegue: el portal configura cliente y cuenta LDAP con valores que Infraestructura pone en producción (CON-027) |
| CON-003, CON-016, CON-018 | Instalación como aplicación .NET 10 sobre Windows Server ya operado: sin plataforma nueva que aprovisionar |
| CON-019, CON-031 | PostgreSQL 18 con parche flotante; backup cubierto por la práctica existente de Infraestructura, ya verificado con prueba de restauración |
| CON-022 | CI nunca despliega: la unidad de despliegue es el release etiquetado del repositorio; Infraestructura lo instala |
| CON-029 | Sin migración de datos: el portal arranca vacío; las hojas de Excel históricas quedan como archivo de solo lectura en la unidad compartida |
| CON-028 | El equipo entrega al final de Transition; operación posterior (parcheo, monitorización) es de Infraestructura |
| CON-005..CON-010, CON-014, CON-015 | Reglas con reflejo en producción: formato CSV fijo, correcciones auditadas, invariante de destacada, categorías cerradas, zona única Europe/Madrid, fichajes en UTC mostrados en Europe/Madrid |

## Riesgos con reflejo en el despliegue

Fuente: Risk List (fuente única). Los de exposición sobre la operación del portal en su entorno real:

- **R001** — calidad del dato LDAP leído en las tres oficinas (puesto, extensión): efecto sobre el directorio en producción; aceptación previa por la patrocinadora (CON-032). Su tratamiento operativo es la validación de Infraestructura con RRHH contra el AD real antes del cierre de Elaboration (CON-027).
- **R002** — adopción del fichaje digital frente a la costumbre de Excel: tras el despliegue se verifica con BG-002 (100% de fichajes nuevos en el portal) y BG-003/AC-004 (80% de adopción en 3 meses), medidos fuera del proyecto por el stakeholder; aceptación previa (CON-032).
- **R003** — precondición de navegador real (no sustituto de HTTP) para validar como lo vive el empleado: se respeta en las pruebas de aceptación del entorno real NFR-001 (< 3 s de carga medida en red corporativa).
- **R005** — cola humana de registro de decisiones del stakeholder: la disponibilidad de las personas que validan (STK-001, STK-003) es hoy la única cola con capacidad de retrasar una puerta; su remediación declarada es otra iteración (CON-032).

Ningún riesgo de despliegue se remedia recortando o aplazando alcance declarado (CON-032).

## Programa de beta (estructura; procedimiento se define en Elaboration/Transition)

| Elemento | Declaración |
|---|---|
| Participantes | RRHH (STK-001) y una muestra de empleados (STK-004); la validación técnica del entorno real la hacen Infraestructura con RRHH (CON-027) |
| Mecanismo de feedback | Recogida estructurada de incidencias y observaciones de los usuarios piloto; el portal no incluye pantallas de gestión de incidencias (fuera de alcance según NFR-003): el canal es el equipo, no el producto |
| Criterios de éxito | AC-001 (fichar sin ayuda), AC-002 (publicar sin asistencia técnica), AC-003 (encontrar contacto < 10 s), AC-004 (80% completa un fichaje sin formación — resultado posterior medido fuera del proyecto), AC-005 (el fichaje con red caída hasta 5 min no se pierde) |

## Puertas de aceptación (dos; la del entorno de desarrollo primero)

| Puerta | Dónde | Criterio distinto |
|---|---|---|
| 1 — Sitio de desarrollo | Entorno del equipo contra sustitutos (CON-027) | Los casos de uso implementados pasan sus pruebas contra los sustitutos declarados; NFR-001 se mide con precondición de navegador real (R003) |
| 2 — Sitio de instalación | Tras la instalación de Infraestructura en los dos servidores de producción | La misma batería de aceptación contra Keycloak y AD reales, con RRHH validando (CON-027); solo cuando ambas puertas pasan, la beta de empleados arranca |

La puerta 2 es un trámite formal si la 1 pasó y los valores reales de producción están configurados (CON-027); un retraso en la validación humana contra el entorno real se remedia con otra iteración, no recortando alcance (CON-032).

## Empaquetado y material de soporte

| Entregable | Estado |
|---|---|
| Aplicación .NET 10 (portal) | Código y release etiquetado en el repositorio SCM en Transition — el release es la unidad de despliegue |
| PostgreSQL 18 | Instalación de Infraestructura en el nodo B (CON-019); sin migración de datos (CON-029) |
| Release Notes (Bill of Materials inline, notas de migración, problemas conocidos) | Se elaboran y evolucionan en Transition; en Inception no se producen |
| Guía de instalación | Operación asumida por Infraestructura (CON-028): el material que el equipo produzca se coordina con ellos en Elaboration/Transition |
| Formación | Ninguna exigida al empleado (AC-004 se verifica sin formación previa); material mínimo para RRHH decidido en Transition |

## Próxima revisión

La estrategia se refina en Elaboration contra la Vista de Despliegue consolidada del SAD y contra el disparador del Deployment Model (re-evaluación en cada iteración; hoy no disparado: la topología no es distribuida multi-nodo ni multi-entorno no trivial — la Vista de Despliegue del SAD cubre el despliegue completo).
