## Document Control
- **Phase:** Elaboración
- **Status:** Registro vivo — doce riesgos identificados: diez vigentes (seis de magnitud Significant y cuatro Moderate) y dos retirados con la cita del artefacto que eliminó su causa; R009 se describe sobre el disparo que la iteración observó; escala de magnitud tomada de la línea base IARI y reproducida para poder auditarla; el hito LCA no se declara alcanzado
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito
- **Aceptación de riesgos:** concedida por adelantado por STK-001 y citada en «Risk Mitigation and Contingency»; cubre los riesgos Significant que el equipo acepta y **no** cubre los que el equipo evita

## Risk Classification
La escala es la de **magnitud de riesgo de la línea base IARI** — la tabla de probabilidad 1–5, impacto 1–5 y banda por exposición que el proceso define, y no una escala propia de este documento. Este documento no define ninguna escala: la reproduce para que la clasificación se pueda auditar sin abrir otra fuente, y la magnitud de un riesgo **es** la banda en la que cae su exposición (probabilidad × impacto); no se elige.

| Probabilidad | Nivel | Significa |
|---|---|---|
| 1 | Muy baja | 10 % o menos |
| 2 | Baja | 11 % – 30 % |
| 3 | Media | 31 % – 50 % |
| 4 | Alta | 51 % – 70 % |
| 5 | Muy alta | más del 70 % |

| Impacto | Nivel | Significa |
|---|---|---|
| 1 | Muy bajo | Ninguna desviación del plan que merezca registrarse |
| 2 | Bajo | Trabajo extra dentro de la iteración en curso; sus objetivos se cumplen igual |
| 3 | Medio | Un objetivo de iteración pasa a una iteración posterior que la fase ya planifica |
| 4 | Alto | El hito se retrasa: la fase necesita una iteración que no tenía planificada |
| 5 | Muy alto | El éxito está en peligro: un requisito o una restricción declarados ya no pueden cumplirse como se declararon |

| Magnitud | Exposición | La acepta el stakeholder |
|---|---|---|
| High | 15 – 25 | sí |
| Significant | 9 – 12 | sí |
| Moderate | 5 – 8 | no |
| Minor | 3 – 4 | no |
| Low | 1 – 2 | no |

**Por qué R003, R004 y R011 llevan Impacto 4 y no otro.** El Impacto 4 describe la fase que necesita una iteración que no tenía planificada, y no un requisito que deja de cumplirse: lo que se pierde es calendario de fase, no contenido del producto. Es la banda que se aplica cuando lo que se retrasa es el hito y el alcance declarado permanece intacto. **R012 lleva Impacto 4 por el mismo motivo**: re-abrir en una ronda más una clave que ya estaba cerrada retrasa el hito, no rompe un requisito. Ningún riesgo de este registro lleva Impacto 5, porque ninguno pone en peligro un requisito o una restricción declarados, y esa ausencia es una afirmación sobre el contenido del alcance.

**Esta sección no reproduce el número de iteraciones de ninguna fase.** La justificación de la escala describe la banda por lo que mide —calendario de fase frente al contenido del producto— y remite el total de iteraciones a su dueño, el roadmap del Iteration Plan, donde vive y donde cambia. Un total citado aquí envejecería cada vez que el plan ajuste su roadmap, y quien abriera esta sección para auditar la escala recibiría una cifra que el plan ya no sostiene.

### Matriz de exposición

| Probabilidad \ Impacto | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| **5** Muy alta | — | — | — | — | — |
| **4** Alta | — | R010 | — | — | — |
| **3** Media | — | R002, R008 | R001, R005, R009 | R003, R004, R011 | — |
| **2** Baja | — | — | R006, R007 (retirados) | R012 | — |
| **1** Muy baja | — | — | — | — | — |

De los diez riesgos vigentes, **seis son Significant** —R001 exposición 9, R003 12, R004 12, R005 9, R009 9 y R011 12— y **cuatro son Moderate** —R002 6, R008 6, R010 8 y R012 8—; ninguno High y ninguno por debajo de Moderate. **Dos riesgos se han retirado** en esta fase con la sección que eliminó su causa. Las doce posiciones de la tabla se cuentan una a una contra las filas del registro y ninguna queda sin ubicar.

Cinco de los seis Significant llevan la aceptación del stakeholder, que consta en «Risk Mitigation and Contingency»; **R009 y R011 no la llevan**, porque el equipo los evita y un riesgo que se evita no se acepta. Que su banda sea Significant y que no haya aceptación son dos hechos compatibles: la magnitud mide exposición, no estrategia.

**R009 es el único del registro cuyo disparo la iteración observó y cuya exposición sigue viva.** El arnés de prueba no estaba en pie en Elaboration It-1: la rama de integración no registró ninguna ejecución de CI, no había proyecto bajo `tests/`, y el emisor OIDC de prueba y el directorio de prueba no existían en el árbol integrado. Su ficha se redacta sobre ese hecho y no sobre la previsión: la evitación no se produjo y la contingencia se aplicó. **La banda no se recalcula, y la razón es que describe lo que el riesgo sigue costando**: mientras el arnés no esté en pie en la iteración que corre, el incremento de la fase vuelve a no ser verificable, y eso es lo que probabilidad 3 × impacto 3 miden. Lo que cambia es el tiempo verbal de la ficha, no la exposición.

