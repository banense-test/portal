## Document Control
- **Phase:** Elaboración
- **Status:** Evaluación de la iteración Elaboración iteración 2 — el arnés se ejecuta en la CI y no alcanza el producto; la prueba de arquitectura se declara bloqueada en sus escenarios de producto y ningún requisito se declara verificado
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración

[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El Development Case fija que el alcance de prueba de cada iteración lo escribe el Iteration Plan —criterios E1 a E15— y que el resultado lo informa este documento, que es CORE. Un Test Plan duplicaría al plan y a este informe]
## Test Scope
La misión de esta iteración, sus umbrales, su estrategia, los riesgos que confronta, sus recursos y las piezas que el arnés necesita se enuncian a continuación. El disparador del Test Plan no se cumple en este proyecto y su declaración de omisión consta en «Document Control».
## Test Summary
La ejecución de esta iteración, el estado de los cinco criterios de aceptación, el objeto de prueba de cada requisito declarado y las dos ausencias que este informe declara en lugar de rellenar se enuncian a continuación.

### Objeto de prueba de cada requisito declarado

Para cada requisito se nombra el elemento del baseline que responde por él, el escenario que lo ejerce y el sustituto contra el que se ejecuta. El elemento procede de la tabla de trazabilidad del Software Architecture Document y se cita tal como está registrado allí.

Cada fila se contrasta contra la propiedad que el Software Architecture Document declara del componente y contra la decisión que la fija —ADR-003, ADR-004, ADR-007, `SS-F-08`—, nunca contra una frase sobre el estado de un registro. Ninguna fila cita un componente cuyo comportamiento declarado no esté sostenido por una de esas decisiones, y la última fila nombra la restricción que gobierna la frontera de identidad por ser la que condiciona la alcanzabilidad de las cinco rutas auditadas.

## Defects and Incidents
### Fuente autoritativa

El registro de issues del SCM es la fuente única de defectos, con las etiquetas de `docs/CONTRIBUTING.md` §2 (`nature:defect`, `severity:*`, `priority:*`, `assigned:<rol>`). Este documento no mantiene ningún recuento paralelo: un recuento en dos sitios deja de coincidir el día en que alguien cierra una issue.

### Defectos

**No hay ninguno registrado por este esfuerzo de prueba, y no es un indicador de calidad.** Ningún escenario de producto se ha ejecutado, así que no ha habido ocasión de observar una desviación. Un registro de defectos vacío sobre cero escenarios ejercidos mide la ausencia de pruebas, no la ausencia de defectos, y este informe no lo presenta como buena noticia.

Los hallazgos que las revisiones registran contra los artefactos no son defectos de este esfuerzo de prueba: son defectos de contenido de los documentos que los contienen, tienen dueño distinto y se cierran en el ledger de hallazgos. Este documento no declara el estado de ninguno de ellos; los cita por su clave cuando su contenido condiciona un escenario, y el estado lo mantiene el ledger.

### Incidencias

**Dos incidencias condicionan la ejecución de esta iteración**, y las dos constan en el registro de issues del SCM: `Issue #5` nombra la pieza del arnés que falta y `Issue #4` la frontera de identidad. Su estado lo mantiene el registro y este informe no lo declara.

**Las cuatro piezas del arnés, con su dueño.** Una está en pie y tres no; por eso la prueba de esta iteración no ha ejercido ningún escenario de producto. Ninguna se levanta aquí: se nombran para que el rol que las produce las vea.

| Pieza | Estado que la prueba necesita | Estado observado | Quién lo resuelve | Escenario que desbloquea |
|---|---|---|---|---|
| Trabajo `Pruebas` de la CI que falla sin ejecutar prueba | Fallar o dejar de declararse como evidencia | **En pie.** La rama de cero proyectos termina con `exit 1` y nombra la pieza que falta (`Issue #3`) | Integrator | — |
| Proyecto de prueba que alcance los módulos del producto | Un proyecto que referencie `Portal.Clockings`, `Portal.Directory`, `Portal.Audit` y `Portal.Web` | **No existe.** `tests/Portal.Harness` se ejecuta y no referencia ningún módulo del producto; `tests/Portal.Tests` no está en el árbol | Implementer, con el Code Reviewer cerrando la puerta de revisión (`Issue #5`) | UC-001, UC-003 y UC-009 |
| Emisor OIDC de prueba | Existir y responder, con `Oidc:Authority` en configuración (CON-014, ADR-007) | **No existe en el árbol** | Integrator, con el Implementer | UC-001 y el rechazo de una operación de RRHH desde nivel de empleado |
| Directorio de prueba con huecos de puesto y extensión | Existir con esos huecos desde la primera ejecución (R001) | **No existe en el árbol** | Integrator, con el Implementer | UC-003 |

