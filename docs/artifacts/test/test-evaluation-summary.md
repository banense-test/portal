## Document Control
- **Phase:** Inception
- **Status:** Borrador para la revisión de hito de Inception iteración 4
- **Milestone Target:** LCO — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración

[OMITTED: Test Plan — trigger not fired. El Development Case §5.2 no lo declara disparado: no hay entrega formal, ni auditoría regulatoria, ni reporte de prueba contractual. La misión de evaluación y el alcance de prueba por iteración viven aquí y en el Iteration Plan]

## Test Scope
**Misión de Evaluación — Inception, iteración 4.**

**Propósito.** Determinar si el baseline de esta iteración se puede ejecutar como plan de prueba, con cada uno de los 15 requisitos declarados apoyado en un elemento que el baseline declara **hoy** y en un escenario escrito contra la **propiedad** de ese elemento, no contra una redacción del documento que lo describe ni contra el estado de un registro que vive en otra parte. La misión no cambia de forma respecto a la iteración 3; cambia la exigencia sobre el anclaje: un escenario que se apoya en una frase que puede envejecer sin que el componente cambie no tiene objeto de prueba estable.

**Enfoque.** La prueba se ejerce sobre lo revisable, no sobre lo ejecutable: el baseline de requisitos, el Risk List y la arquitectura candidata. La única evidencia de ejecución que existe es la de la CI del proyecto (CON-008).

**Alcance.** Los 12 requisitos funcionales y los 3 NFR, cada uno con el elemento que lo realiza o del que deriva, y los 5 criterios de aceptación con su método de evidencia. Nada nuevo: esta iteración no añade alcance y la misión no lo busca.

**Recursos.** Los sustitutos (emisor OIDC de prueba y directorio de prueba, CON-014) y la CI del proveedor SCM. Un solo entorno; su justificación está en «Recursos» más abajo.

**Monitorización.** El registro de issues del SCM es la fuente autoritativa de defectos y el resultado de la CI la señal de integridad del build. Este documento no mantiene un recuento paralelo de ninguno de los dos, ni fija el identificador de una ejecución concreta.

**Lo que esta misión NO es.** No es un criterio de aceptación del producto y no sustituye a AC-001 a AC-005. Una misión de evaluación cumplida en Inception no declara verificado nada que nadie haya ejecutado, y esta iteración no ejecuta nada del producto.

**Por qué la misión se estrecha otra vez.** La iteración 1 preguntó «¿es verificable?». La iteración 2 preguntó «¿contra qué elemento se ejecuta?». La iteración 3 preguntó «¿el elemento contra el que escribí el escenario sigue siendo el que el baseline declara?». Esta iteración añade la pregunta que ninguna de las tres hacía: **¿el escenario se apoya en una propiedad que no caduca, o en una frase que puede dejar de ser cierta sin que el componente cambie?** Un escenario anclado en «estas cuatro aristas están confirmadas» caduca el día en que la confirmación ocurre, sin que cambie ni el requisito, ni el componente, ni la arista. El anclaje correcto es la descripción del componente y la decisión que la fija.

```plantuml
@startuml
title Mision de evaluacion de Inception iteracion 4 — del baseline corregido al veredicto de testabilidad

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Recibir el baseline de la iteracion;
note right
  El incremento de esta iteracion no es
  codigo ejecutable: es el baseline de
  requisitos, riesgos y arquitectura
  candidata sobre el que se re-sanciona.
end note
:Partir de los 15 requisitos declarados\ny de los 5 criterios de aceptacion;
while (quedan requisitos por evaluar?) is (si)
  :Localizar en la tabla de trazabilidad del SAD\nel elemento que lo realiza o del que deriva;
  if (hay elemento que responde?) then (si)
    :Releer ese elemento en el SAD de hoy:
    el escenario se escribe contra la propiedad
    que el componente declara ahora;
    if (el escenario apoya en una propiedad\ndel elemento y no en el estado de un registro?) then (si)
      :Listo para ejecutar:
      elemento, escenario y sustituto nombrados;
    else (no)
      :Anclaje caduco:
      reescribir el escenario contra la decision
      que fija el comportamiento del componente;
    endif
  else (no)
    :Defecto de testabilidad:
    el requisito no tiene objeto de prueba;
  endif
endwhile (no)
:Contrastar la tabla con la declarada en la iteracion\nanterior y registrar solo lo que cambio, con su causa;
if (la mision se cumple?) then (si)
  :Veredicto: el baseline es ejecutable como plan de prueba;
else (no)
  :Veredicto: no lo es, con el requisito
  sin objeto de prueba nombrado;
endif
:Registrar el resultado aqui y los defectos\nen el registro de issues del SCM;
stop
@enduml
```

### El ciclo de evaluación, iteración a iteración

La misión se reformula en cada iteración sobre el incremento de esa iteración. Lo que no cambia es la forma del ciclo: misión primero, escenarios obligatorios después, veredicto contra la misión y no contra un porcentaje de éxito.

