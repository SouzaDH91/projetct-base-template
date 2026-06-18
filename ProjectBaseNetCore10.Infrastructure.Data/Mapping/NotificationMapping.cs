using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBaseNetCore10.Domain.Entities;

namespace ProjectBaseNetCore10.Infrastructure.Data.Mapping
{
	public class NotificationMapping : IEntityTypeConfiguration<Notification>
	{
		public void Configure(EntityTypeBuilder<Notification> builder)
		{
			builder.HasKey(prop => prop.Id);

			builder.Property(prop => prop.Id)
				.IsRequired(true);

			builder.Property(prop => prop.UserId)
				.HasColumnType("varchar(36)")
				.IsRequired(false);

			builder.Property(prop => prop.Title)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Message)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.Type)
				.HasColumnType("varchar(256)")
				.IsRequired(true);

			builder.Property(prop => prop.IsRead)
				.IsRequired(true);

		}
	}
}