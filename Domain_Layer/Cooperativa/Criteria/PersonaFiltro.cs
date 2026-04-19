using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Cooperativa.Criteria
{
    public class PersonaFiltro
    {
        public string? NroIdentificacion { get; private set; }
        public string? Nombres { get; private set; }
        public string? Apellidos { get; private set; }
        public string? Telefono { get; private set; }

        public PersonaFiltro(
            string? nroIdentificacion = null,
            string? nombres = null,
            string? apellidos = null,
            string? telefono = null)
        {
            NroIdentificacion = string.IsNullOrWhiteSpace(nroIdentificacion) ? null : nroIdentificacion.Trim();
            Nombres = string.IsNullOrWhiteSpace(nombres) ? null : nombres.Trim();
            Apellidos = string.IsNullOrWhiteSpace(apellidos) ? null : apellidos.Trim();
            Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();
        }

        public bool SinCriterios()
        {
            return NroIdentificacion is null
                && Nombres is null
                && Apellidos is null
                && Telefono is null;
        }
    }
}
