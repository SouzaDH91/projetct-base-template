using ProjectBaseNetCore10.Domain.Models.DTO.PermissionDTO;

namespace ProjectBaseNetCore10.Domain.Models
{
	public static class DefaultPermissions
	{
		public static readonly PermissionDTO[] Permissions = new PermissionDTO[]
		{
			// Menu
			new PermissionDTO { Name= "Settings", Permission = "Menu_Settings", Menu = "Navigation", Active = true },

			// SubMenu
			new PermissionDTO { Name= "System", Permission = "SubMenu_System", Menu = "SubMenu", Active = true },
			new PermissionDTO { Name= "Administrators", Permission = "SubMenu_Administrators", Menu = "SubMenu", Active = true },
			new PermissionDTO { Name= "Roles", Permission = "SubMenu_Roles", Menu = "SubMenu", Active = true },
			new PermissionDTO { Name= "Languages", Permission = "SubMenu_Languages", Menu = "SubMenu", Active = true },

			// System
			new PermissionDTO { Name = "Update", Permission = "Update_System", Menu = "System", Active = true },
			new PermissionDTO { Name = "Update Logos", Permission = "UpdateLogos_System", Menu = "System", Active = true },

			// Administrators
			new PermissionDTO { Name = "List", Permission = "List_Admin", Menu = "Administrator", Active = true },
			new PermissionDTO { Name= "Show", Permission = "Show_Admin", Menu = "Administrator", Active = true },
			new PermissionDTO { Name = "Create", Permission = "Create_Admin", Menu = "Administrator", Active = true },
			new PermissionDTO { Name = "Update", Permission = "Update_Admin", Menu = "Administrator", Active = true },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Admin", Menu = "Administrator", Active = true },
			new PermissionDTO { Name = "Update Status", Permission = "UpdateStatus_Admin", Menu = "Administrator", Active = true },
			new PermissionDTO { Name = "Reset Password", Permission = "ResetPassword_Admin", Menu = "Administrator", Active = true },

			// Shortcuts
			new PermissionDTO { Name = "List", Permission = "List_Shortcut", Menu = "Shortcut", Active = false },
			new PermissionDTO { Name= "Show", Permission = "Show_Shortcut", Menu = "Shortcut", Active = false },
			new PermissionDTO { Name = "Create", Permission = "Create_Shortcut", Menu = "Shortcut", Active = false },
			new PermissionDTO { Name = "Update", Permission = "Update_Shortcut", Menu = "Shortcut", Active = false },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Shortcut", Menu = "Shortcut", Active = false },

			// Roles
			new PermissionDTO { Name = "List", Permission = "List_Role", Menu = "Role", Active = true },
			new PermissionDTO { Name= "Show", Permission = "Show_Role", Menu = "Role", Active = true },
			new PermissionDTO { Name = "Create", Permission = "Create_Role", Menu = "Role", Active = true },
			new PermissionDTO { Name = "Update", Permission = "Update_Role", Menu = "Role", Active = true },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Role", Menu = "Role", Active = true },
			//new PermissionDTO { Name = "Update Status", Permission = "UpdateStatus_Role", Menu = "Role" },

			// Languages
			new PermissionDTO { Name = "List", Permission = "List_Language", Menu = "Language", Active = true },
			new PermissionDTO { Name= "Show", Permission = "Show_Language", Menu = "Language", Active = true },
			new PermissionDTO { Name = "Create", Permission = "Create_Language", Menu = "Language", Active = true },
			new PermissionDTO { Name = "Update", Permission = "Update_Language", Menu = "Language", Active = true },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Language", Menu = "Language", Active = true },
			new PermissionDTO { Name = "Update Status", Permission = "UpdateStatus_Language", Menu = "Language", Active = true },

			// Translations
			new PermissionDTO { Name = "Update", Permission = "Update_Translation", Menu = "Translation", Active = true },


		};
	}
}
