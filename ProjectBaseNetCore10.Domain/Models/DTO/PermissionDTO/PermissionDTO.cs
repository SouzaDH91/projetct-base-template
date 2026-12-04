using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Models.DTO.PermissionDTO
{
	public class ListPermissionDTO
	{
		public string Menu { get; set; }
		public List<ListPermissionGroupedDTO> GroupedPermissions { get; set; }
	}

	public class ListPermissionGroupedMenuDTO
	{
		public string Menu { get; set; }
		public List<PermissionDTO> Permissions { get; set; }
	}

	public class ListPermissionGroupedDTO
	{
		public string PermissionName { get; set; }
		public List<PermissionDTO> Permissions { get; set; }
	}

	public class PermissionDTO
	{
		public string Name { get; set; }
		public string Permission { get; set; }
		public string Menu { get; set; }
		public bool Active { get; set; }
	}
}
