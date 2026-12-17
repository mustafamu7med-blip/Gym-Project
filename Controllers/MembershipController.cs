using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Membership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Project.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }

        #region Get All Memberships

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var membership = await membershipService.GetAllMembershipAsync(ct);

            return View(membership);
        }
        #endregion

        #region Create Membership

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership, CancellationToken ct = default) 
        {
            if (ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMembership, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction("Index");
                }
                TempData["ErrorMessage"] = "Cannot Create Membership";

            }

     
            return View(createMembership);
        }

        #endregion

        #region Cancel Membership

        [HttpPost]
        public async Task<IActionResult> Cancel(int Id , CancellationToken ct = default)
        {
            var membership = await membershipService.CancelMembershipAsync(Id, ct);
            if (membership)
            {
                TempData["SuccessMessage"] = "Membership Cancelled Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Membership Cannot Cancel";
            }
            return View("Index");
        }

        #endregion
    }
}
