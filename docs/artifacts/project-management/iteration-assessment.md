## Document Control
- **Phase:** Elaboración
- **Status:** Registro de cierre de Elaboración iteración 1 — emitido con el veredicto de hito ya dictado. Dos de los cuatro objetivos de la fase no se cumplieron y la arquitectura no se ejecutó
- **Milestone Target:** LCA — **no alcanzado**. El veredicto es del ReviewCoordinator —«LCA: se requiere iteración»— y este documento lo registra; no lo emite y no declara cerrado ningún hito ni ninguna fase

## Iteration Objectives Reached

Los cuatro objetivos que la fase declara se evalúan contra lo que la revisión de iteración encontró y contra lo que el esfuerzo de prueba declaró, no contra la existencia de los artefactos. **Un artefacto que existe y no se sostiene no cumple su objetivo**, y un objetivo que la iteración no abordó no se cumple por omisión.

```plantuml
@startuml
title Objetivos de Elaboracion iteracion 1 y su veredicto, dados el veredicto del ReviewCoordinator y el Test Evaluation Summary
hide empty members
skinparam shadowing false
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Objetivos de la fase - 4" {
  class "OF-1 Establecer la linea base de arquitectura" as G1 {
    veredicto : NO CUMPLIDO
    existe : SAD con las cinco rutas auditadas y Design Model con las dos formas de auditoria
    falta : el incremento no se ha integrado ni ejecutado; la primera etiqueta no se ha escrito
    evidencia : Implementation Model F1 de las dos lentes; Test Evaluation Summary
  }
  class "OF-2 Abordar los elementos de alto riesgo" as G2 {
    veredicto : NO CUMPLIDO
    cumplido : R006 y R007 retirados con la seccion que elimino su causa
    falta : ninguno de los cuatro Significant se ha ejercido; R009 tiene disparo observado
    evidencia : Risk List; Test Evaluation Summary
  }
  class "OF-3 Refinar los requisitos" as G3 {
    veredicto : CUMPLIDO
    existe : diez casos de uso especificados contra doce FR declarados, sin alcance anadido
    pendiente : Use-Case Model F2 es confirmacion de aristas, no refinamiento
  }
  class "OF-4 Desarrollar el plan detallado" as G4 {
    veredicto : NO CUMPLIDO al emitirse el veredicto, corregido en este turno
    existe : roadmap de nueve iteraciones y un solo plan fino
    falta_al_veredicto : Iteration Plan F3 con dos listas de criterios de LCA; F4 con el ancla de gasto sumada dos veces
    estado : corregido y anclado en un solo registro de fase
  }
}

class "Lo que este documento no declara" as N {
  hito : no se declara - el veredicto es del ReviewCoordinator
  fase : no se cierra - el stakeholder no sanciona
  alcance : no se recorta - la orden es corregir todo antes de volver a pedir
}

G1 --> N
G2 --> N
G3 --> N
G4 --> N

note bottom of G1
  Una arquitectura que se describe y no se ejecuta no es una
  linea base: es una propuesta. El criterio que define la fase
  no se cumple por existir el documento.
end note

note bottom of G2
  Ejercer no es retirar, y aqui no se ha hecho ninguna de las
  dos cosas con los cuatro Significant: el arnes que debia
  ejercerlos no esta en pie.
end note

note bottom of G4
  El plan es el artefacto de este rol y su defecto se corrige
  aqui, no se difiere. La evaluacion lo registra como no
  cumplido al veredicto y nombra la correccion.
end note
@enduml
```

| Objetivo de la fase | Veredicto | Qué lo sostiene | Qué lo impidió |
|---|---|---|---|
| OF-1 Establecer la línea base de arquitectura | **No cumplido** | El Software Architecture Document tiene las cinco vistas y las cinco rutas auditadas nombradas una a una; el Design Model fija las dos formas de auditoría y la representación del instante. **Eso no es una línea base**: el incremento no se ha integrado, no se ha ejecutado y la primera etiqueta del proyecto no se ha escrito | La rama de integración `iteration/E1` no registró ninguna ejecución de CI y el árbol integrado sigue siendo el de `main`; PR #1 está en `CHANGES_REQUESTED` con cinco Major de divergencia de diseño; CR #4 es `severity:blocker` y está aparcada sin dictamen de arquitectura |
| OF-2 Abordar los elementos de alto riesgo | **No cumplido, con un avance real** | R006 y R007 están retirados, y el retiro cita la sección del SAD y las clases del Design Model que eliminaron su causa —la decisión de diseño se tomó y se persistió, que es trabajo real de la fase | Los cuatro riesgos Significant aceptados —R001, R003, R004, R005— **no se han ejercido contra ningún escenario**, porque el arnés que debía ejercerlos no está en pie. R009, el quinto Significant, tiene su disparo observado |
| OF-3 Refinar los requisitos | **Cumplido** | Los diez casos de uso están especificados contra los doce requisitos declarados, sin una línea de alcance añadida y con FR-011 y FR-012 confirmados por el stakeholder; el cuarto criterio de búsqueda del directorio está registrado con su origen como implementación obligatoria de CON-019 y no como requisito nuevo | Nada que impida el objetivo. `Use-Case Model#F2` es confirmación de aristas `Realizes` contra el contrato de un componente, que es verificación y no refinamiento |
| OF-4 Desarrollar el plan detallado | **No cumplido al emitirse el veredicto; corregido en este turno** | El plan tiene un solo roadmap de nueve iteraciones y un solo plan fino, y cada clave abierta del ledger tiene ítem y criterio | `Iteration Plan#F3` — dos listas de criterios de LCA, cinco en el plan y seis en el SAD, sin que ninguno de los dos huérfanos tuviera dueño ni evidencia. `Iteration Plan#F4` — el ancla de gasto sumaba dos registros de la misma fase. **Los dos los corrige este rol en este turno**: la lista de LCA tiene ahora seis criterios con dueño y evidencia, y el ancla es un único registro de 13 728 122 tokens |

