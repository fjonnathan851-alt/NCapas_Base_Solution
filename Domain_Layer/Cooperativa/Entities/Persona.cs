namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Persona.
/// Representa una persona dentro del contexto de Cooperativa.
/// Encapsula la lógica de negocio y valida los estados válidos de una persona.
/// </summary>
public class Persona
{
    /// <summary>
    /// Identificador único de la persona.
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// Número de identificación de la persona (cédula, pasaporte, etc.).
    /// </summary>
    public string Identificacion { get; private set; } = null!;

    /// <summary>
    /// Nombres de la persona.
    /// </summary>
    public string Nombres { get; private set; } = null!;

    /// <summary>
    /// Apellidos de la persona.
    /// </summary>
    public string Apellidos { get; private set; } = null!;

    /// <summary>
    /// Dirección de residencia de la persona.
    /// </summary>
    public string Direccion { get; private set; } = null!;

    /// <summary>
    /// Número de teléfono de la persona (opcional).
    /// </summary>
    public string? Telefono { get; private set; }

    /// <summary>
    /// Correo electrónico de la persona.
    /// </summary>
    public string Email { get; private set; } = null!;

    /// <summary>
    /// Fecha de nacimiento de la persona (opcional).
    /// </summary>
    public DateTime? FechaNacimiento { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// NO usar en código de dominio.
    /// </summary>
    internal Persona() { }

    /// <summary>
    /// Crea una nueva instancia de Persona con validaciones.
    /// </summary>
    /// <param name="id">Identificador único de la persona.</param>
    /// <param name="identificacion">Número de identificación de la persona.</param>
    /// <param name="nombres">Nombres de la persona.</param>
    /// <param name="apellidos">Apellidos de la persona.</param>
    /// <param name="direccion">Dirección de la persona.</param>
    /// <param name="telefono">Número de teléfono de la persona (opcional).</param>
    /// <param name="email">Correo electrónico de la persona.</param>
    /// <param name="fechaNacimiento">Fecha de nacimiento de la persona (opcional).</param>
    /// <exception cref="ArgumentOutOfRangeException">Si id es menor o igual a 0.</exception>
    /// <exception cref="ArgumentException">Si algún campo requerido es nulo, vacío o whitespace.</exception>
    public Persona(
        long id,
        string identificacion,
        string nombres,
        string apellidos,
        string direccion,
        string? telefono,
        string email,
        DateTime? fechaNacimiento)
    {
        // Validación de ID
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(id, 0, nameof(id));

        // Validación de campos requeridos
        ArgumentException.ThrowIfNullOrWhiteSpace(identificacion, nameof(identificacion));
        ArgumentException.ThrowIfNullOrWhiteSpace(nombres, nameof(nombres));
        ArgumentException.ThrowIfNullOrWhiteSpace(apellidos, nameof(apellidos));
        ArgumentException.ThrowIfNullOrWhiteSpace(direccion, nameof(direccion));
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

        // Validación de formato de email
        if (!ValidarFormatoEmail(email))
            throw new ArgumentException("El formato del email es inválido", nameof(email));

        // Asignación de propiedades
        Id = id;
        Identificacion = identificacion.Trim();
        Nombres = nombres.Trim();
        Apellidos = apellidos.Trim();
        Direccion = direccion.Trim();
        Telefono = telefono?.Trim();
        Email = email.Trim().ToLower();
        FechaNacimiento = fechaNacimiento;
    }

    /// <summary>
    /// Actualiza los datos de contacto de la persona.
    /// </summary>
    /// <param name="direccion">Nueva dirección de la persona.</param>
    /// <param name="telefono">Nuevo número de teléfono (opcional).</param>
    /// <param name="email">Nuevo correo electrónico.</param>
    /// <exception cref="ArgumentException">Si algún campo requerido es nulo, vacío o whitespace.</exception>
    public void ActualizarDatos(string direccion, string? telefono, string email)
    {
        // Validación de campos requeridos
        ArgumentException.ThrowIfNullOrWhiteSpace(direccion, nameof(direccion));
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

        // Validación de formato de email
        if (!ValidarFormatoEmail(email))
            throw new ArgumentException("El formato del email es inválido", nameof(email));

        // Actualización de propiedades
        Direccion = direccion.Trim();
        Telefono = telefono?.Trim();
        Email = email.Trim().ToLower();
    }

    /// <summary>
    /// Cambia el nombre y apellido de la persona.
    /// </summary>
    /// <param name="nombres">Nuevos nombres de la persona.</param>
    /// <param name="apellidos">Nuevos apellidos de la persona.</param>
    /// <exception cref="ArgumentException">Si algún campo requerido es nulo, vacío o whitespace.</exception>
    public void CambiarNombre(string nombres, string apellidos)
    {
        // Validación de campos requeridos
        ArgumentException.ThrowIfNullOrWhiteSpace(nombres, nameof(nombres));
        ArgumentException.ThrowIfNullOrWhiteSpace(apellidos, nameof(apellidos));

        // Actualización de propiedades
        Nombres = nombres.Trim();
        Apellidos = apellidos.Trim();
    }

    /// <summary>
    /// Valida el formato básico de un email.
    /// </summary>
    private static bool ValidarFormatoEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}