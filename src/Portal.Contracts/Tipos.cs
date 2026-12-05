namespace Portal.Contracts;

// ---------------------------------------------------------------------------
// Tipos que cruzan una frontera. Viven en Portal.Contracts porque una interfaz
// de subsistema o de persistencia los nombra en su firma; si vivieran en el
// modulo de dominio que los produce, el grafo de modulos tendria un ciclo
// dominio <-> persistencia y la regla 5 del SAD dejaria de ser compilable.
//
// Ninguno de estos tipos es un tipo de dominio: el intermedio con el que COMP-004
// compone un dia —DiaDeFichaje— no aparece aqui, y vive en Portal.Clockings
// (ADR-008, regla 2 del SAD).
// ---------------------------------------------------------------------------

/// <summary>
/// La marca de una pulsacion (CLS-046, ACL-012).
///
/// InstantePulsacion es absoluto: es lo unico que deja distinguibles las dos
/// marcas de la hora repetida de octubre (R007, ADR-003).
/// ClaveIdempotencia es la de ESTA pulsacion, no la del empleado, y su indice
/// unico es el arbitro del reintento (R005, AC-005).
/// </summary>
public sealed record MarcaDeFichaje(
    Guid Id,
    IdDeAd Empleado,
    TipoDeMarca Tipo,
    DateTimeOffset InstantePulsacion,
    DateOnly FechaLocal,
    Guid ClaveIdempotencia,
    OrigenDeMarca Origen);

/// <summary>
/// El dia tal como lo consume la capa visual (ADR-008).
///
/// Llega RENDIDO: la fecha, la entrada y la salida en hora local de Europe/Madrid,
/// el estado como texto, y el boton con su tipo, su texto y su clase ya resueltos.
/// Ningun miembro es un tipo de dominio y ninguno es un instante absoluto, de modo
/// que la pagina selecciona el control y no calcula nada — ni el boton, ni la
/// conversion horaria, ni el estado (regla 1 del SAD, SS-U-06).
///
/// Los tres miembros del boton son nulos cuando la jornada ya tiene las dos
/// marcas: no hay boton que dibujar, y esa es la unica lectura de «ninguno».
/// </summary>
public sealed record DiaPresentable(
    DateOnly Fecha,
    string Entrada,
    string Salida,
    string Estado,
    string? TipoDeBoton,
    string? TextoDelBoton,
    string? ClaseDelBoton);

/// <summary>La ventana de un mes natural (FR-002).</summary>
public readonly record struct PeriodoMensual
{
    private PeriodoMensual(int anio, int mes)
    {
        Anio = anio;
        Mes = mes;
    }

    public int Anio { get; }

    public int Mes { get; }

    public static PeriodoMensual De(int anio, int mes)
    {
        if (anio is < 2000 or > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(anio), "El anio queda fuera del rango admitido.");
        }

        if (mes is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(mes), "El mes debe estar entre 1 y 12.");
        }

        return new PeriodoMensual(anio, mes);
    }

    public override string ToString() => $"{Anio:D4}-{Mes:D2}";
}

/// <summary>
/// Los bordes del mes en Europe/Madrid. Se calculan alli y no en UTC: un borde
/// en UTC pierde o duplica marcas en la ultima hora del mes (SS-R-07).
/// </summary>
public readonly record struct VentanaDelPeriodo(DateTimeOffset Desde, DateTimeOffset Hasta);

/// <summary>
/// Lo que RRHH escribe al corregir: fecha y hora LOCAL, no un instante.
/// RRHH escribe «las 16:52 del 18 de junio», no un punto absoluto, y el servicio
/// lo compone contra Europe/Madrid en un solo sitio (CLS-011).
///
/// Motivo no es anulable y no admite blanco: una correccion sin motivo no es
/// representable, asi que el rechazo de UC-009 empieza en el tipo y no en una
/// comprobacion que alguien puede olvidar (NFR-003, R006).
/// </summary>
public sealed record CorreccionDeFichaje
{
    public CorreccionDeFichaje(
        TipoDeMarca tipo,
        DateOnly fechaLocal,
        TimeOnly horaLocal,
        string motivo,
        Guid? marcaId = null)
    {
        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new MotivoRequeridoException();
        }

        Tipo = tipo;
        FechaLocal = fechaLocal;
        HoraLocal = horaLocal;
        Motivo = motivo.Trim();
        MarcaId = marcaId;
    }

    public TipoDeMarca Tipo { get; }

    public DateOnly FechaLocal { get; }

    public TimeOnly HoraLocal { get; }

    public string Motivo { get; }

    public Guid? MarcaId { get; }
}

