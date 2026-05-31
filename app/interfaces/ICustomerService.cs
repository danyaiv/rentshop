using RentShop.model;
namespace RentShop.interfaces;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer> CreateAsync(Customer c);
}