namespace Autopujcovna.Entities;

public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public int BranchId { get; set; }
}
