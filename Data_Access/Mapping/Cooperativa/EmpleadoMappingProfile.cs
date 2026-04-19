using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class EmpleadoMappingProfile : Profile
{
    public EmpleadoMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.Empleado, Domain_Layer.Cooperativa.Entities.Empleado>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.Empleado(
                personaId: src.PersonaId,
                agenciaId: src.AgenciaId,
                cargo: src.EmpleadoCargo,
                fechaIngreso: src.EmpleadoFechaIngreso,
                salario: src.EmpleadoSalario
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.Empleado, Data_Access_Layer.Entities.Cooperativa.Empleado>()
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
            .ForMember(dest => dest.AgenciaId, opt => opt.MapFrom(src => src.AgenciaId))
            .ForMember(dest => dest.EmpleadoCargo, opt => opt.MapFrom(src => src.Cargo))
            .ForMember(dest => dest.EmpleadoFechaIngreso, opt => opt.MapFrom(src => src.FechaIngreso))
            .ForMember(dest => dest.EmpleadoSalario, opt => opt.MapFrom(src => src.Salario))
            .ForMember(dest => dest.Agencia, opt => opt.Ignore())
            .ForMember(dest => dest.Persona, opt => opt.Ignore())
            .ForMember(dest => dest.CreditoDetalleCuota, opt => opt.Ignore())
            .ForMember(dest => dest.Creditos, opt => opt.Ignore())
            .ForMember(dest => dest.Cuenta, opt => opt.Ignore())
            .ForMember(dest => dest.Transaccions, opt => opt.Ignore());
    }
}
