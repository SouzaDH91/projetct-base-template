using ProjectBaseNetCore10.Domain.Models.DTO.PermissionDTO;

namespace ProjectBaseNetCore10.Domain.Models
{
	public static class DefaultPermissions
	{
		public static readonly PermissionDTO[] Permissions = new PermissionDTO[]
		{
			// Administrators
			new PermissionDTO { Name = "List", Permission = "List_Admin", Menu = "Administrator" },
			new PermissionDTO { Name= "Show", Permission = "Show_Admin", Menu = "Administrator" },
			new PermissionDTO { Name = "Create", Permission = "Create_Admin", Menu = "Administrator" },
			new PermissionDTO { Name = "Update", Permission = "Update_Admin", Menu = "Administrator" },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Admin", Menu = "Administrator" },
			new PermissionDTO { Name = "Update Status", Permission = "UpdateStatus_Admin", Menu = "Administrator" },
			new PermissionDTO { Name = "Reset Password", Permission = "ResetPassword_Admin", Menu = "Administrator" },

			// Shortcuts
			new PermissionDTO { Name = "List", Permission = "List_Shortcut", Menu = "Shortcut" },
			new PermissionDTO { Name= "Show", Permission = "Show_Shortcut", Menu = "Shortcut" },
			new PermissionDTO { Name = "Create", Permission = "Create_Shortcut", Menu = "Shortcut" },
			new PermissionDTO { Name = "Update", Permission = "Update_Shortcut", Menu = "Shortcut" },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Shortcut", Menu = "Shortcut" },

			// Roles
			new PermissionDTO { Name = "List", Permission = "List_Role", Menu = "Role" },
			new PermissionDTO { Name= "Show", Permission = "Show_Role", Menu = "Role" },
			new PermissionDTO { Name = "Create", Permission = "Create_Role", Menu = "Role" },
			new PermissionDTO { Name = "Update", Permission = "Update_Role", Menu = "Role" },
			new PermissionDTO { Name = "Delete", Permission = "Delete_Role", Menu = "Role" },
			//new PermissionDTO { Name = "Update Status", Permission = "UpdateStatus_Role", Menu = "Role" },

		};
	}
}
