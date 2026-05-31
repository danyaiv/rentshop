namespace RentShop.dto.response;

public record EquipmentResponse(Guid Id, string Name, string Category, decimal PricePerDay, int Stock);