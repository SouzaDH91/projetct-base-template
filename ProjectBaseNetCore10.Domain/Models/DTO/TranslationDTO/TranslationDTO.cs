using System;
using System.Collections.Generic;
using System.Text;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Domain.Models.DTO.TranslationDTO
{
	public class TranslationDTO
	{
		public string Id { get; set; }
		public string LanguageId { get; set; }
		public string KeyName { get; set; }
		public string Value { get; set; }
		public string Sector { get; set; }
		public DBStatus DBStatus { get; set; }

		public TranslationDTO()
		{
			this.Id = Guid.NewGuid().ToString();
			this.DBStatus = DBStatus.Active;
		}
	}
}
