namespace Application_Layer.Mapping.Persona
{
    using Application_Layer.Cooperativa.DTOs.Persona;
    using AutoMapper;
    using Domain_Layer.Cooperativa.Entities;
    using Domain_Layer.Cooperativa.Criteria;

    public class PersonaDtoMappingProfile : Profile
    {
        public PersonaDtoMappingProfile()
        {
            CreateMap<Persona, PersonaDto>()
                .ReverseMap();

            CreateMap<CreatePersonaDto, Persona>();

            CreateMap<PersonaFiltroDto, PersonaFiltro>()
                .ConstructUsing(src => new PersonaFiltro(
                    src.NroIdentificacion,
                    src.Nombres,
                    src.Apellidos,
                    src.Telefono));
        }
    }
}
