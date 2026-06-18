using FluentValidation;
using ProjectBaseNetCore10.Domain.Entities.Identity;

namespace ProjectBaseNetCore10.Service.Validations
{
	public class ApplicationUserValidation : AbstractValidator<ApplicationUser>
	{
		public ApplicationUserValidation()
		{
			RuleFor(prop => prop.UserName).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform the username")
			   .NotEmpty().WithMessage("it is mandatory to inform the username");

			RuleFor(prop => prop.Email).Cascade(CascadeMode.Stop)
			   .NotNull().WithMessage("it is mandatory to inform an valid email")
			   .NotEmpty().WithMessage("it is mandatory to inform an valid email")
			   .EmailAddress().WithMessage("it is mandatory to inform an valid email");

			RuleFor(prop => prop.Name).Cascade(CascadeMode.Stop)
				.NotNull().WithMessage("it is mandatory to inform the name")
				.NotEmpty().WithMessage("it is mandatory to inform the name");

			/*When(prop => prop.Document.Length == 11, () =>
			{
				RuleFor(prop => prop.Document).Cascade(CascadeMode.Stop)
				 .NotNull().WithMessage("it is mandatory to inform an valid cpf")
				 .NotEmpty().WithMessage("it is mandatory to inform an valid cpf")
				 .IsValidCPF().WithMessage("it is mandatory to inform an valid cpf")
				 .Length(11);
			}).Otherwise(() =>
			{
				RuleFor(prop => prop.Document).Cascade(CascadeMode.Stop)
				.NotNull().WithMessage("it is mandatory to inform an valid cnpj")
				.NotEmpty().WithMessage("it is mandatory to inform an valid cnpj")
				.IsValidCNPJ().WithMessage("it is mandatory to inform an valid cnpj")
				.Length(14);
			});*/
		}
	}
}
