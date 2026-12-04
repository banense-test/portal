# Estrategia de despliegue — Portal del Empleado

| Campo | Valor |
|---|---|
| Proyecto | Portal — Cuba Corp |
| Fase e iteración | Elaboration, iteración 1 |
| Fecha | 2026-12-04 |
| Propietario | Deployment Manager |
| Estado | Topología refinada contra el baseline de arquitectura. No declara cerrado ningún hito ni ninguna iteración |
| Alcance de este documento | Modo de despliegue, comunidad de usuarios, entornos, topología, prerrequisitos del destino, restricciones, riesgos y las dos puertas de aceptación |
| Lo que no está aquí | Ningún procedimiento de instalación, ninguna cifra de esfuerzo, ninguna fecha proyectada y ningún despliegue ejecutado |

## 1. Modo de despliegue

Decisión para todo el proyecto: **a medida (custom-built), instancia única, de uso interno**.

No es shrink-wrapped y no es descargable. El producto no se empaqueta para terceros ni se
distribuye fuera de la organización: se instala en el parque de Windows Server que Infraestructura
ya opera (CON-017) y solo se llega a él desde la red corporativa (CON-010).

| Lo que el modo determina | Consecuencia concreta |
|---|---|
| Unidad de entrega | Una **release del SCM**: el tag y el artefacto publicado por la build de la CI. No hay instalador para terceros ni distribución a un usuario desconocido |
| Quién instala | El Equipo de Infraestructura, no el equipo de desarrollo. La CI nunca despliega (CON-008, CON-017) |
| Destino | Parque de Windows Server interno, sin nube (CON-007). No se asume una plataforma de tipo nuevo — condición que STK-003 puso por escrito al aceptar operar el portal |
| Primera instalación | El portal arranca vacío: no hay migración de datos ni importación del Excel histórico (CON-018). La primera instalación crea el esquema y no carga nada |
| Actualizaciones posteriores | Una sola instancia; no se mantiene compatibilidad hacia atrás con versiones anteriores del esquema. Toda actualización posterior a la entrega es trabajo de Infraestructura (CON-017) |
| Cliente | No se instala nada en el puesto: la aplicación es web y el navegador es Chrome o Edge actual (CON-011). Sin app instalable, sin service worker, sin caché de cliente (SS-D-09) |
| Modo offline | No existe modo offline que empaquetar. La única tolerancia a la falta de red es el reintento del fichaje, que vive en el navegador (FR-011, CON-022) |

**Por qué el modo se fija en Inception y no más tarde.** El modo determina qué es un «paquete»,
quiénes lo instalan y qué se puede probar en cada puerta. Un proyecto que descubre en Transition que
debía entregar un instalador ha construido el paquete equivocado durante tres fases.

## 2. Comunidad de usuarios y entornos

### 2.1 Comunidad de usuarios

| Grupo | Quién | Qué hace en el sistema desplegado | Cómo llega |
|---|---|---|---|
| Empleados | 200 personas en 3 oficinas (STK-004) | Fichan entrada y salida, leen y filtran noticias, buscan compañeros en el directorio | Navegador corporativo desde la red interna (CON-010, CON-011). No instalan nada |
| Administradores de RRHH | STK-001 y el equipo de RRHH | Publican, editan, despublican y destacan noticias; corrigen o insertan fichajes; exportan el informe mensual en CSV; asignan la categoría de un trabajador | El mismo navegador, con el segundo nivel de permiso (SS-F-02) |
| Infraestructura | STK-003 | **No usa el portal.** Lo despliega, lo monitoriza y lo parchea una vez entregado (CON-017) | Acceso administrativo al parque, fuera del portal |

El portal no tiene más comunidades que esas tres. No hay usuarios externos, ni acceso desde fuera de
la red corporativa (CON-010), ni consumidores de la API distintos de las propias páginas (ADR-001).

### 2.2 Entornos

| # | Entorno | Existe hoy | Quién lo opera | Sistemas externos que usa | Para qué |
|---|---|---|---|---|---|
| 1 | Equipo de desarrollo | Sí | El equipo de desarrollo | **Sustitutos**: emisor OIDC de prueba y directorio de prueba, más PostgreSQL 18 local (CON-014) | Construir y probar. Todo el trabajo de la fase se hace aquí |
| 2 | CI alojada del proveedor SCM | Sí | El equipo de desarrollo | Ninguno. Nunca guarda datos ni credenciales de producción y nunca despliega (CON-008) | Build y pruebas automáticas; produce el artefacto |
| 3 | Entorno limpio de sustitutos | No | El equipo de desarrollo | Sustitutos, con los mismos valores de marcador que el entorno 1 | Puerta 1: comprobar que el paquete se instala desde cero sin conocimiento tácito del entorno de desarrollo |
| 4 | Producción, en el parque interno | No | Equipo de Infraestructura (CON-017) | **Reales**: Keycloak y Active Directory (CON-005, CON-006) | Puerta 2, aceptación final y operación |

