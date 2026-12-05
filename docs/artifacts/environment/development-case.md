## Document Control
- **Phase:** Elaboración
- **Status:** Adaptación vigente para Elaboración, iteración 3
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
## Tailoring Overview
### Base y alcance de esta adaptación

Este Development Case declara **únicamente los deltas** del proyecto Portal sobre la línea base IARI del Development Case. El roster de 26 roles, los 16 artefactos CORE con su propietario y los 6 OPTIONAL con su condición de disparo son los de la línea base: no se reproducen aquí, no se reasignan y no se omiten. Reasignar la propiedad de un CORE, suprimir un CORE o fusionar dos roles sería una redefinición del proceso, no una adaptación, y este documento no la hace.

### Registro de decisiones de adaptación

| # | Decisión | Delta declarado | Fundamento |
|---|---|---|---|
| 1 | Business Modeling **inactiva** en todas las fases | El Business Process Analyst no trabaja; su fila de intensidad no aplica | El portal sustituye tres rutinas manuales por tres funciones para una sola organización. Nada del alcance declarado modela ni reingenieriza un proceso de negocio. Reevaluado al abrir Elaboración iteración 3: los dos veredictos de la clasificación siguen sin moverse. |
| 2 | `real-time-system = false` | El Capsule Designer no trabaja | No hay plazo duro ni comportamiento concurrente dirigido por eventos: el cliente sella el fichaje (CON-021), la cola de reintento vive en el navegador y no se sincroniza con nada (FR-011, ADR-003) y el informe mensual es una consulta (FR-002). |
| 3 | **Data Model NO disparado** | El Database Designer trabaja, pero su salida es una sección del **Design Model**; no hay artefacto Data Model | Recontadas las entidades sobre la tabla de traza del Design Model persistido: **cinco clases de entidad se persisten** —`ACL-012`, `ACL-016`, `ACL-020`, `ACL-021`, `ACL-022`— y `CLS-030` deriva de esas cinco y sólo de esas cinco, que es el mapeo que lo confirma. Las demás se componen o proyectan en lectura. Cinco está por debajo del umbral de diez, el sistema no es centrado en datos y no hay migración (CON-018). Un Data Model aparte duplicaría el Design Model y crearía la tabla de empleados que CON-012 prohíbe. **La propiedad del CORE no se reasigna**: lo que no se produce es el OPTIONAL, no el trabajo del rol. |
| 4 | **Deployment Model NO disparado** | La topología es la vista de despliegue del **Software Architecture Document**, con sus dos tablas de nodos y de claves de configuración | La topología declarada es un parque interno de Windows Server con PostgreSQL sobre él, más dos sistemas externos que ya opera Infraestructura (CON-005, CON-017), y **un único entorno en ejecución**. No hay balanceador, ni clúster, ni réplica, ni preproducción con topología distinta que describir. |
| 5 | **Test Plan NO disparado** | El alcance de prueba de cada iteración lo fija el **Iteration Plan**; el resultado lo informa el **Test Evaluation Summary**, que es CORE | NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. No hay entrega formal, contrato de pruebas ni auditoría regulatoria que exija un plan de prueba separado. |
| 6 | Ningún artefacto OPTIONAL disparado | Las seis condiciones se reevalúan en «Optional Artifact Triggers» y ninguna se cumple; el conjunto registrado para esta iteración es vacío | Ninguno de los seis hechos que las disparan está presente en el alcance declarado. La reevaluación **no hereda el veredicto de la iteración anterior**: los disparadores se recomprueban contra los artefactos persistidos, y el del Architectural Proof-of-Concept se recomprobó contra los **doce** riesgos del registro —diez vigentes y dos retirados— y no contra los diez que nombraba la tabla precedente. |
| 7 | Idioma del proyecto: **español** | Todo artefacto y todo texto de interfaz en español; el diseño a medida se implementa con su texto en español | CON-023 |
| 8 | Sustitutos primero | Ninguna disciplina trabaja contra el Keycloak ni el AD reales; el directorio de prueba lleva puesto y extensión vacíos desde la primera ejecución | CON-014, R001 |
| 9 | Autoridad del diseño de entrada | El trabajo de UI implementa `docs/inputs/employee-portal-design.html`; no se rediseña su capa visual; un control que no cite FR ni restricción se registra con su origen y no se eleva a requisito | CON-019, R008 |
| 10 | Política de versiones formalizada | .NET 10 y ASP.NET Core Razor Pages 10 como objetivo de framework; PostgreSQL mayor 18 fija con parche flotante; los cuatro paquetes de la arquitectura anclados en su línea 10.0.0 | CON-001, CON-002, CON-003 |
| 11 | **Las convenciones de código y de prueba están establecidas** | `docs/CONTRIBUTING.md` publica lo que la arquitectura fija: los ocho módulos y la dirección de sus dependencias, **las seis reglas de dependencia `R1` a `R6` con la comprobación que la arquitectura fija para cada una**, los dos tipos de auditoría, el instante sin ambigüedad y sus dos únicos puntos de conversión, la idempotencia, la proyección sin copia, la frontera de identidad y los escenarios mínimos de prueba | El Software Architecture Document fija esas convenciones en su vista de implementación, en sus guías de diseño y en `ADR-007`. Este documento las **referencia por ruta**; no las reproduce. |
| 12 | Sin desviación de intensidad | Se confirma la matriz canónica tal cual; no se solicita ninguna desviación | Ningún riesgo declarado justifica otro nivel, y una desviación sólo la concede el stakeholder. |
| 13 | **Dos reglas de cierre adoptadas por este proceso** | (a) Toda tabla que enumere o cuente elementos de un registro ajeno se **recompone contra ese registro** antes de persistir; (b) toda propiedad que el alcance expresa como negación se verifica con **el caso que intenta lo prohibido**, nunca buscando el nombre delator en el árbol | (a) El Review Coordinator elevó al tablero de Configuration and Change Management un patrón sistémico con cinco claves de esta clase: la tabla derivada se recompone de memoria al reescribir el documento vecino. (b) `ADR-007` fija cómo se cierra el nivel de permiso: con un caso que envía el valor de cabecera y exige nivel empleado, no con la ausencia del nombre en el código; `SS-R-09` prohíbe la lectura como sustituto de la ejecución. |
| 14 | **Un contrato que cambia baja a sus consumidores en el mismo turno** | Quien cambia lo que una operación entrega o recibe localiza en ese turno los artefactos que declaran ese contrato o construyen contra él —Design Model, tabla de traza, árbol, prueba— y los corrige; las aristas de traza de la operación cambiada se recorren y se marcan las que dejen de ser ciertas | Es la tercera aparición de la misma clase: un contrato cambia y el dueño de las aristas que apuntan a él no lo revisa. `ADR-008` cambió lo que `INT-002` entrega y el Design Model siguió declarando el contrato anterior, con dos caras registradas por separado —`Design Model#F2` y `Use-Case Model#F3`— y una sola causa. La regla que lo cierra está en «Guidelines and Procedures». |
| 15 | **La guía reproduce las reglas numeradas de su fuente, no una paráfrasis propia** | Una regla de `docs/CONTRIBUTING.md` que cite una sección del Software Architecture Document reproduce el número y el contenido que esa sección fija; una convención adicional se publica donde su propia fuente la establece | `docs/CONTRIBUTING.md` §4.3 citaba la vista de implementación y llevaba seis reglas que no eran las `R1` a `R6` que esa vista numera, de modo que la comprobación 2 de §5 verificaba un conjunto que la arquitectura no fija y no cubría `R2`, `R5` ni `R6`. Una regla parafraseada no es una regla citada: se desincroniza de su fuente sin que nadie la cambie. |

### Flujo de la adaptación

Las tres actividades del entorno no ocurren una sola vez: la primera es única, la segunda se repite cada iteración y la tercera es continua mientras el proyecto construye.

```plantuml
@startuml
title Development Case — flujo de trabajo de adaptación (Environment, tres bloques de actividad)

skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam ActivityBackgroundColor #F5F5F5

start
:Leer el modelo declarado del Work Order\n(FR, NFR, STK, CON, BG, R, AC);

partition "1. Preparar el proyecto — una vez" {
  :Evaluar la organización actual:\nroster de 26 roles, madurez de proceso,\nentorno de CI del proveedor SCM, CON-008;
  :Identificar las brechas entre el estado\nactual y las capacidades que el proceso exige;
  if (¿el disparador de un OPTIONAL se cumple\ncontra los hechos del proyecto?) then (sí)
    :Registrar el OPTIONAL como disparado\n(record_optional_artifact_triggers);
  else (no)
    :Registrar el OPTIONAL como no disparado\n[OMITTED en el artefacto];
  endif
  :Fijar la clasificación §4 y §10\n(record_dc_classification);
  :Formalizar la política de versiones\ndeclarada por el stakeholder\n(record_version_policy);
}

partition "2. Preparar la iteración — cada iteración" {
  :Comprobar que el Development Case\nsigue siendo cierto para esta iteración;
  repeat
    :Aplicar los hallazgos del Review Record\ny los Change Request aprobados;
    :Reevaluar los disparadores de OPTIONAL\n(un CR puede hacer que uno nuevo se cumpla);
    :Reescribir la sección afectada en el sitio;
  repeat while (¿queda una sección desactualizada?)
  :Publicar el Development Case revisado;
}

partition "3. Soportar durante la iteración — continuo" {
  :Responder consultas de proceso de los roles;
  if (¿la consulta revela una carencia del proceso?) then (sí)
    :Anotar la carencia para la revisión\nde la próxima iteración;
  else (no)
  endif
  if (¿bloquea el trabajo de un rol?) then (sí)
    :Escalar de inmediato al stakeholder\no al dueño del artefacto que falte;
  else (no)
  endif
}

stop

note right
  Ninguna de las tres salidas toca
  docs/CONTRIBUTING.md ni las
  configuraciones de herramientas:
  son de sus dueños.
end note
@enduml
```

