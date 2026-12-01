using System.ComponentModel.DataAnnotations;

namespace GymSystem_01.ViewModel.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price is required.")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365)]
        public int DurationDays { get; set; }

    }
}
