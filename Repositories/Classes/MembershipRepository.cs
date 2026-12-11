using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership> , IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlansAsync(Expression<Func<Membership, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ?
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).ToListAsync(ct)
                :
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).Where(exp).ToListAsync(ct);
                
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.Memberships.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?) M.EndDate, ct);
        }
    }
}