**Por qué OF-1 y OF-2 fallan juntos y no por separado.** Son el mismo hecho visto dos veces. La arquitectura no se ejecutó, de modo que los riesgos que sólo la ejecución puede convertir en hechos conocidos siguen siendo previsiones. Una iteración de Elaboration que produce arquitectura y no la ejecuta ha producido una propuesta; el criterio que define la fase es la diferencia entre las dos.

**Lo que la iteración sí compró, y no es poco.** El Design Model de 47 clases con las dos formas de auditoría y sin campos opcionales es el trabajo que retira R006; la representación del instante en dos únicos puntos de conversión es el que retira R007; el diseño a medida se convirtió en una decisión de frontera verificable con CON-019 y no en una preferencia. Y el esfuerzo de prueba se negó a compensar la ausencia de ejecución con una cifra, que es el defecto que un informe de esta fase suele cometer.

## Adherence to Plan

### Lo planificado frente a lo ocurrido

El plan fino de Elaboration It-1 declaró 21 ítems. Se ejecutaron los 21 y ninguno se quedó sin empezar. **Lo que no se cumplió no fue la ejecución del plan: fue el resultado de dos de sus ítems finales.** El ítem 13 —el arnés— produjo el build y no las tres piezas; el ítem 16 —la ejecución de la prueba— no tuvo nada que ejecutar.

```plantuml
@startuml
title Elaboracion iteracion 1 - cadena critica del incremento y el punto donde se rompe
skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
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
  :CR 4 severity:blocker queda aparcada con dictamen de arquitectura pendiente;
}
partition "Tramo 5 bis - integracion y arnes" {
  :El arbol integrado no recibe el prototipo;
  :La rama iteration/E1 no registra ninguna ejecucion de CI;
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
| 14 | Test Evaluation Summary sin recuento del ledger ajeno ni relato de sus propias ediciones | **Parcialmente cumplido** | Dos de las tres cosas que la recomendación ordenaba se hicieron; persiste `Test Evaluation Summary#F2`, la frase «Las otras catorce filas se sostienen sin cambio» |
| 15 | Casos de prueba, con los cuatro de AC-005 por separado y la noche del cambio de hora | **Cumplido** | 57 casos con su `Traces From` poblado; las cuatro propiedades de AC-005 en casos distintos; queda `Test Case#F1`, la arista `Tests` de AC-001 sin registrar |
| 16 | Ejecución de la prueba de arquitectura contra los sustitutos | **NO CUMPLIDO — bloqueado, y declarado como tal** | El Test Evaluation Summary declara «Misión no cumplida» y funda el veredicto en tres hechos comprobados del entorno, sin sustituir la ejecución por una lectura del código |
| 17 | Ideas de prueba y análisis de cobertura | **Cumplido** | Sin hallazgo; el Test Case cubre los quince requisitos con su objeto de prueba |
| 18 | Topología de despliegue como sección del SAD | **Cumplido** | Keycloak no aparece como nodo que el equipo instale (CON-005); su lugar es la red corporativa operada por Infraestructura |
| 19 | Línea base de arquitectura — primera etiqueta del proyecto | **NO CUMPLIDO** | No existe la etiqueta; depende de la integración, que es el ítem 5 del plan de It-2 |
| 20 | Change Control | **Cumplido** | Cinco CR abiertas con severidad declarada por quien abre y prioridad asignada solo por el CCM; ninguna cerrada al aprobarla |
| 21 | Revisión de iteración Elaboration It-1 | **Cumplido** | Cuatro lentes ejecutaron; el veredicto consta como del ReviewCoordinator y la sanción de LCA **no** se solicitó, que era el criterio E13 |

### Las varianzas de esta iteración, con su causa y el ajuste que fuerzan

Una varianza registrada sin su corrección queda abierta para los revisores de la iteración siguiente. Se escriben juntas, y cada una nombra el ajuste ya aplicado en el plan de Elaboration It-2.