### Línea base de la organización

Lo que esta sección describe es la organización a la que el proceso sirve —roles activos, capacidades y brecha—, no el estado de ningún fichero de herramienta: eso es de su dueño.

**Roster y trabajo real.** De los 26 roles, 24 tienen trabajo posible en este proyecto; el Business Process Analyst y el Capsule Designer no trabajan (decisiones 1 y 2). Cada rol es un agente, y el trabajo se reparte en varias iteraciones por fase.

**Madurez de proceso.** El proyecto parte sin proceso propio: la línea base IARI es lo único definido, y lo que este documento fija es el delta. Un rol que llegue nuevo se orienta por `docs/CONTRIBUTING.md` —que es el contrato de contribución— y por este documento.

**Lo que las fases han revelado sobre esta organización**, y que no se sabía antes:

1. **El trabajo se concentra en Analysis & Design, y con razón.** Es la disciplina Critical de Elaboración y es donde el proyecto se juega el resultado: 23 clases de análisis, 47 clases de diseño, 11 interfaces y 5 realizaciones. La consecuencia de proceso es que **el resto de disciplinas consume el Design Model en vez de producir su propio artefacto**, y por eso tres de los seis OPTIONAL se reevalúan contra lo que ese documento ya contiene y no contra una estimación de lo que contendría.
2. **El defecto de proceso de esta organización es de lectura cruzada, no de redacción.** Los hallazgos se concentran en los documentos que más se reescriben, y las clases de defecto que los producen no se detectan releyendo el propio texto. La respuesta de proceso no es más ceremonia: es la comprobación previa a persistir que esta sección de directrices fija, que se aplica en el mismo turno y cuesta una línea.
3. **La superficie de artefactos vivos de esta fase es mayor que la de Inception** —el Design Model y el Software Architecture Document se releen enteros por varios roles—, y es la razón por la que la política de medición insiste en preservar lo que ningún hallazgo alcanza: reescribir un documento que se lee entero es el gasto que crece sin que el hito pase.
4. **Un árbol que compila y no ejecuta prueba alguna produce un verde indistinguible de «las pruebas pasan».** El defecto más caro de la fase no fue de contenido sino de verificación: una propiedad de seguridad que se daba por cumplida porque su nombre no aparecía donde no debía, y un trabajo llamado «Pruebas» que informaba de éxito sin ejecutar ninguna. La respuesta de proceso es la regla de la negación —una propiedad que prohíbe algo se verifica con el caso que lo intenta— y la regla de la CI publicada en `docs/CONTRIBUTING.md` §3.
5. **Un contrato puede cambiar en un documento y no bajar a quien lo compila.** La fase lo registró dos veces con la misma causa: `ADR-008` cambió lo que `INT-002` entrega y el Design Model siguió declarando el contrato anterior, de modo que un Implementer que escritura contra esa firma reproduce la violación que la decisión elimina. La causa es de intervalo, no de redacción: el documento que decide y el documento que declara la firma son de roles distintos y nadie cruza los dos. La respuesta es la decisión 14.
6. **Una convención parafraseada deja de ser una convención citada.** La guía de contribución citaba la vista de implementación y llevaba seis reglas que no eran las `R1` a `R6` que esa vista numera, así que la comprobación de la revisión verificaba un conjunto que la arquitectura no fija y no cubría tres de sus reglas. La causa es que la guía se escribió desde la fuente y después la fuente cambió su numeración sin que la paráfrasis se moviera. La respuesta es la decisión 15.

Las cuatro capacidades que el proceso debe aportar a esta organización, y que gobiernan toda la adaptación:

1. **Se trabaja contra sustitutos, nunca contra los sistemas reales.** El emisor OIDC y el directorio se configuran con marcadores y se prueban contra sustitutos que el equipo controla (CON-014). Un proceso que no imponga esa regla deja al equipo bloqueado esperando a sistemas que no opera — con el matiz que `ADR-007` añade: el sustituto es el emisor, nunca el validador.
2. **La capa visual ya está fijada por una entrada con autoridad.** El diseño a medida de `docs/inputs/employee-portal-design.html` es obligatorio y manda sobre la capa visual, no sólo sobre la estructura (CON-019). No hay un hueco de UX que el proceso deba cerrar antes de implementar.
3. **El vocabulario del dominio no es especializado.** Fichaje, noticia, departamento, oficina y extensión son español de oficina corriente; los dos términos que sí exigen precisión —categoría del trabajador y noticia destacada— quedan fijados por el alcance declarado (FR-010, FR-008).
4. **La validación contra el Keycloak y el AD reales la hacen personas de fuera del proyecto** —Infraestructura con RRHH— antes del cierre de Elaboration (CON-015). Es un gate de otro dueño: no se planifica como trabajo del equipo.

La brecha que esta adaptación cubre: el proceso que este equipo puede seguir de verdad es **ligero en casi todo** —sin modelado de proceso de negocio, sin sistema de tiempo real, sin migración, sin modelo de datos propio, sin plan de prueba separado— y **estricto exactamente en dos puntos**, que son donde el proyecto se juega el resultado: la trazabilidad de auditoría con autor y marca de tiempo en dos formas distintas (NFR-003, ADR-004) y la marca de tiempo del fichaje enviada por el cliente con su reintento idempotente de hasta cinco minutos (CON-021, CON-022, FR-011, AC-005). Ni un punto más de ceremonia que esos dos.

**Lo que esta iteración añade a la brecha, y no cambia su forma.** Las dos lecciones nuevas —un contrato sin bajar y una regla parafraseada— no piden más ceremonia: piden una comprobación que se aplica en el turno de quien ya está escribiendo y que cuesta abrir un registro o una sección vecina. La disciplina del proceso sigue siendo la misma: ligero en todo, estricto sólo donde el proyecto se juega el resultado, y ahora también en la frontera entre el documento que decide y el que compila.

## Disciplines and Intensity
- **Intensidad: la de la matriz canónica, confirmada sin desviación**, para las ocho disciplinas activas — Requirements, Analysis & Design, Implementation, Test, Deployment, Configuration & Change Management, Project Management y Environment. En Elaboration eso es Requirements **High**, Analysis & Design **Critical**, Implementation **Medium**, Test **Medium**, Deployment **Low**, Configuration & Change Management **Medium**, Project Management **Medium** y Environment **Medium**. No se solicita desviación al stakeholder.
- **INACTIVA: Business Modeling**, en todas las fases («Registro de decisiones de adaptación», decisión 1). Su fila de la matriz no aplica porque la disciplina no se ejecuta.
- **Discovery** no aplica: el proyecto no se construye sobre un sistema existente.
- El **Capsule Designer** no trabaja (`real-time-system = false`).
- El **Database Designer trabaja**, y su salida es una sección del Design Model: el disparador de Data Model no se cumple y su propiedad del CORE no se reasigna.

El diagrama es de fase y no de iteración: las etapas de una disciplina en Elaboración son las mismas en toda la fase, y una figura que se titulara con el número de iteración quedaría vencida al abrir la siguiente sin que nada de su contenido hubiera cambiado.

```plantuml
@startuml
title Portal - Elaboracion: etapas por disciplina y entregas (intensidad segun matriz canonica)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
partition "1 - Requirements (High)" {
  :System Analyst\nUse-Case Specification\nUse-Case Model - Supplementary Specification;
  :Requirements Specifier\nUse-Case Detail y umbrales de NFR;
  :User Interface Designer\nUse-Case Storyboard;
}
partition "2 - Analysis and Design (Critical) + Environment (Medium)" {
  :Software Architect\nArchitecture Baseline y ADR-007;
  :Designer\nAnalysis Classes - Design Model;
  :User Interface Designer\nBoundary Classes y mapa de navegacion;
  :Process Engineer\nDevelopment Case - docs/CONTRIBUTING.md;
}
partition "3 - Implementation (Medium) + Project Management (Medium)" {
  :Implementer\narquitectura ejecutable - Implementation Model en el SCM;
  :Code Reviewer\nrevision de codigo de los mecanismos arquitectonicos;
  :Software Architect\nArchitecture Baseline Gate;
  :Integrator\nbuild de arquitectura y arnes de prueba;
  :Project Manager\nplanificacion de Elaboracion - Iteration Plan - Risk List;
}
partition "4 - Test (Medium) + Deployment (Low)" {
  :Test Designer\ncasos de prueba;
  :Tester\nejecucion de la prueba de arquitectura;
  :Test Analyst\nideas de prueba y analisis de cobertura;
  :Test Manager\nTest Evaluation Summary;
  :Deployment Manager\ntopologia de despliegue como seccion del SAD;
}
partition "5 - Configuration and Change Management (Medium)" {
  :Configuration Manager\nlinea base de arquitectura;
  :Change Control Manager\nChange Request;
}
partition "Revision de hito - LCA" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :Review Coordinator;
}
stop

legend right
  Etapas que esta fase NO ejecuta, y el veredicto registrado
  que lo decide - no es omision:
  Business Modeling: business-process-led = false.
  Capsule Designer: real-time-system = false.
  Database Designer / Data Model: disparador no cumplido;
  la persistencia se especifica en el Design Model.
  Deployment Manager / Deployment Model: disparador no
  cumplido; la topologia vive en la vista de despliegue del SAD.
  Test Manager / Test Plan: disparador no cumplido; el Iteration
  Plan fija el alcance de prueba y el Test Evaluation Summary lo informa.
endlegend
@enduml
```

