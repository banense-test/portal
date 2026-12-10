## Document Control
| Campo | Valor |
|---|---|
| Fase | Elaboration |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — registro reappraisado en Elaboration E1 (cinco riesgos, ninguna banda movida sin evidencia: la puerta LCA emite el retiro de R001/R003 contra la prueba ejecutada), pendiente de la convocatoria de fin de iteración (LCA) |
| Hito objetivo | Elaboration milestone (LCA) — en curso, no alcanzado |
## Risk Classification
```plantuml
@startuml PortalRiskClassification
title Clasificación de riesgos — escala IARI Development Case §9.10: probabilidad × impacto = magnitud

skinparam classAttributeIconSize 0

class "Escala de probabilidad" as PE <<escala>> {
  1 Muy baja — 10 % o menos
  2 Baja — 11 % a 30 %
  3 Media — 31 % a 50 %
  4 Alta — 51 % a 70 %
  5 Muy alta — más de 70 %
}

class "Escala de impacto" as IM <<escala>> {
  1 Muy bajo — sin desviación registrable
  2 Bajo — trabajo extra en la iteración, objetivos intactos
  3 Medio — un objetivo se desliza a otra iteración prevista por la fase
  4 Alto — el hito se retrasa: la fase necesita una iteración no prevista
  5 Muy alto — éxito en peligro: requisito o restricción declarados incumplibles
}

class "Magnitud (exposición P × I)" as MG <<banda>> {
  Baja — 1 a 2
  Menor — 3 a 4
  Moderada — 5 a 8
  Significativa — 9 a 12
  Alta — 15 a 25
}

class "Estrategia y aceptación" as EG <<regla>> {
  Evitar — nombra la etapa que elimina la causa
  Transferir — nombra quién la asume
  Aceptar — mitigación + contingencia
  Alta o Significativa aceptada: solo con la
  respuesta del stakeholder — aquí CON-032,
  concesión previa de la patrocinadora
}

class "Registro de riesgos vigente" as RG <<registro>> {
  R001 atributos LDAP (puesto, extensión)
     P3 × I3 = 9 — Significativa — Aceptar (CON-032)
  R002 adopción del fichaje digital
     P3 × I2 = 6 — Moderada — Aceptar (CON-032)
  R003 reintentos del fichaje (FR-013)
     P2 × I4 = 8 — Moderada — Evitar
  R004 comprobación de BG-001 fuera del proyecto
     P3 × I2 = 6 — Moderada — Transferir (STK-001)
  R005 cola humana de puerta
     P4 × I3 = 12 — Significativa — Aceptar (CON-032)
}

PE "1..5" -- "1..5" IM : un valor de cada escala por riesgo
IM -- MG : la exposición cae en su banda
MG -- EG : la banda fija quién puede aceptar
MG .. RG : cada riesgo cae donde su exposición manda

note right of MG
  Ninguna escala propia: la escala citada es la del
  IARI Development Case §9.10 (veredicto del
  Development Case: por matriz canónica, sin delta).
end note

note bottom of RG
  R004 ya no programa ninguna captura dentro del proyecto:
  la comprobación de BG-001 es verificación retrospectiva
  del stakeholder, una vez entregado — transferida a STK-001
  (decisión del stakeholder en la segunda convocatoria LCO).
end note
@enduml
```
## Risk Register
Riesgos declarados en el Work Order (R001, R002 — el Project Manager los puntúa; su probabilidad e impacto declarados coinciden con la escala del IARI Development Case §9.10) y riesgos identificados por el equipo en su orden de levantamiento (R003, R004, R005 — serie CON-032, misma probabilidad, impacto, mitigación y contingencia). Ningún riesgo con mecanismo de organización de desarrollo: aquí no existe tal organización — el sistema ejecuta con agentes LLM, el humano es solo el stakeholder — se retiran sin clasificar antes del registro (Motivo del retiro: la organización de desarrollo que el mecanismo requiere no existe — no hay personal que asignar, formar o retener).

