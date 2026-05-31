using Microsoft.EntityFrameworkCore;
using RentShop.api;
using RentShop.database;
using RentShop.services;
using Swashbuckle.AspNetCore.Swagger;
using RentShop.interfaces;
using RentShop.services;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres");

builder.Services.AddDbContext<RentDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<ReceiptService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RentDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => "RentShop API работает!");
app.MapEquipmentEndpoints();
app.MapRentalsEndpoints();
app.MapCustomersEndpoints();

app.Run();