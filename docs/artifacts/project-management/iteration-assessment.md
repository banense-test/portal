## Document Control
- **Phase:** Elaboración
- **Status:** Evaluación de Elaboración iteración 2, emitida después del veredicto de hito y no antes
- **Milestone Target:** LCA — **no alcanzado**. El veredicto es del ReviewCoordinator —«LCA: iteration REQUIRED»— y este documento lo registra; no lo emite y no declara cerrado ningún hito ni ninguna fase
## Iteration Objectives Reached
Los cuatro objetivos que la fase declara y los seis que el plan de esta iteración se comprometió a cumplir se evalúan contra lo que las cuatro lentes encontraron y contra lo que el esfuerzo de prueba declaró, no contra la existencia de los artefactos. **Un artefacto que existe y no se sostiene no cumple su objetivo**, y un objetivo que la iteración no abordó no se cumple por omisión.

```plantuml
@startuml
title Objetivos de Elaboracion iteracion 2 y su veredicto, dados el veredicto del ReviewCoordinator y el Test Evaluation Summary
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "NO CUMPLIDOS" {
  class "OF-1 Establecer la linea base de arquitectura" as O1 {
    veredicto : NO CUMPLIDO
    existe : SAD con las cinco rutas auditadas y Design Model con las dos formas de auditoria
    falta : el incremento no se integro ni se ejecuto; la primera etiqueta no se escribio
    claves : Design Model F2 y F3 ; Implementation Model F1
  }
  class "OF-2 Abordar los elementos de alto riesgo" as O2 {
    veredicto : NO CUMPLIDO
    hecho : R006 y R007 siguen retirados con la seccion que elimino su causa
    falta : R001, R004 y R005 sin ejercer contra ningun escenario
    observado : R009 y R011 con el disparo cumplido dos iteraciones seguidas
  }
}

package "CUMPLIDO" {
  class "OF-3 Refinar los requisitos" as O3 {
    veredicto : CUMPLIDO
    hecho : diez casos de uso contra doce FR declarados, sin una linea de alcance anadido
    pendiente : Use-Case Model F1 es una razon de volatilidad y F3 es traza
  }
}

package "PARCIAL" {
  class "OF-4 Desarrollar el plan detallado" as O4 {
    veredicto : PARCIAL
    hecho : un roadmap de nueve iteraciones, un solo plan fino, seis criterios de LCA con dueno
    falta : dos CR priority high sin item y un criterio E1 que contaba cinco de siete
    clave : Iteration Plan F5, corregida por este rol en esta iteracion
  }
}

class "EL HECHO QUE DECIDE EL VEREDICTO" as H {
  escenarios_de_producto : cero
  piezas_del_arnes : una de cuatro
  etiqueta_de_linea_base : no existe
  veredicto_del_reviewcoordinator : LCA requiere iteracion
  sancion_del_stakeholder : negada
}

O1 --> H
O2 --> H
O4 --> H
O3 ..> H : el unico objetivo cumplido, y no compensa

note bottom of H
  OF-1 y OF-2 no fallan por separado: son un solo hecho visto dos
  veces. Una arquitectura que se describe y no se ejecuta no es una
  linea base, es una propuesta.
end note

note bottom of O4
  El plan es el artefacto de este rol y su defecto es suyo: la clave
  Major de esta iteracion lo registra, y esta correccion la cierra.
end note
@enduml
```

### Los cuatro objetivos de la fase

| Objetivo de la fase | Veredicto | Qué lo sostiene | Qué lo impidió |
|---|---|---|---|
| OF-1 Establecer la línea base de arquitectura | **No cumplido** | El Software Architecture Document tiene las cinco vistas, ocho ADR completos y las cinco rutas auditadas de NFR-003 nombradas una a una; el Design Model fija las dos formas de auditoría y la representación del instante. **Eso no es una línea base**: el incremento no se ha integrado, no se ha ejecutado y la primera etiqueta del proyecto no se ha escrito | PR #1 sigue en `CHANGES_REQUESTED`; `iteration/E1` no registra ninguna ejecución de CI y no ha recibido ninguna fusión; el build en verde que se informa es el de `main`, sobre un árbol sin el incremento. `Implementation Model#F1` de la lente técnica, más dos Major nuevos del Design Model —`#F2` y `#F3`— que el código no admite todavía |
| OF-2 Abordar los elementos de alto riesgo | **No cumplido, con un avance sostenido** | R006 y R007 siguen retirados y su retiro cita la sección del SAD y las clases del Design Model que eliminaron su causa. Los dos Major de traza de It-1 —`Use-Case Model#F2` y `Design Model#F1`— se cerraron por consulta al grafo y no por lectura | Los cuatro riesgos Significant aceptados —R001, R003, R004, R005— **no se han ejercido contra ningún escenario**, porque el arnés no alcanza el producto. **R009 y R011 tienen el disparo cumplido por segunda iteración consecutiva**: tres de las cuatro piezas del arnés siguen sin existir y el plan volvió a dejar dos CR de prioridad alta sin ítem |
| OF-3 Refinar los requisitos | **Cumplido** | Los diez casos de uso están especificados contra los doce requisitos declarados, sin una línea de alcance añadida y con FR-011 y FR-012 confirmados por el stakeholder. Las nueve categorías FURPS+ están cubiertas y todo umbral que un caso de uso consume tiene punto de medida o ausencia declarada | Nada que impida el objetivo. Las dos claves abiertas sobre el Use-Case Model son de una razón de volatilidad mal escrita y de doce aristas de traza: ninguna es refinamiento pendiente |
| OF-4 Desarrollar el plan detallado | **Parcial** | El plan tiene un solo roadmap, un solo plan fino y una sola lista de seis criterios de LCA con dueño, ítem y evidencia; el ancla de gasto es un único registro de fase y los dos relojes van separados | `Iteration Plan#F5` — el plan fino contó «cinco Change Request» y su criterio E1 cerró el universo sobre esa cifra mientras la tabla del Change Request devolvía siete, y las dos que faltaban eran `priority:high` y sin fila. Corregido por este rol en esta iteración |

**Por qué OF-1 y OF-2 fallan juntos y no por separado.** Son el mismo hecho visto dos veces. La arquitectura no se ejecutó, de modo que los riesgos que sólo la ejecución puede convertir en hechos conocidos siguen siendo previsiones. Una iteración de Elaboration que produce arquitectura y no la ejecuta ha producido una propuesta; el criterio que define la fase es la diferencia entre las dos.

### Los seis objetivos que el plan de esta iteración se comprometió a cumplir

| Objetivo comprometido en el plan de It-2 | Veredicto | Qué lo sostiene o lo impide |
|---|---|---|
| O1 Cerrar el ledger entero de Elaboration It-1 —nueve Major y diez Minor— con el dictamen de arquitectura primero | **No cumplido** | Siete claves se cerraron y cada cierre se verificó en el árbol o en el grafo, no en el texto del cierre. Quedan **dieciséis abiertas**: nueve Major y siete Minor. Los cierres reales son cinco Major del Implementation Model, uno de traza y dos Minor. El ledger no se cerró |
| O2 Poner en pie el arnés **en paralelo** con la corrección de código y no detrás de su puerta | **Parcial — una pieza de cuatro** | El trabajo `Pruebas` de la CI ya falla cuando no encuentra proyecto, que es una corrección real: antes un trabajo llamado así podía estar en verde sin ejecutar nada. Y el proyecto que corre no toca el producto: `tests/Portal.Harness` no referencia ningún módulo y `tests/Portal.Tests` no existe. El emisor OIDC de prueba y el directorio con huecos tampoco |
| O3 Que la arquitectura **se ejecute** contra los sustitutos y sostenga UC-001, UC-003 y UC-009 | **No cumplido** | Cero escenarios de producto ejercidos. Es el criterio que define la fase y el único que convierte una arquitectura candidata en una arquitectura probada |
| O4 Ejercer los cuatro riesgos Significant aceptados contra un escenario, sin confundir «ejercido» con «retirado» | **No cumplido** | Ninguno de los cuatro se ejerció. La mitad correcta se cumple: ninguno se declara retirado. Ejercer no es retirar, y aquí no se hizo ninguna de las dos cosas |
| O5 Establecer la línea base de arquitectura como primera etiqueta del proyecto | **No cumplido** | No existe la etiqueta y depende de la integración, que no ocurrió |
| O6 Someter la sanción de LCA una sola vez, con el ledger entero dentro de la pregunta | **Cumplido en su forma, y la sanción fue negada** | La sanción se pidió una sola vez, con el veredicto y sus defectos dentro de la pregunta, y el Management Reviewer registró la respuesta como REFUSED. El criterio gobernaba cómo se pide, no el resultado |

