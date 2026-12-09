## Document Control

| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 1 (Ciclo 1) |
| Estado | Borrador — pendiente de revisión de hito (LCO) |
| Hito objetivo | Lifecycle Objectives (LCO) |

## Iteration Objectives
Inception It-1 deja lista la línea base que la puerta LCO juzga:

1. Alcance modelado: los 12 CU candidatos trazados 1:1 a los FR declarados (UC-001..UC-012), con detalle de los dos arquitectónicamente significativos (UC-001 por la complejidad offline de FR-013 y el umbral NFR-001; UC-009 por la invariante CON-009) — Use-Case Model.
2. Caso de Negocio base: Vision (objetivos BG-001..BG-003, stakeholders STK-001..STK-004, exclusiones) y Especificación Complementaria (NFR-001..NFR-003 + mecanismos transversales) — System Analyst.
3. Riesgos estructurados: 5 riesgos (R001..R005) con probabilidad, impacto, magnitud, estrategia, mitigación y contingencia; la cola humana de las revisiones de hito acotada en la Lista de Riesgos (R005), nunca pronosticada en el plan (CON-023) — Risk List (este ciclo: entregada por el Project Manager).
4. Arquitectura candidata: SAD con el esqueleto de componentes, los mecanismos transversales (auth OIDC por Keycloak, auditoría, reintento del fichaje) y la vista de despliegue interna (CON-021) — Software Architect.
5. Entorno de build y contrato de repositorio: pipeline CI bajo `.github/workflows` (CON-022 — nunca despliega, sin datos ni credenciales de producción), docs/CONTRIBUTING.md, docs/BRANCHING_STRATEGY.md, docs/DEPLOYMENT_STRATEGY.md y el ledger de Peticiones de Cambio — Integrator, Process Engineer, Deployment Manager, Configuration Manager, Change Control Manager.
6. El Iteration Assessment no se produce este ciclo: se escribe al cierre de la iteración, después de que los revisores juzguen la puerta LCO.
## Plan and Milestones

