## Document Control
- **Phase:** Elaboración
- **Status:** Evaluación de Elaboración iteración 3 — misión, umbrales y arnés definidos; la ejecución de escenarios de producto se declara bloqueada, con la causa medida en el árbol de la rama de integración; los cinco criterios de aceptación quedan sin verificar
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración

[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de las acciones del portal, no del proceso de prueba. El Development Case fija que el alcance de prueba de cada iteración lo escribe el Iteration Plan —criterios E1 a E16— y que el resultado lo informa este documento, que es CORE. Un Test Plan duplicaría al plan y a este informe]

## Test Scope

### Misión de evaluación

**La misión de esta iteración es producir la evidencia que el hito LCA exige y que dos iteraciones no han producido: que la arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009, con la prueba corriendo en la CI sobre el árbol integrado.**

| Objetivo | Qué se mide | Qué cuenta como aceptable |
|---|---|---|
| Ejecutar los tres casos de uso arquitectónicamente significativos contra los sustitutos | Los recorridos de UC-001, UC-003 y UC-009 completos, no fragmentos | Los tres recorridos completos, en la CI, sobre la rama de integración |
| Medir las cuatro propiedades de AC-005 por separado | Marca de tiempo del cliente (CON-021), reintento hasta cinco minutos (CON-022), no duplicación por clave de idempotencia, y registro tras restablecerse la red | Las cuatro propiedades con valor medido propio; un fallo compuesto no sirve porque no dice cuál se rompió |
| Confrontar los riesgos Significant aceptados | R001, R002, R004 y R005 contra un escenario | Ejercido y declarado, nunca «retirado»: su causa la fija una restricción declarada que el equipo no cambia |
| Verificar AC-001, AC-003 y AC-005 contra sustitutos | Los tres criterios que el Iteration Plan asigna a esta iteración | Verificados contra sustituto, con la declaración de cumplido reservada al PR con personas reales |
| No fabricar evidencia | Que ningún resultado se rellene por lectura del código | Ninguna cifra de ejecución sin ejecución; ninguna tasa sobre cero escenarios |

**Lo que queda fuera de la misión de esta iteración, y no por recorte.** AC-002 y AC-004 no tienen evidencia posible en Elaboration y no se simulan: su primera oportunidad es Construction It-1 e It-2. NFR-001 no se mide contra sus umbrales —es criterio de IOC—. NFR-002 se prueba solo en la mitad del portal: la ventana de servicio del parque no es asunto de este esfuerzo y declararla sería inventar un criterio que nadie declaró.

### Umbrales de aceptación

Cada umbral tiene punto de medida y lo que lo invalida. Ninguno se enuncia como «calidad suficiente».

| Umbral | Valor declarado | Punto de medida | Qué lo invalida |
|---|---|---|---|
| Respuesta de la operación de fichar (NFR-001) | Menos de 1 segundo | La operación de UC-001 contra el sustituto, medida por la prueba | Medirlo sobre el reloj de la CI en lugar del servicio, o medirlo en Construction y llamarlo criterio de esta fase |
| Carga de página (NFR-001) | Menos de 3 segundos en la red corporativa | Se difiere a IOC: la red corporativa no es reproducible en la CI (CON-010) | Presentar una medición de la CI como si fuera la red corporativa |
| Disponibilidad (NFR-002) | Lunes a viernes, 7:00 a 19:00 | Solo la mitad del portal: que la aplicación atienda dentro de la ventana | Incluir el parque de Infraestructura, que no es del equipo (CON-016) |
| Marca de tiempo del fichaje (CON-021) | La hora del clic del empleado, enviada por el cliente | El valor persistido frente al instante que envió el cliente | Leer la hora de recepción del servidor y aceptarla como equivalente |
| Ventana de reintento (CON-022) | Máximo 5 minutos | El techo de la cola con red cortada; pasado el techo, desenlace declarado a RRHH | Probar un reintento que no agota el techo y declarar la ventana verificada |
| Idempotencia (AC-005) | Dos POST con la misma clave producen una sola marca | El recuento de marcas tras el envío repetido | Aceptar «no falló» como equivalente a «no duplicó» |
| Trazabilidad de las acciones auditadas (NFR-003) | Autor, marca de tiempo y elemento afectado en las cuatro acciones; valor anterior y motivo solo en la corrección de un fichaje | La fila del rastro frente al acto ejecutado | Contar el fichaje del propio empleado como acción auditada: su marca es su registro (SS-F-08) |
| Búsqueda en el directorio (AC-003) | Dato encontrado en menos de 10 segundos | Del acceso al directorio al dato hallado, con UC-003 ejecutándose | Medir la consulta al sustituto en lugar del recorrido del empleado |
| Propiedades de la capa visual (SS-U-15) | Contraste AA, foco visible, objetivos de al menos 40 px, operación solo con teclado | Las cuatro propiedades, una por una, sobre la pantalla que las declara | Exigir un nivel de conformidad de accesibilidad que ningún stakeholder declaró |