| # | Lo que el plan decía | Lo que ocurrió | Causa raíz | Ajuste que fuerza en Elaboration It-2 |
|---|---|---|---|---|
| V1 | El ítem 13 produce el arnés y el ítem 16 ejecuta la prueba sobre él | El arnés no se levantó y la prueba no ejecutó nada: cero ejecuciones sobre el producto | **El arnés colgaba de la puerta de código.** El ítem 13 dependía del ítem 12 —el gate del arquitecto—, y el gate pasa por la revisión de código, que respondió con cambios solicitados. Una revisión con hallazgos dejaba el arnés sin levantar y la prueba sin nada que correr | **El arnés deja de colgar de la puerta de código**: es un tramo que corre en paralelo con la corrección de los defectos de código, no después de ella. Es el ítem 2 del plan de It-2 y no depende del ítem 6 |
| V2 | El plan pronosticó 33 M tokens, anclado en la fase cerrada | La iteración consumió **96 735 222 tokens**: 2,9 veces el pronóstico y 7,0 veces el ancla | La superficie de artefacto viva pasó de 455 723 a 1 016 729 caracteres, y cada hallazgo obliga a su dueño a releer un artefacto entero —el Review Record solo son 184 523 caracteres—. El coste de este sistema escala con la superficie releída, no con el código emitido | **El pronóstico de It-2 se apoya en el actual de It-1 y no en el ancla de Inception**, porque el hecho ya desmintió el ancla. No se fija tope: CON-009 lo prohíbe y el desvío no autoriza recortar alcance |
| V3 | El plan declaraba que ni él ni el SAD tendrían dos listas de criterios de hito | El plan declaró cinco criterios de LCA y el SAD seis, y dos de estos —credibilidad del plan de Construction y gasto real frente al planificado— no tenían dueño ni evidencia en ningún artefacto | Una lista de criterios de hito escrita en dos documentos deriva: cada uno cuenta lo que su autor recuerda, y el criterio que nadie posee no se verifica | **Una sola lista de seis criterios con dueño y evidencia**, en el plan, y el SAD verifica contra ella sin declarar criterios propios. Los dos huérfanos entran como LCA-5 y LCA-6, y LCA-6 es el criterio que esta evaluación satisface |
| V4 | La revisión de iteración encontraría defectos de contenido en los artefactos del baseline | Encontró además **nueve Major y diez Minor**, de los cuales siete Major son divergencia entre el código entregado y el diseño ya decidido | La puerta de código revisó el incremento antes que la arquitectura: el prototipo se escribió sobre un diseño que la revisión de esta misma iteración todavía estaba fijando | **El dictamen de arquitectura va primero** en el plan de It-2 —ítem 1— porque mientras el nivel de permiso se resuelva desde una cabecera que escribe el cliente, ninguna observación sobre las cinco rutas auditadas significa nada |
| V5 | Las cuatro lentes cerrarían los dos Minor que el hito LCO dejó abiertos | `Software Architecture Document#F1` se cerró releyendo el contenido. `Test Evaluation Summary#F2` **persiste**, con una de sus tres correcciones hecha y una frase que relata la edición anterior del propio documento | Corregir un documento que se lee entero mueve el defecto de sitio: la corrección de un ancla vencido se hizo añadiendo texto que relata el estado anterior | Entra como ítem del ledger de It-2 con su dueño —Test Manager—. **Ajuste de práctica:** la comprobación previa a persistir se aplica a toda sección que se reescriba, incluida la que se reescribe para corregir otra cosa |
| V6 | El stakeholder sancionaría el avance sobre la evidencia de la iteración | **No sancionó**, y ordenó corregir todo —Major y Minor— antes de volver a pedir el paso a otra fase | El criterio de la fase —la arquitectura ejecutándose— no se cumplía, y la sanción no es una formalidad que se concede sobre un baseline en estado `changes requested` | **It-2 no pide la sanción hasta que el ledger esté cerrado**, Major y Minor, porque el stakeholder ordenó los dos. Los diez Minor se tratan como trabajo obligatorio de It-2 y no como cola diferible |

```plantuml
@startuml
title Varianza entre lo comprometido y lo ocurrido en Elaboracion iteracion 1 - causa y ajuste
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

class "PLAN - 21 items, con el arnes como item 13\ny la prueba como 16" as P {
  afirmado : la arquitectura se ejecutara contra los sustitutos
  afirmado2 : los cuatro Significant quedaran ejercidos
  afirmado3 : 33 M tokens, anclados en la fase cerrada
}

class "HECHO - cero ejecuciones, 96,7 M tokens,\nnueve Major y diez Minor abiertos" as H {
  ejecutado : ningun escenario de producto
  integrado : el arbol sigue siendo el de main
  arnes : ninguna de las tres piezas en pie
  gasto : 2,9x el pronostico
  veredicto : LCA requiere otra iteracion
  sancion : negada, con orden de corregir todo
}

class "VARIACION" as V {
  clase : el plan se ejecuto y el incremento no se produjo
  causa_1 : el arnes colgaba de la puerta de codigo
  causa_2 : el coste escala con la superficie releida, no con el codigo
  causa_3 : dos listas de criterios de hito en dos documentos
  causa_4 : el codigo se reviso antes de que la arquitectura quedara fija
}

class "AJUSTE QUE GOBIERNA Elaboration It-2" as A {
  regla_1 : el arnes en paralelo con la correccion, nunca detras de ella
  regla_2 : el pronostico se apoya en el actual de It-1, sin tope y sin recorte
  regla_3 : una sola lista de seis criterios de LCA, con dueno y evidencia
  regla_4 : el dictamen de arquitectura primero
  regla_5 : los diez Minor se corrigen tambien - los ordeno el stakeholder
  limite : el retraso se absorbe con otra iteracion, nunca con alcance recortado
}

P --> V
H --> V
V --> A

note right of H
  Que el plan se ejecute entero y el incremento no exista
  no es una contradiccion: los items posteriores no
  encontraron lo que los anteriores debian haber dejado.
end note

note bottom of A
  Ningun ajuste recorta ni aplaza alcance declarado, que es
  la condicion de la aceptacion de riesgos de STK-001 y lo
  que CON-009 prohibe.
end note
@enduml
```

## Use Cases and Scenarios Implemented

