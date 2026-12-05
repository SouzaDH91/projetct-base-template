using AutoMapper;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Presentation.App.ViewModels;

namespace ProjectBaseNetCore10.Presentation.App.Configurations
{
	public class AutoMapperConfiguration : Profile
	{
		public AutoMapperConfiguration()
		{
			CreateMap<ApplicationUser, ApplicationUserViewModel>().ReverseMap();

			CreateMap<Language, LanguageViewModel>().ReverseMap();
			
			CreateMap<Translation, TranslationViewModel>().ReverseMap();
			
			CreateMap<ApplicationRole, RoleViewModel>().ReverseMap();
			
			CreateMap<SiteSetting, SiteSettingViewModel>().ReverseMap();

		}
	}
}