**Qué decide cada banda, y por qué el recuento importa.** La magnitud decide dos cosas a la vez: si la aceptación la concede el stakeholder y cuánta exposición queda viva al cerrar la fase. Un recuento que no coincida con la tabla esconde una de las dos, así que se cuenta sobre la tabla y contra la escala reproducida, no de memoria.

### Qué retira un riesgo, y qué no

Un riesgo se retira **sólo** cuando un artefacto elimina su causa y ese artefacto se cita: el fichero, el resultado de la prueba o la sección que la eliminó. Ejercer un riesgo no lo retira — confrontarlo con un escenario lo convierte en un hecho conocido, que es distinto de que su causa deje de existir. Retirar tampoco es aceptar: un riesgo retirado sale de la exposición, uno aceptado sigue en ella con mitigación y contingencia. **Y un riesgo cuyo disparo ya se observó no se describe en futuro:** su ficha vale por lo que ocurrió, no por lo que se previó, y su contingencia se anota como aplicada.

En esta fase el diseño eliminó la causa de **R006** y de **R007**, y el retiro cita la sección del Software Architecture Document que lo hace —su guía «Escritura, transacción y auditoría», regla 2, y su guía «Instantes y zonas horarias», reglas 1 a 3— más las dos clases de auditoría que el Design Model declara. R009, en cambio, se mantiene vigente y se redacta sobre su disparo observado. Los siete riesgos restantes siguen vigentes: ninguno tiene un artefacto que haya eliminado su causa, y el registro no declara retirado lo que sólo se ha nombrado.

```plantuml
@startuml
title Risk List - clasificacion: la magnitud es la banda del producto probabilidad x impacto, y tres estrategias posibles
hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

class "Riesgo\nRNNN" as RISK {
  + id : RNNN
  + enunciado
  + origen : declarado o equipo
  + probabilidad : 1 a 5
  + impacto : 1 a 5
  + exposicion : probabilidad x impacto
  + magnitud : banda de la exposicion
  + estado : vigente, disparado o retirado
  + propietario : rol
}

class "Magnitud" as MAG {
  + Low : 1 a 2
  + Minor : 3 a 4
  + Moderate : 5 a 8
  + Significant : 9 a 12
  + High : 15 a 25
}

class "Evitar" as AVOID {
  + nombra la etapa, el rol
  + y lo que ese rol produce alli
  + retira la causa: no basta registrarla
}

class "Transferir" as TRANSFER {
  + nombra quien soporta el riesgo
  + en lugar del proyecto
}

class "Aceptar" as ACCEPT {
  + exige mitigacion
  + exige contingencia
  + exige senal de disparo
  + Significant o High solo la concede
  + el stakeholder, en sus palabras
}

class "Retiro de un riesgo" as RET {
  + cita el fichero, el resultado de prueba
  + o la seccion que elimino la causa
  + sin esa cita el riesgo sigue vigente
  + retirar no es aceptar
}

class "Disparo observado de R009" as OBS {
  + la evitacion no se produjo
  + la contingencia se aplico
  + la ficha se reescribe sobre el hecho
  + la banda ya calculada se mantiene
}

class "Puerta humana CON-015\nvalidacion con los sistemas reales" as GATE {
  + techo de cola : 14 dias
  + estimacion : ninguna
  + medicion : real, reportada aparte
  + si retrasa un hito : otra iteracion
}

RISK --> MAG : se clasifica como
RISK --> AVOID : si la causa esta en el equipo
RISK --> TRANSFER : si otro puede soportarla
RISK --> ACCEPT : si no se evita ni se transfiere
RISK --> RET : si un artefacto elimino la causa
AVOID ..> RET : evitar ejecutado puede retirar
AVOID ..> OBS : si el disparo se cumple antes
ACCEPT ..> RISK : Significant o High exigen la concesion del stakeholder
GATE ..> RISK : se acota aqui, nunca en el plan

note right of MAG
  La banda sale del producto probabilidad x impacto
  segun la escala de magnitud de la linea base IARI,
  reproducida en este documento para que se pueda
  auditar. Ninguna magnitud se elige.
end note

note bottom of OBS
  R009 es el caso: su evitacion nombraba la etapa del
  Integrator en esta iteracion y esa etapa no levanto el
  arnes. La ficha se reescribe sobre el hecho, y ninguna
  magnitud se mueve: 3 x 3 = 9 sigue describiendolo.
end note

note bottom of RET
  El diseno elimino la causa de R006 y de R007: dos formas
  de auditoria distintas y el instante sin ambiguedad. El
  retiro cita la seccion del SAD y la clase del Design Model.
end note
@enduml
```

