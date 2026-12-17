using Gym_Project.Entites;
using Gym_Project.ViewModels.Member;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
