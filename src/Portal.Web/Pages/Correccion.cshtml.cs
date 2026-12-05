using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Contracts;

namespace Portal.Web.Pages;

/// <summary>
/// CLS-005 CorreccionPageModel — UC-009.
///
/// Es una clase aparte de FichajePageModel aunque las dos llamen a
/// IRegistroDeFichajes: una es de lectura y nivel «empleado», y esta es la UNICA
/// escritura sobre el fichaje de otra persona, con motivo obligatorio y nivel
/// «RRHH». La guarda y el formulario se separan para que la comprobacion de nivel
/// no dependa de que accion se invoco.
///
/// Nombra unicamente Portal.Contracts (regla 1 del SAD): RRHH escribe una hora
/// LOCAL y el servicio la compone contra Europe/Madrid en un solo sitio, de modo
/// que esta pagina no convierte ningun instante (SS-R-07, ADR-008).
/// </summary>
public sealed class CorreccionModel : PageModel
{
    private readonly IRegistroDeFichajes _fichajes;
    private readonly ISesionDeUsuario _sesion;

    public CorreccionModel(IRegistroDeFichajes fichajes, ISesionDeUsuario sesion)
    {
        _fichajes = fichajes;
        _sesion = sesion;
    }

    [BindProperty]
    public string Empleado { get; set; } = string.Empty;

    [BindProperty]
    public TipoDeMarca Tipo { get; set; } = TipoDeMarca.Salida;

    [BindProperty]
    public DateOnly? Fecha { get; set; }

    [BindProperty]
    public TimeOnly? Hora { get; set; }

    [BindProperty]
    public string Motivo { get; set; } = string.Empty;

    [TempData]
    public string? Confirmacion { get; set; }

    [TempData]
    public string? Aviso { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        if (await _sesion.NivelDePermisoAsync(ct) != NivelDePermiso.Rrhh)
        {
            return Forbid();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (await _sesion.NivelDePermisoAsync(ct) != NivelDePermiso.Rrhh)
        {
            return Forbid();
        }

        try
        {
            if (Fecha is null || Hora is null)
            {
                Aviso = "La correccion exige la fecha y la hora del fichaje.";
                return Page();
            }

            var correccion = new CorreccionDeFichaje(Tipo, Fecha.Value, Hora.Value, Motivo);

            await _fichajes.CorregirAsync(IdDeAd.Desde(Empleado), correccion, ct);

            Confirmacion = $"Fichaje de {Empleado} corregido, con su rastro.";
            return RedirectToPage();
        }
        catch (MotivoRequeridoException)
        {
            Aviso = "La correccion exige un motivo.";
            return Page();
        }
        catch (EmpleadoNoResueltoException)
        {
            Aviso = "Ese identificador no corresponde a ninguna persona del directorio.";
            return Page();
        }
        catch (AccesoDenegadoException)
        {
            return Forbid();
        }
    }
}
