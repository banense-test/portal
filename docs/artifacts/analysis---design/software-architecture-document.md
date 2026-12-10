# Software Architecture Document

Línea base de Elaboration It-1 (Software Architect): las seis vistas 4+1 con diagramas incrustados, ADR-001 a ADR-008, mecanismos de diseño derivados, tabla de trazabilidad coincidente con el grafo. Ver SCM (artefactos commits 173ed779..52bf0545) para el contenido íntegro y su historial de sección por sección.

## Resumen de la línea base

- Vista Lógica: partición por eje de cambio (COMP-002/003/004/007 + mecanismos COMP-005/006).
- Vista de Proceso: UC-001 (flujo A1), UC-005 (transacción única de dato y rastro), UC-011 (LDAP) como escenarios significativos.
- Vista de Implementación: mapeo contra el árbol real del repo (45 entradas, host src/Portal).
- Vista de Despliegue: dos servidores separados confirmados por el stakeholder (ADR-005).
- Vista de Datos: cuatro familias con invariantes en el dato (idempotencia única, par por día natural, no-borrado de noticias, tabla de dos columnas).
- Vista de Casos de Uso: priorización en cuatro fases de Elaboration It-1.
