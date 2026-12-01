using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Classes;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace Gym_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanController(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index() 
        {
            var plan = await planRepo.GetAllAsync();

            var plansVM = plan.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return View(plansVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var Hasmembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (Hasmembership)
            {
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel planVM = new EditPlanViewModel()
            {
               Name = plan.Name,
               Description = plan.Description,
               DurationDays = plan.DurationDays,
               Price = plan.Price

            };
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan , CancellationToken ct) 
        {
            if (!ModelState.IsValid) return View(plan);

            var planDB = await planRepo.GetPlanByIdAsync(id, ct);

            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var Hasmembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (Hasmembership)
            {
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.CreatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Fail To Update Try Later...");
            return View(plan);
        }
    }
}
