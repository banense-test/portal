# Estrategia de Despliegue — Portal del Empleado (Cuba Corp)

## Document Control

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 3 (Ciclo 1) |
| Estado | Borrador — evolucionada sobre It-2, pendiente de la tercera revisión del hito LCO |
| Hito objetivo | Lifecycle Objectives (LCO) |

## Documentación hermana (cómo se reparte)

Estrategia y topología objetivo viven aquí, publicadas en Inception y refinadas en Elaboration contra la Vista de Despliegue del SAD.

- **Vista de Despliegue del SAD** — la topología en su casa arquitectónica (ADR-001, ADR-005): `Software Architecture Document`.
- **Release Notes** — [OMITTED: Release Notes — entra en Transition (DC §5.1); el BOM y el veredicto de aceptación viven dentro de esas Release Notes].
- **Deployment Model** — [OMITTED: Deployment Model — trigger DC §5.2 no disparado en It-3, re-evaluado esta iteración contra el Development Case: dos nodos de ejecución propiedad del proyecto más un nodo de identidad ajeno al proyecto, sin multiservidor no trivial ni multi-entorno; la Vista de Despliegue del SAD la cubre]. Re-evaluación por el Process Engineer en cada iteración.
- **User Documentation** — [OMITTED: User Documentation — artefacto del TechnicalWriter].
- **Producto** — el producto no se documenta aquí: es la release de SCM (tag + código, `scm_create_release`), creada en Transition.

## Modo de despliegue

**Custom-built**. Cliente único conocido (Cuba Corp), instalación a cargo de Infraestructura (STK-003, CON-028) sobre su propio parque Windows Server interno (CON-003). No hay distribuidor ni empaquetado de canal (descarta Shrink-wrapped) ni descarga de consumidor con configuración por su cuenta (descarta Downloadable): los valores de configuración reales los pone Infraestructura en el despliegue (CON-027) y el acceso es solo de intranet (CON-024).

## Topología objetivo y unidad de despliegue

```plantuml
@startuml Portal_Deploy_Strategy_Topology_Inception
title Topología inicial de despliegue — entornos, nodos y unidad de despliegue (Inception)

skinparam nodeStyle rectangle
skinparam shadowing false
top to bottom direction

cloud "Entorno de build y test — CI alojada del proveedor SCM (CON-022)" as CIENV {
  node "CI del proveedor SCM" as CIRUN {
    artifact "Build del portal (.NET 10)\n+ tests contra sustitutos (CON-027)" as BART
  }
}

node "Red Corporativa Interna — única frontera (CON-024)" as INTRA {
  node "Windows Server A — nodo del portal\noperado por STK-003 (CON-003)" as APP {
    artifact "Portal del Empleado (.NET 10)\núnico desplegable: monolito modular\n(componentes por la Vista Lógica del SAD)" as APPART
  }
  node "Windows Server B — nodo de la base de datos\noperado por STK-003 (CON-019)" as DB {
    database "PostgreSQL 18\nparche flotante, mayor fijada" as PG
  }
  node "Windows Server C — identidad (ya funcionando)\nexterno al proyecto: no se despliega (CON-020, CON-001)" as IDN {
    component "Keycloak" as KC #FDEBD0
    component "Active Directory (LDAP)" as AD #FDEBD0
  }
  node "Puestos de los empleados (STK-004)\n200 usuarios — 3 oficinas, Europe/Madrid (CON-014)" as WSN {
    artifact "Chrome y Edge actuales (CON-025)" as BBR
  }
}

CIRUN ..> APP : Infraestructura toma la build verificada\ny la despliega — la CI nunca despliega\n(CON-022, CON-028)

BBR --> APP : HTTP/HTTPS de intranet (CON-024)
APP --> PG : conexión interna\nfichajes, noticias,\ncategoría, auditoría
APP ..> KC : validación OIDC\ndentro de la red (CON-021)
APP ..> AD : lectura LDAP, solo lectura (CON-001)

note bottom of PG
  Backup por la práctica existente de STK-003,
  con prueba de restauración verificada (CON-031).
end note

note bottom of IDN
  Sin migración de datos al arranque (CON-029):
  el portal arranca vacío. Nada se aprovisiona aquí.
end note
@enduml
```

Dos servidores separados (Windows Server A: portal .NET 10; Windows Server B: PostgreSQL 18) — decisión confirmada por el stakeholder (Vista de Despliegue del SAD: «Dos servidores separados (portal y base de datos). Así lo ha configurado Infra»). Un único desplegable: la aplicación monolítica modular, cuyos componentes define la Vista Lógica del SAD. Keycloak y AD (Windows Server C) ya funcionan y quedan fuera del despliegue del proyecto (CON-020, CON-001): el portal solo lleva valores configurados del cliente OIDC y de la conexión LDAP, que Infraestructura fija en el despliegue (CON-027).

Sin migración de datos al arranque (CON-029): la base arranca vacía y el primer fichaje se registra desde la primera hora de producción — no hay cuadratura de datos históricos, ni script de carga, ni ventana de migración en el calendario de despliegue.

## Entornos

