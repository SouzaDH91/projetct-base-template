using ProjectBaseNetCore10.Domain.Models.DTO.PermissionDTO;
using ProjectBaseNetCore10.Presentation.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class RoleViewModel : BaseViewModel
	{
		[Display(Name = "Role")]
		[Required(ErrorMessage = "{0} required")]
		public string Name { get; set; }

		[Display(Name = "Is Protected")]
		public bool IsProtected { get; set; }

		public List<string> SelectedPermissions { get; set; }

		public IEnumerable<ApplicationUserViewModel> Users { get; set; }
	}
}
