using Npgsql;

namespace Portal.Tests;

/// <summary>Fixture PostgreSQL 18 de CI (CON-019): esquema desde la ÚNICA fuente
/// de DDL — docs/data-model/001_baseline.sql — sin duplicación ni deriva.
/// La CI no guarda datos ni credenciales de producción (CON-022): contenedor efímero.</summary>
public static class BddPruebas
{
    private const string ConnPorDefecto = "Host=localhost;Port=5432;Database=portal_test;Username=postgres;Password=postgres";
    private static readonly object Cerrojo = new();
    private static bool _esquemaAplicado;

    public static bool HayBase() => Environment.GetEnvironmentVariable("PORTAL_PG_CONN") is not null;

    public static NpgsqlDataSource Origen()
    {
        var origen = NpgsqlDataSource.Create(Environment.GetEnvironmentVariable("PORTAL_PG_CONN") ?? ConnPorDefecto);
        lock (Cerrojo)
        {
            if (!_esquemaAplicado)
            {
                using var cmd = origen.CreateCommand(File.ReadAllText(Baseline()));
                cmd.ExecuteNonQuery();
                _esquemaAplicado = true;
            }
        }
        return origen;
    }

    private static string Baseline()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "docs", "data-model", "001_baseline.sql")))
            dir = dir.Parent;
        return Path.Combine(dir!.FullName, "docs", "data-model", "001_baseline.sql");
    }
}
