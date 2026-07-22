using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Auth;
using Microsoft.AspNetCore.Identity;

namespace FlashSale.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(UserManager<ApplicationUser> userManager, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"User with email '{dto.Email}' already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Registration failed: {errors}");
        }

        var (token, expirationUtc) = _jwtTokenGenerator.GenerateToken(user.Id, user.Email, user.FullName);

        return new AuthResponseDto(
            UserId: user.Id,
            Email: user.Email,
            FullName: user.FullName,
            Token: token,
            ExpirationUtc: expirationUtc
        );
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        var isValidPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isValidPassword)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expirationUtc) = _jwtTokenGenerator.GenerateToken(user.Id, user.Email!, user.FullName, roles);

        return new AuthResponseDto(
            UserId: user.Id,
            Email: user.Email!,
            FullName: user.FullName,
            Token: token,
            ExpirationUtc: expirationUtc
        );
    }
}
