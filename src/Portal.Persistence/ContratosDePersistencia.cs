using Portal.Contracts;

namespace Portal.Persistence;

/// <summary>
/// INT-006 — la unidad de trabajo. Confirma si el trabajo retorna y revierte si
/// lanza. La abre el subsistema de dominio que actua y nunca la capa visual
/// (ADR-004, SS-R-08).
/// </summary>
public interface IUnidadDeTrabajo
{
    Task<T> EjecutarAsync<T>(Func<CancellationToken, Task<T>> trabajo, CancellationToken ct = default);

    Task EjecutarAsync(Func<CancellationToken, Task> trabajo, CancellationToken ct = default);
}

/// <summary>
/// INT-007 — CLS-032.
///
/// InsertarSiNoExisteAsync encapsula el INSERT ... ON CONFLICT sobre el indice
/// unico de la clave: la idempotencia es una propiedad de la firma y no una
/// comprobacion previa del servicio (ADR-003, SS-R-04). Devuelve la marca
/// persistida, sea la insertada o la que ya existia.
/// </summary>
public interface IMarcasDeFichaje
{
    Task<MarcaDeFichaje> InsertarSiNoExisteAsync(MarcaDeFichaje marca, CancellationToken ct = default);

    Task<MarcaDeFichaje?> PorClaveAsync(Guid clave, CancellationToken ct = default);

    Task<IReadOnlyList<MarcaDeFichaje>> DelPeriodoAsync(
        IdDeAd empleado,
        DateTimeOffset desde,
        DateTimeOffset hasta,
        CancellationToken ct = default);

    /// <summary>Las marcas de un periodo para TODO el portal: es lo que sirve el informe mensual (UC-008).</summary>
    Task<IReadOnlyList<MarcaDeFichaje>> DelPeriodoCompletoAsync(
        DateTimeOffset desde,
        DateTimeOffset hasta,
        CancellationToken ct = default);

    Task<MarcaDeFichaje?> UltimaDelDiaAsync(
        IdDeAd empleado,
        DateTimeOffset desde,
        DateTimeOffset hasta,
        CancellationToken ct = default);

    Task<MarcaDeFichaje?> PorIdAsync(Guid id, CancellationToken ct = default);

    Task SustituirAsync(MarcaDeFichaje marca, CancellationToken ct = default);
}

/// <summary>
/// INT-008 — CLS-033. No hay operacion de borrado: despublicar pone
/// Publicada = false y el registro se queda para el rastro (FR-007, SS-F-10).
/// </summary>
public interface INoticiasAlmacen
{
    Task<IReadOnlyList<Noticia>> PublicadasAsync(CategoriaDeNoticia? categoria = null, CancellationToken ct = default);

    Task<Noticia?> DestacadaAsync(CancellationToken ct = default);

    Task<Noticia?> PorIdAsync(Guid id, CancellationToken ct = default);

    Task AgregarAsync(Noticia noticia, CancellationToken ct = default);

    Task GuardarAsync(Noticia noticia, CancellationToken ct = default);

    /// <summary>Deja sin bandera a toda noticia salvo la indicada: «como mucho un banner» (ADR-006, SS-U-09).</summary>
    Task RetirarDestacadoAsync(Guid? excepto, CancellationToken ct = default);
}

/// <summary>INT-009 — CLS-034. Una lectura por lote para la pagina entera del directorio.</summary>
public interface ICategoriasDelTrabajador
{
    Task<IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador>> PorEmpleadosAsync(
        IReadOnlyCollection<IdDeAd> empleados,
        CancellationToken ct = default);

    Task GuardarAsync(CategoriaDelTrabajador categoria, CancellationToken ct = default);

    Task BorrarAsync(IdDeAd empleado, CancellationToken ct = default);
}

/// <summary>
/// INT-010 — CLS-035. Los dos tipos de registro se escriben por operaciones
/// distintas: un molde unico con dos columnas anulables es el defecto que R006
/// registra y que ADR-004 evita.
/// </summary>
public interface IRegistrosDeAuditoria
{
    Task AgregarAccionAsync(RegistroDeAccion registro, CancellationToken ct = default);

    Task AgregarCorreccionDeFichajeAsync(RegistroDeCorreccionDeFichaje registro, CancellationToken ct = default);

    Task<IReadOnlyList<RegistroDeAccion>> AccionesAsync(string? elementoAfectado = null, CancellationToken ct = default);

    Task<IReadOnlyList<RegistroDeCorreccionDeFichaje>> CorreccionesAsync(Guid? marcaAfectada = null, CancellationToken ct = default);
}
