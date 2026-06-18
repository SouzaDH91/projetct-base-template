using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Models
{
	public class Enumerators
	{
		public enum DBStatus
		{
			[Display(Name = "Active")]
			Active = 0,
			[Display(Name = "Inactive")]
			Inactive = 1,
			[Display(Name = "Deleted")]
			Excluded = 2
		}

		public enum Role
		{
			[Display(Name = "Super Admin")]
			SuperAdmin = 0,
			[Display(Name = "Administrator")]
			Administrator = 1,
		}

		public enum ClaimValue
		{
			[Display(Name = "Create")]
			C = 1,

			[Display(Name = "Read")]
			R = 2,

			[Display(Name = "Update")]
			U = 3,

			[Display(Name = "Delete")]
			D = 4
		}
	}
}