**Los entornos 3 y 4 no son el mismo con dos nombres.** El entorno 3 lo controla el equipo y usa
sustitutos: sirve para descubrir que el paquete no se instala solo. El entorno 4 lo controla
Infraestructura, usa los sistemas reales y su validación la hacen personas de fuera del proyecto
(CON-015). Una sola puerta en el entorno 4 llegaría con los defectos de instalación mezclados con
los hallazgos de la validación real, y nadie sabría a cuál de los dos culpar.

## 3. Topología

La topología de Inception era correcta en los nodos y no decía nada de cómo se reparte el producto dentro del nodo de aplicación. Elaboración la refina contra la vista de implementación del Software Architecture Document: **ocho módulos, un solo proceso y un solo artefacto** (ADR-001), tres nodos del parque, dos sistemas externos y un cliente que no instala nada.

```plantuml
@startuml
title Portal del Empleado — topologia de despliegue de Elaboracion: un proceso, tres nodos de parque y dos sistemas externos

skinparam shadowing false
skinparam componentStyle rectangle
skinparam noteBackgroundColor #FFFBE6

node "Estaciones de trabajo — 3 oficinas\\nChrome y Edge actuales (CON-011)" as WS {
  component "Navegador corporativo\\nno se instala nada en el puesto\\nSS-I-03" as BROWSER
}

node "Red corporativa de Cuba Corp — unica via de acceso (CON-010)" as CORP {

  node "Parque de Windows Server interno\\noperado por Infraestructura (CON-017)" as PARK {

    node "Servidor de aplicaciones — Windows Server (CON-007)" as APPL {
      component "IIS con Modulo ASP.NET Core\\ntermina TLS en el puerto 443\\ncertificado de la CA corporativa" as IIS
      artifact "Artefacto del release\\nPortal.Web + Portal.Contracts + seis modulos + Portal.Persistence\\nun solo proceso, ADR-001" as APPART
      artifact "Configuracion del despliegue\\nsiete claves con valor de marcador (CON-014)" as CFG
    }

    node "Servidor de base de datos" as DBSRV {
      artifact "Scripts de esquema del release\\naplicados una vez, en orden (CON-018)" as SCRIPTS
      database "PostgreSQL 18\\ninstalado por Infraestructura (CON-003, CON-020)" as PG
    }

    node "Servidor de identidad\\nno se despliega aqui" as KCSRV {
      component "Keycloak\\nproveedor OIDC interno (CON-004, CON-005)" as KC
    }

    node "Controladores de dominio\\nno se administran aqui" as ADSRV {
      component "Active Directory\\nsistema de registro (CON-006, CON-013)" as AD
    }
  }
}

node "Proveedor SCM alojado — cadena de herramientas de desarrollo (CON-008)" as SCM {
  component "CI de build y pruebas\\nnunca guarda datos ni credenciales\\nde produccion y nunca despliega" as CI
  artifact "Release del SCM\\ntag y artefacto publicado" as REL
}

BROWSER --> IIS : HTTPS puerto 443\\nsolo desde la red interna
IIS --> APPART : modulo ASP.NET Core\\nmismo nodo, sin puerto de red
APPART --> CFG : lee las siete claves
APPART --> PG : TCP puerto 5432\\ncredenciales en la configuracion
APPART ..> KC : HTTPS puerto 443 - OIDC\\nel redirect no cruza la frontera (CON-005)
APPART ..> AD : LDAPS puerto 636\\nsolo lectura (CON-006)
SCRIPTS --> PG : los aplica Infraestructura\\nantes de arrancar la aplicacion
CI --> REL : produce
REL ..> APPART : lo instala Infraestructura
REL ..> SCRIPTS : viajan en el mismo release

note right of KCSRV
  Keycloak esta DENTRO de la red corporativa,
  junto a AD. El proyecto no lo despliega, no lo
  aprovisiona y no lo opera (CON-004, CON-005).
end note

note bottom of IIS
  Modelo de alojamiento fijado en Elaboracion.
  El mismo artefacto publicado corre sobre Kestrel
  sin IIS: la eleccion no toca el codigo, solo la
  terminacion de TLS y la configuracion del nodo.
end note

note bottom of SCM
  La nube del diagrama es la cadena de herramientas
  de desarrollo, no el portal en ejecucion (CON-008).
  La CI no es un nodo del portal.
end note

note bottom of PG
  El backup lo cubre la practica de servidores de
  Infraestructura, fuera de este proyecto (CON-020).
end note
@enduml
```

