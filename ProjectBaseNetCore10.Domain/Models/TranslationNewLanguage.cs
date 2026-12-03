using ProjectBaseNetCore10.Domain.Models.DTO.TranslationDTO;

namespace ProjectBaseNetCore10.Domain.Models
{
	public static class TranslationNewLanguage
	{
		public static readonly TranslationDTO[] Translations = new TranslationDTO[]
		{
			new TranslationDTO { KeyName = "menu_settings", Sector = "Menu" },

			new TranslationDTO { KeyName = "menu_settings_submenu_system", Sector = "SubMenu" },

			new TranslationDTO { KeyName = "menu_settings_submenu_administrators", Sector = "SubMenu" },

			new TranslationDTO { KeyName = "menu_settings_submenu_roles", Sector = "SubMenu" },

			new TranslationDTO { KeyName = "menu_settings_submenu_languages", Sector = "SubMenu" },
		};
	}
}
