namespace Portal.Contracts;

/// <summary>El tipo pulsado no es el que el dia admite (CLS-012).</summary>
public sealed class SecuenciaInvalidaException : Exception
{
    public SecuenciaInvalidaException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>Una correccion sin motivo no es representable, ni en la firma ni en la tabla.</summary>
public sealed class MotivoRequeridoException : Exception
{
    public MotivoRequeridoException()
        : base("La correccion de un fichaje exige un motivo (NFR-003, FR-003).")
    {
    }
}

/// <summary>El nivel de permiso no alcanza la operacion (SS-F-02).</summary>
public sealed class AccesoDenegadoException : Exception
{
    public AccesoDenegadoException(NivelDePermiso exigido)
        : base($"La operacion exige el nivel {exigido}.")
    {
    }

    public AccesoDenegadoException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>No hay sesion OIDC validada: es el unico modulo que lee un claim (regla 2).</summary>
public sealed class NoAutenticadoException : Exception
{
    public NoAutenticadoException()
        : base("No hay una sesion de usuario validada.")
    {
    }
}

/// <summary>
/// El identificador no resuelve a ninguna persona en AD. FR-010 asigna la
/// categoria «desde la propia pantalla del directorio», es decir sobre una
/// persona que el directorio ha resuelto: un rastro sobre un identificador sin
/// resolver es el rastro de un acto sobre nadie (CR #7, NFR-003).
/// </summary>
public sealed class EmpleadoNoResueltoException : Exception
{
    public EmpleadoNoResueltoException(IdDeAd empleado)
        : base($"El empleado {empleado.Valor} no existe en el directorio.")
    {
        Empleado = empleado;
    }

    public IdDeAd Empleado { get; }
}
