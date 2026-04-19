using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class TipoCuentaMappingProfile : Profile
{
    public TipoCuentaMappingProfile()
    {
        // Data → Domain
        CreateMap<TipoCuentum, TipoCuenta>()
            .ConstructUsing(src => new TipoCuenta(
                id: src.TipoCuentaId,
                nombre: src.TipoCuentaNombre
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.TipoCuenta, TipoCuentum>()
            .ForMember(dest => dest.TipoCuentaId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TipoCuentaNombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.Cuenta, opt => opt.Ignore());
    }
}
