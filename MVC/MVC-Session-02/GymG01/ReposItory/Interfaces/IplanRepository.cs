using GymG01.Entities;

namespace GymG01.ReposItory.Interfaces
{
    public interface IplanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
