using System.ComponentModel.DataAnnotations;

namespace Gym_Project.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage ="Please Choose Plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [Required(ErrorMessage ="Please Choose Member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "StartDate")]
        public DateTime? StartDate { get; set; }
    }
}
