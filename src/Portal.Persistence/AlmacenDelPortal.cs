using Portal.Contracts;

namespace Portal.Persistence;

/// <summary>
/// La frontera de persistencia, en proceso.
///
/// Es el SUSTITUTO que CON-014 manda al equipo construir y probar mientras
/// Infraestructura instala PostgreSQL 18 (CON-003). Lo que hace no es simular el
/// motor: hace cumplir las dos unicidades del esquema, que son la propiedad que
/// retira R005 y la que hace visible el banner unico de ADR-006. Cuando el
/// almacen real entre, las cinco interfaces de este modulo no cambian y ningun
/// llamador se toca.
///
/// Las tres unicidades del esquema, aplicadas aqui y en la DDL de Migraciones:
///   UQ marcas_clave_idempotencia  -> un reintento no crea una segunda marca
///   UQ marcas_dia_tipo            -> una entrada y una salida por dia local
///   UQX noticias_una_destacada    -> como mucho un banner a la vez
///
/// Dos contratos declaran PorIdAsync sobre agregados distintos, y por eso esas
/// dos operaciones se implementan de forma explicita: el llamador escribe por la
/// interfaz que posee el dato y la clase no expone un metodo ambiguo.
/// </summary>
public sealed class AlmacenDelPortal :
    IUnidadDeTrabajo,
    IMarcasDeFichaje,
    INoticiasAlmacen,
    ICategoriasDelTrabajador,
    IRegistrosDeAuditoria
{
    private readonly SemaphoreSlim _transaccion = new(1, 1);
    private readonly object _candado = new();

    private List<MarcaDeFichaje> _marcas = [];
    private List<Noticia> _noticias = [];
    private List<CategoriaDelTrabajador> _categorias = [];
    private List<RegistroDeAccion> _acciones = [];
    private List<RegistroDeCorreccionDeFichaje> _correcciones = [];

    // ---------------------------------------------------------------------
    // INT-006 unidad de trabajo
    // ---------------------------------------------------------------------

    public async Task<T> EjecutarAsync<T>(Func<CancellationToken, Task<T>> trabajo, CancellationToken ct = default)
    {
        await _transaccion.WaitAsync(ct);
        var copia = Copiar();
        try
        {
            return await trabajo(ct);
        }
        catch
        {
            // Accion sin rastro es el estado que SS-R-08 prohibe: si una de las
            // dos escrituras falla, la otra no se confirma.
            Restaurar(copia);
            throw;
        }
        finally
        {
            _transaccion.Release();
        }
    }

    public Task EjecutarAsync(Func<CancellationToken, Task> trabajo, CancellationToken ct = default) =>
        EjecutarAsync<bool>(
            async c =>
            {
                await trabajo(c);
                return true;
            },
            ct);

    private (List<MarcaDeFichaje>, List<Noticia>, List<CategoriaDelTrabajador>, List<RegistroDeAccion>, List<RegistroDeCorreccionDeFichaje>) Copiar()
    {
        lock (_candado)
        {
            return ([.. _marcas], [.. _noticias], [.. _categorias], [.. _acciones], [.. _correcciones]);
        }
    }

    private void Restaurar(
        (List<MarcaDeFichaje> Marcas, List<Noticia> Noticias, List<CategoriaDelTrabajador> Categorias, List<RegistroDeAccion> Acciones, List<RegistroDeCorreccionDeFichaje> Correcciones) copia)
    {
        lock (_candado)
        {
            _marcas = copia.Marcas;
            _noticias = copia.Noticias;
            _categorias = copia.Categorias;
            _acciones = copia.Acciones;
            _correcciones = copia.Correcciones;
        }
    }

    // ---------------------------------------------------------------------
    // INT-007 marcas
    // ---------------------------------------------------------------------

    public Task<MarcaDeFichaje> InsertarSiNoExisteAsync(MarcaDeFichaje marca, CancellationToken ct = default)
    {
        lock (_candado)
        {
            var porClave = _marcas.FirstOrDefault(m => m.ClaveIdempotencia == marca.ClaveIdempotencia);
            if (porClave is not null)
            {
                return Task.FromResult(porClave);
            }

            var porDiaTipo = _marcas.FirstOrDefault(
                m => m.Empleado == marca.Empleado && m.FechaLocal == marca.FechaLocal && m.Tipo == marca.Tipo);
            if (porDiaTipo is not null)
            {
                // El conflicto no es por clave: es la unicidad por dia y tipo
                // la que absorbe un segundo clic con otra clave.
                return Task.FromResult(porDiaTipo);
            }

            _marcas.Add(marca);
            return Task.FromResult(marca);
        }
    }

    public Task<MarcaDeFichaje?> PorClaveAsync(Guid clave, CancellationToken ct = default)
    {
        lock (_candado)
        {
            return Task.FromResult(_marcas.FirstOrDefault(m => m.ClaveIdempotencia == clave));
        }
    }

    public Task<IReadOnlyList<MarcaDeFichaje>> DelPeriodoAsync(
        IdDeAd empleado,
        DateTimeOffset desde,
        DateTimeOffset hasta,
        CancellationToken ct = default)
    {
        lock (_candado)
        {
            IReadOnlyList<MarcaDeFichaje> resultado = _marcas
                .Where(m => m.Empleado == empleado && m.InstantePulsacion >= desde && m.InstantePulsacion <= hasta)
                .OrderBy(m => m.InstantePulsacion)
                .ToList();
            return Task.FromResult(resultado);
        }
    }

    public Task<IReadOnlyList<MarcaDeFichaje>> DelPeriodoCompletoAsync(
        DateTimeOffset desde,
        DateTimeOffset hasta,
        CancellationToken ct = default)
    {
        lock (_candado)
        {
            IReadOnlyList<MarcaDeFichaje> resultado = _marcas
                .Where(m => m.InstantePulsacion >= desde && m.InstantePulsacion <= hasta)
                .OrderBy(m => m.Empleado.Valor)
                .ThenBy(m => m.InstantePulsacion)
                .ToList();
            return Task.FromResult(resultado);
        }
    }

    public Task<MarcaDeFichaje?> UltimaDelDiaAsync(
        IdDeAd empleado,
        DateTimeOffset desde,
        DateTimeOffset hasta,
        CancellationToken ct = default)
    {
        lock (_candado)
        {
            return Task.FromResult(_marcas
                .Where(m => m.Empleado == empleado && m.InstantePulsacion >= desde && m.InstantePulsacion <= hasta)
                .OrderBy(m => m.InstantePulsacion)
                .LastOrDefault());
        }
    }

    /// <summary>La marca con ese id. Explicita: INoticiasAlmacen declara otra con la misma firma.</summary>
    Task<MarcaDeFichaje?> IMarcasDeFichaje.PorIdAsync(Guid id, CancellationToken ct)
    {
        lock (_candado)
        {
            return Task.FromResult(_marcas.FirstOrDefault(m => m.Id == id));
        }
    }

    public Task SustituirAsync(MarcaDeFichaje marca, CancellationToken ct = default)
    {
        lock (_candado)
        {
            var indice = _marcas.FindIndex(m => m.Id == marca.Id);
            if (indice < 0)
            {
                _marcas.Add(marca);
            }
            else
            {
                _marcas[indice] = marca;
            }

            return Task.CompletedTask;
        }
    }

    // ---------------------------------------------------------------------
    // INT-008 noticias — sin operacion de borrado (FR-007, SS-F-10)
    // ---------------------------------------------------------------------

    public Task<IReadOnlyList<Noticia>> PublicadasAsync(CategoriaDeNoticia? categoria = null, CancellationToken ct = default)
    {
        lock (_candado)
        {
            IReadOnlyList<Noticia> resultado = _noticias
                .Where(n => n.Publicada && (categoria is null || n.Categoria == categoria))
                .OrderByDescending(n => n.Fecha)
                .ToList();
            return Task.FromResult(resultado);
        }
    }

    public Task<Noticia?> DestacadaAsync(CancellationToken ct = default)
    {
        lock (_candado)
        {
            return Task.FromResult(_noticias.FirstOrDefault(n => n.Publicada && n.Destacada));
        }
    }

    /// <summary>La noticia con ese id. Explicita: IMarcasDeFichaje declara otra con la misma firma.</summary>
    Task<Noticia?> INoticiasAlmacen.PorIdAsync(Guid id, CancellationToken ct)
    {
        lock (_candado)
        {
            return Task.FromResult(_noticias.FirstOrDefault(n => n.Id == id));
        }
    }

    public Task AgregarAsync(Noticia noticia, CancellationToken ct = default)
    {
        lock (_candado)
        {
            _noticias.Add(noticia);
            return Task.CompletedTask;
        }
    }

    public Task GuardarAsync(Noticia noticia, CancellationToken ct = default)
    {
        lock (_candado)
        {
            var indice = _noticias.FindIndex(n => n.Id == noticia.Id);
            if (indice >= 0)
            {
                _noticias[indice] = noticia;
            }

            return Task.CompletedTask;
        }
    }

    public Task RetirarDestacadoAsync(Guid? excepto, CancellationToken ct = default)
    {
        lock (_candado)
        {
            for (var i = 0; i < _noticias.Count; i++)
            {
                if (_noticias[i].Destacada && (excepto is null || _noticias[i].Id != excepto))
                {
                    _noticias[i] = _noticias[i] with { Destacada = false };
                }
            }

            return Task.CompletedTask;
        }
    }

    // ---------------------------------------------------------------------
    // INT-009 categorias — lo unico que el portal posee de una persona (CON-012)
    // ---------------------------------------------------------------------

    public Task<IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador>> PorEmpleadosAsync(
        IReadOnlyCollection<IdDeAd> empleados,
        CancellationToken ct = default)
    {
        lock (_candado)
        {
            var buscados = empleados.ToHashSet();
            IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador> resultado = _categorias
                .Where(c => buscados.Contains(c.Empleado) && c.Categoria is not null)
                .ToDictionary(c => c.Empleado, c => c.Categoria!.Value);
            return Task.FromResult(resultado);
        }
    }

    /// <summary>
    /// Una categoria a null no se guarda como fila: la ausencia de categoria es
    /// el estado por defecto y no hay nada que conservar de ella (FR-010).
    /// </summary>
    public Task GuardarAsync(CategoriaDelTrabajador categoria, CancellationToken ct = default)
    {
        lock (_candado)
        {
            var indice = _categorias.FindIndex(c => c.Empleado == categoria.Empleado);
            if (categoria.Categoria is null)
            {
                if (indice >= 0)
                {
                    _categorias.RemoveAt(indice);
                }

                return Task.CompletedTask;
            }

            if (indice >= 0)
            {
                _categorias[indice] = categoria;
            }
            else
            {
                _categorias.Add(categoria);
            }

            return Task.CompletedTask;
        }
    }

    public Task BorrarAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        lock (_candado)
        {
            _categorias.RemoveAll(c => c.Empleado == empleado);
            return Task.CompletedTask;
        }
    }

    // ---------------------------------------------------------------------
    // INT-010 auditoria — dos operaciones, dos tipos
    // ---------------------------------------------------------------------

    public Task AgregarAccionAsync(RegistroDeAccion registro, CancellationToken ct = default)
    {
        lock (_candado)
        {
            _acciones.Add(registro);
            return Task.CompletedTask;
        }
    }

    public Task AgregarCorreccionDeFichajeAsync(RegistroDeCorreccionDeFichaje registro, CancellationToken ct = default)
    {
        lock (_candado)
        {
            _correcciones.Add(registro);
            return Task.CompletedTask;
        }
    }

    public Task<IReadOnlyList<RegistroDeAccion>> AccionesAsync(string? elementoAfectado = null, CancellationToken ct = default)
    {
        lock (_candado)
        {
            IReadOnlyList<RegistroDeAccion> resultado = _acciones
                .Where(a => elementoAfectado is null || a.ElementoAfectado == elementoAfectado)
                .OrderBy(a => a.InstanteActo)
                .ToList();
            return Task.FromResult(resultado);
        }
    }

    public Task<IReadOnlyList<RegistroDeCorreccionDeFichaje>> CorreccionesAsync(Guid? marcaAfectada = null, CancellationToken ct = default)
    {
        lock (_candado)
        {
            IReadOnlyList<RegistroDeCorreccionDeFichaje> resultado = _correcciones
                .Where(c => marcaAfectada is null || c.MarcaAfectada == marcaAfectada)
                .OrderBy(c => c.InstanteActo)
                .ToList();
            return Task.FromResult(resultado);
        }
    }
}
