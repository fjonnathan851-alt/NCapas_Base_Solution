using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class CuentaMappingProfile : Profile
{
    public CuentaMappingProfile()
    {
        // Data → Domain
        CreateMap<Cuentum, Domain_Layer.Cooperativa.Entities.Cuenta>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.Cuenta(
                id: src.CuentaId,
                tipoCuentaId: src.TipoCuentaId,
                agenciaId: src.AgenciaId,
                personaId: src.PersonaId,
                empleadoPersonaId: src.EmpPersonaId,
                numero: src.CuentaNro,
                activa: src.CuentaActiva,
                saldo: src.CuentaSaldo,
                fechaApertura: src.CuentaFechaApertura
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.Cuenta, Cuentum>()
            .ForMember(dest => dest.CuentaId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TipoCuentaId, opt => opt.MapFrom(src => src.TipoCuentaId))
            .ForMember(dest => dest.AgenciaId, opt => opt.MapFrom(src => src.AgenciaId))
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
            .ForMember(dest => dest.EmpPersonaId, opt => opt.MapFrom(src => src.EmpleadoPersonaId))
            .ForMember(dest => dest.CuentaNro, opt => opt.MapFrom(src => src.Numero))
            .ForMember(dest => dest.CuentaActiva, opt => opt.MapFrom(src => src.Activa))
            .ForMember(dest => dest.CuentaSaldo, opt => opt.MapFrom(src => src.Saldo))
            .ForMember(dest => dest.CuentaFechaApertura, opt => opt.MapFrom(src => src.FechaApertura))
            .ForMember(dest => dest.Agencia, opt => opt.Ignore())
            .ForMember(dest => dest.Persona, opt => opt.Ignore())
            .ForMember(dest => dest.EmpPersona, opt => opt.Ignore())
            .ForMember(dest => dest.TipoCuenta, opt => opt.Ignore())
            .ForMember(dest => dest.Creditos, opt => opt.Ignore())
            .ForMember(dest => dest.Transaccions, opt => opt.Ignore());
    }
}
