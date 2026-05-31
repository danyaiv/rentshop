namespace RentShop.dto.request;

public record CreateEquipmentRequest(string Name, string Category, decimal PricePerDay, int Stock);