using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class SystemLogoViewModel
	{
		[Display(Name = "Select Logo Light")]
		public IFormFile SelectLogoLight { get; set; }
		[Display(Name = "Select Logo SM")]
		public IFormFile SelectLogoSm { get; set; }
		[Display(Name = "Select Logo Dark")]
		public IFormFile SelectLogoDark { get; set; }
		[Display(Name = "Select Logo Dark SM")]
		public IFormFile SelectLogoSmDark { get; set; }
		[Display(Name = "Select Favicon")]
		public IFormFile SelectFavicon { get; set; }
	}
}
