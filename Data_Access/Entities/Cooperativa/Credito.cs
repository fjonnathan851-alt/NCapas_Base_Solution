using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Credito
{
    public long CreditoId { get; set; }

    public string? TipoCredId { get; set; }

    public long CuentaId { get; set; }

    public long PersonaId { get; set; }

    public DateTime CreditoFechaReg { get; set; }

    public DateTime CreditoFechaConcesion { get; set; }

    public bool CreditoActivo { get; set; }

    public decimal CreditoMonto { get; set; }

    public int CreditoPlazo { get; set; }

    public virtual ICollection<CreditoDetalleCuotum> CreditoDetalleCuota { get; set; } = new List<CreditoDetalleCuotum>();

    public virtual Cuentum Cuenta { get; set; } = null!;

    public virtual Empleado Persona { get; set; } = null!;

    public virtual TipoCredito? TipoCred { get; set; }

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
