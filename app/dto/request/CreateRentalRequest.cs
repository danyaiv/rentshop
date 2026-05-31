namespace RentShop.dto.request;

public record CreateRentalRequest(Guid CustomerId, List<Guid> EquipmentIds, int Days);