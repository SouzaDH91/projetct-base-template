using FluentValidation;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Service.Validations
{
	public class ShortcutValidation : AbstractValidator<Shortcut>
	{
		public ShortcutValidation()
		{
			RuleFor(prop => prop.Title).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the title")
			   .NotEmpty().WithMessage("it is mandatory to inform the title")
			   .MaximumLength(256);

			RuleFor(prop => prop.Icon).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the icon")
			   .NotEmpty().WithMessage("it is mandatory to inform the icon")
			   .MaximumLength(256);

			RuleFor(prop => prop.Link).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the link")
			   .NotEmpty().WithMessage("it is mandatory to inform the link")
			   .MaximumLength(256);
		}
	}
}
