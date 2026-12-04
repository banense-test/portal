## Document Control
- **Phase:** Elaboración
- **Status:** Evaluación de la iteración Elaboración iteración 2 — el arnés se ejecuta en la CI y no alcanza el producto; la prueba de arquitectura se declara bloqueada en sus escenarios de producto y ningún requisito se declara verificado
- **Milestone Target:** LCA — no alcanzado; este documento no declara cerrado ningún hito ni ninguna iteración

[OMITTED: Test Plan — disparador §5.2 no cumplido. La condición es entrega formal, auditoría regulatoria o reporte contractual de pruebas, y ninguna se cumple: NFR-003 exige trazabilidad de auditoría de las acciones del portal, no del proceso de prueba. El Development Case fija que el alcance de prueba de cada iteración lo escribe el Iteration Plan —criterios E1 a E15— y que el resultado lo informa este documento, que es CORE. Un Test Plan duplicaría al plan y a este informe]
## Test Scope
### Misión de Evaluación — Elaboración, iteración 1

**Propósito.** Determinar si la arquitectura **se ejecuta** contra los sustitutos y sostiene los tres casos de uso arquitectónicamente significativos —UC-001, UC-003 y UC-009— con su prueba corriendo en la CI del proyecto. Es la misión que el Iteration Plan fija como objetivo O1 de la iteración, y no admite un sustituto: una arquitectura que solo se describe no retira ningún riesgo.

**Lo que la misión sí es.** Un juicio sobre un ejecutable, contra umbrales declarados, en un arnés que existe y corre. El incremento verificable de esta fase es la arquitectura moviéndose, no el documento que la describe.

**Lo que la misión no es.** No es un criterio de aceptación del producto y no sustituye a AC-001 a AC-005: tres de los cinco empiezan a verificarse aquí contra sustitutos y se verifican por completo con personas reales en el PR. Una misión de evaluación cumplida contra sustitutos no declara que el portal funcione para un empleado.

**Enfoque.** Prueba de arquitectura contra los sustitutos que el equipo controla (CON-014), con los escenarios obligatorios de toda iteración: corte de red con reintento hasta cinco minutos sin duplicado (AC-005), primer uso sin formación previa (AC-004) y medición de los dos umbrales de NFR-001. Los escenarios se escriben contra la propiedad que el componente declara hoy en el Software Architecture Document y contra la decisión que la fija —ADR-003, ADR-004, `SS-F-08`—, no contra la descripción de un registro.

**Alcance.** Los tres casos de uso que deciden la estructura, y a través de sus objetos de prueba los doce requisitos declarados y los tres NFR; los cinco criterios de aceptación con su método de evidencia y su iteración; los riesgos del Risk List que la prueba ejerce. Nada nuevo: la iteración no añade alcance y la misión no lo busca.

**Recursos.** Un solo entorno: los sustitutos más la CI del proveedor SCM. Su justificación está en «Recursos», más abajo.

**Monitorización.** El registro de issues del SCM es la fuente autoritativa de defectos y el resultado de la CI la señal de integridad del build. Este documento no mantiene un recuento paralelo de ninguno de los dos ni fija el identificador de una ejecución concreta.

```plantuml
@startuml
title Flujo de prueba de Elaboration iteracion 1 - de la mision al veredicto, con la rama de bloqueo

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Fijar la mision de la iteracion;
note right
  Arquitectura en ejecucion contra los
  sustitutos, sosteniendo UC-001, UC-003
  y UC-009. La mision se cumple o no se
  cumple: no hay porcentaje que la sustituya.
end note
:Comprobar la entrada a la ejecucion;
if (hay arbol integrado y arnes en pie?) then (no)
  :Declarar la prueba BLOQUEADA\ny nombrar la pieza que falta;
  :Escalar al rol que la produce\nen el mismo turno;
  :Veredicto: mision no cumplida\npor entrada no satisfecha;
  stop
else (si)
endif
:Comprobar que el escenario se ancla en la\npropiedad del componente y no en el estado\nde un registro ajeno;
if (el anclaje caduca?) then (si)
  :Reescribirlo contra la decision\nque fija el comportamiento;
else (no)
  :Se mantiene el anclaje;
endif
:Escribir los casos de los escenarios obligatorios;
partition "Prueba de arquitectura contra los sustitutos" {
  :UC-001 con corte de red hasta 5 minutos,\ncuatro propiedades por separado;
  :UC-009 con la atomicidad de accion y rastro\ny el rechazo sin motivo;
  :UC-003 con puesto y extension vacios\ny con AD que no responde;
  :Operacion de RRHH con nivel de empleado,\nrechazada;
}
:Contrastar cada resultado contra la mision;
if (la mision se cumple?) then (si)
  :Veredicto: incremento aceptable;
else (no)
  :Veredicto: incremento no aceptable,\ncon el objetivo incumplido nombrado;
endif
:Registrar los defectos en el registro de issues del SCM;
note right
  El recuento y el estado los mantiene el
  registro, que es su dueno. Este documento
  no lleva una segunda cuenta.
end note
:Anadir los escenarios de esta iteracion\na la regresion de la siguiente;
stop
@enduml
```

### Umbrales de aceptación por atributo de calidad

Cada umbral es el que el stakeholder declaró. Esta iteración no fija ninguno nuevo: hace medibles los que ya existen, y donde el requisito no declara cifra lo dice en lugar de inventarla.

| Atributo | Umbral declarado | Punto de medida | Qué lo invalida |
|---|---|---|---|
| NFR-001 — carga de página | Menos de 3 s en la red corporativa | En el cliente, de `navigationStart` al evento `load` (`SS-P-05`) | Medir contra un entorno que no es el corporativo, o medir la respuesta de la API en lugar de la página |
| NFR-001 — operación de fichar | Menos de 1 s | De la pulsación del botón a la confirmación renderizada, con red disponible (`SS-P-06`) | Medir el reintento contra este umbral: dura hasta cinco minutos por decisión declarada (CON-022) y declararlo fallado sería declarar fallado lo que el stakeholder ordenó |
| NFR-002 — ventana de servicio | L-V 07:00–19:00, tolerancia a fallos del parque | Del Equipo de Infraestructura (CON-016, CON-017) | Atribuir al portal una cifra de recuperación que nadie declaró |
| NFR-003 — trazabilidad de auditoría | Cinco rutas con su registro; valor anterior y motivo **solo** en la corrección de fichaje | En el rastro escrito, por acción | Un escenario que espere una fila de auditoría por pulsación de fichaje: ADR-004 y `SS-F-08` la excluyen |
| NFR-003 — origen del nivel de permiso | Dos niveles derivados del claim de grupo de un token validado | Contra el emisor de prueba, con un token ajeno al portal (ADR-007) | Aceptar una cabecera, parámetro o cookie que el cliente escriba como origen del nivel |
| AC-005 — sin pérdida ni duplicado | Cuatro propiedades separadas (`SS-R-09`) | Corte de red provocado hasta cinco minutos | Probar las cuatro en un solo escenario: un fallo compuesto no dice cuál se rompió |
| AC-003 — dato localizado | Menos de 10 s del acceso al directorio al dato | Cronómetro, contra el directorio sustituto | Que la medición la haga alguien que ya conoce la pantalla |
| SS-U-15 — capa visual | Las cuatro propiedades del diseño: contraste AA, foco visible, objetivos de 40 px, operación por teclado | Revisión de la capa visual | Abrir un hallazgo por un criterio de un estándar de accesibilidad que ningún stakeholder declaró |

