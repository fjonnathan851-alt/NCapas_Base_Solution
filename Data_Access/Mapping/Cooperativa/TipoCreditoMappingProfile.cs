using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class TipoCreditoMappingProfile : Profile
{
    public TipoCreditoMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.TipoCredito, Domain_Layer.Cooperativa.Entities.TipoCredito>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.TipoCredito(
                id: src.TipoCredId,
                descripcion: src.TipoCredDescripcion
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.TipoCredito, Data_Access_Layer.Entities.Cooperativa.TipoCredito>()
            .ForMember(dest => dest.TipoCredId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TipoCredDescripcion, opt => opt.MapFrom(src => src.Descripcion))
            .ForMember(dest => dest.Creditos, opt => opt.Ignore());
    }
}
