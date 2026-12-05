using FluentValidation;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Service.Validations
{
	public class SiteSettingValidation : AbstractValidator<SiteSetting>
	{
		public SiteSettingValidation()
		{
			RuleFor(prop => prop.Name).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the name")
			   .NotEmpty().WithMessage("it is mandatory to inform the name")
			   .MaximumLength(256);
		}
	}
}
