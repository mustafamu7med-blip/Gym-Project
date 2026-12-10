using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class TranierRepository : ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TranierRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Add(trainer);
            return await SaveAsync(ct);
        }
        public async Task<bool> CheckEmailAndPhoneAsync(Expression<Func<Trainer ,bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp, ct);
        }


        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync(id, ct);
        }
        public async Task<IEnumerable<Trainer>> GetTrainerAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Remove(trainer);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
