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


        [Range(1, 365)]
        public int DurationDays { get; set; }

    }
}
