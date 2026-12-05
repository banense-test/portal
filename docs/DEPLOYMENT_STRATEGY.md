# Estrategia de despliegue — Portal del Empleado

| Campo | Valor |
|---|---|
| Proyecto | Portal — Cuba Corp |
| Fase e iteración | Elaboration, iteración 3 |
| Fecha | 2026-12-05 |
| Propietario | Deployment Manager |
| Estado | Topología refinada contra el baseline de arquitectura y contra la raíz de composición del incremento. No declara cerrado ningún hito ni ninguna iteración |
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
| 1 | Equipo de desarrollo | SÍ | El equipo de desarrollo | **Sustitutos**: emisor OIDC de prueba y directorio de prueba, más PostgreSQL 18 local (CON-014) | Construir y probar. Todo el trabajo de la fase se hace aquí |
| 2 | CI alojada del proveedor SCM | SÍ | El equipo de desarrollo | Ninguno. Nunca guarda datos ni credenciales de producción y nunca despliega (CON-008) | Build y pruebas automáticas; produce el artefacto |
| 3 | Entorno limpio de sustitutos | No | El equipo de desarrollo | Los **mismos** sustitutos que el entorno 1, levantados desde cero | Puerta 1: comprobar que el paquete se instala sin conocimiento tácito del entorno de desarrollo |
| 4 | Producción, en el parque interno | No | Equipo de Infraestructura (CON-017) | **Reales**: Keycloak y Active Directory (CON-005, CON-006) | Puerta 2, aceptación final y operación |

**Los entornos 3 y 4 no son el mismo con dos nombres.** El entorno 3 lo controla el equipo y usa
sustitutos: sirve para descubrir que el paquete no se instala solo. El entorno 4 lo controla
Infraestructura, usa los sistemas reales y su validación la hacen personas de fuera del proyecto
(CON-015). Una sola puerta en el entorno 4 llegaría con los defectos de instalación mezclados con
los hallazgos de la validación real, y nadie sabría a cuál de los dos culpar.

**El entorno 3 no se levanta aparte del arnés: comparte sus sustitutos.** El emisor OIDC de prueba y
el directorio de prueba con huecos son la misma pieza en los dos entornos, y su propiedad es de la
fase (R009). Un entorno 3 con sustitutos propios sería un segundo juego de marcadores que se
desviaría del primero, y la Puerta 1 dejaría de probar el paquete que la Puerta 2 va a instalar
(CON-014, R004).

## 3. Topología

La topología de Inception era correcta en los nodos y no decía nada de cómo se reparte el producto
dentro del nodo de aplicación. Elaboración la refina contra la vista de implementación del Software
Architecture Document y contra la raíz de composición del incremento: **una solución, un solo proceso
y un solo artefacto** (ADR-001), tres nodos del parque, dos sistemas externos y un cliente que no
instala nada.

