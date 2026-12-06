using MVC_GymProject_1.Entities;
using MVC_GymProject_1.Repositories.Interfaces;
using MVC_GymProject_1.Services.Interfaces;
using MVC_GymProject_1.ViewModels;

namespace MVC_GymProject_1.Services.Classes
{
	public class PlanService : IPlanService
	{
		private readonly IPlanRepository _planRepository;
		private readonly IMemberShipRepository _memberShipRepository;


		public PlanService(IPlanRepository planRepository,IMemberShipRepository memberShipRepository)
		{
			_planRepository = planRepository;
			_memberShipRepository = memberShipRepository;
		}
		public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
		{
			var plans =await _planRepository.GetAllPlansAsync(ct);
			return plans.Select(p => new PlanViewModel
			{
				Description = p.Description,
				ID = p.ID,
				DurationDates = p.DurationDates,
				Name = p.Name,
				Price = p.Price,
				IsActive = p.IsActive
			});

		}

		public async Task<UpdatePlanViewModel?> GetPlansToUpdateAsync(int id, CancellationToken ct = default)
		{
			var plan = await _planRepository.GetPlansByIDAsync(id, ct);
			if(plan is null || !plan.IsActive)
				return null;
			if (await HasCurrentMembershipsAsync(id, ct)) return null;

			var viewModel = new UpdatePlanViewModel();
			{
				viewModel.PlanName = plan.Name;
				viewModel.Description = plan.Description;
				viewModel.DurationDays = plan.DurationDates;
				viewModel.Price = plan.Price;
			}
			
			return viewModel;

		}

		public async Task<bool> ToggleActivationAsync(int planID, CancellationToken ct = default)
		{
			var Plan=await _planRepository.GetPlansByIDAsync(planID, ct);
			if (Plan is null || (!Plan.IsActive && await _memberShipRepository.AnyAsync(m => m.PlanId == planID && m.EndDate > DateTime.UtcNow, ct)))
				return false;
			Plan.IsActive = !Plan.IsActive;
			return await _planRepository.UpdatePlansAsync( ct) > 0;
			
		}

		public async Task<bool> UpdatePlansAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
		{
			var plan = await _planRepository.GetPlansByIDAsync(id, ct);
			if (plan is null || !plan.IsActive) return false;
			if (await HasCurrentMembershipsAsync(id, ct)) return false;

			plan.Name = model.PlanName;
			plan.Description = model.Description;
			plan.DurationDates = model.DurationDays;
			plan.Price = model.Price;

			return await  _planRepository.UpdatePlansAsync(ct)>0;

		
		}


		private Task<bool>HasCurrentMembershipsAsync(int planID, CancellationToken ct = default)
		{
			return _memberShipRepository.AnyAsync(m => m.PlanId == planID && m.EndDate > DateTime.UtcNow, ct);
		}
	}
}