## Risk Register
| ID | Riesgo | Origen | P | I | Exposición | Magnitud | Estrategia | Propietario |
|---|---|---|---|---|---|---|---|---|
| R001 | Los atributos LDAP que lee el directorio pueden no estar rellenos de forma consistente en las 3 oficinas (puesto, extensión). Si no se prueba pronto, el directorio muestra huecos | Declarado | 3 | 3 | 9 | **Significant** | Aceptar | Software Architect |
| R002 | Algunos empleados pueden seguir usando Excel por costumbre si el cambio no se comunica bien | Declarado | 3 | 2 | 6 | Moderate | Aceptar | Test Manager |
| R003 | La validación humana contra el Keycloak y el AD reales (CON-015) es de Infraestructura con RRHH: su cola de espera no la controla el equipo y puede llegar después de que Elaboration necesite su respuesta | Equipo | 3 | 4 | 12 | **Significant** | Aceptar | Project Manager |
| R004 | Los sustitutos contra los que se construye y se prueba (CON-014) pueden divergir de los sistemas reales —nombre de los atributos LDAP, forma de los claims del token— y el portal funcionar contra el sustituto y no contra el real | Equipo | 3 | 4 | 12 | **Significant** | Aceptar | Software Architect |
| R005 | La marca de tiempo del fichaje la sella el navegador (CON-021): un reloj de puesto desincronizado, o un cliente manipulado, escribe en el rastro una hora que no es la del clic | Equipo | 3 | 3 | 9 | **Significant** | Aceptar | Designer |
| R006 | NFR-003 exige dos juegos de campos distintos —solo la corrección de fichaje guarda valor anterior y motivo— y un molde único de auditoría los iguala, con lo que el rastro pierde el valor anterior o lo añade donde no toca | Equipo | 2 | 3 | 6 | Moderate | Evitar — **causa eliminada en Elaboration It-1** | Designer |
| R007 | La hora local de Europe/Madrid tiene una hora repetida en octubre: una marca escrita en esa hora puede quedar ambigua o duplicada en el CSV del informe mensual (FR-002) | Equipo | 2 | 3 | 6 | Moderate | Evitar — **causa eliminada en Elaboration It-1** | Designer |
| R008 | `docs/inputs/employee-portal-design.html` tiene autoridad sobre la capa visual (CON-019) y puede traer controles que ningún FR declara; implementados sin más, entran como alcance que el stakeholder nunca declaró | Equipo | 3 | 2 | 6 | Moderate | Evitar | System Analyst |
| R009 | El arnés de prueba de la fase no está en pie: la CI del proyecto compila un árbol sin proyecto de prueba, y el emisor OIDC de prueba y el directorio de prueba con huecos no existen. Sin ellos la prueba de arquitectura no se ejecuta y el incremento de Elaboration no se puede verificar | Equipo | 3 | 3 | 9 | **Significant** | Evitar — **disparo observado en Elaboration It-1** | Integrator |
| R010 | El Design Model es la superficie que más roles releen enteras —47 clases de diseño, 11 interfaces y 5 clases de entidad persistidas— y el defecto de esta organización es de lectura cruzada: una corrección en una clase de entidad se propaga a la traza, a la prueba y al código sin que su dueño lo declare | Equipo | 4 | 2 | 8 | Moderate | Evitar | Designer |
| R011 | El plan fino de la iteración no cubre cada clave abierta del ledger con un ítem de trabajo: una clave sin ítem es una clave que no se cierra, y el criterio E1 del propio plan afirma que el ledger entero queda cerrado. La orden vigente del stakeholder es corregirlas todas antes de volver a pedir el paso de fase, de modo que una clave huérfana de plan hace que la solicitud se presente sobre un ledger incompleto | Equipo — **disparo observado al abrir Elaboration It-2** | 3 | 4 | 12 | **Significant** | Evitar | Project Manager |
| R012 | Las dos claves Major de traza de esta iteración —`Use-Case Model#F2` y `Design Model#F1`— se cierran con una condición que es una consulta al grafo y no una lectura del documento. El riesgo es que su dueño satisfaga la fila de la tabla de traza y no registre la arista, de modo que el defecto re-aparezca en la revisión siguiente con el mismo `findingKey` y la fase consuma una ronda más | Equipo | 2 | 4 | 8 | Moderate | Evitar | System Analyst |

**Riesgos no levantados, y por qué.** No se registra ningún riesgo cuyo mecanismo exija una organización de desarrollo —dotación de personas, disponibilidad de perfiles, moral del equipo, fricción entre personas—: aquí ejecutan agentes y el único humano es el stakeholder, así que ese actor no existe. Tampoco se registran la disponibilidad, la configuración ni la propiedad de Keycloak y de AD (CON-016): son de Infraestructura. R003 no contradice esa exclusión porque no habla de su disponibilidad sino del **reloj de cola de un gate humano**, que es una cantidad que este proyecto mide y no controla.

**Los dos riesgos que esta fase retira, y la cita que lo sostiene.** R006 y R007 dejan de estar en la exposición porque el diseño eliminó su causa, y el retiro cita la sección que lo hace:

| Riesgo | Qué eliminó su causa | Dónde consta |
|---|---|---|
| R006 | Dos formas de auditoría distintas y ninguna con campos opcionales: `RegistroDeCorreccionDeFichaje` lleva autor, instante del acto, valor anterior y motivo; `RegistroDeAccion` lleva autor e instante y **no tiene** columna de valor anterior ni de motivo. El tipo lo elige la acción, no quien programa | Software Architecture Document, «Guías de diseño — Escritura, transacción y auditoría», regla 2; Design Model, las dos clases de auditoría de `Portal.Audit`; `ADR-004` |
| R007 | El instante se persiste como `timestamptz` y se transporta como tipo de instante, y la conversión a Europe/Madrid ocurre en exactamente dos sitios —al renderizar y al escribir el CSV—, de modo que las dos marcas de la hora repetida de octubre son distinguibles | Software Architecture Document, «Guías de diseño — Instantes y zonas horarias», reglas 1 a 3; Design Model, la representación del instante en las clases de `Portal.Clockings` |

