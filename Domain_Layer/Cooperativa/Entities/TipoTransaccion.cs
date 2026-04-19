namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: TipoTransaccion.
/// Representa una clasificación de tipo de transacción.
/// </summary>
public class TipoTransaccion
{
    /// <summary>
    /// Identificador único del tipo de transacción.
    /// </summary>
    public string Id { get; private set; } = null!;

    /// <summary>
    /// Descripción del tipo de transacción.
    /// </summary>
    public string Descripcion { get; private set; } = null!;

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal TipoTransaccion() { }

    /// <summary>
    /// Crea una nueva instancia de TipoTransaccion con validaciones.
    /// </summary>
    public TipoTransaccion(string id, string descripcion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id, nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(descripcion, nameof(descripcion));

        Id = id.Trim();
        Descripcion = descripcion.Trim();
    }

    /// <summary>
    /// Actualiza la descripción del tipo de transacción.
    /// </summary>
    public void ActualizarDescripcion(string descripcion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(descripcion, nameof(descripcion));
        Descripcion = descripcion.Trim();
    }
}
