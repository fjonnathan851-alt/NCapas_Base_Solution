using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Ciudad
{
    public int CiudadId { get; set; }

    public string CiudadNombre { get; set; } = null!;

    public virtual ICollection<Agencium> Agencia { get; set; } = new List<Agencium>();
}
