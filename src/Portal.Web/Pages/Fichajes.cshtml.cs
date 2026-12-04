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
/// sitios y la pagina podria contradecir al servidor. La fila «Un calculo de que
/// boton de fichaje mostrar» de «Donde vive cada cosa» asigna esa responsabilidad
/// a la pagina, y no al script de cliente.
///
/// El page model NO sella el instante ni genera la clave: los recibe del script
/// de la pagina, que es el que esta en el puesto del empleado. Es CON-021 y
/// ADR-003 vistos desde la capa visual.
///
/// <para>
/// RESIDUO DE CONFORMIDAD DECLARADO, no un desvio oculto. La regla 1 de la vista
/// de implementacion dice que fuera de Program.cs ningun fichero de Portal.Web
/// nombra un tipo de un modulo de dominio, y este fichero nombra
/// ValidadorDeSecuencia y CalculadoraDePeriodo, de Portal.Clockings.
///
/// Las dos filas del SAD que lo causan se satisfacen a la vez solo si INT-002
/// entrega el dia ya resuelto para presentacion —la pagina decide el boton, y la
/// conversion a Europe/Madrid vive en COMP-004 con «ninguna pagina» como sitio
/// prohibido—, y cambiar la forma de INT-002 es una decision de arquitectura que
/// CR #6 reserva a la CCB. Se declara para que el Code Reviewer lo vea y para que
/// el Software Architect decida; no se rodea cambiando el contrato por cuenta de
/// esta disciplina.
/// </para>
/// </summary>
public sealed class FichajesModel : PageModel
{
    private const string FormatoDeHora = "HH:mm";
    private const string FormatoDeFecha = "dd/MM/yyyy";

    private readonly IRegistroDeFichajes _fichajes;
    private readonly ISesionDeUsuario _sesion;
    private readonly TimeZoneInfo _zona;

    public FichajesModel(IRegistroDeFichajes fichajes, ISesionDeUsuario sesion, TimeZoneInfo zona)
    {
        _fichajes = fichajes;
        _sesion = sesion;
        _zona = zona;
    }

    public DiaDeFichaje Dia { get; private set; } = new(DateOnly.MinValue, null, null, EstadoDelDia.SinMarcas, null);

    public IReadOnlyList<DiaDeFichaje> Historico { get; private set; } = [];

    /// <summary>El tipo que el boton ofrece, o null si el dia ya tiene las dos marcas.</summary>
    public TipoDeMarca? TipoDelBoton => ValidadorDeSecuencia.TipoEsperado(Dia);

    /// <summary>El texto del boton, decidido por el servidor al renderizar.</summary>
    public string TextoDelBoton => TipoDelBoton == TipoDeMarca.Entrada ? "Fichar Entrada" : "Fichar Salida";

    /// <summary>La clase del boton en sus dos estados: verde al entrar, rojo al salir.</summary>
    public string ClaseDelBoton => TipoDelBoton == TipoDeMarca.Entrada ? "btn btn-in" : "btn btn-out";

    /// <summary>
    /// El historico ya formateado. Es la mitad visual de la conversion: el dia y
    /// las dos horas llegan resueltos y la vista no toca un instante
    /// (Implementation Model#F7).
    /// </summary>
    public IReadOnlyList<FilaDeHistorico> Filas { get; private set; } = [];

    public string EstadoDelDiaTexto => Dia.Estado switch
    {
        EstadoDelDia.Completo => "Completo",
        EstadoDelDia.Corregido => "Corregido por RRHH",
        EstadoDelDia.EnProgreso => "En progreso",
        _ => "Sin fichajes"
    };

    [TempData]
    public string? Confirmacion { get; set; }

    [TempData]
    public string? Aviso { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        var empleado = await _sesion.SujetoActualAsync(ct);
        Dia = await _fichajes.EstadoDelDiaAsync(empleado, ct);
        Historico = await _fichajes.MesEnCursoAsync(empleado, ct);
        Filas = Historico.Select(APresentar).ToList();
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

            var hora = CalculadoraDePeriodo.AHoraLocal(resultado.Marca.InstantePulsacion, _zona)
                .ToString(FormatoDeHora);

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

    /// <summary>Un dia del historico con su fecha y sus dos horas ya rendidas.</summary>
    public sealed record FilaDeHistorico(string Fecha, string Entrada, string Salida, string Estado);

    private FilaDeHistorico APresentar(DiaDeFichaje dia) =>
        new(
            dia.FechaLocal.ToString(FormatoDeFecha),
            Hora(dia.Entrada),
            Hora(dia.Salida),
            dia.Estado switch
            {
                EstadoDelDia.Completo => "Completo",
                EstadoDelDia.Corregido => "Corregido",
                EstadoDelDia.EnProgreso => "En progreso",
                _ => "Sin fichajes"
            });

    /// <summary>
    /// La ausencia de marca se rinde como raya y no como cadena vacia: la
    /// distincion entre «no hay marca» y «hay una marca vacia» importa (SS-U-08).
    /// </summary>
    private string Hora(MarcaDeFichaje? marca) => marca is null
        ? "—"
        : CalculadoraDePeriodo.AHoraLocal(marca.InstantePulsacion, _zona).ToString(FormatoDeHora);
}
