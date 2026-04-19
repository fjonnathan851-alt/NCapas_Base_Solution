using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class TipoCredito
{
    public string TipoCredId { get; set; } = null!;

    public string TipoCredDescripcion { get; set; } = null!;

    public virtual ICollection<Credito> Creditos { get; set; } = new List<Credito>();
}
