using Autopujcovna.Entities;

namespace Autopujcovna.Repositories;

public interface IBranchRepository
{
    Task<List<Branch>> GetAllAsync();
    Task<Branch?> GetByIdAsync(int id);
}
