using Npgsql;
using Portal.Auditoria;
using Portal.Jornada;
using Xunit;

namespace Portal.Tests;

/// <summary>Integración del núcleo COMP-002 contra PostgreSQL 18 real (CON-019):
/// unicidad de idempotencia (FR-013), tope de un par por día (CON-007) impuesto
/// por la base, y la transacción única de dato + rastro (ADR-003). La prueba de
/// sustitución de extremo documenta el PUNTO DE REWORK DDL (CON-008 vs uq_fichajes_par)</summary>
public class FichajesPostgresTests
{
    private static readonly DateTimeOffset EntradaMadrid = new(2026, 6, 22, 8, 2, 0, TimeSpan.FromHours(2));
    private static readonly DateTimeOffset SalidaMadrid = new(2026, 6, 22, 17, 30, 0, TimeSpan.FromHours(2));
    private static readonly DateOnly Dia = new(2026, 6, 22);

    private sealed class Montaje
    {
        public NpgsqlDataSource Origen = BddPruebas.Origen();
        public FichajeService Servicio; public RepositorioFichajes Repo;
        public Montaje()
        {
            Repo = new(Origen);
            Servicio = new(Repo, new AuditoriaService(Origen), SustitutoLdap.PlantelConHuecos());
        }
        public long Cuentas(string sql, params NpgsqlParameter[] ps)
        {
            using var cmd = Origen.CreateCommand(sql);
            foreach (var p in ps) cmd.Parameters.Add(p);
            return (long)cmd.ExecuteScalar()!;
        }
    }

    [Fact]
    public void El_reintento_registra_UNA_sola_vez_con_LA_MISMA_confirmacion()
    {
        if (!BddPruebas.HayBase()) Assert.Skip("PostgreSQL 18 no disponible — la CI lo aporta");
        var m = new Montaje();
        var sam = "ut_reintento01";
        var a = m.Servicio.Registrar(EntradaMadrid, "ut_clave_reintento", sam);
        var b = m.Servicio.Registrar(EntradaMadrid, "ut_clave_reintento", sam);
        Assert.Equal(a, b); // LA MISMA confirmación (FR-013) — deduplicación como éxito
        Assert.Equal(1, m.Cuentas("SELECT count(*) FROM fichajes WHERE sam_account_name = @s AND fecha_natural = @f",
            new("s", sam), new("f", Dia)));
    }

    [Fact]
    public void El_par_completo_rechaza_un_tercer_fichaje_del_dia()
    {
        if (!BddPruebas.HayBase()) Assert.Skip("PostgreSQL 18 no disponible — la CI la aporta");
        var m = new Montaje();
        var sam = "ut_par_completo01";
        m.Servicio.Registrar(EntradaMadrid, $"{sam}-k1", sam);
        m.Servicio.Registrar(SalidaMadrid, $"{sam}-k2", sam);
        Assert.Throws<FichajeReglaException>(() =>
            m.Servicio.Registrar(new DateTimeOffset(2026, 6, 22, 12, 0, 0, TimeSpan.FromHours(2)), $"{sam}-k3", sam)); // CON-007
    }

    [Fact]
    public void El_inserto_de_salida_faltante_escribe_dato_y_rastro_en_la_misma_transaccion()
    {
        if (!BddPruebas.HayBase()) Assert.Skip("PostgreSQL 18 no disponible — la CI la aporta");
        var m = new Montaje();
        var sam = "ut_inserto01";
        m.Servicio.Registrar(EntradaMadrid, $"{sam}-k1", sam); // par abierto: solo entrada
        var r = m.Servicio.CorregirOInsertar(new CorreccionCommand(sam, Dia, null, SalidaMadrid, "fluj A1 agotado"), "rrhh01");
        Assert.NotEmpty(r.IdsFichajes);
        Assert.Equal(1, m.Cuentas("SELECT count(*) FROM fichajes WHERE sam_account_name = @s AND extremo = 'salida'", new("s", sam)));
        Assert.Equal(1, m.Cuentas("SELECT count(*) FROM rastro_correcciones rc JOIN fichajes f ON f.id_fichaje = rc.id_fichaje_corregido WHERE f.sam_account_name = @s"),
            new("s", sam));
        Assert.Equal(1, m.Cuentas("SELECT count(*) FROM rastro_auditoria WHERE entidad_id = @e", new("e", $"{sam}:{Dia:yyyy-MM-dd}")));
    }

    [Fact]
    public void La_sustitucion_de_un_extremo_rechazada_por_la_base_no_deja_nada_escrito()
    {
        // PUNTO DE REWORK DDL (feedback al Designer/DB owner): uq_fichajes_par_empleado_dia
        // bloquea la fila sustituta de CON-008. La invariante queda demostrada: la operación
        // cae y NI dato NI rastro quedan escritos (ADR-003) — nada corrupto permanece.
        if (!BddPruebas.HayBase()) Assert.Skip("PostgreSQL 18 no disponible — la CI la aporta");
        var m = new Montaje();
        var sam = "ut_correccion01";
        var entidadId = $"{sam}:{Dia:yyyy-MM-dd}";
        m.Servicio.Registrar(EntradaMadrid, $"{sam}-k1", sam);
        var antes = m.Cuentas("SELECT count(*) FROM fichajes WHERE sam_account_name = @s", new("s", sam));
        Assert.Throws<PostgresException>(() =>
            m.Servicio.CorregirOInsertar(new CorreccionCommand(sam, Dia, new DateTimeOffset(2026, 6, 22, 8, 15, 0, TimeSpan.FromHours(2)), null, "hora errada"), "rrhh01"));
        Assert.Equal(antes, m.Cuentas("SELECT count(*) FROM fichajes WHERE sam_account_name = @s", new("s", sam)));
        Assert.Equal(0, m.Cuentas("SELECT count(*) FROM rastro_correcciones rc JOIN fichajes f ON f.id_fichaje = rc.id_fichaje_corregido WHERE f.sam_account_name = @s", new("s", sam)));
        Assert.Equal(0, m.Cuentas("SELECT count(*) FROM rastro_auditoria WHERE entidad_id = @e", new("e", entidadId)));
    }
}