### 3.1 Nodos, qué se despliega en cada uno y quién lo instala

| Nodo | Quién lo opera | Qué despliega este proyecto | Qué **no** despliega este proyecto | Prerrequisito |
|---|---|---|---|---|
| Estaciones de trabajo, 3 oficinas | El empleado y RRHH | Nada | Ninguna app instalable, ningún service worker (SS-D-09) | Chrome o Edge actual (CON-011) |
| Servidor de aplicaciones, Windows Server | Infraestructura (CON-017) | Un artefacto publicado que arranca como un solo proceso: `Portal.Web`, `Portal.Contracts`, `Portal.Identity`, `Portal.Directory`, `Portal.Clockings`, `Portal.News`, `Portal.Audit` y `Portal.Persistence`, sobre el runtime de ASP.NET Core 10 | Nada de Keycloak ni de AD | ASP.NET Core Runtime 10 — ver P2 en la sección 4 |
| Servidor de base de datos | Infraestructura | Los scripts de esquema del release, aplicados una vez sobre una base vacía | Ninguna herramienta de backup ni de restauración (CON-020) | PostgreSQL 18 instalado en el mismo parque (CON-003) |
| Servidor de identidad | Infraestructura | **Nada.** El cliente OIDC del portal ya está registrado y sus credenciales obran en el equipo (STK-003) | Ningún realm, ningún cliente, ningún hosting: CON-004 lo excluye expresamente | El cliente OIDC existente, su issuer y el `redirect_uri` registrado contra el nombre de host interno |
| Controladores de dominio | Infraestructura | **Nada** | Ninguna escritura, ninguna extensión de esquema (CON-013) | Una cuenta de enlace de solo lectura y la base DN |
| Proveedor SCM alojado | El equipo de desarrollo | Build, pruebas, el tag de release y el artefacto publicado | Datos ni credenciales de producción; ningún despliegue (CON-008) | — |

**Los ocho módulos forman un artefacto y no ocho.** ADR-001 fija una solución, un despliegue y un proceso: la raíz de composición de `Portal.Web` registra las implementaciones de los demás módulos, y nada de eso sobrevive al despliegue como servicio aparte. Desplegar cada módulo por separado obligaría a inventar ocho puntos de entrada y ocho configuraciones para una aplicación que atiende a 200 empleados en una intranet, y contradiría el aislamiento entre módulos que el compilador ya impone.

**Keycloak está dentro de la red corporativa, junto a AD.** Una topología que lo colocara en un nodo en la nube contradiría CON-005: es el proveedor de identidad interno de la empresa, el redirect OIDC es una llamada dentro de la red y el login funciona sin línea a internet. El nodo «proveedor SCM alojado» del diagrama es la cadena de herramientas de desarrollo, no un nodo del portal en ejecución (CON-008).

### 3.2 Unidades de despliegue y caminos de comunicación

Cada camino con su protocolo, su puerto y de dónde sale la credencial que lo cruza. Los puertos son los valores que viajan en configuración: Infraestructura confirma los reales al desplegar y la Puerta 2 los ejerce.

| # | Camino | Protocolo y puerto | Qué lo cruza | De dónde sale la credencial | Dirección |
|---|---|---|---|---|---|
| C1 | Navegador → servidor de aplicaciones | HTTPS, 443 | Las peticiones de las páginas y el POST del fichaje | La sesión OIDC del empleado | Solo desde la red interna (CON-010) |
| C2 | IIS → artefacto de aplicación | Módulo ASP.NET Core, sin puerto de red | Todo el tráfico HTTP | — | Dentro del mismo nodo |
| C3 | Aplicación → PostgreSQL | TCP, 5432 | El dato del portal: fichajes, noticias, categoría del trabajador y los dos rastros de auditoría | La clave de cadena de conexión, en la configuración del despliegue | Salida del servidor de aplicaciones |
| C4 | Aplicación → Keycloak | HTTPS, 443 | El redirect OIDC y la validación del token | `Oidc:ClientId` y `Oidc:ClientSecret`, que ya obran en el equipo (STK-003) | Dentro de la red; no cruza la frontera (CON-005) |
| C5 | Aplicación → Active Directory | LDAPS, 636 | Las búsquedas de atributos del directorio, **solo lectura** | `Ldap:BindUser` y `Ldap:BindPassword` | Dentro de la red (CON-006) |
| C6 | Infraestructura → PostgreSQL | TCP, 5432 | Los scripts de esquema del release | La credencial de despliegue que fija Infraestructura | Antes del primer arranque |