**Ninguna de las cuatro se declara como riesgo nuevo.** R009 ya las cubre y su contingencia es exactamente la que este informe aplica: declarar la prueba bloqueada y escalar en el mismo turno.

**Lo que ha cambiado y lo que no, para que no se lea como progreso de la prueba.** La corrección de `Issue #3` convierte el verde de la CI en una señal interpretable, y eso es un avance real del arnés: antes, un trabajo llamado `Pruebas` podía estar en verde sin ejecutar nada. Lo que no ha cambiado es la cobertura: el proyecto que se ejecuta no toca el producto, así que el verde de hoy acredita que el arnés corre y no que el portal funcione.

### Ciclo de vida de un defecto

Un defecto tiene estados y transiciones, y el estado vive en el registro del SCM, no en la prosa de este documento.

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
### Veredicto sobre la Misión de Evaluación

**Misión no cumplida. La prueba de arquitectura no ha ejercido ningún escenario de producto, y la causa está declarada.**

| Objetivo de la misión | Veredicto | Evidencia |
|---|---|---|
| Establecer el alcance de prueba de Elaboración It-2 y sus umbrales | Cumplido | Los ocho umbrales de «Umbrales de aceptación», cada uno con su punto de medida y lo que lo invalida, todos derivados de NFR-001, NFR-002, NFR-003, CON-004, AC-003, AC-005 y `SS-U-15` |
| Nombrar el objeto de prueba de cada requisito declarado | Cumplido | «Objeto de prueba de cada requisito declarado»: dieciséis filas, cada una con el componente que responde y el escenario que lo ejerce |
| Fijar qué riesgos confronta la prueba y cuáles no puede | Cumplido | Tabla de riesgos con lo que la prueba logra y lo que no; R003 declarado fuera del alcance de cualquier escenario |
| Nombrar las piezas del arnés y el escenario que sostiene cada una | Cumplido | «Las cuatro piezas del arnés», con una en pie y tres sin levantar, cada una con su dueño |
| Determinar si la arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009 | **No cumplido — bloqueado** | Cero escenarios de producto ejercidos: `tests/Portal.Harness` no referencia ningún módulo del producto y `tests/Portal.Tests` no existe |
| Verificar AC-001, AC-003 y AC-005 contra los sustitutos | **No cumplido — bloqueado** | Ninguno de los cinco criterios se ha verificado, y el informe no declara verificado ninguno |
| Ejercer R001, R002, R004 y R005 contra un escenario | **No cumplido — bloqueado** | Los escenarios están escritos y el arnés no los puede correr; los cuatro riesgos siguen declarados y sin confrontar |
| Declarar las ausencias en lugar de rellenarlas | Cumplido | NFR-002 solo en su mitad del portal; BG-001 fuera del esfuerzo de prueba; ninguna cifra de cobertura ni de éxito |

### Qué significa para la iteración y para el hito LCA

**La disciplina de prueba no aporta evidencia de aceptación a esta iteración, y lo dice en lugar de compensarlo.** De los criterios de salida que el Iteration Plan fija, este informe se pronuncia sobre seis:

| Criterio | Qué dice este informe |
|---|---|
| E2 — el arnés está en pie y la CI ejecuta la prueba | **Parcial.** La CI ejecuta y falla cuando no hay proyecto con qué ejecutar (`Issue #3` corregida en el flujo), pero el proyecto que se ejecuta no referencia el producto y dos de las tres piezas que E2 nombra —emisor OIDC de prueba y directorio de prueba— no existen en el árbol |
| E3 — la arquitectura se ejecuta y sostiene los tres casos de uso | **No cumplido.** Ningún escenario de producto se ha ejercido, así que el criterio no se puede evaluar |
| E5 — las cuatro propiedades de AC-005 verificadas, cada una por separado | **No cumplido.** AC-005 no es evaluable mientras el proyecto de prueba no alcance la cola de reintento |
| E4 — los cuatro riesgos Significant ejercidos, ninguno declarado retirado | **Cumplido en la única mitad que la prueba puede sostener: ninguno se declara retirado.** Ninguno se ha ejercido |
| E10 — todo defecto de prueba se ha observado ejecutando, y solo hay tasa si hubo ejecuciones | **Cumplido.** No hay defectos declarados y no se reporta tasa alguna |
| E12 — ninguna cifra en una unidad que este sistema no mide | **Cumplido.** Este informe no declara esfuerzo, coste ni fecha |

**Lo que este documento no dice, y no dirá hasta que haya ejecución:** que el producto sea correcto, que cumpla NFR-001, o que AC-001 a AC-005 estén satisfechos. El hito LCA no se alcanza ni se cierra aquí; el veredicto es del ReviewCoordinator.

