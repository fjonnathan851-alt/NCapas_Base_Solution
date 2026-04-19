using Application_Layer.Cooperativa.DTOs.Persona;
using MediatR;

namespace Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaById
{
    public record GetPersonaByIdQuery(int Id) : IRequest<PersonaDto>;
}
