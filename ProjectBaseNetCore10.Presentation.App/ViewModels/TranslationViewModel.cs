using ProjectBaseNetCore10.Presentation.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class TranslationViewModel : BaseViewModel
	{
		[Display(Name = "Language Id")]
		public string LanguageId { get; set; }
		[Display(Name = "Key")]
		public string KeyName { get; set; }
		[Display(Name = "Value")]
		public string Value { get; set; }
		public string Sector { get; set; }

		/** Relations **/
		public LanguageViewModel Language { get; set; }
	}
}