**Lo que la iteración sí compró, y no es poco.** Siete claves cerradas con verificación en el árbol o en el grafo; el cambio de contrato de `ADR-008` bajado al SAD; un dictamen de identidad real que sustituyó el proveedor sustituto por un manejador OIDC con firma, emisor y caducidad validados; CR #4 ejecutada con la audiencia hoy a la vista, que es la corrección más importante del ledger porque mientras el nivel privilegiado se resolviera desde un valor que el cliente escribe, ninguna observación sobre las cinco rutas auditadas significaba nada. Y el Test Evaluation Summary se negó a compensar la ausencia de ejecución con una cifra, que es el defecto que un informe de esta fase suele cometer.

**Lo que esta iteración compró a la vez que abría superficie, y por eso no se lee como progreso neto.** Tres de los nueve Major abiertos son nuevos y nacen de que la iteración hizo lo correcto: endurecer la regla 1 del SAD hasta que nombre lo que la frontera necesita es lo que hace visible que el page model nombra dominio, y activar el mecanismo OIDC real es lo que deja la comprobación de audiencia a la vista. Un arreglo que no abriera la puerta vecina no habría tocado el fondo. Lo que no puede pasar es que los dos queden abiertos, y quedaron.

## Adherence to Plan
El plan fino de Elaboration It-2 declaró quince ítems. Se ejecutaron los quince y ninguno se quedó sin empezar. **Lo que no se cumplió no fue la ejecución del plan: fue el resultado de tres de sus ítems finales.** El ítem 5 no produjo la fusión, el ítem 9 no tuvo árbol integrado sobre el que ejecutar y el ítem 11 no pudo escribir la etiqueta.

```plantuml
@startuml
title Elaboracion iteracion 2 - la cadena corregir integrar probar etiquetar y el eslabon donde se detuvo cada eslabon
skinparam ActivityBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Elaboration iteracion 1 cerrada sin sancion - LCA requiere iteracion;
partition "Eslabon 1 - el contrato y el codigo" {
  :Dictamen de identidad y ADR-008 fijados en el SAD;
  :Grafo de modulos, capa visual y configuracion corregidos;
  note right
    PARCIAL: las cinco claves de codigo que ya estaban abiertas se
    cerraron, y el cambio de contrato de ADR-008 abrio dos Major
    nuevos en el Design Model que el codigo todavia no admite.
  end note
}
partition "Eslabon 2 - el arnes" {
  :El trabajo Pruebas falla sin proyecto de prueba;
  note right
    PARCIAL: una pieza de cuatro en pie. El proyecto que corre no
    referencia ningun modulo del producto, y el emisor OIDC de prueba
    y el directorio con huecos no existen en el arbol.
  end note
}
partition "Eslabon 3 - la integracion" {
  :PR 1 a APPROVED y fusion en iteration E1 con CI registrada;
  note right
    NO SE EJECUTO: PR 1 sigue en CHANGES_REQUESTED, iteration E1 no
    registra ninguna ejecucion de CI y el verde informado es el de
    main, sobre un arbol sin el incremento.
  end note
}
partition "Eslabon 4 - la prueba" {
  :UC-001, UC-003 y UC-009 recorriendo su camino completo;
  note right
    NO SE EJECUTO: cero escenarios de producto. La prueba se declara
    bloqueada y no se sustituye por una lectura del codigo.
  end note
}
partition "Eslabon 5 - la etiqueta" {
  :Primera etiqueta del proyecto como linea base;
  note right
    NO SE EJECUTO: depende de la integracion, que no ocurrio.
  end note
}
:Veredicto del ReviewCoordinator - LCA requiere iteracion;
:El stakeholder no sanciona y ordena corregir todo antes de volver a pedir;
note right
  La cadena se detiene en el eslabon 3 por segunda iteracion
  consecutiva. El remedio es otra iteracion, nunca alcance
  recortado ni un hito declarado con la prueba bloqueada.
end note
stop
@enduml
```

| # | Ítem planificado | Veredicto | Evidencia |
|---|---|---|---|
| 1 | Dictamen de identidad y contrato de nivel de permiso superviviente a un token sin claim | **Cumplido** | `ADR-007` y su bloque de dictamen en el SAD; `Implementation Model#F3` cerrada por la lente de código contra el árbol |
| 2 | Las tres piezas del arnés antes de la puerta de código | **No cumplido — una pieza de cuatro** | El trabajo `Pruebas` falla sin proyecto de prueba (`Issue #3`); el proyecto ejecutado no referencia el producto y las otras dos piezas no existen |
| 3 | Grafo de módulos, capa visual, configuración validada y los cuatro Minor de código | **Cumplido** | `Implementation Model#F1`, `#F2`, `#F4`, `#F6` a `#F9` cerradas por el Code Reviewer contra el árbol, fichero por fichero |
| 4 | Cola de reintento con enviador inyectable y sus tres situaciones | **Parcial** | La cola existe como unidad con enviador inyectable; `Implementation Model#F5` se re-registra porque el adaptador LDAP sigue sin prueba propia y es donde vive R001 |
| 5 | Integrar el incremento y registrar CI en la rama de integración | **No cumplido** | PR #1 en `CHANGES_REQUESTED`; `iteration/E1` sin fusión y sin ejecución de CI |
| 6 | Revisión del PR de cierre | **Cumplido** | Cinco Major y un Minor nuevos registrados, siete claves cerradas con verificación en el árbol |
| 7 | Confirmar las nueve aristas `Realizes` de COMP-005 y COMP-006 por consulta al grafo | **Cumplido, y desbordado por el hecho** | Las nueve se confirmaron y el marcador se retiró en el grafo; `ADR-008` marcó además las tres de interfaz y volvió a marcar las cuatro de `COMP-004`, de modo que el hecho alcanza doce aristas sobre cinco elementos. `Use-Case Model#F3` |
| 8 | Registrar `CON-006` y `CON-012` hacia `INT-011` | **Cumplido** | `Design Model#F1` cerrada: `model_query_traces(INT-011, both)` devuelve cuatro aristas |
| 9 | Ejecución de la prueba de arquitectura contra los sustitutos | **No cumplido — bloqueado, y declarado como tal** | Cero escenarios de producto; el Test Evaluation Summary funda el veredicto en hechos comprobados del entorno, sin sustituir la ejecución por una lectura del código |
| 10 | Test Evaluation Summary con la ejecución y sus defectos | **Cumplido en la forma, no en el hecho que informa** | El informe existe, declara «Misión no cumplida» y no reporta tasa alguna. `Test Evaluation Summary#F2` persiste |
| 11 | Primera etiqueta del proyecto | **No cumplido** | Depende del ítem 5, que no ocurrió |
| 12 | Solicitud de sanción de LCA con el ledger entero dentro de la pregunta | **Cumplido en su forma** | Se pidió una sola vez; la respuesta consta como REFUSED con el veredicto dentro de la pregunta |
| 13 | Revisión de hito LCA | **Cumplido** | Cuatro lentes ejecutaron sobre los catorce artefactos, cobertura 100 % |
| 14 | Recomponer las dos tablas de riesgo del SAD contra el Risk List | **No cumplido** | `Software Architecture Document#F7`: dos bloques consecutivos, uno que describe ocho vigentes y otro diez. Queda abierto y sin ítem en el plan de It-3 |
| 15 | Registrar la arista `Tests` de AC-001 | **Cumplido** | `Test Case#F1` cerrada: `model_query_traces(AC-001, both)` devuelve TC-001 y TC-055 |