**Ninguna credencial de C3, C4 ni C5 se versiona con valor real.** Las tres viajan en configuración con valor de marcador y las pone Infraestructura al desplegar (CON-014). Lo que la topología fija es **qué camino existe y qué clave lo alimenta**, no el valor.

**Lo que no existe como camino, y su ausencia es una decisión.** No hay camino desde internet (CON-010), ni desde el navegador a la base de datos, ni desde el navegador a Keycloak: el redirect lo inicia el servidor y el token lo valida el servidor. Tampoco hay camino de escritura hacia AD (CON-013) ni desde la CI hacia ningún nodo del parque (CON-008).

## 4. Prerrequisitos del entorno destino

Lo que el despliegue necesita encontrar ya en su sitio. Ninguno es trabajo de este proyecto: son
condiciones que Infraestructura declara cumplidas o que se escalan antes de la Puerta 2.

| # | Prerrequisito | Quién lo provee | Origen |
|---|---|---|---|
| P1 | PostgreSQL 18 instalado y en marcha sobre el parque, con una base vacía para el portal | Infraestructura | CON-003 |
| P2 | **ASP.NET Core Runtime 10** presente en el servidor de aplicaciones, con el Módulo ASP.NET Core habilitado en IIS si el sitio se aloja detrás de él | Infraestructura | CON-001, CON-007; modelo de alojamiento en la sección 10 |
| P3 | Cliente OIDC registrado en Keycloak, con client id y client secret conocidos por el equipo | Ya cumplido según STK-003 | CON-004 |
| P4 | Cuenta de enlace LDAP de solo lectura y base DN | Infraestructura | CON-006, CON-013 |
| P5 | Nombre de host interno y certificado de servidor emitido por la autoridad de certificación de la corporación, para servir el portal por HTTPS, y el `redirect_uri` del cliente OIDC registrado contra ese mismo nombre | Infraestructura | Decisión del stakeholder (sección 5); CON-010, SS-I-03 |
| P6 | Rutas de red abiertas: puestos → servidor de aplicaciones (443); servidor de aplicaciones → PostgreSQL (5432), → Keycloak (443), → AD (636). Ninguna ruta desde fuera de la red | Infraestructura | CON-010; caminos C1 a C6 de la sección 3.2 |
| P7 | Copia de seguridad de la instancia de PostgreSQL, con restauración verificada | Infraestructura, por escrito (CON-020) | CON-020 |
| P8 | Un único destino de despliegue: una instancia, sin balanceo ni réplica declarada | Infraestructura | ADR-001, NFR-002 |
| P9 | Datos de zona horaria de Europe/Madrid disponibles en el servidor de aplicaciones y en la instancia de PostgreSQL | Ya presentes en el parque que Infraestructura opera; se comprueban antes de la Puerta 2 | R007, FR-002 |

**P2 y P5 son condiciones del destino, no decisiones pendientes.** El stakeholder declaró el hosting
en Windows Server (CON-007) y el runtime .NET 10 (CON-001), y decidió que el portal se sirva por HTTPS
con certificado de la corporación; que el runtime y el certificado estén puestos es asunto de
Infraestructura y se comprueba antes de la Puerta 2. Ninguna de las dos condiciones añade alcance:
la aplicación no se ejecuta ni se alcanza sin ellas.

**P2 cambia de forma, no de dificultad.** Al fijarse el modelo de alojamiento en Elaboración, el prerrequisito deja de admitir dos lecturas: lo que el nodo necesita es el runtime de ASP.NET Core 10 y, si el sitio va detrás de IIS, su módulo. Ambos forman parte de Windows Server y del runtime publicado, de modo que la condición que STK-003 puso por escrito —ninguna plataforma de tipo nuevo— sigue cumpliéndose.

**Por qué el `redirect_uri` viaja con P5 y no con P3.** El cliente OIDC ya existe y sus credenciales
obran en el equipo (STK-003), pero la dirección de retorno que ese cliente acepta solo puede
expresarse contra el nombre de host con el que el portal se sirve, y ese nombre lo fija Infraestructura
al desplegar y presentar el certificado. El portal no gestiona el cliente ni lo registra (CON-004):
lleva el valor en configuración, nunca en código (CON-014), y la coherencia entre el valor configurado
y el registrado en el cliente se comprueba en la Puerta 2. Un `redirect_uri` que no coincide se
manifiesta como un login que no vuelve, y el portal no puede arreglarlo desde dentro.

