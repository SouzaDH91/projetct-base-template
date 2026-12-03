using ProjectBaseNetCore10.Presentation.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class LanguageViewModel : BaseViewModel
	{
		[Display(Name = "Name")]
		[Required(ErrorMessage = "{0} required")]
		public string Name { get; set; }
		[Display(Name = "Flag")]
		public string Flag { get; set; }
		[Display(Name = "Select Flag")]
		public IFormFile SelectFlag { get; set; }
		[Display(Name = "Code")]
		[Required(ErrorMessage = "{0} required")]
		public string Culture { get; set; }

		/** Relations **/
		public IEnumerable<TranslationViewModel> Translations { get; set; }
	}
}