### Consecuencias operativas por disciplina

| Disciplina | Delta operativo en este proyecto |
|---|---|
| Requirements | Diez casos de uso, uno por proceso declarado. Los cuatro especificados primero —UC-001, UC-003, UC-004 y UC-009— son los que la arquitectura consume primero; el resto se detalla en Elaboración. Un mecanismo transversal —el reintento del fichaje, el aviso de sin conexión— no es un caso de uso: vive en la Supplementary Specification y se incluye desde UC-001, UC-002 y UC-003. |
| Analysis & Design | Sin Data Model: el dato persistido es pequeño y vive en el Design Model, cuyo dueño de persistencia es el Database Designer. La vista de despliegue sitúa Keycloak y AD dentro de la red corporativa (CON-005); el dato del empleado no se copia a la base de datos (CON-012). La auditoría se especifica en **dos tipos y dos operaciones**, no en un molde con campos opcionales (`ADR-004`). |
| Implementation | Los sustitutos se configuran, nunca se codifican (CON-014); siete claves de configuración y ninguna versionada con valor real. Ocho módulos y una dirección de dependencias que el compilador impone. **El emisor es lo sustituible y la validación del token no** (`ADR-007`): ninguna clase del portal hace de usuario. La CI del proveedor aloja build y pruebas, nunca datos ni credenciales de producción, y nunca despliega (CON-008). |
| Test | Cada iteración incluye, como mínimo: escenario de corte de red con reintento hasta cinco minutos, marca del cliente y rechazo de duplicados (AC-005, CON-021, CON-022); escenario de primer uso sin formación previa (AC-004, R002); medición de carga de página y de la operación de fichar contra los umbrales declarados (NFR-001); y la noche del cambio de hora de octubre con dos marcas en la hora repetida (R007). Todo contra sustitutos. Las cuatro propiedades de AC-005 se prueban por separado. **Toda propiedad expresada como prohibición lleva el caso que la intenta.** |
| Deployment | `docs/DEPLOYMENT_STRATEGY.md` es del Deployment Manager y este documento lo referencia por ruta. La topología que importa es el parque interno de Windows Server con PostgreSQL sobre él, más los dos sistemas externos que ya opera Infraestructura (CON-005, CON-017). Un solo entorno: no hay preproducción con topología distinta. |
| Configuration & Change Management | `docs/BRANCHING_STRATEGY.md` es del Configuration Manager. El ledger de Change Request del CCM y las issues del SCM conviven: la issue lleva el estado vivo, el ledger la lista abierta y se republica en la iteración en la que el CCM trabaja. La línea base de arquitectura es la primera etiqueta del proyecto: en Inception no hubo ninguna. |
| Project Management | R001 y R002 se adoptan con su identificador y su magnitud declarados; los riesgos que levante el equipo se numeran R003 en adelante. El gate humano de CON-015 se acota en el Risk List, no en el plan, con techo de 14 días de cola y sin estimación ni fecha proyectada. **Una tabla derivada de un registro ajeno se recompone contra ese registro**, y la cifra de una fase cerrada no se suma dos veces. |
| Environment | Este documento y `docs/CONTRIBUTING.md`; revisión de la adaptación al abrir cada iteración y soporte continuo durante ella. |

### Cómo se integra la experiencia de cada disciplina

El contenido de directriz que depende de una disciplina lo aporta su experto y este documento lo integra cuando llega; no se escribe por iniciativa del Process Engineer. Lo que llegó y dónde vive:

| Disciplina | Qué estableció su experto | Dónde se publica |
|---|---|---|
| Analysis & Design | La vista de implementación, las guías de diseño, las **seis reglas de dependencia `R1` a `R6`** con la comprobación que la arquitectura fija para cada una, `ADR-007` sobre la frontera de identidad y `ADR-008` sobre lo que el contrato entrega a la capa visual | `docs/CONTRIBUTING.md` §4.1 a §4.9 y §4.11, cada una citando su sección del Software Architecture Document |
| Test | Los cuatro escenarios mínimos por iteración, la separación de las dos formas de auditoría y el caso de la hora repetida | `docs/CONTRIBUTING.md` §4.10 |
| User Interface Designer | Las cuatro propiedades de accesibilidad de `SS-U-15` y la autoridad del diseño a medida sobre la capa visual | `docs/CONTRIBUTING.md` §4.8 |
| Configuration & Change Management | El contrato de etiquetas y ramas | `docs/CONTRIBUTING.md` §2 y §3 |

**Las reglas numeradas se reproducen con el número y el contenido de su fuente.** `R1` a `R6` son de la vista de implementación del Software Architecture Document, y la guía de contribución las cita conservando su numeración y la comprobación que esa vista fija para cada una. Una regla que la guía enunciara con su propio número y su propia paráfrasis verificaría un conjunto que la arquitectura no fija, y la comprobación 2 de §5 pasaría sin cubrir las reglas que la fuente sí numera.

**`ADR-008` es el caso que esta regla de integración tuvo que aprender esta fase.** Cambió lo que `INT-002` entrega a la capa visual y la convención que de ahí sale —«la página selecciona, el subsistema calcula», con el día llegando resuelto en `DiaPresentable`— no estaba en la guía cuando el contrato cambió. La consecuencia de proceso no es una convención más: es la decisión 14, que obliga a bajar un contrato cambiado a sus consumidores en el mismo turno.

Una convención cuya disciplina aún no la ha establecido no se escribe en ninguno de los dos sitios: un rol que la necesite antes la pide a su dueño. La regla que gobierna la publicación está en «Guidelines and Procedures — Dónde vive cada directriz».

## Artifacts and Templates
### Artefactos CORE

Los 16 CORE se producen, con el propietario que fija la línea base. Ningún CORE se omite y ninguna propiedad se reasigna. Deltas operativos:

- El **Implementation Model** se escribe como código en el SCM; nunca se hace upsert sobre él.
- El **Change Request** es un ledger que el Change Control Manager republica en cada iteración en la que trabaja, mientras la issue del SCM lleva el estado vivo.
- El **Test Evaluation Summary** es CORE y es lo que informa el resultado de la prueba: **no se produce un Test Plan** (decisión 5), de modo que el alcance de prueba se lee en el Iteration Plan y el resultado en este informe.
- **Development Case** y **Review Record** se editan en el sitio por secciones, sin acumular una segunda cabecera ni un relato de sus propias ediciones.
- La **persistencia no tiene artefacto propio**: se especifica en el Design Model, y su dueño sigue siendo el Database Designer (decisión 3).

### Documentos de repositorio y rutas de herramienta

Se referencian por ruta y propietario. Qué contienen y en qué estado están es asunto de su dueño, no de este documento.

| Ruta | Propietario | Papel |
|---|---|---|
| `docs/CONTRIBUTING.md` | Process Engineer | Contrato de contribución: cómo se pide un cambio y con qué etiquetas, punteros a las estrategias de ramas y de despliegue, convenciones de código y de prueba, y qué comprueba una revisión. Este Development Case lo referencia y no duplica su contenido. |
| `docs/BRANCHING_STRATEGY.md` | Configuration Manager | Estrategia de ramificación y líneas base |
| `docs/DEPLOYMENT_STRATEGY.md` | Deployment Manager | Estrategia de despliegue |
| `docs/inputs/employee-portal-design.html` | Entrada declarada, con autoridad sobre la capa visual (CON-019) | Diseño a medida que la UI implementa |
| `.github/workflows/` | Integrator | CI de build y de pruebas del proveedor SCM (CON-008) |

### Plantillas

La plantilla de cada artefacto es el **esqueleto canónico de secciones que el registro de artefactos devuelve a su propietario**: se escribe en ese orden y no se añade ninguna sección fuera de él. No se mantienen ficheros de plantilla aparte, para que no existan dos versiones de la misma estructura.

### Artefactos OPTIONAL: ninguno se produce

Los seis OPTIONAL no se producen en esta iteración. La condición de cada uno, el hecho concreto que la evalúa y el veredicto están en **«Optional Artifact Triggers»**, que es la única tabla de este documento que los enumera; el registro del Process Engineer lleva el conjunto vacío y es lo que leen los roles que generan OPTIONAL.

Esta sección no reproduce esa tabla. Dos tablas del mismo conjunto se desincronizan en cuanto el hecho de una de ellas cambia —es la clase de defecto que la revisión de esta iteración elevó al tablero, con cinco claves nombradas—, y una lista de OPTIONAL vencida haría que un rol produjera un artefacto cuyo disparador no se cumple o dejara de producir uno cuyo disparador sí se cumple.

## Optional Artifact Triggers
Evaluación de las seis condiciones de §5.2 contra los hechos de este proyecto, **reevaluadas al abrir Elaboración iteración 3**. El conjunto registrado para esta iteración es **vacío**: los seis quedan `[OMITTED — disparador no cumplido]`.

