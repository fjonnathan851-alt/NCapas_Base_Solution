using Application_Layer.Cooperativa.DTOs.Persona;
using FluentValidation;

namespace Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaByFiltro
{
    public class GetPersonaByFiltroValidator : AbstractValidator<GetPersonaByFiltroQuery>
    {
        public GetPersonaByFiltroValidator()
        {
            RuleFor(x => x.Filtro)
                .NotNull()
                .WithMessage("El filtro no puede ser nulo.");
        }
    }
}