**Los otros criterios no son de esta disciplina y este informe no los evalúa.** E1, E6, E7, E8, E9, E11, E13, E14 y E15 tienen otros dueños y su estado consta en sus artefactos; un informe de prueba que los declarara cerrados estaría afirmando lo que no ha inspeccionado.

**R002 es del esfuerzo de prueba y sigue ejercido, no retirado.** La adopción del fichaje se ejerce con el escenario de primer uso sin formación previa, que se repite en cada iteración. Ningún escenario se ha corrido, así que el riesgo está declarado y sin confrontar.

```plantuml
@startuml
title Cumplimiento de los criterios de salida que la prueba evalua - Elaboracion iteracion 2

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "SOSTENIDOS" {
  class "E2 arnes en pie y CI ejecuta\nPARCIAL: la CI ejecuta y falla\nsin proyecto; el proyecto\nejecutado no alcanza el producto" as E2
  class "E4 riesgos ejercidos y\nninguno declarado retirado\nCUMPLIDO EN LA PARTE\nDE NO RETIRAR" as E4
  class "E10 ningun defecto inventado\nsin ejecucion\nCUMPLIDO" as E10
  class "E12 ninguna cifra en unidad\nque el sistema no mide\nCUMPLIDO" as E12
}

package "NO CUMPLIDOS" {
  class "E3 la arquitectura se ejecuta\ny sostiene UC-001, UC-003 y UC-009\nNO CUMPLIDO: cero escenarios\nde producto ejercidos" as E3
  class "E5 las cuatro propiedades\nde AC-005 verificadas\nNO CUMPLIDO: AC-005\nno evaluable" as E5
}

package "DEPENDEN DE OTRO DUENO" {
  class "E6 nivel de permiso desde\ntoken validado (ADR-007)\nImplementer" as E6
  class "E7 grafo de modulos y CON-019\nImplementer" as E7
  class "E8 primera etiqueta\nde linea base\nIntegrator y CM" as E8
  class "E1 ledger cerrado\ncada rol dueno" as E1
}

class "VEREDICTO DE ESTA DISCIPLINA" as V {
  mision : NO CUMPLIDA
  escenarios_de_producto : 0
  tasa_de_exito : no se reporta
  criterio_E3 : no cumplido
  hito_LCA : no alcanzado
}

E2 --> V
E3 --> V
E5 --> V
E10 --> V
E12 --> V
E6 ..> V : no depende de la prueba
E7 ..> V : no depende de la prueba
E8 ..> V : no depende de la prueba
E1 ..> V : no depende de la prueba

note bottom of E3
  La prueba no puede cumplir este criterio sola:
  necesita el proyecto de prueba que alcance el
  producto, el emisor OIDC de prueba y el
  directorio de prueba.
end note

note bottom of V
  Una mision no cumplida por entrada no satisfecha
  se declara, no se compensa con una lectura del
  codigo: SS-R-09 lo prohibe.
end note
@enduml
```

### Qué consume la iteración siguiente

1. **Un proyecto de prueba que alcance el producto, y es la única pieza que desbloquea todo lo demás.** Mientras el proyecto que la CI ejecuta no referencie `Portal.Clockings`, `Portal.Directory`, `Portal.Audit` y `Portal.Web`, este informe volverá a declarar la misma ausencia. Su dueño y su condición están en `Issue #5`.
2. **El emisor OIDC de prueba y el directorio de prueba con huecos.** Son las otras dos piezas que E2 nombra y de las que depende que UC-001, UC-003 y el rechazo por nivel se puedan ejercer.
3. **La cola de reintento tiene que ser ejecutable antes que cualquier otro escenario.** Es el mecanismo entero de AC-005 y es la única evidencia posible de sus cuatro propiedades.
4. **Los cinco escenarios de esta iteración entran en la regresión de la siguiente.** La regresión se nombra por escenario, no por caso de uso: cuando un escenario deja de ejecutarse, nadie se entera.
5. **Las cuatro propiedades de AC-005 se prueban por separado.** Un fallo compuesto no dice cuál de las cuatro se rompió, y tres de ellas se degradan en silencio.
6. **El nivel de permiso se prueba con un token emitido para otro cliente del realm.** Es la propiedad que ADR-007 declara y la que convierte el nivel en algo observado y no en algo declarado.
7. **La capa visual se verifica contra las cuatro propiedades de `SS-U-15` y nada más.** No se abre un hallazgo por un criterio de un estándar de accesibilidad que ningún stakeholder declaró.
8. **NFR-002 se prueba solo en la mitad de COMP-001 y COMP-006.** La ventana de servicio es del parque; incluirla fabricaría un criterio que nadie declaró.

