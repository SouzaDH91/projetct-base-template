using ProjectBaseNetCore10.Presentation.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class SystemViewModel : BaseViewModel
	{
		[Display(Name = "Name")]
		[Required(ErrorMessage = "{0} required")]
		public string Name { get; set; }
		[Display(Name = "Email")]
		public string Email { get; set; }
		[Display(Name = "Phone")]
		public string Phone { get; set; }
		[Display(Name = "Document")]
		public string Document { get; set; }
		[Display(Name = "Address")]
		public string Address { get; set; }
	}
}