/// <summary>
/// Resultado de fichar. EsReintento es true cuando la clave ya existia: es
/// respuesta correcta, no error. HoraLocal viene rendida por el subsistema, que
/// es el unico que convierte: la pagina la imprime y no la calcula (ADR-008).
/// </summary>
public sealed record ResultadoDeFichaje(MarcaDeFichaje Marca, bool EsReintento, string HoraLocal);

/// <summary>Resultado de una correccion de RRHH.</summary>
public sealed record ResultadoDeCorreccion(Guid MarcaId, bool Registrada);

/// <summary>Lo que RRHH escribe en el formulario editorial.</summary>
public sealed record BorradorDeNoticia(
    string Titulo,
    string Cuerpo,
    DateTimeOffset Fecha,
    CategoriaDeNoticia Categoria,
    bool Destacar);

public sealed record CampoInvalido(string Campo, string Motivo);

public sealed record ResultadoEditorial(
    bool Exito,
    Noticia? Noticia,
    IReadOnlyList<CampoInvalido> CamposInvalidos);

/// <summary>La noticia publicada, con sus dos banderas (CLS-026).</summary>
public sealed record Noticia(
    Guid Id,
    string Titulo,
    string Cuerpo,
    DateTimeOffset Fecha,
    CategoriaDeNoticia Categoria,
    bool Destacada,
    bool Publicada);

/// <summary>Lo unico que el portal posee de una persona (CLS-047, CON-012).</summary>
public sealed record CategoriaDelTrabajador(IdDeAd Empleado, CategoriaDeTrabajador? Categoria);

/// <summary>Rastro de las cuatro acciones comunes. NO lleva valor anterior ni motivo (NFR-003).</summary>
public sealed record RegistroDeAccion(
    Guid Id,
    IdDeAd Actor,
    DateTimeOffset InstanteActo,
    TipoDeAccionAuditada Accion,
    string ElementoAfectado);

/// <summary>
/// Rastro de la correccion de un fichaje. Es la UNICA forma que lleva valor
/// anterior y motivo, y ambos son no anulables (NFR-003, R006).
/// </summary>
public sealed record RegistroDeCorreccionDeFichaje(
    Guid Id,
    IdDeAd Actor,
    DateTimeOffset InstanteActo,
    Guid MarcaAfectada,
    string ValorAnterior,
    string Motivo);

/// <summary>
/// Un elemento afectado es un texto y no un Guid porque la cuarta accion
/// auditada nombra un empleado de AD y las otras tres una noticia: un tipo unico
/// con clave ajena no puede apuntar a dos dominios de identidad.
/// </summary>
public sealed record AccionAuditada(TipoDeAccionAuditada Accion, string ElementoAfectado);

public sealed record DatosDeCorreccionAuditada(Guid MarcaAfectada, string ValorAnterior, string Motivo);

/// <summary>Los cuatro controles del directorio: tres de AD y uno sobre un dato que el portal posee (FR-009, CON-019).</summary>
public sealed record CriterioDeBusqueda(
    string? Nombre = null,
    string? Departamento = null,
    string? Oficina = null,
    CategoriaDeTrabajador? Categoria = null)
{
    public static CriterioDeBusqueda Vacio { get; } = new();
}

/// <summary>Lo que AD devuelve, con sus huecos y sin rellenarlos (SS-U-08, R001).</summary>
public sealed record AtributosDeAd(
    IdDeAd Identificador,
    string Nombre,
    string? Puesto,
    string? Departamento,
    string? Oficina,
    string? Email,
    string? Extension);

/// <summary>
/// La proyeccion de una persona mas la categoria que solo el portal posee.
/// Los seis campos son anulables donde AD puede no tenerlos: la ausencia llega
/// hasta la pantalla, que la pinta como raya (SS-U-08).
/// </summary>
public sealed record FichaDeEmpleado(
    IdDeAd Identificador,
    string Nombre,
    string? Puesto,
    string? Departamento,
    string? Oficina,
    string? Email,
    string? Extension,
    CategoriaDeTrabajador? Categoria);

/// <summary>
/// Disponible e Indisponible llevan la misma coleccion vacia y NO son lo mismo:
/// es la distincion que SS-R-03 exige para que el actor no lea «no hay
/// companeros» cuando AD no respondio.
/// </summary>
public sealed record ResultadoDeDirectorio(EstadoDelDirectorio Estado, IReadOnlyList<FichaDeEmpleado> Fichas)
{
    public static ResultadoDeDirectorio Disponible(IReadOnlyList<FichaDeEmpleado> fichas) =>
        new(EstadoDelDirectorio.Disponible, fichas);

    public static ResultadoDeDirectorio NoDisponible() =>
        new(EstadoDelDirectorio.Indisponible, Array.Empty<FichaDeEmpleado>());
}

public sealed record ResultadoDeCategoria(bool Guardada, CategoriaDeTrabajador? Categoria);
