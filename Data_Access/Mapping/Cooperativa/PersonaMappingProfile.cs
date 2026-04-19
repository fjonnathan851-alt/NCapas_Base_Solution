using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

/// <summary>
/// Perfil de configuración de AutoMapper para mapear entre la entidad de datos (Persona EF)
/// y la entidad de dominio (Persona Domain).
/// 
/// Este perfil define cómo convertir datos de la base de datos al modelo de dominio
/// y viceversa, manejando las diferencias en nomenclatura y estructura entre ambas capas.
/// </summary>
public class PersonaMappingProfile : Profile
{
    public PersonaMappingProfile()
    {
        // ─────────────────────────────────────────────────────────────
        // EF Entity → Domain Entity
        // Se usa ConstructUsing para respetar el constructor con
        // validaciones del dominio y los private setters.
        // ─────────────────────────────────────────────────────────────
        CreateMap<Data_Access_Layer.Entities.Cooperativa.Persona,
                  Domain_Layer.Cooperativa.Entities.Persona>()
            .ConstructUsing((src, _) => new Domain_Layer.Cooperativa.Entities.Persona(
                id: src.PersonaId,
                identificacion: src.PersonaNroIdentificacion,
                nombres: src.PersonaNombres,
                apellidos: src.PersonaApellidos,
                direccion: src.PersonaDireccion,
                telefono: src.PersonaTelefono,        // string? en ambos lados
                email: src.PersonaEmail,
                fechaNacimiento: src.PersonaFechaNacimiento
            ))
            .ForAllMembers(opt => opt.Ignore());             // private setters — no tocar

        // ─────────────────────────────────────────────────────────────
        // Domain Entity → EF Entity
        // Mapeo explícito campo a campo.
        // Las navegaciones se ignoran: EF las gestiona por su cuenta.
        // ─────────────────────────────────────────────────────────────
        CreateMap<Domain_Layer.Cooperativa.Entities.Persona,
                  Data_Access_Layer.Entities.Cooperativa.Persona>()
            .ForMember(dest => dest.PersonaId,
                       opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.PersonaNroIdentificacion,
                       opt => opt.MapFrom(src => src.Identificacion))
            .ForMember(dest => dest.PersonaNombres,
                       opt => opt.MapFrom(src => src.Nombres))
            .ForMember(dest => dest.PersonaApellidos,
                       opt => opt.MapFrom(src => src.Apellidos))
            .ForMember(dest => dest.PersonaDireccion,
                       opt => opt.MapFrom(src => src.Direccion))
            .ForMember(dest => dest.PersonaTelefono,
                       opt => opt.MapFrom(src => src.Telefono))
            .ForMember(dest => dest.PersonaEmail,
                       opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PersonaFechaNacimiento,
                       opt => opt.MapFrom(src => src.FechaNacimiento))
            // Navegaciones — ignoradas intencionalmente
            .ForMember(dest => dest.Cliente, opt => opt.Ignore())
            .ForMember(dest => dest.Empleado, opt => opt.Ignore())
            .ForMember(dest => dest.Creditos, opt => opt.Ignore());
    }
}