### Tipos de prueba de esta fase

| Tipo | Qué cubre | Dónde vive la evidencia |
|---|---|---|
| Funcional por caso de uso | UC-001, UC-003 y UC-009 con sus caminos declarados y sus postcondiciones de fallo | Test Case ejecutado; este informe |
| Contrato y límites de seguridad de identidad | Solo el claim del grupo exacto eleva el nivel; un token emitido para otro cliente del realm se rechaza; sin token se desafía | Los casos de identidad del Test Case |
| Integridad del rastro de auditoría | Las dos formas de auditoría de NFR-003 y la ausencia de rastro en el fichaje propio | Test Case; este informe |
| Robustez del directorio | Los huecos de puesto y extensión de las tres oficinas (R001) y el atributo ausente devuelto ausente | El directorio de prueba con huecos |
| Regresión | Los cinco escenarios de esta iteración, nombrados por escenario y no por caso de uso | Este informe, en «Regresión» |
| Rendimiento y accesibilidad de la capa visual | NFR-001 en IOC; las cuatro propiedades de SS-U-15 en la iteración que produzca la pantalla | Se difiere, no se omite |

### Riesgos que la prueba confronta

| Riesgo | Cómo lo confronta la prueba | Lo que la prueba no puede hacer |
|---|---|---|
| R001 — atributos LDAP vacíos en las tres oficinas | El directorio de prueba se construye con puesto y extensión vacíos desde la primera ejecución, y UC-003 se ejecuta sobre él | No puede medir los datos reales de AD: eso es la validación de CON-015, que hacen personas |
| R002 — adopción del fichaje | El escenario de primer uso sin formación previa se repite en cada iteración | No puede medir la adopción de 200 empleados; eso es BG-003 en producción |
| R004 — valores de conexión fuera de configuración | El escenario arranca con los marcadores de CON-014 y comprueba que el código no distingue emisor de prueba de emisor corporativo | No puede validar contra el Keycloak real; CON-015 |
| R005 — reloj de cliente desviado | El escenario envía una marca de tiempo desviada y comprueba que se persiste la del cliente y no la de recepción | No puede corregir el desvío: CON-021 lo asume |
| R003 — cola humana de la validación de CON-015 | Fuera del alcance de cualquier escenario: no es trabajo del equipo | No se planifica; su techo consta en el Risk List |

### Recursos

