namespace FlashSale.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpirationUtc) GenerateToken(string userId, string email, string fullName, IEnumerable<string>? roles = null);
}
