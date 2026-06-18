using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Models.AppSettings
{
	public class JwtSettings
	{
		public string Secret { get; set; }
		public string Audience { get; set; }
		public string Issuer { get; set; }
		public int TokenValidityInMinutes { get; set; }
		public int RefreshTokenValidityInMinutes { get; set; }
	}
}