Esta reevaluación se hizo contra los **artefactos persistidos**, no contra la tabla de la iteración anterior. El registro de riesgos tiene hoy **doce** —diez vigentes y dos retirados, `R006` y `R007`— y el disparador del Architectural Proof-of-Concept se recomprobó contra esos doce leídos del registro y no contra los diez que esta tabla nombraba. El recuento de entidades del disparador de Data Model se releyó de la tabla de traza del Design Model persistido.

| OPTIONAL | Condición §5.2 | Evaluación contra los hechos del proyecto | ¿Disparado? |
|---|---|---|---|
| Glossary | Vocabulario especialista que exija definiciones validadas por el stakeholder | **Comprobado otra vez contra el alcance, término por término.** Los tres términos con nombre propio que el compromiso de apertura obligaba a mirar siguen fijados por el alcance declarado, cada uno con su valor cerrado, y ninguno exige una ronda de validación de vocabulario: la **categoría del trabajador** con sus cuatro valores y la posibilidad de quedar vacía (FR-010); la **noticia destacada** como bandera manual que puede no existir (FR-005, FR-008), con su unicidad garantizada en el esquema por `ADR-006`; y los **estados del día de fichaje** (FR-001, FR-003), que el Design Model deriva de las marcas y no guarda aparte. Un Glossary aquí repetiría definiciones que ya existen con su origen citado. | No |
| Architectural Proof-of-Concept | Fase Elaboration **y** algún riesgo técnico del Risk List que exija validación empírica | **La condición de fase se cumple; la de riesgo no, y se comprobó contra los doce riesgos del registro.** Ninguno de los doce exige un prototipo desechable. Los seis Significant aceptados —`R001`, `R003`, `R004`, `R005`— y los dos que el equipo evita pero siguen vigentes —`R009`, `R011`— se cierran por otra vía: `R009` se cierra levantando las piezas del arnés y **ejecutándolas sobre la rama fusionada**, que es infraestructura de prueba que el plan ya ejecuta —hoy `tests/Portal.Tests` con once ficheros de prueba y `tests/Portal.Harness` existen en el árbol de la rama de trabajo—, y no un mecanismo que se construya para averiguar algo y se tire. `R010` se cierra con la comprobación previa a persistir que este documento fija, que cuesta abrir el registro que la tabla resume. Un PoC no retiraría la causa de ninguno de los doce. | No |
| Data Model | Sistema centrado en datos, **o** más de 10 entidades, **o** migración en alcance | **Recontado en esta iteración sobre la tabla de traza del Design Model persistido, que es lo que el compromiso de la iteración anterior exigía.** De las clases de entidad que el documento declara, **cinco se persisten** —`ACL-012`, `ACL-016`, `ACL-020`, `ACL-021` y `ACL-022`— y `CLS-030` deriva exactamente de esas cinco y de ninguna otra, que es el mapeo que lo confirma; las demás se componen o se proyectan en tiempo de lectura. Cinco no supera el umbral de diez; el sistema no es centrado en datos —son tres áreas funcionales con su rastro de auditoría— y no hay migración (CON-018). Convertir cualquiera de las proyectadas en tabla crearía el proceso de sincronización que CON-012 excluye. | No |
| Deployment Model | Fase Elaboration **y** topología distribuida o multi-nodo, **o** multi-entorno no trivial | **La condición de fase se cumple; la de topología no.** El Software Architecture Document declara la vista de despliegue completa: los nodos y quién los opera, qué se despliega en cada uno desde este proyecto y qué no, los siete valores de configuración con quién pone el valor real, y los prerrequisitos con la decisión que los fija. Un **único entorno en ejecución**: sin balanceador, sin clúster, sin réplica y sin preproducción con topología distinta. Un segundo documento repetiría ese diagrama y esas tablas, y divergiría en cuanto uno de los dos cambiara. | No |
| User-Interface Prototype | UX crítica, **o** complejidad de UI que exija validación del stakeholder antes de implementar | La capa visual y su estructura están fijadas por un diseño a medida con autoridad (CON-019), y la única pregunta de alcance visual que quedaba está resuelta por el stakeholder: las cuatro propiedades de accesibilidad de `SS-U-15`, sin nivel de conformidad formal. No queda nada que un prototipo tuviera que validar. Ningún riesgo declarado es de UI: `R008` es de traza y `R002` es de adopción. | No |
| Test Plan | Entrega formal, auditoría regulatoria o reporte contractual de pruebas | NFR-003 exige trazabilidad de auditoría de las **acciones del portal**, no del proceso de prueba. No hay entrega formal, contrato de pruebas ni auditoría regulatoria. El Iteration Plan fija el alcance de prueba de cada iteración y el Test Evaluation Summary —CORE— informa el resultado en lugar de un plan. Un Test Plan aquí duplicaría a los dos. | No |

### Cómo se reevalúa, y qué queda comprometido para la siguiente iteración

La reevaluación es una actividad de cada iteración, no una lectura de esta tabla: un Change Request puede hacer que una condición pase a cumplirse, y entonces el artefacto se produce. El registro —no la prosa de este documento— es lo que leen los roles que generan OPTIONAL.

```plantuml
@startuml
title Reevaluacion de los seis disparadores OPTIONAL al abrir cada iteracion (Environment)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:Leer los hechos de la iteracion:\nalcance declarado, Risk List, Design Model, fase abierta;
partition "Condicion independiente de la fase" {
  :Evaluar Glossary, Data Model,\nUser-Interface Prototype y Test Plan\ncontra el hecho que los dispara;
  note right
    El recuento de entidades del disparador
    de Data Model se lee de la tabla de traza
    del Design Model persistido, no de esta tabla.
  end note
}
partition "Condicion que exige Elaboration" {
  if (la fase abierta es Elaboration\no posterior) then (si)
    :Evaluar Architectural Proof-of-Concept\ncontra los riesgos del Risk List leidos
    del registro, hoy doce —diez vigentes
    y dos retirados— y no diez;
    :Evaluar Deployment Model\ncontra la topologia declarada;
  else (no)
    :No puede cumplirse: la condicion de fase falla;
  endif
}
if (alguna condicion se cumple hoy) then (si)
  :Marcarlo como disparado y registrarlo\n(record_optional_artifact_triggers);
  :El rol generador lo produce\ncuando alcanza la etapa que lo escribe;
else (no)
  :Registrar el conjunto vacio;\nlos seis quedan [OMITTED — disparador no cumplido];
endif
stop

note right
  El registro, no la prosa de este documento,
  es lo que leen los roles que generan OPTIONAL.
  Un Change Request puede hacer que una condicion
  pase a cumplirse: por eso se vuelve a registrar
  en cada iteracion. Y el conjunto que alimenta la
  condicion se lee de su registro, no de esta tabla.
end note
@enduml
```

**El compromiso de la iteración anterior está cumplido, y esto es lo que devolvió.** La iteración 2 quedó comprometida a recontar el disparador de **Data Model** sobre la tabla de traza persistida del Design Model, y no a confirmarlo leyendo esta tabla. El recuento se hizo: **cinco clases de entidad persistidas**, las cinco con su `CLS-NNN` de detalle y las cinco solas en el origen de `CLS-030`. El disparador sigue sin cumplirse y la cifra queda escrita aquí para que la próxima iteración la recompruebe contra el documento y no contra esta línea.

**Lo que queda comprometido para la siguiente iteración.** El disparador de **Data Model** sigue siendo el único que puede cambiar de veredicto sin que cambie el alcance declarado, porque su condición cuantitativa depende de un documento que sigue creciendo. Al abrir la próxima iteración se recontará sobre su tabla de traza persistida y **no se confirmará como no cumplido leyendo esta tabla**; si el recuento supera diez, el artefacto se produce con su dueño de la línea base. El del **Architectural Proof-of-Concept** no queda comprometido a recomposición: sus dos mitades están fijadas —la fase está abierta y el registro declara la modalidad de retiro de sus doce riesgos— y sólo un riesgo nuevo que exija validación empírica podría moverlo.

## Roles and Ownership
El roster de 26 roles y la propiedad de cada CORE son los de la línea base. Deltas de este proyecto:

- **Sin trabajo: Business Process Analyst** (`business-process-led = false`) y **Capsule Designer** (`real-time-system = false`). Si alguno de esos dos veredictos cambia, el rol vuelve a trabajar; los dos veredictos viven en el registro del Process Engineer para que los roles lean una sola fuente y no la prosa de este documento.
- **Database Designer: trabaja, sin artefacto propio.** Su salida es la sección de persistencia del Design Model y el disparador de Data Model no se cumple. No es un rol sin trabajo: es un rol cuyo artefacto es una sección de un CORE ajeno en lugar de un OPTIONAL. La distinción importa porque un rol que se declara sin trabajo deja de ser convocado, y este tiene trabajo en cada iteración en la que la persistencia cambie.
- **Ninguna responsabilidad se redistribuye** hacia otro rol mientras esos dos no trabajan: lo que no producen no se produce, no se inventa otro dueño.
- **Integración de la experiencia de disciplina.** El contenido de directriz que depende de cada disciplina lo aporta su experto y este documento lo integra cuando llega: Software Architect para diseño e implementación, Test Manager para prueba, User Interface Designer para UI, Technical Writer para documentación de usuario, Database Designer para datos. La tabla de qué aportó cada uno y dónde se publica está en «Disciplines and Intensity — Cómo se integra la experiencia de cada disciplina». Lo que aún no esté establecido por su dueño no se escribe aquí ni allí: un rol que lo necesite antes lo pide.

