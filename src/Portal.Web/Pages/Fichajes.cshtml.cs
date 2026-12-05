using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Contracts;

namespace Portal.Web.Pages;

/// <summary>
/// CLS-001 FichajePageModel — UC-001 y UC-004.
///
/// Este fichero nombra UNICAMENTE Portal.Contracts (regla 1 del SAD, R1): recibe el
/// dia ya rendido y selecciona el control que dibuja con sus tres campos. No
/// calcula el boton, no convierte ningun instante y no deriva el estado, porque no
/// tiene un campo donde recibir un dia a medio componer (ADR-008).
///
/// El page model NO sella el instante ni genera la clave: los recibe del script de
/// la pagina, que es el que esta en el puesto del empleado. Es CON-021 y ADR-003
/// vistos desde la capa visual.
/// </summary>
public sealed class FichajesModel : PageModel
{
    private readonly IRegistroDeFichajes _fichajes;
    private readonly ISesionDeUsuario _sesion;

    public FichajesModel(IRegistroDeFichajes fichajes, ISesionDeUsuario sesion)
    {
        _fichajes = fichajes;
        _sesion = sesion;
    }

    /// <summary>El dia de hoy, ya rendido: fecha, horas, estado y boton (ADR-008).</summary>
    public DiaPresentable Dia { get; private set; } = Vacio;

    /// <summary>El mes en curso, una fila por dia y cada una ya rendida.</summary>
    public IReadOnlyList<DiaPresentable> Filas { get; private set; } = [];

    [TempData]
    public string? Confirmacion { get; set; }

    [TempData]
    public string? Aviso { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        var empleado = await _sesion.SujetoActualAsync(ct);

        Dia = await _fichajes.EstadoDelDiaAsync(empleado, ct);
        Filas = await _fichajes.MesEnCursoAsync(empleado, ct);

        return Page();
    }

    /// <summary>
    /// Recibe el instante y la clave que el script sello al pulsar. Si llegaran
    /// nulos es que se pulso sin el script: se rechaza en vez de sellar aqui un
    /// instante de recepcion que no es el que el empleado vivio (CON-021).
    /// </summary>
    public async Task<IActionResult> OnPostFicharAsync(
        TipoDeMarca tipo,
        DateTimeOffset? instantePulsado,
        Guid? clave,
        CancellationToken ct)
    {
        if (instantePulsado is null || clave is null)
        {
            Aviso = "No se pudo registrar: falta el instante de la pulsacion. Vuelve a intentarlo.";
            return RedirectToPage();
        }

        var empleado = await _sesion.SujetoActualAsync(ct);

        try
        {
            var resultado = await _fichajes.FicharAsync(empleado, tipo, instantePulsado.Value, clave.Value, ct);

            Confirmacion = tipo == TipoDeMarca.Entrada
                ? $"Entrada registrada a las {resultado.HoraLocal}."
                : $"Salida registrada a las {resultado.HoraLocal}.";
        }
        catch (SecuenciaInvalidaException)
        {
            // El dia no admite la marca Y no la tiene: es el unico caso en que no
            // hay nada registrado a lo que remitir al empleado.
            Aviso = "Ese fichaje no corresponde al estado de tu dia. Comprueba la hora y vuelve a intentarlo.";
        }

        return RedirectToPage();
    }

    private static DiaPresentable Vacio { get; } = new(
        DateOnly.MinValue, "\u2014", "\u2014", "Sin fichajes", null, null, null);
}
