using Gym_Project.Repositories.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModels.Trainer;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        #region GetAllTrainers

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainerAsync(ct);
            return View(trainers);
        }

        #endregion

        #region GetTrainerDetails

        public async Task<IActionResult> Details(int id , CancellationToken ct = default) 
        {
            var result = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["Error Message"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        #endregion

        #region Create Trainer

        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer , CancellationToken ct = default) 
        {
            if (!ModelState.IsValid) return View(newTrainer);

            var result = await trainerService.AddAsync(newTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create trainer");
                    return View(newTrainer);
            }

            TempData["SuccessMessage"] = "Trainer Added Successfully";
            return RedirectToAction(nameof(Index));

        }


        #endregion

        #region Edit Tranier

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default) 
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(TrainerToUpdateViewModel trainerToUpdate , CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(trainerToUpdate);

            var result = await trainerService.UpdateTrainerAsync(trainerToUpdate.Id, trainerToUpdate, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Updated Succesfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Failed To Updated";
            return View(trainerToUpdate);

        }



        #endregion

        #region Delete Trainer
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost , ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default) 
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (result) 
            {
                TempData["SuccessMessage"] = "Trainer Delete Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Failed To Delete Trainer";
            return RedirectToAction(nameof(Index));
        }





        #endregion
    }
}