**Quince ítems ejecutados y once cumplidos no producen un incremento.** Los ítems 2, 5, 9 y 11 son la cadena que convierte arquitectura escrita en arquitectura probada, y fallan en serie: el arnés no alcanza el producto, el árbol no se integra, la prueba no tiene qué ejecutar y la etiqueta no se escribe. Ese es el hecho que gobierna el plan de Elaboration It-3.

### Lo planificado frente a lo ocurrido

El plan fino de Elaboration It-1 declaró 21 ítems. Se ejecutaron los 21 y ninguno se quedó sin empezar. **Lo que no se cumplió no fue la ejecución del plan: fue el resultado de dos de sus ítems finales.** El ítem 13 —el arnés— produjo el build y no las tres piezas; el ítem 16 —la ejecución de la prueba— no tuvo nada que ejecutar.

```plantuml
@startuml
title Elaboracion iteracion 1 - cadena critica del incremento y el punto donde se rompe
skinparam ActivityBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6
skinparam shadowing false

start
:Baseline LCO sancionado;
partition "Tramos 1 a 4 - requisitos, arquitectura y diseno" {
  :Diez casos de uso especificados contra los requisitos declarados;
  :SAD con las cinco rutas auditadas de NFR-003;
  :Design Model con las dos formas de auditoria y el instante sin ambiguedad;
  note right
    Los tres productos existen y se sostienen: la revision
    no registro defecto de contenido que los invalide.
  end note
}
partition "Tramo 5 - implementacion y revision" {
  :Implementer entrega el prototipo arquitectonico - PR 1;
  :Code Reviewer responde changes requested;
  note right
    Cinco Major de divergencia de diseno: grafo de
    modulos, capa visual, identidad, configuracion
    y cobertura de prueba.
  end note
  :CR 4 severity blocker queda aparcada con dictamen de arquitectura pendiente;
}
partition "Tramo 5 bis - integracion y arnes" {
  :El arbol integrado no recibe el prototipo;
  :La rama iteration E1 no registra ninguna ejecucion de CI;
  :El arnes no se levanta sin arbol integrable;
  note right
    Faltan las tres piezas: proyecto de prueba que
    la CI ejecute, emisor OIDC de prueba y
    directorio de prueba con huecos.
  end note
}
partition "Tramo 6 - prueba" {
  :Tester declara la prueba BLOQUEADA;
  :No se sustituye por una lectura del codigo;
  :Test Manager informa mision no cumplida, sin tasa que reportar;
}
partition "Puerta - revision de iteracion por cuatro lentes" {
  :Reviewer - 3 Major y 4 Minor tecnicos;
  :Business Reviewer - sin hallazgo, con cinco candidatos descartados;
  :Management Reviewer - 1 Major y 2 Minor de gestion;
  :Code Reviewer - 5 Major y 4 Minor sobre PR 1;
  :ReviewCoordinator - LCA requiere otra iteracion;
}
:Stakeholder no sanciona y ordena corregir todo antes de volver a pedir;
stop
@enduml
```

| # | Ítem planificado | Veredicto | Evidencia |
|---|---|---|---|
| 1 | Elaboration Planning: roadmap con Construction baselined, plan fino y reapreciación del Risk List | **Cumplido** | Roadmap de nueve iteraciones con Construction baselined y un solo plan fino; Risk List con R006 y R007 retirados y R009 y R010 levantados |
| 2 | Especificación de los diez casos de uso contra los requisitos ya declarados | **Cumplido** | Use-Case Model con diez casos trazados a doce FR; ninguna lente registra alcance añadido |
| 3 | Detalle de casos de uso y umbrales de los NFR | **Cumplido** | Supplementary Specification: los tres NFR medibles sin inventar cifra, `SS-U-13` y `SS-U-15` redactados como techo de verificación |
| 4 | Storyboard de los casos de uso | **Cumplido** | Sin hallazgo de ninguna lente sobre el Use-Case Model por esta sección |
| 5 | Architecture Baseline y corrección del recuento de rutas auditadas | **Cumplido** | `Software Architecture Document#F1` cerrado por la lente de gestión releyendo el contenido: la fila de atomicidad dice «las cinco rutas auditadas» y la tabla las nombra una a una |
| 6 | Clases de análisis y Design Model con las dos formas de auditoría y el instante sin ambigüedad | **Cumplido con un defecto de traza** | Las dos formas de auditoría en `CLS-027`, `CLS-028` y `CLS-029` con la firma que impide escribir valor anterior donde NFR-003 no lo pide; queda `Design Model#F1`, la fila `INT-011` con tres orígenes y una arista |
| 7 | Persistencia de las cinco clases de entidad como sección del Design Model | **Cumplido** | Las cinco clases de entidad persistidas; `DateTimeOffset` a `timestamptz` y la columna `fecha_local` denormalizada justificada por la inmutabilidad de `date_trunc` con zona |
| 8 | Boundary classes y mapa de navegación | **Cumplido** | Sin hallazgo sobre la sección de la capa de frontera; su incumplimiento en el código está registrado como `Implementation Model#F2` |
| 9 | Development Case y contrato de contribución | **Cumplido** | Development Case con los dieciséis CORE, ningún OPTIONAL disparado y los dos roles sin trabajo fundados en hechos del alcance; `docs/CONTRIBUTING.md` en el repositorio |
| 10 | Arquitectura ejecutable contra los sustitutos | **Cumplido como entrega, no como incremento** | PR #1 existe con el prototipo arquitectónico y el Code Reviewer lo revisó; no está integrado y no se ejecuta |
| 11 | Revisión de código de los mecanismos arquitectónicos | **Cumplido** | `Disposición: changes requested` con 5 Major y 4 Minor, cada uno con clave, criterio y remediación |
| 12 | Architecture Baseline Gate | **Cumplido** | El Software Architect no declaró baselined el documento con la prueba bloqueada, que es la postura correcta |
| 13 | Architecture Build y **arnés de prueba** | **NO CUMPLIDO — el defecto que detiene la fase** | La rama de integración no registra ejecución de CI; no hay proyecto bajo `tests/`; el emisor OIDC de prueba y el directorio de prueba no existen en el árbol integrado. CR #3 abierta |
| 14 | Test Evaluation Summary sin recuento del ledger ajeno ni relato de sus propias ediciones | **Parcialmente cumplido** | Dos de las tres cosas que la recomendación ordenaba se hicieron; persiste `Test Evaluation Summary#F2` |
| 15 | Casos de prueba, con los cuatro de AC-005 por separado y la noche del cambio de hora | **Cumplido** | 57 casos con su `Traces From` poblado; las cuatro propiedades de AC-005 en casos distintos; queda `Test Case#F1`, la arista `Tests` de AC-001 sin registrar |
| 16 | Ejecución de la prueba de arquitectura contra los sustitutos | **NO CUMPLIDO — bloqueado, y declarado como tal** | El Test Evaluation Summary declara «Misión no cumplida» y funda el veredicto en tres hechos comprobados del entorno, sin sustituir la ejecución por una lectura del código |
| 17 | Ideas de prueba y análisis de cobertura | **Cumplido** | Sin hallazgo; el Test Case cubre los quince requisitos con su objeto de prueba |
| 18 | Topología de despliegue como sección del SAD | **Cumplido** | Keycloak no aparece como nodo que el equipo instale (CON-005); su lugar es la red corporativa operada por Infraestructura |
| 19 | Línea base de arquitectura — primera etiqueta del proyecto | **NO CUMPLIDO** | No existe la etiqueta; depende de la integración, que es el ítem 11 del plan de It-2 |
| 20 | Change Control | **Cumplido** | Cinco CR abiertas con severidad declarada por quien abre y prioridad asignada solo por el CCM; ninguna cerrada al aprobarla |
| 21 | Revisión de iteración Elaboration It-1 | **Cumplido** | Cuatro lentes ejecutaron; el veredicto consta como del ReviewCoordinator y la sanción de LCA **no** se solicitó, que era el criterio E14 del plan |

