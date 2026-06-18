using ProjectBaseNetCore10.Domain.Models;
using X.PagedList;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels
{
	public class TableViewModel<T>
	{
		public IPagedList<T> Data { get; set; }
		public List<TableColumn<T>> Columns { get; set; } = new();
		public TableOptions Options { get; set; } = new();
		public string ControllerName { get; set; }
	}
}