```plantuml
@startuml
title Mision de evaluacion — el ciclo de prueba por iteracion y su criterio de salida

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Fijar la Mision de Evaluacion del incremento:\nobjetivos, alcance, recursos y monitorizacion;
note right
  La mision se acuerda antes de planificar.
  Sin ella no hay criterio para decidir
  si la iteracion es aceptable.
end note
:Seleccionar los casos de uso del incremento\ny los escenarios que deben pasar;
:Comprobar que los sustitutos y el arnes\nexisten y responden (CON-014);
if (hay arnes y sustitutos?) then (no)
  :Declarar la prueba bloqueada
  y escalarlo en el mismo turno;
  stop
else (si)
endif
:Ejecutar los escenarios obligatorios de la iteracion:
corte de red y reintento (AC-005);
primer uso sin formacion (AC-004);
umbrales de NFR-001;
:Registrar el resultado contra la mision,
no contra un porcentaje de exito;
if (la mision se cumple?) then (si)
  :Veredicto: incremento aceptable;
else (no)
  :Veredicto: incremento no aceptable,
  con el objetivo incumplido nombrado;
endif
:Registrar defectos e incidencias en el SCM\ny alimentar la iteracion siguiente;
note right
  Cada iteracion repite los escenarios
  de las anteriores: sin regresion, la
  deuda de defectos no descubiertos
  se acumula.
end note
stop
@enduml
```

### Estrategia de prueba

Cinco reglas gobiernan la prueba de todo el proyecto. Ninguna es una preferencia de método: cada una deriva de una restricción declarada, de un riesgo del Risk List o de un hecho del baseline.

| Regla | Qué obliga | Origen |
|---|---|---|
| Se prueba contra sustitutos, nunca contra los sistemas reales | El emisor OIDC de prueba y el directorio de prueba son el único entorno de prueba que existe. El directorio de prueba lleva puesto y extensión vacíos desde la primera ejecución, para que R001 se manifieste de nuestro lado | CON-014, CON-015, CON-016, R001 |
| Tres escenarios son obligatorios en toda iteración | Corte de red con reintento hasta 5 minutos sin duplicado (AC-005); primer uso sin formación previa (AC-004); medición de carga de página y de la operación de fichar (NFR-001) | Development Case (Test), `docs/CONTRIBUTING.md` §4, R002, R005 |
| La regresión es acumulativa | El conjunto de escenarios de una iteración incluye los de las anteriores. Un escenario que dejó de ejecutarse es un defecto que ya no se descubre | AC-005 (se repite en cada iteración según el Iteration Plan) |
| El escenario se ancla en la propiedad del componente, no en el estado de un registro | Un escenario escrito contra «tal confirmación está pendiente» o contra «la CI corrió en tal ejecución» caduca sin que cambie ni el requisito ni el componente. El anclaje es la descripción que el baseline declara del elemento y la decisión que la fija —ADR-004, `SS-F-08`—, que no envejecen cuando el registro las actualiza | ADR-004, `SS-F-08`, `Test Evaluation Summary#F1` |
| La prueba no posee la calidad | El veredicto es sobre el incremento; la corrección es del rol que lo construyó. Un defecto se cierra cuando el escenario se reproduce, no cuando alguien lo declara resuelto | RUP, Test Manager |

**Los dos grupos de auditoría se prueban por separado, y esa separación es una prueba en sí misma.** NFR-003 exige autor y marca de tiempo para publicar, editar y despublicar una noticia y para cambiar la categoría de un trabajador, y exige **además** valor anterior y motivo solo para la corrección de un fichaje. Se escriben casos distintos para los dos grupos de modo que rellenar valor anterior donde no toca sea un fallo visible y no una comodidad. Es cómo R006 se detecta en la prueba y no en producción.

**La ruta de fichar no escribe en el rastro de auditoría, y el escenario lo tiene que reflejar.** ADR-004 declara que un fichaje normal no escribe en COMP-006, y NFR-003 no enumera el fichaje entre las acciones que exigen rastro. Un escenario que espere una fila de auditoría por pulsación estaría midiendo algo que nadie pidió, y uno que dé por hecho que la escritura de la marca y la del rastro son la misma transacción estaría midiendo el esquema de dos componentes como si fuera uno. El escenario de FR-001 verifica la marca y su no duplicado; el de FR-003 verifica el rastro de la corrección.

### Riesgos del Risk List que la prueba tiene que confrontar

Los identificadores y las magnitudes son los del Risk List y no se reenumeran aquí. Esta tabla declara **qué escenario ejerce cada riesgo y en qué iteración**. Ejercer un riesgo no es retirarlo: un escenario convierte un riesgo en un hecho conocido, y la causa solo desaparece cuando la etapa que la produce la elimina.

**En Inception iteración 4 no se ejerce ninguno.** No hay ejecutable, así que ninguno de los escenarios de esta tabla se ha corrido y ninguno de estos riesgos se declara confrontado. La columna de iteración es el compromiso de cuándo se ejerce, no un registro de algo ocurrido.

