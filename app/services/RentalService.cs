using RentShop.database;
using RentShop.model;
using RentShop.interfaces;
using Microsoft.EntityFrameworkCore;

namespace RentShop.services;

public class RentalService(RentDbContext db) : IRentalService
{
    public async Task<Rental?> RentEquipmentAsync(Guid customerId, List<Guid> equipmentIds, int days)
    {
        var customer = await db.Customers.FindAsync(customerId);
        if (customer == null) return null;

        decimal totalSum = 0;
        var equipmentsToRent = new List<Equipment>();

        foreach (var id in equipmentIds)
        {
            var eq = await db.Equipments.FindAsync(id);
            if (eq == null || eq.Stock <= 0) return null;
            equipmentsToRent.Add(eq);
        }

        foreach (var eq in equipmentsToRent)
        {
            eq.Stock--;
            totalSum += eq.PricePerDay * days;
        }

        customer.LoyaltyPoints += (int)(totalSum / 100);

        var rental = new Rental
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            EquipmentIds = equipmentIds.ToArray(),
            RentalDate = DateTime.UtcNow,
            ReturnDate = DateTime.UtcNow.AddDays(days),
            TotalPrice = totalSum
        };

        db.Rentals.Add(rental);
        await db.SaveChangesAsync();
        return rental;
    }
}