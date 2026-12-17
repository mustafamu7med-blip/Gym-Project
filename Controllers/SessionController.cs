using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Project.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        #region Get All Sessions

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await sessionService.GetAllSessionsAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Session Details

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await sessionService.GetSessionDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        #endregion

        #region Create Session

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await PopulateTrainerDropdownAsync(ct: ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel createSession , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainerDropdownAsync(createSession.TrainerId, ct);
                return View(createSession);
            }

            var result = await sessionService.AddAsync(createSession, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to create session";
                await PopulateTrainerDropdownAsync(createSession.TrainerId, ct);
                return View(createSession);
            }
            TempData["SuccessMessage"] = "Session created successfully";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainerDropdownAsync(int? selectedTrainerId = null, CancellationToken ct = default)
        {
            var trainers = await sessionService.GetTrainerForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
        }

        #endregion

        #region Update Session

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var result = await sessionService.GetSessionToUpdate(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            await PopulateTrainerDropdownAsync(result.TrainerId, ct);
            return View(result);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateSessionViewModel updateSession , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainerDropdownAsync(updateSession.TrainerId, ct);
                return View(updateSession);
            }
            var result = await sessionService.UpdateSessionAsync(updateSession.Id, updateSession, ct);
            if (!result)
            {
                TempData["ErrormMessage"] = "Failed To Update Session";
                await PopulateTrainerDropdownAsync(updateSession.TrainerId, ct);
                return View(result);
            }
            TempData["SuccessMessage"] = "Session Updated Succesfully";
            return RedirectToAction(nameof(Index));

        }

        #endregion

        #region Delete Session

        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
            var result = await sessionService.GetSessionDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpPost , ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await sessionService.DeleteSessionAsync(id, ct);
            if(!result)
            {
                TempData["ErrorMessage"] = "Failed to delete session";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Session Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