| Riesgo | Cómo lo confronta la prueba | Iteración en que se ejerce |
|---|---|---|
| R001 — huecos de puesto y extensión en AD | El directorio de prueba trae entradas con puesto y extensión vacíos desde la primera ejecución; el escenario exige que el campo se muestre vacío sin ocultar al compañero (SS-U-08) | Elaboration It-1 |
| R002 — adopción del fichaje (propietario: Test Manager) | Escenario de primer uso sin instrucción previa; si el escenario necesita explicación, el defecto está en la pantalla | Desde Elaboration It-1, en cada iteración |
| R004 — divergencia entre sustitutos y sistemas reales | Los valores de conexión se leen de configuración, no de código; el escenario de login corre contra el emisor de prueba y el de directorio contra el directorio de prueba, sin ningún valor real | Desde Elaboration It-1 |
| R005 — hora del fichaje sellada por el cliente | Escenario de reloj de cliente desviado, para que la magnitud del desvío sea un hecho conocido; la hora sellada debe sobrevivir al reintento | Desde Elaboration It-1, en cada iteración |
| R006 — un molde único para dos juegos de campos | Casos separados para los dos grupos de auditoría; valor anterior o motivo presentes donde NFR-003 no los pide se registra como defecto | Elaboration It-1 (corrección de fichaje) y Construction It-1 (noticias y categoría) |
| R007 — hora local ambigua en el cambio de hora | Una marca en la hora repetida de octubre, exportada al CSV; dos marcas del mismo empleado no pueden quedar indistinguibles | Construction It-2 |

**Lo que la prueba no puede tocar, y no es un hueco.** La disponibilidad, la configuración y la propiedad de Keycloak y de AD no se prueban: son de Infraestructura y no se registran como riesgos de este proyecto (CON-016). Lo que sí se prueba es que cada caso de uso funcione correctamente contra los sustitutos.

### Recursos

| Recurso | Qué es | Por qué es suficiente | Qué no se aporta, y por qué |
|---|---|---|---|
| Emisor OIDC de prueba | Sustituto de Keycloak, que el equipo controla | Es la única forma de probar el login sin depender de la operación del sistema real (CON-014). El cliente OIDC del portal ya está registrado en Keycloak, así que la forma del login se puede contrastar cuando llegue la validación de CON-015 | Ningún entorno de identidad adicional: no hay un tercer nivel de permiso que probar (SS-F-02) |
| Directorio de prueba | Sustituto de AD, con los atributos declarados y entradas con puesto y extensión vacíos | Ejerce R001 del lado del equipo antes de que aparezca con datos reales | Ninguna copia del directorio real: el dato del empleado no se copia a ningún sitio (CON-012) |
| CI del proveedor SCM | Ejecuta build y pruebas; nunca guarda datos ni credenciales de producción y nunca despliega (CON-008) | Es el único arnés de ejecución que el proyecto necesita y ya está declarado por el Integrator | Ningún entorno de preproducción ni de staging: la CI no despliega y el portal se ejecuta en un único destino |
| Roles de prueba | Test Designer, Tester y Test Analyst, según el perfil del Iteration Plan | La prueba de Inception es de un solo rol; los otros tres entran con el primer ejecutable en Elaboration | Ningún rol de prueba adicional: `real-time-system = false` apaga al Capsule Designer y no hay prueba de tiempo real |

**No hay cifra de gasto ni de tamaño.** CON-009 no declara presupuesto de tokens y prohíbe al equipo fijar uno; el alcance no se recorta ni se aplaza para caber en una estimación. La intensidad de Test en Inception es Low según el Development Case, y el primer pronóstico de gasto se escribe cuando una fase cierre con gasto medido.

**Un solo entorno, y esa es la justificación.** No hay entorno de integración separado del de prueba porque no hay nada que integrar entre procesos: es una aplicación web única sobre un almacén único (ADR-001, ADR-005). Añadir entornos multiplicaría los sitios donde los sustitutos pueden divergir de los reales, que es exactamente R004.

### Criterios de entrada y de salida del esfuerzo de prueba

Cualitativos en esta fase: no se declaran umbrales numéricos, y fijarlos ahora sería inventar cifras que nadie declaró.

| | Criterio |
|---|---|
| **Entrada a la ejecución** | Los sustitutos existen y responden, y el build de la CI compila el árbol. Sin lo primero la prueba se declara bloqueada y se escala en el mismo turno |
| **Entrada a la ejecución** | El caso de uso que se va a probar está especificado: un escenario se ejecuta contra un flujo escrito, no contra una idea del flujo |
| **Entrada a la ejecución** | El escenario se escribe contra la descripción que el baseline declara hoy del componente que cita, y su anclaje es la propiedad de ese componente y la decisión que la fija. Un escenario apoyado en el estado de un registro ajeno —una confirmación pendiente, un identificador de ejecución— no es criterio de entrada: caduca sin que el componente cambie |
| **Salida aceptable** | La Misión de Evaluación de la iteración se cumple, con los escenarios obligatorios ejecutados y sus resultados registrados |
| **Salida aceptable** | Ningún defecto `severity:blocker` ni `severity:major` de los escenarios probados queda abierto sobre alcance declarado |
| **No es criterio de salida** | Cero defectos, o un porcentaje de éxito del 100 %. Es el anti-patrón de la perfección: el criterio es la misión cumplida, no la ausencia de hallazgos |

