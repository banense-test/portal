using Portal.Contracts;

namespace Portal.Clockings;

/// <summary>
/// CLS-012 — que tipo de marca admite el dia.
///
/// La validacion vive aqui y no en la pagina: la pagina puede estar mostrando un
/// estado de hace cinco minutos, y el actor veria dos verdades sobre su propio
/// dia (SS-U-06).
///
/// La unicidad por dia y tipo del esquema hace que este validador y el indice
/// digan lo mismo: uno da el mensaje y el otro impide la carrera.
/// </summary>
public static class ValidadorDeSecuencia
{
    public static TipoDeMarca? TipoEsperado(DiaDeFichaje dia)
    {
        if (dia.Entrada is null)
        {
            return TipoDeMarca.Entrada;
        }

        if (dia.Salida is null)
        {
            return TipoDeMarca.Salida;
        }

        return null;
    }

    public static bool Admite(DiaDeFichaje dia, TipoDeMarca tipo) => TipoEsperado(dia) == tipo;
}
