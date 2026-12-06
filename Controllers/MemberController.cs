using Gym_Project.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region GetAllMember

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var Result = await memberService.GetAllMemberAsync(ct);
            return View(Result);
        }
        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if(result == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        #endregion
    }
}
