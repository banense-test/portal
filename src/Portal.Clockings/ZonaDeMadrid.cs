namespace Portal.Clockings;

/// <summary>
/// La zona del portal, resuelta una sola vez.
///
/// La conversion a Europe/Madrid ocurre en exactamente dos sitios —al renderizar
/// y al escribir el CSV (SS-R-07, SS-A-04)— y esa regla es verificable porque
/// todos los puntos de conversion piden la zona aqui y no por su cuenta.
///
/// Se busca primero el identificador IANA y despues el de Windows: el desarrollo
/// y la CI corren sobre un runtime que entiende IANA, y el despliegue es Windows
/// Server interno (CON-007). Sin la segunda busqueda el portal arrancaria con la
/// zona del servidor y el borde del mes dejaria de ser el declarado.
/// </summary>
public static class ZonaDeMadrid
{
    public static TimeZoneInfo Resolver()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Romance Standard Time");
        }
    }
}
