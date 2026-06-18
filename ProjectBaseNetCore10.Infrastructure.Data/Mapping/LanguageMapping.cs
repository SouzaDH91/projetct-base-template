using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Infrastructure.Data.Mapping
{
	public class LanguageMapping : IEntityTypeConfiguration<Language>
	{
		public void Configure(EntityTypeBuilder<Language> builder)
		{
			builder.HasKey(prop => prop.Id);

			builder.Property(prop => prop.Id)
				.IsRequired(true);

			builder.Property(prop => prop.Name)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Culture)
				.HasColumnType("varchar(256)")
				.IsRequired(false);

			// 1 : N => Language : Translations
			builder.HasMany(x => x.Translations)
			    .WithOne(x => x.Language)
			    .HasForeignKey(x => x.LanguageId);

		}
	}
}