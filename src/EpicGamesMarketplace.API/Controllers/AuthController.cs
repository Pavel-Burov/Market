using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace EpicGamesMarketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : BaseController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user account
    /// </summary>
    /// <param name="request">Registration details</param>
    /// <returns>Authentication result with tokens and user data</returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(CreateValidationErrorResponse(ModelState));
        }

        var result = await _authService.RegisterAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <returns>Authentication result with tokens and user data</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(CreateValidationErrorResponse(ModelState));
        }

        var result = await _authService.LoginAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    /// <param name="request">Refresh token request</param>
    /// <returns>New authentication tokens with updated user data</returns>
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            return BadRequest(new ApiErrorResponse 
            { 
                Error = new ApiError 
                { 
                    Code = "INVALID_REQUEST", 
                    Message = "Refresh token is required" 
                } 
            });
        }

        var result = await _authService.RefreshTokenAsync(request.RefreshToken);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Logout and revoke refresh token
    /// </summary>
    /// <param name="request">Logout request with refresh token</param>
    /// <returns>Success response</returns>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        if (!string.IsNullOrEmpty(request.RefreshToken))
        {
            await _authService.RevokeTokenAsync(request.RefreshToken);
        }

        return Ok(new ApiResponse<object> 
        { 
            Success = true, 
            Message = "Logged out successfully" 
        });
    }

    /// <summary>
    /// Request password reset email
    /// </summary>
    /// <param name="request">Forgot password request</param>
    /// <returns>Success response</returns>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(CreateValidationErrorResponse(ModelState));
        }

        var result = await _authService.ForgotPasswordAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(new ApiResponse<object> 
        { 
            Success = true, 
            Message = "Password reset email sent if account exists" 
        });
    }

    /// <summary>
    /// Reset password using reset token
    /// </summary>
    /// <param name="request">Reset password request</param>
    /// <returns>Success response</returns>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(CreateValidationErrorResponse(ModelState));
        }

        var result = await _authService.ResetPasswordAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(new ApiResponse<object> 
        { 
            Success = true, 
            Message = "Password reset successfully" 
        });
    }

    /// <summary>
    /// Verify email address using verification token
    /// </summary>
    /// <param name="request">Email verification request</param>
    /// <returns>Success response</returns>
    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(CreateValidationErrorResponse(ModelState));
        }

        var result = await _authService.VerifyEmailAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(new ApiResponse<object> 
        { 
            Success = true, 
            Message = "Email verified successfully" 
        });
    }

    /// <summary>
    /// Resend email verification
    /// </summary>
    /// <param name="request">Email for resending verification</param>
    /// <returns>Success response</returns>
    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResendEmailVerification([FromBody] ForgotPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(CreateValidationErrorResponse(ModelState));
        }

        var result = await _authService.ResendEmailVerificationAsync(request.Email);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(new ApiResponse<object> 
        { 
            Success = true, 
            Message = "Verification email sent if account exists" 
        });
    }

    /// <summary>
    /// Helper method to create validation error responses
    /// </summary>
    private ApiErrorResponse CreateValidationErrorResponse(Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary modelState)
    {
        var errors = modelState
            .Where(x => x.Value.Errors.Count > 0)
            .Select(x => new ApiErrorDetail
            {
                Field = x.Key,
                Message = string.Join("; ", x.Value.Errors.Select(e => e.ErrorMessage))
            }).ToList();

        return new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = "VALIDATION_ERROR",
                Message = "The request contains validation errors",
                Details = errors,
                TraceId = HttpContext.TraceIdentifier
            }
        };
    }
}