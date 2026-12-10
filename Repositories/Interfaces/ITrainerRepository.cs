using Gym_Project.Entites;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetTrainerAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> CheckEmailAndPhoneAsync(Expression<Func<Trainer , bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);


    }
}
