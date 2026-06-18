using FluentValidation;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Service.Validations
{
	public class LanguageValidation : AbstractValidator<Language>
	{
		public LanguageValidation()
		{
			RuleFor(prop => prop.Name).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the name")
			   .NotEmpty().WithMessage("it is mandatory to inform the name")
			   .MaximumLength(256);

			RuleFor(prop => prop.Culture).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the culture")
			   .NotEmpty().WithMessage("it is mandatory to inform the culture")
			   .MaximumLength(256);
		}
	}
}