**Tres casos de uso se especificaron y se prepararon para ejecutarse; ninguno se ejecutó.** La diferencia importa y no se disimula: la especificación es el trabajo de requisitos y existe; la ejecución es el criterio de la fase y no ocurrió.

| Caso de uso | Origen | Especificado | Traza hacia el componente que lo realiza | Ejecutado contra los sustitutos |
|---|---|---|---|---|
| UC-001 Fichar Entrada/Salida | FR-001, FR-011 | Sí | COMP-004, arista `Realizes` en sospecha (`Use-Case Model#F2`) | **No** — bloqueado por el arnés |
| UC-002 Leer Noticias | FR-004, FR-012 | Sí | COMP-005, arista en sospecha (`Use-Case Model#F2`) | No — es de Construction It-1 |
| UC-003 Buscar Compañeros en el Directorio | FR-009, FR-012 | Sí | COMP-003, arista en sospecha (`Use-Case Model#F2`) | **No** — bloqueado por el arnés |
| UC-004 Consultar Fichajes | FR-001 | Sí | COMP-004, arista en sospecha | No — es de Construction It-1 |
| UC-005 Publicar Noticia | FR-005, FR-008 | Sí | COMP-005, arista en sospecha | No — es de Construction It-1 |
| UC-006 Editar Noticia y su Destacado | FR-006, FR-008 | Sí | COMP-005, arista en sospecha | No — es de Construction It-1 |
| UC-007 Despublicar Noticia | FR-007 | Sí | COMP-005, arista en sospecha | No — es de Construction It-1 |
| UC-008 Exportar Informe Mensual en CSV | FR-002 | Sí | COMP-004, arista en sospecha | No — es de Construction It-2 |
| UC-009 Corregir o Insertar un Fichaje | FR-003 | Sí | COMP-004, arista en sospecha (`Use-Case Model#F2`) | **No** — bloqueado por el arnés |
| UC-010 Asignar la Categoría de un Trabajador | FR-010 | Sí | COMP-003, arista en sospecha (`Use-Case Model#F2`) | No — es de Construction It-1 |

**Los tres casos de uso arquitectónicamente significativos —UC-001, UC-003 y UC-009— están especificados y no ejecutados.** Es exactamente la frontera que esta iteración no cruzó: la especificación es de esta fase y se hizo; la ejecución es lo que el criterio de la fase exige y no ocurrió. El plan no cambia la selección: siguen siendo los tres que deciden la estructura, y son los tres que It-2 debe ejecutar.

**Un caso de uso se adelantó sobre el plan, y está registrado como defecto.** `Implementation Model#F9` — Minor de la lente de código— anota que UC-010 se implementó cuando el plan lo sitúa en Construction It-1. El hallazgo no reabre la asignación de casos de uso a iteraciones: registra que el código entregado contiene trabajo de una fase posterior, y su dueño lo resuelve en su siguiente turno. Es la única violación de la frontera de fase que la revisión encontró.

**Los cinco criterios de aceptación siguen sin verificarse, y es correcto.** AC-001, AC-003 y AC-005 se iban a verificar aquí contra sustitutos y no se verificaron; su repetición en el PR con empleado real sigue en pie. AC-002 y AC-004 no son de esta fase. **Ninguno se declara verificado, y este documento no compensa la ausencia con una lectura del código.**

## Results Relative to Evaluation Criteria

Una línea por cada criterio de salida que el Iteration Plan de esta iteración declaró. Trece criterios: **cinco cumplidos, ocho no cumplidos**, ninguno sin abordar.

