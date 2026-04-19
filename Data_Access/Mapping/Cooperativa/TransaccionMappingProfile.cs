using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class TransaccionMappingProfile : Profile
{
    public TransaccionMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.Transaccion, Domain_Layer.Cooperativa.Entities.Transaccion>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.Transaccion(
                id: src.TransaccionId,
                agenciaId: src.AgenciaId,
                cuentaId: src.CuentaId ?? 0,
                personaId: src.PersonaId,
                tipoTransaccionId: src.TipoTransId,
                fecha: src.TransaccionFecha,
                monto: src.TransaccionMonto
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.Transaccion, Data_Access_Layer.Entities.Cooperativa.Transaccion>()
            .ForMember(dest => dest.TransaccionId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.AgenciaId, opt => opt.MapFrom(src => src.AgenciaId))
            .ForMember(dest => dest.CuentaId, opt => opt.MapFrom(src => src.CuentaId))
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
            .ForMember(dest => dest.TipoTransId, opt => opt.MapFrom(src => src.TipoTransaccionId))
            .ForMember(dest => dest.TransaccionFecha, opt => opt.MapFrom(src => src.Fecha))
            .ForMember(dest => dest.TransaccionMonto, opt => opt.MapFrom(src => src.Monto))
            .ForMember(dest => dest.Agencia, opt => opt.Ignore())
            .ForMember(dest => dest.Cuenta, opt => opt.Ignore())
            .ForMember(dest => dest.Persona, opt => opt.Ignore())
            .ForMember(dest => dest.TipoTrans, opt => opt.Ignore());
    }
}