| Riesgo | Descripción | Categoría | P | I | Exposición | Magnitud | Estrategia | Propietario |
|---|---|---|---|---|---|---|---|---|
| R001 | Integración con Active Directory: los atributos LDAP que lee el directorio pueden no estar rellenos de forma consistente en las 3 oficinas (puesto, extensión). Si no se prueba pronto, el directorio muestra huecos | Técnico | 3 (Media) | 3 (Medio) | 9 | Significativa | Aceptar (CON-032) | Software Architect |
| R002 | Adopción del fichaje digital: algunos empleados pueden seguir usando Excel por costumbre si el cambio no se comunica bien | Negocio (dominio: personas que el sistema sirve) | 3 (Media) | 2 (Bajo) | 6 | Moderada | Aceptar (CON-032) | Project Manager |
| R003 | El mecanismo de reintento del fichaje (FR-013, AC-005) falla en los navegadores corporativos reales (Chrome/Edge, CON-025): script de página con localStorage e idempotencia no probado empíricamente contra la conducta real del navegador — nunca contra un suplente del navegador ni contra red simulada | Técnico | 2 (Baja) | 4 (Alto — el hito se retrasa: la fase necesita una iteración no prevista) | 8 | Moderada | Evitar | Test Designer / Test Manager |
| R004 | La comprobación de BG-001 contra su meta (reducción del 50 % del tiempo de gestión manual de RRHH) es verificación retrospectiva del stakeholder, fuera de este proyecto y una vez entregado: la línea base del tiempo manual no se mide dentro del ciclo de vida — sin dueño de medición en el equipo y sin captura en ninguna etapa del proyecto (decisión del stakeholder en la segunda convocatoria LCO: «esas mediciones las haremos fuera de este proyecto una vez entregado como verificación retrospectiva») | Negocio (dominio: la operación que el sistema sirve) | 3 (Media) | 2 (Bajo) | 6 | Moderada | Transferir (STK-001) | STK-001 (Laura Gómez) |
| R005 | La cola humana de validación contra el Keycloak y el AD reales (CON-027) y de las revisiones de hito retrasa el calendario del proyecto: los días de cola se registran al ocurrir, nunca se acotan ni se pronostican (CON-023); si un hito se retrasa, el remedio declarado es otra iteración (CON-032) | Operacional | 4 (Alta) | 3 (Medio) | 12 | Significativa | Aceptar (CON-032) | Project Manager |

Clasificación de los riesgos del equipo (mitigación y contingencia en la sección siguiente):

- **R003** — P2 (Baja: el mecanismo está enteramente fijado por FR-013 — localStorage, clave de idempotencia, POST reintentado, marca de tiempo del cliente — y el navegador objetivo está acotado a Chrome/Edge actuales, CON-025, lo que deja fuera la fragmentación de plataformas), I4 (Alto: UC-001 es el CU ancla del portal — su flujo A1 protege el único fichaje que de otro modo se perdería, y el re-paro del mecanismo consume una iteración de Elaboration no prevista).
- **R004** — P3 (Media: la respuesta del stakeholder en la segunda convocatoria fijó la medición fuera del proyecto y después de la entrega, de modo que la verificación retrospectiva es ahora el mecanismo declarado del proyecto; que la comparación arroje la reducción del 50 % declarada depende de un actor externo al equipo — la operación de STK-001 una vez entregado — y de ningún hito de este ciclo de vida), I2 (Bajo: la medición ya no entra en ninguna iteración del proyecto — ocurre después de la entrega; el resultado pendiente no retrasa ningún objetivo de iteración). Con la medición fuera del ciclo de vida, R004 ya no programa trabajo dentro del proyecto: lo que el registro conserva es la comprobación posterior que el stakeholder asumió, con magnitud recalculada (4 → 6) y propietario transferido a STK-001 — la misma decisión que retira el tratamiento del Project Manager en la etapa de Transition.
- **R005** — P4 (Alta: la revisión por cadena de cuatro revisores al cierre de cada iteración y la validación humana CON-027 son estructurales del proceso — toda iteración cierra con una cola humana, y su ocurrencia como días de calendario es alta por estructura), I3 (Medio: la cola desliza un objetivo de iteración a la siguiente que la fase ya prevé — el remedio declarado por CON-032 es otra iteración; ningún hito cae mientras el remedio no se agote).

