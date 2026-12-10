using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Memberships.AnyAsync(expression, ct);
        }

        
    }
}
