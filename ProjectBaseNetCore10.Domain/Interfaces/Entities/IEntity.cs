using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Domain.Interfaces.Entities
{
	public interface IEntity
	{
		string Id { get; set; }
		DBStatus DBStatus { get; set; }
		DateTime Created { get; set; }
		DateTime? LastUpdated { get; set; }
	}
}
