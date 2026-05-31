using RentShop.model;
namespace RentShop.interfaces;

public interface IRentalService
{
    Task<Rental?> RentEquipmentAsync(Guid customerId, List<Guid> equipmentIds, int days);
}