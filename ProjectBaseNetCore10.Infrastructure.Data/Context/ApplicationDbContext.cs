using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Data;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ProjectBaseNetCore10.Domain.Entities.Base;
using ProjectBaseNetCore10.Domain.Entities;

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

			#region Identity Roles
			var createdAt = new DateTime(2026, 05, 28);
			string roleSuperAdminId = "E24DC9E5-8861-4D3B-954F-29197DD555C3";
			modelBuilder.Entity<ApplicationRole>().HasData(new ApplicationRole
			{
				Id = roleSuperAdminId,
				Name = Role.SuperAdmin.ToString(),
				NormalizedName = Role.SuperAdmin.ToString().ToUpper(),
				DBStatus = DBStatus.Active,
				Created = createdAt
			});
			modelBuilder.Entity<ApplicationRole>().HasData(new ApplicationRole
			{
				Id = "97b37423-7c08-4720-b056-46938305637c",
				Name = Role.Administrator.ToString(),
				NormalizedName = Role.Administrator.ToString().ToUpper(),
				DBStatus = DBStatus.Active,
				Created = createdAt
			});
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
				DBStatus = DBStatus.Active
			});

			modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>()
			{
				UserId = superAdminId,
				RoleId = roleSuperAdminId
			});
			#endregion webmaster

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

			modelBuilder.Entity<Translation>().HasData(new Translation
			{ 
				Id = "db53ef84-925d-4424-8c62-ae9ac6b9b229",
				LanguageId = langEnId,
				KeyName = "menu_settings",
				Value = "Settings",
				DBStatus= DBStatus.Active,
			});

			modelBuilder.Entity<Translation>().HasData(new Translation
			{
				Id = "ee2b4a1c-9828-4520-a110-4261d5add7a9",
				LanguageId = langEnId,
				KeyName = "menu_settings_submenu_administrators",
				Value = "Administrators",
				DBStatus = DBStatus.Active,
			});

			modelBuilder.Entity<Translation>().HasData(new Translation
			{
				Id = "db269805-f233-4c6b-9fb1-cf8591e934be",
				LanguageId = langPtBrId,
				KeyName = "menu_settings",
				Value = "Configurações",
				DBStatus = DBStatus.Active,
			});

			modelBuilder.Entity<Translation>().HasData(new Translation
			{
				Id = "e1cec892-93b3-4739-bf67-f1e0941d2de6",
				LanguageId = langPtBrId,
				KeyName = "menu_settings_submenu_administrators",
				Value = "Administradores",
				DBStatus = DBStatus.Active,
			});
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
