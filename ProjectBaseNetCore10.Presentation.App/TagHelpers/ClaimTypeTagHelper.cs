/*using Microsoft.AspNetCore.Razor.TagHelpers;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using System.Security.Claims;
using ProjectBaseNetCore10.Presentation.App.Extensions;

namespace ProjectBaseNetCore10.Presentation.App.TagHelpers
{
	[HtmlTargetElement("*", Attributes = "role")]
	[HtmlTargetElement("*", Attributes = "permission")]
	public class ShowByRoleTagHelper : TagHelper
	{
		private readonly IHttpContextAccessor _contextAccessor;

		public ShowByRoleTagHelper(IHttpContextAccessor contextAccessor)
		{
			_contextAccessor = contextAccessor;
		}

		[HtmlAttributeName("role")]
		public ClaimType[] Role { get; set; }

		[HtmlAttributeName("permission")]
		public ClaimValue[] Permissions { get; set; }

		public override void Process(TagHelperContext context, TagHelperOutput output)
		{
			if (context == null)
				throw new ArgumentNullException(nameof(context));
			if (output == null)
				throw new ArgumentNullException(nameof(output));
			bool hasAccess = false;

			if (Role != null && Permissions != null)
			{
				hasAccess = Claims.ValidateClaims(_contextAccessor.HttpContext, Role, Permissions);
			}
			else if (Role != null)
			{
				hasAccess = Claims.ValidateClaims(_contextAccessor.HttpContext, Role);
			}
			else if (Permissions != null)
			{
				hasAccess = Claims.ValidateClaims(_contextAccessor.HttpContext, Permissions);
			}

			if (hasAccess) return;

			output.SuppressOutput();
		}
	}
}
*/