| Recurso | Qué es | Por qué se justifica |
|---|---|---|
| Un entorno de ejecución: la CI alojada del proveedor SCM (CON-008) | Donde corre la prueba, sin datos ni credenciales de producción | Es el único entorno que el alcance permite y el que el criterio E2 nombra |
| Emisor OIDC de prueba (CON-014) | Sustituto del emisor; nunca del validador | Sin él, el nivel de permiso no se puede resolver en ninguna ejecución |
| Directorio de prueba con huecos | Sustituto del directorio de AD | Es el único modo de ejercer R001 antes de la validación humana |
| Proyecto de prueba que referencia los módulos del producto | El proyecto que convierte la CI en evidencia | Un proyecto que no alcanza el producto deja el verde sin significado |
| Roles: Tester, Test Designer, Test Analyst, Test Manager | Autoría, ejecución, análisis e informe | El reparto del Iteration Plan; ningún rol se añade para acortar la iteración |
| Coste | Dos monedas, siempre separadas: tokens de agente y tiempo transcurrido, con la cola humana aparte | Este esfuerzo no declara esfuerzo en persona-semana ni en persona-mes: no es una unidad que este sistema mida |

**No se abre un segundo entorno, ni un juego de datos de producción, ni una granja de navegadores.** El alcance declara dos navegadores corporativos (CON-011), un destino de despliegue (CON-007) y 200 empleados; presupuestar más ambientes que los que la misión justifica gasta el 30-50 % del coste del proyecto en capacidad que nadie consume.

### Regresión de esta iteración

La regresión se nombra por escenario, no por caso de uso: cuando un escenario deja de ejecutarse, nadie se entera.

| Escenario en regresión | Por qué se repite |
|---|---|
| UC-001 fichar entrada y salida en un recorrido | Es AC-001 y el corazón de la fase |
| UC-001 corte de red con reintento dentro de los cinco minutos | Es la mitad de AC-005 |
| UC-001 POST repetido con la misma clave de idempotencia | Es la propiedad que impide el duplicado |
| UC-001 techo de cinco minutos agotado y desenlace declarado | Es el borde de CON-022 |
| UC-003 búsqueda por nombre, departamento y oficina con huecos de atributo | Es AC-003 y R001 |
| UC-009 corrección con autor, marca, valor anterior y motivo | Es la única ruta de NFR-003 con valor anterior y motivo |
| UC-009 rechazo con motivo vacío | Postcondición de fallo declarada |
| Identidad: solo el grupo exacto escala; token de otro cliente rechazado | Es la puerta de la que dependen las cinco rutas auditadas |

```plantuml
@startuml
title Flujo de trabajo de prueba de Elaboration iteracion 3
skinparam shadowing false
skinparam ActivityBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

start
:Derivar los escenarios de UC-001, UC-003 y UC-009 del contrato vigente del Design Model;
note right
  Un escenario por camino declarado.
  AC-005 se desdobla en sus cuatro
  propiedades, medidas por separado.
end note
:Comprobar las piezas del arnes contra el arbol de la rama que se va a probar;
if (El proyecto de prueba de la rama alcanza\nal producto y el job Pruebas falla sin el?) then (si)
  :Ejecutar los escenarios en la CI alojada;
  if (Algun umbral se incumple?) then (si)
    :Registrar el defecto en el issue tracker con severidad declarada;
    :Devolverlo al rol que lo corrige;
  else (no)
    :Registrar el valor medido en su punto de medida;
  endif
else (no)
  :Declarar la prueba bloqueada y escalar en el mismo turno;
  note right
    Desenlace vigente hoy: el job Pruebas de la
    rama de integracion sale con exit 0 cuando no
    encuentra proyecto, y el proyecto de prueba
    no existe en esa rama.
  end note
endif
:Actualizar este informe con lo observado y no con lo previsto;
stop
@enduml
```

## Test Summary

### Ejecución de esta iteración

**Cero escenarios de producto ejecutados.** Los cinco criterios de aceptación quedan sin verificar y este informe no declara verificado ninguno.

Lo que se ha medido en este turno, sobre el árbol y no sobre la prosa, es lo siguiente:

