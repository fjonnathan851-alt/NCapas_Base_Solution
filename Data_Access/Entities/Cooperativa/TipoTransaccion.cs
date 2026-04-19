using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class TipoTransaccion
{
    public string TipoTransId { get; set; } = null!;

    public string TipoTransDescripcion { get; set; } = null!;

    public virtual ICollection<Transaccion> Transaccions { get; set; } = new List<Transaccion>();
}
