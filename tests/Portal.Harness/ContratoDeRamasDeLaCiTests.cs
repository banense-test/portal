using System.Text;
using Xunit;

namespace Portal.Harness;

/// <summary>
/// Contrato de ramas del flujo de CI.
///
/// Toda rama de codigo del proceso tiene que obtener su CI en su propia rama y
/// no solo cuando se abre una pull request (docs/BRANCHING_STRATEGY.md 2.1).
/// Mientras estas seis familias no esten declaradas, un empuje a una rama de
/// trabajo puede quedar sin construccion y sin prueba, y el verde de la rama
/// de integracion no dice nada de lo que va a entrar en ella.
///
/// Esta prueba vigila un fichero del propio proyecto, no un sistema externo:
/// no guarda estado, no toca la red y no necesita ningun sustituto.
/// </summary>
public sealed class ContratoDeRamasDeLaCiTests
{
    private static readonly string[] FamiliasDeRama =
    [
        "main",
        "iteration/**",
        "chore/**",
        "feature/**",
        "hotfix/**",
        "release/**",
    ];

    [Fact]
    public void El_flujo_declara_las_seis_familias_de_rama_que_tienen_codigo()
    {
        var flujo = LeerFlujoDeCi();

        foreach (var familia in FamiliasDeRama)
        {
            Assert.Contains(familia, flujo, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Toda_rama_de_codigo_obtiene_su_ci_en_push_y_no_solo_en_pull_request()
    {
        var flujo = LeerFlujoDeCi();

        // El disparador push tiene que existir: sin el, una rama que nadie ha
        // abierto como pull request no se construye nunca.
        Assert.Contains("push:", flujo, StringComparison.Ordinal);
        Assert.Contains("pull_request:", flujo, StringComparison.Ordinal);
    }

    [Fact]
    public void El_trabajo_de_pruebas_no_puede_terminar_en_verde_sin_ejecutar_pruebas()
    {
        var flujo = LeerFlujoDeCi();

        // Issue #3: la rama de cero proyectos de prueba no puede salir con
        // exit 0, porque entonces un trabajo llamado Pruebas informa de exito
        // sin haber ejecutado nada.
        var inicioDelTrabajo = flujo.IndexOf("proyectosDePrueba", StringComparison.Ordinal);
        Assert.True(inicioDelTrabajo >= 0, "El trabajo Pruebas ya no busca proyectos bajo tests/.");

        var tramo = flujo[inicioDelTrabajo..];
        var finDeRama = tramo.IndexOf("for proyecto in", StringComparison.Ordinal);
        Assert.True(finDeRama > 0, "No se ha encontrado el bucle de ejecucion de pruebas.");

        var ramaDeCeroProyectos = tramo[..finDeRama];

        Assert.Contains("exit 1", ramaDeCeroProyectos, StringComparison.Ordinal);
        Assert.DoesNotContain("exit 0", ramaDeCeroProyectos, StringComparison.Ordinal);
    }

    private static string LeerFlujoDeCi()
    {
        var raiz = RaizDelRepositorio();
        var ruta = Path.Combine(raiz, ".github", "workflows", "ci.yml");

        Assert.True(File.Exists(ruta), $"No existe el flujo de CI en {ruta}.");

        return File.ReadAllText(ruta, Encoding.UTF8);
    }

    private static string RaizDelRepositorio()
    {
        var directorio = new DirectoryInfo(AppContext.BaseDirectory);

        while (directorio is not null)
        {
            if (File.Exists(Path.Combine(directorio.FullName, "Portal.sln")))
            {
                return directorio.FullName;
            }

            directorio = directorio.Parent;
        }

        throw new InvalidOperationException(
            "No se ha encontrado la raiz del repositorio (Portal.sln) desde " + AppContext.BaseDirectory + ".");
    }
}
