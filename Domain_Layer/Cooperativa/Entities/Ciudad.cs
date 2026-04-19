namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Ciudad.
/// Representa una ciudad dentro del contexto de Cooperativa.
/// </summary>
public class Ciudad
{
    /// <summary>
    /// Identificador único de la ciudad.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Nombre de la ciudad.
    /// </summary>
    public string Nombre { get; private set; } = null!;

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Ciudad() { }

    /// <summary>
    /// Crea una nueva instancia de Ciudad con validaciones.
    /// </summary>
    public Ciudad(int id, string nombre)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        ArgumentException.ThrowIfNullOrWhiteSpace(nombre, nameof(nombre));

        Id = id;
        Nombre = nombre.Trim();
    }

    /// <summary>
    /// Actualiza el nombre de la ciudad.
    /// </summary>
    public void ActualizarNombre(string nombre)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre, nameof(nombre));
        Nombre = nombre.Trim();
    }
}
