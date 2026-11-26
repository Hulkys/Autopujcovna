using Autopujcovna.Entities;
using Autopujcovna.Repositories;

namespace Autopujcovna.Services
{
    public class BranchService
    {
        private readonly IBranchRepository _repository;
        public BranchService(IBranchRepository repository)
        {
            _repository = repository;
            Console.WriteLine("Vytvořen BranchService");
        }
        public async Task<List<Branch>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        public async Task<Branch?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return await _repository.GetByIdAsync(id);
        }

    }
}