**Lo que este cuadro dice en conjunto.** Veintiún ítems ejecutados y dieciséis criterios evaluados no producen un incremento: los tres ítems que fallan —13, 16 y 19— son la cadena que convierte arquitectura escrita en arquitectura probada, y fallan en serie. Ese es el hecho que gobierna el plan de Elaboration It-2: el arnés deja de colgar de la puerta de código, y el dictamen de arquitectura va primero.

### Las varianzas de esta iteración, con su causa y el ajuste que fuerzan

Una varianza registrada sin su corrección queda abierta para los revisores de la iteración siguiente. Se escriben juntas, y cada una nombra el ajuste ya aplicado en el plan de Elaboration It-3.

| # | Lo que el plan decía | Lo que ocurrió | Causa raíz | Ajuste que fuerza en Elaboration It-3 |
|---|---|---|---|---|
| V1 | El ítem 2 levanta el arnés **en paralelo** con la corrección y por eso no cuelga de la puerta de código | Las piezas del arnés se levantaron parcialmente y el resultado fue el mismo: cero escenarios de producto ejecutados | **El arnés no colgaba de la puerta de código: colgaba del árbol integrado, y el árbol no se integró.** El plan de It-2 diagnosticó el orden de las piezas y el problema era la existencia de la fusión. Un cambio de forma que no cambia el resultado no es una evitación que funcionó | **La prueba ejecutada sobre la rama fusionada es condición de cierre del ledger y no una etapa que pueda declararse bloqueada por tercera vez.** El ítem 10 del plan de It-3 exige un resultado y no un bloqueo, y depende del ítem 9 —la fusión con CI registrada— y no de las piezas del arnés por separado |
| V2 | El plan se ancló en el actual medido de It-1 y pronosticó sobre él | La iteración consumió **100 234 443 tokens**: 1,04 veces el actual de It-1 y 3,0 veces el ancla de fase | La superficie de artefacto viva siguió creciendo —trece artefactos, 1 032 000 caracteres— y el Design Model, la Review Record y el Use Case Model concentran el 43 %. El coste escala con la superficie releída y no con el código emitido | **El pronóstico de It-3 se apoya en los dos actuales de Elaboration y no en el ancla de Inception.** El error del pronóstico de It-1 se corrigió y el de It-2 fue del 4 %: el ancla correcta es la iteración sobre esta superficie. No se fija tope —CON-009 lo prohíbe— y el desvío no autoriza recortar alcance |
| V3 | El criterio E1 cerraría el ledger entero sobre «cinco Change Request» | El criterio se cumplió por su letra y el ledger no se cerró: la tabla del Change Request devolvía **siete** abiertas y las dos que faltaban eran `priority:high` | **El criterio de cierre contaba un registro ajeno en vez de leerlo.** Una cifra dentro de un criterio deja de coincidir con su registro el día en que se abre una CR, y ese día llegó sin que el criterio se diera por incumplido. Es R011 por segunda vez, sobre las CR y no sobre las claves | **E1 nombra los dos registros y no un recuento**, y el plan de It-3 declara un ítem por bloque de CR con las siete nombradas dentro. La comprobación es contra la tabla del Change Request, no contra el plan |
| V4 | El ítem 8 confirmaría las nueve aristas de `COMP-005` y `COMP-006` | Las nueve se confirmaron y el grafo devuelve **doce** aristas en sospecha sobre cinco elementos: aparecieron las tres de interfaz y se volvieron a marcar las cuatro de `COMP-004` | **`ADR-008` cambió lo que `INT-002` entrega y el contrato no bajó al Design Model en el mismo turno.** Es `Design Model#F2` y su consecuencia en la traza es `Use-Case Model#F3`: un solo defecto con dos caras | **El contrato primero: los ítems 1 y 2 del plan de It-3 —`DiaPresentable` y `ElementoAfectado : string`— van antes que cualquier línea de código.** Y el alcance de la comprobación de traza pasa a ser la propiedad —toda arista que declare la tabla de traza— y no una lista |
| V5 | La corrección de los defectos de código cerraría las claves de código abiertas | Se cerraron siete claves y **se abrieron tres Major nuevos**, dos de ellas en un artefacto que en It-1 solo tenía un Major | **Los tres no vienen de trabajo descuidado: vienen de que la iteración hizo lo correcto.** Endurecer la regla 1 del SAD es lo que hace visible que el page model nombra dominio, y activar el OIDC real es lo que deja la audiencia a la vista | **El ledger no se lee como un recuento que baja o sube.** La pregunta que gobierna It-3 no es cuántas claves quedan sino si la cadena corregir-integrar-probar se recorre: si vuelve a no recorrerse, el remedio sigue siendo otra iteración |
| V6 | El stakeholder confirmó el plan y su reparto de agentes | **Confirmó el plan y negó la sanción de avance**, con 0 Critical, 6 Major y 5 Minor abiertos, y ordenó corregir todos los hallazgos y cerrar las issues ya solucionadas | El criterio de la fase no se cumple por un defecto documental que una relectura pudiera corregir: **cero escenarios de producto ejercidos**. Una arquitectura que se describe y no se ejecuta no es una línea base | **It-3 no pide la sanción hasta que el ledger entero esté cerrado y la prueba ejecutada**, Major y Minor por igual, porque el stakeholder ordenó los dos y porque presentarla de nuevo sobre el mismo hecho repetiría el No-Go |

**La varianza que importa, y es una sola.** V1, V4 y V6 describen el mismo hecho desde tres ángulos: la cadena que convierte arquitectura escrita en arquitectura probada se detuvo en el eslabón de la integración por segunda iteración consecutiva. Los ajustes de It-2 atacaron el orden de las piezas, el ancla de gasto y la cobertura del ledger — y los tres se cumplieron. Ninguno atacó el eslabón que falla, porque el plan lo daba por consecuencia de los otros. En It-3 la fusión y la ejecución son condición de cierre y no etapa intermedia.

**Ningún ajuste recorta ni aplaza alcance declarado.** Es la condición de la concesión de riesgos de STK-001 y lo que CON-009 prohíbe al equipo. El retraso se absorbe con Elaboration It-3, que es una iteración que la fase no tenía planificada y que el roadmap registra como consumida.

## Use Cases and Scenarios Implemented
**Tres casos de uso estaban listos para ejecutarse y ninguno se ejecutó; ninguno se implementó.** La diferencia entre especificar, ejecutar e implementar importa y no se disimula: la especificación es el trabajo de requisitos y existe; la ejecución es el criterio de la fase y no ocurrió; la implementación es de Construction y esta fase no la hace.