**R009 se mantiene vigente y su ficha se escribe sobre el disparo observado.** La señal que el propio registro define se cumplió en Elaboration It-1: la CI compiló un árbol sin proyecto de prueba y ni el emisor OIDC de prueba ni el directorio de prueba respondían porque no existían. La evitación nombrada —la etapa Integrator — Architecture Build de aquella iteración— no se produjo: el incremento no llegó a la rama de integración, de modo que el arnés no tuvo árbol que probar. La contingencia sí se aplicó, y bien: la prueba se declaró **bloqueada** y se escaló en el mismo turno, sin sustituirla por una lectura del código. Que la contingencia se aplicara bien no convierte el riesgo en contenido: significa que el registro lo debe decir en este estado y no en el previsto. **Su exposición se mantiene en 9 porque describe lo que el riesgo sigue costando en la iteración que corre** —sin arnés, el incremento de la fase no es verificable— y no el suceso ya ocurrido; lo que cambia es el tiempo verbal de la ficha, no la banda. El riesgo sigue bajo la responsabilidad del Integrator y su evitación para esta iteración es el ítem 2 del plan fino.

**R011 tiene el disparo cumplido al abrir esta iteración, y su evitación está aplicada en el plan.** Al cerrar Elaboration It-1 el ledger dejó diecinueve claves abiertas y el plan fino de It-2 declaró trece ítems; dos claves —`Software Architecture Document#F6` y `Test Case#F1`— quedaron con un guión en su columna de ítem, de modo que el criterio E1 del plan afirmaba el cierre del ledger entero mientras dos de sus claves no tenían dueño del plan que las ejecutara. La evitación es el ítem 14 del plan fino —el Software Architect recompone las dos tablas de riesgo del SAD contra este registro— y el ítem 15 —el Test Designer registra la arista `Tests` de AC-001—, y **no se acepta** porque el mecanismo es del equipo. Su magnitud es Significant porque una clave sin ítem no se cierra y la solicitud de sanción se presentaría sobre un ledger incompleto, que es exactamente lo que produjo el No-Go anterior; no la concede el stakeholder porque se evita.

**R012 nace de la forma de las dos claves Major de traza, no de una previsión.** `Use-Case Model#F2` se cierra cuando `model_query_traces(COMP-005, upstream)` y `model_query_traces(COMP-006, upstream)` devuelven sus nueve aristas sin marca, y `Design Model#F1` cuando `model_query_traces(INT-011, both)` devuelve lo que su fila declara. Las dos condiciones ya están escritas como consulta al grafo, y el riesgo es que el dueño de una fila de tabla se satisfaga con la fila. Se evita con el criterio de salida E9 del plan, que exige que ninguna arista de traza lleve marca de sospecha al cierre, y con la comprobación por consulta y no por lectura. No se acepta: el mecanismo —registrar la arista— está entero dentro del control del equipo.

**Por qué R009 a R012 son nuevos y no heredados.** Inception no podía levantar R009 ni R010: el arnés de prueba no era su incremento —el suyo era el baseline— y el Design Model no existía, de modo que su superficie no era todavía el coste dominante de la fase. R011 y R012 nacen de hechos de Elaboration: el primero, de un plan fino que declaró menos ítems que claves abiertas; el segundo, de que la condición de cierre de las dos claves Major de esta fase es una consulta al grafo y no una lectura. Los cuatro se numeran R009 en adelante **en el orden en que se levantan**, como la concesión de riesgo de STK-001 fija.

**Por qué R008, R009, R010, R011 y R012 se evitan y no se aceptan.** Su mecanismo está dentro del control del equipo: el arnés lo construye el equipo contra sustitutos que él mismo configura (CON-014), la disciplina de lectura cruzada y la cobertura del ledger por el plan son del equipo, y registrar una arista es trabajo de su dueño. Un riesgo que el equipo puede evitar no se acepta —aceptar es para lo que queda fuera de su control—, y por eso ninguno de los cinco pide la concesión de STK-001 ni aparece entre los Significant aceptados, aunque R009 y R011 tengan magnitud Significant.

## Risk Mitigation and Contingency
Concesión que cubre las aceptaciones, otorgada por STK-001 antes de esta iteración y no vuelta a preguntar (registro de aceptación de riesgos del ciclo):

> La aceptación de riesgos la concede aquí por adelantado Laura Gómez, la patrocinadora del proyecto, así que no se vuelve a preguntar. R001, R002 y todo riesgo que identifique el equipo cuyo mecanismo fijen estas restricciones o queda fuera del control del equipo — Infraestructura, RRHH, los stakeholders — y que no puede transferirse, quedan aceptados, siempre que el tratamiento nunca recorte ni aplace alcance declarado.

**Condición que acompaña a toda aceptación:** el tratamiento de un riesgo nunca recorta ni aplaza alcance declarado. Un tratamiento que exigiera recortar alcance no es una aceptación válida y se escala.

