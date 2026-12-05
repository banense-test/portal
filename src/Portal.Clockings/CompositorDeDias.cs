using Portal.Contracts;

namespace Portal.Clockings;

/// <summary>
/// CLS-013 — compone las marcas en dias, DERIVA su estado y lo rinde al tipo del
/// contrato.
///
/// El estado no se guarda: no existe aparte de las marcas y por tanto no puede
/// desviarse tras una correccion (SS-F-08). Guardarlo obligaria a mantenerlo
/// consistente con cada correccion de RRHH, y la correccion ya deja su rastro.
///
/// El dia de hoy entra por PARAMETRO y no se lee de un reloj ambiente: una clase
/// de dominio estatica que consulta la hora del proceso no se puede probar en el
/// dia que interesa, y devuelve un resultado distinto segun cuando se ejecute la
/// prueba (Implementation Model#F6, CONTRIBUTING 4.10).
///
/// La conversion a Europe/Madrid y la eleccion del boton ocurren AQUI y en el
/// escritor del CSV, en ningun otro sitio (SS-R-07, R007, ADR-008).
/// </summary>
public static class CompositorDeDias
{
    private const string FormatoDeHora = "HH:mm";

    public static IReadOnlyList<DiaDeFichaje> Componer(
        IReadOnlyList<MarcaDeFichaje> marcas,
        TimeZoneInfo zona,
        DateOnly hoy)
    {
        return marcas
            .GroupBy(m => m.FechaLocal)
            .OrderByDescending(g => g.Key)
            .Select(g => DelDia(g.ToList(), zona, hoy))
            .ToList();
    }

    public static DiaDeFichaje DelDia(
        IReadOnlyList<MarcaDeFichaje> marcas,
        TimeZoneInfo zona,
        DateOnly hoy)
    {
        var fecha = marcas.Count > 0 ? marcas[0].FechaLocal : hoy;

        var entrada = marcas.FirstOrDefault(m => m.Tipo == TipoDeMarca.Entrada);
        var salida = marcas.FirstOrDefault(m => m.Tipo == TipoDeMarca.Salida);

        var estado = DerivarEstado(marcas, entrada, salida);

        TimeSpan? horas = entrada is not null && salida is not null
            ? salida.InstantePulsacion - entrada.InstantePulsacion
            : null;

        if (horas is not null && horas.Value < TimeSpan.Zero)
        {
            // Una salida anterior a la entrada no computa horas negativas: el
            // dia queda completo y el dato raro se ve en las marcas, no en un
            // numero que nadie puede interpretar.
            horas = null;
        }

        return new DiaDeFichaje(fecha, entrada, salida, estado, horas);
    }

    /// <summary>
    /// El dia tal como cruza a la capa visual: la hora local ya escrita, el
    /// estado ya redactado y el boton con su tipo, su texto y su clase. La pagina
    /// no calcula ninguno de los tres (ADR-008, SS-U-06).
    /// </summary>
    public static DiaPresentable APresentable(DiaDeFichaje dia, TimeZoneInfo zona)
    {
        var tipo = ValidadorDeSecuencia.TipoEsperado(dia);

        return new DiaPresentable(
            dia.FechaLocal,
            Hora(dia.Entrada, zona),
            Hora(dia.Salida, zona),
            TextoDelEstado(dia.Estado),
            tipo?.ToString(),
            tipo is null ? null : (tipo == TipoDeMarca.Entrada ? "Fichar Entrada" : "Fichar Salida"),
            tipo is null ? null : (tipo == TipoDeMarca.Entrada ? "btn btn-in" : "btn btn-out"));
    }

    public static string TextoDelEstado(EstadoDelDia estado) => estado switch
    {
        EstadoDelDia.Completo => "Completo",
        EstadoDelDia.Corregido => "Corregido por RRHH",
        EstadoDelDia.EnProgreso => "En progreso",
        _ => "Sin fichajes"
    };

    /// <summary>
    /// La ausencia de marca se rinde como raya y no como cadena vacia: la
    /// distincion entre «no hay marca» y «hay una marca vacia» importa (SS-U-08).
    /// </summary>
    public static string Hora(MarcaDeFichaje? marca, TimeZoneInfo zona) => marca is null
        ? "\u2014"
        : CalculadoraDePeriodo.AHoraLocal(marca.InstantePulsacion, zona).ToString(FormatoDeHora);

    private static EstadoDelDia DerivarEstado(
        IReadOnlyList<MarcaDeFichaje> marcas,
        MarcaDeFichaje? entrada,
        MarcaDeFichaje? salida)
    {
        if (marcas.Count == 0)
        {
            return EstadoDelDia.SinMarcas;
        }

        if (marcas.Any(m => m.Origen == OrigenDeMarca.CorreccionRrhh))
        {
            return EstadoDelDia.Corregido;
        }

        return entrada is not null && salida is not null
            ? EstadoDelDia.Completo
            : EstadoDelDia.EnProgreso;
    }
}
