using ProjectBaseNetCore10.Presentation.App.ViewModels.Base;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using System.ComponentModel.DataAnnotations;
using ProjectBaseNetCore10.Presentation.App.Extensions;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class ApplicationUserViewModel : BaseViewModel
	{
		[Display(Name = "Name")]
		[Required(ErrorMessage = "{0} required")]
		public string Name { get; set; }
		[Display(Name = "User Name")]
		[Required(ErrorMessage = "{0} required")]
		public string UserName { get; set; }

		public string Avatar { get; set; }

		[Display(Name = "Select Avatar")]
		public IFormFile SelectAvatar { get; set; }
		public DBStatus DBStatus { get; set; }

		[Display(Name = "Email")]
		[EmailAddress(ErrorMessage = "Email address invalid.")]
		[Required(ErrorMessage = "{0} required")]
		public string Email { get; set; }

		[Display(Name = "Password")]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		[DataType(DataType.Password)]
		[Display(Name = "Confirmation password")]
		[Compare("Password", ErrorMessage = "Password and confirmation password don't match.")]
		public string ConfirmationPassword { get; set; }

		public bool IsProtected { get; set; }
	}
}
