using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext DbContext)
        {
            dbContext = DbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AnyAsync(exp, ct);
        }
    }
}