| Caso de uso | Origen | Especificado | Traza hacia el componente que lo realiza | Ejecutado contra los sustitutos | Implementado |
|---|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Sí | `INT-002` → UC-001, contrato de hoy con `ADR-008` (`Use-Case Model#F3`) | **No** — bloqueado, cero escenarios de producto | No |
| UC-002 Leer Noticias | FR-004, FR-012 | Sí | COMP-005 | No — es de Construction It-1 | No |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Sí | COMP-003 | **No** — bloqueado, cero escenarios de producto | No |
| UC-004 Consultar Fichajes | FR-001 | Sí | `INT-002` → UC-004 (`Use-Case Model#F3`) | No — es de Construction It-1 | No |
| UC-005 Publicar Noticia | FR-005, FR-008 | Sí | COMP-005 | No — es de Construction It-1 | No |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | Sí | COMP-005 | No — es de Construction It-1 | No |
| UC-007 Despublicar Noticia | FR-007 | Sí | COMP-005 | No — es de Construction It-1 | No |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | Sí | COMP-004 | No — es de Construction It-2 | No |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Sí | `INT-002` → UC-009 (`Use-Case Model#F3`) | **No** — bloqueado, cero escenarios de producto | No |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | Sí | COMP-003 | No — es de Construction It-1 | No |

**Los tres casos de uso arquitectónicamente significativos —UC-001, UC-003 y UC-009— están especificados y no ejecutados.** Es exactamente la frontera que esta iteración tampoco cruzó. La especificación se hizo en It-1 y sigue en pie; lo que el criterio de la fase exige es la ejecución, y el arnés no alcanza el producto.

**UC-010 se entregó implementado y el plan lo sitúa en Construction It-1: es el conflicto que `Implementation Model#F10` registra.** El código es correcto y está en alcance; lo que se contradice es la frontera entre el plan y la entrega. El Code Reviewer y el Implementer eligen una de las dos salidas en It-3 —retirarlo de la entrega o corregir E13 y la tabla «Construction baselined»— y dejan un solo enunciado verificado contra el árbol. No se resuelve aquí porque la elección no es de este rol y las dos salidas están dentro de lo declarado.

**Los cinco criterios de aceptación siguen sin verificarse, y es correcto.** AC-001 y AC-003 se iban a verificar contra los sustitutos y no se verificaron; su repetición en el PR con empleado real sigue en pie. AC-005 tampoco es evaluable mientras el proyecto de prueba no alcance la cola de reintento. AC-002 y AC-004 no son de esta fase. **Ninguno se declara verificado, y este documento no compensa la ausencia con una lectura del código.**

**Un riesgo se declara en su forma correcta y ninguno se retira.** R006 y R007 siguen retirados desde It-1 con la cita del artefacto que eliminó su causa. De los diez vigentes, ninguno se retira en esta iteración: R001, R003, R004 y R005 tienen la causa fijada por una restricción declarada, y R009 y R011 se evitan con el trabajo que no se completó — y ejercer no es retirar, y aquí no se hizo ninguna de las dos cosas con los cuatro Significant.
## Results Relative to Evaluation Criteria
Una línea por cada criterio de salida que el Iteration Plan de Elaboration It-2 declaró. **Quince criterios: cinco cumplidos, ocho no cumplidos y dos parciales**, ninguno sin abordar.

```plantuml
@startuml
title Cumplimiento de los quince criterios de salida del plan de Elaboracion It-2
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "CUMPLIDOS - 5" {
  class "E7 grafo de modulos y CON-019" as E7
  class "E10 defecto de prueba observado ejecutando" as E10
  class "E11 riesgos con banda y aceptacion" as E11
  class "E12 ninguna unidad que el sistema no mida" as E12
  class "E15 seis criterios de LCA evaluados uno a uno" as E15
}

package "NO CUMPLIDOS - 8" {
  class "E1 el ledger cerrado" as E1
  class "E2 arnes en pie y CI ejecutando" as E2
  class "E3 la arquitectura ejecutandose" as E3
  class "E4 cuatro riesgos ejercidos" as E4
  class "E5 AC-005 AC-001 AC-003 por separado" as E5
  class "E6 nivel de permiso desde token validado" as E6
  class "E8 primera etiqueta de linea base" as E8
  class "E9 ninguna arista en sospecha al cierre" as E9
}

package "PARCIALES - 2" {
  class "E13 frontera de fase" as E13
  class "E14 sancion pedida una sola vez" as E14
}

class "LA CAUSA, QUE ES UNA SOLA" as C {
  hechos : cero escenarios de producto
  piezas : una de cuatro en pie
  fusion : iteration E1 sin CI y sin merge
}

E2 --> C
E3 --> C
E4 --> C
E5 --> C
E8 --> C
E9 ..> C : el contrato no bajo al Design Model
E1 ..> C : el ledger no se cierra sin la prueba
E6 ..> C : correccion abierta, no verificada por ejecucion
E13 ..> C : UC-010 entregado sobre E13
E14 ..> C : se pidio bien, se nego por el hecho

note bottom of C
  Ocho criterios fallan por un hecho que no es documental:
  la cadena corregir-integrar-probar se detuvo en el
  eslabon de la integracion, por segunda iteracion.
end note
@enduml
```

