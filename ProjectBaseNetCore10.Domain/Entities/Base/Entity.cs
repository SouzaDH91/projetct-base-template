using Newtonsoft.Json;
using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using ProjectBaseNetCore10.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Domain.Entities.Base
{
	public abstract class Entity : IEntity
	{
		public virtual string Id { get; set; }
		public virtual DBStatus DBStatus { get; set; }
		public virtual DateTime Created { get; set; }
		public virtual DateTime? LastUpdated { get; set; }

		protected Entity()
		{
			Id = Guid.NewGuid().ToString();
			DBStatus = DBStatus.Active;
		}

		public string SerializeObject() => JsonConvert.SerializeObject(this);

		public T DeserializeObject<T>(string json) => JsonConvert.DeserializeObject<T>(json);

		#region Comparisons

		public override bool Equals(object obj)
		{
			Entity compareTo = obj as Entity;

			return ReferenceEquals(this, compareTo) ? true : ReferenceEquals(null, compareTo) ? false : Id.Equals(compareTo.Id);
		}

		public static bool operator ==(Entity a, Entity b)
		{
			return ReferenceEquals(a, null) && ReferenceEquals(b, null)
				? true
				: ReferenceEquals(a, null) || ReferenceEquals(b, null) ? false : a.Equals(b);
		}

		public static bool operator !=(Entity a, Entity b)
		{
			return !(a == b);
		}

		public override int GetHashCode()
		{
			return GetType().GetHashCode() * 907 + Id.GetHashCode();
		}

		public override string ToString()
		{
			return $"{GetType().Name} [Id={Id}] [Created={Created}]";
		}

		#endregion Comparisons
	}
}
