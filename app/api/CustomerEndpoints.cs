using RentShop.model;
using RentShop.dto.request;
using RentShop.dto.response;
using RentShop.interfaces;
using RentShop.database;

namespace RentShop.api;

public static class CustomersEndpoints
{
    public static void MapCustomersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers");

        group.MapGet("/", async (ICustomerService s) => await s.GetAllAsync());

        group.MapPost("/", async (CreateCustomerRequest req, ICustomerService s) => 
        {
            var c = new Customer { FullName = req.FullName, Email = req.Email };
            var created = await s.CreateAsync(c);
            return Results.Created($"/api/customers/{created.Id}", new CustomerResponse(created.Id, created.FullName, created.Email, created.LoyaltyPoints));
        });

        group.MapPut("/{id:guid}", async (Guid id, CreateCustomerRequest req, RentDbContext db) =>
        {
            var c = await db.Customers.FindAsync(id);
            if (c is null) return Results.NotFound();

            c.FullName = req.FullName;
            c.Email = req.Email;
            
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, RentDbContext db) =>
        {
            var c = await db.Customers.FindAsync(id);
            if (c is null) return Results.NotFound();
            
            db.Customers.Remove(c);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapGet("/{id:guid}/loyalty", async (Guid id, RentDbContext db) =>
        {
            var customer = await db.Customers.FindAsync(id);
            return customer is not null
                ? Results.Ok(new { customer.FullName, customer.LoyaltyPoints })
                : Results.NotFound(new { message = "Клиент не найден" });
        });
}
}