using RentShop.database;
using RentShop.dto.request;
using RentShop.dto.response;
using RentShop.interfaces;
using RentShop.services;
using Microsoft.EntityFrameworkCore;

namespace RentShop.api;

public static class RentalsEndpoints
{
    public static void MapRentalsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/rentals", async (CreateRentalRequest req, IRentalService s) =>
        {
            var r = await s.RentEquipmentAsync(req.CustomerId, req.EquipmentIds, req.Days);
            return r is null 
                ? Results.BadRequest(new { message = "Ошибка аренды" }) 
                : Results.Created($"/api/rentals/{r.Id}", new RentalResponse(r.Id, r.CustomerId, r.EquipmentIds.ToList(), r.TotalPrice, r.RentalDate));
        });

        app.MapGet("/api/rentals", async (RentDbContext db) => 
            await db.Rentals.Select(r => new RentalResponse(r.Id, r.CustomerId, r.EquipmentIds.ToList(), r.TotalPrice, r.RentalDate)).ToListAsync());

        app.MapGet("/api/rentals/{id:guid}/receipt", async (Guid id, RentDbContext db, ReceiptService rs) =>
        {
            var r = await db.Rentals.FindAsync(id);
            if (r == null) return Results.NotFound();
            var c = await db.Customers.FindAsync(r.CustomerId);
            var eq = await db.Equipments.Where(e => r.EquipmentIds.Contains(e.Id)).ToListAsync();
            return Results.Text(rs.Generate(r, eq, c!));
        });
    }
}