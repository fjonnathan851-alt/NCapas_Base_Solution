using Application_Layer.Cooperativa.DTOs.Persona;
using AutoMapper;
using Domain_Layer.Cooperativa.Interfaces.Repositories;
using MediatR;

namespace Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaById
{
    public class GetPersonaByIdHandler : IRequestHandler<GetPersonaByIdQuery, PersonaDto>
    {
        private readonly IPersonaRepository _repository;
        private readonly IMapper _mapper;

        public GetPersonaByIdHandler(IPersonaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PersonaDto> Handle(GetPersonaByIdQuery request, CancellationToken cancellationToken)
        {
            var persona = await _repository.GetByIdAsync(request.Id);
            if (persona == null)
                throw new KeyNotFoundException($"Persona con Id {request.Id} no encontrada.");

            return _mapper.Map<PersonaDto>(persona);
        }
    }
}
