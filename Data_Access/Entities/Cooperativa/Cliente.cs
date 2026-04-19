using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Cliente
{
    public long PersonaId { get; set; }

    public int AgenciaId { get; set; }

    public DateTime ClienteFechaRegistro { get; set; }

    public int ClienteCalifRiesgo { get; set; }

    public virtual Agencium Agencia { get; set; } = null!;

    public virtual ICollection<Cuentum> Cuenta { get; set; } = new List<Cuentum>();

    public virtual Persona Persona { get; set; } = null!;
}