**P9 no fija dónde se hace la conversión de hora.** El requisito es que el destino resuelva
Europe/Madrid de forma inequívoca en el mes de octubre (R007); si la conversión ocurre en código o en
la base es la decisión de Elaboration registrada en el Design Model. Lo que el despliegue no puede
descubrir es que el parque no tiene los datos de zona horaria el día de la Puerta 2.

## 5. Restricciones que gobiernan el despliegue

| Restricción | Efecto sobre el despliegue |
|---|---|
| CON-005 | Keycloak y AD son nodos **internos**. La topología de la sección 3 no pone nada del camino del login fuera de la red |
| CON-007 | Windows Server interno, sin nube. El destino es el parque que Infraestructura ya opera |
| CON-010 | Solo se llega desde la red corporativa. No hay despliegue de cara a internet ni regla de firewall publicada |
| HTTPS con certificado de la corporación | El portal se sirve por HTTPS dentro de la red corporativa, con un certificado de servidor emitido por la autoridad de certificación de la corporación. Decidido por el stakeholder |
| CON-003 | PostgreSQL 18, mayor fija y parche flotante, instalado por Infraestructura en el mismo parque |
| CON-008 | La CI compila y prueba; **no despliega** y nunca guarda datos ni credenciales de producción |
| CON-014 | Los valores de conexión a Keycloak y a AD viajan como marcadores en configuración, nunca en código. Infraestructura pone los reales en el despliegue |
| CON-017 | La entrega y el traspaso de operación son el final de Transition; después el portal es de Infraestructura |
| CON-020 | El backup y la restauración no son parte de este proyecto y no aparecen como paso del despliegue |
| CON-018 | No hay migración de datos. El despliegue crea un esquema vacío y no importa el Excel histórico |
| CON-004 | Nada de Keycloak se despliega, se aprovisiona ni se planifica desde aquí |
| CON-019, CON-023 | El diseño a medida se sirve como recurso estático de la propia aplicación; el texto va en español. No hay CDN externa ni fuente tipográfica remota |
| CON-021, FR-002 | La marca se sella en el cliente y se escribe en hora local de Europe/Madrid. El destino debe resolver esa zona sin ambigüedad (P9) |
| SS-D-09 | No se empaqueta nada que cachee en el cliente: sin PWA, sin service worker, sin caché del directorio ni de las noticias |
| CON-009 | Este documento no lleva cifra de esfuerzo ni de gasto. El gasto real se mide por iteración |

## 6. Riesgos que tocan al despliegue

Los riesgos son del Risk List y aquí no se reclasifican ni se renumeran: se lee qué implica cada uno
en el momento de desplegar. No se registra ningún riesgo de disponibilidad, configuración ni
propiedad de Keycloak o de AD (CON-016).

| Riesgo | Cómo se manifiesta en el despliegue | Qué hace esta estrategia al respecto |
|---|---|---|
| R001 | Con datos reales, el directorio del portal muestra huecos donde el sustituto los mostraba rellenos | Se despliega en la Puerta 2 con la validación de CON-015 a la vista; el campo vacío se muestra vacío y no se oculta al compañero (SS-U-08) |
| R002 | El portal entra en servicio y parte de la plantilla sigue con la hoja compartida | No hay material de formación en el alcance. El escenario de primer uso sin instrucción (SS-U-03) es lo único que el portal puede hacer por su parte; la comunicación del cambio es de STK-001 |
| R003 | La Puerta 2 espera a que Infraestructura y RRHH validen contra los sistemas reales | La cola se acota en el Risk List con techo de 14 días, sin estimación y sin fecha proyectada. Si se agota, el remedio es otra iteración y no un hito declarado sin validar |
| R004 | El despliegue real descubre un nombre de atributo LDAP o una forma de claim distinta de la del sustituto | Los valores viven en configuración (CON-014) y el punto que los lee es único (ADR-002, COMP-002/COMP-003): la corrección es de configuración en el despliegue, no de código. Si obliga a tocar código, entra como Change Request |
| R005 | La hora de una marca desplegada no es la del clic por el reloj del puesto | No hay nada que el despliegue pueda hacer: el instante lo sella el cliente (CON-021). La contingencia es UC-009 con su rastro completo |
| R006 | Un molde único de auditoría aplicado al esquema deja el rastro sin valor anterior y motivo donde NFR-003 los exige, o los añade donde no tocan | No hay migración que corrija la forma del esquema después (CON-018, una instalación): la Puerta 1 comprueba el esquema aplicado desde cero contra los dos juegos de campos antes de la Puerta 2 |
| R007 | El informe mensual en CSV escrito en hora local de Europe/Madrid cruza la hora repetida de octubre | El destino debe tener los datos de zona horaria (P9) y la conversión no puede depender de la zona por defecto del servidor. Dónde se resuelve es decisión del Design Model; la Puerta 2 la ejerce sobre el parque real |
| R008 | El diseño a medida trae controles que ningún FR declara y llegan al portal desplegado como alcance no declarado | El despliegue no empaqueta nada adicional por él: el diseño se sirve como recurso estático de la aplicación (CON-019). El control que no trace a un FR es defecto de la pantalla, no un elemento del paquete |

