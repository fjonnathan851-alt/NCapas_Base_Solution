namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: TipoCuenta.
/// Representa una clasificación de tipo de cuenta.
/// </summary>
public class TipoCuenta
{
    /// <summary>
    /// Identificador único del tipo de cuenta.
    /// </summary>
    public string Id { get; private set; } = null!;

    /// <summary>
    /// Nombre del tipo de cuenta.
    /// </summary>
    public string Nombre { get; private set; } = null!;

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal TipoCuenta() { }

    /// <summary>
    /// Crea una nueva instancia de TipoCuenta con validaciones.
    /// </summary>
    public TipoCuenta(string id, string nombre)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id, nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre, nameof(nombre));

        Id = id.Trim();
        Nombre = nombre.Trim();
    }

    /// <summary>
    /// Actualiza el nombre del tipo de cuenta.
    /// </summary>
    public void ActualizarNombre(string nombre)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre, nameof(nombre));
        Nombre = nombre.Trim();
    }
}