**La entrada a la ejecución de esta iteración no se cumple y no se espera que se cumpla.** No hay caso de uso implementado que ejecutar; la prueba de esta iteración es de lectura del baseline. Los criterios de arriba gobiernan la ejecución a partir de Elaboration It-1 y se enuncian aquí para que la primera iteración con ejecutable no los improvise.

### Ciclo de vida de un defecto

Un defecto tiene estados y transiciones, y el estado vive en el registro del SCM, no en la prosa de este documento.

```plantuml
@startuml
title Ciclo de vida de un defecto — del hallazgo al cierre en el registro SCM

hide empty description
skinparam shadowing false
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

[*] --> Detectado : el Tester observa una desviacion\nde lo declarado
Detectado : issue en el SCM con etiqueta
nature:defect y severidad declarada
Detectado --> Triado : el Change Control Manager
la clasifica y le asigna prioridad
Triado --> EnCurso : etiqueta assigned:<rol>
Triado --> Rechazado : no es un defecto,
es alcance no declarado
Rechazado : issue cerrada con el motivo
EnCurso --> EnVerificacion : el rol entrega el cambio
con la CI en verde
EnVerificacion --> Cerrado : el Tester reproduce
el escenario y pasa
EnVerificacion --> EnCurso : el escenario sigue fallando
EnVerificacion --> Reabierto : la regresion lo vuelve
a poner en rojo
Reabierto --> EnCurso : se retoma el mismo issue
Cerrado --> [*]
Rechazado --> [*]

note right of Detectado
  Un defecto sin severidad declarada no
  llega a ningun rol: la etiqueta es el
  contrato (docs/CONTRIBUTING.md, seccion 2).
end note

note bottom of EnVerificacion
  El cierre lo hace el Tester que reproduce
  el escenario, no quien implemento el cambio.
  Una correccion que no se puede reproducir
  no cierra el defecto.
end note

note bottom of Reabierto
  Un defecto cerrado que vuelve a fallar
  se reabre en el mismo issue: no se abre
  uno nuevo. La regresion es obligatoria
  en cada iteracion.
end note
@enduml
```

### De qué depende el objeto de prueba

```plantuml
@startuml
title De que depende el objeto de prueba de un requisito cuando el baseline declara un componente

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Elemento que responde — Software Architecture Document" {
  class "COMP-004\nServicio de fichaje" as C4 {
    escrituras_por_pulsacion : una
    rastro_de_auditoria_en_fichar : no
    clave_de_idempotencia : si
  }
  class "COMP-006\nRastro de auditoria" as C6 {
    escribe_en_ruta_de_fichaje : no
  }
  class "COMP-002\nPersistencia" as C2 {
  }
}

package "Objetos de prueba — Test Evaluation Summary" {
  class "FR-001 FR-002 FR-011 NFR-001" as FICH
  class "FR-003 FR-006 FR-008 FR-010 NFR-003" as AUD
}

package "Especificaciones que el escenario consume" {
  class "ADR-004" as ADR4
  class "SS-F-08" as SSF8
  class "UC-001 UC-004 UC-008 UC-009" as UCS
}

FICH --> C4 : responde
AUD --> C4
AUD --> C6 : responde

UCS --> C4 : realiza
ADR4 --> C4 : fija la decision
SSF8 --> C4 : fija el contrato de auditoria
C4 --> C6 : dependsOn
C4 --> C2 : dependsOn

note bottom of C4
  El objeto de prueba cita el componente
  y no el caso de uso: el componente es
  lo que se puede ejecutar y lo que el
  baseline declara hoy.
end note

note bottom of UCS
  Cuatro realizaciones convergen en un
  componente. El escenario de las cuatro
  se escribe contra la descripcion vigente,
  una escritura por pulsacion y ninguna
  fila de rastro en la ruta de fichar.
end note

note right of C6
  R006 se detecta aqui: si un escenario
  exige valor anterior o motivo en la
  ruta de fichar, el molde se ha unificado
  y donde NFR-003 no lo pide.
end note
@enduml
```

## Test Summary
### Lo que se ha ejecutado en esta iteración

Nada del producto. Inception no entrega un ejecutable, esta iteración corrige documentos y la misión no pide ejecución. Ningún caso de uso está implementado, ningún escenario de AC-001 a AC-005 se ha ejecutado y NFR-001 no se ha medido: declarar lo contrario sería declarar verificado lo que nadie ha ejecutado.

Lo que sí existe como evidencia de ejecución es la CI, declarada por el Integrator y gobernada por `.github/workflows/ci.yml`. Su estado se lee de la CI del proyecto, que es su dueño: este documento no fija el identificador de una ejecución, porque una cita de run queda obsoleta cada vez que la CI corre y el veredicto de integridad quedaría apoyado en una ejecución anterior a la del hito que se revisa. La CI compila el árbol completo de `src/` y `tests/`. Su trabajo «Pruebas» busca proyectos de prueba bajo `tests/` y, mientras no encuentre ninguno, sale por la rama que no ejecuta prueba alguna. Esa condición se sostiene en esta iteración: ningún trabajo de esta iteración añade proyectos de prueba, y el arnés entra con la selección de paquetes de Elaboration.

