namespace FlashSale.Application.DTOs.Auth;

public record AuthResponseDto(
    string UserId,
    string Email,
    string FullName,
    string Token,
    DateTime ExpirationUtc
);
