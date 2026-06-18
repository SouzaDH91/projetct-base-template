using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Infrastructure.Data.Mapping
{
	public class ShortcutMapping : IEntityTypeConfiguration<Shortcut>
	{
		public void Configure(EntityTypeBuilder<Shortcut> builder)
		{
			builder.HasKey(prop => prop.Id);

			builder.Property(prop => prop.Id)
				.IsRequired(true);

			builder.Property(prop => prop.Title)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Icon)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Link)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

		}
	}
}