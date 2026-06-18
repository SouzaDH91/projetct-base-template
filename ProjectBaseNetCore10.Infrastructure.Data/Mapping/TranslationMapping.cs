using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Infrastructure.Data.Mapping
{
	public class TranslationMapping : IEntityTypeConfiguration<Translation>
	{
		public void Configure(EntityTypeBuilder<Translation> builder)
		{
			builder.HasKey(prop => prop.Id);

			builder.Property(prop => prop.Id)
				.IsRequired(true);
			
			builder.Property(prop => prop.LanguageId)
				.HasColumnType("varchar(36)")
				.IsRequired(true);

			builder.Property(prop => prop.KeyName)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Value)
				.HasColumnType("varchar(256)")
				.IsRequired(false);

		}
	}
}