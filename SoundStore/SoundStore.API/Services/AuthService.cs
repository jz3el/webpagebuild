using System.Security.Cryptography;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SoundStore.API.Common;
using SoundStore.API.DTOs;
using SoundStore.API.Helpers;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly JwtHelper _jwtHelper;
    private readonly IEmailService _emailService;
    private readonly IOptions<JwtSettings> _jwtSettings;
    private readonly IOptions<FrontendSettings> _frontendSettings;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        JwtHelper jwtHelper,
        IEmailService emailService,
        IOptions<JwtSettings> jwtSettings,
        IOptions<FrontendSettings> frontendSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtHelper = jwtHelper;
        _emailService = emailService;
        _jwtSettings = jwtSettings;
        _frontendSettings = frontendSettings;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new ArgumentException("A user with this email already exists.");

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            throw new ArgumentException(string.Join(", ", errors));
        }

        await _userManager.AddToRoleAsync(user, "Customer");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded)
            throw new UnauthorizedAccessException("Invalid email or password.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var principal = _jwtHelper.GetPrincipalFromExpiredToken(dto.AccessToken);
        if (principal == null)
            throw new UnauthorizedAccessException("Invalid access token.");

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("Invalid token claims.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null ||
            user.RefreshToken != HashRefreshToken(dto.RefreshToken) ||
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || user.Email == null) return;

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = HttpUtility.UrlEncode(token);
        var encodedEmail = HttpUtility.UrlEncode(user.Email);
        var baseUrl = string.IsNullOrWhiteSpace(_frontendSettings.Value.BaseUrl)
            ? "http://localhost:4200"
            : _frontendSettings.Value.BaseUrl.TrimEnd('/');

        var resetUrl = $"{baseUrl}/reset-password?email={encodedEmail}&token={encodedToken}";
        var body = $"<p>Hello {user.FirstName},</p><p>You requested a password reset. Click the link below to choose a new password:</p>" +
                   $"<p><a href=\"{resetUrl}\">Reset your password</a></p>" +
                   "<p>If you did not request this, you can safely ignore this email.</p>";

        await _emailService.SendAsync(user.Email, "SoundStore - Password Reset", body);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new ArgumentException("Invalid request.");

        var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            throw new ArgumentException(string.Join(", ", errors));
        }
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtHelper.GenerateAccessToken(user, roles);
        var refreshToken = _jwtHelper.GenerateRefreshToken();

        user.RefreshToken = HashRefreshToken(refreshToken);
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.Value.RefreshTokenExpirationDays);
        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            Token = accessToken,
            RefreshToken = refreshToken,
            Email = user.Email!,
            FullName = $"{user.FirstName} {user.LastName}",
            Roles = roles.ToList(),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.Value.AccessTokenExpirationMinutes)
        };
    }

    private static string HashRefreshToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
