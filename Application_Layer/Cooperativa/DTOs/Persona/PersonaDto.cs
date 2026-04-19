namespace Application_Layer.Cooperativa.DTOs.Persona
{
    public class PersonaDto
    {
        public int Id { get; set; }
        public string NroIdentificacion { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string NombreCompleto { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime? FechaNacimiento { get; set; }
    }
}