```plantuml
@startuml
title Portal - Elaboracion: roles que trabajan, artefactos que producen y dependencias entre ellos

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Requirements (High)" {
  class "System Analyst" as SA <<rol>>
  class "Requirements Specifier" as RS <<rol>>
  class "User Interface Designer" as UID <<rol>>
  class "Use-Case Model" as UCM <<CORE>>
  class "Supplementary Specification" as SUP <<CORE>>
  class "Vision" as VIS <<CORE>>
}

package "Analysis and Design (Critical)" {
  class "Software Architect" as ARQ <<rol>>
  class "Designer" as DES <<rol>>
  class "Software Architecture Document" as SAD <<CORE>>
  class "Design Model" as DM <<CORE>>
}

package "Environment (Medium)" {
  class "Process Engineer" as PE <<rol>>
  class "Development Case" as DC <<CORE>>
  class "docs/CONTRIBUTING.md" as CG <<documento de repositorio>>
}

package "Implementation (Medium)" {
  class "Implementer" as IMP <<rol>>
  class "Code Reviewer" as CRV <<rol>>
  class "Integrator" as INTEG <<rol>>
  class "Implementation Model" as IM <<CORE>>
  class ".github/workflows/" as CI <<referencia de herramienta>>
}

package "Test (Medium)" {
  class "Test Designer" as TD <<rol>>
  class "Tester" as TST <<rol>>
  class "Test Analyst" as TA <<rol>>
  class "Test Manager" as TM <<rol>>
  class "Test Case" as TC <<CORE>>
  class "Test Evaluation Summary" as TES <<CORE>>
}

package "Deployment (Low)" {
  class "Deployment Manager" as DEP <<rol>>
  class "docs/DEPLOYMENT_STRATEGY.md" as DST <<documento de repositorio>>
}

package "Configuration and Change Management (Medium)" {
  class "Configuration Manager" as CM <<rol>>
  class "docs/BRANCHING_STRATEGY.md" as BST <<documento de repositorio>>
  class "Change Control Manager" as CCM <<rol>>
  class "Change Request" as CRQ <<CORE>>
}

package "Project Management (Medium)" {
  class "Project Manager" as PM <<rol>>
  class "Iteration Plan" as IP <<CORE>>
  class "Risk List" as RL <<CORE>>
}

package "Sin trabajo en este proyecto" {
  class "Business Process Analyst" as BPA <<rol sin trabajo>>
  class "Capsule Designer" as CAP <<rol sin trabajo>>
  class "Database Designer" as DBD <<rol sin Data Model>>
}

SA --> UCM
SA --> SUP
SA --> VIS
RS --> UCM
RS --> SUP
UID --> UCM
UID --> DM
ARQ --> SAD
DES --> DM
PE --> DC
PE --> CG
IMP --> IM
CRV --> IM
INTEG --> IM
INTEG --> CI : configura
TD --> TC
TST --> TC
TA --> TC
TM --> TES
DEP --> DST
CM --> BST
CCM --> CRQ
PM --> IP
PM --> RL

SAD ..> DM : restringe
UCM ..> DM : entrada
SUP ..> DM : restringe
DC ..> CG : referencia, no duplica
CI ..> IM : construye y prueba
TC ..> IM : verifica

BPA ..> DC : business-process-led = false
CAP ..> DC : real-time-system = false
DBD ..> DM : sin artefacto propio; especifica la persistencia en el Design Model

note right of CI
  Ruta y propietario solamente.
  Su estado no se registra aqui.
end note

note bottom of DBD
  El Database Designer trabaja y su salida es una seccion
  del Design Model: el disparador de Data Model no se cumple
  y su propiedad del CORE no se reasigna.
end note

note bottom of DC
  Este documento no declara el estado de ningun artefacto
  ajeno ni de ninguna configuracion de herramienta.
end note
@enduml
```
## Guidelines and Procedures
Las directrices que siguen son las que este proyecto aplica y no las de la línea base: cada una nace de un hecho observado en sus fases, y la que no tiene hecho detrás no se escribe.

### Política de medición de este proyecto

El proyecto no fija un presupuesto de tokens: CON-009 declara que no hay tope y prohíbe al equipo fijar uno, así que no existe caja contra la que recortar y el alcance declarado nunca se recorta ni se aplaza para caber en una estimación. Lo que se hace con las dos cantidades medidas:

- **Tokens.** Se registran por fase cerrada y habilitan dos decisiones. (a) *Pronosticar la iteración siguiente* — lo lee el Project Manager al escribir el Iteration Plan. (b) *Detectar un proceso demasiado pesado* — lo lee el Process Engineer: si la superficie de artefactos de una disciplina se relee entera cada iteración sin que un hallazgo o un Change Request la cambie, ese artefacto se **preserva** en lugar de reescribirse, y el ahorro se mide en la iteración siguiente. Un gasto que sube sin que el hito pase es la forma clásica de retraso, y se trata como tal.
- **Tiempo transcurrido, con sus dos relojes separados y nunca sumados.** *Tiempo de agente* es trabajo. *Tiempo de cola humana* es espera, y en este proyecto es el gate de validación de CON-015 (Infraestructura con RRHH) y la sanción de hito. El gate se acota en el Risk List como riesgo con techo de 14 días, **sin estimación y sin fecha proyectada**; su valor real se mide y se reporta aparte. Si retrasa un hito, el remedio es otra iteración.

**Un registro de fase cerrada no se suma dos veces.** El marco de medición entrega un registro por fase cerrada y no por iteración; con dos registros de Inception en la tabla, sumarlos cuenta la misma fase dos veces. Es la forma que tomó `Iteration Plan#F4` —una aritmética correcta sobre una lectura equivocada— y es materia del proceso porque la cifra que se le da al stakeholder tiene que poder auditarse.

**Lo que esta fase añade a la política: la superficie viva crece y el gasto la sigue.** En Inception el artefacto más releído era el Iteration Plan. En Elaboración lo son el Design Model y el Software Architecture Document: el Designer, el Database Designer, el User Interface Designer, el Implementer y el Tester los leen enteros, y un cambio en una clase de entidad se propaga a la traza, a la prueba y al código. La consecuencia de proceso no es más revisión: es que un artefacto que ningún hallazgo ni Change Request alcanza **se preserva y no se reescribe**, y que una corrección se hace en el sitio —una sección— en lugar de regenerar el documento. Reabrir un documento de esa superficie por comodidad es el gasto que esta política trata como señal.

Lo que este proyecto **no** hace: no cita velocidad por iteración, no produce cifras en persona-semana, persona-mes, hora-hombre ni puntos de historia, y toda afirmación cuantitativa que no venga de un valor medido lleva `[ASSUMPTION — requires validation]`. Los datos de las fases cerradas llegan con sus dos relojes separados y se usan tal cual; ninguna cifra de una fase cerrada se convierte en velocidad de una iteración.

### Sustitutos, nunca sistemas reales

Todo el trabajo de construcción y de prueba se hace contra un emisor OIDC de prueba y un directorio de prueba que el equipo controla. Issuer, client id, client secret, host LDAP, cuenta de enlace y base DN viven en configuración, nunca en código (CON-014). El directorio de prueba incluye **desde la primera ejecución** entradas con puesto y con extensión vacíos: es la única forma de que R001 se manifieste de nuestro lado antes de que lo haga con datos reales. La disponibilidad, la configuración y la propiedad de Keycloak y de AD no se registran como riesgos de este proyecto (CON-016); lo que sí es trabajo del equipo es que cada caso de uso funcione correctamente contra los sustitutos.

**El sustituto va detrás del mecanismo, no en su lugar.** `ADR-007` separa las dos piezas: lo sustituible es el **emisor** —un valor de configuración que apunta al emisor de prueba en el entorno del equipo y al Keycloak corporativo en el despliegue—, y la **validación del token no se sustituye nunca**. Una clase del portal que «hace de usuario» es el mecanismo de identidad escrito dos veces, una de ellas sin validar; por eso un proveedor de identidad de sustitución no se corrige, se retira.

### El gate humano no se planifica como trabajo

La validación contra el Keycloak y el AD reales la hacen Infraestructura con RRHH antes del cierre de Elaboration (CON-015). No aparece en el Iteration Plan ni como etapa ni como recurso, y ningún rol la espera parado: se construye y se prueba contra sustitutos mientras tanto. Su cola se acota únicamente en el Risk List (R003), con techo de 14 días, sin estimación y sin fecha proyectada.

### Idioma

Todo artefacto, especificación, vista y texto de interfaz se redacta en español, y el diseño a medida se implementa con su texto en español (CON-023).

### Dónde vive cada directriz

- `docs/CONTRIBUTING.md` es el contrato de contribución: cómo se pide un cambio y con qué etiquetas, punteros a la estrategia de ramas y a la de despliegue, convenciones de código y de prueba, y qué comprueba una revisión. Este Development Case lo referencia y **no lo duplica**.
- Las convenciones concretas de código, de prueba y de UI **son de sus dueños y se publican en ese fichero cuando su dueño las establece**, no cuando este documento las echa en falta. Lo que aún no llegue no se escribe por iniciativa de este rol.