**Consecuencia para el veredicto:** no existe todavía ninguna prueba automatizada de la que extraer una tasa de éxito, y por eso este documento no reporta ninguna. Una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia.

### Los cinco criterios de aceptación y la evidencia que los cierra

La iteración en que cada AC se verifica la fija el Iteration Plan y no se repite aquí. Lo que esta sección añade es **cómo se produce la evidencia y quién la produce**.

| AC | Método de la evidencia | Quién la produce | Qué la invalida |
|---|---|---|---|
| AC-001 | Recorrido de UC-001 de entrada a salida sin intervención de nadie del proyecto, contra los sustitutos | Tester, con el escenario escrito | Cualquier ayuda de RRHH o del equipo durante el recorrido |
| AC-002 | UC-005 ejecutado de principio a fin sin que ningún rol del proyecto toque la pantalla | Tester, con el actor «RRHH» | Que alguien del equipo complete un campo o explique un paso |
| AC-003 | Medición de SS-P-03: del acceso al directorio al dato encontrado, cronometrada | Tester; en Transition, con un empleado real | Que la medición se haga conociendo ya la pantalla; un tiempo medido por el equipo no es evidencia de AC-003 |
| AC-004 | Escenario de primer uso sin instrucción previa, en la prueba de cada iteración (SS-U-03) | Tester | Que el escenario se preceda de una explicación. La formación no está en el alcance |
| AC-005 | Corte de red provocado hasta 5 minutos; la marca queda con la hora del botón y sin duplicarse | Tester, en la prueba de cada iteración | Un corte provocado deteniendo el proceso del servidor en lugar de la red: no es el mismo fallo |

**AC-004 y AC-005 no se miden una vez: se repiten en cada iteración.** Son los dos únicos criterios cuyo incumplimiento es acumulativo y silencioso —R002 y R005 se degradan sin hacer ruido— y por eso el Development Case los hace obligatorios en toda iteración.

**Ninguno de los cinco se ha verificado.** El incremento de esta iteración es el baseline corregido, no un producto; cada criterio tiene su iteración en el Iteration Plan y su método aquí, y nada más se afirma de ellos.

**BG-001 no es verificable y el test effort no lo intenta.** El stakeholder declara el objetivo y declara a la vez que no hay línea base sobre la que medir ese 50 %. Una medición inventada sería peor que su ausencia. BG-002 sí es observable —ningún fichaje nuevo se registra fuera del portal— pero se observa en producción a lo largo del tiempo, no en una prueba. BG-003 se observa sobre 200 empleados durante 3 meses, igualmente fuera de la prueba.

### Objeto de prueba de cada requisito declarado

El resultado central de esta iteración. Para cada requisito declarado se nombra el elemento del baseline que responde por él, el escenario que lo ejerce y el sustituto contra el que se ejecuta; una fila incompleta dice qué falta y no lo llena.

El elemento de la columna «Responde» procede de la tabla de trazabilidad del Software Architecture Document y se cita tal como está registrado allí, sin reclasificarlo. **La columna «Escenario» se contrastó contra la propiedad que cada componente declara hoy en el SAD y contra la decisión que la fija —ADR-004, `SS-F-08`—, no contra una frase sobre el estado de un registro.**

| Requisito | Responde | Escenario que lo ejerce | ¿Objeto de prueba completo? |
|---|---|---|---|
| FR-001 | COMP-004 | Recorrido de entrada y salida con confirmación e histórico del mes en curso, más los dos escenarios de UC-004. Verifica la marca y su hora; no espera fila de auditoría por pulsación | Sí |
| FR-002 | COMP-004 | CSV del mes natural completo en hora local de Europe/Madrid, abierto en herramienta de hoja de cálculo | Sí |
| FR-003 | COMP-004, COMP-006 | Corrección e inserción con autor, marca del acto, valor anterior y motivo; rechazo con motivo vacío. Aquí sí hay fila de rastro, y es el único escenario de fichaje que la espera | Sí |
| FR-004 | COMP-005 | Noticias ordenadas por fecha, filtro por las cuatro categorías y banner de la destacada | Sí |
| FR-005 | COMP-005, COMP-006 | Publicación con los cuatro campos, con autor y marca de tiempo en el rastro | Sí |
| FR-006 | COMP-005, COMP-006 | Cada edición deja su propio registro: el rastro conserva lo que la gente leyó | Sí |
| FR-007 | COMP-005, COMP-006 | Despublicar oculta y la fila no se borra | Sí |
| FR-008 | COMP-005 | Destacar al publicar y al editar, quitar el destacado y dejar ninguna | Sí |
| FR-009 | COMP-003 | Búsqueda por nombre, departamento y oficina, más el filtro por categoría que añade el diseño (CON-019) | Sí |
| FR-010 | COMP-003, COMP-006 | Asignar, cambiar y dejar vacía la categoría; la escritura va a la base del portal y no a AD | Sí |
| FR-011 | COMP-004 | Corte de red, reintento con la misma clave hasta 5 minutos, misma hora sellada y una sola marca | Sí |
| FR-012 | COMP-001, COMP-003, COMP-005 | Aviso de «sin conexión» en directorio y noticias; y lo contrario: nada se guarda en el cliente fuera de la pulsación pendiente (SS-D-09) | Sí |
| NFR-001 | COMP-004 | Medición de extremo a extremo en la interacción real, con los dos umbrales declarados | Sí |
| NFR-002 | COMP-001, COMP-006 | Que una caída a mitad de operación no pierda lo confirmado, no duplique un fichaje ni deje un rastro a medias | **Parcial** — solo la mitad del portal |
| NFR-003 | COMP-006 | Los dos grupos de campos probados por separado; valor anterior o motivo donde no tocan es un defecto | Sí |

