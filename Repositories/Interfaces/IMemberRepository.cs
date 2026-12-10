using Gym_Project.Entites;
using Gym_Project.ViewModels.Member;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAysnc(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
