using MVC_GymProject_1.Entities;
using MVC_GymProject_1.ViewModels;

namespace MVC_GymProject_1.Services.Interfaces
{
	public interface IPlanService
	{
		Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
		Task<UpdatePlanViewModel?> GetPlansToUpdateAsync(int id, CancellationToken ct = default);
		Task<bool> UpdatePlansAsync(int id,UpdatePlanViewModel model, CancellationToken ct = default);

		Task<bool> ToggleActivationAsync(int planID, CancellationToken ct = default);
	}
}
