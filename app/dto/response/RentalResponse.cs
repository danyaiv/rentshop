namespace RentShop.dto.response;

public record RentalResponse(Guid Id, Guid CustomerId, List<Guid> EquipmentIds, decimal TotalPrice, DateTime RentalDate);