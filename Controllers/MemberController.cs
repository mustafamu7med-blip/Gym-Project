using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService , IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }

        #region GetAllMember
        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var Result = await memberService.GetAllMemberAsync(ct);
            return View(Result);
        }
        #endregion

        #region Get Member Details
        [Authorize]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        #endregion

        #region Create Member
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newMember);

            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member");
                return View(newMember);
            }

            TempData["SuccessMessage"] = "Member Added Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Update

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);
            var result = await memberService.UpdateMemberAsync(updateMember.Id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if (memberVM == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberVM);
        }

        [HttpPost , ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Get Photo

        [HttpGet]
        public async Task<IActionResult> Picture(int id , CancellationToken ct = default)
        {
            var photo = await memberService.GetPhotoMemberAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();

            var file = attachmentService.GetFile(photo, "MemberPhoto");
            if (file is null) return NotFound();

            return File(file.Value.stream, file.Value.ContentType);
        }


        #endregion
    }
}
