namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: TipoCredito.
/// Representa una clasificación de tipo de crédito.
/// </summary>
public class TipoCredito
{
    /// <summary>
    /// Identificador único del tipo de crédito.
    /// </summary>
    public string Id { get; private set; } = null!;

    /// <summary>
    /// Descripción del tipo de crédito.
    /// </summary>
    public string Descripcion { get; private set; } = null!;

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal TipoCredito() { }

    /// <summary>
    /// Crea una nueva instancia de TipoCredito con validaciones.
    /// </summary>
    public TipoCredito(string id, string descripcion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id, nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(descripcion, nameof(descripcion));

        Id = id.Trim();
        Descripcion = descripcion.Trim();
    }

    /// <summary>
    /// Actualiza la descripción del tipo de crédito.
    /// </summary>
    public void ActualizarDescripcion(string descripcion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(descripcion, nameof(descripcion));
        Descripcion = descripcion.Trim();
    }
}