**Los dos regímenes de UC-001 se miden por separado y con umbral distinto.** Con red disponible gobierna el segundo de NFR-001; con la red caída gobierna el techo de cinco minutos de CON-022. Una sola cifra para los dos obliga a declarar fallado uno de los dos, y el que se declararía fallado es el que el stakeholder pidió expresamente.

```plantuml
@startuml
title Umbrales de aceptacion por atributo de calidad y quien produce la evidencia (Elaboration iteracion 2)

hide empty members
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Atributo declarado" {
  class "NFR-001\nRendimiento" as A1
  class "NFR-002\nDisponibilidad" as A2
  class "NFR-003\nTrazabilidad de auditoria" as A3
  class "NFR-003\nOrigen del nivel de permiso" as A6
  class "AC-005\nSin perdida ni duplicado" as A4
  class "AC-003\nDato localizado" as A5
}

package "Umbral medible, declarado" {
  class "carga de pagina menor de 3 s\noperacion de fichar menor de 1 s\nen la red corporativa" as U1
  class "ventana L-V 07:00-19:00:\ndel parque, no del portal" as U2
  class "cinco rutas con su registro;\nvalor anterior y motivo SOLO en una" as U3
  class "dos niveles desde el claim de grupo\nde un token validado; sin claim,\nempleado; grupo ajeno, no escala" as U6
  class "hora del clic conservada,\nuna sola marca, reintento hasta 5 min" as U4
  class "10 s del acceso al directorio\nal dato encontrado" as U5
}

package "Quien produce la evidencia" {
  class "Tester, con cronometro\nsobre la interaccion real" as E1
  class "Equipo de Infraestructura\nCON-016, CON-017" as E2
  class "Tester, en la base\ny en el rastro" as E3
  class "Tester, contra el emisor\nde prueba, con token ajeno" as E6
  class "Tester, con corte de red\nprovocado" as E4
  class "Tester, contra el directorio\nsustituto; produccion con empleado" as E5
}

A1 --> U1
A2 --> U2
A3 --> U3
A6 --> U6
A4 --> U4
A5 --> U5

U1 --> E1
U2 --> E2
U3 --> E3
U6 --> E6
U4 --> E4
U5 --> E5

note bottom of U2
  Solo se prueba la mitad observable del portal:
  un reinicio no pierde lo confirmado, no duplica
  un fichaje y no deja un rastro a medias. Una
  cifra de recuperacion aqui seria inventada.
end note

note bottom of U3
  Cinco rutas: publicar, editar, despublicar,
  asignar la categoria y corregir o insertar un
  fichaje. La pulsacion del empleado NO produce
  registro de auditoria (ADR-004, SS-F-08).
end note

note bottom of U6
  ADR-007: la validacion del token no es
  sustituible y el emisor si. Un valor que el
  cliente escribe no resuelve nivel.
end note

note bottom of U4
  Las cuatro propiedades se prueban por separado,
  no en un solo escenario: un fallo compuesto no
  dice cual de las cuatro se rompio.
end note
@enduml
```

### Estrategia de prueba

Cinco reglas gobiernan la prueba. Ninguna es una preferencia de método: cada una deriva de una restricción declarada, de un riesgo del Risk List o de una decisión del baseline.

| Regla | Qué obliga | Origen |
|---|---|---|
| Se prueba contra sustitutos, nunca contra los sistemas reales | El emisor OIDC de prueba y el directorio de prueba son el único entorno de prueba que existe. El directorio lleva puesto y extensión vacíos desde la primera ejecución, para que R001 se manifieste de nuestro lado | CON-014, CON-015, CON-016, R001 |
| Tres escenarios son obligatorios en toda iteración | Corte de red con reintento hasta cinco minutos sin duplicado (AC-005); primer uso sin formación previa (AC-004); medición de los dos umbrales de NFR-001 | Development Case, R002, R005 |
| La regresión es acumulativa | El conjunto de una iteración incluye los escenarios de las anteriores. Un escenario que dejó de ejecutarse es un defecto que ya no se descubre | AC-005, AC-004 |
| El escenario se ancla en la propiedad del componente | Un escenario escrito contra «tal confirmación está pendiente» o contra «la CI corrió en tal ejecución» caduca sin que cambie ni el requisito ni el componente. El anclaje es la descripción del componente y la decisión que la fija —ADR-003, ADR-004, ADR-007, `SS-F-08`— | ADR-003, ADR-004, ADR-007, `SS-F-08` |
| La prueba no posee la calidad | El veredicto es sobre el incremento; la corrección es del rol que lo construyó. Un defecto se cierra cuando el escenario se reproduce, no cuando alguien lo declara resuelto | RUP, Test Manager |

**Un proyecto de prueba que compila y no referencia el producto no es un arnés.** El verde del trabajo `Pruebas` de la CI es evidencia de que hay un proyecto de prueba ejecutable; no es evidencia de que ningún escenario de UC-001, UC-003 ni UC-009 se haya ejercido. La distinción se sostiene en esta iteración y se sostendrá mientras el proyecto de prueba no alcance los módulos del producto.

**Los dos grupos de auditoría se prueban por separado, y esa separación es una prueba en sí misma.** NFR-003 exige autor y marca de tiempo para publicar, editar y despublicar una noticia y para cambiar la categoría de un trabajador, y exige **además** valor anterior y motivo solo para la corrección de un fichaje. Se escriben casos distintos para los dos grupos de modo que rellenar valor anterior donde no toca sea un fallo visible y no una comodidad.

**La ruta de fichar no escribe en el rastro de auditoría, y el escenario lo refleja.** ADR-004 declara que un fichaje normal no escribe en COMP-006 y NFR-003 no lo enumera. El escenario de UC-001 verifica la marca, su hora y su no duplicado; el de UC-009 verifica el rastro de la corrección, y es el único escenario de fichaje que lo espera.

### Riesgos del Risk List que la prueba confronta en esta iteración

