using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Clockings;
using Portal.Contracts;

namespace Portal.Web.Pages;

/// <summary>
/// CLS-003 DirectorioPageModel — UC-003 y UC-010.
///
/// La categoria del trabajador se edita en la misma pagina que se busca: UC-003
/// la lee y UC-010 la escribe. Comparten frontera, no actor.
///
/// El criterio por categoria filtra sobre un campo que el portal POSE por FR-010
/// y no sobre un atributo mas de AD (CON-019): por eso el page model lo pasa a
/// la interfaz y no al puerto LDAP.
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
            await _directorio.AsignarCategoriaAsync(
                IdDeAd.Desde(empleado),
                categoria,
                ct);

            Confirmacion = categoria is null
                ? $"Categoria de {empleado} dejada vacia."
                : $"Categoria de {empleado} actualizada.";
        }
        catch (AccesoDenegadoException)
        {
            return Forbid();
        }

        return RedirectToPage();
    }
}
