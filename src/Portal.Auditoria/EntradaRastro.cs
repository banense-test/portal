namespace Portal.Auditoria;

/// <summary>CLS-010 EntradaRastro — la entrada uniforme del rastro (forma ADR-007).
/// Autor y marca_utc en TODAS las operaciones de la lista cerrada de NFR-003;
/// valor anterior y motivo SOLO en la corrección/inserto de fichaje (CON-008) —
/// NULL en las demás fuentes.</summary>
public sealed record EntradaRastro(
    string Operacion,
    string Entidad,
    string EntidadId,
    string Autor,
    DateTimeOffset MarcaUtc,
    string? ValorAnterior = null,
    string? Motivo = null);

/// <summary>Lista cerrada de NFR-003 — las ÚNICAS operaciones que escriben rastro.
/// Deliberadamente SIN destacar/quitar destacado: decisión del stakeholder
/// (publicar, editar y despublicar se auditan; el destacado no).</summary>
public static class OperacionesRastro
{
    public const string PublicarNoticia = "publicar_noticia";
    public const string EditarNoticia = "editar_noticia";
    public const string DespublicarNoticia = "despublicar_noticia";
    public const string AsignarCategoriaTrabajador = "asignar_categoria_trabajador";
    public const string CorregirOInsertarFichaje = "corregir_o_insertar_fichaje";

    public static IReadOnlyList<string> Todas =>
    [
        PublicarNoticia, EditarNoticia, DespublicarNoticia,
        AsignarCategoriaTrabajador, CorregirOInsertarFichaje
    ];
}