| Hecho observado | Dónde se observó | Consecuencia para la prueba |
|---|---|---|
| La rama de integración `iteration/E1` conserva el paso que termina en éxito cuando no encuentra proyecto de prueba | El flujo de CI de esa rama, leído en este turno | El verde de esa rama no distingue «las pruebas pasan» de «no hay pruebas»: no es citable como evidencia de ejecución |
| El proyecto de prueba `tests/Portal.Tests` existe en la rama del incremento y referencia los ocho proyectos del producto, `Portal.Web` incluido | Su fichero de proyecto, leído en este turno | La pieza que faltaba para alcanzar el producto ya está escrita en el incremento |
| Ese proyecto no existe en el árbol de la rama de integración | El mismo camino, consultado en esa rama, no resuelve | La pieza existe y no está integrada: la prueba no puede correr donde el hito la mira |
| El flujo de la rama por defecto falla, y nombra la pieza que falta, cuando no encuentra proyecto de prueba | El flujo de CI de esa rama, leído en este turno | La corrección del verde existe en una rama y no en la rama de integración |
| La rama de integración registra una ejecución de CI concluida | El estado de build de esa rama | Una ejecución concluida sobre el flujo que no ejecuta prueba: el hecho de ejecutar no es el hecho de probar |
| Existe un pull request abierto del incremento hacia la rama de integración, y ninguno de cierre hacia la rama por defecto | El registro de issues y el estado de revisión | La cadena que el hito mide no ha llegado a la fusión: `Issue #2` y `Issue #14` lo registran |

**Un dato que este informe no declara y que un lector podría esperar.** El emisor OIDC de prueba y el directorio de prueba con huecos no se han inspeccionado en este turno. Este informe no afirma ni su existencia ni su ausencia: declara que no los ha medido, que es distinto de declararlos ausentes.

### Estado de los cinco criterios de aceptación

| Criterio | Iteración que lo verifica | Estado | Lo que lo impide |
|---|---|---|---|
| AC-001 | Elaboration It-3 contra sustitutos, y PR con personas reales | **Sin verificar** | Ningún escenario de UC-001 se ha ejecutado sobre el árbol integrado |
| AC-002 | Construction It-1 | **No evaluable en esta fase** | No hay pantalla de publicación en este incremento y no se simula |
| AC-003 | Elaboration It-3 contra sustitutos, y PR con personas reales | **Sin verificar** | UC-003 no se ha ejecutado; la medición de los 10 segundos no tiene recorrido que medir |
| AC-004 | Construction It-2 y PR | **No evaluable en esta fase** | Requiere empleados reales sin formación previa |
| AC-005 | Elaboration It-3 y se repite en cada iteración | **Sin verificar, y sus cuatro propiedades sin medir** | La cola de reintento tiene que correr dentro de un escenario ejecutado; sin ejecución no hay ninguna de las cuatro |

### Objeto de prueba de cada requisito declarado

Para cada requisito se nombra el elemento del baseline que responde por él y el escenario que lo ejerce. El componente se cita tal como el Software Architecture Document lo declara.

