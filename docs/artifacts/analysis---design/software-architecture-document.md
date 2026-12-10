# Software Architecture Document

Línea base de Elaboration It-1 (Software Architect): las seis vistas 4+1 con diagramas incrustados, ADR-001 a ADR-008, mecanismos de diseño derivados, tabla de trazabilidad coincidente con el grafo. Ver SCM (artefactos commits 173ed779..52bf0545) para el contenido íntegro y su historial de sección por sección.

## Resumen de la línea base

- Vista Lógica: partición por eje de cambio (COMP-002/003/004/007 + mecanismos COMP-005/006).
- Vista de Proceso: UC-001 (flujo A1), UC-005 (transacción única de dato y rastro), UC-011 (LDAP) como escenarios significativos.
- Vista de Implementación: mapeo contra el árbol real del repo (45 entradas, host src/Portal).
- Vista de Despliegue: dos servidores separados confirmados por el stakeholder (ADR-005).
- Vista de Datos: cuatro familias con invariantes en el dato (idempotencia única, par por día natural, no-borrado de noticias, tabla de dos columnas).
- Vista de Casos de Uso: priorización en cuatro fases de Elaboration It-1.

## Quality
### Preparación del hito Lifecycle Architecture

Veredicto por criterio medido en la iteración de Elaboration en curso, sobre la evidencia de esta línea base. La sanción del hito es de la convocatoria de revisión de fin de iteración: este artefacto la prepara y no la declara.

| Criterio LCA | Veredicto medido | Evidencia |
|---|---|---|
| La visión del producto es estable | Pass | Vision sancionada por el stakeholder en las cuatro convocatorias LCO; cero Peticiones de Cambio abiertas en el tracker (medición fechada en esta iteración) |
| La arquitectura es estable | Pass | La partición por eje de cambio (ADR-001, ADR-006) absorbió la especificación completa de los UC volátiles sin re-partición: los ocho contratos V3 del System Analyst caen en responsabilidades de contrato vigentes (Vista Lógica); seis vistas persistidas con diagramas incrustados; tabla Traceability coincidente con el grafo arista a arista (CON-004..CON-008 → COMP-002; CON-026 → COMP-005, tres SUSPECT limpiados) |
| Los riesgos mayores crediblemente resueltos | Pass, por diseño y estrategia declarada | La Prueba de Concepto Arquitectónica no se dispara (oráculo DC §5.2): R001 confinada en la superficie de solo lectura tras ILDAP con prueba contra el sustituto de entradas vacías (CON-027); R003 evitada con el mecanismo diseñado en COMP-002 (ADR-007: buffer de reintento + idempotencia como éxito con resultado conocido) y los casos del Test Designer con la red corporativa real (CON-025); la validación contra Keycloak y AD reales es la cola humana declarada (CON-027 — R005, remedio CON-032) |
| Plan de construcción suficientemente detallado | Pass | La priorización de la Vista de Casos de Uso (cuatro fases: fichaje y directorio contra sustitutos, bloque volátil, escrituras auditadas, lecturas) es el insumo de planificación del Project Manager |
| Acuerdo de todos los stakeholders | Open | Pendiente de la convocatoria de revisión de fin de iteración — este artefacto no sanciona el hito |
| Gasto real vs planificado | Pass | Sin caja de tokens declarada (CON-023); la medición la registra el Project Manager al ocurrir |

Cuestiones de arquitectura abiertas — traspasos vigentes, ninguno defecto: el detalle de endpoints y la numeración INT-NNN los fija el Designer en el Design Model en curso; el esquema físico de TBL-001..TBL-005 lo fija el Database Designer (formas publicadas en la Vista de Datos); la construcción de los sustitutos OIDC y LDAP (CON-027) es del Implementer en Elaboration.

Resolución de riesgos en la arquitectura: R001 — la lectura LDAP de los seis atributos queda confinada tras ILDAP, con la conducta fijada (guión sin valor inventado, CON-011, CON-013) y verificable contra el sustituto con las entradas vacías declaradas; R003 — el mecanismo está diseñado y especificado en la Vista de Proceso (deduplicación por clave como éxito con resultado conocido, ventana de 5 minutos, marca del cliente aceptada), la verificación empírica es del Test Designer con la red cortada; R002, R004 y R005 no tienen trabajo arquitectónico: la comunicacion es de STK-001, la verificación retrospectiva de BG-001 es de STK-001 fuera del proyecto y la cola humana contra los sistemas reales es la declarada en CON-027 y CON-032.

