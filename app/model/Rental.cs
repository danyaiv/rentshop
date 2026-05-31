namespace RentShop.model;

public class Rental
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid[] EquipmentIds { get; set; } = Array.Empty<Guid>(); 
    public DateTime RentalDate { get; set; } = DateTime.UtcNow;
    public DateTime ReturnDate { get; set; }
    public decimal TotalPrice { get; set; }
}