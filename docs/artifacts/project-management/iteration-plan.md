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
| UC-001 | Fichar entrada o salida | FR-001, FR-013 | Detalle completo (flujo principal + A1 offline + A2 duplicado + A3 par incompleto) — Use-Case Model (Inception) |
| UC-002 | Consultar histórico mensual de fichajes | FR-002 | Encuesta (prioridad Must) |
| UC-003 | Consultar fichajes de todos los empleados | FR-003 | Encuesta (Must) |
| UC-004 | Exportar informe mensual CSV | FR-004 | Encuesta (Must, volatilidad Media — formato fijado por CON-006) |
| UC-005 | Corregir o insertar un fichaje | FR-005 | Encuesta (Must, régimen de CON-008) |
| UC-006 | Leer noticias de RRHH | FR-006 | Encuesta (Must) |
| UC-007 | Publicar noticia | FR-007 | Encuesta (Must) |
| UC-008 | Editar noticia publicada | FR-008 | Encuesta (Must) |
| UC-009 | Despublicar noticia | FR-009 | Detalle completo (invariante CON-009) — Use-Case Model (Inception) |
| UC-010 | Destacar noticia | FR-010 | Encuesta (Must, invariante CON-009 compartida con UC-009) |
| UC-011 | Buscar empleados en el directorio | FR-011 | Encuesta (Must, volatilidad Media por R001) |
| UC-012 | Asignar categoría del trabajador | FR-012 | Encuesta (Must, lista cerrada CON-010) |

Los detalles de Inception (10-20 %) ya fijan la frontera: UC-001 (complejidad offline + umbral NFR-001) y UC-009 (invariante global de la destacada) son los dos CU arquitectónicamente significativos; los 10 restantes reciben detalle en Elaboration (E1). El mapeo de la implementación por iteración de Construction está en la hoja de ruta gruesa de arriba.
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
