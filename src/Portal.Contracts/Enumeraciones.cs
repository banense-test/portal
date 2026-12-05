namespace Portal.Contracts;

/// <summary>
/// Dos niveles y solo dos, derivados de un grupo de AD (SS-F-02).
/// No existe matriz de roles: el alcance la excluye.
/// </summary>
public enum NivelDePermiso
{
    Empleado = 1,
    Rrhh = 2
}

/// <summary>Entrada y salida son los dos unicos valores (FR-001).</summary>
public enum TipoDeMarca
{
    Entrada = 1,
    Salida = 2
}

/// <summary>
/// Distingue la marca que pulso el empleado de la que inserto o corrigio RRHH.
/// De aqui se deriva el estado «Corregido» de un dia sin guardarlo (SS-F-08).
/// </summary>
public enum OrigenDeMarca
{
    Empleado = 1,
    CorreccionRrhh = 2
}

/// <summary>Estado derivado de un dia, nunca persistido (CLS-013).</summary>
public enum EstadoDelDia
{
    SinMarcas = 0,
    EnProgreso = 1,
    Completo = 2,
    Corregido = 3
}

/// <summary>Categoria del trabajador. La ausencia de categoria es null, nunca cadena vacia (FR-010).</summary>
public enum CategoriaDeTrabajador
{
    TiempoCompleto = 1,
    TiempoParcial = 2,
    Contratista = 3,
    Becario = 4
}

/// <summary>Catalogo cerrado de cuatro valores, fijado por el diseno obligatorio (FR-004, CON-019).</summary>
public enum CategoriaDeNoticia
{
    General = 1,
    Rrhh = 2,
    Informatica = 3,
    Eventos = 4
}

/// <summary>
/// Cuatro acciones auditadas comunes. No son cinco ni seis: NFR-003 nombra
/// publicar, editar, despublicar y cambiar la categoria de un trabajador.
/// </summary>
public enum TipoDeAccionAuditada
{
    Publicar = 1,
    Editar = 2,
    Despublicar = 3,
    CambiarCategoria = 4
}

/// <summary>
/// Un directorio que no responde NO es un directorio sin resultados: la lista
/// vacia es una afirmacion sobre la plantilla que el portal no puede hacer
/// (SS-R-03, AC-003).
/// </summary>
public enum EstadoDelDirectorio
{
    Disponible = 1,
    Indisponible = 2
}
