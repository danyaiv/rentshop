using Microsoft.EntityFrameworkCore;
using RentShop.model;

namespace RentShop.database;

public class RentDbContext(DbContextOptions<RentDbContext> options) : DbContext(options)
{
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Rental> Rentals { get; set; }
}