| Requisito | Caso de uso | Elemento que responde | Escenario que lo ejerce | Ejercido en esta iteración |
|---|---|---|---|---|
| FR-001 | UC-001 | COMP-004 Registro de Fichajes, con COMP-001 Portal Web | Fichar entrada y salida en un recorrido | No |
| FR-002 | UC-008 | COMP-004 | Exportar el mes natural con el borde de mes | No — es de Construction It-2 |
| FR-003 | UC-009 | COMP-004 con COMP-006 Rastro de Auditoría | Corrección con autor, marca, valor anterior y motivo | No |
| FR-004 | UC-002 | COMP-005 Gestión Editorial de Noticias | Lectura ordenada y filtro por categoría | No — es de Construction It-1 |
| FR-005 | UC-005 | COMP-005 | Publicar con categoría y destacado manual | No — es de Construction It-1 |
| FR-006 | UC-006 | COMP-005 con COMP-006 | Editar dejando rastro de la edición | No — es de Construction It-1 |
| FR-007 | UC-007 | COMP-005 con COMP-006 | Despublicar sin borrar | No — es de Construction It-1 |
| FR-008 | UC-005, UC-006 | COMP-005 | Marcar y desmarcar el destacado, incluido el caso sin ninguna | No — es de Construction It-1 |
| FR-009 | UC-003 | COMP-003 Proyección del Directorio | Búsqueda por nombre, departamento y oficina con huecos | No |
| FR-010 | UC-010 | COMP-003 con COMP-006 | Asignar categoría comprobando existencia del empleado | No — se adelantó el código y su verificación es de Construction It-1 |
| FR-011 | UC-001 | COMP-001, con la unidad de reintento `CLS-008` | Corte de red con reintento dentro del techo | No |
| FR-012 | UC-003, UC-002 | COMP-001 | Aviso de sin conexión distinto de sin resultados | No |
| NFR-001 | UC-001 | COMP-001 con COMP-004 | Respuesta de la operación de fichar por debajo de 1 segundo | No |
| NFR-002 | — | COMP-001 con COMP-004, en su mitad del portal | Atención dentro de la ventana declarada | No — se difiere a IOC junto con NFR-001 |
| NFR-003 | UC-009, UC-010, UC-005 a UC-007 | COMP-006 | Las dos formas de auditoría, y la ausencia de rastro en el fichaje propio | No |

**La última fila condiciona la alcanzabilidad de las demás.** NFR-003 atraviesa las cinco rutas auditadas, y mientras el nivel de permiso no se resuelva desde un token validado ninguna observación sobre esas rutas significa nada: es la razón por la que la corrección de identidad precede a la prueba.

### Arnés de prueba

```plantuml
@startuml
title Arnes de prueba - piezas, escenarios que desbloquean y lo verificado en este turno
skinparam componentStyle rectangle
skinparam shadowing false
skinparam componentBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "Piezas del arnes" {
  component "Proyecto de prueba que alcanza\nel producto" as P1
  component "Emisor OIDC de prueba" as P2
  component "Directorio de prueba con huecos\nde puesto y extension" as P3
  component "Job Pruebas que falla cuando no\nejecuta ninguna prueba" as P4
}

package "Escenarios que cada pieza desbloquea" {
  component "UC-001 fichar, reintentar\ny no duplicar" as S1
  component "UC-003 buscar companeros" as S2
  component "UC-009 corregir un fichaje\ncon rastro" as S3
}

P1 --> S1
P1 --> S2
P1 --> S3
P2 --> S1
P3 --> S2
P3 --> S3
P4 --> P1 : convierte el verde en evidencia

note bottom of P1
  Verificado en este turno: el proyecto existe en
  feature/E1-R005 y referencia los ocho proyectos
  del producto; no existe en iteration/E1.
end note

note bottom of P4
  Verificado en este turno: el flujo de
  iteration/E1 sale con exit 0 sin proyecto de
  prueba; el de la rama por defecto, con exit 1.
end note

note bottom of P2
  No verificado en este turno: este informe no
  declara su existencia ni su ausencia.
end note
@enduml
```

| Pieza | Estado en la rama de integración | Quién la resuelve | Escenario que desbloquea |
|---|---|---|---|
| Proyecto de prueba que referencia los módulos del producto | **Escrito en el incremento y no integrado.** En la rama de integración el camino no resuelve | Implementer, con la puerta de revisión del Code Reviewer y la fusión del Integrator (`Issue #5`) | UC-001, UC-003 y UC-009 |
| Emisor OIDC de prueba | **No medido en este turno** | Integrator, con el Implementer | UC-001 y el rechazo de una operación de RRHH desde nivel de empleado |
| Directorio de prueba con huecos de puesto y extensión | **No medido en este turno** | Integrator, con el Implementer | UC-003 y el ejercicio de R001 |
| Job `Pruebas` que falla cuando no ejecuta prueba | **No en la rama de integración:** esa rama conserva el paso que termina en éxito sin proyecto. La corrección sí está en la rama por defecto | Integrator (`Issue #3`, `Issue #14`) | Ninguno por sí mismo: convierte en interpretable el verde de los tres anteriores |

