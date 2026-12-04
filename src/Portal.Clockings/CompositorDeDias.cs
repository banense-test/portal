using Portal.Contracts;

namespace Portal.Clockings;

/// <summary>
/// CLS-013 — compone las marcas en dias y DERIVA su estado.
///
/// El estado no se guarda: no existe aparte de las marcas y por tanto no puede
/// desviarse tras una correccion (SS-F-08). Guardarlo obligaria a mantenerlo
/// consistente con cada correccion de RRHH, y la correccion ya deja su rastro.
///
/// El dia de hoy entra por PARAMETRO y no se lee de un reloj ambiente: una clase
/// de dominio estatica que consulta la hora del proceso no se puede probar en el
/// dia que interesa, y devuelve un resultado distinto segun cuando se ejecute la
/// prueba (Implementation Model#F6, CONTRIBUTING 4.10).
/// </summary>
public static class CompositorDeDias
{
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
