using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ProjectBaseNetCore10.Domain.Models
{
	public class TableOptions
	{
		public bool ShowEditButton { get; set; } = true;
		public bool ShowDeleteButton { get; set; } = true;

		public bool EnableImport { get; set; } = false;
		public bool EnableExport { get; set; } = false;
	}

	public class TableColumn<T>
	{
		public string Header { get; set; }
		public Expression<Func<T, object>> Value { get; set; }

		// opcional (performance)
		public Func<T, object> Compiled { get; set; }
		public Func<object, string> Format { get; set; }
	}
}
