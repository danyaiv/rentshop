using RentShop.dto.request;
using RentShop.dto.response;
using RentShop.model;
using RentShop.interfaces;
using RentShop.database;

namespace RentShop.api;

public static class EquipmentEndpoints
{
    public static void MapEquipmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/equipment");

        group.MapPost("/", async (CreateEquipmentRequest req, IEquipmentService s) =>
        {
            var e = new Equipment { Name = req.Name, Category = req.Category, PricePerDay = req.PricePerDay, Stock = req.Stock };
            var created = await s.CreateAsync(e);
            return Results.Created($"/api/equipment/{created.Id}", new EquipmentResponse(created.Id, created.Name, created.Category, created.PricePerDay, created.Stock));
        });

        group.MapGet("/", async (IEquipmentService s) => 
            (await s.GetAllAsync()).Select(e => new EquipmentResponse(e.Id, e.Name, e.Category, e.PricePerDay, e.Stock)));

        group.MapGet("/{id:guid}", async (Guid id, IEquipmentService s) => 
            await s.GetByIdAsync(id) is { } e ? Results.Ok(new EquipmentResponse(e.Id, e.Name, e.Category, e.PricePerDay, e.Stock)) : Results.NotFound());

        group.MapPut("/{id:guid}", async (Guid id, CreateEquipmentRequest req, RentDbContext db) =>
        {
            var item = await db.Equipments.FindAsync(id);
            if (item is null) return Results.NotFound();

            item.Name = req.Name;
            item.Category = req.Category;
            item.PricePerDay = req.PricePerDay;
            item.Stock = req.Stock;
            
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, IEquipmentService s) =>
        {
            var item = await s.GetByIdAsync(id);
            if (item is null) return Results.NotFound();
            await s.DeleteAsync(item);
            return Results.NoContent();
        });
    }
}