**La regla que gobierna esa publicación.** Una convención entra en `docs/CONTRIBUTING.md` con **la sección del Software Architecture Document de la que sale, citada**, para que quien la lea pueda comprobar de dónde viene y quién la cambia. Una convención sin fuente no se escribe: sería una preferencia del Process Engineer disfrazada de regla del proyecto, y se abandonaría en la primera prisa. La consecuencia práctica es que el contrato de contribución cambia cuando cambia la arquitectura, y no antes.

### Cómo llega un cambio al proceso

Un rol que encuentre una carencia del proceso abre un Change Request con `assigned:process-engineer`. Los hallazgos del Review Record que apunten a una sección de este documento se aplican en la revisión de la iteración siguiente, en el sitio, sin relato de la corrección. Una consulta de proceso se responde dentro del ciclo de la iteración; si bloquea el trabajo de un rol, se escala el mismo turno.

**Un hallazgo sobre este documento no se responde con prosa.** La respuesta es una sección modificada o un hecho registrado, y la verificación la hace la lente que lo emitió releyendo el contenido persistido. Una respuesta que solo explique la decisión deja el defecto donde estaba.

### Consecuencia de proceso de los riesgos declarados

- **R001** — el directorio sustituto lleva puesto y extensión vacíos desde la primera ejecución, y el caso de uso del directorio se ejerce en la prueba de arquitectura de Elaboration, no después de construir la UI.
- **R002** — AC-004 exige que el 80 % complete un fichaje sin formación previa: los casos de prueba de cada iteración incluyen un escenario de primer uso sin instrucción previa. No hay material de formación en el alcance.
- **R006 y R007** — retirados en Elaboration iteración 1, con la sección del SAD y las clases del Design Model que eliminaron su causa. Su cobertura de prueba sigue en el alcance del Iteration Plan: lo que desapareció es el riesgo, no la prueba.
- **R009** — el arnés no se mide por la existencia de sus piezas sino por su resultado. La pieza que faltaba en la iteración 2 no era el orden de las piezas sino el árbol integrado: las piezas se produjeron y la fusión no. Por eso la condición de cierre es la prueba de arquitectura **ejecutada sobre la rama fusionada**, con un resultado y no un bloqueo; una declaración de prueba bloqueada no cierra el riesgo, y `SS-R-09` prohíbe sustituirlo por una lectura del código.
- **R010** — el Design Model es la superficie que más roles releen entera; la disciplina que lo acota son las comprobaciones de esta sección, aplicadas en el turno de quien escribe.
- **R011** — el criterio de cobertura del plan nombra **los dos registros** que abarca —las claves abiertas del Review Record y las Change Request abiertas de la tabla «Decisions and Status»— y no una cifra. Una comprobación que se aplica al registro que se estaba mirando vuelve a fallar en cuanto el criterio se apoya en el vecino, que es la forma que tomó su segunda aparición.
- **R012** — la condición de cierre de un defecto de traza se escribe como **consulta al grafo** y no como afirmación en el documento, y su alcance es la propiedad —toda arista que declare la tabla de traza del Design Model— y no una lista cerrada de elementos.

### Comprobación antes de persistir un artefacto

La revisión del hito LCO concentró cuatro de sus seis hallazgos en un mismo documento, y tres de ellos fueron la misma clase de defecto: un identificador de familia inventada y afirmaciones sobre el estado de elementos cuyo dueño es otro rol. Ninguna de las dos cosas se detecta releyendo el propio texto: las dos se detectan cruzando el artefacto con el catálogo de identificadores y con el artefacto que es dueño del estado. Por eso la comprobación se hace antes de persistir, mientras la corrección cuesta una línea.

```plantuml
@startuml
title Comprobación previa a persistir un artefacto (Environment, soporte durante la iteración)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

start
:Redactar la sección;
:Recorrer cada identificador citado;
if (¿pertenece a una familia del catálogo\ny existe en un artefacto upstream?) then (sí)
else (no)
  :Sustituirlo por el identificador dueño\no quitarlo: no se inventa una familia;
endif
if (¿la frase afirma el estado\nde un elemento cuyo dueño es otro rol?) then (sí)
  :Dejar solo la cita del identificador:\nel estado lo escribe su dueño;
else (no)
endif
if (¿el artefacto declara etiquetas propias\ny no tiene tabla de trazabilidad?) then (sí)
  :Escribir la tabla, una arista por fila;
else (no)
endif
:Persistir la sección;
stop

note right
  Derivado de los defectos de la revisión
  del hito LCO: identificadores de familia
  inventada y afirmaciones de estado que
  se separaron de su dueño real.
end note
@enduml
```

Una afirmación cuantitativa que no venga de una medición propia, del SCM o del stakeholder no se escribe sin su marca de supuesto; y una fecha no se proyecta nunca a partir de una duración estimada.

### Cuando una corrección deja aristas en sospecha

Una corrección hecha para bien puede mover el defecto de sitio. El criterio `trace-gap` que nombró `Use-Case Model#F1` tiene esta forma: un rol corrige un artefacto, la corrección cambia lo que un elemento hace, y las aristas de traza que otro rol escribió sobre ese elemento dejan de ser ciertas sin que su dueño se entere. El defecto no está en la corrección ni en la arista: está en el intervalo entre las dos, que es trabajo que el proceso puede cerrar en el mismo turno.

La regla: quien cambia lo que un elemento hace recorre las aristas que apuntan a ese elemento y **declara el cambio a su dueño en el mismo turno**. Una arista que sigue siendo cierta no se toca; una que no, se marca y se nombra a quién debe confirmarla. Al cierre de la iteración no queda ninguna marcada: una arista en sospecha al cerrar la fase es un Major contra el artefacto que la declara, criterio `trace-gap`.

```plantuml
@startuml
title Cuando una correccion deja aristas en sospecha - declaracion en el mismo paso (Environment, soporte durante la iteracion)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3

start
:Un rol corrige un artefacto\ny cambia lo que un elemento hace;
:Recorrer las aristas de traza\nque apuntan al elemento corregido;
if (¿alguna arista afirma algo\nque ya no es cierto?) then (si)
  :Marcar la arista SUSPECT\ny nombrar a su dueño;
  :Declarar el cambio al dueño de la arista\nen el mismo turno, no en el siguiente;
else (no)
  :No se marca: la arista sigue siendo cierta;
endif
:El dueño de la arista confirma o corrige\ny retira el marcador;
if (¿queda una arista SUSPECT\nal cierre de la iteracion?) then (si)
  :Hallazgo Major trace-gap\ncontra el artefacto que declara la arista;
else (no)
  :La traza queda sostenida por quien la escribio;
endif
stop

note right
  Evidencia de la que sale la regla: es la forma del
  Major que retuvo el hito LCO. Confirmar una arista
  cuesta una linea; pedir la confirmacion una
  iteracion tarde cuesta el hito.
end note
@enduml
```

### Preservar no es una afirmación sobre otro artefacto

Un plan o un informe que declara **preservado** un artefacto está haciendo una afirmación sobre el ledger de hallazgos, que no le pertenece. El criterio `consumed-defect` que nombró `Iteration Plan#F2` es exactamente ese: un plan que declaraba preservado un artefacto que el ledger sí alcanzaba, y cuya consecuencia era que la iteración no asignaba trabajo para cerrar lo que el ledger tenía abierto.

La regla se aplica al abrir cada iteración: antes de declarar un artefacto preservado se comprueba contra el ledger, no contra la memoria de la iteración anterior. Si el ledger lo alcanza, el artefacto se evoluciona; si no lo alcanza, se declara `PRESERVED` y no se reescribe.

**Este documento no se declara preservado por su cuenta.** Su materia cambia aunque su texto no: los OPTIONAL se reevalúan cada iteración contra los artefactos persistidos, el registro de riesgos crece, y la arquitectura fija decisiones nuevas que la guía debe publicar. Declararlo preservado en ese escenario sería aplicar la regla al revés; y registrar aquí qué hallazgos constan abiertos sobre él sería repetir el estado que ya lleva su registro.

### Las tres comprobaciones que la revisión del hito LCO añadió

La comprobación previa a persistir cubre tres defectos: identificador de familia inventada, afirmación sobre el estado de un elemento cuyo dueño es otro rol, y arista de traza en sospecha. La revisión del hito LCO registró defectos de tres clases que esa comprobación **no** detecta, y ninguna se ve releyendo el propio texto.

| Clase de defecto | Forma que toma | Regla que la cierra |
|---|---|---|
| Tabla derivada que contradice una decisión del mismo documento | Una tabla de resumen o de rendimiento describe un comportamiento distinto del que una decisión del documento fija. Es la forma de `Software Architecture Document#F5`: la fila de «Size and Performance» atribuía a la ruta de fichar una escritura que ADR-004 declara inexistente, mientras otras cuatro secciones la describían correctamente. | La tabla se **deriva de la decisión, nunca al revés**, y se relee contra la decisión y no contra el párrafo vecino. Cuando lo que la tabla enumera pertenece a un registro de **otro** artefacto, aplica además la regla de la sección siguiente: se recompone contra ese registro. |
| Dos versiones de la misma sección vigentes a la vez | El artefacto acumula dos roadmap, dos planes finos o dos totales de la misma cifra, cada uno con su propia justificación. Es la forma de `Iteration Plan#F2`. | Un artefacto se corrige **reescribiendo en el sitio, no añadiendo**. Al reescribir se comprueba además que ningún criterio de salida del propio artefacto quede contradicho por la versión que sobrevive. |
| Justificación vencida o cita de un estado que caduca | Una frase da por pendiente algo que ya se produjo, por preservado algo que el ledger alcanza, o fija un identificador de ejecución, de commit o de PR que cambia en cada corrida. Es la forma de `Test Evaluation Summary#F1`, de `Risk List#F2` y de una de las dos claves `Iteration Plan#F2`. | Una justificación se comprueba contra el **ledger de hallazgos y el grafo de traza**, no contra la memoria de la iteración anterior; y un documento remite a **la CI o al tracker del proyecto**, nunca a un identificador de ejecución concreto. |