| # | Criterio de salida | Resultado | Evidencia |
|---|---|---|---|
| E1 | La arquitectura se ejecuta contra los sustitutos y sostiene UC-001, UC-003 y UC-009, con los tres recorriendo su camino completo en la prueba de arquitectura | **No cumplido** | El Test Evaluation Summary declara «Misión no cumplida»: la rama `iteration/E1` no registra ejecución de CI y el árbol integrado es el de `main`. Ningún escenario de producto se ejecutó |
| E2 | El arnés está en pie y la CI del proyecto **ejecuta** la prueba: un proyecto de prueba por subsistema, un emisor OIDC de prueba y un directorio de prueba con huecos desde la primera ejecución | **No cumplido** | Ninguna de las tres piezas existe en el árbol integrado; la CI termina con éxito sin ejecutar prueba alguna al no haber proyecto bajo `tests/`. CR #3 abierta, `severity:major` |
| E3 | Los cuatro riesgos Significant están ejercidos contra un escenario y ninguno se declara retirado | **No cumplido en la parte de ejecución; la segunda mitad se sostiene** | Ninguno de R001, R003, R004 y R005 se ejerció: los escenarios estaban escritos y el arnés no los podía correr. **Ninguno se declara retirado**, que es lo correcto: R004 y R005 tienen la causa fijada por CON-013, CON-014 y CON-021 |
| E4 | R006 y R007 constan retirados en el Risk List con la cita de la sección y del artefacto que eliminó su causa, y no por decisión del equipo | **Cumplido** | El Risk List cita «Escritura, transacción y auditoría» regla 2 y «Instantes y zonas horarias» reglas 1 a 3 del SAD, más las clases de auditoría de `Portal.Audit` y la representación del instante en `Portal.Clockings`. La lente de gestión releyó el retiro y lo encontró fundado en el esquema |
| E5 | Los diez casos de uso están especificados, cada uno contra un requisito declarado, y ninguno introduce alcance que un FR no declare | **Cumplido** | Diez casos trazados a los doce FR; el cuarto criterio de búsqueda del directorio está registrado como implementación obligatoria de CON-019 con su origen a la vista. La lente de negocio examinó cinco candidatos de alcance añadido y descartó los cinco con su razón escrita |
| E6 | El Design Model fija las dos formas de auditoría sin campos opcionales compartidos, y la representación del instante sin ambigüedad con sus dos únicos puntos de conversión | **Cumplido** | `CLS-027`, `CLS-028` y `CLS-029` con la firma que impide escribir valor anterior donde NFR-003 no lo pide; `DateTimeOffset` a `timestamptz`, y la nota de que `InsertarSiNoExisteAsync` usa `ON CONFLICT DO NOTHING` sin designar la restricción |
| E7 | Ninguna celda del SAD cuenta rutas o elementos sin coincidir con el requisito que la sostiene; en particular la fila de atomicidad enumera las cinco rutas de NFR-003 | **Cumplido** | La fila dice «las cinco rutas auditadas», la tabla «Las cinco rutas auditadas, nombradas una a una» tiene cinco filas y la nota del diagrama las repite. `Software Architecture Document#F1` cerrado por la lente que lo emitió, releyendo el contenido persistido |
| E8 | El Test Evaluation Summary no cuenta los hallazgos del ledger ni relata sus propias ediciones, y conserva la propiedad que esas secciones enuncian | **No cumplido** | `Test Evaluation Summary#F2` persiste: de las tres oraciones que la recomendación ordenaba retirar, dos están hechas y «Las otras catorce filas se sostienen sin cambio» sigue en el documento, que es historia del artefacto y no su verdad actual |
| E9 | Existe la primera etiqueta del proyecto como línea base de arquitectura, y el ledger de Change Request está abierto | **No cumplido en la etiqueta; cumplido en el ledger** | No existe etiqueta: depende de la integración, que no se produjo. El ledger está abierto con cinco CR, cada una con su severidad declarada y su prioridad asignada por el CCM |
| E10 | Los riesgos siguen clasificados con su banda derivada del producto, toda aceptación Significant consta con la concesión de STK-001 y su condición, y ningún riesgo se ha cerrado por decisión del equipo | **Cumplido**, con la corrección de recuento de este turno | Ocho bandas recalculadas una a una son el producto P × I; las cuatro aceptaciones Significant citan la concesión de STK-001 y su condición; R006 y R007 se retiraron por el artefacto que eliminó su causa, no por decisión. **`Risk List#F1` corregido en este turno**: cinco Significant, no cuatro |
| E11 | Ningún ítem de este plan declara un tamaño en una unidad que este sistema no mide, y ningún pronóstico de gasto se presenta como tope ni como fecha proyectada | **Cumplido** | Ningún ítem del plan fino de It-1 llevó tamaño; el «1 day» de los diagramas está declarado como unidad de trazado del motor y no como duración. Ningún pronóstico se presentó como tope y ninguno como fecha |
| E12 | Ninguna etapa, rol ni criterio de salida de esta iteración adelanta trabajo de una fase posterior: no hay implementación de UC-002 a UC-008 ni de UC-010, ni medición de NFR-001, ni verificación de AC-002 ni AC-004 con usuarios | **No cumplido** | `Implementation Model#F9` — Minor de la lente de código: UC-010 se implementó cuando el plan lo sitúa en Construction It-1. Es la única violación de frontera de fase; NFR-001 no se midió y AC-002 y AC-004 no se verificaron |
| E13 | El resultado de la iteración se somete a revisión por las cuatro lentes y su veredicto consta como del ReviewCoordinator; la sanción de LCA **no** se solicita en esta iteración | **Cumplido** | Cuatro lentes ejecutaron y registraron hallazgos con su clave; el veredicto consta como «LCA: se requiere iteración», emitido por el ReviewCoordinator. **La sanción de LCA no se solicitó** |

```plantuml
@startuml
title Resultado de los trece criterios de salida que el Iteration Plan de Elaboracion iteracion 1 declaro
hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "CUMPLIDOS - 5" {
  class "E4 R006 y R007 retirados con la cita del artefacto" as E4
  class "E5 diez casos de uso contra doce FR, sin alcance anadido" as E5
  class "E6 dos formas de auditoria y el instante sin ambiguedad" as E6
  class "E7 cinco rutas auditadas, ninguna celda que las cuente mal" as E7
  class "E10 bandas del producto, aceptaciones con la concesion" as E10
  class "E11 ningun tamano, ningun pronostico como tope" as E11
  class "E13 cuatro lentes, veredicto del RC, LCA no solicitado" as E13
}

package "NO CUMPLIDOS - 6" {
  class "E1 la arquitectura no se ejecuta" as N1 {
    causa : rama de integracion sin CI, arbol de main
  }
  class "E2 el arnes no esta en pie" as N2 {
    causa : tres piezas ausentes; CR 3
  }
  class "E3 ningun Significant ejercido" as N3 {
    causa : el arnes que debia ejercerlos no existe
  }
  class "E8 el informe de prueba relata su edicion" as N4 {
    causa : una de tres frases sigue en el documento
  }
  class "E9 la primera etiqueta no se ha escrito" as N5 {
    causa : depende de la integracion
  }
  class "E12 UC-010 adelantado sobre el plan" as N6 {
    causa : Implementation Model F9
  }
}

class "Por que los seis no cumplidos son el mismo hecho" as H {
  lectura : E1, E2, E3 y E9 son la misma cadena - sin arnes no hay ejecucion,
            sin ejecucion no hay incremento, sin incremento no hay linea base
  lectura_2 : E8 y E12 son defectos contenidos, con dueno y remedio escritos
  limite : ninguno se cumple por declararlo; se cumplen en It-2
}

N1 --> H
N2 --> H
N3 --> H
N5 --> H
N4 --> H
N6 --> H

note bottom of H
  Cinco de los seis no cumplidos dependen del item 13 del plan:
  el arnes. Reparar ese item no repara el resto, pero sin el
  ninguno de los cinco se puede siquiera evaluar.
end note
@enduml
```