**Ninguna de las cuatro se declara como riesgo nuevo.** R009 las cubre y su contingencia es la que este informe aplica: declarar la prueba bloqueada y escalar en el mismo turno. Este informe no la compensa con una lectura del código, que `SS-R-09` prohíbe.

## Defects and Incidents

### Fuente autoritativa

El registro de issues del SCM es la fuente única de defectos, con las etiquetas de la guía de contribución del repositorio (`nature:defect`, `severity:*`, `priority:*`, `assigned:<rol>`). Este documento no mantiene recuento paralelo: un recuento en dos sitios deja de coincidir el día en que alguien cierra una issue.

### Defectos observados por este esfuerzo de prueba

**Ninguno, y no es un indicador de calidad.** Ningún escenario de producto se ha ejecutado, así que no ha habido ocasión de observar una desviación. Un registro vacío sobre cero escenarios mide la ausencia de pruebas, no la ausencia de defectos.

**No se reporta tasa de éxito ni densidad de defectos.** Una tasa sobre cero ejecuciones es una ausencia, no un cero, y este informe no convierte la una en el otro. La densidad de defectos exigiría una unidad por página o por mil líneas y ninguna de las dos se ha medido.

Los defectos que las revisiones registran contra los documentos y contra el árbol no son defectos de este esfuerzo de prueba: tienen su clave, su dueño y su condición de cierre en el ledger del Review Record, y este informe los cita solo cuando su contenido condiciona un escenario.

### Incidencias que condicionan la ejecución

| Incidencia | Qué condiciona | Efecto sobre la prueba |
|---|---|---|
| `Issue #2` | La integración del incremento en la rama de integración | Sin fusión no hay árbol que contenga el trabajo, y sin él ningún escenario de producto corre sobre lo que el hito mira |
| `Issue #14` | El flujo de CI de la rama de integración conserva el verde sin prueba | Un verde en esa rama no es evidencia de ejecución; el criterio E2 no se puede citar desde ahí |
| `Issue #3` | El job de pruebas que informa de éxito sin ejecutar prueba | Su corrección es la que hace que un rojo signifique algo; sin ella, un verde no distingue dos estados distintos |
| `Issue #5` | El reintento como unidad con enviador sustituible y la referencia al proyecto que lo contiene | Es el punto de costura de las cuatro propiedades de AC-005: sin él no hay forma de ejercer «red cortada», «POST repetido» ni «techo agotado» sin red real |

El estado de cada una de estas cuatro lo mantiene el registro del SCM; este informe nombra lo que condiciona y no declara su estado.

### Ciclo de vida de un defecto

```plantuml
@startuml
title Ciclo de vida de un defecto - del hallazgo al cierre, y quien cierra cada transicion
hide empty description
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

[*] --> Detectado : el Tester observa una desviacion\nde lo declarado al ejecutar un escenario
Detectado : issue en el registro del SCM con nature:defect y severidad declarada
Detectado --> Triado : el Change Control Manager le asigna prioridad
Triado --> EnCurso : assigned al rol que lo corrige
Triado --> Rechazado : no es un defecto sino alcance no declarado
Rechazado : issue cerrada con su motivo
EnCurso --> EnVerificacion : el rol entrega el cambio con la CI en verde
EnVerificacion --> Cerrado : el Tester reproduce el escenario y pasa
EnVerificacion --> EnCurso : el escenario sigue fallando
Cerrado --> Reabierto : la regresion lo vuelve a poner en rojo
Reabierto --> EnCurso : se retoma el mismo issue
Cerrado --> [*]
Rechazado --> [*]

note right of Detectado
  Un defecto observado en la prueba se
  registra en el registro del SCM, que es
  su unico dueno. El informe de prueba lo
  cita por su clave y no lo cuenta.
end note

note bottom of EnVerificacion
  Cierra el Tester que reproduce el escenario,
  no quien implemento el cambio.
end note

note bottom of Reabierto
  Se reabre el mismo issue, no se abre uno nuevo:
  la regresion corre en cada iteracion.
end note
@enduml
```

