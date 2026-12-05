using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Repositories.Interfaces;
using MVC_GymProject_1.ViewModels;

namespace MVC_GymProject_1.Controllers
{
	public class PlansController : Controller
	{
		//private GYMDBContext dbContext = new();

		private readonly IPlanRepository _planRepository;
		private readonly IMemberShipRepository _memberShipRepository;

		public PlansController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
		{
			_planRepository = planRepository;
			_memberShipRepository = memberShipRepository;
		}

		#region Edit

		#region Get
		[HttpGet]
		public async Task<IActionResult> Edit(int id,CancellationToken ct)
		{
			var plan = await _planRepository.GetPlansByIDAsync(id, ct);

			if(plan is null || !plan.IsActive)
			{
				TempData["ErrorMessage"] = "Plan not found or is inactive.";
				return RedirectToAction(nameof(Index));
			}

			var HasCurrentMemberShipsAsync=await _memberShipRepository.AnyAsync(m=>m.PlanId == id && m.EndDate > DateTime.UtcNow,ct);
			if(HasCurrentMemberShipsAsync)
			{
				TempData["ErrorMessage"] = "Cannot edit plan with active memberships.";
				return RedirectToAction(nameof(Index));
			}

			var viewModel = new UpdatePlanViewModel();
			{ viewModel.PlanName = plan.Name;
				viewModel.Description = plan.Description;
				viewModel.DurationDays = plan.DurationDates;
				viewModel.Price = plan.Price;
			 };
			return View(viewModel);
		}
		#endregion

		#region post
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel updatePlan, CancellationToken ct)
		{
			if (!ModelState.IsValid)
			{
				return View(updatePlan);
			}
			var plan = await _planRepository.GetPlansByIDAsync(id, ct);
			if (plan is null || !plan.IsActive)
			{
				TempData["ErrorMessage"] = "Plan not found or is inactive.";
				return RedirectToAction(nameof(Index));
			}
			var hasCurrentMemberships = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);
			if (hasCurrentMemberships)
			{
				TempData["ErrorMessage"] = "Cannot edit plan with active memberships.";
				return RedirectToAction(nameof(Index));
			}
			plan.Description = updatePlan.Description;
			plan.DurationDates = updatePlan.DurationDays;
			plan.Price = updatePlan.Price;

			var result = await _planRepository.UpdatePlansAsync(ct);
			if(result > 0)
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

		public async Task<IActionResult> Index()
		{
			var plans = await _planRepository.GetAllPlansAsync();

			var planViewModels=plans.Select(p=>new PlanViewModel
			{	
				Description=p.Description,
				ID=p.ID,
				DurationDates=p.DurationDates,
				Name=p.Name,
				Price = p.Price,
				IsActive=p.IsActive
			});

			return View(planViewModels);
		}
	}
}
