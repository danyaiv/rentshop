using RentShop.model;
namespace RentShop.interfaces;

public interface IEquipmentService
{
    Task<List<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(Guid id);
    Task<Equipment> CreateAsync(Equipment eq);
    Task DeleteAsync(Equipment eq);
}