| # | Criterio de salida | Veredicto | Qué lo sostiene o lo impide |
|---|---|---|---|
| E1 | El ledger cerrado: ninguna clave ni ninguna CR abierta sin cerrar, y cada una con fila en «Atiende» | **No cumplido** | Dieciséis claves abiertas —nueve Major y siete Minor— y siete CR abiertas. El criterio se cumplió en su forma anterior y el ledger no se cerró: contaba «cinco Change Request» cuando la tabla devolvía siete. Es `Iteration Plan#F5`, corregido por este rol en esta iteración: el criterio pasa a nombrar los dos registros en lugar de una cifra |
| E2 | El arnés en pie y la CI ejecutando la prueba, con las tres piezas antes de la puerta de código | **No cumplido** | Una pieza de cuatro. El trabajo `Pruebas` ya falla sin proyecto de prueba, que es una corrección real; el proyecto que corre no referencia ningún módulo del producto, y el emisor OIDC de prueba y el directorio con huecos no existen |
| E3 | La arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009 | **No cumplido** | Cero escenarios de producto ejercidos. Es el criterio que define la fase |
| E4 | Los cuatro riesgos Significant ejercidos y ninguno retirado | **No cumplido en una mitad, cumplido en la otra** | Ninguno se ejerció, porque el arnés no alcanza el producto. Ninguno se declara retirado, que es la mitad que no se puede falsificar |
| E5 | Las cuatro propiedades de AC-005 y las de AC-001 y AC-003 verificadas por separado | **No cumplido** | AC-005 no es evaluable mientras el proyecto de prueba no alcance la cola de reintento; AC-001 y AC-003 no se ejecutaron |
| E6 | El nivel de permiso desde un token validado y ninguna cabecera del cliente alcanzando RRHH | **No cumplido, con la corrección hecha y no verificada** | `Implementation Model#F3` se cerró y CR #4 se ejecutó: firma, emisor y caducidad validados y el manejador OIDC registrado. `Implementation Model#F12` re-registra que `ValidateAudience = false` desactiva la comprobación de audiencia, y un token emitido para otro cliente del realm eleva el nivel. Mientras esté abierto, ninguna observación sobre las cinco rutas auditadas es interpretable |
| E7 | El grafo de módulos y la capa visual con CON-019 | **Cumplido** | `Portal.Contracts` es hoja, las cinco interfaces de persistencia viven en `Portal.Persistence`, `Portal.News` existe, y `_Layout`, `_ViewImports` y la hoja de estilo llevan los tokens del diseño y `SS-U-15`. Seis claves cerradas por el Code Reviewer contra el árbol, fichero por fichero |
| E8 | La primera etiqueta del proyecto como línea base | **No cumplido** | No existe la etiqueta y depende de la integración, que no ocurrió |
| E9 | Ninguna arista de traza en sospecha al cierre, comprobado por consulta al grafo | **No cumplido** | Doce aristas `Realizes` en sospecha sobre cinco elementos: las cuatro de `COMP-004`, la de `INT-001` y las tres de `INT-002`. Las nueve de `COMP-005` y `COMP-006` se cerraron contra el contrato de hoy y el marcador se retiró en el grafo; `ADR-008` marcó después las de interfaz y volvió a marcar las de `COMP-004`. `Use-Case Model#F3` |
| E10 | Todo defecto de prueba observado ejecutando, y tasa sólo si hubo ejecuciones | **Cumplido** | El Test Evaluation Summary no declara ningún defecto de prueba y no reporta tasa: «una tasa calculada sobre cero ejecuciones no es un cero, es una ausencia» |
| E11 | Los riesgos con banda derivada del producto y toda aceptación Significant con la concesión de STK-001 | **Cumplido** | Seis Significant y cuatro Moderate contados sobre la tabla contra la escala; las cinco aceptaciones citan la concesión de STK-001 con su condición; R009 y R011 se evitan y no invocan la concesión. `Risk List#F4` corregida en esta iteración: los dos disparos de R009 y de R011 constan sobre el hecho observado |
| E12 | Ningún ítem con tamaño en una unidad que este sistema no mide, y ningún pronóstico como tope ni como fecha | **Cumplido** | Quince ítems sin tamaño; el pronóstico de gasto va en tokens y tiempo de agente, marcado como extrapolación, con la cola humana aparte y sin suma de relojes; ninguna fecha proyectada |
| E13 | Ninguna etapa ni criterio adelanta trabajo de una fase posterior | **Parcial** | NFR-001 no se midió y AC-002 y AC-004 no se verificaron, que es correcto. `Implementation Model#F10`: UC-010 se entregó implementado y el criterio lo declara prohibido. El código es correcto y está en alcance; lo que se contradice es la frontera entre plan y entrega |
| E14 | La sanción pedida una sola vez, con el ledger, el plan de Construction y el desvío dentro de la pregunta | **Cumplido, y la sanción fue negada** | Se pidió una sola vez y con todo dentro. El Management Reviewer registró REFUSED y el ReviewCoordinator emitió «LCA: iteration REQUIRED». El criterio gobernaba cómo se pide, no el resultado |
| E15 | Los seis criterios de LCA evaluados uno a uno, con LCA-5 y LCA-6 pasando por la puerta del ítem 12 | **Cumplido** | LCA-1 y LCA-2 no cumplidos, LCA-3 pendiente de la cola humana, LCA-4 sostenido, LCA-5 sostenido, LCA-6 aceptado por el stakeholder. Los seis con evidencia nombrada y ninguno huérfano |

**Ocho criterios fallan por un solo hecho, y no es documental.** E2, E3, E4, E5 y E8 son la misma cadena —el arnés no alcanza el producto, el árbol no se integra, la prueba no tiene qué ejecutar y la etiqueta no se escribe—. E1 no se cierra porque depende de E3. E6 tiene la corrección hecha y no verificada por ejecución. E9 tiene una causa propia y localizada: el contrato de `ADR-008` no bajó al Design Model.

**Ningún criterio se declara cumplido por la existencia del artefacto.** El Software Architecture Document, el Design Model, el Test Case y el Implementation Model existen y en parte se sostienen; lo que no existe es el incremento ejecutado, y por eso E3, E4 y E5 fallan con todos esos documentos en pie. Esa es la lectura correcta de una iteración de Elaboration.
## Test Results
**Nada del producto se ha ejecutado en esta iteración, y la causa está declarada.** La prueba de arquitectura se declara **bloqueada** conforme a la contingencia que el Risk List fija para R009, y **no se sustituyó por una lectura del código**.

| Hecho del entorno | Cómo se comprobó | Consecuencia para la prueba |
|---|---|---|
| La rama de integración `iteration/E1` no registra ninguna ejecución de CI y no ha recibido ninguna fusión | Estado de la CI del proyecto sobre esa rama y registro de pull requests del SCM | El árbol integrado no se ha construido ni probado una sola vez. No hay resultado sobre el que emitir veredicto |
| El build en verde que se informa es el de `main`, sobre un árbol sin el incremento | Estado de la CI sobre la rama por defecto | Un verde sobre `main` no dice nada de los escenarios de esta misión y no se cita como resultado de prueba |
| PR #1 va de `feature/E1-R005` a `iteration/E1` y su revisión consolidada es `CHANGES_REQUESTED` | Revisión consolidada del pull request | La puerta de código no ha admitido el incremento, y por eso el ítem 5 no produjo la fusión |
| El proyecto de prueba que la CI ejecuta no referencia ningún módulo del producto | `tests/Portal.Harness` se ejecuta y no referencia `Portal.Clockings`, `Portal.Directory`, `Portal.Audit` ni `Portal.Web`; `tests/Portal.Tests` no está en el árbol | Aunque hubiera fusión, la CI no ejercería el producto |

| Qué | Estado | Lectura correcta |
|---|---|---|
| Escenarios de AC-001, AC-003 y AC-005 contra los sustitutos | **No ejecutados** | Estaban escritos y el arnés no los podía correr. Tres de los cinco criterios de aceptación siguen sin verificar |
| Los escenarios de riesgo de R001, R004 y R005 | **No ejecutados** | Ninguno de los tres se convirtió en hecho conocido. Ejercer no es retirar, y aquí no se hizo ninguna de las dos cosas |
| NFR-001 — 3 s de carga y 1 s de fichaje | **No medido** | Ningún umbral declarado se declara cumplido; la medición es criterio de salida de IOC |
| NFR-002 | **No medido en su mitad del portal** | La ventana L–V 7:00–19:00 es del parque y de Infraestructura (CON-016); la prueba la declara fuera de su alcance y no fabrica el criterio |
| NFR-003 — las cinco rutas auditadas | **No verificadas** | No porque falten escenarios, sino porque mientras `Implementation Model#F12` esté abierto ninguna observación sobre esas rutas es interpretable: el nivel RRHH se alcanza con un token emitido para otro cliente del realm |
| Registro de defectos de prueba | **Vacío** | Un registro vacío sobre cero escenarios ejercidos mide la ausencia de pruebas, no la ausencia de defectos. No se presenta como buena noticia |
| Test Case | 57 casos con su `Traces From` poblado | Es la aportación sostenida de la disciplina de prueba: el catálogo existe y está listo para correr. `Test Case#F1` cerrada —AC-001 tiene sus dos aristas `Tests`, TC-001 y TC-055— |

**Lo que el Test Evaluation Summary hace bien y conviene que no se pierda en su corrección.** Su veredicto es «Misión no cumplida» y lo funda en hechos comprobados del entorno, no heredados. Declara que una tasa sobre cero ejecuciones es una ausencia y no un cero, y se niega a reportar ninguna. Enumera las cuatro piezas del arnés con su dueño y el escenario que desbloquea cada una. Un informe que hubiera compensado la ausencia con una cifra habría sido el defecto; éste no lo hace. Su único defecto abierto —`Test Evaluation Summary#F2`— es una frase que relata su propia edición anterior, y no afecta a ninguna cifra.

