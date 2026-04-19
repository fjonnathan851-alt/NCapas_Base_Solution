namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Agencia.
/// Representa una agencia dentro del contexto de Cooperativa.
/// </summary>
public class Agencia
{
    /// <summary>
    /// Identificador único de la agencia.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Identificador de la ciudad donde está ubicada la agencia.
    /// </summary>
    public int CiudadId { get; private set; }

    /// <summary>
    /// Nombre de la agencia.
    /// </summary>
    public string Nombre { get; private set; } = null!;

    /// <summary>
    /// Dirección de la agencia.
    /// </summary>
    public string Direccion { get; private set; } = null!;

    /// <summary>
    /// Número de teléfono de la agencia.
    /// </summary>
    public string Telefono { get; private set; } = null!;

    /// <summary>
    /// Latitud geográfica de la agencia (opcional).
    /// </summary>
    public double? Latitud { get; private set; }

    /// <summary>
    /// Longitud geográfica de la agencia (opcional).
    /// </summary>
    public double? Longitud { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Agencia() { }

    /// <summary>
    /// Crea una nueva instancia de Agencia con validaciones.
    /// </summary>
    public Agencia(
        int id,
        int ciudadId,
        string nombre,
        string direccion,
        string telefono,
        double? latitud = null,
        double? longitud = null)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));
        if (ciudadId <= 0)
            throw new ArgumentException("El CiudadId debe ser mayor a 0", nameof(ciudadId));

        ArgumentException.ThrowIfNullOrWhiteSpace(nombre, nameof(nombre));
        ArgumentException.ThrowIfNullOrWhiteSpace(direccion, nameof(direccion));
        ArgumentException.ThrowIfNullOrWhiteSpace(telefono, nameof(telefono));

        Id = id;
        CiudadId = ciudadId;
        Nombre = nombre.Trim();
        Direccion = direccion.Trim();
        Telefono = telefono.Trim();
        Latitud = latitud;
        Longitud = longitud;
    }

    /// <summary>
    /// Actualiza los datos de ubicación de la agencia.
    /// </summary>
    public void ActualizarUbicacion(string direccion, string telefono, double? latitud = null, double? longitud = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(direccion, nameof(direccion));
        ArgumentException.ThrowIfNullOrWhiteSpace(telefono, nameof(telefono));

        Direccion = direccion.Trim();
        Telefono = telefono.Trim();
        Latitud = latitud;
        Longitud = longitud;
    }
}
