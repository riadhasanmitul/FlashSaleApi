namespace FlashSale.Application.DTOs.Auth;

public record RegisterRequestDto(
    string Email,
    string Password,
    string FullName
);