Aceptación del registro: R001, R002 y R005 — aceptados por CON-032: la patrocinadora STK-001 pre-concede en la entrada declarada la aceptación de R001, R002 «y todo riesgo que identifique el equipo cuyo mecanismo fijan estas restricciones o queda fuera del control del equipo — Infraestructura, RRHH, los stakeholders — y que no pueda transferirse», siempre que el tratamiento nunca recorte ni aplaze alcance declarado — condición que aquí no se invoca: ninguna mitigación ni contingencia de este registro recorta alcance. R003 (evitar) y R004 (transferir a STK-001) no requieren aceptación.

Riesgos retirados como NO APLICABLES — la organización de desarrollo no existe aquí y sus características no pueden materializarse:
- Rotación, disponibilidad y competencias del equipo humano: no hay personas que asignar, formar o retener — el sistema ejecuta con agentes LLM.
- Moral, fatiga y fricción entre miembros del equipo: mismo mecanismo — no hay grupo humano con moral que descender.
- Curva de aprendizaje de la pila (.NET 10, PostgreSQL 18, Keycloak): los roles técnicos ejecutan con el conocimiento disponible; la formación no entra al alcance.

Riesgos nombrados y no abiertos (la cadena causal los cierra):
- Disponibilidad, configuración y propiedad de Keycloak y AD: CON-032 las excluye del riesgo de este proyecto — su operador es Infraestructura (STK-003); la validación humana contra los reales (CON-027) llega antes del cierre de Elaboration, y su cola humana es R005 (abierto — el calendario, no la propiedad, es el riesgo).
- Duplicados del fichaje por reintentos concurrentes: la idempotencia de FR-013 es el mecanismo diseñado, no un riesgo; su fallo en navegador real es R003.
- Pérdida de fichajes con la red caída más de 5 minutos: fuera de alcance — pasado el límite el empleado comunica el fichaje a RRHH (UC-005, FR-013).
- Huecos del directorio por atributos vacíos: la conducta está fijada (campo vacío, sin valor inventado, CON-011) — el riesgo es R001 (la medición empírica temprana), no el hueco.

La cola humana: el plan la declara como riesgo (R005), nunca como estimación — CON-023 y CON-032.
## Risk Mitigation and Contingency
| Riesgo | Acción de mitigación | Contingencia |
|---|---|---|
| R001 | El Software Architect valida empíricamente los atributos LDAP (puesto y extensión) contra el directorio de pruebas con entradas vacías declaradas (CON-027): el sustituto LDAP se sitúa tras la interfaz «Lectura LDAP del directorio» de COMP-005 (SAD, Mecanismos de Diseño — ADR-007), la superficie única donde vive la arista de R001, y la ejecución de prueba de arquitectura de E1 corre contra ese sustituto en los navegadores corporativos reales. La revisión del hito LCA se pronuncia sobre el retiro o la reclasificación de la banda contra la evidencia de esa prueba ejecutada — la causa de R001 entra en validación empírica dentro de la propia Elaboration | Si un atributo llega vacío o inconsistente en algunas de las 3 oficinas, el directorio lo muestra en blanco (CON-011, CON-013 — sin valor inventado): la conducta del sistema no cambia; lo que se reajusta es la expectativa del stakeholder en la revisión del hito |
| R002 | La campaña de comunicación del nuevo canal la conduce STK-001 (patrocinadora): anuncio previo del corte del Excel para fichajes nuevos (BG-002) y del canal único (portal) — sin trabajo del equipo de desarrollo en la campaña | Si el hábito del Excel persiste en fichajes nuevos, el criterio de éxito se mide después de 3 meses (BG-003 deja la ventana temporal); la aceptadora reevalúa la comunicación o amplía la adopción — el alcance declarado no se recorta ni se aplaza |
| R003 | El Test Designer diseña los casos de prueba del flujo A1 de UC-001 sobre los navegadores objetivo (Chrome y Edge actuales, CON-025) con la red real cortada — no sobre un suplente del navegador ni sobre red simulada; el escenario queda ya nombrado por los insumos de prueba de Elaboration del Test Evaluation Summary, que detallan UC-001 con sus flujos A1, A2 y A3 y sitúan R003 en el A1. La ejecución de prueba de arquitectura de E1 es el banco de ensayo del mecanismo: la revisión del hito LCA se pronuncia sobre el retiro (EVITADO) o la reclasificación — con evidencia, no por el paso de la fase | Si el mecanismo falla en navegador real en Elaboration, el flujo A1 se rediseña dentro de la misma fase (otra iteración de Elaboration la absorbe: el remedio declarado por CON-032 cuando un hito se retrasa) — el mecanismo no se abandona: FR-013 y AC-005 son requisitos declarados |
| R004 | Ninguna dentro del proyecto: la comparación de BG-001 es una medición del stakeholder, fuera de este proyecto y una vez entregado, como verificación retrospectiva (decisión del stakeholder en la segunda convocatoria LCO) — el equipo no planifica ninguna captura y ninguna etapa del ciclo de vida la albergaba | Si la comparación retrospectiva arroja una reducción inferior al 50 % declarado, STK-001 decide con los registros que conserve; el ciclo de vida del proyecto ya está cerrado y ningún plan, etapa ni actor del equipo ejecuta medición alguna |

