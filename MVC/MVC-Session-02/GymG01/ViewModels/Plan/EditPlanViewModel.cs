using System.ComponentModel.DataAnnotations;

namespace GymG01.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public String Name { get; set; }


        [Required(ErrorMessage = "Description is required")] // client side validation
        public String Description { get; set; }


        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }


        [Range(1, 365 , ErrorMessage = "Duration must be between 1 and 365 days")]
        [Required(ErrorMessage ="Duration is required")]
        public int DurationDays { get; set; }

    }
}