**Qué riesgos cubre esta concesión y qué riesgos no.** Cubre los riesgos que el equipo **acepta** porque su mecanismo lo fijan las restricciones declaradas o queda fuera de su control: R001, R002, R003, R004 y R005. **No cubre** R009, R011 ni R012, que el equipo **evita**: un riesgo que el equipo puede eliminar no se acepta, y la concesión no se invoca para él. Tampoco cubre R006 ni R007, que ya no están en la exposición porque su causa fue eliminada.

**Una ficha por riesgo, y ninguna duplicada.** Cada uno de los doce riesgos aparece una sola vez: los diez vigentes con su tratamiento en presente, y los dos retirados con la cita del artefacto que eliminó su causa y sin mitigación ni contingencia que mantener, porque no queda exposición.

### R001 — Huecos en los atributos de AD

- **Estrategia:** aceptar. El relleno de los atributos en AD lo hace la organización y el proyecto no escribe en AD (CON-013); no hay a quién transferirlo.
- **Mitigación:** el directorio de prueba se construye con puesto y extensión vacíos **desde la primera ejecución** (CON-014, SS-S-06), y UC-003 se ejerce en la prueba de arquitectura de esta fase, antes de construir la UI del directorio: el hueco aparece del lado del equipo antes de aparecer con datos reales. La guía «Consulta del directorio», reglas 2 y 3, del Software Architecture Document fija además que un atributo ausente llega ausente hasta la capa visual y que una AD que no responde produce un error explícito y no una lista vacía.
- **Contingencia:** si el directorio real devuelve más huecos de los que el sustituto representa, la respuesta es de UI y no de dato —mostrar el campo vacío sin inventar valor (SS-U-08)— y se verifica contra el resultado de la validación de CON-015. El alcance no cambia: el directorio sigue leyendo los mismos atributos.
- **Señal de disparo:** entradas del directorio con puesto o extensión vacíos en la prueba de arquitectura, o el informe de la validación de CON-015.
- **Aceptación:** concedida por STK-001 en la concesión citada arriba.

### R002 — Adopción del fichaje digital

- **Estrategia:** aceptar. El hábito de los 200 empleados (STK-004) está fuera del control del equipo y no se transfiere.
- **Mitigación:** AC-004 exige que el 80 % complete un fichaje sin formación previa, así que cada iteración incluye un escenario de primer uso sin instrucción previa (SS-U-03). Es cómo R002 se detecta del lado del portal: si el escenario necesita explicación, el problema está en la pantalla y no en la comunicación.
- **Contingencia:** si el escenario de primer uso falla, se corrige la pantalla de fichaje contra el diseño a medida (CON-019) en la iteración siguiente; el material de formación no está en el alcance y no se propone.
- **Señal de disparo:** el escenario de primer uso sin instrucción no se completa.
- **Aceptación:** concedida por STK-001 en la concesión citada arriba. La comunicación del cambio a la plantilla es de STK-001 y no se planifica como trabajo del equipo.

### R003 — Cola del gate humano de validación

- **Estrategia:** aceptar. La validación la hacen personas de Infraestructura con RRHH antes del cierre de Elaboration (CON-015); no es trabajo del equipo y no se transfiere.
- **Acotación:** este riesgo es el único sitio donde el gate se acota. Techo de **14 días de tiempo de cola**; **ninguna estimación** y **ninguna fecha proyectada**; el valor real se mide y se reporta aparte del tiempo de agente, y nunca se suma con él. Pasado el techo, el proceso se suspende: no se rellena el hueco con una suposición.
- **Mitigación:** ninguna que acorte la cola — no está del lado del equipo. Lo que sí hace el equipo es no esperarla parado: todo se construye y se prueba contra sustitutos (CON-014) y el gate no aparece en el Iteration Plan ni como etapa ni como recurso.
- **Contingencia:** si retrasa un hito, el remedio es **otra iteración**, nunca alcance recortado ni un hito declarado cerrado sin el gate. Se escala a STK-001 y STK-003 en el mismo turno en que el techo se agota.
- **Señal de disparo:** los 14 días de cola consumidos sin respuesta, o la respuesta llegando con hallazgos que obliguen a rehacer trabajo ya integrado.
- **Aceptación:** concedida por STK-001 en la concesión citada arriba; el registro de aceptación nombra expresamente este caso («si la validación humana contra el Keycloak y el AD reales retrasa un hito, el remedio es otra iteración»).

### R004 — Divergencia entre sustitutos y sistemas reales

- **Estrategia:** aceptar. El mecanismo lo fijan las restricciones declaradas —se trabaja contra sustitutos porque el equipo no opera los sistemas reales (CON-014, CON-013)— y no se transfiere a nadie.
- **Mitigación:** los valores de conexión y los nombres de atributo viven en configuración y nunca en código (SS-F-06), de modo que una diferencia de nombre de atributo o de forma del claim se resuelve como cambio de configuración en el despliegue, que es donde Infraestructura pone los valores reales. La vista de implementación del Software Architecture Document fija además un único módulo para cada frontera —`Portal.Directory` es el único que nombra un atributo de AD y `Portal.Identity` el único que lee un claim—, de modo que la divergencia tiene un solo sitio donde corregirse. El ítem 3 del plan fino de esta iteración corrige esa configuración: ningún nombre de atributo literal en código y arranque que falla ante configuración obligatoria ausente.
- **Contingencia:** el resultado de la validación de CON-015 se trata como entrada de una iteración, no como defecto de la anterior: se ajusta configuración y, si la forma del claim obliga a tocar código, entra como Change Request con su alcance declarado.
- **Señal de disparo:** cualquier diferencia entre el sustituto y el sistema real reportada por la validación de CON-015.
- **Aceptación:** concedida por STK-001 en la concesión citada arriba.

