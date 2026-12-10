using Npgsql;

namespace Portal.Jornada;

/// <summary>Punto de inyección del repositorio (CL-006 del Design Model): los
/// sustitutos de prueba se sitúan tras esta interfaz (CON-027).</summary>
public interface IRepositorioFichajes
{
    long Insertar(ClockingRecord fichaje);
    ClockingRecord? ObtenerPorClaveIdempotencia(string clave);
    ParJornada? CargarPar(string sam, DateOnly fechaNatural);
    long? IdFichajeDe(string sam, DateOnly fechaNatural, string extremo);
    long InsertarCorreccion(long? idFichajeOriginal, long idFichajeCorregido, string? valorAnterior, string motivo, string autor);
}

/// <summary>CLS-006 RepositorioFichajes — persistencia en PostgreSQL 18 (CON-019)
/// sobre TBL-001/TBL-002. La clave de idempotencia es UNIQUE (FR-013); las marcas
/// llegan ya convertidas a UTC (ADR-008, CON-015); el CHECK de la tabla impone
/// la fecha natural Europe/Madrid de la marca (CON-007). En una corrección/inserto,
/// cada comando se enlista en LA MISMA transacción ambiente (ADR-003).
/// NOTA de Implementación: IdFichajeDe se añade a la forma CLS-006 para dar
/// identidad de fila al id_fichaje_original del rastro (TBL-002) — señalado
/// al Designer.</summary>
public sealed class RepositorioFichajes(NpgsqlDataSource dataSource) : IRepositorioFichajes
{
    public long Insertar(ClockingRecord f)
    {
        using var cmd = dataSource.CreateCommand(
            "INSERT INTO fichajes (sam_account_name, extremo, marca_utc, fecha_natural, clave_idempotencia) VALUES (@sam, @extremo, @marca, @fecha, @clave) RETURNING id_fichaje");
        cmd.Parameters.AddWithValue("sam", f.SamAccountName);
        cmd.Parameters.AddWithValue("extremo", f.Extremo);
        cmd.Parameters.AddWithValue("marca", f.MarcaUtc.UtcDateTime);
        cmd.Parameters.AddWithValue("fecha", f.FechaNatural);
        cmd.Parameters.AddWithValue("clave", (object?)f.ClaveIdempotencia ?? DBNull.Value);
        return (long)cmd.ExecuteScalar()!;
    }

    public ClockingRecord? ObtenerPorClaveIdempotencia(string clave)
    {
        using var cmd = dataSource.CreateCommand(
            "SELECT id_fichaje, sam_account_name, extremo, marca_utc, fecha_natural, clave_idempotencia FROM fichajes WHERE clave_idempotencia = @clave");
        cmd.Parameters.AddWithValue("clave", clave);
        using var lector = cmd.ExecuteReader();
        if (!lector.Read()) return null;
        return new ClockingRecord(
            lector.GetInt64(0), lector.GetString(1), lector.GetString(2),
            Utc(lector.GetDateTime(3)), DateOnly.FromDateTime(lector.GetFieldValue<DateOnly>(4).ToDateTime(new TimeOnly(0))), lector.IsDBNull(5) ? null : lector.GetString(5));
    }

    public ParJornada? CargarPar(string sam, DateOnly fechaNatural)
    {
        using var cmd = dataSource.CreateCommand(
            "SELECT extremo, marca_utc FROM fichajes WHERE sam_account_name = @sam AND fecha_natural = @fecha");
        cmd.Parameters.AddWithValue("sam", sam);
        cmd.Parameters.AddWithValue("fecha", fechaNatural);
        using var lector = cmd.ExecuteReader();
        DateTimeOffset? entrada = null, salida = null;
        while (lector.Read())
        {
            var marca = Utc(lector.GetDateTime(1));
            if (lector.GetString(0) == "entrada") entrada = marca; else salida = marca;
        }
        return entrada is null && salida is null
            ? null
            : new ParJornada(sam, fechaNatural, entrada, salida);
    }

    public long? IdFichajeDe(string sam, DateOnly fechaNatural, string extremo)
    {
        using var cmd = dataSource.CreateCommand(
            "SELECT id_fichaje FROM fichajes WHERE sam_account_name = @sam AND fecha_natural = @fecha AND extremo = @extremo");
        cmd.Parameters.AddWithValue("sam", sam);
        cmd.Parameters.AddWithValue("fecha", fechaNatural);
        cmd.Parameters.AddWithValue("extremo", extremo);
        var resultado = cmd.ExecuteScalar();
        return resultado is null or DBNull ? null : (long)resultado;
    }

    public long InsertarCorreccion(long? idFichajeOriginal, long idFichajeCorregido, string? valorAnterior, string motivo, string autor)
    {
        using var cmd = dataSource.CreateCommand(
            "INSERT INTO rastro_correcciones (id_fichaje_original, id_fichaje_corregido, valor_anterior, motivo, autor, marca_utc) VALUES (@orig, @corr, @va, @motivo, @autor, @marca) RETURNING id_correccion");
        cmd.Parameters.AddWithValue("orig", (object?)idFichajeOriginal ?? DBNull.Value);
        cmd.Parameters.AddWithValue("corr", idFichajeCorregido);
        cmd.Parameters.AddWithValue("va", (object?)valorAnterior ?? DBNull.Value);
        cmd.Parameters.AddWithValue("motivo", motivo);
        cmd.Parameters.AddWithValue("autor", autor);
        cmd.Parameters.AddWithValue("marca", DateTimeOffset.UtcNow.UtcDateTime);
        return (long)cmd.ExecuteScalar()!;
    }

    private static DateTimeOffset Utc(DateTime marca) => new(marca.Ticks, TimeSpan.Zero);
}
