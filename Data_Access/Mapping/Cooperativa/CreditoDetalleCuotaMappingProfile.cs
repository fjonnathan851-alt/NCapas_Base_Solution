using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class CreditoDetalleCuotaMappingProfile : Profile
{
    public CreditoDetalleCuotaMappingProfile()
    {
        // Data → Domain
        CreateMap<CreditoDetalleCuotum, Domain_Layer.Cooperativa.Entities.CreditoDetalleCuota>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.CreditoDetalleCuota(
                id: src.CredDetId,
                creditoId: src.CreditoId,
                personaId: src.PersonaId,
                numeroCuota: src.CredDetIdNroCuota,
                capital: src.CredDetIdCapital,
                interes: src.CredDetIdInteres,
                interesMora: src.CredDetIdIntMora ?? 0,
                capitalPendiente: src.CredDetIdCapPend,
                fechaPagoEsperada: src.CredDetIdFecPagoEsp,
                fechaPagoReal: src.CredDetIdFecPagoReal,
                observaciones: src.CredDetIdObservaciones
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.CreditoDetalleCuota, CreditoDetalleCuotum>()
            .ForMember(dest => dest.CredDetId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CreditoId, opt => opt.MapFrom(src => src.CreditoId))
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
            .ForMember(dest => dest.CredDetIdNroCuota, opt => opt.MapFrom(src => src.NumeroCuota))
            .ForMember(dest => dest.CredDetIdCapital, opt => opt.MapFrom(src => src.Capital))
            .ForMember(dest => dest.CredDetIdInteres, opt => opt.MapFrom(src => src.Interes))
            .ForMember(dest => dest.CredDetIdIntMora, opt => opt.MapFrom(src => src.InteresMora))
            .ForMember(dest => dest.CredDetIdCapPend, opt => opt.MapFrom(src => src.CapitalPendiente))
            .ForMember(dest => dest.CredDetIdFecPagoEsp, opt => opt.MapFrom(src => src.FechaPagoEsperada ?? DateTime.MinValue))
            .ForMember(dest => dest.CredDetIdFecPagoReal, opt => opt.MapFrom(src => src.FechaPagoReal))
            .ForMember(dest => dest.CredDetIdObservaciones, opt => opt.MapFrom(src => src.Observaciones))
            .ForMember(dest => dest.Credito, opt => opt.Ignore())
            .ForMember(dest => dest.Persona, opt => opt.Ignore());
    }
}
