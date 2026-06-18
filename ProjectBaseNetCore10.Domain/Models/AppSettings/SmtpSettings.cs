using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Models.AppSettings
{
	public class SmtpSettings
	{
		public string Server { get; set; }
		public int Port { get; set; }
		public string FromAddress { get; set; }
		public string FromPassword { get; set; }
	}
}
