using Application_Layer.Cooperativa.DTOs.Persona;
using MediatR;

namespace Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaByFiltro
{
    public record GetPersonaByFiltroQuery(PersonaFiltroDto Filtro) : IRequest<List<PersonaDto>>;
}
