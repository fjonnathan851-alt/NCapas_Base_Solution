namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Credito.
/// Representa un crédito otorgado dentro del contexto de Cooperativa.
/// </summary>
public class Credito
{
    /// <summary>
    /// Identificador único del crédito.
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// Identificador del tipo de crédito (opcional).
    /// </summary>
    public string? TipoCreditoId { get; private set; }

    /// <summary>
    /// Identificador de la cuenta asociada al crédito.
    /// </summary>
    public long CuentaId { get; private set; }

    /// <summary>
    /// Identificador del empleado que otorgó el crédito.
    /// </summary>
    public long PersonaId { get; private set; }

    /// <summary>
    /// Fecha de registro del crédito.
    /// </summary>
    public DateTime FechaRegistro { get; private set; }

    /// <summary>
    /// Fecha de concesión del crédito.
    /// </summary>
    public DateTime FechaConcesion { get; private set; }

    /// <summary>
    /// Indica si el crédito está activo.
    /// </summary>
    public bool Activo { get; private set; }

    /// <summary>
    /// Monto del crédito.
    /// </summary>
    public decimal Monto { get; private set; }

    /// <summary>
    /// Plazo del crédito en meses.
    /// </summary>
    public int Plazo { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Credito() { }

    /// <summary>
    /// Crea una nueva instancia de Credito con validaciones.
    /// </summary>
    public Credito(
        long id,
        string? tipoCreditoId,
        long cuentaId,
        long personaId,
        DateTime fechaRegistro,
        DateTime fechaConcesion,
        bool activo,
        decimal monto,
        int plazo)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));
        if (cuentaId <= 0)
            throw new ArgumentException("El CuentaId debe ser mayor a 0", nameof(cuentaId));
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a 0", nameof(monto));
        if (plazo <= 0)
            throw new ArgumentException("El plazo debe ser mayor a 0", nameof(plazo));

        Id = id;
        TipoCreditoId = tipoCreditoId?.Trim();
        CuentaId = cuentaId;
        PersonaId = personaId;
        FechaRegistro = fechaRegistro;
        FechaConcesion = fechaConcesion;
        Activo = activo;
        Monto = monto;
        Plazo = plazo;
    }

    /// <summary>
    /// Desactiva el crédito.
    /// </summary>
    public void Desactivar()
    {
        Activo = false;
    }

    /// <summary>
    /// Activa el crédito.
    /// </summary>
    public void Activar()
    {
        Activo = true;
    }
}
