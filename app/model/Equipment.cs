namespace RentShop.model;

public class Equipment
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public int Stock { get; set; }
}