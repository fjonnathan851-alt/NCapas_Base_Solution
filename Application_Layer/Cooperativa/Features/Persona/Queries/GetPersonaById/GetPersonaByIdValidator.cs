using Application_Layer.Cooperativa.DTOs.Persona;
using FluentValidation;

namespace Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaById
{
    public class GetPersonaByIdValidator : AbstractValidator<GetPersonaByIdQuery>
    {
        public GetPersonaByIdValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("El Id debe ser mayor a 0.");
        }
    }
}
