using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class CreditoMappingProfile : Profile
{
    public CreditoMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.Credito, Domain_Layer.Cooperativa.Entities.Credito>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.Credito(
                id: src.CreditoId,
                tipoCreditoId: src.TipoCredId,
                cuentaId: src.CuentaId,
                personaId: src.PersonaId,
                fechaRegistro: src.CreditoFechaReg,
                fechaConcesion: src.CreditoFechaConcesion,
                activo: src.CreditoActivo,
                monto: src.CreditoMonto,
                plazo: src.CreditoPlazo
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.Credito, Data_Access_Layer.Entities.Cooperativa.Credito>()
            .ForMember(dest => dest.CreditoId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TipoCredId, opt => opt.MapFrom(src => src.TipoCreditoId))
            .ForMember(dest => dest.CuentaId, opt => opt.MapFrom(src => src.CuentaId))
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
            .ForMember(dest => dest.CreditoFechaReg, opt => opt.MapFrom(src => src.FechaRegistro))
            .ForMember(dest => dest.CreditoFechaConcesion, opt => opt.MapFrom(src => src.FechaConcesion))
            .ForMember(dest => dest.CreditoActivo, opt => opt.MapFrom(src => src.Activo))
            .ForMember(dest => dest.CreditoMonto, opt => opt.MapFrom(src => src.Monto))
            .ForMember(dest => dest.CreditoPlazo, opt => opt.MapFrom(src => src.Plazo))
            .ForMember(dest => dest.TipoCred, opt => opt.Ignore())
            .ForMember(dest => dest.Cuenta, opt => opt.Ignore())
            .ForMember(dest => dest.Persona, opt => opt.Ignore())
            .ForMember(dest => dest.CreditoDetalleCuota, opt => opt.Ignore())
            .ForMember(dest => dest.Personas, opt => opt.Ignore());
    }
}
