namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: CreditoDetalleCuota.
/// Representa el detalle de una cuota de un crédito dentro del contexto de Cooperativa.
/// </summary>
public class CreditoDetalleCuota
{
    /// <summary>
    /// Identificador único del detalle de cuota.
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// Identificador del crédito asociado.
    /// </summary>
    public long CreditoId { get; private set; }

    /// <summary>
    /// Identificador del empleado que cobra la cuota.
    /// </summary>
    public long? PersonaId { get; private set; }

    /// <summary>
    /// Número de cuota.
    /// </summary>
    public int NumeroCuota { get; private set; }

    /// <summary>
    /// Monto del capital de la cuota.
    /// </summary>
    public decimal Capital { get; private set; }

    /// <summary>
    /// Monto del interés de la cuota.
    /// </summary>
    public decimal Interes { get; private set; }

    /// <summary>
    /// Monto de interés por mora.
    /// </summary>
    public decimal InteresMora { get; private set; }

    /// <summary>
    /// Capital pendiente de pago.
    /// </summary>
    public decimal CapitalPendiente { get; private set; }

    /// <summary>
    /// Fecha esperada de pago.
    /// </summary>
    public DateTime? FechaPagoEsperada { get; private set; }

    /// <summary>
    /// Fecha real de pago.
    /// </summary>
    public DateTime? FechaPagoReal { get; private set; }

    /// <summary>
    /// Observaciones sobre la cuota.
    /// </summary>
    public string? Observaciones { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal CreditoDetalleCuota() { }

    /// <summary>
    /// Crea una nueva instancia de CreditoDetalleCuota con validaciones.
    /// </summary>
    public CreditoDetalleCuota(
        long id,
        long creditoId,
        long? personaId,
        int numeroCuota,
        decimal capital,
        decimal interes,
        decimal interesMora,
        decimal capitalPendiente,
        DateTime? fechaPagoEsperada,
        DateTime? fechaPagoReal,
        string? observaciones)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));
        if (creditoId <= 0)
            throw new ArgumentException("El CreditoId debe ser mayor a 0", nameof(creditoId));
        if (numeroCuota <= 0)
            throw new ArgumentException("El número de cuota debe ser mayor a 0", nameof(numeroCuota));
        if (capital < 0)
            throw new ArgumentException("El capital no puede ser negativo", nameof(capital));
        if (interes < 0)
            throw new ArgumentException("El interés no puede ser negativo", nameof(interes));
        if (interesMora < 0)
            throw new ArgumentException("El interés de mora no puede ser negativo", nameof(interesMora));
        if (capitalPendiente < 0)
            throw new ArgumentException("El capital pendiente no puede ser negativo", nameof(capitalPendiente));

        Id = id;
        CreditoId = creditoId;
        PersonaId = personaId;
        NumeroCuota = numeroCuota;
        Capital = capital;
        Interes = interes;
        InteresMora = interesMora;
        CapitalPendiente = capitalPendiente;
        FechaPagoEsperada = fechaPagoEsperada;
        FechaPagoReal = fechaPagoReal;
        Observaciones = observaciones?.Trim();
    }

    /// <summary>
    /// Registra el pago de la cuota.
    /// </summary>
    public void RegistrarPago(DateTime fechaPago, string? observaciones = null)
    {
        FechaPagoReal = fechaPago;
        CapitalPendiente = 0;
        Observaciones = observaciones?.Trim();
    }
}