## 7. Flujo de despliegue y las dos puertas de aceptación

```plantuml
@startuml
title Flujo de despliegue del portal — dos puertas de aceptacion, la segunda no la ejecuta el equipo (CON-015, CON-017)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Paquete de la fase: este documento\\nmodo, topologia, entornos, prerrequisitos, restricciones y riesgos;
note right
  Este documento. No hay nada que instalar
  todavia: en Elaboracion no existe artefacto
  entregable, solo el que la CI produce en
  cada corrida sobre los sustitutos.
end note

partition "Elaboration — entorno de desarrollo contra sustitutos" {
  :Emisor OIDC de prueba y directorio de prueba\\ncon puesto y extension vacios (CON-014);
  :El artefacto se ejecuta en el equipo de desarrollo\\nsobre PostgreSQL 18 local;
  :Prueba de arquitectura: UC-001, UC-003, UC-009;
  if (¿los tres casos de uso significativos\\nfuncionan contra los sustitutos?) then (si)
    :Linea base de arquitectura (LCA);
  else (no)
    :Otra iteracion de Elaboration;
    stop
  endif
}

partition "Puerta 1 — sitio de desarrollo" {
  :El equipo verifica el paquete: release del SCM\\ncon su tag, esquema aplicable y configuracion\\nde marcador (CON-014);
  :Los cinco criterios de aceptacion se ejercen\\ncontra los sustitutos (AC-001 a AC-005);
  note right
    Gate interno: lo ejecuta el propio equipo.
    Un fallo aqui es un defecto, no una
    desviacion de entrega.
  end note
  if (¿el paquete se instala desde cero\\nen un entorno limpio de sustituto?) then (si)
    :Paquete declarado instalable;
  else (no)
    :Se corrige el paquete y se repite la puerta;
    stop
  endif
}

partition "Puerta 2 — sitio de instalacion, ejecutada por otros (CON-015, CON-017)" {
  :Infraestructura despliega el release en el parque\\ninterno con los valores reales en configuracion,\\nnunca en codigo;
  :El portal se sirve por HTTPS con el certificado\\nde la corporacion (decision del stakeholder);
  :Infraestructura con RRHH valida contra\\nel Keycloak y el AD reales;
  note right
    Gate de otro dueno. Su cola no la controla el
    equipo y se acota en el Risk List como R003:
    techo de 14 dias, sin estimacion y sin fecha
    proyectada. Si se agota, el remedio es otra iteracion.
  end note
  if (¿la validacion real confirma el comportamiento\\nobservado contra el sustituto?) then (si)
    :Pruebas de aceptacion finales en el sitio real;
    :Entrega y traspaso de operacion a Infraestructura;
    note right
      Ninguna de las dos puertas lleva cifra de esfuerzo
      ni fecha proyectada. El alcance declarado no se
      recorta ni se aplaza para que una puerta cierre.
    end note
  else (no)
    :Hallazgo tratado como entrada de una iteracion,\\nno como defecto de la anterior (R004);
    stop
  endif
}

stop
@enduml
```

### 7.1 Criterios de la Puerta 1 — sitio de desarrollo

La ejecuta el equipo. Su propósito es que la Puerta 2 no se use para descubrir que el paquete no se
instala.