Secuencia de hitos a lo largo del proyecto — LCO cierra Inception, LCA cierra Elaboration, IOC cierra Construction, PR cierra Transition — una iteración por fase (Development Case, DC #8).

```plantuml
@startgantt PortalRoadmapUnanchored
title Secuencia de iteraciones y puertas humanas — sin fecha de arranque: nada midió aún duración; las barras marcan orden, no calendario

-- Inception --
[Inception It-1: línea base de requisitos, riesgos, plan, SAD candidato, CI, contratos de repo] lasts 1 day
[Puerta humana LCO] lasts 1 day
[Puerta humana LCO] is colored in #F8CBAD
-- Elaboration --
[Elaboration E1: sustitutos OIDC/LDAP, PoC si dispara (R001·R003), detalle de los 10 CU restantes] lasts 1 day
[Elaboration E2: arquitectura ejecutable + feedback CON-027 de Infraestructura y RRHH] lasts 1 day
[Puerta humana LCA] lasts 1 day
[Puerta humana LCA] is colored in #F8CBAD
-- Construction --
[Construction C1: fichajes - UC-001..UC-005, flujo A1 + idempotencia (AC-001, AC-005)] lasts 1 day
[Construction C2: noticias - UC-006..UC-010, ciclo completo + auditoria (AC-002)] lasts 1 day
[Construction C3: directorio - UC-011·UC-012 + rendimiento NFR-001/002 (AC-003)] lasts 1 day
[Puerta humana IOC] lasts 1 day
[Puerta humana IOC] is colored in #F8CBAD
-- Transition --
[Transition T1: despliegue en producción, aceptacion (AC-001..AC-005), cierre] lasts 1 day
[Puerta humana PR - una sola pregunta al stakeholder] lasts 1 day
[Puerta humana PR - una sola pregunta al stakeholder] is colored in #F8CBAD

note bottom
  Barras de igual duración = marcadores de orden y de frontera de fase: no hay duración medida ni prevista
  por tramo (nada del proyecto ha cerrado; CON-023 prohíbe inventar previsión y no hay presupuesto declarado).
  Las puertas humanas (barras salmón) son sucesos entre tramos: los días de cola se REGISTRAN al ocurrir,
  nunca se pronostican ni se acotan (CON-032 — R005 en la Lista de Riesgos; el remedio declarado es otra iteración).
end note
@endgantt
```

### Hoja de ruta gruesa: secuencia de iteraciones y puertas humanas

- Total: 8 iteraciones (1+2+3+1) — dentro de la regla 6±3.
- Regla de perfil de goma aplicada al RECUENTO (no al gasto): 1 iteración en Inception para un proyecto de riesgo técnico bajo, novedad de proceso alta (primera ejecución del pipeline); 2 en Elaboration porque la arquitectura es el único frente técnico nuevo (OIDC+LDAP frente a sustitutos y el flujo offline A1 de UC-001); 3 en Construction por tres familias de CU con un ciclo de vida estable cada una; 1 en Transition porque el despliegue lo opera Infraestructura y no hay formación del usuario.
- El plan fino de la siguiente iteración (Elaboration E1) se compone al entrar en Elaboration — no se planifica más allá del horizonte; la frontera de fase del Gantt es el compromiso grueso.

### Cadena crítica de Inception It-1

```plantuml
@startuml PortalInceptionCriticalChain
title Inception It-1 — cadena crítica: tramos secuenciales de agente desde el arranque de la iteración hasta la puerta LCO

|#LightBlue|ProjectManager|
start
:Planifica la iteración — Iteration Plan (objetivos, hoja de ruta, cadena crítica, criterios de salida) + Lista de Riesgos;
|#LightYellow|Integrator|
:Acondiciona el entorno de build: pipeline CI bajo .github/workflows (CON-022 — la CI nunca despliega) — Implementation Model en el SCM;
|#MediumSpringGreen|SoftwareArchitect|
:SAD candidato — componentes, mecanismos transversales, vista de despliegue interna, política de versiones (.NET 10, PostgreSQL 18);
|#MediumSpringGreen|DeploymentManager|
:docs/DEPLOYMENT_STRATEGY.md — referencia el contrato de ramas (se escribe en el repositorio, nunca se sube como artefacto);
|#MediumSpringGreen|ConfigurationManager|
:docs/BRANCHING_STRATEGY.md — contrato de ramificación (se escribe en el repositorio, nunca se sube como artefacto);
|#MediumSpringGreen|ChangeControlManager|
:Ledger de Peticiones de Cambio desde Inception (Change Request — estados vivos como etiquetas en el SCM);
|#LightBlue|ReviewCoordinator|
:Puerta LCO — revisión en cadena: Reviewer -> Business Reviewer -> Management Reviewer -> Review Coordinator (cola humana: días de cola registrados al ocurrir, no pronosticados — R005);
stop
@enduml
```

Profundidad de la cadena: 7 tramos secuenciales de agente (PM → Integrator → Architect → Deployment Manager → Configuration Manager → CCM → coordinación de revisión). Sin cifras de gasto por tramo: ninguna fase ha cerrado y ningún tramo ha medido su consumo (CON-023). Nada aquí es paralelo: la cola de revisión es el único tramo humano de la cadena.

### Tramos y propietarios de It-1 (instancia del proceso del Development Case)

| Orden | Trabajo (etapa del proceso de Inception) | Propietario | Produce |
|---|---|---|---|
| 1 | Acondicionamiento del proyecto y contrato de contribución | Process Engineer | Development Case, docs/CONTRIBUTING.md — listo (comprobado en S1) |
| 2 | Visión, modelo de casos de uso y especificación complementaria | System Analyst | Vision, Use-Case Model (12 CU), Supplementary Specification — listo (comprobado en S1) |
| 3 | Planificación del proyecto | Project Manager | Risk List (R001..R005), Iteration Plan — este documento |
| 4 | Arquitectura candidata | Software Architect | SAD (esqueleto, mecanismos transversales, vista de despliegue) |
| 5 | Entorno de build (CI) | Integrator | Implementation Model en el SCM (pipeline, CON-022) |
| 6 | Plan de pruebas y estrategia de despliega y ramas | Test Manager (Test Plan no disparó: alcance de pruebas por iteración) + Deployment Manager + Configuration Manager | Test Evaluation Summary; docs/DEPLOYMENT_STRATEGY.md; docs/BRANCHING_STRATEGY.md |
| 7 | Ledger de cambios desde Inception | Change Control Manager | Change Request (estados en etiquetas de SCM) |
| 8 | Revisión del hito LCO | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Review Record; el Management Reviewer pregunta al stakeholder lo que la puerta revisa |

## Resources
El perfil de roles por fase sale del proceso del Development Case (fases y etapas del IARI DEVELOPMENT PROCESS, con las inactividades registradas: BusinessProcessAnalyst y CapsuleDesigner no trabajan en este proyecto).

```plantuml
@startuml PortalRoleProfileRoadmap
title Perfil de roles por ciclo — los roles del proceso se abren fase a fase; ninguno se asigna antes de su fase
left to right direction
skinparam packageStyle rectangle

package "Inception (It-1)" {
  [ProjectManager]
  [SystemAnalyst]
  [ProcessEngineer]
  [SoftwareArchitect]
  [Integrator]
  [DeploymentManager]
  [ConfigurationManager]
  [ChangeControlManager]
  [TestManager]
  [Reviewer]
  [BusinessReviewer]
  [ManagementReviewer]
  [ReviewCoordinator]
}
package "Elaboration (E1-E2)" {
  [ReqSpec]
  [UIDesigner]
  [Designer]
  [Implementer]
  [CodeReviewer]
  [TestDesigner]
  [TestAnalyst]
  [Tester]
}
package "Construction (C1-C3)" {
  [TechnicalWriter]
}
[ProjectManager] .> [SystemAnalyst] : sigue en todas las fases
[SoftwareArchitect] .> [Designer] : E y C
[Integrator] .> [Implementer] : E y C
[TestManager] .> [TestDesigner] : E, C y T
@enduml
```

- Inception: los roles de la cadena crítica y de los tramos listados arriba. Sin Implementer: la fase de Inception su trabajo de SCM lo ejecuta el Integrator (etapa Acondicionamiento del entorno de build); el Implementer entra en Elaboration (arquitectura ejecutable). Sin Tester: la fase de Test de Inception trabaja a intensidad Low con Test Manager (el artefacto opcional Plan de Pruebas no disparó — el alcance de pruebas de cada iteración lo fija el plan); Test Designer y Tester entran en Elaboration.
- Elaboration y Construction: los roles de la secuencia del proceso en cada fase (Elaboration añade Requirements Specifier, UI Designer, Designer, Implementer, Code Reviewer y la cadena de Test; Construction añade Technical Writer; el Database Designer solo entra si el disparador del Modelo de Datos salta en su re-evaluación por iteración).
- No hay sizing: el único reloj del proyecto es el gasto de agente medido en tokens y tiempo transcurrido por fase cerrada, y los días de cola humanos de cada puerta (R005) — ambos se registran al ocurrir, nunca se presupuestan (CON-023).
## Use Cases and Scenarios Addressed

La iteración analiza la totalidad del alcance declarado — el conjunto seleccionado es la lista completa:

| CU | Nombre | Fuente | Tratamiento en It-1 |
|---|---|---|---|
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Detalle completo (flujo principal + A1 offline + A2 duplicado + A3 par incompleto) — el RS ya lo especificó; el flujo A1 es el insumo de R003 |
| UC-002 | Consultar histórico mensual de fichajes | FR-002 | Encuesta (prioridad Must) |
| UC-003 | Consultar fichajes de todos los empleados | FR-003 | Encuesta (Must) |
| UC-004 | Exportar informe mensual CSV | FR-004 | Encuesta (Must, volatilidad Media — formato fijado por CON-006) |
| UC-005 | Corregir o insertar un fichaje | FR-005 | Encuesta (Must, régimen de CON-008) |
| UC-006 | Leer noticias de RRHH | FR-006 | Encuesta (Must) |
| UC-007 | Publicar noticia | FR-007 | Encuesta (Must) |
| UC-008 | Editar noticia publicada | FR-008 | Encuesta (Must) |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo (invariante CON-009) — el RS ya lo especificó |
| UC-010 | Destacar noticia | FR-010 | Encuesta (Must, invariante CON-009 compartida con UC-009) |
| UC-011 | Buscar empleados en el directorio | FR-011 | Encuesta (Must, volatilidad Media por R001) |
| UC-012 | Asignar categoría del trabajador | FR-012 | Encuesta (Must, lista cerrada CON-010) |

Los detalles de Inception (10-20 %) ya fijan la frontera: UC-001 (complejidad offline + umbral NFR-001) y UC-009 (invariante global de la destacada) son los dos CU arquitectónicamente significativos; los 10 restantes reciben detalle en Elaboration. El mapeo de la implementación por iteración de Construction está en la hoja de ruta gruesa de arriba.

## Evaluation Criteria

### Cobertura de los criterios de aceptación declarados (AC-001..AC-005)

| AC | Evidencia que lo cierra | Iteración que la produce |
|---|---|---|
| AC-001 | Un empleado ficha entrada y salida sin ayuda ni de RRHH ni del equipo — demostración del sistema desplegado en el banco de pruebas de producción | Construction C1 (ejecutable + Test) y Transition T1 (verificación final) |
| AC-002 | Un Administrador de RRHH publica una noticia sin asistencia técnica — demostración en el sistema desplegado | Construction C2 (ejecutable + Test) y Transition T1 |
| AC-003 | Cualquier empleado encuentra teléfono o email de un compañero en menos de 10 s — medición en el sistema desplegado | Construction C3 (rendimiento + Test) y Transition T1 |
| AC-004 | El 80 % de los empleados completa al menos un fichaje sin formación — medición de adopción en producción | Transition T1 — ventana posterior al despliegue (la adopción se mide ya en producción) |
| AC-005 | Un fichaje con la red caída hasta 5 min no se pierde, con la hora exacta de la pulsación y sin duplicados — Test de integración del flujo A1 contra navegador real (R003) | Elaboration E1/E2 (si el PoC dispara, primer banco de ensayo del mecanismo) y Construction C1 (cobertura de Test); verificación final en Transition T1 |

### Criterios de salida propios de Inception It-1

1. El Vision, el Use-Case Model y la Especificación Complementaria quedan en línea base: 12 CU trazados 1:1 a los FR declarados, con detalle de UC-001 y UC-009 y con los mecanismos transversales (auth OIDC, auditoría, reintento del fichaje) en la especificación complementaria, no como CU.
2. La Lista de Riesgos registra R001..R005 con probabilidad, impacto, magnitud, estrategia, mitigación y contingencia — y la cola humana de puertas de revisión acotada como riesgo (R005), no como estimación del plan (CON-023).
3. El SAD candidato existe: esqueleto de componentes, mecanismos transversales y vista de despliegue interna (CON-021), con la política de versiones fijada (.NET 10, PostgreSQL 18).
4. La build corre en la CI del proveedor (pipeline `.github/workflows` propiedad del Integrator, CON-022): una build verde o su estado medido en cada CI run.
5. Los contratos de repositorio existen: docs/CONTRIBUTING.md, docs/BRANCHING_STRATEGY.md, docs/DEPLOYMENT_STRATEGY.md en el repositorio.
6. El Change Request (ledger) está abierto: los estados CR vivos como etiquetas en el SCM en Inception.
7. El Model de casos de uso y el SAD pasan la revisión de la puerta LCO (Review Record) y el Management Reviewer recibe la confirmación del stakeholder para avanzar a Elaboration.
8. El Project Manager registra el Plan de Iteración y la Lista de Riesgos como insumo de la evaluación del cierre de It-1, que se escribe tras la puerta LCO — con el gasto de agente medido (tokens + tiempo) de la fase y los días de cola humanos de la puerta LCO, cada reloj aparte (CON-023).
