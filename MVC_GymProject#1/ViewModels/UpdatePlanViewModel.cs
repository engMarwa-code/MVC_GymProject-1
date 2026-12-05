using System.ComponentModel.DataAnnotations;

namespace MVC_GymProject_1.ViewModels
{
	public class UpdatePlanViewModel
	{	 
		[Display(Name = "Plan")]
		public string PlanName { get; set; } = default!;

		[Required(ErrorMessage = "Description is required.")]
		[StringLength(200,MinimumLength =5,ErrorMessage = "Description must be between 5 and 200 characters.")]
		public string Description { get; set; } = null!;

		[Required(ErrorMessage = "Duration Days is required.")]
		[Range(1, 365, ErrorMessage = "Duration Days must be between 1 and 365 days.")]
		[Display(Name = "Duration Days")]
		public int DurationDays { get; set; }

		[Required(ErrorMessage = "Price is required.")]
		[Range(0.01, 10000, ErrorMessage = "Price must be a positive value.")]
		[Display(Name = "Price (EGP)")]
		public decimal Price { get; set; }

	}
}
