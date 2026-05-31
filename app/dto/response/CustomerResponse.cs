namespace RentShop.dto.response;

public record CustomerResponse(Guid Id, string FullName, string Email, int LoyaltyPoints);