using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Repositories.Interfaces;
using MVC_GymProject_1.Services.Interfaces;
using MVC_GymProject_1.ViewModels;

namespace MVC_GymProject_1.Controllers
{
	public class PlansController : Controller
	{
		//private GYMDBContext dbContext = new();

		private readonly IPlanService _planService;
		private readonly IMemberShipRepository _memberShipRepository;

		public PlansController(IPlanService planService, IMemberShipRepository memberShipRepository)
		{
			_planService = planService;
			_memberShipRepository = memberShipRepository;
		}

		#region Edit

		#region Get
		[HttpGet]
		public async Task<IActionResult> Edit(int id,CancellationToken ct)
		{
			var viewModel = await _planService.GetPlansToUpdateAsync(id, ct);

			if(viewModel is null )
			{
				TempData["ErrorMessage"] = "Plan not found or is inactive.";
				return RedirectToAction(nameof(Index));
			}

			return View(viewModel);
		}
		#endregion

		#region post
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel updatePlan, CancellationToken ct)
		{
			if (!ModelState.IsValid)
				return View(updatePlan);
			
			var result = await _planService.UpdatePlansAsync(id, updatePlan, ct);
			if(result)
			{
				TempData["SuccessMessage"] = "Plan updated successfully.";
				return RedirectToAction(nameof(Index));
			}
			else
			{
				ModelState.AddModelError(string.Empty, "Plan Failed TO Update");
				return View(updatePlan);
			}
			
		}
		#endregion

		#endregion

		public async Task<IActionResult> ToggleStatus(int planID, CancellationToken ct)
		{
			var result = await _planService.ToggleActivationAsync (planID, ct);
			if (result)
			{
				TempData["SuccessMessage"] = "Plan status updated successfully.";
				
			}
			else
			{
				TempData["ErrorMessage"] = "Failed to update plan status.";
			}
			return RedirectToAction(nameof(Index));

		}
		public async Task<IActionResult> Index()
		{
			var planViewModels = await _planService.GetAllPlansAsync();

			return View(planViewModels);
		}
	}
}