**El desvío entre lo que el plan prometió a la prueba y lo que la prueba pudo dar es de entrada, no de ejecución.** El plan prometió que el arnés dejaría de colgar de la puerta de código y levantó las piezas en paralelo. Lo que el plan no prometió —porque lo daba por consecuencia— es que el árbol estuviera integrado. La prueba no falló: no tuvo qué probar, y lo dijo.
## External Changes
| Qué cambió | Quién lo decidió | Efecto sobre el plan |
|---|---|---|
| El veredicto de hito es **«LCA: iteration REQUIRED»**, con 0 Critical, 9 Major y 7 Minor abiertos | ReviewCoordinator | La fase abre Elaboration It-3, que no tenía planificada. El hito no se alcanza y este documento no lo declara |
| El stakeholder **confirmó** el Iteration Plan de esta iteración —su alcance, el ledger de It-1 como trabajo obligatorio, tres casos de uso ejecutados contra sustitutos y ninguno implementado, 22 roles de agente— | Stakeholder (STK-001), preguntado por el Management Reviewer | El plan de It-2 queda aceptado en su alcance y en su reparto de agentes. **Su promesa de que el arnés no colgaría de la puerta de código no queda validada por esa aceptación**: el hecho la desmintió y este documento lo registra |
| El stakeholder **no sancionó** el avance más allá de LCA, y ordenó corregir todos los findings y cerrar las issues abiertas previamente solucionadas | Stakeholder (STK-001), preguntado por el Management Reviewer | **Los dieciséis hallazgos —nueve Major y siete Minor— y las siete CR son trabajo obligatorio de It-3**, no cola diferible. La sanción no se pide hasta que estén cerrados |
| El stakeholder consideró **aceptable** el desvío de gasto de It-1 —96 735 222 tokens frente a 33 M, 2,9 veces— y el pronóstico de It-2 anclado en ese actual | Stakeholder (STK-001), preguntado por el Management Reviewer | Cierra LCA-6. El desvío consta aceptado y no autoriza recortar ni aplazar alcance. It-3 pronostica sobre los dos actuales de Elaboration, no sobre el ancla de Inception |
| El stakeholder declaró que **el gasto de tokens es ilimitado** | Stakeholder (STK-001) | Coincide con lo que CON-009 ya declara y no cambia ninguna cifra: ningún pronóstico se convierte en tope. La orden de corregirlo todo se registra sin ampliarla ni atribuirle condición que el stakeholder no enunciara |
| `ADR-008` cambió lo que `INT-002` entrega: el día llega a la capa visual ya resuelto para presentación, en un tipo de `Portal.Contracts` | Software Architect, en el Software Architecture Document | Marca doce aristas `Realizes` en sospecha y deja dos Major abiertos en el Design Model. Es la causa de `Use-Case Model#F3`, `Design Model#F2` y del Major de este rol sobre la cobertura del ledger |
| El CCM trió dos CR nuevas —#10 y #11— y las aprobó con el Implementer como ejecutor | Change Control Manager | El ledger pasa de cinco a siete abiertas. El plan de It-2 no las recogió y `Iteration Plan#F5` lo registra; el plan de It-3 las asigna a los ítems 5 y 6 |
| Las cinco CR de código `priority:high` y los tres Major de código siguen aprobadas y sin ejecutar | Change Control Manager | Ninguna se cierra por lectura del código (`SS-R-09`): la condición de cierre de las siete es el PR fusionado, y el único PR está abierto |

### Gasto y relojes de la iteración — dos monedas, nunca sumadas

| Moneda | Qué se midió en Elaboration It-2 | Cómo se lee |
|---|---|---|
| **Trabajo de agente — tokens** | **100 234 443 tokens** | 1,04 veces el actual de It-1 —96 735 222— y 3,0 veces el ancla de fase, 13 728 122. El pronóstico de It-2 se cumplió con un error del 4 %, y eso valida la corrección de ancla que hizo el plan: la iteración sobre esta superficie se parece a la iteración anterior, no a la fase que producía documentos nuevos |
| **Trabajo de agente — tiempo medido** | **2:21:51** | El reloj del sistema trabajando, con la espera ya descontada |
| **Cola humana — espera del stakeholder** | **19:52:54** | Es tiempo de espera, no de trabajo, y **no se suma con el reloj de agente**: la cifra anterior ya tiene la cola descontada y este tiempo excluye el gate de aprobación de fin de iteración, que no está medido |
| **Gasto de la fase** | No declarado | Elaboration no ha cerrado. El registro de fase que sustituirá al ancla de Inception se escribe cuando la fase cierre, y no antes |

**Por qué las dos cifras van separadas y no se suman.** Suman 22:14:45 de duraciones distintas: veinte minutos de una persona decidiendo cuándo sentarse y dos horas veintiún minutos de agentes trabajando sin contar esa espera. Sumarlas produciría una duración que no describe ni el trabajo ni la espera.

**Catorce artefactos, 1 032 000 caracteres de superficie viva.** El Design Model —236 656— y la Review Record —180 709— concentran el 40 %, y esa concentración es la causa declarada del coste de la fase: cada hallazgo obliga a su dueño a releer un artefacto entero. No es una métrica de calidad: se registra porque es lo que explica el gasto y lo que gobierna el pronóstico de It-3.

**Lo que no ha cambiado.** El alcance declarado no se movió: cero líneas en seis iteraciones. FR-011 y FR-012 están confirmados por el stakeholder y no llevan marca de derivación. No hay presupuesto de tokens declarado y CON-009 prohíbe al equipo fijar uno. La validación contra los sistemas reales (CON-015) sigue siendo de Infraestructura con RRHH y no se planifica como trabajo del equipo; su cola se acota en R003 con techo de 14 días, sin estimación y sin fecha proyectada, y el techo no se ha consumido.

**Ninguna marca abierta desde este rol.** La pregunta fuera de ciclo sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera por decisión del stakeholder: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request. Ningún `[SCOPE_QUESTION]`, ningún `[DERIVED]` y ningún `[ASSUMPTION]` sobre alcance, presupuesto, seguridad, frontera de integración o residencia de datos queda pendiente en los artefactos de este rol.

## Rework Required
**Diecinueve claves abiertas y cinco Change Request: veinticuatro piezas de trabajo, cada una con su dueño.** La orden del stakeholder es corregirlas todas antes de volver a pedir el paso a otra fase, así que las diecinueve —Major y Minor— son alcance obligatorio de Elaboration It-2.

**Las tres claves de este rol están cerradas, y la cuarta que lo alcanza tiene dueño ajeno.** `Iteration Plan#F3` —dos listas de criterios de LCA— la cierra este plan con una sola lista de seis criterios, cada uno con dueño, ítem y evidencia. `Iteration Plan#F4` —el ancla de gasto sumada dos veces— la cierra §«Gasto y relojes» con un único registro de fase como ancla y la explicación de por qué los dos registros de Inception no se suman. `Risk List#F1` y `Risk List#F3` las cierra el Risk List: el recuento por banda se cuenta sobre la tabla contra la escala, y R009 se describe sobre el disparo observado. `Software Architecture Document#F6` es del Software Architect y tiene ítem propio —el 14— en el plan de It-2, con `Test Case#F1` —ítem 15— por la misma razón: las dos eran las únicas claves que el plan anterior dejó sin fila que las ejecutara, y eso está registrado como R011 con su evitación aplicada.