Los identificadores y las magnitudes son los del Risk List y no se reenumeran aquí. **Ejercer un riesgo no es retirarlo:** un escenario convierte un riesgo en un hecho conocido, y la causa solo desaparece cuando la etapa que la produce la elimina.

| Riesgo | Cómo lo confronta la prueba | Qué no logra la prueba |
|---|---|---|
| R001 — huecos de puesto y extensión en AD | El directorio de prueba trae entradas con puesto y extensión vacíos desde la primera ejecución; el escenario exige que el campo se muestre vacío sin ocultar al compañero (`SS-U-08`) | Rellenar AD. La cobertura real de las tres oficinas es de la organización |
| R003 — cola del gate humano de CON-015 | Nada: su causa es el reloj de una validación humana fuera del equipo | No hay escenario que lo ejerza ni que lo retire |
| R004 — divergencia entre sustitutos y sistemas reales | Los valores de conexión se leen de configuración y nunca de código; el escenario de login corre contra el emisor de prueba, el de directorio contra el directorio de prueba, sin ningún valor real | Eliminar la divergencia: su causa es que el equipo no opera los sistemas reales |
| R005 — hora del fichaje sellada por el cliente | Escenario de reloj de cliente desviado, para que la magnitud del desvío sea un hecho conocido; la hora sellada debe sobrevivir al reintento | Cambiar la regla. Que la marca sea la hora del clic la fija CON-021 |
| R002 — adopción del fichaje | Escenario de primer uso sin instrucción previa, que se repite en cada iteración | Medir el 80 % sobre 200 empleados: eso se observa en producción (BG-003) |
| R009 — el arnés de prueba no está en pie | Es el riesgo cuyo disparo sigue observado: la señal que lo define es que la CI no ejerza ningún escenario del producto | No es un riesgo que la prueba ejerza: es la entrada que la prueba necesita |

```plantuml
@startuml
title Riesgo ejercido por escenario en Elaboracion iteracion 2 — ninguno declarado retirado por la prueba

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Escenarios que la mision exige" {
  component "S1 Corte de red hasta 5 min,\nreintento y clave repetida (AC-005)" as S1
  component "S2 Reloj de cliente desviado,\nhora del clic conservada" as S2
  component "S3 Directorio con puesto\ny extension vacios (AC-003)" as S3
  component "S4 Correccion de fichaje\ncon atomicidad de rastro" as S4
  component "S5 Nivel de permiso desde\nun token validado (ADR-007)" as S5
}

package "Riesgos Significant del Risk List" {
  component "R001 huecos de atributos en AD" as R1
  component "R003 cola del gate humano" as R3
  component "R004 divergencia sustituto-real" as R4
  component "R005 hora del fichaje sellada por el cliente" as R5
}

package "Riesgos que la prueba vigila" {
  component "R002 adopcion del fichaje" as R2
  component "R009 arnes de prueba no en pie" as R9
}

S1 --> R5 : ejercido
S2 --> R5 : ejercido
S1 --> R4 : ejercido
S3 --> R1 : ejercido
S3 --> R4 : ejercido
S4 --> R4 : ejercido
S5 --> R4 : ejercido

R9 ..> S1 : si falla, S1 no se ejecuta
R9 ..> S3 : si falla, S3 no se ejecuta
R9 ..> S4 : si falla, S4 no se ejecuta
R3 ..> S1 : no lo ejerce ningun escenario

note bottom of R3
  Su causa es el reloj de una validacion humana
  fuera del equipo. La prueba no lo ejerce y no lo
  retira: no hay escenario que pueda hacerlo.
end note

note bottom of R5
  Ejercido no es retirado. La regla que fija que la
  marca sea la hora del clic es declarada (CON-021):
  el escenario convierte el desvio en un hecho
  conocido, no elimina su causa.
end note

note right of R2
  Lo ejerce el escenario de primer uso sin
  instruccion previa, que se repite en cada
  iteracion.
end note

note top of R1
  La prueba solo puede demostrar que el hueco
  llega vacio hasta la pantalla. La cobertura real
  de AD es de la organizacion.
end note
@enduml
```

### Recursos

| Recurso | Qué es | Por qué es suficiente | Qué no se aporta, y por qué |
|---|---|---|---|
| Emisor OIDC de prueba | Sustituto del emisor, que el equipo controla, con sus valores en configuración; la validación del token no se sustituye (ADR-007) | Es la única forma de probar el login sin depender de la operación del sistema real (CON-014). El cliente OIDC del portal ya está registrado en Keycloak, así que la forma del login se puede contrastar cuando llegue la validación de CON-015 | Ningún entorno de identidad adicional: no hay un tercer nivel de permiso que probar (`SS-F-02`) |
| Directorio de prueba | Sustituto de AD, con los atributos declarados y entradas con puesto y extensión vacíos | Ejerce R001 del lado del equipo antes de que aparezca con datos reales | Ninguna copia del directorio real: el dato del empleado no se copia a ningún sitio (CON-012) |
| Proyecto de prueba que alcanza el producto | Arnés de ejecución; el proyecto que referencia los módulos del producto y que la CI ejecuta | Es la única forma de que el resultado de un escenario exista como evidencia: un proyecto de prueba que no referencia el producto no distingue un verde de una ausencia | Ningún entorno de preproducción: la CI no despliega (CON-008) y el portal tiene un único destino |
| Roles de prueba | Test Designer, Tester y Test Analyst, según el perfil del Iteration Plan | Un proyecto de este tamaño no necesita más: no hay prueba de tiempo real (`real-time-system = false`) ni de carga sobre un caudal no declarado | Ningún rol de prueba adicional |

**No hay cifra de gasto ni de tamaño.** CON-009 no declara presupuesto de tokens y prohíbe al equipo fijar uno; el alcance no se recorta ni se aplaza para caber en una estimación.

**Un solo entorno, y esa es la justificación.** No hay entorno de integración separado del de prueba porque no hay nada que integrar entre procesos: es una aplicación web única sobre un almacén único (ADR-001, ADR-005). Añadir entornos multiplicaría los sitios donde los sustitutos pueden divergir de los reales, que es exactamente R004.

### Las tres piezas del arnés, y el escenario que sostiene cada una

El arnés no es una comodidad de la prueba: es la condición que hace verificable el incremento de la fase. Sus tres piezas son la etapa del Integrator en el Iteration Plan, y ninguna se sustituye por una lectura del código.