**Las dos ausencias, explicitadas y no rellenadas.**

**NFR-002 solo es verificable en su mitad del portal.** La ventana de servicio de lunes a viernes de 7:00 a 19:00 y la tolerancia a fallos del parque las responde el Equipo de Infraestructura y no son de este proyecto (CON-016). El SAD lo registra así en su tabla de trazabilidad: COMP-001 y COMP-006 responden por la mitad observable —sin estado entre peticiones, y acción auditada y rastro escritos en la misma transacción—, y ni una arista ni la otra prometen un objetivo de recuperación ni un nivel de redundancia, porque NFR-002 no los declara. La prueba apunta a esos dos componentes. Probar la ventana horaria sería probar el parque, y una cifra de recuperación aquí sería inventada.

**FR-012 tiene tres componentes y no uno**, porque el aviso de «sin conexión» aparece en dos casos de uso con UI distinta y la restricción que lo hace posible —no guardar nada en el cliente— es una propiedad del borde web. Los tres se ejercen con el mismo escenario y se enuncia así para que ninguno quede sin dueño de prueba.

### La fila que cambió, y por qué

Un solo objeto de prueba se aparta de la lectura ingenua de su requisito, y no porque el requisito haya cambiado: **FR-001**. El SAD declara que un fichaje normal no escribe en el rastro de auditoría (ADR-004), y NFR-003 no enumera el fichaje entre las acciones que exigen rastro. Un escenario de FR-001 que esperase una fila de auditoría estaría exigiendo algo que ningún requisito declarado pide, y su fallo sería un defecto inventado por la prueba.

Lo que el escenario de FR-001 verifica es lo que el requisito declara: que la marca queda registrada con la hora del botón, que el histórico del mes en curso la muestra y que no se duplica. El rastro de la ruta de fichar se verifica donde NFR-003 lo pide —en la corrección e inserción de RRHH, escenario de FR-003— y en ningún otro sitio.

**Las otras catorce filas no se mueven**, y esa es la comprobación que hace esta sección: contrastadas contra la propiedad que el SAD declara hoy de cada componente y contra la decisión que la fija, ninguna otra cita un componente cuyo comportamiento declarado se haya movido. Ninguna corrección de documento de esta iteración mueve un objeto de prueba: lo que puede moverlo es un cambio en el comportamiento declarado de un componente, y ninguna de las correcciones de esta iteración toca uno.

**El anclaje de las cuatro realizaciones de COMP-004, y por qué no depende de una confirmación.** UC-001, UC-004, UC-008 y UC-009 realizan COMP-004 y el contrato que el escenario de las cuatro consume es el que fijan ADR-004 y `SS-F-08`: una inserción por pulsación, clave de idempotencia, y ninguna escritura en el rastro de auditoría en la ruta de fichar. Esas dos piezas son decisiones del baseline, no el estado de un registro, y no envejecen cuando el ledger de hallazgos o el grafo de traza se mueven. Esta disciplina no confirma ni retira aristas de traza —eso es del dueño de los casos de uso y de la lente que emitió el hallazgo—; lo que declara es el anclaje del escenario, que es la propiedad del componente y no su marca.

```plantuml
@startuml
title Destino de cada requisito declarado — objeto de prueba y limite del esfuerzo

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle

package "Verificable con objeto de prueba nombrado" {
  class "12 requisitos funcionales\nFR-001 a FR-012" as OK1
  class "NFR-001 — COMP-004" as OK2
  class "NFR-003 — COMP-006" as OK3
}

package "Verificable solo en parte" {
  class "NFR-002 — COMP-001 y COMP-006\nla ventana de servicio L-V 07:00-19:00\nes del parque (CON-016)" as PART
}

package "Fuera del esfuerzo de prueba" {
  class "BG-001 — sin linea base declarada\nno hay sobre que medir un 50 por ciento" as OUT
}

class "Un objeto de prueba es un elemento con\nidentificador, no una frase del documento" as RULE

OK1 --> RULE
OK2 --> RULE
OK3 --> RULE
PART --> RULE
OUT --> RULE

note bottom of PART
  La prueba apunta a COMP-001 y a COMP-006,
  no a una descripcion de la mitad del portal:
  una frase no se puede ejecutar.
end note

note bottom of OUT
  No es un hueco del esfuerzo de prueba:
  es un objetivo que el stakeholder declaro
  sin linea base sobre la que medir.
end note
@enduml
```

## Defects and Incidents
### Fuente autoritativa