### Las dos monedas medidas, nunca sumadas

```plantuml
@startuml
title Elaboracion iteracion 1 - los dos relojes medidos y la varianza frente al pronostico, nunca sumados
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "RELOJ 1 - trabajo de agente" {
  class "Gasto de tokens\n96 735 222 medidos" as T1 {
    pronostico : 33 M, anclado en la fase cerrada
    varianza : 2,9x el pronostico y 7,0x el registro de 13,7 M
    decision : anclar It-2 en el actual de It-1, no en Inception
    prohibido : convertirlo en tope - CON-009
  }
  class "Tiempo de agente\n2:23:15.18 medidos" as T2 {
    lectura : cinco veces y media el registro de 26 min de Inception
    decision : la restriccion es la superficie releida, no el codigo emitido
  }
  class "Superficie de artefacto\n13 artefactos, 1 016 729 caracteres" as T3 {
    crecimiento : 2,2x los 455 723 con que cerro Inception
    dominante : Design Model 206 726 y Review Record 184 523
    decision : cerrar hallazgos antes de abrir superficie nueva
  }
}

package "RELOJ 2 - cola humana, espera y no trabajo" {
  class "Espera del stakeholder\n12:06:51.79 medidas" as H1 {
    lectura : ocho veces la cola de 1,5 h de Inception
    decision : dimensionar la puerta que el proyecto no controla
    no_incluye : el gate de aprobacion de fin de iteracion, no medido
  }
  class "Interacciones del stakeholder\n30" as H2 {
    decision : cada decision pedida es una cola y una exposicion a R003
  }
}

package "LO QUE NO SE REPORTA, Y POR QUE" {
  class "Velocidad por iteracion\nninguna" as N1 {
    razon : el sistema registra fases cerradas, no velocidades
  }
  class "Tasa de exito de prueba\nninguna" as N2 {
    razon : cero ejecuciones de producto - una tasa sobre cero es una ausencia
  }
  class "Persona-semana, persona-dia, puntos\nninguna" as N3 {
    razon : unidad que este sistema no produce
  }
}

T1 -[hidden]- T2
T2 -[hidden]- T3
H1 -[hidden]- H2

note bottom of H1
  2:23:15.18 es trabajo y 12:06:51.79 es espera. Su suma no
  describe ni el coste ni la duracion, y no se calcula.
end note

note bottom of T3
  El coste de este sistema escala con la superficie viva por las
  veces que se relee. Esa es la lectura que gobierna It-2: cerrar
  hallazgos antes de abrir superficie nueva.
end note
@enduml
```

| Medida | Valor medido | Reloj | Qué decisión habilita |
|---|---|---|---|
| Gasto de tokens | 96 735 222 | trabajo de agente | Corregir el pronóstico de It-2 al alza sobre el hecho. **No es un tope**: CON-009 prohíbe al equipo fijarlo, y el desvío no autoriza recortar ni aplazar alcance |
| Tiempo de agente | 2:23:15.1845842 | trabajo de agente | Comparar el reloj de la cadena de artefactos con el de la cola humana, sin sumarlos |
| Espera del stakeholder | 12:06:51.7854525 | cola humana | Dimensionar la única puerta que el proyecto no controla. Excluye el gate de aprobación de fin de iteración, que no está medido |
| Artefactos persistidos | 13 · 1 016 729 caracteres | superficie | Medir la superficie viva que cada fase relee: es el coste dominante de este sistema. El Design Model y el Review Record son el 38 % de esa superficie |
| Invocaciones de agente | 30 | trabajo de agente | Distinguir el trabajo del número de llamadas; no es una medida de esfuerzo |
| Interacciones del stakeholder | 30 | cola humana | Contar cuántas decisiones se le piden por iteración; cada una es una cola y una exposición a R003 |

**Lo que se lee de las dos cifras juntas.** En esta iteración la cola humana fue 12:06:51 y el trabajo de agente 2:23:15: la espera pesó cinco veces más que el trabajo, y la causa es que el gate de la iteración se cruzó sin sanción. La consecuencia para la planificación **no** es añadir agentes ni paralelismo —eso multiplica el gasto sin acortar la espera, y la superficie de revisión ya es el coste dominante—: es llegar a la puerta con el ledger cerrado, Major y Minor, que es lo que el stakeholder ordenó.

**Lo que no se reporta, y por qué.** No se reporta velocidad por iteración —el sistema registra fases cerradas y ninguna ha cerrado en esta fase—, ni tasa de éxito de prueba —cero ejecuciones de producto, y una tasa sobre cero ejecuciones es una ausencia, no un cero—, ni ningún tamaño en persona-semana, persona-día o puntos: esa unidad no la produce este sistema.

## Test Results