```plantuml
@startuml
title Rework abierto al cerrar Elaboracion iteracion 1 - dueno, artefacto y el ajuste que cada clave fuerza
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "System Analyst y Designer - la traza" {
  class "Use-Case Model F2 - Major" as S1 {
    ajuste : contrastar las nueve aristas Realizes de COMP-005 y COMP-006
             contra el contrato vigente del componente
    retiene_la_puerta : si
  }
  class "Design Model F1 - Major" as D1 {
    ajuste : registrar CON-006 y CON-012 hacia INT-011
    razon : es el puerto que hace verificable que no hay copia local
    retiene_la_puerta : si
  }
}

package "Implementer y Software Architect - el codigo" {
  class "Implementation Model F1, F2, F4 - Major" as I1 {
    ajuste : grafo de modulos conforme al SAD, capa visual conforme a CON-019,
             configuracion validada al arrancar
  }
  class "Implementation Model F3 - Major, CR 4" as I2 {
    ajuste : dictamen de identidad primero; despues, nivel de permiso desde el token
    orden : primero de todos, porque sin el nada mas significa nada
  }
  class "Implementation Model F5 - Major" as I3 {
    ajuste : cola de reintento con enviador inyectable y sus tres situaciones
  }
  class "Implementation Model F6 a F9 - Minor" as I4 {
    ajuste : reloj inyectable, conversion fuera de la vista, almacen sin singleton,
             UC-010 sin adelantar mas
  }
}

package "Integrator" {
  class "Implementation Model F1 - Major" as IN1 {
    ajuste : integrar el incremento y hacer que la rama registre CI
  }
}

package "Test" {
  class "Test Evaluation Summary F2 - Minor" as TM1 {
    ajuste : enunciar la propiedad de las filas en presente
  }
  class "Test Case F1 - Minor" as TD1 {
    ajuste : registrar la arista Tests de AC-001 - item 15
  }
}

package "Project Manager - este rol, cerrado" {
  class "Iteration Plan F3 - Major" as P1 {
    ajuste : una sola lista de seis criterios de LCA, con dueno, item y evidencia
  }
  class "Iteration Plan F4 - Minor" as P2 {
    ajuste : el ancla es un registro de fase, no la suma de dos
  }
  class "Risk List F1 y F3 - Minor" as P3 {
    ajuste : recuento por banda contra la escala, y R009 sobre el disparo observado
  }
}

package "Ajeno a este rol, con item propio" {
  class "Software Architecture Document F6 - Minor" as A2 {
    ajuste : las dos tablas de riesgo enumeran R009 a R012
    dueno : Software Architect
    item : 14
  }
}

class "Limite que ningun ajuste cruza" as LIM {
  alcance : no se recorta ni se aplaza - CON-009 y la concesion de STK-001
  retraso : el recurso es otra iteracion
  orden : el dictamen de arquitectura primero, el arnes en paralelo
  sancion : se pide cuando el ledger entero este cerrado
}

S1 --> LIM
D1 --> LIM
I2 --> LIM
IN1 --> LIM
P1 --> LIM
A2 --> LIM

note bottom of TD1
  Las dos claves que el plan anterior dejo sin item son F6 del SAD y
  F1 del Test Case: las dos tienen ahora fila propia, y por eso el
  criterio E1 puede afirmar el cierre del ledger entero.
end note

note bottom of LIM
  Diecinueve claves y cinco CR no compran alcance nuevo:
  compran que la arquitectura se ejecute, que es el criterio
  que define la fase.
end note
@enduml
```

| Clave | Sev. | Artefacto | Dueño | Qué remedia | It-2 |
|---|---|---|---|---|---|
| `Use-Case Model#F2` | Major | Use-Case Model | System Analyst | Nueve aristas `Realizes` de COMP-005 y COMP-006 sin contrastar contra el contrato vigente del componente | Ítem 7 |
| `Design Model#F1` | Major | Design Model | Designer | La fila `INT-011` declara tres orígenes y el árbol lleva uno: faltan `CON-006` y `CON-012` | Ítem 8 |
| `Implementation Model#F1` (lente técnica) | Major | Implementation Model | Integrator | El incremento no está integrado, no está probado y la rama de integración no registra CI | Ítems 5 y 6 |
| `Implementation Model#F1` (lente de código) | Major | Implementation Model | Implementer | El grafo de proyectos no implementa la vista de implementación del SAD: `Portal.Web` referencia persistencia y dominio, `Portal.Contracts` deja de ser hoja, `Portal.News` no existe | Ítem 3 |
| `Implementation Model#F2` | Major | Implementation Model | Implementer | La capa visual no implementa el diseño obligatorio: sin `_Layout`, sin hoja de estilo, sin los tokens de CON-019 | Ítem 3 |
| `Implementation Model#F3` | Major | Implementation Model | Software Architect · Implementer | El nivel de permiso se resuelve desde una cabecera que escribe el cliente: con una cabecera, cualquiera alcanza el nivel RRHH | Ítems 1 y 3 · CR #4 |
| `Implementation Model#F4` | Major | Implementation Model | Implementer | Nombres de atributo de AD literales en código y arranque que no falla con configuración obligatoria ausente | Ítem 3 |
| `Implementation Model#F5` | Major | Implementation Model | Implementer | La cola de reintento vive en el `.cshtml` sin prueba; cuatro clases de producción sin prueba propia | Ítem 4 · CR #5 |
| `Iteration Plan#F3` | Major | Iteration Plan | Project Manager | Dos listas de criterios de LCA, cinco en el plan y seis en el SAD, sin dueño ni evidencia los dos huérfanos | **Cerrada** — seis criterios con dueño, ítem y evidencia |
| `Risk List#F1` | Minor | Risk List | Project Manager | El recuento por banda decía cuatro Significant donde la tabla da cinco | **Cerrada** — seis Significant y cuatro Moderate, contados sobre la tabla |
| `Risk List#F3` | Minor | Risk List | Project Manager | R009 descrito en futuro con su disparo ya cumplido | **Cerrada** — R009 y R011 sobre su disparo observado |
| `Iteration Plan#F4` | Minor | Iteration Plan | Project Manager | El ancla de gasto sumaba dos registros de la misma fase | **Cerrada** — un solo registro de fase como ancla |
| `Software Architecture Document#F6` | Minor | Software Architecture Document | Software Architect | Sus dos tablas de riesgo enumeran ocho riesgos y el registro declara doce: faltan R009 a R012 | Ítem 14 |
| `Test Evaluation Summary#F2` | Minor | Test Evaluation Summary | Test Manager | Persiste una sección que relata la corrección anterior del propio documento | Ítem 10 |
| `Test Case#F1` | Minor | Test Case | Test Designer | AC-001 no tiene ninguna arista `Tests` y los otros cuatro criterios sí | Ítem 15 |
| `Implementation Model#F6` a `#F9` | Minor | Implementation Model | Implementer | Reloj ambiente en una clase de dominio estática; la vista convierte instantes; almacén singleton compartido; UC-010 adelantado sobre el plan | Ítem 3 |

**Las cinco Change Request son trabajo admitido que espera a su dueño.** #3 —la CI en verde sin ejecutar pruebas— la ejecuta el Integrator; #5, #6 y #7 —el reintento sin punto de costura, la acotación por dueño solo en la capa visual y la categoría sin comprobar existencia en AD— las ejecuta el Implementer; #4 —la identidad resuelta desde una cabecera— espera el dictamen del Software Architect antes de que nadie implemente, porque un rol que lea esa fila y empiece a implementar estaría re-deciendo arquitectura.

**Ninguna de las diecinueve claves ni de las cinco CR toca una línea de alcance declarado, presupuesto, seguridad como decisión de política, frontera de integración ni residencia de datos.** Es la condición que la concesión de riesgos de STK-001 pone al tratamiento: nunca recortar ni aplazar alcance declarado. Y es la razón por la que el rework entra como trabajo planificado de la fase y no como petición de cambio de alcance.

**Lo que este documento no hace.** No declara el hito: el veredicto es del ReviewCoordinator y es «LCA: se requiere iteración». No cierra la fase: el stakeholder no la ha sancionado. No declara verificado ningún criterio de aceptación: ninguno se ejecutó. No compensa la ausencia de prueba con una cifra. Y no propone más agentes ni más paralelismo como remedio: el remedio es Elaboration It-2 con el ledger cerrado y con cada clave cubierta por un ítem, y si no basta, otra iteración.

