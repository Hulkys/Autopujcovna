using Autopujcovna.Entities;

namespace Autopujcovna.Repositories;

public interface ICarRepository
{
    Task<List<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(int id);
}
