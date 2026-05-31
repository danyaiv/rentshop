using Microsoft.EntityFrameworkCore;
using RentShop.database;
using RentShop.model;
using RentShop.interfaces;

namespace RentShop.services;

public class EquipmentService(RentDbContext db) : IEquipmentService
{
    public async Task<List<Equipment>> GetAllAsync() => await db.Equipments.AsNoTracking().ToListAsync();
    
    public async Task<Equipment?> GetByIdAsync(Guid id) => await db.Equipments.FindAsync(id);
    
    public async Task<Equipment> CreateAsync(Equipment equipment)
    {
        equipment.Id = Guid.NewGuid();
        db.Equipments.Add(equipment);
        await db.SaveChangesAsync();
        return equipment;
    }

    public async Task DeleteAsync(Equipment equipment)
    {
        db.Equipments.Remove(equipment);
        await db.SaveChangesAsync();
    }
}