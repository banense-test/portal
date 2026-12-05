using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Contracts;

namespace Portal.Web.Pages;

/// <summary>
/// CLS-003 DirectorioPageModel — UC-003 y UC-010.
///
/// La categoria del trabajador se edita en la misma pagina en la que se busca:
/// UC-003 la lee y UC-010 la escribe. Comparten frontera, no actor.
///
/// El criterio por categoria filtra sobre un campo que el portal POSE por FR-010
/// y no sobre un atributo mas de AD (CON-019): por eso el page model lo pasa a
/// la interfaz y no al puerto LDAP.
///
/// La capa visual no lee claims ni resuelve quien es el actor por su cuenta: el
/// nivel lo sirve el servidor en PuedeEditarCategoria (4.8).
/// </summary>
public sealed class DirectorioModel : PageModel
{
    private readonly IDirectorioDeEmpleados _directorio;
    private readonly ISesionDeUsuario _sesion;

    public DirectorioModel(IDirectorioDeEmpleados directorio, ISesionDeUsuario sesion)
    {
        _directorio = directorio;
        _sesion = sesion;
    }

    public ResultadoDeDirectorio Resultado { get; private set; } =
        ResultadoDeDirectorio.Disponible([]);

    public CriterioDeBusqueda Criterio { get; private set; } = CriterioDeBusqueda.Vacio;

    /// <summary>La mitad visual de SS-F-02: oculta el control. La otra mitad la hace el servicio.</summary>
    public bool PuedeEditarCategoria { get; private set; }

    public bool HayCriterio =>
        !string.IsNullOrWhiteSpace(Criterio.Nombre)
        || !string.IsNullOrWhiteSpace(Criterio.Departamento)
        || !string.IsNullOrWhiteSpace(Criterio.Oficina)
        || Criterio.Categoria is not null;

    public IReadOnlyList<CategoriaDeTrabajador> Categorias { get; } =
        Enum.GetValues<CategoriaDeTrabajador>();

    [TempData]
    public string? Confirmacion { get; set; }

    [TempData]
    public string? Aviso { get; set; }

    public async Task<IActionResult> OnGetAsync(
        string? nombre,
        string? departamento,
        string? oficina,
        CategoriaDeTrabajador? categoria,
        CancellationToken ct)
    {
        Criterio = new CriterioDeBusqueda(nombre, departamento, oficina, categoria);
        PuedeEditarCategoria = await _sesion.NivelDePermisoAsync(ct) == NivelDePermiso.Rrhh;
        Resultado = await _directorio.BuscarAsync(Criterio, ct);
        return Page();
    }

    /// <summary>
    /// UC-010. El page model vuelve a comprobar el nivel al guardar: una peticion
    /// construida a mano no pasa por la pagina pero si por el servicio (SS-F-02).
    /// </summary>
    public async Task<IActionResult> OnPostCategoriaAsync(
        string empleado,
        CategoriaDeTrabajador? categoria,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(empleado))
        {
            return RedirectToPage();
        }

        try
        {
            await _directorio.AsignarCategoriaAsync(IdDeAd.Desde(empleado), categoria, ct);

            Confirmacion = categoria is null
                ? $"Categoria de {empleado} dejada vacia."
                : $"Categoria de {empleado} actualizada.";
        }
        catch (AccesoDenegadoException)
        {
            return Forbid();
        }
        catch (EmpleadoNoResueltoException)
        {
            // La persona no esta en AD: no hay acto que auditar y no se escribe
            // nada (CR #7). No se deja el rastro de un acto sobre nadie.
            Aviso = $"No se encontro a {empleado} en el directorio. No se guardo ningun cambio.";
        }

        return RedirectToPage();
    }

    /// <summary>El texto de la categoria, con la ausencia rendida como raya (FR-010).</summary>
    public static string TextoDeCategoria(CategoriaDeTrabajador? categoria) => categoria switch
    {
        CategoriaDeTrabajador.TiempoCompleto => "Tiempo completo",
        CategoriaDeTrabajador.TiempoParcial => "Tiempo parcial",
        CategoriaDeTrabajador.Contratista => "Contratista",
        CategoriaDeTrabajador.Becario => "Becario",
        _ => "—"
    };

    /// <summary>Las iniciales del avatar, calculadas aqui y no en la vista.</summary>
    public static string Iniciales(string nombre)
    {
        var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length == 0)
        {
            return "?";
        }

        var iniciales = partes.Length == 1
            ? partes[0][..1]
            : string.Concat(partes[0][..1], partes[^1][..1]);

        return iniciales.ToUpperInvariant();
    }
}
