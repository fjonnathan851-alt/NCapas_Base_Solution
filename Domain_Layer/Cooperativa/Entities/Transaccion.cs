namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Transaccion.
/// Representa una transacción dentro del contexto de Cooperativa.
/// </summary>
public class Transaccion
{
    /// <summary>
    /// Identificador único de la transacción.
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// Identificador de la agencia donde se realizó la transacción.
    /// </summary>
    public int AgenciaId { get; private set; }

    /// <summary>
    /// Identificador de la cuenta asociada a la transacción.
    /// </summary>
    public long? CuentaId { get; private set; }

    /// <summary>
    /// Identificador del empleado que realizó la transacción.
    /// </summary>
    public long PersonaId { get; private set; }

    /// <summary>
    /// Identificador del tipo de transacción.
    /// </summary>
    public string? TipoTransaccionId { get; private set; }

    /// <summary>
    /// Fecha de la transacción.
    /// </summary>
    public DateTime Fecha { get; private set; }

    /// <summary>
    /// Monto de la transacción.
    /// </summary>
    public decimal Monto { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Transaccion() { }

    /// <summary>
    /// Crea una nueva instancia de Transaccion con validaciones.
    /// </summary>
    public Transaccion(
        long id,
        int agenciaId,
        long? cuentaId,
        long personaId,
        string? tipoTransaccionId,
        DateTime fecha,
        decimal monto)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a 0", nameof(monto));

        Id = id;
        AgenciaId = agenciaId;
        CuentaId = cuentaId;
        PersonaId = personaId;
        TipoTransaccionId = tipoTransaccionId?.Trim();
        Fecha = fecha;
        Monto = monto;
    }
}
