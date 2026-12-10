using System.Transactions;
using Npgsql;

namespace Portal.Auditoria;

/// <summary>
/// CLS-013 AuditoriaService (mecanismo COMP-006): UNA operación (forma de ADR-007).
/// La fila se escribe EN LA MISMA transacción de la operación negocial (ADR-003):
/// el servicio SE NIEGA a escribir fuera de una transacción ambiente — si la
/// operación cae, el rastro no queda huérfano; si el rastro cae, la operación no
/// queda sin él. Alcance = la lista cerrada de NFR-003; lectura directa de la
/// base, sin pantalla de consulta (NFR-003).
/// </summary>
public sealed class AuditoriaService(NpgsqlDataSource dataSource) : IEntradaRastro
{
    public void Record(EntradaRastro entrada)
    {
        // ADR-003: sin transacción ambiente NO hay rastro — la invariante se impone aquí.
        if (Transaction.Current is null)
            throw new InvalidOperationException(
                "La entrada del rastro se escribe EN LA MISMA transacción de la operación (ADR-003): invoque Record dentro de TransactionScope.");

        // Lista cerrada de NFR-003: ninguna operación fuera del alcance escribe fila
        // (destacar/quitar destacado quedan fuera por decisión del stakeholder).
        if (!OperacionesRastro.Todas.Contains(entrada.Operacion))
            throw new ArgumentOutOfRangeException(nameof(entrada),
                $"Operación fuera de la lista cerrada de NFR-003: '{entrada.Operacion}'.");

        // CON-015: la base recibe marcas ya convertidas — la entrada del rastro viaja en UTC.
        if (entrada.MarcaUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("La marca del rastro debe viajar en UTC (CON-015, ADR-008).", nameof(entrada));

        using var cmd = dataSource.CreateCommand(
            "INSERT INTO rastro_auditoria (operacion, entidad, entidad_id, autor, marca_utc) VALUES (@op, @ent, @ent_id, @autor, @marca)");
        cmd.Parameters.AddWithValue("op", entrada.Operacion);
        cmd.Parameters.AddWithValue("ent", entrada.Entidad);
        cmd.Parameters.AddWithValue("ent_id", entrada.EntidadId);
        cmd.Parameters.AddWithValue("autor", entrada.Autor);
        cmd.Parameters.AddWithValue("marca", entrada.MarcaUtc.UtcDateTime);
        cmd.ExecuteNonQuery(); // se enlista en la transacción ambiente (Npgsql)
    }
}
