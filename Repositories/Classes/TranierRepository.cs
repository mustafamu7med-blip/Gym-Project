using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class TranierRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TranierRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

       
        
    }
}
