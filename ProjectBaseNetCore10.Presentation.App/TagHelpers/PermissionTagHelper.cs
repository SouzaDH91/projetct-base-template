using ProjectBaseNetCore10.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Security.Claims;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.App.TagHelpers
{
    [HtmlTargetElement("*", Attributes = "asp-permission")]
    public class PermissionTagHelper : TagHelper
    {
        private readonly IHttpContextAccessor _contextAccessor;
		private readonly IPermissionService _permissionService;

		public PermissionTagHelper(IHttpContextAccessor contextAccessor, IPermissionService permissionService)
		{
			_contextAccessor = contextAccessor;
			_permissionService = permissionService;
		}

		[HtmlAttributeName("asp-permission")]
		public string Permission { get; set; }

		public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
			if (context == null)
				throw new ArgumentNullException(nameof(context));
			if (output == null)
				throw new ArgumentNullException(nameof(output));

			var user = _contextAccessor.HttpContext?.User;

			if (user == null || !user.Identity.IsAuthenticated)
			{
				output.SuppressOutput();
				return;
			}

			var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

			if (string.IsNullOrWhiteSpace(userId))
			{
				output.SuppressOutput();
				return;
			}

			/*if (user.IsInRole(Role.Webmaster.ToString()))
				return;*/

			var hasPermission = await _permissionService.HasPermissionMenuAsync(userId, Permission);

			if (!hasPermission)
			{
				output.SuppressOutput();
			}

        }
    }
}
