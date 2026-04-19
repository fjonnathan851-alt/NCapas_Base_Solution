using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Agencium
{
    public int AgenciaId { get; set; }

    public int CiudadId { get; set; }

    public string AgenciaNombre { get; set; } = null!;

    public string AgenciaDireccion { get; set; } = null!;

    public string AgenciaTelefono { get; set; } = null!;

    public double? AgenciaLatitud { get; set; }

    public double? AgenciaLongitud { get; set; }

    public virtual Ciudad Ciudad { get; set; } = null!;

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();

    public virtual ICollection<Cuentum> Cuenta { get; set; } = new List<Cuentum>();

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual ICollection<Transaccion> Transaccions { get; set; } = new List<Transaccion>();
}