```plantuml
@startuml
title Piezas del arnes de prueba de Elaboration iteracion 1 y que escenario sostiene cada una (R009, CON-014)

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6

package "Las tres piezas del arnes - etapa Integrator del Iteration Plan" {
  component "Proyecto de prueba por subsistema\nque la CI del proyecto ejecuta" as T1
  component "Emisor OIDC de prueba\nissuer, client id y secret de marcador" as T2
  component "Directorio de prueba con puesto\ny extension vacios desde la primera ejecucion" as T3
}

package "Escenarios obligatorios de la iteracion" {
  component "UC-001 corte de red,\nreintento e idempotencia (AC-005)" as S1
  component "UC-009 atomicidad de accion\ny rastro (NFR-003)" as S2
  component "UC-003 con campos vacios\ny con AD que no responde (R001)" as S3
  component "Operacion de RRHH con nivel\nde empleado, rechazada (SS-F-02)" as S4
}

package "Lo que el arnes no produce y no es su hueco" {
  component "Keycloak y AD reales\nCON-015, de Infraestructura" as EXTERNO
}

T1 --> S1
T1 --> S2
T1 --> S3
T2 --> S1
T2 --> S4
T3 --> S3

note bottom of T1
  Sin esta pieza la prueba no corre en ningun
  sitio: no basta con que exista un fichero de
  prueba, tiene que ejecutarlo la CI del proyecto.
end note

note bottom of T3
  Los huecos de puesto y extension se construyen
  en el sustituto, no se esperan del AD real:
  es lo que ejerce R001 del lado del equipo.
end note

note bottom of S4
  Se ejerce contra el emisor de prueba: un
  proveedor que confia en una cabecera del
  cliente no permite probar el rechazo.
end note

note right of EXTERNO
  Su disponibilidad y su configuracion son de
  Infraestructura y no se registran como riesgo
  de este proyecto (CON-016). Lo que se prueba
  es que cada caso de uso funcione contra el
  sustituto.
end note
@enduml
```

### Misión de Evaluación — Elaboración, iteración 2

**Propósito.** Determinar si la arquitectura **se ejecuta** contra los sustitutos y sostiene los tres casos de uso arquitectónicamente significativos —UC-001, UC-003 y UC-009— con su prueba corriendo en la CI del proyecto. Es el objetivo O3 del Iteration Plan y el criterio de salida E3; no admite sustituto, porque una arquitectura que solo se describe no retira ningún riesgo.

**Lo que la misión sí es.** Un juicio sobre un ejecutable, contra umbrales declarados, en un arnés que alcanza el producto. El incremento verificable de esta fase es la arquitectura moviéndose, no el documento que la describe.

**Lo que la misión no es.** No es un criterio de aceptación del producto y no sustituye a AC-001 a AC-005: tres de los cinco se empiezan a verificar aquí contra sustitutos y se verifican por completo con personas reales en la producción. Una misión de evaluación cumplida contra sustitutos no declara que el portal funcione para un empleado.

**Enfoque.** Prueba de arquitectura contra los sustitutos que el equipo controla (CON-014), con los escenarios obligatorios de toda iteración: corte de red con reintento hasta cinco minutos sin duplicado (AC-005), primer uso sin formación previa (AC-004) y medición de los dos umbrales de NFR-001. Los escenarios se escriben contra la propiedad que el componente declara hoy en el Software Architecture Document y contra la decisión que la fija —ADR-003, ADR-004, ADR-007, `SS-F-08`—, no contra la descripción de un registro.

**Alcance.** Los tres casos de uso que deciden la estructura, y a través de sus objetos de prueba los doce requisitos declarados y los tres NFR; los cinco criterios de aceptación con su método de evidencia y su iteración; los riesgos del Risk List que la prueba ejerce. Nada nuevo: la iteración no añade alcance y la misión no lo busca.

**Recursos.** Un solo entorno: los sustitutos más la CI del proveedor SCM. Su justificación está en «Recursos», más abajo.

**Monitorización.** El registro de issues del SCM es la fuente autoritativa de defectos y el resultado de la CI la señal de integridad del build. Este documento no mantiene un recuento paralelo de ninguno de los dos ni fija el identificador de una ejecución concreta.

```plantuml
@startuml
title Flujo de prueba de Elaboracion iteracion 2 - de la mision al veredicto

skinparam ActivityBackgroundColor #F5F5F5
skinparam ActivityDiamondBackgroundColor #FDF6E3
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6

start
:Fijar la mision de la iteracion;
note right
  La arquitectura se ejecuta contra los
  sustitutos y sostiene UC-001, UC-003
  y UC-009, con la prueba corriendo en
  la CI del proyecto. La mision se cumple
  o no se cumple: no hay porcentaje que
  la sustituya.
end note
:Comprobar la entrada a la ejecucion;
if (el arnes alcanza el producto?) then (no)
  :Declarar BLOQUEADA la parte\nno ejecutable, con su causa;
  :Nombrar la pieza que falta y su dueno;
else (si)
  :Ejecutar los escenarios\ncontra los sustitutos;
endif
:Contrastar cada resultado contra la mision;
if (AC-005 se ejerce en sus\ncuatro propiedades?) then (si)
  :Registrar el resultado\npropiedad por propiedad;
else (no)
  :Declarar AC-005 no evaluable\ncomo criterio de la fase;
endif
:Registrar los defectos en el\nregistro de issues del SCM;
note right
  El recuento y el estado los mantiene el
  registro, que es su dueno. Este documento
  no lleva una segunda cuenta.
end note
:Producir el veredicto de la mision;
stop
@enduml
```

### Las piezas del arnés, y qué escenario sostiene cada una

El arnés no es una comodidad de la prueba: es la condición que hace verificable el incremento de la fase y el criterio de salida E2. Sus piezas son la etapa del Integrator en el Iteration Plan, y ninguna se sustituye por una lectura del código.

```plantuml
@startuml
title Arnes de prueba en main - que pieza alcanza el producto y cual no

skinparam componentStyle rectangle
skinparam shadowing false
skinparam packageStyle rectangle
skinparam noteBackgroundColor #FFFBE6
skinparam componentBackgroundColor #F5F5F5

package "Lo que existe en el arbol integrado" {
  component "tests/Portal.Harness\nIsTestProject = true\nreferencias: xunit, Test.Sdk, runner" as HAR
  component ".github/workflows/ci.yml\ntrabajo Pruebas\ndotnet test por proyecto" as CI
}

package "Lo que el arnes necesita alcanzar" {
  component "Portal.Clockings  «COMP-004»\nUC-001, AC-005" as CLO
  component "Portal.Directory  «COMP-003»\nUC-003, R001" as DIR
  component "Portal.Audit  «COMP-006»\nUC-009, NFR-003" as AUD
  component "Portal.Web  «COMP-001»\ncola de reintento, CLS-008" as WEB
}

package "Lo que el plan exige y no existe" {
  component "tests/Portal.Tests\nel proyecto que referencia el producto" as TES
  component "Emisor OIDC de prueba\nOidc:Authority configurable" as OIDC
  component "Directorio de prueba\ncon puesto y extension vacios" as SUST
}

CI --> HAR : ejecuta, y falla si no hay proyecto
HAR ..> TES : no lo sustituye
TES --> CLO : es la unica via de ejecucion
TES --> DIR : es la unica via de ejecucion
TES --> AUD : es la unica via de ejecucion
TES --> WEB : es la unica via de ejecucion
OIDC --> WEB : login y nivel de permiso
SUST --> DIR : huecos de R001

note bottom of HAR
  El proyecto compila y ejecuta cero pruebas:
  no referencia ningun modulo del producto.
  Su verde no es evidencia de ningun escenario
  de UC-001, UC-003 ni UC-009.
end note

note bottom of CI
  El trabajo falla cuando no encuentra proyecto
  de prueba, que es la condicion que fija
  Issue #3. Una senal interpretable no crea
  la cobertura.
end note

note right of TES
  Su ausencia es la pieza que falta, y la nombra
  Issue #5. Sin ella, AC-005 no es ejecutable
  aunque el arbol compile y la CI este en verde.
end note
@enduml
```