Feasibilidad: el proyecto es viable — la infraestructura externa está operada y la validación humana contra Keycloak y AD reales (CON-027) la conduce Infraestructura con RRHH antes del cierre de Elaboration, fuera del plan del equipo (CON-032): el riesgo de proyecto se concentra en el trabajo del equipo (R003) y en la aceptación y medición que los stakeholders conducen fuera del ciclo de vida (R002 por la comunicación de la patrocinadora; R004 por decisión explícita del stakeholder). Alternativas consideradas: (a) desplegar el mecanismo de reintento en Elaboration sin esperas a Test — evitado: el banco de ensayo del mecanismo es la ejecución de prueba de arquitectura de esta propia fase (Tester sobre la arquitectura ejecutable — Design Model y SAD, Mecanismos de Diseño); (b) pedir a la patrocinadora otra aceptación expresa distinta de la del CON-032 — evitado: la concesión ya cubre de primera clase cada riesgo que el equipo levante y cuyo mecanismo fijan las restricciones declaradas; (c) capturar la línea base de BG-001 dentro del proyecto para hacer el objetivo verificable en Transición — evitado: el stakeholder decidió expresamente en la segunda convocatoria LCO que la medición se hace fuera de este proyecto, una vez entregado, como verificación retrospectiva — ninguna etapa la recupera.
## Traceability
Siete aristas `DependsOn` registradas: cada riesgo apunta a los elementos declarados que amenaza. Los extremos viven en el árbol de trazas; la tabla fija por riesgo los elementos de su `Traces To` — la dirección del enlace es la del riesgo, que depende del elemento que amenaza:

| Elemento | Traces From | Link Type | Traces To |
|---|---|---|---|
| R001 | — | DependsOn | UC-004, UC-011 |
| R002 | — | DependsOn | BG-003, UC-001 |
| R003 | — | DependsOn | UC-001 |
| R004 | — | DependsOn | BG-001 |
| R005 | — | DependsOn | UC-001 |

Estado de las aristas tras la revisión del custodio en la tercera iteración (verificado contra el árbol de trazas del proyecto): las siete están limpias — ninguna marcada SUSPECT. Las tres hacia UC-001 (R002, R003, R005) siguieron limpias tras el cambio de contenido que el System Analyst declaró sobre UC-001 (`Use-Case Model#F1`): el blanco de R003 es el flujo A1, que la columna corregida declara High — la corrección refuerza la arista —; R002 apunta al canal de fichaje cuya adopción mide BG-003. La arista de R004 hacia BG-001 sostiene el nuevo tratamiento: BG-001 es el objetivo que se comprueba fuera del proyecto — la comprobación retrospectiva es el mecanismo que el stakeholder declaró, y el elemento que la arista señala es el mismo.

En la reappraisal de Elaboration E1 (2026-12-10), las dos marcas SUSPECT abiertas sobre R001 — hacia UC-004 y UC-011, levantadas por la especificación V3 del System Analyst — se revisaron contra la especificación detallada y quedaron declaradas vigentes por el propietario del extremo del riesgo (Project Manager), con su resolución registrada sobre cada arista: la especificación más completa hace la realización más exigente sin abrir superficie nueva, y la alternativa de atributo vacío de UC-011 nombra la banda de exposición original de R001 en vez de abrirla. Las siete aristas siguen limpias — cero marcas SUSPECT en el árbol, re-medido en esta iteración.
