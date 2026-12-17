using Gym_Project.Entites;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllTrainerAsync(Expression<Func<Session, bool>>? exp , CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default);
    }
}
