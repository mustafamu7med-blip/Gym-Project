using Gym_Project.Entites;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface IPlanRepository
    {

        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? exp, CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);


    }

}