| # | Criterio | Evidencia |
|---|---|---|
| G1.1 | El release existe como tag del SCM y su artefacto se reconstruye desde ese tag | Tag y build de la CI sobre el tag |
| G1.2 | La instalación se hace desde cero sobre una base vacía, sin pasos que solo el equipo conoce | Recorrido de instalación en el entorno limpio de sustitutos |
| G1.3 | La aplicación arranca con los valores de configuración de marcador, sin ninguno en código | Fichero de configuración de marcador (CON-014) |
| G1.4 | Los cinco criterios declarados se ejercen contra los sustitutos | AC-001 a AC-005 ejecutados |
| G1.5 | El directorio de prueba incluye entradas con puesto y extensión vacíos y se muestran vacías | Resultado de UC-003 sobre el sustituto (R001, SS-U-08) |
| G1.6 | El escenario de primer uso sin formación previa se completa | Resultado de SS-U-03 (R002, AC-004) |
| G1.7 | El esquema aplicado desde cero tiene las dos formas de auditoría que NFR-003 exige, sin un molde único | Inspección del esquema y del rastro de una corrección de fichaje frente a una edición de noticia (R006) |
| G1.8 | El informe mensual en CSV resuelve Europe/Madrid sobre un mes que contiene la hora repetida de octubre | CSV generado sobre el sustituto (R007, FR-002) |

### 7.2 Criterios de la Puerta 2 — sitio de instalación

La ejecuta Infraestructura con RRHH; el equipo no está en la puerta. Los criterios son distintos de
los de la Puerta 1 a propósito.

| # | Criterio | Evidencia |
|---|---|---|
| G2.1 | El portal se instala en el parque con los valores reales, puestos en configuración por Infraestructura | Despliegue realizado por Infraestructura |
| G2.2 | El login funciona contra el Keycloak real, con el `redirect_uri` registrado en el cliente coincidente con el nombre de host interno, y el nivel de permiso se deriva de los claims reales | Validación de CON-015 / STK-003 |
| G2.3 | El directorio lee el AD real y los hallazgos de R001 quedan a la vista, sin campos inventados | Validación de CON-015 |
| G2.4 | El portal solo es alcanzable desde la red corporativa (CON-010) | Comprobación de red de Infraestructura |
| G2.5 | El portal se sirve por HTTPS con el certificado emitido por la autoridad de certificación de la corporación | Nombre de host y certificado en uso, comprobados por Infraestructura |
| G2.6 | La copia de seguridad de la instancia está verificada antes de la aceptación | Confirmación escrita de CON-020 |
| G2.7 | Las pruebas de aceptación finales se ejecutan con usuarios reales en el sitio real | AC-001 a AC-005 en producción |

**La Puerta 2 no la cierra el equipo, y por eso no se planifica como trabajo propio.** Su valor está
en que alguien distinto de quien construyó el sistema compruebe que funciona fuera del entorno de
sustitutos. Un retraso suyo se resuelve con otra iteración (R003), nunca declarando cerrado un hito
sin la validación.

## 8. Programa de retroalimentación: la beta

La beta de este proyecto no es una distribución externa: es la **puesta en servicio controlada en el
parque interno**, entre la Puerta 2 y el traspaso de operación.

| Elemento | Decisión | Origen |
|---|---|---|
| Participantes | El equipo de RRHH de STK-001 como usuarios de escritura, y empleados de las **tres oficinas** como usuarios de lectura y fichaje — la adopción se mide sobre los 200 (STK-004) | STK-001, STK-004, BG-003 |
| Mecanismo de retroalimentación | El escenario de primer uso sin instrucción previa, que se ejecuta sin explicar nada al participante | SS-U-03, AC-004 |
| Criterio de éxito | El 80 % de los empleados completa al menos un fichaje sin formación previa (AC-004), y la adopción alcanza el 80 % de los 200 empleados en tres meses (BG-003) | AC-004, BG-003 |
| Cómo se recoge | El fallo de primer uso se registra como defecto de la pantalla de fichaje contra el diseño a medida, no como carencia de formación | R002 |
| Qué no hay | Material de formación, notificaciones al usuario y encuestas: el alcance no los declara | Alcance — exclusiones |
| Límite temporal | La adopción a tres meses se mide **después** del traspaso de operación, con el portal ya en manos de Infraestructura (CON-017). El equipo no la mide ni la persigue | CON-017, BG-003 |

El procedimiento concreto —qué se dice a los participantes, en qué orden y cómo se registra cada
hallazgo— se escribe en Transition, cuando exista algo que probar. Fijarlo hoy sería escribir el guion
de una prueba sobre un producto que todavía se está construyendo.

## 9. Lista de materiales del release (inicial)

Qué contendrá el release del SCM cuando se cree en Transition. Hoy es una lista de deliverables
esperados, no un inventario: los lock files del repositorio serán el inventario real.

