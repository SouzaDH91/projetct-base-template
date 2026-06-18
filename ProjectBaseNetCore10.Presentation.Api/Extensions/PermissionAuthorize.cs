#region OldCode
/*using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using static BarberProject.Domain.Models.Enumerators;

namespace BarberProject.Presentation.Api.Extensions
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
				: context.User.Claims.Any(x => x.Type == ClaimType.SuperAdmin.ToString() || x.Type == ClaimType.Administrator.ToString())
					? true
					: context.User.Claims.Any(x => claimsType.Any(y => y.ToString() == x.Type));
		}

		public static bool ValidateClaims(HttpContext context, ClaimValue[] claimsValue)
		{
			return !context.User.Identity.IsAuthenticated
				? false
				: context.User.Claims.Any(x => x.Type == ClaimType.SuperAdmin.ToString() || x.Type == ClaimType.Administrator.ToString())
					? true
					: context.User.Claims.Any(x => claimsValue.Any(y => x.Value.Contains(y.ToString())));
		}

		public static bool ValidateClaims(HttpContext context, ClaimType[] claimsType, ClaimValue[] claimsValue)
		{
			return !context.User.Identity.IsAuthenticated
				? false
				: context.User.Claims.Any(x => x.Type == ClaimType.SuperAdmin.ToString() || x.Type == ClaimType.Administrator.ToString())
					? true
					: context.User.Claims.Any(x => claimsType.Any(y => y.ToString() == x.Type) && claimsValue.Any(y => x.Value.Contains(y.ToString())));
		}
	}
}*/
#endregion

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using ProjectBaseNetCore10.Domain.Interfaces.Services;

namespace ProjectBaseNetCore10.Presentation.Api.Extensions
{
	public class PermissionAttribute : TypeFilterAttribute
	{
		public PermissionAttribute(params string[] permissions) : base(typeof(PermissionRequirementFilter))
		{
			Arguments = new object[] { permissions };
		}
	}

	public class PermissionRequirementFilter : IAsyncAuthorizationFilter
	{
		private readonly string[] _requiredPermissions;
		private readonly IPermissionService _permissionService;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public PermissionRequirementFilter(
			string[] requiredPermissions,
			IPermissionService permissionService,
			IHttpContextAccessor httpContextAccessor)
		{
			_requiredPermissions = requiredPermissions;
			_permissionService = permissionService;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
		{
			var httpContext = _httpContextAccessor.HttpContext;
			var user = httpContext?.User;

			if (user == null || !user.Identity.IsAuthenticated)
			{
				context.Result = new UnauthorizedResult();
				return;
			}

			var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("id");
			if (string.IsNullOrEmpty(userId))
			{
				context.Result = new UnauthorizedResult();
				return;
			}

			// Acesso irrestrito para usuários com a role "SuperAdmin"
			/*if (user.IsInRole("SuperAdmin"))
				return;*/

			// Verifica se o usuário tem ao menos uma das permissões exigidas
			/*foreach (var permission in _requiredPermissions)
			{
				var hasPermission = await _permissionService.HasPermissionAsync(userId, permission);
				if (hasPermission)
					return;
			}*/

			// Pegando as roles do usuário (pode ser múltiplas)
			var roles = user.Claims
				.Where(c => c.Type == ClaimTypes.Role)
				.Select(c => c.Value)
				.ToList();

			if (!roles.Any())
			{
				context.Result = new ForbidResult();
				return;
			}

			// Verifica se alguma das roles tem alguma das permissões
			var hasPermission = await _permissionService.HasPermissionAsync(userId, _requiredPermissions);
			if (hasPermission)
				return;

			// Nenhuma permissão válida encontrada
			context.Result = new ForbidResult();
		}
	}
}