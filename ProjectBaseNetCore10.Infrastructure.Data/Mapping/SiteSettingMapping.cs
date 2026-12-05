using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Infrastructure.Data.Mapping
{
	public class SiteSettingMapping : IEntityTypeConfiguration<SiteSetting>
	{
		public void Configure(EntityTypeBuilder<SiteSetting> builder)
		{
			builder.HasKey(prop => prop.Id);

			builder.Property(prop => prop.Id)
				.IsRequired(true);

			builder.Property(prop => prop.Name)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Email)
				.HasColumnType("varchar(256)")
				.IsRequired(false);

			builder.Property(prop => prop.Phone)
				.HasColumnType("varchar(256)")
				.IsRequired(false);

			builder.Property(prop => prop.Document)
				.HasColumnType("varchar(256)")
				.IsRequired(false);

			builder.Property(prop => prop.Address)
				.HasColumnType("text")
				.IsRequired(false);

		}
	}
}