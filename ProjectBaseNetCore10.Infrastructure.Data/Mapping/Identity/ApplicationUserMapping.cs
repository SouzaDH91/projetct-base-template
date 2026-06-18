using ProjectBaseNetCore10.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Infrastructure.Data.Mapping.Identity
{
	public class ApplicationUserMapping : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasKey(prop => prop.Id);

            builder.Property(prop => prop.Id)
                .IsRequired(true);

            builder.Property(prop => prop.RoleId)
				.HasColumnType("varchar(36)")
				.IsRequired(false);

            builder.Property(prop => prop.Name)
                .IsRequired(true);
            
            builder.Property(prop => prop.Avatar)
				.HasColumnType("varchar(256)")
				.IsRequired(false);

            builder.Property(prop => prop.Document)
                .HasColumnType("varchar(20)")
                .IsRequired(false);

            builder.Property(prop => prop.LastLogin)
                .IsRequired(false);

            builder.Property(prop => prop.RefreshToken)
                .IsRequired(false);

            builder.Property(prop => prop.RefreshTokenExpiryTime)
                .IsRequired(true);

            builder.Property(prop => prop.DBStatus)
               .HasDefaultValue(DBStatus.Active)
               .IsRequired(true);

            builder.Property(prop => prop.Created)
                .IsRequired(true);

            builder.Property(prop => prop.LastUpdated)
                .IsRequired(false);

            // IdentityUser
            builder.Property(prop => prop.Email)
                .IsRequired(true);

            builder.Property(prop => prop.PhoneNumber)
                .IsRequired(false)
                .HasColumnType("varchar(20)");

            // 1 : N => User : Notifications
            builder.HasMany(x => x.Notifications)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId);
        }
    }
}