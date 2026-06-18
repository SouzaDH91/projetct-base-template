using FluentValidation;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Service.Validations
{
	public class NotificationValidation : AbstractValidator<Notification>
	{
		public NotificationValidation()
		{
			RuleFor(prop => prop.UserId).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the user id")
			   .NotEmpty().WithMessage("it is mandatory to inform the user id")
			   .MaximumLength(36);

			RuleFor(prop => prop.Title).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the title")
			   .NotEmpty().WithMessage("it is mandatory to inform the title")
			   .MaximumLength(256);

			RuleFor(prop => prop.Message).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the message")
			   .NotEmpty().WithMessage("it is mandatory to inform the message")
			   .MaximumLength(256);

			RuleFor(prop => prop.Type).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the type")
			   .NotEmpty().WithMessage("it is mandatory to inform the type")
			   .MaximumLength(256);

		}
	}
}
