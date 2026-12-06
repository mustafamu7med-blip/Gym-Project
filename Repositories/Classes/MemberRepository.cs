using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAysnc(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id, ct);
            
        }
    }
}
