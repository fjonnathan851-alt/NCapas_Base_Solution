using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Transaccion
{
    public long TransaccionId { get; set; }

    public int AgenciaId { get; set; }

    public long? CuentaId { get; set; }

    public string? TipoTransId { get; set; }

    public long PersonaId { get; set; }

    public DateTime TransaccionFecha { get; set; }

    public decimal TransaccionMonto { get; set; }

    public virtual Agencium Agencia { get; set; } = null!;

    public virtual Cuentum? Cuenta { get; set; }

    public virtual Empleado Persona { get; set; } = null!;

    public virtual TipoTransaccion? TipoTrans { get; set; }
}
