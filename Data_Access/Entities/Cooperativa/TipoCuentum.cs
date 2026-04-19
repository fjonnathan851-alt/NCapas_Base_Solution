using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class TipoCuentum
{
    public string TipoCuentaId { get; set; } = null!;

    public string TipoCuentaNombre { get; set; } = null!;

    public virtual ICollection<Cuentum> Cuenta { get; set; } = new List<Cuentum>();
}
