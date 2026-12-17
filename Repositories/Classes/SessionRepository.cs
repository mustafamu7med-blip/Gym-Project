using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session> , ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllTrainerAsync(Expression<Func<Session, bool>>? exp, CancellationToken ct = default)
        {
            var sessions = dbContext.Sessions.Include(session => session.Trainer).AsNoTracking();
            return exp is null
                ? await sessions.ToListAsync(ct)
                : await sessions.Where(exp).ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(session => session.Trainer)
                .AsNoTracking()
                .FirstOrDefaultAsync(session => session.Id == id, ct);
        }
    }
}
