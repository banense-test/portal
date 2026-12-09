```plantuml
@startuml PortalIterationAssessmentModel
title Plantilla del Iteration Assessment — objetivo → métrica → medida primitiva (It-1)

skinparam classAttributeIconSize 0

class "It-1: Linea base de Inception" as IT <<iteracion>> {
  exit criteria 1..8
}

class "Objetivo de medicion 1" as GO1 <<meta>> {
  - Decision que habilita: cerrar la puerta LCO con
  la linea base revisada y sin hallazgos mayores
}

class "Metrica: veredictos del Review Record" as ME1 <<metrica>> {
  - Severidad (critica/major/minor)
}

class "Medida primitiva: hallazgos por severidad" as PR1 <<medida>> {
  - conteo abierto/cerrado por severidad
}

class "Objetivo de medicion 2" as GO2 <<meta>> {
  - Decision que habilita: validar R005 contra la
  estructura real del proceso (cola por puerta)
}

class "Metrica: dias de cola humano de la puerta LCO" as ME2 <<metrica>> {
  - dias de espera, registrados al ocurrir
}

class "Medida primitiva: timestamp del cierre de la puerta" as PR2 <<medida>> {
  - commit de cierre It-1 vs commit de la puerta
}

class "Objetivo de medicion 3" as GO3 <<meta>> {
  - Decision que habilita: pronosticar E1 desde el
  gasto medido (CON-023), sin caja
}

class "Metrica: gasto de agente de Inception" as ME3 <<metrica>> {
  - tokens y tiempo transcurrido de la fase; cola humana aparte
}

class "Medida primitiva: registro de consumo de la fase cerrada" as PR3 <<medida>> {
  - tokens totales, tiempo total, dias de cola
}

IT -- GO1 : se evalua con
IT -- GO2 : se evalua con
IT -- GO3 : se evalua con

GO1 -- ME1 : se cumple con
ME1 -- PR1 : se lee de

GO2 -- ME2 : se cumple con
ME2 -- PR2 : se lee de

GO3 -- ME3 : se cumple con
ME3 -- PR3 : se lee de

note bottom of IT
  Ninguna metrica sin objetivo: cada fila existe porque una decision la usa —
  la regla de medicion del Project Manager (heuristic 6).
end note
@enduml
```

## Document Control
| Campo | Valor |
|---|---|
| Fase | Inception |
| Iteración | 1 (Ciclo 1) |
| Estado | Plantilla — se escribe al cierre de la iteración, tras la puerta LCO |
| Hito objetivo | Lifecycle Objectives (LCO) |
