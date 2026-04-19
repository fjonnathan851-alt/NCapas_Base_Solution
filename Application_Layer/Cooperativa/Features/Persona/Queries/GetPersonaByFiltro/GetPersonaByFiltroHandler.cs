using Application_Layer.Cooperativa.DTOs.Persona;
using AutoMapper;
using Domain_Layer.Cooperativa.Interfaces.Repositories;
using MediatR;

namespace Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaByFiltro
{
    public class GetPersonaByFiltroHandler : IRequestHandler<GetPersonaByFiltroQuery, List<PersonaDto>>
    {
        private readonly IPersonaRepository _repository;
        private readonly IMapper _mapper;

        public GetPersonaByFiltroHandler(IPersonaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<PersonaDto>> Handle(GetPersonaByFiltroQuery request, CancellationToken cancellationToken)
        {
            var filtro = _mapper.Map<Domain_Layer.Cooperativa.Criteria.PersonaFiltro>(request.Filtro);
            var personas = await _repository.GetListByFiltroAsync(filtro);
            return _mapper.Map<List<PersonaDto>>(personas);
        }
    }
}
