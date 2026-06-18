/*using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.App.Extensions
{
	public class ClaimsArguments
	{
		public ClaimType[] ClaimsType { get; set; }
		public ClaimValue[] ClaimsValue { get; set; }
	}

	public class ClaimsAttribute : TypeFilterAttribute
	{
		public ClaimsAttribute(ClaimType[] claimsType) : base(typeof(ClaimsRequirementFilter))
		{
			Arguments = new object[] { new ClaimsArguments { ClaimsType = claimsType } };
		}

		public ClaimsAttribute(ClaimValue[] claimsValue) : base(typeof(ClaimsRequirementFilter))
		{
			Arguments = new object[] { new ClaimsArguments { ClaimsValue = claimsValue } };
		}

		public ClaimsAttribute(ClaimType[] claimsType, ClaimValue[] claimsValue) : base(typeof(ClaimsRequirementFilter))
		{
			Arguments = new object[] { new ClaimsArguments { ClaimsType = claimsType, ClaimsValue = claimsValue } };
		}
	}

	public class ClaimsRequirementFilter : IAuthorizationFilter
	{
		private readonly ClaimsArguments _claimsArguments;

		public ClaimsRequirementFilter(ClaimsArguments claimsArguments)
		{
			_claimsArguments = claimsArguments;
		}

		public void OnAuthorization(AuthorizationFilterContext context)
		{
			if (!context.HttpContext.User.Identity.IsAuthenticated)
			{
				context.Result = new UnauthorizedResult();
			}
			else if (_claimsArguments.ClaimsType != null && _claimsArguments.ClaimsValue != null)
			{
				if (!Claims.ValidateClaims(context.HttpContext, _claimsArguments.ClaimsType, _claimsArguments.ClaimsValue))
				{
					context.Result = new ForbidResult();
				}
			}
			else if (_claimsArguments.ClaimsType != null)
			{
				if (!Claims.ValidateClaims(context.HttpContext, _claimsArguments.ClaimsType))
				{
					context.Result = new ForbidResult();
				}
			}
			else if (_claimsArguments.ClaimsValue != null)
			{
				if (!Claims.ValidateClaims(context.HttpContext, _claimsArguments.ClaimsValue))
				{
					context.Result = new ForbidResult();
				}
			}
		}
	}

	public class Claims
	{
		public static bool ValidateClaims(HttpContext context, ClaimType[] claimsType)
		{
			return !context.User.Identity.IsAuthenticated
				? false
				: context.User.Identities.Any(x => x.Name.ToUpper() == ClaimType.SuperAdmin.ToString().ToUpper())
					? true
					: context.User.Claims.Any(x => claimsType.Any(y => y.ToString() == x.Type));
		}

		public static bool ValidateClaims(HttpContext context, ClaimValue[] claimsValue)
		{
			return !context.User.Identity.IsAuthenticated
				? false
				: context.User.Identities.Any(x => x.Name.ToUpper() == ClaimType.SuperAdmin.ToString().ToUpper())
					? true
					: context.User.Claims.Any(x => claimsValue.Any(y => x.Value.Contains(y.ToString())));
		}

		public static bool ValidateClaims(HttpContext context, ClaimType[] claimsType, ClaimValue[] claimsValue)
		{
			return !context.User.Identity.IsAuthenticated
				? false
				: context.User.Identities.Any(x => x.Name.ToUpper() == ClaimType.SuperAdmin.ToString().ToUpper())
					? true
					: context.User.Claims.Any(x => claimsType.Any(y => y.ToString() == x.Type) && claimsValue.Any(y => x.Value.Contains(y.ToString())));
		}
	}
}
*/