## Test Summary
### Lo que se ha ejecutado en esta iteración

**Ningún escenario de producto. La entrada a la ejecución mejora y no se completa, y la diferencia entre las dos cosas es el contenido de esta sección.**

Tres hechos del árbol integrado, comprobados en esta pasada y no heredados de una iteración anterior:

| Hecho | Cómo se comprueba | Qué consecuencia tiene para la prueba |
|---|---|---|
| El trabajo `Pruebas` de la CI ya no informa de éxito sin ejecutar prueba: la rama de cero proyectos falla con `exit 1` y el trabajo recorre los proyectos de `tests/` con `dotnet test` | Lectura de `.github/workflows/ci.yml`, trabajo `pruebas` | La señal de integridad del build ya distingue «las pruebas pasan» de «no hay pruebas»: es la condición que `Issue #3` fija y lo que el criterio E2 pide de la CI |
| Existe un proyecto de prueba en `tests/Portal.Harness` que la CI ejecuta, con `IsTestProject` declarado y los paquetes de xunit, Test SDK y runner | Lectura de `tests/Portal.Harness/Portal.Harness.csproj`: **no declara ninguna referencia de proyecto** | El proyecto compila y se ejecuta; no alcanza ningún módulo del producto, así que ningún escenario de UC-001, UC-003 ni UC-009 puede ejercerse a través de él. Su verde acredita que el arnés se ejecuta, no que algo del portal se haya probado |
| `tests/Portal.Tests` —el proyecto que referencia los módulos del producto— no existe en el árbol | Consulta del fichero en la rama por defecto: el repositorio no tiene nada en esa ruta | Es la pieza que `Issue #5` nombra y sin ella `AC-005` no es ejecutable aunque el árbol compile y la CI esté en verde |

**El resultado de la CI sobre `main` es un verde de build y de arnés, y se cita como eso y nada más.** Un verde sobre un árbol cuyo único proyecto de prueba no referencia el producto no dice que UC-001 funcione: dice que el árbol compila y que el trabajo `Pruebas` tiene algo que ejecutar.

**Consecuencia declarada:** no existe ninguna prueba automatizada que ejerza un escenario de producto, y por eso este informe no reporta tasa de éxito, ni recuento de casos, ni porcentaje de cobertura. Una tasa calculada sobre cero escenarios ejercidos no es un cero: es una ausencia.

```plantuml
@startuml
title Estado de ejecucion de los tres casos de uso significativos en Elaboracion iteracion 2

hide empty description
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

state "UC-001 Fichar entrada y salida" as UC1 {
  [*] --> SinProyectoQueAlcance
  SinProyectoQueAlcance : tests/Portal.Harness compila
  SinProyectoQueAlcance : no referencia Portal.Clockings
  SinProyectoQueAlcance --> BloqueadoEscenario
  BloqueadoEscenario : AC-005 no evaluable
  BloqueadoEscenario : sin proyecto que alcance el producto
}

state "UC-003 Buscar companeros" as UC3 {
  [*] --> SoloSustitutoSinArnes
  SoloSustitutoSinArnes : el directorio de prueba no existe
  SoloSustitutoSinArnes --> BloqueadoEscenario
}

state "UC-009 Corregir o insertar fichajes" as UC9 {
  [*] --> DependeDeIdentidad
  DependeDeIdentidad : el nivel de permiso
  DependeDeIdentidad : exige token validado (ADR-007)
  DependeDeIdentidad --> BloqueadoEscenario
}

state "Veredicto de la mision" as V {
  ejecutados : 0 de 3
  criterio_E3 : no cumplido
  criterio_E2 : parcial
}

UC1 --> V
UC3 --> V
UC9 --> V

note bottom of V
  Ningun escenario de producto se ha ejercido.
  El verde de la CI prueba que hay un proyecto
  de prueba ejecutable, no que un escenario
  del producto haya corrido.
end note
@enduml
```

### Los cinco criterios de aceptación y la evidencia que los cierra

La iteración en que cada criterio se verifica la fija el Iteration Plan y no se repite aquí. Lo que esta sección añade es **cómo se produce la evidencia, quién la produce y si esta iteración la ha producido**.

| AC | Método de la evidencia | Quién la produce | Estado en esta iteración |
|---|---|---|---|
| AC-001 | Recorrido de UC-001 de entrada a salida sin intervención de nadie del proyecto, contra los sustitutos | Tester, con el escenario escrito | **No verificado.** El escenario no es ejecutable: el proyecto de prueba no alcanza `Portal.Clockings` |
| AC-002 | UC-005 ejecutado de principio a fin sin que ningún rol del proyecto toque la pantalla | Tester, con el actor «RRHH» | **No verificable en esta fase:** UC-005 se implementa en Construction |
| AC-003 | Medición de `SS-P-03`: del acceso al directorio al dato encontrado, cronometrada | Tester; en producción, con un empleado real | **No verificado.** El directorio de prueba no existe |
| AC-004 | Escenario de primer uso sin instrucción previa, en la prueba de cada iteración (`SS-U-10`) | Tester | **No verificado.** El escenario se escribe; la cifra sobre 200 empleados se observa en producción |
| AC-005 | Corte de red provocado hasta cinco minutos; las cuatro propiedades de `SS-R-09` por separado | Tester | **No verificado y no evaluable.** Es el escenario central de la fase y depende de la pieza que `Issue #5` nombra |

**AC-004 y AC-005 no se miden una vez: se repiten en cada iteración.** Son los dos únicos criterios cuyo incumplimiento es acumulativo y silencioso —R002 y R005 se degradan sin hacer ruido— y por eso el Development Case los hace obligatorios en toda iteración.

