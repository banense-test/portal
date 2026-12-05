using System.Globalization;
using System.Text;
using Portal.Contracts;

namespace Portal.Clockings;

/// <summary>
/// CLS-015 — el informe mensual en CSV (FR-002).
///
/// Se escribe sobre un flujo y no sobre una lista materializada: el mes de 200
/// empleados no necesita vivir en memoria para serializarse. Cada instante se
/// rinde en Europe/Madrid, y ese es uno de los dos unicos puntos de conversion
/// del portal (SS-R-07, SS-A-04).
///
/// Un mes sin marcas devuelve el fichero con cabecera y sin filas, que es un
/// resultado valido y no un error: el portal arranca vacio y no importa el Excel
/// historico (CON-018).
/// </summary>
public static class EscritorDeInformeCsv
{
    private static readonly string[] Cabecera =
    [
        "empleado",
        "fecha",
        "hora",
        "tipo",
        "origen"
    ];

    public static async Task EscribirAsync(
        Stream destino,
        IReadOnlyList<MarcaDeFichaje> marcas,
        PeriodoMensual periodo,
        TimeZoneInfo zona,
        CancellationToken ct = default)
    {
        await using var escritor = new StreamWriter(destino, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), leaveOpen: true);

        await escritor.WriteLineAsync(string.Join(',', Cabecera)).ConfigureAwait(false);

        foreach (var marca in marcas)
        {
            ct.ThrowIfCancellationRequested();

            var local = CalculadoraDePeriodo.AHoraLocal(marca.InstantePulsacion, zona);

            var campos = new[]
            {
                Escapar(marca.Empleado.Valor),
                local.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                local.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
                marca.Tipo == TipoDeMarca.Entrada ? "entrada" : "salida",
                marca.Origen == OrigenDeMarca.CorreccionRrhh ? "correccion_rrhh" : "empleado"
            };

            await escritor.WriteLineAsync(string.Join(',', campos)).ConfigureAwait(false);
        }

        await escritor.FlushAsync(ct).ConfigureAwait(false);
    }

    /// <summary>RFC 4180: un campo con coma, comilla o salto se entrecomilla y sus comillas se duplican.</summary>
    public static string Escapar(string campo)
    {
        var necesitaComillas = campo.Contains(',', StringComparison.Ordinal)
            || campo.Contains('"', StringComparison.Ordinal)
            || campo.Contains('\n', StringComparison.Ordinal)
            || campo.Contains('\r', StringComparison.Ordinal);

        return necesitaComillas
            ? $"\"{campo.Replace("\"", "\"\"", StringComparison.Ordinal)}\""
            : campo;
    }
}