### R005 — Hora del fichaje sellada por el cliente

- **Estrategia:** aceptar. La marca de tiempo del fichaje es la hora en que el empleado pulsó el botón, enviada por el cliente, y no la de recepción en el servidor (CON-021). Es una regla de negocio declarada: cambiarla no es del equipo.
- **Mitigación:** el Tester ejerce un escenario de reloj de cliente desviado en la prueba de cada iteración, para que la magnitud del desvío sea un hecho conocido y no una sorpresa. La hora sellada se conserva a través del reintento (SS-R-05), que es la parte que el portal sí controla: la guía «Instantes y zonas horarias», regla 3, prohíbe que el servidor reescriba el instante recibido «para arreglarlo».
- **Contingencia:** una marca con hora incorrecta se corrige por la vía ya declarada —UC-009, con autor, marca de tiempo del acto, valor anterior y motivo (NFR-003)— y no por una regla nueva del portal.
- **Señal de disparo:** un desvío de reloj detectado en la prueba que haga que la marca confirmada al empleado difiera de la hora del clic más allá de lo que el reintento de 5 minutos (CON-022) puede explicar.
- **Aceptación:** concedida por STK-001 en la concesión citada arriba; el mecanismo lo fija CON-021.

### R007 — Hora local ambigua en el cambio de hora

- **Estrategia:** evitar. La representación del instante es una decisión de diseño y el equipo la controla entera.
- **Evitación:** en la etapa **Designer — Design Model** de Elaboration, la marca se guarda como instante sin ambigüedad y se **rinde** en hora local de Europe/Madrid al mostrarla y al escribir el CSV (SS-R-07, SS-A-04), de modo que las dos marcas de la hora repetida de octubre sean distinguibles. El Tester cubre la noche del cambio con una marca en la hora repetida.
- **Contingencia:** si el CSV sale ambiguo, el informe se corrige antes de entregarse a RRHH; un CSV que no se pueda leer sin ambigüedad no cumple FR-002.
- **Señal de disparo:** dos marcas del mismo empleado con la misma hora local en la noche del cambio de octubre.

### R008 — Controles del diseño a medida sin origen declarado

- **Estrategia:** evitar. La disciplina de trazabilidad es del equipo y su coste es nulo frente al de construir alcance que nadie declaró.
- **Evitación:** cada control de `docs/inputs/employee-portal-design.html` que ningún FR declare se registra **en el artefacto donde vive su elemento**, con su origen a la vista —como ya se hizo con el cuarto criterio de búsqueda del directorio— antes de llegar al código. Un control así no se considera alcance declarado: se implementa porque el diseño es obligatorio, y queda escrito para que nadie lo confunda con un requisito del stakeholder. La evitación está ejercida en esta iteración: el ítem 3 del plan fino implementa la capa visual conforme a CON-019 sobre las boundary classes ya declaradas, sin añadir control que no tenga origen.
- **Contingencia:** un control que el diseño traiga y que **añada** una capacidad —no un filtro sobre un dato que el portal ya posee— se escala como `[SCOPE_QUESTION]` al stakeholder y no se implementa por iniciativa del equipo.
- **Señal de disparo:** un control de la pantalla que no pueda citar ni un FR ni una restricción declarada.

### R006 — Un molde único de auditoría para dos juegos de campos · RETIRADO

**Retirado en Elaboration iteración 1.** Su causa era la ausencia de una decisión sobre la forma del rastro, y esa decisión está tomada y persistida. No queda mitigación ni contingencia que mantener porque no queda exposición.

| Qué eliminó la causa | Dónde consta, y quién lo produce |
|---|---|
| Dos tipos de auditoría y ninguno con campos opcionales: `RegistroDeCorreccionDeFichaje` lleva autor, instante del acto, valor anterior y motivo; `RegistroDeAccion` lleva autor e instante y no tiene columna de valor anterior ni de motivo. El tipo lo elige la acción, no quien programa | Software Architecture Document, «Guías de diseño — Escritura, transacción y auditoría», regla 2, y `ADR-004`; Design Model, las clases de auditoría de `Portal.Audit`, que el Designer produce |

El mecanismo que cerraba el riesgo antes de retirarlo —un caso de prueba separado por cada grupo de campos, para que añadir valor anterior donde no toca sea un fallo visible— **no se pierde con el retiro**: sigue siendo el alcance de prueba que el Iteration Plan fija para las cinco rutas auditadas de NFR-003 (UC-005, UC-006, UC-007, UC-009 y UC-010). Lo que desaparece es el riesgo, no la prueba.

### R007 — Hora local ambigua en el cambio de hora · RETIRADO

**Retirado en Elaboration iteración 1.** Su causa era la ausencia de una decisión sobre cómo se representa el instante, y esa decisión está tomada y persistida. No queda mitigación ni contingencia que mantener.

