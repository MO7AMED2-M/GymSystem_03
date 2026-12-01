using GymSystem_01.Entities;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UdateAsync(CancellationToken ct = default);

    }
}
