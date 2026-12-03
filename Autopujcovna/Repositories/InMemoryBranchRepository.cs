using Autopujcovna.Entities;

namespace Autopujcovna.Repositories;

public class InMemoryBranchRepository : IBranchRepository
{
    private readonly List<Branch> _items = new List<Branch>
    {
        new Branch { Id = 1, Name = "Rychnov nad Kněžnou", Address = "Rychnov nad Kněžnou" },
        new Branch { Id = 2, Name = "Hradec Králové", Address = "Hradec Králové" },
        new Branch { Id = 3, Name = "Pardubice", Address = "Pardubice" }
    };

    public Task<List<Branch>> GetAllAsync()
    {
        return Task.FromResult(_items);
    }

    public Task<Branch?> GetByIdAsync(int id)
    {
        Branch? item = _items.Find(item => item.Id == id);
        return Task.FromResult(item);
    }
}
