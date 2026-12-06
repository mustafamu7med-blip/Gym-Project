using System.ComponentModel.DataAnnotations;

namespace Gym_Project.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }

        [Required(ErrorMessage ="Description Is Required")]
        public string Description { get; set; }

        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

        [Range(1 , 365  , ErrorMessage = "Duration must be between 1 and 365 days")]
        [Required(ErrorMessage = "Duration is required")]
        public int DurationDays { get; set; }
    }
}