```plantuml
@startuml
title Portal del Empleado - topologia de despliegue: un proceso, tres nodos de parque y dos sistemas externos

skinparam shadowing false
skinparam componentStyle rectangle
skinparam noteBackgroundColor #FFFBE6

node "Estaciones de trabajo - 3 oficinas\nChrome y Edge actuales (CON-011)" as WS {
  component "Navegador corporativo\nno se instala nada en el puesto\nSS-I-03" as BROWSER
}

node "Red corporativa de Cuba Corp - unica via de acceso (CON-010)" as CORP {

  node "Parque de Windows Server interno\noperado por Infraestructura (CON-017)" as PARK {

    node "Servidor de aplicaciones - Windows Server (CON-007)" as APPL {
      component "IIS con Modulo ASP.NET Core\ntermina TLS en el puerto 443\ncertificado de la CA corporativa" as IIS
      artifact "Artefacto del release\nun solo proceso con los ocho modulos (ADR-001)\nPortal.Web es la raiz de composicion: registra, no usa" as APPART
      artifact "Configuracion del despliegue\ncuatro familias de claves, todas con valor de marcador (CON-014)\nvalidadas por la raiz de composicion antes de construir" as CFG
    }

    node "Servidor de base de datos" as DBSRV {
      artifact "Scripts de esquema del release\naplicados una vez, en orden (CON-018)" as SCRIPTS
      database "PostgreSQL 18\ninstalado por Infraestructura (CON-003, CON-020)" as PG
    }

    node "Servidor de identidad\nno se despliega aqui" as KCSRV {
      component "Keycloak\nproveedor OIDC interno (CON-004, CON-005)" as KC
    }

    node "Controladores de dominio\nno se administran aqui" as ADSRV {
      component "Active Directory\nsistema de registro (CON-006, CON-013)" as AD
    }
  }
}

node "Proveedor SCM alojado - cadena de herramientas de desarrollo (CON-008)" as SCM {
  component "CI de build y pruebas\nnunca guarda datos ni credenciales\nde produccion y nunca despliega" as CI
  artifact "Release del SCM\ntag y artefacto publicado" as REL
}

BROWSER --> IIS : HTTPS puerto 443\nsolo desde la red interna
IIS --> APPART : modulo ASP.NET Core\nmismo nodo, sin puerto de red
APPART --> CFG : lee y valida las claves\nantes de construir el contenedor
APPART --> PG : TCP puerto 5432\ncredenciales en la configuracion
APPART ..> KC : HTTPS puerto 443 - OIDC\nel redirect no cruza la frontera (CON-005)
APPART ..> AD : LDAPS puerto 636\nsolo lectura (CON-006)
SCRIPTS --> PG : los aplica Infraestructura\nantes de arrancar la aplicacion
CI --> REL : produce
REL ..> APPART : lo instala Infraestructura
REL ..> SCRIPTS : viajan en el mismo release

note right of CFG
  Cuatro familias y no una lista de claves
  sueltas: identidad OIDC, conexion LDAP,
  mapa de atributos de AD y cadena de
  conexion. El conjunto lo fija el arranque
  que valida, no esta tabla.
end note

note right of KCSRV
  Keycloak esta DENTRO de la red corporativa,
  junto a AD. El proyecto no lo despliega, no lo
  aprovisiona y no lo opera (CON-004, CON-005).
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

**El artefacto se cuenta por el número de módulos que la solución tiene, y son los ocho que esta tabla enumera.** ADR-001 fija una solución, un despliegue y un proceso: la raíz de composición de `Portal.Web` registra las implementaciones de los demás módulos, y nada de eso sobrevive al despliegue como servicio aparte. Desplegar cada módulo por separado obligaría a inventar ocho puntos de entrada y ocho configuraciones para una aplicación que atiende a 200 empleados en una intranet, y contradiría el aislamiento entre módulos que el compilador ya impone.

**Keycloak está dentro de la red corporativa, junto a AD.** Una topología que lo colocara en un nodo en la nube contradiría CON-005: es el proveedor de identidad interno de la empresa, el redirect OIDC es una llamada dentro de la red y el login funciona sin línea a internet. El nodo «proveedor SCM alojado» del diagrama es la cadena de herramientas de desarrollo, no un nodo del portal en ejecución (CON-008).

### 3.2 Unidades de despliegue y caminos de comunicación

Cada camino con su protocolo, su puerto y de dónde sale la credencial que lo cruza. Los puertos son los valores que viajan en configuración: Infraestructura confirma los reales al desplegar y la Puerta 2 los ejerce.

| # | Camino | Protocolo y puerto | Qué lo cruza | De dónde sale la credencial | Dirección |
|---|---|---|---|---|---|
| C1 | Navegador → servidor de aplicaciones | HTTPS, 443 | Las peticiones de las páginas y el POST del fichaje | La sesión OIDC del empleado | Solo desde la red interna (CON-010) |
| C2 | IIS → artefacto de aplicación | Módulo ASP.NET Core, sin puerto de red | Todo el tráfico HTTP | — | Dentro del mismo nodo |
| C3 | Aplicación → PostgreSQL | TCP, 5432 | El dato del portal: fichajes, noticias, categoría del trabajador y los dos rastros de auditoría | La cadena de conexión, en la configuración del despliegue | Salida del servidor de aplicaciones |
| C4 | Aplicación → Keycloak | HTTPS, 443 | El redirect OIDC y la validación del token | `Oidc:ClientId` y `Oidc:ClientSecret`, que ya obran en el equipo (STK-003) | Dentro de la red; no cruza la frontera (CON-005) |
| C5 | Aplicación → Active Directory | LDAPS, 636 | Las búsquedas de atributos del directorio, **solo lectura** | `Ldap:BindUser` y `Ldap:BindPassword` | Dentro de la red (CON-006) |
| C6 | Infraestructura → PostgreSQL | TCP, 5432 | Los scripts de esquema del release | La credencial de despliegue que fija Infraestructura | Antes del primer arranque |

**Ninguna credencial de C3, C4 ni C5 se versiona con valor real.** Las tres viajan en configuración con valor de marcador y las pone Infraestructura al desplegar (CON-014). Lo que la topología fija es **qué camino existe y qué clave lo alimenta**, no el valor.

**Lo que no existe como camino, y su ausencia es una decisión.** No hay camino desde internet (CON-010), ni desde el navegador a la base de datos, ni desde el navegador a Keycloak: el redirect lo inicia el servidor y el token lo valida el servidor. Tampoco hay camino de escritura hacia AD (CON-013) ni desde la CI hacia ningún nodo del parque (CON-008).

### 3.3 Las claves de configuración, por familia

El portal necesita configuración para arrancar contra el entorno real, y ningún valor se escribe en código (CON-014, SS-F-06). Lo que este documento declara es **qué familias de claves existen, quién pone el valor y qué manifiesta su ausencia**; el valor mismo lo pone Infraestructura en el despliegue.

| Familia | Claves que la componen | Quién pone el valor real | Qué manifiesta su ausencia |
|---|---|---|---|
| Identidad OIDC (`Oidc:*`) | Authority, ClientId, ClientSecret, RedirectUri, reclamación de grupos y nombre del grupo de RRHH | Infraestructura, sobre el cliente OIDC ya registrado (STK-003, CON-004) | El arranque falla y nombra la clave que falta, para las seis. Un emisor por defecto produciría un portal sin mecanismo de identidad (ADR-007) |
| Conexión LDAP (`Ldap:*` de conexión) | Host, puerto, base DN, cuenta de enlace y contraseña de enlace | Infraestructura, con la cuenta de enlace de solo lectura (CON-013) | Falla el arranque para host, base DN y cuenta de enlace, nombrando la que falta. **No falla para el puerto ni para la contraseña de enlace**: ver el defecto registrado al final de esta sección |
| Mapa de atributos de AD (`Ldap:AttributeMap:*`) | Identificador, nombre, puesto, departamento, oficina, email y extensión | Infraestructura. Es el único sitio donde una divergencia contra el AD real se corrige sin tocar código (ADR-002, R004) | El arranque falla nombrando el atributo sin nombre. Un mapa por defecto devolvería fichas vacías contra el AD real y rellenas contra el sustituto: la forma que toma R004 cuando nadie la detecta |
| Persistencia | La cadena de conexión a PostgreSQL 18 | Infraestructura | Sin cadena no hay base de datos (CON-003) |

**El recuento de claves no se escribe en este documento.** La versión anterior fijaba «siete claves del SAD más la cadena de conexión», y ese número no se sostiene contra su dueño: la tabla de configuración del Software Architecture Document tiene tres filas de `Oidc:*` y cuatro de `Ldap:*`, y varias filas contienen más de una clave —`ClientId` y `ClientSecret` comparten fila, `Host` y `Port` también, `BindUser` y `BindPassword` también, y el mapa de atributos es una fila que contiene siete nombres—. Un recuento escrito aquí envejece en cuanto el arranque cambie, y un despliegue dimensionado por la cifra del documento arranca a medias. Lo que gobierna es la propiedad: **el nodo recibe completas las cuatro familias y el arranque rechaza el conjunto incompleto nombrando la clave ausente.** El conjunto efectivo se lee del arranque y lo ejerce G1.3.

**Una divergencia registrada, con dueño.** El Software Architecture Document enumera siete filas de configuración y el arranque del incremento lee más claves que filas, porque varias filas llevan dos claves y el mapa de atributos lleva siete nombres. Ninguna de las dos superficies es errónea por sí sola —describen granularidades distintas— y la del SAD no se corrige aquí, porque su vista de despliegue es del Software Architect. Lo que este documento fija es que el destino se dimensiona por el arranque, que es lo que la Puerta 2 ejerce.

**Dos claves de la familia LDAP se leen y no se validan, y el defecto es del incremento en revisión.** El arranque valida el host, la base DN y la cuenta de enlace, y falla nombrando la que falta; el puerto y la contraseña de enlace se leen y no se comprueban, y el puerto trae `389` como valor de reserva. Las dos consecuencias aparecen en el despliegue y no en la construcción. Contra el AD real, que se consume por LDAPS en el 636 (C5), una clave de puerto ausente no falla: conecta al 389 en claro, un camino que la Puerta 2 no espera ni ejerce. Una contraseña de enlace ausente tampoco falla en el arranque: el enlace va sin credencial, la búsqueda devuelve vacío en tiempo de ejecución y el directorio muestra fichas sin atributos — que es la forma que toma R004 cuando nadie la detecta, porque el sustituto sí tiene los atributos rellenos. La corrección es del Implementer y no de este documento; lo que el despliegue hace con ella es que P10 entrega la familia completa con valor real y G2.2 y G2.3 la ejercen sobre el Keycloak y el AD reales.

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
| P9 | Datos de zona horaria de Europe/Madrid disponibles en el servidor de aplicaciones y en la instancia de PostgreSQL | Ya presentes en el parque que Infraestructura opera; se comprueban antes de la Puerta 2 | FR-002 |
| P10 | Las cuatro familias de claves de configuración entregadas completas al nodo de aplicación antes del primer arranque, con el valor real de cada una y sin ninguna sustituida por un valor de reserva — el puerto LDAP y la contraseña de enlace incluidas | Infraestructura, con los valores que STK-003 le entrega para el cliente OIDC | CON-014; sección 3.3 |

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

**P10 no repite P3: cierra el paso entre lo que el equipo tiene y lo que el nodo necesita.** Las credenciales del cliente OIDC obran en el equipo de desarrollo y sirven para construir; el nodo de producción necesita además el resto de la familia de identidad —el issuer, la dirección de retorno y el nombre del grupo que eleva el nivel— y las tres familias restantes. P10 declara que llegan completas antes del primer arranque, de modo que el fallo de configuración aparece delante de quien despliega y no delante del empleado. Y nombra explícitamente las dos claves que el arranque no comprueba, porque son las únicas cuya ausencia no se manifiesta como un fallo de arranque.

**P9 no fija dónde se hace la conversión de hora.** El requisito es que el destino resuelva
Europe/Madrid de forma inequívoca en el mes de octubre; si la conversión ocurre en código o en la
base es la decisión de Elaboración registrada en el Design Model. Lo que el despliegue no puede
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

Los riesgos son del Risk List y aquí no se reclasifican, no se renumeran y su ficha no se reproduce:
este documento lee solamente **qué implica cada uno en el momento de desplegar** y qué puerta lo pone
a la vista. Un riesgo de disponibilidad, configuración o propiedad de Keycloak o de AD no se registra
(CON-016).

| Riesgo | Cómo se manifiesta en el despliegue | Qué puerta lo ejerce |
|---|---|---|
| R001 | Con datos reales, el directorio del portal muestra huecos donde el sustituto los mostraba rellenos | G1.5 con el sustituto y G2.3 con el AD real; el campo vacío se muestra vacío y no se oculta al compañero (SS-U-08) |
| R002 | El portal entra en servicio y parte de la plantilla sigue con la hoja compartida | G1.6: el escenario de primer uso sin instrucción. La comunicación del cambio es de STK-001 y no es material del paquete |
| R003 | La Puerta 2 espera a que Infraestructura y RRHH validen contra los sistemas reales | Se acota en el Risk List con techo de 14 días, sin estimación y sin fecha proyectada. Si se agota, el remedio es otra iteración y no un hito declarado sin validar |
| R004 | El despliegue real descubre un nombre de atributo LDAP o una forma de claim distinta de la del sustituto | Los valores viven en configuración (CON-014) y el punto que los lee es único (ADR-002, COMP-002/COMP-003): la corrección es de configuración en el despliegue, no de código. G2.2 y G2.3 la ponen delante |
| R005 | La hora de una marca desplegada no es la del clic por el reloj del puesto | Nada que el despliegue pueda hacer: el instante lo sella el cliente (CON-021). La contingencia es UC-009 con su rastro completo |
| R008 | El diseño a medida trae controles que ningún FR declara | El despliegue no empaqueta nada adicional por él: el diseño se sirve como recurso estático (CON-019). Un control sin origen es defecto de pantalla, no elemento del paquete |
| R009 | Sin proyecto de prueba, emisor OIDC de prueba y directorio de prueba en pie, la Puerta 1 no tiene contra qué ejercer los criterios ni qué sustituto levantar en el entorno 3 | Es **condición de entrada** de la Puerta 1, no una tarea de ella: los criterios G1.4 a G1.6 y G1.8 no se pueden abrir mientras falte la pieza que ejercen |
| R010 | Una clase corregida sin declararlo deja la puerta comprobando un esquema que ya no rige | G1.7 se ejecuta sobre el esquema aplicado desde cero, no sobre la descripción del esquema |
| R011 | Un criterio de esta puerta sin ítem de plan es un criterio que no se ejecuta | Los criterios de G1 y G2 son los que el plan fino de la iteración debe cubrir; la cobertura se verifica contra este documento y no de memoria |
| R012 | Una condición de cierre afirmada en una tabla y no en la comprobación que la sostiene | Cada criterio de G1 y G2 nombra su evidencia y no su intención: se cierra sobre la evidencia, no sobre la fila |

R006 y R007 no figuran en esta tabla y su ausencia es deliberada: su ficha vive en el Risk List, que
es su único dueño, y este documento no reproduce su estado. Lo que sí consta es que las dos
comprobaciones que los cubrían —G1.7, las dos formas de auditoría sobre el esquema aplicado desde
cero, y G1.8, la hora repetida de octubre en el CSV— **siguen siendo criterios de la Puerta 1**, y no
tratamiento de un riesgo: son la prueba de que la decisión de diseño se implementó y viaja en el
paquete.

## 7. Flujo de despliegue y las dos puertas de aceptación

```plantuml
@startuml
title Flujo de despliegue del portal - dos puertas de aceptacion; la Puerta 1 no se abre sin arnes (R009)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Paquete de la fase: este documento - modo, topologia, entornos, prerrequisitos, restricciones y riesgos;
note right
  Este documento. En Elaboracion no existe
  artefacto entregable: solo el que la CI
  produce en cada corrida sobre los sustitutos.