**Nada del producto se ha ejecutado en esta iteración, y la causa está declarada.** La prueba de arquitectura se declara **bloqueada** conforme a la contingencia que el Risk List fija para R009, y **no se sustituyó por una lectura del código**.

| Hecho del entorno | Cómo se comprobó | Consecuencia para la prueba |
|---|---|---|
| La rama de integración `iteration/E1` no registra ninguna ejecución de CI | Consulta del estado de la CI del proyecto sobre esa rama | El árbol integrado no se ha construido ni probado una sola vez. No hay resultado sobre el que emitir veredicto |
| El árbol integrado es el de `main` | El registro de issues del SCM nombra el hecho que detiene el merge en `Issue #2` | Nada del prototipo arquitectónico está en la rama sobre la que se emitiría el veredicto |
| Un build en verde sobre `main` no es evidencia de ejecución de prueba | Lectura de `.github/workflows/ci.yml`: el trabajo de pruebas busca proyectos bajo `tests/` y, al no encontrarlos, termina con éxito sin ejecutar prueba alguna | Un verde sobre `main` no dice nada de los escenarios de esta misión, y no se cita como resultado de prueba |

| Qué | Estado | Lectura correcta |
|---|---|---|
| Escenarios de AC-001, AC-003 y AC-005 contra los sustitutos | **No ejecutados** | Estaban escritos y el arnés no los podía correr. Tres de los cinco criterios de aceptación siguen sin verificar, y su repetición en el PR sigue en pie |
| Los cuatro escenarios de riesgo de R001, R004 y R005 | **No ejecutados** | Ninguno de los tres riesgos se convirtió en hecho conocido. Ejercer no es retirar, y aquí no se hizo ninguna de las dos cosas |
| NFR-001 — 3 s de carga y 1 s de fichaje | **No medido** | Ningún umbral declarado se declara cumplido; la medición es criterio de salida de IOC |
| NFR-002 | **No medido en su mitad del portal** | La ventana L–V 7:00–19:00 es del parque y de Infraestructura (CON-016) |
| Registro de defectos del SCM | Cinco Change Request abiertas | Un registro de defectos de prueba vacío sobre cero ejecuciones mide la ausencia de pruebas, no la ausencia de defectos |
| Test Case | 57 casos con su `Traces From` poblado | Es la aportación sostenida de la disciplina de prueba: el catálogo existe y está listo para correr en It-2. Queda `Test Case#F1`, la arista `Tests` de AC-001 |

**Lo que el Test Evaluation Summary hace bien y conviene que no se pierda en su corrección.** Su veredicto es «Misión no cumplida» y lo funda en hechos comprobados del entorno, no heredados. Declara que «una tasa calculada sobre cero ejecuciones no es un cero: es una ausencia» y se niega a reportar ninguna. Enumera las cuatro piezas del arnés que faltan con su dueño y el escenario que desbloquea cada una. Un informe que hubiera compensado la ausencia con una cifra habría sido el defecto; éste no lo hace.

## External Changes

| Qué cambió | Quién lo decidió | Efecto sobre el plan |
|---|---|---|
| El veredicto de hito es **«LCA: se requiere iteración»**, con 0 Critical, 9 Major y 10 Minor abiertos | ReviewCoordinator | La fase abre Elaboration It-2 con el ledger completo como trabajo obligatorio. El hito no se alcanza y este documento no lo declara |
| El stakeholder **no sancionó** el avance y ordenó corregir todo antes de volver a pedir el paso a otra fase | Stakeholder (STK-001), preguntado por el Management Reviewer | **Los diez Minor se tratan como trabajo de It-2 y no como cola diferible.** La sanción no se pide hasta que el ledger esté cerrado. La orden no recorta ni aplaza alcance declarado |
| El stakeholder aceptó el Iteration Plan de la iteración —su alcance, su secuencia de 21 ítems y sus compromisos de recursos, 22 roles de agente en Elaboración sin recurso humano del equipo más allá del gate CON-015— | Stakeholder (STK-001) | El plan de It-1 queda aceptado en su alcance. Su pronóstico de gasto no queda validado por esa aceptación: el hecho lo desmintió y este documento lo registra |
| La accesibilidad queda acotada a las cuatro propiedades que el diseño ya declara, en `SS-U-15`, **sin nivel de conformidad formal** | Stakeholder (STK-001), preguntado por el User Interface Designer | La verificación de la capa visual se hace contra esas cuatro propiedades y contra ninguna otra. No se abre un hallazgo por un criterio de un estándar que ningún stakeholder declaró |
| Cinco Change Request quedan abiertas en el ledger, con severidad declarada por quien abre y prioridad asignada por el CCM | Change Control Manager | Cada una es trabajo de un rol nombrado en su fila. CR #4 lleva `severity:blocker` y está aparcada sin aprobar con `needs-architect-review` y `assigned:software-architect`: el dictamen es previo a la aprobación |
| R009 se describe sobre su disparo observado: la evitación no se produjo y la contingencia se aplicó | Project Manager, sobre el hecho del entorno | La ficha de R009 deja de estar en futuro. Su magnitud no se recalcula y sigue en exposición 9, Significant |

**Lo que no ha cambiado.** El alcance declarado no se movió: cero líneas en cinco iteraciones. FR-011 y FR-012 están confirmados por el stakeholder y no llevan marca de derivación. No hay presupuesto de tokens declarado y CON-009 prohíbe al equipo fijar uno. La validación contra los sistemas reales (CON-015) sigue siendo de Infraestructura con RRHH y no se planifica como trabajo del equipo; su cola se acota en R003 con techo de 14 días, sin estimación y sin fecha proyectada.

