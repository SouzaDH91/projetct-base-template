using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Models.AppSettings
{
	public class AppSettings
	{
		public static string ProjectName { get; set; }
		public static SmtpSettings Smtp { get; set; }
		public static JwtSettings Jwt { get; set; }
	}
}