end note

partition "Elaboration - entorno de desarrollo contra sustitutos" {
  :Arnes en pie: proyecto de prueba que la CI ejecuta,\nemisor OIDC de prueba y directorio de prueba con huecos (CON-014, R009);
  :El artefacto se ejecuta en el equipo de desarrollo\nsobre PostgreSQL 18 local;
  :Prueba de arquitectura: UC-001, UC-003, UC-009;
  if (los tres casos de uso significativos\nfuncionan contra los sustitutos?) then (si)
    :Linea base de arquitectura (LCA);
  else (no)
    :Otra iteracion de Elaboration;
    stop
  endif
}

partition "Puerta 1 - sitio de desarrollo" {
  :Entorno 3 limpio, levantado sobre los mismos\nsustitutos que levanta el arnes;
  :El equipo verifica el paquete: release del SCM\ncon su tag, esquema aplicable y configuracion\nde marcador (CON-014);
  :Los cinco criterios de aceptacion se ejercen\ncontra los sustitutos (AC-001 a AC-005);
  note right
    Gate interno: lo ejecuta el propio equipo.
    Un fallo aqui es un defecto, no una
    desviacion de entrega.
  end note
  if (el paquete se instala desde cero\nen un entorno limpio de sustituto?) then (si)
    :Paquete declarado instalable;
  else (no)
    :Se corrige el paquete y se repite la puerta;
    stop
  endif
}

