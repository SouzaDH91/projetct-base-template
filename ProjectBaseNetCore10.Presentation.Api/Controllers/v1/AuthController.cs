using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Auth;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity;
using System.ComponentModel.DataAnnotations;
using static ProjectBaseNetCore10.Domain.Interfaces.Services.IAuthService;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers.v1
{
    [ApiVersion("1.0", Deprecated = false)]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;
		private readonly RoleManager<ApplicationRole> _roleManager;

		public AuthController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, IAuthService authService, RoleManager<ApplicationRole> roleManager) : base(mapper, userManager, errorService)
		{
			_authService = authService;
			_roleManager = roleManager;
		}

		/// <summary>
		/// Register
		/// </summary>
		/// <param name="authViewModel"></param>
		/// <returns></returns>
		/// <response code="201">Retorna o token de acesso</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(typeof(ResponseViewModel<AuthUserTokenViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRegisterViewModel authViewModel)
        {
            if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

            var applicationUser = new ApplicationUser
            {
                UserName = authViewModel.UserName,
                NormalizedUserName = authViewModel.UserName.ToUpper(),
            };

            AuthUserTokenResponse authTokenResponse = await _authService.Register(applicationUser, authViewModel.Password);

            if (!ValidOperation()) return CustomBadRequest();

            ApplicationUserViewModel applicationUserViewModel = Mapper.Map<ApplicationUserViewModel>(authTokenResponse.applicationUser);

            return Ok(new ResponseViewModel<AuthUserTokenViewModel>
            {
                Success = true,
                Data = new AuthUserTokenViewModel
                {
                    User = applicationUserViewModel,
                    Token = new AuthTokenViewModel
                    {
                        AccessToken = authTokenResponse.AccessToken,
                        RefreshToken = authTokenResponse.RefreshToken,
                        ValidTo = authTokenResponse.ValidTo
                    }
                }
            });
        }

        /// <summary>
        /// login
        /// </summary>
        /// <param name="authViewModel"></param>
        /// <returns></returns>
        /// <response code="201">retorna o token de acesso</response>
        /// <response code="400">invalid request</response>
        [ProducesResponseType(typeof(ResponseViewModel<AuthUserTokenViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthLoginViewModel authViewModel)
        {
            if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

            AuthUserTokenResponse authTokenResponse = await _authService.LoginAsync(authViewModel.UserName, authViewModel.Password);

            if (!ValidOperation()) return CustomBadRequest();

            ApplicationUserViewModel applicationUserViewModel = Mapper.Map<ApplicationUserViewModel>(authTokenResponse.applicationUser);

			var role = await _roleManager.FindByIdAsync(applicationUserViewModel.RoleId);

			applicationUserViewModel.RoleName = role.Name;

			return Ok(new ResponseViewModel<AuthUserTokenViewModel>
            {
                Success = true,
                Data = new AuthUserTokenViewModel
                {
                    User = applicationUserViewModel,
                    Token = new AuthTokenViewModel
                    {
                        AccessToken = authTokenResponse.AccessToken,
                        RefreshToken = authTokenResponse.RefreshToken,
                        ValidTo = authTokenResponse.ValidTo
                    }
                }
            });
        }

        /// <summary>
        /// refresh token
        /// </summary>
        /// <param name="authViewModel"></param>
        /// <returns></returns>
        /// <response code="200">retorna o token de acesso</response>
        /// <response code="400">invalid request</response>
        [ProducesResponseType(typeof(ResponseViewModel<AuthUserTokenViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(AuthRefreshTokenViewModel authViewModel)
        {
            if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

            AuthUserTokenResponse authTokenResponse = await _authService.GenerateRefreshTokenAsync(authViewModel.AccessToken, authViewModel.RefreshToken);

            if (!ValidOperation()) return CustomBadRequest();

            ApplicationUserViewModel applicationUserViewModel = Mapper.Map<ApplicationUserViewModel>(authTokenResponse.applicationUser);

            return Ok(new ResponseViewModel<AuthUserTokenViewModel>
            {
                Success = true,
                Data = new AuthUserTokenViewModel
                {
                    User = applicationUserViewModel,
                    Token = new AuthTokenViewModel
                    {
                        AccessToken = authTokenResponse.AccessToken,
                        RefreshToken = authTokenResponse.RefreshToken,
                        ValidTo = authTokenResponse.ValidTo
                    }
                }
            });
        }

        /// <summary>
        /// logout
        /// </summary>
        /// <returns></returns>
        /// <response code="204">logout efetuado</response>
        /// <response code="400">invalid request</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            ApplicationUserViewModel applicationUser = await GetUserLoggedIn();

            await _authService.RevokeRefreshTokenAsync(applicationUser.Id);

            return !ValidOperation() ? CustomBadRequest() : NoContent();
        }

        /// <summary>
        /// obter dados do usuário logado
        /// </summary>
        /// <returns></returns>
        /// <response code="200">retorna os dados do usuário logado</response>
        /// <response code="400">invalid request</response>
        [ProducesResponseType(typeof(ApplicationUserViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
        [HttpGet("user")]
        public async Task<IActionResult> MyData()
        {
            ApplicationUserViewModel applicationUser = await GetUserLoggedIn();

            return Ok(new ResponseViewModel<ApplicationUserViewModel>
            {
                Success = true,
                Data = applicationUser
            });
        }

		/// <summary>
		/// get code change password
		/// </summary>
		/// <param name="email"></param>
		/// <returns></returns>
		/// <response code="204">success</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[AllowAnonymous]
		[HttpPut("forgot-password")]
		public async Task<IActionResult> CodeChangePassword([FromQuery, Required] string email)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			await _authService.CodeChangePasswordAsync(email);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}

		/// <summary>
		/// resend code change password
		/// </summary>
		/// <param name="viewModel"></param>
		/// <returns></returns>
		/// <response code="204">code valid</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[AllowAnonymous]
		[HttpPut("resend-code")]
		public async Task<IActionResult> CheckCodeChangePassword([FromQuery, Required] string email)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			await _authService.ResendCodeAsync(email);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}

		/// <summary>
		/// validate code change password
		/// </summary>
		/// <param name="viewModel"></param>
		/// <returns></returns>
		/// <response code="204">code valid</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[AllowAnonymous]
		[HttpPut("verify-code-change-password")]
		public async Task<IActionResult> CheckCodeChangePassword([FromBody] CheckCodeChangePasswordViewModel viewModel)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			await _authService.CheckCodeChangePasswordAsync(viewModel.Email, viewModel.Code);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}

		/// <summary>
		/// reset password
		/// </summary>
		/// <param name="authViewModel"></param>
		/// <returns></returns>
		/// <response code="204">success</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[AllowAnonymous]
		[HttpPut("reset-password")]
		public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordViewModel authViewModel)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			await _authService.ResetPasswordAsync(authViewModel.Code, authViewModel.Email);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}
	}
}
