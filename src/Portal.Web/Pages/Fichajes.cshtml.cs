using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Clockings;
using Portal.Contracts;

namespace Portal.Web.Pages;

/// <summary>
/// CLS-001 FichajePageModel — UC-001 y UC-004.
///
/// El boton unico y su texto salen del estado del dia que se sirve al
/// renderizar (SS-U-06): una segunda frontera dejaria el estado del dia en dos
/// sitios y la pagina podria contradecir al servidor.
///
/// El page model NO sella el instante ni genera la clave: los recibe del script
/// de la pagina, que es el que esta en el puesto del empleado. Es CON-021 y
/// ADR-003 vistos desde la capa visual, y es la razon por la que FicharAsync los
/// pide como parametros.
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

    public DiaDeFichaje Dia { get; private set; } = new(DateOnly.MinValue, null, null, EstadoDelDia.SinMarcas, null);

    public IReadOnlyList<DiaDeFichaje> Historico { get; private set; } = [];

    /// <summary>El tipo que el boton ofrece, o null si el dia ya tiene las dos marcas.</summary>
    public TipoDeMarca? TipoDelBoton => ValidadorDeSecuencia.TipoEsperado(Dia);

    [TempData]
    public string? Confirmacion { get; set; }

    [TempData]
    public string? Aviso { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        var empleado = await _sesion.SujetoActualAsync(ct);
        Dia = await _fichajes.EstadoDelDiaAsync(empleado, ct);
        Historico = await _fichajes.MesEnCursoAsync(empleado, ct);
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

            var hora = CalculadoraDePeriodo.AHoraLocal(resultado.Marca.InstantePulsacion, ZonaDeMadrid.Resolver())
                .ToString("HH:mm");

            Confirmacion = tipo == TipoDeMarca.Entrada
                ? $"Entrada registrada a las {hora}."
                : $"Salida registrada a las {hora}.";
        }
        catch (SecuenciaInvalidaException)
        {
            // El dia no admite la marca Y no la tiene: es el unico caso en que no
            // hay nada registrado a lo que remitir al empleado.
            Aviso = "Ese fichaje no corresponde al estado de tu dia. Comprueba la hora y vuelve a intentarlo.";
        }

        return RedirectToPage();
    }
}