partition "Puerta 2 - sitio de instalacion, ejecutada por otros (CON-015, CON-017)" {
  :Infraestructura despliega el release en el parque\ninterno con los valores reales en configuracion,\nnunca en codigo;
  :El portal se sirve por HTTPS con el certificado\nde la corporacion;
  :Infraestructura con RRHH valida contra\nel Keycloak y el AD reales;
  note right
    Gate de otro dueno. Su cola no la controla el
    equipo y se acota en el Risk List como R003:
    techo de 14 dias, sin estimacion y sin fecha
    proyectada. Si se agota, el remedio es otra iteracion.
  end note
  if (la validacion real confirma el comportamiento\nobservado contra el sustituto?) then (si)
    :Pruebas de aceptacion finales en el sitio real;
    :Entrega y traspaso de operacion a Infraestructura;
    note right
      Ninguna de las dos puertas lleva cifra de esfuerzo
      ni fecha proyectada. El alcance declarado no se
      recorta ni se aplaza para que una puerta cierre.
    end note
  else (no)
    :Hallazgo tratado como entrada de una iteracion,\nno como defecto de la anterior (R004);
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
| G1.0 | El arnés está en pie: proyecto de prueba que la CI ejecuta, emisor OIDC de prueba y directorio de prueba con puesto y extensión vacíos, los mismos que levanta el entorno 3 | Ejecución de CI que corre el proyecto de prueba, y respuesta de los dos sustitutos (CON-014, R009). **Sin G1.0 no se abre ningún otro criterio: no hay contra qué ejercerlos** |
| G1.1 | El release existe como tag del SCM y su artefacto se reconstruye desde ese tag | Tag y build de la CI sobre el tag |
| G1.2 | La instalación se hace desde cero sobre una base vacía, sin pasos que solo el equipo conoce | Recorrido de instalación en el entorno 3 |
| G1.3 | La aplicación arranca con las cuatro familias de configuración en valor de marcador —identidad OIDC, conexión LDAP, mapa de atributos de AD y cadena de conexión— y falla de forma explícita nombrando la clave ausente cuando se retira cualquiera de las obligatorias | Fichero de configuración de marcador (CON-014) y arranque fallido tras retirar una clave de cada familia. El conjunto que se comprueba es el que el arranque exige, no una lista escrita en este documento (sección 3.3). Las dos claves de la familia LDAP que el arranque no valida constan como defecto del incremento en esa misma sección y no se acreditan aquí |
| G1.4 | Los cinco criterios declarados se ejercen contra los sustitutos | AC-001 a AC-005 ejecutados |
| G1.5 | El directorio de prueba incluye entradas con puesto y extensión vacíos y se muestran vacías | Resultado de UC-003 sobre el sustituto (R001, SS-U-08) |
| G1.6 | El escenario de primer uso sin formación previa se completa | Resultado de SS-U-03 (R002, AC-004) |
| G1.7 | El esquema aplicado desde cero tiene las dos formas de auditoría que NFR-003 exige, sin un molde único | Inspección del esquema aplicado y del rastro de una corrección de fichaje frente a una edición de noticia |
| G1.8 | El informe mensual en CSV resuelve Europe/Madrid sobre un mes que contiene la hora repetida de octubre | CSV generado sobre el sustituto (FR-002, P9) |

**G1.7 y G1.8 se ejecutan sobre el esquema aplicado y sobre el CSV producido, no sobre la descripción
que de ellos hace el Design Model.** R010 nombra exactamente ese modo de fallo: una lectura que
confirma el documento y deja la puerta sin comprobar lo desplegado.

### 7.2 Criterios de la Puerta 2 — sitio de instalación

La ejecuta Infraestructura con RRHH; el equipo no está en la puerta. Los criterios son distintos de
los de la Puerta 1 a propósito.

| # | Criterio | Evidencia |
|---|---|---|
| G2.1 | El portal se instala en el parque con los valores reales de las cuatro familias, puestos en configuración por Infraestructura | Despliegue realizado por Infraestructura (P10) |
| G2.2 | El login funciona contra el Keycloak real, con el `redirect_uri` registrado en el cliente coincidente con el nombre de host interno, el nivel de permiso derivado de los claims reales **y la audiencia del token validada antes de derivarlo** | Validación de CON-015 / STK-003. La audiencia es el control que `Implementation Model#F12` nombra, y sin ella el nivel privilegiado se alcanza con un token emitido para otro cliente del realm |
| G2.3 | El directorio lee el AD real y los hallazgos de R001 quedan a la vista, sin campos inventados | Validación de CON-015 |
| G2.4 | El portal solo es alcanzable desde la red corporativa (CON-010) | Comprobación de red de Infraestructura |
| G2.5 | El portal se sirve por HTTPS con el certificado emitido por la autoridad de certificación de la corporación | Nombre de host y certificado en uso, comprobados por Infraestructura |
| G2.6 | La copia de seguridad de la instancia está verificada antes de la aceptación | Confirmación escrita de CON-020 |
| G2.7 | Las pruebas de aceptación finales se ejecutan con usuarios reales en el sitio real | AC-001 a AC-005 en producción |

**G2.2 comprueba tres cosas y no una, y las tres son del token.** Que el login vuelve, que vuelve al
nombre de host correcto y que el nivel de permiso sale de un token validado —con su audiencia— y no
de nada que el cliente pueda escribir. Las tres se ejercen a la vez que AC-001, porque un fichaje de
un empleado sin nivel de RRHH y una publicación de un administrador son los dos extremos del mismo
control.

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
| M3 | Plantilla de configuración con marcadores para las cuatro familias de la sección 3.3: identidad OIDC, conexión LDAP, mapa de atributos de AD y cadena de conexión | Con marcadores, nunca con valores reales (CON-014). Sin valores de reserva en las claves obligatorias | Implementer |
| M4 | Notas de entrega del release | Draft en Transition; no existe antes (DC §5.1) | Deployment Manager |
| M5 | Documentación de usuario y guía de operación | En Construction y Transition | Technical Writer |
| M6 | Tag y versión del release | Al crear la release | Configuration Manager |

**Lo que la lista no contiene, y es deliberado.** No hay instalador para terceros, ni scripts de
migración de datos (CON-018), ni material de formación, ni guion de backup y restauración (CON-020), ni
nada de Keycloak (CON-004). Un elemento que aparezca en el release sin estar aquí es alcance que
nadie declaró.

## 10. Decisiones de despliegue, y cuáles siguen abiertas

Inception fijó el rumbo. Elaboración cerró las decisiones de despliegue que dependían de que la
arquitectura existiera; las demás siguen esperando al paquete real.

| Decisión | Estado | Fundamento |
|---|---|---|
| **Modelo de alojamiento en el servidor** | **Fijada:** el artefacto publicado se aloja en **IIS con el Módulo ASP.NET Core**, que termina TLS en el puerto 443 con el certificado de la corporación | ADR-001 fija un solo proceso y un solo artefacto, y el Módulo ASP.NET Core es la forma de alojar ese proceso en el parque que Infraestructura ya opera, sin plataforma de tipo nuevo. El mismo artefacto corre sobre Kestrel como servicio de Windows sin cambiar una línea de código: si Infraestructura prefiere esa variante, cambia la configuración del nodo y el prerrequisito P2, no el paquete |
| **Cómo se aplica el esquema** | **Fijada:** los **scripts de esquema viajan en el release** y los aplica Infraestructura sobre la base vacía **antes del primer arranque** de la aplicación | Una sola instalación (CON-018) y un único entorno de ejecución: aplicar el esquema al arrancar daría a la aplicación una credencial de DDL que no necesita en operación, y dejaría el orden de aplicación fuera del control de quien despliega. Con scripts, el fallo de esquema aparece antes de que el portal atienda a nadie, que es lo que G1.7 comprueba |
| **Qué configuración recibe el nodo** | **Fijada como propiedad:** las cuatro familias de la sección 3.3, completas y con valor real o de marcador; el arranque rechaza el conjunto incompleto nombrando la clave ausente. **El recuento no se fija aquí** | El conjunto lo define el arranque que valida, no una tabla de este documento: un recuento escrito envejece contra su dueño. Lo ejerce G1.3 |
| **Quién valida la audiencia del token** | **Fijada:** el servidor, antes de derivar de los claims cualquier nivel de permiso; el cliente no participa en la decisión | El nivel de permiso de RRHH sale de un claim, y un token emitido para otro cliente del realm lleva claims igual de válidos. La comprobación es del manejador OIDC del servidor y la ejerce G2.2 sobre el Keycloak real |
| Dónde se resuelve Europe/Madrid: conversión en código o en la base de datos | Abierta, y no es de este documento | Es la decisión que hace inequívoco el mes de octubre y su dueño es el Design Model. El despliegue solo exige que el destino tenga los datos de zona horaria (P9) |
| Formato exacto del artefacto entregable | Transition | Depende de la primera decisión, ya fijada |
| Procedimiento de instalación paso a paso y ventana de ejecución | Transition | Necesita el paquete real y la disponibilidad del parque |
| Contenido de las notas de entrega | Transition | DC §5.1: entran en Transition y no antes |

**Precisión sobre HTTPS.** La decisión del stakeholder fija el transporte (HTTPS con certificado de la
corporación) y el prerrequisito P5 lo pone del lado de Infraestructura. Lo que este documento no fija
es la **terminación** del TLS —si el certificado lo presenta IIS en el servidor de aplicaciones o un
dispositivo delante de él—: es una elección de Infraestructura sobre su parque, no cambia ninguna
decisión de esta estrategia y no altera el camino C1.

**Por qué la topología no se duplica en un modelo aparte.** El disparador del Deployment Model no se ha cumplido para este proyecto y su decisión consta en el Development Case: tres nodos del parque, dos sistemas externos que ya opera Infraestructura, un único entorno en ejecución y un solo artefacto. La sección 3 con sus tablas agota lo que un modelo de despliegue separado añadiría —no hay balanceador, ni clúster, ni réplica, ni preproducción con topología distinta que describir— y un segundo documento repetiría este diagrama y divergiría en cuanto uno de los dos cambiara.

**Lo que queda fuera de este documento porque no es suyo.** El diseño de backup, las herramientas de restauración, la monitorización y el parcheo son de Infraestructura (CON-017, CON-020). La validación contra los sistemas reales la hacen personas, no el equipo (CON-015). El contenido de la documentación de usuario lo escribe el Technical Writer: el Deployment Manager la lee antes del despliegue de producción, no la redacta.
