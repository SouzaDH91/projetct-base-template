using ProjectBaseNetCore10.Domain.Models.DTO.TranslationDTO;

namespace ProjectBaseNetCore10.Domain.Models
{
	public static class TranslationSeeder
	{
		static string langEnId = "51cd7a22-9fa3-4587-98b3-744a2b01e34f";
		static string langPtBrId = "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba";

		public static readonly TranslationDTO[] Translations = new TranslationDTO[]
		{
			new TranslationDTO { LanguageId = langEnId, KeyName = "menu_settings", Value = "Settings", Sector = "Menu" },
			new TranslationDTO { LanguageId = langPtBrId, KeyName = "menu_settings", Value = "Configurações", Sector = "Menu" },

			new TranslationDTO { LanguageId = langEnId, KeyName = "menu_settings_submenu_system", Value = "System", Sector = "SubMenu" },
			new TranslationDTO { LanguageId = langPtBrId, KeyName = "menu_settings_submenu_system", Value = "Sistema", Sector = "SubMenu" },

			new TranslationDTO { LanguageId = langEnId, KeyName = "menu_settings_submenu_administrators", Value = "Administrators", Sector = "SubMenu" },
			new TranslationDTO { LanguageId = langPtBrId, KeyName = "menu_settings_submenu_administrators", Value = "Administradores", Sector = "SubMenu" },

			new TranslationDTO { LanguageId = langEnId, KeyName = "menu_settings_submenu_roles", Value = "Roles", Sector = "SubMenu" },
			new TranslationDTO { LanguageId = langPtBrId, KeyName = "menu_settings_submenu_roles", Value = "Papeis", Sector = "SubMenu" },

			new TranslationDTO { LanguageId = langEnId, KeyName = "menu_settings_submenu_languages", Value = "Languages", Sector = "SubMenu" },
			new TranslationDTO { LanguageId = langPtBrId, KeyName = "menu_settings_submenu_languages", Value = "Idiomas", Sector = "SubMenu" },
		};
	}
}