## Conclusions

### Veredicto sobre la misión de evaluación

**Misión no cumplida en su mitad de ejecución, y cumplida en su mitad de alcance y de umbrales.** La prueba de arquitectura no ha ejercido ningún escenario de producto, y la causa está medida en el árbol: el proyecto de prueba existe en el incremento, no está integrado, y el flujo de la rama de integración sigue informando de éxito sin ejecutar prueba.

| Objetivo de la misión | Veredicto | Evidencia |
|---|---|---|
| Establecer el alcance de prueba de esta iteración y sus umbrales | Cumplido | Los nueve umbrales de «Umbrales de aceptación», cada uno con punto de medida y con lo que lo invalida |
| Nombrar el objeto de prueba de cada requisito declarado | Cumplido | «Objeto de prueba de cada requisito declarado»: quince filas, doce requisitos funcionales y tres no funcionales, sin hueco |
| Fijar qué riesgos confronta la prueba y cuáles no puede | Cumplido | «Riesgos que la prueba confronta», con lo que la prueba logra y lo que no en cada uno |
| Nombrar la regresión y por qué cada escenario se repite | Cumplido | «Regresión de esta iteración», nombrada por escenario |
| Nombrar las piezas del arnés y el escenario que sostiene cada una | Cumplido | «Arnés de prueba», con lo verificado y lo no medido separados |
| Determinar si la arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009 | **No cumplido — bloqueado** | Cero escenarios de producto ejecutados |
| Verificar AC-001, AC-003 y AC-005 contra los sustitutos | **No cumplido — bloqueado** | Ninguno de los cinco criterios se declara verificado |
| Ejercer R001, R002, R004 y R005 contra un escenario | **No cumplido — bloqueado** | Los escenarios están escritos y no se han corrido |
| Declarar las ausencias en lugar de rellenarlas | Cumplido | Ninguna cifra de ejecución sin ejecución; ninguna tasa sobre cero escenarios; dos piezas del arnés declaradas no medidas |

### Qué significa para el hito LCA

De los criterios de salida que el Iteration Plan fija, este informe se pronuncia sobre cinco:

| Criterio | Qué dice este informe |
|---|---|
| E2 — el arnés está en pie y la CI ejecuta la prueba | **No cumplido en la rama de integración.** El flujo de esa rama informa de éxito sin ejecutar prueba y el proyecto de prueba no está en su árbol; las otras dos piezas no se han medido |
| E3 — la arquitectura se ejecuta y sostiene los tres casos de uso | **No cumplido.** Ningún escenario de producto se ha ejercido, así que no se puede evaluar |
| E5 — las cuatro propiedades de AC-005 y las de AC-001 y AC-003, cada una por separado | **No cumplido.** Sin escenario ejecutado no hay ninguna propiedad medida |
| E10 — todo defecto se ha observado ejecutando, y solo hay tasa si hubo ejecuciones | **Cumplido.** No hay defectos declarados y no se reporta tasa |
| E12 — ninguna cifra en una unidad que este sistema no mide | **Cumplido.** Este informe no declara esfuerzo, coste ni fecha |

**Lo que este documento no dirá hasta que haya ejecución:** que el producto sea correcto, que cumpla NFR-001, o que AC-001 a AC-005 estén satisfechos. Los demás criterios de salida tienen otros dueños y su estado consta en sus artefactos; un informe de prueba que los declarara cerrados estaría afirmando lo que no ha inspeccionado.