```plantuml
@startuml
title Cierre de una correccion: las tres comprobaciones que la revision del hito LCO anadio (Environment, soporte durante la iteracion)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:Corregir el artefacto en el sitio;
partition "1. Tablas derivadas de una decision" {
  if (existe una tabla, resumen o diagrama\nque describa el mismo comportamiento\nque una decision del documento?) then (si)
    :Releerla contra la decision y no contra\nel parrafo vecino: la tabla se deriva\nde la decision, no al reves;
    if (la tabla y la decision coinciden?) then (no)
      :Corregir la tabla hasta que describa\nlo que la decision fija;
    else (si)
    endif
  else (no)
  endif
}
partition "2. Una sola version de cada seccion" {
  if (el artefacto acumula dos versiones\nde la misma seccion o de la misma cifra?) then (si)
    :Retirar la que no rige: el artefacto\nse corrige reescribiendo, no anadiendo;
    :Comprobar que ningun criterio de salida\ndel propio artefacto queda contradicho\npor la version retirada;
  else (no)
  endif
}
partition "3. Identificadores externos y justificaciones" {
  if (una frase cita un run, un commit\nuna PR o una issue?) then (si)
    :Remitir a la CI o al tracker del proyecto\nen lugar de fijar un identificador\nque cambia en cada ejecucion;
  else (no)
  endif
  if (una justificacion da por pendiente algo\no por preservado algo?) then (si)
    :Comprobarlo contra el ledger de hallazgos\ny contra el grafo de traza, no contra\nla memoria de la iteracion anterior;
  else (no)
  endif
}
:Persistir la seccion;
stop

note right
  Evidencia de la que sale la regla: la revision del
  hito LCO registro defectos de estas tres clases.
  La comprobacion previa de este documento ya cubria
  familias inventadas, estado ajeno y aristas en
  sospecha; no cubria ninguna de estas tres.
end note
@enduml
```

**Por qué esta regla es del proceso y no de los dueños de cada defecto.** La corrección de cada uno es de su dueño y consta donde consta; este documento no la replica ni afirma su estado. Lo que fija es la comprobación que **todo rol** aplica antes de persistir, y la razón es empírica: los tres defectos nacieron del mismo modo —una corrección verificada contra su propia prosa y no contra el artefacto que manda sobre ella— y ninguno exige una decisión de alcance.

### La tabla derivada se recompone contra su registro

El Review Coordinator elevó al tablero de Configuration and Change Management un **patrón sistémico** con cinco claves nombradas: `Software Architecture Document#F6` —dos tablas de riesgo que enumeran ocho de los diez riesgos del registro—, `Risk List#F1` —dos recuentos por banda que contradicen la escala que el propio documento reproduce—, `Iteration Plan#F4` —un ancla de gasto que suma dos registros de la misma fase cerrada—, más dos recuentos de la misma clase que Inception ya registró. La causa no es de rol ni de redacción: **cada tabla derivada se recompone de memoria al reescribir el documento vecino.** Una tabla de resumen, de mecanismos o de recuento describe un conjunto que otro artefacto registra, y el registro cambia sin que la tabla lo sepa.

La regla que este documento adopta, y que es el remedio que el tablero recibe: **toda tabla que enumere o cuente elementos de un registro ajeno se recompone contra ese registro antes de persistir, y si no se puede recomponer en el turno se retira en lugar de quedar desactualizada.** Una tabla retirada es un hueco visible; una tabla vencida es una afirmación falsa con apariencia de dato. Recompuesta la tabla, si el recuento y el conjunto coinciden, no se reescribe por comodidad: se preserva.

```plantuml
@startuml
title Cierre de la iteracion — la tabla derivada se recompone contra su registro antes de persistir

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:Un artefacto enumera o cuenta elementos\nque otro artefacto registra;
:Localizar el registro que es dueno del conjunto;
if (el registro cambio desde la ultima\nrecomposicion de la tabla?) then (si)
  :Recomponer la tabla leyendo el registro\ny no la version anterior de la tabla;
  if (el recuento y el conjunto coinciden?) then (no)
    :Corregir hasta que coincidan; si no se\npuede en este turno, retirar la tabla;
  else (si)
  endif
else (no)
  :La tabla sigue siendo cierta:\nno se reescribe por comodidad;
endif
:Persistir la seccion;
stop

note right
  Evidencia: la revision del hito registro esta
  clase en Software Architecture Document#F6,
  Risk List#F1 e Iteration Plan#F4, y ya la habia
  registrado en Inception. El defecto no esta en
  el texto de la tabla: esta en recomponerla de
  memoria al reescribir el documento vecino.
end note
@enduml
```

**Quién la aplica y dónde.** Todo rol que escriba una tabla de resumen, de recuento, de mecanismos o de rendimiento, en el mismo turno en que la escribe. No cuesta una iteración: cuesta abrir el registro que la tabla resume. Y el caso que la origina es concreto —un cuadro de riesgos que no nombraba el riesgo cuyo disparo la iteración había observado—, de modo que una tabla de riesgos que omita el riesgo que ha detenido el incremento es el defecto en su forma más cara.

### Una propiedad que prohíbe algo se verifica con el caso que lo intenta

`ADR-007` fija que el nivel de permiso se deriva sólo de los claims de un token validado, y cierra su propia prueba con una frase que este documento adopta como regla de proceso: **el defecto se cierra con un caso que intenta lo prohibido, no con la ausencia del nombre delator en el árbol.** Buscar el nombre de la cabecera en el código no distingue el mecanismo del residuo; enviar la cabecera y exigir nivel empleado, sí.

La regla general, aplicable a toda propiedad que el alcance expresa como negación: el fichaje normal no escribe rastro de auditoría (`ADR-004`), un reintento no crea una segunda marca (`ADR-003`), despublicar nunca ejecuta un `DELETE`, ningún valor escrito por el cliente escala el nivel de permiso, ningún atributo de AD se copia a la base (`CON-012`). Ninguna de esas propiedades deja huella visible cuando se cumple —deja huella cuando falla—, así que la única evidencia admisible es el caso que provoca la situación y exige la negativa.

```plantuml
@startuml
title Una propiedad que prohibe algo se verifica con el caso que lo intenta

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:Una decision fija que algo NO puede ocurrir\n(valor del cliente que escala, segunda marca,\nrastro en el fichaje normal, borrado de noticia);
if (la propiedad deja huella visible\ncuando se cumple?) then (si)
  :Se verifica observando el resultado correcto;
else (no)
  :Buscar el nombre delator en el arbol no\ndistingue el mecanismo del residuo;
  :Escribir el caso que INTENTA lo prohibido\ny exigir la negativa;
  if (el caso consigue lo prohibido?) then (si)
    :La propiedad no se cumple: hallazgo con\nel caso que lo demuestra;
  else (no)
    :La propiedad se sostiene y el caso queda\ncomo su evidencia permanente;
  endif
endif
stop

note right
  Evidencia: ADR-007 cierra el nivel de permiso con
  un caso que envia el valor de cabecera y exige
  nivel empleado. SS-R-09 prohibe sustituir la
  ejecucion por una lectura del codigo. Un defecto
  definido por lo que no debe ocurrir no deja
  huella cuando ocurre, y por eso su cierre es un
  caso y no una busqueda en el arbol.
end note
@enduml
```

**Su consecuencia sobre la verificación de un cierre.** Un hallazgo cuya condición de cierre es una propiedad negativa no se cierra leyendo el código: se cierra con el caso que la intenta, ejecutado, y con su resultado. Es la misma razón por la que `SS-R-09` prohíbe sustituir la ejecución por una lectura, aplicada al rework y no sólo a la prueba.

### Criterios de entrada y de salida de esta iteración

Los criterios son del proceso, no del plan: el Iteration Plan dice **qué** se hace en la iteración, esta sección dice **cuándo** la iteración puede abrirse y cuándo cumple. Un criterio de entrada que falle no se compensa trabajando: se escala al dueño que lo satisface.

**Estas siete condiciones no son los criterios de aceptación del hito LCA, y no compiten con la lista que los enumera.** La lista de criterios del hito es una sola y su dueño es el Iteration Plan; el Software Architecture Document la contrasta en su sección de estado de los criterios. Tres listas del mismo conjunto es exactamente la clase de defecto que `Iteration Plan#F3` registra —dos conjuntos de criterios de la misma puerta, cada uno con su propia justificación— y este documento no la añade: lo que sigue son condiciones de proceso que se cumplen o no se cumplen sobre los artefactos, no criterios de aceptación del hito.

