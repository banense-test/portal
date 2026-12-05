namespace Portal.Contracts;

/// <summary>
/// El identificador de una persona en Active Directory (CON-006, CON-012).
///
/// Es el unico dato de una persona que el portal usa como clave, y su forma la
/// fija el sistema de registro: AD es la autoridad (CON-013). Se normaliza a
/// minusculas al entrar, una sola vez, para que la clave primaria de
/// categorias_del_trabajador no admita dos filas para la misma persona por una
/// diferencia de caja (CHECK empleado_id_ad = lower(empleado_id_ad)).
/// </summary>
public readonly record struct IdDeAd
{
    private IdDeAd(string valor) => Valor = valor;

    public string Valor { get; }

    public static IdDeAd Desde(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException("El identificador de AD no puede estar vacio.", nameof(valor));
        }

        return new IdDeAd(valor.Trim().ToLowerInvariant());
    }

    public override string ToString() => Valor ?? string.Empty;
}
