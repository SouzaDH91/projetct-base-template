using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Models
{
	public class Error
	{
		public string Message { get; }

		public Error(string message)
		{
			Message = message;
		}
	}
}
