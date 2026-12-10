using System.Transactions;
using Npgsql;
using Portal.Auditoria;
using Xunit;

namespace Portal.Tests;

/// <summary>Dual coverage del mecanismo COMP-006 (INT-003). Black-box: lo que
/// el contrato promete. White-box: cada rama — sin transacción (ADR-003), fuera
/// de la lista cerrada de NFR-003, marca no UTC (CON-015), y el abandono de la
/// transacción que no deja rastro huérfano.</summary>
public class AuditoriaTests
{
    private static AuditoriaService ServicioSinBase() =>
        new(NpgsqlDataSource.Create("Host=localhost;Port=1;Database=ninguna;Username=x;Password=x"));

    private static EntradaRastro EntradaValida(string operacion) => new(
        operacion, "fichajes", "ut:2026-06-22", "rrhh01", DateTimeOffset.UtcNow);

    [Fact]
    public void Record_sin_transaccion_se_rechaza_ADR003()
    {
        // Rama negativa: nadie escribe rastro fuera de la transacción de la operación.
        Assert.Throws<InvalidOperationException>(() => ServicioSinBase().Record(EntradaValida(OperacionesRastro.CorregirOInsertarFichaje)));
    }

    [Fact]
    public void Record_destacar_noticia_queda_fuera_de_la_lista_cerrada()
    {
        // Decisión del stakeholder: destacar NO se audita — el mecanismo lo impone.
        using var alcance = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ServicioSinBase().Record(new EntradaRastro("destacar_noticia", "noticias", "1", "rrhh01", DateTimeOffset.UtcNow)));
    }

    [Fact]
    public void Record_con_marca_que_no_viaja_en_utc_se_rechaza()
    {
        // CON-015: la base recibe marcas ya convertidas — UTC estricto.
        using var alcance = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        var marca = new DateTimeOffset(2026, 6, 22, 8, 0, 0, TimeSpan.FromHours(2));
        Assert.Throws<ArgumentException>(() => ServicioSinBase().Record(
            new EntradaRastro(OperacionesRastro.CorregirOInsertarFichaje, "fichajes", "e1", "rrhh01", marca)));
    }

    [Fact]
    public void Record_dentro_de_la_transaccion_escribe_fila()
    {
        if (!BddPruebas.HayBase()) Assert.Skip("PostgreSQL 18 no disponible en este entorno — la CI lo aporta");
        var servicio = new AuditoriaService(BddPruebas.Origen());
        var entidadId = $"ut-aud-{Guid.NewGuid():N}";
        using (var alcance = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            servicio.Record(new EntradaRastro(OperacionesRastro.CorregirOInsertarFichaje, "fichajes", entidadId, "rrhh01", DateTimeOffset.UtcNow));
            alcance.Complete();
        }
        Assert.Equal(1, Cuenta("rastro_auditoria", entidadId));
    }

    [Fact]
    public void La_transaccion_abandonada_no_deja_rastro_huerfano_ADR003()
    {
        if (!BddPruebas.HayBase()) Assert.Skip("PostgreSQL 18 no disponible en este entorno — la CI lo aporta");
        var servicio = new AuditoriaService(BddPruebas.Origen());
        var entidadId = $"ut-aud-rb-{Guid.NewGuid():N}";
        using (var alcance = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            servicio.Record(new EntradaRastro(OperacionesRastro.CorregirOInsertarFichaje, "fichajes", entidadId, "rrhh01", DateTimeOffset.UtcNow));
            // sin Complete: la transacción se abandona — ADR-003: el rastro cae con ella
        }
        Assert.Equal(0, Cuenta("rastro_auditoria", entidadId));
    }

    private static int Cuenta(string tabla, string entidadId)
    {
        using var cmd = BddPruebas.Origen().CreateCommand($"SELECT count(*) FROM {tabla} WHERE entidad_id = @e");
        cmd.Parameters.AddWithValue("e", entidadId);
        return (int)(long)cmd.ExecuteScalar()!;
    }
}
