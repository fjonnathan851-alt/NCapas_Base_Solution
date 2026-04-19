using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Application_Layer.Cooperativa.DTOs.Persona
{
    public class PersonaFiltroDto
    {
        public string? NroIdentificacion { get; set; }
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? Telefono { get; set; }
    }
}