```plantuml
@startuml
title Cumplimiento de los criterios de salida que la prueba evalua - Elaboration iteracion 3
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "CUMPLIDOS" {
  class "E10 ningun defecto inventado\nsin ejecucion\nCUMPLIDO" as E10
  class "E12 ninguna cifra en unidad\nque el sistema no mide\nCUMPLIDO" as E12
}

package "NO CUMPLIDOS - bloqueados" {
  class "E2 arnes en pie y la CI\nejecuta la prueba\nNO: la rama de integracion\nda verde sin ejecutar prueba" as E2
  class "E3 la arquitectura se ejecuta\ny sostiene UC-001, UC-003 y UC-009\nNO: cero escenarios de producto" as E3
  class "E5 las cuatro propiedades de AC-005\ny las de AC-001 y AC-003\nNO: ninguna medida" as E5
}

package "DE OTRO DUENO - no los evalua este informe" {
  class "E1 ledger cerrado\ncada rol dueno" as E1
  class "E6 nivel desde token validado\nImplementation Model" as E6
  class "E7 grafo de modulos y CON-019\nImplementation Model" as E7
  class "E8 etiqueta de linea base\nIntegrator y Configuration Manager" as E8
}

class "VEREDICTO DE ESTA DISCIPLINA" as V {
  mision : NO CUMPLIDA en su mitad de ejecucion
  escenarios_de_producto : 0
  criterios_sin_verificar : 5 de 5
  hito_LCA : no alcanzado, y no lo declara este informe
}

E2 --> V
E3 --> V
E5 --> V
E10 --> V
E12 --> V

note right of E2
  El hecho que bloquea es medible y esta en el
  arbol: la pieza existe en el incremento y no
  esta en la rama que el hito mira.
end note

note bottom of V
  Una mision no cumplida por entrada no satisfecha
  se declara, no se compensa con una lectura del
  codigo: SS-R-09 lo prohibe.
end note
@enduml
```

### Qué consume la iteración siguiente

1. **La fusión del incremento en la rama de integración, antes que cualquier escenario.** Es el eslabón que se ha detenido tres veces: corregir no integra, y sin integrar la prueba corre sobre un árbol que no contiene el trabajo. Es la condición de la que dependen los cuatro puntos siguientes.
2. **El proyecto de prueba integrado y referenciando los ocho módulos del producto.** La pieza está escrita; lo que falta es que el árbol que se prueba la contenga.
3. **El flujo de la rama de integración alineado con el que falla sin proyecto.** Un verde que no ejecuta prueba hace que todas las observaciones sobre esa rama sean ininterpretables, incluidas las buenas.
4. **La cola de reintento como unidad ejecutable, antes que cualquier otro escenario.** Es el mecanismo entero de AC-005 y la única evidencia posible de sus cuatro propiedades, que se miden por separado porque un fallo compuesto no dice cuál se rompió.
5. **El nivel de permiso probado con un token emitido para otro cliente del realm y con una variante de capitalización del grupo.** Es la propiedad que convierte el nivel en algo observado, y de ella depende que las cinco rutas auditadas signifiquen algo.
6. **La regresión de esta iteración se nombra por escenario**, con los ocho escenarios de «Regresión» ejecutados o declarados como no ejecutados: un escenario que deja de correr sin que nadie lo note es un riesgo que se pierde en silencio.
7. **NFR-001 se medirá en IOC contra la red corporativa, y las cuatro propiedades de SS-U-15 y nada más.** No se abre un hallazgo por un nivel de conformidad de accesibilidad que ningún stakeholder declaró.
8. **La ejecución no se sustituye por una lectura del código.** Si el arnés vuelve a no estar en pie, este informe volverá a declarar la prueba bloqueada; el remedio es otra iteración, nunca un hito declarado con la prueba bloqueada.