**Ninguno de los cinco se ha verificado en esta iteración.** El informe no convierte una ausencia de ejecución en una cifra ni en un aprobado tácito.

**BG-001 no es verificable y el esfuerzo de prueba no lo intenta.** El stakeholder declara el objetivo del 50 % y declara a la vez que no hay línea base sobre la que medirlo. BG-002 es observable —ningún fichaje nuevo se registra fuera del portal— pero se observa en producción a lo largo del tiempo. BG-003 se observa sobre 200 empleados durante tres meses, igualmente fuera de la prueba.

### Objeto de prueba de cada requisito declarado

Para cada requisito se nombra el elemento del baseline que responde por él, el escenario que lo ejerce y el sustituto contra el que se ejecuta. El elemento procede de la tabla de trazabilidad del Software Architecture Document y se cita tal como está registrado allí.

Los quince objetos de prueba se contrastan contra la propiedad que el Software Architecture Document declara hoy de cada componente y contra la decisión que la fija —ADR-003, ADR-004, ADR-007, `SS-F-08`—, no contra una frase sobre el estado de un registro. Ninguna fila cita un componente cuyo comportamiento declarado no esté sostenido por una de esas decisiones.

| Requisito | Responde | Escenario que lo ejerce | ¿Objeto de prueba completo? |
|---|---|---|---|
| FR-001 | COMP-004 (`SEQ-001`, `ACL-011`) | Recorrido de entrada y salida con confirmación e histórico del mes en curso. Verifica la marca y su hora; no espera fila de auditoría por pulsación | Sí |
| FR-002 | COMP-004 | CSV del mes natural completo en hora local de Europe/Madrid, abierto en herramienta de hoja de cálculo | Sí |
| FR-003 | COMP-004, COMP-006 (`SEQ-003`, `ACL-010`) | Corrección e inserción con autor, marca del acto, valor anterior y motivo; rechazo con motivo vacío. Aquí sí hay fila de rastro, y es el único escenario de fichaje que la espera | Sí |
| FR-004 | COMP-005 | Noticias ordenadas por fecha, filtro por las cuatro categorías y banner de la destacada | Sí |
| FR-005 | COMP-005, COMP-006 | Publicación con los cuatro campos, con autor y marca de tiempo en el rastro | Sí |
| FR-006 | COMP-005, COMP-006 | Cada edición deja su propio registro: el rastro conserva lo que la gente leyó | Sí |
| FR-007 | COMP-005, COMP-006 | Despublicar oculta y la fila no se borra | Sí |
| FR-008 | COMP-005 | Destacar al publicar y al editar, quitar el destacado y dejar ninguna; y que marcar una sustituya a la anterior | Sí |
| FR-009 | COMP-003 (`SEQ-002`, `ACL-008`) | Búsqueda por nombre, departamento y oficina, más el filtro por categoría que añade el diseño (CON-019) | Sí |
| FR-010 | COMP-003, COMP-006 | Asignar, cambiar y dejar vacía la categoría; la escritura va a la base del portal y no a AD, y un identificador que no resuelve en el directorio se rechaza sin escribir (`Issue #7`) | Sí |
| FR-011 | COMP-004 | Corte de red, reintento con la misma clave hasta cinco minutos, misma hora sellada y una sola marca | Sí |
| FR-012 | COMP-001, COMP-003, COMP-005 | Aviso de «sin conexión» en directorio y noticias, distinto de «sin resultados» (`SS-U-13`); y lo contrario: nada se guarda en el cliente fuera de la pulsación pendiente (`SS-D-09`) | Sí |
| NFR-001 | COMP-004 | Medición de extremo a extremo en la interacción real, con los dos umbrales declarados y el reintento fuera de ellos | Sí |
| NFR-002 | COMP-001, COMP-006 | Que una caída a mitad de operación no pierda lo confirmado, no duplique un fichaje ni deje un rastro a medias | **Parcial** — solo la mitad del portal |
| NFR-003 | COMP-006 | Los dos grupos de campos probados por separado; valor anterior o motivo donde no tocan es un defecto | Sí |
| CON-004 · ADR-007 | COMP-002, COMP-001 | Token validado por firma, emisor, **audiencia** y caducidad; nivel desde el claim de grupo; sin claim, empleado; grupo no reconocido, no escala; sin token, se desafía. Un token emitido para otro cliente del realm se rechaza | Sí |

**Las dos ausencias, explicitadas y no rellenadas.**

**NFR-002 solo es verificable en su mitad del portal.** La ventana de servicio de lunes a viernes de 7:00 a 19:00 y la tolerancia a fallos del parque las responde el Equipo de Infraestructura y no son de este proyecto (CON-016). La prueba apunta a COMP-001 y COMP-006, que responden por la mitad observable: sin estado entre peticiones, y acción auditada y rastro escritos en la misma transacción. Ni una arista ni la otra prometen un objetivo de recuperación ni un nivel de redundancia, porque NFR-002 no los declara.

**FR-012 tiene tres componentes y no uno**, porque el aviso de «sin conexión» aparece en dos casos de uso con UI distinta y la restricción que lo hace posible —no guardar nada en el cliente— es una propiedad del borde web. Los tres se ejercen con el mismo escenario y se enuncian así para que ninguno quede sin dueño de prueba.

### Por qué el escenario de FR-001 no espera una fila de auditoría

Es la única fila que se aparta de la lectura ingenua de su requisito, y no porque el requisito haya cambiado: **ADR-004 declara que un fichaje normal no escribe en COMP-006**, y NFR-003 no enumera el fichaje entre las acciones que exigen rastro. Un escenario de FR-001 que esperase una fila de auditoría estaría exigiendo algo que ningún requisito declarado pide, y su fallo sería un defecto inventado por la prueba.

Lo que el escenario de FR-001 verifica es lo que el requisito declara: que la marca queda registrada con la hora del botón, que el histórico del mes en curso la muestra y que no se duplica. El rastro de la ruta de fichar se verifica donde NFR-003 lo pide —en la corrección e inserción de RRHH, escenario de FR-003— y en ningún otro sitio.

## Defects and Incidents
### Fuente autoritativa

El registro de issues del SCM es la fuente única de defectos, con las etiquetas de `docs/CONTRIBUTING.md` §2 (`nature:defect`, `severity:*`, `priority:*`, `assigned:<rol>`). Este documento no mantiene ningún recuento paralelo: un recuento en dos sitios deja de coincidir el día en que alguien cierra una issue.

### Defectos

**No hay ninguno registrado por este esfuerzo de prueba, y no es un indicador de calidad.** Ningún escenario de producto se ha ejecutado, así que no ha habido ocasión de observar una desviación. Un registro de defectos vacío sobre cero escenarios ejercidos mide la ausencia de pruebas, no la ausencia de defectos, y este informe no lo presenta como buena noticia.

