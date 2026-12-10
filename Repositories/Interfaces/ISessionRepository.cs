using Gym_Project.Entites;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> exp , CancellationToken ct = default);
    }
}
