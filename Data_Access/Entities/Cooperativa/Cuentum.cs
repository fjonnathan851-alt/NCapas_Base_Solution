using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Cuentum
{
    public long CuentaId { get; set; }

    public string TipoCuentaId { get; set; } = null!;

    public int AgenciaId { get; set; }

    public long PersonaId { get; set; }

    public long EmpPersonaId { get; set; }

    public string CuentaNro { get; set; } = null!;

    public bool CuentaActiva { get; set; }

    public decimal CuentaSaldo { get; set; }

    public DateTime CuentaFechaApertura { get; set; }

    public virtual Agencium Agencia { get; set; } = null!;

    public virtual ICollection<Credito> Creditos { get; set; } = new List<Credito>();

    public virtual Empleado EmpPersona { get; set; } = null!;

    public virtual Cliente Persona { get; set; } = null!;

    public virtual TipoCuentum TipoCuenta { get; set; } = null!;

    public virtual ICollection<Transaccion> Transaccions { get; set; } = new List<Transaccion>();
}