Los hallazgos que las revisiones registran contra los artefactos no son defectos de este esfuerzo de prueba: son defectos de contenido de los documentos que los contienen, tienen dueño distinto y se cierran en el ledger de hallazgos. Este documento no declara el estado de ninguno de ellos; los cita por su clave cuando su contenido condiciona un escenario, y el estado lo mantiene el ledger.

### Incidencias

**Dos incidencias condicionan la ejecución de esta iteración**, y las dos constan en el registro de issues del SCM: `Issue #5` nombra la pieza del arnés que falta y `Issue #4` la frontera de identidad. Su estado lo mantiene el registro y este informe no lo declara.

**Las cuatro piezas del arnés, con su dueño.** Una está en pie y tres no; por eso la prueba de esta iteración no ha ejercido ningún escenario de producto. Ninguna se levanta aquí: se nombran para que el rol que las produce las vea.

| Pieza | Estado que la prueba necesita | Estado observado | Quién lo resuelve | Escenario que desbloquea |
|---|---|---|---|---|
| Trabajo `Pruebas` de la CI que falla sin ejecutar prueba | Fallar o dejar de declararse como evidencia | **En pie.** La rama de cero proyectos termina con `exit 1` y nombra la pieza que falta (`Issue #3`) | Integrator | — |
| Proyecto de prueba que alcance los módulos del producto | Un proyecto que referencie `Portal.Clockings`, `Portal.Directory`, `Portal.Audit` y `Portal.Web` | **No existe.** `tests/Portal.Harness` se ejecuta y no referencia ningún módulo del producto; `tests/Portal.Tests` no está en el árbol | Implementer, con el Code Reviewer cerrando la puerta de revisión (`Issue #5`) | UC-001, UC-003 y UC-009 |
| Emisor OIDC de prueba | Existir y responder, con `Oidc:Authority` en configuración (CON-014, ADR-007) | **No existe en el árbol** | Integrator, con el Implementer | UC-001 y el rechazo de una operación de RRHH desde nivel de empleado |
| Directorio de prueba con huecos de puesto y extensión | Existir con esos huecos desde la primera ejecución (R001) | **No existe en el árbol** | Integrator, con el Implementer | UC-003 |

**Ninguna de las cuatro se declara como riesgo nuevo.** R009 ya las cubre y su contingencia es exactamente la que este informe aplica: declarar la prueba bloqueada y escalar en el mismo turno.

**Lo que ha cambiado y lo que no, para que no se lea como progreso de la prueba.** La corrección de `Issue #3` convierte el verde de la CI en una señal interpretable, y eso es un avance real del arnés: antes, un trabajo llamado `Pruebas` podía estar en verde sin ejecutar nada. Lo que no ha cambiado es la cobertura: el proyecto que se ejecuta no toca el producto, así que el verde de hoy acredita que el arnés corre y no que el portal funcione.

### Ciclo de vida de un defecto

Un defecto tiene estados y transiciones, y el estado vive en el registro del SCM, no en la prosa de este documento.

```plantuml
@startuml
title Ciclo de vida de un defecto - del hallazgo al cierre, y quien cierra cada transicion

hide empty description
skinparam shadowing false
skinparam noteBackgroundColor #FFFBE6
skinparam state {
  BackgroundColor #F5F5F5
  BorderColor #666666
}

[*] --> Detectado : el Tester observa una desviacion\nde lo declarado al ejecutar un escenario
Detectado : issue en el registro del SCM con nature:defect y severidad declarada
Detectado --> Triado : el Change Control Manager le asigna prioridad
Triado --> EnCurso : assigned al rol que lo corrige
Triado --> Rechazado : no es un defecto sino alcance no declarado
Rechazado : issue cerrada con su motivo
EnCurso --> EnVerificacion : el rol entrega el cambio con la CI en verde
EnVerificacion --> Cerrado : el Tester reproduce el escenario y pasa
EnVerificacion --> EnCurso : el escenario sigue fallando
Cerrado --> Reabierto : la regresion lo vuelve a poner en rojo
Reabierto --> EnCurso : se retoma el mismo issue
Cerrado --> [*]
Rechazado --> [*]

note right of Detectado
  Un defecto observado en la prueba se
  registra en el registro del SCM, que es
  su unico dueno. El informe de prueba lo
  cita por su clave y no lo cuenta.
end note

note bottom of EnVerificacion
  Cierra el Tester que reproduce el escenario,
  no quien implemento el cambio.
end note

note bottom of Reabierto
  Se reabre el mismo issue, no se abre uno nuevo:
  la regresion corre en cada iteracion.
end note
@enduml
```

## Conclusions
### Veredicto sobre la Misión de Evaluación

**Misión no cumplida. La prueba de arquitectura no ha ejercido ningún escenario de producto, y la causa está declarada.**

| Objetivo de la misión | Veredicto | Evidencia |
|---|---|---|
| Establecer el alcance de prueba de Elaboración It-2 y sus umbrales | Cumplido | Los ocho umbrales de «Umbrales de aceptación», cada uno con su punto de medida y lo que lo invalida, todos derivados de NFR-001, NFR-002, NFR-003, CON-004, AC-003, AC-005 y `SS-U-15` |
| Nombrar el objeto de prueba de cada requisito declarado | Cumplido | «Objeto de prueba de cada requisito declarado»: dieciséis filas, cada una con el componente que responde y el escenario que lo ejerce |
| Fijar qué riesgos confronta la prueba y cuáles no puede | Cumplido | Tabla de riesgos con lo que la prueba logra y lo que no; R003 declarado fuera del alcance de cualquier escenario |
| Nombrar las piezas del arnés y el escenario que sostiene cada una | Cumplido | «Las cuatro piezas del arnés», con una en pie y tres sin levantar, cada una con su dueño |
| Determinar si la arquitectura se ejecuta y sostiene UC-001, UC-003 y UC-009 | **No cumplido — bloqueado** | Cero escenarios de producto ejercidos: `tests/Portal.Harness` no referencia ningún módulo del producto y `tests/Portal.Tests` no existe |
| Verificar AC-001, AC-003 y AC-005 contra los sustitutos | **No cumplido — bloqueado** | Ninguno de los cinco criterios se ha verificado, y el informe no declara verificado ninguno |
| Ejercer R001, R002, R004 y R005 contra un escenario | **No cumplido — bloqueado** | Los escenarios están escritos y el arnés no los puede correr; los cuatro riesgos siguen declarados y sin confrontar |
| Declarar las ausencias en lugar de rellenarlas | Cumplido | NFR-002 solo en su mitad del portal; BG-001 fuera del esfuerzo de prueba; ninguna cifra de cobertura ni de éxito |

