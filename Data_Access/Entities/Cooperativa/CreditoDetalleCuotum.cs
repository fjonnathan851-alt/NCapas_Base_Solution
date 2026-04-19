using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class CreditoDetalleCuotum
{
    public long CredDetId { get; set; }

    public long CreditoId { get; set; }

    public long? PersonaId { get; set; }

    public int CredDetIdNroCuota { get; set; }

    public DateTime CredDetIdFecPagoEsp { get; set; }

    public DateTime? CredDetIdFecPagoReal { get; set; }

    public decimal CredDetIdCapital { get; set; }

    public decimal CredDetIdInteres { get; set; }

    public decimal? CredDetIdIntMora { get; set; }

    public decimal CredDetIdCapPend { get; set; }

    public string? CredDetIdObservaciones { get; set; }

    public virtual Credito Credito { get; set; } = null!;

    public virtual Empleado? Persona { get; set; }
}