```plantuml
@startuml
title Criterios de entrada y de salida de la iteracion de Elaboracion (Environment, iteracion 3)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
partition "Entrada - comprobado antes de que trabaje ningun rol" {
  :Development Case vigente para la fase;
  :Linea base de Inception sancionada por el stakeholder;
  :Sustitutos disponibles: emisor OIDC de prueba y\ndirectorio de prueba con puesto y extension vacios (CON-014);
  :Diseno a medida presente en el repositorio como\nentrada con autoridad visual (CON-019);
  if (falta una condicion de entrada?) then (si)
    :No se abre la iteracion: se escala al dueno\nque la satisface en el mismo turno;
    stop
  else (no)
  endif
}
partition "Salida - lo que la iteracion debe cumplir" {
  if (toda disciplina activa tiene seccion de adaptacion\nen el Development Case?) then (si)
  else (no)
    :El Development Case no esta listo:\nse completa antes de cerrar la fase;
  endif
  if (todo contrato cambiado en la fase bajo a todos\nsus consumidores: firma, tipo y columna?) then (si)
  else (no)
    :Hallazgo consumed-defect contra el artefacto\nque declara la forma anterior;
  endif
  if (queda alguna arista de traza con marca de sospecha?) then (si)
    :Major trace-gap: la confirma su dueno\nantes de cerrar la fase;
  else (no)
  endif
  if (toda tabla que enumera o cuenta elementos de un\nregistro ajeno coincide con ese registro hoy?) then (si)
  else (no)
    :Defecto contenido sobre la tabla:\nse recompone contra el registro, no se anade prosa;
  endif
  if (toda propiedad que prohibe algo tiene un caso\nque lo intenta y exige la negativa?) then (si)
  else (no)
    :Major design-divergence o untested-delivery\nsobre quien debia probarla;
  endif
  if (queda un Critical o un Major abierto\nsobre cualquier artefacto?) then (si)
    :El hito no se sanciona; el rework va\nantes de cualquier contenido nuevo;
  else (no)
    :La iteracion cumple sus criterios de proceso;\nla sancion de avance la pide el Management Reviewer;
  endif
}
stop

note right
  Las dos comprobaciones intermedias son las que la fase
  anadio: la primera sale del patron sistemico que el
  Review Coordinator elevo al CCB, la segunda de ADR-007.
  La de contrato bajado a sus consumidores es la que esta
  iteracion anade, tras Design Model#F2 y Use-Case Model#F3.
  Un Minor no retiene el hito; un Critical escala siempre
  al stakeholder. Estas siete condiciones no sustituyen ni
  duplican los criterios de aceptacion del hito: esa lista
  es una sola y su dueno es el Iteration Plan.
end note
@enduml
```

**Las cuatro condiciones de entrada, y por qué cada una dejaría el trabajo sin sentido si faltara.** El Development Case desactualizado hace que los roles no sepan qué artefacto producir. La línea base sin sancionar deja el trabajo de la fase apoyado en un hito que el stakeholder no concedió. Sin sustitutos, el equipo queda esperando sistemas que no opera —y CON-014 prohíbe trabajar contra los reales—. Sin el diseño a medida, la capa visual no tiene fuente y R008 deja de ser detectable.

**Las siete condiciones de salida.** La primera es la condición propia de Elaboración: toda disciplina activa con su sección. La segunda es la que esta iteración añade, y su evidencia es la de la fase: `ADR-008` cambió lo que `INT-002` entrega y el Design Model siguió declarando el contrato anterior. La tercera mide la traza como propiedad y no como lista. La cuarta cierra el patrón sistémico que la revisión elevó al tablero: una tabla que enumera elementos de un registro ajeno se recompone contra ese registro. La quinta viene de `ADR-007`: una propiedad expresada como negación necesita el caso que la intenta. La sexta decide si el hito se sanciona, y su dueño es el Management Reviewer.

**Lo que ninguna de las siete condiciones hace.** Ninguna exige producción nueva de artefacto, ninguna reabre una decisión de alcance, ninguna retiene el hito por un Minor y ninguna enumera criterios de aceptación del hito en competencia con su dueño.

### La clase de defecto que esta fase añade: el veredicto heredado

**Consiste en resolver una condición leyendo el veredicto de la iteración anterior en lugar de volver a medir el hecho.** Su forma concreta aquí era el disparador de Data Model: su condición es cuantitativa —más de diez entidades— y la cifra vivía en un documento que crecía entre una fase y otra. Una tabla que arrastra una cifra de Inception, cuando el Design Model ya declara sus clases de entidad, no es una decisión: es una cifra vencida con la apariencia de una decisión.

La regla que lo cierra: **una condición cuantitativa se recompone sobre el artefacto persistido, y la recomposición deja escrito su recuento.** Esta iteración la aplicó a dos disparadores: el de Data Model, recontado sobre la tabla de traza del Design Model —**cinco clases de entidad persistidas**—, y el del Architectural Proof-of-Concept, recomprobado contra los **doce** riesgos del registro —diez vigentes y dos retirados— y no contra el recuento que la tabla de la iteración anterior nombraba.

### Un contrato que cambia baja a sus consumidores en el mismo turno

Es la clase de defecto que la fase ha registrado tres veces con la misma forma: **un contrato cambia y el dueño de lo que apunta a él no se entera en el mismo turno.** `ADR-008` cambió lo que `INT-002` entrega a la capa visual, y el Design Model siguió declarando el contrato anterior mientras el SAD ya declaraba `DiaPresentable` en `Portal.Contracts`. El resultado se registró dos veces, `Design Model#F2` y `Use-Case Model#F3`, porque el defecto tiene dos caras —el contrato sin bajar, y las aristas de traza que afirmaban lo que el contrato viejo decía— y una sola causa.

La regla: **quien cambia lo que una operación entrega o recibe —una firma, un tipo, una columna— localiza en ese turno los artefactos que declaran ese contrato o construyen contra él y los corrige; y recorre las aristas de traza de la operación cambiada, marcando las que dejen de ser ciertas y nombrando a su dueño.** El contrato que se compila es el del Design Model, así que corregir el árbol contra la firma de hoy obliga a rehacerlo después: el orden es contrato primero, código detrás.

```plantuml
@startuml
title Un contrato que cambia baja a sus consumidores en el mismo turno (Environment, soporte durante la iteracion)

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam noteBackgroundColor #FFFBE6

start
:Un ADR o una correccion cambia lo que una operacion entrega o recibe: una firma, un tipo, una columna;
:Localizar los artefactos que declaran ese contrato o construyen contra el: el Design Model, la tabla de traza, el arbol y la prueba;
if (algun consumidor declara todavia la forma anterior?) then (si)
  :Corregirlo en el mismo turno y no en el siguiente: el contrato que se compila es el del Design Model;
  :Recorrer las aristas de traza de la operacion cambiada y marcar las que dejen de ser ciertas;
  :Nombrar al dueno de cada arista marcada;
else (no)
  :Todos los consumidores declaran ya la forma nueva: no hay nada que bajar;
endif
if (al cierre de la iteracion queda un consumidor con la forma anterior?) then (si)
  :Hallazgo consumed-defect contra el artefacto que declara la forma vieja;
else (no)
  :La decision esta en el arbol y no solo en el documento que la tomo;
endif
stop

note right
  Evidencia: ADR-008 cambio lo que INT-002 entrega y el
  Design Model siguio declarando el contrato anterior. El
  defecto se registro dos veces, Design Model#F2 y
  Use-Case Model#F3, porque tiene dos caras y una causa.
end note
@enduml
```

**Su relación con la regla de la sección anterior, y por qué no la sustituye.** Aquella dice que quien cambia lo que un elemento hace declara el cambio al dueño de la arista. Ésta dice además que **el contrato mismo tiene que bajar**: no basta avisar al dueño de la arista, hay que corregir el artefacto que declara la firma vieja. Avisar sin bajar deja el árbol compilando contra una firma que su propia tabla no admite.

### Una regla citada se reproduce con el número y el contenido de su fuente

`docs/CONTRIBUTING.md` §4.3 cita la vista de implementación del Software Architecture Document y lleva seis reglas de dependencia. La vista numera **`R1` a `R6`**, y el conjunto de la guía no era el suyo: cubría la frontera de `Portal.Web`, la del paquete OIDC y la del LDAP, la de la conexión, la de las clases concretas y la del arranque, y no cubría `R2` —`Portal.Contracts` no depende de nada y no nombra un tipo de dominio—, `R5` —ningún módulo depende de `Portal.Web`— ni `R6` —solo `Portal.Audit` declara los dos tipos de registro de auditoría—. La comprobación 2 de §5 anunciaba verificar «las seis reglas de dependencia de 4.3» y verificaba un conjunto que la arquitectura no fija, mientras las tres reglas que la arquitectura sí numera y la guía omitía eran precisamente las que un revisor no podía deducir del texto.

La regla: **una convención de la guía que cite una sección del Software Architecture Document reproduce el número y el contenido que esa sección fija, incluida la comprobación que la sección asocia a cada regla.** Una paráfrasis propia no es una regla citada: se desincroniza de su fuente sin que nadie la cambie, y dos conjuntos del mismo nombre —«las seis reglas de dependencia»— hacen que un revisor crea haber verificado seis cuando verificó otras seis. Una convención que la arquitectura no fija no se escribe en la guía: se pide a su dueño, y se publica donde su fuente la establece.