| Qué eliminó la causa | Dónde consta, y quién lo produce |
|---|---|
| El instante se persiste como `timestamptz` y se transporta como tipo de instante, nunca como cadena con formato; la conversión a Europe/Madrid ocurre en exactamente dos sitios —al renderizar y al escribir el CSV— y la ventana del mes natural se calcula en Europe/Madrid con bordes 00:00:00.000000 y 23:59:59.999999. Un tercer punto de conversión es un defecto declarado | Software Architecture Document, «Guías de diseño — Instantes y zonas horarias», reglas 1 a 4; Design Model, la representación del instante en `Portal.Clockings` |

El caso de prueba de la noche del cambio de hora —dos marcas en la hora repetida y el CSV resultante comprobado— **sigue en el alcance de prueba** que el Iteration Plan fija para UC-008. Es la prueba de que la decisión se implementó, no un tratamiento de un riesgo vigente.

### R010 — La superficie del Design Model y el defecto de lectura cruzada

- **Estrategia:** evitar. La disciplina de lectura es del equipo y su coste es de una línea por corrección, frente al de propagar una clase de entidad mal declarada hasta la traza, la prueba y el código.
- **Evitación:** la etapa **Designer — Design Model** de esta iteración aplica la comprobación previa a persistir que el Development Case fija —identificador de familia inventada, afirmación de estado ajeno, arista de traza en sospecha— **y las tres que la revisión del hito LCO añadió**: toda tabla derivada se relee contra la decisión y no contra el párrafo vecino; el documento se corrige reescribiendo en el sitio y no añadiendo, de modo que no queden dos versiones de una sección; y ninguna justificación se apoya en la memoria de la iteración anterior. Además, quien cambia lo que un elemento hace declara el cambio a su dueño en el mismo turno, para que ninguna arista quede en sospecha al cierre.
- **Contingencia:** una arista con marca de sospecha al cierre de la fase es un Major `trace-gap` contra el artefacto que la declara, y se confirma antes de cerrar la fase. Si el Design Model acumula dos versiones de una sección, se retira la que no rige antes de que otro rol lo consuma.
- **Señal de disparo:** una clase de entidad modificada sin que sus aristas de traza se recorran, o una tabla del Design Model que no coincida con la decisión que la fija.
- **Por qué es Moderate y no Significant:** exposición 8. El defecto de lectura cruzada produce trabajo extra dentro de la misma iteración —su dueño lo corrige en su turno siguiente— y no retrasa el hito por sí solo; lo que lo convertiría en Major es dejarlo abierto al cierre, y eso es lo que la evitación impide.

### R009 — El arnés de prueba de la fase no está en pie · DISPARO OBSERVADO

- **Estrategia:** evitar. El mecanismo está entero dentro del control del equipo: el arnés se construye contra sustitutos que el propio equipo configura (CON-014) y nadie de fuera tiene que entregarlo. No se acepta y no se invoca la concesión de STK-001.
- **Estado: la señal de disparo se cumplió en Elaboration iteración 1.** Lo que sigue no es una previsión, es lo que ocurrió: la rama de integración `iteration/E1` no registró ninguna ejecución de CI, no había ningún proyecto bajo `tests/`, y el emisor OIDC de prueba y el directorio de prueba no existían en el árbol integrado. Como el incremento no llegó a la rama de integración, el arnés no tuvo árbol que probar.
- **La evitación no se produjo.** Nombraba la etapa **Integrator — Architecture Build** de aquella iteración. Esa etapa produjo el build, y el build no bastó: las tres piezas del arnés no se levantaron, y el disparo que la propia ficha definía —«la CI compila un árbol sin proyecto de prueba»— se cumplió literalmente.
- **La contingencia se aplicó, y aplicarla bien no cierra el riesgo.** La prueba se declaró **bloqueada** y se escaló en el mismo turno al Integrator; no se declaró ejecutada y no se sustituyó por una lectura del código. El hito no se sancionó sobre una prueba que no se ejecutó. Eso es la contingencia haciendo su trabajo, no la evitación teniendo éxito.
- **Qué cambia en la ficha, y qué no.** Cambia el tiempo verbal y el estado: la evitación se describe en pasado y su resultado se anota. **No cambia la magnitud:** probabilidad 3, impacto 3, exposición 9, Significant, porque mientras el arnés no esté en pie la exposición sigue viva en la iteración que corre y el impacto 3 describe un objetivo que pasa a una iteración posterior que la fase ya planifica. Tampoco cambia el propietario ni la estrategia: el riesgo sigue siendo del equipo y se sigue evitando.
- **Evitación, para la iteración que corre:** el arnés se levanta como **condición de entrada de la prueba, no como tarea de ella**, y es el ítem 2 del plan fino: corre en paralelo con la corrección de código y no detrás de su puerta de revisión. El proyecto de prueba que la CI ejecute, el emisor OIDC de prueba y el directorio de prueba con huecos se producen antes de que el Tester intente nada, y el incremento se integra antes de que la puerta de revisión de código lo admita. La condición de salida es que la prueba de arquitectura se ejecute y su resultado conste, no que las piezas existan.
- **Por qué su magnitud es Significant y por qué no la acepta el stakeholder:** el impacto es 3 porque la fase ya planificaba una segunda iteración y es en ella donde el arnés se levanta; no llega a 4 porque el hito todavía se puede alcanzar dentro del número de iteraciones que la fase tiene planificadas. No se acepta porque el equipo lo evita; la concesión de STK-001 no se invoca para un riesgo que el equipo puede eliminar.