El registro de issues del SCM es la fuente única de defectos, con las etiquetas de `docs/CONTRIBUTING.md` §2 (`nature:defect`, `severity:*`, `priority:*`, `assigned:<rol>`). Este documento no mantiene ningún recuento paralelo: un recuento en dos sitios deja de coincidir el día en que alguien cierra una issue. El registro está vacío y este documento no lo parafrasea.

### Defectos

**No hay ninguno registrado, y no es un indicador de calidad.** Ningún escenario se ha ejecutado, así que no ha habido ocasión de observar una desviación. Un registro de defectos vacío sobre cero ejecuciones mide la ausencia de pruebas, no la ausencia de defectos, y este documento no lo presenta como buena noticia.

Los hallazgos que las revisiones de hito registran contra el baseline no son defectos de este esfuerzo de prueba: son defectos de contenido de los documentos que los contienen, tienen dueño distinto y se cierran en el registro de hallazgos, no aquí. Este documento no declara el estado de ninguno de ellos: los cita por su clave cuando su contenido condiciona un escenario, y el estado lo mantiene el ledger.

`Test Evaluation Summary#F1` es el único hallazgo registrado contra este documento, y su dueño es esta disciplina. Lo que pedía era de anclaje, no de contenido de prueba: el criterio de entrada daba por pendiente una confirmación ajena y la cita de integridad fijaba el identificador de una ejecución de CI. Ambas cosas caducan sin que cambie ni un requisito ni un componente. Lo corregido está en «Estrategia de prueba» —la regla se enuncia por la propiedad que no caduca—, en «Criterios de entrada y de salida» —el anclaje exigido es la propiedad del componente y la decisión que la fija—, en «Lo que se ha ejecutado» —la CI se remite a su dueño— y en «De qué depende el objeto de prueba», cuyo diagrama ya no da nada por pendiente.

### Incidencias

**Ninguna incidencia bloqueante del esfuerzo de prueba.** Los tres recursos que podrían bloquearlo están sin resolver por diseño: son trabajo de Elaboration y así están declarados en el Iteration Plan.

| Recurso | Estado que necesita la prueba | Quién lo resuelve |
|---|---|---|
| Emisor OIDC de prueba | Existir y responder antes de Elaboration It-1 | El equipo, contra valores de configuración (CON-014) |
| Directorio de prueba con huecos de puesto y extensión | Existir con esos huecos desde la primera ejecución | El equipo (CON-014, R001) |
| Arnés de prueba en `tests/` | Un proyecto de prueba que la CI ejecute | Entra con la selección de paquetes de Elaboration |

Ninguna de las tres está hoy en pie, y por eso la prueba de esta iteración no ha ejecutado nada. Ninguna es un bloqueo del hito: el incremento de esta iteración es el baseline corregido y no un ejecutable.

**Las tres se declaran como carencia con dueño, no como riesgo nuevo.** Su existencia está en el Risk List cuando corresponde cubrirla (R004 y R001) y en el Iteration Plan cuando es trabajo de otra iteración. Levantar aquí un riesgo de arnés sería duplicar un riesgo que ya tiene dueño y una mitigación declarada.

## Conclusions
### Veredicto sobre la Misión de Evaluación

**Misión cumplida en su parte de evaluación, sin ejecución que reportar.**

| Objetivo de la misión | Veredicto | Evidencia |
|---|---|---|
| Establecer la estrategia de prueba del proyecto | Cumplido | Las cinco reglas de «Estrategia de prueba», cada una derivada de una restricción declarada, de un riesgo del Risk List o de un hecho del baseline |
| Determinar si cada requisito declarado es verificable | Cumplido en la iteración 1 | 12 de 12 requisitos funcionales verificables; 2 de 3 NFR verificables por completo |
| Determinar **contra qué elemento** se ejecuta cada requisito | Cumplido | «Objeto de prueba de cada requisito declarado»: 15 filas, cada una con el componente que responde y el escenario que lo ejerce |
| Contrastar el escenario contra la descripción vigente del componente | Cumplido | Relectura de las 15 filas contra el SAD actual: una se aparta de la lectura ingenua (FR-001, por ADR-004) y catorce se sostienen sin cambio |
| Anclar el criterio de entrada en la propiedad del componente y no en el estado de un registro ajeno | Cumplido | La regla de «Estrategia de prueba» y el criterio de entrada enuncian el anclaje por la propiedad; ningún identificador de ejecución de CI ni confirmación ajena queda fijado en el documento |
| Declarar las ausencias en lugar de rellenarlas | Cumplido | NFR-002 solo en su mitad del portal; BG-001 fuera del esfuerzo de prueba; ninguna cifra de cobertura ni de éxito |
| Fijar qué escenarios son obligatorios en toda iteración | Cumplido | AC-005, AC-004 y NFR-001, más la regresión acumulativa |
| Ejecutar cualquier escenario del producto | **No aplicable en esta iteración** | El incremento es el baseline corregido; ningún ejecutable |
| Verificar AC-001 a AC-005 | **No aplicable en esta iteración** | Cada criterio tiene su iteración en el Iteration Plan y su método en «Test Summary» |

