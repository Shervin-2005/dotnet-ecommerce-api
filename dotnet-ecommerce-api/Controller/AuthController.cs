using Application.DTOs.UserAndAuth;
using Application.Settings;
using Domain.Enums;
using dotnet_ecommerce_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Application.Interfaces.UserAndAuth;
using Domain.Exceptions;

namespace dotnet_ecommerce_api.Controller
{
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly IEmailVerificationService _emailVerificationService;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService,
            IEmailVerificationService  emailVerificationService,
            IOptions<JwtSettings> jwtSettings,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _emailVerificationService = emailVerificationService;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }
        
        [HttpPost("register/request-otp")]
        public async Task<IActionResult> RequsetRegistrationOtp(RequestOtpDto dto)
        { 
            await _authService.RequestRegistrationOtpAsync(dto); 
            
            _logger.LogInformation("Registration OTP requested.");
            
            return Ok(new { message = "Verification code sent." });
        }
        [HttpPost("register/verify")]
        public async Task<ActionResult<AuthResponseDto>> VerifyRegistration(VerifyRegistrationOtpDto dto)
        {
            var response = await _authService.VerifyRegistrationOtpAsync(dto);
            
            _logger.LogInformation(
                "User registration completed successfully for user {UserId}.",
                response.UserId);

            SetAuthCookies(response);

            return Ok();
        }

        [HttpPost("login/request-otp")]
        public async Task<IActionResult> RequestLoginOtp(RequestOtpDto dto)
        {
            await _authService.RequestLoginOtpAsync(dto);
            
            _logger.LogInformation("Login OTP requested.");
            
            return Ok(new { message = "Verification code sent." });
        }

        [HttpPost("login/otp")]
        public async Task<ActionResult<AuthResponseDto>> LoginWithOtp(LoginWithOtpDto dto)
        {
            var response = await _authService.VerifyLoginWithOtpAsync(dto);
            if (response is null)
            {
                _logger.LogWarning("OTP login failed due to invalid or expired OTP.");
                
                return Unauthorized("Invalid or expired code.");
            }

            _logger.LogInformation(
                "User {UserId} logged in successfully using OTP.",
                response.UserId);
            
            SetAuthCookies(response);

            return Ok();
        }

        [HttpPost("login/password")]
        public async Task<ActionResult<AuthResponseDto>> LoginWithPassword(LoginWithPasswordDto dto)
        {
            var response = await _authService.LoginWithPasswordAsync(dto);
            if (response is null)
            {
                _logger.LogWarning("Password login failed.");
                return Unauthorized("Invalid phone number or password.");
            }

            _logger.LogInformation(
                "User {UserId} logged in successfully using password.",
                response.UserId);
            
            SetAuthCookies(response);

            return Ok();
        }

        [Authorize]
        [HttpPost("me/phone/request")]
        public async Task<IActionResult> RequestPhoneChange(RequestPhoneChangeDto dto)
        {
            await _authService.RequestPhoneChangeAsync(GetUserId(), dto);
            
            return Ok(new
            {
                    message = "Verification code sent to the new phone number."
            });
        }

        [HttpPost("me/phone/verify")]
        public async Task<ActionResult<AuthResponseDto>> VerifyPhoneChange(VerifyPhoneChangeDto dto)
        {
            var userId = GetUserId(); 
            
            await _authService.VerifyPhoneChangeAsync(userId, dto);

            //new tokens for new phone number
            var response = await _authService.ReissueTokensAsync(userId);

            SetAuthCookies(response);

            return Ok();
        }

        [HttpPost("me/email/request")]
        public async Task<IActionResult> RequestVerification([FromBody] RequestEmailVerificationDto dto, CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            await _emailVerificationService.RequestVerificationAsync(userId, dto, cancellationToken);

            return Ok(new
            {
                message = "Verification code sent successfully."
            });
        }
        
        [HttpPost("me/email/verify")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto, CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            await _emailVerificationService.VerifyEmailAsync(userId, dto, cancellationToken);

            return Ok(new
            {
                message = "Email verified successfully."
            });
        }
        
        [Authorize]
        [HttpPost("me/password/otp")]
        public async Task<IActionResult> RequestAddPasswordOtp()
        {
            await _authService.RequestAddPasswordOtpAsync(GetUserId());
            return Ok(new { message = "Verification code sent." });
        }

        [Authorize]
        [HttpPost("me/password")]
        public async Task<IActionResult> AddPassword(AddPasswordDto dto)
        {
            var result = await _authService.VerifyAddPasswordAsync(GetUserId(), dto.Otp, dto.NewPassword);

            return result switch
            {
                AddPasswordResult.Success => NoContent(),
                AddPasswordResult.UserNotFound => NotFound(),
                AddPasswordResult.PasswordAlreadyExists => Conflict("You already have a password. Use change password instead."),
                AddPasswordResult.InvalidOtp => BadRequest("Invalid or expired OTP."),
                _ => BadRequest("Unable to add password.")
            };
        }

        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var result = await _authService.ChangePasswordAsync(GetUserId(), request.CurrentPassword, request.NewPassword);
            
            var userId = GetUserId();
            
            if (result == ChangePasswordResult.Success)
            {
                _logger.LogInformation(
                    "Password changed successfully for user {UserId}.",
                   userId);
            }
            return result switch
            {
                ChangePasswordResult.Success => NoContent(),
                ChangePasswordResult.UserNotFound => NotFound(),
                ChangePasswordResult.CurrentPasswordNotFound => BadRequest("You don't have any password yet"),
                ChangePasswordResult.IncorrectCurrentPassword => BadRequest("Current password is incorrect."),
                _ => BadRequest("Unable to change password.")
            };
        }
        
        [HttpPost("forgot-password/request-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestForgotPasswordOtp([FromBody] RequestOtpDto dto)
        {
            await _authService.RequestForgotPasswordOtpAsync(dto);

            return Ok(new
            {
                message = "A verification code has been sent."
            });
        }

        [HttpPost("forgot-password/reset")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);

            if (!result)
                return BadRequest(new
                {
                    message = "Invalid phone number or verification code."
                });

            return NoContent();
        }
        
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            // Read refresh token from HttpOnly cookie
            if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken))
            {
                return Unauthorized("Refresh token is missing.");
            }

            var dto = new RefreshTokenDto
            {
                RefreshToken = refreshToken
            };

            var response = await _authService.RefreshTokenAsync(dto);

            if (response is null)
            {
                _logger.LogWarning("Refresh token attempt failed.");
                
                // Remove invalid cookies
                DeleteAuthCookies();

                return Unauthorized("Invalid or expired refresh token.");
            }

            SetAuthCookies(response);

            return Ok();
        }


        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            if (Request.Cookies.TryGetValue("RefreshToken", out var refreshToken))
            {
                var dto = new RefreshTokenDto
                {
                    RefreshToken = refreshToken
                };

                await _authService.LogoutAsync(dto);
            }

            // Remove tokens from browser
            DeleteAuthCookies();

            return NoContent();
        }

        private void SetAuthCookies(AuthResponseDto response)
        {
            var accessTokenOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes)
            };

            var refreshTokenOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            };

            Response.Cookies.Append("AccessToken", response.AccessToken, accessTokenOptions);

            Response.Cookies.Append("RefreshToken", response.RefreshToken, refreshTokenOptions);
        }


        private void DeleteAuthCookies()
        {
            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");
        }

        private int GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out var userId))
                throw new UnauthorizedException("Invalid user identity.");

            return userId;
        }
    }
}
