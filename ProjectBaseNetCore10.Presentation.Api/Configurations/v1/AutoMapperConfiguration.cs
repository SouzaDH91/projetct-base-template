using AutoMapper;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.ApplicationRole;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Notification;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Shortcut;

namespace ProjectBaseNetCore10.Presentation.Api.Configurations.v1
{
    public class AutoMapperConfiguration : Profile
    {

        public AutoMapperConfiguration()
        {
            CreateMap<ApplicationUser, ApplicationUserViewModel>();
            CreateMap<ApplicationUserCreateViewModel, ApplicationUser>();

			CreateMap<ApplicationRole, ApplicationRoleViewModel>();
			CreateMap<ApplicationRoleInsertViewModel, ApplicationRole>();

			CreateMap<Notification, NotificationViewModel>();

			CreateMap<Shortcut, ShortcutViewModel>();
			CreateMap<ShortcutInsertViewModel, Shortcut>();

		}
    }
}