### Qué significa para el hito LCO

La disciplina de prueba **no bloquea** el hito con un Major. El registro de issues del SCM está vacío y esta disciplina no tiene ninguna CR abierta de la que sea dueña. El único hallazgo registrado contra este documento es `Test Evaluation Summary#F1`, Minor, y su corrección está en el contenido de hoy: es de anclaje, no de alcance, y no retiene la puerta.

Lo que aporta al hito en esta iteración es concreto: **cada uno de los 15 requisitos declarados tiene un elemento del baseline que responde por él, y el escenario de cada uno se apoya en una propiedad de ese elemento y en la decisión que la fija, no en el estado de un registro.** Un escenario anclado en «esta confirmación sigue pendiente» o en «la CI corrió en tal ejecución» caduca sin que cambie ni el requisito ni el componente, y produce en Elaboration un fallo que no es del producto. Esa condición ya no se cumple en este esfuerzo de prueba.

**Lo que este documento no dice, y no dirá hasta que haya ejecución:** que el producto sea correcto, que cumpla NFR-001, o que AC-001 a AC-005 estén satisfechos. Ninguno de los cinco se ha verificado y ninguno se declara verificado aquí. El hito LCO no se alcanza ni se cierra en este documento; el veredicto lo emite el ReviewCoordinator.

**R002 es del esfuerzo de prueba y sigue ejercido, no retirado.** La adopción del fichaje se ejerce con el escenario de primer uso sin formación previa, que se repite en cada iteración desde Elaboration It-1. Ningún escenario se ha corrido en Inception, así que el riesgo está declarado y sin confrontar.

```plantuml
@startuml
title La disciplina de prueba en Inception — de la mision de It-1 a la entrada de Elaboration

hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Inception It-1 — mision cumplida" {
  class "Requisito por requisito:\nverificable, o verificable no" as M1
}

package "Inception It-2 — mision cumplida" {
  class "Objeto de prueba por requisito:\nque elemento responde y que escenario lo ejerce" as M2
}

package "Inception It-3 — mision cumplida" {
  class "Escenario releido contra la descripcion\nvigente del componente" as M25
}

package "Inception It-4 — mision de esta iteracion" {
  class "La correccion de esta iteracion no mueve\nel objeto de prueba de ningun requisito" as M26
}

package "Elaboration It-1 — mision siguiente" {
  class "Ejecucion contra los sustitutos:\nUC-001, UC-003 y UC-009" as M3
}

class "Lo que la prueba no declara en Inception" as NEVER {
  producto_correcto : no ejecutado
  ac_verificados : ninguno
  hito_cerrado : no es del test effort
}

M1 --> M2 : estrecha el foco al elemento
M2 --> M25 : relee el componente
M25 --> M26 : contrasta la correccion
M26 --> M3 : entrega el mapa de objetos de prueba vigente
M3 --> NEVER

note bottom of M26
  Una correccion de contenido puede mover
  un escenario sin mover un requisito, un
  componente ni una arista. Se comprueba
  contra la decision que lo fija.
end note

note bottom of NEVER
  Ninguna mision de Inception convierte
  una ausencia de ejecucion en una cifra.
end note
@enduml
```

### Para Elaboration It-1

1. **Levantar el arnés antes que los casos de uso.** El emisor OIDC de prueba, el directorio de prueba con sus huecos y un proyecto de prueba en `tests/` son la entrada de la primera ejecución. Sin ellos la prueba se declara bloqueada y se escala, no se finge.
2. **UC-001, UC-003 y UC-009 son los tres escenarios que ordenan la prueba de Elaboration It-1**, por la misma razón por la que ordenan la arquitectura: son los que atraviesan más de un subsistema y concentran R001, R004, R005 y R006. Sus objetos de prueba ya están nombrados en «Test Summary».
3. **El escenario de UC-001 no espera fila de auditoría.** Un fichaje normal escribe la marca y nada más (ADR-004); el rastro se verifica en FR-003. Escribir el escenario al revés produce un defecto inventado por la prueba.
4. **Los dos grupos de auditoría se escriben como casos separados desde el primer día.** Agruparlos para ahorrar escritura es cómo R006 entra en el código.
5. **La regresión se nombra por escenario, no por caso de uso.** Cuando un escenario deja de ejecutarse, nadie se entera; cuando un caso de uso deja de ejecutarse, todo el mundo se entera de que algo falta.
6. **NFR-001 se mide en la interacción, no en la API.** Los dos puntos de medida están dibujados en la Supplementary Specification y una medición de la API aislada no responde a NFR-001.
7. **La mitad de NFR-002 que se prueba es la de COMP-001 y COMP-006, y solo esa.** La ventana de servicio es del parque; incluirla en el plan de prueba fabricaría un criterio que nadie declaró.
8. **El escenario se ancla en la decisión y en la propiedad del componente, no en el estado de un registro.** Un escenario que dependa de que una confirmación siga pendiente, o de que la CI siga en una ejecución concreta, caduca en la iteración siguiente sin que nada del producto haya cambiado. Es lo que `Test Evaluation Summary#F1` registró contra este documento.

