using Gym_Project.Entites;
using Gym_Project.Repositories.Classes;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Plan;

namespace Gym_Project.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> planRepo;
        private readonly IGenericRepository<Membership> membershipRepo;

        public PlanService(IGenericRepository<Plan> planRepo , IGenericRepository<Membership> membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plan = await planRepo.GetAllAysnc();

            var plansVM = plan.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return plansVM;

        }

        public async Task<EditPlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return null;


            var Hasmembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (Hasmembership) return null;


            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price

            };
            return planVM;
        }
        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetByIdAsync(id, ct);

            if (planDB is null || !planDB.IsActive) return false;
            var Hasmembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (Hasmembership) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.CreatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) {
                return true;
            }
            return false;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var Hasmembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (Hasmembership) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await planRepo.UpdateAsync(ct) > 0;
        }
    }
}