### Qué significa para la iteración y para el hito LCA

**La disciplina de prueba no aporta evidencia de aceptación a esta iteración, y lo dice en lugar de compensarlo.** De los criterios de salida que el Iteration Plan fija, este informe se pronuncia sobre seis:

| Criterio | Qué dice este informe |
|---|---|
| E2 — el arnés está en pie y la CI ejecuta la prueba | **Parcial.** La CI ejecuta y falla cuando no hay proyecto con qué ejecutar (`Issue #3` corregida en el flujo), pero el proyecto que se ejecuta no referencia el producto y dos de las tres piezas que E2 nombra —emisor OIDC de prueba y directorio de prueba— no existen en el árbol |
| E3 — la arquitectura se ejecuta y sostiene los tres casos de uso | **No cumplido.** Ningún escenario de producto se ha ejercido, así que el criterio no se puede evaluar |
| E5 — las cuatro propiedades de AC-005 verificadas, cada una por separado | **No cumplido.** AC-005 no es evaluable mientras el proyecto de prueba no alcance la cola de reintento |
| E4 — los cuatro riesgos Significant ejercidos, ninguno declarado retirado | **Cumplido en la única mitad que la prueba puede sostener: ninguno se declara retirado.** Ninguno se ha ejercido |
| E10 — todo defecto de prueba se ha observado ejecutando, y solo hay tasa si hubo ejecuciones | **Cumplido.** No hay defectos declarados y no se reporta tasa alguna |
| E12 — ninguna cifra en una unidad que este sistema no mide | **Cumplido.** Este informe no declara esfuerzo, coste ni fecha |

**Lo que este documento no dice, y no dirá hasta que haya ejecución:** que el producto sea correcto, que cumpla NFR-001, o que AC-001 a AC-005 estén satisfechos. El hito LCA no se alcanza ni se cierra aquí; el veredicto es del ReviewCoordinator.

**Los otros criterios no son de esta disciplina y este informe no los evalúa.** E1, E6, E7, E8, E9, E11, E13, E14 y E15 tienen otros dueños y su estado consta en sus artefactos; un informe de prueba que los declarara cerrados estaría afirmando lo que no ha inspeccionado.

**R002 es del esfuerzo de prueba y sigue ejercido, no retirado.** La adopción del fichaje se ejerce con el escenario de primer uso sin formación previa, que se repite en cada iteración. Ningún escenario se ha corrido, así que el riesgo está declarado y sin confrontar.

```plantuml
@startuml
title Cumplimiento de los criterios de salida que la prueba evalua - Elaboracion iteracion 2

hide empty members
skinparam shadowing false
skinparam packageStyle rectangle
skinparam classBackgroundColor #F5F5F5
skinparam noteBackgroundColor #FFFBE6

package "SOSTENIDOS" {
  class "E2 arnes en pie y CI ejecuta\nPARCIAL: la CI ejecuta y falla\nsin proyecto; el proyecto\nejecutado no alcanza el producto" as E2
  class "E4 riesgos ejercidos y\nninguno declarado retirado\nCUMPLIDO EN LA PARTE\nDE NO RETIRAR" as E4
  class "E10 ningun defecto inventado\nsin ejecucion\nCUMPLIDO" as E10
  class "E12 ninguna cifra en unidad\nque el sistema no mide\nCUMPLIDO" as E12
}

package "NO CUMPLIDOS" {
  class "E3 la arquitectura se ejecuta\ny sostiene UC-001, UC-003 y UC-009\nNO CUMPLIDO: cero escenarios\nde producto ejercidos" as E3
  class "E5 las cuatro propiedades\nde AC-005 verificadas\nNO CUMPLIDO: AC-005\nno evaluable" as E5
}

package "DEPENDEN DE OTRO DUENO" {
  class "E6 nivel de permiso desde\ntoken validado (ADR-007)\nImplementer" as E6
  class "E7 grafo de modulos y CON-019\nImplementer" as E7
  class "E8 primera etiqueta\nde linea base\nIntegrator y CM" as E8
  class "E1 ledger cerrado\ncada rol dueno" as E1
}

class "VEREDICTO DE ESTA DISCIPLINA" as V {
  mision : NO CUMPLIDA
  escenarios_de_producto : 0
  tasa_de_exito : no se reporta
  criterio_E3 : no cumplido
  hito_LCA : no alcanzado
}

E2 --> V
E3 --> V
E5 --> V
E10 --> V
E12 --> V
E6 ..> V : no depende de la prueba
E7 ..> V : no depende de la prueba
E8 ..> V : no depende de la prueba
E1 ..> V : no depende de la prueba

note bottom of E3
  La prueba no puede cumplir este criterio sola:
  necesita el proyecto de prueba que alcance el
  producto, el emisor OIDC de prueba y el
  directorio de prueba.
end note

note bottom of V
  Una mision no cumplida por entrada no satisfecha
  se declara, no se compensa con una lectura del
  codigo: SS-R-09 lo prohibe.
end note
@enduml
```

### Qué consume la iteración siguiente

1. **Un proyecto de prueba que alcance el producto, y es la única pieza que desbloquea todo lo demás.** Mientras el proyecto que la CI ejecuta no referencie `Portal.Clockings`, `Portal.Directory`, `Portal.Audit` y `Portal.Web`, este informe volverá a declarar la misma ausencia. Su dueño y su condición están en `Issue #5`.
2. **El emisor OIDC de prueba y el directorio de prueba con huecos.** Son las otras dos piezas que E2 nombra y de las que depende que UC-001, UC-003 y el rechazo por nivel se puedan ejercer.
3. **La cola de reintento tiene que ser ejecutable antes que cualquier otro escenario.** Es el mecanismo entero de AC-005 y es la única evidencia posible de sus cuatro propiedades.
4. **Los cinco escenarios de esta iteración entran en la regresión de la siguiente.** La regresión se nombra por escenario, no por caso de uso: cuando un escenario deja de ejecutarse, nadie se entera.
5. **Las cuatro propiedades de AC-005 se prueban por separado.** Un fallo compuesto no dice cuál de las cuatro se rompió, y tres de ellas se degradan en silencio.
6. **El nivel de permiso se prueba con un token emitido para otro cliente del realm.** Es la propiedad que ADR-007 declara y la que convierte el nivel en algo observado y no en algo declarado.
7. **La capa visual se verifica contra las cuatro propiedades de `SS-U-15` y nada más.** No se abre un hallazgo por un criterio de un estándar de accesibilidad que ningún stakeholder declaró.
8. **NFR-002 se prueba solo en la mitad de COMP-001 y COMP-006.** La ventana de servicio es del parque; incluirla fabricaría un criterio que nadie declaró.