### R011 — El plan fino no cubre cada clave del ledger con un ítem · DISPARO OBSERVADO

- **Estrategia:** evitar. La cobertura del ledger por el plan es trabajo de este rol y su coste es una fila por clave; no hay a quién transferirlo y no se invoca la concesión de STK-001.
- **Estado: la señal de disparo se cumplió al abrir Elaboration It-2.** El plan fino anterior declaró trece ítems para un ledger de diecinueve claves, y dos claves —`Software Architecture Document#F6` y `Test Case#F1`— no tenían ítem que las ejecutara, mientras el criterio E1 del propio plan afirmaba el cierre del ledger entero. Una clave sin ítem es una clave que no se cierra.
- **La evitación, aplicada en el plan de esta iteración:** el plan fino declara **quince** ítems y cada clave de los diecinueve del ledger aparece en la columna «Atiende» de una fila. Los dos ítems añadidos son el 14 —el Software Architect recompone las dos tablas de riesgo del Software Architecture Document contra este registro— y el 15 —el Test Designer registra la arista `Tests` de AC-001—. La comprobación de cierre es que la lista de claves de esta ficha y la columna «Atiende» tengan el mismo contenido.
- **Contingencia:** si la revisión de iteración abre una clave nueva, entra como ítem del plan antes de la solicitud de sanción, y no después. Una solicitud presentada con una clave sin ítem repite el No-Go anterior.
- **Señal de disparo:** una clave del ledger sin ítem de plan que la cierre.
- **Por qué su magnitud es Significant:** exposición 12. Una clave huérfana de plan retiene el hito y obliga a una iteración que la fase no planifica, porque la orden vigente del stakeholder es corregirlas todas antes de volver a pedir el paso de fase. No la acepta el stakeholder porque el equipo la evita.

### R012 — La cláusula de cierre de traza satisfecha en la tabla y no en el grafo

- **Estrategia:** evitar. Registrar la arista es trabajo del dueño de la fila y el grafo es la fuente de verdad; el mecanismo está entero dentro del equipo.
- **Evitación:** la condición de cierre de las dos claves Major de traza se escribe **como consulta al grafo**, no como afirmación en el documento: `model_query_traces(COMP-005, upstream)` y `model_query_traces(COMP-006, upstream)` para las nueve aristas `Realizes`, y `model_query_traces(INT-011, both)` para las tres derivaciones del puerto. El criterio de salida E9 del plan fino exige que ninguna arista de traza lleve marca de sospecha al cierre, y se verifica ejecutando la consulta, no releyendo la tabla.
- **Contingencia:** una clave que se declare cerrada contra la tabla y no contra el grafo se re-registra bajo su propio `findingKey` y se trata como el defecto que es: la fase gasta una ronda más y el remedio sigue siendo otra iteración, nunca un cierre declarado por lectura.
- **Señal de disparo:** una fila de la tabla de traza que declare una arista que el grafo no devuelve.
- **Por qué es Moderate y no Significant:** exposición 8. Produce trabajo extra dentro de la misma iteración si se detecta en ella —que es lo que la consulta al grafo asegura— y sólo retrasa el hito si se deja pasar al cierre.

## Traceability

| Elemento | Traza desde | Tipo de enlace | Traza hacia |
|---|---|---|---|
| R001 | — | DependsOn | UC-003 |
| R002 | — | DependsOn | UC-001 |
| R003 | — | DependsOn | UC-001, UC-003 |
| R004 | — | DependsOn | UC-001, UC-003 |
| R005 | — | DependsOn | UC-001 |
| R006 | — | DependsOn | UC-005, UC-006, UC-007, UC-009, UC-010 |
| R007 | — | DependsOn | UC-008 |
| R008 | — | DependsOn | UC-002, UC-003 |
| R009 | — | DependsOn | UC-001, UC-003, UC-009 |
| R010 | — | DependsOn | UC-005, UC-009, UC-010 |

**R009 y R010 trazan a los casos de uso cuya primera ejecución depende de lo que cada uno evita.** R009 —el arnés— condiciona la prueba de los tres casos de uso arquitectónicamente significativos que esta fase ejecuta: UC-001, UC-003 y UC-009 no se pueden verificar si el emisor OIDC de prueba, el directorio de prueba o el proyecto de prueba no están en pie. R010 —la lectura cruzada del Design Model— condiciona los tres casos de uso cuyas clases de entidad y formas de auditoría ese documento fija: UC-005 y UC-010 por las rutas auditadas de noticia y de categoría, y UC-009 por la segunda forma de auditoría.

**R006 y R007 conservan sus aristas aunque su causa esté eliminada.** Un riesgo retirado sale de la exposición y su fila sigue en este registro porque el retiro cita el artefacto que lo retiró; sus aristas nombran los casos de uso cuya prueba demuestra que la decisión se implementó. La prueba sigue en el alcance: lo que desapareció es el riesgo, no la cobertura.