**Ninguna marca abierta desde este rol.** La pregunta sobre qué ve el empleado la mañana siguiente a un fichaje sin salida sigue fuera de este ciclo por decisión del stakeholder: no se decide, no condiciona ningún caso de uso y no se eleva a Change Request. Ningún `[SCOPE_QUESTION]`, ningún `[DERIVED]` y ningún `[ASSUMPTION]` sobre alcance, presupuesto, seguridad, frontera de integración o residencia de datos queda pendiente en los artefactos de este rol.

## Rework Required

**Diecinueve claves abiertas y cinco Change Request: veinticuatro piezas de trabajo, cada una con su dueño.** La orden del stakeholder es corregirlas todas antes de volver a pedir el paso a otra fase, así que las diecinueve —Major y Minor— son alcance obligatorio de Elaboration It-2.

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
    ajuste : registrar CON-006 e CON-012 hacia INT-011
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
  class "Implementation Model F6 a F8 - Minor" as I4 {
    ajuste : reloj inyectable, conversion fuera de la vista, almacen sin singleton
  }
}

package "Integrator" {
  class "Implementation Model F1 - Major" as IN1 {
    ajuste : integrar el incremento y hacer que la rama registre CI
  }
}

package "Test" {
  class "Test Evaluation Summary F2 - Minor" as TM1 {
    ajuste : retirar la frase que relata la correccion anterior
  }
  class "Test Case F1 - Minor" as TD1 {
    ajuste : registrar la arista Tests de AC-001
  }
}

package "Project Manager - este rol, corregido en este turno" {
  class "Iteration Plan F3 - Major" as P1 {
    ajuste : una sola lista de seis criterios de LCA, con dueno y evidencia
    estado : aplicado
  }
  class "Iteration Plan F4 - Minor" as P2 {
    ajuste : el ancla es un registro de fase, no la suma de dos
    estado : aplicado
  }
  class "Risk List F1 y F3 - Minor" as P3 {
    ajuste : recuento por banda contra la escala, y R009 sobre el disparo observado
    estado : aplicado
  }
}

package "Ajeno a este rol" {
  class "Software Architecture Document F6 - Minor" as A2 {
    ajuste : las dos tablas de riesgo enumeran R009 y R010
    dueno : Software Architect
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

note bottom of P1
  La correccion de un hallazgo propio no se difiere a la
  iteracion siguiente: el plan es el artefacto de este rol.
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
| `Iteration Plan#F3` | Major | Iteration Plan | Project Manager | Dos listas de criterios de LCA, cinco en el plan y seis en el SAD, sin dueño ni evidencia los dos huérfanos | **Corregido en este turno** |
| `Risk List#F1` | Minor | Risk List | Project Manager | El recuento por banda decía cuatro Significant donde la tabla da cinco | **Corregido en este turno** |
| `Risk List#F3` | Minor | Risk List | Project Manager | R009 descrito en futuro con su disparo ya cumplido | **Corregido en este turno** |
| `Iteration Plan#F4` | Minor | Iteration Plan | Project Manager | El ancla de gasto sumaba dos registros de la misma fase | **Corregido en este turno** |
| `Software Architecture Document#F6` | Minor | Software Architecture Document | Software Architect | Sus dos tablas de riesgo enumeran ocho riesgos y el registro declara diez: faltan R009 y R010 | It-2 |
| `Test Evaluation Summary#F2` | Minor | Test Evaluation Summary | Test Manager | Persiste una frase que relata la corrección anterior del propio documento | Ítem 10 |
| `Test Case#F1` | Minor | Test Case | Test Designer | AC-001 no tiene ninguna arista `Tests` y los otros cuatro criterios sí | It-2 |
| `Implementation Model#F6` a `#F9` | Minor | Implementation Model | Implementer | Reloj ambiente en una clase de dominio estática; la vista convierte instantes; almacén singleton compartido; UC-010 adelantado sobre el plan | Ítem 3 |

**Las cinco Change Request son trabajo admitido que espera a su dueño.** #3 —la CI en verde sin ejecutar pruebas— la ejecuta el Integrator; #5, #6 y #7 —el reintento sin punto de costura, la acotación por dueño solo en la capa visual y la categoría sin comprobar existencia en AD— las ejecuta el Implementer; #4 —la identidad resuelta desde una cabecera— espera el dictamen del Software Architect antes de que nadie implemente, porque un rol que lea esa fila y empiece a implementar estaría re-deciendo arquitectura.

**Ninguna de las diecinueve claves ni de las cinco CR toca una línea de alcance declarado, presupuesto, seguridad como decisión de política, frontera de integración ni residencia de datos.** Es la condición que la concesión de riesgos de STK-001 pone al tratamiento: nunca recortar ni aplazar alcance declarado. Y es la razón por la que el rework entra como trabajo planificado de la fase y no como petición de cambio de alcance.

**Lo que este documento no hace.** No declara el hito: el veredicto es del ReviewCoordinator y es «LCA: se requiere iteración». No cierra la fase: el stakeholder no la ha sancionado. No declara verificado ningún criterio de aceptación: ninguno se ejecutó. No compensa la ausencia de prueba con una cifra. Y no propone más agentes ni más paralelismo como remedio: el remedio es Elaboration It-2 con el ledger cerrado, y si no basta, otra iteración.