- **CI (build y test)** — infraestructura alojada del proveedor SCM (CON-022): build y tests del proyecto, contra sustitutos de Keycloak y AD (CON-027); nunca guarda datos ni credenciales de producción, nunca despliega.
- **Producción** — Windows Server A y B del parque interno, operados por STK-003 (CON-028). Único entorno ejecutado del proyecto: sin staging ni pre-prod declarados; el despliegue lo ejecuta Infraestructura a partir de la build verificada.
- **Cliente (STK-004)** — los navegadores corporativos Chrome y Edge actuales (CON-025) en las 3 oficinas; Europe/Madrid única (CON-014).

## Restricciones y riesgos de despliegue

| Elemento | Efecto en despliegue |
|---|---|
| CON-003, CON-019 | Nodos existentes: .NET 10 en Windows Server A, PostgreSQL 18 (mayor fijada, parche flotante) en Windows Server B; sin plataforma de tipo nuevo |
| CON-028 | Despliegue, monitorización y parcheo: Infraestructura; el equipo entrega al final de Transition |
| CON-022 | La CI nunca despliega: el paso a producción es manual de STK-003 sobre la build verificada |
| CON-024, CON-021 | Solo red corporativa; login OIDC dentro de la red, sin cruces de frontera ni dependencia de internet |
| CON-027 | Credenciales de Keycloak y LDAP solo en configuración del despliegue — nunca en código ni en la CI |
| CON-029, CON-031 | Sin migración de datos: arranque vacío; backup en producción con la práctica existente de Infraestructura, con prueba de restauración verificada |
| CON-020 | Keycloak NO se despliega ni se aprovisiona: ya funciona, externo al proyecto |
| R003 | El flujo offline del fichaje y su idempotencia deben ensayarse en el navegador real (Chrome/Edge, CON-025) con la red cortada — no contra suplente del navegador ni red simulada: es la condición previa al primer día de producción declarada en AC-005 |
| R005 | Los despliegues y la validación contra Keycloak y AD reales atraviesan la cola humana de Infraestructura (CON-027): los días de cola se registran al ocurrir, nunca se pronostican (CON-023) |
| R001 | Lectura LDAP con atributos posiblemente huecos (puesto, extensión): el directorio muestra blancos, sin valores inventados; validada contra el sustituto CON-027 con entradas vacías antes de ir a los AD reales |
| R002 | Adopción: el arranque vacío (CON-029) y la campaña de comunicación de STK-001 deben preceder al primer día de producción; el portal es el único canal de nuevos fichajes (BG-002) |

## Requisitos de la comunidad de usuarios, aceptación y beta

Comunidad: los 200 empleados de STK-004 (3 oficinas, navegador corporativo) y los miembros del grupo HR de AD de STK-001 (CON-026). **Aceptable en dos puertas, la de desarrollo primero:** (1) puerta del sitio de desarrollo — build y tests verdes en CI contra sustitutos (CON-022, CON-027); (2) puerta del sitio de instalación — validación humana del despliegue contra los Keycloak y AD reales por Infraestructura con RRHH (CON-027, CON-032), previa a las Release Notes de Transition. Cada puerta tiene criterios propios y distintos: la primera verifica el software contra los sustitutos que controla el equipo; la segunda verifica la instalación y la configuración reales (issuer, client id, secret, host LDAP, cuenta de enlace, base DN puestos por Infraestructura).

Beta con participación de empleados reales (STK-004), para AC-001, AC-003 y AC-005 (fichar y encontrar datos sin ayuda; el fichaje con red caída no se pierde), con canal de feedback a RRHH (STK-001): se planifica en el Iteration Plan y se ejecuta en Transition.

Resolución sobre adopción — decisión del stakeholder en la revisión del hito (It-1): la verificación de AC-004 (80% completa un fichaje sin formación) y de BG-003 (80% de adopción en 3 meses) es un resultado de negocio posterior al proyecto: el hito PR se cierra sin esperar la ventana de 3 meses y ningún hito del proyecto se bloquea por esa medición. La mide Miguel Torres (STK-002) con el equipo de Infraestructura, fuera del proyecto. Por tanto la beta de Transition NO lleva AC-004 entre sus criterios y ninguna puerta de aceptación de este plan la incluye.

## Contenido del paquete de despliegue (borrador de BOM en Transition)

La release de SCM (tag + código, `scm_create_release`) es el producto; el BOM de Transition: release del portal, notas de instalación a Infraestructura (config CON-027: issuer, client id, client secret, host LDAP, cuenta de enlace, base DN), Release Notes con BOM inline, Operations Guide del TechnicalWriter, y backup ya cubierto por Infraestructura (CON-031).

## Evolución

Elaboration: refinamiento de esta topología contra la Vista de Despliegue del SAD (contratos, puertos, protocolos de las conexiones entre nodos) y re-evaluación del trigger del Deployment Model. Transition: Release Notes (DC §5.1) con el veredicto de aceptación de las dos puertas, BOM inline, lecciones y referencias a escenarios de UC — no listas de componentes técnicos, y la release de SCM como unidad de despliegue.
