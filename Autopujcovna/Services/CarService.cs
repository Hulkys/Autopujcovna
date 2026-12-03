using Autopujcovna.Entities;
using Autopujcovna.Repositories;

namespace Autopujcovna.Services;

public class CarService
{
    private readonly ICarRepository _repository;

    public CarService(ICarRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Car>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _repository.GetByIdAsync(id);
    }
}
