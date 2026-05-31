using Microsoft.EntityFrameworkCore;
using RentShop.database;
using RentShop.model;
using RentShop.interfaces;

namespace RentShop.services;

public class CustomerService(RentDbContext db) : ICustomerService
{
    public async Task<List<Customer>> GetAllAsync() => await db.Customers.AsNoTracking().ToListAsync();
    
    public async Task<Customer> CreateAsync(Customer customer)
    {
        customer.Id = Guid.NewGuid();
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    }
}