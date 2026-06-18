using AutoMapper;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;
using System.Security.Claims;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Consumes(MediaTypeNames.Application.Json), Produces("application/json")]
    public abstract class BaseController : ControllerBase
    {
        protected readonly IMapper Mapper;
        protected readonly UserManager<ApplicationUser> UserManager;
        protected readonly IErrorService ErrorService;

        protected BaseController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService)
        {
            Mapper = mapper;
            UserManager = userManager;
            ErrorService = errorService;
        }

        protected bool ValidOperation()
        {
            return !ErrorService.Exists();
        }

        protected async Task<ApplicationUserViewModel> GetUserLoggedIn()
        {
            if (!User.Identity.IsAuthenticated) return null;

            Claim claim = ((ClaimsIdentity)User.Identity).Claims.FirstOrDefault(x => x.Type == "id");
            ApplicationUser applicationUser = await UserManager.Users
                .FirstOrDefaultAsync(x => x.Id == claim.Value);

            ApplicationUserViewModel applicationUserViewModel = Mapper.Map<ApplicationUserViewModel>(applicationUser);

            return applicationUserViewModel;
        }

        protected IActionResult ModelStateInvalid(ModelStateDictionary modelState)
        {
            IEnumerable<ModelError> errors = modelState.Values.SelectMany(e => e.Errors);
            foreach (ModelError error in errors)
            {
                string message = error.Exception == null ? error.ErrorMessage : error.Exception.Message;
                ErrorService.Add(new Error(message));
            }

            return CustomBadRequest();
        }

        protected IActionResult CustomBadRequest()
        {
            return BadRequest(new BadRequestViewModel
            {
                Success = false,
                Errors = ErrorService.Get().Select(n => n.Message)
            });
        }

		protected async Task<bool> ExistsEmail(string email)
		{
			return await UserManager.Users.AnyAsync(x => x.NormalizedEmail == email.ToUpper());
		}
	}
}