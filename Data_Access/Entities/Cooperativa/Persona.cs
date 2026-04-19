using System;
using System.Collections.Generic;

namespace Data_Access_Layer.Entities.Cooperativa;

public partial class Persona
{
    public long PersonaId { get; set; }

    public string PersonaNroIdentificacion { get; set; } = null!;

    public string PersonaNombres { get; set; } = null!;

    public string PersonaApellidos { get; set; } = null!;

    public string PersonaDireccion { get; set; } = null!;

    public string PersonaTelefono { get; set; } = null!;

    public string PersonaEmail { get; set; } = null!;

    public DateTime? PersonaFechaNacimiento { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Empleado? Empleado { get; set; }

    public virtual ICollection<Credito> Creditos { get; set; } = new List<Credito>();
}