| # | Elemento | Estado esperado | Propietario |
|---|---|---|---|
| M1 | Artefacto publicado de la aplicación: los ocho módulos sobre ASP.NET Core 10 | Build de la CI sobre el tag de release | Integrator |
| M2 | Scripts de esquema aplicables sobre una base vacía, en orden | Generados desde el Design Model | Database Designer |
| M3 | Plantilla de configuración con marcadores: issuer, client id, client secret, `redirect_uri`, host LDAP, cuenta de enlace, base DN y cadena de conexión | Con marcadores, nunca con valores reales (CON-014) | Implementer |
| M4 | Notas de entrega del release | Draft en Transition; no existe antes (DC §5.1) | Deployment Manager |
| M5 | Documentación de usuario y guía de operación | En Construction y Transition | Technical Writer |
| M6 | Tag y versión del release | Al crear la release | Configuration Manager |

**Lo que la lista no contiene, y es deliberado.** No hay instalador para terceros, ni scripts de
migración de datos (CON-018), ni material de formación, ni guion de backup y restauración (CON-020), ni
nada de Keycloak (CON-004). Un elemento que aparezca en el release sin estar aquí es alcance que
nadie declaró.

## 10. Decisiones de despliegue, y cuáles siguen abiertas

Inception fijó el rumbo. Elaboración cierra las dos decisiones de despliegue que dependían de que la
arquitectura existiera; las demás siguen esperando al paquete real.

| Decisión | Estado | Fundamento |
|---|---|---|
| **Modelo de alojamiento en el servidor** | **Fijada en Elaboración:** el artefacto publicado se aloja en **IIS con el Módulo ASP.NET Core**, que termina TLS en el puerto 443 con el certificado de la corporación | ADR-001 fija un solo proceso y un solo artefacto, y el Módulo ASP.NET Core es la forma de alojar ese proceso en el parque que Infraestructura ya opera, sin plataforma de tipo nuevo. El mismo artefacto corre sobre Kestrel como servicio de Windows sin cambiar una línea de código: si Infraestructura prefiere esa variante, cambia la configuración del nodo y el prerrequisito P2, no el paquete |
| **Cómo se aplica el esquema** | **Fijada en Elaboración:** los **scripts de esquema viajan en el release** y los aplica Infraestructura sobre la base vacía **antes del primer arranque** de la aplicación | Una sola instalación (CON-018) y un único entorno de ejecución: aplicar el esquema al arrancar daría a la aplicación una credencial de DDL que no necesita en operación, y dejaría el orden de aplicación fuera del control de quien despliega. Con scripts, el fallo de esquema aparece antes de que el portal atienda a nadie, que es lo que la Puerta 1 comprueba en G1.7 |
| Dónde se resuelve Europe/Madrid: conversión en código o en la base de datos | Abierta, y no es de este documento | Es la decisión que hace inequívoco el mes de octubre (R007) y su dueño es el Design Model. El despliegue solo exige que el destino tenga los datos de zona horaria (P9) |
| Formato exacto del artefacto entregable | Transition | Depende de la primera decisión, ya fijada |
| Procedimiento de instalación paso a paso y ventana de ejecución | Transition | Necesita el paquete real y la disponibilidad del parque |
| Contenido de las notas de entrega | Transition | DC §5.1: entran en Transition y no antes |

**Precisión sobre HTTPS.** La decisión del stakeholder fija el transporte (HTTPS con certificado de la
corporación) y el prerrequisito P5 lo pone del lado de Infraestructura. Lo que este documento no fija
es la **terminación** del TLS —si el certificado lo presenta IIS en el servidor de aplicaciones o un
dispositivo delante de él—: es una elección de Infraestructura sobre su parque, no cambia ninguna
decisión de esta estrategia y no altera el camino C1.

**Por qué la topología no se duplica en un modelo aparte.** Tres nodos del parque, dos sistemas
externos que ya opera Infraestructura, un único entorno en ejecución y un solo artefacto: la sección 3
con sus dos tablas agota lo que un modelo de despliegue separado añadiría. No hay balanceador, ni
clúster, ni réplica, ni preproducción con topología distinta que describir, y un segundo documento
repetiría este diagrama y divergiría en cuanto uno de los dos cambiara.

**Lo que queda fuera de este documento porque no es suyo.** El diseño de backup, las herramientas de
restauración, la monitorización y el parcheo son de Infraestructura (CON-017, CON-020). La validación
contra los sistemas reales la hacen personas, no el equipo (CON-015). El contenido de la documentación
de usuario lo escribe el Technical Writer: el Deployment Manager la lee antes del despliegue de
producción, no la redacta.
