using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Classes;
using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Classes;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace Gym_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService )
        {
            this.planService = planService;
        }

        #region Get All Plans
        public async Task<IActionResult> Index(CancellationToken ct = default) 
        { 
            var plansVM = await planService.GetAllPlansAsync(ct);
            return View(plansVM);
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planVM = await planService.GetPlanByIdAsync(id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated!";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan , CancellationToken ct) 
        {
            if (!ModelState.IsValid) return View(plan);

            var Result = await planService.UpdatePlanAsync(id, plan, ct);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {

                ModelState.AddModelError("", "Fail To Update Try Later...");
                return View(plan);
            }


        }

        #endregion

        #region Activate & Deactivate Plan

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct = default) 
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed Successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
