using FluentValidation;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Service.Validations
{
	public class TranslationValidation : AbstractValidator<Translation>
	{
		public TranslationValidation()
		{
			RuleFor(prop => prop.LanguageId).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the language id")
			   .NotEmpty().WithMessage("it is mandatory to inform the language id")
			   .MaximumLength(256);

			RuleFor(prop => prop.KeyName).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the key name")
			   .NotEmpty().WithMessage("it is mandatory to inform the key name")
			   .MaximumLength(256);

			/*RuleFor(prop => prop.Value).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the value")
			   .NotEmpty().WithMessage("it is mandatory to inform the value")
			   .MaximumLength(256);*/
		}
	}
}
