## Document Control
### Reviewer lens
<!-- review: Inception I1 -->

- **Phase:** Inception
- **Status:** Revisión técnica de hito en curso — esta lente no declara cerrado ningún hito ni ninguna iteración
- **Milestone Target:** LCO — no alcanzado; el veredicto del hito lo emite el ReviewCoordinator
- **Iteración y ciclo:** Inception, iteración 1, ciclo 1
- **Lente:** Reviewer — revisión técnica sobre los artefactos de todas las disciplinas activas en la fase
- **Tipo de revisión:** Revisión de hito con checklist (exit criteria LCO), tras inspección individual de cada artefacto
- **Artefactos revisados:** 9 de 9 persistidos
- **Evidencia de ejecución consultada:** CI de `main` (run 47094234314, success, commit 0a488e8); pull requests abiertas (ninguna); ramas con `ready-for-review` (ninguna); issues del tracker (ninguna, abiertas ni cerradas); `docs/CONTRIBUTING.md`, `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md`, `.github/workflows/ci.yml`
- **Hallazgos de esta lente en esta iteración:** 1 Major, 3 Minor, 0 Critical

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I1 -->

**Lente aplicada.** La del punto de revisión de hito: ¿los artefactos satisfacen colectivamente las condiciones para pasar de fase? No la de completitud de un producto, porque Inception no entrega producto. Cada artefacto se evaluó contra el checklist de su disciplina y contra lo que declara la fase, no contra lo que producirá Elaboration.

**Qué se leyó antes de juzgar.** Los nueve artefactos completos, más las cuatro fuentes de evidencia del SCM. La revisión no es una lectura en serie: cada afirmación verificable de un artefacto se trianguló contra su dueño real. La tabla de trazabilidad del Software Architecture Document se contrastó contra el grafo de traza del proyecto (40 raíces, 128 nodos). Las afirmaciones de ejecución del Test Evaluation Summary y del Change Request se contrastaron contra el estado de construcción y el tracker. Las referencias del Development Case a documentos de repositorio se contrastaron leyendo esos documentos.

**Checklist por tipo de artefacto.**

| Artefacto | Checklist aplicado | Qué se comprobó |
|---|---|---|
| Development Case | Conformidad con la línea base IARI + justificación de disparadores | Que declare solo deltas: ni roster reducido, ni propiedad de un CORE reasignada, ni CORE omitido, ni artefacto fuera del universo CORE+OPTIONAL, ni roles fusionados; y que cada uno de los seis disparadores de OPTIONAL se haya evaluado contra su condición §5.2 y no por costumbre |
| Vision | Forma y fuente de las afirmaciones cuantitativas | Que toda cifra tenga fuente declarada o marca de supuesto, que el problema y la posición del producto no añadan alcance, y que las exclusiones declaradas se respeten |
| Use-Case Model | Forma de los casos de uso y anclaje al alcance declarado | Que cada caso de uso cite su FR, que ningún mecanismo transversal (autenticación, auditoría, sincronización) aparezca como caso de uso, que varios actores sobre un mismo proceso declarado sean un caso de uso y no varios, y que la tabla de trazabilidad cubra los identificadores que el artefacto declara |
| Supplementary Specification | Cobertura de FURPS+ sin invención de umbrales | Que cada NFR se desarrolle sin inventar cifras no declaradas, que las ausencias se declaren como ausencias, y que las restricciones transversales se incluyan desde los casos de uso en lugar de modelarse como procesos |
| Software Architecture Document | Partición en subsistemas + integridad de la vista + trazabilidad de componentes | Que ningún subsistema se llame por capa ni por función; que cada componente realice un caso de uso; que las vistas de despliegue respeten las restricciones de topología; y que todo NFR declarado tenga algo que lo realice en la tabla de trazabilidad |
| Risk List | Escala, adopción de riesgos declarados y estrategia | Que no defina una escala propia, que R001 y R002 conserven identificador y magnitud declarados, que la aceptación de los Significant y High conste con la concesión del stakeholder, que ningún riesgo de Keycloak o AD se registre por contradecir CON-016, y que toda evitación nombre la etapa que retira la causa |
| Iteration Plan | Correspondencia con el proceso que el motor ejecuta | Que ninguna etapa o rol planificado sea trabajo que el proceso no corre en esa fase, que el plan nombre un artefacto solo donde su fase lo produce, que ningún ítem lleve tamaño en una unidad que este sistema no mide, y que ninguna fecha se proyecte desde una estimación |
| Test Evaluation Summary | Verificabilidad declarada frente a evidencia real | Que no declare verificado nada que nadie haya ejecutado, que una tasa de éxito sobre cero ejecuciones no se presente como cero, y que lo que afirma de la CI coincida con la CI |
| Change Request | Contrato de etiquetas y estado del ledger | Que el ciclo de vida sea una issue por CR con transiciones de etiqueta, que severidad y prioridad sean ejes independientes, y que el estado que declara coincida con el tracker |

**Evidencia de ejecución del SCM.** Sin ella la revisión evaluaría lo que se planeó, no lo que ocurrió.

```plantuml
@startuml
title Cobertura de la revision LCO — nueve artefactos y la evidencia del SCM

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false

start
:Inventario: 9 artefactos persistidos,\n0 pull request abiertos, 0 issues en el tracker;

partition "Lente Environment" {
  :Development Case;
}
partition "Lente Requirements" {
  :Vision;
  :Use-Case Model;
  :Supplementary Specification;
}
partition "Lente Analysis & Design" {
  :Software Architecture Document;
}
partition "Lente Project Management" {
  :Risk List;
  :Iteration Plan;
}
partition "Lente Test" {
  :Test Evaluation Summary;
}
partition "Lente Configuration & Change Management" {
  :Change Request;
}
partition "Evidencia de ejecucion — SCM" {
  :CI de main: run 47094234314, success,\ncommit 0a488e8;
  :Sin ramas ready-for-review pendientes de pull request;
  :Sin issues abiertas ni cerradas;
}

:Triangulacion contra el grafo de traza\n(40 raices, 128 nodos);
:Veredicto por artefacto y por criterio;
:3 hallazgos, todos sobre el Software Architecture Document;
stop
@enduml
```

**Lo que esta revisión no evalúa, y es deliberado.** No evalúa la Iteration Assessment: la escribe el Project Manager después de esta revisión y no puede describir una iteración que aún no ha cerrado. No evalúa la Project Approval ni la Planning review point como artefactos: las sostiene el Management Reviewer dentro de este mismo hito. Y no evalúa el cumplimiento de los cinco criterios de aceptación: ninguno es verificable en Inception y el Test Evaluation Summary lo declara sin disimulo.

## Findings


## Resolutions and Actions


## Disposition

