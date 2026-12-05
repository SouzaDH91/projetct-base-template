using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Base;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using ProjectBaseNetCore10.Domain.Models;
using System.Data;
using System.Security.Claims;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Infrastructure.Data.Context
{
	public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{
		}

		public DbSet<Language> Languages { get; set; }
		public DbSet<Translation> Translations { get; set; }
		public DbSet<Notification> Notifications { get; set; }
		public DbSet<Shortcut> Shortcuts { get; set; }
		public DbSet<SiteSetting> SiteSettings { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			foreach (Microsoft.EntityFrameworkCore.Metadata.IMutableProperty property in modelBuilder.Model.GetEntityTypes().SelectMany(x => x.GetProperties().Where(x => x.ClrType == typeof(string))))
			{
				if (property.ClrType == typeof(string) && (property.Name == "Id" || property.Name.Substring(property.Name.Length - 2, 2) == "Id"))
				{
					property.SetColumnType("varchar(36)");
				}
				else
				{
					//TODO: ajustar
					property.SetColumnType("varchar(2560)");
				}
			}

			foreach (Microsoft.EntityFrameworkCore.Metadata.IMutableProperty property in modelBuilder.Model.GetEntityTypes().SelectMany(x => x.GetProperties().Where(x => x.Name == nameof(IEntity.DBStatus))))
			{
				property.SetDefaultValue(DBStatus.Active);
			}

			foreach (Microsoft.EntityFrameworkCore.Metadata.IMutableForeignKey relationship in modelBuilder.Model.GetEntityTypes().SelectMany(x => x.GetForeignKeys()))
			{
				relationship.DeleteBehavior = DeleteBehavior.NoAction;
			}

			modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

			#region SiteSetting
			var createdAt = new DateTime(2026, 12, 04);
			modelBuilder.Entity<SiteSetting>().HasData(new SiteSetting
			{
				Id = "3a742ad7-3af2-4ac1-890a-cd9f727fc0bb",
				Name = "Project Base",
				DBStatus = DBStatus.Active,
				Created = createdAt
			});
			#endregion

			#region Identity Roles
			string roleSuperAdminId = "E24DC9E5-8861-4D3B-954F-29197DD555C3";
			modelBuilder.Entity<ApplicationRole>().HasData(new ApplicationRole
			{
				Id = roleSuperAdminId,
				Name = Role.SuperAdmin.ToString(),
				NormalizedName = Role.SuperAdmin.ToString().ToUpper(),
				IsProtected = true,
				DBStatus = DBStatus.Active,
				Created = createdAt
			});
			modelBuilder.Entity<ApplicationRole>().HasData(new ApplicationRole
			{
				Id = "97b37423-7c08-4720-b056-46938305637c",
				Name = Role.Admin.ToString(),
				NormalizedName = Role.Admin.ToString().ToUpper(),
				IsProtected = true,
				DBStatus = DBStatus.Active,
				Created = createdAt
			});

			var permissions = DefaultPermissions.Permissions.Where(x => x.Active).ToList();
			var claims = new List<IdentityRoleClaim<string>>();
			int claimId = 1;

			foreach (var item in permissions)
			{
				claims.Add(new IdentityRoleClaim<string>
				{
					Id = claimId++,
					RoleId = roleSuperAdminId,
					ClaimType = "Permission", 
					ClaimValue = item.Permission
				});
			}

			modelBuilder.Entity<IdentityRoleClaim<string>>().HasData(claims);
			#endregion Identity Roles

			#region superadmin
			string superAdminId = "e57aa437-0ccc-4e41-8726-8993b4f82de6";
			modelBuilder.Entity<ApplicationUser>().HasData(new ApplicationUser
			{
				Id = superAdminId,
				Name = "Super Admin",
				Document = "00000000000",
				UserName = $"{Role.SuperAdmin}@demo.com".ToLower(),
				NormalizedUserName = $"{Role.SuperAdmin}@demo.com".ToUpper(),
				Email = $"{Role.SuperAdmin}@demo.com".ToLower(),
				RoleId = roleSuperAdminId,
				NormalizedEmail = $"{Role.SuperAdmin}@demo.com".ToUpper(),
				PasswordHash = "AQAAAAEAACcQAAAAELR/um+szgRJwOumNfaFaDSFtFLrq2EAip1laEHehvVuOspLwu7yTXvIAuHEvi0JhA==",
				EmailConfirmed = true,
				PhoneNumberConfirmed = true,
				LockoutEnabled = false,
				DBStatus = DBStatus.Active,
				IsProtected = true
			});

			modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>()
			{
				UserId = superAdminId,
				RoleId = roleSuperAdminId
			});
			#endregion

			#region Languages
			string langEnId = "51cd7a22-9fa3-4587-98b3-744a2b01e34f";
			string langPtBrId = "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba";
			modelBuilder.Entity<Language>().HasData(new Language 
			{
				Id = langEnId,
				Name = "English",
				Culture = "en-US",
				DBStatus = DBStatus.Active,
			});

			modelBuilder.Entity<Language>().HasData(new Language
			{
				Id = langPtBrId,
				Name = "Portuguese (Brazil)",
				Culture = "pt-BR",
				DBStatus = DBStatus.Active,
			});

			var translations = TranslationSeeder.Translations.ToList();

			foreach (var item in translations)
			{
				modelBuilder.Entity<Translation>().HasData(new Translation
				{
					Id = item.Id,
					LanguageId = item.LanguageId,
					KeyName = item.KeyName,
					Value = item.Value,
					Sector = item.Sector,
					DBStatus = item.DBStatus,
				});
			}
			#endregion

			base.OnModelCreating(modelBuilder);
		}

		public override int SaveChanges(bool acceptAllChangesOnSuccess)
		{
			ValueGeneratedOnAddOrUpdate();

			return base.SaveChanges(acceptAllChangesOnSuccess);
		}

		public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
		{
			ValueGeneratedOnAddOrUpdate();
			return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
		}

		private void ValueGeneratedOnAddOrUpdate()
		{
			foreach (EntityEntry entityEntry in ChangeTracker.Entries().Where(x => x.State == EntityState.Added || x.State == EntityState.Modified))
			{
				if (entityEntry.Entity is Entity)
					((IEntity)entityEntry.Entity).LastUpdated = DateTime.Now;

				if (entityEntry.State == EntityState.Added)
				{
					if (entityEntry.Entity is Entity)
						((IEntity)entityEntry.Entity).Created = DateTime.Now;
				}
			}
		}
	}
}
