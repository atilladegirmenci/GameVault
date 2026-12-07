using GameDBWebApi.DTOs.Auth;
using GameDBWebApi.Constants;
using GameDBWebApi.Exceptions;
using GameDBWebApi.Services;
using GameDBWebApi.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace GameDBWebApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;


        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitingConfiguration.AuthLoginPolicy)]
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitingConfiguration.AuthRegisterPolicy)]
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequestDto request,
            CancellationToken cancellationToken)
        {
            await _authService.RegisterAsync(request, cancellationToken);
            return Ok(new { message = "Registration successful" });
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitingConfiguration.AuthResendVerificationPolicy)]
        [HttpPost("resend-verification")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ResendVerification(
            [FromBody] ResendVerificationRequestDto request,
            CancellationToken cancellationToken)
        {
            await _authService.ResendVerificationEmailAsync(request.Email, cancellationToken);
            return Ok(new { message = "If the account exists and is unverified, a verification email has been sent." });
        }

        [AllowAnonymous]
        [HttpGet("verify-email")]
        [Produces("text/html")]
        public IActionResult VerifyEmail([FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(new { message = "Verification token is required." });
            }

            var encodedToken = System.Text.Encodings.Web.HtmlEncoder.Default.Encode(token);
            var page = $"""
                <!doctype html>
                <html>
                <head><meta charset="utf-8"><title>Verify email</title></head>
                <body>
                    <h1>Verify your email</h1>
                    <form method="post" action="/api/auth/verify-email">
                        <input type="hidden" name="token" value="{encodedToken}">
                        <button type="submit">Verify email</button>
                    </form>
                </body>
                </html>
                """;

            return Content(page, "text/html");
        }

        [AllowAnonymous]
        [HttpPost("verify-email")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> VerifyEmail(
            [FromForm] string token,
            CancellationToken cancellationToken)
        {
            await _authService.VerifyEmailAsync(token, cancellationToken);
            return Ok(new { message = "Email verified successfully." });
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitingConfiguration.AuthForgotPasswordPolicy)]
        [HttpPost("forgot-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            await _authService.RequestPasswordResetAsync(request, cancellationToken);
            return Ok(new { message = ErrorMessages.Auth.PasswordResetRequested });
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitingConfiguration.AuthResetPasswordPolicy)]
        [HttpPost("reset-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            await _authService.ResetPasswordAsync(request, cancellationToken);
            return Ok(new { message = ErrorMessages.Auth.PasswordChangedSuccessfully });
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitingConfiguration.AuthRefreshTokenPolicy)]
        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {

            var response = await _authService.RefreshTokenAsync(request);
            return Ok(response);
        }


        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid token claims." });
            }

            await _authService.LogoutAsync(userId);
            return Ok(new { message = "Logout successful" });
        }

        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = ErrorMessages.Auth.InvalidTokenClaims });
            }

            await _authService.ChangePasswordAsync(userId, request, cancellationToken);
            return Ok(new { message = ErrorMessages.Auth.PasswordChangedSuccessfully });
        }
    }
}
