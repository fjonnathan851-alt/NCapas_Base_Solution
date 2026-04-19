using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Empleado
{
    public long PersonaId { get; set; }

    public int AgenciaId { get; set; }

    public string EmpleadoCargo { get; set; } = null!;

    public DateTime EmpleadoFechaIngreso { get; set; }

    public decimal EmpleadoSalario { get; set; }

    public virtual Agencium Agencia { get; set; } = null!;

    public virtual ICollection<CreditoDetalleCuotum> CreditoDetalleCuota { get; set; } = new List<CreditoDetalleCuotum>();

    public virtual ICollection<Credito> Creditos { get; set; } = new List<Credito>();

    public virtual ICollection<Cuentum> Cuenta { get; set; } = new List<Cuentum>();

    public virtual Persona Persona { get; set; } = null!;

    public virtual ICollection<Transaccion> Transaccions { get; set; } = new List<Transaccion>();
}
