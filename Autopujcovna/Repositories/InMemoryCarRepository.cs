using Autopujcovna.Entities;

namespace Autopujcovna.Repositories;

public class InMemoryCarRepository : ICarRepository
{
    private readonly List<Car> _items = new List<Car>
    {
        new Car { Id = 1, Brand = "Škoda", Model = "Octavia", LicensePlate = "1AB2345", PricePerDay = 900, BranchId = 1 },
        new Car { Id = 2, Brand = "Hyundai", Model = "i30", LicensePlate = "3H41283", PricePerDay = 750, BranchId = 2 },
        new Car { Id = 3, Brand = "Volkswagen", Model = "Golf", LicensePlate = "5E28641", PricePerDay = 1050, BranchId = 3 }
    };

    public Task<List<Car>> GetAllAsync()
    {
        return Task.FromResult(_items);
    }

    public Task<Car?> GetByIdAsync(int id)
    {
        Car? item = _items.Find(item => item.Id == id);
        return Task.FromResult(item);
    }
}
